using System.Collections;
using UnityEngine;

namespace Mics
{
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private float magnitude = 0.2f;

        private Vector3 _originalPos;

        private void Awake()
        {
            _originalPos = transform.localPosition;
        }

        public void Shake()
        {
            StopAllCoroutines();
            StartCoroutine(DoShake());
        }

        private IEnumerator DoShake()
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float percentComplete = elapsed / duration;

                float damper = 1.0f - Mathf.Clamp(4.0f * percentComplete - 3.0f, 0f, 1f);

                float x = (Random.value * 2f - 1f) * magnitude * damper;
                float y = (Random.value * 2f - 1f) * magnitude * damper;

                transform.localPosition = _originalPos + new Vector3(x, y, 0f);
                yield return null;
            }

            transform.localPosition = _originalPos;
        }
    }
}