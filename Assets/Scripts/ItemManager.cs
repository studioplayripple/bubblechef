using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public enum AbilityType
{
    None,
    Scissor,
    Wand,
    Magnet,
    Hammer
}

[Serializable]
public enum GameStatus
{
    Hold,
    Running,
    Over
}

[Serializable]
public class BubbleSizeData
{
    public float size;
    public float colliderRad;
    public float paddinVal;
    public float yValue;
}
[Serializable]
public enum ItemCategory
{
    None,
    Numbers,
    Words,
    Items,
    Abilities,
    Freeze,
    Locked
}

[Serializable]
public enum Products
{
    None, Pizza, Burger, Taco, Pasta, Sandwich, Noodles, FriedRice, Burrito, Sushi, Pancake, Waffle, Cake, Cookies,
    Donut, IceCream, Fries, HotDog, Salad, Soup, Cupcake, Cola
}

[Serializable]
public enum Ingredients
{
    None, Flour, Egg, Milk, Sugar, Cheese, Tomato, Potato, Rice, Pasta, Bread, Bun, Lettuce, Cucumber, Meat, Fish, 
    Beans, Butter, Cream, Chocolate, Onion, Oil, Salt, Sauce, Dough, Tortilla, Sausage, Seaweed, Vegies, Mustard, Water, Soup_Mix, Cola_Powder, Noodles
}
[Serializable]
public class IngredientData
{
    public Ingredients ingredient;
    public Sprite ingredientSprite;
}
[Serializable]
public class AbilityData
{
    public AbilityType abilityType;
    public Sprite abilitySprite;
}
[Serializable]
public class SecondaryData
{
    public ItemCategory catagory;
    public Sprite[] stageSprite;
}

[Serializable]
public class ProductDataClass
{
    public ItemCategory category;
    public Products product;
    public Sprite productSprite;
    public Ingredients[] requiredIngredients;
}

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;
    public GameStatus CurrentGameStatus = GameStatus.Hold;
    [SerializeField] private BubbleSizeData[] bubbleSizeDatas;
    public int BubbleCount { get { return bubbleSizeDatas.Length; } }
    [SerializeField] private ProductDataClass[] productDataClasses;
    [SerializeField] private IngredientData[] ingredients;
    [SerializeField] private AbilityData[] abilityDatas;
    [SerializeField] private SecondaryData[] secondaryDatas;
    [SerializeField] private TargetClass[] TargetClassDatas;


    public static readonly string FirstplayPref = "FirstplayPref";
    public static readonly string LevelIntPref = "LevelIntPref";
    public static readonly string TutorialPref = "TutorialPref";
    public static readonly string AbilityTutorialPref = "AbilityTutorialPref";

    public static readonly string PlayerXpPref = "PlayerXpPref";
    public static readonly string ScissorAbilityPref = "ScissorAbilityPref";
    public static readonly string WandAbilityPref = "WandAbilityPref";
    public static readonly string MagnetAbilityPref = "MagnetAbilityPref";
    public static readonly string HammerAbilityPref = "HammerAbilityPref";

    private void Awake()
    {
        if(Instance == null)
            Instance = this;
    }

    public TargetClass LevelTargetData(int level)
    {
        TargetClass data = new TargetClass();
        if(level >= TargetClassDatas.Length)
        {
            level = TargetClassDatas.Length - 1;
        }
        int targetcount = TargetClassDatas[level].targetData.Length;
        TargetData[] targetData = new TargetData[targetcount];
        for (int i = 0; i < targetcount; i++)
        {
            TargetData dt = new TargetData()
            {
                category = TargetClassDatas[level].targetData[i].category,
                product = TargetClassDatas[level].targetData[i].product,
                targetCount = TargetClassDatas[level].targetData[i].targetCount
            };
            targetData[i] = dt;
        }
        int targetcount1 = TargetClassDatas[level].secondTargetData.Length;
        SecondaryTargetData[] secondTargetData = new SecondaryTargetData[targetcount1];
        for (int i = 0; i < targetcount1; i++)
        {
            secondTargetData[i] = TargetClassDatas[level].secondTargetData[i];
        }
        int targetcount2 = TargetClassDatas[level].spawnedAbilities.Length;
        AbilityClass[] spawnedAbilities = new AbilityClass[targetcount2];
        for (int i = 0; i < targetcount2; i++)
        {
            spawnedAbilities[i] = TargetClassDatas[level].spawnedAbilities[i];
        }
        data.bubbleSize = TargetClassDatas[level].bubbleSize;
        data.targetData = targetData;
        data.secondTargetData = secondTargetData;
        data.spawnedAbilities = spawnedAbilities;
        return data;
    }

    public BubbleSizeData GetBubbleSizeData(int index)
    {
        if (index >= bubbleSizeDatas.Length)
            return null;
        BubbleSizeData data = new BubbleSizeData();
        data.size = bubbleSizeDatas[index].size;
        data.colliderRad = bubbleSizeDatas[index].colliderRad;
        data.paddinVal = bubbleSizeDatas[index].paddinVal;
        data.yValue = bubbleSizeDatas[index].yValue;
        return data;
    }

    public List<Ingredients> TargetClassingredients(Products product)
    {
        List<Ingredients> required = new List<Ingredients>();

        for (int i = 0; i < productDataClasses.Length; i++)
        {
            if (productDataClasses[i].product == product)
            {
                foreach (var item in productDataClasses[i].requiredIngredients)
                {
                    Ingredients req = item;
                    required.Add(req);
                }
            }
        }

        return required;
    }

    public Sprite ProductIcon(Products code)
    {
        Sprite sp = null;
        foreach (var item in productDataClasses)
        {
            if (item.product == code)
            {
                return item.productSprite;
            }
        }
        return sp;
    }
    public Sprite IngredientIcon(Ingredients code)
    {
        Sprite sp = null;
        foreach (var item in ingredients)
        {
            if (item.ingredient == code)
            {
                return item.ingredientSprite;
            }
        }
        return sp;
    }
    public Sprite AbilityIcon(AbilityType code)
    {
        Sprite sp = null;
        foreach (var item in abilityDatas)
        {
            if (item.abilityType == code)
            {
                return item.abilitySprite;
            }
        }
        return sp;
    }

    public Sprite SecondarySprite(ItemCategory code, int index = 0)
    {
        Sprite sp = null;
        foreach (var item in secondaryDatas)
        {
            if (item.catagory == code)
            {
                if (item.stageSprite.Length > index)
                {
                    return item.stageSprite[index];
                }
                else
                {
                    return item.stageSprite[0];
                }
            }
        }
        return sp;
    }
}
