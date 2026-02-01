using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonUI : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerClickHandler
{
    [SerializeField] private float hoverSize;
    [SerializeField] private float normalSize;
    public event Action OnClick;
    private Tween _scalingTween;

    public void Start()
    {
        transform.localScale = Vector3.zero;
        _scalingTween = transform.DOScale(normalSize, 0.35f).SetDelay(0.5f);
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        _scalingTween?.Kill();
        _scalingTween = transform.DOScale(hoverSize, 0.4f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _scalingTween?.Kill();
        _scalingTween = transform.DOScale(normalSize, 0.2f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke();
        _scalingTween?.Kill();
        _scalingTween = transform.DOScale(0f, 0.025f).OnComplete(() =>
        {
            _scalingTween = transform.DOScale(hoverSize, 0.025f);
        });
    }

    private void OnDestroy()
    {
        _scalingTween?.Kill();
    }
}
