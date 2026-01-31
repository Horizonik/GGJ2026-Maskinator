using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI")] [SerializeField] private Image iconImage;

    [Header("Data (source of truth)")] [SerializeField]
    private ItemDefinition definition;

    public ItemDefinition Definition => definition;

    private ItemObject spawnedItemObject;
    private DraggableItem2D spawnedDrag;

    public void SetDefinition(ItemDefinition def)
    {
        definition = def;

        if (iconImage != null)
        {
            iconImage.sprite = def != null ? def.ButtonIcon : null;
            iconImage.preserveAspect = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (definition == null || definition.WorldPrefab == null) return;

        Vector3 worldPos = ScreenToWorld(eventData);

        GameObject go = Instantiate(definition.WorldPrefab, worldPos, Quaternion.identity);

        // Make sure the spawned object has ItemObject so it shows the ItemDefinition in inspector.
        spawnedItemObject = go.GetComponent<ItemObject>();
        if (spawnedItemObject == null)
            spawnedItemObject = go.AddComponent<ItemObject>();

        spawnedItemObject.SetDefinition(definition);

        // Drag behavior
        spawnedDrag = go.GetComponent<DraggableItem2D>();
        if (spawnedDrag == null)
            spawnedDrag = go.AddComponent<DraggableItem2D>();

        spawnedDrag.BeginExternalDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (spawnedDrag != null)
            spawnedDrag.ExternalDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (spawnedDrag != null)
        {
            spawnedDrag.EndExternalDrag(eventData);
            spawnedDrag = null;
            spawnedItemObject = null;
        }
    }

    private static Vector3 ScreenToWorld(PointerEventData eventData)
    {
        Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
        Vector3 world = cam.ScreenToWorldPoint(eventData.position);
        world.z = 0f;
        return world;
    }
}