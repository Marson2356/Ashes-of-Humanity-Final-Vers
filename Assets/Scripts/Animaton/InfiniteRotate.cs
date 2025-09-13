using UnityEngine;
using DG.Tweening;

public class InfiniteRotate : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    
    void Start()
    {
        // Робимо нескінченне обертання по локальній осі Z
        transform.DOLocalRotate(
                new Vector3(0, 0, 360), // кінцевий кут
                speed,                   // час обертання
                RotateMode.FastBeyond360 // дозволяє крутитися більше ніж 360
            )
            .SetEase(Ease.Linear)        // рівномірна швидкість
            .SetLoops(-1, LoopType.Restart); // нескінченно
    }
}
