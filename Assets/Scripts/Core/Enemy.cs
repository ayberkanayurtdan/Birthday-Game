using UnityEngine;

namespace CORE
{
    public class Enemy : MonoBehaviour
    {

        public bool isDead;
        public float range=3f;
        // Gizmos rengini belirleyebilirsiniz
        public Color gizmoColor = Color.red;

        [SerializeField] private int enemyID;

        private void Start()
        {
            isDead = false;
        }

        // Public getter metodu
        public int EnemyID
        {
            get { return enemyID; }
        }

        // Gizmos'ları her zaman sahnede göstermek için
        void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(transform.position, range); // 1 birimlik yarıçaplı küre çizer
        }

        // Seçilen düşmanlar için gizmo göstermek isterseniz
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, new Vector3(1f, 1f, 1f)); // Birim küp çizer
        }

    }



}
