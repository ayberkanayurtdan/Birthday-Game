using UnityEngine;

namespace CORE
{
    public class PlayerMovement : MonoBehaviour
    {
        public float speed = 5f;
        public Transform cameraTransform; // Ana kamerayı buraya bağla
        private Rigidbody rb;
        private Vector3 moveDirection;
        private Animator animator;

        public Transform characterModel;  // Karakterin modeli (Animasyonlu olan obje) //



        void Start()
        {
            if (PORTAL.PortalMemory.currentSceneIndex == 0 && PORTAL.PortalMemory.newPosition!=null)
            {
                gameObject.transform.position = (Vector3)PORTAL.PortalMemory.newPosition;

                
            }
            if(PORTAL.PortalMemory.currentSceneIndex == 1 && PORTAL.PortalMemory.newPosition != null)
            {
                gameObject.transform.position = new Vector3(100.900002f, 21.081419f, 84.3820038f);
                
            }

            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
            rb.freezeRotation = true; // Nesnenin dönmesini engelle
        }

        void Update()
        {
            if (this == null) return; // Eğer oyuncu silindiyse hata vermesin

            // Kullanıcı girişlerini al
            float moveX = Input.GetAxisRaw("Horizontal"); // A ve D
            float moveZ = Input.GetAxisRaw("Vertical");   // W ve S

            // Kameranın yönünü al
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            // Y eksenini sıfırla (karakterin yukarı/aşağı hareket etmesini engelle)
            forward.y = 0f;
            right.y = 0f;

            // Normalize et
            forward.Normalize();
            right.Normalize();

            // Hareket yönünü hesapla
            moveDirection = (forward * moveZ + right * moveX).normalized;

            if (moveDirection.magnitude > 0.1f)
            {
                RotateCharacter(); //
            }


            UpdateAnimator();
        }

        void FixedUpdate()
        {
            // Rigidbody ile hareket et
            rb.linearVelocity = new Vector3(moveDirection.x * speed, rb.linearVelocity.y, moveDirection.z * speed);
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;

            // Hızı hesapla
            float movementSpeed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;

            // Animator'a hız bilgisini aktar
            animator.SetFloat("forwardSpeed", movementSpeed);
        }


        private void RotateCharacter() //
        {
            if (characterModel == null) return;

            // Hedef rotasyonu hesapla
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            // Karakterin dönüşünü yumuşak hale getir
            characterModel.rotation = Quaternion.Slerp(characterModel.rotation, targetRotation, Time.deltaTime * 10f);
        }

    }
}
