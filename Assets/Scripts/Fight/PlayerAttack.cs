using System.Collections;
using UnityEngine;
using PORTAL;
using CORE;
using UnityEngine.Events;



namespace FIGHT{
    public class PlayerAttack : MonoBehaviour
    {
        public float attackRange = 2f; // Sald�r� menzili
        public LayerMask enemyLayer; // Sadece d��manlar� hedef almak i�in
        private EnemyActivation enemyActivation;

        [SerializeField] UnityEvent hit;
        [SerializeField] UnityEvent die;

        private void Start()
        {
            enemyActivation = FindAnyObjectByType<EnemyActivation>();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) // Space tu�una bas�nca sald�r�
            {
                Attack();
            }
        }

        void Attack()
        {
            int layerMask = enemyLayer; // Unity Inspector�dan Enemy Layer'� se�
            GetComponent<Animator>().SetTrigger("attack");
            hit.Invoke();

            Vector3 attackPoint = transform.position + transform.forward * attackRange * 0.5f;
            Collider[] hitEnemies = Physics.OverlapSphere(attackPoint, attackRange, layerMask);


            Debug.Log("Düşman sayısı " + hitEnemies.Length); // Tespit edilen d��man say�s�n� yazd�r


            foreach (Collider enemy in hitEnemies)
            {
                
                Debug.Log(enemy.name + " vuruldu!"); // Hangi d��mana vuruldu�unu g�ster
                Die(enemy.gameObject);

            }
        }

        // Scene View'de sald�r� alan�n� g�rmek i�in
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Vector3 attackPoint = transform.position + transform.forward * attackRange * 0.5f;
            Gizmos.DrawWireSphere(attackPoint, attackRange);
        }

        void Die(GameObject enemy)
        {
           

            Enemy foe = enemy.GetComponent<Enemy>();
            foe.isDead = true;
            foe.GetComponent<Animator>().SetTrigger("death");
            die.Invoke();
            Rigidbody rb = enemy.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true; // Fizik etkisini kald�r
            }

 
            StartCoroutine(DeactivateEnemy(enemy, 2f)); // 2 saniye sonra inaktif olacak
            enemyActivation.IncreaseKillCount();

        }

        IEnumerator DeactivateEnemy(GameObject enemy, float delay)
        {
            enemy.GetComponent<Collider>().enabled = false;
            yield return new WaitForSeconds(delay);
            enemy.GetComponent<Collider>().enabled = true;
            enemy.SetActive(false); // D��man� inaktif yap
        }

    }

  



}

