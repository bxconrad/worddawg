using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour {
    public static ScreenFader instance;

    //[SerializeField] private CanvasGroup _canvasGroup;
    private readonly float _fadeDuration = 2.5f;
    private Coroutine _fadeRoutine;

    private void Awake() {
        print("~ScreenFader.Awake\n");
        instance = this;
    }


    public void FadeIn(CanvasGroup _canvasGroup) {
        print("~ScreenFader.FadeIn\n");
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
        print("~ScreenFader.FadeInRoutine\n");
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

    public static void InactivateCanvasGroup(CanvasGroup canvasGroup) {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
    }

    public static void ActivateCanvasGroup(CanvasGroup canvasGroup) {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
    }
}