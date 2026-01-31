using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform content;

    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private List<ItemDefinition> items = new();

    private readonly List<InventorySlotUI> spawned = new();

    private void Awake()
    {
        Rebuild();
        UpdateScrollEnabledHorizontal(); // or vertical depending on your current setup
    }


    private void OnRectTransformDimensionsChange()
    {
        UpdateScrollEnabledHorizontal();
    }

    public void Rebuild()
    {
        for (int i = spawned.Count - 1; i >= 0; i--)
            Destroy(spawned[i].gameObject);

        spawned.Clear();

        foreach (var def in items)
        {
            var slot = Instantiate(slotPrefab, content);
            slot.SetDefinition(def);
            spawned.Add(slot);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        UpdateScrollEnabledHorizontal();
    }


    private void UpdateScrollEnabledHorizontal()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        bool shouldScroll = content.rect.width > viewport.rect.width + 0.5f;
        scrollRect.horizontal = shouldScroll;

        if (scrollRect.horizontalScrollbar != null)
            scrollRect.horizontalScrollbar.gameObject.SetActive(shouldScroll);
    }
}