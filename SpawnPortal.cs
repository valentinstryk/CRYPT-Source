using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class SpawnPortal : MonoBehaviour
    {
        public GameObject portal;
        public int portalCount = 0;

        private void SpawnLevelPortal(Vector3 p)
        {
            if (portalCount >= 1) return;
            Instantiate(portal, new Vector3(p.x, 2, p.z), Quaternion.identity);
            portalCount++;
        }

        private void RestartPortalCount()
        {
            portalCount = 0;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<PlayerMovement>()) return;
        }

        private void OnEnable()
        {
            Boss.OnBossDeath += SpawnLevelPortal;
            Portal.NewLevel += RestartPortalCount;
        }

        private void OnDisable()
        {
            Boss.OnBossDeath -= SpawnLevelPortal;
            Portal.NewLevel -= RestartPortalCount;
        }
    }
}