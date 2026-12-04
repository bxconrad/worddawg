using System;
using EasyUI.Toast;
using UnityEngine;
using UnityEngine.UI;

public abstract class UpdateBoardAbstract : MonoBehaviour {
    [SerializeField] protected ServiceLocator serviceLocator;

    protected BetterRack betterRack;
    protected Player currentPlayer;
    protected int currentPlayerNumber;
    private Dealer dealer;
    protected DictionaryManager dictionaryManager;
    private GameObject dummyPanel;
    protected GameParameters gameParameters;
    protected InputWord inputWord;
    protected bool isEndGame;
    private GameObject logoImage2;
    protected Player[] players;
    private UpdateBoardButtonHandler replaceRackButton;
    protected string saveLanguage = "";
    protected ScoreCalculator scoreCalculator;
    protected ScoreGrid scoreGrid1;
    protected ScoreGrid scoreGrid2;
    private GameObject scorePanel;
    protected SelectedWord selectedWord;
    private GameObject selectedWordGo;
    private GameObject timeScorePanel;
    private ToastMaster toastMaster;
    private TransformShaker transformShaker;
    protected int turnNumber;
    protected GameObject updateButtons;
    private ValidatorManager validatorManager;
    protected WordGrid wordGrid1;
    protected WordGrid wordGrid2;
    private GameObject wordGridScrollPanel2;

    protected void Awake() {
        Debug.Log("~UpdateBoardAbstract.Awake");
        //  InitializeVariables(); //bcdo may be dangerous if servicelocator not init. better in start
    }


    protected virtual void OnEnable() {
        Debug.Log($"~UpdateBoardAbstract.OnEnable  {GetType()}");
        EventManager.Instance.OnSubmitWord += OnUpdateWordEvent;
        EventManager.Instance.OnReplaceRack += OnReplaceRackEvent;
    }

    protected virtual void OnDisable() {
        Debug.Log($"~UpdateBoardAbstract.OnDisable  {GetType()}");
        EventManager.Instance.OnSubmitWord -= OnUpdateWordEvent;
        EventManager.Instance.OnReplaceRack -= OnReplaceRackEvent;
    }


    protected abstract void NewGameInitializePlayers();
    protected abstract void NextTurn();

    // --- new game initialization ---
    protected void InitializeVariables() {
        print($"~UpdateBoardAbstract.InitializeVariables   {GetType()} {serviceLocator}\n");
        serviceLocator = ServiceLocator.instance;
        inputWord = serviceLocator.inputWord;

        selectedWord = serviceLocator.selectedWord;
        selectedWordGo = selectedWord.gameObject;
        betterRack = GetComponentInChildren<BetterRack>();

        dealer = serviceLocator.dealer;
        gameParameters = serviceLocator.gameParameters;
        transformShaker = serviceLocator.transformShaker;
        toastMaster = serviceLocator.toastMaster;

        dummyPanel = serviceLocator.dummyPanel;
        logoImage2 = serviceLocator.logoImage2;
        replaceRackButton = serviceLocator.replaceRackButton;
        scorePanel = serviceLocator.scorePanel;
        updateButtons = serviceLocator.updateButtons;
        scoreGrid1 = serviceLocator.scoreGrid1;
        timeScorePanel = serviceLocator.timeScorePanel;
        wordGrid1 = serviceLocator.wordGrid1;
        wordGrid2 = serviceLocator.wordGrid2;
        wordGridScrollPanel2 = serviceLocator.wordGridScrollPanel2;
        scoreGrid2 = serviceLocator.scoreGrid2;
        dictionaryManager = serviceLocator.dictionaryManager;
        validatorManager = new ValidatorManager();
        scoreCalculator = new ScoreCalculator(gameParameters);
        print($"~UpdateBoardAbstract.InitializeVariables end gameParameters {gameParameters} \n");
    }


    public virtual void NewGame() {
        print(
            $"~*UpdateBoardAbstract.NewGame gameParameters GetType {GetType()} GetEntityId  {GetEntityId()} enabled {enabled} {gameParameters}- \n");
        InitializeVariables();
        isEndGame = false;
        NewGameBuildDictionaries();
        NewGameInitializePlayers();
        InitializeComponents();
        currentPlayer = players[0]; // nove to nginitplayers...may not be needed
        currentPlayer.HighlightScoreGrid(true); // move to initcomponents or initplayers
        toastMaster.UpdateScoreText(currentPlayer); // move to initcomponents

        turnNumber = 1;
        print("~UpdateBoardAbstract.NewGame call TriggerOnDeal");
        EventManager.Instance.TriggerOnDeal("");
        // need letters before bot can go. Possible for bot not to have letters depending on timing
        NextTurn();
    }

    private void InitializeComponents() {
        selectedWord.Initialize();
        wordGrid1.Initialize();
        inputWord.Initialize();
        dealer.Initialize();
        replaceRackButton.Initialize();
    }

