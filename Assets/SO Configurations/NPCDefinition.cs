using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/NPC Definition")]
public class NPCDefinition : ScriptableObject
{
    [Header("Identity")] public string npcName;

    [Header("Voice")] public AudioClip voiceBlip;
    [Range(0.02f, 0.2f)] public float blipInterval = 0.06f;
    [Range(0.8f, 1.3f)] public float pitchMin = 0.95f;
    [Range(0.8f, 1.3f)] public float pitchMax = 1.05f;

    [Header("Sprite Sheets (drag sliced sprites here)")]
    public Sprite[] idleFrames; // blink/idle frames

    public Sprite[] happyTalkFrames; // mouth moving happy
    public Sprite[] angryTalkFrames; // mouth moving angry
    public float y = 1.35f;

    [Header("Animation Speeds")] [Range(1f, 30f)]
    public float idleFps = 30f;

    [Range(1f, 30f)] public float talkFps = 30f;

    [Header("Dialogue Pools (TMP rich text allowed)")]
    public List<string> helloLines = new();

    public List<string> orderLines = new();
    public List<string> waitingLines = new();
    public List<string> rate0Lines = new();
    public List<string> rate1Lines = new();
    public List<string> rate2Lines = new();
    public List<string> goodbyeLines = new();
}