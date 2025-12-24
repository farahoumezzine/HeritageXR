using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;
using TMPro;

public class ARImageAudioSpawnerV2 : MonoBehaviour
{
    [Header("Passport System")]
    public PassportManager passportManager; // Drag your manager here

    [Header("Dependencies")]
    public ARTrackedImageManager trackedImageManager;
    public SubtitleManager subtitleManager;

    [Header("UI Controls")]
    public Button narrationButton;
    public AudioSource narrationAudioSource;
    public Button languageButton;
    public SimpleQuizManager quizManager;
    public Button quizStartButton;

    [Header("The 4 Artworks (Drag Prefabs Here)")]
    public GameObject prefabPaint1; // Lion
    public GameObject prefabPaint2; // Woman
    public GameObject prefabPaint3; // Flowers
    public GameObject prefabPaint4; // Craftsman
    public GameObject defaultPrefab; // Fallback

    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();
    private string currentFocusImage = "";
    private bool isFrench = false;

    // --- SETUP ---
    void Awake()
    {
        if (narrationButton != null)
        {
            narrationButton.onClick.AddListener(OnNarrationButtonClick);
            narrationButton.gameObject.SetActive(false);
        }
        if (languageButton != null)
        {
            languageButton.onClick.AddListener(ToggleLanguage);
            TextMeshProUGUI btnText = languageButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.text = "EN";
        }
        if (quizStartButton != null)
        {
            quizStartButton.onClick.AddListener(OnQuizButtonClick);
            quizStartButton.gameObject.SetActive(false);
        }
    }

    void OnEnable() => trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    void OnDisable() => trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;

