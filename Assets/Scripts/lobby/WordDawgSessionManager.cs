using System;
using System.Collections;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

public class WordDawgSessionManager : MonoBehaviour {
    public static readonly string SESSION_NAME = "WordDawg";

    [Header("Game Flow")] [SerializeField] private GameManager gameManager;

    private readonly object _teardownLock = new();

    private Task _activeTeardownTask = Task.CompletedTask;
    private bool _gameStartedForSession;

    public ISession CurrentSession { get; private set; }

    public bool IsTeardownInProgress {
        get {
            lock (_teardownLock) {
                return !_activeTeardownTask.IsCompleted;
            }
        }
    }

    private void OnDestroy() {
        DetachSessionEvents(CurrentSession);
    }

    private async Task InitializeAsync() {
        if (UnityServices.State == ServicesInitializationState.Uninitialized) {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn) {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            print(
                $"~WordDawgSessionManager.InitializeAsync Signed in anonymously as: {AuthenticationService.Instance.PlayerId}");
        }
    }

    public Task WaitForTeardownAsync() {
        lock (_teardownLock) {
            return _activeTeardownTask;
        }
    }

    /// <summary>
    ///     Clears local cached session references and event subscriptions without
    ///     calling any remote delete/leave APIs. Safe for both host and client.
    /// </summary>
    public void ClearCachedSessionReferences() {
        DetachSessionEvents(CurrentSession);
        CurrentSession = null;
        _gameStartedForSession = false;
    }

    // --- HOST ---
    public async Task<string> CreateSessionAsync(string sessionName, int maxPlayers = 2,
        bool isPrivate = false) {
        await WaitForTeardownAsync();

        try {
            await InitializeAsync();

            var effectiveName = string.IsNullOrWhiteSpace(sessionName) ? SESSION_NAME : sessionName;
            var options = new SessionOptions {
                    MaxPlayers = maxPlayers,
                    IsPrivate = isPrivate,
                    Name = effectiveName
                }
                .WithRelayNetwork();

            DetachSessionEvents(CurrentSession);
            _gameStartedForSession = false;

            CurrentSession = await MultiplayerService.Instance.CreateSessionAsync(options);

            print(
                $"~WordDawgSessionManager.CreateSessionAsync Session created! Join Code: {CurrentSession.Code}. Waiting for opponent...");

            CurrentSession.PlayerJoined += OnPlayerJoined;
            return CurrentSession.Code;
        }
        catch (Exception e) {
            Debug.LogError($"~WordDawgSessionManager.CreateSessionAsync Failed to create session: {e}");
            ClearCachedSessionReferences();
            return null;
        }
    }

