using EasyUI.Toast;
using TMPro;
using UnityEngine;

public class ToastMaster : MonoBehaviour {
    [SerializeField] private TransformShaker transformShaker;
    [SerializeField] private GameParameters gameParameters;
    [SerializeField] private LogoImage logoImage;
    [SerializeField] private LogoImage logoImage2;

    public TMP_Text scoreText;
    private readonly Color toastColor = new(0, .5f, 0, 1);
    private int letterScore;
    private Transform[] logoImages;

    public void Awake() {
        logoImages = new[] { logoImage.transform, logoImage2.transform };
    }


    public void End() {
        scoreText.text = "";
    }

    public void UpdateScoreText(Player player) {
        scoreText.text = player.currentWord != null
            ? player.currentScore.ToString().PadRight(5) + player.currentWord.score
            : "0     0";
        print($"~ToastMaster.UpdateScoreText  {scoreText.text} ");
    }

    public void ShowToastMessage(Player player) {
        print($"~ToastMaster.SendToastMessage player {player} ");
        if (!player.isLocal) return; // bcdo high need different msgs for opponent
        var wordContents = player.currentWord.GetDisplayContents();
        var wordScore = player.currentWord.score;
        var msg = "";
        var toastTime = 15f;
        Toast.Dismiss();
        if (player.currentWord.isDogBonusWord) {
            print("~ToastMaster.SendToastMessage howl ");
            SoundManager.Instance.PlaySound(SoundManager.SoundId.Howl);
            var dogBonus = player.isBot ? 100 : 250;
            msg = $"Arooo! Special {dogBonus} Point Word Dawg Bonus for {wordContents}!!!\n";
            _ = transformShaker.ABeginRandomSpins(logoImages, .3f, 4);

            print("~ScoreManager.SendToastMessage IsDogBonusWord ");
        }

        // If entire rack is used
        if (wordContents.Length - player.currentWord.GetPreviousDisplayContents().Length >=
            gameParameters.numRackLetters) {
            print("~ScoreManager.SendToastMessage 100 bonus ");
            SoundManager.Instance.PlaySound(SoundManager.SoundId.Howl);
            msg += "100 Point Bonus for using all letters!!! Great Job!";
            _ = transformShaker.ABeginRandomSpins(logoImages, .3f, 4);
        }

        if (wordScore > 100 && msg.Equals("")) {
            toastTime = 2f;

            if (wordScore > 200) {
                SoundManager.Instance.PlaySound(SoundManager.SoundId.Bark);
            }
            else {
                SoundManager.Instance.PlaySound(SoundManager.SoundId.Woof);
            }

            msg = $"{wordScore} points! " + ComplimentHandler.instance.GetRandomCompliment();
            _ = transformShaker.ABeginRandomSpins(logoImages, .3f, 2);
        }

        if (msg.Equals("")) {
            if (player.numWords < 3 && player.numChangedWords == 0)
                msg =
                    $"See if you can modify {wordContents}. Select {wordContents} from the list of words. You must use ALL the letters in {wordContents} plus at least ONE letter from the rack.";
            else if (player.numChangedWords == 1 && player.currentWord.GetPreviousDisplayContents().Length > 0)
                msg =
                    $"Congratulations! You turned {player.currentWord.GetPreviousDisplayContents()} into {wordContents}. And you scored {wordScore} points.\n\n Well done!";
        }

        if (wordScore > 10 && msg.Equals("")) {
            toastTime = 2f;
            msg = ComplimentHandler.instance.GetRandomCompliment();
        }

        print("~ScoreManager.ShowToastMessage msg {msg}\n");
        if (!msg.Equals("")) Toast.Show(msg, toastTime, toastColor, GameHelper.GetToastPosition());
    }
}