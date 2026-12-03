using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetShowUI : MonoBehaviour
{
    public Image targetIcon;
    public RectTransform trayRect;
    [SerializeField] private Text targetCount;
    [SerializeField] private Image[] ingredientsImages;

    private ItemManager itemManager = null;
    private int totalCount = 0;
    
    public void SetUp(TargetData targetData)
    {
        if(itemManager == null)
            itemManager = ItemManager.Instance;
        List<Ingredients> ingredients = itemManager.TargetClassingredients(targetData.product);
        Sprite targeticon = itemManager.ProductIcon(targetData.product);
        targetIcon.sprite = targeticon;
        totalCount = targetData.targetCount;
        TargetCountUpdate(totalCount);
        for (int i = 0; i < ingredientsImages.Length; i++)
        {
            ingredientsImages[i].gameObject.SetActive(false);
            if (i < ingredients.Count)
            {
                ingredientsImages[i].sprite = itemManager.IngredientIcon(ingredients[i]);
                ingredientsImages[i].gameObject.SetActive(true);
            }
        }
    }

    public void TargetCountUpdate(int count)
    {
        targetCount.text = $"{totalCount - count}/{totalCount}";
    }
}
