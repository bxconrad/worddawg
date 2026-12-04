using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StandardPopup : MonoBehaviour {
    [Header("UI References")] [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button exitButton;


    private void Awake() {
        print("~StandardPopup.Awake\n");
        // Automatically hide on start
        // exitButton.onClick.AddListener(HidePopup);
        HidePopup();
    }

    private void OnDestroy() {
        // exitButton.onClick.RemoveListener(HidePopup);
    }

    // Now it only takes the message argument! It uses its own CanvasGroup automatically.
    public void ShowPopup(string message) {
        print($"~StandardPopup.ShowPopup {message}\n");
        if (messageText != null) {
            messageText.text = message;
        }

        if (canvasGroup != null) {
            CanvasGroupHandler.ActivateCanvasGroup(canvasGroup);
        }
    }

    // No arguments needed here either
    public void HidePopup() {
        print("~StandardPopup.HidePopup\n");
        if (canvasGroup != null) {
            CanvasGroupHandler.InactivateCanvasGroup(canvasGroup);
        }
    }
}