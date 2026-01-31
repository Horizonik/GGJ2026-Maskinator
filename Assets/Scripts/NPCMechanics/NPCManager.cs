using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.EventSystems;

public class NPCManager : MonoBehaviour
{
    [Header("References")] public NPCController npcPrefab;
    public Transform startPoint;
    public Transform standPoint;
    public Transform exitPoint;
    [SerializeField] private MaskManager maskManager;
    public TMP_Text currentOrderText;
    public Button submitButton;

    public List<NPCDefinition> npcDefinitions;
    public List<MaskOrderSO> maskOrders;
    public CraftMask currentMask;
    public GameManager gameManager;
    
    [Header("Tuning")] public float moveSpeed = 20f;
    public float baseWaitTime = 35f;
    public float minWaitTime = 30f;
    public float shrinkPerCustomer = 6f;
    public Vector2 nextNpcDelayRange = new(1f, 3f);
    public Vector2 waitingSpeakIntervalRange = new(10f, 17f);

    // MOCK MASK DATA (REPLACE LATER)
    // Later: overwrite these variables from JSON result before EvaluateMock().
    private List<string> mockMaskTags = new() { "fairy" };
    private int mockItemCount = 5;

    // Shuffled runtime lists
    private List<NPCDefinition> shuffledNPCs;
    private List<MaskOrderSO> shuffledOrders;

    // Iteration indices
    private int npcIndex;
    private int orderIndex;

    private NPCController npc;
    private NPCDefinition def;
    private MaskOrderSO order;

    private int customersServed;
    private int lastRating;

    private float delayTimer;
    private float waitTotal;
    private float waitRemaining;
    private float speakTimer;
    private float npcDefY;
    public static event Action AngryNPCEvent;

    private enum State
    {
        Delay,
        Entering,
        Hello,
        OrderIntro,
        OrderRequest,
        Waiting,
        React,
        Leaving
    }

    private State state = State.Delay;

    private void Start()
    {
        submitButton.onClick.RemoveAllListeners();
        submitButton.onClick.AddListener(OnSubmit);

        submitButton.interactable = false;
        currentOrderText.text = "";

        // Create shuffled runtime lists
        shuffledNPCs = new List<NPCDefinition>(npcDefinitions);
        shuffledOrders = new List<MaskOrderSO>(maskOrders);

        Shuffle(shuffledNPCs);
        Shuffle(shuffledOrders);

        npcIndex = 0;
        orderIndex = 0;

        BeginDelay();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        switch (state)
        {
            case State.Delay:
                delayTimer -= Time.deltaTime;
                if (delayTimer <= 0f)
                    SpawnNPC();
                break;

            case State.Entering:
                Vector3 standDestination = new Vector3(standPoint.position.x, standPoint.position.y, 0);
                MoveNpcTowards(standDestination);
                if (IsNpcAt(standDestination))
                    BeginHello();
                break;

            case State.Hello:
                if (!npc.IsBubbleVisible)
                    BeginOrderIntro();
                break;

            case State.OrderIntro:
                if (!npc.IsBubbleVisible)
                    BeginOrderRequest();
                break;

            case State.OrderRequest:
                if (!npc.IsBubbleVisible)
                    // Wait for order completion
                    BeginWaiting();
                break;

            case State.Waiting:
                TickWaiting();
                break;

            case State.React:
                if (!npc.IsBubbleVisible)
                    BeginLeaving();
                break;

            case State.Leaving:
                Vector3 exitDestination = new Vector3(exitPoint.position.x, exitPoint.position.y, 0);
                MoveNpcTowards(exitDestination);
                if (IsNpcAt(exitDestination))
                    EndNpcAndDelay();
                break;
        }
    }

    // ----------------- Flow -----------------

    private void BeginDelay()
    {
        state = State.Delay;
        delayTimer = UnityEngine.Random.Range(nextNpcDelayRange.x, nextNpcDelayRange.y);

        submitButton.interactable = false;
        currentOrderText.text = "";
    }

