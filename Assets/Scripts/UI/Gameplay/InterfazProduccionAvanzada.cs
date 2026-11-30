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
    /// Pantalla modal grande con pestañas para la Producción Avanzada del videojuego:
    /// - Pestaña 1: Historia (Sinopsis, Época, Personajes, Duración y Cinemáticas).
    /// - Pestaña 2: Calidad Gráfica (Texturas, Sombras, Física, Destrucción, Agua, Reflejos y Clima).
    /// Aplica automáticamente los bloqueos de ReglasProduccion.cs, actualiza el Costo Total en USD
    /// y la Escala (Indie / AA / AAA) en tiempo real, y soporta ambos temas 60-30-10.
    /// </summary>
    public class InterfazProduccionAvanzada : MonoBehaviour
    {
        private enum PestanaActiva
        {
            Historia = 0,
            CalidadGrafica = 1
        }

        private class FilaSelectorUI
        {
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

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private InterfazNombreJuego interfazNombreJuego;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private StudioHUDController studioHudController;

        // UI generada automáticamente
        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;
        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        // Barra de pestañas
        private Button _btnTabHistoria;
        private Image _bgTabHistoria;
        private TextMeshProUGUI _txtTabHistoria;
        private Button _btnTabGraficos;
        private Image _bgTabGraficos;
        private TextMeshProUGUI _txtTabGraficos;

        // Contenedores de cada pestaña
        private GameObject _contenidoHistoriaRoot;
        private GameObject _contenidoGraficosRoot;
        private TextMeshProUGUI _avisoHistoriaText;
        private TextMeshProUGUI _avisoGraficosText;

        // Controles de Historia
        private TMP_InputField _inputSinopsis;
        private Image _bgInputSinopsis;
        private TextMeshProUGUI _txtInputSinopsis;
        private TextMeshProUGUI _placeholderSinopsis;
        private TextMeshProUGUI _etiquetaSinopsis;
        private FilaSelectorUI _filaEpoca;
        private FilaSelectorUI _filaPersonajes;
        private FilaSelectorUI _filaDuracion;
        private FilaSelectorUI _filaCinematicas;

        // Controles de Calidad Gráfica
        private FilaSelectorUI _filaTexturas;
        private FilaSelectorUI _filaSombras;
        private FilaSelectorUI _filaFisica;
        private FilaSelectorUI _filaDestruccion;
        private FilaSelectorUI _filaAgua;
        private FilaSelectorUI _filaReflejos;
        private FilaSelectorUI _filaClima;

        // Pie de página (3 zonas)
        private Button _btnAtras;
        private Image _bgBtnAtras;
        private TextMeshProUGUI _txtBtnAtras;
        private TextMeshProUGUI _resumenCostoEscalaText;
        private TextMeshProUGUI _resumenDesgloseText;
        private Button _btnIniciarDesarrollo;
        private Image _bgBtnIniciar;
        private TextMeshProUGUI _txtBtnIniciar;

        private readonly List<FilaSelectorUI> _todasLasFilas = new List<FilaSelectorUI>();
        private PestanaActiva _pestanaActual = PestanaActiva.Historia;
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
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                escapePressed = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                escapePressed = true;
            }
#endif
            if (escapePressed)
            {
                VolverANombreJuego();
            }
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>();
            }
            if (interfazNombreJuego == null)
            {
                interfazNombreJuego = GetComponent<InterfazNombreJuego>() ?? FindAnyObjectByType<InterfazNombreJuego>();
            }
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }
            if (studioHudController == null)
            {
                studioHudController = FindAnyObjectByType<StudioHUDController>();
            }
        }

        /// <summary>
        /// Abre la ventana grande de Producción Avanzada en la pestaña de Historia.
        /// </summary>
        public void AbrirProduccionAvanzada(TMP_FontAsset fuenteReferencia = null)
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

            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            }

            CambiarPestana(PestanaActiva.Historia);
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
            if (_modalRoot != null)
            {
                _modalRoot.SetActive(false);
            }
        }

        public void VolverANombreJuego()
        {
            CerrarProduccionAvanzada();
            if (interfazNombreJuego != null)
            {
                interfazNombreJuego.AbrirSelectorNombreJuego();
            }
        }

        private void ConfirmarEIniciarDesarrollo()
        {
            ResolverReferencias();
            if (logicaVideoJuegos == null)
            {
                CerrarProduccionAvanzada();
                return;
            }

            if (logicaVideoJuegos.RegistrarProyectoParaDesarrollo(out VideoJuegos.DatosProyectoVideojuego proyecto, out string mensaje))
            {
                Debug.Log($"[InterfazProduccionAvanzada] {mensaje}");
                CerrarProduccionAvanzada();
            }
        }

        private void CambiarPestana(PestanaActiva nuevaPestana)
        {
            _pestanaActual = nuevaPestana;

            if (_contenidoHistoriaRoot != null)
            {
                _contenidoHistoriaRoot.SetActive(nuevaPestana == PestanaActiva.Historia);
            }
            if (_contenidoGraficosRoot != null)
            {
                _contenidoGraficosRoot.SetActive(nuevaPestana == PestanaActiva.CalidadGrafica);
            }

            AplicarTemaVisual();
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida)
            {
                AplicarTemaVisual();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN AUTOMÁTICA DE LA UI (PLANTILLA ESTÁNDAR 60-30-10)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parentCanvas = canvas != null ? canvas.transform : transform;

            // 1. Raíz + Velo oscuro semitransparente
            _modalRoot = new GameObject("PanelProduccionAvanzadaModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            RectTransform rootRect = _modalRoot.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            // 2. Panel Central Grande
            GameObject panel = new GameObject("VentanaProduccionAvanzada", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(1040f, 640f);
            panelRect.anchoredPosition = Vector2.zero;
            _panelPrincipalImage = panel.GetComponent<Image>();

            // Franja superior de acento (naranja/ámbar)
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

            // Layout principal vertical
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

            // 3. Encabezado limpio (sin caja dentro de caja)
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            header.GetComponent<LayoutElement>().preferredHeight = 68f;
            VerticalLayoutGroup headerVlg = header.GetComponent<VerticalLayoutGroup>();
            headerVlg.spacing = 2f;
            headerVlg.childControlWidth = true;
            headerVlg.childControlHeight = true;

            _migasPanText = CrearTexto(header.transform, "MigasPan", "PASO 5 • PRODUCCIÓN AVANZADA", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Configura la Historia y Calidad Gráfica", 24f, FontStyles.Bold, TextAlignmentOptions.Left);
            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "Proyecto • Temática • Género", 13f, FontStyles.Normal, TextAlignmentOptions.Left);

            // Línea divisoria sutil
            GameObject divider = new GameObject("LineaDivisoria", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            divider.transform.SetParent(layoutObj.transform, false);
            divider.GetComponent<LayoutElement>().preferredHeight = 2f;
            _lineaDivisoriaHeader = divider.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 4. Barra de Pestañas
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
            _btnTabHistoria.onClick.AddListener(() => CambiarPestana(PestanaActiva.Historia));

            CrearBoton(tabsBar.transform, "TabGraficos", "2. CALIDAD GRÁFICA", 14f, FontStyles.Bold,
                out _btnTabGraficos, out _bgTabGraficos, out _txtTabGraficos);
            _btnTabGraficos.onClick.AddListener(() => CambiarPestana(PestanaActiva.CalidadGrafica));

            // 5. Área Central Intercambiable
            GameObject areaCentral = new GameObject("AreaCentral", typeof(RectTransform), typeof(LayoutElement));
            areaCentral.transform.SetParent(layoutObj.transform, false);
            LayoutElement areaLe = areaCentral.GetComponent<LayoutElement>();
            areaLe.flexibleHeight = 1f;
            areaLe.minHeight = 360f;

            ConstruirPestanaHistoria(areaCentral.transform);
            ConstruirPestanaGraficos(areaCentral.transform);

            // 6. Barra Inferior (3 Zonas: Atrás | Resumen en vivo | Iniciar Desarrollo)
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
            _resumenDesgloseText = CrearTexto(resumenCentro.transform, "Desglose", "Tiempo estimado: 24 semanas", 12f, FontStyles.Normal, TextAlignmentOptions.Center);

            CrearBoton(footer.transform, "BtnIniciarDesarrollo", "INICIAR DESARROLLO  >", 14f, FontStyles.Bold,
                out _btnIniciarDesarrollo, out _bgBtnIniciar, out _txtBtnIniciar);
            _btnIniciarDesarrollo.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;
            _btnIniciarDesarrollo.onClick.AddListener(ConfirmarEIniciarDesarrollo);
        }

        private void ConstruirPestanaHistoria(Transform parent)
        {
            _contenidoHistoriaRoot = new GameObject("ContenidoHistoria", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _contenidoHistoriaRoot.transform.SetParent(parent, false);
            RectTransform rt = _contenidoHistoriaRoot.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = _contenidoHistoriaRoot.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _avisoHistoriaText = CrearTexto(_contenidoHistoriaRoot.transform, "AvisoHistoria", "", 12f, FontStyles.Italic, TextAlignmentOptions.Left);
            _avisoHistoriaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            // Campo de Sinopsis
            _etiquetaSinopsis = CrearTexto(_contenidoHistoriaRoot.transform, "LabelSinopsis", "SINOPSIS DEL VIDEOJUEGO (OPCIONAL)", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            _etiquetaSinopsis.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            GameObject inputObj = new GameObject("InputSinopsis", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
            inputObj.transform.SetParent(_contenidoHistoriaRoot.transform, false);
            inputObj.GetComponent<LayoutElement>().preferredHeight = 76f;
            _bgInputSinopsis = inputObj.GetComponent<Image>();

            GameObject textArea = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(inputObj.transform, false);
            RectTransform taRect = textArea.GetComponent<RectTransform>();
            taRect.anchorMin = Vector2.zero;
            taRect.anchorMax = Vector2.one;
            taRect.offsetMin = new Vector2(12f, 8f);
            taRect.offsetMax = new Vector2(-12f, -8f);

            _placeholderSinopsis = CrearTexto(textArea.transform, "Placeholder", "Escribe una breve sinopsis o premisa de la historia...", 13f, FontStyles.Italic, TextAlignmentOptions.TopLeft);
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
            _inputSinopsis.characterLimit = 220;
            _inputSinopsis.onValueChanged.AddListener(texto =>
            {
                if (logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia != null)
                {
                    logicaVideoJuegos.ProyectoActualEnConfiguracion.historia.sinopsis = texto;
                }
            });

            // 4 Selectores de Historia
            _filaEpoca = CrearFilaSelector(_contenidoHistoriaRoot.transform, "Época / Ambientación",
                () => CambiarEpoca(-1), () => CambiarEpoca(1));
            _filaPersonajes = CrearFilaSelector(_contenidoHistoriaRoot.transform, "Profundidad de Personajes",
                () => CambiarPersonajes(-1), () => CambiarPersonajes(1));
            _filaDuracion = CrearFilaSelector(_contenidoHistoriaRoot.transform, "Duración de la Campaña",
                () => CambiarDuracion(-1), () => CambiarDuracion(1));
            _filaCinematicas = CrearFilaSelector(_contenidoHistoriaRoot.transform, "Nivel de Cinemáticas",
                () => CambiarCinematicas(-1), () => CambiarCinematicas(1));
        }

        private void ConstruirPestanaGraficos(Transform parent)
        {
            _contenidoGraficosRoot = new GameObject("ContenidoGraficos", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _contenidoGraficosRoot.transform.SetParent(parent, false);
            RectTransform rt = _contenidoGraficosRoot.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = _contenidoGraficosRoot.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _avisoGraficosText = CrearTexto(_contenidoGraficosRoot.transform, "AvisoGraficos", "", 12f, FontStyles.Italic, TextAlignmentOptions.Left);
            _avisoGraficosText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            _filaTexturas = CrearFilaSelector(_contenidoGraficosRoot.transform, "Calidad de Texturas",
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, -1),
                () => CambiarGrafico(g => g.texturas, (g, v) => g.texturas = v, p => p.maxTexturas, 1));

            _filaSombras = CrearFilaSelector(_contenidoGraficosRoot.transform, "Iluminación y Sombras",
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, -1),
                () => CambiarGrafico(g => g.sombras, (g, v) => g.sombras = v, p => p.maxSombras, 1));

            _filaFisica = CrearFilaSelector(_contenidoGraficosRoot.transform, "Motor de Física",
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, -1),
                () => CambiarGrafico(g => g.fisica, (g, v) => g.fisica = v, p => p.maxFisica, 1));

            _filaDestruccion = CrearFilaSelector(_contenidoGraficosRoot.transform, "Destrucción de Escenarios",
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, -1),
                () => CambiarGrafico(g => g.destruccion, (g, v) => g.destruccion = v, p => p.maxDestruccion, 1));

            _filaAgua = CrearFilaSelector(_contenidoGraficosRoot.transform, "Simulación de Agua",
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, -1),
                () => CambiarGrafico(g => g.agua, (g, v) => g.agua = v, p => p.maxAgua, 1));

            _filaReflejos = CrearFilaSelector(_contenidoGraficosRoot.transform, "Reflejos / Ray Tracing",
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, -1),
                () => CambiarGrafico(g => g.reflejos, (g, v) => g.reflejos = v, p => p.maxReflejos, 1));

            _filaClima = CrearFilaSelector(_contenidoGraficosRoot.transform, "Clima Dinámico",
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, -1),
                () => CambiarGrafico(g => g.clima, (g, v) => g.clima = v, p => p.maxClima, 1));
        }

        private FilaSelectorUI CrearFilaSelector(Transform parent, string titulo, Action onPrev, Action onNext)
        {
            GameObject row = new GameObject($"Fila_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 42f;

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 12, 6, 6);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTitulo = CrearTexto(row.transform, "Titulo", titulo, 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(row.transform, "BtnPrev", "<", 14f, FontStyles.Bold, out Button btnPrev, out Image bgPrev, out TextMeshProUGUI txtPrev);
            btnPrev.gameObject.AddComponent<LayoutElement>().preferredWidth = 36f;
            btnPrev.onClick.AddListener(() => onPrev?.Invoke());

            TextMeshProUGUI lblValor = CrearTexto(row.transform, "Valor", "Básico", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblValor.gameObject.AddComponent<LayoutElement>().preferredWidth = 220f;

            CrearBoton(row.transform, "BtnNext", ">", 14f, FontStyles.Bold, out Button btnNext, out Image bgNext, out TextMeshProUGUI txtNext);
            btnNext.gameObject.AddComponent<LayoutElement>().preferredWidth = 36f;
            btnNext.onClick.AddListener(() => onNext?.Invoke());

            FilaSelectorUI fila = new FilaSelectorUI
            {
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

        // =====================================================================
        // LÓGICA DE CAMBIO DE VALORES Y ACTUALIZACIÓN EN VIVO
        // =====================================================================

        private void CambiarEpoca(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            if (h == null) return;
            int count = Enum.GetValues(typeof(EpocaHistoria)).Length;
            h.epoca = (EpocaHistoria)(((int)h.epoca + delta + count) % count);
            RefrescarDatosYVisual();
        }

        private void CambiarPersonajes(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            int max = (int)perfil.maxPersonajes;
            h.personajes = (NivelPersonajes)Mathf.Clamp((int)h.personajes + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarDuracion(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            int max = (int)perfil.maxDuracion;
            h.duracion = (DuracionCampana)Mathf.Clamp((int)h.duracion + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarCinematicas(int delta)
        {
            var h = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.historia;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (h == null || perfil == null) return;
            int max = (int)perfil.maxCinematicas;
            h.cinematicas = (NivelCinematicas)Mathf.Clamp((int)h.cinematicas + delta, 0, max);
            RefrescarDatosYVisual();
        }

        private void CambiarGrafico(
            Func<DatosCalidadGraficaProyecto, NivelCalidadGrafica> getter,
            Action<DatosCalidadGraficaProyecto, NivelCalidadGrafica> setter,
            Func<PerfilReglasProduccion, NivelCalidadGrafica> maxGetter,
            int delta)
        {
            var g = logicaVideoJuegos?.ProyectoActualEnConfiguracion?.calidadGrafica;
            var perfil = logicaVideoJuegos?.PerfilReglasActual;
            if (g == null || perfil == null) return;
            int max = (int)maxGetter(perfil);
            int nuevo = Mathf.Clamp((int)getter(g) + delta, 0, max);
            setter(g, (NivelCalidadGrafica)nuevo);
            RefrescarDatosYVisual();
        }

        private void RefrescarDatosYVisual()
        {
            if (logicaVideoJuegos == null || !_uiConstruida) return;

            var datos = logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            var perfil = logicaVideoJuegos.PerfilReglasActual;
            var h = datos.historia;
            var g = datos.calidadGrafica;

            _subtituloHeaderText.text = $"{datos.nombreVideojuego}  •  {datos.nombreTematica}  •  {datos.nombreGenero}  •  {datos.nombreDimension}";

            // Avisos de reglas automáticas
            _avisoHistoriaText.gameObject.SetActive(!string.IsNullOrEmpty(perfil?.avisoHistoria));
            _avisoHistoriaText.text = perfil?.avisoHistoria ?? "";
            _avisoGraficosText.gameObject.SetActive(!string.IsNullOrEmpty(perfil?.avisoGraficos));
            _avisoGraficosText.text = perfil?.avisoGraficos ?? "";

            // Sinopsis
            if (_inputSinopsis != null) _inputSinopsis.SetTextWithoutNotify(h.sinopsis ?? "");

            // Valores Historia
            _filaEpoca.etiquetaValor.text = FormatearEpoca(h.epoca);
            ActualizarFilaConLimite(_filaPersonajes, FormatearPersonajes(h.personajes), (int)h.personajes, (int)perfil.maxPersonajes);
            ActualizarFilaConLimite(_filaDuracion, FormatearDuracion(h.duracion), (int)h.duracion, (int)perfil.maxDuracion);
            ActualizarFilaConLimite(_filaCinematicas, FormatearCinematicas(h.cinematicas), (int)h.cinematicas, (int)perfil.maxCinematicas);

            // Valores Calidad Gráfica
            ActualizarFilaConLimite(_filaTexturas, FormatearNivelGrafico(g.texturas), (int)g.texturas, (int)perfil.maxTexturas);
            ActualizarFilaConLimite(_filaSombras, FormatearNivelGrafico(g.sombras), (int)g.sombras, (int)perfil.maxSombras);
            ActualizarFilaConLimite(_filaFisica, FormatearNivelGrafico(g.fisica), (int)g.fisica, (int)perfil.maxFisica);
            ActualizarFilaConLimite(_filaDestruccion, FormatearNivelGrafico(g.destruccion), (int)g.destruccion, (int)perfil.maxDestruccion);
            ActualizarFilaConLimite(_filaAgua, FormatearNivelGrafico(g.agua), (int)g.agua, (int)perfil.maxAgua);
            ActualizarFilaConLimite(_filaReflejos, FormatearNivelGrafico(g.reflejos), (int)g.reflejos, (int)perfil.maxReflejos);
            ActualizarFilaConLimite(_filaClima, FormatearNivelGrafico(g.clima), (int)g.clima, (int)perfil.maxClima);

            // Resumen Inferior en vivo
            _resumenCostoEscalaText.text = $"ESCALA: {datos.siglaEscalaProduccion}   •   TOTAL: ${datos.costoTotalEstimadoUSD:N0} USD";
            _resumenDesgloseText.text =
                $"Historia: +${datos.costoHistoriaUSD:N0} USD   |   Gráficos: +${datos.costoCalidadGraficaUSD:N0} USD   |   Tiempo: {datos.semanasTotalesEstimadas} semanas";

            AplicarTemaVisual();
        }

        private static void ActualizarFilaConLimite(FilaSelectorUI fila, string textoValor, int actual, int maximo)
        {
            if (fila == null) return;
            bool bloqueadoTotal = maximo <= 0;
            fila.etiquetaValor.text = bloqueadoTotal ? "Bloqueado (2D)" : textoValor;
            fila.botonAnterior.interactable = !bloqueadoTotal && actual > 0;
            fila.botonSiguiente.interactable = !bloqueadoTotal && actual < maximo;
        }

        // =====================================================================
        // TEMA VISUAL (60-30-10)
        // =====================================================================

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
            _avisoHistoriaText.color = p.topAccentStripColor;
            _avisoGraficosText.color = p.topAccentStripColor;

            // Pestañas
            bool histActiva = _pestanaActual == PestanaActiva.Historia;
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

            // Sinopsis
            _etiquetaSinopsis.color = p.headerSubtitleColor;
            _bgInputSinopsis.color = p.isCoffeeCreamTheme ? new Color32(252, 244, 234, 255) : new Color32(15, 24, 40, 255);
            _txtInputSinopsis.color = p.cardUnlockedTitleText;
            _placeholderSinopsis.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.65f);

            // Filas de selectores
            for (int i = 0; i < _todasLasFilas.Count; i++)
            {
                FilaSelectorUI f = _todasLasFilas[i];
                f.fondoFila.color = p.cardUnlockedBg;
                f.etiquetaTitulo.color = p.cardUnlockedTitleText;
                f.etiquetaValor.color = p.topAccentStripColor;

                EstiloBoton(f.botonAnterior, f.fondoBtnAnterior, f.textoBtnAnterior, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(f.botonSiguiente, f.fondoBtnSiguiente, f.textoBtnSiguiente, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            }

            // Footer
            _resumenCostoEscalaText.color = p.topAccentStripColor;
            _resumenDesgloseText.color = p.headerSubtitleColor;
            EstiloBoton(_btnAtras, _bgBtnAtras, _txtBtnAtras, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            EstiloBoton(_btnIniciarDesarrollo, _bgBtnIniciar, _txtBtnIniciar, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        // =====================================================================
        // HELPERS DE UI Y FORMATEO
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

        private static string FormatearPersonajes(NivelPersonajes n) => n switch
        {
            NivelPersonajes.SinPersonajes => "Sin Personajes",
            NivelPersonajes.Basicos => "Básicos (+$120K)",
            NivelPersonajes.Desarrollados => "Desarrollados (+$650K)",
            NivelPersonajes.Complejos => "Complejos (+$2.4M)",
            NivelPersonajes.ElencoAAA => "Elenco AAA (+$8.5M)",
            _ => "Básicos"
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