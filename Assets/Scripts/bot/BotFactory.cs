using UnityEngine;

namespace bot {
    public class BotFactory {
        /* BotLevels
           0 - Add 1 letter. Return lowest score word. Small dictionary.
           1 - Add 1 letter. Return random score word. Small dictionary.
           2 - Add 2 letters. Return random score word. Small dictionary.
           3 - Add 3 letters. Return high score word. Small dictionary.
           4 - Add unlimited letters. Return high score word. Big dictionary.
           */
        //  public static BrucesBotAbstract Create(int botLevel, TrieDictionary dictionary,
        public static BrucesBotAbstract Create(int botLevel, ScoreCalculator scoreCalculator) {
            BrucesBotAbstract bot;
            if (botLevel == 0) {
                bot = new BrucesBot0();
            }
            else if (botLevel == 1) {
                bot = new BrucesBot1();
            }
            else if (botLevel == 2) {
                bot = new BrucesBot2();
            }
            else if (botLevel == 3) {
                bot = new BrucesBot3();
            }
            else {
                bot = new BrucesBot4();
            }

            //bot.trieDictionary = dictionary;
            bot.scoreCalculator = scoreCalculator;
            MonoBehaviour.print($"~BrucesBotAbstract.Create bot {bot}\n");
            return bot;
        }
    }
}