    private void SpawnNPC()
    {
        if (npcPrefab == null)
        {
            Debug.LogError("NPCManager: npcPrefab not assigned");
            enabled = false;
            return;
        }

        if (npcDefinitions == null || npcDefinitions.Count == 0)
        {
            Debug.LogError("NPCManager: npcDefinitions empty");
            enabled = false;
            return;
        }

        if (maskOrders == null || maskOrders.Count == 0)
        {
            Debug.LogError("NPCManager: maskOrders empty");
            enabled = false;
            return;
        }

        // Stop the NPCs once we run out of mask orders
        if (orderIndex >= shuffledOrders.Count)
        {
            enabled = false;
            gameManager.WinGame();
            
            return;
        }

        // Pick next order (no repeats)
        order = shuffledOrders[orderIndex];
        orderIndex++;

        // Pick NPC in a looping fashion
        def = shuffledNPCs[npcIndex];
        npcDefY = def.y;
        npcIndex = (npcIndex + 1) % shuffledNPCs.Count;

        npc = Instantiate(npcPrefab, new Vector3(startPoint.position.x, startPoint.position.y, 0), Quaternion.identity);
        npc.Initialize(def);
        npc.PlayIdleFirstFrame();

        // UI state at spawn
        submitButton.interactable = false;
        currentOrderText.text = "";
        npc.timerUI.SetVisible(false);

        state = State.Entering;
    }

    private void BeginHello()
    {
        state = State.Hello;

        string hello = RandomLine(def.helloLines);
        npc.Talk(hello, ComputeLineDuration(hello), angry: false);
    }

    private void BeginOrderIntro()
    {
        state = State.OrderIntro;

        // This is the "generic" personality line from NPCDefinition.orderLines
        // Example: "I'm looking for something nice..."
        string intro = RandomLine(def.orderLines);
        npc.Talk(intro, ComputeLineDuration(intro), angry: false);
    }

    private void BeginOrderRequest()
    {
        state = State.OrderRequest;

        // This is the specific request line from MaskOrderSO
        // Example: "I would like a 'fairy tale styled mask'."
        string req = $"I would like a <u><i>{order.displayName} mask</i></u>.";

        npc.Talk(req, ComputeLineDuration(req), angry: false);
    }

    private void BeginWaiting()
    {
        state = State.Waiting;

        // Start timer ONLY here (after order bubble finished)
        waitTotal = Mathf.Max(minWaitTime, baseWaitTime - customersServed * shrinkPerCustomer);
        waitRemaining = waitTotal;

        speakTimer = UnityEngine.Random.Range(waitingSpeakIntervalRange.x, waitingSpeakIntervalRange.y);

        currentOrderText.text = $"{def.npcName} is asking for a {order.displayName} mask";
        submitButton.interactable = true;

        npc.timerUI.SetVisible(true);
        npc.SetWaitingIdleMode(true);
        npc.UpdateTimer(waitRemaining, waitTotal);

        // NPC should NOT stay in talk animation while waiting
        npc.PlayIdleFirstFrame();
        
        if (maskManager != null)
        {
            // If your order has a specific base mask definition, pass it here.
            // Otherwise random:
            currentMask = maskManager.SpawnRandomMask();
        }
        else
        {
            Debug.LogError("NPCManager: maskManager not assigned.");
        }
    }

    private void TickWaiting()
    {
        waitRemaining -= Time.deltaTime;
        if (waitRemaining < 0f) waitRemaining = 0f;

        npc.UpdateTimer(waitRemaining, waitTotal);

        // Periodic waiting dialogue (only if bubble not already visible)
        speakTimer -= Time.deltaTime;
        if (speakTimer <= 0f && !npc.IsBubbleVisible)
        {
            speakTimer = UnityEngine.Random.Range(waitingSpeakIntervalRange.x, waitingSpeakIntervalRange.y);

            string w = RandomLine(def.waitingLines);
            npc.Talk(w, ComputeLineDuration(w), angry: false);
            npc.SetWaitingIdleMode(true);
        }

        // Timeout => forced 0
        if (waitRemaining <= 0f)
            FinishWithRating(0);
    }