    protected void ActivatePanels(bool isTwoPlayer) {
        print($"~UpdateBoardAbstract.ActivatePanels {isTwoPlayer}\n");
        scoreGrid2.gameObject.SetActive(isTwoPlayer);
        wordGridScrollPanel2.SetActive(isTwoPlayer);
        scorePanel.SetActive(isTwoPlayer);
        logoImage2.SetActive(isTwoPlayer);
        timeScorePanel.SetActive(!isTwoPlayer);
        // for one player wordGrid is two/both columns. For two player, each has own/1 column
        wordGrid1.UpdateGridLayoutConstraint(isTwoPlayer ? 1 : 2);
        selectedWordGo.SetActive(false);
        dummyPanel.SetActive(true);
        CanvasGroupHandler.instance.FadeIn(serviceLocator.updateBoardCanvasGroup);
//        serviceLocator.updateBoardCanvasGroup.alpha = 1;
    }

    //  need to reload dictionary at startup or when botLevel or language has changed 
    protected virtual void NewGameBuildDictionaries() {
        print($"~UpdateBoardAbstract.NewGameBuildDictionaries gameParameters -{gameParameters}- \n");
        if (gameParameters.language.Equals(saveLanguage)) {
            //  return; bcdo broke on host
        }

        saveLanguage = gameParameters.language;
        validatorManager.trieDictionary = dictionaryManager.BuildDictionary(gameParameters);
        scoreCalculator.dogBonusWords = dictionaryManager.BuildDictionaryDogWords();
    }


    // --- Submit update logic ---

    // Begin submit processing and validation
    public void SubmitInputWordButton() {
        print($"~UpdateBoardAbstract.SubmitInputWordButton {currentPlayer} inputWord {inputWord} \n");
        Toast.Dismiss();

        var validationResult = validatorManager.ValidateInputWord(selectedWord, betterRack, inputWord.GetWord());
        if ("TRUE".Equals(validationResult)) {
            UpdateBoardForValidSubmit(inputWord.GetWord());
        }
        else {
            Toast.Show(validationResult, 2f, Color.red, GameHelper.GetToastPosition());
            transformShaker.BeginShake(inputWord.transform);
        }
    }

    // Major submit processing for valid submit. Called from Submit button
    protected void UpdateBoardForValidSubmit(string newWordString) {
        print($"~~UpdateBoardAbstract.UpdateBoardForValidSubmit newWordString  {newWordString} \n");
        // if selectedWord is not active it is a new word, else we are modifying
        var word = selectedWord.gameObject.activeInHierarchy ? selectedWord.GetWordObject() : null;
        var originalWordString = "";
        if (word == null) {
            word = new Word(newWordString, currentPlayer, DateTime.Now);
        }
        else {
            originalWordString = word.contents;
        }
        var wordId = word.wordId;
        betterRack.RemoveSelectedLetters();
        print($"~UpdateBoardAbstract.UpdateBoardForValidSubmit trigger event  {word} \n");
        EventManager.Instance.TriggerOnSubmitWord(newWordString, originalWordString, wordId, betterRack.GetWord());
    }

    private void OnUpdateWordEvent(object sender, EventManager.SubmitWordEventArgs e) {
        print($"~UpdateBoardAbstract.OnUpdateWordEvent contents {e.contents} wordId {e.wordId}");
        var word = UpdateWordOnValidSubmitEvent(e.contents, e.previousContents, new DateTime(e.wordId));
        // Update the display after submit
        UpdateAfterSubmit(word);
        NextTurn();

        print("~UpdateBoardAbstract.OnUpdateWordEvent call TriggerOnDealRpc ");
        EventManager.Instance.TriggerOnDeal(e.rackWord); //bcdo move to UpdateAfterSubmit or nextturn?
        print("~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent \n");
    }


    private Word UpdateWordOnValidSubmitEvent(string newWordString, string originalWordString, DateTime wordId) {
        print(
            $"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent newWordString {newWordString} originalWordString {originalWordString} wordId {wordId}   \n");
        // duplicate the word that was sent in the event with the same id
        var word = new Word(newWordString, originalWordString, currentPlayer, wordId);
        // if we find this word already in players wordGrid, isSamePlayer will be true
        //bcdo refactor to method. always return true for solo player
        var isSamePlayer = currentPlayer.wordGrid.FindDisplayButtonForWordObjectById(word) != null;
        var score = scoreCalculator.CalculateWordScore(originalWordString, newWordString, !isSamePlayer,
            currentPlayer.isBot);
        word.score = score;
        // For new word, add to player and its wordGrid
        if (string.IsNullOrEmpty(originalWordString)) {
            print($"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent new word {word}\n");
            currentPlayer.AddNewWord(word);
            currentPlayer.wordGrid.InstantiateDisplayButton(word);
        }
        // For Solo play, isSamePlayer will always be true so it will never be a steal
        else if (isSamePlayer) {
            // Player modified own word, Update the word for the current player
            print($"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent  same player, update existing word  {word} \n");
            currentPlayer.UpdateExistingWord(word, newWordString, score);
            currentPlayer.wordGrid.UpdateDisplayButton(word);
        }
        else {
            // It's a steal! Add word to current player and remove from other player
            print($"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent  STEAL!!!  {word}\n");
            currentPlayer.UpdateExistingWord(word, newWordString, score);
            currentPlayer.wordGrid.InstantiateDisplayButton(word);
            OtherPlayer().wordGrid.DestroyDisplayButtonForWordObject(word);
        }
        return word;
    }

