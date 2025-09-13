
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ProgresBar : MonoBehaviour
{
    [SerializeField] private RectTransform parent;
    [SerializeField] private RectTransform progress;
    [SerializeField] private Image _showProgress;

    public bool writeProgress {get; private set; }
    private Sequence sequence;
    
    private void Start()
    {
        // Точка масштабування = верхній край
        progress.pivot = new Vector2(1f, 1f);

        // Початкова висота = 0
        progress.sizeDelta = new Vector2(progress.sizeDelta.x, 0);
        
        _showProgress.DOFade(0,0);
    }

    public void Progresing(float duration)
    {
        StopShowNideProgres();
        writeProgress = true;
        
        // Кінцева висота = висота батька
        float targetHeight = parent.rect.height;

        // Анімація збільшення вниз
        progress.DOSizeDelta(
            new Vector2(progress.sizeDelta.x, targetHeight),
            duration
        ).SetEase(Ease.OutCubic);
    }

    public void ShowNideProgres()
    {
        if (writeProgress) return;

        sequence?.Kill();

        sequence = DOTween.Sequence();
        sequence.Append(_showProgress.DOFade(0.7f, 0.5f))
            .Append(_showProgress.DOFade(0.3f, 0.5f))
            .SetLoops(-1, LoopType.Yoyo); // нескінченне миготіння
    }

    public void StopShowNideProgres()
    {
        sequence?.Kill();
        _showProgress.DOFade(0, 0.2f).OnComplete(() => sequence?.Kill());
    }
}