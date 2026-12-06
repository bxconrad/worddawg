using EasyUI.Toast;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UpdateBoardTwo : UpdateBoardAbstract {
    private int localPlayerNumber;
    protected string opponentName { get; set; }


    protected override void NewGameInitializePlayers() {
        localPlayerNumber = NetworkManager.Singleton.IsHost ? 0 : 1;
        UpdateButtonsInteractable(true);
        ActivatePanels(true);
        print($"~UpdateBoardTwo.Start NewGameInitializePlayers scoreGrid1 -{scoreGrid1}- scoreGrid2 -{scoreGrid2}-\n");
        GetPlayerOrder();
        var msg = players[0].name + " goes first. Then it's your turn " + players[1].name;
        Toast.Show(msg, 15f, Color.magenta, GameHelper.GetToastPosition());
    }

    protected virtual void GetPlayerOrder() {
        var player1 = new Player(GetOpponentName(), wordGrid1, scoreGrid1);
        var player2 = new Player(gameParameters.userName, wordGrid2, scoreGrid2);
        player1.isLocal = false;
        player2.isLocal = true;
        players = new[] { player1, player2 };
    }

    protected string GetOpponentName() {
        print($"~UpdateBoardTwo.Start GetOpponentName {opponentName}\n");
        return opponentName;
    }


    protected override void NextTurn() {
        print($"~UpdateBoardTwo.NextTurn turnNumber {turnNumber}\n");
        if (isEndGame) return;
        turnNumber++;
        currentPlayerNumber = turnNumber % 2;
        currentPlayer = players[currentPlayerNumber];
        OtherPlayer().HighlightScoreGrid(false);
        currentPlayer.HighlightScoreGrid(true);
        SetComponentsInteractable(localPlayerNumber == currentPlayerNumber);
        print(
            $"~UpdateBoardTwo.NextTurn turnNumber {turnNumber} currentPlayerNumber {currentPlayerNumber} currentPlayer.nam {currentPlayer.name} localPlayerNumber {localPlayerNumber} \n");
    }

    protected void SetComponentsInteractable(bool isInteractable) {
        UpdateButtonsInteractable(isInteractable);
        betterRack.SetInteractable(isInteractable);
        inputWord.SetInteractable(isInteractable);
        wordGrid1.SetInteractable(isInteractable);
        wordGrid2.SetInteractable(isInteractable);
        serviceLocator.headerPanelCanvasGroup.alpha = isInteractable ? 1 : (float).5;
    }

    protected virtual void UpdateButtonsInteractable(bool isInteractable) {
        print($"~UpdateBoardTwo.UpdateButtonsInteractable  isInteractable {isInteractable}\n");
        var buttons = updateButtons.GetComponentsInChildren<Button>();
        foreach (var button in buttons) {
            //print($"~UpdateBoardTwo.UpdateButtonsInteractable  button {button}\n");
            button.interactable = isInteractable;
        }
    }
}