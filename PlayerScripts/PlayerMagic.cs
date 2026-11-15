using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class PlayerMagic : MonoBehaviour
    {
        public MagicMissile magicMissile;
        public Transform magicMissileTransform;
        public Camera playerCamera;
        private float nextTimeToFire;
        private float cooldownWindow = 2f;
        public int mana = 100;
        public GameObject shoutEffect;
        public Transform shoutEffectParent;

        void Awake()
        {
            GameUIManager.Instance.UpdatePlayerManaInfo(mana);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time > nextTimeToFire && mana > 0)
            {
                ShoutSpell();
            }
        }

        public void ShoutSpell()
        {
            if (mana < 20) return;
            var shootingDirection = CalculateDirection().normalized;

            var tempMissile = Instantiate(magicMissile, magicMissileTransform.position, Quaternion.identity,
                magicMissileTransform);
            tempMissile.GetComponent<Rigidbody>().AddForce(shootingDirection * 1000, ForceMode.Impulse);

            var magicEffect = Instantiate(shoutEffect, tempMissile.transform.position, Quaternion.identity,
                tempMissile.transform);

            nextTimeToFire = Time.time + cooldownWindow;
            mana -= 20;

            GameUIManager.Instance.UpdatePlayerManaInfo(mana);
        }

        Vector3 CalculateDirection()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 9));
            Vector3 targetPoint;
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = ray.GetPoint(100);
            }

            Vector3 direction = targetPoint - magicMissileTransform.position;
            return direction;
        }
    }
}