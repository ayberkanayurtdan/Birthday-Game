using Unity;
using UnityEngine;

namespace PORTAL{

    public static class PortalMemory
    {

        public static Vector3? newPosition = null;
        public static int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        //public static Transform newTransform; // ❌ riskli! Sahne değişince bozulur
    }

}
