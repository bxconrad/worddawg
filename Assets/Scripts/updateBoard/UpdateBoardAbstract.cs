using System;
using EasyUI.Toast;
using UnityEngine;
using UnityEngine.UI;

public abstract class UpdateBoardAbstract : MonoBehaviour {
    [SerializeField] protected ServiceLocator serviceLocator;
    protected BetterRack betterRack;
    private Dealer dealer;
    private GameObject dummyPanel;
    protected GameParameters gameParameters;
    protected InputWord inputWord;
    protected bool isEndGame;
    private GameObject logoImage2;
    protected Player[] players;
    private UpdateBoardButtonHandler replaceRackButton;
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
    private GameObject updateButtons;
    private ValidatorManager validatorManager;
    protected WordGrid wordGrid1;
    protected WordGrid wordGrid2;
    private GameObject wordGridScrollPanel2;

    protected virtual void OnEnable() {
        // print($"~UpdateBoardAbstract.OnEnable  {GetType()}");
        EventManager.Instance.OnSubmitWord += OnUpdateWordEvent;
        EventManager.Instance.OnReplaceRack += OnReplaceRackEvent;
        EventManager.Instance.OnRackChanged += OnRackChangedEvent;
    }

    protected virtual void OnDisable() {
        //print($"~UpdateBoardAbstract.OnDisable  {GetType()}");
        EventManager.Instance.OnSubmitWord -= OnUpdateWordEvent;
        EventManager.Instance.OnReplaceRack -= OnReplaceRackEvent;
        EventManager.Instance.OnRackChanged -= OnRackChangedEvent;
    }

    private void OnRackChangedEvent(object sender, EventManager.RackContentsEventArgs e) {
        print($"~UpdateBoardAbstract.OnRackChangedEvent rackLetters {e.rackLetters}");
        betterRack.UpdateRack(e.rackLetters);
        NextTurn();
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
        validatorManager = new ValidatorManager();
        scoreCalculator = new ScoreCalculator(gameParameters);
        isEndGame = false;
        print($"~UpdateBoardAbstract.InitializeVariables end gameParameters {gameParameters} \n");
    }


    public virtual void NewGame() {
        // print(
        //     $"~*UpdateBoardAbstract.NewGame gameParameters GetType {GetType()} GetEntityId  {GetEntityId()} enabled {enabled} {gameParameters}- \n");
        print($"~*~UpdateBoardAbstract.NewGame Type {GetType()} gameParameters {gameParameters}- \n");
        InitializeVariables();
        NewGameInitializePlayers();
        InitializeComponents();
        toastMaster.UpdateScoreText(GetCurrentPlayer()); // move to initcomponents

        turnNumber = 1;
        print("~UpdateBoardAbstract.NewGame call TriggerOnDeal");
        EventManager.Instance.TriggerOnDeal("");
    }

    public void StopCoroutines() {
        StopAllCoroutines();
        betterRack.StopAllCoroutines();
        transformShaker.StopAllCoroutines();
    }

    private void InitializeComponents() {
        selectedWord.Initialize();
        wordGrid1.Initialize();
        wordGrid2.Initialize();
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

        // could be not interactable from previous two player game
        betterRack.SetInteractable(true);
        inputWord.SetInteractable(true);
        wordGrid1.SetInteractable(true);
        UpdateButtonsInteractable(true);

        // CanvasGroupHandler.instance.FadeIn(serviceLocator.updateBoardCanvasGroup);
        CanvasGroupHandler.ActivateCanvasGroup(serviceLocator.updateBoardCanvasGroup);
    }

    protected void UpdateButtonsInteractable(bool isInteractable) {
        print($"~UpdateBoardTwo.UpdateButtonsInteractable  isInteractable {isInteractable}\n");
        var buttons = updateButtons.GetComponent<CanvasGroup>();
        buttons.alpha = isInteractable ? 1 : (float).3;
        buttons.interactable = isInteractable;
    }
    // --- Submit update logic ---

    // Begin submit processing and validation
    public void SubmitInputWordButton() {
        print($"~UpdateBoardAbstract.SubmitInputWordButton {GetCurrentPlayer()} inputWord {inputWord} \n");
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
            word = new Word(newWordString, GetCurrentPlayer(), DateTime.Now);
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
        //NextTurn();

        print("~UpdateBoardAbstract.OnUpdateWordEvent call TriggerOnDealRpc ");
        EventManager.Instance.TriggerOnDeal(e.rackWord); //bcdo move to UpdateAfterSubmit or nextturn?
        print("~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent \n");
    }


