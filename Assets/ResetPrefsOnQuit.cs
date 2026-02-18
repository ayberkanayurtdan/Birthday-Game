using UnityEngine;

public class ResetPrefsOnQuit : MonoBehaviour
{

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    // Uygulama kapandýðýnda çalýþacak
    private void OnApplicationQuit()
    {
        PlayerPrefs.DeleteAll();  // Tüm PlayerPrefs verilerini sil
        PlayerPrefs.Save();  // Deðiþiklikleri kaydet
        
    }
}
