using System.Collections;
using UnityEngine;

public class CanvasGroupHandler : MonoBehaviour {
    public static CanvasGroupHandler instance;

    private readonly float _fadeDuration = 2.5f;
    private Coroutine _fadeRoutine;

    private void Awake() {
        // print("~CanvasGroupHandler.Awake\n");
        instance = this;
    }


    public void FadeIn(CanvasGroup _canvasGroup) {
        // print("~CanvasGroupHandler.FadeIn\n");
        if (_fadeRoutine != null) {
            StopCoroutine(_fadeRoutine);
        }
        _fadeRoutine = StartCoroutine(FadeInRoutine(_canvasGroup));
    }

    public void SetHiddenImmediate(CanvasGroup _canvasGroup) {
        if (_canvasGroup == null) return;

        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeInRoutine(CanvasGroup _canvasGroup) {
        //print("~CanvasGroupHandler.FadeInRoutine\n");
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        var elapsed = 0f;

        while (elapsed < _fadeDuration) {
            //          print($"~ScreenFader.FadeInRoutine {elapsed}\n");
            elapsed += Time.deltaTime;
            var t = Mathf.Clamp01(elapsed / _fadeDuration);
            _canvasGroup.alpha = t;
            yield return null;
        }

        _canvasGroup.alpha = 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
        _fadeRoutine = null;
    }

    public static void ToggleCanvasGroup(CanvasGroup canvasGroup) {
        if (canvasGroup.alpha < 1) ActivateCanvasGroup(canvasGroup);
        else InactivateCanvasGroup(canvasGroup);
    }

    public static void ToggleCanvasGroup(CanvasGroup canvasGroup, bool isOpen) {
        if (isOpen) InactivateCanvasGroup(canvasGroup);
        else ActivateCanvasGroup(canvasGroup);
    }

    public static void InactivateCanvasGroup(CanvasGroup canvasGroup) {
        // print("~CanvasGroupHandler.InactivateCanvasGroup\n");
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    public static void DimCanvasGroup(CanvasGroup canvasGroup) {
        // print("~CanvasGroupHandler.InactivateCanvasGroup\n");
        canvasGroup.alpha = (float).3;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    public static void ActivateCanvasGroup(CanvasGroup canvasGroup) {
        //print("~CanvasGroupHandler.ActivateCanvasGroup\n");
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
    }
}