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
    /// - Carga automáticamente las 3 pistas Lo-Fi Tycoon desde Resources/Audio/Music/
    ///   (con soporte opcional de sobreescritura desde el Inspector).
    /// - Utiliza doble AudioSource para realizar transiciones suaves (crossfade en tiempo no escalado)
    ///   entre Menú Principal, Oficina/Gameplay y la Gala de los Game Awards (GOTY).
    /// - Persiste el volumen y estado de silencio en PlayerPrefs.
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
        [SerializeField, Range(0f, 1f)] private float volumenPorDefecto = 0.50f;
        [SerializeField, Range(0.2f, 4f)] private float duracionCrossfade = 1.25f;

        private static MusicaFondoManager _instancia;

        private AudioSource _fuenteA;
        private AudioSource _fuenteB;
        private bool _usandoFuenteA = true;
        private Coroutine _corrutinaFade;

        private TemaMusicaFondo _temaActual = TemaMusicaFondo.Ninguno;
        private TemaMusicaFondo _temaPrevioGala = TemaMusicaFondo.OficinaGameplay;
        private float _volumenMusica = 0.50f;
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
                return _instancia;
            }

            MusicaFondoManager existente = FindAnyObjectByType<MusicaFondoManager>(FindObjectsInactive.Include);
            if (existente != null)
            {
                _instancia = existente;
                _instancia.AsegurarInicializacion();
                return _instancia;
            }

            GameObject host = hostPreferido;
            if (host == null)
            {
                host = new GameObject("MusicaFondoManager");
            }

            _instancia = host.GetComponent<MusicaFondoManager>() ?? host.AddComponent<MusicaFondoManager>();
            _instancia.AsegurarInicializacion();
            return _instancia;
        }

        private void Awake()
        {
            if (_instancia != null && _instancia != this)
            {
                Destroy(this);
                return;
            }

            _instancia = this;
            AsegurarInicializacion();
        }

        private void OnDestroy()
        {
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

            _fuenteA = CrearFuenteAudio("BGM_Source_A");
            _fuenteB = CrearFuenteAudio("BGM_Source_B");

            _inicializado = true;
        }

        private AudioSource CrearFuenteAudio(string nombreHijo)
        {
            Transform existente = transform.Find(nombreHijo);
            GameObject go = existente != null ? existente.gameObject : new GameObject(nombreHijo);
            if (existente == null)
            {
                go.transform.SetParent(transform, false);
            }

            AudioSource src = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f; // 2D estéreo
            src.volume = 0f;
            src.mute = _silenciado;
            return src;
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
            if (nuevoTema == TemaMusicaFondo.Ninguno) return;

            AudioClip clipDestino = ObtenerClipPorTema(nuevoTema);
            if (clipDestino == null)
            {
                Debug.LogWarning($"[MusicaFondoManager] No se encontró AudioClip para el tema '{nuevoTema}'.");
                return;
            }

            AudioSource fuenteActiva = _usandoFuenteA ? _fuenteA : _fuenteB;
            if (_temaActual == nuevoTema && fuenteActiva != null && fuenteActiva.isPlaying && fuenteActiva.clip == clipDestino)
            {
                return;
            }

            _temaActual = nuevoTema;
            OnTemaCambiado?.Invoke(nuevoTema);

            AudioSource fuenteEntrante = _usandoFuenteA ? _fuenteB : _fuenteA;
            AudioSource fuenteSaliente = fuenteActiva;
            _usandoFuenteA = !_usandoFuenteA;

            fuenteEntrante.clip = clipDestino;
            fuenteEntrante.volume = 0f;
            fuenteEntrante.mute = _silenciado;
            fuenteEntrante.Play();

            if (_corrutinaFade != null)
            {
                StopCoroutine(_corrutinaFade);
            }

            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaFade = StartCoroutine(CorrutinaCrossfade(fuenteSaliente, fuenteEntrante));
            }
            else
            {
                if (fuenteSaliente != null)
                {
                    fuenteSaliente.volume = 0f;
                    fuenteSaliente.Stop();
                }
                fuenteEntrante.volume = VolumenEfectivoActual();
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
            AudioSource activa = _usandoFuenteA ? _fuenteA : _fuenteB;
            AudioSource inactiva = _usandoFuenteA ? _fuenteB : _fuenteA;

            if (activa != null)
            {
                activa.mute = _silenciado;
                if (_corrutinaFade == null)
                {
                    activa.volume = VolumenEfectivoActual();
                }
            }
            if (inactiva != null)
            {
                inactiva.mute = _silenciado;
            }
        }

        private AudioClip ObtenerClipPorTema(TemaMusicaFondo tema) => tema switch
        {
            TemaMusicaFondo.MenuPrincipal => pistaMenuPrincipal,
            TemaMusicaFondo.OficinaGameplay => pistaOficinaGameplay,
            TemaMusicaFondo.GalaGoty => pistaGalaGoty,
            _ => null
        };

        private IEnumerator CorrutinaCrossfade(AudioSource saliente, AudioSource entrante)
        {
            float dur = Mathf.Max(0.15f, duracionCrossfade);
            float t = 0f;
            float volInicialSaliente = saliente != null ? saliente.volume : 0f;

            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / dur);
                // Curva suave (equal-power aproximada)
                float fadeIn = Mathf.Sin(k * Mathf.PI * 0.5f);
                float fadeOut = Mathf.Cos(k * Mathf.PI * 0.5f);

                float objetivo = VolumenEfectivoActual();
                if (entrante != null)
                {
                    entrante.mute = _silenciado;
                    entrante.volume = objetivo * fadeIn;
                }
                if (saliente != null && saliente.isPlaying)
                {
                    saliente.mute = _silenciado;
                    saliente.volume = volInicialSaliente * fadeOut;
                }
                yield return null;
            }

            if (entrante != null)
            {
                entrante.mute = _silenciado;
                entrante.volume = VolumenEfectivoActual();
            }

            if (saliente != null)
            {
                saliente.volume = 0f;
                saliente.Stop();
            }

            _corrutinaFade = null;
        }
    }
}
