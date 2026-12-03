using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

public class WordDawgSessionManager : MonoBehaviour {
    public static readonly string SESSION_NAME = "WordDawg";

    [Header("Game Flow")] [SerializeField]
    private GameManager gameManager; // Drag your GameManager here in the Inspector

    public ISession CurrentSession { get; private set; }

    private void OnDestroy() {
        // Clean up event subscription safely when destroyed
        if (CurrentSession != null) {
            CurrentSession.PlayerJoined -= OnPlayerJoined;
        }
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

    // --- HOST ---
    public async Task<string> CreateSessionAsync(string sessionName, int maxPlayers = 2,
        bool isPrivate = false) {
        try {
            await InitializeAsync();

            var options = new SessionOptions {
                    MaxPlayers = maxPlayers,
                    IsPrivate = isPrivate,
                    Name = SESSION_NAME
                }
                .WithRelayNetwork();

            CurrentSession = await MultiplayerService.Instance.CreateSessionAsync(options);

            print(
                $"~WordDawgSessionManager.CreateSessionAsync Session created! Join Code: {CurrentSession.Code}. Waiting for opponent...");

            // Subscribe to player change events so the host knows when the client joins
            CurrentSession.PlayerJoined += OnPlayerJoined;

            return CurrentSession.Code;
        }
        catch (Exception e) {
            Debug.LogError($"~WordDawgSessionManager.CreateSessionAsync Failed to create session: {e}");
            return null;
        }
    }

    // --- CLIENT ---
    public async Task<bool> JoinSessionByCodeAsync(string joinCode) {
        try {
            await InitializeAsync();

            CurrentSession = await MultiplayerService.Instance.JoinSessionByCodeAsync(joinCode);

            print(
                $"~WordDawgSessionManager.JoinSessionByCodeAsync Successfully joined session: {CurrentSession.Name}");

            return true;
        }
        catch (Exception e) {
            Debug.LogError(
                $"~WordDawgSessionManager.JoinSessionByCodeAsync Failed to join session by code {joinCode}: {e}");
            return false;
        }
    }

    public async Task<bool> JoinSessionByNameAsync(string sessionName) {
        sessionName = SESSION_NAME;
        print($"~WordDawgSessionManager.JoinSessionByNameAsync  {sessionName}");
        try {
            await InitializeAsync();

            // Query active public sessions
            var results = await MultiplayerService.Instance.QuerySessionsAsync(new QuerySessionsOptions());

            // Search through the results for your specific session name
            foreach (var sessionSummary in results.Sessions) {
                if (sessionSummary.Name == sessionName) {
                    print(
                        $"~WordDawgSessionManager.JoinSessionByNameAsync Found session '{sessionName}' with ID: {sessionSummary.Id}. Joining...");

                    // Join directly using the unique Session ID rather than the join code
                    CurrentSession = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionSummary.Id);
                    return true;
                }
            }

            Debug.LogWarning(
                $"~WordDawgSessionManager.JoinSessionByNameAsync No active session found with the name: {sessionName}");
            return false;
        }
        catch (Exception e) {
            Debug.LogError(
                $"~WordDawgSessionManager.JoinSessionByNameAsync Failed to join session by name '{sessionName}': {e}");
            print($"~WordDawgSessionManager.JoinSessionByNameAsync exception {e} {e.StackTrace}");
            return false;
        }
    }

    // Triggered automatically on the host when any player joins the session
    private async void OnPlayerJoined(string playerId) {
        print($"~WordDawgSessionManager.OnPlayerJoined Player joined the session: {playerId}");

        if (CurrentSession == null || CurrentSession.Players.Count < 2)
            return;

        print("~WordDawgSessionManager Lobby is full! Starting game automatically...");

        // Unsubscribe so this doesn't fire again
        CurrentSession.PlayerJoined -= OnPlayerJoined;

        // Give Unity and NGO a brief moment to finish spawning and syncing network channels
        await Task.Delay(4500);

        var nm = NetworkManager.Singleton;
        if (CurrentSession == null || CurrentSession.Players.Count < 2 || nm == null || !nm.IsHost)
            return;

        print("~WordDawgSessionManager.OnPlayerJoined call gameManager");
        gameManager.NewHostedGame();
    }

