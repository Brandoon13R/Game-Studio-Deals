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
    /// Interfaz de pantalla completa para crear un Port de un juego ya lanzado hacia nuevas consolas/plataformas:
    /// - Izquierda: catálogo de juegos lanzados del estudio con etiqueta de años de antigüedad e impacto (%).
    /// - Derecha: cuadrícula de 2 columnas con las consolas/plataformas destino disponibles (excluyendo donde ya salió,
    ///   respetando exclusividades vigentes y compatibilidad de motor/hardware con semáforo Verde/Amarillo/Rojo).
    /// - Pie: resumen en vivo de costo, semanas, ventas aproximadas con factor de antigüedad y botón INICIAR PORT.
    /// </summary>
    public class InterfazPortJuego : MonoBehaviour
    {
        private class FilaJuegoCatalogoUI
        {
            public string idProyecto;
            public bool bloqueadoExclusiva;
            public Image fondo;
            public Image franja;
            public Button boton;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtMeta;
            public Image bgBadge;
            public TextMeshProUGUI txtBadge;
        }

        private class TarjetaPlataformaPortUI
        {
            public bool esConsola;
            public string idConsola;
            public PlataformaLanzamiento platAbierta;
            public bool yaLanzado;
            public bool incompatibleMotor;
            public bool seleccionada;
            public SemaforoHardware semaforo;

            public Image fondo;
            public Image franja;
            public Button boton;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtMeta;
            public TextMeshProUGUI txtEstado;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtRecursos;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // Izquierda: Catálogo
        private Image _bgColCatalogo;
        private TextMeshProUGUI _txtTitCatalogo;
        private RectTransform _contenedorCatalogo;
        private TextMeshProUGUI _txtSinJuegos;
        private readonly List<FilaJuegoCatalogoUI> _filasCatalogo = new List<FilaJuegoCatalogoUI>();

        // Derecha: Configuración de destino
        private Image _bgColDestino;
        private Image _bgBannerAntiguedad;
        private TextMeshProUGUI _txtBannerJuego;
        private TextMeshProUGUI _txtBannerAntiguedad;
        private RectTransform _contenedorPlataformas;
        private readonly List<TarjetaPlataformaPortUI> _tarjetasPlat = new List<TarjetaPlataformaPortUI>();

        // Footer
        private Image _lineaFooter;
        private TextMeshProUGUI _txtResumenPort;
        private TextMeshProUGUI _txtFeedback;
        private Button _btnIniciarPort;
        private Image _bgBtnIniciarPort;
        private TextMeshProUGUI _txtBtnIniciarPort;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _estabaPausadoAntes;
        private TimeControlManager.TimeSpeedState _velocidadAntes = TimeControlManager.TimeSpeedState.Speed1x;

        private VideoJuegos.DatosProyectoVideojuego _juegoSeleccionado;
        private readonly List<string> _consolasElegidas = new List<string>();
        private bool _elegirPC;
        private bool _elegirIOS;
        private bool _elegirAndroid;
        private string _mensajeFeedback = "";
        private bool _feedbackEsError;

        public bool EstaAbierto => _estaAbierto;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null) themeController.OnThemeApplied += HandleThemeApplied;
        }

        private void OnDisable()
        {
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
            if (esc) CerrarInterfazPorts();
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (consolasJuego == null) consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            if (exclusividadManager == null) exclusividadManager = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        public void AbrirInterfazPorts(TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();
            if (fuenteReferencia != null) _fuenteUI = fuenteReferencia;
            else if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }

            if (!_uiConstruida)
            {
                ConstruirUI();
                _uiConstruida = true;
            }

            if (!_estaAbierto && timeControlManager != null)
            {
                _estabaPausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
                _velocidadAntes = timeControlManager.CurrentSpeedState;
                if (!_estabaPausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _consolasElegidas.Clear();
            _elegirPC = false;
            _elegirIOS = false;
            _elegirAndroid = false;
            _mensajeFeedback = "";
            _feedbackEsError = false;

            List<VideoJuegos.DatosProyectoVideojuego> elegibles = SistemaPortsJuego.ObtenerJuegosLanzadosElegibles(logicaVideoJuegos);
            _juegoSeleccionado = elegibles.Count > 0 ? elegibles[0] : null;

            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarTodo();
        }

        public void CerrarInterfazPorts()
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

            if (timeControlManager != null && !_estabaPausadoAntes)
            {
                timeControlManager.SetSpeedState(_velocidadAntes != TimeControlManager.TimeSpeedState.Paused
                    ? _velocidadAntes
                    : TimeControlManager.TimeSpeedState.Speed1x);
            }
        }

        private void HandleThemeApplied(MenuColorTheme t, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private FechaCalendario ObtenerFechaActual() => timeControlManager != null
            ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
            : new FechaCalendario(1, 1, 2000);

        private void OnClickIniciarPort()
        {
            ResolverReferencias();
            if (_juegoSeleccionado == null)
            {
                _mensajeFeedback = "Primero debes lanzar al menos un juego original para poder portearlo.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            if (desarrolloManager != null && (desarrolloManager.EnDesarrollo || desarrolloManager.ListoParaLanzar))
            {
                _mensajeFeedback = $"Ya tienes un proyecto activo ('{desarrolloManager.ProyectoActual?.nombreVideojuego}'). Lánzalo antes de iniciar un Port.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            FechaCalendario fecha = ObtenerFechaActual();
            if (SistemaPortsJuego.EstaBloqueadoPorExclusividad(_juegoSeleccionado, fecha, exclusividadManager, out string motivoExcl))
            {
                _mensajeFeedback = motivoExcl;
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            int totalDestinos = _consolasElegidas.Count + (_elegirPC ? 1 : 0) + (_elegirIOS ? 1 : 0) + (_elegirAndroid ? 1 : 0);
            if (totalDestinos <= 0)
            {
                _mensajeFeedback = "Selecciona al menos 1 consola o plataforma nueva para el Port.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            VideoJuegos.DatosProyectoVideojuego port = SistemaPortsJuego.ConstruirProyectoPort(
                _juegoSeleccionado, _consolasElegidas, _elegirPC, _elegirIOS, _elegirAndroid,
                fecha, consolasJuego, empleadosManager);

            if (desarrolloManager == null)
            {
                desarrolloManager = gameObject.AddComponent<DesarrolloJuegoManager>();
            }

            if (!desarrolloManager.IniciarDesarrollo(port, out string err))
            {
                _mensajeFeedback = err;
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.RegistrarPortEnHistorial(port);
            }

            CerrarInterfazPorts();
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL PANTALLA COMPLETA
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaCompletaPorts", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _fondoPantalla = _root.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(_root.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject cont = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cont.transform.SetParent(_root.transform, false);
            EstirarRect(cont.GetComponent<RectTransform>(), 26f, 20f, 26f, 18f);
            VerticalLayoutGroup vlg = cont.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. HEADER
            GameObject header = CrearFilaHorizontal(cont.transform, "Header", 56f, 12f);
            GameObject hIzq = new GameObject("HIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            LayoutElement hLe = hIzq.GetComponent<LayoutElement>();
            hLe.flexibleWidth = 1f; hLe.minHeight = 52f; hLe.preferredHeight = 52f; hLe.flexibleHeight = 0f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f;
            hv.childAlignment = TextAnchor.MiddleLeft;
            hv.childControlWidth = true;
            hv.childControlHeight = true;
            hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "EXPANSIÓN DE CATÁLOGO • PORTEAR VIDEOJUEGO A NUEVAS CONSOLAS", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement mLe = _txtMigas.gameObject.AddComponent<LayoutElement>();
            mLe.minHeight = 16f; mLe.preferredHeight = 16f; mLe.flexibleHeight = 0f;
            _txtTitulo = CrearTexto(hIzq.transform, "Tit", "Portear Juego a Otras Plataformas", 23f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement tLe = _txtTitulo.gameObject.AddComponent<LayoutElement>();
            tLe.minHeight = 30f; tLe.preferredHeight = 30f; tLe.flexibleHeight = 0f;

            _txtRecursos = CrearTexto(header.transform, "Recursos", "", 13f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement rLe = _txtRecursos.gameObject.AddComponent<LayoutElement>();
            rLe.preferredWidth = 300f; rLe.minHeight = 36f; rLe.preferredHeight = 36f; rLe.flexibleHeight = 0f;

            CrearBoton(header.transform, "BtnCerrar", "VOLVER (ESC)", 150f, 38f, CerrarInterfazPorts,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            // 2. CUERPO 2 COLUMNAS (IZQ 38%: JUEGOS LANZADOS | DER 62%: PLATAFORMAS DESTINO EN 2 COLUMNAS)
            GameObject cuerpo = CrearFilaHorizontal(cont.transform, "Cuerpo", 420f, 16f);
            LayoutElement cLe = cuerpo.GetComponent<LayoutElement>();
            cLe.minHeight = 320f; cLe.preferredHeight = -1f; cLe.flexibleHeight = 1f;
            cuerpo.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;

            // Columna Izquierda: Catálogo
            GameObject colCat = new GameObject("ColCatalogo", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colCat.transform.SetParent(cuerpo.transform, false);
            colCat.GetComponent<LayoutElement>().flexibleWidth = 0.85f;
            _bgColCatalogo = colCat.GetComponent<Image>();
            VerticalLayoutGroup cv = colCat.GetComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(14, 14, 12, 12);
            cv.spacing = 8f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            _txtTitCatalogo = CrearTexto(colCat.transform, "TitCat", "1. ELIGE UN JUEGO LANZADO DE TU CATÁLOGO", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement tcLe = _txtTitCatalogo.gameObject.AddComponent<LayoutElement>();
            tcLe.minHeight = 20f; tcLe.preferredHeight = 20f; tcLe.flexibleHeight = 0f;

            GameObject scCat = new GameObject("ScrollCat", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scCat.transform.SetParent(colCat.transform, false);
            scCat.GetComponent<LayoutElement>().flexibleHeight = 1f;
            GameObject vpCat = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vpCat.transform.SetParent(scCat.transform, false);
            EstirarRect(vpCat.GetComponent<RectTransform>());
            GameObject ctCat = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            ctCat.transform.SetParent(vpCat.transform, false);
            _contenedorCatalogo = ctCat.GetComponent<RectTransform>();
            _contenedorCatalogo.anchorMin = new Vector2(0f, 1f);
            _contenedorCatalogo.anchorMax = new Vector2(1f, 1f);
            _contenedorCatalogo.pivot = new Vector2(0.5f, 1f);
            _contenedorCatalogo.anchoredPosition = Vector2.zero;
            _contenedorCatalogo.sizeDelta = Vector2.zero;
            VerticalLayoutGroup catV = ctCat.GetComponent<VerticalLayoutGroup>();
            catV.spacing = 8f;
            catV.childControlWidth = true;
            catV.childControlHeight = true;
            catV.childForceExpandWidth = true;
            catV.childForceExpandHeight = false;
            ctCat.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect srCat = scCat.GetComponent<ScrollRect>();
            srCat.viewport = vpCat.GetComponent<RectTransform>();
            srCat.content = _contenedorCatalogo;
            srCat.horizontal = false;
            srCat.vertical = true;
            srCat.scrollSensitivity = 28f;

            _txtSinJuegos = CrearTexto(vpCat.transform, "SinJuegos",
                "Aún no has lanzado ningún videojuego original.\nLanza tu primer título y vuelve aquí para portearlo a nuevas consolas.",
                13f, FontStyles.Italic, TextAlignmentOptions.Center);
            _txtSinJuegos.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtSinJuegos.GetComponent<RectTransform>(), 14f, 14f, 14f, 14f);

            // Columna Derecha: Consolas/Plataformas Destino
            GameObject colDest = new GameObject("ColDestino", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colDest.transform.SetParent(cuerpo.transform, false);
            colDest.GetComponent<LayoutElement>().flexibleWidth = 1.40f;
            _bgColDestino = colDest.GetComponent<Image>();
            VerticalLayoutGroup dv = colDest.GetComponent<VerticalLayoutGroup>();
            dv.padding = new RectOffset(14, 14, 12, 12);
            dv.spacing = 10f;
            dv.childControlWidth = true;
            dv.childControlHeight = true;
            dv.childForceExpandWidth = true;
            dv.childForceExpandHeight = false;

            // Banner de antigüedad e impacto
            GameObject bannerAnt = new GameObject("BannerAntiguedad", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            bannerAnt.transform.SetParent(colDest.transform, false);
            LayoutElement baLe = bannerAnt.GetComponent<LayoutElement>();
            baLe.minHeight = 62f; baLe.preferredHeight = 62f; baLe.flexibleHeight = 0f;
            _bgBannerAntiguedad = bannerAnt.GetComponent<Image>();
            VerticalLayoutGroup bv = bannerAnt.GetComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(14, 14, 8, 8);
            bv.spacing = 3f;
            bv.childControlWidth = true;
            bv.childControlHeight = true;
            bv.childForceExpandHeight = false;

            _txtBannerJuego = CrearTexto(bannerAnt.transform, "BanJuego", "2. ELIGE LAS PLATAFORMAS DESTINO", 14.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement bjLe = _txtBannerJuego.gameObject.AddComponent<LayoutElement>();
            bjLe.minHeight = 22f; bjLe.preferredHeight = 22f; bjLe.flexibleHeight = 0f;
            _txtBannerAntiguedad = CrearTexto(bannerAnt.transform, "BanAnt", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement bntLe = _txtBannerAntiguedad.gameObject.AddComponent<LayoutElement>();
            bntLe.minHeight = 20f; bntLe.preferredHeight = 20f; bntLe.flexibleHeight = 0f;

            // Scroll 2 columnas de consolas/plataformas destino
            GameObject scPlat = new GameObject("ScrollPlataformas", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scPlat.transform.SetParent(colDest.transform, false);
            scPlat.GetComponent<LayoutElement>().flexibleHeight = 1f;
            GameObject vpPlat = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vpPlat.transform.SetParent(scPlat.transform, false);
            EstirarRect(vpPlat.GetComponent<RectTransform>());
            GameObject ctPlat = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            ctPlat.transform.SetParent(vpPlat.transform, false);
            _contenedorPlataformas = ctPlat.GetComponent<RectTransform>();
            _contenedorPlataformas.anchorMin = new Vector2(0f, 1f);
            _contenedorPlataformas.anchorMax = new Vector2(1f, 1f);
            _contenedorPlataformas.pivot = new Vector2(0.5f, 1f);
            _contenedorPlataformas.anchoredPosition = Vector2.zero;
            _contenedorPlataformas.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = ctPlat.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(320f, 82f);
            glg.spacing = new Vector2(12f, 10f);
            glg.padding = new RectOffset(4, 4, 4, 4);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            glg.childAlignment = TextAnchor.UpperLeft;
            ctPlat.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect srPlat = scPlat.GetComponent<ScrollRect>();
            srPlat.viewport = vpPlat.GetComponent<RectTransform>();
            srPlat.content = _contenedorPlataformas;
            srPlat.horizontal = false;
            srPlat.vertical = true;
            srPlat.scrollSensitivity = 28f;

            // 3. DIVISOR + FOOTER
            GameObject div = new GameObject("DivFooter", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(cont.transform, false);
            LayoutElement dLe = div.GetComponent<LayoutElement>();
            dLe.minHeight = 1f; dLe.preferredHeight = 1f; dLe.flexibleHeight = 0f;
            _lineaFooter = div.GetComponent<Image>();

            GameObject footer = CrearFilaHorizontal(cont.transform, "Footer", 48f, 14f);
            GameObject fIzq = new GameObject("FooterIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            fIzq.transform.SetParent(footer.transform, false);
            LayoutElement fiLe = fIzq.GetComponent<LayoutElement>();
            fiLe.flexibleWidth = 1f; fiLe.minHeight = 44f; fiLe.preferredHeight = 44f; fiLe.flexibleHeight = 0f;
            VerticalLayoutGroup fv = fIzq.GetComponent<VerticalLayoutGroup>();
            fv.spacing = 2f;
            fv.childAlignment = TextAnchor.MiddleLeft;
            fv.childControlWidth = true;
            fv.childControlHeight = true;
            fv.childForceExpandHeight = false;

            _txtResumenPort = CrearTexto(fIzq.transform, "ResPort", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement rpLe = _txtResumenPort.gameObject.AddComponent<LayoutElement>();
            rpLe.minHeight = 20f; rpLe.preferredHeight = 20f; rpLe.flexibleHeight = 0f;
            _txtFeedback = CrearTexto(fIzq.transform, "Feedback", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement fbLe = _txtFeedback.gameObject.AddComponent<LayoutElement>();
            fbLe.minHeight = 18f; fbLe.preferredHeight = 18f; fbLe.flexibleHeight = 0f;

            CrearBoton(footer.transform, "BtnIniciarPort", "INICIAR PORT  →", 280f, 42f, OnClickIniciarPort,
                out _btnIniciarPort, out _bgBtnIniciarPort, out _txtBtnIniciarPort);
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            FechaCalendario fecha = ObtenerFechaActual();
            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            _txtRecursos.text = $"Año {fecha.ano}  •  ${usd:N0} USD";

            // 1. Reconstruir lista izquierda de juegos lanzados
            List<VideoJuegos.DatosProyectoVideojuego> elegibles = SistemaPortsJuego.ObtenerJuegosLanzadosElegibles(logicaVideoJuegos);
            _txtSinJuegos.gameObject.SetActive(elegibles.Count == 0);

            for (int i = _contenedorCatalogo.childCount - 1; i >= 0; i--)
            {
                Destroy(_contenedorCatalogo.GetChild(i).gameObject);
            }
            _filasCatalogo.Clear();

            if (_juegoSeleccionado != null && !elegibles.Contains(_juegoSeleccionado))
            {
                _juegoSeleccionado = elegibles.Count > 0 ? elegibles[0] : null;
            }

            for (int i = 0; i < elegibles.Count; i++)
            {
                VideoJuegos.DatosProyectoVideojuego j = elegibles[i];
                bool bloqExcl = SistemaPortsJuego.EstaBloqueadoPorExclusividad(j, fecha, exclusividadManager, out _);
                int anoOrig = j.anoLanzamiento >= 2000 ? j.anoLanzamiento : fecha.ano;
                int anosDif = Mathf.Max(0, fecha.ano - anoOrig);
                int pctImp = Mathf.RoundToInt(SistemaPortsJuego.CalcularFactorAntiguedadPort(anosDif) * 100f);

                FilaJuegoCatalogoUI ui = CrearFilaCatalogo(_contenedorCatalogo, j, bloqExcl, anosDif, pctImp);
                _filasCatalogo.Add(ui);
            }

            // 2. Reconstruir cuadrícula derecha de plataformas destino
            for (int i = _contenedorPlataformas.childCount - 1; i >= 0; i--)
            {
                Destroy(_contenedorPlataformas.GetChild(i).gameObject);
            }
            _tarjetasPlat.Clear();

            if (_juegoSeleccionado == null)
            {
                _txtBannerJuego.text = "2. ELIGE LAS PLATAFORMAS DESTINO";
                _txtBannerAntiguedad.text = "Selecciona un juego lanzado de tu catálogo para ver en qué consolas puede portearse.";
                _txtResumenPort.text = "Sin juego seleccionado.";
                _btnIniciarPort.interactable = false;
                _txtBtnIniciarPort.text = "INICIAR PORT";
                _txtFeedback.text = _mensajeFeedback;
                AplicarTemaVisual();
                return;
            }

            bool selBloqExcl = SistemaPortsJuego.EstaBloqueadoPorExclusividad(_juegoSeleccionado, fecha, exclusividadManager, out string motivoExcl);
            int anoOrigSel = _juegoSeleccionado.anoLanzamiento >= 2000 ? _juegoSeleccionado.anoLanzamiento : fecha.ano;
            int anosDifSel = Mathf.Max(0, fecha.ano - anoOrigSel);

            _txtBannerJuego.text = $"{_juegoSeleccionado.nombreVideojuego}  (Estreno {anoOrigSel} • Nota {_juegoSeleccionado.calificacionFinal:0}/100 • {_juegoSeleccionado.siglaEscalaProduccion})";
            _txtBannerAntiguedad.text = selBloqExcl
                ? $"BLOQUEADO: {motivoExcl}"
                : $"{SistemaPortsJuego.ObtenerEtiquetaAntiguedadPort(anosDifSel)} — Entre más años pasen, menor será el alcance del port.";

            ResumenExigenciaGraficaProyecto exGraf = PotenciaGraficaHardware.CalcularExigenciaProyecto(_juegoSeleccionado, fecha.ano);
            bool buenaOpt = _juegoSeleccionado.calidadTecnica != null &&
                            _juegoSeleccionado.calidadTecnica.optimizacionHardware != NivelOptimizacionHardware.Estandar;

            // Plataformas abiertas (PC, iOS, Android)
            PlataformaLanzamiento[] abiertas = { PlataformaLanzamiento.PC, PlataformaLanzamiento.IOSAppStore, PlataformaLanzamiento.AndroidGooglePlay };
            for (int i = 0; i < abiertas.Length; i++)
            {
                PlataformaLanzamiento plat = abiertas[i];
                DefinicionPlataforma def = LanzamientosJuegos.ObtenerDefinicionPlataforma(plat);
                if (fecha.ano < def.anoDesbloqueo) continue;

                bool yaSalio = SistemaPortsJuego.JuegoYaSalioEnPlataformaAbierta(_juegoSeleccionado, plat);
                string motMovil = "";
                bool incompMotor = plat != PlataformaLanzamiento.PC && !MotoresGraficos.EvaluarCompatibilidadMovilConProyecto(_juegoSeleccionado, out motMovil);
                EvaluacionHardwarePlataforma evHw = plat == PlataformaLanzamiento.PC
                    ? PotenciaGraficaHardware.EvaluarPC(fecha.ano, exGraf.exigenciaTotal, buenaOpt)
                    : PotenciaGraficaHardware.EvaluarMovil(plat, fecha.ano, exGraf.exigenciaTotal, buenaOpt);

                bool sel = (plat == PlataformaLanzamiento.PC && _elegirPC) ||
                           (plat == PlataformaLanzamiento.IOSAppStore && _elegirIOS) ||
                           (plat == PlataformaLanzamiento.AndroidGooglePlay && _elegirAndroid);

                string costoTxt = plat == PlataformaLanzamiento.PC ? "Sin licencia" : $"{IdiomaDoblajeJuegos.FormatearCostoCorto(def.costoLicenciaYPorteoUSD)}";
                _tarjetasPlat.Add(CrearTarjetaPlataforma(
                    _contenedorPlataformas, false, "", plat,
                    LanzamientosJuegos.ObtenerNombrePlataformaAbierta(plat),
                    $"{costoTxt} • +{def.semanasExtraPorteo}s • HW: {evHw.etiquetaCorta}",
                    yaSalio, incompMotor || selBloqExcl, sel, evHw.semaforo,
                    incompMotor ? "INCOMPATIBLE POR MOTOR" : (selBloqExcl ? "EXCLUSIVA VIGENTE" : "")));
            }

            // Consolas activas / fin de ciclo del calendario
            if (consolasJuego != null)
            {
                List<DatosConsola> activas = consolasJuego.ObtenerConsolasDisponiblesParaLanzamiento(fecha);
                for (int i = 0; i < activas.Count; i++)
                {
                    DatosConsola c = activas[i];
                    if (c == null) continue;

                    bool yaSalio = SistemaPortsJuego.JuegoYaSalioEnConsola(_juegoSeleccionado, c.idConsola);
                    bool incompMotor = !MotoresGraficos.EvaluarCompatibilidadConsolaConProyecto(_juegoSeleccionado, c, out _);
                    EvaluacionHardwarePlataforma evHw = PotenciaGraficaHardware.EvaluarConsola(c, exGraf.exigenciaTotal, buenaOpt);
                    long baseActiva = c.CalcularBaseInstaladaActiva(fecha, false);
                    bool sel = _consolasElegidas.Contains(c.idConsola);

                    _tarjetasPlat.Add(CrearTarjetaPlataforma(
                        _contenedorPlataformas, true, c.idConsola, PlataformaLanzamiento.PC,
                        c.nombreConsola,
                        $"{c.nombreEmpresa} • Base {SistemaHype.FormatearFansCorto(baseActiva)} • {IdiomaDoblajeJuegos.FormatearCostoCorto(c.costoLicenciaUSD)} • HW: {evHw.etiquetaCorta}",
                        yaSalio, incompMotor || selBloqExcl, sel, evHw.semaforo,
                        incompMotor ? "INCOMPATIBLE POR MOTOR" : (selBloqExcl ? "EXCLUSIVA VIGENTE" : "")));
                }
            }

            // Resumen inferior
            ResumenPortConfigurado res = SistemaPortsJuego.EvaluarConfiguracionPort(
                _juegoSeleccionado, _consolasElegidas, _elegirPC, _elegirIOS, _elegirAndroid,
                fecha, consolasJuego, empleadosManager);

            int cantDest = _consolasElegidas.Count + (_elegirPC ? 1 : 0) + (_elegirIOS ? 1 : 0) + (_elegirAndroid ? 1 : 0);
            if (cantDest > 0)
            {
                _txtResumenPort.text =
                    $"Destinos: {res.resumenPlataformasDestino}  •  Costo: ${res.costoTotalUSD:N0} USD  •  " +
                    $"Tiempo: {res.semanasEstimadas} sem.  •  Ventas aprox.: ~{SistemaHype.FormatearFansCorto(res.copiasProyectadasAprox)} copias";
                _btnIniciarPort.interactable = !selBloqExcl;
                _txtBtnIniciarPort.text = $"INICIAR PORT ({res.semanasEstimadas} SEM.)  →";
            }
            else
            {
                _txtResumenPort.text = "Selecciona 1 o más consolas/plataformas nuevas para estimar presupuesto y ventas del Port.";
                _btnIniciarPort.interactable = false;
                _txtBtnIniciarPort.text = "SELECCIONA DESTINO";
            }

            _txtFeedback.text = _mensajeFeedback;
            AjustarCeldas2ColumnasPlataformas();
            AplicarTemaVisual();
        }

        private FilaJuegoCatalogoUI CrearFilaCatalogo(Transform parent, VideoJuegos.DatosProyectoVideojuego j, bool bloqExcl, int anosDif, int pctImp)
        {
            var ui = new FilaJuegoCatalogoUI { idProyecto = j.idProyecto, bloqueadoExclusiva = bloqExcl };
            GameObject row = new GameObject($"Juego_{j.nombreVideojuego}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement le = row.GetComponent<LayoutElement>();
            le.minHeight = 62f; le.preferredHeight = 62f; le.flexibleHeight = 0f;
            ui.fondo = row.GetComponent<Image>();
            ui.boton = row.GetComponent<Button>();
            ui.boton.transition = Selectable.Transition.None;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(row.transform, false);
            RectTransform fr = strip.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(4f, 0f);
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            inner.transform.SetParent(row.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 6f, 10f, 6f);
            HorizontalLayoutGroup hl = inner.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = 8f; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = false;

            GameObject txts = new GameObject("Txts", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            txts.transform.SetParent(inner.transform, false);
            txts.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tv = txts.GetComponent<VerticalLayoutGroup>();
            tv.spacing = 2f; tv.childControlWidth = true; tv.childControlHeight = true;

            ui.txtNombre = CrearTexto(txts.transform, "Nom", j.nombreVideojuego, 13.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtMeta = CrearTexto(txts.transform, "Meta", $"Año {j.anoLanzamiento} • Nota {j.calificacionFinal:0}/100 • {j.siglaEscalaProduccion}", 10.5f, FontStyles.Normal, TextAlignmentOptions.Left);

            GameObject badge = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badge.transform.SetParent(inner.transform, false);
            badge.GetComponent<LayoutElement>().preferredWidth = 96f;
            badge.GetComponent<LayoutElement>().preferredHeight = 24f;
            ui.bgBadge = badge.GetComponent<Image>();
            ui.txtBadge = CrearTexto(badge.transform, "Txt", bloqExcl ? "EXCLUSIVA" : $"{anosDif}a • {pctImp}%", 9.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(ui.txtBadge.GetComponent<RectTransform>());

            VideoJuegos.DatosProyectoVideojuego cap = j;
            ui.boton.onClick.AddListener(() =>
            {
                _juegoSeleccionado = cap;
                _consolasElegidas.Clear();
                _elegirPC = false;
                _elegirIOS = false;
                _elegirAndroid = false;
                _mensajeFeedback = "";
                RefrescarTodo();
            });
            return ui;
        }

        private TarjetaPlataformaPortUI CrearTarjetaPlataforma(
            Transform parent, bool esConsola, string idConsola, PlataformaLanzamiento platAbierta,
            string nombre, string meta, bool yaLanzado, bool bloqueado, bool seleccionada,
            SemaforoHardware semaforo, string motivoBloqueo)
        {
            var ui = new TarjetaPlataformaPortUI
            {
                esConsola = esConsola,
                idConsola = idConsola,
                platAbierta = platAbierta,
                yaLanzado = yaLanzado,
                incompatibleMotor = bloqueado,
                seleccionada = seleccionada,
                semaforo = semaforo
            };

            GameObject card = new GameObject($"Plat_{nombre}", typeof(RectTransform), typeof(Image), typeof(Button));
            card.transform.SetParent(parent, false);
            ui.fondo = card.GetComponent<Image>();
            ui.boton = card.GetComponent<Button>();
            ui.boton.transition = Selectable.Transition.None;
            ui.boton.interactable = !yaLanzado && !bloqueado;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform fr = strip.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(4f, 0f);
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 8f, 10f, 8f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 3f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            GameObject top = CrearFilaHorizontal(inner.transform, "Top", 22f, 6f);
            ui.txtNombre = CrearTexto(top.transform, "Nom", nombre, 13.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtNombre.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string estadoTxt = yaLanzado ? "YA LANZADO" : (bloqueado ? motivoBloqueo : (seleccionada ? "SELECCIONADA ✓" : "DISPONIBLE"));
            ui.txtEstado = CrearTexto(top.transform, "Est", estadoTxt, 10f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtEstado.gameObject.AddComponent<LayoutElement>().preferredWidth = 138f;

            ui.txtMeta = CrearTexto(inner.transform, "Meta", meta, 10.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            LayoutElement mLe = ui.txtMeta.gameObject.AddComponent<LayoutElement>();
            mLe.minHeight = 16f; mLe.preferredHeight = 16f; mLe.flexibleHeight = 0f;

            ui.boton.onClick.AddListener(() =>
            {
                if (esConsola)
                {
                    if (_consolasElegidas.Contains(idConsola)) _consolasElegidas.Remove(idConsola);
                    else _consolasElegidas.Add(idConsola);
                }
                else
                {
                    if (platAbierta == PlataformaLanzamiento.PC) _elegirPC = !_elegirPC;
                    else if (platAbierta == PlataformaLanzamiento.IOSAppStore) _elegirIOS = !_elegirIOS;
                    else if (platAbierta == PlataformaLanzamiento.AndroidGooglePlay) _elegirAndroid = !_elegirAndroid;
                }
                _mensajeFeedback = "";
                RefrescarTodo();
            });

            return ui;
        }

        private void AjustarCeldas2ColumnasPlataformas()
        {
            if (_contenedorPlataformas == null) return;
            GridLayoutGroup glg = _contenedorPlataformas.GetComponent<GridLayoutGroup>();
            RectTransform vp = _contenedorPlataformas.parent as RectTransform;
            if (glg == null || vp == null) return;

            Canvas.ForceUpdateCanvases();
            float ancho = vp.rect.width;
            if (ancho < 320f) ancho = 680f;
            float esp = glg.padding.left + glg.padding.right + glg.spacing.x;
            float celdaW = Mathf.Max(220f, Mathf.Floor((ancho - esp) / 2f));
            glg.cellSize = new Vector2(celdaW, 74f);
        }

        private void AplicarTemaVisual()
        {
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color fondoOpaco = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surfOpaca = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color cardOpaca = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;

            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondoOpaco);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surfOpaca);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(cardOpaca);
            Color txtMuted = t.textOnSecondary30Muted;

            _fondoPantalla.color = fondoOpaco;
            _franjaTop.color = acento;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtRecursos.color = p.moneyGoldAccentColor;
            _bgBtnCerrar.color = cardOpaca; _txtBtnCerrar.color = txtCard;

            _bgColCatalogo.color = surfOpaca;
            _txtTitCatalogo.color = acento;
            _txtSinJuegos.color = txtMuted;

            for (int i = 0; i < _filasCatalogo.Count; i++)
            {
                FilaJuegoCatalogoUI f = _filasCatalogo[i];
                bool sel = _juegoSeleccionado != null && string.Equals(f.idProyecto, _juegoSeleccionado.idProyecto, StringComparison.Ordinal);
                Color bg = sel ? Color.Lerp(cardOpaca, acento, 0.28f) : cardOpaca;
                f.fondo.color = bg;
                f.franja.color = f.bloqueadoExclusiva ? PotenciaGraficaHardware.ColorRojo : (sel ? acento : PotenciaGraficaHardware.ColorVerde);
                f.txtNombre.color = MenuThemeController.ObtenerTextoContrastado(bg);
                f.txtMeta.color = txtMuted;
                f.bgBadge.color = f.bloqueadoExclusiva ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
                f.txtBadge.color = MenuThemeController.ObtenerTextoContrastado(f.bgBadge.color);
            }

            _bgColDestino.color = surfOpaca;
            _bgBannerAntiguedad.color = cardOpaca;
            _txtBannerJuego.color = txtCard;
            _txtBannerAntiguedad.color = p.moneyGoldAccentColor;

            for (int i = 0; i < _tarjetasPlat.Count; i++)
            {
                TarjetaPlataformaPortUI tp = _tarjetasPlat[i];
                Color bgBase;
                if (tp.yaLanzado) bgBase = Color.Lerp(fondoOpaco, cardOpaca, 0.45f);
                else if (tp.incompatibleMotor) bgBase = Color.Lerp(cardOpaca, PotenciaGraficaHardware.ColorRojo, 0.18f);
                else if (tp.seleccionada) bgBase = Color.Lerp(cardOpaca, acento, 0.34f);
                else bgBase = Color.Lerp(cardOpaca, PotenciaGraficaHardware.ColorVerde, 0.12f);

                tp.fondo.color = new Color(bgBase.r, bgBase.g, bgBase.b, tp.yaLanzado ? 0.65f : 0.90f);
                tp.franja.color = tp.yaLanzado ? txtMuted : (tp.incompatibleMotor ? PotenciaGraficaHardware.ColorRojo : (tp.seleccionada ? acento : PotenciaGraficaHardware.ObtenerColorSemaforo(tp.semaforo)));
                tp.txtNombre.color = tp.yaLanzado ? txtMuted : MenuThemeController.ObtenerTextoContrastado(bgBase);
                tp.txtMeta.color = txtMuted;
                tp.txtEstado.color = tp.seleccionada ? acento : (tp.incompatibleMotor ? PotenciaGraficaHardware.ColorRojo : (tp.yaLanzado ? txtMuted : PotenciaGraficaHardware.ColorVerde));
            }

            _lineaFooter.color = new Color(t.secondary30Border.r, t.secondary30Border.g, t.secondary30Border.b, 0.6f);
            _txtResumenPort.color = p.moneyGoldAccentColor;
            _txtFeedback.color = _feedbackEsError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
            _bgBtnIniciarPort.color = _btnIniciarPort.interactable ? acento : cardOpaca;
            _txtBtnIniciarPort.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnIniciarPort.color);
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
        }

        private static GameObject CrearFilaHorizontal(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, FontStyles estilo, TextAlignmentOptions alineacion)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = tamano;
            tmp.fontStyle = estilo;
            tmp.alignment = alineacion;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string etiqueta, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredWidth = ancho; le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 12.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 2f, 8f, 2f);
        }
    }
}
