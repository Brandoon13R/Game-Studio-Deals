using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Lightweight script that animates the 3D Server Rack LED matrix in green, amber, and cyan tones
    /// using MaterialPropertyBlock (zero material allocations) and subtly modulates the rack's ambient LED point light.
    /// </summary>
    public class ServerLedBlink : MonoBehaviour
    {
        [Serializable]
        public struct LedEntry
        {
            public Renderer ledRenderer;
            public Color baseColor;
            public Color emissionColor;
            public float speed;
            public float phaseOffset;
            public bool rapidDataFlicker;
        }

        [Header("Server Rack LED Matrix")]
        [SerializeField] private LedEntry[] leds = Array.Empty<LedEntry>();

        [Header("Optional Ambient LED Glow Light")]
        [SerializeField] private Light rackAmbientLight;
        [SerializeField] private float baseLightIntensity = 1.15f;
        [SerializeField] private float lightPulseAmplitude = 0.22f;

        private MaterialPropertyBlock _mpb;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
        }

        private void Update()
        {
            if (leds == null || leds.Length == 0)
            {
                return;
            }

            if (_mpb == null)
            {
                _mpb = new MaterialPropertyBlock();
            }

            float t = Time.unscaledTime;

            for (int i = 0; i < leds.Length; i++)
            {
                LedEntry entry = leds[i];
                if (entry.ledRenderer == null)
                {
                    continue;
                }

                float wave = Mathf.Sin((t * entry.speed) + entry.phaseOffset);
                float brightness;

                if (entry.rapidDataFlicker)
                {
                    // Smooth stepped data-activity blink for network/disk activity LEDs
                    float harmonic = Mathf.Sin((t * entry.speed * 2.7f) + (entry.phaseOffset * 1.9f));
                    brightness = (wave * harmonic) > -0.15f ? 1.0f : 0.22f;
                }
                else
                {
                    // Smooth breathing pulse for status LEDs
                    brightness = Mathf.Lerp(0.32f, 1.0f, (wave + 1f) * 0.5f);
                }

                Color currentBase = Color.Lerp(entry.baseColor * 0.28f, entry.baseColor, brightness);
                Color currentEmission = entry.emissionColor * brightness;

                entry.ledRenderer.GetPropertyBlock(_mpb);
                _mpb.SetColor(BaseColorId, currentBase);
                _mpb.SetColor(ColorId, currentBase);
                _mpb.SetColor(EmissionColorId, currentEmission);
                entry.ledRenderer.SetPropertyBlock(_mpb);
            }

            if (rackAmbientLight != null)
            {
                float pulse = Mathf.Sin(t * 2.4f) * 0.5f + Mathf.Sin(t * 5.1f) * 0.5f;
                rackAmbientLight.intensity = baseLightIntensity + (pulse * lightPulseAmplitude);
            }
        }
    }
}
