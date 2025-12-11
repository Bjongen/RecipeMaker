using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RecipeDatabase", menuName = "Crafting/Recipe Database")]
public class RecipeDatabase : ScriptableObject
{
    public List<RecipeCategory> categories;
    public List<Recipe> recipes;
}
