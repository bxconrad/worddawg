using TMPro;
using UnityEngine;
using UnityEngine.UI;

// note: there are three different tile prefabs probably because i didn't know what i was doing
public abstract class BaseTile : MonoBehaviour {
    // had to do this field as serializedField
    [SerializeField] private CanvasGroup canvasGroup;

    private Image image;
    private Color originalColor;
    public State state;
    private TextMeshProUGUI text;
    private Button button { get; set; }
    public string letter { get; private set; }
    public BTile originTile { get; private set; }
    public string originId { get; private set; }
    public int originLoc { get; private set; }

    protected virtual void Awake() {
        text = GetComponentInChildren<TextMeshProUGUI>();
        image = GetComponent<Image>();
        originalColor = image.color;
        button = GetComponentInChildren<Button>();
    }

    // using canvasGroup as setting button.interactable changed the color
    public void SetInteractable(bool isInteractable) {
        canvasGroup.blocksRaycasts = isInteractable;
    }

    public bool IsSelected() {
        return state != null && State.SELECTED.Equals(state.name);
    }

    public bool IsUnselected() {
        return state != null && State.UNSELECTED.Equals(state.name);
    }


    public void SetState(State state) {
        // print("~BaseTile.SetState  " + BaseTile.State.name + "\n");
        this.state = state;
        image.color = State.UNSELECTED.Equals(state.name) ? originalColor : state.fillColor;
    }

    public void SetOriginTile(BTile tile) {
        originTile = tile;
    }

    public BTile GetOriginTile() {
        return originTile;
    }

    public void SetLetter(string inLetter) {
        //print("~BaseTile.SetLetter  inLetter {" + inLetter + "}\n");
        letter = inLetter.ToUpper();
        // quLogic this handles how QU and LL appear. It does not affect validation or how it appears in word list
        if ("#".Equals(letter))
            text.text = "Qu";
        else if ("*".Equals(letter))
            text.text = "LL";
        else
            text.text = letter;

        RemoveAllListeners();
        if (!string.IsNullOrEmpty(inLetter)) // can happen at end of game
            button.onClick.AddListener(() => OnButtonClick(inLetter));
    }

    public void RemoveAllListeners() {
        button.onClick.RemoveAllListeners();
    }

    protected abstract void OnButtonClick(string buttonString);

    public class State {
        public static readonly string SELECTED = "SELECTED";
        public static readonly string UNSELECTED = "UNSELECTED";

        public static readonly State unselectedState = new(Color.blue, UNSELECTED);
        public static readonly State selectedState = new(Color.gray, SELECTED);


        public Color fillColor;

        private State(Color fillColor, string name) {
            this.fillColor = fillColor;
            this.name = name;
        }

        public string name { get; set; }
    }
}