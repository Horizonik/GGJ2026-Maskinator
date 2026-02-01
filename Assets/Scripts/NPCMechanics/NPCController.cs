using UnityEngine;

public class NPCController : MonoBehaviour
{
    [Header("Refs")] public SpriteRenderer spriteRenderer;
    public SpriteSheetAnimator sheetAnimator;
    public AudioSource audioSource;
    public DialogueBubbleUI bubble;
    public RadialTimerUI timerUI;

    private NPCDefinition npcDef;
    private float blipTimer;

    [Header("Idle Blink Behavior")]
    [SerializeField] private Vector2 blinkIntervalRange = new Vector2(2.5f, 6.5f);
    [SerializeField] private Vector2 blinkBurstSecondsRange = new Vector2(0.35f, 0.75f);

    private bool waitingIdleMode;
    private float blinkWaitTimer;
    private float blinkBurstTimer;

    public void Initialize(NPCDefinition definition)
    {
        npcDef = definition;

        // Default pose: idle, first frame (no constant looping if you only want occasional blink)
        sheetAnimator.SetFirstFrame(npcDef.idleFrames);

        timerUI.SetVisible(false);
    }

    public void Talk(string richText, float durationSeconds, bool angry)
    {
        // NOTE:
        // Do NOT disable waitingIdleMode here. The Update() loop already gates idle/blink
        // via "!talkingNow", and disabling waitingIdleMode prevents it from resuming after talking.

        blinkBurstTimer = 0f;

        // Use happy/angry talking animation while bubble is visible
        if (angry) sheetAnimator.Play(npcDef.angryTalkFrames, npcDef.talkFps);
        else sheetAnimator.Play(npcDef.happyTalkFrames, npcDef.talkFps);

        bubble.Show(richText, durationSeconds);
        blipTimer = 0f;
    }

    private void Update()
    {
        if (npcDef == null) return;

        bool talkingNow = bubble != null && bubble.IsVisible;

        if (waitingIdleMode && !talkingNow && Time.timeScale != 0f)
        {
            // If currently blinking (burst), count down and stop.
            if (blinkBurstTimer > 0f)
            {
                blinkBurstTimer -= Time.deltaTime;
                if (blinkBurstTimer <= 0f)
                {
                    PlayIdleFirstFrame();
                    blinkWaitTimer = Random.Range(blinkIntervalRange.x, blinkIntervalRange.y);
                }
            }
            else
            {
                // Not blinking, wait until next blink trigger.
                blinkWaitTimer -= Time.deltaTime;
                if (blinkWaitTimer <= 0f)
                {
                    StartBlinkBurst();
                }
                else
                {
                    // Ensure still frame
                    PlayIdleFirstFrame();
                }
            }
        }

        // voice blips while bubble visible
        if (!talkingNow) return;
        if (Time.timeScale == 0f) return;
        if (npcDef.voiceBlip == null) return;

        blipTimer -= Time.deltaTime;
        if (blipTimer <= 0f)
        {
            blipTimer = npcDef.blipInterval;
            audioSource.pitch = Random.Range(npcDef.pitchMin, npcDef.pitchMax);
            audioSource.PlayOneShot(npcDef.voiceBlip);
        }
    }

    public bool IsBubbleVisible => bubble != null && bubble.IsVisible;

    public void UpdateTimer(float remaining, float total)
    {
        if (timerUI != null) timerUI.UpdateTimer(remaining, total);
    }

    public void SetWaitingIdleMode(bool enabled)
    {
        waitingIdleMode = enabled;

        if (enabled)
        {
            // schedule first blink
            blinkWaitTimer = Random.Range(blinkIntervalRange.x, blinkIntervalRange.y);
            blinkBurstTimer = 0f;

            // IMPORTANT:
            // If we're currently talking, don't override the talk animation with idle.
            if (!IsBubbleVisible)
                PlayIdleFirstFrame();
        }
        else
        {
            blinkBurstTimer = 0f;
        }
    }

    public void PlayIdleFirstFrame()
    {
        sheetAnimator.SetFirstFrame(npcDef.idleFrames);
    }

    private void StartBlinkBurst()
    {
        float burst = Random.Range(blinkBurstSecondsRange.x, blinkBurstSecondsRange.y);
        blinkBurstTimer = burst;
        sheetAnimator.Play(npcDef.idleFrames, npcDef.idleFps, restart: true);
    }
}
