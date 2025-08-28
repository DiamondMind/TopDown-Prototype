using System.Collections;
using UnityEngine;

namespace DiamondMind.TopDownPrototype.Managers
{
    public class ReturnToPool : MonoBehaviour
    {
        public bool automaticReturn;
        public float returnDelay;


        private void OnEnable()
        {
            // Start the return process when the object is enabled
            if (automaticReturn)
            {
                StartCoroutine(TriggerReturn(returnDelay));
            }
        }

        public void Return(float delay)
        {
            StartCoroutine(TriggerReturn(delay));
        }

        private IEnumerator TriggerReturn(float delay)
        {
            yield return new WaitForSeconds(delay);

            ObjectPoolManager.Instance.Return(this.gameObject.name, this.gameObject);
        }
    }

}
