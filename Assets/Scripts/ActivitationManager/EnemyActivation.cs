using UnityEngine;
using PORTAL;

namespace CORE {
    public class EnemyActivation : MonoBehaviour
    {
        public int killcount = 0;
        private GameObject birthdayCake;

        private void Start()
        {
            // "Birthday Cake" objesini bul
            birthdayCake = GameObject.FindWithTag("Birthday Cake");

            // Eðer obje varsa, baþlangýçta inaktif yap
            if (birthdayCake != null)
            {
                birthdayCake.SetActive(false);
            }
            else
            {
                Debug.LogWarning("Birthday Cake objesi sahnede bulunamadý!");
            }

            // PlayerPortalData'dan portalID'yi al
            int portalID = PlayerPortalData.GetPortalID();

            // Sahnedeki tüm düþmanlarý bul
            Enemy[] allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

            foreach (Enemy enemy in allEnemies)
            {
                // Eðer düþmanýn ID'si portalID'den büyükse, onu inaktif et
                if (enemy.EnemyID > portalID)
                {
                    enemy.gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K)) // Örnek: 'K' tuþuna basýnca killcount artýr
            {
                Debug.Log("Kill Count: " + killcount);
            }

            // Kill sayýsý portalID'ye ulaþtýðýnda doðum günü pastasýný aktif et
            ActiaveBirthdayCake();
        }

        public void IncreaseKillCount()
        {
            killcount += 1;
        }

        private void ActiaveBirthdayCake()
        {
            int portalID = PlayerPortalData.GetPortalID();

            if (killcount == portalID && birthdayCake != null && !birthdayCake.activeSelf)
            {
                birthdayCake.SetActive(true);
            }
        }
    }
}
