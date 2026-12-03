using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text iconText;

    public Ingredients itemIngredient { get; private set; }

    public void UpdateIngredientData(Ingredients val, Sprite icon, bool isProduct)
    {
        itemIngredient = val;
        iconImage.sprite = icon;
        string value = val.ToString();
        if (!isProduct)
        {
            value = $"{val}";
        }
        iconText.text = value.Replace("_", " ");
    }
    public void UpdateAbilityData(AbilityType type, Sprite icon)
    {
        itemIngredient = Ingredients.None;
        iconImage.sprite = icon;
        string value = type.ToString();
        iconText.text = value.Replace("_", " ");
    }
}
