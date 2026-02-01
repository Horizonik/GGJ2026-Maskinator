using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class MaskView : MonoBehaviour
{
    [SerializeField] private MaskDefinition definition;
    [SerializeField] private SpriteRenderer sr;

    public MaskDefinition Definition => definition;

    private void Awake()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        Apply();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        Apply();
    }
#endif

    public void SetDefinition(MaskDefinition def)
    {
        definition = def;
        Apply();
    }

    private void Apply()
    {
        if (sr == null) return;
        sr.sprite = definition != null ? definition.Sprite : null;
    }
}