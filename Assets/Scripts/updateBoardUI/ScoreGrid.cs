using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreGrid : MonoBehaviour {
    [SerializeField] public TMP_Text userName;
    [SerializeField] public TMP_Text totalScore;
    [SerializeField] public Image image;

    public void Initialize() {
        userName.text = "";
        totalScore.text = "";
    }

    public void DisplayActiveTurn() {
        image.color = Color.white;
        userName.color = Color.black;
        userName.fontStyle = FontStyles.Bold;
        totalScore.color = Color.black;
        totalScore.fontStyle = FontStyles.Bold;
    }

    public void DisplayInactiveTurn() {
        var myColor = new Color(.5f, .5f, .5f, 1.0f);
        image.color = Color.black;
        userName.color = myColor; // Color.tan;
        userName.fontStyle = FontStyles.Normal;

        totalScore.color = Color.white; //
        totalScore.fontStyle = FontStyles.Normal;
    }
}