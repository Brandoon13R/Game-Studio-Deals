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
    /// Pantalla modal grande con pestañas superiores (1. Historia y Narrativa | 2. Calidad Gráfica)
    /// y 3 sub-pestañas laterales en cada sección para organizar todas las opciones sin saturar la pantalla.
    /// </summary>
    public class InterfazProduccionAvanzada : MonoBehaviour
    {
        private enum PestanaPrincipal
        {
            Historia = 0,
            CalidadGrafica = 1,
            MusicaYAudio = 2,
            IdiomasDoblaje = 3,
            MecanicasYSistemas = 4,
            CalidadTecnica = 5,
            MundoProgresion = 6
        }

        private class FilaSelectorUI
        {
            public GameObject rootObj;
            public LayoutElement layoutFila;
            public Image fondoFila;
            public TextMeshProUGUI etiquetaTitulo;
            public TextMeshProUGUI etiquetaValor;
            public Button botonAnterior;
            public Button botonSiguiente;
            public Image fondoBtnAnterior;
            public Image fondoBtnSiguiente;
            public TextMeshProUGUI textoBtnAnterior;
            public TextMeshProUGUI textoBtnSiguiente;
            public Button botonDesbloquear;
            public Image fondoBtnDesbloquear;
            public TextMeshProUGUI textoBtnDesbloquear;
            public Action accionDesbloquearActual;
            public EstadoDesbloqueoOpcion estadoDesbloqueo = EstadoDesbloqueoOpcion.Desbloqueado;
            public bool botonDesbloquearAsequible = true;

            // Soporte opcional para barras escalonadas interactivas (Pestaña 2: Gráficos)
            public bool esBarraGrafica;
            public string claveGrafica;
            public int totalSegmentosBarra;
            public int nivelBarraActual;
            public int nivelBarraMinimo;
            public int nivelBarraMaximo;
            public Image[] segmentosBarra;
            public Button[] botonesSegmentoBarra;
        }

        private class FilaSwitchUI
        {
            public GameObject rootObj;
            public Image fondoFila;
            public TextMeshProUGUI etiquetaTitulo;
            public Button botonSwitch;
            public Image fondoSwitch;
            public TextMeshProUGUI textoSwitch;
            public bool estadoActivo;
            public bool requiereDesbloqueo;
            public bool desbloqueoAsequible = true;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private InterfazNombreJuego interfazNombreJuego;
        [SerializeField] private InterfazEtapaLanzamiento interfazEtapaLanzamiento;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private MenuThemeController themeController;

        // Estructura base
        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;
        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        // Pestañas superiores
        private Button _btnTabHistoria;
        private Image _bgTabHistoria;
        private TextMeshProUGUI _txtTabHistoria;
        private Button _btnTabGraficos;
        private Image _bgTabGraficos;
        private TextMeshProUGUI _txtTabGraficos;
        private Button _btnTabAudio;
        private Image _bgTabAudio;
        private TextMeshProUGUI _txtTabAudio;
        private Button _btnTabDoblaje;
        private Image _bgTabDoblaje;
        private TextMeshProUGUI _txtTabDoblaje;
        private Button _btnTabMecanicas;
        private Image _bgTabMecanicas;
        private TextMeshProUGUI _txtTabMecanicas;
        private Button _btnTabTecnica;
        private Image _bgTabTecnica;
        private TextMeshProUGUI _txtTabTecnica;
        private Button _btnTabMundo;
        private Image _bgTabMundo;
        private TextMeshProUGUI _txtTabMundo;

        // Barra lateral (hasta 3 sub-pestañas; Audio, Doblaje, Mecánicas, QA y Mundo usan 2)
        private Image _sidebarFondoImage;
        private readonly Button[] _btnsSubTab = new Button[3];
        private readonly Image[] _bgsSubTab = new Image[3];
        private readonly TextMeshProUGUI[] _txtsSubTab = new TextMeshProUGUI[3];

        // Paneles de contenido (3 Historia + 3 Gráficos + 2 Audio + 2 Doblaje + 2 Mecánicas + 2 QA + 2 Mundo)
        private readonly GameObject[] _panelesHistoria = new GameObject[3];
        private readonly GameObject[] _panelesGraficos = new GameObject[3];
        private readonly GameObject[] _panelesAudio = new GameObject[2];
        private readonly GameObject[] _panelesDoblaje = new GameObject[2];
        private InterfazMecanicasSistemas _interfazMecanicas;
        private GameObject _panelMecanicasSub1;
        private GameObject _panelMecanicasSub2;
        private InterfazCalidadTecnica _interfazTecnica;
        private GameObject _panelTecnicaSub1;
        private GameObject _panelTecnicaSub2;
        private InterfazMundoProgresion _interfazMundo;
        private GameObject _panelMundoSub1;
        private GameObject _panelMundoSub2;
        private TextMeshProUGUI _avisoReglasText;

        // Controles Historia
        private TMP_InputField _inputSinopsis;
        private Image _bgInputSinopsis;
        private TextMeshProUGUI _txtInputSinopsis;
        private TextMeshProUGUI _placeholderSinopsis;
        private TextMeshProUGUI _etiquetaSinopsis;
        private FilaSelectorUI _filaEpoca;
        private FilaSelectorUI _filaTonoNarrativo;
        private Image _bgInfoTonoEdad;
        private TextMeshProUGUI _txtInfoTonoEdad;
        private FilaSelectorUI _filaPersonajes;
        private FilaSelectorUI _filaProtagonistas;
        private FilaSelectorUI _filaVillanos;
        private FilaSelectorUI _filaSistemaDialogos;
        private FilaSwitchUI _switchCompanerosNPC;
        private GameObject _filaOpcionesCompanerosObj;
        private FilaSelectorUI _filaTipoCompaneros;
        private FilaSelectorUI _filaCantidadAliados;
        private FilaSelectorUI _filaDuracion;
        private FilaSelectorUI _filaCinematicas;
        private FilaSwitchUI _switchMultiplesFinales;
        private FilaSelectorUI _filaFinalesAlternos;
        private FilaSelectorUI _filaMisionesSecundarias;

        // Controles Gráficos
        private GameObject _panelMedidorGraficoObj;
        private Image _bgMedidorGrafico;
        private TextMeshProUGUI _txtExigenciaTitulo;
        private TextMeshProUGUI _txtExigenciaEstilo;
        private Image _trackMedidorGrafico;
        private RectTransform _fillMedidorGraficoRect;
        private Image _fillMedidorGraficoImg;
        private TextMeshProUGUI _txtSemaforoConsolasPreview;

        private FilaSelectorUI _filaTexturas;
        private FilaSelectorUI _filaIluminacion;
        private FilaSwitchUI _switchSombras;
        private FilaSelectorUI _filaSombras;
        private FilaSelectorUI _filaEfectosVisuales;
        private FilaSelectorUI _filaFisica;
        private FilaSelectorUI _filaDestruccion;
        private FilaSelectorUI _filaAnimaciones;
        private FilaSwitchUI _switchExpresionesFaciales;
        private FilaSelectorUI _filaExpresionesFaciales;
        private FilaSwitchUI _switchAgua;
        private FilaSelectorUI _filaAgua;
        private FilaSelectorUI _filaReflejos;
        private FilaSelectorUI _filaClima;

        // Controles Música y Audio
        private FilaSelectorUI _filaComposicionMusical;
        private Image _bgInfoComposicion;
        private TextMeshProUGUI _txtInfoComposicion;
        private FilaSwitchUI _switchMusicaDinamica;
        private FilaSelectorUI _filaCantidadPistasOST;
        private FilaSelectorUI _filaTecnologiaAudio;
        private FilaSelectorUI _filaEfectosSFX;
        private FilaSwitchUI _switchAcusticaDinamica;
        private Image _bgInfoAudioSFX;
        private TextMeshProUGUI _txtInfoAudioSFX;

        // Controles Idiomas y Doblaje
        private FilaSwitchUI _switchActivarDoblaje;
        private FilaSelectorUI _filaEmpresaDoblaje;
        private GameObject _tarjetaStatsDoblajeObj;
        private Image _bgTarjetaStatsDoblaje;
        private TextMeshProUGUI _tituloStatsDoblajeText;
        private TextMeshProUGUI _lblCalidadVocesText;
        private TextMeshProUGUI _valCalidadVocesText;
        private Image _trackCalidadVocesImg;
        private Image _fillCalidadVocesImg;
        private RectTransform _fillCalidadVocesRect;
        private TextMeshProUGUI _lblVariedadVocesText;
        private TextMeshProUGUI _valVariedadVocesText;
        private Image _trackVariedadVocesImg;
        private Image _fillVariedadVocesImg;
        private RectTransform _fillVariedadVocesRect;

        private GameObject _mensajeDoblajeDesactivadoObj;
        private Image _bgMensajeDoblajeDesactivado;
        private TextMeshProUGUI _txtMensajeDoblajeDesactivado;
        private GameObject _contenedorIdiomasObj;
        private FilaSwitchUI _switchIdiomaIngles;
        private FilaSwitchUI _switchIdiomaEspanol;
        private FilaSwitchUI _switchIdiomaJapones;
        private FilaSwitchUI _switchIdiomaChino;
        private FilaSwitchUI _switchIdiomaFrances;
        private FilaSwitchUI _switchIdiomaAleman;
        private FilaSwitchUI _switchIdiomaPortugues;

        // Pie de página
        private Button _btnAtras;
        private Image _bgBtnAtras;
        private TextMeshProUGUI _txtBtnAtras;
        private TextMeshProUGUI _resumenCostoEscalaText;
        private TextMeshProUGUI _resumenDesgloseText;
        private Button _btnIniciarDesarrollo;
        private Image _bgBtnIniciar;
        private TextMeshProUGUI _txtBtnIniciar;

        private class CabeceraSeccionProdUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI texto;
        }

        private readonly List<FilaSelectorUI> _todasLasFilas = new List<FilaSelectorUI>();
        private readonly List<FilaSwitchUI> _todosLosSwitches = new List<FilaSwitchUI>();
        private readonly List<CabeceraSeccionProdUI> _cabecerasSeccion = new List<CabeceraSeccionProdUI>();

        private PestanaPrincipal _pestanaActual = PestanaPrincipal.Historia;
        private int _subPestanaHistoria = 0;
        private int _subPestanaGraficos = 0;
        private int _subPestanaAudio = 0;
        private int _subPestanaDoblaje = 0;
        private int _subPestanaMecanicas = 0;
        private int _subPestanaTecnica = 0;
        private int _subPestanaMundo = 0;
        private TMP_FontAsset _fuenteUI;
        private string _mensajeFeedbackTemporal = "";
        private bool _uiConstruida;
        private bool _estaAbierto;

        private static readonly string[] NombresSubTabsHistoria =
        {
            "1. Sinopsis y Época",
            "2. Personajes",
            "3. Campaña y Cinemáticas"
        };

        private static readonly string[] NombresSubTabsGraficos =
        {
            "1. Texturas e Iluminación",
            "2. Física y Destrucción",
            "3. Agua, Reflejos y Clima"
        };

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

            bool escapePressed = false;
        #if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) escapePressed = true;
        #else
            if (Input.GetKeyDown(KeyCode.Escape)) escapePressed = true;
        #endif
            if (escapePressed) VolverANombreJuego();
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>();
            if (interfazNombreJuego == null) interfazNombreJuego = GetComponent<InterfazNombreJuego>() ?? FindAnyObjectByType<InterfazNombreJuego>();
            if (interfazEtapaLanzamiento == null) interfazEtapaLanzamiento = GetComponent<InterfazEtapaLanzamiento>() ?? FindAnyObjectByType<InterfazEtapaLanzamiento>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>();
        }

        public void AbrirProduccionAvanzada(TMP_FontAsset fuenteReferencia = null)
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

            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            if (logicaVideoJuegos != null) logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();

            _subPestanaHistoria = 0;
            _subPestanaGraficos = 0;
            _subPestanaAudio = 0;
            _subPestanaDoblaje = 0;
            CambiarPestanaPrincipal(PestanaPrincipal.Historia);
            RefrescarDatosYVisual();
        }

        public void CerrarProduccionAvanzada()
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

        public void VolverANombreJuego()
        {
            CerrarProduccionAvanzada();
            if (interfazNombreJuego != null) interfazNombreJuego.AbrirSelectorNombreJuego();
        }

        private void ConfirmarEIniciarDesarrollo()
        {
            ResolverReferencias();
            if (logicaVideoJuegos != null && !logicaVideoJuegos.ValidarOpcionesDesbloqueadasParaDesarrollo(out string aviso))
            {
                _mensajeFeedbackTemporal = aviso;
                RefrescarAvisoReglas();
                return;
            }

            if (interfazEtapaLanzamiento == null)
            {
                interfazEtapaLanzamiento = gameObject.AddComponent<InterfazEtapaLanzamiento>();
            }

            CerrarProduccionAvanzada();
            interfazEtapaLanzamiento.AbrirEtapaLanzamiento(_fuenteUI);
        }

        private void CambiarPestanaPrincipal(PestanaPrincipal nueva)
        {
            _mensajeFeedbackTemporal = "";
            _pestanaActual = nueva;
            ActualizarVisibilidadSubPaneles();
            RefrescarPanelMedidorExigenciaGrafica(
                logicaVideoJuegos?.ProyectoActualEnConfiguracion,
                logicaVideoJuegos != null ? logicaVideoJuegos.AnoActualJuego : 2000);
            if (nueva == PestanaPrincipal.MecanicasYSistemas)
            {
                _interfazMecanicas?.ReiniciarScrollArriba();
            }
            RefrescarAvisoReglas();
            AplicarTemaVisual();
        }

        private void SeleccionarSubPestana(int indice)
        {
            _mensajeFeedbackTemporal = "";
            if (_pestanaActual == PestanaPrincipal.Historia) _subPestanaHistoria = 0;
            else if (_pestanaActual == PestanaPrincipal.CalidadGrafica) _subPestanaGraficos = 0;
            else if (_pestanaActual == PestanaPrincipal.MusicaYAudio) _subPestanaAudio = 0;
            else if (_pestanaActual == PestanaPrincipal.IdiomasDoblaje) _subPestanaDoblaje = 0;
            else if (_pestanaActual == PestanaPrincipal.MecanicasYSistemas) _subPestanaMecanicas = Mathf.Clamp(indice, 0, 1);
            else if (_pestanaActual == PestanaPrincipal.CalidadTecnica) _subPestanaTecnica = 0;
            else _subPestanaMundo = 0;

            ActualizarVisibilidadSubPaneles();
            RefrescarAvisoReglas();
            AplicarTemaVisual();
        }

        private void ActualizarVisibilidadSubPaneles()
        {
            bool esHistoria = _pestanaActual == PestanaPrincipal.Historia;
            bool esGraficos = _pestanaActual == PestanaPrincipal.CalidadGrafica;
            bool esAudio = _pestanaActual == PestanaPrincipal.MusicaYAudio;
            bool esDoblaje = _pestanaActual == PestanaPrincipal.IdiomasDoblaje;
            bool esMecanicas = _pestanaActual == PestanaPrincipal.MecanicasYSistemas;
            bool esTecnica = _pestanaActual == PestanaPrincipal.CalidadTecnica;
            bool esMundo = _pestanaActual == PestanaPrincipal.MundoProgresion;

            // Historia, Gráficos, Audio, Doblaje, QA y Mundo usan vista unificada a pantalla completa con secciones;
            // solo Mecánicas conserva la barra lateral 1|2 (Mecánicas vs. Juego como Servicio).
            int totalSubTabs = esMecanicas ? 2 : 1;

            if (_sidebarFondoImage != null)
            {
                _sidebarFondoImage.gameObject.SetActive(totalSubTabs > 1);
            }

            for (int i = 0; i < 3; i++)
            {
                if (_btnsSubTab[i] != null) _btnsSubTab[i].gameObject.SetActive(i < totalSubTabs);
                if (_txtsSubTab[i] != null) _txtsSubTab[i].text = (i + 1).ToString();
                if (_panelesHistoria[i] != null) _panelesHistoria[i].SetActive(esHistoria && i == 0);
                if (_panelesGraficos[i] != null) _panelesGraficos[i].SetActive(esGraficos && i == 0);
                if (i < _panelesAudio.Length && _panelesAudio[i] != null) _panelesAudio[i].SetActive(esAudio && i == 0);
                if (i < _panelesDoblaje.Length && _panelesDoblaje[i] != null) _panelesDoblaje[i].SetActive(esDoblaje && i == 0);
            }

            if (_panelMecanicasSub1 != null) _panelMecanicasSub1.SetActive(esMecanicas && _subPestanaMecanicas == 0);
            if (_panelMecanicasSub2 != null) _panelMecanicasSub2.SetActive(esMecanicas && _subPestanaMecanicas == 1);
            if (_panelTecnicaSub1 != null) _panelTecnicaSub1.SetActive(esTecnica);
            if (_panelTecnicaSub2 != null) _panelTecnicaSub2.SetActive(false);
            if (_panelMundoSub1 != null) _panelMundoSub1.SetActive(esMundo);
            if (_panelMundoSub2 != null) _panelMundoSub2.SetActive(false);
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        // =====================================================================
        // CONSTRUCCIÓN AUTOMÁTICA DE LA UI
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parentCanvas = canvas != null ? canvas.transform : transform;

            _modalRoot = new GameObject("PanelProduccionAvanzadaModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaProduccionAvanzada", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            EstirarRect(panelRect);
            _panelPrincipalImage = panel.GetComponent<Image>();

            // Franja superior de acento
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
            RectTransform layoutRect = layoutObj.GetComponent<RectTransform>();
            layoutRect.anchorMin = Vector2.zero;
            layoutRect.anchorMax = Vector2.one;
            layoutRect.offsetMin = new Vector2(28f, 20f);
            layoutRect.offsetMax = new Vector2(-28f, -20f);

            VerticalLayoutGroup mainVlg = layoutObj.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // Encabezado compacto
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

            _migasPanText = CrearTexto(header.transform, "MigasPan", "PASO 5 • PRODUCCIÓN AVANZADA", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement migasLe = _migasPanText.gameObject.AddComponent<LayoutElement>();
            migasLe.minHeight = 16f;
            migasLe.preferredHeight = 16f;
            migasLe.flexibleHeight = 0f;

            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Configura Historia, Gráficos, Audio, Doblaje y Mecánicas", 19.5f, FontStyles.Bold, TextAlignmentOptions.Left);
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

            // Pestañas principales superiores compactas (34px fijos, sin estirarse verticalmente)
            GameObject tabsBar = new GameObject("BarraPestanas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            tabsBar.transform.SetParent(layoutObj.transform, false);
            LayoutElement tabsLe = tabsBar.GetComponent<LayoutElement>();
            tabsLe.minHeight = 34f;
            tabsLe.preferredHeight = 34f;
            tabsLe.flexibleHeight = 0f;
            HorizontalLayoutGroup tabsHlg = tabsBar.GetComponent<HorizontalLayoutGroup>();
            tabsHlg.spacing = 6f;
            tabsHlg.childControlWidth = true;
            tabsHlg.childControlHeight = true;
            tabsHlg.childForceExpandWidth = true;
            tabsHlg.childForceExpandHeight = true;

            CrearBoton(tabsBar.transform, "TabHistoria", "1. HISTORIA", 11.5f, FontStyles.Bold,
                out _btnTabHistoria, out _bgTabHistoria, out _txtTabHistoria);
            ConfigurarAutoSizeTab(_txtTabHistoria);
            _btnTabHistoria.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.Historia));

            CrearBoton(tabsBar.transform, "TabGraficos", "2. GRÁFICOS", 11.5f, FontStyles.Bold,
                out _btnTabGraficos, out _bgTabGraficos, out _txtTabGraficos);
            ConfigurarAutoSizeTab(_txtTabGraficos);
            _btnTabGraficos.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.CalidadGrafica));

            CrearBoton(tabsBar.transform, "TabAudio", "3. AUDIO", 11.5f, FontStyles.Bold,
                out _btnTabAudio, out _bgTabAudio, out _txtTabAudio);
            ConfigurarAutoSizeTab(_txtTabAudio);
            _btnTabAudio.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.MusicaYAudio));

            CrearBoton(tabsBar.transform, "TabDoblaje", "4. DOBLAJE", 11.5f, FontStyles.Bold,
                out _btnTabDoblaje, out _bgTabDoblaje, out _txtTabDoblaje);
            ConfigurarAutoSizeTab(_txtTabDoblaje);
            _btnTabDoblaje.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.IdiomasDoblaje));

            CrearBoton(tabsBar.transform, "TabMecanicas", "5. MECÁNICAS", 11.5f, FontStyles.Bold,
                out _btnTabMecanicas, out _bgTabMecanicas, out _txtTabMecanicas);
            ConfigurarAutoSizeTab(_txtTabMecanicas);
            _btnTabMecanicas.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.MecanicasYSistemas));

            CrearBoton(tabsBar.transform, "TabTecnica", "6. QA", 11.5f, FontStyles.Bold,
                out _btnTabTecnica, out _bgTabTecnica, out _txtTabTecnica);
            ConfigurarAutoSizeTab(_txtTabTecnica);
            _btnTabTecnica.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.CalidadTecnica));

            CrearBoton(tabsBar.transform, "TabMundo", "7. MUNDO", 11.5f, FontStyles.Bold,
                out _btnTabMundo, out _bgTabMundo, out _txtTabMundo);
            ConfigurarAutoSizeTab(_txtTabMundo);
            _btnTabMundo.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.MundoProgresion));

            // Área Central dividida: Columna Izquierda (3 Sub-Pestañas) + Columna Derecha (Contenido)
            GameObject areaCentral = new GameObject("AreaCentralDividida", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            areaCentral.transform.SetParent(layoutObj.transform, false);
            LayoutElement areaLe = areaCentral.GetComponent<LayoutElement>();
            areaLe.flexibleHeight = 1f;
            areaLe.minHeight = 360f;
            HorizontalLayoutGroup areaHlg = areaCentral.GetComponent<HorizontalLayoutGroup>();
            areaHlg.spacing = 16f;
            areaHlg.childControlWidth = true;
            areaHlg.childControlHeight = true;
            areaHlg.childForceExpandWidth = false;
            areaHlg.childForceExpandHeight = true;

            // Columna Izquierda (Sidebar)
            GameObject sidebar = new GameObject("BarraLateralSubPestanas", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            sidebar.transform.SetParent(areaCentral.transform, false);
            LayoutElement sidebarLe = sidebar.GetComponent<LayoutElement>();
            sidebarLe.preferredWidth = 68f;
            sidebarLe.minWidth = 68f;
            sidebarLe.flexibleWidth = 0f;
            _sidebarFondoImage = sidebar.GetComponent<Image>();

            VerticalLayoutGroup sideVlg = sidebar.GetComponent<VerticalLayoutGroup>();
            sideVlg.padding = new RectOffset(10, 10, 12, 12);
            sideVlg.spacing = 10f;
            sideVlg.childAlignment = TextAnchor.UpperCenter;
            sideVlg.childControlWidth = true;
            sideVlg.childControlHeight = true;
            sideVlg.childForceExpandWidth = false;
            sideVlg.childForceExpandHeight = false;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                CrearBoton(sidebar.transform, $"SubTab_{i + 1}", (i + 1).ToString(), 18f, FontStyles.Bold,
                    out _btnsSubTab[i], out _bgsSubTab[i], out _txtsSubTab[i]);
                LayoutElement subLe = _btnsSubTab[i].gameObject.AddComponent<LayoutElement>();
                subLe.preferredWidth = 48f;
                subLe.preferredHeight = 48f;
                subLe.minWidth = 48f;
                subLe.minHeight = 48f;
                subLe.flexibleWidth = 0f;
                subLe.flexibleHeight = 0f;
                _txtsSubTab[i].alignment = TextAlignmentOptions.Center;
                _btnsSubTab[i].onClick.AddListener(() => SeleccionarSubPestana(idx));
            }

            // Columna Derecha (Contenido activo)
            GameObject columnaDer = new GameObject("ColumnaContenido", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            columnaDer.transform.SetParent(areaCentral.transform, false);
            columnaDer.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup derVlg = columnaDer.GetComponent<VerticalLayoutGroup>();
            derVlg.spacing = 8f;
            derVlg.childControlWidth = true;
            derVlg.childControlHeight = true;
            derVlg.childForceExpandWidth = true;
            derVlg.childForceExpandHeight = false;

            _avisoReglasText = CrearTexto(columnaDer.transform, "AvisoReglas", "", 11.5f, FontStyles.Italic, TextAlignmentOptions.Left);
            LayoutElement avRegLe = _avisoReglasText.gameObject.AddComponent<LayoutElement>();
            avRegLe.minHeight = 18f;
            avRegLe.preferredHeight = 18f;
            avRegLe.flexibleHeight = 0f;

            ConstruirPanelMedidorExigenciaGrafica(columnaDer.transform);

            GameObject contenedorSubPaneles = new GameObject("ContenedorSubPaneles", typeof(RectTransform), typeof(LayoutElement));
            contenedorSubPaneles.transform.SetParent(columnaDer.transform, false);
            contenedorSubPaneles.GetComponent<LayoutElement>().flexibleHeight = 1f;

            ConstruirSubPanelesHistoria(contenedorSubPaneles.transform);
            ConstruirSubPanelesGraficos(contenedorSubPaneles.transform);
            ConstruirSubPanelesAudio(contenedorSubPaneles.transform);
            ConstruirSubPanelesDoblaje(contenedorSubPaneles.transform);
            _interfazMecanicas = new InterfazMecanicasSistemas();
            _panelMecanicasSub1 = _interfazMecanicas.ConstruirPanelSubPestana1(contenedorSubPaneles.transform, _fuenteUI, OnToggleMecanicaSistema);
            _panelMecanicasSub2 = _interfazMecanicas.ConstruirPanelSubPestana2(contenedorSubPaneles.transform, _fuenteUI, OnToggleJuegoComoServicio, OnToggleOpcionServicio);

            _interfazTecnica = new InterfazCalidadTecnica();
            _interfazTecnica.ConstruirSubPaneles(
                contenedorSubPaneles.transform,
                _fuenteUI,
                CambiarTestingQA,
                ToggleParcheDia1,
                ToggleAntiCheat,
                CambiarNivelAntiCheat,
                TogglePruebasEstres,
                CambiarDRM,
                () => OnSwitchTecnicoClicked(TipoSwitchTecnico.TelemetriaCrashes),
                CambiarResolucionObjetivo,
                CambiarRendimientoFPS,
                CambiarOptimizacionHardware,
                () => OnSwitchTecnicoClicked(TipoSwitchTecnico.ReescaladoDLSSFSR),
                () => OnSwitchTecnicoClicked(TipoSwitchTecnico.AccesibilidadVisualAuditiva),
                () => OnSwitchTecnicoClicked(TipoSwitchTecnico.AccesibilidadJugabilidad));
            _panelTecnicaSub1 = _interfazTecnica.PanelSub1;
            _panelTecnicaSub2 = _interfazTecnica.PanelSub2;

            _interfazMundo = new InterfazMundoProgresion();
            _interfazMundo.ConstruirSubPaneles(
                contenedorSubPaneles.transform,
                _fuenteUI,
                CambiarEstructuraMapa,
                CambiarVariedadBiomas,
                CambiarInterioresExplorables,
                CambiarDisenoNiveles,
                CambiarSecretosColeccionables,
                ToggleViajeRapido,
                CambiarEsquemaDificultad,
                () => OnSwitchMundoClicked(TipoSwitchMundo.NuevaPartidaPlus),
                () => OnSwitchMundoClicked(TipoSwitchMundo.SistemaLogrosTrofeos),
                () => OnSwitchMundoClicked(TipoSwitchMundo.ModoFoto),
                () => OnSwitchMundoClicked(TipoSwitchMundo.ContenidoPostGame),
                () => OnSwitchMundoClicked(TipoSwitchMundo.SoporteMods));
            _panelMundoSub1 = _interfazMundo.PanelSub1;
            _panelMundoSub2 = _interfazMundo.PanelSub2;

            // Barra Inferior (Footer)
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
            _btnAtras.onClick.AddListener(VolverANombreJuego);

            GameObject resumenCentro = new GameObject("ResumenCentro", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            resumenCentro.transform.SetParent(footer.transform, false);
            resumenCentro.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup resVlg = resumenCentro.GetComponent<VerticalLayoutGroup>();
            resVlg.spacing = 2f;
            resVlg.childAlignment = TextAnchor.MiddleCenter;
            resVlg.childControlWidth = true;
            resVlg.childControlHeight = true;

            _resumenCostoEscalaText = CrearTexto(resumenCentro.transform, "CostoEscala", "ESCALA: INDIE  •  $0 USD  •  Hype: 0% (0 interesados)", 15f, FontStyles.Bold, TextAlignmentOptions.Center);
            _resumenCostoEscalaText.enableAutoSizing = true;
            _resumenCostoEscalaText.fontSizeMin = 11f;
            _resumenCostoEscalaText.fontSizeMax = 15.5f;
            _resumenDesgloseText = CrearTexto(resumenCentro.transform, "Desglose", "", 11f, FontStyles.Normal, TextAlignmentOptions.Center);
            _resumenDesgloseText.enableAutoSizing = true;
            _resumenDesgloseText.fontSizeMin = 9f;
            _resumenDesgloseText.fontSizeMax = 11.5f;

            CrearBoton(footer.transform, "BtnEtapaLanzamiento", "ETAPA DE LANZAMIENTO  >", 13f, FontStyles.Bold,
                out _btnIniciarDesarrollo, out _bgBtnIniciar, out _txtBtnIniciar);
            _txtBtnIniciar.enableAutoSizing = true;
            _txtBtnIniciar.fontSizeMin = 10f;
            _txtBtnIniciar.fontSizeMax = 13.5f;
            _btnIniciarDesarrollo.gameObject.AddComponent<LayoutElement>().preferredWidth = 236f;
            _btnIniciarDesarrollo.onClick.AddListener(ConfirmarEIniciarDesarrollo);
        }

        private void ConstruirSubPanelesHistoria(Transform parent)
        {
            // Vista Unificada de Historia: Sinopsis amplia arriba + 2 columnas con secciones claras debajo
            _panelesHistoria[0] = CrearSubPanelConScroll(parent, "Hist_Unificado", out Transform histCont);

            _etiquetaSinopsis = CrearTexto(histCont, "LabelSinopsis", "SINOPSIS DEL VIDEOJUEGO (OPCIONAL)", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement sinLblLe = _etiquetaSinopsis.gameObject.AddComponent<LayoutElement>();
            sinLblLe.minHeight = 15f; sinLblLe.preferredHeight = 15f; sinLblLe.flexibleHeight = 0f;

            GameObject inputObj = new GameObject("InputSinopsis", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
            inputObj.transform.SetParent(histCont, false);
            LayoutElement inputLe = inputObj.GetComponent<LayoutElement>();
            inputLe.preferredHeight = 88f;
            inputLe.minHeight = 88f;
            inputLe.flexibleHeight = 0f;
            _bgInputSinopsis = inputObj.GetComponent<Image>();

            GameObject textArea = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(inputObj.transform, false);
            RectTransform taRect = textArea.GetComponent<RectTransform>();
            taRect.anchorMin = Vector2.zero;
            taRect.anchorMax = Vector2.one;
            taRect.offsetMin = new Vector2(10f, 6f);
            taRect.offsetMax = new Vector2(-10f, -6f);

            _placeholderSinopsis = CrearTexto(textArea.transform, "Placeholder", "Escribe la premisa o sinopsis de tu videojuego...", 12f, FontStyles.Italic, TextAlignmentOptions.TopLeft);
            EstirarRect(_placeholderSinopsis.rectTransform);
            _placeholderSinopsis.textWrappingMode = TextWrappingModes.Normal;

            _txtInputSinopsis = CrearTexto(textArea.transform, "Text", "", 12f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            EstirarRect(_txtInputSinopsis.rectTransform);
            _txtInputSinopsis.textWrappingMode = TextWrappingModes.Normal;

            _inputSinopsis = inputObj.GetComponent<TMP_InputField>();
            _inputSinopsis.textViewport = taRect;
            _inputSinopsis.textComponent = _txtInputSinopsis;
            _inputSinopsis.placeholder = _placeholderSinopsis;
            _inputSinopsis.lineType = TMP_InputField.LineType.MultiLineNewline;
            _inputSinopsis.characterLimit = 260;
            _inputSinopsis.onValueChanged.AddListener(texto =>
            {
                if (logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia != null)
                    logicaVideoJuegos.ProyectoActualEnConfiguracion.historia.sinopsis = texto;
            });

            // Franja informativa en vivo: Clasificación por Edad y Sinergia del Tono Narrativo
            GameObject infoTonoObj = new GameObject("InfoTonoYClasificacion", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            infoTonoObj.transform.SetParent(histCont, false);
            LayoutElement infoTonoLe = infoTonoObj.GetComponent<LayoutElement>();
            infoTonoLe.preferredHeight = 30f;
            infoTonoLe.minHeight = 30f;
            infoTonoLe.flexibleHeight = 0f;
            _bgInfoTonoEdad = infoTonoObj.GetComponent<Image>();
            _bgInfoTonoEdad.raycastTarget = false;

            _txtInfoTonoEdad = CrearTexto(infoTonoObj.transform, "TxtInfoTonoEdad", "", 11f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            _txtInfoTonoEdad.textWrappingMode = TextWrappingModes.Normal;
            RectTransform infoTxtRt = _txtInfoTonoEdad.rectTransform;
            infoTxtRt.anchorMin = Vector2.zero;
            infoTxtRt.anchorMax = Vector2.one;
            infoTxtRt.offsetMin = new Vector2(12f, 2f);
            infoTxtRt.offsetMax = new Vector2(-12f, -2f);

            // 2 Columnas principales debajo de la sinopsis
            CrearFilaDosColumnas(histCont, "Fila_Hist_DosCols", out Transform colIzq, out Transform colDer);

            // Columna Izquierda: Ambientación y Campaña + Finales
            CrearEncabezadoSeccion(colIzq, "AMBIENTACIÓN Y CAMPAÑA");
            CrearFilaDosColumnas(colIzq, "Hist_EpocaTono", out Transform hEt1, out Transform hEt2);
            _filaEpoca = CrearFilaSelector(hEt1, "Época / Ambientación",
                () => CambiarEpoca(-1), () => CambiarEpoca(1));
            _filaTonoNarrativo = CrearFilaSelector(hEt2, "Tono Narrativo",
                () => CambiarTonoNarrativo(-1), () => CambiarTonoNarrativo(1));

            CrearFilaDosColumnas(colIzq, "Hist_DurCin", out Transform hDc1, out Transform hDc2);
            _filaDuracion = CrearFilaSelector(hDc1, "Duración de Campaña",
                () => CambiarDuracion(-1), () => CambiarDuracion(1));
            _filaCinematicas = CrearFilaSelector(hDc2, "Nivel de Cinemáticas",
                () => CambiarCinematicas(-1), () => CambiarCinematicas(1));

            CrearEncabezadoSeccion(colIzq, "FINALES Y DESENLACE");
            CrearFilaDosColumnas(colIzq, "ContenedorFinales", out Transform hFin1, out Transform hFin2);
            _switchMultiplesFinales = CrearFilaSwitch(hFin1, "Múltiples Finales", ToggleMultiplesFinales);
            _filaFinalesAlternos = CrearFilaSelector(hFin2, "Finales Alternos",
                () => CambiarFinalesAlternos(-1), () => CambiarFinalesAlternos(1));

            // Columna Derecha: Personajes y Diálogos + Compañeros y Misiones
            CrearEncabezadoSeccion(colDer, "PERSONAJES Y DIÁLOGOS");
            CrearFilaDosColumnas(colDer, "Hist_PersProt", out Transform hPp1, out Transform hPp2);
            _filaPersonajes = CrearFilaSelector(hPp1, "Profundidad Personajes",
                () => CambiarPersonajes(-1), () => CambiarPersonajes(1));
            _filaProtagonistas = CrearFilaSelector(hPp2, "Protagonistas (1 - 5)",
                () => CambiarProtagonistas(-1), () => CambiarProtagonistas(1));

            CrearFilaDosColumnas(colDer, "Hist_VillDial", out Transform hVd1, out Transform hVd2);
            _filaVillanos = CrearFilaSelector(hVd1, "Villanos Principales",
                () => CambiarVillanos(-1), () => CambiarVillanos(1));
            _filaSistemaDialogos = CrearFilaSelector(hVd2, "Sistema de Diálogos",
                () => CambiarSistemaDialogos(-1), () => CambiarSistemaDialogos(1));

            CrearEncabezadoSeccion(colDer, "COMPAÑEROS Y MISIONES SECUNDARIAS");
            CrearFilaDosColumnas(colDer, "Hist_CompMis", out Transform hCm1, out Transform hCm2);
            _switchCompanerosNPC = CrearFilaSwitch(hCm1, "Compañeros / NPCs", ToggleCompanerosNPC);
            _filaMisionesSecundarias = CrearFilaSelector(hCm2, "Misiones Secundarias",
                () => CambiarMisionesSecundarias(-1), () => CambiarMisionesSecundarias(1));

            _filaOpcionesCompanerosObj = CrearFilaDosColumnas(colDer, "Fila_Hist_CompanerosDetalles", out Transform hCd1, out Transform hCd2);
            _filaTipoCompaneros = CrearFilaSelector(hCd1, "Tipo de Compañeros",
                () => CambiarTipoCompaneros(-1), () => CambiarTipoCompaneros(1));
            _filaCantidadAliados = CrearFilaSelector(hCd2, "Cantidad de Aliados (1-4)",
                () => CambiarCantidadAliados(-1), () => CambiarCantidadAliados(1));

            _panelesHistoria[1] = CrearSubPanelVertical(parent, "Hist_Sub2_Oculto");
            _panelesHistoria[1].SetActive(false);
            _panelesHistoria[2] = CrearSubPanelVertical(parent, "Hist_Sub3_Oculto");
            _panelesHistoria[2].SetActive(false);
        }

        private void ConstruirPanelMedidorExigenciaGrafica(Transform parent)
        {
            _panelMedidorGraficoObj = new GameObject("PanelMedidorExigenciaGrafica", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _panelMedidorGraficoObj.transform.SetParent(parent, false);
            LayoutElement le = _panelMedidorGraficoObj.GetComponent<LayoutElement>();
            le.minHeight = 60f;
            le.preferredHeight = 60f;
            le.flexibleHeight = 0f;

            _bgMedidorGrafico = _panelMedidorGraficoObj.GetComponent<Image>();
            _bgMedidorGrafico.raycastTarget = false;

            VerticalLayoutGroup vlg = _panelMedidorGraficoObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 6, 6);
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject filaTop = new GameObject("FilaTopExigencia", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaTop.transform.SetParent(_panelMedidorGraficoObj.transform, false);
            filaTop.GetComponent<LayoutElement>().preferredHeight = 16f;
            HorizontalLayoutGroup topHlg = filaTop.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 8f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            _txtExigenciaTitulo = CrearTexto(filaTop.transform, "TxtExigencia", "EXIGENCIA GRÁFICA: 0 / 100", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtExigenciaTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _txtExigenciaEstilo = CrearTexto(filaTop.transform, "TxtEstiloFactor", "Estilo (x1.00)", 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement estLe = _txtExigenciaEstilo.gameObject.AddComponent<LayoutElement>();
            estLe.preferredWidth = 250f;
            estLe.minWidth = 160f;

            // Barra de progreso de exigencia 0..100
            GameObject trackObj = new GameObject("TrackExigencia", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trackObj.transform.SetParent(_panelMedidorGraficoObj.transform, false);
            trackObj.GetComponent<LayoutElement>().preferredHeight = 8f;
            _trackMedidorGrafico = trackObj.GetComponent<Image>();
            _trackMedidorGrafico.raycastTarget = false;

            GameObject fillObj = new GameObject("FillExigencia", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(trackObj.transform, false);
            _fillMedidorGraficoRect = fillObj.GetComponent<RectTransform>();
            _fillMedidorGraficoRect.anchorMin = Vector2.zero;
            _fillMedidorGraficoRect.anchorMax = new Vector2(0.25f, 1f);
            _fillMedidorGraficoRect.offsetMin = Vector2.zero;
            _fillMedidorGraficoRect.offsetMax = Vector2.zero;
            _fillMedidorGraficoImg = fillObj.GetComponent<Image>();
            _fillMedidorGraficoImg.raycastTarget = false;

            _txtSemaforoConsolasPreview = CrearTexto(_panelMedidorGraficoObj.transform, "TxtSemaforoPreview", "", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtSemaforoConsolasPreview.enableAutoSizing = true;
            _txtSemaforoConsolasPreview.fontSizeMin = 8.5f;
            _txtSemaforoConsolasPreview.fontSizeMax = 10.5f;
            _txtSemaforoConsolasPreview.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _panelMedidorGraficoObj.SetActive(false);
        }

        private void ConstruirSubPanelesGraficos(Transform parent)
        {
            // Vista Unificada de Gráficos: aprovecha todo el espacio con bloques temáticos etiquetados en 2 columnas
            _panelesGraficos[0] = CrearSubPanelConScroll(parent, "Graf_Unificado", out Transform grafCont);

            CrearFilaDosColumnas(grafCont, "Graf_DosColumnasBloques", out Transform colIzq, out Transform colDer);

            // COLUMNA IZQUIERDA: Renderizado/Texturas + Opciones de Sombras + Animaciones/Expresiones
            CrearEncabezadoSeccion(colIzq, "TEXTURAS E ILUMINACIÓN");
            _filaTexturas = CrearFilaBarraGrafica(colIzq, "Calidad de Texturas", 4,
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, -1),
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, lvl, 0));
            _filaIluminacion = CrearFilaBarraGrafica(colIzq, "Sistema de Iluminación", 4,
                () => CambiarGrafico(g => g.iluminacion, (g, v) => g.iluminacion = v, p => p.maxIluminacion, -1),
                () => CambiarGrafico(g => g.iluminacion, (g, v) => g.iluminacion = v, p => p.maxIluminacion, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.iluminacion, (g, v) => g.iluminacion = v, p => p.maxIluminacion, lvl, 0));

            CrearEncabezadoSeccion(colIzq, "OPCIONES DE SOMBRAS");
            _switchSombras = CrearFilaSwitch(colIzq, "Activar Sombras en el Juego", ToggleSombras);
            _filaSombras = CrearFilaBarraGrafica(colIzq, "Calidad de Sombras", 4,
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, -1, 1),
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, 1, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, lvl, 1));

            CrearEncabezadoSeccion(colIzq, "ANIMACIONES Y EXPRESIONES");
            _filaAnimaciones = CrearFilaBarraGrafica(colIzq, "Animaciones de Personajes", 2,
                () => CambiarAnimaciones(-1), () => CambiarAnimaciones(1),
                lvl => EstablecerAnimacionesDirecto(lvl));
            _switchExpresionesFaciales = CrearFilaSwitch(colIzq, "Activar Expresiones Faciales", ToggleExpresionesFaciales);
            _filaExpresionesFaciales = CrearFilaBarraGrafica(colIzq, "Nivel de Expresiones Faciales", 2,
                () => CambiarExpresionesFaciales(-1), () => CambiarExpresionesFaciales(1),
                lvl => EstablecerExpresionesFacialesDirecto(lvl));

            // COLUMNA DERECHA: Física/Efectos/Destrucción + Agua/Reflejos/Clima
            CrearEncabezadoSeccion(colDer, "FÍSICA, DESTRUCCIÓN Y EFECTOS (VFX)");
            _filaEfectosVisuales = CrearFilaBarraGrafica(colDer, "Efectos Visuales (Partículas)", 4,
                () => CambiarGrafico(g => g.efectosVisuales, (g, v) => g.efectosVisuales = v, p => p.maxEfectosVisuales, -1, 1),
                () => CambiarGrafico(g => g.efectosVisuales, (g, v) => g.efectosVisuales = v, p => p.maxEfectosVisuales, 1, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.efectosVisuales, (g, v) => g.efectosVisuales = v, p => p.maxEfectosVisuales, lvl, 1));
            _filaFisica = CrearFilaBarraGrafica(colDer, "Motor de Física", 4,
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, -1),
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, lvl, 0));
            _filaDestruccion = CrearFilaBarraGrafica(colDer, "Destrucción de Escenarios", 4,
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, -1),
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, lvl, 0));

            CrearEncabezadoSeccion(colDer, "AGUA, REFLEJOS Y CLIMA");
            _switchAgua = CrearFilaSwitch(colDer, "Activar Simulación de Agua", ToggleAgua);
            _filaAgua = CrearFilaBarraGrafica(colDer, "Comportamiento del Agua", 4,
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, -1, 1),
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, 1, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, lvl, 1));
            _filaReflejos = CrearFilaBarraGrafica(colDer, "Reflejos / Ray Tracing", 4,
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, -1),
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, lvl, 0));
            _filaClima = CrearFilaBarraGrafica(colDer, "Clima Dinámico", 4,
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, -1),
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, 1),
                lvl => EstablecerNivelGraficoDirecto(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, lvl, 0));

            _panelesGraficos[1] = CrearSubPanelVertical(parent, "Graf_Sub2_Oculto");
            _panelesGraficos[1].SetActive(false);
            _panelesGraficos[2] = CrearSubPanelVertical(parent, "Graf_Sub3_Oculto");
            _panelesGraficos[2].SetActive(false);
        }

        private void ConstruirSubPanelesAudio(Transform parent)
        {
            // Vista Unificada de Audio con bloques etiquetados (Música/OST a la izquierda, Tecnología/SFX a la derecha)
            _panelesAudio[0] = CrearSubPanelConScroll(parent, "Audio_Unificado", out Transform audCont);
            CrearFilaDosColumnas(audCont, "Audio_DosColumnasBloques", out Transform colIzq, out Transform colDer);

            CrearEncabezadoSeccion(colIzq, "MÚSICA Y BANDA SONORA (OST)");
            _filaComposicionMusical = CrearFilaSelector(colIzq, "Composición Musical",
                () => CambiarComposicionMusical(-1), () => CambiarComposicionMusical(1));
            _filaCantidadPistasOST = CrearFilaSelector(colIzq, "Cantidad de Pistas (OST)",
                () => CambiarCantidadPistasOST(-1), () => CambiarCantidadPistasOST(1));
            _switchMusicaDinamica = CrearFilaSwitch(colIzq, "Música Dinámica", ToggleMusicaDinamica);
            CrearTarjetaInformativa(colIzq, "InfoComposicionMusical", 60f, out _bgInfoComposicion, out _txtInfoComposicion);

            CrearEncabezadoSeccion(colDer, "TECNOLOGÍA DE AUDIO Y EFECTOS (SFX)");
            _filaTecnologiaAudio = CrearFilaSelector(colDer, "Tecnología de Audio",
                () => CambiarTecnologiaAudio(-1), () => CambiarTecnologiaAudio(1));
            _filaEfectosSFX = CrearFilaSelector(colDer, "Efectos de Sonido (SFX)",
                () => CambiarEfectosSFX(-1), () => CambiarEfectosSFX(1));
            _switchAcusticaDinamica = CrearFilaSwitch(colDer, "Acústica Dinámica", ToggleAcusticaDinamica);
            CrearTarjetaInformativa(colDer, "InfoAudioSFX", 60f, out _bgInfoAudioSFX, out _txtInfoAudioSFX);

            _panelesAudio[1] = CrearSubPanelVertical(parent, "Audio_Sub2_Oculto");
            _panelesAudio[1].SetActive(false);
        }

        private void ConstruirSubPanelesDoblaje(Transform parent)
        {
            // Vista Unificada de Doblaje con encabezados de sección (Estudio + Estadísticas + Idiomas)
            _panelesDoblaje[0] = CrearSubPanelConScroll(parent, "Doblaje_Unificado", out Transform dobCont);

            CrearEncabezadoSeccion(dobCont, "ACTIVACIÓN Y ESTUDIO DE DOBLAJE");
            CrearFilaDosColumnas(dobCont, "Fila_Doblaje_Estudio", out Transform d1Izq, out Transform d1Der);

            _switchActivarDoblaje = CrearFilaSwitch(d1Izq, "Activar Doblaje", ToggleActivarDoblaje);
            _filaEmpresaDoblaje = CrearFilaSelector(d1Izq, "Empresa de Doblaje",
                () => CambiarEmpresaDoblaje(-1), () => CambiarEmpresaDoblaje(1));

            ConstruirTarjetaEstadisticasDoblaje(d1Der);

            _mensajeDoblajeDesactivadoObj = new GameObject("MensajeDoblajeDesactivado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            _mensajeDoblajeDesactivadoObj.transform.SetParent(dobCont, false);
            LayoutElement msgLe = _mensajeDoblajeDesactivadoObj.GetComponent<LayoutElement>();
            msgLe.preferredHeight = 52f;
            msgLe.minHeight = 52f;
            msgLe.flexibleHeight = 0f;
            _bgMensajeDoblajeDesactivado = _mensajeDoblajeDesactivadoObj.GetComponent<Image>();
            _bgMensajeDoblajeDesactivado.raycastTarget = false;

            _txtMensajeDoblajeDesactivado = CrearTexto(_mensajeDoblajeDesactivadoObj.transform, "TextoAvisoDoblaje",
                "Activa el doblaje arriba para elegir estudio y seleccionar idiomas.",
                12f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtMensajeDoblajeDesactivado.textWrappingMode = TextWrappingModes.Normal;
            RectTransform msgTxtRt = _txtMensajeDoblajeDesactivado.rectTransform;
            msgTxtRt.anchorMin = Vector2.zero;
            msgTxtRt.anchorMax = Vector2.one;
            msgTxtRt.offsetMin = new Vector2(16f, 6f);
            msgTxtRt.offsetMax = new Vector2(-16f, -6f);

            _contenedorIdiomasObj = new GameObject("ContenedorIdiomasDoblaje", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _contenedorIdiomasObj.transform.SetParent(dobCont, false);
            _contenedorIdiomasObj.GetComponent<LayoutElement>().flexibleHeight = 0f;
            VerticalLayoutGroup idiVlg = _contenedorIdiomasObj.GetComponent<VerticalLayoutGroup>();
            idiVlg.spacing = 6f;
            idiVlg.childAlignment = TextAnchor.UpperCenter;
            idiVlg.childControlWidth = true;
            idiVlg.childControlHeight = true;
            idiVlg.childForceExpandWidth = true;
            idiVlg.childForceExpandHeight = false;

            CrearEncabezadoSeccion(_contenedorIdiomasObj.transform, "IDIOMAS DE LOCALIZACIÓN");

            // 7 idiomas agrupados en 2 filas compactas (4 + 3 columnas)
            GameObject filaId1 = new GameObject("Fila_Idiomas_1", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaId1.transform.SetParent(_contenedorIdiomasObj.transform, false);
            filaId1.GetComponent<LayoutElement>().flexibleHeight = 0f;
            HorizontalLayoutGroup id1H = filaId1.GetComponent<HorizontalLayoutGroup>();
            id1H.spacing = 8f; id1H.childControlWidth = true; id1H.childControlHeight = true; id1H.childForceExpandWidth = true; id1H.childForceExpandHeight = false;
            _switchIdiomaIngles = CrearFilaSwitch(CrearColumnaVertical(filaId1.transform, "C1"), "Inglés", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Ingles));
            _switchIdiomaEspanol = CrearFilaSwitch(CrearColumnaVertical(filaId1.transform, "C2"), "Español", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Espanol));
            _switchIdiomaJapones = CrearFilaSwitch(CrearColumnaVertical(filaId1.transform, "C3"), "Japonés", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Japones));
            _switchIdiomaChino = CrearFilaSwitch(CrearColumnaVertical(filaId1.transform, "C4"), "Chino Mandarín", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.ChinoMandarin));

            GameObject filaId2 = new GameObject("Fila_Idiomas_2", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaId2.transform.SetParent(_contenedorIdiomasObj.transform, false);
            filaId2.GetComponent<LayoutElement>().flexibleHeight = 0f;
            HorizontalLayoutGroup id2H = filaId2.GetComponent<HorizontalLayoutGroup>();
            id2H.spacing = 8f; id2H.childControlWidth = true; id2H.childControlHeight = true; id2H.childForceExpandWidth = true; id2H.childForceExpandHeight = false;
            _switchIdiomaFrances = CrearFilaSwitch(CrearColumnaVertical(filaId2.transform, "C1"), "Francés", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Frances));
            _switchIdiomaAleman = CrearFilaSwitch(CrearColumnaVertical(filaId2.transform, "C2"), "Alemán", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Aleman));
            _switchIdiomaPortugues = CrearFilaSwitch(CrearColumnaVertical(filaId2.transform, "C3"), "Portugués", () => OnIdiomaDoblajeClicked(IdiomaDoblaje.Portugues));
            CrearColumnaVertical(filaId2.transform, "C4_Espacio");

            _panelesDoblaje[1] = CrearSubPanelVertical(parent, "Doblaje_Sub2_Oculto");
            _panelesDoblaje[1].SetActive(false);
        }

        private void ConstruirTarjetaEstadisticasDoblaje(Transform parent)
        {
            _tarjetaStatsDoblajeObj = new GameObject("TarjetaEstadisticasDoblaje", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _tarjetaStatsDoblajeObj.transform.SetParent(parent, false);
            LayoutElement cardLe = _tarjetaStatsDoblajeObj.GetComponent<LayoutElement>();
            cardLe.preferredHeight = 142f;
            cardLe.minHeight = 142f;
            cardLe.flexibleHeight = 0f;

            _bgTarjetaStatsDoblaje = _tarjetaStatsDoblajeObj.GetComponent<Image>();
            _bgTarjetaStatsDoblaje.raycastTarget = false;

            VerticalLayoutGroup vlg = _tarjetaStatsDoblajeObj.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 16, 12, 12);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _tituloStatsDoblajeText = CrearTexto(_tarjetaStatsDoblajeObj.transform, "TituloStats", "Estadísticas del Estudio", 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloStatsDoblajeText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement titLe = _tituloStatsDoblajeText.gameObject.AddComponent<LayoutElement>();
            titLe.preferredHeight = 20f;
            titLe.minHeight = 20f;

            CrearBarraEstadisticaDoblaje(_tarjetaStatsDoblajeObj.transform, "CalidadVoces", "Calidad de Voces",
                out _lblCalidadVocesText, out _valCalidadVocesText, out _trackCalidadVocesImg, out _fillCalidadVocesImg, out _fillCalidadVocesRect);

            CrearBarraEstadisticaDoblaje(_tarjetaStatsDoblajeObj.transform, "VariedadVoces", "Variedad de Voces",
                out _lblVariedadVocesText, out _valVariedadVocesText, out _trackVariedadVocesImg, out _fillVariedadVocesImg, out _fillVariedadVocesRect);
        }

        private void CrearBarraEstadisticaDoblaje(
            Transform parent,
            string nombre,
            string etiqueta,
            out TextMeshProUGUI lblStat,
            out TextMeshProUGUI valStat,
            out Image trackImg,
            out Image fillImg,
            out RectTransform fillRect)
        {
            GameObject bloque = new GameObject($"Stat_{nombre}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            bloque.transform.SetParent(parent, false);
            LayoutElement bLe = bloque.GetComponent<LayoutElement>();
            bLe.preferredHeight = 36f;
            bLe.minHeight = 36f;

            VerticalLayoutGroup bVlg = bloque.GetComponent<VerticalLayoutGroup>();
            bVlg.spacing = 4f;
            bVlg.childControlWidth = true;
            bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true;
            bVlg.childForceExpandHeight = false;

            GameObject topRow = new GameObject("HeaderRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(bloque.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 18f;
            HorizontalLayoutGroup hlg = topRow.GetComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            lblStat = CrearTexto(topRow.transform, "Label", etiqueta, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblStat.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            valStat = CrearTexto(topRow.transform, "Valor", "0 / 100", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            valStat.gameObject.AddComponent<LayoutElement>().preferredWidth = 80f;

            GameObject trackObj = new GameObject("Track", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trackObj.transform.SetParent(bloque.transform, false);
            LayoutElement trackLe = trackObj.GetComponent<LayoutElement>();
            trackLe.preferredHeight = 12f;
            trackLe.minHeight = 12f;
            trackImg = trackObj.GetComponent<Image>();
            trackImg.raycastTarget = false;

            GameObject fillObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(trackObj.transform, false);
            fillRect = fillObj.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0.5f, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillImg = fillObj.GetComponent<Image>();
            fillImg.raycastTarget = false;
        }

        private void CrearTarjetaInformativa(Transform parent, string nombre, float altura, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject card = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.preferredHeight = altura;
            le.minHeight = altura;
            le.flexibleHeight = 0f;

            bg = card.GetComponent<Image>();
            bg.raycastTarget = false;

            txt = CrearTexto(card.transform, "Descripcion", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            txt.textWrappingMode = TextWrappingModes.Normal;
            txt.overflowMode = TextOverflowModes.Ellipsis;
            RectTransform rt = txt.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(14f, 6f);
            rt.offsetMax = new Vector2(-14f, -6f);
        }

        private void CrearEncabezadoSeccion(Transform parent, string titulo)
        {
            GameObject headerObj = new GameObject($"Seccion_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(parent, false);
            LayoutElement hLe = headerObj.GetComponent<LayoutElement>();
            hLe.minHeight = 22f;
            hLe.preferredHeight = 22f;
            hLe.flexibleHeight = 0f;
            Image bg = headerObj.GetComponent<Image>();
            bg.raycastTarget = false;

            HorizontalLayoutGroup hlg = headerObj.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 8, 0, 0);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            GameObject stripObj = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stripObj.transform.SetParent(headerObj.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 3.5f;
            Image franja = stripObj.GetComponent<Image>();
            franja.raycastTarget = false;

            TextMeshProUGUI lbl = CrearTexto(headerObj.transform, "TituloSeccion", titulo, 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _cabecerasSeccion.Add(new CabeceraSeccionProdUI
            {
                fondo = bg,
                franja = franja,
                texto = lbl
            });
        }

        private static GameObject CrearSubPanelConScroll(Transform parent, string nombre, out Transform contenido)
        {
            GameObject root = new GameObject(nombre, typeof(RectTransform), typeof(ScrollRect));
            root.transform.SetParent(parent, false);
            EstirarRect(root.GetComponent<RectTransform>());

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(root.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>());

            GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(vp.transform, false);
            RectTransform cRt = contentObj.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f);
            cRt.offsetMin = Vector2.zero;
            cRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = contentObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(0, 0, 0, 6);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            contentObj.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = root.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>();
            sr.content = cRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 32f;

            contenido = contentObj.transform;
            return root;
        }

        private static GameObject CrearFilaDosColumnas(Transform parent, string nombre, out Transform colIzq, out Transform colDer)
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

            colIzq = CrearColumnaVertical(row.transform, "ColumnaIzquierda");
            colDer = CrearColumnaVertical(row.transform, "ColumnaDerecha");
            return row;
        }

        private static Transform CrearColumnaVertical(Transform parent, string nombre)
        {
            GameObject col = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);

            LayoutElement le = col.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            return col.transform;
        }

        private static GameObject CrearSubPanelVertical(Transform parent, string nombre)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup));
            obj.transform.SetParent(parent, false);
            EstirarRect(obj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = obj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return obj;
        }

        private FilaSelectorUI CrearFilaBarraGrafica(
            Transform parent,
            string titulo,
            int totalSegmentos,
            Action onPrev,
            Action onNext,
            Action<int> onSeleccionarNivel)
        {
            int segCount = Mathf.Clamp(totalSegmentos, 2, 4);

            GameObject row = new GameObject($"FilaBarra_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.preferredHeight = 58f;
            rowLe.minHeight = 58f;
            rowLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 4, 4);
            vlg.spacing = 3f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Cabecera: Título (izquierda) + Tecnología actual (derecha)
            GameObject topRow = new GameObject("CabeceraBarra", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(row.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 20f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 6f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTitulo = CrearTexto(topRow.transform, "Titulo", titulo, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.enableAutoSizing = true;
            lblTitulo.fontSizeMin = 10f;
            lblTitulo.fontSizeMax = 13f;
            lblTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI lblValor = CrearTexto(topRow.transform, "Valor", "Básico", 11.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            lblValor.enableAutoSizing = true;
            lblValor.fontSizeMin = 9f;
            lblValor.fontSizeMax = 11.5f;
            LayoutElement valLe = lblValor.gameObject.AddComponent<LayoutElement>();
            valLe.preferredWidth = 178f;
            valLe.minWidth = 110f;

            // Fila interactiva: [ - ]  [ ■  ■  ■  ■ ]  [ + ]
            GameObject barRow = new GameObject("FilaBarraInteractiva", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            barRow.transform.SetParent(row.transform, false);
            LayoutElement barLe = barRow.GetComponent<LayoutElement>();
            barLe.preferredHeight = 26f;
            barLe.minHeight = 26f;
            barLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = barRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            CrearBoton(barRow.transform, "BtnPrev", "−", 15f, FontStyles.Bold, out Button btnPrev, out Image bgPrev, out TextMeshProUGUI txtPrev);
            btnPrev.gameObject.AddComponent<LayoutElement>().preferredWidth = 34f;
            btnPrev.onClick.AddListener(() => onPrev?.Invoke());

            GameObject segContainer = new GameObject("SegmentosBarra", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            segContainer.transform.SetParent(barRow.transform, false);
            segContainer.GetComponent<LayoutElement>().flexibleWidth = 1f;
            HorizontalLayoutGroup segHlg = segContainer.GetComponent<HorizontalLayoutGroup>();
            segHlg.spacing = 5f;
            segHlg.padding = new RectOffset(2, 2, 3, 3);
            segHlg.childAlignment = TextAnchor.MiddleCenter;
            segHlg.childControlWidth = true;
            segHlg.childControlHeight = true;
            segHlg.childForceExpandWidth = true;
            segHlg.childForceExpandHeight = true;

            Image[] segImgs = new Image[segCount];
            Button[] segBtns = new Button[segCount];
            for (int s = 0; s < segCount; s++)
            {
                int nivelSeg = s + 1;
                GameObject segObj = new GameObject($"Seg_{nivelSeg}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                segObj.transform.SetParent(segContainer.transform, false);
                segObj.GetComponent<LayoutElement>().flexibleWidth = 1f;
                Image sImg = segObj.GetComponent<Image>();
                Button sBtn = segObj.GetComponent<Button>();
                sBtn.targetGraphic = sImg;
                sBtn.transition = Selectable.Transition.None;
                sBtn.onClick.AddListener(() => onSeleccionarNivel?.Invoke(nivelSeg));
                segImgs[s] = sImg;
                segBtns[s] = sBtn;
            }

            CrearBoton(barRow.transform, "BtnNext", "+", 15f, FontStyles.Bold, out Button btnNext, out Image bgNext, out TextMeshProUGUI txtNext);
            btnNext.gameObject.AddComponent<LayoutElement>().preferredWidth = 34f;
            btnNext.onClick.AddListener(() => onNext?.Invoke());

            // Botón inline de desbloqueo permanente (visible solo en estado "Listo para investigar")
            CrearBoton(row.transform, "BtnDesbloquear", "DESBLOQUEAR", 11.5f, FontStyles.Bold, out Button btnUnlock, out Image bgUnlock, out TextMeshProUGUI txtUnlock);
            LayoutElement unlockLe = btnUnlock.gameObject.AddComponent<LayoutElement>();
            unlockLe.preferredHeight = 26f;
            unlockLe.minHeight = 26f;
            unlockLe.flexibleHeight = 0f;
            btnUnlock.gameObject.SetActive(false);

            FilaSelectorUI fila = new FilaSelectorUI
            {
                rootObj = row,
                layoutFila = rowLe,
                fondoFila = row.GetComponent<Image>(),
                etiquetaTitulo = lblTitulo,
                etiquetaValor = lblValor,
                botonAnterior = btnPrev,
                botonSiguiente = btnNext,
                fondoBtnAnterior = bgPrev,
                fondoBtnSiguiente = bgNext,
                textoBtnAnterior = txtPrev,
                textoBtnSiguiente = txtNext,
                botonDesbloquear = btnUnlock,
                fondoBtnDesbloquear = bgUnlock,
                textoBtnDesbloquear = txtUnlock,
                esBarraGrafica = true,
                totalSegmentosBarra = segCount,
                segmentosBarra = segImgs,
                botonesSegmentoBarra = segBtns
            };
            btnUnlock.onClick.AddListener(() => fila.accionDesbloquearActual?.Invoke());
            _todasLasFilas.Add(fila);
            return fila;
        }

        private FilaSelectorUI CrearFilaSelector(Transform parent, string titulo, Action onPrev, Action onNext)
        {
            GameObject row = new GameObject($"Fila_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.preferredHeight = 54f;
            rowLe.minHeight = 54f;
            rowLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 4, 4);
            vlg.spacing = 3f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTitulo = CrearTexto(row.transform, "Titulo", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.overflowMode = TextOverflowModes.Overflow;
            LayoutElement tituloLe = lblTitulo.gameObject.AddComponent<LayoutElement>();
            tituloLe.preferredHeight = 16f;
            tituloLe.minHeight = 16f;

            GameObject selectorRow = new GameObject("FilaSelector", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            selectorRow.transform.SetParent(row.transform, false);
            LayoutElement selLe = selectorRow.GetComponent<LayoutElement>();
            selLe.preferredHeight = 25f;
            selLe.minHeight = 25f;
            selLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = selectorRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            CrearBoton(selectorRow.transform, "BtnPrev", "<", 14f, FontStyles.Bold, out Button btnPrev, out Image bgPrev, out TextMeshProUGUI txtPrev);
            btnPrev.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;
            btnPrev.onClick.AddListener(() => onPrev?.Invoke());

            TextMeshProUGUI lblValor = CrearTexto(selectorRow.transform, "Valor", "Básico", 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblValor.enableAutoSizing = true;
            lblValor.fontSizeMin = 9.5f;
            lblValor.fontSizeMax = 13f;
            lblValor.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(selectorRow.transform, "BtnNext", ">", 14f, FontStyles.Bold, out Button btnNext, out Image bgNext, out TextMeshProUGUI txtNext);
            btnNext.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;
            btnNext.onClick.AddListener(() => onNext?.Invoke());

            // Botón inline de desbloqueo permanente (oculto por defecto; visible solo en estado "Listo para investigar")
            CrearBoton(row.transform, "BtnDesbloquear", "DESBLOQUEAR", 11.5f, FontStyles.Bold, out Button btnUnlock, out Image bgUnlock, out TextMeshProUGUI txtUnlock);
            LayoutElement unlockLe = btnUnlock.gameObject.AddComponent<LayoutElement>();
            unlockLe.preferredHeight = 28f;
            unlockLe.minHeight = 28f;
            unlockLe.flexibleHeight = 0f;
            btnUnlock.gameObject.SetActive(false);

            FilaSelectorUI fila = new FilaSelectorUI
            {
                rootObj = row,
                layoutFila = rowLe,
                fondoFila = row.GetComponent<Image>(),
                etiquetaTitulo = lblTitulo,
                etiquetaValor = lblValor,
                botonAnterior = btnPrev,
                botonSiguiente = btnNext,
                fondoBtnAnterior = bgPrev,
                fondoBtnSiguiente = bgNext,
                textoBtnAnterior = txtPrev,
                textoBtnSiguiente = txtNext,
                botonDesbloquear = btnUnlock,
                fondoBtnDesbloquear = bgUnlock,
                textoBtnDesbloquear = txtUnlock
            };
            btnUnlock.onClick.AddListener(() => fila.accionDesbloquearActual?.Invoke());
            _todasLasFilas.Add(fila);
            return fila;
        }

        private FilaSwitchUI CrearFilaSwitch(Transform parent, string titulo, Action onToggle)
        {
            GameObject row = new GameObject($"Switch_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.preferredHeight = 50f;
            rowLe.minHeight = 50f;
            rowLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 4, 4);
            vlg.spacing = 3f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTitulo = CrearTexto(row.transform, "Titulo", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.overflowMode = TextOverflowModes.Overflow;
            LayoutElement tituloLe = lblTitulo.gameObject.AddComponent<LayoutElement>();
            tituloLe.preferredHeight = 16f;
            tituloLe.minHeight = 16f;

            CrearBoton(row.transform, "BtnSwitch", "DESACTIVADO", 11.5f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            LayoutElement btnLe = btn.gameObject.AddComponent<LayoutElement>();
            btnLe.preferredHeight = 24f;
            btnLe.minHeight = 24f;
            btn.onClick.AddListener(() => onToggle?.Invoke());

            FilaSwitchUI sw = new FilaSwitchUI
            {
                rootObj = row,
                fondoFila = row.GetComponent<Image>(),
                etiquetaTitulo = lblTitulo,
                botonSwitch = btn,
                fondoSwitch = bg,
                textoSwitch = txt
            };
            _todosLosSwitches.Add(sw);
            return sw;
        }

        // =====================================================================
        // ACCIONES DE USUARIO
        // =====================================================================

        private bool EsRemakeActual => logicaVideoJuegos?.ProyectoActualEnConfiguracion?.EsRemake == true;

        private void CambiarEpoca(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int count = Enum.GetValues(typeof(EpocaHistoria)).Length;
            h.epoca = (EpocaHistoria)(((int)h.epoca + delta + count) % count);
            RefrescarDatosYVisual();
        }

        private void CambiarTonoNarrativo(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int count = Enum.GetValues(typeof(TonoNarrativo)).Length;
            h.tonoNarrativo = (TonoNarrativo)(((int)h.tonoNarrativo + delta + count) % count);
            RefrescarDatosYVisual();
        }

        private void CambiarPersonajes(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            h.personajes = (NivelPersonajes)Mathf.Clamp((int)h.personajes + delta, 0, (int)perfil.maxPersonajes);
            RefrescarDatosYVisual();
        }

        private void CambiarProtagonistas(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadProtagonistas = Mathf.Clamp(h.cantidadProtagonistas + delta, 1, 5);
            RefrescarDatosYVisual();
        }

        private void CambiarVillanos(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadVillanos = Mathf.Clamp(h.cantidadVillanos + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void CambiarSistemaDialogos(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int max = Enum.GetValues(typeof(SistemaDialogos)).Length - 1;
            h.sistemaDialogos = (SistemaDialogos)Mathf.Clamp((int)h.sistemaDialogos + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleCompanerosNPC()
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.activarCompanerosNPC = !h.activarCompanerosNPC;
            h.cantidadAliados = Mathf.Clamp(h.cantidadAliados, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarTipoCompaneros(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int max = Enum.GetValues(typeof(TipoCompanerosNPC)).Length - 1;
            h.tipoCompanerosNPC = (TipoCompanerosNPC)Mathf.Clamp((int)h.tipoCompanerosNPC + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarCantidadAliados(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadAliados = Mathf.Clamp(h.cantidadAliados + delta, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarDuracion(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            h.duracion = (DuracionCampana)Mathf.Clamp((int)h.duracion + delta, 0, (int)perfil.maxDuracion);
            RefrescarDatosYVisual();
        }

        private void CambiarCinematicas(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            h.cinematicas = (NivelCinematicas)Mathf.Clamp((int)h.cinematicas + delta, 0, (int)perfil.maxCinematicas);
            RefrescarDatosYVisual();
        }

        private void ToggleMultiplesFinales()
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.activarMultiplesFinales = !h.activarMultiplesFinales;
            h.cantidadFinalesAlternos = Mathf.Clamp(h.cantidadFinalesAlternos, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarFinalesAlternos(int delta)
        {
            if (EsRemakeActual) return;
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadFinalesAlternos = Mathf.Clamp(h.cantidadFinalesAlternos + delta, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarMisionesSecundarias(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadMisionesSecundarias = Mathf.Clamp(h.cantidadMisionesSecundarias + delta, 0, 30);
            RefrescarDatosYVisual();
        }

        private void ToggleSombras()
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            if (g == null) return;
            g.activarSombras = !g.activarSombras;
            if (g.activarSombras && g.sombras == NivelCalidadGrafica.Desactivado) g.sombras = NivelCalidadGrafica.Basico;
            RefrescarDatosYVisual();
        }

        private void ToggleAgua()
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            if (g == null) return;
            g.activarAgua = !g.activarAgua;
            if (g.activarAgua && g.agua == NivelCalidadGrafica.Desactivado) g.agua = NivelCalidadGrafica.Basico;
            RefrescarDatosYVisual();
        }

        private void CambiarAnimaciones(int delta)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)perfil.maxAnimaciones;
            g.animaciones = (NivelAnimaciones)Mathf.Clamp((int)g.animaciones + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleExpresionesFaciales()
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            if (g == null) return;
            _mensajeFeedbackTemporal = "";
            g.activarExpresionesFaciales = !g.activarExpresionesFaciales;
            RefrescarDatosYVisual();
        }

        private void CambiarExpresionesFaciales(int delta)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)perfil.maxExpresionesFaciales;
            g.expresionesFaciales = (NivelExpresionesFaciales)Mathf.Clamp((int)g.expresionesFaciales + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarComposicionMusical(int delta)
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            int max = Enum.GetValues(typeof(NivelComposicionMusical)).Length - 1;
            a.composicionMusical = (NivelComposicionMusical)Mathf.Clamp((int)a.composicionMusical + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleMusicaDinamica()
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            a.activarMusicaDinamica = !a.activarMusicaDinamica;
            RefrescarDatosYVisual();
        }

        private void CambiarCantidadPistasOST(int delta)
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            a.cantidadPistasOST = Mathf.Clamp(a.cantidadPistasOST + delta, MusicaAudioJuego.MinPistasOST, MusicaAudioJuego.MaxPistasOST);
            RefrescarDatosYVisual();
        }

        private void CambiarTecnologiaAudio(int delta)
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            int max = Enum.GetValues(typeof(TecnologiaAudio)).Length - 1;
            a.tecnologiaAudio = (TecnologiaAudio)Mathf.Clamp((int)a.tecnologiaAudio + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarEfectosSFX(int delta)
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            int max = Enum.GetValues(typeof(NivelEfectosSonidoSFX)).Length - 1;
            a.efectosSonidoSFX = (NivelEfectosSonidoSFX)Mathf.Clamp((int)a.efectosSonidoSFX + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleAcusticaDinamica()
        {
            var a = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.musicaAudio;
            if (a == null) return;
            _mensajeFeedbackTemporal = "";
            a.activarAcusticaDinamica = !a.activarAcusticaDinamica;
            RefrescarDatosYVisual();
        }

        private void MostrarAvisoLaboratorioID(string nombreOpcion)
        {
            _mensajeFeedbackTemporal = $"'{nombreOpcion}' se desbloquea en el Laboratorio I+D (botón I+D en el HUD).";
            RefrescarDatosYVisual();
        }

        private void OnDesbloquearComposicionMusicalClicked(NivelComposicionMusical nivel)
            => MostrarAvisoLaboratorioID(MusicaAudioJuego.FormatearComposicion(nivel));

        private void OnDesbloquearTecnologiaAudioClicked(TecnologiaAudio tecnologia)
            => MostrarAvisoLaboratorioID(MusicaAudioJuego.FormatearTecnologiaAudio(tecnologia));

        private void OnDesbloquearTramoPistasOSTClicked()
            => MostrarAvisoLaboratorioID("Ampliación de Pistas OST");

        private void OnDesbloquearSFXClicked(NivelEfectosSonidoSFX sfx)
            => MostrarAvisoLaboratorioID(MusicaAudioJuego.FormatearSFX(sfx));

        private void OnIdiomaDoblajeClicked(IdiomaDoblaje idioma)
        {
            var dob = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.idiomasDoblaje;
            if (dob == null || logicaVideoJuegos == null) return;

            if (!IdiomaDoblajeJuegos.EstaIdiomaDesbloqueado(idioma))
            {
                MostrarAvisoLaboratorioID($"Doblaje: {idioma}");
                return;
            }

            _mensajeFeedbackTemporal = "";
            bool nuevoEstado = !IdiomaDoblajeJuegos.EstaIdiomaActivo(dob, idioma);
            IdiomaDoblajeJuegos.EstablecerIdiomaActivo(dob, idioma, nuevoEstado);
            IdiomaDoblajeJuegos.AplicarRestricciones(dob);
            RefrescarDatosYVisual();
        }

        private void ToggleActivarDoblaje()
        {
            var dob = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.idiomasDoblaje;
            if (dob == null) return;
            _mensajeFeedbackTemporal = "";
            dob.activarDoblaje = !dob.activarDoblaje;
            IdiomaDoblajeJuegos.AplicarRestricciones(dob);
            RefrescarDatosYVisual();
        }

        private void CambiarEmpresaDoblaje(int delta)
        {
            var dob = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.idiomasDoblaje;
            if (dob == null) return;
            _mensajeFeedbackTemporal = "";
            dob.indiceEmpresaDoblaje = Mathf.Clamp(dob.indiceEmpresaDoblaje + delta, 0, IdiomaDoblajeJuegos.EmpresasDoblaje.Length - 1);
            RefrescarDatosYVisual();
        }

        private void ToggleIdiomaDoblaje(Action<DatosIdiomasDoblajeProyecto> toggleAccion)
        {
            var dob = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.idiomasDoblaje;
            if (dob == null) return;
            _mensajeFeedbackTemporal = "";
            toggleAccion?.Invoke(dob);
            IdiomaDoblajeJuegos.AplicarRestricciones(dob);
            RefrescarDatosYVisual();
        }

        private void OnDesbloquearTecnologiaGraficaClicked(string claveOpcion, int nivel)
            => MostrarAvisoLaboratorioID(ReglasProduccion.ObtenerDatosDesbloqueoGrafico(claveOpcion, nivel).nombreVisible);

        private void OnDesbloquearEstudioDoblajeClicked(int indiceEstudio)
            => MostrarAvisoLaboratorioID(IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(indiceEstudio).nombre);

        private void EstablecerNivelGraficoDirecto(
            Func<DatosCalidadGraficaProyecto, NivelCalidadGrafica> getter,
            Action<DatosCalidadGraficaProyecto, NivelCalidadGrafica> setter,
            Func<PerfilReglasProduccion, NivelCalidadGrafica> maxGetter,
            int nivelObjetivo,
            int minValor = 0)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)maxGetter(perfil);
            if (max <= 0 && minValor == 0) return;

            int actual = (int)getter(g);
            // Si el jugador hace clic de nuevo en el primer segmento activo y el mínimo es 0, baja a Desactivado (0)
            int destino = (actual == nivelObjetivo && nivelObjetivo == 1 && minValor == 0)
                ? 0
                : Mathf.Clamp(nivelObjetivo, minValor, Mathf.Max(minValor, max));

            setter(g, (NivelCalidadGrafica)destino);
            RefrescarDatosYVisual();
        }

        private void EstablecerAnimacionesDirecto(int nivelObjetivo)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)perfil.maxAnimaciones;
            int actual = (int)g.animaciones;
            int destino = (actual == nivelObjetivo && nivelObjetivo == 1) ? 0 : Mathf.Clamp(nivelObjetivo, 0, max);
            g.animaciones = (NivelAnimaciones)destino;
            RefrescarDatosYVisual();
        }

        private void EstablecerExpresionesFacialesDirecto(int nivelObjetivo)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)perfil.maxExpresionesFaciales;
            int actual = (int)g.expresionesFaciales;
            int destino = (actual == nivelObjetivo && nivelObjetivo == 1) ? 0 : Mathf.Clamp(nivelObjetivo, 0, max);
            g.expresionesFaciales = (NivelExpresionesFaciales)destino;
            RefrescarDatosYVisual();
        }

        private void CambiarGrafico(
            Func<DatosCalidadGraficaProyecto, NivelCalidadGrafica> getter,
            Action<DatosCalidadGraficaProyecto, NivelCalidadGrafica> setter,
            Func<PerfilReglasProduccion, NivelCalidadGrafica> maxGetter,
            int delta,
            int minValor = 0)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            _mensajeFeedbackTemporal = "";
            int max = (int)maxGetter(perfil);
            int nuevo = Mathf.Clamp((int)getter(g) + delta, minValor, Mathf.Max(minValor, max));
            setter(g, (NivelCalidadGrafica)nuevo);
            RefrescarDatosYVisual();
        }

        private void OnToggleMecanicaSistema(TipoMecanicaSistema tipo)
        {
            var mec = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mecanicasSistemas;
            if (mec == null) return;
            _mensajeFeedbackTemporal = "";
            mec.Alternar(tipo);
            RefrescarDatosYVisual();
        }

        private void OnToggleJuegoComoServicio()
        {
            var srv = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.juegoComoServicio;
            if (srv == null) return;
            _mensajeFeedbackTemporal = "";
            srv.activarJuegoComoServicio = !srv.activarJuegoComoServicio;
            RefrescarDatosYVisual();
        }

        private void OnToggleOpcionServicio(TipoOpcionServicio tipo)
        {
            var srv = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.juegoComoServicio;
            if (srv == null || logicaVideoJuegos == null) return;
            int anoActual = logicaVideoJuegos.AnoActualJuego;
            if (!JuegosDeServicio.EstaDisponibleEnAno(tipo, anoActual))
            {
                _mensajeFeedbackTemporal = $"{JuegosDeServicio.ObtenerDefinicion(tipo).nombre} estará disponible a partir del año {JuegosDeServicio.ObtenerAnoDesbloqueo(tipo)}.";
                RefrescarDatosYVisual();
                return;
            }
            _mensajeFeedbackTemporal = "";
            srv.Alternar(tipo);
            RefrescarDatosYVisual();
        }

        // --- Acciones Pestaña 6: Calidad Técnica ---
        private void CambiarTestingQA(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.nivelTestingQA = (NivelTestingQA)Mathf.Clamp((int)t.nivelTestingQA + delta, 0, 5);
            RefrescarDatosYVisual();
        }

        private void ToggleParcheDia1()
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null || logicaVideoJuegos == null) return;
            if (!CalidadTecnicaJuegos.EstaDisponibleParcheDia1(logicaVideoJuegos.AnoActualJuego)) return;
            _mensajeFeedbackTemporal = "";
            t.activarParcheDia1 = !t.activarParcheDia1;
            RefrescarDatosYVisual();
        }

        private void ToggleAntiCheat()
        {
            var proy = logicaVideoJuegos?.ProyectoActualEnConfiguracion;
            if (proy?.calidadTecnica == null) return;
            if (!CalidadTecnicaJuegos.PermiteAntiCheat(proy.mecanicasSistemas)) return;
            _mensajeFeedbackTemporal = "";
            proy.calidadTecnica.activarAntiCheat = !proy.calidadTecnica.activarAntiCheat;
            RefrescarDatosYVisual();
        }

        private void CambiarNivelAntiCheat(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.nivelAntiCheat = (NivelAntiCheat)Mathf.Clamp((int)t.nivelAntiCheat + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void TogglePruebasEstres()
        {
            var proy = logicaVideoJuegos?.ProyectoActualEnConfiguracion;
            if (proy?.calidadTecnica == null) return;
            if (!CalidadTecnicaJuegos.PermitePruebasEstres(proy.mecanicasSistemas, proy.juegoComoServicio)) return;
            _mensajeFeedbackTemporal = "";
            proy.calidadTecnica.activarPruebasEstres = !proy.calidadTecnica.activarPruebasEstres;
            RefrescarDatosYVisual();
        }

        private void CambiarDRM(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.proteccionDRM = (NivelProteccionDRM)Mathf.Clamp((int)t.proteccionDRM + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void CambiarResolucionObjetivo(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.resolucionObjetivo = (ResolucionObjetivo)Mathf.Clamp((int)t.resolucionObjetivo + delta, 0, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarRendimientoFPS(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.rendimientoFPS = (RendimientoFPS)Mathf.Clamp((int)t.rendimientoFPS + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void CambiarOptimizacionHardware(int delta)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null) return;
            _mensajeFeedbackTemporal = "";
            t.optimizacionHardware = (NivelOptimizacionHardware)Mathf.Clamp((int)t.optimizacionHardware + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void OnDesbloquearResolucionClicked(ResolucionObjetivo res)
            => MostrarAvisoLaboratorioID($"Resolución {CalidadTecnicaJuegos.FormatearResolucion(res)}");

        private void OnDesbloquearFPSClicked(RendimientoFPS fps)
            => MostrarAvisoLaboratorioID($"Rendimiento {CalidadTecnicaJuegos.FormatearFPS(fps)}");

        private void OnSwitchTecnicoClicked(TipoSwitchTecnico sw)
        {
            var t = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadTecnica;
            if (t == null || logicaVideoJuegos == null) return;

            EstadoDesbloqueoOpcion estado = CalidadTecnicaJuegos.EvaluarEstadoSwitch(sw, logicaVideoJuegos.AnoActualJuego);
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno) return;

            if (estado == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                MostrarAvisoLaboratorioID(sw.ToString());
                return;
            }

            _mensajeFeedbackTemporal = "";
            bool actual = CalidadTecnicaJuegos.EstaSwitchActivo(t, sw);
            CalidadTecnicaJuegos.EstablecerSwitchActivo(t, sw, !actual);
            RefrescarDatosYVisual();
        }

        // --- Acciones Pestaña 7: Mundo y Progresión ---
        private void CambiarEstructuraMapa(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.estructuraMapa = (EstructuraMapa)Mathf.Clamp((int)m.estructuraMapa + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void CambiarVariedadBiomas(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.variedadBiomas = (VariedadBiomas)Mathf.Clamp((int)m.variedadBiomas + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void CambiarInterioresExplorables(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.interioresExplorables = (InterioresExplorables)Mathf.Clamp((int)m.interioresExplorables + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void CambiarDisenoNiveles(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.disenoNiveles = (DisenoNiveles)Mathf.Clamp((int)m.disenoNiveles + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void CambiarSecretosColeccionables(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.secretosColeccionables = (SecretosColeccionables)Mathf.Clamp((int)m.secretosColeccionables + delta, 0, 2);
            RefrescarDatosYVisual();
        }

        private void ToggleViajeRapido()
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.activarViajeRapido = !m.activarViajeRapido;
            RefrescarDatosYVisual();
        }

        private void CambiarEsquemaDificultad(int delta)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null) return;
            _mensajeFeedbackTemporal = "";
            m.esquemaDificultad = (EsquemaDificultad)Mathf.Clamp((int)m.esquemaDificultad + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void OnDesbloquearEstructuraMapaClicked(EstructuraMapa mapa)
            => MostrarAvisoLaboratorioID(MundoProgresion.FormatearEstructuraMapa(mapa));

        private void OnSwitchMundoClicked(TipoSwitchMundo sw)
        {
            var m = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.mundoProgresion;
            if (m == null || logicaVideoJuegos == null) return;

            EstadoDesbloqueoOpcion estado = MundoProgresion.EvaluarEstadoSwitch(sw, logicaVideoJuegos.AnoActualJuego);
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno) return;

            if (estado == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                MostrarAvisoLaboratorioID(sw.ToString());
                return;
            }

            _mensajeFeedbackTemporal = "";
            bool actual = MundoProgresion.EstaSwitchActivo(m, sw);
            MundoProgresion.EstablecerSwitchActivo(m, sw, !actual);
            RefrescarDatosYVisual();
        }

        private static void ConfigurarAutoSizeTab(TextMeshProUGUI txt)
        {
            if (txt == null) return;
            txt.enableAutoSizing = true;
            txt.fontSizeMin = 9f;
            txt.fontSizeMax = 12f;
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA
        // =====================================================================

        private void RefrescarAvisoReglas()
        {
            if (_avisoReglasText == null || logicaVideoJuegos?.PerfilReglasActual == null) return;

            if (!string.IsNullOrEmpty(_mensajeFeedbackTemporal))
            {
                _avisoReglasText.gameObject.SetActive(true);
                _avisoReglasText.text = _mensajeFeedbackTemporal;
                return;
            }

            if (!logicaVideoJuegos.ValidarOpcionesDesbloqueadasParaDesarrollo(out string avisoBloqueo))
            {
                _avisoReglasText.gameObject.SetActive(true);
                _avisoReglasText.text = avisoBloqueo;
                return;
            }

            var perfil = logicaVideoJuegos.PerfilReglasActual;
            var proyActual = logicaVideoJuegos.ProyectoActualEnConfiguracion;
            bool esRemake = proyActual != null && proyActual.EsRemake;
            string aviso;
            if (_pestanaActual == PestanaPrincipal.Historia)
            {
                aviso = esRemake
                    ? $"Remake de {proyActual.nombreJuegoOrigenSaga}: Historia, protagonistas y villanos heredados (bloqueados). Puedes añadir Misiones Secundarias y mejorar Cinemáticas."
                    : perfil.avisoHistoria;
            }
            else if (_pestanaActual == PestanaPrincipal.CalidadGrafica)
            {
                if (esRemake)
                {
                    SistemaSagasYRemakes.EvaluarSaltoGraficoRemake(proyActual, out int exOrig, out int exAct, out int deltaGr, out _, out _);
                    aviso = deltaGr > 0
                        ? $"Remake de {proyActual.nombreJuegoOrigenSaga}: Salto gráfico +{deltaGr} pts (Original: {exOrig}/100 → Actual: {exAct}/100). ¡Mejora visual detectada!"
                        : $"⚠ Remake de {proyActual.nombreJuegoOrigenSaga}: Mejora los gráficos por encima del clásico original ({exOrig}/100, actual: {exAct}/100) para evitar críticas negativas.";
                }
                else
                {
                    aviso = perfil.avisoGraficos;
                }
            }
            else if (_pestanaActual == PestanaPrincipal.MusicaYAudio)
            {
                aviso = MusicaAudioJuego.ObtenerAvisoTecnologiaAudio(logicaVideoJuegos.AnoActualJuego);
            }
            else if (_pestanaActual == PestanaPrincipal.IdiomasDoblaje)
            {
                var dob = logicaVideoJuegos.ProyectoActualEnConfiguracion?.idiomasDoblaje;
                aviso = (dob != null && dob.activarDoblaje)
                    ? "Inglés incluido • Investiga más idiomas y estudios en el Laboratorio I+D • Cada idioma suma +35% costo y +1 semana."
                    : "";
            }
            else if (_pestanaActual == PestanaPrincipal.MecanicasYSistemas)
            {
                if (_subPestanaMecanicas == 1)
                {
                    var srv = logicaVideoJuegos.ProyectoActualEnConfiguracion?.juegoComoServicio;
                    int anoActual = logicaVideoJuegos.AnoActualJuego;
                    if (srv != null && srv.activarJuegoComoServicio)
                    {
                        float mantMensual = JuegosDeServicio.CalcularMantenimientoMensualUSD(srv, anoActual);
                        aviso = $"Live Service activo (Año {anoActual}): {srv.ContarOpcionesActivas()} opciones activas • Mantenimiento estimado: ${mantMensual:N0} USD/mes.";
                    }
                    else
                    {
                        aviso = $"Año {anoActual}: activa Juego como Servicio para habilitar monetización recurrente según su año histórico.";
                    }
                }
                else
                {
                    var datosProy = logicaVideoJuegos.ProyectoActualEnConfiguracion;
                    var mec = datosProy?.mecanicasSistemas;
                    int activas = mec != null ? mec.ContarMecanicasActivas() : 0;
                    Empleados empQa = FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
                    var cargaBugsPrev = SistemaBugsYDepuracion.CalcularCargaBugsProyecto(datosProy, logicaVideoJuegos.AnoActualJuego, logicaVideoJuegos.ConsolasJuegoManager, empQa);
                    string riesgoBugs = cargaBugsPrev.bugsTotalesEstimados >= 45 ? "Muy alto"
                        : (cargaBugsPrev.bugsTotalesEstimados >= 26 ? "Alto"
                        : (cargaBugsPrev.bugsTotalesEstimados >= 14 ? "Moderado" : "Bajo"));
                    string qaTxt = cargaBugsPrev.cantidadTesters > 0
                        ? $"CEO + {cargaBugsPrev.cantidadTesters} Tester{(cargaBugsPrev.cantidadTesters == 1 ? "" : "s")}"
                        : "Solo CEO (contrata Testers QA)";
                    ResumenEvaluacionMecanicas ev = datosProy != null ? datosProy.evaluacionMecanicas : default;
                    if (ev.esencialesTotales > 0)
                    {
                        string estadoEsenc = ev.esencialesFaltantes > 0
                            ? $"Esenciales: {ev.esencialesActivas}/{ev.esencialesTotales} (faltan {ev.esencialesFaltantes}: -{ev.penalizacionResenaFaltantes:0} nota)"
                            : $"¡Esenciales: {ev.esencialesActivas}/{ev.esencialesTotales}!";
                        aviso = $"{estadoEsenc} • Riesgo de bugs: {riesgoBugs} • Depura en Fase 3: {qaTxt}";
                    }
                    else
                    {
                        aviso = $"Mecánicas: {activas}/{MecanicasSistemasJuegos.CatalogoMecanicas.Length} • Riesgo de bugs: {riesgoBugs} • Depura en Fase 3: {qaTxt}";
                    }
                }
            }
            else if (_pestanaActual == PestanaPrincipal.CalidadTecnica)
            {
                var datosProy = logicaVideoJuegos.ProyectoActualEnConfiguracion;
                ResumenCalidadTecnica resTec = datosProy != null ? datosProy.resumenCalidadTecnica : default;
                int anoActual = logicaVideoJuegos.AnoActualJuego;
                aviso = _subPestanaTecnica == 0
                    ? $"Año {anoActual} • Reducción de bugs al lanzamiento: -{resTec.reduccionBugsPorcentaje:0}% • Bono crítica QA: +{resTec.bonoNotaCritica:0} pts."
                    : $"Año {anoActual} • Optimización y accesibilidad: +{resTec.bonoReputacion:0} reputación • +{resTec.bonoFansPorcentaje:0}% alcance de fans.";
            }
            else
            {
                var datosProy = logicaVideoJuegos.ProyectoActualEnConfiguracion;
                ResumenMundoProgresion resMun = datosProy != null ? datosProy.resumenMundoProgresion : default;
                int anoActual = logicaVideoJuegos.AnoActualJuego;
                if (_subPestanaMundo == 0)
                {
                    string sinMapa = resMun.tieneSinergiaMundoAbierto ? " • ¡Sinergia Mundo Abierto activa!" : "";
                    aviso = $"Año {anoActual} • Diseño del Mundo: +{resMun.bonoNotaCritica:0.#} nota crítica{sinMapa}";
                }
                else
                {
                    aviso = $"Año {anoActual} • Rejugabilidad: +{resMun.bonoRejugabilidad:0} pts • Hype orgánico: +{resMun.bonoHypeOrganicoPorcentaje:0}% • Reputación: +{resMun.bonoReputacion:0}.";
                }
            }

            _avisoReglasText.gameObject.SetActive(!string.IsNullOrEmpty(aviso));
            _avisoReglasText.text = aviso ?? "";
        }

        private void RefrescarDatosYVisual()
        {
            if (logicaVideoJuegos == null || !_uiConstruida) return;

            var datos = logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            var perfil = logicaVideoJuegos.PerfilReglasActual;
            var h = datos.historia;
            var g = datos.calidadGrafica;

            _subtituloHeaderText.text = $"{datos.nombreVideojuego}  •  {datos.nombreTematica}  •  {datos.nombreGenero}  •  {datos.nombreDimension}  •  Clasif: {datos.etiquetaClasificacionUI}";
            RefrescarAvisoReglas();

            // Historia (en Remake, se bloquea narrativa base, protagonistas y villanos; se permiten Cinemáticas y Misiones Secundarias)
            bool esRemake = datos.EsRemake;
            if (_etiquetaSinopsis != null)
            {
                _etiquetaSinopsis.text = esRemake
                    ? "SINOPSIS DEL CLÁSICO ORIGINAL (BLOQUEADA EN REMAKE)"
                    : "SINOPSIS DEL VIDEOJUEGO (OPCIONAL)";
            }
            if (_inputSinopsis != null)
            {
                _inputSinopsis.SetTextWithoutNotify(h.sinopsis ?? "");
                _inputSinopsis.interactable = !esRemake;
            }

            _filaEpoca.etiquetaValor.text = esRemake ? $"{FormatearEpoca(h.epoca)} (Bloqueado)" : FormatearEpoca(h.epoca);
            _filaEpoca.botonAnterior.interactable = !esRemake;
            _filaEpoca.botonSiguiente.interactable = !esRemake;

            _filaTonoNarrativo.etiquetaValor.text = esRemake ? $"{FormatearTonoNarrativo(h.tonoNarrativo)} (Bloqueado)" : FormatearTonoNarrativo(h.tonoNarrativo);
            _filaTonoNarrativo.botonAnterior.interactable = !esRemake;
            _filaTonoNarrativo.botonSiguiente.interactable = !esRemake;

            if (_txtInfoTonoEdad != null)
            {
                var st = datos.sinergiaTonoEdad;
                string etiquetaSin = string.IsNullOrEmpty(st.etiquetaSinergia) ? "Sinergia Neutra" : st.etiquetaSinergia;
                string descSin = string.IsNullOrEmpty(st.mensajeSinergia) ? "" : $" — {st.mensajeSinergia}";
                _txtInfoTonoEdad.text = $"<b>Clasificación por Edad: {datos.etiquetaClasificacionUI}</b>  •  {etiquetaSin}{descSin}";
            }

            ActualizarFilaConLimite(_filaPersonajes, esRemake ? $"{FormatearPersonajes(h.personajes)} (Bloqueado)" : FormatearPersonajes(h.personajes), (int)h.personajes, 0, (int)perfil.maxPersonajes);
            ActualizarFilaConLimite(_filaProtagonistas, esRemake ? $"{h.cantidadProtagonistas} Protagonista{(h.cantidadProtagonistas > 1 ? "s" : "")} (Bloqueado)" : $"{h.cantidadProtagonistas} Protagonista{(h.cantidadProtagonistas > 1 ? "s" : "")}", h.cantidadProtagonistas, 1, 5);
            ActualizarFilaConLimite(_filaVillanos, esRemake ? $"{FormatearVillanos(h.cantidadVillanos)} (Bloqueado)" : FormatearVillanos(h.cantidadVillanos), h.cantidadVillanos, 0, 3);
            ActualizarFilaConLimite(_filaSistemaDialogos, esRemake ? $"{FormatearSistemaDialogos(h.sistemaDialogos)} (Bloqueado)" : FormatearSistemaDialogos(h.sistemaDialogos), (int)h.sistemaDialogos, 0, 2);

            _switchCompanerosNPC.estadoActivo = h.activarCompanerosNPC;
            _switchCompanerosNPC.botonSwitch.interactable = !esRemake;
            _switchCompanerosNPC.textoSwitch.text = h.activarCompanerosNPC
                ? (esRemake ? "ACTIVADO (BLOQUEADO)" : "ACTIVADO")
                : (esRemake ? "DESACTIVADO (BLOQUEADO)" : "DESACTIVADO (SOLO PROTAGONISTA)");
            if (_filaOpcionesCompanerosObj != null)
            {
                _filaOpcionesCompanerosObj.SetActive(h.activarCompanerosNPC);
            }
            ActualizarFilaConLimite(_filaTipoCompaneros, esRemake ? $"{FormatearTipoCompaneros(h.tipoCompanerosNPC)} (Bloqueado)" : FormatearTipoCompaneros(h.tipoCompanerosNPC), (int)h.tipoCompanerosNPC, 0, 3);
            ActualizarFilaConLimite(_filaCantidadAliados, esRemake ? $"{FormatearCantidadAliados(h.cantidadAliados)} (Bloqueado)" : FormatearCantidadAliados(h.cantidadAliados), h.cantidadAliados, 1, 4);
            if (_panelesHistoria[1] != null && _panelesHistoria[1].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesHistoria[1].GetComponent<RectTransform>());
            }
            ActualizarFilaConLimite(_filaDuracion, esRemake ? $"{FormatearDuracion(h.duracion)} (Bloqueado)" : FormatearDuracion(h.duracion), (int)h.duracion, 0, (int)perfil.maxDuracion);
            ActualizarFilaConLimite(_filaCinematicas, FormatearCinematicas(h.cinematicas), (int)h.cinematicas, 0, (int)perfil.maxCinematicas);

            _switchMultiplesFinales.estadoActivo = h.activarMultiplesFinales;
            _switchMultiplesFinales.botonSwitch.interactable = !esRemake;
            _switchMultiplesFinales.textoSwitch.text = h.activarMultiplesFinales
                ? (esRemake ? "ACTIVADO (BLOQUEADO)" : "ACTIVADO")
                : (esRemake ? "DESACTIVADO (BLOQUEADO)" : "DESACTIVADO");
            _filaFinalesAlternos.rootObj.SetActive(h.activarMultiplesFinales);
            ActualizarFilaConLimite(_filaFinalesAlternos, esRemake ? $"{FormatearFinalesAlternos(h.cantidadFinalesAlternos)} (Bloqueado)" : FormatearFinalesAlternos(h.cantidadFinalesAlternos), h.cantidadFinalesAlternos, 1, 4);
            ActualizarFilaConLimite(_filaMisionesSecundarias, FormatearMisionesSecundarias(h.cantidadMisionesSecundarias), h.cantidadMisionesSecundarias, 0, 30);

            if (esRemake)
            {
                BloquearBotonesFila(_filaPersonajes);
                BloquearBotonesFila(_filaProtagonistas);
                BloquearBotonesFila(_filaVillanos);
                BloquearBotonesFila(_filaSistemaDialogos);
                BloquearBotonesFila(_filaTipoCompaneros);
                BloquearBotonesFila(_filaCantidadAliados);
                BloquearBotonesFila(_filaDuracion);
                BloquearBotonesFila(_filaFinalesAlternos);
            }
            if (_panelesHistoria[2] != null && _panelesHistoria[2].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesHistoria[2].GetComponent<RectTransform>());
            }

            // Gráficos (barras escalonadas interactivas + etiquetas tecnológicas generacionales + medidor de hardware)
            int anoActualJuego = logicaVideoJuegos.AnoActualJuego;
            RefrescarPanelMedidorExigenciaGrafica(datos, anoActualJuego);

            ConfigurarFilaConDesbloqueoGrafico(_filaTexturas, "texturas", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("texturas", (int)g.texturas), (int)g.texturas, 0, (int)perfil.maxTexturas, anoActualJuego);
            ConfigurarFilaConDesbloqueoGrafico(_filaIluminacion, "iluminacion", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("iluminacion", (int)g.iluminacion), (int)g.iluminacion, 0, (int)perfil.maxIluminacion, anoActualJuego);

            _switchSombras.estadoActivo = g.activarSombras;
            _switchSombras.textoSwitch.text = g.activarSombras ? "ACTIVADO" : "DESACTIVADO";
            _filaSombras.rootObj.SetActive(g.activarSombras);
            ConfigurarFilaConDesbloqueoGrafico(_filaSombras, "sombras", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("sombras", (int)g.sombras), (int)g.sombras, 1, (int)perfil.maxSombras, anoActualJuego);

            ConfigurarFilaConDesbloqueoGrafico(_filaEfectosVisuales, "efectosVisuales", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("efectosVisuales", (int)g.efectosVisuales), (int)g.efectosVisuales, 1, (int)perfil.maxEfectosVisuales, anoActualJuego);
            ConfigurarFilaConDesbloqueoGrafico(_filaFisica, "fisica", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("fisica", (int)g.fisica), (int)g.fisica, 0, (int)perfil.maxFisica, anoActualJuego);
            ConfigurarFilaConDesbloqueoGrafico(_filaDestruccion, "destruccion", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("destruccion", (int)g.destruccion), (int)g.destruccion, 0, (int)perfil.maxDestruccion, anoActualJuego);
            ConfigurarFilaConDesbloqueoGrafico(_filaAnimaciones, "animaciones", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("animaciones", (int)g.animaciones), (int)g.animaciones, 0, (int)perfil.maxAnimaciones, anoActualJuego, bloquearSiMaximoCero: false);

            _switchExpresionesFaciales.estadoActivo = g.activarExpresionesFaciales;
            _switchExpresionesFaciales.textoSwitch.text = g.activarExpresionesFaciales ? "ACTIVADO" : "DESACTIVADO";
            _filaExpresionesFaciales.rootObj.SetActive(g.activarExpresionesFaciales);
            ConfigurarFilaConDesbloqueoGrafico(_filaExpresionesFaciales, "expresionesFaciales", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("expresionesFaciales", (int)g.expresionesFaciales), (int)g.expresionesFaciales, 0, (int)perfil.maxExpresionesFaciales, anoActualJuego, bloquearSiMaximoCero: false);

            _switchAgua.estadoActivo = g.activarAgua;
            _switchAgua.textoSwitch.text = g.activarAgua ? "ACTIVADO" : "DESACTIVADO";
            _filaAgua.rootObj.SetActive(g.activarAgua);
            ConfigurarFilaConDesbloqueoGrafico(_filaAgua, "agua", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("agua", (int)g.agua), (int)g.agua, 1, (int)perfil.maxAgua, anoActualJuego);

            ConfigurarFilaConDesbloqueoGrafico(_filaReflejos, "reflejos", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("reflejos", (int)g.reflejos), (int)g.reflejos, 0, (int)perfil.maxReflejos, anoActualJuego);
            ConfigurarFilaConDesbloqueoGrafico(_filaClima, "clima", PotenciaGraficaHardware.ObtenerEtiquetaTecnologicaGrafica("clima", (int)g.clima), (int)g.clima, 0, (int)perfil.maxClima, anoActualJuego);

            if (_panelesGraficos[0] != null && _panelesGraficos[0].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesGraficos[0].GetComponent<RectTransform>());
            }
            if (_panelesGraficos[1] != null && _panelesGraficos[1].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesGraficos[1].GetComponent<RectTransform>());
            }
            if (_panelesGraficos[2] != null && _panelesGraficos[2].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesGraficos[2].GetComponent<RectTransform>());
            }

            // Música y Audio
            var a = datos.musicaAudio ?? new DatosMusicaAudioProyecto();
            int anoActual = logicaVideoJuegos.AnoActualJuego;
            int maxCompAudio = Enum.GetValues(typeof(NivelComposicionMusical)).Length - 1;
            int maxTechAudio = Enum.GetValues(typeof(TecnologiaAudio)).Length - 1;

            // 1. Composición Musical (7 estilos con desbloqueo 10 PTS y sinergias de Hype)
            ActualizarFilaConLimite(
                _filaComposicionMusical,
                MusicaAudioJuego.FormatearComposicion(a.composicionMusical),
                (int)a.composicionMusical,
                0,
                maxCompAudio,
                bloquearSiMaximoCero: false);
            EstadoDesbloqueoOpcion estadoComp = MusicaAudioJuego.EvaluarEstadoComposicion(a.composicionMusical);
            _filaComposicionMusical.estadoDesbloqueo = estadoComp;
            if (estadoComp == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                NivelComposicionMusical nivelCap = a.composicionMusical;
                EstablecerBotonDesbloqueoFila(
                    _filaComposicionMusical,
                    true,
                    "INVESTIGAR EN I+D",
                    true,
                    () => OnDesbloquearComposicionMusicalClicked(nivelCap));
            }
            else
            {
                EstablecerBotonDesbloqueoFila(_filaComposicionMusical, false, "", true, null);
            }

            if (_txtInfoComposicion != null)
            {
                ResultadoSinergiaMusica sin = datos.sinergiaMusica;
                string etiquetaSin = string.IsNullOrEmpty(sin.etiquetaEstado)
                    ? "Genérica (+0% Hype)"
                    : sin.etiquetaEstado;
                string mejoresSin = string.IsNullOrEmpty(sin.mejoresSinergias)
                    ? MusicaAudioJuego.ObtenerMejoresSinergiasTexto(a.composicionMusical)
                    : sin.mejoresSinergias;
                _txtInfoComposicion.text = $"<b>{etiquetaSin}</b>\nSinergias: {mejoresSin}";
            }

            // 2. Música Dinámica y Cantidad de Pistas OST (tramos progresivos: 5 gratis -> 15 -> 25 -> 40 a 5 PTS c/u)
            _switchMusicaDinamica.estadoActivo = a.activarMusicaDinamica;
            _switchMusicaDinamica.textoSwitch.text = a.activarMusicaDinamica ? "ACTIVADO (+$350K)" : "DESACTIVADO";

            int maxPistasDesb = MusicaAudioJuego.ObtenerMaxPistasDesbloqueadas();
            EstadoDesbloqueoOpcion estadoPistas = MusicaAudioJuego.EvaluarEstadoCantidadPistas(a.cantidadPistasOST);
            string textoPistas = estadoPistas == EstadoDesbloqueoOpcion.Desbloqueado
                ? $"{a.cantidadPistasOST} / {maxPistasDesb} Pistas"
                : $"{a.cantidadPistasOST} Pistas (Máx. {maxPistasDesb})";
            ActualizarFilaConLimite(
                _filaCantidadPistasOST,
                textoPistas,
                a.cantidadPistasOST,
                MusicaAudioJuego.MinPistasOST,
                MusicaAudioJuego.MaxPistasOST,
                bloquearSiMaximoCero: false);
            _filaCantidadPistasOST.estadoDesbloqueo = estadoPistas;

            if (estadoPistas == EstadoDesbloqueoOpcion.ListoParaInvestigar &&
                MusicaAudioJuego.ObtenerSiguienteTramoPistas(out _, out int nuevoTopePistas, out _, out _))
            {
                EstablecerBotonDesbloqueoFila(
                    _filaCantidadPistasOST,
                    true,
                    $"INVESTIGAR EN I+D (HASTA {nuevoTopePistas} PISTAS)",
                    true,
                    OnDesbloquearTramoPistasOSTClicked);
            }
            else
            {
                EstablecerBotonDesbloqueoFila(_filaCantidadPistasOST, false, "", true, null);
            }

            // 3. Tecnología de Audio (3 estados históricos: Disponible en YYYY -> DESBLOQUEAR 10 PTS -> Desbloqueado)
            string nombreTech = MusicaAudioJuego.FormatearTecnologiaAudio(a.tecnologiaAudio);
            ActualizarFilaConLimite(
                _filaTecnologiaAudio,
                nombreTech,
                (int)a.tecnologiaAudio,
                0,
                maxTechAudio,
                bloquearSiMaximoCero: false);
            EstadoDesbloqueoOpcion estadoTech = MusicaAudioJuego.EvaluarEstadoTecnologiaAudio(a.tecnologiaAudio, anoActual);
            _filaTecnologiaAudio.estadoDesbloqueo = estadoTech;
            if (estadoTech == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                _filaTecnologiaAudio.etiquetaValor.text = $"{nombreTech} — Disponible en {MusicaAudioJuego.ObtenerAnoDesbloqueoTecnologia(a.tecnologiaAudio)}";
                EstablecerBotonDesbloqueoFila(_filaTecnologiaAudio, false, "", true, null);
            }
            else if (estadoTech == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                TecnologiaAudio techCap = a.tecnologiaAudio;
                EstablecerBotonDesbloqueoFila(
                    _filaTecnologiaAudio,
                    true,
                    "INVESTIGAR EN I+D",
                    true,
                    () => OnDesbloquearTecnologiaAudioClicked(techCap));
            }
            else
            {
                EstablecerBotonDesbloqueoFila(_filaTecnologiaAudio, false, "", true, null);
            }

            // 4. Efectos de Sonido (SFX) — sin bloqueo por año; Foley (10 PTS + $40K) y Diseño AAA (15 PTS + $180K)
            ActualizarFilaConLimite(_filaEfectosSFX, MusicaAudioJuego.FormatearSFX(a.efectosSonidoSFX), (int)a.efectosSonidoSFX, 0, 2, bloquearSiMaximoCero: false);
            EstadoDesbloqueoOpcion estadoSfx = MusicaAudioJuego.EvaluarEstadoSFX(a.efectosSonidoSFX);
            _filaEfectosSFX.estadoDesbloqueo = estadoSfx;
            if (estadoSfx == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                NivelEfectosSonidoSFX sfxCap = a.efectosSonidoSFX;
                EstablecerBotonDesbloqueoFila(
                    _filaEfectosSFX,
                    true,
                    "INVESTIGAR EN I+D",
                    true,
                    () => OnDesbloquearSFXClicked(sfxCap));
            }
            else
            {
                EstablecerBotonDesbloqueoFila(_filaEfectosSFX, false, "", true, null);
            }

            _switchAcusticaDinamica.estadoActivo = a.activarAcusticaDinamica;
            _switchAcusticaDinamica.textoSwitch.text = a.activarAcusticaDinamica ? "ACTIVADO (+$550K)" : "DESACTIVADO";
            if (_txtInfoAudioSFX != null)
            {
                string descTech = MusicaAudioJuego.ObtenerDescripcionTecnologia(a.tecnologiaAudio);
                string descSfx = MusicaAudioJuego.ObtenerDescripcionSFX(a.efectosSonidoSFX);
                _txtInfoAudioSFX.text = $"<b>Audio:</b> {descTech}\n<b>SFX:</b> {descSfx}";
            }

            if (_panelesAudio[0] != null && _panelesAudio[0].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesAudio[0].GetComponent<RectTransform>());
            }
            if (_panelesAudio[1] != null && _panelesAudio[1].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesAudio[1].GetComponent<RectTransform>());
            }

            // Idiomas y Doblaje
            var dob = datos.idiomasDoblaje ?? new DatosIdiomasDoblajeProyecto();
            DatosEmpresaDoblaje empresaDob = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(dob.indiceEmpresaDoblaje);

            _switchActivarDoblaje.estadoActivo = dob.activarDoblaje;
            _switchActivarDoblaje.textoSwitch.text = dob.activarDoblaje ? "ACTIVADO" : "DESACTIVADO";

            _filaEmpresaDoblaje.rootObj.SetActive(dob.activarDoblaje);
            ActualizarFilaConLimite(
                _filaEmpresaDoblaje,
                IdiomaDoblajeJuegos.FormatearEmpresaConCosto(empresaDob),
                dob.indiceEmpresaDoblaje,
                0,
                IdiomaDoblajeJuegos.EmpresasDoblaje.Length - 1,
                bloquearSiMaximoCero: false);

            EstadoDesbloqueoOpcion estadoEstudio = IdiomaDoblajeJuegos.EvaluarEstadoEstudio(dob.indiceEmpresaDoblaje);
            _filaEmpresaDoblaje.estadoDesbloqueo = estadoEstudio;
            bool mostrarUnlockEstudio = dob.activarDoblaje && estadoEstudio == EstadoDesbloqueoOpcion.ListoParaInvestigar;
            if (_filaEmpresaDoblaje.botonDesbloquear != null)
            {
                _filaEmpresaDoblaje.botonDesbloquear.gameObject.SetActive(mostrarUnlockEstudio);
                if (mostrarUnlockEstudio)
                {
                    _filaEmpresaDoblaje.botonDesbloquearAsequible = true;
                    _filaEmpresaDoblaje.textoBtnDesbloquear.text = "INVESTIGAR EN I+D";
                    int idxEstudio = dob.indiceEmpresaDoblaje;
                    _filaEmpresaDoblaje.accionDesbloquearActual = () => OnDesbloquearEstudioDoblajeClicked(idxEstudio);
                }
            }
            if (_filaEmpresaDoblaje.layoutFila != null)
            {
                float altoEmp = mostrarUnlockEstudio ? 84f : 54f;
                _filaEmpresaDoblaje.layoutFila.preferredHeight = altoEmp;
                _filaEmpresaDoblaje.layoutFila.minHeight = altoEmp;
            }
            if (_tarjetaStatsDoblajeObj != null)
            {
                LayoutElement statsLe = _tarjetaStatsDoblajeObj.GetComponent<LayoutElement>();
                if (statsLe != null)
                {
                    float altoStats = mostrarUnlockEstudio ? 138f : 112f;
                    statsLe.preferredHeight = altoStats;
                    statsLe.minHeight = altoStats;
                }
            }

            if (_tarjetaStatsDoblajeObj != null)
            {
                _tarjetaStatsDoblajeObj.SetActive(dob.activarDoblaje);
            }
            if (_tituloStatsDoblajeText != null)
            {
                _tituloStatsDoblajeText.text = $"Estadísticas — {empresaDob.nombre}";
            }
            if (_valCalidadVocesText != null)
            {
                _valCalidadVocesText.text = $"{empresaDob.calidadVoces} / 100";
            }
            if (_fillCalidadVocesRect != null)
            {
                _fillCalidadVocesRect.anchorMax = new Vector2(Mathf.Clamp01(empresaDob.calidadVoces / 100f), 1f);
            }
            if (_valVariedadVocesText != null)
            {
                _valVariedadVocesText.text = $"{empresaDob.variedadVoces} / 100";
            }
            if (_fillVariedadVocesRect != null)
            {
                _fillVariedadVocesRect.anchorMax = new Vector2(Mathf.Clamp01(empresaDob.variedadVoces / 100f), 1f);
            }

            if (_mensajeDoblajeDesactivadoObj != null)
            {
                _mensajeDoblajeDesactivadoObj.SetActive(!dob.activarDoblaje);
            }
            if (_contenedorIdiomasObj != null)
            {
                _contenedorIdiomasObj.SetActive(dob.activarDoblaje);
            }

            ActualizarSwitchIdioma(_switchIdiomaIngles, IdiomaDoblaje.Ingles, dob.ingles);
            ActualizarSwitchIdioma(_switchIdiomaEspanol, IdiomaDoblaje.Espanol, dob.espanol);
            ActualizarSwitchIdioma(_switchIdiomaJapones, IdiomaDoblaje.Japones, dob.japones);
            ActualizarSwitchIdioma(_switchIdiomaChino, IdiomaDoblaje.ChinoMandarin, dob.chinoMandarin);
            ActualizarSwitchIdioma(_switchIdiomaFrances, IdiomaDoblaje.Frances, dob.frances);
            ActualizarSwitchIdioma(_switchIdiomaAleman, IdiomaDoblaje.Aleman, dob.aleman);
            ActualizarSwitchIdioma(_switchIdiomaPortugues, IdiomaDoblaje.Portugues, dob.portugues);

            if (_panelesDoblaje[0] != null && _panelesDoblaje[0].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesDoblaje[0].GetComponent<RectTransform>());
            }
            if (_panelesDoblaje[1] != null && _panelesDoblaje[1].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesDoblaje[1].GetComponent<RectTransform>());
            }

            // Mecánicas y Sistemas Generales (Pestaña 5 — Sub 1 y Sub 2: Juego como Servicio)
            _interfazMecanicas?.Refrescar(datos.mecanicasSistemas, datos.idGenero, datos.idTematica);
            _interfazMecanicas?.RefrescarSubPestana2(datos.juegoComoServicio, anoActualJuego, datos.idGenero, datos.idTematica);

            // Calidad Técnica (Pestaña 6 — Sub 1 y Sub 2)
            _interfazTecnica?.Refrescar(
                datos.calidadTecnica,
                datos.mecanicasSistemas,
                datos.juegoComoServicio,
                anoActualJuego,
                pts => logicaVideoJuegos != null && logicaVideoJuegos.TieneRecursosParaDesbloquear(pts, 0L),
                OnDesbloquearResolucionClicked,
                OnDesbloquearFPSClicked);

            // Mundo y Progresión (Pestaña 7 — Sub 1 y Sub 2)
            _interfazMundo?.Refrescar(
                datos.mundoProgresion,
                anoActualJuego,
                pts => logicaVideoJuegos != null && logicaVideoJuegos.TieneRecursosParaDesbloquear(pts, 0L),
                OnDesbloquearEstructuraMapaClicked);

            // Regla de seguridad: deshabilitar INICIAR DESARROLLO si hay alguna opción seleccionada sin desbloquear
            bool puedeIniciarDesarrollo = logicaVideoJuegos.ValidarOpcionesDesbloqueadasParaDesarrollo(out _);
            if (_btnIniciarDesarrollo != null)
            {
                _btnIniciarDesarrollo.interactable = puedeIniciarDesarrollo;
            }

            // Resumen Footer
            float costoMecYServicio = datos.costoMecanicasUSD + datos.costoJuegoComoServicioUSD;
            int hypePct = Mathf.RoundToInt(logicaVideoJuegos.PorcentajeHypeActual);
            string interesadosCorto = SistemaHype.FormatearFansCorto(logicaVideoJuegos.UsuariosInteresadosActuales);
            string techoCorto = SistemaHype.FormatearFansCorto(logicaVideoJuegos.DesgloseHypeActual.techoUsuariosInteresados);
            _resumenCostoEscalaText.text = $"ESCALA: {datos.siglaEscalaProduccion}  •  TOTAL: ${datos.costoTotalEstimadoUSD:N0} USD  •  Hype: {hypePct}% ({interesadosCorto}/{techoCorto} int.)";
            _resumenDesgloseText.text =
                $"Hist: +${datos.costoHistoriaUSD:N0} | Gráf: +${datos.costoCalidadGraficaUSD:N0} | Aud: +${datos.costoMusicaAudioUSD:N0} | Dob: +${datos.costoDoblajeUSD:N0} | Mec: +${costoMecYServicio:N0} | QA: +${datos.costoCalidadTecnicaUSD:N0} | Mun: +${datos.costoMundoProgresionUSD:N0} | {datos.semanasTotalesEstimadas}s";

            RefrescarAvisoReglas();
            AplicarTemaVisual();
        }

        private void RefrescarPanelMedidorExigenciaGrafica(VideoJuegos.DatosProyectoVideojuego datos, int anoActual)
        {
            if (_panelMedidorGraficoObj == null) return;
            bool mostrar = _pestanaActual == PestanaPrincipal.CalidadGrafica && datos != null;
            _panelMedidorGraficoObj.SetActive(mostrar);
            if (!mostrar) return;

            ResumenExigenciaGraficaProyecto ex = PotenciaGraficaHardware.CalcularExigenciaProyecto(datos, anoActual);
            bool buenaOpt = datos.calidadTecnica != null &&
                            datos.calidadTecnica.optimizacionHardware != NivelOptimizacionHardware.Estandar;

            int topeMotor = !string.IsNullOrWhiteSpace(datos.idMotorGrafico)
                ? MotoresGraficos.ObtenerTopePotenciaGrafica(datos.nivelPotenciaMotor)
                : 100;
            bool excedeMotor = ex.exigenciaTotal > topeMotor;

            if (_txtExigenciaTitulo != null)
            {
                string avisoMotor = !string.IsNullOrWhiteSpace(datos.nombreMotorGrafico)
                    ? (excedeMotor
                        ? $"  •  <color=#E64742>Excede {datos.nombreMotorGrafico} (máx {topeMotor})</color>"
                        : $"  •  Motor: {datos.nombreMotorGrafico} (máx {topeMotor})")
                    : "";
                _txtExigenciaTitulo.text = $"EXIGENCIA GRÁFICA: {ex.exigenciaTotal} / 100  •  {ex.etiquetaCategoriaCarga}{avisoMotor}";
            }
            if (_txtExigenciaEstilo != null)
            {
                string optTxt = ex.reduccionOptimizacionPorcentaje > 0f ? $" • Opt -{ex.reduccionOptimizacionPorcentaje:0}%" : "";
                _txtExigenciaEstilo.text = $"{ex.etiquetaEstiloFactor}{optTxt}";
            }
            if (_fillMedidorGraficoRect != null)
            {
                _fillMedidorGraficoRect.anchorMax = new Vector2(Mathf.Clamp01(ex.exigenciaTotal / 100f), 1f);
            }

            // Vista previa del semáforo contra las consolas activas de esta fecha + PC
            if (_txtSemaforoConsolasPreview != null)
            {
                if (consolasJuego == null)
                {
                    consolasJuego = FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
                }

                FechaCalendario fecha = logicaVideoJuegos != null ? logicaVideoJuegos.FechaActualJuego : new FechaCalendario(1, 1, anoActual);
                List<string> chips = new List<string>();

                EvaluacionHardwarePlataforma evPc = PotenciaGraficaHardware.EvaluarPC(anoActual, ex.exigenciaTotal, buenaOpt);
                chips.Add(FormatearChipSemaforoRichText($"PC {anoActual}", evPc));

                if (consolasJuego != null)
                {
                    List<DatosConsola> activas = consolasJuego.ObtenerConsolasDisponiblesParaLanzamiento(fecha);
                    int limite = Mathf.Min(activas.Count, 4);
                    for (int i = 0; i < limite; i++)
                    {
                        if (!MotoresGraficos.EvaluarCompatibilidadConsolaConProyecto(datos, activas[i], out _))
                        {
                            chips.Add($"<color=#E64742>✕ {activas[i].nombreConsola} (Motor)</color>");
                        }
                        else
                        {
                            EvaluacionHardwarePlataforma evC = PotenciaGraficaHardware.EvaluarConsola(activas[i], ex.exigenciaTotal, buenaOpt);
                            chips.Add(FormatearChipSemaforoRichText(activas[i].nombreConsola, evC));
                        }
                    }
                    if (activas.Count > limite)
                    {
                        chips.Add($"+{activas.Count - limite} consolas");
                    }
                }

                _txtSemaforoConsolasPreview.text = "Hardware actual:  " + string.Join("   |   ", chips);
            }

            // Color de la barra según exigencia frente al PC de la época
            if (_fillMedidorGraficoImg != null)
            {
                EvaluacionHardwarePlataforma refPc = PotenciaGraficaHardware.EvaluarPC(anoActual, ex.exigenciaTotal, buenaOpt);
                _fillMedidorGraficoImg.color = PotenciaGraficaHardware.ObtenerColorSemaforo(refPc.semaforo);
            }
        }

        private static string FormatearChipSemaforoRichText(string nombre, EvaluacionHardwarePlataforma ev)
        {
            string hex = ev.semaforo switch
            {
                SemaforoHardware.Amarillo => "#F3BA24",
                SemaforoHardware.Rojo => "#E64742",
                _ => "#2EC772"
            };
            string estadoCorto = ev.semaforo switch
            {
                SemaforoHardware.Amarillo => "Límite",
                SemaforoHardware.Rojo => "Pesado",
                _ => "Óptimo"
            };
            return $"{nombre}: <color={hex}>{estadoCorto} ({ev.exigenciaJuego}/{ev.potenciaHardware})</color>";
        }

        private void ConfigurarFilaConDesbloqueoGrafico(
            FilaSelectorUI fila,
            string claveOpcion,
            string textoNivel,
            int actual,
            int minimo,
            int maximo,
            int anoActual,
            bool bloquearSiMaximoCero = true)
        {
            ActualizarFilaConLimite(fila, textoNivel, actual, minimo, maximo, bloquearSiMaximoCero);
            if (fila == null) return;

            fila.claveGrafica = claveOpcion;
            fila.nivelBarraActual = actual;
            fila.nivelBarraMinimo = minimo;
            fila.nivelBarraMaximo = maximo;

            bool bloqueado2D = bloquearSiMaximoCero && maximo <= 0;
            if (bloqueado2D)
            {
                fila.estadoDesbloqueo = EstadoDesbloqueoOpcion.BloqueadoPorAno;
                EstablecerBotonDesbloqueoFila(fila, false, "", true, null);
                return;
            }

            EstadoDesbloqueoOpcion estado = ReglasProduccion.EvaluarEstadoGrafico(claveOpcion, actual, anoActual, out DatosDesbloqueoTecnologia info);
            fila.estadoDesbloqueo = estado;

            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                fila.etiquetaValor.text = $"{textoNivel} ({info.anoDesbloqueo})";
                EstablecerBotonDesbloqueoFila(fila, false, "", true, null);
            }
            else if (estado == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                string claveCap = claveOpcion;
                int nivelCap = actual;
                EstablecerBotonDesbloqueoFila(fila, true, "INVESTIGAR EN I+D", true, () => OnDesbloquearTecnologiaGraficaClicked(claveCap, nivelCap));
            }
            else
            {
                EstablecerBotonDesbloqueoFila(fila, false, "", true, null);
            }
        }

        private static void EstablecerBotonDesbloqueoFila(
            FilaSelectorUI fila,
            bool visible,
            string textoBoton,
            bool asequible,
            Action onClickUnlock)
        {
            if (fila == null) return;
            fila.botonDesbloquearAsequible = asequible;
            fila.accionDesbloquearActual = onClickUnlock;

            if (fila.botonDesbloquear != null)
            {
                fila.botonDesbloquear.gameObject.SetActive(visible);
                if (visible && fila.textoBtnDesbloquear != null)
                {
                    fila.textoBtnDesbloquear.text = textoBoton;
                }
            }

            if (fila.layoutFila != null)
            {
                float altoBase = fila.esBarraGrafica ? 58f : 54f;
                float alto = visible ? (altoBase + 26f) : altoBase;
                fila.layoutFila.preferredHeight = alto;
                fila.layoutFila.minHeight = alto;
            }
        }

        private void ActualizarSwitchIdioma(FilaSwitchUI sw, IdiomaDoblaje idioma, bool activo)
        {
            if (sw == null) return;
            if (IdiomaDoblajeJuegos.EstaIdiomaDesbloqueado(idioma))
            {
                sw.requiereDesbloqueo = false;
                sw.desbloqueoAsequible = true;
                sw.estadoActivo = activo;
                sw.textoSwitch.text = activo ? "ACTIVADO" : "DESACTIVADO";
            }
            else
            {
                sw.requiereDesbloqueo = true;
                sw.estadoActivo = false;
                sw.desbloqueoAsequible = true;
                sw.textoSwitch.text = "INVESTIGAR EN I+D";
            }
        }

        private static void ActualizarFilaConLimite(
            FilaSelectorUI fila,
            string textoValor,
            int actual,
            int minimo,
            int maximo,
            bool bloquearSiMaximoCero = true)
        {
            if (fila == null) return;
            bool bloqueadoTotal = bloquearSiMaximoCero && maximo <= 0;
            fila.etiquetaValor.text = bloqueadoTotal ? "Bloqueado (2D)" : textoValor;
            fila.botonAnterior.interactable = !bloqueadoTotal && actual > minimo;
            fila.botonSiguiente.interactable = !bloqueadoTotal && actual < maximo;
        }

        private static void BloquearBotonesFila(FilaSelectorUI fila)
        {
            if (fila == null) return;
            if (fila.botonAnterior != null) fila.botonAnterior.interactable = false;
            if (fila.botonSiguiente != null) fila.botonSiguiente.interactable = false;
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
            _avisoReglasText.color = p.topAccentStripColor;

            // Pestañas principales
            bool histActiva = _pestanaActual == PestanaPrincipal.Historia;
            bool grafActiva = _pestanaActual == PestanaPrincipal.CalidadGrafica;
            bool audioActiva = _pestanaActual == PestanaPrincipal.MusicaYAudio;
            bool doblajeActiva = _pestanaActual == PestanaPrincipal.IdiomasDoblaje;
            bool mecActiva = _pestanaActual == PestanaPrincipal.MecanicasYSistemas;
            bool tecActiva = _pestanaActual == PestanaPrincipal.CalidadTecnica;
            bool munActiva = _pestanaActual == PestanaPrincipal.MundoProgresion;

            EstiloBoton(_btnTabHistoria, _bgTabHistoria, _txtTabHistoria,
                histActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                histActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                histActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabGraficos, _bgTabGraficos, _txtTabGraficos,
                grafActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                grafActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                grafActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabAudio, _bgTabAudio, _txtTabAudio,
                audioActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                audioActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                audioActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabDoblaje, _bgTabDoblaje, _txtTabDoblaje,
                doblajeActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                doblajeActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                doblajeActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabMecanicas, _bgTabMecanicas, _txtTabMecanicas,
                mecActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                mecActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                mecActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabTecnica, _bgTabTecnica, _txtTabTecnica,
                tecActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                tecActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                tecActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabMundo, _bgTabMundo, _txtTabMundo,
                munActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                munActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                munActiva ? p.paginationActiveText : p.paginationInactiveText);

            // Sidebar + Sub-pestañas
            _sidebarFondoImage.color = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.05f, 0.10f, 0.35f);

            int subActiva = histActiva ? _subPestanaHistoria
                : (grafActiva ? _subPestanaGraficos
                : (audioActiva ? _subPestanaAudio
                : (doblajeActiva ? _subPestanaDoblaje
                : (mecActiva ? _subPestanaMecanicas
                : (tecActiva ? _subPestanaTecnica : _subPestanaMundo)))));
            for (int i = 0; i < 3; i++)
            {
                bool activa = i == subActiva;
                EstiloBoton(_btnsSubTab[i], _bgsSubTab[i], _txtsSubTab[i],
                    activa ? p.paginationActiveBg : p.cardUnlockedBg,
                    activa ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                    p.cardUnlockedPressedBg,
                    activa ? p.paginationActiveText : p.cardUnlockedTitleText);
            }

            _interfazMecanicas?.AplicarTema(p);
            _interfazTecnica?.AplicarTema(p);
            _interfazMundo?.AplicarTema(p);

            // Cabeceras de sección (Historia, Gráficos, Audio, Doblaje)
            Color bgCabSec = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.05f, 0.09f, 0.18f, 0.85f);
            for (int i = 0; i < _cabecerasSeccion.Count; i++)
            {
                var c = _cabecerasSeccion[i];
                if (c.fondo != null) c.fondo.color = bgCabSec;
                if (c.franja != null) c.franja.color = p.topAccentStripColor;
                if (c.texto != null) c.texto.color = p.headerTitleColor;
            }

            // Sinopsis + Tarjetas informativas (Tono/Edad, Música/Audio y Doblaje)
            _etiquetaSinopsis.color = p.headerSubtitleColor;
            _bgInputSinopsis.color = p.isCoffeeCreamTheme ? new Color32(252, 244, 234, 255) : new Color32(15, 24, 40, 255);
            _txtInputSinopsis.color = p.cardUnlockedTitleText;
            _placeholderSinopsis.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.65f);
            Color infoBgColor = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.09f)
                : new Color(0.03f, 0.06f, 0.12f, 0.55f);
            if (_bgInfoTonoEdad != null) _bgInfoTonoEdad.color = infoBgColor;
            if (_txtInfoTonoEdad != null) _txtInfoTonoEdad.color = p.cardUnlockedTitleText;
            if (_bgInfoComposicion != null) _bgInfoComposicion.color = infoBgColor;
            if (_txtInfoComposicion != null) _txtInfoComposicion.color = p.cardUnlockedTitleText;
            if (_bgInfoAudioSFX != null) _bgInfoAudioSFX.color = infoBgColor;
            if (_txtInfoAudioSFX != null) _txtInfoAudioSFX.color = p.cardUnlockedDescText;

            // Tarjeta de Estadísticas de Doblaje + Aviso Sub-pestaña 2
            Color trackBarColor = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.16f)
                : new Color(0.04f, 0.07f, 0.14f, 0.72f);
            if (_bgTarjetaStatsDoblaje != null) _bgTarjetaStatsDoblaje.color = p.cardUnlockedBg;
            if (_tituloStatsDoblajeText != null) _tituloStatsDoblajeText.color = p.cardUnlockedTitleText;
            if (_lblCalidadVocesText != null) _lblCalidadVocesText.color = p.cardUnlockedDescText;
            if (_valCalidadVocesText != null) _valCalidadVocesText.color = p.topAccentStripColor;
            if (_trackCalidadVocesImg != null) _trackCalidadVocesImg.color = trackBarColor;
            if (_fillCalidadVocesImg != null) _fillCalidadVocesImg.color = p.topAccentStripColor;
            if (_lblVariedadVocesText != null) _lblVariedadVocesText.color = p.cardUnlockedDescText;
            if (_valVariedadVocesText != null) _valVariedadVocesText.color = p.topAccentStripColor;
            if (_trackVariedadVocesImg != null) _trackVariedadVocesImg.color = trackBarColor;
            if (_fillVariedadVocesImg != null) _fillVariedadVocesImg.color = p.topAccentStripColor;

            if (_bgMensajeDoblajeDesactivado != null) _bgMensajeDoblajeDesactivado.color = infoBgColor;
            if (_txtMensajeDoblajeDesactivado != null) _txtMensajeDoblajeDesactivado.color = p.cardUnlockedDescText;

            // Panel medidor de exigencia gráfica (Pestaña 2)
            if (_bgMedidorGrafico != null) _bgMedidorGrafico.color = p.cardUnlockedBg;
            if (_txtExigenciaTitulo != null) _txtExigenciaTitulo.color = p.cardUnlockedTitleText;
            if (_txtExigenciaEstilo != null) _txtExigenciaEstilo.color = p.topAccentStripColor;
            if (_trackMedidorGrafico != null) _trackMedidorGrafico.color = trackBarColor;
            if (_txtSemaforoConsolasPreview != null) _txtSemaforoConsolasPreview.color = p.cardUnlockedDescText;

            // Filas selectores y barras gráficas interactivas
            int anoTema = logicaVideoJuegos != null ? logicaVideoJuegos.AnoActualJuego : 2000;
            for (int i = 0; i < _todasLasFilas.Count; i++)
            {
                FilaSelectorUI f = _todasLasFilas[i];
                bool bloqueadaPorAno = f.estadoDesbloqueo == EstadoDesbloqueoOpcion.BloqueadoPorAno;
                f.fondoFila.color = bloqueadaPorAno ? p.cardLockedBg : p.cardUnlockedBg;
                f.etiquetaTitulo.color = bloqueadaPorAno ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                f.etiquetaValor.color = bloqueadaPorAno ? p.cardUnlockedDescText : p.topAccentStripColor;
                EstiloBoton(f.botonAnterior, f.fondoBtnAnterior, f.textoBtnAnterior, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(f.botonSiguiente, f.fondoBtnSiguiente, f.textoBtnSiguiente, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

                if (f.esBarraGrafica && f.segmentosBarra != null)
                {
                    bool bloqueado2D = f.nivelBarraMaximo <= 0 && f.nivelBarraMinimo == 0 && f.claveGrafica == "reflejos";
                    for (int s = 0; s < f.segmentosBarra.Length; s++)
                    {
                        Image segImg = f.segmentosBarra[s];
                        Button segBtn = f.botonesSegmentoBarra != null && s < f.botonesSegmentoBarra.Length ? f.botonesSegmentoBarra[s] : null;
                        if (segImg == null) continue;

                        int nivelSeg = s + 1;
                        bool dentroLimite = !bloqueado2D && nivelSeg <= f.nivelBarraMaximo;
                        bool activo = dentroLimite && nivelSeg <= f.nivelBarraActual;

                        if (segBtn != null) segBtn.interactable = dentroLimite;

                        if (!dentroLimite)
                        {
                            segImg.color = new Color(trackBarColor.r, trackBarColor.g, trackBarColor.b, 0.22f);
                            continue;
                        }

                        EstadoDesbloqueoOpcion estSeg = !string.IsNullOrEmpty(f.claveGrafica)
                            ? ReglasProduccion.EvaluarEstadoGrafico(f.claveGrafica, nivelSeg, anoTema, out _)
                            : EstadoDesbloqueoOpcion.Desbloqueado;

                        if (activo)
                        {
                            if (estSeg == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                            {
                                segImg.color = new Color(0.55f, 0.35f, 0.35f, 0.65f);
                            }
                            else if (estSeg == EstadoDesbloqueoOpcion.ListoParaInvestigar)
                            {
                                segImg.color = PotenciaGraficaHardware.ColorAmarillo;
                            }
                            else
                            {
                                // Gradiente visual progresivo según el peldaño de la barra
                                float tSeg = f.segmentosBarra.Length > 1 ? s / (float)(f.segmentosBarra.Length - 1) : 1f;
                                Color colNivel = tSeg < 0.34f
                                    ? PotenciaGraficaHardware.ColorVerde
                                    : (tSeg < 0.68f ? p.topAccentStripColor : new Color(0.96f, 0.45f, 0.18f, 1f));
                                segImg.color = colNivel;
                            }
                        }
                        else
                        {
                            // Inactivo: tenue si está disponible, aún más apagado si pertenece a un año futuro
                            segImg.color = estSeg == EstadoDesbloqueoOpcion.BloqueadoPorAno
                                ? new Color(trackBarColor.r, trackBarColor.g, trackBarColor.b, 0.32f)
                                : (p.isCoffeeCreamTheme
                                    ? new Color(0.24f, 0.16f, 0.10f, 0.22f)
                                    : new Color(0.22f, 0.30f, 0.46f, 0.42f));
                        }
                    }
                }

                if (f.botonDesbloquear != null)
                {
                    if (f.botonDesbloquearAsequible)
                    {
                        EstiloBoton(f.botonDesbloquear, f.fondoBtnDesbloquear, f.textoBtnDesbloquear,
                            p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
                    }
                    else
                    {
                        EstiloBoton(f.botonDesbloquear, f.fondoBtnDesbloquear, f.textoBtnDesbloquear,
                            p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                    }
                }
            }

            // Switches
            for (int i = 0; i < _todosLosSwitches.Count; i++)
            {
                FilaSwitchUI sw = _todosLosSwitches[i];
                if (sw.requiereDesbloqueo)
                {
                    sw.fondoFila.color = p.cardLockedBg;
                    sw.etiquetaTitulo.color = p.cardUnlockedDescText;
                    if (sw.desbloqueoAsequible)
                    {
                        EstiloBoton(sw.botonSwitch, sw.fondoSwitch, sw.textoSwitch,
                            p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.topAccentStripColor);
                    }
                    else
                    {
                        EstiloBoton(sw.botonSwitch, sw.fondoSwitch, sw.textoSwitch,
                            p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                    }
                }
                else
                {
                    sw.fondoFila.color = p.cardUnlockedBg;
                    sw.etiquetaTitulo.color = p.cardUnlockedTitleText;
                    EstiloBoton(sw.botonSwitch, sw.fondoSwitch, sw.textoSwitch,
                        sw.estadoActivo ? p.paginationActiveBg : p.cardLockedBg,
                        sw.estadoActivo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                        p.cardUnlockedPressedBg,
                        sw.estadoActivo ? p.paginationActiveText : p.cardUnlockedDescText);
                }
            }

            // Footer
            _resumenCostoEscalaText.color = p.topAccentStripColor;
            _resumenDesgloseText.color = p.headerSubtitleColor;
            EstiloBoton(_btnAtras, _bgBtnAtras, _txtBtnAtras, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            EstiloBoton(_btnIniciarDesarrollo, _bgBtnIniciar, _txtBtnIniciar, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        // =====================================================================
        // HELPERS Y FORMATEO
        // =====================================================================

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Label", texto, size, style, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform);
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private static void EstirarRect(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color norm, Color hov, Color press, Color txt)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = norm;
                cb.highlightedColor = hov;
                cb.pressedColor = press;
                cb.selectedColor = norm;
                cb.disabledColor = new Color(norm.r, norm.g, norm.b, 0.35f);
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = txt;
        }

        private static string FormatearEpoca(EpocaHistoria e) => e switch
        {
            EpocaHistoria.Atemporal => "Atemporal",
            EpocaHistoria.Prehistoria => "Prehistoria",
            EpocaHistoria.Antigua => "Edad Antigua",
            EpocaHistoria.Medieval => "Medieval",
            EpocaHistoria.Moderna => "Edad Moderna",
            EpocaHistoria.Contemporanea => "Contemporánea",
            EpocaHistoria.Futurista => "Futurista",
            _ => "Contemporánea"
        };

        private static string FormatearTonoNarrativo(TonoNarrativo t) => t switch
        {
            TonoNarrativo.Comedia => "Comedia",
            TonoNarrativo.Aventura => "Aventura",
            TonoNarrativo.Dramatico => "Dramático",
            TonoNarrativo.Oscuro => "Oscuro",
            _ => "Aventura"
        };

        private static string FormatearSistemaDialogos(SistemaDialogos d) => d switch
        {
            SistemaDialogos.GuionLineal => "Guion Lineal",
            SistemaDialogos.OpcionesSimples => "Opciones Simples (+$220K)",
            SistemaDialogos.ArbolConsecuencias => "Árbol con Consecuencias (+$1.1M)",
            _ => "Guion Lineal"
        };

        private static string FormatearTipoCompaneros(TipoCompanerosNPC tipo) => tipo switch
        {
            TipoCompanerosNPC.CompanerosConDialogo => "Compañeros con Diálogo",
            TipoCompanerosNPC.EscuadronHistoriasPropias => "Escuadrón con Historias Propias",
            TipoCompanerosNPC.SistemaAfinidadRelaciones => "Sistema de Afinidad y Relaciones",
            _ => "Aliados Básicos"
        };

        private static string FormatearAnimaciones(NivelAnimaciones a) => a switch
        {
            NivelAnimaciones.HechasAMano => "Hechas a Mano (+$850K)",
            NivelAnimaciones.CapturaMovimiento => "Captura de Movimiento (+$4.2M)",
            _ => "Básicas (+$120K)"
        };

        private static string FormatearExpresionesFaciales(NivelExpresionesFaciales e) => e switch
        {
            NivelExpresionesFaciales.DetalladasAMano => "Detalladas a Mano (+$1.1M)",
            NivelExpresionesFaciales.CapturaFacial3D => "Captura Facial 3D (+$4.8M)",
            _ => "Básicas (+$180K)"
        };

        private static string FormatearCantidadAliados(int cantidad)
        {
            int clamped = Mathf.Clamp(cantidad, 1, 4);
            return clamped == 1 ? "1 Aliado" : $"{clamped} Aliados";
        }

        private static string FormatearPersonajes(NivelPersonajes n) => n switch
        {
            NivelPersonajes.SinPersonajes => "Sin Personajes",
            NivelPersonajes.Basicos => "Básicos (+$120K)",
            NivelPersonajes.Desarrollados => "Desarrollados (+$650K)",
            NivelPersonajes.Complejos => "Complejos (+$2.4M)",
            NivelPersonajes.ElencoAAA => "Elenco AAA (+$8.5M)",
            _ => "Básicos"
        };

        private static string FormatearVillanos(int cantidad) => cantidad switch
        {
            0 => "Sin Villano",
            1 => "1 Villano Final (+$150K)",
            2 => "2 Villanos (+$300K)",
            _ => $"{cantidad} Villanos (+${cantidad * 150}K)"
        };

        private static string FormatearDuracion(DuracionCampana d) => d switch
        {
            DuracionCampana.SinCampana => "Sin Campaña",
            DuracionCampana.Corta_2a5h => "Corta 2-5h (+$180K)",
            DuracionCampana.Media_6a15h => "Media 6-15h (+$950K)",
            DuracionCampana.Larga_16a40h => "Larga 16-40h (+$3.8M)",
            DuracionCampana.Epica_MasDe40h => "Épica +40h (+$11M)",
            _ => "Corta"
        };

        private static string FormatearCinematicas(NivelCinematicas c) => c switch
        {
            NivelCinematicas.Ninguna => "Ninguna",
            NivelCinematicas.DialogosTexto => "Diálogos Texto (+$50K)",
            NivelCinematicas.Ilustradas2D => "Ilustradas 2D (+$350K)",
            NivelCinematicas.EnTiempoReal => "Tiempo Real 3D (+$2.8M)",
            NivelCinematicas.PreRenderizadasAAA => "Pre-Render AAA (+$9.5M)",
            _ => "Diálogos Texto"
        };

        private static string FormatearFinalesAlternos(int cantidad)
        {
            int clamped = Mathf.Clamp(cantidad, 1, 4);
            return clamped == 1 ? "1 Final Alterno" : $"{clamped} Finales Alternos";
        }

        private static string FormatearMisionesSecundarias(int cantidad)
        {
            int clamped = Mathf.Clamp(cantidad, 0, 30);
            return clamped <= 0 ? "Sin Misiones" : $"{clamped} Misiones";
        }

        private static string FormatearAgua(NivelCalidadGrafica n) => n switch
        {
            NivelCalidadGrafica.Basico => "Estática (Superficie plana)",
            NivelCalidadGrafica.Medio => "Oleaje Débil (Sin interacción)",
            NivelCalidadGrafica.Alto => "Oleaje Dinámico (Reacción básica)",
            NivelCalidadGrafica.Ultra => "Interactiva AAA (Ondas con disparos/objetos)",
            _ => "Estática"
        };

        private static string FormatearConSiguienteAno(
            string textoBase,
            NivelCalidadGrafica actual,
            NivelCalidadGrafica maxPermitido,
            int anoSiguiente,
            int anoActual)
        {
            if (actual >= maxPermitido && anoSiguiente > anoActual && maxPermitido > NivelCalidadGrafica.Desactivado)
            {
                return $"{textoBase} • Sig: {anoSiguiente}";
            }
            return textoBase;
        }

        private static string FormatearFisica(NivelCalidadGrafica n) => n switch
        {
            NivelCalidadGrafica.Desactivado => "Desactivado",
            NivelCalidadGrafica.Basico => "Básico",
            NivelCalidadGrafica.Medio => "Medio (Ragdoll)",
            NivelCalidadGrafica.Alto => "Alto",
            NivelCalidadGrafica.Ultra => "Ultra (AAA)",
            _ => "Básico"
        };

        private static string FormatearReflejos(NivelCalidadGrafica n) => n switch
        {
            NivelCalidadGrafica.Desactivado => "Desactivado",
            NivelCalidadGrafica.Basico => "Básico (Cubemaps)",
            NivelCalidadGrafica.Medio => "Medio (SSR)",
            NivelCalidadGrafica.Alto => "Alto (Híbrido)",
            NivelCalidadGrafica.Ultra => "Ultra (Ray Tracing)",
            _ => "Desactivado"
        };

        private static string FormatearNivelGrafico(NivelCalidadGrafica n) => n switch
        {
            NivelCalidadGrafica.Desactivado => "Desactivado",
            NivelCalidadGrafica.Basico => "Básico",
            NivelCalidadGrafica.Medio => "Medio",
            NivelCalidadGrafica.Alto => "Alto",
            NivelCalidadGrafica.Ultra => "Ultra (AAA)",
            _ => "Básico"
        };
    }
}