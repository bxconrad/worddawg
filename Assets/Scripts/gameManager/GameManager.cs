using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EasyUI.Toast;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * fix countdownTimer stuff - should be in update
 * -  fix #lettters. came from twoPlayer on onePlayer
 * - gameMgr should always show settings icon
 * -
 */
public class GameManager : MonoBehaviour {
    [Header("UI")] [SerializeField] private GameObject endGameContainer;
    [SerializeField] private GameObject prefsContainer;
    [SerializeField] private GameObject settingsContainer;
    [SerializeField] private GameObject settingsWidget;
    [SerializeField] private GameObject timeScorePanel;
    [SerializeField] private GameObject logoImage2;
    [SerializeField] private CountdownTimer countdownTimer;

    [SerializeField] private ToastMaster toastMaster;

    [SerializeField] private BetterRack betterRack;
    [SerializeField] private Stats stats;
    [SerializeField] private StatsTwoPlayer statsTwoPlayer;
    [SerializeField] private HelpDisplay helpDisplay;
    [SerializeField] private GameParameters gameParameters;
    [SerializeField] private TransformShaker transformShaker;
    [SerializeField] private LogoImage logoImage;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private TextMeshProUGUI countdownText;

    [SerializeField] private CanvasGroup lobbyCanvasGroup;
    [SerializeField] private GameObject gameManagerHorizontalLayoutGo;
    [SerializeField] private HostOrJoinController hostOrJoinController;
    [SerializeField] private GameObject updateBoardGo;
    [SerializeField] private UpdateBoardFactory updateBoardFactory;
    [SerializeField] private CanvasGroup gameManagerCanvasGroup;
    public UpdateBoardAbstract updateBoard;
    private readonly List<Image> panelImages = new();

    private UpdateBoardAbstract lastUpdateBoard;

    private string lastUpdateBoardName;
    private Type lastUpdateBoardType;


    private Player player;
    private Player player2;
    private Type updateBoardType;

    /* Will run second in Start order as defined in project properties.
     ServiceLocator runs first so UpdateBoard can get a reference to it.
     UpdateBoard runs third, before other components that want a reference to it.
     */

    public void Awake() {
        print("~GameManager.Awake \n");
        gameManagerHorizontalLayoutGo.SetActive(true);
        print("~GameManager.Awake\n");
    }

    public void Start() {
        Initialize();
        print("~GameManager.Start\n");
    }

    private void OnEnable() {
        print("~GameManager.OnEnable\n");
        EventManager.Instance.OnGameStart += OnGameStartEvent;
        EventManager.Instance.OnGameEnd += OnGameEndEvent;
        EventManager.Instance.OnRepeatGame += OnRepeatGameEvent;
    }

    private void OnDisable() {
        print("~GameManager.OnDisable\n");
        EventManager.Instance.OnGameStart -= OnGameStartEvent;
        EventManager.Instance.OnRepeatGame -= OnRepeatGameEvent;
        EventManager.Instance.OnGameEnd -= OnGameEndEvent;
    }

