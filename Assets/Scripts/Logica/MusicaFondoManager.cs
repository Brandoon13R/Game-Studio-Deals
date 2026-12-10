using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    public enum TemaMusicaFondo
    {
        Ninguno = 0,
        MenuPrincipal = 1,
        OficinaGameplay = 2,
        GalaGoty = 3
    }

    /// <summary>
    /// Gestor POO de música de fondo para Game Studio & Deals.
    /// - Utiliza ESTRICTAMENTE UN ÚNICO AudioSource en un GameObject dedicado para garantizar
    ///   que jamás puedan reproducirse dos canciones al mismo tiempo.
    /// - Realiza transición limpia (fade-out completo -> Stop -> cambio de pista -> fade-in)
    ///   en tiempo no escalado entre Menú Principal, Oficina/Gameplay y Gala GOTY.
    /// - Carga automáticamente las 3 pistas desde Resources/Audio/Music/ (con override opcional en Inspector).
    /// - Persiste volumen y silencio en PlayerPrefs y soporta atajo rápido con tecla M (fuera de inputs).
    /// </summary>
    public class MusicaFondoManager : MonoBehaviour
    {
        public const string RutaRecursoMenu = "Audio/Music/gsd_menu_lofi";
        public const string RutaRecursoGameplay = "Audio/Music/gsd_gameplay_lofi";
        public const string RutaRecursoGotyGala = "Audio/Music/gsd_goty_gala";

        private const string PrefsKeyVolumenMusica = "gsd_music_volume";
        private const string PrefsKeyMusicaSilenciada = "gsd_music_muted";

        [Header("Pistas Opcionales (si se dejan vacías se cargan automáticamente desde Resources)")]
        [SerializeField] private AudioClip pistaMenuPrincipal;
        [SerializeField] private AudioClip pistaOficinaGameplay;
        [SerializeField] private AudioClip pistaGalaGoty;

        [Header("Configuración de Reproducción")]
        [SerializeField, Range(0f, 1f)] private float volumenPorDefecto = 0.48f;
        [SerializeField, Range(0.05f, 1.5f)] private float duracionFadeOut = 0.25f;
        [SerializeField, Range(0.05f, 1.5f)] private float duracionFadeIn = 0.40f;

        private static MusicaFondoManager _instancia;

        private AudioSource _fuenteUnica;
        private Coroutine _corrutinaTransicion;

        private TemaMusicaFondo _temaActual = TemaMusicaFondo.Ninguno;
        private TemaMusicaFondo _temaPrevioGala = TemaMusicaFondo.OficinaGameplay;
        private float _volumenMusica = 0.48f;
        private bool _silenciado = false;
        private bool _inicializado = false;

        public static MusicaFondoManager Instancia => _instancia;
        public TemaMusicaFondo TemaActual => _temaActual;
        public float VolumenMusica => _volumenMusica;
        public bool Silenciado => _silenciado;

        public event Action<float, bool> OnVolumenMusicaCambiado;
        public event Action<TemaMusicaFondo> OnTemaCambiado;

        public static MusicaFondoManager ObtenerOCrear(GameObject hostPreferido = null)
        {
            if (_instancia != null)
            {
                _instancia.AsegurarInicializacion();
                return _instancia;
            }

            MusicaFondoManager existente = FindAnyObjectByType<MusicaFondoManager>(FindObjectsInactive.Include);
            if (existente != null)
            {
                _instancia = existente;
                _instancia.AsegurarInicializacion();
                return _instancia;
            }

            // Crear siempre un GameObject raíz dedicado para que nunca se desactive al ocultar paneles UI
            GameObject host = new GameObject("MusicaFondoManager");
            _instancia = host.AddComponent<MusicaFondoManager>();
            _instancia.AsegurarInicializacion();
            return _instancia;
        }

        private void Awake()
        {
            if (_instancia != null && _instancia != this)
            {
                DetenerTodasLasFuentesLocales();
                Destroy(this);
                return;
            }

            _instancia = this;
            AsegurarInicializacion();
        }

        private void OnDestroy()
        {
            DetenerTodasLasFuentesLocales();
            if (_instancia == this)
            {
                _instancia = null;
            }
        }

        private void Update()
        {
            bool toggleMute = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            {
                toggleMute = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.M))
            {
                toggleMute = true;
            }
#endif
            if (toggleMute && !EstaEscribiendoEnCampoTexto())
            {
                AlternarSilencio();
            }
        }

        private static bool EstaEscribiendoEnCampoTexto()
        {
            if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
            {
                return false;
            }

            GameObject sel = EventSystem.current.currentSelectedGameObject;
            return sel.GetComponent<TMP_InputField>() != null ||
                   sel.GetComponent<UnityEngine.UI.InputField>() != null;
        }

        private void AsegurarInicializacion()
        {
            if (_inicializado) return;

            _volumenMusica = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefsKeyVolumenMusica, volumenPorDefecto));
            _silenciado = PlayerPrefs.GetInt(PrefsKeyMusicaSilenciada, 0) == 1;

            if (pistaMenuPrincipal == null)
            {
                pistaMenuPrincipal = Resources.Load<AudioClip>(RutaRecursoMenu);
            }
            if (pistaOficinaGameplay == null)
            {
                pistaOficinaGameplay = Resources.Load<AudioClip>(RutaRecursoGameplay);
            }
            if (pistaGalaGoty == null)
            {
                pistaGalaGoty = Resources.Load<AudioClip>(RutaRecursoGotyGala);
            }

            // Limpiar cualquier hijo antiguo BGM_Source_A / BGM_Source_B si existiera
            LimpiarFuentesDuplicadas();

            Transform existente = transform.Find("BGM_SingleSource");
            GameObject go = existente != null ? existente.gameObject : new GameObject("BGM_SingleSource");
            if (existente == null)
            {
                go.transform.SetParent(transform, false);
            }

            _fuenteUnica = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();
            _fuenteUnica.playOnAwake = false;
            _fuenteUnica.loop = true;
            _fuenteUnica.spatialBlend = 0f;
            _fuenteUnica.volume = 0f;
            _fuenteUnica.mute = _silenciado;

            _inicializado = true;
        }

        private void LimpiarFuentesDuplicadas()
        {
            string[] legados = { "BGM_Source_A", "BGM_Source_B" };
            for (int i = 0; i < legados.Length; i++)
            {
                Transform t = transform.Find(legados[i]);
                if (t != null)
                {
                    AudioSource s = t.GetComponent<AudioSource>();
                    if (s != null) s.Stop();
                    Destroy(t.gameObject);
                }
            }
        }

        private void DetenerTodasLasFuentesLocales()
        {
            if (_corrutinaTransicion != null)
            {
                StopCoroutine(_corrutinaTransicion);
                _corrutinaTransicion = null;
            }
            if (_fuenteUnica != null)
            {
                _fuenteUnica.Stop();
                _fuenteUnica.volume = 0f;
            }
        }

        public void ReproducirMenuPrincipal() => CambiarTema(TemaMusicaFondo.MenuPrincipal);
        public void ReproducirOficinaGameplay() => CambiarTema(TemaMusicaFondo.OficinaGameplay);

        public void ReproducirGalaGoty()
        {
            if (_temaActual != TemaMusicaFondo.GalaGoty && _temaActual != TemaMusicaFondo.Ninguno)
            {
                _temaPrevioGala = _temaActual;
            }
            CambiarTema(TemaMusicaFondo.GalaGoty);
        }

        public void RestaurarMusicaPreviaAGala()
        {
            if (_temaActual != TemaMusicaFondo.GalaGoty) return;
            TemaMusicaFondo destino = _temaPrevioGala != TemaMusicaFondo.Ninguno
                ? _temaPrevioGala
                : TemaMusicaFondo.OficinaGameplay;
            CambiarTema(destino);
        }

        public void CambiarTema(TemaMusicaFondo nuevoTema)
        {
            AsegurarInicializacion();
            if (nuevoTema == TemaMusicaFondo.Ninguno || _fuenteUnica == null) return;

            AudioClip clipDestino = ObtenerClipPorTema(nuevoTema);
            if (clipDestino == null)
            {
                Debug.LogWarning($"[MusicaFondoManager] No se encontró AudioClip para el tema '{nuevoTema}'.");
                return;
            }

            if (_temaActual == nuevoTema && _fuenteUnica.clip == clipDestino && (_fuenteUnica.isPlaying || _corrutinaTransicion != null))
            {
                return;
            }

            _temaActual = nuevoTema;
            OnTemaCambiado?.Invoke(nuevoTema);

            if (_corrutinaTransicion != null)
            {
                StopCoroutine(_corrutinaTransicion);
                _corrutinaTransicion = null;
            }

            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaTransicion = StartCoroutine(CorrutinaCambiarPistaUnica(clipDestino));
            }
            else
            {
                _fuenteUnica.Stop();
                _fuenteUnica.clip = clipDestino;
                _fuenteUnica.time = 0f;
                _fuenteUnica.mute = _silenciado;
                _fuenteUnica.volume = VolumenEfectivoActual();
                _fuenteUnica.Play();
            }
        }

        public void EstablecerVolumen(float nuevoVolumen)
        {
            AsegurarInicializacion();
            _volumenMusica = Mathf.Clamp01(nuevoVolumen);
            if (_volumenMusica > 0.001f && _silenciado)
            {
                _silenciado = false;
                PlayerPrefs.SetInt(PrefsKeyMusicaSilenciada, 0);
            }

            PlayerPrefs.SetFloat(PrefsKeyVolumenMusica, _volumenMusica);
            PlayerPrefs.Save();
            AplicarVolumenInmediato();
            OnVolumenMusicaCambiado?.Invoke(_volumenMusica, _silenciado);
        }

        public void EstablecerSilenciado(bool silenciar)
        {
            AsegurarInicializacion();
            _silenciado = silenciar;
            PlayerPrefs.SetInt(PrefsKeyMusicaSilenciada, _silenciado ? 1 : 0);
            PlayerPrefs.Save();
            AplicarVolumenInmediato();
            OnVolumenMusicaCambiado?.Invoke(_volumenMusica, _silenciado);
        }

        public void AlternarSilencio() => EstablecerSilenciado(!_silenciado);

        private float VolumenEfectivoActual() => _silenciado ? 0f : _volumenMusica;

        private void AplicarVolumenInmediato()
        {
            if (_fuenteUnica == null) return;
            _fuenteUnica.mute = _silenciado;
            if (_corrutinaTransicion == null)
            {
                _fuenteUnica.volume = VolumenEfectivoActual();
            }
        }

        private AudioClip ObtenerClipPorTema(TemaMusicaFondo tema) => tema switch
        {
            TemaMusicaFondo.MenuPrincipal => pistaMenuPrincipal,
            TemaMusicaFondo.OficinaGameplay => pistaOficinaGameplay,
            TemaMusicaFondo.GalaGoty => pistaGalaGoty,
            _ => null
        };

        /// <summary>
        /// Transición estrictamente secuencial sobre una única fuente de audio:
        /// 1) Fade-out de la pista saliente hasta 0 y Stop() completo.
        /// 2) Cambio de AudioClip desde el inicio (time = 0) y Play().
        /// 3) Fade-in limpio hasta el volumen objetivo.
        /// Nunca suenan dos pistas simultáneamente.
        /// </summary>
        private IEnumerator CorrutinaCambiarPistaUnica(AudioClip clipDestino)
        {
            // Fase 1: Apagar completamente la canción anterior si estaba sonando
            if (_fuenteUnica.isPlaying && _fuenteUnica.volume > 0.001f)
            {
                float volInicial = _fuenteUnica.volume;
                float durOut = Mathf.Max(0.05f, duracionFadeOut);
                float tOut = 0f;
                while (tOut < durOut)
                {
                    tOut += Time.unscaledDeltaTime;
                    float k = Mathf.Clamp01(tOut / durOut);
                    _fuenteUnica.volume = volInicial * (1f - k);
                    yield return null;
                }
            }

            _fuenteUnica.Stop();
            _fuenteUnica.volume = 0f;

            // Fase 2: Cargar y arrancar únicamente la nueva pista
            _fuenteUnica.clip = clipDestino;
            _fuenteUnica.time = 0f;
            _fuenteUnica.mute = _silenciado;
            _fuenteUnica.Play();

            // Fase 3: Fade-in limpio
            float durIn = Mathf.Max(0.05f, duracionFadeIn);
            float tIn = 0f;
            while (tIn < durIn)
            {
                tIn += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(tIn / durIn);
                _fuenteUnica.mute = _silenciado;
                _fuenteUnica.volume = VolumenEfectivoActual() * k;
                yield return null;
            }

            _fuenteUnica.mute = _silenciado;
            _fuenteUnica.volume = VolumenEfectivoActual();
            _corrutinaTransicion = null;
        }
    }
}
