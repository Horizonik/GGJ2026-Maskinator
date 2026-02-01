using UnityEngine;

[CreateAssetMenu(menuName = "Game/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite buttonIcon;
    [SerializeField] private GameObject worldPrefab;

    public string Id => id;
    public Sprite Icon => icon;
    
    public Sprite ButtonIcon => buttonIcon;
    public GameObject WorldPrefab => worldPrefab;
}