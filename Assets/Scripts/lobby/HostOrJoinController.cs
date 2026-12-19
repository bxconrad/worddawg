using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class HostOrJoinController : MonoBehaviour {
    [SerializeField] private WordDawgSessionManager sessionManager;
    [SerializeField] private EndGameHandler endGameHandler;
    [SerializeField] private StandardPopup standardPopup;
    [SerializeField] private Button exitButton;
    private CancellationTokenSource _flowCts;

    private int _flowId;
    private bool _isLeaving;
    private bool _wasHost;

    private void OnEnable() {
        if (exitButton != null) {
            exitButton.onClick.AddListener(OnExitButtonClicked);
        }
    }

    private void OnDisable() {
        if (exitButton != null) {
            exitButton.onClick.RemoveListener(OnExitButtonClicked);
        }
    }

    private void OnDestroy() {
        DisposeFlowCts();
    }

    private void OnExitButtonClicked() {
        print("~HostOrJoinController.OnExitButtonClicked\n");
        CancelAndLeaveSession();
    }

    /// <summary>
    ///     Call on lobby entry after a match ends or when returning from GameManager.
    ///     Clears cached local references for both roles, and only deletes/closes
    ///     the lobby/session if this player was the previous host.
    /// </summary>
    public async Task PrepareForLobbyEntryAsync() {
        _flowId++;
        CancelFlowCts();

        if (standardPopup != null) {
            standardPopup.HidePopup();
        }

        if (sessionManager == null) {
            _wasHost = false;
            return;
        }

        // Always wipe local cached session/lobby IDs and event bindings for both roles.
        sessionManager.ClearCachedSessionReferences();

        var wasHost = _wasHost;
        _wasHost = false;

        try {
            if (wasHost) {
                await sessionManager.DeleteHostedSessionIfOwnerAsync();
            }
            else {
                await sessionManager.LeaveLocalSessionAsync();
            }
        }
        catch (Exception e) {
            Debug.LogWarning($"~HostOrJoinController.PrepareForLobbyEntryAsync cleanup warning: {e}");
        }
    }

    public async void OnHostOrJoinButtonClicked() {
        print("~HostOrJoinController.OnHostOrJoinButtonClicked\n");

        var myId = ++_flowId;
        var token = ResetFlowToken();

        try {
            // Wait for any in-flight teardown from a previous match so a client
            // doesn't race a host's lobby deletion or reuse stale state.
            if (sessionManager != null && sessionManager.IsTeardownInProgress) {
                SetStatusText("Cleaning up previous game...");
                await sessionManager.WaitForTeardownAsync();
                if (myId != _flowId || token.IsCancellationRequested) return;
            }

            SetStatusText("Searching for open game...");
            await Task.Delay(800, token);
            if (myId != _flowId || token.IsCancellationRequested) return;

            if (sessionManager == null) {
                SetStatusText("Session manager missing.");
                await Task.Delay(1500, token);
                if (myId != _flowId || token.IsCancellationRequested) return;
                standardPopup?.HidePopup();
                return;
            }

            sessionManager.ClearCachedSessionReferences();

            var successfullyJoined = await sessionManager.JoinSessionByNameAsync("");
            if (myId != _flowId || token.IsCancellationRequested) return;

            if (successfullyJoined) {
                _wasHost = false;
                SetStatusText("Match found! Joining game...");
                await Task.Delay(800, token);
                if (myId != _flowId || token.IsCancellationRequested) return;

                // Keep the session active—we're entering the game
                standardPopup?.HidePopup();
                return;
            }

            SetStatusText("No open game found.");
            await Task.Delay(1000, token);
            if (myId != _flowId || token.IsCancellationRequested) return;

            SetStatusText("Initiating a game...");
            var createdSession = await sessionManager.CreateSessionAsync("WordDawg");
            if (myId != _flowId || token.IsCancellationRequested) return;

            await Task.Delay(800, token);
            if (myId != _flowId || token.IsCancellationRequested) return;

            if (createdSession != null) {
                _wasHost = true;
                SetStatusText("Waiting for the player to join...");
            }
            else {
                _wasHost = false;
                SetStatusText("Failed to initiate game.");
                await Task.Delay(1500, token);
                if (myId != _flowId || token.IsCancellationRequested) return;

                standardPopup?.HidePopup();
            }
        }
        catch (OperationCanceledException) {
            // Expected when cancelled by exit, lobby reset, or game start.
        }
        catch (Exception e) {
            if (myId != _flowId) return;

            Debug.LogError($"~HostOrJoin Error during flow: {e}");
            SetStatusText("An error occurred.");

            // Only tear down if this instance actually hosted a session.
            if (_wasHost && sessionManager != null) {
                _wasHost = false;
                try {
                    await sessionManager.DeleteHostedSessionIfOwnerAsync();
                }
                catch (Exception cleanupEx) {
                    Debug.LogWarning($"~HostOrJoin cleanup failed: {cleanupEx}");
                }
            }

            try {
                await Task.Delay(1500, destroyCancellationToken);
            }
            catch (OperationCanceledException) {
                return;
            }

            if (myId != _flowId) return;
            standardPopup?.HidePopup();
        }
    }

    private void SetStatusText(string message) {
        if (standardPopup != null) {
            standardPopup.ShowPopup(message);
        }
    }

    /// <summary>
    ///     Call this when the player clicks the "X" exit button to cancel hosting/searching.
    ///     Only deletes the session if this player hosted it; clients just leave locally.
    /// </summary>
    public async void CancelAndLeaveSession() {
        _flowId++;
        CancelFlowCts();
        print("~HostOrJoinController.CancelAndLeaveSession\n");

        if (standardPopup != null) {
            standardPopup.HidePopup();
        }

        if (_isLeaving || sessionManager == null) {
            return;
        }

        _isLeaving = true;
        var wasHost = _wasHost;
        _wasHost = false;

        try {
            sessionManager.ClearCachedSessionReferences();

            if (wasHost) {
                await sessionManager.DeleteHostedSessionIfOwnerAsync();
            }
            else {
                await sessionManager.LeaveSessionAsync();
            }
        }
        catch (Exception e) {
            Debug.LogWarning($"~HostOrJoinController.CancelAndLeaveSession warning: {e}");
        }
        finally {
            _isLeaving = false;
        }
    }

    /// <summary>
    ///     Call this when Player 2 connects and the match is starting.
    ///     Hides the popup while keeping the session active for gameplay.
    /// </summary>
    public void ClosePopupForGameStart() {
        _flowId++;
        CancelFlowCts();

        if (standardPopup != null) {
            standardPopup.HidePopup();
        }
    }

    private CancellationToken ResetFlowToken() {
        CancelFlowCts();
        _flowCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        return _flowCts.Token;
    }

    private void CancelFlowCts() {
        if (_flowCts == null) return;
        try {
            _flowCts.Cancel();
        }
        catch (ObjectDisposedException) {
        }
        finally {
            _flowCts.Dispose();
            _flowCts = null;
        }
    }

    private void DisposeFlowCts() {
        CancelFlowCts();
    }
}