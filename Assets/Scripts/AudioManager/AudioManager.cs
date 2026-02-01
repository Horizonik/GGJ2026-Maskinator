using UnityEngine;

public sealed class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM")] [SerializeField] private AudioSource bgmSource;
    [SerializeField] private bool pauseInsteadOfStop = true;

    private int bgmSuppressCount; // supports multiple timers / overlapping requests
    private bool bgmWasPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (bgmSource == null)
            Debug.LogError($"{nameof(AudioManager)} missing BGM AudioSource reference.", this);
    }

    public void SuppressBgm()
    {
        if (bgmSource == null) return;

        bgmSuppressCount++;
        if (bgmSuppressCount != 1) return; // already suppressed by someone else

        bgmWasPlaying = bgmSource.isPlaying;

        if (pauseInsteadOfStop)
        {
            if (bgmWasPlaying) bgmSource.Pause();
        }
        else
        {
            if (bgmWasPlaying) bgmSource.Stop();
        }
    }

    public void ReleaseBgm()
    {
        if (bgmSource == null) return;
        if (bgmSuppressCount == 0) return;

        bgmSuppressCount--;
        if (bgmSuppressCount != 0) return;

        if (!bgmWasPlaying) return;

        if (pauseInsteadOfStop)
        {
            bgmSource.UnPause();
        }
        else
        {
            if (!bgmSource.isPlaying) bgmSource.Play();
        }
    }
}