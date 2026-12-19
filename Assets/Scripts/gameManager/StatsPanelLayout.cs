using UnityEngine;

public class StatsPanelLayout : MonoBehaviour {
    [SerializeField] private GameObject leftPanel;
    [SerializeField] private GameObject rightPanel;
    [SerializeField] private GameObject endGameButtons;
    private bool isPortrait = true;

    private void Update() {
        if (Screen.height >= Screen.width && !isPortrait) {
            DisplayPortrait();
        }
        else if (Screen.height < Screen.width && isPortrait) {
            DisplayLandscape();
        }
    }

    private void DisplayPortrait() {
        print("~StatsPanelLayout.DisplayPortrait \n");
        isPortrait = true;
        // reparent helpLayout to left panel
        endGameButtons.transform.SetParent(leftPanel.transform, false);
        rightPanel.SetActive(false);
    }


    private void DisplayLandscape() {
        print("~StatsPanelLayout.DisplayLandscape w=" + Screen.width + " h=" + Screen.height + "\n");
        isPortrait = false;
        rightPanel.SetActive(true);
        // reparent helpLayout to right panel
        endGameButtons.transform.SetParent(rightPanel.transform, false);
    }
}