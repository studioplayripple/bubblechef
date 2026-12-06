using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpawnedItem : MonoBehaviour
{
    [SerializeField] private Image bubbleImage;
    [SerializeField] private Sprite originSprite;
    public CircleCollider2D circleCollider;
    public RectTransform holder;
    [SerializeField] private RectTransform container;
    [SerializeField] private GameObject particleEfect;
    [SerializeField] private Animator animator;
    [SerializeField] private Image freezeSprite;
    [SerializeField] private Text freezeHitText;
    [SerializeField] private ParticleSystem frozeHitEfect;
    [SerializeField] private AudioSource freezeHit;

    private float colliderRad;
    private float padding;
    private float yVal;
    private ItemManager itemManager = null;
    public ItemCategory CurrentCatagoty { get { return category; } }
    private ItemCategory category;
    public ItemCategory SecondaryCatagory { get; private set; } = ItemCategory.None;
    private int[] damageCounts = new int[2] { 3, 5 };
    private int curerntHitCount = 0;
    public AbilityType CurrentAbility { get { return currentAbility; } }
    private AbilityType currentAbility;

    private List<Ingredients> currentIngredients = new List<Ingredients>();
    private List<Item> items = new List<Item>();
    private SpawnManager spawnManager = null;
    public void SetUp(ItemCategory c, Vector2 pos, SpawnManager spawnmanager, AbilityType abilityType)
    {
        HintStatus(false);
        curerntHitCount = 0;
        freezeSprite.gameObject.SetActive(false);
        bubbleImage.sprite = originSprite;
        particleEfect.SetActive(false);
        particleEfect.SetActive(false);
        category = c;
        currentAbility = abilityType;
        if (holder == null)
            holder = GetComponent<RectTransform>();
        if (itemManager == null)
            itemManager = ItemManager.Instance;
        holder.anchoredPosition = new Vector3(pos.x, pos.y, 0);
        spawnManager = spawnmanager;
    }
    public void SetupChildItems(Item child)
    {
        Ingredients ingredients = child.itemIngredient;
        if(ingredients != Ingredients.None)
            currentIngredients.Add(ingredients);
        child.transform.SetParent(container);
        items.Add(child);
        SetUpRect();
    }

    public void RemoveChildItems(int index)
    {
        items.RemoveAt(index);
        currentIngredients.RemoveAt(index);
        SetUpRect();
    }

    private void SetUpRect()
    {
        if(items.Count >= 1)
            ArrangeChildren();
    }
    private void ArrangeChildren()
    {
        int count = container.childCount;

        BubbleSizeData data = new BubbleSizeData();
        if (itemManager)
        {
            data = itemManager.GetBubbleSizeData(count - 1);
        }
        holder.sizeDelta = Vector2.one * data.size;
        colliderRad = data.colliderRad;
        circleCollider.radius = colliderRad + 10;
        padding = data.paddinVal;
        yVal = data.yValue;
        Invoke(nameof(ResSetColiderRadius), 1f);
        switch (count)
        {
            case 2:
                ArrangeHorizontal();
                break;

            case 3:
                ArrangeTriangle();
                break;

            case 4:
                ArrangeSquare();
                break;

            default:
                ArrangeSolo();
                break;
        }
    }

    private void ResSetColiderRadius()
    {
        circleCollider.radius = colliderRad;
    }
    private void ArrangeSolo()
    {
        SetPosition(0, new Vector2(0, yVal));
    }

    private void ArrangeHorizontal()
    {
        float width = holder.rect.width;
        float spacing = width * padding;

        SetPosition(0, new Vector2(-spacing, yVal));
        SetPosition(1, new Vector2(spacing, yVal));
    }

    private void ArrangeTriangle()
    {
        float width = holder.rect.width;
        float height = holder.rect.height;

        float x = width * padding;
        float y = height * padding;
        float topY = y + yVal;
        float downY = y - yVal;
        // Top
        SetPosition(0, new Vector2(0, topY));

        // Bottom left
        SetPosition(1, new Vector2(-x, -downY));

        // Bottom right
        SetPosition(2, new Vector2(x, -downY));
    }

    private void ArrangeSquare()
    {
        float width = holder.rect.width;
        float height = holder.rect.height;

        float x = width * padding;
        float y = height * padding;

        float topY = y + yVal;
        float downY = y - yVal;

        SetPosition(0, new Vector2(-x, topY));
        SetPosition(1, new Vector2(x, topY));
        SetPosition(2, new Vector2(-x, -downY));
        SetPosition(3, new Vector2(x, -downY));
    }

    private void SetPosition(int index, Vector2 pos)
    {
        RectTransform child = container.GetChild(index) as RectTransform;
        if (child != null)
        {
            child.anchoredPosition3D = new Vector3(pos.x, pos.y, 0);
        }
    }

    public int ItemCount()
    {
        return items.Count;
    }

    public bool HasIngreedient(Ingredients ingredients)
    {
        return currentIngredients.Contains(ingredients);
    }

    public Item CurrentChildItem(int index)
    {
        Item item = null;
        if(items.Count > index)
        {
            item = items[index];
        }
        return item;
    }

    public List<Ingredients> CurrentIngredients()
    {
        return currentIngredients;
    }

    public void ButtonDown()
    {
        int count = items.Count;
        if (itemManager.CurrentGameStatus == GameStatus.Running)
        {
            if (spawnManager.abilityManager.AbilityCode >= 0)
            {
                if (spawnManager.abilityManager.AbilityCode == 0 && count >= 2 && SecondaryCatagory == ItemCategory.None)
                {
                    spawnManager.UsedAbility(0, this, count);
                }
                else if (spawnManager.abilityManager.AbilityCode == 1 && SecondaryCatagory == ItemCategory.None)
                {
                    spawnManager.UsedAbility(1, this, count);
                }
                else if (spawnManager.abilityManager.AbilityCode == 2 && SecondaryCatagory == ItemCategory.None)
                {
                    spawnManager.UsedAbility(2, this, count);
                }
                else if (spawnManager.abilityManager.AbilityCode == 3 &&
                    (SecondaryCatagory == ItemCategory.Freeze || SecondaryCatagory == ItemCategory.Locked))
                {
                    spawnManager.UsedAbility(3, this, count);
                }
                else
                {
                    spawnManager.UsedAbility(-1, this, count);
                }
            }
            else
            {
                if (SecondaryCatagory == ItemCategory.None && count <= 2)
                {
                    spawnManager.SpawnedOriginItem = this;
                    itemManager.CurrentGameStatus = GameStatus.Hold;
                }
            }
        }
    }


    public void ButtonUp()
    {
        if (SecondaryCatagory == ItemCategory.None)
        {
            if (itemManager)
            {
                if (itemManager.CurrentGameStatus == GameStatus.Hold)
                {
                    spawnManager.CheckForSpawnedItem();
                }
            }
        }
    }
    public void SetSecondaryCatagory(ItemCategory cat)
    {
        SecondaryCatagory = cat;
        int index = (int)cat - 5;
        curerntHitCount = damageCounts[index];
        MatchDamage(0);
    }

    public void MatchDamage(int num)
    {
        if(curerntHitCount > num)
        {
            curerntHitCount -= num;
            if(num > 0)
                freezeHit.Play();
            freezeHitText.text = $"{curerntHitCount}";
        }
        else
        {
            freezeHit.Play();
            frozeHitEfect.Play();
            curerntHitCount = 0;
            SecondaryCatagory = ItemCategory.None;
            freezeSprite.gameObject.SetActive(false);
            bubbleImage.sprite = originSprite;
        }
        if (itemManager && curerntHitCount > 0)
        {
            Sprite sp = itemManager.SecondarySprite(SecondaryCatagory, curerntHitCount);
            if (SecondaryCatagory == ItemCategory.Freeze)
            {
                sp = itemManager.SecondarySprite(ItemCategory.Freeze, curerntHitCount - 1);
                if (sp != null)
                {
                    freezeSprite.gameObject.SetActive(true);
                    bubbleImage.sprite = sp;
                    freezeSprite.sprite = sp;
                }
            }
        }
    }

    public void DestroyObject(float time)
    {
        particleEfect.SetActive(true);
        holder.DOScale(0f, 0.5f);
        foreach (var item in items)
        {
            if (item != null)
            {
                item.gameObject.SetActive(false);
            }
        }
        Invoke(nameof(DestroyDelay), time);
    }
    private void DestroyDelay()
    {
        Destroy(gameObject);
    }

    public void AbilityAddEfect(int index, Vector2 pos, AbilityManager abm)
    {
        transform.DOMove(pos, 0.5f).OnComplete(() =>
        {
            abm.CheckAbilityCount(index, 1);
            DestroyDelay();
        });
    }

    public void HintStatus(bool status)
    {
        animator.SetBool("LoopPlay", status);
    }

}
