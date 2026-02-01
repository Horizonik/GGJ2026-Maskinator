using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RadialTimerUI : MonoBehaviour
{
    [Header("Refs")] public Image fillImage;
    public TMP_Text secondsText;

    [Header("Audio")] [SerializeField] private AudioClip tickingClip;
    [SerializeField] private AudioClip stopTickingClip; // plays when ticking ends
    [SerializeField] private AudioSource audioSource;

    // Looping should be OFF for the “bed ends exactly at 0” behavior.
    // If total can exceed clip length, see notes below.
    [SerializeField] private bool loopTicking = false;

    [Tooltip(
        "If UpdateTimer stops being called while ticking is active, auto-stop after this many seconds. 0 disables.")]
    [SerializeField]
    private float autoStopNoUpdateSeconds = 0.25f;

    // NEW: enable aligning clip end to timer end
    [SerializeField] private bool alignClipToTimerEnd = true;

    private bool isTicking;
    private float lastUpdateUnscaledTime;
    private bool stopSfxArmed; // ensures end sound plays once when we auto-stop

    // NEW: per-run alignment guard
    private bool clipAlignedThisRun;
    private float lastTotalForAlignment;

    private void Awake()
    {
        EnsureAudioSource();
    }

    private void OnDisable()
    {
        SetTicking(false, playStopSfx: false);
        clipAlignedThisRun = false; // NEW
        ReleaseBgm();
    }

    private void Update()
    {
        if (autoStopNoUpdateSeconds > 0f && isTicking)
        {
            if (Time.unscaledTime - lastUpdateUnscaledTime > autoStopNoUpdateSeconds)
            {
                SetTicking(false, playStopSfx: stopSfxArmed);
                stopSfxArmed = false;
                clipAlignedThisRun = false; // NEW
            }
        }
    }

    public void SetVisible(bool visible)
    {
        if (!visible)
        {
            SetTicking(false, playStopSfx: false);
            clipAlignedThisRun = false; // NEW
        }

        gameObject.SetActive(visible);
    }

    public void UpdateTimer(float remaining, float total)
    {
        lastUpdateUnscaledTime = Time.unscaledTime;

        if (total <= 0f)
        {
            SetTicking(false, playStopSfx: true);
            clipAlignedThisRun = false; // NEW
            return;
        }

        float t = Mathf.Clamp01(remaining / total);
        fillImage.fillAmount = t;

        if (secondsText != null)
            secondsText.text = Mathf.CeilToInt(remaining).ToString();

        if (remaining > 0f) stopSfxArmed = true;

        // NEW: if this looks like a new run (total changed), re-arm alignment
        // (If your timer system reuses the same total, you can remove this.)
        if (!Mathf.Approximately(total, lastTotalForAlignment))
        {
            lastTotalForAlignment = total;
            clipAlignedThisRun = false;
        }

        SetTicking(remaining > 0f, playStopSfx: remaining <= 0f, totalSeconds: total); // NEW signature
    }

    // NEW: accept totalSeconds so we can align once on start
    private void SetTicking(bool shouldTick, bool playStopSfx, float totalSeconds = 0f)
    {
        EnsureAudioSource();

        if (shouldTick)
        {
            if (tickingClip == null)
            {
                isTicking = false;
                return;
            }

            bool playingTick =
                audioSource.isPlaying &&
                audioSource.clip == tickingClip &&
                audioSource.loop == loopTicking;

            if (!playingTick)
            {
                SuppressBgm();
                
                audioSource.loop = loopTicking;
                audioSource.clip = tickingClip;

                if (alignClipToTimerEnd && !clipAlignedThisRun)
                {
                    float clipLen = tickingClip.length;
                    // Start so that the clip ends exactly when timer ends.
                    float startTime = Mathf.Clamp(clipLen - totalSeconds, 0f, clipLen);

                    // If totalSeconds > clipLen, startTime will clamp to 0.
                    // In that case the clip will finish early unless you loop or handle it specially.
                    audioSource.time = startTime;

                    clipAlignedThisRun = true;
                }

                audioSource.Play();
            }

            isTicking = true;
            return;
        }

        bool wasPlayingTick =
            audioSource.isPlaying &&
            audioSource.clip == tickingClip;

        if (wasPlayingTick)
            audioSource.Stop();

        if (playStopSfx && stopTickingClip != null && (isTicking || wasPlayingTick))
            audioSource.PlayOneShot(stopTickingClip);
        
        if (playStopSfx) // only release when the timer actually ended (not just UI hidden)
            ReleaseBgm();

        isTicking = false;
        clipAlignedThisRun = false; // NEW: next run can realign
    }

    private void EnsureAudioSource()
    {
        if (audioSource != null) return;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // UI = 2D
    }

    private void SuppressBgm()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SuppressBgm();
    }

    private void ReleaseBgm()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.ReleaseBgm();
    }
}