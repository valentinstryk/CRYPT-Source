using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerDeath : Attackable
    {
        [SerializeField] private Transform camera;
        [SerializeField] private Transform weaponHolder; 
        [SerializeField] private float frequency = 5f;
        [SerializeField] private float amplitude = 0.01f;
        [SerializeField] private Image blackScreen;
        [SerializeField] private float fallSpeed;
        private bool _deathAnimation;

        private Vector3 _startCameraPos;

        public static event Action PlayerDeathEvent;

        private void Awake()
        {
            _startCameraPos = camera.localPosition;
            _startCameraPos.y = 0;
        }

        private void Update()
        {
            if (_deathAnimation)
            {
                if (fallSpeed >= 1) return;
                fallSpeed += Time.deltaTime / 0.5f;
            }
        }

        private void Death()
        {
            foreach (Transform child in weaponHolder)
            {
                child.gameObject.SetActive(false);
            }

            StartCoroutine(DeathRoutine());
        }

        private Vector3 ShakeMotion()
        {
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Cos(Time.time * frequency) * amplitude;
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude / 2;
            return pos;
        }

        private void PlayMotion()
        {
            camera.localPosition += ShakeMotion();
            ResetMotion();
        }

        private void ResetMotion()
        {
            if (camera.localPosition == _startCameraPos) return;
            camera.localPosition = Vector3.Lerp(camera.localPosition, _startCameraPos, Time.deltaTime * 1f);
        }

        private IEnumerator DeathRoutine()
        {
            float timer = 0;
            while (timer < 2f)
            {
                PlayMotion();
                timer += Time.deltaTime;
                yield return null;
            }

            timer = 0;
            _deathAnimation = true;
            var cameraPos = camera.localPosition;
            var kneePos = new Vector3(cameraPos.x, cameraPos.y - 1.3f, cameraPos.z);
            while (_deathAnimation && timer < 1.5f)
            {
                camera.localPosition =
                    Vector3.Lerp(cameraPos, kneePos, fallSpeed);
                timer += Time.deltaTime;
                PlayMotion();
                yield return null;
            }

            _deathAnimation = false;
            fallSpeed = 0;
            timer = 0;
            var cameraRotation = camera.localRotation;
            var targetAngle = Quaternion.Euler(0, 0, cameraRotation.z - 80f);
            _deathAnimation = true;
            while (_deathAnimation && timer < 3f)
            {
                camera.localRotation = Quaternion.Slerp(cameraRotation, targetAngle, fallSpeed);
                timer += Time.deltaTime;
                if (!blackScreen.gameObject.activeSelf && timer > 1.8f)
                {
                    blackScreen.gameObject.SetActive(true);
                }

                yield return null;
            }

            PlayerDeathEvent?.Invoke();
        }


        void OnEnable() => PlayerHealth.PlayerDied += Death;
        void OnDisable() => PlayerHealth.PlayerDied -= Death;
    }
}