using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class AbilityRefs
{
    public Button abilityButton;
    public Text abilityCountText;
    public GameObject selectedFadeObj;
}

public class AbilityManager : MonoBehaviour
{
    public AbilityRefs[] abilityRefs;

    private int[] abilityCount;
    public int AbilityCode { get; private set; }
    private ItemManager itemManager;
    void Start()
    {
        itemManager = ItemManager.Instance;
        abilityRefs[0].abilityButton.onClick.AddListener(ScissorAbility);
        abilityRefs[1].abilityButton.onClick.AddListener(MagnetAbility);
        abilityRefs[2].abilityButton.onClick.AddListener(HammerAbility);
    }

    public void SetUp(int[] counts)
    {
        abilityCount = counts;
        AbilityCode = -1;
        for (int i = 0; i < abilityCount.Length; i++)
        {
            abilityRefs[i].selectedFadeObj.SetActive(false);
            ShowAbilityCount(i, abilityCount[i]);
        }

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
    private void MagnetAbility()
    {
        if (abilityCount[1] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
            ChangeAbility(1);
    }
    private void HammerAbility()
    {
        if (abilityCount[2] == 0 || itemManager.CurrentGameStatus != GameStatus.Running)
            return;
        ChangeAbility(2);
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
    private void OnDisable()
    {
        PlayerPrefs.SetInt(ItemManager.ScissorAbilityPref, abilityCount[0]);
        PlayerPrefs.SetInt(ItemManager.MagnetAbilityPref, abilityCount[1]);
        PlayerPrefs.SetInt(ItemManager.HammerAbilityPref, abilityCount[2]);
    }
}
