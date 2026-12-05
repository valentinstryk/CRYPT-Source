using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace DungeonMaster.Scripts
{
    public class Bullet : MonoBehaviour

    {
        private IObjectPool<Bullet> _myPool;
        [SerializeField] private float delay = 2f;

        public IObjectPool<Bullet> MyPool
        {
            set => _myPool = value;
        }

        public void Deactivate()
        {
            StartCoroutine(BulletDeactivation(delay));
        }

        IEnumerator BulletDeactivation(float delay)
        {
            yield return new WaitForSeconds(delay);

            Rigidbody rb = GetComponent<Rigidbody>();
            rb.linearVelocity = new Vector3(0, 0, 0);
            rb.angularVelocity = new Vector3(0, 0, 0);

            _myPool.Release(this);
        }
    }
}