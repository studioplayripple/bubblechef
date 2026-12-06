using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class SecondaryTargetData
{
    public ItemCategory category;
    public int targetCount;
}


[Serializable]
public class TargetData
{
    public ItemCategory category;
    public Products product;
    public int targetCount;
}
[Serializable]
public class TargetClass
{
    public float bubbleSize;
    public TargetData[] targetData;
    public SecondaryTargetData[] secondTargetData;
    public AbilityClass[] spawnedAbilities;
}
[Serializable]
public class AbilityClass
{
    public AbilityType abilityType;
    public int abilityCount;
}

public class SpawnManager : MonoBehaviour
{
    public RectTransform holder;


    public SpawnedItem spawnedItemPrefab;
    public Item itemPrefab;
    public AbilityManager abilityManager;
    [SerializeField] private AudioSource popSFX;


    private TargetClass targetClass = null;
    private int objectCount;
    private float minSpacing = 80f;
    private float padding = 50f;


    private float moveSpeed = 350f;
    private ItemManager itemManager;

    private List<SpawnedItem> spawnedItems = new List<SpawnedItem>();
    private List<SpawnedItem> spawnedAbilityItems = new List<SpawnedItem>();
    private bool isSecondaryTarget = false;

    public SpawnedItem SpawnedOriginItem { set { originItem = value; } }
    private SpawnedItem originItem;
    private UIManager uiManager;
    private SpawnedItem hintOneItem, hintTwoItem;
    private float inactiveTimeLimit;
    private float lastActivityTime;
    private bool isTimerActive;

    private int gameStatus = -1;

    private int scoreValue = 15;
    private int levelNum, totalScore, scoreMultiplier, playerXP;
    int tutorialNum, abilityTuteNum;
    private bool isAbilityTuteActive;

