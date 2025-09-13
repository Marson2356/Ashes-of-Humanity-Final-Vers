using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class ResearchProgressBar : MonoBehaviour
{
   [SerializeField] private Image _progressFillImage;
   [SerializeField] private Image _progressTrailingFillImage;
   [SerializeField] private float _trailDelay = 0.4f;
   
   [SerializeField] private float _maxProgress;
   
   private float _currentProgress;

   private void Awake()
   {
      _progressFillImage.fillAmount = 0f;
      _progressTrailingFillImage.fillAmount = 0f;
   }

   private void Update()
   {
         Progressing();
   }

   private void Progressing()
   {
      if (Input.GetKeyDown(KeyCode.RightArrow))
      {
         if (_currentProgress < _maxProgress)
            _currentProgress += 10;
      }
      else if(Input.GetKeyDown(KeyCode.LeftArrow))
      {
         if (_currentProgress > 0)
           _currentProgress -= 10;
      }
      float ratio = _currentProgress / _maxProgress;

      Sequence sequence = DOTween.Sequence();
      sequence.Append(_progressFillImage.DOFillAmount(ratio, 0.25f))
         .SetEase(Ease.InOutSine);
      sequence.AppendInterval(_trailDelay);
      sequence.Append(_progressTrailingFillImage.DOFillAmount(ratio, 0.3f))
         .SetEase(Ease.InOutSine);

      sequence.Play();
   }
}
