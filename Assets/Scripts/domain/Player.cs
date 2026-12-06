using System;
using System.Collections.Generic;
using UnityEngine;

public class Player {
    private static Player DUMMY_PLAYER;
    private readonly DateTime created;
    private readonly ScoreGrid scoreGrid;
    public readonly WordGrid wordGrid;
    public bool isBot;
    public string longestWord = "";

    public Player(string name) {
        this.name = name;
    }

    public Player(string aname, WordGrid awordGrid, ScoreGrid ascoreGrid) {
        name = aname;
        wordGrid = awordGrid;
        scoreGrid = ascoreGrid;
        created = DateTime.Now;
        Initialize();
    }

    public bool isLocal { get; set; }

    public static IEqualityComparer<Player> CreatedComparer { get; } = new CreatedEqualityComparer();

    public int currentScore { get; private set; }
    public int highestWordScore { get; private set; }
    public string highestWordScoreWord { get; private set; }
    public int numWords { get; private set; }
    public int numChangedWords { get; private set; }
    public int numLettersUsed { get; set; }

    public string name { get; }

    public Word currentWord { get; private set; }


    public bool IsStolenWord() {
        return currentWord.IsStolenWord();
    }

    private void Initialize() {
        if (scoreGrid == null)
            return;
        var currentWordScore = 0;
        scoreGrid.totalScore.text = "0".PadRight(5) + currentWordScore;
        scoreGrid.userName.text = name;
    }

    public void UpdateScoreGrid() {
        var currentWordScore = currentWord != null ? currentWord.score : 0;
        MonoBehaviour.print($"~Player.UpdateScoreText currentScore {currentScore} currentWord {currentWord}\n");
        scoreGrid.totalScore.text = currentScore.ToString().PadRight(5) + currentWordScore;
    }

    public void HighlightScoreGrid(bool isActive) {
        if (isActive)
            scoreGrid.DisplayActiveTurn();
        else scoreGrid.DisplayInactiveTurn();
    }

    public void AddNewWord(Word word) {
        currentWord = word;
        UpdateScores(word);
    }

    public void UpdateExistingWord(Word word, string content, int score) {
        currentWord = word;
        word.UpdateContents(content, this);
        UpdateScores(word);
    }


    private void UpdateScores(Word word) {
        currentScore += currentWord != null ? currentWord.score : 0;

        numWords++;
        numLettersUsed += word.GetDisplayContents().Length - word.GetPreviousDisplayContents().Length;
        if (word.score > highestWordScore) {
            highestWordScore = word.score;
            highestWordScoreWord = word.GetDisplayContents();
        }

        if (word.GetDisplayContents().Length > longestWord.Length) longestWord = word.GetDisplayContents();

        if (word.numModified > 1) numChangedWords++;

        MonoBehaviour.print("~Player.UpdateScore " + currentScore + "\n");
    }

    public void UpdateScoreForReplaceRack(int points) {
        var subtractPoints = isBot ? points * -1 : Math.Min(currentScore, points) * -1;
        currentScore += subtractPoints;
        scoreGrid.totalScore.text = currentScore.ToString().PadRight(5) + subtractPoints;
        MonoBehaviour.print($"~Player.UpdateScoreForReplaceRack subtractPoints {subtractPoints}  points {points}\n");
    }

    public override string ToString() {
        return $"CurrentScore: Name: {name} isLocal {isLocal} {currentScore}, IsBot: {isBot}";
    }

    private sealed class CreatedEqualityComparer : IEqualityComparer<Player> {
        public bool Equals(Player x, Player y) {
            if (ReferenceEquals(x, y)) return true;
            if (x is null) return false;
            if (y is null) return false;
            if (x.GetType() != y.GetType()) return false;
            return x.created.Equals(y.created);
        }

        public int GetHashCode(Player obj) {
            return obj.created.GetHashCode();
        }
    }
}