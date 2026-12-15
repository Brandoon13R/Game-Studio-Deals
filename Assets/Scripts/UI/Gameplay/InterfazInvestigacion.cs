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
    /// Interfaz de pantalla completa del Laboratorio de Investigación (I+D):
    /// - Accesible desde el Día 1 (botón circular I+D en el dock inferior, Menú de Proyectos o Plantas).
    /// - Muestra el progreso de la investigación activa, velocidad del equipo (CEO + Investigadores),
    ///   descuento en USD y las 4 pestañas de proyectos (Capacidades, Doblaje, Géneros/Temáticas, Gráficos/Audio).
    /// - Pausa el reloj automáticamente mientras el jugador elige proyectos y lo reanuda al cerrar.
    /// </summary>
    public class InterfazInvestigacion : MonoBehaviour
    {
        private class CabeceraBloqueInvUI
        {
            public Image fondoBarra;
            public Image franjaIzq;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtContador;
        }

        private class TarjetaProyectoInvUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtSubtitulo;
            public TextMeshProUGUI txtDesc;
            public TextMeshProUGUI txtCostoTiempo;
            public Button btnAccion;
            public Image bgBtnAccion;
            public TextMeshProUGUI txtBtnAccion;
            public bool yaDesbloqueado;
            public bool bloqueadoPorAno;
            public bool enCurso;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private SistemaInvestigacion sistemaInvestigacion;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private MainMenuController mainMenuController;

        // Botón circular del dock inferior (gemelo del resto de botones del HUD)
        private GameObject _btnDockRoot;
        private Button _btnDock;
        private Image _imgDockFill;
        private Image _imgDockRing;
        private TextMeshProUGUI _txtDockSimbolo;
        private GameObject _badgeDockActivo;
        private Image _imgBadgeDock;
        private GameObject _studioGameplayHudPanel;

        // Pantalla completa I+D
        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtResumenEquipo;
        private Button _btnIrAPlantas;
        private Image _bgBtnIrAPlantas;
        private TextMeshProUGUI _txtBtnIrAPlantas;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // Banner investigación activa
        private Image _bgBannerActiva;
        private Image _franjaBannerActiva;
        private TextMeshProUGUI _txtActivaTitulo;
        private TextMeshProUGUI _txtActivaDetalle;
        private Image _bgBarraTrack;
        private Image _imgBarraFill;
        private RectTransform _rtBarraFill;
        private Button _btnCancelarActiva;
        private Image _bgBtnCancelarActiva;
        private TextMeshProUGUI _txtBtnCancelarActiva;

        // 4 Pestañas
        private readonly Button[] _btnsPestana = new Button[4];
        private readonly Image[] _bgsPestana = new Image[4];
        private readonly TextMeshProUGUI[] _txtsPestana = new TextMeshProUGUI[4];

        // Contenedor multi-columna de paneles compactos lado a lado (cada sección con su propio scroll)
        private RectTransform _contenedorColumnas;
        private readonly List<Image> _fondosPanelesColumna = new List<Image>();
        private readonly List<ScrollRect> _scrollsColumnas = new List<ScrollRect>();
        private readonly List<CabeceraBloqueInvUI> _cabecerasBloques = new List<CabeceraBloqueInvUI>();
        private readonly List<TarjetaProyectoInvUI> _tarjetas = new List<TarjetaProyectoInvUI>();

        private TextMeshProUGUI _txtFeedback;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _estabaPausadoAntes;
        private TimeControlManager.TimeSpeedState _velocidadAntes = TimeControlManager.TimeSpeedState.Speed1x;
        private CategoriaInvestigacion _categoriaActual = CategoriaInvestigacion.CapacidadesEstudio;
        private string _mensajeFeedback = "";
        private bool _feedbackEsError;

        public bool EstaAbierto => _estaAbierto;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void Start()
        {
            ResolverReferencias();
            SuscribirEventos();
            AsegurarBotonDockInferior();
            ActualizarVisibilidadYEstadoDock();
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (sistemaInvestigacion != null) sistemaInvestigacion.OnInvestigacionActualizada -= HandleInvestigacionActualizada;
        }

        private void Update()
        {
            if (_btnDockRoot == null && gameHudController != null && gameHudController.ContenedorDockInferior != null)
            {
                AsegurarBotonDockInferior();
            }
            ActualizarVisibilidadYEstadoDock();

            if (!_estaAbierto) return;
            bool esc = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
            if (esc) CerrarInterfazInvestigacion();
        }

        private void ResolverReferencias()
        {
            if (sistemaInvestigacion == null) sistemaInvestigacion = GetComponent<SistemaInvestigacion>() ?? FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
            if (sistemaInvestigacion == null) sistemaInvestigacion = gameObject.AddComponent<SistemaInvestigacion>();
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (gameHudController == null) gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
            if (mainMenuController == null) mainMenuController = FindAnyObjectByType<MainMenuController>(FindObjectsInactive.Include);

            if (_studioGameplayHudPanel == null)
            {
                Canvas c = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
                if (c != null)
                {
                    Transform hudTr = c.transform.Find("StudioGameplayHUDPanel");
                    if (hudTr != null) _studioGameplayHudPanel = hudTr.gameObject;
                }
            }
        }

        private void SuscribirEventos()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
            if (sistemaInvestigacion != null)
            {
                sistemaInvestigacion.OnInvestigacionActualizada -= HandleInvestigacionActualizada;
                sistemaInvestigacion.OnInvestigacionActualizada += HandleInvestigacionActualizada;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            AplicarTemaDock();
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private void HandleInvestigacionActualizada()
        {
            ActualizarVisibilidadYEstadoDock();
            if (_uiConstruida && _estaAbierto) RefrescarTodo();
        }

        private bool EstaEnGameplayActivo()
        {
            if (mainMenuController != null && mainMenuController.CurrentState != MainMenuController.MenuPanelState.StudioGameplayHUD)
                return false;
            if (_studioGameplayHudPanel != null)
                return _studioGameplayHudPanel.activeInHierarchy;
            return studioHudController != null && studioHudController.gameObject.activeInHierarchy;
        }

        // =====================================================================
        // BOTÓN CIRCULAR EN EL DOCK INFERIOR (MISMO ESTILO QUE EL RESTO DEL HUD)
        // =====================================================================

        private void AsegurarBotonDockInferior()
        {
            if (_btnDockRoot != null) return;
            ResolverReferencias();
            if (gameHudController == null) return;
            Transform dock = gameHudController.ContenedorDockInferior;
            Button refBtn = gameHudController.BotonDockReferencia;
            if (dock == null || refBtn == null) return;

            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }

            RectTransform refRt = refBtn.GetComponent<RectTransform>();
            Vector2 tamRef = refRt != null && refRt.sizeDelta.x > 16f ? refRt.sizeDelta : new Vector2(54f, 54f);

            _btnDockRoot = new GameObject("BotonDock_InvestigacionID", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            _btnDockRoot.transform.SetParent(dock, false);

            RectTransform rt = _btnDockRoot.GetComponent<RectTransform>();
            rt.sizeDelta = tamRef;
            LayoutElement le = _btnDockRoot.GetComponent<LayoutElement>();
            le.minWidth = tamRef.x;
            le.preferredWidth = tamRef.x;
            le.minHeight = tamRef.y;
            le.preferredHeight = tamRef.y;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;

            _imgDockFill = _btnDockRoot.GetComponent<Image>();
            Image refImg = refBtn.GetComponent<Image>();
            if (refImg != null && refImg.sprite != null)
            {
                _imgDockFill.sprite = refImg.sprite;
                _imgDockFill.type = refImg.type;
            }

            _btnDock = _btnDockRoot.GetComponent<Button>();
            _btnDock.transition = Selectable.Transition.ColorTint;
            _btnDock.onClick.AddListener(() => AbrirInterfazInvestigacion(_fuenteUI));

            // Borde sutil si el botón referencia tiene sprite circular
            GameObject ring = new GameObject("Ring", typeof(RectTransform), typeof(Image));
            ring.transform.SetParent(_btnDockRoot.transform, false);
            EstirarRect(ring.GetComponent<RectTransform>(), -1f, -1f, -1f, -1f);
            _imgDockRing = ring.GetComponent<Image>();
            if (refImg != null && refImg.sprite != null) _imgDockRing.sprite = refImg.sprite;
            _imgDockRing.raycastTarget = false;
            _imgDockRing.color = new Color(1f, 1f, 1f, 0.14f);

            _txtDockSimbolo = CrearTexto(_btnDockRoot.transform, "Simbolo", "I+D", 13.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_txtDockSimbolo.GetComponent<RectTransform>(), 2f, 2f, 2f, 2f);

            // Indicador punto verde/violeta cuando hay una investigación activa
            _badgeDockActivo = new GameObject("BadgeActivo", typeof(RectTransform), typeof(Image));
            _badgeDockActivo.transform.SetParent(_btnDockRoot.transform, false);
            RectTransform bRt = _badgeDockActivo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 1f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(1f, 1f);
            bRt.anchoredPosition = new Vector2(-2f, -2f);
            bRt.sizeDelta = new Vector2(12f, 12f);
            _imgBadgeDock = _badgeDockActivo.GetComponent<Image>();
            if (refImg != null && refImg.sprite != null) _imgBadgeDock.sprite = refImg.sprite;
            _imgBadgeDock.raycastTarget = false;
            _badgeDockActivo.SetActive(false);

            AplicarTemaDock();
        }

        private void ActualizarVisibilidadYEstadoDock()
        {
            if (_btnDockRoot == null) return;
            bool enGameplay = EstaEnGameplayActivo();
            if (_btnDockRoot.activeSelf != enGameplay) _btnDockRoot.SetActive(enGameplay);

            if (_badgeDockActivo != null && sistemaInvestigacion != null)
            {
                bool activa = sistemaInvestigacion.HayInvestigacionActiva;
                if (_badgeDockActivo.activeSelf != activa) _badgeDockActivo.SetActive(activa);
            }
        }

        private void AplicarTemaDock()
        {
            if (_btnDockRoot == null) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];

            Color fill = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 0.96f);
            if (_imgDockFill != null) _imgDockFill.color = fill;
            if (_txtDockSimbolo != null) _txtDockSimbolo.color = MenuThemeController.ObtenerTextoContrastado(fill);
            if (_imgDockRing != null) _imgDockRing.color = new Color(t.tertiary10Accent.r, t.tertiary10Accent.g, t.tertiary10Accent.b, 0.35f);
            if (_imgBadgeDock != null) _imgBadgeDock.color = new Color(0.55f, 0.36f, 0.96f, 1f);
        }

        // =====================================================================
        // APERTURA Y CIERRE DEL LABORATORIO I+D
        // =====================================================================

        public void AbrirInterfazInvestigacion(TMP_FontAsset fuenteReferencia = null, CategoriaInvestigacion? categoriaInicial = null)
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

            if (categoriaInicial.HasValue)
            {
                _categoriaActual = categoriaInicial.Value;
            }

            if (!_estaAbierto && timeControlManager != null)
            {
                _estabaPausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
                _velocidadAntes = timeControlManager.CurrentSpeedState;
                if (!_estabaPausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _mensajeFeedback = "";
            _feedbackEsError = false;
            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarTodo(resetScroll: true);
        }

        public void CerrarInterfazInvestigacion()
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

        private void OnClickIrAPlantas()
        {
            CerrarInterfazInvestigacion();
            if (gameHudController != null)
            {
                gameHudController.OnFloorsActionButtonClicked();
            }
        }

        private void OnClickIniciarProyecto(ProyectoInvestigacionCatalogo proyecto)
        {
            ResolverReferencias();
            if (sistemaInvestigacion.IniciarInvestigacion(proyecto, out string msg))
            {
                _mensajeFeedback = msg;
                _feedbackEsError = false;
            }
            else
            {
                _mensajeFeedback = msg;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        private void OnClickCancelarActiva()
        {
            ResolverReferencias();
            if (sistemaInvestigacion.CancelarInvestigacionActiva(out string msg))
            {
                _mensajeFeedback = msg;
                _feedbackEsError = false;
            }
            else
            {
                _mensajeFeedback = msg;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        // =====================================================================
        // CONSTRUCCIÓN DE PANTALLA COMPLETA (4 PESTAÑAS + GRID 2 COLUMNAS)
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaCompletaInvestigacionID", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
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

            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(_root.transform, false);
            EstirarRect(contenido.GetComponent<RectTransform>(), 26f, 18f, 26f, 16f);
            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. HEADER
            GameObject header = CrearFilaHorizontal(contenido.transform, "Header", 54f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            LayoutElement hIzqLe = hIzq.GetComponent<LayoutElement>();
            hIzqLe.flexibleWidth = 1f;
            hIzqLe.minHeight = 50f;
            hIzqLe.preferredHeight = 50f;
            hIzqLe.flexibleHeight = 0f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f;
            hv.childAlignment = TextAnchor.MiddleLeft;
            hv.childControlWidth = true;
            hv.childControlHeight = true;
            hv.childForceExpandWidth = true;
            hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "LABORATORIO I+D • INVESTIGACIÓN EN TIEMPO REAL (USD + EQUIPO)", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtMigas.gameObject, 15f);
            _txtTitulo = CrearTexto(hIzq.transform, "Titulo", "Investigación y Desarrollo", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitulo.gameObject, 30f);

            _txtResumenEquipo = CrearTexto(header.transform, "ResumenEquipo", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement resLe = _txtResumenEquipo.gameObject.AddComponent<LayoutElement>();
            resLe.preferredWidth = 420f;
            resLe.minHeight = 36f;
            resLe.preferredHeight = 36f;
            resLe.flexibleHeight = 0f;

            CrearBoton(header.transform, "BtnPlantas", "LABORATORIO 3D / PLANTAS", 195f, 38f, OnClickIrAPlantas,
                out _btnIrAPlantas, out _bgBtnIrAPlantas, out _txtBtnIrAPlantas);
            CrearBoton(header.transform, "BtnCerrar", "VOLVER (ESC)", 135f, 38f, CerrarInterfazInvestigacion,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            // 2. BANNER DE INVESTIGACIÓN ACTIVA
            GameObject banner = new GameObject("BannerActiva", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            banner.transform.SetParent(contenido.transform, false);
            FijarAlto(banner, 72f);
            _bgBannerActiva = banner.GetComponent<Image>();

            GameObject bFranja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            bFranja.transform.SetParent(banner.transform, false);
            RectTransform bfRt = bFranja.GetComponent<RectTransform>();
            bfRt.anchorMin = new Vector2(0f, 0f); bfRt.anchorMax = new Vector2(0f, 1f);
            bfRt.pivot = new Vector2(0f, 0.5f); bfRt.sizeDelta = new Vector2(5f, 0f);
            _franjaBannerActiva = bFranja.GetComponent<Image>();
            _franjaBannerActiva.raycastTarget = false;

            GameObject bRow = new GameObject("BannerRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bRow.transform.SetParent(banner.transform, false);
            EstirarRect(bRow.GetComponent<RectTransform>(), 16f, 10f, 14f, 10f);
            HorizontalLayoutGroup bHl = bRow.GetComponent<HorizontalLayoutGroup>();
            bHl.spacing = 14f;
            bHl.childAlignment = TextAnchor.MiddleLeft;
            bHl.childControlWidth = true;
            bHl.childControlHeight = true;
            bHl.childForceExpandWidth = false;
            bHl.childForceExpandHeight = false;

            GameObject bInfo = new GameObject("Info", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            bInfo.transform.SetParent(bRow.transform, false);
            LayoutElement biLe = bInfo.GetComponent<LayoutElement>();
            biLe.flexibleWidth = 1f; biLe.minHeight = 52f; biLe.preferredHeight = 52f; biLe.flexibleHeight = 0f;
            VerticalLayoutGroup bVl = bInfo.GetComponent<VerticalLayoutGroup>();
            bVl.spacing = 4f;
            bVl.childControlWidth = true;
            bVl.childControlHeight = true;
            bVl.childForceExpandHeight = false;

            _txtActivaTitulo = CrearTexto(bInfo.transform, "Tit", "Laboratorio libre — Elige un proyecto abajo", 14.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtActivaTitulo.gameObject, 20f);
            _txtActivaDetalle = CrearTexto(bInfo.transform, "Det", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(_txtActivaDetalle.gameObject, 16f);

            GameObject track = new GameObject("BarraTrack", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(bInfo.transform, false);
            FijarAlto(track, 8f);
            _bgBarraTrack = track.GetComponent<Image>();

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            _rtBarraFill = fill.GetComponent<RectTransform>();
            _rtBarraFill.anchorMin = Vector2.zero;
            _rtBarraFill.anchorMax = new Vector2(0f, 1f);
            _rtBarraFill.offsetMin = Vector2.zero;
            _rtBarraFill.offsetMax = Vector2.zero;
            _imgBarraFill = fill.GetComponent<Image>();

            CrearBoton(bRow.transform, "BtnCancelar", "CANCELAR (50% REEMB.)", 185f, 38f, OnClickCancelarActiva,
                out _btnCancelarActiva, out _bgBtnCancelarActiva, out _txtBtnCancelarActiva);

            // 3. 4 PESTAÑAS DE CATEGORÍA
            GameObject barraTabs = CrearFilaHorizontal(contenido.transform, "Barra4Tabs", 36f, 8f);
            string[] nombresTabs =
            {
                "1. CAPACIDADES DEL ESTUDIO",
                "2. DOBLAJE E IDIOMAS",
                "3. GÉNEROS Y TEMÁTICAS",
                "4. TECNOLOGÍA Y PRODUCCIÓN"
            };
            for (int i = 0; i < 4; i++)
            {
                CategoriaInvestigacion cap = (CategoriaInvestigacion)i;
                CrearBotonFlexible(barraTabs.transform, $"Tab_{cap}", nombresTabs[i], 36f, () =>
                {
                    _categoriaActual = cap;
                    _mensajeFeedback = "";
                    RefrescarTodo(resetScroll: true);
                }, out _btnsPestana[i], out _bgsPestana[i], out _txtsPestana[i]);
            }

            // 4. ÁREA PRINCIPAL MULTI-COLUMNA (PANELES COMPACTOS LADO A LADO CON SCROLL PROPIO)
            GameObject areaCols = new GameObject("AreaPanelesColumnas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            areaCols.transform.SetParent(contenido.transform, false);
            LayoutElement areaLe = areaCols.GetComponent<LayoutElement>();
            areaLe.minHeight = 260f;
            areaLe.preferredHeight = -1f;
            areaLe.flexibleHeight = 1f;

            HorizontalLayoutGroup colsHlg = areaCols.GetComponent<HorizontalLayoutGroup>();
            colsHlg.spacing = 10f;
            colsHlg.childAlignment = TextAnchor.UpperCenter;
            colsHlg.childControlWidth = true;
            colsHlg.childControlHeight = true;
            colsHlg.childForceExpandWidth = true;
            colsHlg.childForceExpandHeight = true;
            _contenedorColumnas = areaCols.GetComponent<RectTransform>();

            // 5. FEEDBACK FOOTER
            _txtFeedback = CrearTexto(contenido.transform, "Feedback", "", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtFeedback.gameObject, 20f);
        }

        private RectTransform CrearPanelColumnaScroll(string nombreCol, float pesoAncho)
        {
            GameObject panelCol = new GameObject($"Col_{nombreCol}", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            panelCol.transform.SetParent(_contenedorColumnas, false);
            LayoutElement colLe = panelCol.GetComponent<LayoutElement>();
            colLe.minWidth = 0f;
            colLe.preferredWidth = 0f;
            colLe.flexibleWidth = pesoAncho;
            colLe.flexibleHeight = 1f;

            Image bgCol = panelCol.GetComponent<Image>();
            _fondosPanelesColumna.Add(bgCol);

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(panelCol.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentVlg = content.GetComponent<VerticalLayoutGroup>();
            contentVlg.spacing = 6f;
            contentVlg.padding = new RectOffset(2, 2, 2, 8);
            contentVlg.childAlignment = TextAnchor.UpperCenter;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = panelCol.GetComponent<ScrollRect>();
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = contentRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 36f;
            sr.movementType = ScrollRect.MovementType.Clamped;
            _scrollsColumnas.Add(sr);

            return contentRt;
        }

        private TarjetaProyectoInvUI CrearTarjetaProyecto(Transform parent, ProyectoInvestigacionCatalogo p, bool modoCompacto)
        {
            var ui = new TarjetaProyectoInvUI
            {
                yaDesbloqueado = p.yaDesbloqueado,
                bloqueadoPorAno = p.bloqueadoPorAno,
                enCurso = p.enCursoActual
            };

            float altoCard = modoCompacto ? 78f : 80f;
            GameObject card = new GameObject($"Card_{p.idProyecto}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cardLe = card.GetComponent<LayoutElement>();
            cardLe.minWidth = 0f;
            cardLe.preferredWidth = 0f;
            cardLe.flexibleWidth = 1f;
            cardLe.minHeight = altoCard;
            cardLe.preferredHeight = altoCard;
            cardLe.flexibleHeight = 0f;
            ui.fondo = card.GetComponent<Image>();

            GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fr = franja.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(3.5f, 0f);
            ui.franja = franja.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 10f, 5f, 8f, 5f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 2f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            GameObject top = CrearFilaHorizontal(inner.transform, "Top", 18f, 6f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", p.titulo, modoCompacto ? 11.5f : 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.enableAutoSizing = true;
            ui.txtTitulo.fontSizeMin = 9f;
            ui.txtTitulo.fontSizeMax = modoCompacto ? 11.5f : 12f;
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            ui.txtSubtitulo = CrearTexto(top.transform, "Sub", p.subtitulo, 9f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtSubtitulo.enableAutoSizing = true;
            ui.txtSubtitulo.fontSizeMin = 7.5f;
            ui.txtSubtitulo.fontSizeMax = 9.5f;
            LayoutElement subLe = ui.txtSubtitulo.gameObject.AddComponent<LayoutElement>();
            subLe.preferredWidth = modoCompacto ? 96f : 125f;
            subLe.minWidth = 64f;

            ui.txtDesc = CrearTexto(inner.transform, "Desc", p.descripcion, 9.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            ui.txtDesc.textWrappingMode = TextWrappingModes.Normal;
            ui.txtDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement dLe = ui.txtDesc.gameObject.AddComponent<LayoutElement>();
            dLe.minHeight = 20f; dLe.preferredHeight = 22f; dLe.flexibleHeight = 0f;

            GameObject bot = CrearFilaHorizontal(inner.transform, "Bot", 23f, 6f);
            long costoEf = sistemaInvestigacion.CalcularCostoEfectivoUSD(p.costoBaseUSD);
            int semEst = sistemaInvestigacion.CalcularSemanasEstimadas(p.semanasBase);

            string textoMeta = p.yaDesbloqueado
                ? "Disponible"
                : (p.bloqueadoPorAno
                    ? $"Año {p.anoMinimo} • ${costoEf:N0}"
                    : $"${costoEf:N0} • ~{semEst}s");
            ui.txtCostoTiempo = CrearTexto(bot.transform, "Meta", textoMeta, 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtCostoTiempo.enableAutoSizing = true;
            ui.txtCostoTiempo.fontSizeMin = 8.5f;
            ui.txtCostoTiempo.fontSizeMax = 11f;
            ui.txtCostoTiempo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            ProyectoInvestigacionCatalogo capP = p;
            string etiquetaBtn;
            bool interactable;
            if (p.yaDesbloqueado)
            {
                etiquetaBtn = "INVESTIGADO ✓";
                interactable = false;
            }
            else if (p.enCursoActual)
            {
                int pct = sistemaInvestigacion.HayInvestigacionActiva ? sistemaInvestigacion.InvestigacionActual.PorcentajeEntero : 0;
                etiquetaBtn = $"EN CURSO ({pct}%)";
                interactable = false;
            }
            else if (p.bloqueadoPorAno)
            {
                etiquetaBtn = $"AÑO {p.anoMinimo}";
                interactable = false;
            }
            else
            {
                etiquetaBtn = sistemaInvestigacion.HayInvestigacionActiva ? "OCUPADO" : "INVESTIGAR";
                interactable = !sistemaInvestigacion.HayInvestigacionActiva;
            }

            CrearBoton(bot.transform, "BtnAcc", etiquetaBtn, modoCompacto ? 96f : 112f, 22f, () => OnClickIniciarProyecto(capP),
                out ui.btnAccion, out ui.bgBtnAccion, out ui.txtBtnAccion);
            ui.txtBtnAccion.fontSize = 9.5f;
            ui.txtBtnAccion.enableAutoSizing = true;
            ui.txtBtnAccion.fontSizeMin = 8f;
            ui.txtBtnAccion.fontSizeMax = 10f;
            ui.btnAccion.interactable = interactable;

            return ui;
        }

        // =====================================================================
        // AGRUPACIÓN Y ORDENAMIENTO POR BLOQUES TEMÁTICOS (ESTILO MECÁNICAS)
        // =====================================================================

        private struct DefinicionBloqueInv
        {
            public string titulo;
            public int indiceColumna;       // En qué panel vertical (0 = izq, 1 = centro/der, 2 = der) va este bloque
            public int tarjetasPorFila;     // 1 o 2 tarjetas compactas por fila dentro de su panel
            public Func<ProyectoInvestigacionCatalogo, bool> predicado;
        }

        private static DefinicionBloqueInv[] ObtenerBloquesParaCategoria(CategoriaInvestigacion categoria, out float[] pesosColumnas)
        {
            switch (categoria)
            {
                case CategoriaInvestigacion.CapacidadesEstudio:
                    pesosColumnas = new[] { 1f, 1f };
                    return new[]
                    {
                        new DefinicionBloqueInv
                        {
                            titulo = "EXPANSIÓN DE CATÁLOGO Y FRANQUICIAS",
                            indiceColumna = 0,
                            tarjetasPorFila = 2,
                            predicado = p =>
                                string.Equals(p.claveObjetivo, SistemaInvestigacion.CapPorts, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(p.claveObjetivo, SistemaInvestigacion.CapSecuelas, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(p.claveObjetivo, SistemaInvestigacion.CapRemakes, StringComparison.OrdinalIgnoreCase)
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "INGENIERÍA Y OPERACIONES EN VIVO",
                            indiceColumna = 1,
                            tarjetasPorFila = 2,
                            predicado = p =>
                                string.Equals(p.claveObjetivo, SistemaInvestigacion.CapMotorPropio, StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(p.claveObjetivo, SistemaInvestigacion.CapGaaS, StringComparison.OrdinalIgnoreCase)
                        }
                    };

                case CategoriaInvestigacion.DoblajeYLocalizacion:
                    pesosColumnas = new[] { 1f, 1f };
                    return new[]
                    {
                        new DefinicionBloqueInv
                        {
                            titulo = "IDIOMAS DE DOBLAJE Y LOCALIZACIÓN",
                            indiceColumna = 0,
                            tarjetasPorFila = 2,
                            predicado = p => p.tipoObjetivo == TipoObjetivoInvestigacion.IdiomaDoblaje
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "ESTUDIOS DE DOBLAJE PROFESIONAL",
                            indiceColumna = 1,
                            tarjetasPorFila = 2,
                            predicado = p => p.tipoObjetivo == TipoObjetivoInvestigacion.EstudioDoblaje
                        }
                    };

                case CategoriaInvestigacion.GenerosYTematicas:
                    pesosColumnas = new[] { 1f, 1f };
                    return new[]
                    {
                        new DefinicionBloqueInv
                        {
                            titulo = "GÉNEROS DE VIDEOJUEGOS",
                            indiceColumna = 0,
                            tarjetasPorFila = 2,
                            predicado = p => p.tipoObjetivo == TipoObjetivoInvestigacion.Genero
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "TEMÁTICAS Y AMBIENTACIONES",
                            indiceColumna = 1,
                            tarjetasPorFila = 2,
                            predicado = p => p.tipoObjetivo == TipoObjetivoInvestigacion.Tematica
                        }
                    };

                case CategoriaInvestigacion.TecnologiasProduccion:
                default:
                    // 3 paneles lado a lado: Izq (Gráficos en 2 mini-cols), Centro (Audio + Música), Der (QA + Mundo)
                    pesosColumnas = new[] { 1.35f, 1f, 1f };
                    return new[]
                    {
                        new DefinicionBloqueInv
                        {
                            titulo = "TECNOLOGÍAS GRÁFICAS",
                            indiceColumna = 0,
                            tarjetasPorFila = 2,
                            predicado = p => p.tipoObjetivo == TipoObjetivoInvestigacion.TecnologiaGrafica
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "AUDIO Y EFECTOS SONOROS (SFX)",
                            indiceColumna = 1,
                            tarjetasPorFila = 1,
                            predicado = p =>
                                p.tipoObjetivo == TipoObjetivoInvestigacion.TecnologiaAudio ||
                                p.tipoObjetivo == TipoObjetivoInvestigacion.SFXAudio
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "MÚSICA Y BANDA SONORA (OST)",
                            indiceColumna = 1,
                            tarjetasPorFila = 1,
                            predicado = p =>
                                p.tipoObjetivo == TipoObjetivoInvestigacion.ComposicionMusical ||
                                p.tipoObjetivo == TipoObjetivoInvestigacion.TramoPistasOST
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "CALIDAD TÉCNICA, QA Y RENDIMIENTO",
                            indiceColumna = 2,
                            tarjetasPorFila = 1,
                            predicado = p =>
                                p.tipoObjetivo == TipoObjetivoInvestigacion.ResolucionQA ||
                                p.tipoObjetivo == TipoObjetivoInvestigacion.FPSQA ||
                                p.tipoObjetivo == TipoObjetivoInvestigacion.SwitchTecnicoQA
                        },
                        new DefinicionBloqueInv
                        {
                            titulo = "MUNDO, MAPAS Y REJUGABILIDAD",
                            indiceColumna = 2,
                            tarjetasPorFila = 1,
                            predicado = p =>
                                p.tipoObjetivo == TipoObjetivoInvestigacion.EstructuraMapaMundo ||
                                p.tipoObjetivo == TipoObjetivoInvestigacion.SwitchMundo
                        }
                    };
            }
        }

        private static void OrdenarItemsDentroDeBloque(List<ProyectoInvestigacionCatalogo> items)
        {
            items.Sort((a, b) =>
            {
                // 1. En curso -> 2. Disponibles ahora -> 3. Próximos por año -> 4. Ya investigados
                int prioA = a.enCursoActual ? 0 : (!a.yaDesbloqueado && !a.bloqueadoPorAno ? 1 : (a.bloqueadoPorAno ? 2 : 3));
                int prioB = b.enCursoActual ? 0 : (!b.yaDesbloqueado && !b.bloqueadoPorAno ? 1 : (b.bloqueadoPorAno ? 2 : 3));
                int cmp = prioA.CompareTo(prioB);
                if (cmp != 0) return cmp;
                if (a.anoMinimo != b.anoMinimo) return a.anoMinimo.CompareTo(b.anoMinimo);
                if (a.costoBaseUSD != b.costoBaseUSD) return a.costoBaseUSD.CompareTo(b.costoBaseUSD);
                return string.Compare(a.titulo, b.titulo, StringComparison.OrdinalIgnoreCase);
            });
        }

        private void ConstruirBloqueInvestigacion(Transform contenedorCol, string tituloBloque, List<ProyectoInvestigacionCatalogo> items, int tarjetasPorFila)
        {
            if (contenedorCol == null || items == null || items.Count == 0) return;

            int colsFila = Mathf.Clamp(tarjetasPorFila, 1, 2);
            bool modoCompacto = colsFila >= 2;

            int investigados = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].yaDesbloqueado) investigados++;
            }

            // Cabecera compacta del bloque
            GameObject headerObj = new GameObject($"Bloque_{tituloBloque}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(contenedorCol, false);
            LayoutElement hLe = headerObj.GetComponent<LayoutElement>();
            hLe.minHeight = 26f;
            hLe.preferredHeight = 26f;
            hLe.flexibleHeight = 0f;
            Image headerBg = headerObj.GetComponent<Image>();
            headerBg.raycastTarget = false;

            HorizontalLayoutGroup hHlg = headerObj.GetComponent<HorizontalLayoutGroup>();
            hHlg.padding = new RectOffset(0, 8, 0, 0);
            hHlg.spacing = 8f;
            hHlg.childAlignment = TextAnchor.MiddleLeft;
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;
            hHlg.childForceExpandWidth = false;
            hHlg.childForceExpandHeight = true;

            GameObject stripObj = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stripObj.transform.SetParent(headerObj.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 3.5f;
            Image franjaImg = stripObj.GetComponent<Image>();
            franjaImg.raycastTarget = false;

            TextMeshProUGUI lblTit = CrearTexto(headerObj.transform, "TituloBloque", tituloBloque, 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            lblTit.enableAutoSizing = true;
            lblTit.fontSizeMin = 8.5f;
            lblTit.fontSizeMax = 10.5f;
            lblTit.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI lblCnt = CrearTexto(headerObj.transform, "ContadorBloque",
                $"{investigados} / {items.Count}", 9.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            LayoutElement cntLe = lblCnt.gameObject.AddComponent<LayoutElement>();
            cntLe.preferredWidth = 58f;

            _cabecerasBloques.Add(new CabeceraBloqueInvUI
            {
                fondoBarra = headerBg,
                franjaIzq = franjaImg,
                txtTitulo = lblTit,
                txtContador = lblCnt
            });

            if (colsFila == 1)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    _tarjetas.Add(CrearTarjetaProyecto(contenedorCol, items[i], false));
                }
            }
            else
            {
                // 2 tarjetas compactas por fila dentro del panel de columna
                for (int i = 0; i < items.Count; i += 2)
                {
                    GameObject row = new GameObject($"Fila_{tituloBloque}_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                    row.transform.SetParent(contenedorCol, false);
                    row.GetComponent<LayoutElement>().flexibleHeight = 0f;
                    HorizontalLayoutGroup rowHlg = row.GetComponent<HorizontalLayoutGroup>();
                    rowHlg.spacing = 6f;
                    rowHlg.childAlignment = TextAnchor.UpperCenter;
                    rowHlg.childControlWidth = true;
                    rowHlg.childControlHeight = true;
                    rowHlg.childForceExpandWidth = true;
                    rowHlg.childForceExpandHeight = false;

                    _tarjetas.Add(CrearTarjetaProyecto(row.transform, items[i], modoCompacto));

                    if (i + 1 < items.Count)
                    {
                        _tarjetas.Add(CrearTarjetaProyecto(row.transform, items[i + 1], modoCompacto));
                    }
                    else
                    {
                        GameObject spacer = new GameObject("EspaciadorColDer", typeof(RectTransform), typeof(LayoutElement));
                        spacer.transform.SetParent(row.transform, false);
                        LayoutElement spLe = spacer.GetComponent<LayoutElement>();
                        spLe.minWidth = 0f;
                        spLe.preferredWidth = 0f;
                        spLe.flexibleWidth = 1f;
                        spLe.minHeight = 78f;
                        spLe.preferredHeight = 78f;
                        spLe.flexibleHeight = 0f;
                    }
                }
            }
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo(bool resetScroll = false)
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            sistemaInvestigacion.ObtenerMultiplicadorVelocidadActual(out string descEquipo);
            _txtResumenEquipo.text = $"${usd:N0} USD  •  {descEquipo}";

            // Banner de investigación activa
            if (sistemaInvestigacion.HayInvestigacionActiva)
            {
                InvestigacionEnCurso act = sistemaInvestigacion.InvestigacionActual;
                float vel = sistemaInvestigacion.ObtenerMultiplicadorVelocidadActual(out _);
                int diasRest = Mathf.Max(1, Mathf.CeilToInt((act.diasRequeridos - act.diasAcumulados) / Mathf.Max(0.45f, vel)));
                _txtActivaTitulo.text = $"EN INVESTIGACIÓN: {act.titulo}  ({act.PorcentajeEntero}%)";
                _txtActivaDetalle.text = $"Restante estimado: ~{diasRest} día{(diasRest == 1 ? "" : "s")}  •  Inversión: ${act.costoPagadoUSD:N0} USD  •  {descEquipo}";
                _rtBarraFill.anchorMax = new Vector2(act.Progreso01, 1f);
                _btnCancelarActiva.gameObject.SetActive(true);
            }
            else
            {
                string extraBeca = sistemaInvestigacion.BecaAceleracionPendiente01 > 0.01f
                    ? $"  •  Beca I+D lista: +{sistemaInvestigacion.BecaAceleracionPendiente01 * 100f:0}% avance inicial"
                    : "";
                _txtActivaTitulo.text = "Laboratorio I+D disponible — Elige un proyecto para comenzar";
                _txtActivaDetalle.text = $"El CEO puede investigar desde el Día 1. Contrata Investigadores en Plantas para multiplicar la velocidad.{extraBeca}";
                _rtBarraFill.anchorMax = new Vector2(0f, 1f);
                _btnCancelarActiva.gameObject.SetActive(false);
            }

            // Reconstruir paneles lado a lado de la categoría activa (conservando scroll si no se pide reset)
            float[] scrollPrevio = new float[_scrollsColumnas.Count];
            for (int s = 0; s < _scrollsColumnas.Count; s++)
            {
                scrollPrevio[s] = _scrollsColumnas[s] != null ? _scrollsColumnas[s].verticalNormalizedPosition : 1f;
            }

            for (int i = _contenedorColumnas.childCount - 1; i >= 0; i--)
            {
                Destroy(_contenedorColumnas.GetChild(i).gameObject);
            }
            _fondosPanelesColumna.Clear();
            _scrollsColumnas.Clear();
            _cabecerasBloques.Clear();
            _tarjetas.Clear();

            List<ProyectoInvestigacionCatalogo> items = sistemaInvestigacion.ObtenerCatalogoPorCategoria(_categoriaActual);
            DefinicionBloqueInv[] bloques = ObtenerBloquesParaCategoria(_categoriaActual, out float[] pesosColumnas);

            RectTransform[] contenedoresCols = new RectTransform[pesosColumnas.Length];
            for (int c = 0; c < pesosColumnas.Length; c++)
            {
                contenedoresCols[c] = CrearPanelColumnaScroll($"{_categoriaActual}_{c}", pesosColumnas[c]);
            }

            var asignados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int b = 0; b < bloques.Length; b++)
            {
                var grupo = new List<ProyectoInvestigacionCatalogo>();
                for (int i = 0; i < items.Count; i++)
                {
                    if (asignados.Contains(items[i].idProyecto)) continue;
                    if (bloques[b].predicado(items[i]))
                    {
                        grupo.Add(items[i]);
                        asignados.Add(items[i].idProyecto);
                    }
                }

                if (grupo.Count > 0)
                {
                    OrdenarItemsDentroDeBloque(grupo);
                    int colIdx = Mathf.Clamp(bloques[b].indiceColumna, 0, contenedoresCols.Length - 1);
                    ConstruirBloqueInvestigacion(contenedoresCols[colIdx], bloques[b].titulo, grupo, bloques[b].tarjetasPorFila);
                }
            }

            // Bloque de respaldo si existiera algún proyecto nuevo sin clasificar
            var resto = new List<ProyectoInvestigacionCatalogo>();
            for (int i = 0; i < items.Count; i++)
            {
                if (!asignados.Contains(items[i].idProyecto)) resto.Add(items[i]);
            }
            if (resto.Count > 0)
            {
                OrdenarItemsDentroDeBloque(resto);
                ConstruirBloqueInvestigacion(contenedoresCols[contenedoresCols.Length - 1], "OTRAS INVESTIGACIONES", resto, 1);
            }

            Canvas.ForceUpdateCanvases();
            for (int c = 0; c < contenedoresCols.Length; c++)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contenedoresCols[c]);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorColumnas);

            for (int s = 0; s < _scrollsColumnas.Count; s++)
            {
                if (_scrollsColumnas[s] == null) continue;
                _scrollsColumnas[s].verticalNormalizedPosition = (!resetScroll && s < scrollPrevio.Length)
                    ? scrollPrevio[s]
                    : 1f;
            }

            _txtFeedback.text = _mensajeFeedback;
            AplicarTemaVisual();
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
            Color violetaLab = new Color(0.55f, 0.36f, 0.96f, 1f);

            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondoOpaco);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surfOpaca);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(cardOpaca);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acento);
            Color txtMuted = t.textOnSecondary30Muted;

            _fondoPantalla.color = fondoOpaco;
            _franjaTop.color = violetaLab;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtResumenEquipo.color = p.moneyGoldAccentColor;

            _bgBtnIrAPlantas.color = acento;
            _txtBtnIrAPlantas.color = txtAcento;
            _bgBtnCerrar.color = cardOpaca;
            _txtBtnCerrar.color = txtCard;

            _bgBannerActiva.color = surfOpaca;
            _franjaBannerActiva.color = sistemaInvestigacion.HayInvestigacionActiva ? violetaLab : PotenciaGraficaHardware.ColorVerde;
            _txtActivaTitulo.color = txtSurf;
            _txtActivaDetalle.color = txtMuted;
            _bgBarraTrack.color = cardOpaca;
            _imgBarraFill.color = violetaLab;
            _bgBtnCancelarActiva.color = PotenciaGraficaHardware.ColorRojo;
            _txtBtnCancelarActiva.color = MenuThemeController.ObtenerTextoContrastado(PotenciaGraficaHardware.ColorRojo);

            for (int i = 0; i < 4; i++)
            {
                bool act = (CategoriaInvestigacion)i == _categoriaActual;
                _bgsPestana[i].color = act ? acento : surfOpaca;
                _txtsPestana[i].color = act ? txtAcento : txtSurf;
            }

            for (int i = 0; i < _fondosPanelesColumna.Count; i++)
            {
                if (_fondosPanelesColumna[i] != null) _fondosPanelesColumna[i].color = surfOpaca;
            }

            Color bgBarraBloque = Color.Lerp(fondoOpaco, cardOpaca, 0.55f);
            Color txtBarraBloque = MenuThemeController.ObtenerTextoContrastado(bgBarraBloque);
            for (int i = 0; i < _cabecerasBloques.Count; i++)
            {
                CabeceraBloqueInvUI cab = _cabecerasBloques[i];
                if (cab.fondoBarra != null) cab.fondoBarra.color = bgBarraBloque;
                if (cab.franjaIzq != null) cab.franjaIzq.color = acento;
                if (cab.txtTitulo != null) cab.txtTitulo.color = txtBarraBloque;
                if (cab.txtContador != null) cab.txtContador.color = acento;
            }

            for (int i = 0; i < _tarjetas.Count; i++)
            {
                TarjetaProyectoInvUI c = _tarjetas[i];
                if (c.yaDesbloqueado)
                {
                    c.fondo.color = Color.Lerp(cardOpaca, PotenciaGraficaHardware.ColorVerde, 0.14f);
                    c.franja.color = PotenciaGraficaHardware.ColorVerde;
                    c.bgBtnAccion.color = PotenciaGraficaHardware.ColorVerde;
                }
                else if (c.enCurso)
                {
                    c.fondo.color = Color.Lerp(cardOpaca, violetaLab, 0.22f);
                    c.franja.color = violetaLab;
                    c.bgBtnAccion.color = violetaLab;
                }
                else if (c.bloqueadoPorAno)
                {
                    c.fondo.color = new Color(fondoOpaco.r, fondoOpaco.g, fondoOpaco.b, 0.92f);
                    c.franja.color = new Color(0.5f, 0.5f, 0.5f, 0.4f);
                    c.bgBtnAccion.color = surfOpaca;
                }
                else
                {
                    c.fondo.color = cardOpaca;
                    c.franja.color = acento;
                    c.bgBtnAccion.color = c.btnAccion.interactable ? acento : surfOpaca;
                }

                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtSubtitulo.color = acento;
                c.txtDesc.color = txtMuted;
                c.txtCostoTiempo.color = c.yaDesbloqueado ? PotenciaGraficaHardware.ColorVerde : p.moneyGoldAccentColor;
                c.txtBtnAccion.color = MenuThemeController.ObtenerTextoContrastado(c.bgBtnAccion.color);
            }

            _txtFeedback.color = _feedbackEsError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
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

        private static void FijarAlto(GameObject go, float alto)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
        }

        private static GameObject CrearFilaHorizontal(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;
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
            le.preferredWidth = ancho;
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 2f, 8f, 2f);
        }

        private void CrearBotonFlexible(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 2f, 8f, 2f);
        }
    }
}
