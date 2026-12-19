using System.Collections;
using System.Collections.Generic;
using bot;
using UnityEngine;

public class UpdateBoardBot : UpdateBoardTwo {
    private BrucesBotAbstract brucesBot;

    protected override void NewGameInitializePlayers() {
        // var botDictionaryTrie = DictionaryManager.instance.GetDictionaryForBot();
        // brucesBot = BotFactory.Create(gameParameters.botLevel, botDictionaryTrie, scoreCalculator);
        // var botDictionaryTrie = DictionaryManager.instance.GetDictionaryForBot();
        // brucesBot = BotFactory.Create(gameParameters.botLevel, botDictionaryTrie, scoreCalculator);
        brucesBot = BotFactory.Create(gameParameters.botLevel, scoreCalculator);
        opponentName = MyPrefs.BOT_NAMES[gameParameters.botLevel];

        base.NewGameInitializePlayers();
        players[0].isBot = true;
        players[0].isLocal = false;
    }

    protected override void NextTurn() {
        // bcdo **** needs to wait for deal
        base.NextTurn();
        if (GetCurrentPlayer().isBot) {
            CallPlayerBot();
        }
    }

    private void CallPlayerBot() {
        print($"~UpdateBoardBot.CallPlayerBot begin brucesBot {brucesBot}\n");
        var words = new List<Word>();
        foreach (var player in players) {
            words.AddRange(player.wordGrid.FindWordObjects());
        }

        var bestResultMatch = brucesBot.FindBestestWord(words, betterRack.rackLetters);
        print($"~~~UpdateBoardBot.CallPlayerBot bestResultMatch {bestResultMatch}\n");

        print("~UpdateBoardBot.CallPlayerBot \n");
        if (!string.IsNullOrEmpty(bestResultMatch.GeneratedWord)) {
            AutomateWordEntry(bestResultMatch.SourceObject, bestResultMatch.GeneratedWord);
        }
        else {
            print($"~UpdateBoardBot.CallPlayerBot  No word Found. Rack {betterRack.rackLetters} call ReplaceRack \n");
            BeginReplaceRackEvent();
            //  AutomatedReplaceRack(3.0f);
        }

        print("~UpdateBoardBot.CallPlayerBot\n");
    }


    protected void AutomatedReplaceRack(float time) {
        print("~UpdateBoardTwo.AutomatedReplaceRack\n");
        StartCoroutine(AutomatedReplaceRackCoroutine(time));
    }

    private IEnumerator AutomatedReplaceRackCoroutine(float time) {
        print("~UpdateBoardTwo.AutomatedReplaceRackCoroutine\n");
        yield return new WaitForSeconds(time);
        BeginReplaceRackEvent();
    }

    protected void AutomateWordEntry(Word word, string contents) {
        print("~UpdateBoardTwo.AutomateWordEntry\n");
        StartCoroutine(AutomateWordEntryCoroutine(word, contents));
    }

    private IEnumerator AutomateWordEntryCoroutine(Word word, string contents) {
        print($"~UpdateBoardTwo.AutomateWordEntryCoroutine yield turnNumber {turnNumber}\n");
        SetComponentsInteractable(false);

        yield return new WaitForSeconds(3.5f);
        if (word != null) {
            // bcdo should never be null
            print($"~UpdateBoardTwo.AutomateWordEntryCoroutine rackLetters {betterRack.rackLetters} \n");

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