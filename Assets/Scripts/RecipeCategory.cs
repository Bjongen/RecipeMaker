using UnityEngine;

[CreateAssetMenu(fileName = "RecipeCategory", menuName = "Crafting/Category")]
public class RecipeCategory : ScriptableObject
{
    public string categoryName;
    public int displayOrder;
}