    // --- CLIENT ---
    public async Task<bool> JoinSessionByCodeAsync(string joinCode) {
        await WaitForTeardownAsync();

        try {
            await InitializeAsync();

            DetachSessionEvents(CurrentSession);
            _gameStartedForSession = false;

            CurrentSession = await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCode);

            print(
                $"~WordDawgSessionManager.JoinSessionByCodeAsync Successfully joined session: {CurrentSession.Name}");
            return true;
        }
        catch (Exception e) {
            Debug.LogError(
                $"~WordDawgSessionManager.JoinSessionByCodeAsync Failed to join session by code {joinCode}: {e}");
            ClearCachedSessionReferences();
            return false;
        }
    }

    public async Task<bool> JoinSessionByNameAsync(string sessionName) {
        await WaitForTeardownAsync();

        sessionName = SESSION_NAME;
        print($"~WordDawgSessionManager.JoinSessionByNameAsync  {sessionName}");

        try {
            await InitializeAsync();

            var results = await MultiplayerService.Instance.QuerySessionsAsync(new QuerySessionsOptions());
            var matchId = FindMatchingSessionId(results?.Sessions, sessionName);

            // Brief single retry in case the host just created the session during rematch teardown
            if (string.IsNullOrEmpty(matchId)) {
                await Task.Delay(500);
                results = await MultiplayerService.Instance.QuerySessionsAsync(new QuerySessionsOptions());
                matchId = FindMatchingSessionId(results?.Sessions, sessionName);
            }

            if (!string.IsNullOrEmpty(matchId)) {
                print(
                    $"~WordDawgSessionManager.JoinSessionByNameAsync Found session '{sessionName}' with ID: {matchId}. Joining...");

                DetachSessionEvents(CurrentSession);
                _gameStartedForSession = false;

                CurrentSession = await MultiplayerService.Instance.JoinSessionByIdAsync(matchId);
                return true;
            }

            Debug.LogWarning(
                $"~WordDawgSessionManager.JoinSessionByNameAsync No active session found with the name: {sessionName}");
            return false;
        }
        catch (Exception e) {
            Debug.LogError(
                $"~WordDawgSessionManager.JoinSessionByNameAsync Failed to join session by name '{sessionName}': {e}");
            print($"~WordDawgSessionManager.JoinSessionByNameAsync exception {e} {e.StackTrace}");
            CurrentSession = null;
            return false;
        }
    }

    private static string FindMatchingSessionId(IEnumerable sessions, string sessionName) {
        if (sessions == null) return null;

        foreach (var item in sessions) {
            if (item == null) continue;
            var type = item.GetType();
            var nameProp = type.GetProperty("Name");
            var idProp = type.GetProperty("Id");

            var name = nameProp?.GetValue(item) as string;
            if (name == sessionName) {
                return idProp?.GetValue(item) as string;
            }
        }

        return null;
    }

    private async void OnPlayerJoined(string playerId) {
        print($"~WordDawgSessionManager.OnPlayerJoined Player joined the session: {playerId}");

        if (CurrentSession == null || CurrentSession.Players.Count < 2 || _gameStartedForSession) {
            return;
        }

        _gameStartedForSession = true;
        print("~WordDawgSessionManager Lobby is full! Starting game automatically...");

        DetachSessionEvents(CurrentSession);

        await Task.Delay(4500);

        var nm = NetworkManager.Singleton;
        if (CurrentSession == null || CurrentSession.Players.Count < 2 || nm == null || !nm.IsHost) {
            _gameStartedForSession = false;
            return;
        }

        print("~WordDawgSessionManager.OnPlayerJoined call gameManager");
        gameManager.NewHostedGame();
    }

    public Task LeaveSessionAsync() {
        return RunSerializedTeardownAsync(async () => {
            var session = CurrentSession;
            ClearCachedSessionReferences();
            if (session == null) return;

            try {
                await session.LeaveAsync();
            }
            catch (Exception e) {
                Debug.LogWarning($"~WordDawgSessionManager.LeaveSessionAsync warning: {e.Message}");
            }
        });
    }

    public Task LeaveLocalSessionAsync() {
        return LeaveSessionAsync();
    }

    /// <summary>
    ///     Deletes the current session ONLY if this player is actually the host/owner.
    ///     Clients simply leave locally without touching another player's lobby.
    /// </summary>
    public Task DeleteHostedSessionIfOwnerAsync() {
        return RunSerializedTeardownAsync(async () => {
            var session = CurrentSession;
            ClearCachedSessionReferences();
            if (session == null) return;

            try {
                if (IsSessionOwner(session)) {
                    await session.AsHost().DeleteAsync();
                    print(
                        $"~WordDawgSessionManager.DeleteHostedSessionIfOwnerAsync Deleted hosted session: {session.Id}");
                }
                else {
                    await session.LeaveAsync();
                    print(
                        $"~WordDawgSessionManager.DeleteHostedSessionIfOwnerAsync Left non-owned session: {session.Id}");
                }
            }
            catch (Exception e) {
                Debug.LogWarning($"~WordDawgSessionManager.DeleteHostedSessionIfOwnerAsync warning: {e.Message}");
            }
        });
    }

    public Task ResetSessionStateAsync(bool shutdownNetworkManager = true) {
        return RunSerializedTeardownAsync(async () => {
            var session = CurrentSession;
            ClearCachedSessionReferences();

            if (session != null) {
                try {
                    if (IsSessionOwner(session)) {
                        await session.AsHost().DeleteAsync();
                    }
                    else {
                        await session.LeaveAsync();
                    }
                }
                catch (Exception e) {
                    Debug.LogWarning($"~WordDawgSessionManager.ResetSessionStateAsync warning: {e.Message}");
                }
            }

            if (shutdownNetworkManager && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening) {
                NetworkManager.Singleton.Shutdown();
            }
        });
    }

    private Task RunSerializedTeardownAsync(Func<Task> teardownAction) {
        lock (_teardownLock) {
            _activeTeardownTask = ExecuteTeardownAfterPreviousAsync(_activeTeardownTask, teardownAction);
            return _activeTeardownTask;
        }
    }

    private static async Task ExecuteTeardownAfterPreviousAsync(Task previousTask, Func<Task> teardownAction) {
        try {
            await previousTask;
        }
        catch {
            // Prior teardown already logged its own warning.
        }

        await teardownAction();
    }

    private static bool IsSessionOwner(ISession session) {
        if (session == null) return false;
        if (session.IsHost) return true;

        var nm = NetworkManager.Singleton;
        return nm != null && nm.IsListening && nm.IsHost;
    }

    private void DetachSessionEvents(ISession session) {
        if (session != null) {
            session.PlayerJoined -= OnPlayerJoined;
        }
    }
}