using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class ZombieAnimationMeneger : MonoBehaviour
{
    private Animator animator;
    
    private void Awake()
    {
        animator = this.GetComponent<Animator>();
    }

    public void PlayMove() => animator.SetTrigger("Move");
    public void PlayIdle() => animator.SetTrigger("Idol");
    
    public void PlayAttack() => HandAttack();
    public void PlayDead() => StartCoroutine(DeadAnimation());
    
    public void SetSpeed(float speed) => animator.SetFloat("SpeedMove", speed);
    
    public void HandAttack()
    {
        int rand = Random.Range(0, 2);
        animator.SetFloat("HandAttack", rand);
        
        animator.SetTrigger("Attack");
    }
    private IEnumerator DeadAnimation()
    {
        animator.SetTrigger("Dead");
        
        int rand = Random.Range(0, 2);
        animator.SetFloat("DeadAnim", rand);
        
        yield return new WaitForSeconds(3f);

        this.transform.DOMoveY(this.transform.position.y - 2f, 3f)
            .OnComplete(() => Destroy(this.gameObject));
    }
}