    // complete submit processing
    private void UpdateAfterSubmit(Word word) {
        print($"~UpdateBoardAbstract.UpdateAfterSubmit word {word}\n");
        selectedWord.gameObject.SetActive(false);
        dummyPanel.SetActive(true);
        toastMaster.UpdateScoreText(currentPlayer);
        currentPlayer.UpdateScoreGrid();
        currentPlayer.currentWord.isDogBonusWord =
            scoreCalculator.CalculateDogBonusWord(word.contents); // repeat for bot for toast message
        toastMaster.ShowToastMessage(currentPlayer);

        // this makes list scroll to top and appear correctly. bcdo move to wordGrid
        var scrollRect = currentPlayer.wordGrid.GetComponentInParent<ScrollRect>();
        print($"~UpdateBoardAbstract.UpdateAfterSubmit scrollRect {scrollRect}\n");
        if (scrollRect != null) {
            scrollRect.verticalNormalizedPosition = 1.0f; //bcdo hi null
        }
        else {
            print("~UpdateBoardAbstract.UpdateAfterSubmit ERROR scrollRect is null\n");
        }
        ClearInputWord();
        RemoveSelectedWord();

        print($"~UpdateBoardAbstract.UpdateAfterSubmit betterRack {betterRack}\n");
    }

    // --- other non-submit logic ----

    public void BeginReplaceRackEvent() {
        print($"~UpdateBoardAbstract.BeginReplaceRackEvent {replaceRackButton.IsNearEndGame}\n");
        EventManager.Instance.TriggerOnReplaceRack();
    }

    // replaceRack ...

    private void OnReplaceRackEvent(object sender, EventArgs e) {
        print($"~UpdateBoardAbstract.OnReplaceRackEvent {replaceRackButton.IsNearEndGame}\n");
        var points = -50;
        currentPlayer.UpdateScoreForReplaceRack(points);
        toastMaster.UpdateScoreText(currentPlayer);
        print($"~UpdateBoardAbstract.OnReplaceRackEvent   currentPlayer {currentPlayer}\n");

        ClearInputWord();
        var msg =
            $"{currentPlayer.name} could not make a word and has replaced the rack. There is a penalty of 50 points and loss of turn.";
        Toast.Show(msg, 8f, Color.red, GameHelper.GetToastPosition());
        // will call triggerOnDeal
        EventManager.Instance.TriggerOnDeal(""); // move to nextTurn?
        NextTurn();
    }

    // onButtonClick callback from wordGrid1
    // We have selected an existing word. Put it in SelectedWord display.
    public void LoadSelectedWord(Word wordObject) {
        print("~UpdateBoardAbstract.LoadSelectedWord begin\n");
        if (wordObject != null) {
            print($"~UpdateBoardAbstract.LoadSelectedWord  contents {wordObject.GetCurrentContents()}\n");
            dummyPanel.SetActive(false);
            selectedWord.gameObject.SetActive(true);
            selectedWord.InitializeWord(wordObject);
            // make sure all other words in wordGrids are deselected except for this one
            wordGrid1.DeselectMismatchButton(wordObject);
            wordGrid2.DeselectMismatchButton(wordObject);
            // Reset the input word to blank
            ClearInputWord();
            Toast.Dismiss();
        }
    }


    // --- Misc Resetting and reinitialization ---
    private void RemoveSelectedWord() {
        selectedWord.InitializeTiles(string.Empty);
        selectedWordGo.SetActive(false);
        dummyPanel.SetActive(true);
    }

    public void EndGame() {
        isEndGame = true;
        print($"~UpdateBoardAbstract.EndGame {betterRack.GetWord()} \n");
    }

    public void ClearInputWord() {
        print($"~UpdateBoardAbstract.ClearInputWordButton betterRack {betterRack}\n");
        inputWord.Initialize();
        selectedWord.ResetStateUnselected();
        betterRack.ResetStateUnselected();
    }


    public void CancelUpdateButton() {
        ClearInputWord();
        print("~UpdateBoardTwo.CancelInputWordButton calling deselect \n");
        currentPlayer.wordGrid.DeselectButton();
        OtherPlayer().wordGrid.DeselectButton();
        RemoveSelectedWord();
    }

    public Player[] GetPlayers() {
        return players;
    }

    protected Player OtherPlayer() {
        var otherPlayer = players[0];
        if (currentPlayerNumber == 0) {
            //bcd can be moved to  UpdateBoardTwo
            if (gameParameters.isBot) otherPlayer = players[1];
        }
        return otherPlayer;
    }
}