    // --- TRACKING LOOP ---
    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added) SpawnPrefab(trackedImage);

        string newFocus = "";

        // Check Updated
        foreach (var trackedImage in eventArgs.updated)
        {
            string name = trackedImage.referenceImage.name;
            if (spawnedPrefabs.ContainsKey(name))
            {
                bool isTracking = trackedImage.trackingState == TrackingState.Tracking;
                spawnedPrefabs[name].SetActive(isTracking);
                if (isTracking) newFocus = name;
            }
        }
        // Check Added
        foreach (var trackedImage in eventArgs.added)
        {
            if (trackedImage.trackingState == TrackingState.Tracking) newFocus = trackedImage.referenceImage.name;
        }

        if (!string.IsNullOrEmpty(newFocus) && newFocus != currentFocusImage)
        {
            currentFocusImage = newFocus;

            // UI Updates
            if (narrationButton != null) narrationButton.gameObject.SetActive(true);
            if (quizStartButton != null) quizStartButton.gameObject.SetActive(true);
            ShowSubtitleForImage(currentFocusImage);

            // Audio Updates
            if (narrationAudioSource != null) narrationAudioSource.Stop();
            StopAllBackgroundAudio(currentFocusImage);
            PlayBackgroundAudio(currentFocusImage);
            if (quizManager != null) quizManager.CloseQuiz();
        }
        else if (string.IsNullOrEmpty(newFocus) && !string.IsNullOrEmpty(currentFocusImage))
        {
            // Check if really lost
            bool anyActive = false;
            foreach (var obj in spawnedPrefabs.Values) { if (obj.activeSelf) anyActive = true; }

            if (!anyActive)
            {
                currentFocusImage = "";
                if (narrationButton != null) narrationButton.gameObject.SetActive(false);
                if (quizStartButton != null) quizStartButton.gameObject.SetActive(false);
                if (subtitleManager != null) subtitleManager.HideImmediate();
                if (quizManager != null) quizManager.CloseQuiz();
                if (narrationAudioSource != null) narrationAudioSource.Stop();
                StopAllBackgroundAudio("");
            }
        }

        foreach (var trackedImage in eventArgs.removed)
        {
            if (spawnedPrefabs.ContainsKey(trackedImage.referenceImage.name))
            {
                Destroy(spawnedPrefabs[trackedImage.referenceImage.name]);
                spawnedPrefabs.Remove(trackedImage.referenceImage.name);
            }
        }
    }

    // --- MANUAL SPAWN LOGIC (THE FIX) ---
    private void SpawnPrefab(ARTrackedImage trackedImage)
    {
        string name = trackedImage.referenceImage.name;
        if (!spawnedPrefabs.ContainsKey(name))
        {
            GameObject selectedPrefab = defaultPrefab;

            // Pick the specific prefab based on the name
            if (name == "paint1") selectedPrefab = prefabPaint1;
            else if (name == "paint2") selectedPrefab = prefabPaint2;
            else if (name == "paint3") selectedPrefab = prefabPaint3;
            else if (name == "paint4") selectedPrefab = prefabPaint4;

            if (selectedPrefab != null)
            {
                if (passportManager != null) passportManager.UnlockBadge(name);

                GameObject instance = Instantiate(selectedPrefab, trackedImage.transform);
                instance.transform.localPosition = Vector3.zero;
                //instance.transform.localRotation = Quaternion.identity;
                // ADD THIS LINE INSTEAD:
                instance.transform.localRotation = selectedPrefab.transform.rotation;

                // Initialize Audio
                var audioScript = instance.GetComponent<PlayAudioOnDetect>();
                if (audioScript != null) audioScript.Initialize(name);

                spawnedPrefabs[name] = instance;
            }
        }
    }

    // --- KEEP EXISTING HELPERS ---
    public void ToggleLanguage()
    {
        isFrench = !isFrench;
        TextMeshProUGUI btnText = languageButton.GetComponentInChildren<TextMeshProUGUI>();
        if (btnText != null) btnText.text = isFrench ? "FR" : "EN";

        string activeImg = "";
        foreach (var kvp in spawnedPrefabs) { if (kvp.Value.activeSelf) { activeImg = kvp.Key; break; } }
        string target = !string.IsNullOrEmpty(activeImg) ? activeImg : currentFocusImage;
        if (!string.IsNullOrEmpty(target))
        {
            currentFocusImage = target;
            if (subtitleManager != null) subtitleManager.UpdateTextImmediately(GetDescriptionText(target));
        }
        if (quizManager != null) quizManager.SetLanguage(isFrench);
    }

    public void OnNarrationButtonClick()
    {
        if (string.IsNullOrEmpty(currentFocusImage)) return;
        AudioClip clip = Resources.Load<AudioClip>("Narrations/" + currentFocusImage);
        if (clip != null && narrationAudioSource != null)
        {
            narrationAudioSource.Stop();
            narrationAudioSource.clip = clip;
            narrationAudioSource.Play();
        }
    }

    public void OnQuizButtonClick()
    {
        if (string.IsNullOrEmpty(currentFocusImage)) return;
        if (quizManager != null)
        {
            // Update language before opening
            quizManager.SetLanguage(isFrench);
            quizManager.OpenQuiz(currentFocusImage);
        }
    }

    private string GetDescriptionText(string imgName)
    {
        if (isFrench)
        {
            switch (imgName)
            {
                case "paint1": return "Le Lion de Carthage : Symbole de force et de noblesse.";
                case "paint2": return "Femme Berbère : Une histoire de traditions et de sagesse.";
                case "paint3": return "Fleurs de Sidi Bou Saïd : La beauté du printemps tunisien.";
                case "paint4": return "Artisanat de Kairouan : L'art du bois sculpté.";
                default: return "Œuvre détectée";
            }
        }
        else
        {
            switch (imgName)
            {
                case "paint1": return "The Lion of Carthage: Symbol of strength and nobility.";
                case "paint2": return "The Berber Woman: A story of tradition and wisdom.";
                case "paint3": return "Flowers of Sidi Bou Said: The beauty of Tunisian spring.";
                case "paint4": return "Craftsmanship of Kairouan: The art of carved wood.";
                default: return "Artwork Detected";
            }
        }
    }

    private void ShowSubtitleForImage(string imgName)
    {
        if (subtitleManager == null) return;
        subtitleManager.ShowSubtitle(GetDescriptionText(imgName));
    }

    private void PlayBackgroundAudio(string targetName)
    {
        if (spawnedPrefabs.TryGetValue(targetName, out GameObject obj))
        {
            var audio = obj.GetComponent<PlayAudioOnDetect>();
            if (audio != null) audio.Play();
        }
    }

    private void StopAllBackgroundAudio(string exceptionName)
    {
        foreach (var kvp in spawnedPrefabs)
        {
            if (kvp.Key != exceptionName)
            {
                var audio = kvp.Value.GetComponent<PlayAudioOnDetect>();
                if (audio != null) audio.Stop();
            }
        }
    }
}
