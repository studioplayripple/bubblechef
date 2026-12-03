using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TargetEffect : MonoBehaviour
{
    [SerializeField] private Image effectIcon;
    [SerializeField] private RectTransform thisRect;

    [SerializeField] private GameObject[] particleEffects;
    public void SetUp(Sprite sprite, List<Vector2> positions)
    {
        transform.localScale = Vector2.zero;
        effectIcon.sprite = sprite;
        transform.DOScale(1, 0.5f).OnComplete(() =>
        {
            MoveToTarget(positions);
        });
    }

    private void MoveToTarget(List<Vector2> positions)
    {
        RectTransform rect = GetComponent<RectTransform>();
        float t = 0f;
        DOTween.To(
            () => t,
            value =>
            {
                t = value;

                // Quadratic Bezier
                Vector3 position =
                    Mathf.Pow(1 - t, 2) * positions[0] +
                    2 * (1 - t) * t * positions[1] +
                    Mathf.Pow(t, 2) * positions[2];

                rect.position = position;
            },
            1f,
            0.9f
        ).SetEase(Ease.InOutQuad).OnComplete(() =>
        {
            particleEffects[0].SetActive(true);
            effectIcon.DOFade(0, 0.3f).SetDelay(0.6f);
            Destroy(gameObject, 1f);

        });
    }

    public void XpAddEffect(Vector2 pos, Vector2 finalpos)
    {
        thisRect.anchoredPosition = new Vector3(pos.x, pos.y, 0);
        transform.localScale = Vector2.zero;
        transform.DOScale(1, 0.3f).OnComplete(() =>
        {
            transform.DOMove(finalpos, 0.5f).OnComplete(() =>
            {
                Destroy(gameObject);

            });
        });
    }
}
