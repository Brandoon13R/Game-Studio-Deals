using System;
using System.Collections;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Modal animado reutilizable para Invitación y Transmisión en Vivo ("World Premiere" / "Gamescom"):
    /// - Modo 1 (Invitación): permite elegir qué presentar (Teaser, Tráiler de Gameplay, Demo + Streamers)
    ///   mostrando el % de avance, bugs actuales, riesgo y costo (con descuento/gratis si nominado o ganador GOTY).
    /// - Modo 2 (Transmisión en Escenario): secuencia animada con WaitForSecondsRealtime en 3 tiempos
    ///   (Cortinilla → Ficha completa del juego con rasgos y plataformas → Reacciones de prensa y barra de Hype en vivo)
    ///   con botón de Saltar y pausa automática del TimeControlManager.
    /// </summary>
    public class InterfazPresentacionEvento : MonoBehaviour
    {
        private class TarjetaOpcionFormatoUI
        {
            public FormatoPresentacionEvento formato;
            public Image fondo;
            public Image franja;
            public Button boton;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtRiesgo;
            public TextMeshProUGUI txtDesc;
        }

        private class TarjetaReaccionUI
        {
            public GameObject root;
            public CanvasGroup cg;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtMedio;
            public TextMeshProUGUI txtTono;
            public TextMeshProUGUI txtCita;
            public bool esPositiva;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;

        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _veloFondo;
        private Image _panelPrincipal;
        private Image _franjaTop;

        // Modo 1: Invitación y selección de formato
        private GameObject _panelInvitacion;
        private TextMeshProUGUI _invMigas;
        private TextMeshProUGUI _invTitulo;
        private TextMeshProUGUI _invSubtitulo;
        private Image _invResumenBg;
        private TextMeshProUGUI _invResumenProy;
        private readonly TarjetaOpcionFormatoUI[] _opcionesFormato = new TarjetaOpcionFormatoUI[3];
        private TextMeshProUGUI _invFeedback;
        private Button _btnDeclinar;
        private Image _bgBtnDeclinar;
        private TextMeshProUGUI _txtBtnDeclinar;
        private Button _btnPresentar;
        private Image _bgBtnPresentar;
        private TextMeshProUGUI _txtBtnPresentar;

        // Modo 2: Transmisión en Vivo / Escenario
        private GameObject _panelEscenario;
        private CanvasGroup _escCortinillaCg;
        private Image _escBannerBg;
        private TextMeshProUGUI _escEventoTag;
        private TextMeshProUGUI _escEstudioPresenta;

        private CanvasGroup _escFichaCg;
        private Image _escFichaBg;
        private Image _escFichaFranja;
        private TextMeshProUGUI _escNombreJuego;
        private TextMeshProUGUI _escBadgesMeta;
        private TextMeshProUGUI _escPlataformasYPrecio;
        private TextMeshProUGUI _escRasgos;
        private TextMeshProUGUI _escFormatoYProgreso;

        private CanvasGroup _escReaccionesCg;
        private readonly TarjetaReaccionUI[] _reaccionesUI = new TarjetaReaccionUI[3];

        private CanvasGroup _escHypeCg;
        private Image _escHypeBoxBg;
        private TextMeshProUGUI _escResumenImpacto;
        private Image _escHypeTrack;
        private RectTransform _escHypeFillRect;
        private Image _escHypeFillImg;
        private TextMeshProUGUI _escHypeValores;

        private Button _btnSaltar;
        private Image _bgBtnSaltar;
        private TextMeshProUGUI _txtBtnSaltar;
        private Button _btnContinuar;
        private Image _bgBtnContinuar;
        private TextMeshProUGUI _txtBtnContinuar;

        private SistemaMarketingYFerias _sistema;
        private TipoEventoEscenario _tipoEventoActual;
        private int _anoEventoActual;
        private VideoJuegos.DatosProyectoVideojuego _proyectoActual;
        private float _progresoActual;
        private int _bugsActuales;
        private int _bugsProgramados;
        private bool _jugadorNominadoGoty;
        private bool _jugadorGanoGoty;
        private FormatoPresentacionEvento _formatoElegido = FormatoPresentacionEvento.TrailerGameplay;
        private ResultadoPresentacionEvento _resultadoActual;
        private Action _onTerminado;

        private Coroutine _corrutinaEscenario;
        private bool _animacionTerminada;
        private bool _enModoEscenario;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _pausoReloj;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private TMP_FontAsset _fuenteUI;

        private static readonly Color ColorOro = new Color32(0xF5, 0xB8, 0x2E, 255);
        private static readonly Color ColorVerde = new Color32(0x22, 0xC5, 0x5E, 255);
        private static readonly Color ColorAmarillo = new Color32(0xF5, 0x9E, 0x0B, 255);
        private static readonly Color ColorRojo = new Color32(0xEF, 0x44, 0x44, 255);

        public bool EstaAbierto => _estaAbierto;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void OnDisable()
        {
            DetenerCorrutina();
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
        }

        private void Update()
        {
            if (!_estaAbierto) return;
            bool esc = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
            if (!esc) return;

            if (!_enModoEscenario)
            {
                CerrarYReanudar();
            }
            else if (!_animacionTerminada)
            {
                SaltarAnimacion();
            }
            else
            {
                CerrarYReanudar();
            }
        }

        private void ResolverReferencias()
        {
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        public void AbrirInvitacion(
            SistemaMarketingYFerias sistema,
            TipoEventoEscenario tipoEvento,
            int anoEvento,
            VideoJuegos.DatosProyectoVideojuego proyecto,
            float progresoPorcentaje,
            int bugsActuales,
            int bugsProgramados,
            bool jugadorNominadoGoty,
            bool jugadorGanoGoty,
            Action onTerminado = null)
        {
            ResolverReferencias();
            if (!_uiConstruida)
            {
                ConstruirUI();
                _uiConstruida = true;
            }

            DetenerCorrutina();
            _sistema = sistema;
            _tipoEventoActual = tipoEvento;
            _anoEventoActual = anoEvento;
            _proyectoActual = proyecto;
            _progresoActual = progresoPorcentaje;
            _bugsActuales = bugsActuales;
            _bugsProgramados = Mathf.Max(1, bugsProgramados);
            _jugadorNominadoGoty = jugadorNominadoGoty;
            _jugadorGanoGoty = jugadorGanoGoty;
            _onTerminado = onTerminado;
            _enModoEscenario = false;
            _animacionTerminada = false;
            _resultadoActual = null;

            // Sugerir formato inteligente según el % de avance
            if (_progresoActual < 30f) _formatoElegido = FormatoPresentacionEvento.TeaserCinematico;
            else if (_progresoActual < 65f) _formatoElegido = FormatoPresentacionEvento.TrailerGameplay;
            else _formatoElegido = FormatoPresentacionEvento.DemoYStreamersEnVivo;

            if (!_estaAbierto && timeControlManager != null)
            {
                _velocidadPrevia = timeControlManager.CurrentSpeedState;
                _pausoReloj = _velocidadPrevia != TimeControlManager.TimeSpeedState.Paused;
                if (_pausoReloj) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            _panelInvitacion.SetActive(true);
            _panelEscenario.SetActive(false);
            _invFeedback.text = "";

            RefrescarInvitacion();
        }

        private void RefrescarInvitacion()
        {
            bool esGoty = _tipoEventoActual == TipoEventoEscenario.WorldPremiereGoty;
            long costo = SistemaMarketingYFerias.CalcularCostoEventoEscenarioUSD(
                _tipoEventoActual,
                _proyectoActual != null ? _proyectoActual.escalaProduccion : EscalaProduccion.Indie,
                _jugadorNominadoGoty,
                _jugadorGanoGoty);
            long saldo = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;

            _invMigas.text = esGoty
                ? $"INVITACIÓN OFICIAL • THE GAME AWARDS {_anoEventoActual}"
                : $"INVITACIÓN DE FERIA • GAMESCOM {_anoEventoActual} (JUNIO)";
            _invTitulo.text = esGoty
                ? "World Premiere — Presenta tu Próximo Juego"
                : "Feria de Videojuegos — Stand y Presentación en Vivo";

            string bonoCosto = "";
            if (esGoty && _jugadorGanoGoty) bonoCosto = "  •  INVITACIÓN VIP GRATIS POR GANAR EL GOTY";
            else if (esGoty && _jugadorNominadoGoty) bonoCosto = "  •  50% DESCUENTO POR NOMINACIÓN GOTY";

            _invSubtitulo.text = esGoty
                ? $"Millones de espectadores ven la gala mundial (x1.25 impacto de Hype){bonoCosto}."
                : "La prensa y los fans siguen la feria de junio. Elige el formato ideal según tu progreso actual.";

            string nomJuego = _proyectoActual != null ? _proyectoActual.nombreVideojuego : "Proyecto";
            string escala = _proyectoActual != null ? _proyectoActual.siglaEscalaProduccion : "INDIE";
            float hype = _proyectoActual != null ? _proyectoActual.porcentajeHypeProyecto : 0f;
            _invResumenProy.text =
                $"PROYECTO EN DESARROLLO: {nomJuego} ({escala})   •   Avance: {_progresoActual:0}%   •   Bugs actuales: {_bugsActuales}   •   Hype actual: {hype:0}%   •   Saldo: ${saldo:N0} USD";

            float ratioBugs = _bugsActuales / (float)_bugsProgramados;
            bool muchosBugs = _bugsActuales >= 24 && ratioBugs > 0.45f;

            ConfigurarTarjetaFormato(0, FormatoPresentacionEvento.TeaserCinematico,
                "1. Teaser Cinematográfico",
                "RIESGO BAJO • SEGURO EN CUALQUIER %",
                "Anuncio breve y misterioso con logotipo y concepto. No muestra jugabilidad ni expone bugs; subida de Hype moderada (+5% a +13%).");

            ConfigurarTarjetaFormato(1, FormatoPresentacionEvento.TrailerGameplay,
                "2. Tráiler de Gameplay",
                _progresoActual < 30f ? "⚠ AVANCE <30%: RIESGO DE PENALIZACIÓN" : "IDEAL EN 30%–95% DE AVANCE",
                "Muestra jugabilidad real en el escenario. Bono gradual alto (+10% a +24%) si llevas buen avance; si es <30% la prensa lo verá incompleto.");

            ConfigurarTarjetaFormato(2, FormatoPresentacionEvento.DemoYStreamersEnVivo,
                "3. Demo Jugable y Streamers en Vivo",
                _progresoActual < 45f ? "⚠ AVANCE <45%: MUY ARRIESGADO" : (muchosBugs ? $"⚠ MUCHOS BUGS ({_bugsActuales}): RIESGO ALTO" : "MÁXIMO IMPACTO (BUILD PULIDA)"),
                "Streamers y asistentes prueban el juego en vivo. Mayor explosión de Hype (+16% a +28%) si va limpio; si tiene muchos bugs puede restar Hype.");

            string txtCosto = costo <= 0L ? "GRATIS" : $"${costo:N0} USD";
            _txtBtnPresentar.text = $"PRESENTAR EN ESCENARIO ({txtCosto})";
            _btnPresentar.interactable = saldo >= costo;

            AplicarTemaVisual();
        }

        private void ConfigurarTarjetaFormato(int idx, FormatoPresentacionEvento fmt, string tit, string riesgo, string desc)
        {
            var ui = _opcionesFormato[idx];
            ui.formato = fmt;
            ui.txtTitulo.text = tit;
            ui.txtRiesgo.text = riesgo;
            ui.txtDesc.text = desc;
        }

        private void OnClickPresentar()
        {
            if (_sistema == null) return;
            if (!_sistema.EjecutarPresentacionEnEscenario(
                _tipoEventoActual,
                _anoEventoActual,
                _formatoElegido,
                _jugadorNominadoGoty,
                _jugadorGanoGoty,
                out ResultadoPresentacionEvento res,
                out string err))
            {
                _invFeedback.text = err;
                return;
            }

            _resultadoActual = res;
            _enModoEscenario = true;
            _animacionTerminada = false;
            _panelInvitacion.SetActive(false);
            _panelEscenario.SetActive(true);
            PrepararContenidoEscenario(res);
            AplicarTemaVisual();

            DetenerCorrutina();
            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaEscenario = StartCoroutine(CorrutinaTransmisionEnVivo(res));
            }
            else
            {
                SaltarAnimacion();
            }
        }

        private void PrepararContenidoEscenario(ResultadoPresentacionEvento res)
        {
            bool esGoty = res.tipoEvento == TipoEventoEscenario.WorldPremiereGoty;
            _escEventoTag.text = esGoty
                ? $"● EN VIVO  •  THE GAME AWARDS {res.anoEvento}  —  WORLD PREMIERE"
                : $"● EN VIVO  •  GAMESCOM {res.anoEvento}  —  PRESENTACIÓN OFICIAL";
            _escEstudioPresenta.text = $"{res.nombreEstudio.ToUpperInvariant()} PRESENTA...";

            _escNombreJuego.text = res.nombreJuego;
            string tendTag = res.enTendenciaMercado ? "  •  ★ EN TENDENCIA DEL MERCADO" : "";
            _escBadgesMeta.text = $"{res.genero.ToUpperInvariant()}  •  {res.tematica.ToUpperInvariant()}{tendTag}";
            _escPlataformasYPrecio.text = $"{res.plataformasTexto}   |   Precio estimado: {res.precioTexto}   |   {res.nombreMotor}";
            _escRasgos.text = res.rasgosDestacados != null && res.rasgosDestacados.Count > 0
                ? "Destacado: " + string.Join("  ·  ", res.rasgosDestacados)
                : "";
            _escFormatoYProgreso.text = $"Muestra presentada: {SistemaMarketingYFerias.FormatearFormato(res.formato)}  •  Desarrollo al {res.progresoPorcentaje}%";

            for (int i = 0; i < _reaccionesUI.Length; i++)
            {
                var rUi = _reaccionesUI[i];
                if (res.reaccionesPrensa != null && i < res.reaccionesPrensa.Count)
                {
                    var r = res.reaccionesPrensa[i];
                    rUi.root.SetActive(true);
                    rUi.esPositiva = r.esPositiva;
                    rUi.txtMedio.text = r.nombreMedio;
                    rUi.txtTono.text = r.tonoEtiqueta;
                    rUi.txtCita.text = r.cita;
                }
                else
                {
                    rUi.root.SetActive(false);
                }
                rUi.cg.alpha = 0f;
            }

            string signo = res.deltaHype >= 0f ? "+" : "";
            _escResumenImpacto.text = res.resumenImpacto;
            _escHypeValores.text = $"HYPE DEL PROYECTO: {res.hypeAntes:0}% → {res.hypeDespues:0}%  ({signo}{res.deltaHype:0.#}%)";
            _escHypeFillRect.anchorMax = new Vector2(Mathf.Clamp01(res.hypeAntes / 100f), 1f);

            _escCortinillaCg.alpha = 0f;
            _escFichaCg.alpha = 0f;
            _escReaccionesCg.alpha = 0f;
            _escHypeCg.alpha = 0f;

            _btnSaltar.gameObject.SetActive(true);
            _btnContinuar.gameObject.SetActive(false);
        }

        private IEnumerator CorrutinaTransmisionEnVivo(ResultadoPresentacionEvento res)
        {
            // Tiempo 1: Cortinilla del evento
            yield return StartCoroutine(FadeCanvasGroup(_escCortinillaCg, 0f, 1f, 0.35f));
            yield return new WaitForSecondsRealtime(0.55f);

            // Tiempo 2: Ficha oficial del juego
            yield return StartCoroutine(FadeCanvasGroup(_escFichaCg, 0f, 1f, 0.42f));
            yield return new WaitForSecondsRealtime(0.85f);

            // Tiempo 3: Reacciones en vivo de la prensa una por una
            _escReaccionesCg.alpha = 1f;
            for (int i = 0; i < _reaccionesUI.Length; i++)
            {
                if (_reaccionesUI[i].root.activeSelf)
                {
                    yield return StartCoroutine(FadeCanvasGroup(_reaccionesUI[i].cg, 0f, 1f, 0.28f));
                    yield return new WaitForSecondsRealtime(0.32f);
                }
            }

            // Tiempo 4: Barra de Hype animándose en tiempo real
            yield return StartCoroutine(FadeCanvasGroup(_escHypeCg, 0f, 1f, 0.25f));
            float elapsed = 0f;
            float durBarra = 0.85f;
            float inicio = Mathf.Clamp01(res.hypeAntes / 100f);
            float fin = Mathf.Clamp01(res.hypeDespues / 100f);
            while (elapsed < durBarra)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / durBarra);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                float curr = Mathf.Lerp(inicio, fin, ease);
                _escHypeFillRect.anchorMax = new Vector2(curr, 1f);
                yield return null;
            }
            _escHypeFillRect.anchorMax = new Vector2(fin, 1f);

            FinalizarAnimacionEscenario();
            _corrutinaEscenario = null;
        }

        private static IEnumerator FadeCanvasGroup(CanvasGroup cg, float a, float b, float dur)
        {
            if (cg == null) yield break;
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(a, b, Mathf.Clamp01(t / dur));
                yield return null;
            }
            cg.alpha = b;
        }

        private void SaltarAnimacion()
        {
            DetenerCorrutina();
            _escCortinillaCg.alpha = 1f;
            _escFichaCg.alpha = 1f;
            _escReaccionesCg.alpha = 1f;
            for (int i = 0; i < _reaccionesUI.Length; i++) _reaccionesUI[i].cg.alpha = 1f;
            _escHypeCg.alpha = 1f;
            if (_resultadoActual != null)
            {
                _escHypeFillRect.anchorMax = new Vector2(Mathf.Clamp01(_resultadoActual.hypeDespues / 100f), 1f);
            }
            FinalizarAnimacionEscenario();
        }

        private void FinalizarAnimacionEscenario()
        {
            _animacionTerminada = true;
            _btnSaltar.gameObject.SetActive(false);
            _btnContinuar.gameObject.SetActive(true);
        }

        private void DetenerCorrutina()
        {
            if (_corrutinaEscenario != null)
            {
                StopCoroutine(_corrutinaEscenario);
                _corrutinaEscenario = null;
            }
        }

        public void CerrarYReanudar()
        {
            if (!_estaAbierto) return;
            DetenerCorrutina();
            _estaAbierto = false;

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_root != null) _root.SetActive(false);

            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia != TimeControlManager.TimeSpeedState.Paused
                    ? _velocidadPrevia
                    : TimeControlManager.TimeSpeedState.Speed1x);
                _pausoReloj = false;
            }

            Action cb = _onTerminado;
            _onTerminado = null;
            cb?.Invoke();
        }

        // =====================================================================
        // CONSTRUCCIÓN DE LA INTERFAZ
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("ModalPresentacionEvento", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _veloFondo = _root.GetComponent<Image>();

            GameObject panel = new GameObject("VentanaPresentacion", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_root.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.08f, 0.08f);
            pRt.anchorMax = new Vector2(0.92f, 0.92f);
            pRt.offsetMin = Vector2.zero;
            pRt.offsetMax = Vector2.zero;
            _panelPrincipal = panel.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(panel.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f); sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f); sRt.sizeDelta = new Vector2(0f, 5f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            ConstruirPanelInvitacion(panel.transform);
            ConstruirPanelEscenario(panel.transform);

            _root.SetActive(false);
        }

        private void ConstruirPanelInvitacion(Transform parent)
        {
            _panelInvitacion = new GameObject("PanelInvitacion", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelInvitacion.transform.SetParent(parent, false);
            EstirarRect(_panelInvitacion.GetComponent<RectTransform>(), 28f, 22f, 28f, 20f);
            VerticalLayoutGroup v = _panelInvitacion.GetComponent<VerticalLayoutGroup>();
            v.spacing = 12f; v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            _invMigas = CrearTexto(_panelInvitacion.transform, "Migas", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_invMigas.gameObject, 16f);
            _invTitulo = CrearTexto(_panelInvitacion.transform, "Titulo", "", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_invTitulo.gameObject, 30f);
            _invSubtitulo = CrearTexto(_panelInvitacion.transform, "Sub", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left);
            _invSubtitulo.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_invSubtitulo.gameObject, 22f);

            GameObject boxRes = new GameObject("ResumenProy", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            boxRes.transform.SetParent(_panelInvitacion.transform, false);
            FijarAlto(boxRes, 38f);
            _invResumenBg = boxRes.GetComponent<Image>();
            HorizontalLayoutGroup rh = boxRes.GetComponent<HorizontalLayoutGroup>();
            rh.padding = new RectOffset(14, 14, 6, 6);
            rh.childControlWidth = true; rh.childControlHeight = true;
            _invResumenProy = CrearTexto(boxRes.transform, "TxtRes", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _invResumenProy.enableAutoSizing = true; _invResumenProy.fontSizeMin = 9f; _invResumenProy.fontSizeMax = 11.5f;

            // 3 Tarjetas de formato de presentación lado a lado
            GameObject filaOpciones = new GameObject("FilaOpcionesFormato", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaOpciones.transform.SetParent(_panelInvitacion.transform, false);
            LayoutElement foLe = filaOpciones.GetComponent<LayoutElement>();
            foLe.minHeight = 180f; foLe.flexibleHeight = 1f;
            HorizontalLayoutGroup foHlg = filaOpciones.GetComponent<HorizontalLayoutGroup>();
            foHlg.spacing = 12f; foHlg.childControlWidth = true; foHlg.childControlHeight = true;
            foHlg.childForceExpandWidth = true; foHlg.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                int cap = i;
                GameObject card = new GameObject($"Formato_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                card.transform.SetParent(filaOpciones.transform, false);
                Image bg = card.GetComponent<Image>();
                Button btn = card.GetComponent<Button>();
                btn.targetGraphic = bg;
                btn.onClick.AddListener(() =>
                {
                    _formatoElegido = (FormatoPresentacionEvento)cap;
                    AplicarTemaVisual();
                });

                GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
                fr.transform.SetParent(card.transform, false);
                RectTransform fRt = fr.GetComponent<RectTransform>();
                fRt.anchorMin = new Vector2(0f, 1f); fRt.anchorMax = new Vector2(1f, 1f);
                fRt.pivot = new Vector2(0.5f, 1f); fRt.sizeDelta = new Vector2(0f, 4f);
                Image frImg = fr.GetComponent<Image>(); frImg.raycastTarget = false;

                GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
                inner.transform.SetParent(card.transform, false);
                EstirarRect(inner.GetComponent<RectTransform>(), 14f, 14f, 14f, 12f);
                VerticalLayoutGroup iv = inner.GetComponent<VerticalLayoutGroup>();
                iv.spacing = 8f; iv.childControlWidth = true; iv.childControlHeight = true;
                iv.childForceExpandHeight = false;

                TextMeshProUGUI tit = CrearTexto(inner.transform, "Tit", "", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
                FijarAlto(tit.gameObject, 24f);
                TextMeshProUGUI rsg = CrearTexto(inner.transform, "Riesgo", "", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
                FijarAlto(rsg.gameObject, 18f);
                TextMeshProUGUI desc = CrearTexto(inner.transform, "Desc", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
                desc.textWrappingMode = TextWrappingModes.Normal;
                desc.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

                _opcionesFormato[i] = new TarjetaOpcionFormatoUI
                {
                    formato = (FormatoPresentacionEvento)i,
                    fondo = bg,
                    franja = frImg,
                    boton = btn,
                    txtTitulo = tit,
                    txtRiesgo = rsg,
                    txtDesc = desc
                };
            }

            _invFeedback = CrearTexto(_panelInvitacion.transform, "Feedback", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_invFeedback.gameObject, 18f);

            GameObject footer = CrearFilaH(_panelInvitacion.transform, "FooterInv", 44f, 14f);
            CrearBoton(footer.transform, "BtnDeclinar", "DECLINAR INVITACIÓN", 200f, 40f, CerrarYReanudar,
                out _btnDeclinar, out _bgBtnDeclinar, out _txtBtnDeclinar);

            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(footer.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnPresentar", "PRESENTAR EN ESCENARIO", 310f, 40f, OnClickPresentar,
                out _btnPresentar, out _bgBtnPresentar, out _txtBtnPresentar);
        }

        private void ConstruirPanelEscenario(Transform parent)
        {
            _panelEscenario = new GameObject("PanelEscenarioEnVivo", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelEscenario.transform.SetParent(parent, false);
            EstirarRect(_panelEscenario.GetComponent<RectTransform>(), 28f, 20f, 28f, 18f);
            VerticalLayoutGroup v = _panelEscenario.GetComponent<VerticalLayoutGroup>();
            v.spacing = 10f; v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            // 1. Cortinilla / Banner de transmisión
            GameObject cort = new GameObject("Cortinilla", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cort.transform.SetParent(_panelEscenario.transform, false);
            FijarAlto(cort, 60f);
            _escCortinillaCg = cort.GetComponent<CanvasGroup>();
            _escBannerBg = cort.GetComponent<Image>();
            VerticalLayoutGroup cv = cort.GetComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(16, 16, 8, 8); cv.spacing = 2f;
            cv.childControlWidth = true; cv.childControlHeight = true; cv.childForceExpandHeight = false;

            _escEventoTag = CrearTexto(cort.transform, "EvtTag", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_escEventoTag.gameObject, 18f);
            _escEstudioPresenta = CrearTexto(cort.transform, "EstPres", "", 17f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_escEstudioPresenta.gameObject, 24f);

            // 2. Ficha oficial del juego presentado
            GameObject ficha = new GameObject("FichaJuego", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(LayoutElement));
            ficha.transform.SetParent(_panelEscenario.transform, false);
            FijarAlto(ficha, 148f);
            _escFichaCg = ficha.GetComponent<CanvasGroup>();
            _escFichaBg = ficha.GetComponent<Image>();

            GameObject fStrip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            fStrip.transform.SetParent(ficha.transform, false);
            RectTransform fsRt = fStrip.GetComponent<RectTransform>();
            fsRt.anchorMin = new Vector2(0f, 0f); fsRt.anchorMax = new Vector2(0f, 1f);
            fsRt.pivot = new Vector2(0f, 0.5f); fsRt.sizeDelta = new Vector2(5f, 0f);
            _escFichaFranja = fStrip.GetComponent<Image>(); _escFichaFranja.raycastTarget = false;

            GameObject fIn = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            fIn.transform.SetParent(ficha.transform, false);
            EstirarRect(fIn.GetComponent<RectTransform>(), 20f, 12f, 18f, 10f);
            VerticalLayoutGroup fv = fIn.GetComponent<VerticalLayoutGroup>();
            fv.spacing = 5f; fv.childControlWidth = true; fv.childControlHeight = true; fv.childForceExpandHeight = false;

            _escNombreJuego = CrearTexto(fIn.transform, "Nom", "", 27f, FontStyles.Bold, TextAlignmentOptions.Center);
            _escNombreJuego.enableAutoSizing = true; _escNombreJuego.fontSizeMin = 18f; _escNombreJuego.fontSizeMax = 28f;
            FijarAlto(_escNombreJuego.gameObject, 36f);

            _escBadgesMeta = CrearTexto(fIn.transform, "Meta", "", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_escBadgesMeta.gameObject, 19f);

            _escPlataformasYPrecio = CrearTexto(fIn.transform, "Plats", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_escPlataformasYPrecio.gameObject, 20f);

            _escRasgos = CrearTexto(fIn.transform, "Rasgos", "", 11.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            FijarAlto(_escRasgos.gameObject, 18f);

            _escFormatoYProgreso = CrearTexto(fIn.transform, "FmtProg", "", 11f, FontStyles.Normal, TextAlignmentOptions.Center);
            FijarAlto(_escFormatoYProgreso.gameObject, 17f);

            // 3. Reacciones de la prensa (3 tarjetas)
            GameObject reacRow = new GameObject("ReaccionesPrensa", typeof(RectTransform), typeof(CanvasGroup), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            reacRow.transform.SetParent(_panelEscenario.transform, false);
            LayoutElement rrLe = reacRow.GetComponent<LayoutElement>();
            rrLe.minHeight = 110f; rrLe.flexibleHeight = 1f;
            _escReaccionesCg = reacRow.GetComponent<CanvasGroup>();
            HorizontalLayoutGroup rrHlg = reacRow.GetComponent<HorizontalLayoutGroup>();
            rrHlg.spacing = 10f; rrHlg.childControlWidth = true; rrHlg.childControlHeight = true;
            rrHlg.childForceExpandWidth = true; rrHlg.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                GameObject rc = new GameObject($"Reaccion_{i}", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
                rc.transform.SetParent(reacRow.transform, false);

                GameObject rFr = new GameObject("Fr", typeof(RectTransform), typeof(Image));
                rFr.transform.SetParent(rc.transform, false);
                RectTransform rFrRt = rFr.GetComponent<RectTransform>();
                rFrRt.anchorMin = new Vector2(0f, 1f); rFrRt.anchorMax = new Vector2(1f, 1f);
                rFrRt.pivot = new Vector2(0.5f, 1f); rFrRt.sizeDelta = new Vector2(0f, 3f);

                GameObject rIn = new GameObject("In", typeof(RectTransform), typeof(VerticalLayoutGroup));
                rIn.transform.SetParent(rc.transform, false);
                EstirarRect(rIn.GetComponent<RectTransform>(), 12f, 10f, 12f, 10f);
                VerticalLayoutGroup rv = rIn.GetComponent<VerticalLayoutGroup>();
                rv.spacing = 4f; rv.childControlWidth = true; rv.childControlHeight = true; rv.childForceExpandHeight = false;

                GameObject hRow = CrearFilaH(rIn.transform, "H", 18f, 6f);
                TextMeshProUGUI med = CrearTexto(hRow.transform, "Med", "", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
                med.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                TextMeshProUGUI tono = CrearTexto(hRow.transform, "Tono", "", 9.5f, FontStyles.Bold, TextAlignmentOptions.Right);
                tono.gameObject.AddComponent<LayoutElement>().preferredWidth = 100f;

                TextMeshProUGUI cita = CrearTexto(rIn.transform, "Cita", "", 11f, FontStyles.Italic, TextAlignmentOptions.TopLeft);
                cita.textWrappingMode = TextWrappingModes.Normal;
                cita.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

                _reaccionesUI[i] = new TarjetaReaccionUI
                {
                    root = rc,
                    cg = rc.GetComponent<CanvasGroup>(),
                    fondo = rc.GetComponent<Image>(),
                    franja = rFr.GetComponent<Image>(),
                    txtMedio = med,
                    txtTono = tono,
                    txtCita = cita
                };
            }

            // 4. Barra de Hype en vivo + impacto
            GameObject hypeBox = new GameObject("CajaHypeEnVivo", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hypeBox.transform.SetParent(_panelEscenario.transform, false);
            FijarAlto(hypeBox, 76f);
            _escHypeCg = hypeBox.GetComponent<CanvasGroup>();
            _escHypeBoxBg = hypeBox.GetComponent<Image>();
            VerticalLayoutGroup hv = hypeBox.GetComponent<VerticalLayoutGroup>();
            hv.padding = new RectOffset(14, 14, 8, 8); hv.spacing = 6f;
            hv.childControlWidth = true; hv.childControlHeight = true; hv.childForceExpandHeight = false;

            _escResumenImpacto = CrearTexto(hypeBox.transform, "ResImp", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(_escResumenImpacto.gameObject, 18f);

            GameObject track = new GameObject("TrackHype", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(hypeBox.transform, false);
            FijarAlto(track, 14f);
            _escHypeTrack = track.GetComponent<Image>();

            GameObject fill = new GameObject("FillHype", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            _escHypeFillRect = fill.GetComponent<RectTransform>();
            _escHypeFillRect.anchorMin = Vector2.zero; _escHypeFillRect.anchorMax = new Vector2(0f, 1f);
            _escHypeFillRect.offsetMin = Vector2.zero; _escHypeFillRect.offsetMax = Vector2.zero;
            _escHypeFillImg = fill.GetComponent<Image>();

            _escHypeValores = CrearTexto(hypeBox.transform, "ValsHype", "", 12f, FontStyles.Bold, TextAlignmentOptions.Right);
            FijarAlto(_escHypeValores.gameObject, 18f);

            // 5. Footer Escenario
            GameObject foot = CrearFilaH(_panelEscenario.transform, "FooterEsc", 42f, 12f);
            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(foot.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(foot.transform, "BtnSaltar", "SALTAR ANIMACIÓN", 180f, 38f, SaltarAnimacion,
                out _btnSaltar, out _bgBtnSaltar, out _txtBtnSaltar);
            CrearBoton(foot.transform, "BtnContinuar", "CONTINUAR", 180f, 38f, CerrarYReanudar,
                out _btnContinuar, out _bgBtnContinuar, out _txtBtnContinuar);
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            bool esGoty = _tipoEventoActual == TipoEventoEscenario.WorldPremiereGoty;
            Color acentoEvento = esGoty ? ColorOro : t.tertiary10Accent;
            Color fondo = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surf = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color card = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondo);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surf);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acentoEvento);

            _veloFondo.color = p.backdropVeilColor;
            _panelPrincipal.color = fondo;
            _franjaTop.color = acentoEvento;

            // Invitación
            _invMigas.color = acentoEvento;
            _invTitulo.color = txtFondo;
            _invSubtitulo.color = t.textOnSecondary30Muted;
            _invResumenBg.color = surf;
            _invResumenProy.color = p.moneyGoldAccentColor;
            _invFeedback.color = ColorRojo;

            for (int i = 0; i < _opcionesFormato.Length; i++)
            {
                var ui = _opcionesFormato[i];
                bool sel = ui.formato == _formatoElegido;
                ui.fondo.color = sel ? Color.Lerp(card, acentoEvento, 0.22f) : card;
                ui.franja.color = sel ? acentoEvento : surf;
                ui.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(ui.fondo.color);
                ui.txtRiesgo.color = ui.txtRiesgo.text.Contains("⚠") ? ColorAmarillo : (sel ? acentoEvento : ColorVerde);
                ui.txtDesc.color = t.textOnSecondary30Muted;
            }

            _bgBtnDeclinar.color = surf;
            _txtBtnDeclinar.color = txtSurf;
            _bgBtnPresentar.color = _btnPresentar.interactable ? acentoEvento : surf;
            _txtBtnPresentar.color = _btnPresentar.interactable ? txtAcento : t.textOnSecondary30Muted;

            // Escenario
            _escBannerBg.color = surf;
            _escEventoTag.color = acentoEvento;
            _escEstudioPresenta.color = txtSurf;

            _escFichaBg.color = card;
            _escFichaFranja.color = acentoEvento;
            _escNombreJuego.color = MenuThemeController.ObtenerTextoContrastado(card);
            _escBadgesMeta.color = acentoEvento;
            _escPlataformasYPrecio.color = p.moneyGoldAccentColor;
            _escRasgos.color = txtSurf;
            _escFormatoYProgreso.color = t.textOnSecondary30Muted;

            for (int i = 0; i < _reaccionesUI.Length; i++)
            {
                var r = _reaccionesUI[i];
                r.fondo.color = card;
                r.franja.color = r.esPositiva ? ColorVerde : ColorRojo;
                r.txtMedio.color = MenuThemeController.ObtenerTextoContrastado(card);
                r.txtTono.color = r.esPositiva ? ColorVerde : ColorRojo;
                r.txtCita.color = t.textOnSecondary30Muted;
            }

            _escHypeBoxBg.color = surf;
            _escResumenImpacto.color = txtSurf;
            _escHypeTrack.color = fondo;
            bool pos = _resultadoActual == null || _resultadoActual.deltaHype >= 0f;
            _escHypeFillImg.color = pos ? acentoEvento : ColorRojo;
            _escHypeValores.color = pos ? ColorVerde : ColorRojo;

            _bgBtnSaltar.color = surf;
            _txtBtnSaltar.color = txtSurf;
            _bgBtnContinuar.color = acentoEvento;
            _txtBtnContinuar.color = txtAcento;
        }

        // Helpers UI
        private GameObject CrearFilaH(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            g.transform.SetParent(parent, false);
            FijarAlto(g, alto);
            HorizontalLayoutGroup h = g.GetComponent<HorizontalLayoutGroup>();
            h.spacing = spacing; h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;
            return g;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string txt, float size, FontStyles st, TextAlignmentOptions al)
        {
            GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            g.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = g.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = txt; tmp.fontSize = size; tmp.fontStyle = st; tmp.alignment = al;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string txt, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            g.transform.SetParent(parent, false);
            LayoutElement le = g.GetComponent<LayoutElement>();
            le.minWidth = ancho; le.preferredWidth = ancho; le.flexibleWidth = 0f;
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = g.GetComponent<Image>();
            btn = g.GetComponent<Button>(); btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick?.Invoke());
            lbl = CrearTexto(g.transform, "Lbl", txt, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 8f, 2f, 8f, 2f);
        }

        private static void FijarAlto(GameObject go, float alto)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
        }

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }
    }
}
