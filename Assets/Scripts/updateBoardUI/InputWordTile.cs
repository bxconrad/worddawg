public class InputWordTile : BaseTile {
    private InputWord inputWord;

    protected override void Awake() {
        base.Awake();
        inputWord = GetComponentInParent<InputWord>();
        // print($"~InputWordTile.Awake {inputWord} \n");
    }

    protected override void OnButtonClick(string buttonString) {
        print("~InputWordTile.OnButtonClick \n");
        inputWord.RemoveLetter(GetOriginTile());
    }
}