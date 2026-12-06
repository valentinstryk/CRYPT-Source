using System.Collections;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class MagicMissile : MonoBehaviour
    {
        private void Awake()
        {
            StartCoroutine(DestroyMissile());
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<EnemyRagdoll>()) return;
            if (!other.gameObject.GetComponent<Enemy>().playerEnteredRoom) return;
            var r = other.gameObject.GetComponent<Rigidbody>();
            other.gameObject.GetComponent<EnemyRagdoll>().EnableRagdoll();
            r.AddForce(-r.linearVelocity * 500, ForceMode.Impulse);
        }

        private IEnumerator DestroyMissile()
        {
            yield return new WaitForSeconds(1.5f);
            Destroy(transform.gameObject);
        }

        /* void OnCollisionEnter(Collision collision)
         {
             if (!collision.gameObject.CompareTag("Enemy")) return;
             Debug.Log("Я столкнулся с" + collision.gameObject.name);
             var r = collision.gameObject.GetComponent<Rigidbody>();
             r.AddForce(-r.linearVelocity * 1000, ForceMode.Impulse);
         }
         */
    }
}