using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Recipe", menuName = "Crafting/Recipe")]
public class Recipe : ScriptableObject
{
    public string recipeName;
    public Sprite icon;
    public RecipeCategory category;

    [TextArea]
    public string description;
    [Tooltip("Optional: Leave empty if this recipe has no durability.")]
    public int? durability;
    [Tooltip("Opional: Leave empty if this recipe has no cost.")]
    public int? cost;
    [Tooltip("If true, the player can see this recipe in-game.")]
    public bool learned = true;

    public List<ItemAmount> ingredients;
    public Item outputItem;

    private void OnValidate()
    {
        //make sure ingredient quantity > 0
        foreach (var ingredient in ingredients)
        {
            if (ingredient.amount < 1)
                ingredient.amount = 1;
        }

        //automatically merge duplicate ingredients together
        for (int i = 0; i<ingredients.Count; i++)
        {
            for (int j = i + 1; j < ingredients.Count; j++)
            {
                if (ingredients[i].item == ingredients[j].item)
                {
                    ingredients[i].amount += ingredients[j].amount;
                    ingredients.RemoveAt(j);
                    j--;
                }
            }
        }
    }
}
