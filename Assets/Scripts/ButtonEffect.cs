using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;
using System;

public class ButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Floating Effect")]
    private RectTransform buttonRectTransform;
    private Vector3 originalPosition;
    [SerializeField] private float distance;

    [SerializeField] private float downDuration;
    [SerializeField] private float upDuration;
    [SerializeField] private Ease downEase;
    [SerializeField] private Ease upEase;
    
    [Header("Click Effect")]
    [SerializeField] private float shrinkScale;
    [SerializeField] private float scaleEffectDuration;
    
    [Header("Hover Effect")]
    private Image buttonImage;
    [SerializeField] Sprite highlightedSprite;
    [SerializeField] Sprite normalSprite;
    
    
    private void Awake()
    {   
        buttonRectTransform = GetComponent<RectTransform>();
        originalPosition = buttonRectTransform.anchoredPosition;
        buttonImage = GetComponent<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            AudioManager.Instance.PlaySFX("ButtonHover");
            buttonImage.sprite = highlightedSprite;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.sprite = normalSprite;
        }
    }
    
    public void FloatingEffect()
    {
        
            
        Sequence floatingSequence = DOTween.Sequence();
        floatingSequence.Append(buttonRectTransform.DOAnchorPosY(originalPosition.y - distance, downDuration)
            .SetEase(downEase));
        floatingSequence.Append(buttonRectTransform.DOAnchorPosY(originalPosition.y, upDuration)
            .SetEase(upEase));
        
        floatingSequence.SetLoops(-1);
        floatingSequence.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
    }
    
    public void ClickEffect(Action onComplete)
    {
        buttonRectTransform.DOScale(shrinkScale, scaleEffectDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy)
            .OnComplete(() =>
            {
                buttonRectTransform.DOScale(1f, scaleEffectDuration)
                    .SetUpdate(true)
                    .SetEase(Ease.OutBounce)
                    .SetLink(gameObject, LinkBehaviour.KillOnDestroy)
                    .OnComplete(() =>
                    {
                        onComplete?.Invoke();
                    });
            });
    }
}