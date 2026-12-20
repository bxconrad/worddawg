using EasyUI.Toast;
using UnityEngine;

public class UpdateBoardTwo : UpdateBoardAbstract {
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
        // notify local player when opponent makes a move
        if (!GetCurrentPlayer().isLocal) {
            SoundManager.Instance.PlaySound(SoundManager.SoundId.Bark);
        }
        turnNumber++;
        GetOtherPlayer().HighlightScoreGrid(false);
        GetCurrentPlayer().HighlightScoreGrid(true);
        SetComponentsInteractable(GetCurrentPlayer().isLocal);
        print(
            $"~UpdateBoardTwo.NextTurn turnNumber {turnNumber}  currentPlayer {GetCurrentPlayer()}\n");
    }

    protected void SetComponentsInteractable(bool isInteractable) {
        if (isInteractable) {
            CanvasGroupHandler.ActivateCanvasGroup(betterRack.GetComponent<CanvasGroup>());
            CanvasGroupHandler.ActivateCanvasGroup(serviceLocator.headerPanelCanvasGroup);
            CanvasGroupHandler.ActivateCanvasGroup(serviceLocator.updateButtons.GetComponent<CanvasGroup>());
            CanvasGroupHandler.ActivateCanvasGroup(wordGrid1.GetComponent<CanvasGroup>());
            CanvasGroupHandler.ActivateCanvasGroup(wordGrid2.GetComponent<CanvasGroup>());
        }
        else {
            CanvasGroupHandler.DimCanvasGroup(betterRack.GetComponent<CanvasGroup>());
            CanvasGroupHandler.DimCanvasGroup(serviceLocator.headerPanelCanvasGroup);
            CanvasGroupHandler.DimCanvasGroup(serviceLocator.updateButtons.GetComponent<CanvasGroup>());
            CanvasGroupHandler.DimCanvasGroup(wordGrid1.GetComponent<CanvasGroup>());
            CanvasGroupHandler.DimCanvasGroup(wordGrid2.GetComponent<CanvasGroup>());
        }
    }
}