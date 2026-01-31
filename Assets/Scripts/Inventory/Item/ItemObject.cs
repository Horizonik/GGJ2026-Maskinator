using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemObject : MonoBehaviour
{
    [SerializeField] private ItemDefinition definition;

    [Header("Normalize Size (world units)")] [SerializeField]
    private bool normalizeSize = true;

    [SerializeField] private float targetWorldHeight = 1.0f;

    private SpriteRenderer sr;
    
    public ItemDefinition Definition => definition;
    
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetDefinition(ItemDefinition def)
    {
        definition = def;
        Apply();
    }

    private void Apply()
    {
        if (definition == null) return;

        if (sr == null) sr = GetComponent<SpriteRenderer>();
        sr.sprite = definition.Icon; // or definition.WorldSprite

        if (normalizeSize)
            NormalizeToHeight(targetWorldHeight);

        FitBoxColliderToSprite();
    }

    private void NormalizeToHeight(float heightWorldUnits)
    {
        if (sr.sprite == null) return;

        float spriteHeight = sr.sprite.bounds.size.y;
        if (spriteHeight <= 0.0001f) return;

        float s = heightWorldUnits / spriteHeight;
        transform.localScale = new Vector3(s, s, 1f);
    }
    
    private void FitBoxColliderToSprite()
    {
        var box = GetComponent<BoxCollider2D>();
        if (box == null) box = gameObject.AddComponent<BoxCollider2D>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null) return;

        // Sprite bounds are in local space (world-units at scale=1)
        box.size = sr.sprite.bounds.size;
        box.offset = sr.sprite.bounds.center;
    }
}