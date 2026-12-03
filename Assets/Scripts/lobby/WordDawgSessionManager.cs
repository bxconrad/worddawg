using System;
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

        // Check if the session has reached 2 players (Host + Client)
        if (CurrentSession.Players.Count >= 2) {
            print("~WordDawgSessionManager Lobby is full! Starting game automatically...");

            // Unsubscribe so this doesn't fire again
            CurrentSession.PlayerJoined -= OnPlayerJoined;

            if (NetworkManager.Singleton.IsHost) {
                // Give Unity and NGO a brief moment to finish spawning and syncing network channels
                await Task.Delay(4500);

                print("~WordDawgSessionManager.OnPlayerJoined call gameManager");
                gameManager.NewHostedGame();
            }
        }
    }

    public async Task LeaveSessionAsync() {
        if (CurrentSession == null) return;

        try {
            await CurrentSession.LeaveAsync();
        }
        catch (Exception e) {
            Debug.LogWarning($"~Failed to leave session cleanly: {e.Message}");
        }
        finally {
            CurrentSession = null;
        }
    }
}