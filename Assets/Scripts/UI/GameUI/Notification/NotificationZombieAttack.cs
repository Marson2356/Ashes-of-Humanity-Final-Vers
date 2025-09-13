using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationZombieAttack : MonoBehaviour
{
    
        [SerializeField] private TextMeshProUGUI _text;
    
        [Header("Settings")]
        [SerializeField] private float PositionShow;
        [SerializeField] private float PositionHide;
        [SerializeField] private float duration;
    
        private RectTransform rect;
        private Button button;
        
        private int nextWaveDay;

        void Awake()
        {
            PlayerPrefsControler.OnDayCountSet += UpdateText;
            EndlessEnemySpawner.NextWave += UpdateText;
        }

        void Start()
        {
            rect = GetComponent<RectTransform>();
            button = GetComponent<Button>();
            
            rect.anchoredPosition = new Vector2(PositionHide, rect.anchoredPosition.y);
    
            button.onClick.AddListener(Show);

            UpdateText();
        }

        void OnDestroy()
        {
            EndlessEnemySpawner.NextWave -= UpdateText;
            PlayerPrefsControler.OnDayCountSet -= UpdateText;
        }

        private void Show()
        {
            button.interactable = false;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(Hide);
    
            rect.DOAnchorPosX(PositionShow, duration).SetEase(Ease.OutBack)
                .OnComplete(() => button.interactable = true);
        }
    
        private void Hide()
        {
            button.interactable = false;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(Show);
    
            rect.DOAnchorPosX(PositionHide, duration).SetEase(Ease.InBack)
                .OnComplete(() => button.interactable = true);
        }
    
        private void UpdateText()
        {
            nextWaveDay = EndlessEnemySpawner.nextWaveDay - PlayerPrefsControler.GetDayCount;
            
            if (nextWaveDay < 0) 
                nextWaveDay = 0;

            _text.text = nextWaveDay == 1 
                ? $"Wave in {nextWaveDay} Day!" 
                : $"Wave in {nextWaveDay} Days!";
        }
}
