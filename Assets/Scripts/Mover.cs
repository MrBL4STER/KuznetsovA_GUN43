using UnityEngine;
using System.Collections;

namespace Netologia.Homework
{
    public class Mover : MonoBehaviour
    {
        [SerializeField] private Vector3 _startOffset;
        [SerializeField] private Vector3 _endOffset;
        [SerializeField] private float _speed = 1f;
        [SerializeField] private float _delay = 1f;

        private Vector3 _startPos;
        private Vector3 _endPos;

        private void Start()
        {
            Vector3 basePosition = transform.position;

            _startPos = basePosition + _startOffset;
            _endPos = basePosition + _endOffset;

            transform.position = _startPos;

            StartCoroutine(MoveRoutine());
        }

        private IEnumerator MoveRoutine()
        {
            while (true)
            {
                yield return StartCoroutine(MoveBetweenPoints(_startPos, _endPos));
                yield return new WaitForSeconds(_delay);
                yield return StartCoroutine(MoveBetweenPoints(_endPos, _startPos));
                yield return new WaitForSeconds(_delay);
            }
        }

        private IEnumerator MoveBetweenPoints(Vector3 from, Vector3 to)
        {
            float distance = Vector3.Distance(from, to);
            float duration = distance / _speed;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                transform.position = Vector3.Lerp(from, to, t);

                yield return null;
            }

            transform.position = to;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Vector3 basePos = Application.isPlaying ? transform.position : transform.position;
            Vector3 worldStart = basePos + _startOffset;
            Vector3 worldEnd = basePos + _endOffset;

            Gizmos.color = Color.green;
            Gizmos.DrawSphere(worldStart, 0.3f);

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(worldEnd, 0.3f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(worldStart, worldEnd);
        }
#endif
    }
}