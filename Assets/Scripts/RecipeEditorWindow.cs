using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using System.Collections.Generic;
using System.Linq;

public class RecipeEditorWindow : EditorWindow
{
    private RecipeDatabase database;

    //Category Inputs
    private string newCategoryName = "";
    private int newCategoryOrder = 0;

    //Item Inputs
    private string newItemName = "";
    private Sprite newItemIcon;

    //Recipe Inputs
    private string newRecipeName = "";
    private string newRecipeDescription = "";
    private int? newRecipeCost = null;
    private int? newRecipeDurability = null;

    private Item newRecipeOutputItem;
    private RecipeCategory selectedCategory;
    private List<ItemAmount> newRecipeIngredients = new();

    private Vector2 scroll;

    [MenuItem("Tools/Crafting Tool")]
    public static void OpenWindow()
    {
        GetWindow<RecipeEditorWindow>("Crafting Tool");
    }

    private void OnEnable()
    {
        LoadDatabase();
        if (database != null && database.categories.Count > 0)
            selectedCategory = database.categories[0];
    }

    private void LoadDatabase()
    {
        string[] guids = AssetDatabase.FindAssets("t:RecipeDatabase");
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            database = AssetDatabase.LoadAssetAtPath<RecipeDatabase>(path);
        }
    }

    private void OnGUI()
    {
        if (database == null)
        {
            EditorGUILayout.HelpBox("No RecipeDatabase found!", MessageType.Warning);
            if (GUILayout.Button("Create RecipeDatabase"))
                CreateDatabase();
            return;
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);

        DrawCategoryCreator();
        GUILayout.Space(20);

        DrawItemCreator();
        GUILayout.Space(20);

        DrawRecipeCreator();

        EditorGUILayout.EndScrollView();
    }

    //Category Creator
    private void DrawCategoryCreator()
    {
        EditorGUILayout.LabelField("Add Category", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");

        newCategoryName = EditorGUILayout.TextField("Category Name", newCategoryName);
        newCategoryOrder = EditorGUILayout.IntField("Order", newCategoryOrder);

        if (GUILayout.Button("Create Category"))
            CreateCategory();

        EditorGUILayout.EndVertical();
    }

    private void CreateCategory()
    {
        if(string.IsNullOrWhiteSpace(newCategoryName))
        {
            Debug.LogWarning("Category name cannot be empty");
            return;
        }

        string path = $"Assets/Crafting/Categories/{newCategoryName}.asset";
        path = AssetDatabase.GenerateUniqueAssetPath(path);

        RecipeCategory category = ScriptableObject.CreateInstance<RecipeCategory>();
        category.categoryName = newCategoryName;
        category.displayOrder = newCategoryOrder;

        AssetDatabase.CreateAsset(category, path);
        AssetDatabase.SaveAssets();

        database.categories.Add(category);
        EditorUtility.SetDirty(database);

        newCategoryName = "";
        newCategoryOrder = 0;
    }

    //Item Creator
    private void DrawItemCreator()
    {
        EditorGUILayout.LabelField("Add Item", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");

        newItemName = EditorGUILayout.TextField("Item Name", newItemName);
        newItemIcon = (Sprite)EditorGUILayout.ObjectField("Icon", newItemIcon, typeof(Sprite), false);

        if (GUILayout.Button("Create Item"))
            CreateItem();

        EditorGUILayout.EndVertical();
    }

    private void CreateItem()
    {
        if (string.IsNullOrWhiteSpace(newItemName))
        {
            Debug.LogWarning("Item name cannot be empty");
            return;
        }

        string path = $"Assets/Crafting/Items/{newItemName}.asset";
        path = AssetDatabase.GenerateUniqueAssetPath(path);

        Item item = ScriptableObject.CreateInstance<Item>();
        item.ItemName = newItemName;
        item.Icon = newItemIcon;

        AssetDatabase.CreateAsset(item, path);
        AssetDatabase.SaveAssets();

        EditorUtility.SetDirty(item);

        newItemName = "";
        newItemIcon = null;
    }

    //Recipe Creator
    private void DrawRecipeCreator()
    {
        EditorGUILayout.LabelField("Add Recipe", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");

        newRecipeName = EditorGUILayout.TextField("Recipe Name", newRecipeName);
        newRecipeDescription = EditorGUILayout.TextField("Description", newRecipeDescription);
        newRecipeCost = DrawOptionalInt("Cost", newRecipeCost);
        newRecipeDurability = DrawOptionalInt("Durability", newRecipeDurability);
        newRecipeOutputItem = (Item)EditorGUILayout.ObjectField("Output Item", newRecipeOutputItem, typeof(Item), false);

        //Category dropdown
        if (database.categories.Count > 0)
        {
            int index = database.categories.IndexOf(selectedCategory);
            index = EditorGUILayout.Popup("Category", index, database.categories.Select(c => c.categoryName).ToArray());
            selectedCategory = database.categories[index];
        }

        //Ingredient List
        GUILayout.Label("Ingredients:");
        DrawIngredientList(newRecipeIngredients);

        if (GUILayout.Button("Create Recipe"))
            CreateRecipe();

        EditorGUILayout.EndVertical();
    }

    private int? DrawOptionalInt(string label, int? value)
    {
        string input = EditorGUILayout.TextField(label, value?.ToString() ?? "");
        if (string.IsNullOrEmpty(input)) return null;

        if (int.TryParse(input, out int result))
            return Mathf.Max(0, result);

        return value;
    }

    private void DrawIngredientList(List<ItemAmount> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            list[i].item = (Item)EditorGUILayout.ObjectField(list[i].item, typeof(Item), false);
            list[i].amount = EditorGUILayout.IntField(list[i].amount);
            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                list.RemoveAt(i);
                return;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Add Ingredient"))
            list.Add(new ItemAmount());
    }

    private void CreateRecipe()
    {
        if (string.IsNullOrWhiteSpace(newRecipeName))
        {
            Debug.LogWarning("Recipe name cannot be empty.");
            return;
        }

        string path = $"Assets/Crafting/Recipes/{newRecipeName}.asset";
        path = AssetDatabase.GenerateUniqueAssetPath(path);

        Recipe recipe = ScriptableObject.CreateInstance<Recipe>();
        recipe.recipeName = newRecipeName;
        recipe.description = newRecipeDescription;
        recipe.cost = newRecipeCost;
        recipe.durability = newRecipeDurability;
        recipe.category = selectedCategory;
        recipe.outputItem = newRecipeOutputItem;
        recipe.ingredients = new List<ItemAmount>(newRecipeIngredients);
        recipe.learned = true;

        AssetDatabase.CreateAsset(recipe, path);
        AssetDatabase.SaveAssets();

        database.recipes.Add(recipe);
        EditorUtility.SetDirty(database);

        newRecipeName = "";
        newRecipeDescription = "";
        newRecipeCost = null;
        newRecipeDurability = null;
        newRecipeOutputItem = null;
        newRecipeIngredients.Clear();
    }

    private void CreateDatabase()
    {
        string path = EditorUtility.SaveFilePanelInProject("Create RecipeDatabase", "RecipeDatabase", "asset", "");

        if (string.IsNullOrEmpty(path)) return;

        RecipeDatabase db = ScriptableObject.CreateInstance<RecipeDatabase>();
        AssetDatabase.CreateAsset(db, path);
        AssetDatabase.SaveAssets();

        database = db;
    }
}