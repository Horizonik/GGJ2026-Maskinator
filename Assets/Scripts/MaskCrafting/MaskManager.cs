using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MaskManager : MonoBehaviour
{
    [Header("UI")] public Image saveError;
    public ColorPickerControl colorControl;
    public Sprite [] spriteSheet;

    [Header("Input")] public InputActionReference click;
    public InputActionReference pause;

    [Header("Mask Spawning")] [SerializeField]
    private CraftMask maskPrefab;

    [SerializeField] private Transform maskSpawnPoint; // simplest spawn location
    [SerializeField] private List<MaskDefinition> availableMaskDefinitions = new();

    [Header("References")] [SerializeField]
    private NPCManager npcManager;

    public CraftMask CurrentMask { get; private set; }

    private void Start()
    {
        if (saveError != null) saveError.enabled = false;
    }

    private void OnEnable()
    {
        if (pause != null) pause.action.performed += QuitGame;
        if (click != null) click.action.performed += ChangeMaskColor;
    }

    private void OnDisable()
    {
        if (pause != null) pause.action.performed -= QuitGame;
        if (click != null) click.action.performed -= ChangeMaskColor;
    }

    private void QuitGame(InputAction.CallbackContext context)
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ToggleColorControl()
    {
        if (colorControl == null) return;
        colorControl.gameObject.SetActive(!colorControl.gameObject.activeInHierarchy);
    }

    private void ChangeMaskColor(InputAction.CallbackContext context)
    {
        if (colorControl == null || !colorControl.gameObject.activeInHierarchy) return;

        var cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit.collider != null)
        {
            var sr = hit.collider.GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.color = colorControl.currentColor;
        }
    }

    // ------------------- Public API -------------------

    /// <summary>Spawn a new mask. If def is null, chooses random from available list.</summary>
    public CraftMask SpawnMask(MaskDefinition def = null)
    {
        RemoveMask(); // ensure one mask at a time

        if (maskPrefab == null)
        {
            Debug.LogError("MaskManager: maskPrefab not assigned.");
            return null;
        }

        if (maskSpawnPoint == null)
        {
            Debug.LogError("MaskManager: maskSpawnPoint not assigned.");
            return null;
        }

        var chosen = def != null ? def : GetRandomDefinition();
        if (chosen == null)
        {
            Debug.LogError("MaskManager: No MaskDefinition available to spawn.");
            return null;
        }

        CurrentMask = Instantiate(maskPrefab, maskSpawnPoint.position, Quaternion.identity);

        // Apply definition sprite
        var view = CurrentMask.GetComponent<MaskView>();
        if (view == null)
        {
            Debug.LogError("MaskManager: Spawned mask prefab is missing MaskView component.", CurrentMask);
        }
        else
        {
            view.SetDefinition(chosen);
        }

        // Let NPCManager know this is the current mask
        if (npcManager != null)
            npcManager.currentMask = CurrentMask;

        return CurrentMask;
    }

    /// <summary>Spawn a random mask from available definitions.</summary>
    public CraftMask SpawnRandomMask() => SpawnMask(null);

    /// <summary>Removes the current mask and its attached items.</summary>
    public void RemoveMask()
    {
        if (CurrentMask == null) return;

        // Destroy mask GameObject (children items will be destroyed too)
        Destroy(CurrentMask.gameObject);
        CurrentMask = null;

        if (npcManager != null)
            npcManager.currentMask = null;
    }

    // ------------------- Helpers -------------------

    private MaskDefinition GetRandomDefinition()
    {
        if (availableMaskDefinitions == null || availableMaskDefinitions.Count == 0)
            return null;

        // Optionally: filter out null entries
        for (int tries = 0; tries < availableMaskDefinitions.Count; tries++)
        {
            var def = availableMaskDefinitions[Random.Range(0, availableMaskDefinitions.Count)];
            if (def != null) return def;
        }

        return null;
    }
}