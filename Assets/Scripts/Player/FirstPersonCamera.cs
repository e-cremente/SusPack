using UnityEngine;
using Cinemachine;
using System;
using Flow;

namespace PlayerAssembly
{
    public class FirstPersonCamera : CinemachineExtension
    {
        public float horizontalSpeed = 30f;
        public float verticalSpeed = 30f;
        [SerializeField]
        [Min(10f)]
        private float maxVerticalAngle = 70f;
        [SerializeField]
        private float minVerticalAngle = -70f;

        private Vector3 _currentRotation;

        public Vector3 currentRotation
        {
            get
            {
                return _currentRotation;
            }
        }

        [NonSerialized]
        public CameraSettings cameraSettings;

        protected override void Awake()
        {
            _currentRotation = transform.localRotation.eulerAngles;
            float initialSensitivity = PlayerPrefs.GetFloat("Sensitivity", 0);
            int invertedX = PlayerPrefs.GetInt("InvertX", 0);
            int invertedY = PlayerPrefs.GetInt("InvertY", 0);
            if (initialSensitivity != 0)
            {
                onUpdateSensitivity(initialSensitivity);
            }

            if (invertedX == 1)
                onInvertX();

            if (invertedY == 1)
                onInvertY();

            base.Awake();
        }

        void Start()
        {
            cameraSettings.SensitivityChanged += onUpdateSensitivity;
            cameraSettings.XInverted += onInvertX;
            cameraSettings.YInverted += onInvertY;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (vcam.Follow)
            {
                if(stage == CinemachineCore.Stage.Aim)
                {
                    state.RawOrientation = Quaternion.Euler(-_currentRotation.y, _currentRotation.x, 0f);
                }
            }
        }

        public void Rotate(Vector2 deltaInput)
        {
            _currentRotation.x += deltaInput.x * verticalSpeed * Time.deltaTime;
            _currentRotation.y += deltaInput.y * horizontalSpeed * Time.deltaTime;
            _currentRotation.y = Mathf.Clamp(_currentRotation.y, minVerticalAngle, maxVerticalAngle);
            transform.rotation = Quaternion.Euler(-_currentRotation.y, _currentRotation.x, 0f);
        }

        private void onUpdateSensitivity(float amount)
        {
            horizontalSpeed = amount;
            verticalSpeed = amount;
        }

        private void onInvertX()
        {
            verticalSpeed = -verticalSpeed;
        }

        private void onInvertY()
        {
            horizontalSpeed = -horizontalSpeed;
        }
    }
}
