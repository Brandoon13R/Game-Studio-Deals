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
            CalidadGrafica = 1
        }

        private class FilaSelectorUI
        {
            public GameObject rootObj;
            public Image fondoFila;
            public TextMeshProUGUI etiquetaTitulo;
            public TextMeshProUGUI etiquetaValor;
            public Button botonAnterior;
            public Button botonSiguiente;
            public Image fondoBtnAnterior;
            public Image fondoBtnSiguiente;
            public TextMeshProUGUI textoBtnAnterior;
            public TextMeshProUGUI textoBtnSiguiente;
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
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private InterfazNombreJuego interfazNombreJuego;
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

        // Barra lateral (3 sub-pestañas)
        private Image _sidebarFondoImage;
        private readonly Button[] _btnsSubTab = new Button[3];
        private readonly Image[] _bgsSubTab = new Image[3];
        private readonly TextMeshProUGUI[] _txtsSubTab = new TextMeshProUGUI[3];

        // Paneles de contenido (3 Historia + 3 Gráficos)
        private readonly GameObject[] _panelesHistoria = new GameObject[3];
        private readonly GameObject[] _panelesGraficos = new GameObject[3];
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

        // Pie de página
        private Button _btnAtras;
        private Image _bgBtnAtras;
        private TextMeshProUGUI _txtBtnAtras;
        private TextMeshProUGUI _resumenCostoEscalaText;
        private TextMeshProUGUI _resumenDesgloseText;
        private Button _btnIniciarDesarrollo;
        private Image _bgBtnIniciar;
        private TextMeshProUGUI _txtBtnIniciar;

        private readonly List<FilaSelectorUI> _todasLasFilas = new List<FilaSelectorUI>();
        private readonly List<FilaSwitchUI> _todosLosSwitches = new List<FilaSwitchUI>();

        private PestanaPrincipal _pestanaActual = PestanaPrincipal.Historia;
        private int _subPestanaHistoria = 0;
        private int _subPestanaGraficos = 0;
        private TMP_FontAsset _fuenteUI;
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
            if (logicaVideoJuegos == null)
            {
                CerrarProduccionAvanzada();
                return;
            }

            if (logicaVideoJuegos.RegistrarProyectoParaDesarrollo(out _, out string mensaje))
            {
                Debug.Log($"[InterfazProduccionAvanzada] {mensaje}");
                CerrarProduccionAvanzada();
            }
        }

        private void CambiarPestanaPrincipal(PestanaPrincipal nueva)
        {
            _pestanaActual = nueva;
            ActualizarVisibilidadSubPaneles();
            RefrescarAvisoReglas();
            AplicarTemaVisual();
        }

        private void SeleccionarSubPestana(int indice)
        {
            if (_pestanaActual == PestanaPrincipal.Historia) _subPestanaHistoria = indice;
            else _subPestanaGraficos = indice;

            ActualizarVisibilidadSubPaneles();
            AplicarTemaVisual();
        }

        private void ActualizarVisibilidadSubPaneles()
        {
            bool esHistoria = _pestanaActual == PestanaPrincipal.Historia;
            int subActiva = esHistoria ? _subPestanaHistoria : _subPestanaGraficos;
            string[] nombres = esHistoria ? NombresSubTabsHistoria : NombresSubTabsGraficos;

            for (int i = 0; i < 3; i++)
            {
                if (_txtsSubTab[i] != null) _txtsSubTab[i].text = (i + 1).ToString();
                if (_panelesHistoria[i] != null) _panelesHistoria[i].SetActive(esHistoria && i == subActiva);
                if (_panelesGraficos[i] != null) _panelesGraficos[i].SetActive(!esHistoria && i == subActiva);
            }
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
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(1080f, 650f);
            panelRect.anchoredPosition = Vector2.zero;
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

            // Encabezado
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            header.GetComponent<LayoutElement>().preferredHeight = 66f;
            VerticalLayoutGroup headerVlg = header.GetComponent<VerticalLayoutGroup>();
            headerVlg.spacing = 2f;
            headerVlg.childControlWidth = true;
            headerVlg.childControlHeight = true;

            _migasPanText = CrearTexto(header.transform, "MigasPan", "PASO 5 • PRODUCCIÓN AVANZADA", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Configura la Historia y Calidad Gráfica", 24f, FontStyles.Bold, TextAlignmentOptions.Left);
            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 13f, FontStyles.Normal, TextAlignmentOptions.Left);

            GameObject divider = new GameObject("LineaDivisoria", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            divider.transform.SetParent(layoutObj.transform, false);
            divider.GetComponent<LayoutElement>().preferredHeight = 2f;
            _lineaDivisoriaHeader = divider.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // Pestañas principales superiores
            GameObject tabsBar = new GameObject("BarraPestanas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            tabsBar.transform.SetParent(layoutObj.transform, false);
            tabsBar.GetComponent<LayoutElement>().preferredHeight = 42f;
            HorizontalLayoutGroup tabsHlg = tabsBar.GetComponent<HorizontalLayoutGroup>();
            tabsHlg.spacing = 10f;
            tabsHlg.childControlWidth = true;
            tabsHlg.childControlHeight = true;
            tabsHlg.childForceExpandWidth = true;
            tabsHlg.childForceExpandHeight = true;

            CrearBoton(tabsBar.transform, "TabHistoria", "1. HISTORIA Y NARRATIVA", 14f, FontStyles.Bold,
                out _btnTabHistoria, out _bgTabHistoria, out _txtTabHistoria);
            _btnTabHistoria.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.Historia));

            CrearBoton(tabsBar.transform, "TabGraficos", "2. CALIDAD GRÁFICA", 14f, FontStyles.Bold,
                out _btnTabGraficos, out _bgTabGraficos, out _txtTabGraficos);
            _btnTabGraficos.onClick.AddListener(() => CambiarPestanaPrincipal(PestanaPrincipal.CalidadGrafica));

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

            _avisoReglasText = CrearTexto(columnaDer.transform, "AvisoReglas", "", 12f, FontStyles.Italic, TextAlignmentOptions.Left);
            _avisoReglasText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            GameObject contenedorSubPaneles = new GameObject("ContenedorSubPaneles", typeof(RectTransform), typeof(LayoutElement));
            contenedorSubPaneles.transform.SetParent(columnaDer.transform, false);
            contenedorSubPaneles.GetComponent<LayoutElement>().flexibleHeight = 1f;

            ConstruirSubPanelesHistoria(contenedorSubPaneles.transform);
            ConstruirSubPanelesGraficos(contenedorSubPaneles.transform);

            // Barra Inferior (Footer)
            GameObject footer = new GameObject("BarraInferior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(layoutObj.transform, false);
            footer.GetComponent<LayoutElement>().preferredHeight = 52f;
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

            _resumenCostoEscalaText = CrearTexto(resumenCentro.transform, "CostoEscala", "ESCALA: INDIE  •  $0 USD", 16f, FontStyles.Bold, TextAlignmentOptions.Center);
            _resumenDesgloseText = CrearTexto(resumenCentro.transform, "Desglose", "", 12f, FontStyles.Normal, TextAlignmentOptions.Center);

            CrearBoton(footer.transform, "BtnIniciarDesarrollo", "INICIAR DESARROLLO  >", 14f, FontStyles.Bold,
                out _btnIniciarDesarrollo, out _bgBtnIniciar, out _txtBtnIniciar);
            _btnIniciarDesarrollo.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;
            _btnIniciarDesarrollo.onClick.AddListener(ConfirmarEIniciarDesarrollo);
        }

        private void ConstruirSubPanelesHistoria(Transform parent)
        {
            // Sub-pestaña 1: Sinopsis (100% ancho) + Época en columna izquierda (50%)
            _panelesHistoria[0] = CrearSubPanelVertical(parent, "Hist_Sub1_SinopsisEpoca");
            _etiquetaSinopsis = CrearTexto(_panelesHistoria[0].transform, "LabelSinopsis", "SINOPSIS DEL VIDEOJUEGO (OPCIONAL)", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            _etiquetaSinopsis.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            GameObject inputObj = new GameObject("InputSinopsis", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
            inputObj.transform.SetParent(_panelesHistoria[0].transform, false);
            LayoutElement inputLe = inputObj.GetComponent<LayoutElement>();
            inputLe.preferredHeight = 110f;
            inputLe.minHeight = 110f;
            inputLe.flexibleHeight = 0f;
            _bgInputSinopsis = inputObj.GetComponent<Image>();

            GameObject textArea = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(inputObj.transform, false);
            RectTransform taRect = textArea.GetComponent<RectTransform>();
            taRect.anchorMin = Vector2.zero;
            taRect.anchorMax = Vector2.one;
            taRect.offsetMin = new Vector2(12f, 8f);
            taRect.offsetMax = new Vector2(-12f, -8f);

            _placeholderSinopsis = CrearTexto(textArea.transform, "Placeholder", "Escribe la premisa o sinopsis de tu videojuego...", 13f, FontStyles.Italic, TextAlignmentOptions.TopLeft);
            EstirarRect(_placeholderSinopsis.rectTransform);
            _placeholderSinopsis.textWrappingMode = TextWrappingModes.Normal;

            _txtInputSinopsis = CrearTexto(textArea.transform, "Text", "", 13f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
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

            CrearFilaDosColumnas(_panelesHistoria[0].transform, "Fila_Hist1_EpocaYTono", out Transform h1Izq, out Transform h1Der);
            _filaEpoca = CrearFilaSelector(h1Izq, "Época / Ambientación",
                () => CambiarEpoca(-1), () => CambiarEpoca(1));
            _filaTonoNarrativo = CrearFilaSelector(h1Der, "Tono Narrativo",
                () => CambiarTonoNarrativo(-1), () => CambiarTonoNarrativo(1));

            // Franja informativa en vivo: Clasificación por Edad y Sinergia del Tono Narrativo
            GameObject infoTonoObj = new GameObject("InfoTonoYClasificacion", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            infoTonoObj.transform.SetParent(_panelesHistoria[0].transform, false);
            LayoutElement infoTonoLe = infoTonoObj.GetComponent<LayoutElement>();
            infoTonoLe.preferredHeight = 42f;
            infoTonoLe.minHeight = 42f;
            infoTonoLe.flexibleHeight = 0f;
            _bgInfoTonoEdad = infoTonoObj.GetComponent<Image>();
            _bgInfoTonoEdad.raycastTarget = false;

            _txtInfoTonoEdad = CrearTexto(infoTonoObj.transform, "TxtInfoTonoEdad", "", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            _txtInfoTonoEdad.textWrappingMode = TextWrappingModes.Normal;
            RectTransform infoTxtRt = _txtInfoTonoEdad.rectTransform;
            infoTxtRt.anchorMin = Vector2.zero;
            infoTxtRt.anchorMax = Vector2.one;
            infoTxtRt.offsetMin = new Vector2(14f, 4f);
            infoTxtRt.offsetMax = new Vector2(-14f, -4f);

            // Sub-pestaña 2: Personajes, Diálogos y Compañeros / NPCs en 2 columnas
            _panelesHistoria[1] = CrearSubPanelVertical(parent, "Hist_Sub2_Personajes");
            CrearFilaDosColumnas(_panelesHistoria[1].transform, "Fila_Hist2_Fila1", out Transform h2R1Izq, out Transform h2R1Der);
            _filaPersonajes = CrearFilaSelector(h2R1Izq, "Profundidad de Personajes",
                () => CambiarPersonajes(-1), () => CambiarPersonajes(1));
            _filaProtagonistas = CrearFilaSelector(h2R1Der, "Cantidad de Protagonistas (1 - 5)",
                () => CambiarProtagonistas(-1), () => CambiarProtagonistas(1));

            CrearFilaDosColumnas(_panelesHistoria[1].transform, "Fila_Hist2_Fila2", out Transform h2R2Izq, out Transform h2R2Der);
            _filaVillanos = CrearFilaSelector(h2R2Izq, "Villanos Principales",
                () => CambiarVillanos(-1), () => CambiarVillanos(1));
            _filaSistemaDialogos = CrearFilaSelector(h2R2Der, "Sistema de Diálogos",
                () => CambiarSistemaDialogos(-1), () => CambiarSistemaDialogos(1));

            CrearFilaDosColumnas(_panelesHistoria[1].transform, "Fila_Hist2_Fila3", out Transform h2R3Izq, out _);
            _switchCompanerosNPC = CrearFilaSwitch(h2R3Izq, "Compañeros / NPCs", ToggleCompanerosNPC);

            _filaOpcionesCompanerosObj = CrearFilaDosColumnas(_panelesHistoria[1].transform, "Fila_Hist2_CompanerosDetalles", out Transform h2R4Izq, out Transform h2R4Der);
            _filaTipoCompaneros = CrearFilaSelector(h2R4Izq, "Tipo de Compañeros",
                () => CambiarTipoCompaneros(-1), () => CambiarTipoCompaneros(1));
            _filaCantidadAliados = CrearFilaSelector(h2R4Der, "Cantidad de Aliados (1 - 4)",
                () => CambiarCantidadAliados(-1), () => CambiarCantidadAliados(1));

            // Sub-pestaña 3: Fila 1 (Duración | Cinemáticas) + Fila 2 (Múltiples Finales + Finales Alternos | Misiones Secundarias)
            _panelesHistoria[2] = CrearSubPanelVertical(parent, "Hist_Sub3_CampanaCinematicas");
            CrearFilaDosColumnas(_panelesHistoria[2].transform, "Fila_Hist3_Fila1", out Transform h3R1Izq, out Transform h3R1Der);
            _filaDuracion = CrearFilaSelector(h3R1Izq, "Duración de la Campaña",
                () => CambiarDuracion(-1), () => CambiarDuracion(1));
            _filaCinematicas = CrearFilaSelector(h3R1Der, "Nivel de Cinemáticas",
                () => CambiarCinematicas(-1), () => CambiarCinematicas(1));

            CrearFilaDosColumnas(_panelesHistoria[2].transform, "ContenedorFinalesYMisiones", out Transform h3R2Izq, out Transform h3R2Der);
            _switchMultiplesFinales = CrearFilaSwitch(h3R2Izq, "Múltiples Finales", ToggleMultiplesFinales);
            _filaFinalesAlternos = CrearFilaSelector(h3R2Izq, "Finales Alternos",
                () => CambiarFinalesAlternos(-1), () => CambiarFinalesAlternos(1));
            _filaMisionesSecundarias = CrearFilaSelector(h3R2Der, "Misiones Secundarias",
                () => CambiarMisionesSecundarias(-1), () => CambiarMisionesSecundarias(1));
        }

        private void ConstruirSubPanelesGraficos(Transform parent)
        {
            // Sub-pestaña 1: Fila 1 (Texturas | Iluminación) + Fila 2 (Switch Sombras + Nivel Sombras | libre)
            _panelesGraficos[0] = CrearSubPanelVertical(parent, "Graf_Sub1_TexturasIluminacion");
            CrearFilaDosColumnas(_panelesGraficos[0].transform, "Fila_Graf1_Fila1", out Transform g1R1Izq, out Transform g1R1Der);
            _filaTexturas = CrearFilaSelector(g1R1Izq, "Calidad de Texturas",
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, -1),
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, 1));
            _filaIluminacion = CrearFilaSelector(g1R1Der, "Sistema de Iluminación",
                () => CambiarGrafico(g => g.iluminacion, (g, v) => g.iluminacion = v, p => p.maxIluminacion, -1),
                () => CambiarGrafico(g => g.iluminacion, (g, v) => g.iluminacion = v, p => p.maxIluminacion, 1));

            CrearFilaDosColumnas(_panelesGraficos[0].transform, "Fila_Graf1_Fila2", out Transform g1R2Izq, out Transform g1R2Der);
            _switchSombras = CrearFilaSwitch(g1R2Izq, "Activar Sombras en el Juego", ToggleSombras);
            _filaSombras = CrearFilaSelector(g1R2Izq, "Nivel de Sombras",
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, -1, 1),
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, 1, 1));
            _filaEfectosVisuales = CrearFilaSelector(g1R2Der, "Efectos Visuales (Partículas)",
                () => CambiarGrafico(g => g.efectosVisuales, (g, v) => g.efectosVisuales = v, p => p.maxEfectosVisuales, -1, 1),
                () => CambiarGrafico(g => g.efectosVisuales, (g, v) => g.efectosVisuales = v, p => p.maxEfectosVisuales, 1, 1));

            // Sub-pestaña 2: Fila 1 (Física | Destrucción) + Fila 2 (Animaciones | Switch + Nivel Expresiones Faciales)
            _panelesGraficos[1] = CrearSubPanelVertical(parent, "Graf_Sub2_FisicaDestruccion");
            CrearFilaDosColumnas(_panelesGraficos[1].transform, "Fila_Graf2_Fila1", out Transform g2R1Izq, out Transform g2R1Der);
            _filaFisica = CrearFilaSelector(g2R1Izq, "Motor de Física",
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, -1),
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, 1));
            _filaDestruccion = CrearFilaSelector(g2R1Der, "Destrucción de Escenarios",
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, -1),
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, 1));

            CrearFilaDosColumnas(_panelesGraficos[1].transform, "Fila_Graf2_Fila2", out Transform g2R2Izq, out Transform g2R2Der);
            _filaAnimaciones = CrearFilaSelector(g2R2Izq, "Animaciones",
                () => CambiarAnimaciones(-1), () => CambiarAnimaciones(1));
            _switchExpresionesFaciales = CrearFilaSwitch(g2R2Der, "Expresiones Faciales", ToggleExpresionesFaciales);
            _filaExpresionesFaciales = CrearFilaSelector(g2R2Der, "Nivel de Expresiones Faciales",
                () => CambiarExpresionesFaciales(-1), () => CambiarExpresionesFaciales(1));

            // Sub-pestaña 3: Columna Izquierda (Switch Agua + Comportamiento del Agua) | Columna Derecha (Reflejos + Clima)
            _panelesGraficos[2] = CrearSubPanelVertical(parent, "Graf_Sub3_AguaReflejosClima");
            CrearFilaDosColumnas(_panelesGraficos[2].transform, "Fila_Graf3_Fila1", out Transform g3R1Izq, out Transform g3R1Der);
            _switchAgua = CrearFilaSwitch(g3R1Izq, "Activar Simulación de Agua", ToggleAgua);
            _filaAgua = CrearFilaSelector(g3R1Izq, "Comportamiento del Agua",
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, -1, 1),
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, 1, 1));
            _filaReflejos = CrearFilaSelector(g3R1Der, "Reflejos / Ray Tracing",
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, -1),
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, 1));
            _filaClima = CrearFilaSelector(g3R1Der, "Clima Dinámico",
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, -1),
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, 1));
        }

        private static GameObject CrearFilaDosColumnas(Transform parent, string nombre, out Transform colIzq, out Transform colDer)
        {
            GameObject row = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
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

            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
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

        private FilaSelectorUI CrearFilaSelector(Transform parent, string titulo, Action onPrev, Action onNext)
        {
            GameObject row = new GameObject($"Fila_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.preferredHeight = 66f;
            rowLe.minHeight = 66f;
            rowLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 12, 6, 6);
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTitulo = CrearTexto(row.transform, "Titulo", titulo, 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.overflowMode = TextOverflowModes.Overflow;
            LayoutElement tituloLe = lblTitulo.gameObject.AddComponent<LayoutElement>();
            tituloLe.preferredHeight = 20f;
            tituloLe.minHeight = 20f;

            GameObject selectorRow = new GameObject("FilaSelector", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            selectorRow.transform.SetParent(row.transform, false);
            LayoutElement selLe = selectorRow.GetComponent<LayoutElement>();
            selLe.preferredHeight = 30f;
            selLe.minHeight = 30f;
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
            lblValor.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(selectorRow.transform, "BtnNext", ">", 14f, FontStyles.Bold, out Button btnNext, out Image bgNext, out TextMeshProUGUI txtNext);
            btnNext.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;
            btnNext.onClick.AddListener(() => onNext?.Invoke());

            FilaSelectorUI fila = new FilaSelectorUI
            {
                rootObj = row,
                fondoFila = row.GetComponent<Image>(),
                etiquetaTitulo = lblTitulo,
                etiquetaValor = lblValor,
                botonAnterior = btnPrev,
                botonSiguiente = btnNext,
                fondoBtnAnterior = bgPrev,
                fondoBtnSiguiente = bgNext,
                textoBtnAnterior = txtPrev,
                textoBtnSiguiente = txtNext
            };
            _todasLasFilas.Add(fila);
            return fila;
        }

        private FilaSwitchUI CrearFilaSwitch(Transform parent, string titulo, Action onToggle)
        {
            GameObject row = new GameObject($"Switch_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.preferredHeight = 66f;
            rowLe.minHeight = 66f;
            rowLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(16, 12, 6, 6);
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTitulo = CrearTexto(row.transform, "Titulo", titulo, 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.overflowMode = TextOverflowModes.Overflow;
            LayoutElement tituloLe = lblTitulo.gameObject.AddComponent<LayoutElement>();
            tituloLe.preferredHeight = 20f;
            tituloLe.minHeight = 20f;

            CrearBoton(row.transform, "BtnSwitch", "DESACTIVADO", 13f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            LayoutElement btnLe = btn.gameObject.AddComponent<LayoutElement>();
            btnLe.preferredHeight = 30f;
            btnLe.minHeight = 30f;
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

        private void CambiarEpoca(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int count = Enum.GetValues(typeof(EpocaHistoria)).Length;
            h.epoca = (EpocaHistoria)(((int)h.epoca + delta + count) % count);
            RefrescarDatosYVisual();
        }

        private void CambiarTonoNarrativo(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int count = Enum.GetValues(typeof(TonoNarrativo)).Length;
            h.tonoNarrativo = (TonoNarrativo)(((int)h.tonoNarrativo + delta + count) % count);
            RefrescarDatosYVisual();
        }

        private void CambiarPersonajes(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            h.personajes = (NivelPersonajes)Mathf.Clamp((int)h.personajes + delta, 0, (int)perfil.maxPersonajes);
            RefrescarDatosYVisual();
        }

        private void CambiarProtagonistas(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadProtagonistas = Mathf.Clamp(h.cantidadProtagonistas + delta, 1, 5);
            RefrescarDatosYVisual();
        }

        private void CambiarVillanos(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadVillanos = Mathf.Clamp(h.cantidadVillanos + delta, 0, 3);
            RefrescarDatosYVisual();
        }

        private void CambiarSistemaDialogos(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int max = Enum.GetValues(typeof(SistemaDialogos)).Length - 1;
            h.sistemaDialogos = (SistemaDialogos)Mathf.Clamp((int)h.sistemaDialogos + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleCompanerosNPC()
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.activarCompanerosNPC = !h.activarCompanerosNPC;
            h.cantidadAliados = Mathf.Clamp(h.cantidadAliados, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarTipoCompaneros(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int max = Enum.GetValues(typeof(TipoCompanerosNPC)).Length - 1;
            h.tipoCompanerosNPC = (TipoCompanerosNPC)Mathf.Clamp((int)h.tipoCompanerosNPC + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarCantidadAliados(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.cantidadAliados = Mathf.Clamp(h.cantidadAliados + delta, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarDuracion(int delta)
        {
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
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            h.activarMultiplesFinales = !h.activarMultiplesFinales;
            h.cantidadFinalesAlternos = Mathf.Clamp(h.cantidadFinalesAlternos, 1, 4);
            RefrescarDatosYVisual();
        }

        private void CambiarFinalesAlternos(int delta)
        {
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
            if (g == null) return;
            int max = Enum.GetValues(typeof(NivelAnimaciones)).Length - 1;
            g.animaciones = (NivelAnimaciones)Mathf.Clamp((int)g.animaciones + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void ToggleExpresionesFaciales()
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            if (g == null) return;
            g.activarExpresionesFaciales = !g.activarExpresionesFaciales;
            RefrescarDatosYVisual();
        }

        private void CambiarExpresionesFaciales(int delta)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            if (g == null) return;
            int max = Enum.GetValues(typeof(NivelExpresionesFaciales)).Length - 1;
            g.expresionesFaciales = (NivelExpresionesFaciales)Mathf.Clamp((int)g.expresionesFaciales + delta, 0, max);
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
            int max = (int)maxGetter(perfil);
            int nuevo = Mathf.Clamp((int)getter(g) + delta, minValor, Mathf.Max(minValor, max));
            setter(g, (NivelCalidadGrafica)nuevo);
            RefrescarDatosYVisual();
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA
        // =====================================================================

        private void RefrescarAvisoReglas()
        {
            if (_avisoReglasText == null || logicaVideoJuegos?.PerfilReglasActual == null) return;
            var perfil = logicaVideoJuegos.PerfilReglasActual;
            string aviso = _pestanaActual == PestanaPrincipal.Historia ? perfil.avisoHistoria : perfil.avisoGraficos;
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

            // Historia
            if (_inputSinopsis != null) _inputSinopsis.SetTextWithoutNotify(h.sinopsis ?? "");
            _filaEpoca.etiquetaValor.text = FormatearEpoca(h.epoca);
            _filaTonoNarrativo.etiquetaValor.text = FormatearTonoNarrativo(h.tonoNarrativo);
            if (_txtInfoTonoEdad != null)
            {
                var st = datos.sinergiaTonoEdad;
                string etiquetaSin = string.IsNullOrEmpty(st.etiquetaSinergia) ? "Sinergia Neutra" : st.etiquetaSinergia;
                string descSin = string.IsNullOrEmpty(st.mensajeSinergia) ? "" : $" — {st.mensajeSinergia}";
                _txtInfoTonoEdad.text = $"<b>Clasificación por Edad: {datos.etiquetaClasificacionUI}</b>  •  {etiquetaSin}{descSin}";
            }

            ActualizarFilaConLimite(_filaPersonajes, FormatearPersonajes(h.personajes), (int)h.personajes, 0, (int)perfil.maxPersonajes);
            ActualizarFilaConLimite(_filaProtagonistas, $"{h.cantidadProtagonistas} Protagonista{(h.cantidadProtagonistas > 1 ? "s" : "")}", h.cantidadProtagonistas, 1, 5);
            ActualizarFilaConLimite(_filaVillanos, FormatearVillanos(h.cantidadVillanos), h.cantidadVillanos, 0, 3);
            ActualizarFilaConLimite(_filaSistemaDialogos, FormatearSistemaDialogos(h.sistemaDialogos), (int)h.sistemaDialogos, 0, 2);

            _switchCompanerosNPC.estadoActivo = h.activarCompanerosNPC;
            _switchCompanerosNPC.textoSwitch.text = h.activarCompanerosNPC ? "ACTIVADO" : "DESACTIVADO (SOLO PROTAGONISTA)";
            if (_filaOpcionesCompanerosObj != null)
            {
                _filaOpcionesCompanerosObj.SetActive(h.activarCompanerosNPC);
            }
            ActualizarFilaConLimite(_filaTipoCompaneros, FormatearTipoCompaneros(h.tipoCompanerosNPC), (int)h.tipoCompanerosNPC, 0, 3);
            ActualizarFilaConLimite(_filaCantidadAliados, FormatearCantidadAliados(h.cantidadAliados), h.cantidadAliados, 1, 4);
            if (_panelesHistoria[1] != null && _panelesHistoria[1].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesHistoria[1].GetComponent<RectTransform>());
            }
            ActualizarFilaConLimite(_filaDuracion, FormatearDuracion(h.duracion), (int)h.duracion, 0, (int)perfil.maxDuracion);
            ActualizarFilaConLimite(_filaCinematicas, FormatearCinematicas(h.cinematicas), (int)h.cinematicas, 0, (int)perfil.maxCinematicas);

            _switchMultiplesFinales.estadoActivo = h.activarMultiplesFinales;
            _switchMultiplesFinales.textoSwitch.text = h.activarMultiplesFinales ? "ACTIVADO" : "DESACTIVADO";
            _filaFinalesAlternos.rootObj.SetActive(h.activarMultiplesFinales);
            ActualizarFilaConLimite(_filaFinalesAlternos, FormatearFinalesAlternos(h.cantidadFinalesAlternos), h.cantidadFinalesAlternos, 1, 4);
            ActualizarFilaConLimite(_filaMisionesSecundarias, FormatearMisionesSecundarias(h.cantidadMisionesSecundarias), h.cantidadMisionesSecundarias, 0, 30);
            if (_panelesHistoria[2] != null && _panelesHistoria[2].activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelesHistoria[2].GetComponent<RectTransform>());
            }

            // Gráficos
            ActualizarFilaConLimite(_filaTexturas, FormatearNivelGrafico(g.texturas), (int)g.texturas, 0, (int)perfil.maxTexturas);
            ActualizarFilaConLimite(_filaIluminacion, FormatearNivelGrafico(g.iluminacion), (int)g.iluminacion, 0, (int)perfil.maxIluminacion);

            _switchSombras.estadoActivo = g.activarSombras;
            _switchSombras.textoSwitch.text = g.activarSombras ? "ACTIVADO" : "DESACTIVADO";
            _filaSombras.rootObj.SetActive(g.activarSombras);
            ActualizarFilaConLimite(_filaSombras, FormatearNivelGrafico(g.sombras), (int)g.sombras, 1, (int)perfil.maxSombras);
            ActualizarFilaConLimite(_filaEfectosVisuales, FormatearNivelGrafico(g.efectosVisuales), (int)g.efectosVisuales, 1, (int)perfil.maxEfectosVisuales);

            ActualizarFilaConLimite(_filaFisica, FormatearNivelGrafico(g.fisica), (int)g.fisica, 0, (int)perfil.maxFisica);
            ActualizarFilaConLimite(_filaDestruccion, FormatearNivelGrafico(g.destruccion), (int)g.destruccion, 0, (int)perfil.maxDestruccion);
            ActualizarFilaConLimite(_filaAnimaciones, FormatearAnimaciones(g.animaciones), (int)g.animaciones, 0, 2);

            _switchExpresionesFaciales.estadoActivo = g.activarExpresionesFaciales;
            _switchExpresionesFaciales.textoSwitch.text = g.activarExpresionesFaciales ? "ACTIVADO" : "DESACTIVADO";
            _filaExpresionesFaciales.rootObj.SetActive(g.activarExpresionesFaciales);
            ActualizarFilaConLimite(_filaExpresionesFaciales, FormatearExpresionesFaciales(g.expresionesFaciales), (int)g.expresionesFaciales, 0, 2);

            _switchAgua.estadoActivo = g.activarAgua;
            _switchAgua.textoSwitch.text = g.activarAgua ? "ACTIVADO" : "DESACTIVADO";
            _filaAgua.rootObj.SetActive(g.activarAgua);
            ActualizarFilaConLimite(_filaAgua, FormatearAgua(g.agua), (int)g.agua, 1, (int)perfil.maxAgua);

            ActualizarFilaConLimite(_filaReflejos, FormatearNivelGrafico(g.reflejos), (int)g.reflejos, 0, (int)perfil.maxReflejos);
            ActualizarFilaConLimite(_filaClima, FormatearNivelGrafico(g.clima), (int)g.clima, 0, (int)perfil.maxClima);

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

            // Resumen Footer
            _resumenCostoEscalaText.text = $"ESCALA: {datos.siglaEscalaProduccion}   •   TOTAL: ${datos.costoTotalEstimadoUSD:N0} USD";
            _resumenDesgloseText.text =
                $"Historia: +${datos.costoHistoriaUSD:N0} USD   |   Gráficos: +${datos.costoCalidadGraficaUSD:N0} USD   |   Tiempo: {datos.semanasTotalesEstimadas} semanas";

            AplicarTemaVisual();
        }

        private static void ActualizarFilaConLimite(FilaSelectorUI fila, string textoValor, int actual, int minimo, int maximo)
        {
            if (fila == null) return;
            bool bloqueadoTotal = maximo <= 0;
            fila.etiquetaValor.text = bloqueadoTotal ? "Bloqueado (2D)" : textoValor;
            fila.botonAnterior.interactable = !bloqueadoTotal && actual > minimo;
            fila.botonSiguiente.interactable = !bloqueadoTotal && actual < maximo;
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = p.modalPanelBackground;
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _avisoReglasText.color = p.topAccentStripColor;

            // Pestañas principales
            bool histActiva = _pestanaActual == PestanaPrincipal.Historia;
            EstiloBoton(_btnTabHistoria, _bgTabHistoria, _txtTabHistoria,
                histActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                histActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                histActiva ? p.paginationActiveText : p.paginationInactiveText);

            EstiloBoton(_btnTabGraficos, _bgTabGraficos, _txtTabGraficos,
                !histActiva ? p.paginationActiveBg : p.paginationInactiveBg,
                !histActiva ? p.paginationActiveHover : p.paginationInactiveHover,
                p.cardUnlockedPressedBg,
                !histActiva ? p.paginationActiveText : p.paginationInactiveText);

            // Sidebar + Sub-pestañas
            _sidebarFondoImage.color = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.05f, 0.10f, 0.35f);

            int subActiva = histActiva ? _subPestanaHistoria : _subPestanaGraficos;
            for (int i = 0; i < 3; i++)
            {
                bool activa = i == subActiva;
                EstiloBoton(_btnsSubTab[i], _bgsSubTab[i], _txtsSubTab[i],
                    activa ? p.paginationActiveBg : p.cardUnlockedBg,
                    activa ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                    p.cardUnlockedPressedBg,
                    activa ? p.paginationActiveText : p.cardUnlockedTitleText);
            }

            // Sinopsis + Info Tono/Clasificación
            _etiquetaSinopsis.color = p.headerSubtitleColor;
            _bgInputSinopsis.color = p.isCoffeeCreamTheme ? new Color32(252, 244, 234, 255) : new Color32(15, 24, 40, 255);
            _txtInputSinopsis.color = p.cardUnlockedTitleText;
            _placeholderSinopsis.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.65f);
            if (_bgInfoTonoEdad != null)
            {
                _bgInfoTonoEdad.color = p.isCoffeeCreamTheme
                    ? new Color(0.22f, 0.14f, 0.09f, 0.09f)
                    : new Color(0.03f, 0.06f, 0.12f, 0.55f);
            }
            if (_txtInfoTonoEdad != null)
            {
                _txtInfoTonoEdad.color = p.cardUnlockedTitleText;
            }

            // Filas selectores
            for (int i = 0; i < _todasLasFilas.Count; i++)
            {
                FilaSelectorUI f = _todasLasFilas[i];
                f.fondoFila.color = p.cardUnlockedBg;
                f.etiquetaTitulo.color = p.cardUnlockedTitleText;
                f.etiquetaValor.color = p.topAccentStripColor;
                EstiloBoton(f.botonAnterior, f.fondoBtnAnterior, f.textoBtnAnterior, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(f.botonSiguiente, f.fondoBtnSiguiente, f.textoBtnSiguiente, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            }

            // Switches
            for (int i = 0; i < _todosLosSwitches.Count; i++)
            {
                FilaSwitchUI sw = _todosLosSwitches[i];
                sw.fondoFila.color = p.cardUnlockedBg;
                sw.etiquetaTitulo.color = p.cardUnlockedTitleText;
                EstiloBoton(sw.botonSwitch, sw.fondoSwitch, sw.textoSwitch,
                    sw.estadoActivo ? p.paginationActiveBg : p.cardLockedBg,
                    sw.estadoActivo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                    p.cardUnlockedPressedBg,
                    sw.estadoActivo ? p.paginationActiveText : p.cardUnlockedDescText);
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