    private void Start()
    {
        itemManager = ItemManager.Instance;
        uiManager = UIManager.Instance;

        //PlayerPrefs.SetInt(ItemManager.FirstplayPref, 0);
        //PlayerPrefs.SetInt(ItemManager.LevelIntPref, 12);


        int scissor = PlayerPrefs.GetInt(ItemManager.ScissorAbilityPref);
        int wand = PlayerPrefs.GetInt(ItemManager.WandAbilityPref);
        int magnet = PlayerPrefs.GetInt(ItemManager.MagnetAbilityPref);
        int hammer = PlayerPrefs.GetInt(ItemManager.HammerAbilityPref);
        levelNum = PlayerPrefs.GetInt(ItemManager.LevelIntPref);
        playerXP = PlayerPrefs.GetInt(ItemManager.PlayerXpPref);
        tutorialNum = PlayerPrefs.GetInt(ItemManager.TutorialPref, 0);
        abilityTuteNum = PlayerPrefs.GetInt(ItemManager.AbilityTutorialPref, 0);
        isAbilityTuteActive = false;
        inactiveTimeLimit = 5f;
        int firatplay = PlayerPrefs.GetInt(ItemManager.FirstplayPref);
        if(firatplay == 0)
        {
            inactiveTimeLimit = 2f;
            tutorialNum = 0;
            abilityTuteNum = -1;
            levelNum = 0;
            playerXP = 0;
            scissor = 2;
            wand = 2;
            magnet = 1;
            hammer = 1;
            PlayerPrefs.SetInt(ItemManager.ScissorAbilityPref, scissor);
            PlayerPrefs.SetInt(ItemManager.WandAbilityPref, wand);
            PlayerPrefs.SetInt(ItemManager.MagnetAbilityPref, magnet);
            PlayerPrefs.SetInt(ItemManager.HammerAbilityPref, hammer);
            PlayerPrefs.SetInt(ItemManager.LevelIntPref, levelNum);
            PlayerPrefs.SetInt(ItemManager.PlayerXpPref, playerXP);
            PlayerPrefs.SetInt(ItemManager.TutorialPref, tutorialNum);
            PlayerPrefs.SetInt(ItemManager.AbilityTutorialPref, abilityTuteNum);
            PlayerPrefs.SetInt(ItemManager.FirstplayPref, 10);
        }

        if (abilityManager)
        {
            int[] abilitycounts = new int[4] { scissor, wand, magnet, hammer };
            abilityManager.SetUp(abilitycounts, levelNum);
        }

        if (itemManager)
            targetClass = itemManager.LevelTargetData(levelNum);

        totalScore = 0;
        SpawnTargetItem();
        Invoke(nameof(CheckForAnyMatch), 0.6f);
        Invoke(nameof(ShowTutorial), 1f);
        Invoke(nameof(AbilityTutorialShow), 1f);
        ResetActivityTimer();
    }
    private void Update()
    {
        if (isTimerActive)
        {
            if(lastActivityTime < inactiveTimeLimit)
            {
                lastActivityTime += Time.deltaTime;
            }
            else
            {
                isTimerActive = false;
                ShowTutorial();
                ShowHint();
            }
        }

        if(isAbilityTuteActive && Input.GetMouseButtonDown(0))
        {
            isAbilityTuteActive = false;
            string[] data = new string[2];
            uiManager.ActiveAbilityTute(isAbilityTuteActive, data, null);
        }
    }
    private int GetPercentageRandom(int max, int count, int num)
    {
        int[] trueRand = new int[7] { 1, 1, 1, 2, 2, 2, 3 };
        int maxRand = 3;
        if(max == 3)
        {
            if(count < 10)
            {
                maxRand = 4;
            }
            else
                maxRand = 6;

        }
        else
        {
            if (max == 4 && count > 5)
            {
                maxRand = trueRand.Length;
            }
        }
        int rand = UnityEngine.Random.Range(0, maxRand);
        int val = trueRand[rand];
        if(val >= count && num < 0)
        {
            val = count;
        }
        else
        {
            if(max == 3 && num >= 0)
            {
                val = 2;
            }else if(max == 4 && num >= 0)
            {
                val = 3;
            }
        }
        return val;
    }
    private void SpawnTargetItem()
    {
        if (targetClass != null)
        {
            if(uiManager)
                uiManager.SetUp(targetClass.targetData, levelNum, playerXP);

            float bubbleSize = targetClass.bubbleSize;
            List<Item> spitems = new List<Item>();
            for (int i = 0; i < targetClass.targetData.Length; i++)
            {
                spitems.Clear();
                int count = targetClass.targetData[i].targetCount;
                List<Ingredients> required = itemManager.TargetClassingredients(targetClass.targetData[i].product);
                for (int j = 0; j < count; j++)
                {
                    
                    foreach (var item in required)
                    {
                        Item thisitem = Instantiate(itemPrefab, holder);
                        thisitem.transform.localScale = Vector3.one * bubbleSize;
                        Sprite icon = itemManager.IngredientIcon(item);
                        thisitem.UpdateIngredientData(item, icon, targetClass.targetData[i].category == ItemCategory.Items);
                        spitems.Add(thisitem);
                    }
                }
                int secndary = SecondaryCount();
                int maxitter = spitems.Count;
                int maxRand = required.Count;
                int rand = GetPercentageRandom(maxRand, spitems.Count, secndary);
                if (required.Count <= 3)
                {
                    rand = 1;
                }
                List<Ingredients> curIngre = new List<Ingredients>();
                while (true)
                {
                    if (maxitter > 0)
                    {
                        SpawnedItem sp = Instantiate(spawnedItemPrefab, holder);
                        sp.transform.localScale = Vector3.one * bubbleSize;
                        Vector2 pos = holder.anchoredPosition;
                        sp.SetUp(targetClass.targetData[i].category, pos, this, AbilityType.None);
                        secndary--;
                        spawnedItems.Add(sp);
                        curIngre.Clear();
                        for (int k = 0; k < rand; k++)
                        {
                            int ran = UnityEngine.Random.Range(0, spitems.Count);
                            Item itetm = spitems[ran];
                            int max = 50;
                            while (max > 0)
                            {
                                if (!curIngre.Contains(itetm.itemIngredient))
                                {
                                    break;
                                }
                                else
                                {
                                    max--;
                                    ran = UnityEngine.Random.Range(0, spitems.Count);
                                    itetm = spitems[ran];
                                }
                            }
                            if (!curIngre.Contains(itetm.itemIngredient))
                            {
                                curIngre.Add(itetm.itemIngredient);
                                sp.SetupChildItems(itetm);
                                spitems.RemoveAt(ran);
                                maxitter--;
                            }
                        }
                        if (spitems.Count > 3 && required.Count > 2)
                        {
                            rand = GetPercentageRandom(maxRand, spitems.Count, secndary);
                        }
                        else
                        {
                            if(spitems.Count > 0)
                                rand = 1;
                            else 
                                break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
            }

            for (int i = 0; i < targetClass.spawnedAbilities.Length; i++)
            {
                int count = targetClass.spawnedAbilities[i].abilityCount;
                AbilityType type = targetClass.spawnedAbilities[i].abilityType;
                for (int j = 0; j < count; j++)
                {
                    SpawnedItem sp = Instantiate(spawnedItemPrefab, holder);
                    Vector2 pos = holder.anchoredPosition;
                    sp.SetUp(ItemCategory.Abilities, pos, this, type);

                    Item thisitem = Instantiate(itemPrefab, holder);
                    thisitem.transform.localScale = Vector3.one * bubbleSize;
                    Sprite icon = itemManager.AbilityIcon(type);
                    thisitem.UpdateAbilityData(type, icon);
                    spawnedAbilityItems.Add(sp);
                    sp.SetupChildItems(thisitem);
                }
            }

            for (int i = 0; i < targetClass.secondTargetData.Length; i++)
            {
                int count = targetClass.secondTargetData[i].targetCount;
                if (targetClass.secondTargetData[i].category != ItemCategory.None) 
                {
                    foreach (var item in spawnedItems)
                    {
                        List<Ingredients> ingredients = item.CurrentIngredients();
                        if (ingredients.Count > 1)
                        {
                            if (count > 0)
                            {
                                isSecondaryTarget = true;
                                item.SetSecondaryCatagory(targetClass.secondTargetData[i].category);
                                count--;
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            Re_Position_InstaItems();
            itemManager.CurrentGameStatus = GameStatus.Running;
        }
    }

    private int SecondaryCount()
    {
        int num = -1;
        for (int i = 0; i < targetClass.secondTargetData.Length; i++)
        {
            int count = targetClass.secondTargetData[i].targetCount;
            num += count;
        }
        return num;
    }
    private void Re_Position_InstaItems()
    {
        objectCount = spawnedAbilityItems.Count + spawnedItems.Count;
        foreach (var item in spawnedItems)
        {
            if (item)
            {
                Vector2 pos = GetSpawnPosition();
                item.GetComponent<RectTransform>().DOAnchorPos(pos, 0.3f);
            }
        }
        foreach (var item in spawnedAbilityItems)
        {
            if (item)
            {
                Vector2 pos = GetSpawnPosition();
                item.GetComponent<RectTransform>().DOAnchorPos(pos, 0.3f);
            }
        }
    }

    private Vector2 GetSpawnPosition()
    {
        Rect rect = holder.rect;

        // Start with a small area around the center
        float areaSize = Mathf.Lerp(
            100f,
            Mathf.Min(rect.width, rect.height) / 2f - padding,
            Mathf.Clamp01((objectCount - 1) / 10f)
        );

        float minX = -areaSize;
        float maxX = areaSize;
        float minY = -areaSize;
        float maxY = areaSize;

        // Keep trying to find a position with enough spacing
        for (int attempt = 0; attempt < 100; attempt++)
        {
            Vector2 position = new Vector2(
                UnityEngine.Random.Range(minX, maxX),
                UnityEngine.Random.Range(minY, maxY)
            );

            if (IsPositionValid(position))
                return position;
        }

        // Fallback if no suitable random position was found
        return Vector2.zero;
    }

    private bool IsPositionValid(Vector2 position)
    {
        foreach (var obj in spawnedItems)
        {
            if (obj == null)
                continue;

            RectTransform rect = obj.GetComponent<RectTransform>();

            if (Vector2.Distance(
                position,
                rect.anchoredPosition
            ) < minSpacing)
            {
                return false;
            }
        }

        return true;
    }
    
    public Vector3 GetRandomPosition(RectTransform rect)
    {
        Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * 150f;

        Vector2 randomPos = rect.anchoredPosition + new Vector2(
            randomOffset.x,
            randomOffset.y
        );
        return randomPos;
    }

    IEnumerator MoveObject(Vector2 target, Action onComplete)
    {
        if (originItem != null)
        {
            originItem.circleCollider.enabled = false;
            while (Vector2.Distance(originItem.transform.position, target) > 0.5f)
            {
                originItem.transform.position = Vector3.MoveTowards(
                    originItem.transform.position,
                    target,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }
            onComplete?.Invoke();
        }
    }

    void OnMovementComplete(SpawnedItem targetitem, int code, int index)
    {
        if(targetitem != null && code >= 0)
        {
            if(code == 0)
            {
                int count = originItem.ItemCount();
                for (int i = 0; i < count; i++)
                {
                    Item item = originItem.CurrentChildItem(i);
                    targetitem.SetupChildItems(item);
                }
                spawnedItems.Remove(originItem);
                Destroy(originItem.gameObject);
                StartCoroutine(CheckForTargetMatch(targetitem));
            }
            else if(code == 1) // scissor ability
            {
                int val = index / 2;
                ScissorAbility(targetitem, index, val);
                spawnedAbilityItems.Remove(originItem);
                if (originItem != null)
                    Destroy(originItem.gameObject);
                originItem = null;
                itemManager.CurrentGameStatus = GameStatus.Running;
            }
            else if(code == 2)
            {
                WandAbility(targetitem);
                spawnedAbilityItems.Remove(originItem);
                if (originItem != null)
                    Destroy(originItem.gameObject);
                originItem = null;

            }
            else if(code == 3)
            {
                MagnetAbility(targetitem);
                spawnedAbilityItems.Remove(originItem);
                if (originItem != null)
                    Destroy(originItem.gameObject);
                originItem = null;

            }
            else if(code == 4)
            {
                HammerAbility(targetitem);
                spawnedAbilityItems.Remove(originItem);
                if (originItem != null)
                    Destroy(originItem.gameObject);
                originItem = null;
                itemManager.CurrentGameStatus = GameStatus.Running;
            }
        }
        
    }

    public void CheckForSpawnedItem()
    {
        int code = -1;
        int index = -1;
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        SpawnedItem targetitem = null;
        if (hit.collider != null)
        {
            targetitem = hit.transform.GetComponent<SpawnedItem>();
            if(targetitem != null && originItem != null && targetitem != originItem)
            {
                int totalcount = targetitem.ItemCount() + originItem.ItemCount();
                if (targetitem.CurrentCatagoty == originItem.CurrentCatagoty && targetitem.SecondaryCatagory == ItemCategory.None &&
                    totalcount <= itemManager.BubbleCount && originItem.ItemCount() <= targetitem.ItemCount())
                {
                    code = 0;
                }
                else
                {
                    if(originItem.CurrentCatagoty == ItemCategory.Abilities)
                    {
                        index = targetitem.ItemCount();
                        if (index >= 2 && originItem.CurrentAbility == AbilityType.Scissor && targetitem.SecondaryCatagory == ItemCategory.None)
                        {
                            code = 1;
                        }
                        else if (originItem.CurrentAbility == AbilityType.Wand && targetitem.SecondaryCatagory == ItemCategory.None)
                        {
                            code = 2;
                        }else if (originItem.CurrentAbility == AbilityType.Magnet && targetitem.SecondaryCatagory == ItemCategory.None)
                        {
                            code = 3;
                        }
                        else if (originItem.CurrentAbility == AbilityType.Hammer &&
                            (targetitem.SecondaryCatagory == ItemCategory.Freeze || targetitem.SecondaryCatagory == ItemCategory.Locked || index >= 2))
                        {
                            code = 4;
                        }
                    }
                }
            }
        }
        if (code >= 0)
        {
            if (tutorialNum < 3)
            {
                DisableTutorial();
                tutorialNum++;
            }
            else
            {
                TutorialManager.Instance.StopTutorial();
            }
            StartCoroutine(MoveObject(targetitem.transform.position, () =>
            {
                OnMovementComplete(targetitem, code, index);
            }));
        }
        else
        {
            originItem = null;
            itemManager.CurrentGameStatus = GameStatus.Running;
        }


    }


    private IEnumerator CheckForTargetMatch(SpawnedItem spawnedItem)
    {
        ResetActivityTimer();
        int matchIndex = -1;
        for (int i = 0; i < targetClass.targetData.Length; i++)
        {
            List<Ingredients> ingredients = spawnedItem.CurrentIngredients();
            List<Ingredients> required = itemManager.TargetClassingredients(targetClass.targetData[i].product);
            bool isMatch = ingredients.Count == required.Count && !ingredients.Except(required).Any() && !required.Except(ingredients).Any();
            if(isMatch)
            {
                matchIndex = i;
                yield return null;
            }
            
        }
        popSFX.Play();
        if (matchIndex >= 0)
        {
            scoreMultiplier++;
            spawnedItem.DestroyObject(1f);
            List<Vector2> pos = new List<Vector2>
            {
                spawnedItem.transform.position,
                holder.transform.position
            };
            uiManager.InstaTargetEffect(pos, matchIndex);
            TakeFreezeHit(spawnedItem.transform.position);
            yield return new WaitForSeconds(1f);
            targetClass.targetData[matchIndex].targetCount--;
            uiManager.UpdateTargetCount(matchIndex, targetClass.targetData[matchIndex].targetCount);
        }
        else
        {
            scoreMultiplier = 0;
        }
        CheckForAnyMatch();
        totalScore += (scoreValue + (scoreValue * scoreMultiplier));
    }


    private void ScissorAbility(SpawnedItem targetitem, int index, int val, bool isMagnet = false)
    {
        SpawnedItem sp = null;
        if (!isMagnet)
        {
            sp = Instantiate(spawnedItemPrefab, holder);
            spawnedItems.Add(sp);
            Vector2 pos = GetRandomPosition(targetitem.holder);
            sp.SetUp(targetitem.CurrentCatagoty, pos, this, AbilityType.None);
        }
        index--;
        popSFX.Play();
        for (int m = 0; m < val; m++)
        {
            index -= m;
            Item item = targetitem.CurrentChildItem(index);
            if(sp)
                sp.SetupChildItems(item);
            targetitem.RemoveChildItems(index);
        }
    }
    private void WandAbility(SpawnedItem target)
    {
        List<Ingredients> targetingedient = target.CurrentIngredients();
        int matchcount = 0;
        int targetindex = 0;
        int requrecount = 10;
        for (int i = 0; i < targetClass.targetData.Length; i++)
        {
            List<Ingredients> required = itemManager.TargetClassingredients(targetClass.targetData[i].product);
            int match = GetMatchCount(required, targetingedient);
            if (match > matchcount || (required.Count < requrecount && match > required.Count / 2))
            {
                matchcount = match;
                requrecount = required.Count;
                targetindex = i;
            }
        }
        List<Ingredients> originList = itemManager.TargetClassingredients(targetClass.targetData[targetindex].product);
        if (targetingedient.Count > 1)
        {
            for (int i = targetingedient.Count; i > 0; i--)
            {
                int index = originList.IndexOf(targetingedient[i - 1]);

                if (index == -1 || targetingedient.IndexOf(targetingedient[i - 1]) != i - 1)
                {
                    ScissorAbility(target, i, 1);
                }
            }
        }
        StartCoroutine(CheckForTargetMatch(target));
    }

    private void MagnetAbility(SpawnedItem target)
    {
        List <Ingredients> targetingedient = target.CurrentIngredients();
        int matchcount = 0;
        int targetindex = 0;
        int requrecount = 10;
        for (int i = 0; i < targetClass.targetData.Length; i++)
        {
            List<Ingredients> required = itemManager.TargetClassingredients(targetClass.targetData[i].product);
            int match = GetMatchCount(required, targetingedient);
            if (match > matchcount || (required.Count < requrecount && match > required.Count/2))
            {
                matchcount = match;
                requrecount = required.Count;
                targetindex = i;
            }
        }
        List<Ingredients> originList = itemManager.TargetClassingredients(targetClass.targetData[targetindex].product);
        List<Ingredients> contain = new List<Ingredients>();
        if (targetingedient.Count > 1)
        {
            for (int i = targetingedient.Count; i > 0; i--)
            {
                int index = originList.IndexOf(targetingedient[i - 1]);

                if (index == -1 || targetingedient.IndexOf(targetingedient[i - 1]) != i - 1)
                {
                    ScissorAbility(target, i, 1, true);
                }
                else
                {
                    contain.Add(targetingedient[i - 1]);
                }
            }
        }
        else
        {
            contain.Add(targetingedient[0]);
        }
        List<Ingredients> needed = originList.Except(contain).Distinct().ToList();
        for (int i = 0; i < spawnedItems.Count; i++)
        {
            if (spawnedItems[i] != null)
            {
                List<Ingredients> currentingredients = spawnedItems[i].CurrentIngredients();
                if(currentingredients.Count >= 2 || spawnedItems[i].SecondaryCatagory == ItemCategory.None)
                for (int j = 0; j < currentingredients.Count; j++)
                {
                    if (needed.Contains(currentingredients[j]))
                    {
                        Ingredients ingre = new Ingredients();
                        ingre = currentingredients[j];
                        needed.Remove(ingre);
                        Item itemIn = spawnedItems[i].CurrentChildItem(j);
                        target.SetupChildItems(itemIn);
                        spawnedItems[i].RemoveChildItems(j);
                        if(spawnedItems[i].CurrentIngredients().Count <= 0)
                        {
                            spawnedItems[i].DestroyObject(1f);
                        }
                        break;
                    }
                }
            }
        }
        StartCoroutine(CheckForTargetMatch(target));
    }
    int GetMatchCount(List<Ingredients> originList, List<Ingredients> targetList)
    {
        List<Ingredients> tempTarget = new List<Ingredients>(targetList);
        int matchCount = 0;

        foreach (Ingredients item in originList)
        {
            int index = tempTarget.IndexOf(item);

            if (index != -1)
            {
                matchCount++;
                tempTarget.RemoveAt(index);
            }
        }

        return matchCount;
    }

    private void HammerAbility(SpawnedItem target)
    {
        if(target != null)
        {
            if(target.SecondaryCatagory == ItemCategory.Freeze)
            {
                target.MatchDamage(10);
            }else if(target.SecondaryCatagory == ItemCategory.Locked)
            {
                //locked
            }
            else
            {
                int index = target.CurrentIngredients().Count;
                int val = index - 1;
                for (int i = 0; i < val; i++)
                {
                    index -= i;
                    ScissorAbility(target, index, 1);
                }
            }
        }
    }


    private void ShowHint()
    {
        if(hintOneItem == null || hintTwoItem == null)
        {
            CheckForAnyMatch();
        }
        if(hintOneItem)
            hintOneItem.HintStatus(true);
        if (hintTwoItem)
            hintTwoItem.HintStatus(true);
    }

    private void CheckForAnyMatch()
    {
        bool ismatch = false;
        bool isgamewin = true;
        for (int i = 0; i < targetClass.targetData.Length; i++)
        {
            if (targetClass.targetData[i].targetCount > 0)
            {
                if(isgamewin)
                    isgamewin = false;
                List<Ingredients> targetlist = itemManager.TargetClassingredients(targetClass.targetData[i].product);
                for (int j = 0; j < spawnedItems.Count; j++)
                {
                    if (spawnedItems[j] != null && spawnedItems[j].SecondaryCatagory == ItemCategory.None)
                    {
                        List<Ingredients> currentingredients = spawnedItems[j].CurrentIngredients();
                        for (int k = 0; k < spawnedItems.Count; k++)
                        {
                            if (spawnedItems[k] != null && spawnedItems[j] != spawnedItems[k] && spawnedItems[k].SecondaryCatagory == ItemCategory.None)
                            {
                                List<Ingredients> secondingredients = spawnedItems[k].CurrentIngredients();
                                List<Ingredients> combined = new List<Ingredients>(currentingredients);
                                combined.AddRange(secondingredients);

                                if (combined.Count(x => true) == 0)
                                    continue;

                                ismatch = ContainsAll(targetlist, combined);
                                if (ismatch)
                                {
                                    hintOneItem = spawnedItems[j];
                                    hintTwoItem = spawnedItems[k];
                                    break;
                                }

                            }
                        }
                    }
                    if (ismatch)
                    {
                        break;
                    }
                }
            }
            if (ismatch)
            {
                break;
            }
        }
        int count = 0;
        for (int i = 0; i < spawnedAbilityItems.Count; i++)
        {
            if (spawnedAbilityItems[i] != null)
            {
                if(spawnedAbilityItems[i].CurrentCatagoty == ItemCategory.Abilities)
                {
                    if(!ismatch)
                        ismatch = true;
                    count++;
                }

            }
        }
        if (isgamewin)
        {
            float time = 1f;
            gameStatus = 1;
            if (count > 0)
            {
                totalScore += (scoreValue * count);
                time = 2f;
                float tm = 1/(float)count;
                StartCoroutine(AbilityAddCO(tm));
            }
            Invoke(nameof(GameWinAbilityEffect), time);
        }
        else
        {
            if(!ismatch)
            {
                gameStatus = 0;
                Invoke(nameof(GameOverObjDes), 0.5f);
                Invoke(nameof(GameWinAbilityEffect), 1.5f);
            }
            else
            {
                itemManager.CurrentGameStatus = GameStatus.Running;
            }
        }


        

    }
    private void ShowTutorial()
    {
        if (tutorialNum < 3)
        {
            if (hintOneItem != null && hintTwoItem != null)
            {
                int count4 = hintOneItem.CurrentIngredients().Count;
                int count5 = hintTwoItem.CurrentIngredients().Count;
                Vector2 pos4 = hintOneItem.transform.position;
                Vector2 pos5 = hintTwoItem.transform.position;
                if (count5 < count4)
                {
                    pos4 = hintTwoItem.transform.position;
                    pos5 = hintOneItem.transform.position;
                }
                TutorialManager.Instance.TutorialTrans(pos4, pos5);
            }
            else
            {
                TutorialManager.Instance.DisableTutoriaal();
            }
        }
    }
    private void AbilityTutorialShow()
    {
        if (tutorialNum >= 3)
        {
            int num = abilityManager.CheckForTute();
            if (num >= 0 && num < 4)
            {
                isAbilityTuteActive = true;
                string[] data = abilityManager.AbilityDetails(num);
                AbilityType type = (AbilityType)(num + 1);
                Sprite icon = itemManager.AbilityIcon(type);
                uiManager.ActiveAbilityTute(isAbilityTuteActive, data, icon);


                abilityTuteNum = num;
                PlayerPrefs.SetInt(ItemManager.AbilityTutorialPref, abilityTuteNum);
            }
        }
    }
    private void DisableTutorial()
    {
        TutorialManager.Instance.DisableTutoriaal();
    }
    private IEnumerator AbilityAddCO(float time)
    {
        for (int i = 0; i < spawnedAbilityItems.Count; i++)
        {
            if (spawnedAbilityItems[i] != null && spawnedAbilityItems[i].CurrentCatagoty == ItemCategory.Abilities)
            {
                int index = (int)spawnedAbilityItems[i].CurrentAbility - 1;
                if(index >= 0)
                {
                    Vector2 pos = abilityManager.abilityRefs[index].abilityButton.transform.position;
                    spawnedAbilityItems[i].AbilityAddEfect(index, pos, abilityManager);
                    yield return new WaitForSeconds(time);
                }
            }

        }
    }
    private void GameOverObjDes()
    {
        for (int i = 0; i < spawnedAbilityItems.Count; i++)
        {
            if (spawnedAbilityItems[i] != null)
                spawnedAbilityItems[i].DestroyObject(1f);
        }
        for (int j = 0; j < spawnedItems.Count; j++)
        {
            if (spawnedItems[j] != null)
                spawnedItems[j].DestroyObject(1f);
        }
    }

    private void GameWinAbilityEffect()
    {
        if (tutorialNum < 5)
        {
            TutorialManager.Instance.StopTutorial();
        }
        uiManager.GameOver(gameStatus, totalScore);
    }

    private void TakeFreezeHit(Vector2 pos)
    {
        float distance = 500;
        SpawnedItem spawnedItem = null;
        if (isSecondaryTarget)
        {
            for (int i = 0; i < spawnedItems.Count; i++)
            {
                if (spawnedItems[i] != null)
                {
                    if(spawnedItems[i].SecondaryCatagory == ItemCategory.Freeze)
                    {
                        float dis = Vector2.Distance(pos, spawnedItems[i].transform.position);
                        if (dis < distance)
                        {
                            distance = dis;
                            spawnedItem = spawnedItems[i];
                        }
                    }
                    
                }
            }
            if(spawnedItem != null)
            {
                spawnedItem.MatchDamage(1);
            }
        }
    }
    bool ContainsAll<T>(List<T> targetList, List<T> combinedList)
    {
        List<T> tempTarget = new List<T>(targetList);

        foreach (T item in combinedList)
        {
            int index = tempTarget.IndexOf(item);

            if (index == -1)
                return false;

            tempTarget.RemoveAt(index);
        }

        return true;
    }

    private void ResetActivityTimer()
    {
        lastActivityTime = 0;
        isTimerActive = true;
        if (hintOneItem != null)
        {
            hintOneItem.HintStatus(false);
        }
        if (hintTwoItem != null)
        {
            hintTwoItem.HintStatus(false);
        }
    }
    public void UsedAbility(int code, SpawnedItem targetitem, int index)
    {
        if (code == 0) // scissor ability
        {
            int val = index / 2;
            ScissorAbility(targetitem, index, val);
        }
        else if (code == 1)
        {
            WandAbility(targetitem);
        } 
        else if (code == 2)
        {
            MagnetAbility(targetitem);
        }
        else if (code == 3)
        {
            HammerAbility(targetitem);
        }
        abilityManager.UseAbility(code, -1);
    }

}
