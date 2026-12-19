using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpdateBoardButtonHandler : MonoBehaviour {
    [SerializeField] private Button replace;
    [SerializeField] public TextMeshProUGUI text;
    public bool IsNearEndGame;
    private readonly Color32 myPurple = new(102, 45, 145, 255);
    private UpdateBoardAbstract updateBoard;

    private void OnEnable() {
        //Debug.Log("UpdateBoardButtonHandler.OnEnable");
        EventManager.Instance.OnRackChanged += OnRackChangedEvent;
    }

    private void OnDisable() {
        //Debug.Log("UpdateBoardButtonHandler.OnDisable");
        EventManager.Instance.OnRackChanged -= OnRackChangedEvent;
    }

    private void OnRackChangedEvent(object sender, EventManager.RackContentsEventArgs e) {
        print("~UpdateBoardButtonHandler.OnRackChangedEvent\n");
        if (e.isNearEnd) {
            IsNearEndGame = true;
            replace.GetComponent<Image>().color = Color.red;
            text.text = "End";
        }
    }

    public void Initialize() {
        updateBoard = ServiceLocator.instance.updateBoard;
        IsNearEndGame = false;

        replace.GetComponent<Image>().color = myPurple;
        text.text = "RACK";
        print("~UpdateBoardButtonHandler.Initialize " + text.text + "\n");
    }

    public void CancelButtonClick() {
        print("~UpdateBoardButtonHandler.CancelButtonClick ");
        updateBoard.CancelUpdateButton();
    }

    public void ReplaceButtonClick() {
        print("~UpdateBoardButtonHandler.ReplaceButtonClick ");
        updateBoard.BeginReplaceRackEvent();
    }

    public void SubmitButtonClick() {
        print("~UpdateBoardButtonHandler.SubmitButtonClick ");
        updateBoard.SubmitInputWordButton();
    }
}