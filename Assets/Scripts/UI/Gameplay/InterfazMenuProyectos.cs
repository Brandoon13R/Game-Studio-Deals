using System;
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
    /// Paso 0: Menú de Proyectos.
    /// Modal con 4 tarjetas grandes (2x2) para elegir el tipo de proyecto al pulsar '+':
    /// - Nuevo Juego / Nueva IP (abre el Paso 1: Temáticas)
    /// - Secuela / Continuación de Saga (próximamente, sin navegación)
    /// - Remake (próximamente, sin navegación)
    /// - Actualizar Juego / Contenido en Vivo (próximamente, sin navegación)
    /// </summary>
    public class InterfazMenuProyectos : MonoBehaviour
    {
        private class TarjetaProyectoUI
        {
            public bool habilitada;
            public Button boton;
            public Image fondoTarjeta;
            public Image franjaLateral;
            public Image fondoBadge;
            public TextMeshProUGUI textoBadge;
            public TextMeshProUGUI textoTitulo;
            public TextMeshProUGUI textoDescripcion;
            public TextMeshProUGUI textoAccionInferior;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private InterfazMotoresGraficos interfazMotoresGraficos;
        [SerializeField] private InterfazPortJuego interfazPortJuego;
        [SerializeField] private InterfazSelectorSagaRemake interfazSelectorSagaRemake;
        [SerializeField] private InterfazActualizarJuegos interfazActualizarJuegos;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;
        private Image _lineaDivisoriaFooter;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private TextMeshProUGUI _notaFooterText;

        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;
        private Button _btnGestionarMotor;
        private Image _bgBtnGestionarMotor;
        private TextMeshProUGUI _txtBtnGestionarMotor;
        private Button _btnLaboratorioID;
        private Image _bgBtnLaboratorioID;
        private TextMeshProUGUI _txtBtnLaboratorioID;

        private readonly TarjetaProyectoUI[] _tarjetas = new TarjetaProyectoUI[5];

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;

        public bool EstaAbierto => _estaAbierto;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void Update()
        {
            if (!_estaAbierto) return;

            bool escapePressed = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) escapePressed = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) escapePressed = true;
#endif
            if (escapePressed)
            {
                CerrarMenuProyectos();
            }
        }

        private void ResolverReferencias()
        {
            if (tematicasJuegos == null) tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (interfazMotoresGraficos == null) interfazMotoresGraficos = GetComponent<InterfazMotoresGraficos>() ?? FindAnyObjectByType<InterfazMotoresGraficos>(FindObjectsInactive.Include);
            if (interfazPortJuego == null) interfazPortJuego = GetComponent<InterfazPortJuego>() ?? FindAnyObjectByType<InterfazPortJuego>(FindObjectsInactive.Include);
            if (interfazSelectorSagaRemake == null) interfazSelectorSagaRemake = GetComponent<InterfazSelectorSagaRemake>() ?? FindAnyObjectByType<InterfazSelectorSagaRemake>(FindObjectsInactive.Include);
            if (interfazActualizarJuegos == null) interfazActualizarJuegos = GetComponent<InterfazActualizarJuegos>() ?? FindAnyObjectByType<InterfazActualizarJuegos>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (gameHudController == null) gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
        }

        public void AbrirMenuProyectos(TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();

            if (fuenteReferencia != null)
            {
                _fuenteUI = fuenteReferencia;
            }
            else if (_fuenteUI == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null) _fuenteUI = cualquierTmp.font;
            }

            if (!_uiConstruida)
            {
                ConstruirInterfazCompleta();
                _uiConstruida = true;
            }

            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            ActualizarEstadoTarjetasCapacidades();
            AplicarTemaVisual();
        }

        private void ActualizarEstadoTarjetasCapacidades()
        {
            if (_tarjetas == null) return;

            if (_tarjetas.Length > 1 && _tarjetas[1] != null)
            {
                bool portsInvestigados = SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapPorts);
                _tarjetas[1].textoBadge.text = portsInvestigados ? "DISPONIBLE" : "REQUIERE I+D";
                _tarjetas[1].textoAccionInferior.text = portsInvestigados ? "ELEGIR JUEGO  →" : "INVESTIGAR EN I+D  →";
            }

            if (_tarjetas.Length > 2 && _tarjetas[2] != null)
            {
                bool secInvestigadas = SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapSecuelas);
                _tarjetas[2].textoBadge.text = secInvestigadas ? "DISPONIBLE" : "REQUIERE I+D";
                _tarjetas[2].textoAccionInferior.text = secInvestigadas ? "ELEGIR SAGA  →" : "INVESTIGAR EN I+D  →";
            }

            if (_tarjetas.Length > 3 && _tarjetas[3] != null)
            {
                bool remInvestigados = SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapRemakes);
                _tarjetas[3].textoBadge.text = remInvestigados ? "DISPONIBLE" : "REQUIERE I+D";
                _tarjetas[3].textoAccionInferior.text = remInvestigados ? "ELEGIR CLÁSICO  →" : "INVESTIGAR EN I+D  →";
            }
        }

        public void CerrarMenuProyectos()
        {
            _estaAbierto = false;
            if (_modalCanvasGroup != null)
            {
                _modalCanvasGroup.alpha = 0f;
                _modalCanvasGroup.interactable = false;
                _modalCanvasGroup.blocksRaycasts = false;
            }

            if (_modalRoot != null)
            {
                _modalRoot.SetActive(false);
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            AplicarTemaVisual();
        }

        private void OnNuevoJuegoSeleccionado()
        {
            ResolverReferencias();
            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (vj != null)
            {
                vj.IniciarNuevoProyecto(TipoProyectoHype.NuevaIP);
            }
            CerrarMenuProyectos();

            if (interfazMotoresGraficos == null)
            {
                interfazMotoresGraficos = gameObject.AddComponent<InterfazMotoresGraficos>();
            }

            if (interfazMotoresGraficos != null)
            {
                interfazMotoresGraficos.AbrirParaNuevoProyecto(() =>
                {
                    if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
                    {
                        tematicasJuegos.AbrirSelectorTematicas();
                    }
                    else if (gameHudController != null)
                    {
                        gameHudController.OpenFeatureModal("Nuevo Juego", "Configura el título, género, plataforma objetivo, motor gráfico y presupuesto de desarrollo para iniciar un nuevo proyecto.");
                    }
                }, _fuenteUI);
                return;
            }

            if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
            {
                tematicasJuegos.AbrirSelectorTematicas();
                return;
            }

            if (gameHudController != null)
            {
                gameHudController.OpenFeatureModal("Nuevo Juego", "Configura el título, género, plataforma objetivo, motor gráfico y presupuesto de desarrollo para iniciar un nuevo proyecto.");
            }
        }

        private void OnGestionarMotorSeleccionado()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (interfazMotoresGraficos == null)
            {
                interfazMotoresGraficos = gameObject.AddComponent<InterfazMotoresGraficos>();
            }
            if (interfazMotoresGraficos != null)
            {
                interfazMotoresGraficos.AbrirGestionMotorPropio(_fuenteUI);
            }
        }

        private void OnPortearJuegoSeleccionado()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (!SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapPorts))
            {
                OnAbrirLaboratorioIDSeleccionado(CategoriaInvestigacion.CapacidadesEstudio);
                return;
            }
            if (interfazPortJuego == null)
            {
                interfazPortJuego = gameObject.AddComponent<InterfazPortJuego>();
            }
            if (interfazPortJuego != null)
            {
                interfazPortJuego.AbrirInterfazPorts(_fuenteUI);
            }
        }

        private void OnSecuelaSeleccionada()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (!SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapSecuelas))
            {
                OnAbrirLaboratorioIDSeleccionado(CategoriaInvestigacion.CapacidadesEstudio);
                return;
            }
            if (interfazSelectorSagaRemake == null)
            {
                interfazSelectorSagaRemake = gameObject.AddComponent<InterfazSelectorSagaRemake>();
            }
            if (interfazSelectorSagaRemake != null)
            {
                interfazSelectorSagaRemake.AbrirSelector(ModoSelectorSaga.Secuela, _fuenteUI);
            }
        }

        private void OnRemakeSeleccionado()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (!SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapRemakes))
            {
                OnAbrirLaboratorioIDSeleccionado(CategoriaInvestigacion.CapacidadesEstudio);
                return;
            }
            if (interfazSelectorSagaRemake == null)
            {
                interfazSelectorSagaRemake = gameObject.AddComponent<InterfazSelectorSagaRemake>();
            }
            if (interfazSelectorSagaRemake != null)
            {
                interfazSelectorSagaRemake.AbrirSelector(ModoSelectorSaga.Remake, _fuenteUI);
            }
        }

        private void OnActualizarJuegosSeleccionado()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (interfazActualizarJuegos == null)
            {
                interfazActualizarJuegos = gameObject.AddComponent<InterfazActualizarJuegos>();
            }
            if (interfazActualizarJuegos != null)
            {
                interfazActualizarJuegos.AbrirActualizarJuegos(_fuenteUI);
            }
        }

        private void OnAbrirLaboratorioIDSeleccionado(CategoriaInvestigacion? categoria = null)
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            InterfazInvestigacion lab = GetComponent<InterfazInvestigacion>() ?? FindAnyObjectByType<InterfazInvestigacion>(FindObjectsInactive.Include);
            if (lab == null) lab = gameObject.AddComponent<InterfazInvestigacion>();
            lab.AbrirInterfazInvestigacion(_fuenteUI, categoria);
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL (PASO 0 - 4 TARJETAS 2x2)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvasPadre = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raizCanvas = canvasPadre != null ? canvasPadre.transform : transform;

            _modalRoot = new GameObject("PanelMenuProyectos_Paso0", typeof(RectTransform), typeof(CanvasGroup));
            _modalRoot.transform.SetParent(raizCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();

            // Velo de fondo (cerrar al pulsar fuera)
            GameObject veloObj = new GameObject("VeloFondo", typeof(RectTransform), typeof(Image), typeof(Button));
            veloObj.transform.SetParent(_modalRoot.transform, false);
            EstirarRect(veloObj.GetComponent<RectTransform>());
            _veloFondoImage = veloObj.GetComponent<Image>();
            Button btnVelo = veloObj.GetComponent<Button>();
            btnVelo.transition = Selectable.Transition.None;
            btnVelo.onClick.AddListener(CerrarMenuProyectos);

            // Panel a pantalla completa (responsivo para PC y dispositivos móviles)
            GameObject panelObj = new GameObject("PanelModal", typeof(RectTransform), typeof(Image));
            panelObj.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRt = panelObj.GetComponent<RectTransform>();
            EstirarRect(panelRt);
            _panelPrincipalImage = panelObj.GetComponent<Image>();

            // Franja superior de acento
            GameObject stripObj = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            stripObj.transform.SetParent(panelObj.transform, false);
            RectTransform stripRt = stripObj.GetComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0f, 1f);
            stripRt.anchorMax = new Vector2(1f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.sizeDelta = new Vector2(0f, 4f);
            stripRt.anchoredPosition = Vector2.zero;
            _franjaSuperiorImage = stripObj.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Contenedor interior con padding uniforme
            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(panelObj.transform, false);
            EstirarRect(contenido.GetComponent<RectTransform>(), 28f, 20f, 28f, 20f);
            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. Header
            GameObject headerObj = new GameObject("Header", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(contenido.transform, false);
            LayoutElement headerLe = headerObj.GetComponent<LayoutElement>();
            headerLe.minHeight = 76f;
            headerLe.preferredHeight = 76f;
            headerLe.flexibleHeight = 0f;
            VerticalLayoutGroup hVlg = headerObj.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 4f;
            hVlg.childAlignment = TextAnchor.UpperLeft;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true;
            hVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(headerObj.transform, "MigasPan", "PASO 0 • MENÚ DE PROYECTOS", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _migasPanText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _tituloHeaderText = CrearTexto(headerObj.transform, "TituloHeader", "Selecciona el Tipo de Proyecto", 24f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            _subtituloHeaderText = CrearTexto(headerObj.transform, "SubtituloHeader",
                "Elige si desarrollarás una nueva franquicia desde cero o trabajarás sobre tu catálogo existente.",
                13f, FontStyles.Normal, TextAlignmentOptions.Left);
            _subtituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            _lineaDivisoriaHeader = CrearLineaDivisoria(contenido.transform, "LineaDivisoriaHeader");

            // 2. Contenedor central con 5 tarjetas catálogo verticales (estrechas y alargadas) centradas
            GameObject gridCont = new GameObject("CatalogoProyectosCentrado", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            gridCont.transform.SetParent(contenido.transform, false);
            LayoutElement gridLe = gridCont.GetComponent<LayoutElement>();
            gridLe.flexibleHeight = 1f;
            gridLe.minHeight = 360f;
            HorizontalLayoutGroup gridHlg = gridCont.GetComponent<HorizontalLayoutGroup>();
            gridHlg.spacing = 16f;
            gridHlg.padding = new RectOffset(14, 14, 12, 12);
            gridHlg.childAlignment = TextAnchor.MiddleCenter;
            gridHlg.childControlWidth = true;
            gridHlg.childControlHeight = true;
            gridHlg.childForceExpandWidth = false;
            gridHlg.childForceExpandHeight = false;

            _tarjetas[0] = CrearTarjetaProyecto(
                gridCont.transform,
                "Tarjeta_NuevaIP",
                titulo: "Nuevo Juego\nNueva IP",
                badge: "DISPONIBLE",
                descripcion: "Crea una franquicia original desde cero eligiendo motor gráfico, temática, género, estilo visual, narrativa y plataformas.",
                accionInferior: "ELEGIR MOTOR  →",
                habilitada: true,
                onClick: OnNuevoJuegoSeleccionado);

            _tarjetas[1] = CrearTarjetaProyecto(
                gridCont.transform,
                "Tarjeta_PortJuego",
                titulo: "Portear\nJuego",
                badge: "DISPONIBLE",
                descripcion: "Lleva uno de tus juegos lanzados a nuevas consolas o PC en pocas semanas para abrir ventas en esa plataforma.",
                accionInferior: "ELEGIR JUEGO  →",
                habilitada: true,
                onClick: OnPortearJuegoSeleccionado);

            _tarjetas[2] = CrearTarjetaProyecto(
                gridCont.transform,
                "Tarjeta_Secuela",
                titulo: "Secuela /\nSaga",
                badge: "DISPONIBLE",
                descripcion: "Continúa una saga con numeración romana automática (II, III, IV...), temática/género preseleccionados y 70% base de Hype.",
                accionInferior: "ELEGIR SAGA  →",
                habilitada: true,
                onClick: OnSecuelaSeleccionada);

            _tarjetas[3] = CrearTarjetaProyecto(
                gridCont.transform,
                "Tarjeta_Remake",
                titulo: "Remake\nClásico",
                badge: "DISPONIBLE",
                descripcion: "Rehace un clásico con 5+ años en el mercado: historia y personajes fieles (bloqueados), más misiones secundarias y salto gráfico moderno.",
                accionInferior: "ELEGIR CLÁSICO  →",
                habilitada: true,
                onClick: OnRemakeSeleccionado);

            _tarjetas[4] = CrearTarjetaProyecto(
                gridCont.transform,
                "Tarjeta_ActualizarVivo",
                titulo: "Actualizar\nJuegos",
                badge: "DISPONIBLE",
                descripcion: "Lanza parches para reducir bugs vivos, desarrolla DLCs/Expansiones y publica Temporadas para juegos como servicio.",
                accionInferior: "ACTUALIZAR JUEGO  →",
                habilitada: true,
                onClick: OnActualizarJuegosSeleccionado);

            _lineaDivisoriaFooter = CrearLineaDivisoria(contenido.transform, "LineaDivisoriaFooter");

            // 3. Footer
            GameObject footerObj = new GameObject("Footer", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footerObj.transform.SetParent(contenido.transform, false);
            LayoutElement footerLe = footerObj.GetComponent<LayoutElement>();
            footerLe.minHeight = 46f;
            footerLe.preferredHeight = 46f;
            footerLe.flexibleHeight = 0f;
            HorizontalLayoutGroup fHlg = footerObj.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 14f;
            fHlg.childAlignment = TextAnchor.MiddleLeft;
            fHlg.childControlWidth = true;
            fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = false;
            fHlg.childForceExpandHeight = false;

            CrearBotonSimple(footerObj.transform, "BtnCerrar", "<  CERRAR", 13.5f, FontStyles.Bold, out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);
            LayoutElement cerrarLe = _btnCerrar.gameObject.AddComponent<LayoutElement>();
            cerrarLe.preferredWidth = 140f;
            cerrarLe.minWidth = 140f;
            cerrarLe.minHeight = 42f;
            cerrarLe.preferredHeight = 42f;
            cerrarLe.flexibleHeight = 0f;
            _btnCerrar.onClick.AddListener(CerrarMenuProyectos);

            CrearBotonSimple(footerObj.transform, "BtnGestionarMotor", "MI MOTOR GRÁFICO", 13f, FontStyles.Bold, out _btnGestionarMotor, out _bgBtnGestionarMotor, out _txtBtnGestionarMotor);
            LayoutElement motorLe = _btnGestionarMotor.gameObject.AddComponent<LayoutElement>();
            motorLe.preferredWidth = 205f;
            motorLe.minWidth = 205f;
            motorLe.minHeight = 42f;
            motorLe.preferredHeight = 42f;
            motorLe.flexibleHeight = 0f;
            _btnGestionarMotor.onClick.AddListener(OnGestionarMotorSeleccionado);

            CrearBotonSimple(footerObj.transform, "BtnLaboratorioID", "LABORATORIO I+D", 13f, FontStyles.Bold, out _btnLaboratorioID, out _bgBtnLaboratorioID, out _txtBtnLaboratorioID);
            LayoutElement labLe = _btnLaboratorioID.gameObject.AddComponent<LayoutElement>();
            labLe.preferredWidth = 195f;
            labLe.minWidth = 195f;
            labLe.minHeight = 42f;
            labLe.preferredHeight = 42f;
            labLe.flexibleHeight = 0f;
            _btnLaboratorioID.onClick.AddListener(() => OnAbrirLaboratorioIDSeleccionado(null));

            _notaFooterText = CrearTexto(footerObj.transform, "NotaFooter",
                "Selecciona \"Nuevo Juego\" para elegir motor y comenzar, o gestiona y actualiza tu Motor Gráfico Propio.",
                11.5f, FontStyles.Italic, TextAlignmentOptions.Right);
            LayoutElement notaLe = _notaFooterText.gameObject.AddComponent<LayoutElement>();
            notaLe.flexibleWidth = 1f;
        }

        private TarjetaProyectoUI CrearTarjetaProyecto(
            Transform parent,
            string nombreObj,
            string titulo,
            string badge,
            string descripcion,
            string accionInferior,
            bool habilitada,
            Action onClick)
        {
            GameObject cardObj = new GameObject(nombreObj, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            cardObj.transform.SetParent(parent, false);
            LayoutElement cardLe = cardObj.GetComponent<LayoutElement>();
            cardLe.minWidth = 186f;
            cardLe.preferredWidth = 198f;
            cardLe.flexibleWidth = 0f;
            cardLe.minHeight = 326f;
            cardLe.preferredHeight = 342f;
            cardLe.flexibleHeight = 0f;

            Image cardBg = cardObj.GetComponent<Image>();
            Button cardBtn = cardObj.GetComponent<Button>();
            cardBtn.targetGraphic = cardBg;
            cardBtn.interactable = habilitada;
            if (habilitada && onClick != null)
            {
                cardBtn.onClick.AddListener(() => onClick.Invoke());
            }

            // Franja superior de acento (4px) estilo catálogo vertical
            GameObject stripObj = new GameObject("FranjaSuperiorTarjeta", typeof(RectTransform), typeof(Image));
            stripObj.transform.SetParent(cardObj.transform, false);
            RectTransform stripRt = stripObj.GetComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0f, 1f);
            stripRt.anchorMax = new Vector2(1f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.sizeDelta = new Vector2(0f, 4f);
            stripRt.anchoredPosition = Vector2.zero;
            Image franjaImg = stripObj.GetComponent<Image>();
            franjaImg.raycastTarget = false;

            // Contenido interno centrado verticalmente
            GameObject inner = new GameObject("ContenidoTarjeta", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(cardObj.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 16f, 18f, 16f, 16f);
            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Badge superior centrado
            GameObject badgeWrap = new GameObject("BadgeWrap", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            badgeWrap.transform.SetParent(inner.transform, false);
            LayoutElement bwLe = badgeWrap.GetComponent<LayoutElement>();
            bwLe.minHeight = 22f; bwLe.preferredHeight = 22f; bwLe.flexibleHeight = 0f;
            HorizontalLayoutGroup bwHlg = badgeWrap.GetComponent<HorizontalLayoutGroup>();
            bwHlg.childAlignment = TextAnchor.MiddleCenter;
            bwHlg.childControlWidth = true;
            bwHlg.childControlHeight = true;
            bwHlg.childForceExpandWidth = false;

            GameObject badgeObj = new GameObject("BadgeEstado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeObj.transform.SetParent(badgeWrap.transform, false);
            LayoutElement badgeLe = badgeObj.GetComponent<LayoutElement>();
            badgeLe.preferredWidth = 114f;
            badgeLe.minWidth = 114f;
            badgeLe.preferredHeight = 22f;
            Image badgeBg = badgeObj.GetComponent<Image>();
            badgeBg.raycastTarget = false;

            TextMeshProUGUI txtBadge = CrearTexto(badgeObj.transform, "TextoBadge", badge, 9.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txtBadge.rectTransform, 6f, 2f, 6f, 2f);

            // Título centrado (2 líneas limpias)
            TextMeshProUGUI txtTitulo = CrearTexto(inner.transform, "Titulo", titulo, 18f, FontStyles.Bold, TextAlignmentOptions.Center);
            txtTitulo.textWrappingMode = TextWrappingModes.Normal;
            txtTitulo.enableAutoSizing = true;
            txtTitulo.fontSizeMin = 14f;
            txtTitulo.fontSizeMax = 18f;
            LayoutElement titLe = txtTitulo.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 46f;
            titLe.preferredHeight = 46f;
            titLe.flexibleHeight = 0f;

            // Descripción compacta centrada
            TextMeshProUGUI txtDesc = CrearTexto(inner.transform, "Descripcion", descripcion, 11.5f, FontStyles.Normal, TextAlignmentOptions.Top);
            txtDesc.textWrappingMode = TextWrappingModes.Normal;
            txtDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = txtDesc.gameObject.AddComponent<LayoutElement>();
            descLe.flexibleHeight = 1f;
            descLe.minHeight = 120f;

            // Línea de acción inferior centrada
            TextMeshProUGUI txtAccion = CrearTexto(inner.transform, "AccionInferior", accionInferior, 12f,
                habilitada ? FontStyles.Bold : FontStyles.Italic, TextAlignmentOptions.Center);
            LayoutElement accLe = txtAccion.gameObject.AddComponent<LayoutElement>();
            accLe.preferredHeight = 24f;
            accLe.minHeight = 24f;
            accLe.flexibleHeight = 0f;

            return new TarjetaProyectoUI
            {
                habilitada = habilitada,
                boton = cardBtn,
                fondoTarjeta = cardBg,
                franjaLateral = franjaImg,
                fondoBadge = badgeBg,
                textoBadge = txtBadge,
                textoTitulo = txtTitulo,
                textoDescripcion = txtDesc,
                textoAccionInferior = txtAccion
            };
        }

        // =====================================================================
        // TEMA VISUAL (AZUL/ÁMBAR Y CAFÉ/CREMA)
        // =====================================================================

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;
            _lineaDivisoriaFooter.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _notaFooterText.color = p.headerSubtitleColor;

            Color badgeInactivoBg = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.14f)
                : new Color(0.05f, 0.09f, 0.16f, 0.72f);

            for (int i = 0; i < _tarjetas.Length; i++)
            {
                TarjetaProyectoUI t = _tarjetas[i];
                if (t == null) continue;

                if (t.habilitada)
                {
                    t.fondoTarjeta.color = Color.white;
                    ColorBlock cb = t.boton.colors;
                    cb.normalColor = p.cardUnlockedBg;
                    cb.highlightedColor = p.cardUnlockedHoverBg;
                    cb.pressedColor = p.cardUnlockedPressedBg;
                    cb.selectedColor = p.cardUnlockedBg;
                    cb.disabledColor = p.cardLockedBg;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    t.boton.colors = cb;

                    t.franjaLateral.color = p.topAccentStripColor;
                    t.fondoBadge.color = p.paginationActiveBg;
                    t.textoBadge.color = p.paginationActiveText;
                    t.textoTitulo.color = p.cardUnlockedTitleText;
                    t.textoDescripcion.color = p.cardUnlockedDescText;
                    t.textoAccionInferior.color = p.topAccentStripColor;
                }
                else
                {
                    t.fondoTarjeta.color = Color.white;
                    ColorBlock cb = t.boton.colors;
                    cb.normalColor = p.cardLockedBg;
                    cb.highlightedColor = p.cardLockedBg;
                    cb.pressedColor = p.cardLockedBg;
                    cb.selectedColor = p.cardLockedBg;
                    cb.disabledColor = p.cardLockedBg;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    t.boton.colors = cb;

                    t.franjaLateral.color = p.headerDividerColor;
                    t.fondoBadge.color = badgeInactivoBg;
                    t.textoBadge.color = p.cardUnlockedDescText;
                    t.textoTitulo.color = p.cardUnlockedDescText;
                    t.textoDescripcion.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.80f);
                    t.textoAccionInferior.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.70f);
                }
            }

            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            if (_btnGestionarMotor != null)
            {
                EstiloBoton(_btnGestionarMotor, _bgBtnGestionarMotor, _txtBtnGestionarMotor,
                    p.paginationActiveBg, p.cardUnlockedHoverBg, p.cardUnlockedPressedBg, p.paginationActiveText);
            }
            if (_btnLaboratorioID != null)
            {
                Color violeta = new Color(0.55f, 0.36f, 0.96f, 1f);
                EstiloBoton(_btnLaboratorioID, _bgBtnLaboratorioID, _txtBtnLaboratorioID,
                    violeta, Color.Lerp(violeta, Color.white, 0.14f), Color.Lerp(violeta, Color.black, 0.14f), Color.white);
            }
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, FontStyles estilo, TextAlignmentOptions alineacion)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = tamano;
            tmp.fontStyle = estilo;
            tmp.alignment = alineacion;
            tmp.raycastTarget = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private Image CrearLineaDivisoria(Transform parent, string nombre)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            obj.transform.SetParent(parent, false);
            LayoutElement le = obj.GetComponent<LayoutElement>();
            le.preferredHeight = 1.5f;
            le.minHeight = 1.5f;
            le.flexibleHeight = 0f;
            Image img = obj.GetComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        private void CrearBotonSimple(Transform parent, string nombre, string texto, float tamano, FontStyles estilo, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Texto", texto, tamano, estilo, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 10f, 4f, 10f, 4f);
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color normal, Color hover, Color pressed, Color textCol)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = normal;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = textCol;
        }

        private static void EstirarRect(RectTransform rt, float izq = 0f, float arr = 0f, float der = 0f, float abj = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(izq, abj);
            rt.offsetMax = new Vector2(-der, -arr);
        }
    }
}
