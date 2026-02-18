using UnityEngine;
using FIGHT;

namespace CORE
{
    public class EnemyMovement : MonoBehaviour
    {
        public Transform player;
        public Transform runPosition;
        public float detectionRange = 5f;
        public float runSpeed = 5f;
        public float stopDistance = 0.5f;
        public float rotationSpeed = 5f;

        private bool isRunning = false;
        private Rigidbody rb;
        private Animator animator;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();

            if (rb != null)
            {
                rb.isKinematic = true; // Rigidbody kinematic olarak ayarlandı
            }
        }

        void Update()
        {
            if (player == null || runPosition == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            float distanceToRunPosition = Vector3.Distance(transform.position, runPosition.position);

            if (distanceToPlayer < detectionRange && !isRunning)
            {
                Run();
            }

            // Hedefe ulaştığında dur
            if (isRunning && distanceToRunPosition < stopDistance || GetComponent<Enemy>().isDead)
            {
                StopRunning();
            }
        }

        public void Run()
        {
            isRunning = true;
            if (animator != null)
            {
                animator.SetFloat("forwardSpeed", runSpeed);
            }
        }

        public void StopRunning()
        {
            isRunning = false;

            // Animator'ı idle konumuna çek
            if (animator != null)
            {
                animator.SetFloat("forwardSpeed", 0f);
            }
        }

        void FixedUpdate()
        {
            if (isRunning)
            {
                Vector3 direction = (runPosition.position - transform.position).normalized;

                // Yavaşça hedefe dön
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
                }

                // Hedefe doğru hareket et
                transform.position = Vector3.MoveTowards(transform.position, runPosition.position, Time.deltaTime * runSpeed);
            }
        }
    }
}
