using UnityEngine;

public class UpdateBoardFactory : MonoBehaviour {
    [SerializeField] private UpdateBoardSolo _soloBoard;
    [SerializeField] private UpdateBoardHosted _hostedBoard;
    [SerializeField] private UpdateBoardBot _botBoard;

    private UpdateBoardAbstract _activeBoard;

    private void Awake() {
        print("~UpdateBoardFactory.Awake\n");
        // Optional fallback if not assigned in Inspector
        if (_soloBoard == null) _soloBoard = GetComponent<UpdateBoardSolo>();
        if (_hostedBoard == null) _hostedBoard = GetComponent<UpdateBoardHosted>();
        if (_botBoard == null) _botBoard = GetComponent<UpdateBoardBot>();
        DisplayUpdateBoardEntities();

        SetAllBoardsEnabled(false);
    }

    private void DisplayUpdateBoardEntities() {
        print(
            $"~UpdateBoardFactory.DisplayUpdateBoardEntities _hostedBoard GetType {_soloBoard.GetType()} GetEntityId {_soloBoard.GetEntityId()}\n");
        print(
            $"~UpdateBoardFactory.DisplayUpdateBoardEntities _hostedBoard GetType {_hostedBoard.GetType()} GetEntityId {_hostedBoard.GetEntityId()}\n");
        print(
            $"~UpdateBoardFactory.DisplayUpdateBoardEntities _botBoard GetType {_botBoard.GetType()} GetEntityId {_botBoard.GetEntityId()}\n");
    }

    public UpdateBoardAbstract SelectBoardForCurrentMode(GameParameters gameParameters) {
        print($"~UpdateBoardFactory.SelectBoardForCurrentMode {gameParameters}\n");
        //DisplayUpdateBoardEntities();
        var nextBoard = ResolveBoard(gameParameters);

        // Disable all boards first (or any board that isn't the selected one)
        if (_soloBoard != null) _soloBoard.enabled = _soloBoard == nextBoard;
        if (_hostedBoard != null) _hostedBoard.enabled = _hostedBoard == nextBoard;
        if (_botBoard != null) _botBoard.enabled = _botBoard == nextBoard;

        _activeBoard = nextBoard;
        ServiceLocator.instance.updateBoard = _activeBoard;
        print(
            $"~UpdateBoardFactory.SelectBoardForCurrentMode GetType {_activeBoard.GetType()} GetEntityId {_activeBoard.GetEntityId()}\n");
        return _activeBoard;
    }

    private UpdateBoardAbstract ResolveBoard(GameParameters gameParameters) {
        print("~UpdateBoardFactory.ResolveBoard\n");
        UpdateBoardAbstract board = _soloBoard;
        if (Stats.PREFS_ST_MODE_HOSTED.Equals(gameParameters.gameMode)) {
            board = _hostedBoard;
        }
        if (gameParameters.isBot) {
            board = _botBoard;
        }
        print($"~UpdateBoardFactory.ResolveBoard GetType {board.GetType()}  GetEntityId {board.GetEntityId()}\n");
        return board;
    }

    private void SetAllBoardsEnabled(bool isEnabled) {
        print($"~UpdateBoardFactory.SetAllBoardsEnabled {isEnabled}\n");
        if (_soloBoard != null) _soloBoard.enabled = isEnabled;
        if (_hostedBoard != null) _hostedBoard.enabled = isEnabled;
        if (_botBoard != null) _botBoard.enabled = isEnabled;
    }
}