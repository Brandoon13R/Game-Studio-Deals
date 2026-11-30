using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Controls the secondary isometric camera that orbits 360 degrees around the 3D Office diorama
    /// in MainMenuScene and renders it into a transparent RenderTexture (Alpha = 0) displayed
    /// inside the central RawImage of the Main Menu.
    /// </summary>
    [ExecuteAlways]
    public class OfficeTurntableCamera : MonoBehaviour
    {
        [Header("Turntable References")]
        [SerializeField] private Camera turntableCamera;
        [SerializeField] private Transform orbitTarget;
        [SerializeField] private RawImage targetRawImage;
        [SerializeField] private GameObject officeDioramaRoot;

        [Header("Isometric Orbit Configuration")]
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.35f, 0f);
        [SerializeField] private float orbitDistance = 12.5f;
        [SerializeField] private float pitchDegrees = 30f;
        [SerializeField] private float initialYawDegrees = 45f;
        [SerializeField] private float rotationSpeedDegreesPerSec = 14f;
        [SerializeField] private float orthographicSize = 3.55f;

        [Header("RenderTexture Settings (Transparent Alpha = 0)")]
        [SerializeField] private int textureWidth = 1024;
        [SerializeField] private int textureHeight = 720;

        private RenderTexture _runtimeRenderTexture;
        private float _currentYawDegrees;

        private void Awake()
        {
            _currentYawDegrees = initialYawDegrees;
            EnsureRenderTextureAndCameraSetup();
            UpdateCameraTransform();
        }

        private void OnEnable()
        {
            if (officeDioramaRoot != null && !officeDioramaRoot.activeSelf)
            {
                officeDioramaRoot.SetActive(true);
            }

            EnsureRenderTextureAndCameraSetup();
            UpdateCameraTransform();
        }

        private void OnDisable()
        {
            if (Application.isPlaying && officeDioramaRoot != null)
            {
                officeDioramaRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            ReleaseRuntimeRenderTexture();
        }

        private void Update()
        {
            if (Application.isPlaying)
            {
                _currentYawDegrees = Mathf.Repeat(_currentYawDegrees + rotationSpeedDegreesPerSec * Time.unscaledDeltaTime, 360f);
            }

            UpdateCameraTransform();
        }

        /// <summary>
        /// Configures the secondary camera and creates/assigns a 32-bit ARGB RenderTexture with Alpha = 0
        /// (disabling HDR on the camera so URP preserves the 8-bit alpha channel instead of R11G11B10).
        /// </summary>
        public void EnsureRenderTextureAndCameraSetup()
        {
            if (turntableCamera == null)
            {
                turntableCamera = GetComponent<Camera>();
            }

            if (turntableCamera == null)
            {
                return;
            }

            int w = Mathf.Max(256, textureWidth);
            int h = Mathf.Max(256, textureHeight);

            if (_runtimeRenderTexture == null || _runtimeRenderTexture.width != w || _runtimeRenderTexture.height != h)
            {
                ReleaseRuntimeRenderTexture();

                _runtimeRenderTexture = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32)
                {
                    name = "OfficeTurntable_TransparentRT",
                    antiAliasing = 4,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                _runtimeRenderTexture.Create();
            }

            // Force non-HDR solid-color clear with Alpha = 0 so URP preserves full transparency
            turntableCamera.clearFlags = CameraClearFlags.SolidColor;
            turntableCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            turntableCamera.allowHDR = false;
            turntableCamera.orthographic = true;
            turntableCamera.orthographicSize = orthographicSize;
            turntableCamera.nearClipPlane = 0.3f;
            turntableCamera.farClipPlane = 45f;
            turntableCamera.targetTexture = _runtimeRenderTexture;

            UniversalAdditionalCameraData urpCamData = turntableCamera.GetComponent<UniversalAdditionalCameraData>();
            if (urpCamData == null)
            {
                urpCamData = turntableCamera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            }
            urpCamData.renderPostProcessing = false;
            urpCamData.renderShadows = true;
            urpCamData.antialiasing = AntialiasingMode.None;

            if (targetRawImage != null)
            {
                targetRawImage.texture = _runtimeRenderTexture;
                targetRawImage.color = Color.white;
                targetRawImage.raycastTarget = false;
            }
        }

        public void UpdateCameraTransform()
        {
            if (turntableCamera == null)
            {
                return;
            }

            Vector3 pivot = (orbitTarget != null ? orbitTarget.position : Vector3.zero) + targetOffset;
            Quaternion rotation = Quaternion.Euler(pitchDegrees, _currentYawDegrees, 0f);
            Vector3 cameraPos = pivot - (rotation * Vector3.forward * orbitDistance);

            turntableCamera.transform.SetPositionAndRotation(cameraPos, rotation);
            turntableCamera.orthographicSize = orthographicSize;
        }

        private void ReleaseRuntimeRenderTexture()
        {
            if (_runtimeRenderTexture != null)
            {
                if (turntableCamera != null && turntableCamera.targetTexture == _runtimeRenderTexture)
                {
                    turntableCamera.targetTexture = null;
                }
                if (targetRawImage != null && targetRawImage.texture == _runtimeRenderTexture)
                {
                    targetRawImage.texture = null;
                }

                _runtimeRenderTexture.Release();
                if (Application.isPlaying)
                {
                    Destroy(_runtimeRenderTexture);
                }
                else
                {
                    DestroyImmediate(_runtimeRenderTexture);
                }
                _runtimeRenderTexture = null;
            }
        }
    }
}
