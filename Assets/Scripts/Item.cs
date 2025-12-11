using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Crafting/Item")]
public class Item : ScriptableObject
{
    [Header("Basic Info")]
    public string ItemName;
    public Sprite Icon;

    [TextArea]
    public string description;

    [Header("Optional attributes")]
    public int maxStack = 64;
}
