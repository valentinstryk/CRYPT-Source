using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonMaster.Scripts
{
    public class Portal : MonoBehaviour
    {
        public static event Action NewLevel;
        public int currentLevel = 1;
        public bool isActivated = false; 


        void OnTriggerEnter(Collider other)
        {
            if (isActivated) return;
            if (!other.GetComponent<PlayerMovement>()) return;
            isActivated = true;
            currentLevel++;
            GameUIManager.Instance.UpdateLevelInfo(currentLevel.ToString());
            StartCoroutine(TriggerNextLevelRoutine());
        }

        IEnumerator TriggerNextLevelRoutine()
        {
            yield return new WaitForEndOfFrame();

            NewLevel?.Invoke();
            Destroy(gameObject);
        }
    }
}