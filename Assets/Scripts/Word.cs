using System;

public class Word {
    private static readonly DateTime BASE_DATE = DateTime.Now;

    public Word(string contents, Player player, int score) : this(contents, "", player, DateTime.Now, score) {
    }

    public Word(string contents, Player player, DateTime dateTime) : this(contents, "", player, dateTime, 0) {
    }

    public Word(string contents, string previousContents, Player player, DateTime dateTime) : this(contents,
        previousContents, player, dateTime, 0) {
    }

    public Word(string acontents, string aPreviousContents, Player aplayer, long amyId) {
        contents = acontents;
        previousContents = aPreviousContents == null ? "" : aPreviousContents;
        player = aplayer;
        created = DateTime.Now;
        wordId = amyId;
    }


    private Word(string acontents, string aPreviousContents, Player aplayer, DateTime dateTime, int ascore) {
        contents = acontents;
        previousContents = aPreviousContents == null ? "" : aPreviousContents;
        player = aplayer;
        created = dateTime;
        score = ascore;
        wordId = dateTime.Ticks;
    }

    public string contents { get; private set; }
    public int numModified { get; private set; }
    public long wordId { get; }

    public string previousContents { get; set; }
    public int score { get; set; }
    public Player player { get; set; }
    public bool isDogBonusWord { get; set; }
    private DateTime created { get; }

    public override string ToString() {
        return
            $"contents: {contents},  previousContents: {previousContents},  created: {created}, wordId: {wordId},score: {score}, player: {player}, numModified: {numModified},isDogBonusWord: {isDogBonusWord}";
    }

    public void UpdateContents(string newContents, Player aPlayer) {
        previousContents = contents;
        contents = newContents;
        player = aPlayer;
        numModified++;
    }

    public string GetCurrentContents() {
        return contents;
    }


    public string GetPreviousDisplayContents() {
        // MonoBehaviour.print($"~Word.GetPreviousDisplayContents {this}\n");
        return GameHelper.GetDisplayWord(previousContents);
    }


    public string GetDisplayContents() {
        // MonoBehaviour.print($"~Word.GetDisplayContents {this}\n");
        return GameHelper.GetDisplayWord(contents);
    }

    public bool IsStolenWord() {
        // bcdo reimplement, pass current player
        return false; // history == null ? false : history.player == currentWordHistory.player;
    }

    public bool IsNewWord() {
        return string.IsNullOrEmpty(previousContents);
    }
    //   public WordHistory currentWordHistory { get; set; }
    // public static IEqualityComparer<Word> CreatedComparer { get; } = new CreatedEqualityComparer();

    // public int GetNumModified() {
    //     return histories.Count();
    // }
    // public WordHistory GetPreviousHistory() {
    //     if (histories.Count >= 2) {
    //         return histories[^2];
    //     }
    //
    //     return null;
    // }
    // public string GetPreviousContents() {
    //     return GetPreviousHistory() != null ? GetPreviousHistory().contents : "";
    // }

    // public void CreateHistory(string contents, Player player, int score) {
    //     this.contents = contents;
    //     var history = new WordHistory(contents, player, score);
    //     histories.Add(history);
    //     currentWordHistory = history;
    //     player.currentScore += score; // bcdo don't do this here. have updateScore on Player
    //     Console.WriteLine(history.ToString());
    // }


    // public override string ToString() {
    //     return
    //         $" {nameof(currentWordHistory)}: {currentWordHistory}, {nameof(created)}: {created}, NumHistories: {histories.Count},";
    // }

    // private sealed class CreatedEqualityComparer : IEqualityComparer<Word> {
    //     public bool Equals(Word x, Word y) {
    //         if (ReferenceEquals(x, y)) return true;
    //         if (ReferenceEquals(x, null)) return false;
    //         if (ReferenceEquals(y, null)) return false;
    //         if (x.GetType() != y.GetType()) return false;
    //         return x.created.Equals(y.created);
    //     }
    //
    //     public int GetHashCode(Word obj) {
    //         return obj.created.GetHashCode();
    //     }
    // }

    // public class WordHistory {
    //     public string contents;
    //     public DateTime created;
    //     public bool isDogBonusWord;
    //     public Player player;
    //     public int score;
    //
    //     /*
    //      * A word history includes the content/string, time created, score, player.
    //      */
    //     public WordHistory(string contents, Player player, int score) {
    //         this.contents = contents;
    //         created = DateTime.Now;
    //         this.player = player;
    //         this.score = score;
    //         isDogBonusWord = false;
    //     }
    //
    //     public override string ToString() {
    //         return
    //             $"{nameof(contents)}: {contents}, {nameof(created)}: {created}, {nameof(player)}: {player}, {nameof(score)}: {score}";
    //     }
    // }
}