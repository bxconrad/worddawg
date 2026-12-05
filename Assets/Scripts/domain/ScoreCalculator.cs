using System;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCalculator {
    private readonly GameParameters gameParameters;

    //private string[] _dogBonusWords;
    public bool isDogBonusWord;

    public ScoreCalculator(GameParameters gameParameters) {
        this.gameParameters = gameParameters;
    }

    // public string[] dogBonusWords {
    //     get => _dogBonusWords;
    //     set {
    //         _dogBonusWords = value;
    //         MonoBehaviour.print($"~ScoreCalculator.Set _dogBonusWords {_dogBonusWords} ");
    //     }
    // }


    public int CalculateWordScore(string originalWord, string newWord) {
        return CalculateWordScore(originalWord, newWord, false, false);
    }

    public int CalculateWordScore(string originalWord, string newWord, bool isSteal, bool isBot) {
        var letterScore = CalculateLetterScore(newWord);
        var multiplier = CalculateMultiplier(originalWord, newWord);

        var wordScore = Convert.ToInt32(multiplier * letterScore);
        if (CalculateDogBonusWord(newWord)) {
            // bcdo calling CalculateDogBonusWord 2x, fix
            wordScore = isBot ? wordScore + 100 : wordScore + 250;
            MonoBehaviour.print("~ScoreCalculator.CalculateWordScore CalculateDogBonusWord ");
        }

        // If entire rack is used
        if (newWord.Length - originalWord.Length >= gameParameters.numRackLetters) {
            wordScore += 100;
            MonoBehaviour.print("~ScoreCalculator.CalculateWordScore 100 bonus ");
        }
        var stealScore = 0;
        if (!IsAddedSorD(originalWord, newWord)) {
            stealScore = CalculateStealScore(originalWord, isSteal);
            wordScore += stealScore;
        }

        // MonoBehaviour.print(
        //     $"~ScoreCalculator.CalculateWordScore wordScore {wordScore} newWord {newWord} originalWord {originalWord} letterScore {letterScore}" +
        //     $" multiplier {multiplier} isSteal {isSteal} stealScore {stealScore}\n");
        return wordScore;
    }

    public bool CalculateDogBonusWord(string word) {
        isDogBonusWord = DictionaryManager.instance.GetDictionaryForDawg().IsValidWord(word);
        return isDogBonusWord;

        // isDogBonusWord = false;
        // for (var i = 0; i < _dogBonusWords.Length; i++) {
        //     if (word.Equals(_dogBonusWords[i].ToUpper())) {
        //         MonoBehaviour.print(
        //             $"~ScoreCalculator.CalculateDogBonusWord {i}  _dogBonusWords[i] {_dogBonusWords[i]}\n");
        //         isDogBonusWord = true;
        //         return true;
        //     }
        // }
        //
        // //MonoBehaviour.print("~ScoreCalculator.CalculateDogBonusWord false  word " + word + "\n");
        // return false;
    }

    private int CalculateLetterScore(string newWord) {
        var newWordLetterScore = 0;
        // MonoBehaviour.print("~ScoreCalculator.CalculateLetterScore " + gameParameters.language + "  " +
        //                     LetterInfo.letterDictionaryDictionary["SP"] + "\n");
        var letterDictionary = LetterInfo.letterDictionaryDictionary[gameParameters.language];
        newWord = newWord.Trim();
        foreach (var letter in newWord) {
            try {
                newWordLetterScore += letterDictionary[letter.ToString()];
            }
            catch (KeyNotFoundException e) {
                MonoBehaviour.print(
                    $"~ScoreCalculator.CalculateLetterScore KeyNotFoundException e {e} letter {letter}  newWord {newWord} \n");
            }
        }

        return newWordLetterScore;
    }

    private double CalculateMultiplier(string originalWord, string newWord) {
        var factor = IsAddedSorD(originalWord, newWord) ? 1 : 1.5;
        // add letter for QU or LL (spanish)
        var wordLength = GameHelper.GetDisplayWord(newWord).Length;
        var multiplier = wordLength > 4 ? (wordLength - 1) * factor : 1;
        return multiplier;
    }

    private int CalculateStealScore(string originalWord, bool isSteal) {
        var stealScore = isSteal ? originalWord.Length * 10 : 0;
        return stealScore;
    }

    private bool IsAddedSorD(string originalWord, string newWord) {
        return newWord.Length - originalWord.Length == 1 && newWord.StartsWith(originalWord) &&
               (newWord.EndsWith("D") || newWord.EndsWith("S"));
    }
}