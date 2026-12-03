using EasyUI.Toast;
using UnityEngine;

public static class GameHelper {
    public static string GetDisplayWord(string word) {
        //   MonoBehaviour.print("~GameHelper" + $".GetDisplayWord {word}\n");
        return word.Replace("#", "QU").Replace("*", "LL");
    }

    private static bool IsLandscape() {
        return Screen.width > Screen.height;
    }

    public static ToastPosition GetToastPosition() {
        return IsLandscape() ? ToastPosition.BottomRight : ToastPosition.BottomCenter;
    }
}