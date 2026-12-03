using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;

public class EndGameHandler : NetworkBehaviour {
    [SerializeField] private WordDawgSessionManager sessionManager;

    private bool _isReturningToMenu;

    public async Task StartSoloGameAsync() {
        // If currently in an active hosted session, notify the opponent first
        await NotifyOpponentAndExitAsync();

        if (sessionManager != null) {
            await sessionManager.ResetSessionStateAsync();
        }

        // Start solo game setup here
    }

    public async Task NotifyOpponentAndExitAsync() {
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.IsListening && IsSpawned) {
            // Tell the other side the hosted match is ending
            OpponentEndedMatchRpc();
            await Task.Delay(150);
        }

        if (sessionManager != null) {
            await sessionManager.ResetSessionStateAsync();
        }
    }

    // Sends to everyone except the sender (works whether called by Host or Client)
    [Rpc(SendTo.NotMe)]
    private void OpponentEndedMatchRpc() {
        // Show a toast/message that the opponent left or ended the match,
        // then clean up local state / return to menu
        _ = sessionManager != null
            ? sessionManager.ResetSessionStateAsync()
            : Task.CompletedTask;
    }

    // Called on the Host/Server when the host chooses to exit or start a solo game
    public async Task HostNotifyAndReturnToMenuAsync() {
        // trigger event here

        if (_isReturningToMenu) return;
        _isReturningToMenu = true;

        if (IsServer) {
            NotifyClientMatchEndedRpc();
            // Brief yield so the RPC is written to the transport before Shutdown()
            await Task.Delay(150);
        }

// trigger event here
        await ReturnLocalToMenuAsync();
    }

    // Called on a Client when the client chooses to exit or start a solo game
    public async Task ClientLeaveMatchAsync() {
        // call from GM button
        if (_isReturningToMenu) return;
        _isReturningToMenu = true;

        if (IsClient && !IsServer) {
            RequestHostEndMatchRpc();
        }
// trigger event here
        await ReturnLocalToMenuAsync();
    }

    [Rpc(SendTo.Server)]
    private void RequestHostEndMatchRpc() {
        if (_isReturningToMenu) return;
        _isReturningToMenu = true;

        NotifyClientMatchEndedRpc();
        _ = ReturnLocalToMenuAfterDelayAsync(150);
    }

    [Rpc(SendTo.NotServer)]
    private void NotifyClientMatchEndedRpc() {
        // Show a brief "Opponent ended the game" toast/message if desired, then return cleanly
        _ = ReturnLocalToMenuAsync();
    }

    private async Task ReturnLocalToMenuAfterDelayAsync(int delayMs) {
        await Task.Delay(delayMs);
        await ReturnLocalToMenuAsync();
    }

    private async Task ReturnLocalToMenuAsync() {
        if (sessionManager != null) {
            await sessionManager.ResetSessionStateAsync();
        }

        // Reset local match state and show main menu / lobby UI
    }
}