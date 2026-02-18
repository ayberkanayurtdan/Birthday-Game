using UnityEngine;

namespace CORE
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform player;
        public float distance = 5f;
        public float height = 2f;
        public float rotationSpeed = 5f;
        public float startAngle = 90f; // Kameranýn baþlarken açýsý
        private float currentAngle = 0f;


        void Start()
        {
            currentAngle = startAngle; // Baþlangýç açýsýný ayarlama
        }

        void LateUpdate()
        {
            if (player == null) return;

            float mouseX = Input.GetAxis("Mouse X");
            currentAngle += mouseX * rotationSpeed;

            Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
            Vector3 offset = rotation * new Vector3(0, height, -distance);

            Vector3 targetPosition = player.position + offset;
            transform.position = targetPosition;
            transform.LookAt(player.position);
        }
    }

}
