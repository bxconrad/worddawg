using System.Collections;
using System.Collections.Generic;
using bot;
using UnityEngine;

public class UpdateBoardBot : UpdateBoardTwo {
    private BrucesBotAbstract brucesBot;
    private int saveBotLevel = -1;


    protected override void NewGameInitializePlayers() {
        var botDictionaryTrie = DictionaryManager.instance.GetDictionaryForBot();
        brucesBot = BotFactory.Create(gameParameters.botLevel, botDictionaryTrie, scoreCalculator);
        opponentName = MyPrefs.BOT_NAMES[gameParameters.botLevel];

        base.NewGameInitializePlayers();
        players[0].isBot = true;
    }

    protected override void NextTurn() {
        base.NextTurn();
        if (currentPlayer.isBot) {
            CallPlayerBot();
        }
    }

    private void CallPlayerBot() {
        print($"~UpdateBoardBot.CallPlayerBot begin brucesBot {brucesBot}\n");
        var words = new List<Word>();
        foreach (var player in players) {
            words.AddRange(player.wordGrid.FindWordObjects());
        }

        var bestResultMatch = brucesBot.FindBestestWord(words, betterRack.GetWord());
        print($"~~~UpdateBoardBot.CallPlayerBot bestResultMatch {bestResultMatch}\n");

        print($"~UpdateBoardBot.CallPlayerBot betterRack {betterRack} \n");
        if (!string.IsNullOrEmpty(bestResultMatch.GeneratedWord)) {
            AutomateWordEntry(bestResultMatch.SourceObject, bestResultMatch.GeneratedWord);
        }
        else {
            print($"~UpdateBoardBot.CallPlayerBot  No word Found. Rack {betterRack.GetWord()} call ReplaceRack \n");
            BeginReplaceRackEvent();
            //  AutomatedReplaceRack(3.0f);
        }

        print($"~UpdateBoardBot.CallPlayerBot betterRack {betterRack} \n");
    }

    // protected void NewGameBuildDictionaries() {
    //     print("~UpdateBoardBot.NewGameBuildDictionaries\n");
    //     if (saveLanguage.Equals(gameParameters.language) && saveBotLevel.Equals(gameParameters.botLevel)) {
    //         //   return; //bcdo breaking 2nd time around as dictionaries are getting reset to null
    //     }
    //
    //     base.NewGameBuildDictionaries();
    //     print("~UpdateBoardBot.NewGameBuildDictionaries after base\n");
    //
    //     // if lang is same then botLevel is different. 
    //     // for now, we can assume that english is only language with multiple dictionaries.
    //     // so if language is not english , just use primary dictionary
    //     //if (gameParameters.botLevel != saveBotLevel) {//bcdo breaking 2nd time around as dictionaries are getting reset to null
    //     print("~UpdateBoardBot.NewGameBuildDictionaries newbotlevel\n");
    //     // var botDictionaryTrie = dictionaryManager.BuildDictionaryForBot(gameParameters);
    //     var botDictionaryTrie = DictionaryManager.instance.GetDictionaryForBot();
    //     brucesBot = BotFactory.Create(gameParameters.botLevel, botDictionaryTrie, scoreCalculator);
    //     saveBotLevel = gameParameters.botLevel;
    //     //  }
    // }

    protected void AutomatedReplaceRack(float time) {
        print("~UpdateBoardTwo.AutomatedReplaceRack\n");
        StartCoroutine(AutomatedReplaceRackCoroutine(time));
    }

    private IEnumerator AutomatedReplaceRackCoroutine(float time) {
        print("~UpdateBoardTwo.AutomatedReplaceRackCoroutine\n");
        yield return new WaitForSeconds(time);
        BeginReplaceRackEvent();
        NextTurn();
    }

    protected void AutomateWordEntry(Word word, string contents) {
        print("~UpdateBoardTwo.AutomateWordEntry\n");
        StartCoroutine(AutomateWordEntryCoroutine(word, contents));
    }

    private IEnumerator AutomateWordEntryCoroutine(Word word, string contents) {
        print($"~UpdateBoardTwo.AutomateWordEntryCoroutine yield turnNumber {turnNumber}\n");
        SetComponentsInteractable(false);

        yield return new WaitForSeconds(2.0f);
        if (word != null) {
            // bcdo should never be null
            print($"~UpdateBoardTwo.AutomateWordEntryCoroutine betterRack {betterRack} \n");

            LoadSelectedWord(word);
            var wordOwner = word.player;
            // Update the selected button/word in the wordGrid
            var button = wordOwner.wordGrid.FindDisplayButtonForWordObjectById(word);
            if (button == null) {
                // bcdo should never be null
                print($"~UpdateBoardTwo.AutomateWordEntryCoroutine *** Problem with owning player **** {wordOwner} \n");
            }
            else {
                button.gameObject.SetActive(true);
                button.SelectButton(); // updates color
                // this is needed so we know which button to deselect
                wordOwner.wordGrid.selectedButton = button;
            }
        }

        yield return new WaitForSeconds(1.0f);

        print("~UpdateBoardTwo.AutomateWordEntryCoroutine selectLetters \n");
        for (var i = 0; i < contents.Length; i++) {
            var letter = contents.Substring(i, 1);
            if (!selectedWord.SelectLetter(letter)) {
                betterRack.SelectLetter(letter);
            }

            inputWord.AddLetter(letter, i);
            // print($"~UpdateBoardTwo.AutomateWordEntryCoroutine selectLetter {letter} \n");
            yield return new WaitForSeconds(.75f);
        }

        yield return new WaitForSeconds(1.0f);

        UpdateBoardForValidSubmit(contents);
        SetComponentsInteractable(true);
        print($"~UpdateBoardTwo.AutomateWordEntryCoroutine betterRack {betterRack} \n");
    }
}