    public async Task LeaveSessionAsync() {
        if (CurrentSession == null) return;

        try {
            CurrentSession.PlayerJoined -= OnPlayerJoined;
            await CurrentSession.LeaveAsync();
        }
        catch (Exception e) {
            Debug.LogWarning($"~Failed to leave session cleanly: {e.Message}");
        }
        finally {
            CurrentSession = null;
        }
    }

    public async Task ResetSessionStateAsync(bool shutdownNetworkManager = true) {
        if (CurrentSession != null) {
            CurrentSession.PlayerJoined -= OnPlayerJoined;

            try {
                if (CurrentSession.IsHost) {
                    await CurrentSession.AsHost().DeleteAsync();
                }
                else {
                    await CurrentSession.LeaveAsync();
                }
            }
            catch (Exception e) {
                Debug.LogWarning($"~WordDawgSessionManager.ResetSessionStateAsync Cleanup warning: {e.Message}");
            }
            finally {
                CurrentSession = null;
            }
        }

        if (shutdownNetworkManager && NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening) {
            NetworkManager.Singleton.Shutdown();
        }
    }

    public async Task DeleteAllSessionsAsync(bool onlyMatchingSessionName = true) {
        await InitializeAsync();

        // 1. Clean up CurrentSession first (delete if host, otherwise leave)
        if (CurrentSession != null) {
            try {
                CurrentSession.PlayerJoined -= OnPlayerJoined;

                if (CurrentSession.IsHost) {
                    await CurrentSession.AsHost().DeleteAsync();
                    print(
                        $"~WordDawgSessionManager.DeleteAllSessionsAsync Deleted current host session: {CurrentSession.Id}");
                }
                else {
                    await CurrentSession.LeaveAsync();
                    print($"~WordDawgSessionManager.DeleteAllSessionsAsync Left current session: {CurrentSession.Id}");
                }
            }
            catch (Exception e) {
                Debug.LogWarning(
                    $"~WordDawgSessionManager.DeleteAllSessionsAsync Current session cleanup warning: {e.Message}");
            }
            finally {
                CurrentSession = null;
            }
        }

        // 2. Query active public sessions and clean up any reachable ones
        try {
            var queryOptions = new QuerySessionsOptions();
            var results = await MultiplayerService.Instance.QuerySessionsAsync(queryOptions);

            if (results?.Sessions == null || results.Sessions.Count == 0) {
                print("~WordDawgSessionManager.DeleteAllSessionsAsync No active public sessions found.");
                return;
            }

            // Copy session IDs so joining/deleting doesn't mutate the query collection mid-loop
            var sessionIdsToCheck = new List<string>();
            foreach (var summary in results.Sessions) {
                if (!onlyMatchingSessionName || summary.Name == SESSION_NAME) {
                    sessionIdsToCheck.Add(summary.Id);
                }
            }

            foreach (var sessionId in sessionIdsToCheck) {
                ISession tempSession = null;
                try {
                    tempSession = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionId);

                    if (tempSession.IsHost) {
                        await tempSession.AsHost().DeleteAsync();
                        print($"~WordDawgSessionManager.DeleteAllSessionsAsync Deleted session '{sessionId}'");
                    }
                    else {
                        await tempSession.LeaveAsync();
                        print($"~WordDawgSessionManager.DeleteAllSessionsAsync Left session '{sessionId}'");
                    }
                }
                catch (Exception e) {
                    Debug.LogWarning(
                        $"~WordDawgSessionManager.DeleteAllSessionsAsync Could not remove session '{sessionId}': {e.Message}");
                }
            }
        }
        catch (Exception e) {
            Debug.LogError($"~WordDawgSessionManager.DeleteAllSessionsAsync Failed querying/deleting sessions: {e}");
        }
    }
}