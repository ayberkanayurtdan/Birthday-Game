using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using CORE;

namespace PORTAL {
    public class Teleport : MonoBehaviour
    {
        public Image whiteScreenImage;  // Beyaz ekran için UI Image referansı
        public float transitionTime = 3f;  // Geçiş süresi (saniye)
        public Canvas whiteScreenCanvas; // Beyaz ekranın bulunduğu Canvas
        public bool isVisited=false;
        //public Transform teleportLocation;  // Teleport noktaları dizisi
        
        private static int age;
        public static int[] portalids = {1, 2, 3, 4, 5, 6, 7};
        public static Teleport[] portals;  // Static olarak tanımla, böylece her yerden erişilebilir

        [SerializeField] int portalID;



        private void Start()
        {

            // Eğer oyun yeni başladıysa tüm portalları sıfırla
            if (!PlayerPrefs.HasKey("GameStarted"))
            {
                PlayerPrefs.DeleteAll();  // Tüm portal kayıtlarını sil
                PlayerPrefs.SetInt("GameStarted", 1); // Oyunun başladığını işaretle
                PlayerPrefs.Save();
            }

            portals = FindObjectsByType<Teleport>(FindObjectsSortMode.None);

            // Kaydedilen değeri yükle (Eğer yoksa varsayılan olarak 0 al)
            isVisited = PlayerPrefs.GetInt("Portal_" + portalID, 0) == 1;

            if (isVisited)
            {
                transform.parent.gameObject.SetActive(false); // Eğer ziyaret edildiyse portalı devre dışı bırak
            }

        }


        private void Update()
        {

        }
     
        public int PortalID {
            get{ return portalID; }
        }

        private void OnTriggerEnter(Collider other)
        {
            // Eğer bir oyuncu portala girerse
            if (other.CompareTag("Player"))
            {
                PlayerPortalData.SetPortalID(portalID);
                StartCoroutine(TransitionToScene(other.gameObject));
                
            }
        }
        private IEnumerator TransitionToScene(GameObject player)
        {
            if (portalID == 0)
            {
                Transform child = transform.GetChild(0); // İlk child objeyi al
                if (child != null)
                {
                    yield return StartCoroutine(ShrinkAndDisable(child)); // Önce küçültme işlemi başlat
                }
            }

            // Küçülme tamamlandıktan sonra beyaz ekran efektini başlat
            whiteScreenCanvas.gameObject.SetActive(true);
            float elapsedTime = 0f;

            while (elapsedTime < transitionTime)
            {
                elapsedTime += Time.deltaTime;
                whiteScreenImage.color = new Color(1f, 1f, 1f, Mathf.Clamp01(elapsedTime / transitionTime));
                yield return null;
            }

            // Sahne değişimini başlat
            PlayerPrefs.SetInt("LastUsedPortalID", portalID); // 🔸 Burada ID'yi kaydediyoruz
            PlayerPrefs.Save();
            if (portalID == 0)
            {

                SceneManager.LoadScene(0);
                PortalMemory.currentSceneIndex = 0;


                if (PortalMemory.newPosition != null)
                {
                    player.transform.position = (Vector3)PortalMemory.newPosition;
                    
                }
                
            }
            else if(portalID==999){
                SceneManager.LoadScene(2);
            } else
            {
                age += 1;
                isVisited = true;
                PlayerPrefs.SetInt("Portal_" + portalID, 1);
                PlayerPrefs.Save();

                PortalMemory.newPosition = gameObject.transform.position;
                gameObject.SetActive(false);

                SceneManager.LoadScene(1);
                PortalMemory.currentSceneIndex = 1;
            }

            elapsedTime = 0f;
            while (elapsedTime < transitionTime)
            {
                elapsedTime += Time.deltaTime;
                whiteScreenImage.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01(elapsedTime / transitionTime));
                yield return null;
            }


            whiteScreenCanvas.gameObject.SetActive(false);
        }

        // Çocuk objeyi küçültüp deaktif eden Coroutine
        private IEnumerator ShrinkAndDisable(Transform obj)
        {
            Vector3 originalScale = obj.localScale;
            float shrinkDuration = 2f;
            float elapsedTime = 0f;

            while (elapsedTime < shrinkDuration)
            {
                obj.localScale = Vector3.Lerp(originalScale, Vector3.zero, elapsedTime / shrinkDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            obj.gameObject.SetActive(false); // Tamamen küçüldüğünde deaktif et
        }



        private void OnApplicationQuit()
        {
            PlayerPrefs.DeleteKey("GameStarted"); // Oyun kapanınca tekrar sıfırdan başlaması için sil
            PlayerPrefs.Save();
        }

        public static int GetAge()
        {
            return age;
        }


    }
}



