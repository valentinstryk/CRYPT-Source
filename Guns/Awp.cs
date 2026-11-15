using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class Awp : Gun

    {
        void Awake()
        {
            base.Awake();
        }


        public override void CheckEnemy()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit[] hits = Physics.RaycastAll(ray, layerMask);
            foreach (RaycastHit hit in hits)
            {
                if (hit.transform.TryGetComponent<Enemy>(out Enemy enemy))
                {
                    enemy.GetDamage(weapon.damage);
                    Instantiate(impactEffect, hit.point, Quaternion.identity);
                }
            }
        }
    }
}