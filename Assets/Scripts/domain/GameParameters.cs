using UnityEngine;

public class GameParameters : MonoBehaviour {
    public int numLetters { get; set; }
    public int numSeconds { get; set; }
    public string language { get; set; }
    public string gameMode { get; set; }
    public string userName { get; private set; }
    public bool isTimed { get; set; }

    public bool isGameOfTheDay { get; set; }
    public int numRackLetters { get; set; }

    public int minimumLetters { get; set; }
    public int dealerSeed { get; set; }
    public int botLevel { get; set; }
    public bool isBot { get; set; }
    public bool isHumanOpponent { get; set; }


    public void Initialize() {
        userName = Settings.GetUserName();
        language = MyPrefs.PREFS_LANG_EN;
        numRackLetters = MyPrefs.DEFAULT_NUM_RACK_LETTERS;
        numSeconds = 0;
        numLetters = 0;
        dealerSeed = 0;
        isTimed = false;
        isGameOfTheDay = false;
        isBot = false;
        isHumanOpponent = false;

        //gameMode = ""; don't init gameMode, need it for same game replay
    }

    public override string ToString() {
        return
            $"{base.ToString()}, {nameof(dealerSeed)}: {dealerSeed}, {nameof(botLevel)}: {botLevel}, {nameof(isBot)}: {isBot},{nameof(isHumanOpponent)}: {isHumanOpponent}, {nameof(numLetters)}: {numLetters}, {nameof(numSeconds)}: {numSeconds}, {nameof(language)}: {language}, {nameof(gameMode)}: {gameMode}, {nameof(isTimed)}: {isTimed}, {nameof(isGameOfTheDay)}: {isGameOfTheDay},  {nameof(numRackLetters)}: {numRackLetters}, {nameof(minimumLetters)}: {minimumLetters}";
    }
}