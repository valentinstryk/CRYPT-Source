using Unity.VisualScripting;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    [CreateAssetMenu(fileName = "ShoutSpellSO", menuName = "ScriptableObjects/DungeonMaster/SpellsSO")]
    public class ShoutSpell : SpellSO
    {
        [SerializeField] private MagicMissile magicMissile;
        private Transform magicMissileTransform;
        [SerializeField] private GameObject shoutEffect;
        private Camera _playerCamera;
        private bool _echoEnabled;

        public override void CastSpell()
        {
            //if (spellCasted) return;
            magicMissileTransform = GameObject.FindGameObjectWithTag("MagicTransform").transform;
            var shootingDirection = CalculateDirection().normalized;

            var tempMissile = Instantiate(magicMissile, magicMissileTransform.position,
                _playerCamera.transform.rotation);
            tempMissile.GetComponent<Rigidbody>().AddForce(shootingDirection * 1000, ForceMode.Impulse);

            var magicEffect = Instantiate(shoutEffect, tempMissile.transform.position, Quaternion.identity,
                tempMissile.transform);

            SoundManager.Instance.PlayFxSound(SoundManager.Instance.SoundCollection.ShoutSound);


            SpellCasted?.Invoke(this);
        }


        private Vector3 CalculateDirection()
        {
            Ray ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 9));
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

        public override void Init(PlayerMagic player, Camera camera)
        {
            _playerCamera = camera;
        }
    }
}