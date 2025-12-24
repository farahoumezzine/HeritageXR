using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PassportManager : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject passportPanel; // The Panel showing the badges
    public Button openButton;        // Button to open the passport
    public Button closeButton;       // Button to close it

    [Header("Badges (Order: Paint1, Paint2, Paint3, Paint4)")]
    public Image[] badgeImages;      // Drag your 4 UI Images here

    // Internal Keys for saving data
    private string[] artworkIDs = { "paint1", "paint2", "paint3", "paint4" };

    void Start()
    {
        PlayerPrefs.DeleteAll(); // <--- ADD THIS LINE TEMP

        // Setup Buttons
        if (openButton) openButton.onClick.AddListener(OpenPassport);
        if (closeButton) closeButton.onClick.AddListener(ClosePassport);

        // Hide Panel at start
        passportPanel.SetActive(false);

        // Load Saved Progress
        UpdateBadgeVisuals();
    }

    public void UnlockBadge(string artworkID)
    {
        // 1. Check if already found to avoid spamming save
        if (PlayerPrefs.GetInt(artworkID, 0) == 1) return;

        // 2. Save to Memory (Permanent)
        PlayerPrefs.SetInt(artworkID, 1);
        PlayerPrefs.Save();

        // 3. Update the UI
        UpdateBadgeVisuals();

        Debug.Log("Passport Unlocked: " + artworkID);
    }

    private void UpdateBadgeVisuals()
    {
        for (int i = 0; i < artworkIDs.Length; i++)
        {
            if (i >= badgeImages.Length) break;

            string id = artworkIDs[i];
            bool isUnlocked = PlayerPrefs.GetInt(id, 0) == 1;

            if (isUnlocked)
            {
                // Full Color (Found)
                badgeImages[i].color = Color.white;
            }
            else
            {
                // Dark / Transparent (Not Found)
                badgeImages[i].color = new Color(0.2f, 0.2f, 0.2f, 1f);
            }
        }
    }

    public void OpenPassport() => passportPanel.SetActive(true);
    public void ClosePassport() => passportPanel.SetActive(false);

    // DEBUG: Call this to reset progress (attach to a hidden button if needed)
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        UpdateBadgeVisuals();
        Debug.Log("Passport Reset!");
    }
}
