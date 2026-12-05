using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;


namespace DungeonMaster.Scripts
{
    [RequireComponent(typeof(BoxCollider))]
    public class Gun : MonoBehaviour
    {
        #region Fields

        public TextMeshPro GunInformation => gunInformation;


        [Header("Bullet Pool")]
        private IObjectPool<Bullet> _bulletPool;
        [SerializeField] private int defaultCapacity;
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private int maxSize;
        [SerializeField] private bool collectionCheck = true;


        [Header("Shooting Attributes")]
        [SerializeField] private float bulletVelocity;
        [SerializeField] Transform firePoint;
        [SerializeField] private Transform bulletHolder;
        [SerializeField] LayerMask targetMask;
        private float _nextTimeToFire;


        [Header("Gun Effects")]
        [SerializeField] GameObject shotEffect;
        [SerializeField] protected GameObject hitEffect;
        [SerializeField] private TextMeshPro gunInformation;
        private Animator _animator;
        private Camera _playerCamera;


        [Header("Gun Conditions")]
        public bool isEquipped;
        private bool _inspect = false;
        private bool _isShooting;
        private bool _cantShoot = true;


        [Header("Other")]
        public WeaponData weapon;
        private Ray _ray;
        private readonly HashSet<GameObject> _hitObj = new HashSet<GameObject>();
        private Coroutine _reloadCoroutine;

        public static event Action<bool> Inspect;

        #endregion

        #region UnityFunctions

        void Awake()
        {
            bulletHolder = GameObject.FindGameObjectWithTag("PlayerBulletHolder").transform;
            gunInformation = transform.GetComponentInChildren<TextMeshPro>(true);
            _playerCamera = Camera.main;
            _bulletPool = new ObjectPool<Bullet>(CreateBullet, OnBulletGet, OnBulletRelease, OnBulletDestroy,
                collectionCheck, defaultCapacity, maxSize);
            _animator = GetComponentInChildren<Animator>();

           // if (!isEquipped) transform.GetComponent<SwayAndBob>().enabled = false;
        }

        void Start()
        {
            if (!isEquipped)
            {
                GameUIManager.Instance.ShowItemDescription(gunInformation,
                    weapon.cost);
            }
        }

        void Update()
        {
            if (Input.GetButton("Fire1") && Time.time > _nextTimeToFire && isEquipped && !_inspect)
            {
                _isShooting = true;
            }

            InspectWeapon();

            _ray = _playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 1f));
        }

        void FixedUpdate()
        {
            if (_isShooting && !_inspect && isEquipped)
            {
                //   TriggerEffect();

                SoundManager.Instance.PlayFxSound(
                    SoundManager.Instance.SoundCollection.GunShots[
                        Random.Range(0, SoundManager.Instance.SoundCollection.GunShots.Length)]);
                _animator.SetTrigger("Shoot");
                Bullet bullet = _bulletPool.Get();
                Vector3 shootingDirection = CalculateDirection().normalized;
                bullet.transform.position = firePoint.position;
                bullet.transform.forward = shootingDirection;
                bullet.GetComponent<Rigidbody>().AddForce(shootingDirection * bulletVelocity, ForceMode.Impulse);
                CheckEnemy();
                _nextTimeToFire = Time.time + weapon.fireRate;
                bullet.Deactivate();
                _isShooting = false;
            }
        }

        #endregion

        #region BulletPool

        private Bullet CreateBullet()
        {
            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation, bulletHolder);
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

        #endregion

        #region PrivateMethods

        private Vector3 CalculateDirection()
        {
            Vector3 targetPoint;
            if (Physics.Raycast(_ray, out var hit, 100, targetMask, QueryTriggerInteraction.Ignore))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = _ray.GetPoint(100);
            }

            Debug.DrawLine(_ray.origin, hit.point, Color.red, 1f);
            Vector3 direction = targetPoint - firePoint.position;
            return direction;
        }


        private void CheckEnemy()
        {
            if (Physics.SphereCast(_ray, 0.2f, out var hit, 100, targetMask, QueryTriggerInteraction.Ignore))
            {
                Debug.Log("Я смотрюю на " + gameObject.name);
                var enemyHit = hit.transform.GetComponentInParent<Enemy>();
                if (enemyHit == false || !enemyHit.playerEnteredRoom) return;

                if (weapon.piercing)
                {
                    _hitObj.Clear();
                    RaycastHit[] hits = Physics.RaycastAll(_ray, 100, targetMask, QueryTriggerInteraction.Ignore);
                    foreach (RaycastHit h in hits)
                    {
                        if (!_hitObj.Add(h.transform.gameObject)) continue;
                        if (!h.transform.TryGetComponent<Enemy>(out Enemy enemy) || !enemy.IsAlive) continue;
                        enemyHit.GetDamage(CalculateDamage());
                    }
                }

                else
                {
                    Debug.Log("урон");
                    enemyHit.GetDamage(CalculateDamage());
                }


                SoundManager.Instance.PlayFxSound(
                    SoundManager.Instance.SoundCollection.HitSounds[
                        Random.Range(0, SoundManager.Instance.SoundCollection.HitSounds.Length)]);
                Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }

        int CalculateDamage()
        {
            if (RollCritChance(weapon.critChance))
            {
                return weapon.damage * weapon.critMult;
            }

            return weapon.damage;
        }


        IEnumerator InfoPopUpDelay()
        {
            Inspect?.Invoke(true);
            _inspect = true;
            yield return new WaitForSeconds(0.4f);
            _reloadCoroutine = null;
        }

        IEnumerator InfoPopOffDelay()
        {
            yield return new WaitForSeconds(0.5f);

            _reloadCoroutine = null;
            Inspect?.Invoke(false);
            _inspect = false;
        }

        private bool RollCritChance(float chance)
        {
            return Random.value < chance / 100f;
        }

        private void InspectWeapon()
        {
            if (!isEquipped) return;
            if (Input.GetKey(KeyCode.F))
            {
                if (_reloadCoroutine == null)
                {
                    StartCoroutine(InfoPopUpDelay());
                    _animator.SetBool("Inspect", true);
                }
            }

            else
            {
                _animator.SetBool("Inspect", false);
                if (_reloadCoroutine == null)
                {
                    StartCoroutine(InfoPopOffDelay());
                    //gunAttributes.SetActive(false);
                }
            }
        }

        #endregion
    }
}