    private Word UpdateWordOnValidSubmitEvent(string newWordString, string originalWordString, DateTime wordId) {
        print(
            $"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent newWordString {newWordString} originalWordString {originalWordString} wordId {wordId}   \n");
        // duplicate the word that was sent in the event with the same id
        var word = new Word(newWordString, originalWordString, GetCurrentPlayer(), wordId);
        // if we find this word already in players wordGrid, isSamePlayer will be true
        //bcdo refactor to method. always return true for solo player
        var isSamePlayer = GetCurrentPlayer().wordGrid.FindDisplayButtonForWordObjectById(word) != null;
        var score = scoreCalculator.CalculateWordScore(originalWordString, newWordString, !isSamePlayer,
            GetCurrentPlayer().isBot);
        word.score = score;
        // For new word, add to player and its wordGrid
        if (string.IsNullOrEmpty(originalWordString)) {
            print($"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent new word {word}\n");
            GetCurrentPlayer().AddNewWord(word);
            GetCurrentPlayer().wordGrid.InstantiateDisplayButton(word);
        }
        // For Solo play, isSamePlayer will always be true so it will never be a steal
        else if (isSamePlayer) {
            // Player modified own word, Update the word for the current player
            print($"~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent  same player, update existing word  {word} \n");
            GetCurrentPlayer().UpdateExistingWord(word, newWordString, score);
            GetCurrentPlayer().wordGrid.UpdateDisplayButton(word);
        }
        else {
            // It's a steal! Add word to current player and remove from other player
            print(
                $"~!~UpdateBoardAbstract.UpdateWordOnValidSubmitEvent  STEAL!!!  current {GetCurrentPlayer().name} other {GetOtherPlayer().name} word  {word}\n");
            GetCurrentPlayer().UpdateExistingWord(word, newWordString, score);
            GetCurrentPlayer().wordGrid.InstantiateDisplayButton(word);
            GetOtherPlayer().wordGrid.DestroyDisplayButtonForWordObject(word);
        }
        return word;
    }

    // complete submit processing
    private void UpdateAfterSubmit(Word word) {
        print($"~UpdateBoardAbstract.UpdateAfterSubmit word {word}\n");
        selectedWord.gameObject.SetActive(false);
        dummyPanel.SetActive(true);
        toastMaster.UpdateScoreText(GetCurrentPlayer());
        GetCurrentPlayer().UpdateScoreGrid();
        GetCurrentPlayer().currentWord.isDogBonusWord =
            scoreCalculator.CalculateDogBonusWord(word.contents); // repeat for bot for toast message
        toastMaster.ShowToastMessage(GetCurrentPlayer());

        // this makes list scroll to top and appear correctly. bcdo move to wordGrid
        var scrollRect = GetCurrentPlayer().wordGrid.GetComponentInParent<ScrollRect>();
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
        GetCurrentPlayer().UpdateScoreForReplaceRack(points);
        toastMaster.UpdateScoreText(GetCurrentPlayer());
        print($"~UpdateBoardAbstract.OnReplaceRackEvent   GetCurrentPlayer() {GetCurrentPlayer()}\n");

        ClearInputWord();
        var msg =
            $"{GetCurrentPlayer().name} could not make a word and has replaced the rack. There is a penalty of 50 points and loss of turn.";
        Toast.Show(msg, 8f, Color.red, GameHelper.GetToastPosition());
        // will call triggerOnDeal
        EventManager.Instance.TriggerOnDeal(""); // move to nextTurn?
        //NextTurn();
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
        print("~UpdateBoardAbstract.ClearInputWordButton\n");
        inputWord.Initialize();
        selectedWord.ResetStateUnselected();
        betterRack.ResetStateUnselected();
    }


    public void CancelUpdateButton() {
        ClearInputWord();
        print("~UpdateBoardTwo.CancelInputWordButton calling deselect \n");
        GetCurrentPlayer().wordGrid.DeselectButton();
        GetOtherPlayer().wordGrid.DeselectButton();
        RemoveSelectedWord();
    }

    public Player[] GetPlayers() {
        return players;
    }

    protected Player GetCurrentPlayer() {
        var currentPlayerIndex = turnNumber % players.Length;
        return players[currentPlayerIndex];
    }

    protected Player GetOtherPlayer() {
        var currentPlayerIndex = (turnNumber + 1) % players.Length;
        return players[currentPlayerIndex];
    }
    // protected Player OtherPlayer() {
    //     var otherPlayer = players[0];
    //     if (currentPlayerNumber == 0) {
    //         //bcd can be moved to  UpdateBoardTwo
    //         if (gameParameters.isBot) otherPlayer = players[1];
    //     }
    //     return otherPlayer;
    // }
}