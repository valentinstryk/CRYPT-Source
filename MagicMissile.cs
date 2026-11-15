using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class MagicMissile : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<EnemyRagdoll>()) return;
            Debug.Log(other.gameObject.name);
            var r = other.gameObject.GetComponent<Rigidbody>();
            other.gameObject.GetComponent<EnemyRagdoll>().EnableRagdoll();
            other.gameObject.GetComponent<Enemy>().canAttack = false;
            r.AddForce(-r.linearVelocity * 500, ForceMode.Impulse);
            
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