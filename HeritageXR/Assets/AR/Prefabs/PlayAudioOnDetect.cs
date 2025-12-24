using UnityEngine;

public class PlayAudioOnDetect : MonoBehaviour
{
    private AudioSource audioSource;
    private string _imageName;
    private bool _isInitialized = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = false; // Only play once
        audioSource.spatialBlend = 1f; // 3D Audio
        audioSource.minDistance = 0.5f;
        audioSource.maxDistance = 20f;
    }

    public void Initialize(string imageName)
    {
        _imageName = imageName;
        AudioClip clip = Resources.Load<AudioClip>("Instruments/" + _imageName);

        if (clip != null)
        {
            audioSource.clip = clip;
            // Play immediately on first spawn
            audioSource.Play();
            _isInitialized = true;
        }
    }

    // --- RESTORED METHODS ---
    public void Play()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            if (!audioSource.isPlaying) audioSource.Play();
        }
    }

    public void Stop()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    void OnDisable()
    {
        Stop();
    }
}
