
namespace PORTAL
{
    public static class PlayerPortalData
    {
        
        private static int portalID;

        // Portal ID'sini saklayan metod
        public static void SetPortalID(int id)
        {  
            portalID = id; 
        }

        // Portal ID'sini döndüren metod
        public static int GetPortalID()
        {
            
            return portalID;
        }
    }

}


