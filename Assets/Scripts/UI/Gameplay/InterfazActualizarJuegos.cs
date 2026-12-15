using System;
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
    /// Interfaz de pantalla completa para Actualizar Juegos (Parches de Bugs, DLCs/Expansiones y Temporadas GaaS),
    /// más un modal compacto de resultado cuando se publica una actualización post-lanzamiento.
    /// Respeta los dos temas 60-30-10 de MenuThemeController.
    /// </summary>
    public class InterfazActualizarJuegos : MonoBehaviour
    {
        private class TarjetaJuegoElegibleUI
        {
            public VideoJuegos.DatosProyectoVideojuego proyecto;
            public Button boton;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtBugs;
            public TextMeshProUGUI txtMeta;
            public bool seleccionado;
        }

        private class TarjetaAlcanceUI
        {
            public AlcanceActualizacionPost alcance;
            public Button boton;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtCostoTiempo;
            public TextMeshProUGUI txtDesc;
            public TextMeshProUGUI txtImpactoBugs;
            public bool seleccionado;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private VentasMensualesJuego ventasMensuales;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;

        // Pantalla completa principal
        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;
        private Image _divisorHeader;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtInfoCapital;

        private readonly Button[] _btnsTab = new Button[3];
        private readonly Image[] _bgsTab = new Image[3];
        private readonly TextMeshProUGUI[] _txtsTab = new TextMeshProUGUI[3];

        // Columna Izquierda: Juegos elegibles
        private Image _bgColIzq;
        private Image _bgHeaderIzq;
        private Image _franjaHeaderIzq;
        private TextMeshProUGUI _txtHeaderIzq;
        private RectTransform _contentJuegos;
        private TextMeshProUGUI _txtSinJuegos;
        private readonly List<TarjetaJuegoElegibleUI> _tarjetasJuegos = new List<TarjetaJuegoElegibleUI>();

        // Columna Derecha: Configurador
        private Image _bgColDer;
        private Image _bgHeaderDer;
        private Image _franjaHeaderDer;
        private TextMeshProUGUI _txtHeaderDer;
        private GameObject _panelSinSeleccion;
        private TextMeshProUGUI _txtSinSeleccion;
        private GameObject _panelConfig;

        private Image _bgResumenBase;
        private TextMeshProUGUI _txtBaseNombre;
        private TextMeshProUGUI _txtBaseStats;
        private TextMeshProUGUI _txtBaseBugsAviso;

        private GameObject _panelInputNombre;
        private TextMeshProUGUI _lblInputNombre;
        private Image _bgInputNombre;
        private TMP_InputField _inputNombre;
        private TextMeshProUGUI _txtPlaceholderNombre;
        private TextMeshProUGUI _txtValorNombre;

        private readonly TarjetaAlcanceUI[] _tarjetasAlcance = new TarjetaAlcanceUI[3];

        private GameObject _panelPrecioDLC;
        private Image _bgPrecioDLC;
        private TextMeshProUGUI _lblPrecioDLC;
        private Button _btnPrecioMenos;
        private Image _bgPrecioMenos;
        private TextMeshProUGUI _txtPrecioMenos;
        private TextMeshProUGUI _txtValorPrecioDLC;
        private Button _btnPrecioMas;
        private Image _bgPrecioMas;
        private TextMeshProUGUI _txtPrecioMas;

        // Footer
        private Button _btnVolver;
        private Image _bgBtnVolver;
        private TextMeshProUGUI _txtBtnVolver;
        private TextMeshProUGUI _txtFeedback;
        private Button _btnIniciar;
        private Image _bgBtnIniciar;
        private TextMeshProUGUI _txtBtnIniciar;

        // Modal de resultado al publicar Parche / DLC / Temporada
        private GameObject _modalResultadoRoot;
        private CanvasGroup _modalResultadoCg;
        private Image _veloResultado;
        private Image _ventanaResultadoBg;
        private Image _franjaResultado;
        private TextMeshProUGUI _txtResTipo;
        private TextMeshProUGUI _txtResTitulo;
        private TextMeshProUGUI _txtResBugs;
        private TextMeshProUGUI _txtResEconomia;
        private TextMeshProUGUI _txtResResumen;
        private Button _btnCerrarResultado;
        private Image _bgBtnCerrarResultado;
        private TextMeshProUGUI _txtBtnCerrarResultado;

        private TipoActualizacionPostLanzamiento _tipoActual = TipoActualizacionPostLanzamiento.ParcheCorreccion;
        private AlcanceActualizacionPost _alcanceActual = AlcanceActualizacionPost.Estandar;
        private VideoJuegos.DatosProyectoVideojuego _juegoSeleccionado;
        private int _precioDLCActual = 15;
        private string _mensajeFeedback = "";
        private bool _feedbackError;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _modalResConstruido;
        private bool _estaAbierto;
        private bool _modalResultadoAbierto;
        private bool _pausadoAntes;
        private TimeControlManager.TimeSpeedState _velAntes = TimeControlManager.TimeSpeedState.Speed1x;

        public bool EstaAbierto => _estaAbierto || _modalResultadoAbierto;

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
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
        }

        private void Update()
        {
            if (!_estaAbierto && !_modalResultadoAbierto) return;
            bool esc = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
            if (!esc) return;

            if (_modalResultadoAbierto) CerrarModalResultado();
            else if (_estaAbierto) CerrarInterfaz();
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (ventasMensuales == null) ventasMensuales = GetComponent<VentasMensualesJuego>() ?? FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
            if (_modalResConstruido && _modalResultadoAbierto) AplicarTemaResultado();
        }

        private void PausarTiempoParaModal()
        {
            if (timeControlManager == null) return;
            _pausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
            _velAntes = timeControlManager.CurrentSpeedState;
            if (!_pausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
        }

        private void ReanudarTiempoTrasModal()
        {
            if (timeControlManager == null || _pausadoAntes) return;
            timeControlManager.SetSpeedState(_velAntes != TimeControlManager.TimeSpeedState.Paused
                ? _velAntes
                : TimeControlManager.TimeSpeedState.Speed1x);
        }

        // =====================================================================
        // APERTURA / CIERRE DE PANTALLA DE ACTUALIZAR JUEGOS
        // =====================================================================

        public void AbrirActualizarJuegos(TMP_FontAsset fuente = null, TipoActualizacionPostLanzamiento? tipoInicial = null)
        {
            ResolverReferencias();
            if (fuente != null) _fuenteUI = fuente;

            if (!_uiConstruida)
            {
                ConstruirUI();
                _uiConstruida = true;
            }

            if (tipoInicial.HasValue && tipoInicial.Value != TipoActualizacionPostLanzamiento.Ninguna)
            {
                _tipoActual = tipoInicial.Value;
            }

            if (!_estaAbierto) PausarTiempoParaModal();

            _mensajeFeedback = "";
            _feedbackError = false;
            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarListaYConfigurador(true);
        }

        public void CerrarInterfaz()
        {
            if (!_estaAbierto) return;
            _estaAbierto = false;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_root != null) _root.SetActive(false);
            ReanudarTiempoTrasModal();
        }

        // =====================================================================
        // MODAL COMPACTO DE RESULTADO POST-LANZAMIENTO
        // =====================================================================

        public void MostrarModalResultadoPostLanzamiento(ResultadoLanzamientoPost res)
        {
            ResolverReferencias();
            if (!_modalResConstruido)
            {
                ConstruirModalResultado();
                _modalResConstruido = true;
            }

            if (!_modalResultadoAbierto) PausarTiempoParaModal();

            string etiquetaTipo = res.tipo switch
            {
                TipoActualizacionPostLanzamiento.ParcheCorreccion => "PARCHE DE ESTABILIDAD PUBLICADO",
                TipoActualizacionPostLanzamiento.TemporadaGaaS    => "TEMPORADA EN VIVO LANZADA",
                _                                                 => "DLC / EXPANSIÓN LANZADA"
            };
            _txtResTipo.text = etiquetaTipo;
            _txtResTitulo.text = $"{res.nombreActualizacion}  ({res.versionResultante})";

            if (res.tipo == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                int elim = Mathf.Max(0, res.bugsAntes - res.bugsFinales);
                string notaExtra = res.mejoraNotaAplicada > 0.1f ? $"  •  +{res.mejoraNotaAplicada:0.#} nota comunitaria" : "";
                _txtResBugs.text = $"Bugs vivos de {res.nombreJuegoBase}: {res.bugsAntes}  →  {res.bugsFinales}  (-{elim} eliminados){notaExtra}";
                string boostTxt = res.impulsoVentasAplicado > 0.01f ? $"  •  +{Mathf.RoundToInt(res.impulsoVentasAplicado * 100f)}% impulso de ventas" : "";
                _txtResEconomia.text = $"Fans ganados: +{SistemaHype.FormatearFansCorto(res.fansGanados)}{boostTxt}";
            }
            else
            {
                _txtResBugs.text = $"Bugs vivos de {res.nombreJuegoBase}: {res.bugsAntes} heredados (+{res.bugsNuevosAgregados} nuevos)  →  {res.bugsFinales} actuales";
                string colCopias = res.tipo == TipoActualizacionPostLanzamiento.TemporadaGaaS
                    ? $"Jugadores activos: {res.copiasODescargas:N0}"
                    : $"Copias DLC vendidas: {res.copiasODescargas:N0}";
                _txtResEconomia.text = $"{colCopias}  •  Ingreso neto (-30%): +${res.ingresoNetoUSD:N0} USD  •  +{SistemaHype.FormatearFansCorto(res.fansGanados)} fans";
            }

            _txtResResumen.text = res.resumenNarrativo;

            _modalResultadoAbierto = true;
            _modalResultadoRoot.SetActive(true);
            _modalResultadoRoot.transform.SetAsLastSibling();
            _modalResultadoCg.alpha = 1f;
            _modalResultadoCg.interactable = true;
            _modalResultadoCg.blocksRaycasts = true;

            AplicarTemaResultado();
        }

        private void CerrarModalResultado()
        {
            if (!_modalResultadoAbierto) return;
            _modalResultadoAbierto = false;
            if (_modalResultadoCg != null)
            {
                _modalResultadoCg.alpha = 0f;
                _modalResultadoCg.interactable = false;
                _modalResultadoCg.blocksRaycasts = false;
            }
            if (_modalResultadoRoot != null) _modalResultadoRoot.SetActive(false);
            ReanudarTiempoTrasModal();
        }

        // =====================================================================
        // ACCIONES DE USUARIO
        // =====================================================================

        private void SeleccionarTipo(TipoActualizacionPostLanzamiento nuevoTipo)
        {
            if (_tipoActual == nuevoTipo) return;
            _tipoActual = nuevoTipo;
            _alcanceActual = AlcanceActualizacionPost.Estandar;
            _mensajeFeedback = "";
            _feedbackError = false;
            RefrescarListaYConfigurador(true);
        }

        private void SeleccionarJuego(VideoJuegos.DatosProyectoVideojuego juego)
        {
            _juegoSeleccionado = juego;
            _mensajeFeedback = "";
            _feedbackError = false;
            RestablecerNombreYPrecioPorDefecto();
            RefrescarConfiguradorDerecho();
            AplicarTemaVisual();
        }

        private void SeleccionarAlcance(AlcanceActualizacionPost alcance)
        {
            _alcanceActual = alcance;
            if (_juegoSeleccionado != null && _tipoActual == TipoActualizacionPostLanzamiento.DLCExpansion)
            {
                var spec = SistemaPostLanzamiento.CalcularEspecificacion(_juegoSeleccionado, _tipoActual, _alcanceActual, empleadosManager);
                _precioDLCActual = spec.precioSugeridoUSD;
            }
            RefrescarConfiguradorDerecho();
            AplicarTemaVisual();
        }

        private void CambiarPrecioDLC(int delta)
        {
            if (_juegoSeleccionado == null || _tipoActual != TipoActualizacionPostLanzamiento.DLCExpansion) return;
            var spec = SistemaPostLanzamiento.CalcularEspecificacion(_juegoSeleccionado, _tipoActual, _alcanceActual, empleadosManager);
            _precioDLCActual = Mathf.Clamp(_precioDLCActual + delta, spec.precioMinimoUSD, spec.precioMaximoUSD);
            RefrescarConfiguradorDerecho();
        }

        private void RestablecerNombreYPrecioPorDefecto()
        {
            if (_juegoSeleccionado == null) return;
            var spec = SistemaPostLanzamiento.CalcularEspecificacion(_juegoSeleccionado, _tipoActual, _alcanceActual, empleadosManager);
            _precioDLCActual = spec.precioSugeridoUSD;

            if (_inputNombre != null)
            {
                if (_tipoActual == TipoActualizacionPostLanzamiento.DLCExpansion)
                {
                    _inputNombre.text = $"{_juegoSeleccionado.nombreVideojuego}: Expansión #{_juegoSeleccionado.dlcsPublicados + 1}";
                }
                else if (_tipoActual == TipoActualizacionPostLanzamiento.TemporadaGaaS)
                {
                    _inputNombre.text = $"{_juegoSeleccionado.nombreVideojuego} — Temporada {_juegoSeleccionado.temporadasPublicadas + 1}";
                }
                else
                {
                    _inputNombre.text = "";
                }
            }
        }

        private void OnClickIniciarActualizacion()
        {
            ResolverReferencias();
            if (_juegoSeleccionado == null)
            {
                _mensajeFeedback = "Selecciona primero un juego de la lista izquierda.";
                _feedbackError = true;
                RefrescarConfiguradorDerecho();
                return;
            }

            if (desarrolloManager == null)
            {
                _mensajeFeedback = "No se encontró el gestor de desarrollo.";
                _feedbackError = true;
                RefrescarConfiguradorDerecho();
                return;
            }

            if (desarrolloManager.EnDesarrollo || desarrolloManager.ListoParaLanzar)
            {
                _mensajeFeedback = $"Ya tienes un proyecto activo ('{desarrolloManager.ProyectoActual?.nombreVideojuego}'). Termínalo antes de iniciar esta actualización.";
                _feedbackError = true;
                RefrescarConfiguradorDerecho();
                return;
            }

            if (_tipoActual == TipoActualizacionPostLanzamiento.ParcheCorreccion && _juegoSeleccionado.bugsActualesEnVivo <= 0)
            {
                _mensajeFeedback = $"{_juegoSeleccionado.nombreVideojuego} ya tiene 0 bugs vivos. ¡No necesita un parche ahora mismo!";
                _feedbackError = true;
                RefrescarConfiguradorDerecho();
                return;
            }

            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            string nombreCustom = _inputNombre != null ? _inputNombre.text : "";
            var proyectoPost = SistemaPostLanzamiento.ConstruirProyectoActualizacion(
                _juegoSeleccionado,
                _tipoActual,
                _alcanceActual,
                nombreCustom,
                _precioDLCActual,
                anoActual,
                empleadosManager);

            if (!desarrolloManager.IniciarDesarrollo(proyectoPost, out string error))
            {
                _mensajeFeedback = error;
                _feedbackError = true;
                RefrescarConfiguradorDerecho();
                return;
            }

            CerrarInterfaz();
        }

        // =====================================================================
        // CONSTRUCCIÓN UI PRINCIPAL (2 COLUMNAS COMPACTAS + 3 PESTAÑAS)
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaActualizarJuegosPost", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _fondoPantalla = _root.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(_root.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f); sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f); sRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject layout = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layout.transform.SetParent(_root.transform, false);
            EstirarRect(layout.GetComponent<RectTransform>(), 24f, 18f, 24f, 16f);
            VerticalLayoutGroup mainVlg = layout.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 10f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 1. Header
            GameObject header = CrearFilaH(layout.transform, "Header", 50f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            hIzq.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f;
            hv.childControlWidth = true; hv.childControlHeight = true; hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "SOPORTE POST-LANZAMIENTO • PARCHES, DLC Y TEMPORADAS EN VIVO", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtMigas.gameObject, 15f);
            _txtTitulo = CrearTexto(hIzq.transform, "Tit", "Actualizar Juegos del Estudio", 21f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitulo.gameObject, 28f);

            _txtInfoCapital = CrearTexto(header.transform, "InfoCap", "", 13f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement capLe = _txtInfoCapital.gameObject.AddComponent<LayoutElement>();
            capLe.preferredWidth = 360f; capLe.minHeight = 32f; capLe.preferredHeight = 32f;

            GameObject div = new GameObject("Divisor", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(layout.transform, false);
            FijarAlto(div, 1.5f);
            _divisorHeader = div.GetComponent<Image>();
            _divisorHeader.raycastTarget = false;

            // 2. 3 Pestañas
            GameObject tabsRow = CrearFilaH(layout.transform, "BarraTabs", 36f, 8f);
            string[] titTabs = { "1. LANZAR PARCHE (REDUCIR BUGS)", "2. CREAR DLC / EXPANSIÓN", "3. TEMPORADA (JUEGO COMO SERVICIO)" };
            TipoActualizacionPostLanzamiento[] tiposTab =
            {
                TipoActualizacionPostLanzamiento.ParcheCorreccion,
                TipoActualizacionPostLanzamiento.DLCExpansion,
                TipoActualizacionPostLanzamiento.TemporadaGaaS
            };
            for (int i = 0; i < 3; i++)
            {
                TipoActualizacionPostLanzamiento tCap = tiposTab[i];
                CrearBotonFlexible(tabsRow.transform, $"Tab_{i}", titTabs[i], 36f, () => SeleccionarTipo(tCap),
                    out _btnsTab[i], out _bgsTab[i], out _txtsTab[i]);
            }

            // 3. Cuerpo 2 Columnas (Izq: Lista juegos 45% | Der: Configurador 55%)
            GameObject body = new GameObject("Cuerpo2Cols", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            body.transform.SetParent(layout.transform, false);
            LayoutElement bLe = body.GetComponent<LayoutElement>();
            bLe.minHeight = 260f; bLe.preferredHeight = 0f; bLe.flexibleHeight = 1f;
            HorizontalLayoutGroup bHlg = body.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 12f;
            bHlg.childControlWidth = true; bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = true; bHlg.childForceExpandHeight = true;

            // Columna Izquierda
            GameObject colIzq = new GameObject("ColIzqJuegos", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colIzq.transform.SetParent(body.transform, false);
            LayoutElement ciLe = colIzq.GetComponent<LayoutElement>();
            ciLe.minWidth = 0f; ciLe.preferredWidth = 0f; ciLe.flexibleWidth = 0.90f;
            _bgColIzq = colIzq.GetComponent<Image>();
            VerticalLayoutGroup ciVlg = colIzq.GetComponent<VerticalLayoutGroup>();
            ciVlg.padding = new RectOffset(10, 10, 10, 10);
            ciVlg.spacing = 8f;
            ciVlg.childControlWidth = true; ciVlg.childControlHeight = true;
            ciVlg.childForceExpandWidth = true; ciVlg.childForceExpandHeight = false;

            CrearCabeceraPanel(colIzq.transform, "SELECCIONA UN JUEGO LANZADO", out _bgHeaderIzq, out _franjaHeaderIzq, out _txtHeaderIzq);

            GameObject scrollJ = new GameObject("ScrollJuegos", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scrollJ.transform.SetParent(colIzq.transform, false);
            LayoutElement sjLe = scrollJ.GetComponent<LayoutElement>();
            sjLe.minHeight = 150f; sjLe.preferredHeight = 0f; sjLe.flexibleHeight = 1f;

            GameObject vpJ = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vpJ.transform.SetParent(scrollJ.transform, false);
            EstirarRect(vpJ.GetComponent<RectTransform>());

            GameObject cntJ = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cntJ.transform.SetParent(vpJ.transform, false);
            _contentJuegos = cntJ.GetComponent<RectTransform>();
            _contentJuegos.anchorMin = new Vector2(0f, 1f); _contentJuegos.anchorMax = new Vector2(1f, 1f);
            _contentJuegos.pivot = new Vector2(0.5f, 1f); _contentJuegos.anchoredPosition = Vector2.zero; _contentJuegos.sizeDelta = Vector2.zero;
            VerticalLayoutGroup cjVlg = cntJ.GetComponent<VerticalLayoutGroup>();
            cjVlg.spacing = 6f; cjVlg.padding = new RectOffset(0, 4, 0, 6);
            cjVlg.childControlWidth = true; cjVlg.childControlHeight = true;
            cjVlg.childForceExpandWidth = true; cjVlg.childForceExpandHeight = false;
            cntJ.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect srJ = scrollJ.GetComponent<ScrollRect>();
            srJ.viewport = vpJ.GetComponent<RectTransform>();
            srJ.content = _contentJuegos;
            srJ.horizontal = false; srJ.vertical = true; srJ.scrollSensitivity = 32f;

            _txtSinJuegos = CrearTexto(_contentJuegos, "SinJuegos", "Aún no tienes juegos elegibles.", 12f, FontStyles.Italic, TextAlignmentOptions.Center);
            _txtSinJuegos.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtSinJuegos.gameObject, 90f);

            // Columna Derecha
            GameObject colDer = new GameObject("ColDerConfig", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colDer.transform.SetParent(body.transform, false);
            LayoutElement cdLe = colDer.GetComponent<LayoutElement>();
            cdLe.minWidth = 0f; cdLe.preferredWidth = 0f; cdLe.flexibleWidth = 1.10f;
            _bgColDer = colDer.GetComponent<Image>();
            VerticalLayoutGroup cdVlg = colDer.GetComponent<VerticalLayoutGroup>();
            cdVlg.padding = new RectOffset(12, 12, 10, 10);
            cdVlg.spacing = 8f;
            cdVlg.childControlWidth = true; cdVlg.childControlHeight = true;
            cdVlg.childForceExpandWidth = true; cdVlg.childForceExpandHeight = false;

            CrearCabeceraPanel(colDer.transform, "CONFIGURACIÓN DE LA ACTUALIZACIÓN", out _bgHeaderDer, out _franjaHeaderDer, out _txtHeaderDer);

            _panelSinSeleccion = new GameObject("SinSel", typeof(RectTransform), typeof(LayoutElement));
            _panelSinSeleccion.transform.SetParent(colDer.transform, false);
            _panelSinSeleccion.GetComponent<LayoutElement>().flexibleHeight = 1f;
            _txtSinSeleccion = CrearTexto(_panelSinSeleccion.transform, "Lbl", "Elige un juego en la columna izquierda para configurar su parche, DLC o temporada.", 12.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            _txtSinSeleccion.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtSinSeleccion.rectTransform, 20f, 20f, 20f, 20f);

            _panelConfig = new GameObject("PanelConfig", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _panelConfig.transform.SetParent(colDer.transform, false);
            _panelConfig.GetComponent<LayoutElement>().flexibleHeight = 1f;
            VerticalLayoutGroup cfgVlg = _panelConfig.GetComponent<VerticalLayoutGroup>();
            cfgVlg.spacing = 8f;
            cfgVlg.childControlWidth = true; cfgVlg.childControlHeight = true;
            cfgVlg.childForceExpandWidth = true; cfgVlg.childForceExpandHeight = false;

            // Resumen del juego base
            GameObject resBase = new GameObject("ResumenBase", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            resBase.transform.SetParent(_panelConfig.transform, false);
            FijarAlto(resBase, 72f);
            _bgResumenBase = resBase.GetComponent<Image>();
            VerticalLayoutGroup rbVlg = resBase.GetComponent<VerticalLayoutGroup>();
            rbVlg.padding = new RectOffset(12, 12, 8, 8); rbVlg.spacing = 3f;
            rbVlg.childControlWidth = true; rbVlg.childControlHeight = true; rbVlg.childForceExpandHeight = false;

            _txtBaseNombre = CrearTexto(resBase.transform, "NomBase", "", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtBaseNombre.gameObject, 20f);
            _txtBaseStats = CrearTexto(resBase.transform, "StatsBase", "", 11f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(_txtBaseStats.gameObject, 16f);
            _txtBaseBugsAviso = CrearTexto(resBase.transform, "BugsBase", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtBaseBugsAviso.gameObject, 17f);

            // Nombre editable (solo DLC / Temporada)
            _panelInputNombre = new GameObject("PanelNombrePost", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _panelInputNombre.transform.SetParent(_panelConfig.transform, false);
            FijarAlto(_panelInputNombre, 52f);
            VerticalLayoutGroup inVlg = _panelInputNombre.GetComponent<VerticalLayoutGroup>();
            inVlg.spacing = 4f; inVlg.childControlWidth = true; inVlg.childControlHeight = true; inVlg.childForceExpandHeight = false;

            _lblInputNombre = CrearTexto(_panelInputNombre.transform, "LblNom", "NOMBRE DEL DLC / TEMPORADA", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_lblInputNombre.gameObject, 15f);

            GameObject inpObj = new GameObject("InputNombre", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
            inpObj.transform.SetParent(_panelInputNombre.transform, false);
            FijarAlto(inpObj, 32f);
            _bgInputNombre = inpObj.GetComponent<Image>();

            GameObject textArea = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(inpObj.transform, false);
            EstirarRect(textArea.GetComponent<RectTransform>(), 10f, 4f, 10f, 4f);

            _txtPlaceholderNombre = CrearTexto(textArea.transform, "Placeholder", "Escribe un título...", 12f, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtPlaceholderNombre.rectTransform);
            _txtValorNombre = CrearTexto(textArea.transform, "Text", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtValorNombre.rectTransform);

            _inputNombre = inpObj.GetComponent<TMP_InputField>();
            _inputNombre.textViewport = textArea.GetComponent<RectTransform>();
            _inputNombre.textComponent = _txtValorNombre;
            _inputNombre.placeholder = _txtPlaceholderNombre;
            _inputNombre.characterLimit = 45;

            // 3 Tarjetas de Alcance (Ligero / Estándar / Mayor)
            AlcanceActualizacionPost[] alcances = { AlcanceActualizacionPost.Ligero, AlcanceActualizacionPost.Estandar, AlcanceActualizacionPost.Mayor };
            for (int i = 0; i < 3; i++)
            {
                _tarjetasAlcance[i] = CrearTarjetaAlcance(_panelConfig.transform, alcances[i]);
            }

            // Selector Precio DLC
            _panelPrecioDLC = new GameObject("PanelPrecioDLC", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _panelPrecioDLC.transform.SetParent(_panelConfig.transform, false);
            FijarAlto(_panelPrecioDLC, 42f);
            _bgPrecioDLC = _panelPrecioDLC.GetComponent<Image>();
            HorizontalLayoutGroup prHlg = _panelPrecioDLC.GetComponent<HorizontalLayoutGroup>();
            prHlg.padding = new RectOffset(12, 10, 6, 6); prHlg.spacing = 8f;
            prHlg.childAlignment = TextAnchor.MiddleLeft;
            prHlg.childControlWidth = true; prHlg.childControlHeight = true;
            prHlg.childForceExpandWidth = false; prHlg.childForceExpandHeight = true;

            _lblPrecioDLC = CrearTexto(_panelPrecioDLC.transform, "LblPr", "Precio de venta del DLC:", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _lblPrecioDLC.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(_panelPrecioDLC.transform, "BtnMenos", "-", 36f, 28f, () => CambiarPrecioDLC(-1), out _btnPrecioMenos, out _bgPrecioMenos, out _txtPrecioMenos);
            _txtValorPrecioDLC = CrearTexto(_panelPrecioDLC.transform, "ValPr", "$15 USD", 13.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtValorPrecioDLC.gameObject.AddComponent<LayoutElement>().preferredWidth = 96f;
            CrearBoton(_panelPrecioDLC.transform, "BtnMas", "+", 36f, 28f, () => CambiarPrecioDLC(1), out _btnPrecioMas, out _bgPrecioMas, out _txtPrecioMas);

            // 4. Footer
            GameObject footer = CrearFilaH(layout.transform, "Footer", 44f, 12f);
            CrearBoton(footer.transform, "BtnVolver", "<  VOLVER", 145f, 40f, CerrarInterfaz, out _btnVolver, out _bgBtnVolver, out _txtBtnVolver);

            _txtFeedback = CrearTexto(footer.transform, "Feedback", "", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtFeedback.enableAutoSizing = true; _txtFeedback.fontSizeMin = 9.5f; _txtFeedback.fontSizeMax = 12f;
            _txtFeedback.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnIniciar", "INICIAR DESARROLLO  >", 230f, 40f, OnClickIniciarActualizacion, out _btnIniciar, out _bgBtnIniciar, out _txtBtnIniciar);

            _root.SetActive(false);
        }

        private TarjetaAlcanceUI CrearTarjetaAlcance(Transform parent, AlcanceActualizacionPost alcance)
        {
            var ui = new TarjetaAlcanceUI { alcance = alcance };
            GameObject card = new GameObject($"Alcance_{alcance}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            FijarAlto(card, 76f);
            ui.fondo = card.GetComponent<Image>();
            ui.boton = card.GetComponent<Button>();
            ui.boton.transition = Selectable.Transition.None;
            AlcanceActualizacionPost cap = alcance;
            ui.boton.onClick.AddListener(() => SeleccionarAlcance(cap));

            GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fr = franja.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(4f, 0f);
            ui.franja = franja.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 6f, 10f, 6f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 2f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            GameObject top = CrearFilaH(inner.transform, "Top", 19f, 8f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            ui.txtCostoTiempo = CrearTexto(top.transform, "Meta", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtCostoTiempo.gameObject.AddComponent<LayoutElement>().preferredWidth = 180f;

            ui.txtDesc = CrearTexto(inner.transform, "Desc", "", 10f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            ui.txtDesc.textWrappingMode = TextWrappingModes.Normal;
            ui.txtDesc.overflowMode = TextOverflowModes.Ellipsis;
            FijarAlto(ui.txtDesc.gameObject, 24f);

            ui.txtImpactoBugs = CrearTexto(inner.transform, "Bugs", "", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(ui.txtImpactoBugs.gameObject, 16f);

            return ui;
        }

        private TarjetaJuegoElegibleUI CrearTarjetaJuegoElegible(VideoJuegos.DatosProyectoVideojuego proy)
        {
            var ui = new TarjetaJuegoElegibleUI { proyecto = proy };
            GameObject card = new GameObject($"Juego_{proy.idProyecto}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            card.transform.SetParent(_contentJuegos, false);
            FijarAlto(card, 64f);
            ui.fondo = card.GetComponent<Image>();
            ui.boton = card.GetComponent<Button>();
            ui.boton.transition = Selectable.Transition.None;
            VideoJuegos.DatosProyectoVideojuego cap = proy;
            ui.boton.onClick.AddListener(() => SeleccionarJuego(cap));

            GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fr = franja.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(4f, 0f);
            ui.franja = franja.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 6f, 10f, 6f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 3f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            GameObject top = CrearFilaH(inner.transform, "Top", 20f, 8f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", $"{proy.nombreVideojuego}  ({proy.VersionActualTexto})", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.enableAutoSizing = true; ui.txtTitulo.fontSizeMin = 10f; ui.txtTitulo.fontSizeMax = 13f;
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string txtBugs = proy.bugsActualesEnVivo > 0 ? $"{proy.bugsActualesEnVivo} BUGS" : "0 BUGS ✓";
            ui.txtBugs = CrearTexto(top.transform, "Bugs", txtBugs, 11f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtBugs.gameObject.AddComponent<LayoutElement>().preferredWidth = 86f;

            string extraSrv = proy.EsJuegoComoServicio ? $" • Temp: {proy.temporadasPublicadas}" : "";
            string metaTxt = $"Nota: {proy.calificacionFinal:0}/100 • {proy.siglaEscalaProduccion} • DLCs: {proy.dlcsPublicados}{extraSrv} • {SistemaHype.FormatearFansCorto(proy.unidadesVendidas)} copias";
            ui.txtMeta = CrearTexto(inner.transform, "Meta", metaTxt, 10f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(ui.txtMeta.gameObject, 18f);

            return ui;
        }

        private void ConstruirModalResultado()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _modalResultadoRoot = new GameObject("ModalResultadoPostLanzamiento", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalResultadoRoot.transform.SetParent(raiz, false);
            EstirarRect(_modalResultadoRoot.GetComponent<RectTransform>());
            _modalResultadoCg = _modalResultadoRoot.GetComponent<CanvasGroup>();
            _veloResultado = _modalResultadoRoot.GetComponent<Image>();
            _veloResultado.raycastTarget = true;

            GameObject win = new GameObject("VentanaResultado", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            win.transform.SetParent(_modalResultadoRoot.transform, false);
            RectTransform wRt = win.GetComponent<RectTransform>();
            wRt.anchorMin = new Vector2(0.5f, 0.5f); wRt.anchorMax = new Vector2(0.5f, 0.5f);
            wRt.pivot = new Vector2(0.5f, 0.5f); wRt.sizeDelta = new Vector2(620f, 300f);
            _ventanaResultadoBg = win.GetComponent<Image>();

            VerticalLayoutGroup wVlg = win.GetComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(22, 22, 16, 18);
            wVlg.spacing = 10f;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(win.transform, false);
            FijarAlto(strip, 4f);
            _franjaResultado = strip.GetComponent<Image>();

            _txtResTipo = CrearTexto(win.transform, "Tipo", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtResTipo.gameObject, 16f);

            _txtResTitulo = CrearTexto(win.transform, "Tit", "", 20f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtResTitulo.enableAutoSizing = true; _txtResTitulo.fontSizeMin = 14f; _txtResTitulo.fontSizeMax = 20f;
            FijarAlto(_txtResTitulo.gameObject, 28f);

            _txtResBugs = CrearTexto(win.transform, "Bugs", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtResBugs.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtResBugs.gameObject, 34f);

            _txtResEconomia = CrearTexto(win.transform, "Eco", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtResEconomia.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtResEconomia.gameObject, 34f);

            _txtResResumen = CrearTexto(win.transform, "Res", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtResResumen.textWrappingMode = TextWrappingModes.Normal;
            _txtResResumen.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject foot = CrearFilaH(win.transform, "Foot", 40f, 10f);
            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(foot.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;
            CrearBoton(foot.transform, "BtnOk", "CONTINUAR", 170f, 38f, CerrarModalResultado,
                out _btnCerrarResultado, out _bgBtnCerrarResultado, out _txtBtnCerrarResultado);

            _modalResultadoRoot.SetActive(false);
        }

        // =====================================================================
        // REFRESCO Y TEMA VISUAL
        // =====================================================================

        private void RefrescarListaYConfigurador(bool seleccionarPrimeroSiFalta)
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            int testers = empleadosManager != null ? empleadosManager.ContarEmpleadosPorRol(RolEmpleado.TesterQA) : 0;
            _txtInfoCapital.text = $"${usd:N0} USD  •  Equipo QA: CEO + {testers} Tester{(testers == 1 ? "" : "s")}";

            _txtHeaderIzq.text = _tipoActual switch
            {
                TipoActualizacionPostLanzamiento.ParcheCorreccion => "JUEGOS LANZADOS (BUGS EN VIVO)",
                TipoActualizacionPostLanzamiento.TemporadaGaaS    => "JUEGOS COMO SERVICIO ACTIVOS",
                _                                                 => "JUEGOS LANZADOS (ELEGIBLES PARA DLC)"
            };

            for (int i = _contentJuegos.childCount - 1; i >= 0; i--)
            {
                GameObject child = _contentJuegos.GetChild(i).gameObject;
                if (child == _txtSinJuegos.gameObject) continue;
                Destroy(child);
            }
            _tarjetasJuegos.Clear();

            List<VideoJuegos.DatosProyectoVideojuego> elegibles =
                SistemaPostLanzamiento.ObtenerJuegosElegibles(logicaVideoJuegos, ventasMensuales, _tipoActual);

            bool hayJuegos = elegibles.Count > 0;
            _txtSinJuegos.gameObject.SetActive(!hayJuegos);
            if (!hayJuegos)
            {
                _txtSinJuegos.text = _tipoActual == TipoActualizacionPostLanzamiento.TemporadaGaaS
                    ? "Todavía no has lanzado ningún juego con 'Juego como Servicio' activado en la Pestaña 5."
                    : "Todavía no has lanzado ningún videojuego. Lanza tu primer título para poder darle soporte post-lanzamiento.";
                _juegoSeleccionado = null;
            }
            else
            {
                bool sigueEnLista = _juegoSeleccionado != null && elegibles.Contains(_juegoSeleccionado);
                if (!sigueEnLista && seleccionarPrimeroSiFalta)
                {
                    _juegoSeleccionado = elegibles[0];
                    RestablecerNombreYPrecioPorDefecto();
                }

                for (int i = 0; i < elegibles.Count; i++)
                {
                    _tarjetasJuegos.Add(CrearTarjetaJuegoElegible(elegibles[i]));
                }
            }

            RefrescarConfiguradorDerecho();
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentJuegos);
            AplicarTemaVisual();
        }

        private void RefrescarConfiguradorDerecho()
        {
            for (int i = 0; i < _tarjetasJuegos.Count; i++)
            {
                _tarjetasJuegos[i].seleccionado = _tarjetasJuegos[i].proyecto == _juegoSeleccionado;
            }

            bool tieneSel = _juegoSeleccionado != null;
            _panelSinSeleccion.SetActive(!tieneSel);
            _panelConfig.SetActive(tieneSel);
            _btnIniciar.interactable = tieneSel;
            _txtFeedback.text = _mensajeFeedback;

            if (!tieneSel) return;

            var p = _juegoSeleccionado;
            _txtBaseNombre.text = $"{p.nombreVideojuego}  ({p.VersionActualTexto})  •  {p.siglaEscalaProduccion}";
            _txtBaseStats.text = $"Nota: {p.calificacionFinal:0}/100  •  Copias: {p.unidadesVendidas:N0}  •  Parches: {p.parchesPublicados}  •  DLCs: {p.dlcsPublicados}  •  Temporadas: {p.temporadasPublicadas}";

            if (_tipoActual == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                _txtBaseBugsAviso.text = p.bugsActualesEnVivo > 0
                    ? $"Bugs actuales en vivo: {p.bugsActualesEnVivo}  →  El parche NO agrega bugs; solo los reduce."
                    : "Este juego ya está limpio (0 bugs vivos).";
                _panelInputNombre.SetActive(false);
                _panelPrecioDLC.SetActive(false);
                _txtBtnIniciar.text = $"DESARROLLAR PARCHE v1.{p.parchesPublicados + 1}  >";
            }
            else if (_tipoActual == TipoActualizacionPostLanzamiento.DLCExpansion)
            {
                _txtBaseBugsAviso.text = $"Bugs actuales en vivo: {p.bugsActualesEnVivo}  →  El DLC hereda estos bugs + suma nuevos (depurables en Fase 3).";
                _lblInputNombre.text = "NOMBRE DEL DLC / EXPANSIÓN";
                _panelInputNombre.SetActive(true);
                _panelPrecioDLC.SetActive(true);
                _txtValorPrecioDLC.text = $"${_precioDLCActual} USD";
                _txtBtnIniciar.text = "DESARROLLAR DLC  >";
            }
            else
            {
                _txtBaseBugsAviso.text = $"Bugs actuales en vivo: {p.bugsActualesEnVivo}  →  La temporada hereda estos bugs + suma nuevos (depurables en Fase 3).";
                _lblInputNombre.text = "NOMBRE DE LA TEMPORADA";
                _panelInputNombre.SetActive(true);
                _panelPrecioDLC.SetActive(false);
                _txtBtnIniciar.text = $"DESARROLLAR TEMPORADA {p.temporadasPublicadas + 1}  >";
            }

            for (int i = 0; i < 3; i++)
            {
                TarjetaAlcanceUI card = _tarjetasAlcance[i];
                var spec = SistemaPostLanzamiento.CalcularEspecificacion(p, _tipoActual, card.alcance, empleadosManager);
                card.seleccionado = card.alcance == _alcanceActual;
                card.txtTitulo.text = spec.nombreAlcance;
                card.txtCostoTiempo.text = $"${spec.costoDesarrolloUSD:N0} USD • ~{spec.semanasEstimadas} sem.";
                card.txtDesc.text = spec.descripcionCorta;

                if (_tipoActual == TipoActualizacionPostLanzamiento.ParcheCorreccion)
                {
                    card.txtImpactoBugs.text = $"Diseño {spec.metaDiseno} / Tech {spec.metaTecnologia}  •  +0 bugs nuevos  •  Depuración QA intensiva desde Día 1";
                }
                else
                {
                    int picoTeorico = spec.bugsHeredados + spec.bugsNuevosEstimados;
                    card.txtImpactoBugs.text = $"Diseño {spec.metaDiseno} / Tech {spec.metaTecnologia}  •  Bugs: {spec.bugsHeredados} heredados + ~{spec.bugsNuevosEstimados} nuevos (pico ~{picoTeorico})";
                }
            }
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color fondo = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surf = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color card = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;
            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondo);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(card);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acento);

            _fondoPantalla.color = fondo;
            _franjaTop.color = acento;
            _divisorHeader.color = p.headerDividerColor;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtInfoCapital.color = p.moneyGoldAccentColor;

            TipoActualizacionPostLanzamiento[] tiposTab =
            {
                TipoActualizacionPostLanzamiento.ParcheCorreccion,
                TipoActualizacionPostLanzamiento.DLCExpansion,
                TipoActualizacionPostLanzamiento.TemporadaGaaS
            };
            for (int i = 0; i < 3; i++)
            {
                bool act = _tipoActual == tiposTab[i];
                _bgsTab[i].color = act ? acento : surf;
                _txtsTab[i].color = act ? txtAcento : MenuThemeController.ObtenerTextoContrastado(surf);
            }

            _bgColIzq.color = surf;
            _bgColDer.color = surf;
            Color bgCab = Color.Lerp(fondo, card, 0.55f);
            _bgHeaderIzq.color = bgCab; _franjaHeaderIzq.color = acento; _txtHeaderIzq.color = MenuThemeController.ObtenerTextoContrastado(bgCab);
            _bgHeaderDer.color = bgCab; _franjaHeaderDer.color = acento; _txtHeaderDer.color = MenuThemeController.ObtenerTextoContrastado(bgCab);

            _txtSinJuegos.color = t.textOnSecondary30Muted;
            _txtSinSeleccion.color = t.textOnSecondary30Muted;

            for (int i = 0; i < _tarjetasJuegos.Count; i++)
            {
                var c = _tarjetasJuegos[i];
                c.fondo.color = c.seleccionado ? Color.Lerp(card, acento, 0.22f) : card;
                c.franja.color = c.seleccionado ? acento : (c.proyecto.bugsActualesEnVivo > 0 ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde);
                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtMeta.color = t.textOnSecondary30Muted;
                c.txtBugs.color = c.proyecto.bugsActualesEnVivo >= 25 ? PotenciaGraficaHardware.ColorRojo
                    : (c.proyecto.bugsActualesEnVivo > 0 ? PotenciaGraficaHardware.ColorAmarillo : PotenciaGraficaHardware.ColorVerde);
            }

            _bgResumenBase.color = card;
            _txtBaseNombre.color = txtCard;
            _txtBaseStats.color = t.textOnSecondary30Muted;
            _txtBaseBugsAviso.color = (_juegoSeleccionado != null && _juegoSeleccionado.bugsActualesEnVivo > 0)
                ? PotenciaGraficaHardware.ColorAmarillo
                : PotenciaGraficaHardware.ColorVerde;

            _lblInputNombre.color = acento;
            _bgInputNombre.color = fondo;
            _txtPlaceholderNombre.color = t.textOnSecondary30Muted;
            _txtValorNombre.color = txtFondo;

            for (int i = 0; i < 3; i++)
            {
                var c = _tarjetasAlcance[i];
                c.fondo.color = c.seleccionado ? Color.Lerp(card, acento, 0.24f) : card;
                c.franja.color = c.seleccionado ? acento : p.headerDividerColor;
                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtCostoTiempo.color = p.moneyGoldAccentColor;
                c.txtDesc.color = t.textOnSecondary30Muted;
                c.txtImpactoBugs.color = _tipoActual == TipoActualizacionPostLanzamiento.ParcheCorreccion
                    ? PotenciaGraficaHardware.ColorVerde
                    : PotenciaGraficaHardware.ColorAmarillo;
            }

            _bgPrecioDLC.color = card;
            _lblPrecioDLC.color = txtCard;
            _txtValorPrecioDLC.color = p.moneyGoldAccentColor;
            _bgPrecioMenos.color = fondo; _txtPrecioMenos.color = txtFondo;
            _bgPrecioMas.color = fondo; _txtPrecioMas.color = txtFondo;

            _bgBtnVolver.color = card; _txtBtnVolver.color = txtCard;
            _bgBtnIniciar.color = _btnIniciar.interactable ? acento : card;
            _txtBtnIniciar.color = _btnIniciar.interactable ? txtAcento : t.textOnSecondary30Muted;
            _txtFeedback.color = _feedbackError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
        }

        private void AplicarTemaResultado()
        {
            if (!_modalResConstruido) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            _veloResultado.color = p.backdropVeilColor;
            Color bg = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            _ventanaResultadoBg.color = bg;
            _franjaResultado.color = t.tertiary10Accent;
            _txtResTipo.color = t.tertiary10Accent;
            _txtResTitulo.color = MenuThemeController.ObtenerTextoContrastado(bg);
            _txtResBugs.color = PotenciaGraficaHardware.ColorAmarillo;
            _txtResEconomia.color = PotenciaGraficaHardware.ColorVerde;
            _txtResResumen.color = t.textOnSecondary30Muted;
            _bgBtnCerrarResultado.color = t.tertiary10Accent;
            _txtBtnCerrarResultado.color = MenuThemeController.ObtenerTextoContrastado(t.tertiary10Accent);
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private void CrearCabeceraPanel(Transform parent, string titulo, out Image bg, out Image franja, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject($"Cab_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            FijarAlto(go, 26f);
            bg = go.GetComponent<Image>(); bg.raycastTarget = false;
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = 8f; hl.padding = new RectOffset(0, 8, 0, 0);
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = true;

            GameObject st = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            st.transform.SetParent(go.transform, false);
            st.GetComponent<LayoutElement>().preferredWidth = 3.5f;
            franja = st.GetComponent<Image>(); franja.raycastTarget = false;

            txt = CrearTexto(go.transform, "Tit", titulo, 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        private static void FijarAlto(GameObject go, float alto)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
        }

        private static GameObject CrearFilaH(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            FijarAlto(go, alto);
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido; tmp.fontSize = size; tmp.fontStyle = style; tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.NoWrap; tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string etiqueta, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minWidth = ancho; le.preferredWidth = ancho; le.flexibleWidth = 0f;
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }

        private void CrearBotonFlexible(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f; le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }
    }
}
