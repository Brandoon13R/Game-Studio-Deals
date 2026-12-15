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
    /// Paso 6: Etapa de Lanzamiento.
    /// Interfaz con 3 pestañas individuales conectadas a LanzamientosJuegos.cs y Exclusividad.cs:
    /// 1. Modelo de Venta y Formato
    /// 2. Marketing Inicial
    /// 3. Plataforma de Lanzamiento
    /// </summary>
    public class InterfazEtapaLanzamiento : MonoBehaviour
    {
        public enum SubPestanaLanzamiento
        {
            ModeloVentaYFormato = 0,
            MarketingInicial = 1,
            PlataformaLanzamiento = 2
        }

        private class SelectorUI
        {
            public Image fondo;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI subtexto;
            public TextMeshProUGUI valor;
            public Button btnPrev;
            public Image bgPrev;
            public TextMeshProUGUI txtPrev;
            public Button btnNext;
            public Image bgNext;
            public TextMeshProUGUI txtNext;
            public bool atenuado;
        }

        private class SwitchUI
        {
            public Image fondo;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI meta;
            public TextMeshProUGUI descripcion;
            public Button boton;
            public Image bgBoton;
            public TextMeshProUGUI txtBoton;
            public bool bloqueado;
            public bool activo;

            // Semáforo visual de Potencia Gráfica vs. Hardware (solo en tarjetas de Plataformas)
            public bool tieneBarraHardware;
            public Image indicadorSemaforo;
            public Image trackBarraHardware;
            public RectTransform fillBarraHardwareRect;
            public Image fillBarraHardwareImg;
            public TextMeshProUGUI txtEstadoHardware;
            public SemaforoHardware semaforoHardware = SemaforoHardware.Verde;
            public float ratioCargaVisual;
        }

        private class CabeceraSeccionLanzUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI titulo;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private InterfazProduccionAvanzada interfazProduccionAvanzada;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        // 2 pestañas superiores unificadas (Venta+Marketing | Plataformas y Consolas)
        private readonly Button[] _btnsTabSuperior = new Button[2];
        private readonly Image[] _bgsTabSuperior = new Image[2];
        private readonly TextMeshProUGUI[] _txtsTabSuperior = new TextMeshProUGUI[2];

        private TextMeshProUGUI _avisoSeccionText;
        private readonly GameObject[] _panelesTab = new GameObject[2];
        private readonly List<CabeceraSeccionLanzUI> _cabecerasSeccion = new List<CabeceraSeccionLanzUI>();

        // Pestaña 1: Modelo de Venta y Formato
        private SelectorUI _selModeloPrecio;
        private SelectorUI _selPrecioUSD;
        private SelectorUI _selFormato;
        private SwitchUI _swColeccionista;
        private GameObject _panelExtrasColeccionista;
        private SwitchUI _swArtbook;
        private SwitchUI _swBandaSonoraCD;
        private SwitchUI _swSteelbook;
        private SwitchUI _swFigura;

        // Pestaña 2: Marketing Inicial (7 campañas)
        private readonly Dictionary<TipoCampanaMarketing, SwitchUI> _switchesMarketing = new Dictionary<TipoCampanaMarketing, SwitchUI>();

        // Pestaña 3: Plataformas y Consolas Activas (dinámico según fecha exacta y cierre de mercado)
        private RectTransform _contenedorFilasPlataformas;
        private GameObject _barraAvisoSalidaProximaObj;
        private Image _barraAvisoSalidaProximaBg;
        private TextMeshProUGUI _barraAvisoSalidaProximaText;
        private readonly List<SwitchUI> _switchesPlataformasDinamicos = new List<SwitchUI>();
        private string _firmaCatalogoTab3 = "";

        private readonly List<SelectorUI> _todosSelectores = new List<SelectorUI>();
        private readonly List<SwitchUI> _todosSwitches = new List<SwitchUI>();

        // Footer
        private Button _btnAtras;
        private Image _bgBtnAtras;
        private TextMeshProUGUI _txtBtnAtras;
        private TextMeshProUGUI _resumenCostoEscalaText;
        private TextMeshProUGUI _resumenDesgloseText;
        private Button _btnIniciarDesarrollo;
        private Image _bgBtnIniciar;
        private TextMeshProUGUI _txtBtnIniciar;

        private SubPestanaLanzamiento _tabActual = SubPestanaLanzamiento.ModeloVentaYFormato;
        private string _mensajeFeedback = "";
        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;

        private static readonly string[] TitulosTabs =
        {
            "1. VENTA, FORMATO Y MARKETING",
            "2. PLATAFORMAS Y CONSOLAS"
        };

        public bool EstaAbierto => _estaAbierto;
        public SubPestanaLanzamiento SubPestanaActual => _tabActual;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null) themeController.OnThemeApplied += HandleThemeApplied;
            if (consolasJuego != null)
            {
                consolasJuego.OnMercadoConsolasActualizado -= HandleMercadoConsolasActualizado;
                consolasJuego.OnMercadoConsolasActualizado += HandleMercadoConsolasActualizado;
            }
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (consolasJuego != null) consolasJuego.OnMercadoConsolasActualizado -= HandleMercadoConsolasActualizado;
        }

        private void HandleMercadoConsolasActualizado(FechaCalendario fecha)
        {
            if (_estaAbierto && _uiConstruida)
            {
                RefrescarDatosYVisual();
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
            if (escapePressed) VolverAProduccionAvanzada();
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (interfazProduccionAvanzada == null) interfazProduccionAvanzada = GetComponent<InterfazProduccionAvanzada>() ?? FindAnyObjectByType<InterfazProduccionAvanzada>(FindObjectsInactive.Include);
            if (exclusividadManager == null) exclusividadManager = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            if (consolasJuego == null) consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            if (consolasJuego == null && logicaVideoJuegos != null) consolasJuego = logicaVideoJuegos.ConsolasJuegoManager;
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        public void AbrirEtapaLanzamiento(TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();

            if (fuenteReferencia != null) _fuenteUI = fuenteReferencia;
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

            _mensajeFeedback = "";
            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            SeleccionarSubPestana((int)_tabActual);
            RefrescarDatosYVisual();
        }

        public void CerrarEtapaLanzamiento()
        {
            _estaAbierto = false;
            if (_modalCanvasGroup != null)
            {
                _modalCanvasGroup.alpha = 0f;
                _modalCanvasGroup.interactable = false;
                _modalCanvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null) _modalRoot.SetActive(false);
        }

        private void VolverAProduccionAvanzada()
        {
            CerrarEtapaLanzamiento();
            ResolverReferencias();
            if (interfazProduccionAvanzada != null)
            {
                interfazProduccionAvanzada.AbrirProduccionAvanzada(_fuenteUI);
            }
        }

        private void ConfirmarEIniciarDesarrollo()
        {
            ResolverReferencias();
            if (logicaVideoJuegos == null)
            {
                CerrarEtapaLanzamiento();
                return;
            }

            if (!logicaVideoJuegos.RegistrarProyectoParaDesarrollo(out VideoJuegos.DatosProyectoVideojuego proyectoRegistrado, out string mensaje))
            {
                _mensajeFeedback = mensaje;
                RefrescarDatosYVisual();
                return;
            }

            DesarrolloJuegoManager gestorDesarrollo = GetComponent<DesarrolloJuegoManager>()
                ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (gestorDesarrollo == null)
            {
                gestorDesarrollo = logicaVideoJuegos.gameObject.AddComponent<DesarrolloJuegoManager>();
            }

            if (!gestorDesarrollo.IniciarDesarrollo(proyectoRegistrado, out string errorDesarrollo))
            {
                _mensajeFeedback = errorDesarrollo;
                RefrescarDatosYVisual();
                return;
            }

            Debug.Log($"[InterfazEtapaLanzamiento] {mensaje}");
            CerrarEtapaLanzamiento();
        }

        public void SeleccionarSubPestana(int indice)
        {
            _mensajeFeedback = "";
            // 0 = Venta, Formato y Marketing (unificado) | 1 (o 2) = Plataformas y Consolas
            int idxPanel = indice <= 0 ? 0 : 1;
            _tabActual = idxPanel == 0
                ? SubPestanaLanzamiento.ModeloVentaYFormato
                : SubPestanaLanzamiento.PlataformaLanzamiento;

            for (int i = 0; i < _panelesTab.Length; i++)
            {
                if (_panelesTab[i] != null) _panelesTab[i].SetActive(i == idxPanel);
            }

            RefrescarDatosYVisual();
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        // =====================================================================
        // ACCIONES DE USUARIO
        // =====================================================================

        private void CambiarModeloPrecio(int delta)
        {
            var proy = logicaVideoJuegos?.ProyectoActualEnConfiguracion;
            if (proy?.lanzamiento == null) return;

            int nuevo = Mathf.Clamp((int)proy.lanzamiento.modeloPrecio + delta, 0, 1);
            if ((ModeloPrecioJuego)nuevo == ModeloPrecioJuego.FreeToPlay &&
                !LanzamientosJuegos.PermiteFreeToPlay(proy.juegoComoServicio))
            {
                _mensajeFeedback = "Free-to-Play solo se habilita si activaste 'Juego como Servicio' en la Pestaña 5.";
                RefrescarDatosYVisual();
                return;
            }

            _mensajeFeedback = "";
            proy.lanzamiento.modeloPrecio = (ModeloPrecioJuego)nuevo;
            RefrescarDatosYVisual();
        }

        private void CambiarPrecioVenta(int delta)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || l.modeloPrecio == ModeloPrecioJuego.FreeToPlay) return;
            _mensajeFeedback = "";
            int ano = logicaVideoJuegos.AnoActualJuego;
            int minPrecio = LanzamientosJuegos.ObtenerPrecioMinimoPorAno(ano);
            int maxPrecio = LanzamientosJuegos.ObtenerPrecioMaximoPorAno(ano);
            l.precioVentaUSD = Mathf.Clamp(l.precioVentaUSD + (delta * LanzamientosJuegos.PasoPrecioUSD), minPrecio, maxPrecio);
            RefrescarDatosYVisual();
        }

        private void CambiarFormatoDistribucion(int delta)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || logicaVideoJuegos == null) return;

            int nuevo = Mathf.Clamp((int)l.formatoDistribucion + delta, 0, 2);
            FormatoDistribucionJuego fmt = (FormatoDistribucionJuego)nuevo;
            if (!LanzamientosJuegos.EstaDisponibleFormato(fmt, logicaVideoJuegos.AnoActualJuego))
            {
                _mensajeFeedback = $"El formato digital se desbloquea en el año {LanzamientosJuegos.AnoFormatoDigital} (Xbox Live Arcade / Steam).";
                RefrescarDatosYVisual();
                return;
            }

            _mensajeFeedback = "";
            l.formatoDistribucion = fmt;
            RefrescarDatosYVisual();
        }

        private void ToggleColeccionista()
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null) return;
            _mensajeFeedback = "";
            l.activarEdicionColeccionista = !l.activarEdicionColeccionista;
            RefrescarDatosYVisual();
        }

        private void ToggleExtraColeccionista(Action<DatosLanzamientoProyecto> accion)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || !l.activarEdicionColeccionista) return;
            _mensajeFeedback = "";
            accion?.Invoke(l);
            RefrescarDatosYVisual();
        }

        private void ToggleCampanaMarketing(TipoCampanaMarketing tipo)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || logicaVideoJuegos == null) return;

            if (!LanzamientosJuegos.EstaDisponibleCampana(tipo, logicaVideoJuegos.AnoActualJuego))
            {
                var def = LanzamientosJuegos.ObtenerDefinicionMarketing(tipo);
                _mensajeFeedback = $"{def.nombre} estará disponible en el año {def.anoDesbloqueo}.";
                RefrescarDatosYVisual();
                return;
            }

            _mensajeFeedback = "";
            l.EstablecerCampanaActiva(tipo, !l.EstaCampanaActiva(tipo));
            RefrescarDatosYVisual();
        }

        private void TogglePlataformaFija(PlataformaLanzamiento plat)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || logicaVideoJuegos == null) return;

            if (LanzamientosJuegos.ObtenerEmpresaExclusivaActiva(exclusividadManager, out string emp))
            {
                _mensajeFeedback = $"Contrato de exclusividad activo con {emp}: solo puedes lanzar en sus consolas activas.";
                RefrescarDatosYVisual();
                return;
            }

            if (plat != PlataformaLanzamiento.PC &&
                !MotoresGraficos.EvaluarCompatibilidadMovilConProyecto(logicaVideoJuegos.ProyectoActualEnConfiguracion, out string motivoMovil))
            {
                _mensajeFeedback = motivoMovil;
                RefrescarDatosYVisual();
                return;
            }

            bool estabaActiva = l.EstaPlataformaActiva(plat);
            if (estabaActiva && l.ContarPlataformasTotalesActivas(consolasJuego != null) <= 1)
            {
                _mensajeFeedback = "Debes mantener al menos 1 plataforma o consola activa.";
                RefrescarDatosYVisual();
                return;
            }

            _mensajeFeedback = "";
            l.EstablecerPlataformaActiva(plat, !estabaActiva);
            RefrescarDatosYVisual();
        }

        private void ToggleConsolaIndividual(string idConsola)
        {
            var l = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.lanzamiento;
            if (l == null || logicaVideoJuegos == null || consolasJuego == null) return;

            FechaCalendario fecha = logicaVideoJuegos.FechaActualJuego;
            if (!LanzamientosJuegos.EstaConsolaAbiertaOConDevKit(idConsola, consolasJuego, fecha, exclusividadManager, out DatosConsola consola, out _))
            {
                _mensajeFeedback = "Esta consola ya cerró para nuevos lanzamientos o aún no ha salido al mercado.";
                RefrescarDatosYVisual();
                return;
            }

            if (!MotoresGraficos.EvaluarCompatibilidadConsolaConProyecto(logicaVideoJuegos.ProyectoActualEnConfiguracion, consola, out string motivoMotor))
            {
                _mensajeFeedback = motivoMotor;
                RefrescarDatosYVisual();
                return;
            }

            if (LanzamientosJuegos.ObtenerContratoExclusivoActivo(exclusividadManager, out Empresas contratoActivo))
            {
                bool cumpleContrato = !string.IsNullOrWhiteSpace(contratoActivo.idConsolaObjetivo)
                    ? consola.CoincideId(contratoActivo.idConsolaObjetivo)
                    : consola.PerteneceAEmpresa(contratoActivo.nombreEmpresa);
                if (!cumpleContrato)
                {
                    _mensajeFeedback = $"Contrato de exclusividad activo para {contratoActivo.ObtenerEtiquetaObjetivo()}: solo puedes lanzar en esa consola.";
                    RefrescarDatosYVisual();
                    return;
                }
            }

            bool estabaActiva = l.EstaConsolaSeleccionada(idConsola);
            if (estabaActiva && l.ContarPlataformasTotalesActivas(true) <= 1)
            {
                _mensajeFeedback = "Debes mantener al menos 1 plataforma o consola activa.";
                RefrescarDatosYVisual();
                return;
            }

            _mensajeFeedback = "";
            l.EstablecerConsolaSeleccionada(idConsola, !estabaActiva);
            RefrescarDatosYVisual();
        }

        // =====================================================================
        // CONSTRUCCIÓN DE LA INTERFAZ (3 PESTAÑAS INDIVIDUALES, 2 COLUMNAS)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parentCanvas = canvas != null ? canvas.transform : transform;

            _modalRoot = new GameObject("PanelEtapaLanzamientoModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaEtapaLanzamiento", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            EstirarRect(panelRect);
            _panelPrincipalImage = panel.GetComponent<Image>();

            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform franjaRect = franja.GetComponent<RectTransform>();
            franjaRect.anchorMin = new Vector2(0f, 1f);
            franjaRect.anchorMax = new Vector2(1f, 1f);
            franjaRect.pivot = new Vector2(0.5f, 1f);
            franjaRect.sizeDelta = new Vector2(0f, 5f);
            franjaRect.anchoredPosition = Vector2.zero;
            _franjaSuperiorImage = franja.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            GameObject layoutObj = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutObj.transform.SetParent(panel.transform, false);
            EstirarRect(layoutObj.GetComponent<RectTransform>(), 28f, 20f, 28f, 20f);

            VerticalLayoutGroup mainVlg = layoutObj.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // Encabezado
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            LayoutElement headerLe = header.GetComponent<LayoutElement>();
            headerLe.minHeight = 64f;
            headerLe.preferredHeight = 64f;
            headerLe.flexibleHeight = 0f;
            VerticalLayoutGroup headerVlg = header.GetComponent<VerticalLayoutGroup>();
            headerVlg.spacing = 2f;
            headerVlg.childControlWidth = true;
            headerVlg.childControlHeight = true;
            headerVlg.childForceExpandWidth = true;
            headerVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(header.transform, "MigasPan", "PASO 6 • ETAPA DE LANZAMIENTO", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement migasLe = _migasPanText.gameObject.AddComponent<LayoutElement>();
            migasLe.minHeight = 16f;
            migasLe.preferredHeight = 16f;
            migasLe.flexibleHeight = 0f;

            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Configura la Estrategia de Lanzamiento", 19.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement titHeadLe = _tituloHeaderText.gameObject.AddComponent<LayoutElement>();
            titHeadLe.minHeight = 28f;
            titHeadLe.preferredHeight = 28f;
            titHeadLe.flexibleHeight = 0f;

            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            LayoutElement subHeadLe = _subtituloHeaderText.gameObject.AddComponent<LayoutElement>();
            subHeadLe.minHeight = 16f;
            subHeadLe.preferredHeight = 16f;
            subHeadLe.flexibleHeight = 0f;

            GameObject divider = new GameObject("LineaDivisoria", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            divider.transform.SetParent(layoutObj.transform, false);
            LayoutElement divLe = divider.GetComponent<LayoutElement>();
            divLe.minHeight = 1.5f;
            divLe.preferredHeight = 1.5f;
            divLe.flexibleHeight = 0f;
            _lineaDivisoriaHeader = divider.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // Barra superior: 3 pestañas individuales compactas (36px fijos, sin estiramiento vertical)
            GameObject tabsBar = new GameObject("BarraPestanasLanzamiento", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            tabsBar.transform.SetParent(layoutObj.transform, false);
            LayoutElement tabsLe = tabsBar.GetComponent<LayoutElement>();
            tabsLe.minHeight = 36f;
            tabsLe.preferredHeight = 36f;
            tabsLe.flexibleHeight = 0f;
            HorizontalLayoutGroup tabsHlg = tabsBar.GetComponent<HorizontalLayoutGroup>();
            tabsHlg.spacing = 8f;
            tabsHlg.childControlWidth = true;
            tabsHlg.childControlHeight = true;
            tabsHlg.childForceExpandWidth = true;
            tabsHlg.childForceExpandHeight = true;

            for (int i = 0; i < 2; i++)
            {
                int idx = i;
                CrearBoton(tabsBar.transform, $"TabLanzamiento_{i + 1}", TitulosTabs[i], 11.5f, FontStyles.Bold,
                    out _btnsTabSuperior[i], out _bgsTabSuperior[i], out _txtsTabSuperior[i]);
                _txtsTabSuperior[i].enableAutoSizing = true;
                _txtsTabSuperior[i].fontSizeMin = 9f;
                _txtsTabSuperior[i].fontSizeMax = 12f;
                _btnsTabSuperior[i].onClick.AddListener(() => SeleccionarSubPestana(idx));
            }

            // Área central a ancho completo
            GameObject columnaContenido = new GameObject("ColumnaContenido", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            columnaContenido.transform.SetParent(layoutObj.transform, false);
            LayoutElement areaLe = columnaContenido.GetComponent<LayoutElement>();
            areaLe.flexibleHeight = 1f;
            areaLe.minHeight = 300f;
            VerticalLayoutGroup derVlg = columnaContenido.GetComponent<VerticalLayoutGroup>();
            derVlg.spacing = 6f;
            derVlg.childControlWidth = true;
            derVlg.childControlHeight = true;
            derVlg.childForceExpandWidth = true;
            derVlg.childForceExpandHeight = false;

            _avisoSeccionText = CrearTexto(columnaContenido.transform, "AvisoSeccion", "", 11.5f, FontStyles.Italic, TextAlignmentOptions.Left);
            LayoutElement avSecLe = _avisoSeccionText.gameObject.AddComponent<LayoutElement>();
            avSecLe.minHeight = 18f;
            avSecLe.preferredHeight = 18f;
            avSecLe.flexibleHeight = 0f;

            GameObject contenedorPestanas = new GameObject("ContenedorPestanas", typeof(RectTransform), typeof(LayoutElement));
            contenedorPestanas.transform.SetParent(columnaContenido.transform, false);
            contenedorPestanas.GetComponent<LayoutElement>().flexibleHeight = 1f;

            ConstruirPestana1VentaYMarketing(contenedorPestanas.transform);
            ConstruirPestana2Plataformas(contenedorPestanas.transform);

            // Footer
            GameObject footer = new GameObject("BarraInferior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(layoutObj.transform, false);
            LayoutElement footerLe = footer.GetComponent<LayoutElement>();
            footerLe.minHeight = 52f;
            footerLe.preferredHeight = 52f;
            footerLe.flexibleHeight = 0f;
            HorizontalLayoutGroup footerHlg = footer.GetComponent<HorizontalLayoutGroup>();
            footerHlg.spacing = 16f;
            footerHlg.childAlignment = TextAnchor.MiddleCenter;
            footerHlg.childControlWidth = true;
            footerHlg.childControlHeight = true;
            footerHlg.childForceExpandWidth = false;
            footerHlg.childForceExpandHeight = true;

            CrearBoton(footer.transform, "BtnAtras", "<  ATRÁS", 14f, FontStyles.Bold,
                out _btnAtras, out _bgBtnAtras, out _txtBtnAtras);
            _btnAtras.gameObject.AddComponent<LayoutElement>().preferredWidth = 150f;
            _btnAtras.onClick.AddListener(VolverAProduccionAvanzada);

            GameObject resumenCentro = new GameObject("ResumenCentro", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            resumenCentro.transform.SetParent(footer.transform, false);
            resumenCentro.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup resVlg = resumenCentro.GetComponent<VerticalLayoutGroup>();
            resVlg.spacing = 2f;
            resVlg.childAlignment = TextAnchor.MiddleCenter;
            resVlg.childControlWidth = true;
            resVlg.childControlHeight = true;

            _resumenCostoEscalaText = CrearTexto(resumenCentro.transform, "CostoEscala", "ESCALA: INDIE  •  $0 USD  •  Hype: 0% (0 fans)", 15f, FontStyles.Bold, TextAlignmentOptions.Center);
            _resumenCostoEscalaText.enableAutoSizing = true;
            _resumenCostoEscalaText.fontSizeMin = 11f;
            _resumenCostoEscalaText.fontSizeMax = 15.5f;
            _resumenDesgloseText = CrearTexto(resumenCentro.transform, "Desglose", "", 11f, FontStyles.Normal, TextAlignmentOptions.Center);
            _resumenDesgloseText.enableAutoSizing = true;
            _resumenDesgloseText.fontSizeMin = 9f;
            _resumenDesgloseText.fontSizeMax = 11.5f;

            CrearBoton(footer.transform, "BtnIniciarDesarrollo", "INICIAR DESARROLLO  >", 14f, FontStyles.Bold,
                out _btnIniciarDesarrollo, out _bgBtnIniciar, out _txtBtnIniciar);
            _btnIniciarDesarrollo.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;
            _btnIniciarDesarrollo.onClick.AddListener(ConfirmarEIniciarDesarrollo);
        }

        private void ConstruirPestana1VentaYMarketing(Transform parent)
        {
            // Panel 1 unificado con scroll: 2 columnas lado a lado (Izq: Venta, Formato y Coleccionista | Der: Marketing Inicial)
            GameObject p1 = new GameObject("Lanzamiento_Tab1_VentaYMarketing", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            p1.transform.SetParent(parent, false);
            EstirarRect(p1.GetComponent<RectTransform>());
            p1.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            _panelesTab[0] = p1;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(p1.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>());

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            RectTransform cRt = content.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.offsetMin = Vector2.zero;
            cRt.offsetMax = Vector2.zero;

            HorizontalLayoutGroup colsHlg = content.GetComponent<HorizontalLayoutGroup>();
            colsHlg.spacing = 12f;
            colsHlg.padding = new RectOffset(0, 4, 0, 8);
            colsHlg.childAlignment = TextAnchor.UpperCenter;
            colsHlg.childControlWidth = true;
            colsHlg.childControlHeight = true;
            colsHlg.childForceExpandWidth = true;
            colsHlg.childForceExpandHeight = false;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = p1.GetComponent<ScrollRect>();
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = cRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 32f;
            sr.movementType = ScrollRect.MovementType.Clamped;

            // --- COLUMNA IZQUIERDA (46%): Modelo de Venta, Precio, Formato y Edición Coleccionista ---
            Transform colIzq = CrearColumnaSeccion(content.transform, "Col_VentaYFormato", 0.92f);

            CrearEncabezadoSeccion(colIzq, "MODELO DE VENTA Y PRECIO");
            _selModeloPrecio = CrearTarjetaSelector(colIzq, "Modelo de Precio",
                "Premium de pago o Free-to-Play (requiere Juego como Servicio en Pestaña 5).",
                64f, () => CambiarModeloPrecio(-1), () => CambiarModeloPrecio(1));
            _selPrecioUSD = CrearTarjetaSelector(colIzq, "Precio de Lanzamiento (USD)",
                "Bandas de precio por época histórica y escala del estudio.",
                64f, () => CambiarPrecioVenta(-1), () => CambiarPrecioVenta(1));
            _selFormato = CrearTarjetaSelector(colIzq, "Formato de Distribución",
                "Físico desde 2000 (costo por copia). Digital desde 2005 (Steam / XBLA, mejor margen).",
                64f, () => CambiarFormatoDistribucion(-1), () => CambiarFormatoDistribucion(1));

            CrearEncabezadoSeccion(colIzq, "EDICIÓN COLECCIONISTA Y EXTRAS");
            _swColeccionista = CrearTarjetaSwitch(colIzq, "Edición Coleccionista", "+$225K base",
                "Suma producción inicial pero eleva mucho las ganancias de tus fans el primer mes.",
                64f, ToggleColeccionista);

            _panelExtrasColeccionista = new GameObject("ExtrasColeccionista", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _panelExtrasColeccionista.transform.SetParent(colIzq, false);
            _panelExtrasColeccionista.GetComponent<LayoutElement>().flexibleHeight = 0f;
            VerticalLayoutGroup exVlg = _panelExtrasColeccionista.GetComponent<VerticalLayoutGroup>();
            exVlg.spacing = 5f;
            exVlg.childControlWidth = true;
            exVlg.childControlHeight = true;
            exVlg.childForceExpandWidth = true;
            exVlg.childForceExpandHeight = false;

            Transform ex1 = CrearFilaDosColumnas(_panelExtrasColeccionista.transform, "Fila_Extras_1");
            _swArtbook = CrearTarjetaSwitchCompacta(ex1, "Extra: Artbook Impreso", "+$68K • +1s", () => ToggleExtraColeccionista(d => d.extraArtbook = !d.extraArtbook));
            _swBandaSonoraCD = CrearTarjetaSwitchCompacta(ex1, "Extra: Banda Sonora (CD)", "+$52K", () => ToggleExtraColeccionista(d => d.extraBandaSonoraCD = !d.extraBandaSonoraCD));

            Transform ex2 = CrearFilaDosColumnas(_panelExtrasColeccionista.transform, "Fila_Extras_2");
            _swSteelbook = CrearTarjetaSwitchCompacta(ex2, "Extra: Caja Steelbook", "+$90K", () => ToggleExtraColeccionista(d => d.extraSteelbook = !d.extraSteelbook));
            _swFigura = CrearTarjetaSwitchCompacta(ex2, "Extra: Figura Colección", "+$210K • +1s", () => ToggleExtraColeccionista(d => d.extraFiguraColeccion = !d.extraFiguraColeccion));

            // --- COLUMNA DERECHA (54%): Marketing Inicial (7 campañas en 2 mini-columnas compactas) ---
            Transform colDer = CrearColumnaSeccion(content.transform, "Col_MarketingInicial", 1.08f);

            CrearEncabezadoSeccion(colDer, "MARKETING INICIAL (HYPE DE LANZAMIENTO)");
            _switchesMarketing.Clear();
            DefinicionCampanaMarketing[] cat = LanzamientosJuegos.CatalogoMarketing;
            for (int i = 0; i < cat.Length; i += 2)
            {
                Transform row = CrearFilaDosColumnas(colDer, $"Fila_Mkt_{i / 2}");

                DefinicionCampanaMarketing c1 = cat[i];
                string meta1 = $"Año {c1.anoDesbloqueo} • +{IdiomaDoblajeJuegos.FormatearCostoCorto(c1.costoUSD)}";
                TipoCampanaMarketing t1 = c1.tipo;
                _switchesMarketing[t1] = CrearTarjetaSwitch(row, c1.nombre, meta1, c1.descripcion, 66f, () => ToggleCampanaMarketing(t1));

                if (i + 1 < cat.Length)
                {
                    DefinicionCampanaMarketing c2 = cat[i + 1];
                    string meta2 = $"Año {c2.anoDesbloqueo} • +{IdiomaDoblajeJuegos.FormatearCostoCorto(c2.costoUSD)}";
                    TipoCampanaMarketing t2 = c2.tipo;
                    _switchesMarketing[t2] = CrearTarjetaSwitch(row, c2.nombre, meta2, c2.descripcion, 66f, () => ToggleCampanaMarketing(t2));
                }
                else
                {
                    CrearEspaciadorColumna(row, 66f);
                }
            }
        }

        private void ConstruirPestana2Plataformas(Transform parent)
        {
            GameObject p2 = CrearContenedorVertical(parent, "Lanzamiento_Tab2_Plataformas", 6f);
            _panelesTab[1] = p2;

            CrearEncabezadoSeccion(p2.transform, "PLATAFORMAS DISPONIBLES Y SEMÁFORO DE POTENCIA GRÁFICA");

            GameObject scrollObj = new GameObject("ScrollConsolas", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(p2.transform, false);
            scrollObj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            LayoutElement scrollLe = scrollObj.GetComponent<LayoutElement>();
            scrollLe.minHeight = 120f;
            scrollLe.preferredHeight = 295f;
            scrollLe.flexibleHeight = 1f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            EstirarRect(vpRt);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            _contenedorFilasPlataformas = content.GetComponent<RectTransform>();
            _contenedorFilasPlataformas.anchorMin = new Vector2(0f, 1f);
            _contenedorFilasPlataformas.anchorMax = new Vector2(1f, 1f);
            _contenedorFilasPlataformas.pivot = new Vector2(0.5f, 1f);
            _contenedorFilasPlataformas.offsetMin = Vector2.zero;
            _contenedorFilasPlataformas.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(0, 6, 0, 6);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.viewport = vpRt;
            sr.content = _contenedorFilasPlataformas;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;
            sr.movementType = ScrollRect.MovementType.Clamped;

            // Barra inferior de aviso cuando alguna consola sale del mercado en <= 12 meses
            _barraAvisoSalidaProximaObj = new GameObject("BarraAvisoSalidaProxima", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _barraAvisoSalidaProximaObj.transform.SetParent(p2.transform, false);
            LayoutElement avLe = _barraAvisoSalidaProximaObj.GetComponent<LayoutElement>();
            avLe.minHeight = 32f;
            avLe.preferredHeight = 32f;
            avLe.flexibleHeight = 0f;
            _barraAvisoSalidaProximaBg = _barraAvisoSalidaProximaObj.GetComponent<Image>();

            HorizontalLayoutGroup avHlg = _barraAvisoSalidaProximaObj.GetComponent<HorizontalLayoutGroup>();
            avHlg.padding = new RectOffset(12, 12, 4, 4);
            avHlg.childAlignment = TextAnchor.MiddleLeft;
            avHlg.childControlWidth = true;
            avHlg.childControlHeight = true;
            avHlg.childForceExpandWidth = true;
            avHlg.childForceExpandHeight = true;

            _barraAvisoSalidaProximaText = CrearTexto(_barraAvisoSalidaProximaObj.transform, "TextoAvisoSalida", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _barraAvisoSalidaProximaText.enableAutoSizing = true;
            _barraAvisoSalidaProximaText.fontSizeMin = 9.5f;
            _barraAvisoSalidaProximaText.fontSizeMax = 11.5f;
            _barraAvisoSalidaProximaObj.SetActive(false);

            _switchesPlataformasDinamicos.Clear();
            _firmaCatalogoTab3 = "";
        }

        private struct EntradaPlataformaUI
        {
            public bool esConsola;
            public PlataformaLanzamiento platFija;
            public DatosConsola consola;
        }

        private void ReconstruirYActualizarPestana3(DatosLanzamientoProyecto l, int ano, FechaCalendario fecha)
        {
            if (_contenedorFilasPlataformas == null) return;

            List<EntradaPlataformaUI> entradas = new List<EntradaPlataformaUI>
            {
                new EntradaPlataformaUI { esConsola = false, platFija = PlataformaLanzamiento.PC }
            };

            List<DatosConsola> consolasActivas = consolasJuego != null
                ? consolasJuego.ObtenerConsolasDisponiblesParaLanzamiento(fecha)
                : new List<DatosConsola>();

            HashSet<string> idsAgregados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < consolasActivas.Count; i++)
            {
                entradas.Add(new EntradaPlataformaUI { esConsola = true, consola = consolasActivas[i] });
                idsAgregados.Add(consolasActivas[i].idConsola);
            }

            // Habilitar anticipadamente consolas futuras cubiertas por contratos DevKit / Título de Lanzamiento
            if (exclusividadManager != null)
            {
                List<DatosConsola> consolasDevKit = exclusividadManager.ObtenerConsolasDevKitHabilitadas(consolasJuego, fecha);
                for (int i = 0; i < consolasDevKit.Count; i++)
                {
                    if (idsAgregados.Add(consolasDevKit[i].idConsola))
                    {
                        entradas.Add(new EntradaPlataformaUI { esConsola = true, consola = consolasDevKit[i] });
                    }
                }
            }

            if (ano >= 2008)
            {
                entradas.Add(new EntradaPlataformaUI { esConsola = false, platFija = PlataformaLanzamiento.IOSAppStore });
                entradas.Add(new EntradaPlataformaUI { esConsola = false, platFija = PlataformaLanzamiento.AndroidGooglePlay });
            }

            // Reconstruir tarjetas si cambió la lista de consolas abiertas para esta fecha
            System.Text.StringBuilder sbFirma = new System.Text.StringBuilder();
            for (int i = 0; i < entradas.Count; i++)
            {
                sbFirma.Append(entradas[i].esConsola ? entradas[i].consola.idConsola : entradas[i].platFija.ToString());
                sbFirma.Append('|');
            }
            string firmaNueva = sbFirma.ToString();

            if (firmaNueva != _firmaCatalogoTab3)
            {
                _firmaCatalogoTab3 = firmaNueva;
                for (int i = _contenedorFilasPlataformas.childCount - 1; i >= 0; i--)
                {
                    Destroy(_contenedorFilasPlataformas.GetChild(i).gameObject);
                }
                _switchesPlataformasDinamicos.Clear();

                // 3 columnas compactas para que las plataformas sean más pequeñas, ordenadas y legibles en PC y móvil
                for (int i = 0; i < entradas.Count; i += 3)
                {
                    Transform row = CrearFilaDosColumnas(_contenedorFilasPlataformas, $"Fila_Plat_{i / 3}");

                    for (int col = 0; col < 3; col++)
                    {
                        int idx = i + col;
                        if (idx < entradas.Count)
                        {
                            SwitchUI sw = CrearTarjetaEntradaPlataforma(row, entradas[idx]);
                            _switchesPlataformasDinamicos.Add(sw);
                        }
                        else
                        {
                            CrearEspaciadorColumna(row, 86f);
                        }
                    }
                }
            }

            bool tieneExcl = LanzamientosJuegos.ObtenerContratoExclusivoActivo(exclusividadManager, out Empresas contratoExcl);
            string empExcl = tieneExcl ? contratoExcl.nombreEmpresa : "";
            var datosProy = logicaVideoJuegos != null ? logicaVideoJuegos.ProyectoActualEnConfiguracion : null;
            ResumenExigenciaGraficaProyecto resExig = PotenciaGraficaHardware.CalcularExigenciaProyecto(datosProy, ano);
            bool buenaOpt = datosProy?.calidadTecnica != null &&
                            datosProy.calidadTecnica.optimizacionHardware != NivelOptimizacionHardware.Estandar;

            for (int i = 0; i < entradas.Count && i < _switchesPlataformasDinamicos.Count; i++)
            {
                EntradaPlataformaUI e = entradas[i];
                SwitchUI sw = _switchesPlataformasDinamicos[i];

                if (e.esConsola && e.consola != null)
                {
                    DatosConsola c = e.consola;
                    bool esDevKit = exclusividadManager != null && exclusividadManager.TieneDevKitActivoParaConsola(c.idConsola, out _);
                    bool proximaASalir = !esDevKit && LanzamientosJuegos.EstaProximaASalirDelMercado(c, fecha);
                    bool finDeCiclo = !esDevKit && c.EvaluarEstadoEnFecha(fecha) == EstadoCicloConsola.FinDeCicloProximo;
                    long baseActiva = c.CalcularBaseInstaladaActiva(fecha, incluirProyeccionDevKit: esDevKit);
                    string baseCorto = SistemaHype.FormatearFansCorto(baseActiva);
                    EvaluacionHardwarePlataforma evHw = PotenciaGraficaHardware.EvaluarConsola(c, resExig.exigenciaTotal, buenaOpt);
                    AplicarDatosHardwareATarjeta(sw, evHw);

                    sw.titulo.text = esDevKit ? $"{c.nombreConsola}  •  {DatosConsola.EtiquetaDevKitLanzamiento}" : c.nombreConsola;
                    sw.meta.text = esDevKit
                        ? $"{c.nombreEmpresa} • Estreno: {c.ObtenerTextoLanzamiento()}"
                        : $"{c.nombreEmpresa} • +{IdiomaDoblajeJuegos.FormatearCostoCorto(c.costoLicenciaUSD)} • +{c.semanasPorteo}s";

                    if (esDevKit)
                    {
                        sw.descripcion.text = $"{DatosConsola.EtiquetaDevKitLanzamiento} • Acceso anticipado por exclusividad (sin licencia).";
                    }
                    else if (proximaASalir)
                    {
                        sw.descripcion.text = finDeCiclo
                            ? $"Fin de ciclo (-30%) • Cierre: {c.ObtenerTextoRetiro()} • {LanzamientosJuegos.MensajeSalidaProxima}"
                            : $"Cierre: {c.ObtenerTextoRetiro()} • {LanzamientosJuegos.MensajeSalidaProxima}";
                    }
                    else if (finDeCiclo)
                    {
                        sw.descripcion.text = $"{DatosConsola.EtiquetaFinDeCicloProximo} (-30% ventas) • Cierre: {c.ObtenerTextoRetiro()}";
                    }
                    else
                    {
                        sw.descripcion.text = $"Salida: {c.ObtenerTextoLanzamiento()} • Cierre: {c.ObtenerTextoRetiro()} • Base activa: {baseCorto}";
                    }

                    bool esDeExclusiva = tieneExcl &&
                        (!string.IsNullOrWhiteSpace(contratoExcl.idConsolaObjetivo)
                            ? c.CoincideId(contratoExcl.idConsolaObjetivo)
                            : c.PerteneceAEmpresa(empExcl));

                    bool compatibleMotor = MotoresGraficos.EvaluarCompatibilidadConsolaConProyecto(datosProy, c, out string motivoIncompMotor);
                    if (!compatibleMotor && l.EstaConsolaSeleccionada(c.idConsola))
                    {
                        l.EstablecerConsolaSeleccionada(c.idConsola, false);
                    }

                    if (!compatibleMotor)
                    {
                        sw.descripcion.text = motivoIncompMotor;
                        sw.bloqueado = true;
                        sw.activo = false;
                        sw.boton.interactable = false;
                        sw.txtBoton.text = "INCOMPATIBLE POR MOTOR";
                    }
                    else if (tieneExcl)
                    {
                        sw.bloqueado = !esDeExclusiva;
                        sw.activo = esDeExclusiva && l.EstaConsolaSeleccionada(c.idConsola);
                        sw.boton.interactable = esDeExclusiva;
                        sw.txtBoton.text = esDeExclusiva
                            ? (esDevKit ? "DEVKIT ACTIVO" : (sw.activo ? $"EXCLUSIVA ({empExcl.ToUpperInvariant()})" : "DESACTIVADO"))
                            : "BLOQUEADA POR EXCLUSIVIDAD";
                    }
                    else
                    {
                        sw.bloqueado = false;
                        sw.activo = l.EstaConsolaSeleccionada(c.idConsola);
                        sw.boton.interactable = true;
                        sw.txtBoton.text = sw.activo ? "ACTIVADO" : "DESACTIVADO";
                    }
                }
                else
                {
                    DefinicionPlataforma def = LanzamientosJuegos.ObtenerDefinicionPlataforma(e.platFija);
                    EvaluacionHardwarePlataforma evHw = e.platFija == PlataformaLanzamiento.PC
                        ? PotenciaGraficaHardware.EvaluarPC(ano, resExig.exigenciaTotal, buenaOpt)
                        : PotenciaGraficaHardware.EvaluarMovil(e.platFija, ano, resExig.exigenciaTotal, buenaOpt);
                    AplicarDatosHardwareATarjeta(sw, evHw);

                    sw.titulo.text = LanzamientosJuegos.ObtenerNombrePlataformaAbierta(e.platFija);
                    string costoLabel = e.platFija == PlataformaLanzamiento.PC
                        ? "Sin licencia"
                        : $"+{IdiomaDoblajeJuegos.FormatearCostoCorto(def.costoLicenciaYPorteoUSD)} • +{def.semanasExtraPorteo}s";
                    sw.meta.text = $"Desde {def.anoDesbloqueo} • {costoLabel}";
                    sw.descripcion.text = e.platFija == PlataformaLanzamiento.PC
                        ? $"Ecosistema abierto sin licencia de consola. Mercado potencial: x{def.multiplicadorMercado:0.00}."
                        : $"Tienda móvil disponible. Multiplica mercado potencial en +x{def.multiplicadorMercado:0.00}.";

                    string motivoMovilCard = "";
                    bool esMovilIncomp = e.platFija != PlataformaLanzamiento.PC &&
                        !MotoresGraficos.EvaluarCompatibilidadMovilConProyecto(datosProy, out motivoMovilCard);
                    if (esMovilIncomp && l.EstaPlataformaActiva(e.platFija))
                    {
                        l.EstablecerPlataformaActiva(e.platFija, false);
                    }

                    if (esMovilIncomp)
                    {
                        sw.descripcion.text = motivoMovilCard;
                        sw.bloqueado = true;
                        sw.activo = false;
                        sw.boton.interactable = false;
                        sw.txtBoton.text = "INCOMPATIBLE POR MOTOR";
                    }
                    else if (tieneExcl)
                    {
                        sw.bloqueado = true;
                        sw.activo = false;
                        sw.boton.interactable = false;
                        sw.txtBoton.text = "BLOQUEADA POR EXCLUSIVIDAD";
                    }
                    else
                    {
                        sw.bloqueado = false;
                        sw.activo = l.EstaPlataformaActiva(e.platFija);
                        sw.boton.interactable = true;
                        sw.txtBoton.text = sw.activo ? "ACTIVADO" : "DESACTIVADO";
                    }
                }
            }

            // Actualizar barra inferior de aviso si alguna consola sale del mercado en <= 12 meses
            if (_barraAvisoSalidaProximaObj != null && _barraAvisoSalidaProximaText != null)
            {
                List<DatosConsola> proximas = LanzamientosJuegos.ObtenerConsolasProximasASalir(consolasJuego, fecha);
                if (proximas.Count > 0)
                {
                    List<string> nombres = new List<string>(proximas.Count);
                    for (int i = 0; i < proximas.Count; i++)
                    {
                        nombres.Add($"{proximas[i].nombreConsola} ({proximas[i].ObtenerTextoRetiro()})");
                    }

                    _barraAvisoSalidaProximaText.text =
                        $"{string.Join("  •  ", nombres)}  —  {LanzamientosJuegos.MensajeSalidaProxima}";
                    _barraAvisoSalidaProximaObj.SetActive(true);
                }
                else
                {
                    _barraAvisoSalidaProximaObj.SetActive(false);
                }
            }
        }

        private static void AplicarDatosHardwareATarjeta(SwitchUI sw, EvaluacionHardwarePlataforma ev)
        {
            if (sw == null || !sw.tieneBarraHardware) return;
            sw.semaforoHardware = ev.semaforo;
            sw.ratioCargaVisual = Mathf.Clamp01(ev.ratioCarga);

            if (sw.fillBarraHardwareRect != null)
            {
                sw.fillBarraHardwareRect.anchorMax = new Vector2(Mathf.Clamp(ev.ratioCarga, 0.06f, 1f), 1f);
            }
            if (sw.txtEstadoHardware != null)
            {
                string etiquetaPot = ev.esPC ? $"Ref. PC {ev.potenciaHardware}" : $"Pot. {ev.potenciaHardware}";
                sw.txtEstadoHardware.text = $"{ev.etiquetaSemaforo}  •  Carga {ev.exigenciaJuego} / {etiquetaPot}";
            }
        }

        private SwitchUI CrearTarjetaEntradaPlataforma(Transform row, EntradaPlataformaUI entrada)
        {
            SwitchUI sw;
            if (entrada.esConsola && entrada.consola != null)
            {
                string idC = entrada.consola.idConsola;
                sw = CrearTarjetaSwitch(row, entrada.consola.nombreConsola, "", "", 86f, () => ToggleConsolaIndividual(idC));
                _todosSwitches.Remove(sw);
            }
            else
            {
                PlataformaLanzamiento pf = entrada.platFija;
                sw = CrearTarjetaSwitch(row, pf.ToString(), "", "", 86f, () => TogglePlataformaFija(pf));
                _todosSwitches.Remove(sw);
            }

            AgregarFilaSemaforoHardware(sw);
            return sw;
        }

        private void AgregarFilaSemaforoHardware(SwitchUI sw)
        {
            if (sw == null || sw.fondo == null || sw.boton == null) return;
            Transform cardTransform = sw.fondo.transform;

            GameObject hwRow = new GameObject("FilaSemaforoHardware", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            hwRow.transform.SetParent(cardTransform, false);
            // Colocar justo encima del botón ACTIVADO / DESACTIVADO
            hwRow.transform.SetSiblingIndex(Mathf.Max(0, sw.boton.transform.GetSiblingIndex()));
            LayoutElement hwLe = hwRow.GetComponent<LayoutElement>();
            hwLe.minHeight = 16f;
            hwLe.preferredHeight = 16f;
            hwLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = hwRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            // Indicador de semáforo (píldora verde/amarilla/roja)
            GameObject dotObj = new GameObject("IndicadorSemaforo", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            dotObj.transform.SetParent(hwRow.transform, false);
            LayoutElement dotLe = dotObj.GetComponent<LayoutElement>();
            dotLe.preferredWidth = 10f;
            dotLe.minWidth = 10f;
            dotLe.preferredHeight = 10f;
            Image dotImg = dotObj.GetComponent<Image>();
            dotImg.raycastTarget = false;

            // Mini barra visual de carga vs potencia
            GameObject trackObj = new GameObject("TrackHardware", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trackObj.transform.SetParent(hwRow.transform, false);
            LayoutElement trackLe = trackObj.GetComponent<LayoutElement>();
            trackLe.preferredWidth = 76f;
            trackLe.minWidth = 60f;
            trackLe.preferredHeight = 8f;
            Image trackImg = trackObj.GetComponent<Image>();
            trackImg.raycastTarget = false;

            GameObject fillObj = new GameObject("FillHardware", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(trackObj.transform, false);
            RectTransform fillRt = fillObj.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(0.5f, 1f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = fillObj.GetComponent<Image>();
            fillImg.raycastTarget = false;

            // Texto compacto de semáforo y carga/potencia
            TextMeshProUGUI txtHw = CrearTexto(hwRow.transform, "TxtEstadoHardware", "ÓPTIMO", 9.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            txtHw.enableAutoSizing = true;
            txtHw.fontSizeMin = 8f;
            txtHw.fontSizeMax = 9.5f;
            LayoutElement txtLe = txtHw.gameObject.AddComponent<LayoutElement>();
            txtLe.flexibleWidth = 1f;
            txtLe.preferredHeight = 15f;

            sw.tieneBarraHardware = true;
            sw.indicadorSemaforo = dotImg;
            sw.trackBarraHardware = trackImg;
            sw.fillBarraHardwareRect = fillRt;
            sw.fillBarraHardwareImg = fillImg;
            sw.txtEstadoHardware = txtHw;
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarDatosYVisual()
        {
            if (!_uiConstruida || logicaVideoJuegos == null) return;

            var datos = logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            var l = datos.lanzamiento ?? new DatosLanzamientoProyecto();
            var res = datos.resumenLanzamiento;
            int ano = logicaVideoJuegos.AnoActualJuego;

            _subtituloHeaderText.text = $"{datos.nombreVideojuego}  •  {datos.nombreTematica}  •  {datos.nombreGenero}  •  {datos.nombreDimension}  •  Clasif: {datos.etiquetaClasificacionUI}";

            // Aviso dinámico superior
            if (!string.IsNullOrEmpty(_mensajeFeedback))
            {
                _avisoSeccionText.text = _mensajeFeedback;
            }
            else if (_tabActual == SubPestanaLanzamiento.ModeloVentaYFormato)
            {
                EpocaPreciosMercado epoca = PreciosPorEpoca.ObtenerEpocaPorAno(ano);
                string colTxt = l.activarEdicionColeccionista ? $" • Coleccionista: +{res.bonoGananciasFansPrimerMesPorcentaje:0}%" : "";
                _avisoSeccionText.text = $"Año {ano} ({epoca.FormatearEtiquetaPeriodo()}) • {epoca.FormatearResumenBandas()} • Fab: ${res.costoFabricacionPorCopiaUSD:0.#}/u{colTxt} • Campañas: {l.ContarCampanasActivas()}/7 (+{res.bonoHypeMarketingPorcentaje:0}% Hype).";
            }
            else
            {
                ResumenHardwareProyectoCompleto resHw = PotenciaGraficaHardware.EvaluarProyectoCompleto(datos, ano, consolasJuego);
                string alertaHw = resHw.cantidadRojos > 0
                    ? $"  •  ⚠ {resHw.resumenAvisoResenas} (penaliza rendimiento y ventas)"
                    : (resHw.cantidadAmarillos > 0
                        ? $"  •  Exigencia {resHw.exigencia.exigenciaTotal}/100 ({resHw.cantidadAmarillos} al límite)"
                        : $"  •  Exigencia gráfica {resHw.exigencia.exigenciaTotal}/100 (Óptimo)");

                if (!string.IsNullOrEmpty(res.empresaExclusivaActiva))
                {
                    _avisoSeccionText.text = $"Exclusiva {res.empresaExclusivaActiva} • Mercado x{res.multiplicadorMercadoTotal:0.00}{alertaHw}";
                }
                else
                {
                    _avisoSeccionText.text = $"Año {ano} • Plataformas: {res.plataformasActivas} • Mercado x{res.multiplicadorMercadoTotal:0.00}{alertaHw}";
                }
            }

            // Pestaña 1: Modelo de Venta y Formato
            bool permiteF2P = LanzamientosJuegos.PermiteFreeToPlay(datos.juegoComoServicio);
            _selModeloPrecio.valor.text = LanzamientosJuegos.FormatearModeloPrecio(l.modeloPrecio);
            _selModeloPrecio.btnPrev.interactable = (int)l.modeloPrecio > 0;
            _selModeloPrecio.btnNext.interactable = (int)l.modeloPrecio < 1;
            _selModeloPrecio.subtexto.text = permiteF2P
                ? "Juego como Servicio activo: puedes elegir Pago Premium o Free-to-Play."
                : "Free-to-Play bloqueado (requiere activar Juego como Servicio en Pestaña 5).";

            bool esF2P = l.modeloPrecio == ModeloPrecioJuego.FreeToPlay;
            int minPrecioAno = res.precioMinimoAnoUSD > 0 ? res.precioMinimoAnoUSD : LanzamientosJuegos.ObtenerPrecioMinimoPorAno(ano);
            ResultadoEvaluacionPrecio evalPrecio = PreciosPorEpoca.EvaluarPrecio(l.precioVentaUSD, ano, datos.escalaProduccion, l.modeloPrecio);
            _selPrecioUSD.atenuado = esF2P;
            _selPrecioUSD.valor.text = esF2P
                ? "$0 USD (Free-to-Play)"
                : $"${l.precioVentaUSD} USD  •  {evalPrecio.etiquetaNivel}";
            _selPrecioUSD.btnPrev.interactable = !esF2P && l.precioVentaUSD > minPrecioAno;
            _selPrecioUSD.btnNext.interactable = !esF2P && l.precioVentaUSD < res.precioMaximoAnoUSD;
            _selPrecioUSD.subtexto.text = esF2P
                ? "Acceso gratuito: los ingresos provienen de tu modelo de Juego como Servicio."
                : $"Rango {evalPrecio.periodoTexto}: ${minPrecioAno}–${res.precioMaximoAnoUSD} USD  •  {evalPrecio.etiquetaImpacto}.";

            _selFormato.valor.text = LanzamientosJuegos.FormatearFormatoDistribucion(l.formatoDistribucion);
            _selFormato.btnPrev.interactable = (int)l.formatoDistribucion > 0;
            _selFormato.btnNext.interactable = (int)l.formatoDistribucion < 2;
            _selFormato.subtexto.text = ano >= LanzamientosJuegos.AnoFormatoDigital
                ? "Formato Digital disponible (Steam / XBLA / PS Store): elimina costo físico."
                : $"Formato Digital disponible a partir del año {LanzamientosJuegos.AnoFormatoDigital}.";

            _swColeccionista.activo = l.activarEdicionColeccionista;
            _swColeccionista.bloqueado = false;
            _swColeccionista.txtBoton.text = l.activarEdicionColeccionista ? "ACTIVADO (+$225K)" : "DESACTIVADO";

            if (_panelExtrasColeccionista != null)
            {
                _panelExtrasColeccionista.SetActive(l.activarEdicionColeccionista);
            }
            ActualizarSwitchSimple(_swArtbook, l.extraArtbook);
            ActualizarSwitchSimple(_swBandaSonoraCD, l.extraBandaSonoraCD);
            ActualizarSwitchSimple(_swSteelbook, l.extraSteelbook);
            ActualizarSwitchSimple(_swFigura, l.extraFiguraColeccion);

            // Pestaña 2: Marketing Inicial
            foreach (var def in LanzamientosJuegos.CatalogoMarketing)
            {
                if (!_switchesMarketing.TryGetValue(def.tipo, out SwitchUI sw)) continue;
                bool disp = ano >= def.anoDesbloqueo;
                sw.bloqueado = !disp;
                sw.activo = disp && l.EstaCampanaActiva(def.tipo);
                sw.boton.interactable = disp;
                sw.txtBoton.text = !disp
                    ? $"DISPONIBLE EN {def.anoDesbloqueo}"
                    : (sw.activo ? "ACTIVADO" : "DESACTIVADO");
            }

            // Pestaña 3: Consolas individuales activas en la fecha exacta (cierre automático y sin futuras)
            ReconstruirYActualizarPestana3(l, ano, logicaVideoJuegos.FechaActualJuego);

            // Footer
            DesgloseHypeProyecto dh = logicaVideoJuegos.DesgloseHypeActual;
            int hypePct = Mathf.RoundToInt(logicaVideoJuegos.PorcentajeHypeActual);
            string interesadosCorto = SistemaHype.FormatearFansCorto(logicaVideoJuegos.UsuariosInteresadosActuales);
            string techoCorto = SistemaHype.FormatearFansCorto(dh.techoUsuariosInteresados);
            string origenTecho = dh.usaTechoPorBaseInstalada
                ? $"Exclusivo 15% {(!string.IsNullOrEmpty(dh.nombreConsolaExclusivaTecho) ? dh.nombreConsolaExclusivaTecho : "consola")}"
                : $"escala {datos.siglaEscalaProduccion}";
            string extraPlatTxt = dh.usuariosPorPlataformasExtra > 0L
                ? $" (+{SistemaHype.FormatearFansCorto(dh.usuariosPorPlataformasExtra)} multiplat.)"
                : "";
            _resumenCostoEscalaText.text = $"ESCALA: {datos.siglaEscalaProduccion}  •  TOTAL: ${datos.costoTotalEstimadoUSD:N0} USD  •  Hype: {hypePct}% ({interesadosCorto}/{techoCorto})";
            _resumenDesgloseText.text =
                $"Techo Hype ({origenTecho}){extraPlatTxt} | Lanzamiento: +${datos.costoLanzamientoUSD:N0} | {datos.semanasTotalesEstimadas} sem.";

            bool puedeIniciar = logicaVideoJuegos.ValidarOpcionesDesbloqueadasParaDesarrollo(out _);
            if (_btnIniciarDesarrollo != null) _btnIniciarDesarrollo.interactable = puedeIniciar;

            if (_panelesTab[0] != null && _panelesTab[0].activeInHierarchy)
            {
                ScrollRect sr0 = _panelesTab[0].GetComponent<ScrollRect>();
                if (sr0 != null && sr0.content != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(sr0.content);
                }
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesTab[0].GetComponent<RectTransform>());
            }

            AplicarTemaVisual();
        }

        private static void ActualizarSwitchSimple(SwitchUI sw, bool activo)
        {
            if (sw == null) return;
            sw.bloqueado = false;
            sw.activo = activo;
            sw.txtBoton.text = activo ? "ACTIVADO" : "DESACTIVADO";
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _avisoSeccionText.color = p.topAccentStripColor;

            int activa = _tabActual == SubPestanaLanzamiento.ModeloVentaYFormato ? 0 : 1;
            for (int i = 0; i < 2; i++)
            {
                bool esActiva = i == activa;
                EstiloBoton(_btnsTabSuperior[i], _bgsTabSuperior[i], _txtsTabSuperior[i],
                    esActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                    esActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                    p.cardUnlockedPressedBg,
                    esActiva ? p.paginationActiveText : p.paginationInactiveText);
            }

            Color bgCab = Color.Lerp(p.modalPanelBackground, p.cardUnlockedBg, 0.55f);
            for (int i = 0; i < _cabecerasSeccion.Count; i++)
            {
                CabeceraSeccionLanzUI cab = _cabecerasSeccion[i];
                if (cab.fondo != null) cab.fondo.color = bgCab;
                if (cab.franja != null) cab.franja.color = p.topAccentStripColor;
                if (cab.titulo != null) cab.titulo.color = p.cardUnlockedTitleText;
            }

            for (int i = 0; i < _todosSelectores.Count; i++)
            {
                SelectorUI s = _todosSelectores[i];
                s.fondo.color = s.atenuado ? p.cardLockedBg : p.cardUnlockedBg;
                s.titulo.color = s.atenuado ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                s.subtexto.color = p.cardUnlockedDescText;
                s.valor.color = s.atenuado ? p.cardUnlockedDescText : p.topAccentStripColor;
                EstiloBoton(s.btnPrev, s.bgPrev, s.txtPrev, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(s.btnNext, s.bgNext, s.txtNext, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            }

            for (int i = 0; i < _todosSwitches.Count; i++)
            {
                AplicarTemaASwitch(_todosSwitches[i], p);
            }
            for (int i = 0; i < _switchesPlataformasDinamicos.Count; i++)
            {
                AplicarTemaASwitch(_switchesPlataformasDinamicos[i], p);
            }

            if (_barraAvisoSalidaProximaBg != null && _barraAvisoSalidaProximaText != null)
            {
                _barraAvisoSalidaProximaBg.color = p.cardLockedBg;
                _barraAvisoSalidaProximaText.color = p.topAccentStripColor;
            }

            _resumenCostoEscalaText.color = p.topAccentStripColor;
            _resumenDesgloseText.color = p.headerSubtitleColor;
            EstiloBoton(_btnAtras, _bgBtnAtras, _txtBtnAtras, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            EstiloBoton(_btnIniciarDesarrollo, _bgBtnIniciar, _txtBtnIniciar, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        private static void AplicarTemaASwitch(SwitchUI sw, GameCreationModalPalette p)
        {
            if (sw == null || sw.fondo == null) return;
            sw.fondo.color = sw.bloqueado ? p.cardLockedBg : p.cardUnlockedBg;
            sw.titulo.color = sw.bloqueado ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
            if (sw.meta != null) sw.meta.color = sw.bloqueado ? p.cardUnlockedDescText : p.topAccentStripColor;
            if (sw.descripcion != null) sw.descripcion.color = p.cardUnlockedDescText;

            if (sw.tieneBarraHardware)
            {
                Color colSem = PotenciaGraficaHardware.ObtenerColorSemaforo(sw.semaforoHardware);
                Color trackHw = p.isCoffeeCreamTheme
                    ? new Color(0.22f, 0.14f, 0.09f, 0.20f)
                    : new Color(0.04f, 0.07f, 0.14f, 0.78f);

                if (sw.indicadorSemaforo != null) sw.indicadorSemaforo.color = colSem;
                if (sw.trackBarraHardware != null) sw.trackBarraHardware.color = trackHw;
                if (sw.fillBarraHardwareImg != null) sw.fillBarraHardwareImg.color = colSem;
                if (sw.txtEstadoHardware != null) sw.txtEstadoHardware.color = colSem;
            }

            if (sw.bloqueado)
            {
                EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton, p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
            }
            else
            {
                EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton,
                    sw.activo ? p.paginationActiveBg : p.cardLockedBg,
                    sw.activo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                    p.cardUnlockedPressedBg,
                    sw.activo ? p.paginationActiveText : p.cardUnlockedDescText);
            }
        }

        // =====================================================================
        // HELPERS UI (2 COLUMNAS 50/50)
        // =====================================================================

        private static Transform CrearColumnaSeccion(Transform parent, string nombre, float pesoAncho)
        {
            GameObject col = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            LayoutElement le = col.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = pesoAncho;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return col.transform;
        }

        private void CrearEncabezadoSeccion(Transform parent, string titulo)
        {
            GameObject header = new GameObject($"Sec_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(parent, false);
            LayoutElement hLe = header.GetComponent<LayoutElement>();
            hLe.minHeight = 24f;
            hLe.preferredHeight = 24f;
            hLe.flexibleHeight = 0f;
            Image bg = header.GetComponent<Image>();
            bg.raycastTarget = false;

            HorizontalLayoutGroup hlg = header.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 8, 0, 0);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(header.transform, false);
            strip.GetComponent<LayoutElement>().preferredWidth = 3.5f;
            Image franja = strip.GetComponent<Image>();
            franja.raycastTarget = false;

            TextMeshProUGUI txt = CrearTexto(header.transform, "TituloSec", titulo, 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _cabecerasSeccion.Add(new CabeceraSeccionLanzUI { fondo = bg, franja = franja, titulo = txt });
        }

        private static GameObject CrearContenedorVertical(Transform parent, string nombre, float spacing)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup));
            obj.transform.SetParent(parent, false);
            EstirarRect(obj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = obj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return obj;
        }

        private static Transform CrearFilaDosColumnas(Transform parent, string nombre)
        {
            GameObject row = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.UpperCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            return row.transform;
        }

        private static void CrearEspaciadorColumna(Transform parent, float altura)
        {
            GameObject sp = new GameObject("EspaciadorColDer", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(parent, false);
            LayoutElement le = sp.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.minHeight = altura;
            le.preferredHeight = altura;
            le.flexibleHeight = 0f;
        }

        private SelectorUI CrearTarjetaSelector(Transform parent, string titulo, string subtexto, float altura, Action onPrev, Action onNext)
        {
            GameObject card = new GameObject($"Sel_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = altura;
            le.minHeight = altura;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 5, 5);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 16f;
            titLe.preferredHeight = 16f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI lblSub = CrearTexto(card.transform, "Subtexto", subtexto, 9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblSub.textWrappingMode = TextWrappingModes.Normal;
            lblSub.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement subLe = lblSub.gameObject.AddComponent<LayoutElement>();
            subLe.minHeight = 16f;
            subLe.preferredHeight = 16f;
            subLe.flexibleHeight = 0f;

            GameObject selRow = new GameObject("FilaSelector", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            selRow.transform.SetParent(card.transform, false);
            LayoutElement selLe = selRow.GetComponent<LayoutElement>();
            selLe.minHeight = 24f;
            selLe.preferredHeight = 24f;
            selLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = selRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            CrearBoton(selRow.transform, "BtnPrev", "<", 12.5f, FontStyles.Bold, out Button bPrev, out Image bgP, out TextMeshProUGUI tP);
            LayoutElement prevLe = bPrev.gameObject.AddComponent<LayoutElement>();
            prevLe.preferredWidth = 34f;
            prevLe.flexibleHeight = 0f;
            bPrev.onClick.AddListener(() => onPrev?.Invoke());

            TextMeshProUGUI lblVal = CrearTexto(selRow.transform, "Valor", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblVal.enableAutoSizing = true;
            lblVal.fontSizeMin = 9f;
            lblVal.fontSizeMax = 11.5f;
            LayoutElement valLe = lblVal.gameObject.AddComponent<LayoutElement>();
            valLe.flexibleWidth = 1f;
            valLe.flexibleHeight = 0f;

            CrearBoton(selRow.transform, "BtnNext", ">", 12.5f, FontStyles.Bold, out Button bNext, out Image bgN, out TextMeshProUGUI tN);
            LayoutElement nextLe = bNext.gameObject.AddComponent<LayoutElement>();
            nextLe.preferredWidth = 34f;
            nextLe.flexibleHeight = 0f;
            bNext.onClick.AddListener(() => onNext?.Invoke());

            var ui = new SelectorUI
            {
                fondo = card.GetComponent<Image>(),
                titulo = lblTit,
                subtexto = lblSub,
                valor = lblVal,
                btnPrev = bPrev,
                bgPrev = bgP,
                txtPrev = tP,
                btnNext = bNext,
                bgNext = bgN,
                txtNext = tN
            };
            _todosSelectores.Add(ui);
            return ui;
        }

        private SwitchUI CrearTarjetaSwitch(Transform parent, string titulo, string meta, string desc, float altura, Action onClick)
        {
            GameObject card = new GameObject($"Sw_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = altura;
            le.minHeight = altura;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 5, 5);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject topRow = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(card.transform, false);
            LayoutElement topLe = topRow.GetComponent<LayoutElement>();
            topLe.minHeight = 16f;
            topLe.preferredHeight = 16f;
            topLe.flexibleHeight = 0f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 6f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTit = CrearTexto(topRow.transform, "Titulo", titulo, 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTit.enableAutoSizing = true;
            lblTit.fontSizeMin = 9f;
            lblTit.fontSizeMax = 12f;
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.flexibleWidth = 1f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI lblMeta = CrearTexto(topRow.transform, "Meta", meta, 9.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement metaLe = lblMeta.gameObject.AddComponent<LayoutElement>();
            metaLe.preferredWidth = 170f;
            metaLe.minWidth = 100f;
            metaLe.flexibleHeight = 0f;

            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion", desc, 9.2f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = lblDesc.gameObject.AddComponent<LayoutElement>();
            descLe.minHeight = 16f;
            descLe.preferredHeight = 16f;
            descLe.flexibleHeight = 0f;

            CrearBoton(card.transform, "BtnSwitch", "DESACTIVADO", 10.5f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            LayoutElement btnLe = btn.gameObject.AddComponent<LayoutElement>();
            btnLe.minHeight = 22f;
            btnLe.preferredHeight = 22f;
            btnLe.flexibleHeight = 0f;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var sw = new SwitchUI
            {
                fondo = card.GetComponent<Image>(),
                titulo = lblTit,
                meta = lblMeta,
                descripcion = lblDesc,
                boton = btn,
                bgBoton = bg,
                txtBoton = txt
            };
            _todosSwitches.Add(sw);
            return sw;
        }

        private SwitchUI CrearTarjetaSwitchCompacta(Transform parent, string titulo, string meta, Action onClick)
        {
            GameObject card = new GameObject($"Extra_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = 42f;
            le.minHeight = 42f;
            le.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = card.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(12, 10, 6, 6);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTit.enableAutoSizing = true;
            lblTit.fontSizeMin = 9f;
            lblTit.fontSizeMax = 11.5f;
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.flexibleWidth = 1f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI lblMeta = CrearTexto(card.transform, "Meta", meta, 9.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement metaLe = lblMeta.gameObject.AddComponent<LayoutElement>();
            metaLe.preferredWidth = 82f;
            metaLe.flexibleHeight = 0f;

            CrearBoton(card.transform, "BtnSwitch", "DESACTIVADO", 10.5f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            LayoutElement btnLe = btn.gameObject.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 114f;
            btnLe.flexibleHeight = 0f;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var sw = new SwitchUI
            {
                fondo = card.GetComponent<Image>(),
                titulo = lblTit,
                meta = lblMeta,
                boton = btn,
                bgBoton = bg,
                txtBoton = txt
            };
            _todosSwitches.Add(sw);
            return sw;
        }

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

        private void CrearBoton(Transform parent, string nombre, string texto, float tamano, FontStyles estilo, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Texto", texto, tamano, estilo, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 6f, 2f, 6f, 2f);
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
                cb.disabledColor = normal;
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
