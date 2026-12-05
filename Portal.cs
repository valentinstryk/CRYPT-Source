using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class Portal : MonoBehaviour
    {
        public static event Action NewLevel;
        private bool _isActivated = false;


        private void OnTriggerEnter(Collider other)
        {
            if (_isActivated) return;
            if (!other.GetComponent<PlayerMovement>()) return;
            StartCoroutine(TriggerNextLevelRoutine());
            _isActivated = true;
        }

        private IEnumerator TriggerNextLevelRoutine()
        {
            yield return new WaitForEndOfFrame();

            NewLevel?.Invoke();
            Destroy(gameObject);
        }
    }
}