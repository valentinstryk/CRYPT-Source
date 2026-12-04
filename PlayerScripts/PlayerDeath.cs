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
        private float _frequency = 5f;
        private float _amplitude = 0.01f;
        private float _fallSpeed;
        public Image BlackScreen;
        private bool _deathAnimation;

        private Vector3 _startCameraPos;

        public static event Action PlayerDeathEvent;

        void Awake()
        {
            _startCameraPos = camera.localPosition;
            _startCameraPos.y = 0;
        }

        void Update()
        {
            if (_deathAnimation)
            {
                if (_fallSpeed >= 1) return;
                _fallSpeed += Time.deltaTime / 0.5f;
            }
        }

        public void Death()
        {
            foreach (Transform child in weaponHolder)
            {
                child.gameObject.SetActive(false);
            }

            StartCoroutine(DeathRoutine());
        }

        Vector3 ShakeMotion()
        {
            Vector3 pos = Vector3.zero;
            pos.x = Mathf.Cos(Time.time * _frequency) * _amplitude;
            pos.y = Mathf.Sin(Time.time * _frequency) * _amplitude / 2;
            return pos;
        }

        void PlayMotion()
        {
            camera.localPosition += ShakeMotion();
            ResetMotion();
        }

        void ResetMotion()
        {
            if (camera.localPosition == _startCameraPos) return;
            camera.localPosition = Vector3.Lerp(camera.localPosition, _startCameraPos, Time.deltaTime * 1f);
        }

        IEnumerator DeathRoutine()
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
                    Vector3.Lerp(cameraPos, kneePos, _fallSpeed);
                timer += Time.deltaTime;
                PlayMotion();
                yield return null;
            }

            _deathAnimation = false;
            _fallSpeed = 0;
            timer = 0;
            var cameraRotation = camera.localRotation;
            var targetAngle = Quaternion.Euler(0, 0, cameraRotation.z - 80f);
            _deathAnimation = true;
            while (_deathAnimation && timer < 3f)
            {
                camera.localRotation = Quaternion.Slerp(cameraRotation, targetAngle, _fallSpeed);
                timer += Time.deltaTime;
                if (!BlackScreen.gameObject.activeSelf && timer > 1.8f)
                {
                    BlackScreen.gameObject.SetActive(true);
                }

                yield return null;
            }

            PlayerDeathEvent?.Invoke();
        }


        void OnEnable() => PlayerHealth.PlayerDied += Death;
        void OnDisable() => PlayerHealth.PlayerDied -= Death;
    }
}