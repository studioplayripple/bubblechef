using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public Transform cursorTrans;
    public Transform cursorRotTrans;
    private int maxCount = 100;
    private Coroutine myCoroutine;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    private void Start()
    {
         cursorTrans.gameObject.SetActive(false);
    }

    public void TutorialTrans(Vector2 pos1 , Vector2 pos2)
    {
        if (myCoroutine != null)
            StopCoroutine(myCoroutine);
        maxCount = 100;
        myCoroutine = StartCoroutine(TutorialMoveCO(pos1, pos2));

    }
    IEnumerator TutorialMoveCO(Vector2 pos1, Vector2 pos2)
    {
        while (maxCount > 0)
        {
            cursorTrans.position = pos1;
            cursorTrans.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            cursorRotTrans.rotation = Quaternion.Euler(0, 0, 25);
            cursorTrans.DOMove(pos2, 1f)
               .SetEase(Ease.InOutSine).SetDelay(0.3f);
            yield return new WaitForSeconds(1.5f);
            cursorRotTrans.rotation = Quaternion.Euler(0, 0, 0);
            yield return new WaitForSeconds(0.3f);
            cursorTrans.gameObject.SetActive(false);
            yield return new WaitForSeconds(1f);
            maxCount--;
        }
        StopTutorial();
    }
    public void DisableTutoriaal()
    {
        if (myCoroutine != null)
            StopCoroutine(myCoroutine);
        myCoroutine = null;
        cursorTrans.gameObject.SetActive(false);

    }
    public void StopTutorial()
    {
        maxCount = 0;
        if (myCoroutine != null)
            StopCoroutine(myCoroutine);
        myCoroutine = null;
        cursorTrans.gameObject.SetActive(false);
        PlayerPrefs.SetInt(ItemManager.TutorialPref, 5);

    }
}
