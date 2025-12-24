using UnityEngine;
using TMPro;
using System.Collections;

public class SubtitleManager : MonoBehaviour
{
    [Header("UI Components")]
    public CanvasGroup subtitleCanvasGroup;
    public TextMeshProUGUI subtitleText;

    [Header("Settings")]
    public float fadeDuration = 0.5f;
    public float displayTime = 4f;

    private Coroutine currentRoutine;

    private void Start()
    {
        if (subtitleCanvasGroup != null) subtitleCanvasGroup.alpha = 0;
    }

    public void ShowSubtitle(string text)
    {
        subtitleText.text = text;

        // FORCE VISIBILITY
        if (subtitleCanvasGroup != null)
        {
            subtitleCanvasGroup.alpha = 1; // Make it visible instantly

            // Restart the timer so it doesn't fade out too soon
            if (currentRoutine != null) StopCoroutine(currentRoutine);
            currentRoutine = StartCoroutine(AnimateSubtitle());
        }
    }

    // --- NEW FUNCTION: Updates text instantly without restarting fade animation ---
    public void UpdateTextImmediately(string text)
    {
        if (subtitleText != null) subtitleText.text = text;

        // Ensure it is visible
        if (subtitleCanvasGroup != null)
        {
            subtitleCanvasGroup.alpha = 1;
            // We keep the current routine running so it fades out eventually, 
            // OR we can restart the timer if you prefer.
            // Let's restart the timer to give the user time to read the new language.
            if (currentRoutine != null) StopCoroutine(currentRoutine);
            currentRoutine = StartCoroutine(AnimateSubtitle());
        }
    }

    public void HideImmediate()
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        if (subtitleCanvasGroup != null) subtitleCanvasGroup.alpha = 0;
    }

    private IEnumerator AnimateSubtitle()
    {
        // Fade In (Skip if already visible)
        if (subtitleCanvasGroup.alpha < 1)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                subtitleCanvasGroup.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
                yield return null;
            }
        }
        subtitleCanvasGroup.alpha = 1;

        // Wait
        yield return new WaitForSeconds(displayTime);

        // Fade Out
        float outTimer = 0f;
        while (outTimer < fadeDuration)
        {
            outTimer += Time.deltaTime;
            subtitleCanvasGroup.alpha = Mathf.Lerp(1, 0, outTimer / fadeDuration);
            yield return null;
        }
        subtitleCanvasGroup.alpha = 0;
    }
}
