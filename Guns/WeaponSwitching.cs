using TMPro;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class WeaponSwitching : MonoBehaviour
    {
        public Gun[] guns;
        private Camera playerCamera;
        public Gun selectedGun;
        public Gun selectedGunObj;

        public PlayerCoins playerCoins;
        // public Transform gunPos;

        void Awake()
        {
            selectedGun.isEquipped = true;
            playerCamera = FindFirstObjectByType<Camera>();
        }


        public void CheckItem()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

           

            if (Physics.Raycast(ray, out hit))
            {
                var weaponObj = hit.transform.GetComponent<Gun>().weapon;
                if (weaponObj == null)
                {
                    return;
                }


                if (Input.GetKeyDown(KeyCode.E) &&
                    playerCoins.playerCoinAmount >= weaponObj.cost)
                {
                    for (int i = 0; i < guns.Length; i++)
                    {
                        if (guns[i].weapon == weaponObj)
                        {
                            foreach (var g in guns)
                            {
                                g.gameObject.SetActive(false);
                                g.isEquipped = false;
                            }

                            selectedGun.weapon = weaponObj;
                            selectedGun = guns[i];
                            selectedGun.gameObject.SetActive(true);
                            playerCoins.playerCoinAmount -= selectedGun.weapon.cost;
                            selectedGun.isEquipped = true;
                            selectedGun.GetComponent<BoxCollider>().enabled = false;
                            selectedGun.gunInformation.enabled = false;
                            break;
                        }
                    }

                    // selectedGun.transform.position = gunPos.position;
                    hit.transform.gameObject.SetActive(false);
                }
            }
        }

        void Update()
        {
            CheckItem();
        }
    }
}