using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Mask Order")]
public class MaskOrderSO : ScriptableObject
{
    public string displayName;

    public List<ItemDefinition> fulfillItems;
    public List<ItemDefinition> breakingItems;
}