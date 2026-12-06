using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AbilityRefs
{
    public Button abilityButton;
    public Text abilityCountText;
    public GameObject selectedFadeObj;
    public int abilityUnlockValue;
    public string[] abilityDetails;
}

public class AbilityManager : MonoBehaviour
{
    public AbilityRefs[] abilityRefs;

    private int[] abilityCount;
    public int AbilityCode { get; private set; }
    private ItemManager itemManager;
    private int currentLevel;

    void Start()
    {
        itemManager = ItemManager.Instance;
        abilityRefs[0].abilityButton.onClick.AddListener(ScissorAbility);
        abilityRefs[1].abilityButton.onClick.AddListener(WandAbility);
        abilityRefs[2].abilityButton.onClick.AddListener(MagnetAbility);
        abilityRefs[3].abilityButton.onClick.AddListener(HammerAbility);
    }


    private void CheckForUnlock()
    {
        foreach (var ability in abilityRefs) 
        {
            bool status = false;
            if (currentLevel >= ability.abilityUnlockValue)
            {
                status = true;
            }
            ability.abilityButton.interactable = status;
            ability.abilityCountText.gameObject.SetActive(status);
            ability.selectedFadeObj.SetActive(!status);
        }
    }

    public void SetUp(int[] counts, int level)
    {
        currentLevel = level;
        abilityCount = counts;
        AbilityCode = -1;
        for (int i = 0; i < abilityCount.Length; i++)
        {
            abilityRefs[i].selectedFadeObj.SetActive(false);
            ShowAbilityCount(i, abilityCount[i]);
        }
        CheckForUnlock();
    }
    public void UseAbility(int index, int val)
    {
        CheckAbilityCount(index, val);
        ChangeAbility(index);
    }
    public void CheckAbilityCount(int index, int val)
    {
        if (index >= 0 && index < abilityCount.Length)
        {
            abilityCount[index] += val;
            ShowAbilityCount(index, abilityCount[index]);
        }
    }

    private void ScissorAbility()
    {
        if (abilityCount[0] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
        ChangeAbility(0);
    }
    private void WandAbility()
    {
        if (abilityCount[1] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
        ChangeAbility(1);
    }
    private void MagnetAbility()
    {
        if (abilityCount[2] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
            ChangeAbility(2);
    }
    private void HammerAbility()
    {
        if (abilityCount[3] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
        ChangeAbility(3);
    }

    private void ChangeAbility(int code)
    {
        if(AbilityCode >= 0)
        {
            abilityRefs[AbilityCode].selectedFadeObj.SetActive(false);
        }
        if (AbilityCode != code)
        {
            AbilityCode = code;
            if (AbilityCode >= 0)
            {
                abilityRefs[AbilityCode].selectedFadeObj.SetActive(true);
            }
        }
        else
        {
            AbilityCode = -1;
        }
    }

    private void ShowAbilityCount(int index, int count)
    {
        if(index < abilityCount.Length)
        {
            abilityRefs[index].abilityCountText.text = $"x{count}";
        }
    }

    public int CheckForTute()
    {
        int index = -1;
        for (int i = 0; i < abilityRefs.Length; i++)
        {
            var ability = abilityRefs[i];
            if (currentLevel == ability.abilityUnlockValue)
            {
                index = i;
                break;
            }
        }
        return index;
    }

    public string[] AbilityDetails(int index)
    {
        string[] details = new string[2] {"Ability Name", "Ability working to learn"};
        if(index >= 0 && index < abilityRefs.Length && abilityRefs[index].abilityDetails.Length >= 2)
        {
            details[0] = abilityRefs[index].abilityDetails[0];
            details[1] = abilityRefs[index].abilityDetails[1];
        }
        return details;
    }


    private void OnDisable()
    {
        PlayerPrefs.SetInt(ItemManager.ScissorAbilityPref, abilityCount[0]);
        PlayerPrefs.SetInt(ItemManager.MagnetAbilityPref, abilityCount[1]);
        PlayerPrefs.SetInt(ItemManager.HammerAbilityPref, abilityCount[2]);
    }
}
