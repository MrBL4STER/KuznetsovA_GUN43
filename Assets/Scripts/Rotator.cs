using UnityEngine;

namespace Netologia.Homework
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] private Vector3 _rotateSpeed = new Vector3(0, 30f, 0);

        private void Update()
        {
            transform.Rotate(_rotateSpeed * Time.deltaTime, Space.Self);
        }
    }
}