    private void OnSubmit()
    {
        if (state != State.Waiting) return;

        submitButton.interactable = false;
        
        // Get mask from scene crafting zone
        if (currentMask == null)
        {
            // No mask crafted => 0 rating
            Debug.Log("No mask crafted, rating 0.");
            FinishWithRating(0);
            return;
        }
        
        int rating = EvaluateMask(currentMask); 
        FinishWithRating(rating);
    }

    private int EvaluateMask(CraftMask mask)
    {
        // Go over the children of the crafted mask and evaluate against order requirements.
        // Return 0, 1, or 2 based on how well the mask matches
        ItemObject[] attachedItems = mask.GetComponentsInChildren<ItemObject>();
        if (attachedItems == null || attachedItems.Length == 0) return 0;
        
        foreach (var item in attachedItems)
        {
            if (order.breakingItems.Contains(item.Definition)) {
                return 0; // found a tag that is not wanted
            }
            
            if (order.fulfillItems.Contains(item.Definition)) {
                return 2; // found a tag that is not wanted
            }
        }
        
        // Nothing exciting found
        return 1;
    }

    private void FinishWithRating(int rating)
    {
        if (state != State.Waiting) return;
        
        if (maskManager != null)
            maskManager.RemoveMask();
        currentMask = null;

        lastRating = Mathf.Clamp(rating, 0, 2);
        customersServed++;

        bool angry = lastRating != 2;
        string line = lastRating switch
        {
            2 => RandomLine(def.rate2Lines),
            1 => RandomLine(def.rate1Lines),
            _ => RandomLine(def.rate0Lines)
        };

        npc.Talk(line, ComputeLineDuration(line), angry);
        npc.SetWaitingIdleMode(false);

        if (rating == 0)
        {
            AngryNPCEvent?.Invoke();
        }
        state = State.React;
        
        // Update score
        gameManager.score += rating;
        gameManager.UpdateScore(rating);
    }

    private void BeginLeaving()
    {
        // Goodbye bubble first, then movement out
        string goodbye = RandomLine(def.goodbyeLines);
        npc.Talk(goodbye, ComputeLineDuration(goodbye), angry: lastRating != 2);

        // While leaving: hide HUD + timer and move out
        currentOrderText.text = "";
        submitButton.interactable = false;
        npc.timerUI.SetVisible(false);

        // Immediately go into leaving movement state; bubble will auto-hide by itself.
        state = State.Leaving;
    }

    private void EndNpcAndDelay()
    {
        if (npc != null)
        {
            Destroy(npc.gameObject);
            npc = null;
        }

        BeginDelay();
    }

    // ----------------- Helpers -----------------

    private void MoveNpcTowards(Vector3 target)
    {
        if (npc == null) return;

        npc.transform.position = Vector3.MoveTowards(
            npc.transform.position,
            target,
            moveSpeed * Time.deltaTime);
    }

    private bool IsNpcAt(Vector3 target)
    {
        if (npc == null) return false;
        return Vector3.SqrMagnitude(npc.transform.position - target) < 0.0004f;
    }

    private static string RandomLine(List<string> lines)
    {
        return lines[UnityEngine.Random.Range(0, lines.Count)];
    }

    private static float ComputeLineDuration(string richText)
    {
        // TMP tags ignored roughly
        int chars = StripTmpTags(richText).Length;
        float read = Mathf.Max(1.2f, chars / 18f);
        return read + 0.25f;
    }

    private static string StripTmpTags(string s)
    {
        bool inside = false;
        System.Text.StringBuilder sb = new();
        foreach (char c in s)
        {
            if (c == '<')
            {
                inside = true;
                continue;
            }

            if (c == '>')
            {
                inside = false;
                continue;
            }

            if (!inside) sb.Append(c);
        }

        return sb.ToString();
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}