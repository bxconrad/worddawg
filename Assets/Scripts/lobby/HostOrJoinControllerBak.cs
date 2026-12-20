using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class HostOrJoinControllerBak : MonoBehaviour {
    [SerializeField] private WordDawgSessionManager sessionManager;
    [SerializeField] private EndGameHandler endGameHandler;
    [SerializeField] private StandardPopup standardPopup;
    [SerializeField] private Button exitButton;

    private int _flowId;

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


    private void OnExitButtonClicked() {
        print("~HostOrJoinController.HandleExitClicked\n");
        CancelAndLeaveSession();
    }

    public async void OnHostOrJoinButtonClicked() {
        print("~HostOrJoinController.OnHostOrJoinButtonClicked\n");

        var myId = ++_flowId;

        SetStatusText("Searching for open game...");
        await Task.Delay(800);
        if (myId != _flowId) return;

        try {
            var successfullyJoined = await sessionManager.JoinSessionByNameAsync("");
            if (myId != _flowId) return;

            if (successfullyJoined) {
                SetStatusText("Match found! Joining game...");
                await Task.Delay(800);
                if (myId != _flowId) return;

                // Keep the session active—we're entering the game
                if (standardPopup != null) standardPopup.HidePopup();
                return;
            }

            SetStatusText("No open game found.");
            await Task.Delay(1000);
            if (myId != _flowId) return;

            SetStatusText("Initiating a game...");
            var successfullyHosted = await sessionManager.CreateSessionAsync("WordDawg");
            if (myId != _flowId) return;

            await Task.Delay(800);
            if (myId != _flowId) return;

            if (successfullyHosted != null) {
                SetStatusText("Waiting for the player to join...");
            }
            else {
                SetStatusText("Failed to initiate game.");
                await Task.Delay(1500);
                if (myId != _flowId) return;

                if (standardPopup != null) standardPopup.HidePopup();
            }
        }
        catch (Exception e) {
            if (myId != _flowId) return;

            Debug.LogError($"~HostOrJoin Error during flow: {e}");
            SetStatusText("An error occurred.");
            await Task.Delay(1500);
            if (myId != _flowId) return;

            if (standardPopup != null) standardPopup.HidePopup();
        }
    }

    private void SetStatusText(string message) {
        if (standardPopup != null) {
            standardPopup.ShowPopup(message);
        }
    }

    /// <summary>
    ///     Call this when the player clicks the "X" exit button to cancel hosting/searching.
    ///     Leaves any active session so empty rooms aren't left hanging.
    /// </summary>
    public async void CancelAndLeaveSession() {
        _flowId++;
        print("~HostOrJoinController.CancelAndLeaveSession\n");

        if (standardPopup != null) {
            standardPopup.HidePopup();
        }

        if (sessionManager != null) {
            await sessionManager.LeaveSessionAsync();
        }
    }

    /// <summary>
    ///     Call this when Player 2 connects and the match is starting.
    ///     Hides the popup while keeping the session active for gameplay.
    /// </summary>
    public void ClosePopupForGameStart() {
        _flowId++;

        if (standardPopup != null) {
            standardPopup.HidePopup();
        }
    }
}