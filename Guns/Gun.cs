using TMPro;
using UnityEngine;
using UnityEngine.Pool;


namespace DungeonMaster.Scripts
{
    public class Gun : MonoBehaviour
    {
        private IObjectPool<Bullet> _bulletPool;
        [SerializeField] private int defaultCapacity;
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private int maxSize;
        [SerializeField] private float bulletVelocity;
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private float nextTimeToFire;
        [SerializeField] private SoundCollection soundCollection;
        [SerializeField] private Animator animator;
        [SerializeField] protected GameObject impactEffect;
        public GameObject shotPrefab;
        public Transform firePoint;
        public Camera playerCamera;
        public LayerMask layerMask;

        public bool isEquipped;
        public TextMeshPro gunInformation;

        public WeaponData weapon;


        public void Awake()
        {
            gunInformation = transform.GetComponentInChildren<TextMeshPro>(true);
            playerCamera = FindObjectOfType<Camera>();
            _bulletPool = new ObjectPool<Bullet>(CreateBullet, OnBulletGet, OnBulletRelease, OnBulletDestroy,
                collectionCheck, defaultCapacity, maxSize);
        }

        void Start()
        {
            if (!isEquipped)
            {
                GameUIManager.Instance.ShowItemDescription(gunInformation,
                    weapon.cost);
            }
        }

        private Bullet CreateBullet()
        {
            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            bullet.MyPool = _bulletPool;
            return bullet;
        }

        private void OnBulletGet(Bullet bullet)
        {
            bullet.gameObject.SetActive(true);
        }

        private void OnBulletRelease(Bullet bullet)
        {
            bullet.gameObject.SetActive(false);
        }

        private void OnBulletDestroy(Bullet bullet)
        {
            Destroy(bullet.gameObject);
        }


        public virtual void FixedUpdate()
        {
            if (Input.GetButton("Fire1") && Time.time > nextTimeToFire && isEquipped)
            {
                TriggerEffect();
                SoundManager.Instance.PlayFxSound(soundCollection.sounds[1], 1f);
                animator.SetTrigger("Shoot");
                Bullet bullet = _bulletPool.Get();
                Vector3 shootingDirection = CalculateDirection().normalized;
                bullet.transform.position = firePoint.position;
                bullet.transform.forward = shootingDirection;
                bullet.GetComponent<Rigidbody>().AddForce(shootingDirection * bulletVelocity, ForceMode.Impulse);
                CheckEnemy();
                nextTimeToFire = Time.time + weapon.fireRate;
                bullet.Deactivate();
            }
        }

        public virtual Vector3 CalculateDirection()
        {
            Ray ray = new Ray(firePoint.position, playerCamera.transform.forward);
            RaycastHit hit;

            Vector3 targetPoint;
            if (Physics.Raycast(ray, out hit, 100, layerMask))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = ray.GetPoint(100);
            }


            Vector3 direction = targetPoint - firePoint.position;
            return direction;
        }


        public virtual void CheckEnemy()
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 1f));
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.GetComponent<Enemy>() == false) return;
                hit.transform.GetComponent<Enemy>().GetDamage(weapon.damage);
                int randomRange = Random.Range(2, 4);
                Debug.Log(randomRange);
                SoundManager.Instance.PlayFxSound(soundCollection.sounds[randomRange], 1f);
                Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        void Update()
        {
            //  switchWeapon.selectedGun.transform.position = gunPosition.transform.position;
        }

        private void TriggerEffect()
        {
            Instantiate(shotPrefab, transform);
        }
    }
}