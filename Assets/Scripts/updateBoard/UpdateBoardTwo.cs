using EasyUI.Toast;
using Unity.Netcode;
using UnityEngine;

public class UpdateBoardTwo : UpdateBoardAbstract {
    // private int localPlayerNumber;
    protected string opponentName { get; set; }


    protected override void NewGameInitializePlayers() {
        UpdateButtonsInteractable(true);
        ActivatePanels(true);
        print($"~UpdateBoardTwo.Start NewGameInitializePlayers scoreGrid1 -{scoreGrid1}- scoreGrid2 -{scoreGrid2}-\n");
        GetPlayerOrder();
        var msg = players[0].name + " goes first. Then it's your turn " + players[1].name;
        Toast.Show(msg, 15f, Color.magenta, GameHelper.GetToastPosition());
    }

    protected virtual void GetPlayerOrder() {
        var player1 = new Player(GetOpponentName(), wordGrid1, scoreGrid1, 1);
        var player2 = new Player(gameParameters.userName, wordGrid2, scoreGrid2, 2);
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
        // currentPlayerNumber = turnNumber % 2;
        // currentPlayer = players[currentPlayerNumber];
        var localPlayerNumber = NetworkManager.Singleton.IsHost ? 0 : 1;
        GetOtherPlayer().HighlightScoreGrid(false);
        GetCurrentPlayer().HighlightScoreGrid(true);
        //var isLocalPlayer = localPlayerNumber == GetCurrentPlayer().number;
        SetComponentsInteractable(GetCurrentPlayer().isLocal);
        print(
            $"~UpdateBoardTwo.NextTurn turnNumber {turnNumber}  currentPlayer {GetCurrentPlayer()}\n");
    }

    protected void SetComponentsInteractable(bool isInteractable) {
        UpdateButtonsInteractable(isInteractable);
        betterRack.SetInteractable(isInteractable);
        inputWord.SetInteractable(isInteractable);
        wordGrid1.SetInteractable(isInteractable);
        wordGrid2.SetInteractable(isInteractable);
        serviceLocator.headerPanelCanvasGroup.alpha = isInteractable ? 1 : (float).1;
        //serviceLocator.updateBoardCanvasGroup.alpha = isInteractable ? 1 : (float).1;
    }
}