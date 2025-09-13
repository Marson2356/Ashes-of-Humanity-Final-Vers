using System.Collections;
using UnityEngine;

public class ShieldFlash : MonoBehaviour
{
        private Material _shieldMaterial;
    
        void Start()
        {
            _shieldMaterial = GetComponent<Renderer>().material;
        }
    
        public void TriggerHitEffect()
        {
            StartCoroutine(FlashShield());
        }
    
        private IEnumerator FlashShield()
        {
            _shieldMaterial.SetFloat("_HitFlash", 1f);
            yield return new WaitForSeconds(0.1f);
            _shieldMaterial.SetFloat("_HitFlash", 0f);
        }
}
