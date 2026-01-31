using UnityEngine;

[CreateAssetMenu(menuName = "Crafting/Mask Definition")]
public sealed class MaskDefinition : ScriptableObject
{
    [SerializeField] private string maskId;
    [SerializeField] private Sprite sprite;

    [Header("Collider")]
    [SerializeField] private bool autoRebuildPolygonCollider = true;

    public string MaskId => maskId;
    public Sprite Sprite => sprite;
    public bool AutoRebuildPolygonCollider => autoRebuildPolygonCollider;
}