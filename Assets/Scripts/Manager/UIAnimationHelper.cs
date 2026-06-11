// UIAnimationHelper.cs（无改动，通用工具）
using UnityEngine;
using DG.Tweening;

public class UIAnimationHelper : MonoBehaviour
{
    [Header("动画参数")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float scaleDuration = 0.3f;
    [SerializeField] private Vector3 startScale = new Vector3(0.8f, 0.8f, 1f);
    [SerializeField] private Vector3 targetScale = Vector3.one;

    public void ShowUI(GameObject uiElement, System.Action onComplete = null)
    {
        if (uiElement == null) return;
        uiElement.SetActive(true);
        CanvasGroup canvasGroup = GetOrAddCanvasGroup(uiElement);

        canvasGroup.alpha = 0;
        uiElement.transform.localScale = startScale;

        Sequence sequence = DOTween.Sequence();
        sequence.Join(canvasGroup.DOFade(1, fadeDuration))
            .Join(uiElement.transform.DOScale(targetScale, scaleDuration).SetEase(Ease.OutBack))
            .OnComplete(() => onComplete?.Invoke());
    }

    public void HideUI(GameObject uiElement, System.Action onComplete = null)
    {
        if (uiElement == null) return;
        CanvasGroup canvasGroup = GetOrAddCanvasGroup(uiElement);

        Sequence sequence = DOTween.Sequence();
        sequence.Join(canvasGroup.DOFade(0, fadeDuration))
            .Join(uiElement.transform.DOScale(startScale, scaleDuration).SetEase(Ease.InBack))
            .OnComplete(() => {
                uiElement.SetActive(false);
                onComplete?.Invoke();
            });
    }

    private CanvasGroup GetOrAddCanvasGroup(GameObject uiElement)
    {
        CanvasGroup canvasGroup = uiElement.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = uiElement.AddComponent<CanvasGroup>();
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
        return canvasGroup;
    }
}

