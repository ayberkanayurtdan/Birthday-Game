using UnityEngine;

namespace PORTAL {

    public class Deactivite : MonoBehaviour
{
    private Teleport teleportScript; // Teleport scriptine referans

    private void Start()
    {
        teleportScript = FindFirstObjectByType<Teleport>(); // Teleport scriptine referans al
    }
}


    
}