    public void Initialize() {
        print("~GameManager.Initialize\n");
        Toast.Dismiss();
        CanvasGroupHandler.ActivateCanvasGroup(gameManagerCanvasGroup);
        InactivateOtherCanvases();
        settingsWidget.SetActive(true);
        // end components
        countdownTimer.EndTimer();
        toastMaster.End();
        gameParameters.Initialize();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // called by a button push on the host.
    // the event is sent to both the client and the host to run OnGameStartEvent.
    // this only gets called on the host.
    public void NewHostedGame() {
        print("~GameManager.NewHostedGame \n");
        hostOrJoinController.ClosePopupForGameStart();

        EventManager.Instance.TriggerOnGameStart("hobo");
    }

    // GameManager registers to listen for OnGameStartEvent in Start()
    //    EventManager.Instance.OnGameStart += OnGameStartEvent;
    // WordDogSessionManager.NewHostedGame calls EventManager.TriggerOnGameStart
    // It invokes event OnGameStart?.Invoke(this, EventArgs.Empty);
    // This OnGameStartEvent is fired when the event is invoked
    // It runs on both the host and the client for hosted games only
    // NewGame() -> UpdateBoardHosted.NewGame which does nothing
    // UpdateBoardHosted.Start calls EventManager.TriggerOnClientStartedRpc to let host know when client starts
    // UpdateBoardHosted.OnNotifyClientStarted calls EventManager.TriggerOnHostStarted which calls base.NewGame and things actually start
    private void OnGameStartEvent(object sender, EventArgs eventArgs) {
        print($"~GameManager.OnGameStartEvent updateBoard {updateBoard} \n");
        gameParameters.Initialize();
        gameParameters.gameMode = Stats.PREFS_ST_MODE_HOSTED;
        gameParameters.numLetters = MyPrefs.DEFAULT_NUM_LETTERS_TWO_PLAYER;
        gameParameters.numLetters = 20;
        gameParameters.isHosted = true;
        NewGame();
    }


    private void NewGame() {
        print($"~GameManager.NewGame {gameParameters}\n");
        // SceneManager.LoadScene("MyWordScene");
        EndPreviousGame();
        updateBoard = updateBoardFactory.SelectBoardForCurrentMode(gameParameters);
        print(
            $"~GameManager.NewGame afterUBF  GetType {updateBoard.GetType()} GetEntityId {updateBoard.GetEntityId()} slId {ServiceLocator.instance.updateBoard.GetEntityId()}\n");
        updateBoard.NewGame();
        print(
            $"~GameManager.NewGame after updateBoard.NewGame  GetType{updateBoard.GetType()} GetEntityId {updateBoard.GetEntityId()} slId {ServiceLocator.instance.updateBoard.GetEntityId()}\n");
    }

    private void EndPreviousGame() {
        InactivateOtherCanvases();
        StopAllCoroutines();
        if (updateBoard != null) {
            updateBoard.StopCoroutines();
        }

        lobbyCanvasGroup.alpha = 0;
        UpdateTimeScorePanel(); // bcdo low, move to updateBoard

        audioSource.mute = !Settings.GetIsSound();
        CanvasGroupHandler.InactivateCanvasGroup(gameManagerCanvasGroup);
        settingsWidget.SetActive(false);
    }


    public void NewGameOfTheDay() {
        print("~GameManager.NewGameOfTheDay \n");
        gameParameters.Initialize();
        gameParameters.gameMode = Stats.PREFS_ST_MODE_GOTD;
        gameParameters.isGameOfTheDay = true;
        gameParameters.numLetters = MyPrefs.DEFAULT_NUM_LETTERS;
        gameParameters.dealerSeed = DateTime.Today.DayOfYear;

        NewGame();
    }


    public void NewUntimedGame() {
        print("~GameManager.NewUntimedGame \n");
        gameParameters.Initialize();
        gameParameters.gameMode = Stats.PREFS_ST_MODE_UNTIMED_50;
        gameParameters.isTimed = false;
        gameParameters.numLetters = gameParameters.isBot
            ? MyPrefs.DEFAULT_NUM_LETTERS_TWO_PLAYER
            : MyPrefs.DEFAULT_NUM_LETTERS;
        NewGame();
    }

    public void NewTimedGame() {
        print("~GameManager.NewTimedGame \n");
        gameParameters.Initialize();
        gameParameters.gameMode = Stats.PREFS_ST_MODE_TIMED_4;
        gameParameters.isTimed = true;
        gameParameters.numSeconds = MyPrefs.DEFAULT_DURATION * 60;
        gameParameters.numLetters = 999;

        NewGame();
    }

    public void NewCustomGamePlay() {
        print("~GameManager.NewCustomGamePlay \n");
        prefsContainer.SetActive(false);
        CanvasGroupHandler.ActivateCanvasGroup(gameManagerCanvasGroup);
        InitializeCustomGameParameters();
        NewGame();
    }


    public void NewCustomGamePrefs() {
        print("~GameManager.NewCustomGamePrefs \n");
        Toast.Dismiss();
        prefsContainer.SetActive(true);
        CanvasGroupHandler.InactivateCanvasGroup(gameManagerCanvasGroup);
    }

    public void NewBotGame(int level) {
        print($"~GameManager.NewBotGame {level} \n");
        gameParameters.Initialize();
        gameParameters.isBot = true;
        gameParameters.gameMode = Stats.PREFS_ST_MODE_UNTIMED_50;
        gameParameters.numLetters = MyPrefs.DEFAULT_NUM_LETTERS_TWO_PLAYER;
        gameParameters.isTimed = false;
        gameParameters.botLevel = level;
        NewGame();
    }


    private void InitializeCustomGameParameters() {
        print($"~GameManager.InitializeCustomGameParameters  isSound {Settings.GetIsSound()} \n");
        gameParameters.Initialize();
        gameParameters.gameMode = Stats.PREFS_ST_MODE_CUSTOM;
        gameParameters.isTimed = MyPrefs.GetIsTimer();
        gameParameters.isGameOfTheDay = MyPrefs.GetIsGOTD();
        gameParameters.dealerSeed = gameParameters.isGameOfTheDay ? DateTime.Today.DayOfYear : MyPrefs.GetDealerSeed();

        gameParameters.numSeconds = MyPrefs.GetDuration();
        gameParameters.numLetters = MyPrefs.GetNumLetters();
        gameParameters.numRackLetters = MyPrefs.GetNumRackLetters();
        gameParameters.language = MyPrefs.GetLanguage();
        gameParameters.botLevel = MyPrefs.GetBotLevel();
        gameParameters.isBot = MyPrefs.GetIsBot();
        if (gameParameters.language == null) {
            gameParameters.language = MyPrefs.PREFS_LANG_EN; //? it happens
            print(
                $"~GameManager.InitializeCustomGameParameters ?? language null set to EN {gameParameters.language}\n");
        }

        print($"~GameManager.InitializeCustomGameParameters gameParameters {gameParameters}\n");
    }


    public void OpenSettings() {
        print("~GameManager.OpenSettings \n");
        var isGameManagerActive = settingsContainer.activeSelf;
        InactivateOtherCanvases();
        settingsContainer.SetActive(!isGameManagerActive);
        gameObject.SetActive(isGameManagerActive);
        if (gameManagerCanvasGroup.alpha > 0) {
            CanvasGroupHandler.InactivateCanvasGroup(gameManagerCanvasGroup);
        }
        else {
            CanvasGroupHandler.ActivateCanvasGroup(gameManagerCanvasGroup);
        }
    }

    public void RepeatGame() {
        print("~GameManager.RepeatGame \n");
        if (Stats.PREFS_ST_MODE_HOSTED.Equals(gameParameters.gameMode))
            EventManager.Instance.TriggerOnRepeatGame();
        else if (Stats.PREFS_ST_MODE_CUSTOM.Equals(gameParameters.gameMode))
            NewCustomGamePlay();
        else if (Stats.PREFS_ST_MODE_GOTD.Equals(gameParameters.gameMode))
            NewGameOfTheDay();
        else if (Stats.PREFS_ST_MODE_TIMED_4.Equals(gameParameters.gameMode))
            NewTimedGame();
        else if (Stats.PREFS_ST_MODE_UNTIMED_50.Equals(gameParameters.gameMode))
            NewUntimedGame();
        else
            print($"~GameManager.RepeatGame Unknown gameMode {gameParameters.gameMode}");
    }


    private void UpdateTimeScorePanel() {
        countdownTimer.enabled = false;
        //bcdo move to updateBoard?
        timeScorePanel.SetActive(!gameParameters.isBot);
        if (gameParameters.isTimed) {
            print($"~GameManager.NewGame isTimed {gameParameters.isTimed}\n");
            countdownTimer.Initialize();
            countdownTimer.Startx();
            countdownTimer.gameObject.SetActive(true);
            countdownTimer.enabled = true;
            countdownText.text = "Countdown";
        }
        else {
            countdownText.text = "# Letters";
        }

        timeScorePanel.SetActive(false);
    }

    private async Task Spinit() {
        var tasks = new Task[2];
        var transforms = new[] { logoImage.transform, logoImage2.transform };
        tasks[0] = transformShaker.ABeginRandomSpins(transforms, .3f, 16);
        tasks[1] = transformShaker.ASpin(updateBoard.transform, .48f, 9, 1, true);

        await Task.WhenAll(tasks);
    }

    private void OnGameEndEvent(object sender, EventArgs eventArgs) {
        EndGame();
    }

    private void OnRepeatGameEvent(object sender, EventArgs eventArgs) {
        EventManager.Instance.TriggerOnGameStart("");
    }

    public async Task EndGame() {
        print("~GameManager.EndGame\n");
        Toast.Dismiss();
        updateBoard.EndGame();
        await Spinit();
        InactivateOtherCanvases();
        countdownTimer.EndTimer();
        toastMaster.End();

        endGameContainer.SetActive(true);
        var players = updateBoard.GetPlayers();
        if (gameParameters.isBot || gameParameters.isHosted) {
            stats.gameObject.SetActive(false);
            statsTwoPlayer.gameObject.SetActive(true);
            logoImage2.SetActive(true);
            statsTwoPlayer.UpdateStats(gameParameters.gameMode, players[1], players[0]);
        }
        else {
            statsTwoPlayer.gameObject.SetActive(false);
            stats.gameObject.SetActive(true);
            stats.UpdateStats(gameParameters.gameMode, players[0]);
        }

        print("~GameManager.EndGame complete\n");
    }

    public void ExitApplication() {
        Debug.Log("~GameManager.ExitApplication");
        // UpdateColors();
        Application.Quit();
    }

    public void OpenHowToPlayVideo() {
        Application.OpenURL("https://sites.google.com/view/worddawg/howtoplayvideo");
    }

//bcdo move to canvasManager
    private void InactivateOtherCanvases() {
        print($"~GameManager.InactivateOtherCanvases eg {endGameContainer}\n");
        timeScorePanel.SetActive(false); // may move to UpdateBoard
        logoImage2.SetActive(false);
        // set all other canvases to inactive
        ServiceLocator.instance.updateBoardCanvasGroup.alpha = 0;
        endGameContainer.SetActive(false);
        prefsContainer.SetActive(false);
        timeScorePanel.SetActive(false);
        settingsContainer.SetActive(false);
        helpDisplay.Initialize();
    }
}

// private bool UpdateBoardFactoryForNewGame() {
//     print($"~GameManager.UpdateBoardFactoryForNewGame ub {updateBoard} gp {gameParameters.gameMode}\n");
//
//     if (updateBoard != null) {
//         updateBoard.enabled = false;
//         Destroy(updateBoard);
//         updateBoard = null;
//     }
//
//     Type nextBoardType;
//     if (Stats.PREFS_ST_MODE_HOSTED.Equals(gameParameters.gameMode)) {
//         nextBoardType = typeof(UpdateBoardHosted);
//     }
//     else if (gameParameters.isBot) {
//         nextBoardType = typeof(UpdateBoardBot);
//     }
//     else {
//         nextBoardType = typeof(UpdateBoardSolo);
//     }
//
//     updateBoard = updateBoardGo.AddComponent(nextBoardType) as UpdateBoardAbstract;
//     print($"~GameManager.UpdateBoardFactoryForNewGame ub {updateBoard} nb {nextBoardType}\n");
//     ServiceLocator.instance.updateBoard = updateBoard;
//
//     if (updateBoard != null) {
//         updateBoard.NewGame();
//     }
//     return true;
// }
//
// private bool xxUpdateBoardFactoryForNewGame() {
//     print($"~GameManager.UpdateBoardFactoryForNewGame {gameParameters.gameMode}\n");
//
//     Type nextBoardType;
//     if (Stats.PREFS_ST_MODE_HOSTED.Equals(gameParameters.gameMode)) {
//         nextBoardType = typeof(UpdateBoardHosted);
//     }
//     else if (gameParameters.isBot) {
//         nextBoardType = typeof(UpdateBoardBot);
//     }
//     else {
//         nextBoardType = typeof(UpdateBoardSolo);
//     }
//
//     // If we create a new updateBoard, it will run NewGame on Awake; if not, call from here.
//     if (nextBoardType != lastUpdateBoardType) {
//         if (updateBoard != null) {
//             print($"~GameManager.UpdateBoardFactoryForNewGame destroying previous {updateBoard.GetType().Name}\n");
//             Destroy(updateBoard);
//             updateBoard = null;
//         }
//
//         lastUpdateBoardType = nextBoardType;
//         updateBoard = updateBoardGo.AddComponent(nextBoardType) as UpdateBoardAbstract;
//         ServiceLocator.instance.updateBoard = updateBoard;
//
//         print($"~GameManager.UpdateBoardFactoryForNewGame new type {nextBoardType} \n");
//         return false;
//     }
//
//     updateBoard.NewGame();
//     print($"~GameManager.UpdateBoardFactoryForNewGame same type {nextBoardType} \n");
//     return true;
// }
//
// private bool xUpdateBoardFactoryForNewGame() {
//     print($"~GameManager.UpdateBoardFactoryForNewGame {gameParameters.gameMode}\n");
//     if (Stats.PREFS_ST_MODE_HOSTED.Equals(gameParameters.gameMode)) {
//         updateBoardType = typeof(UpdateBoardHosted);
//     }
//     else if (gameParameters.isBot) {
//         updateBoardType = typeof(UpdateBoardBot);
//     }
//     else {
//         updateBoardType = typeof(UpdateBoardSolo);
//     }
//
//     // If we create a new updateBoard, it will run NewGame on Awake, If not call from here.
//     if (updateBoardType != lastUpdateBoardType) {
//         // creating new updateBoard
//         lastUpdateBoardType = updateBoardType;
//         updateBoard = updateBoardGo.AddComponent(updateBoardType) as UpdateBoardAbstract;
//         // if (lastUpdateBoardType != null) {
//         //     print($"~GameManager.UpdateBoardFactoryForNewGame  lastUpdateBoard {lastUpdateBoard}\n");
//         //     lastUpdateBoard.enabled = false;
//         //     lastUpdateBoard = null;
//         // }
//         // lastUpdateBoard = updateBoard;
//         ServiceLocator.instance.updateBoard = updateBoard;
//         print($"~GameManager.UpdateBoardFactoryForNewGame new type {updateBoardType} \n");
//         return false;
//     }
//     updateBoard.NewGame();
//     print($"~GameManager.UpdateBoardFactoryForNewGame same type {updateBoardType} \n");
//     return true;
// }