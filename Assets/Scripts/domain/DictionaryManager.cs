using System;
using System.Collections.Generic;
using UnityEngine;

public class DictionaryManager {
    private static readonly string prefix = "dictionary-";

    public static DictionaryManager instance = new();
    private readonly Dictionary<string, TrieDictionary> dictionaryMap = new();
    private GameParameters gameParameters;


    public TrieDictionary GetDictionary() {
        gameParameters = ServiceLocator.instance.gameParameters;
        return GetTrieDictionary(prefix + gameParameters.language);
    }

    public TrieDictionary GetDictionaryForDawg() {
        return GetDictionary(false, true);
    }

    public TrieDictionary GetDictionaryForBot() {
        gameParameters = ServiceLocator.instance.gameParameters;
        return GetDictionary(true, false);
    }

    private TrieDictionary GetDictionary(bool isBot, bool isDawg) {
        var key = GetDictionaryName(isBot, isDawg);
        return GetTrieDictionary(key);
    }

    private TrieDictionary GetTrieDictionary(string key) {
        //MonoBehaviour.print($"~DictionaryManager.GetTrieDictionary  {key} \n");
        if (!dictionaryMap.TryGetValue(key, out var dictionary)) {
            dictionary = BuildDictionaryTrie(key);
            dictionaryMap.Add(key, dictionary);
            MonoBehaviour.print($"~DictionaryManager.GetTrieDictionary  added {key} \n");
        }
        //MonoBehaviour.print($"~DictionaryManager.GetTrieDictionary  return dictionary {key} \n");
        return dictionary;
    }

    private string GetDictionaryName(bool isBot, bool isDawg) {
        var dictionaryName = "notFound";
        if (isDawg) {
            dictionaryName = prefix + "DAWG";
        }
        // if it's not a bot, not english or bot>4 return standard dictionary
        else if (!isBot || gameParameters.botLevel >= 4 ||
                 !MyPrefs.PREFS_LANG_EN.Equals(gameParameters.language)) {
            dictionaryName = prefix + gameParameters.language;
        }
        // it's a bot
        else if (gameParameters.botLevel <= 1) {
            dictionaryName = prefix + "TINY-" + gameParameters.language;
        }
        else if (gameParameters.botLevel < 4 && MyPrefs.PREFS_LANG_EN.Equals(gameParameters.language)) {
            dictionaryName = prefix + "SMALL-" + gameParameters.language;
        }

        //MonoBehaviour.print($"~DictionaryManager.GetDictionaryName  dictionaryName {dictionaryName} \n");
        return dictionaryName;
    }

    private TrieDictionary BuildDictionaryTrie(string dictionaryName) {
        //MonoBehaviour.print($"~DictionaryManager.BuildDictionaryTrie {dictionaryName}\n");
        var dictionaryTrie = new TrieDictionary();
        var textFile1 = Resources.Load(dictionaryName) as TextAsset;
        //bcdo append dogwords dictionary so all dogwords are valid
        var words = textFile1.text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
        MonoBehaviour.print($"~DictionaryManager.BuildDictionaryTrie {dictionaryName} # {words.Length}\n");
        dictionaryTrie.LoadDictionary(words);
        return dictionaryTrie;
    }
}