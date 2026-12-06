using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class TweenPanel
{
    public RectTransform panelTrans;
    public float initialPos;
    public float finalPos;
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [SerializeField] private RectTransform gameHolder;
    [SerializeField] private TweenPanel gamePanelholder;
    [SerializeField] private TargetShowUI[] targetShowUIs;
    [SerializeField] private TargetEffect targetEffectPrefab;
    [SerializeField] private AudioSource targetAchiveSFX;
    [SerializeField] private Text levelText, xpText;
    [SerializeField] private Image xpIcont;
    [SerializeField] private TargetEffect xpEffectPrefab;

    [SerializeField] private TweenPanel abilityholder;
    [SerializeField] private Image abilityTuteholder;
    [SerializeField] private Image abilityIcon;
    [SerializeField] private Text abilityName;
    [SerializeField] private Text abilityDetails;


    [SerializeField] private TweenPanel gameoverholder;
    [SerializeField] private Image gameOveHeadingImage;
    [SerializeField] private Sprite[] gameoverSprite;
    [SerializeField] private GameObject scoreObj;
    [SerializeField] private Text scoreText;
    [SerializeField] private Image overbutton;
    [SerializeField] private Sprite[] buttonSprite;
    private Button gameOverButton;
    private int gameOverStatus = -1;
    private int totalXP;

    private ItemManager itemManager;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    private void OnEnable()
    {
        gameOverStatus = -1;
        gameOverButton = overbutton.GetComponent<Button>();
        gameOverButton.onClick.AddListener(GameOverButton);
        abilityTuteholder.gameObject.SetActive(false);
        abilityIcon.gameObject.SetActive(false);
        abilityTuteholder.DOFade(0, 0);
        PanelAnim(gamePanelholder, true, 0);
        PanelAnim(abilityholder, true, 0);
        PanelAnim(gameoverholder, true, 0);
    }
    public void SetUp(TargetData[] targetData, int level, int totalXp)
    {
        if (itemManager == null)
            itemManager = ItemManager.Instance;
        totalXP = totalXp;
        levelText.text = $"Level : {level + 1}";
        xpText.text = $"{totalXP}";
        PanelAnim(gamePanelholder, false, 0.3f);
        PanelAnim(abilityholder, false, 0.3f);
        for (int i = 0; i < targetShowUIs.Length; i++)
        {
            targetShowUIs[i].gameObject.SetActive(false);
            if (i < targetData.Length)
            {
                targetShowUIs[i].SetUp(targetData[i]);
                targetShowUIs[i].gameObject.SetActive(true);
            }
        }
    }

    public void UpdateTargetCount(int index, int count)
    {
        targetAchiveSFX.Play();
        targetShowUIs[index].TargetCountUpdate(count);
        Vector2 finalpos = xpIcont.transform.position;
        StartCoroutine(XpEffectCO(50, targetShowUIs[index].trayRect, finalpos));
    }

    private IEnumerator XpEffectCO(int value, RectTransform trayrect, Vector2 finalpos)
    {
        for (int i = 0; i < 10; i++)
        {
            TargetEffect effect = Instantiate(xpEffectPrefab, trayrect);
            Vector2 pos = GetRandomPoint(trayrect);
            effect.XpAddEffect(pos, finalpos);
            yield return new WaitForSeconds(0.1f);
        }
        totalXP += value;
        xpText.text = $"{totalXP}";
    }

    public Vector2 GetRandomPoint(RectTransform rect)
    {
        Rect r = rect.rect;

        float x = UnityEngine.Random.Range(r.xMin, r.xMax);
        float y = UnityEngine.Random.Range(r.yMin, r.yMax);


        return new Vector2(x, y);
    }

    public void InstaTargetEffect(List<Vector2> pos, int index)
    {
        pos.Add(targetShowUIs[index].targetIcon.transform.position);
        Sprite sp = targetShowUIs[index].targetIcon.sprite;
        TargetEffect effect = Instantiate(targetEffectPrefab, gameHolder);
        effect.transform.position = pos[0];
        effect.SetUp(sp, pos);
    }

    private void PanelAnim(TweenPanel panel, bool initial, float time)
    {
        if(panel.panelTrans != null)
        {
            float pos = panel.finalPos;
            if(initial)
            {
                pos = panel.initialPos;
            }
            panel.panelTrans.DOAnchorPosY(pos, time);

        }
    }
    public void ActiveAbilityTute(bool status, string[] details, Sprite icon)
    {
        if(icon != null)
            abilityIcon.sprite = icon;
        abilityName.text = details[0];
        abilityDetails.text = details[1];
        abilityTuteholder.gameObject.SetActive(status);
        abilityTuteholder.DOFade(0.9f, 0.3f).OnComplete(() =>
        {
            abilityIcon.gameObject.SetActive(status);
        });
    }

    public void GameOver(int gamestatus, int score)
    {
        if (gamestatus >= 0)
        {
            scoreObj.SetActive(false);
            gameOverStatus = gamestatus;
            itemManager.CurrentGameStatus = GameStatus.Over;
            StartCoroutine(GameOverCO(score));
        }
    }
    private IEnumerator GameOverCO(int score)
    {
        PanelAnim(gamePanelholder, true, 0.3f);
        PanelAnim(abilityholder, true, 0.3f);
        Sprite bg = gameoverSprite[gameOverStatus];
        gameOveHeadingImage.sprite = bg;
        scoreText.text = $"{score}";
        if(gameOverStatus == 1)
        {
            scoreObj.SetActive(true);
        }
        Sprite bt = buttonSprite[gameOverStatus];
        overbutton.sprite = bt;
        yield return new WaitForSeconds(0.3f);
        PanelAnim(gameoverholder, false, 0.3f);

    }

    private void GameOverButton()
    {
        gameoverholder.panelTrans.DOAnchorPosY(gameoverholder.initialPos, 0.3f).OnComplete(() =>
        {
            if (gameOverStatus == 1)
            {
                int level = PlayerPrefs.GetInt(ItemManager.LevelIntPref);
                level++;
                PlayerPrefs.SetInt(ItemManager.LevelIntPref, level);
            }
            SceneManager.LoadScene(0);
        });
    }
    private void OnDisable()
    {
        PlayerPrefs.SetInt(ItemManager.PlayerXpPref, totalXP);
    }

}
