using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public sealed class CraftMask : MonoBehaviour
{
    [Header("Craft Area (must be Trigger)")] [SerializeField]
    private Collider2D craftArea;

    // Items currently overlapping the craft area
    private readonly HashSet<DraggableItem2D> overlapping = new();

    private void Awake()
    {
        if (craftArea == null)
            craftArea = GetComponent<Collider2D>();

        if (craftArea == null)
        {
            Debug.LogError($"[{nameof(CraftMask)}] Missing Collider2D on {name}.", this);
            return;
        }

        if (!craftArea.isTrigger)
            Debug.LogWarning($"[{nameof(CraftMask)}] craftArea collider should have IsTrigger = ON.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var item = other.GetComponentInParent<DraggableItem2D>();
        if (item == null) return;

        if (overlapping.Add(item))
        {
            item.Dropped += OnItemDropped;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var item = other.GetComponentInParent<DraggableItem2D>();
        if (item == null) return;

        if (overlapping.Remove(item))
        {
            item.Dropped -= OnItemDropped;
        }
    }

    private void OnDisable()
    {
        // Prevent dangling event subscriptions if mask is disabled/destroyed
        foreach (var item in overlapping)
        {
            if (item != null)
                item.Dropped -= OnItemDropped;
        }

        overlapping.Clear();
    }

    private void OnItemDropped(DraggableItem2D item)
    {
        if (item == null) return;

        // If item was dropped while overlapping this mask, attach it
        if (overlapping.Contains(item))
        {
            Attach(item);
            return;
        }

        // If item was attached to this mask and dropped outside, destroy it
        if (item.AttachedMask == this)
        {
            Destroy(item.gameObject);
        }
    }

    private void Attach(DraggableItem2D item)
    {
        // Parent under the mask, keep world position
        item.transform.SetParent(transform, worldPositionStays: true);

        // Record ownership so "drop outside" can delete later
        item.AttachedMask = this;
    }
}