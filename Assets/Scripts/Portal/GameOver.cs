using UnityEngine;
using PORTAL;

namespace PORTAL
{
    public class GameOver : MonoBehaviour
    {
        int currentAge;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            currentAge = Teleport.GetAge();

            Debug.Log("GameOver Start called ");

            if (currentAge == 7)  // age 7 olduðunda aktif yap
            {
                gameObject.SetActive(true);
                Debug.Log("Game Over activated!");  // GameOver aktifleþtirildiðini kontrol et
            }
            else
            {
                gameObject.SetActive(false);  // Baþlangýçta inaktif yap
            }
            
        }

    }
}