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
    /// Interfaz a pantalla completa de Estadísticas del Estudio (pausa el tiempo mientras está abierta).
    /// Organizada en 3 pestañas:
    /// 1. Mi Estudio (KPIs, gráfica de rendimiento financiero y catálogo de tus juegos).
    /// 2. Premios y Trofeos (tarjetas grandes por año con paginación < 1, 2, 3... >).
    /// 3. Ranking de la Industria (lista comparativa de tu estudio junto a las demás desarrolladoras).
    /// </summary>
    public class InterfazEstadisticasEstudio : MonoBehaviour
    {
        public enum PestanaEstadisticas
        {
            MiEstudio = 0,
            PremiosYTrofeos = 1,
            RankingIndustria = 2
        }

        private const int PremiosPorPagina = 6; // Cuadrícula grande 3x2

        private static readonly Color ColorOro = new Color(0.98f, 0.78f, 0.18f, 1f);
        private static readonly Color ColorPlata = new Color(0.80f, 0.85f, 0.92f, 1f);
        private static readonly Color ColorBronce = new Color(0.84f, 0.50f, 0.24f, 1f);
        private static readonly Color ColorFinalista = new Color(0.42f, 0.62f, 0.88f, 1f);
        private static readonly Color ColorVerdePos = new Color(0.18f, 0.78f, 0.45f, 1f);
        private static readonly Color ColorRojoNeg = new Color(0.90f, 0.30f, 0.28f, 1f);

        private class TarjetaKpiUI
        {
            public Image fondo;
            public Image franjaTop;
            public TextMeshProUGUI etiqueta;
            public TextMeshProUGUI valor;
            public TextMeshProUGUI detalle;
        }

        private class TarjetaPremioUI
        {
            public GameObject root;
            public Image fondo;
            public Image franjaTop;
            public Outline borde;
            public Image iconoTrofeo;
            public TextMeshProUGUI textoAno;
            public Image bgPillPosicion;
            public TextMeshProUGUI textoPosicion;
            public TextMeshProUGUI textoJuego;
            public TextMeshProUGUI textoNota;
            public TextMeshProUGUI textoDetalle;
            public int posicionObtenida;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private EmpresaJugador empresaJugador;
        [SerializeField] private GotyJuego gotyManager;
        [SerializeField] private VentasMensualesJuego ventasMensualesManager;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private Canvas canvasDestino;

        // Estado
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _pausoReloj;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private PestanaEstadisticas _pestanaActual = PestanaEstadisticas.MiEstudio;
        private CriterioOrdenRanking _criterioRanking = CriterioOrdenRanking.Dinero;
        private int _paginaPremiosActual = 0;

        private ResumenEstadisticasJugador _resumenActual;
        private List<EntradaRankingDesarrolladora> _rankingActual = new List<EntradaRankingDesarrolladora>();
        private TMP_FontAsset _fuenteUI;
        private static Sprite _spriteTrofeo;

        // Raíz pantalla completa
        private GameObject _panelRoot;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantallaImage;
        private Image _franjaSuperiorImage;
        private Image _headerBgImage;
        private TextMeshProUGUI _migasText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // Barra de 3 pestañas principales
        private readonly Button[] _btnsTab = new Button[3];
        private readonly Image[] _bgsTab = new Image[3];
        private readonly TextMeshProUGUI[] _txtsTab = new TextMeshProUGUI[3];
        private readonly GameObject[] _panelesTab = new GameObject[3];

        // --- PESTAÑA 1: MI ESTUDIO ---
        private readonly TarjetaKpiUI[] _tarjetasKpi = new TarjetaKpiUI[5];
        private Image _bgPanelGrafica;
        private TextMeshProUGUI _tituloGraficaText;
        private TextMeshProUGUI _subtituloGraficaText;
        private TextMeshProUGUI _ejeYMaxText;
        private TextMeshProUGUI _ejeYMidText;
        private TextMeshProUGUI _ejeYMinText;
        private RectTransform _areaPlotGrafica;
        private Image _bgAreaPlotGrafica;
        private Image _bgPanelCatalogo;
        private TextMeshProUGUI _tituloCatalogoText;
        private RectTransform _contenedorCatalogoJuegos;
        private TextMeshProUGUI _textoCatalogoVacio;

        // --- PESTAÑA 2: PREMIOS Y TROFEOS ---
        private Image _bgResumenPremios;
        private TextMeshProUGUI _txtResumenPremios;
        private GameObject _contenedorGridPremios;
        private readonly TarjetaPremioUI[] _slotsPremios = new TarjetaPremioUI[PremiosPorPagina];
        private GameObject _panelSinPremiosObj;
        private Image _bgSinPremios;
        private TextMeshProUGUI _txtSinPremiosTitulo;
        private TextMeshProUGUI _txtSinPremiosDesc;
        private GameObject _barraPaginacionObj;
        private Button _btnPagAnterior;
        private Image _bgPagAnterior;
        private TextMeshProUGUI _txtPagAnterior;
        private Transform _contenedorNumerosPagina;
        private TextMeshProUGUI _txtIndicadorPagina;
        private Button _btnPagSiguiente;
        private Image _bgPagSiguiente;
        private TextMeshProUGUI _txtPagSiguiente;
        private readonly List<(Button btn, Image bg, TextMeshProUGUI txt, int pagina)> _botonesNumeroPagina =
            new List<(Button, Image, TextMeshProUGUI, int)>();

        // --- PESTAÑA 3: RANKING DE LA INDUSTRIA ---
        private Image _bgBarraRankingTop;
        private TextMeshProUGUI _txtMiPosicionRanking;
        private Button _btnIrAMiEstudio;
        private Image _bgBtnIrAMiEstudio;
        private TextMeshProUGUI _txtBtnIrAMiEstudio;
        private readonly Button[] _btnsOrdenRanking = new Button[5];
        private readonly Image[] _bgsOrdenRanking = new Image[5];
        private readonly TextMeshProUGUI[] _txtsOrdenRanking = new TextMeshProUGUI[5];
        private Image _bgCabeceraTablaRanking;
        private readonly List<TextMeshProUGUI> _txtsCabeceraTablaRanking = new List<TextMeshProUGUI>();
        private ScrollRect _scrollRanking;
        private RectTransform _contenedorFilasRanking;
        private int _indiceJugadorEnRanking = -1;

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
                themeController.OnThemeApplied -= HandleThemeApplied;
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
            if (PresionoEscapeEsteFrame())
            {
                CerrarEstadisticas();
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto)
            {
                RefrescarPestanaActual();
                AplicarTemaVisual();
            }
        }

        private void ResolverReferencias()
        {
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (empresaJugador == null) empresaJugador = FindAnyObjectByType<EmpresaJugador>(FindObjectsInactive.Include);
            if (gotyManager == null) gotyManager = FindAnyObjectByType<GotyJuego>(FindObjectsInactive.Include);
            if (ventasMensualesManager == null) ventasMensualesManager = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);

            if (canvasDestino == null)
            {
                Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
                for (int i = 0; i < canvases.Length; i++)
                {
                    if (canvases[i] != null && canvases[i].isRootCanvas && canvases[i].gameObject.activeInHierarchy)
                    {
                        canvasDestino = canvases[i];
                        break;
                    }
                }
                if (canvasDestino == null && canvases.Length > 0) canvasDestino = canvases[0];
            }
        }

        // =====================================================================
        // API PÚBLICA: ABRIR / CERRAR
        // =====================================================================

        public void AbrirEstadisticas(TMP_FontAsset fuenteOpcional = null, PestanaEstadisticas pestanaInicial = PestanaEstadisticas.MiEstudio)
        {
            ResolverReferencias();
            if (fuenteOpcional != null) _fuenteUI = fuenteOpcional;
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }

            AsegurarSpriteTrofeo();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            // Pausar el tiempo del juego detrás de la pantalla completa
            if (!_estaAbierto)
            {
                if (timeControlManager != null && timeControlManager.CurrentSpeedState != TimeControlManager.TimeSpeedState.Paused)
                {
                    _velocidadPrevia = timeControlManager.CurrentSpeedState;
                    timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
                    _pausoReloj = true;
                }
                else
                {
                    _pausoReloj = false;
                }
            }

            _estaAbierto = true;
            _pestanaActual = pestanaInicial;
            _paginaPremiosActual = 0;

            RecalcularDatos();

            _panelRoot.SetActive(true);
            _panelRoot.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            CambiarPestana(_pestanaActual);
        }

        public void CerrarEstadisticas()
        {
            if (!_estaAbierto) return;
            _estaAbierto = false;

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_panelRoot != null)
            {
                _panelRoot.SetActive(false);
            }

            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }
        }

        // =====================================================================
        // CARGA DE DATOS Y CAMBIO DE PESTAÑAS
        // =====================================================================

        private void RecalcularDatos()
        {
            _resumenActual = EstadisticasEstudio.ConstruirResumenJugador(empresaJugador, gotyManager, ventasMensualesManager);
            FechaCalendario fecha = _resumenActual != null ? _resumenActual.fechaActual : new FechaCalendario(1, 1, 2000);
            _rankingActual = EstadisticasEstudio.ConstruirRankingIndustria(_resumenActual, fecha, _criterioRanking);

            if (_resumenActual != null)
            {
                _tituloHeaderText.text = $"ESTADÍSTICAS  •  {_resumenActual.nombreEmpresa.ToUpperInvariant()}";
                _subtituloHeaderText.text =
                    $"CEO: {_resumenActual.nombrePropietario}   •   Fundado: {_resumenActual.fechaFundacion.FormatearDDMMYYYY()}   •   Fecha actual: {_resumenActual.fechaActual.FormatearDDMMYYYY()}";
            }
        }

        private void CambiarPestana(PestanaEstadisticas nueva)
        {
            _pestanaActual = nueva;
            for (int i = 0; i < 3; i++)
            {
                if (_panelesTab[i] != null)
                {
                    _panelesTab[i].SetActive(i == (int)nueva);
                }
            }
            RefrescarPestanaActual();
            AplicarTemaVisual();
        }

        private void RefrescarPestanaActual()
        {
            if (!_uiConstruida || _resumenActual == null) return;

            switch (_pestanaActual)
            {
                case PestanaEstadisticas.MiEstudio:
                    RefrescarPestanaMiEstudio();
                    break;
                case PestanaEstadisticas.PremiosYTrofeos:
                    RefrescarPestanaPremios();
                    break;
                case PestanaEstadisticas.RankingIndustria:
                    RefrescarPestanaRanking();
                    break;
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DE LA UI A PANTALLA COMPLETA
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida || canvasDestino == null) return;

            _panelRoot = new GameObject("PantallaEstadisticasEstudioFull", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _panelRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_panelRoot.GetComponent<RectTransform>());
            _canvasGroup = _panelRoot.GetComponent<CanvasGroup>();
            _fondoPantallaImage = _panelRoot.GetComponent<Image>();
            _fondoPantallaImage.raycastTarget = true;

            // Franja superior de acento a lo ancho de toda la pantalla
            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(_panelRoot.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 5f);
            _franjaSuperiorImage = franja.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Contenedor vertical principal cubriendo toda la pantalla con márgenes elegantes
            GameObject mainLayout = new GameObject("LayoutPantallaCompleta", typeof(RectTransform), typeof(VerticalLayoutGroup));
            mainLayout.transform.SetParent(_panelRoot.transform, false);
            EstirarRect(mainLayout.GetComponent<RectTransform>(), 28f, 20f, 28f, 18f);
            VerticalLayoutGroup mainVlg = mainLayout.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 1. ENCABEZADO SUPERIOR
            GameObject headerBox = new GameObject("Encabezado", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerBox.transform.SetParent(mainLayout.transform, false);
            LayoutElement headerLe = headerBox.GetComponent<LayoutElement>();
            headerLe.minHeight = 86f;
            headerLe.preferredHeight = 86f;
            headerLe.flexibleHeight = 0f;
            _headerBgImage = headerBox.GetComponent<Image>();

            HorizontalLayoutGroup hHlg = headerBox.GetComponent<HorizontalLayoutGroup>();
            hHlg.padding = new RectOffset(20, 20, 10, 10);
            hHlg.spacing = 16f;
            hHlg.childAlignment = TextAnchor.MiddleLeft;
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;
            hHlg.childForceExpandWidth = false;
            hHlg.childForceExpandHeight = true;

            GameObject headerTextos = new GameObject("TextosHeader", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            headerTextos.transform.SetParent(headerBox.transform, false);
            headerTextos.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup htVlg = headerTextos.GetComponent<VerticalLayoutGroup>();
            htVlg.spacing = 2f;
            htVlg.childAlignment = TextAnchor.MiddleLeft;
            htVlg.childControlWidth = true;
            htVlg.childControlHeight = true;
            htVlg.childForceExpandHeight = false;

            _migasText = CrearTexto(headerTextos.transform, "Migas", "CENTRO DE ANALÍTICA, PREMIOS Y MERCADO GLOBAL", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement migLe = _migasText.gameObject.AddComponent<LayoutElement>();
            migLe.minHeight = 15f;
            migLe.preferredHeight = 15f;

            _tituloHeaderText = CrearTexto(headerTextos.transform, "Titulo", "ESTADÍSTICAS DEL ESTUDIO", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText.enableAutoSizing = true;
            _tituloHeaderText.fontSizeMin = 15f;
            _tituloHeaderText.fontSizeMax = 22f;
            LayoutElement titLe = _tituloHeaderText.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 28f;
            titLe.preferredHeight = 28f;

            _subtituloHeaderText = CrearTexto(headerTextos.transform, "Subtitulo", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left);
            LayoutElement subLe = _subtituloHeaderText.gameObject.AddComponent<LayoutElement>();
            subLe.minHeight = 17f;
            subLe.preferredHeight = 17f;

            CrearBoton(headerBox.transform, "BtnCerrarEstadisticas", "VOLVER AL JUEGO (ESC)", 12.5f, FontStyles.Bold,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);
            LayoutElement cerrarLe = _btnCerrar.gameObject.AddComponent<LayoutElement>();
            cerrarLe.preferredWidth = 210f;
            cerrarLe.minWidth = 180f;
            cerrarLe.preferredHeight = 42f;
            _btnCerrar.onClick.AddListener(CerrarEstadisticas);

            // 2. BARRA DE 3 PESTAÑAS PRINCIPALES
            GameObject tabBar = new GameObject("BarraPestanas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            tabBar.transform.SetParent(mainLayout.transform, false);
            LayoutElement tbLe = tabBar.GetComponent<LayoutElement>();
            tbLe.minHeight = 44f;
            tbLe.preferredHeight = 44f;
            tbLe.flexibleHeight = 0f;
            HorizontalLayoutGroup tbHlg = tabBar.GetComponent<HorizontalLayoutGroup>();
            tbHlg.spacing = 10f;
            tbHlg.childControlWidth = true;
            tbHlg.childControlHeight = true;
            tbHlg.childForceExpandWidth = true;
            tbHlg.childForceExpandHeight = true;

            string[] nombresTabs = { "1. MI ESTUDIO", "2. PREMIOS Y TROFEOS", "3. RANKING DE LA INDUSTRIA" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                CrearBoton(tabBar.transform, $"Tab_{i}", nombresTabs[i], 13f, FontStyles.Bold,
                    out _btnsTab[i], out _bgsTab[i], out _txtsTab[i]);
                _btnsTab[i].onClick.AddListener(() => CambiarPestana((PestanaEstadisticas)idx));
            }

            // 3. ÁREA DE CONTENIDO (FLEXIBLE FULL-SCREEN)
            GameObject bodyHost = new GameObject("ContenidoPestanas", typeof(RectTransform), typeof(LayoutElement));
            bodyHost.transform.SetParent(mainLayout.transform, false);
            LayoutElement bodyLe = bodyHost.GetComponent<LayoutElement>();
            bodyLe.flexibleHeight = 1f;
            bodyLe.minHeight = 420f;

            ConstruirPestana1MiEstudio(bodyHost.transform);
            ConstruirPestana2Premios(bodyHost.transform);
            ConstruirPestana3Ranking(bodyHost.transform);

            _panelRoot.SetActive(false);
            _uiConstruida = true;
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 1: MI ESTUDIO (KPIs + GRÁFICA FINANCIERA + CATÁLOGO DE JUEGOS)
        // ---------------------------------------------------------------------

        private void ConstruirPestana1MiEstudio(Transform parent)
        {
            GameObject tab = new GameObject("Tab1_MiEstudio", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tab.transform.SetParent(parent, false);
            EstirarRect(tab.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = tab.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            _panelesTab[0] = tab;

            // Fila de 5 KPIs principales
            GameObject kpiRow = new GameObject("FilaKPIs", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            kpiRow.transform.SetParent(tab.transform, false);
            LayoutElement kpiLe = kpiRow.GetComponent<LayoutElement>();
            kpiLe.minHeight = 104f;
            kpiLe.preferredHeight = 104f;
            kpiLe.flexibleHeight = 0f;
            HorizontalLayoutGroup kHlg = kpiRow.GetComponent<HorizontalLayoutGroup>();
            kHlg.spacing = 12f;
            kHlg.childControlWidth = true;
            kHlg.childControlHeight = true;
            kHlg.childForceExpandWidth = true;
            kHlg.childForceExpandHeight = true;

            string[] etiquetasKpi = { "DINERO ACTUAL", "FANS DEL ESTUDIO", "PREMIOS GOTY", "JUEGOS LANZADOS", "CALIDAD PROMEDIO" };
            for (int i = 0; i < 5; i++)
            {
                _tarjetasKpi[i] = CrearTarjetaKpi(kpiRow.transform, etiquetasKpi[i]);
            }

            // Fila inferior: Gráfica de Rendimiento Financiero (izq 58%) + Catálogo de tus Juegos (der 42%)
            GameObject splitRow = new GameObject("FilaGraficaYCatalogo", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            splitRow.transform.SetParent(tab.transform, false);
            LayoutElement spLe = splitRow.GetComponent<LayoutElement>();
            spLe.flexibleHeight = 1f;
            spLe.minHeight = 300f;
            HorizontalLayoutGroup spHlg = splitRow.GetComponent<HorizontalLayoutGroup>();
            spHlg.spacing = 14f;
            spHlg.childControlWidth = true;
            spHlg.childControlHeight = true;
            spHlg.childForceExpandWidth = false;
            spHlg.childForceExpandHeight = true;

            // --- Panel Izquierdo: Gráfica Financiera ---
            GameObject grafCard = new GameObject("PanelGraficaFinanciera", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            grafCard.transform.SetParent(splitRow.transform, false);
            LayoutElement gfLe = grafCard.GetComponent<LayoutElement>();
            gfLe.flexibleWidth = 1.38f;
            gfLe.minWidth = 360f;
            _bgPanelGrafica = grafCard.GetComponent<Image>();

            VerticalLayoutGroup gfVlg = grafCard.GetComponent<VerticalLayoutGroup>();
            gfVlg.padding = new RectOffset(18, 18, 14, 14);
            gfVlg.spacing = 8f;
            gfVlg.childControlWidth = true;
            gfVlg.childControlHeight = true;
            gfVlg.childForceExpandWidth = true;
            gfVlg.childForceExpandHeight = false;

            _tituloGraficaText = CrearTexto(grafCard.transform, "TituloGrafica", "RENDIMIENTO FINANCIERO DEL ESTUDIO (USD)", 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloGraficaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;
            _subtituloGraficaText = CrearTexto(grafCard.transform, "SubtituloGrafica", "Evolución mensual de tu capital disponible", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _subtituloGraficaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            // Contenedor de Eje Y + Área de trazado
            GameObject plotWrapper = new GameObject("PlotWrapper", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            plotWrapper.transform.SetParent(grafCard.transform, false);
            plotWrapper.GetComponent<LayoutElement>().flexibleHeight = 1f;
            HorizontalLayoutGroup pwHlg = plotWrapper.GetComponent<HorizontalLayoutGroup>();
            pwHlg.spacing = 8f;
            pwHlg.childControlWidth = true;
            pwHlg.childControlHeight = true;
            pwHlg.childForceExpandWidth = false;
            pwHlg.childForceExpandHeight = true;

            GameObject ejeYCol = new GameObject("EjeY", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            ejeYCol.transform.SetParent(plotWrapper.transform, false);
            LayoutElement eyLe = ejeYCol.GetComponent<LayoutElement>();
            eyLe.preferredWidth = 74f;
            eyLe.minWidth = 68f;
            VerticalLayoutGroup eyVlg = ejeYCol.GetComponent<VerticalLayoutGroup>();
            eyVlg.padding = new RectOffset(0, 0, 4, 24);
            eyVlg.childControlWidth = true;
            eyVlg.childControlHeight = true;
            eyVlg.childForceExpandWidth = true;
            eyVlg.childForceExpandHeight = true;

            _ejeYMaxText = CrearTexto(ejeYCol.transform, "YMax", "$100M", 10.5f, FontStyles.Bold, TextAlignmentOptions.TopRight);
            _ejeYMidText = CrearTexto(ejeYCol.transform, "YMid", "$50M", 10.5f, FontStyles.Normal, TextAlignmentOptions.MidlineRight);
            _ejeYMinText = CrearTexto(ejeYCol.transform, "YMin", "$0", 10.5f, FontStyles.Normal, TextAlignmentOptions.BottomRight);

            GameObject plotAreaObj = new GameObject("AreaPlot", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            plotAreaObj.transform.SetParent(plotWrapper.transform, false);
            plotAreaObj.GetComponent<LayoutElement>().flexibleWidth = 1f;
            _bgAreaPlotGrafica = plotAreaObj.GetComponent<Image>();
            _bgAreaPlotGrafica.raycastTarget = false;
            _areaPlotGrafica = plotAreaObj.GetComponent<RectTransform>();

            // --- Panel Derecho: Catálogo de Juegos Lanzados ---
            GameObject catCard = new GameObject("PanelCatalogoJuegos", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            catCard.transform.SetParent(splitRow.transform, false);
            LayoutElement ctLe = catCard.GetComponent<LayoutElement>();
            ctLe.flexibleWidth = 1f;
            ctLe.minWidth = 300f;
            _bgPanelCatalogo = catCard.GetComponent<Image>();

            VerticalLayoutGroup ctVlg = catCard.GetComponent<VerticalLayoutGroup>();
            ctVlg.padding = new RectOffset(16, 16, 14, 14);
            ctVlg.spacing = 8f;
            ctVlg.childControlWidth = true;
            ctVlg.childControlHeight = true;
            ctVlg.childForceExpandWidth = true;
            ctVlg.childForceExpandHeight = false;

            _tituloCatalogoText = CrearTexto(catCard.transform, "TituloCatalogo", "HISTORIAL DE TUS JUEGOS LANZADOS", 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloCatalogoText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            _textoCatalogoVacio = CrearTexto(catCard.transform, "CatalogoVacio", "Aún no has lanzado ningún videojuego.\n¡Crea tu primer título para ver su rendimiento aquí!", 12.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            _textoCatalogoVacio.textWrappingMode = TextWrappingModes.Normal;
            _textoCatalogoVacio.gameObject.AddComponent<LayoutElement>().preferredHeight = 60f;

            ScrollRect srCat = CrearScrollVertical(catCard.transform, "ScrollCatalogo", out _contenedorCatalogoJuegos);
            srCat.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        }

        private TarjetaKpiUI CrearTarjetaKpi(Transform parent, string etiqueta)
        {
            GameObject card = new GameObject($"KPI_{etiqueta}", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(parent, false);
            Image bg = card.GetComponent<Image>();
            bg.raycastTarget = false;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 3f);
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(card.transform, false);
            EstirarRect(body.GetComponent<RectTransform>(), 14f, 10f, 14f, 10f);
            VerticalLayoutGroup vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.MiddleLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblEtiq = CrearTexto(body.transform, "Etiqueta", etiqueta, 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblEtiq.gameObject.AddComponent<LayoutElement>().preferredHeight = 15f;

            TextMeshProUGUI lblVal = CrearTexto(body.transform, "Valor", "0", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblVal.enableAutoSizing = true;
            lblVal.fontSizeMin = 14f;
            lblVal.fontSizeMax = 23f;
            lblVal.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            TextMeshProUGUI lblDet = CrearTexto(body.transform, "Detalle", "", 11f, FontStyles.Normal, TextAlignmentOptions.Left);
            lblDet.enableAutoSizing = true;
            lblDet.fontSizeMin = 9f;
            lblDet.fontSizeMax = 11.5f;
            lblDet.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            return new TarjetaKpiUI
            {
                fondo = bg,
                franjaTop = stripImg,
                etiqueta = lblEtiq,
                valor = lblVal,
                detalle = lblDet
            };
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 2: PREMIOS Y TROFEOS (TARJETAS GRANDES + PAGINACIÓN < 1, 2... >)
        // ---------------------------------------------------------------------

        private void ConstruirPestana2Premios(Transform parent)
        {
            GameObject tab = new GameObject("Tab2_PremiosYTrofeos", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tab.transform.SetParent(parent, false);
            EstirarRect(tab.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = tab.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            _panelesTab[1] = tab;

            // Franja resumen de medallas
            GameObject resObj = new GameObject("ResumenMedallas", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            resObj.transform.SetParent(tab.transform, false);
            LayoutElement rLe = resObj.GetComponent<LayoutElement>();
            rLe.minHeight = 42f;
            rLe.preferredHeight = 42f;
            rLe.flexibleHeight = 0f;
            _bgResumenPremios = resObj.GetComponent<Image>();
            HorizontalLayoutGroup rHlg = resObj.GetComponent<HorizontalLayoutGroup>();
            rHlg.padding = new RectOffset(18, 18, 6, 6);
            rHlg.childAlignment = TextAnchor.MiddleLeft;
            rHlg.childControlWidth = true;
            rHlg.childControlHeight = true;
            rHlg.childForceExpandWidth = true;
            rHlg.childForceExpandHeight = true;
            _txtResumenPremios = CrearTexto(resObj.transform, "TxtResumenMedallas", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);

            // Contenedor central (Grid grande 3x2 o mensaje vacío)
            GameObject centroHost = new GameObject("CentroPremios", typeof(RectTransform), typeof(LayoutElement));
            centroHost.transform.SetParent(tab.transform, false);
            centroHost.GetComponent<LayoutElement>().flexibleHeight = 1f;

            // Estado vacío
            _panelSinPremiosObj = new GameObject("EstadoSinPremios", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            _panelSinPremiosObj.transform.SetParent(centroHost.transform, false);
            EstirarRect(_panelSinPremiosObj.GetComponent<RectTransform>(), 80f, 50f, 80f, 50f);
            _bgSinPremios = _panelSinPremiosObj.GetComponent<Image>();
            VerticalLayoutGroup vacVlg = _panelSinPremiosObj.GetComponent<VerticalLayoutGroup>();
            vacVlg.spacing = 10f;
            vacVlg.padding = new RectOffset(30, 30, 30, 30);
            vacVlg.childAlignment = TextAnchor.MiddleCenter;
            vacVlg.childControlWidth = true;
            vacVlg.childControlHeight = true;
            vacVlg.childForceExpandHeight = false;

            GameObject icoVacio = new GameObject("TrofeoVacio", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            icoVacio.transform.SetParent(_panelSinPremiosObj.transform, false);
            LayoutElement ivLe = icoVacio.GetComponent<LayoutElement>();
            ivLe.preferredWidth = 68f;
            ivLe.preferredHeight = 68f;
            Image ivImg = icoVacio.GetComponent<Image>();
            ivImg.sprite = _spriteTrofeo;
            ivImg.preserveAspect = true;
            ivImg.color = new Color(ColorOro.r, ColorOro.g, ColorOro.b, 0.45f);

            _txtSinPremiosTitulo = CrearTexto(_panelSinPremiosObj.transform, "TituloVacio", "TU VITRINA DE PREMIOS ESTÁ ESPERANDO SU PRIMER TROFEO", 17f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtSinPremiosTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            _txtSinPremiosDesc = CrearTexto(_panelSinPremiosObj.transform, "DescVacio", "Cada 10 de diciembre se celebran los Game Awards. Lanza juegos con gran calificación para entrar al Top 5 y ganar medallas de Bronce, Plata u Oro (GOTY).", 13f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtSinPremiosDesc.textWrappingMode = TextWrappingModes.Normal;
            _txtSinPremiosDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

            // Cuadrícula grande 3 columnas x 2 filas
            _contenedorGridPremios = new GameObject("CuadriculaPremios", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _contenedorGridPremios.transform.SetParent(centroHost.transform, false);
            EstirarRect(_contenedorGridPremios.GetComponent<RectTransform>());
            VerticalLayoutGroup gVlg = _contenedorGridPremios.GetComponent<VerticalLayoutGroup>();
            gVlg.spacing = 14f;
            gVlg.childControlWidth = true;
            gVlg.childControlHeight = true;
            gVlg.childForceExpandWidth = true;
            gVlg.childForceExpandHeight = true;

            for (int fila = 0; fila < 2; fila++)
            {
                GameObject row = new GameObject($"FilaPremios_{fila}", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                row.transform.SetParent(_contenedorGridPremios.transform, false);
                HorizontalLayoutGroup rowHlg = row.GetComponent<HorizontalLayoutGroup>();
                rowHlg.spacing = 14f;
                rowHlg.childControlWidth = true;
                rowHlg.childControlHeight = true;
                rowHlg.childForceExpandWidth = true;
                rowHlg.childForceExpandHeight = true;

                for (int col = 0; col < 3; col++)
                {
                    int slotIdx = (fila * 3) + col;
                    _slotsPremios[slotIdx] = CrearTarjetaPremioGrande(row.transform, slotIdx);
                }
            }

            // Barra inferior de paginación: [ < ANTERIOR ]   [ 1 ] [ 2 ] [ 3 ]   (Pág. 1 / 1)   [ SIGUIENTE > ]
            _barraPaginacionObj = new GameObject("BarraPaginacionPremios", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _barraPaginacionObj.transform.SetParent(tab.transform, false);
            LayoutElement pagLe = _barraPaginacionObj.GetComponent<LayoutElement>();
            pagLe.minHeight = 44f;
            pagLe.preferredHeight = 44f;
            pagLe.flexibleHeight = 0f;
            HorizontalLayoutGroup pagHlg = _barraPaginacionObj.GetComponent<HorizontalLayoutGroup>();
            pagHlg.spacing = 12f;
            pagHlg.childAlignment = TextAnchor.MiddleCenter;
            pagHlg.childControlWidth = true;
            pagHlg.childControlHeight = true;
            pagHlg.childForceExpandWidth = false;
            pagHlg.childForceExpandHeight = false;

            CrearBoton(_barraPaginacionObj.transform, "BtnPagAnterior", "<  ANTERIOR", 12.5f, FontStyles.Bold,
                out _btnPagAnterior, out _bgPagAnterior, out _txtPagAnterior);
            LayoutElement prevLe = _btnPagAnterior.gameObject.AddComponent<LayoutElement>();
            prevLe.preferredWidth = 138f;
            prevLe.preferredHeight = 36f;
            _btnPagAnterior.onClick.AddListener(() => CambiarPaginaPremios(-1));

            GameObject numsObj = new GameObject("NumerosPagina", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            numsObj.transform.SetParent(_barraPaginacionObj.transform, false);
            numsObj.GetComponent<LayoutElement>().preferredHeight = 36f;
            HorizontalLayoutGroup numsHlg = numsObj.GetComponent<HorizontalLayoutGroup>();
            numsHlg.spacing = 6f;
            numsHlg.childAlignment = TextAnchor.MiddleCenter;
            numsHlg.childControlWidth = true;
            numsHlg.childControlHeight = true;
            numsHlg.childForceExpandWidth = false;
            numsHlg.childForceExpandHeight = true;
            _contenedorNumerosPagina = numsObj.transform;

            _txtIndicadorPagina = CrearTexto(_barraPaginacionObj.transform, "IndicadorPagina", "Página 1 / 1", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            LayoutElement indLe = _txtIndicadorPagina.gameObject.AddComponent<LayoutElement>();
            indLe.preferredWidth = 110f;
            indLe.preferredHeight = 36f;

            CrearBoton(_barraPaginacionObj.transform, "BtnPagSiguiente", "SIGUIENTE  >", 12.5f, FontStyles.Bold,
                out _btnPagSiguiente, out _bgPagSiguiente, out _txtPagSiguiente);
            LayoutElement nextLe = _btnPagSiguiente.gameObject.AddComponent<LayoutElement>();
            nextLe.preferredWidth = 138f;
            nextLe.preferredHeight = 36f;
            _btnPagSiguiente.onClick.AddListener(() => CambiarPaginaPremios(1));
        }

        private TarjetaPremioUI CrearTarjetaPremioGrande(Transform parent, int idx)
        {
            GameObject card = new GameObject($"PremioCard_{idx}", typeof(RectTransform), typeof(Image), typeof(Outline));
            card.transform.SetParent(parent, false);
            Image bg = card.GetComponent<Image>();
            Outline outl = card.GetComponent<Outline>();
            outl.effectDistance = new Vector2(2f, -2f);

            GameObject franja = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform frRt = franja.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 1f);
            frRt.anchorMax = new Vector2(1f, 1f);
            frRt.pivot = new Vector2(0.5f, 1f);
            frRt.sizeDelta = new Vector2(0f, 5f);
            Image frImg = franja.GetComponent<Image>();
            frImg.raycastTarget = false;

            GameObject body = new GameObject("BodyPremio", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(card.transform, false);
            EstirarRect(body.GetComponent<RectTransform>(), 16f, 14f, 16f, 14f);
            VerticalLayoutGroup vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Fila superior: Trofeo grande + Año gigante + Nota
            GameObject topRow = new GameObject("FilaTopPremio", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(body.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 56f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 12f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = false;

            GameObject icoObj = new GameObject("IconoTrofeo", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            icoObj.transform.SetParent(topRow.transform, false);
            LayoutElement icoLe = icoObj.GetComponent<LayoutElement>();
            icoLe.preferredWidth = 52f;
            icoLe.preferredHeight = 52f;
            Image icoImg = icoObj.GetComponent<Image>();
            icoImg.sprite = _spriteTrofeo;
            icoImg.preserveAspect = true;
            icoImg.raycastTarget = false;

            TextMeshProUGUI txtAno = CrearTexto(topRow.transform, "AnoPremio", "2000", 30f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement anoLe = txtAno.gameObject.AddComponent<LayoutElement>();
            anoLe.flexibleWidth = 1f;
            anoLe.preferredHeight = 44f;

            TextMeshProUGUI txtNota = CrearTexto(topRow.transform, "NotaPremio", "95/100", 18f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement notaLe = txtNota.gameObject.AddComponent<LayoutElement>();
            notaLe.preferredWidth = 86f;
            notaLe.preferredHeight = 36f;

            // Pill de posición (1.º LUGAR — GOTY / 2.º LUGAR — PLATA...)
            GameObject pillObj = new GameObject("PillPosicion", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            pillObj.transform.SetParent(body.transform, false);
            pillObj.GetComponent<LayoutElement>().preferredHeight = 24f;
            Image pillBg = pillObj.GetComponent<Image>();
            pillBg.raycastTarget = false;
            TextMeshProUGUI pillTxt = CrearTexto(pillObj.transform, "TxtPosicion", "1.º LUGAR — GOTY", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(pillTxt.rectTransform, 6f, 0f, 6f, 0f);

            // Nombre del juego en grande
            TextMeshProUGUI txtJuego = CrearTexto(body.transform, "NombreJuego", "Juego", 18f, FontStyles.Bold, TextAlignmentOptions.Center);
            txtJuego.textWrappingMode = TextWrappingModes.Normal;
            txtJuego.overflowMode = TextOverflowModes.Ellipsis;
            txtJuego.enableAutoSizing = true;
            txtJuego.fontSizeMin = 13f;
            txtJuego.fontSizeMax = 18.5f;
            LayoutElement jLe = txtJuego.gameObject.AddComponent<LayoutElement>();
            jLe.flexibleHeight = 1f;
            jLe.minHeight = 36f;

            // Detalle inferior (plataforma y copias)
            TextMeshProUGUI txtDet = CrearTexto(body.transform, "DetallePremio", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            txtDet.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            return new TarjetaPremioUI
            {
                root = card,
                fondo = bg,
                franjaTop = frImg,
                borde = outl,
                iconoTrofeo = icoImg,
                textoAno = txtAno,
                bgPillPosicion = pillBg,
                textoPosicion = pillTxt,
                textoJuego = txtJuego,
                textoNota = txtNota,
                textoDetalle = txtDet
            };
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 3: RANKING DE LA INDUSTRIA (TU ESTUDIO + DESARROLLADORAS)
        // ---------------------------------------------------------------------

        private void ConstruirPestana3Ranking(Transform parent)
        {
            GameObject tab = new GameObject("Tab3_RankingIndustria", typeof(RectTransform), typeof(VerticalLayoutGroup));
            tab.transform.SetParent(parent, false);
            EstirarRect(tab.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = tab.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            _panelesTab[2] = tab;

            // Barra superior: Tu posición + Ordenar por + Ir a mi estudio
            GameObject topBar = new GameObject("BarraRankingTop", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topBar.transform.SetParent(tab.transform, false);
            LayoutElement tbLe = topBar.GetComponent<LayoutElement>();
            tbLe.minHeight = 46f;
            tbLe.preferredHeight = 46f;
            tbLe.flexibleHeight = 0f;
            _bgBarraRankingTop = topBar.GetComponent<Image>();

            HorizontalLayoutGroup topHlg = topBar.GetComponent<HorizontalLayoutGroup>();
            topHlg.padding = new RectOffset(16, 14, 6, 6);
            topHlg.spacing = 8f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            _txtMiPosicionRanking = CrearTexto(topBar.transform, "MiPosicion", "Tu posición: #1", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtMiPosicionRanking.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string[] etiquetasOrden = { "DINERO", "FANS", "PREMIOS", "JUEGOS", "NOTA" };
            for (int i = 0; i < 5; i++)
            {
                int idx = i;
                CrearBoton(topBar.transform, $"BtnOrden_{i}", etiquetasOrden[i], 11f, FontStyles.Bold,
                    out _btnsOrdenRanking[i], out _bgsOrdenRanking[i], out _txtsOrdenRanking[i]);
                _btnsOrdenRanking[i].gameObject.AddComponent<LayoutElement>().preferredWidth = 84f;
                _btnsOrdenRanking[i].onClick.AddListener(() => CambiarCriterioRanking((CriterioOrdenRanking)idx));
            }

            CrearBoton(topBar.transform, "BtnIrAMiEstudio", "VER MI PUESTO", 11f, FontStyles.Bold,
                out _btnIrAMiEstudio, out _bgBtnIrAMiEstudio, out _txtBtnIrAMiEstudio);
            _btnIrAMiEstudio.gameObject.AddComponent<LayoutElement>().preferredWidth = 122f;
            _btnIrAMiEstudio.onClick.AddListener(DesplazarRankingAMiEstudio);

            // Cabecera fija de columnas
            GameObject headerTbl = new GameObject("CabeceraTablaRanking", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerTbl.transform.SetParent(tab.transform, false);
            LayoutElement htLe = headerTbl.GetComponent<LayoutElement>();
            htLe.minHeight = 32f;
            htLe.preferredHeight = 32f;
            htLe.flexibleHeight = 0f;
            _bgCabeceraTablaRanking = headerTbl.GetComponent<Image>();

            HorizontalLayoutGroup htHlg = headerTbl.GetComponent<HorizontalLayoutGroup>();
            htHlg.padding = new RectOffset(16, 22, 4, 4);
            htHlg.spacing = 10f;
            htHlg.childAlignment = TextAnchor.MiddleLeft;
            htHlg.childControlWidth = true;
            htHlg.childControlHeight = true;
            htHlg.childForceExpandWidth = false;
            htHlg.childForceExpandHeight = true;

            _txtsCabeceraTablaRanking.Clear();
            AgregarColumnaTabla(headerTbl.transform, "#", 52f, false, TextAlignmentOptions.Center, true);
            AgregarColumnaTabla(headerTbl.transform, "DESARROLLADORA", 0f, true, TextAlignmentOptions.Left, true);
            AgregarColumnaTabla(headerTbl.transform, "DINERO / CAPITAL", 155f, false, TextAlignmentOptions.Right, true);
            AgregarColumnaTabla(headerTbl.transform, "FANS", 115f, false, TextAlignmentOptions.Right, true);
            AgregarColumnaTabla(headerTbl.transform, "JUEGOS", 80f, false, TextAlignmentOptions.Center, true);
            AgregarColumnaTabla(headerTbl.transform, "PREMIOS GOTY", 125f, false, TextAlignmentOptions.Center, true);
            AgregarColumnaTabla(headerTbl.transform, "NOTA MEDIA", 95f, false, TextAlignmentOptions.Center, true);

            // Lista con scroll vertical
            _scrollRanking = CrearScrollVertical(tab.transform, "ScrollRankingIndustria", out _contenedorFilasRanking);
            _scrollRanking.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        }

        private TextMeshProUGUI AgregarColumnaTabla(Transform parent, string texto, float anchoFijo, bool flexible, TextAlignmentOptions align, bool esCabecera)
        {
            TextMeshProUGUI tmp = CrearTexto(parent, $"Col_{texto}", texto, esCabecera ? 11f : 12.5f, esCabecera ? FontStyles.Bold : FontStyles.Normal, align);
            LayoutElement le = tmp.gameObject.AddComponent<LayoutElement>();
            if (flexible) le.flexibleWidth = 1f;
            else
            {
                le.preferredWidth = anchoFijo;
                le.minWidth = anchoFijo;
            }
            if (esCabecera) _txtsCabeceraTablaRanking.Add(tmp);
            return tmp;
        }

        // =====================================================================
        // REFRESCO DE CONTENIDO POR PESTAÑA
        // =====================================================================

        private void RefrescarPestanaMiEstudio()
        {
            var r = _resumenActual;
            if (r == null) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            // 1. KPIs
            string signoVar = r.variacionDineroDesdeInicioUSD >= 0 ? "+" : "";
            _tarjetasKpi[0].valor.text = EstadisticasEstudio.FormatearDineroCorto(r.dineroActualUSD);
            _tarjetasKpi[0].detalle.text = $"{signoVar}{EstadisticasEstudio.FormatearDineroCorto(r.variacionDineroDesdeInicioUSD)} desde fundación";

            _tarjetasKpi[1].valor.text = SistemaHype.FormatearFansCorto(r.fansTotales);
            _tarjetasKpi[1].detalle.text = $"{r.puntosInvestigacion} PTS • {r.contratosCumplidos} exclusivas cumplidas";

            int totalPodios = r.totalPremiosOro + r.totalPremiosPlata + r.totalPremiosBronce;
            _tarjetasKpi[2].valor.text = $"{totalPodios} Podios";
            _tarjetasKpi[2].detalle.text = $"Oro: {r.totalPremiosOro}  •  Plata: {r.totalPremiosPlata}  •  Bronce: {r.totalPremiosBronce}";

            _tarjetasKpi[3].valor.text = r.juegosLanzados.ToString();
            _tarjetasKpi[3].detalle.text = $"{SistemaHype.FormatearFansCorto(r.copiasTotalesVendidas)} copias vendidas";

            _tarjetasKpi[4].valor.text = r.juegosLanzados > 0 ? $"{r.notaPromedio:0.0} / 100" : "—";
            _tarjetasKpi[4].detalle.text = r.mejorNota > 0 ? $"Mejor: {r.nombreMejorJuego} ({r.mejorNota})" : "Sin títulos evaluados";

            // 2. Gráfica de rendimiento financiero
            _subtituloGraficaText.text = $"Balance actual: ${r.dineroActualUSD:N0} USD   •   Ingresos por ventas: {EstadisticasEstudio.FormatearDineroCorto(r.ingresosTotalesUSD)}   •   {r.curvaFinanciera.Count} registros";
            RedibujarGraficaFinanciera(r.curvaFinanciera, p);

            // 3. Catálogo de juegos lanzados
            LimpiarHijos(_contenedorCatalogoJuegos);
            bool tieneJuegos = r.juegosLanzadosLista != null && r.juegosLanzadosLista.Count > 0;
            _textoCatalogoVacio.gameObject.SetActive(!tieneJuegos);

            if (tieneJuegos)
            {
                for (int i = 0; i < r.juegosLanzadosLista.Count; i++)
                {
                    var j = r.juegosLanzadosLista[i];
                    CrearFilaJuegoCatalogo(_contenedorCatalogoJuegos, j, p);
                }
            }
        }

        private void RedibujarGraficaFinanciera(List<PuntoHistorialFinanciero> puntos, GameCreationModalPalette p)
        {
            if (_areaPlotGrafica == null) return;
            LimpiarHijos(_areaPlotGrafica);

            if (puntos == null || puntos.Count == 0) return;

            // Tomar hasta los últimos 18 puntos para que se vea limpio y legible
            int maxPuntos = 18;
            int inicio = Math.Max(0, puntos.Count - maxPuntos);
            int count = puntos.Count - inicio;

            long minVal = long.MaxValue;
            long maxVal = long.MinValue;
            for (int i = inicio; i < puntos.Count; i++)
            {
                long v = puntos[i].dineroUSD;
                if (v < minVal) minVal = v;
                if (v > maxVal) maxVal = v;
            }
            if (minVal > 0L) minVal = Math.Min(minVal, (long)(maxVal * 0.65d));
            if (maxVal <= minVal) maxVal = minVal + 10_000_000L;
            long rango = Math.Max(1L, maxVal - minVal);

            _ejeYMaxText.text = EstadisticasEstudio.FormatearDineroCorto(maxVal);
            _ejeYMidText.text = EstadisticasEstudio.FormatearDineroCorto(minVal + (rango / 2L));
            _ejeYMinText.text = EstadisticasEstudio.FormatearDineroCorto(minVal);

            // Líneas horizontales guía (25%, 50%, 75%)
            Color gridCol = new Color(1f, 1f, 1f, p.isCoffeeCreamTheme ? 0.14f : 0.08f);
            for (int g = 1; g <= 3; g++)
            {
                GameObject line = new GameObject($"Grid_{g}", typeof(RectTransform), typeof(Image));
                line.transform.SetParent(_areaPlotGrafica, false);
                RectTransform lRt = line.GetComponent<RectTransform>();
                float yNorm = Mathf.Lerp(0.14f, 0.94f, g / 4f);
                lRt.anchorMin = new Vector2(0.02f, yNorm);
                lRt.anchorMax = new Vector2(0.98f, yNorm);
                lRt.sizeDelta = new Vector2(0f, 1f);
                Image lImg = line.GetComponent<Image>();
                lImg.color = gridCol;
                lImg.raycastTarget = false;
            }

            // Barras de evolución financiera + etiquetas de fecha en eje X
            float anchoSlot = 0.94f / Math.Max(1, count);
            float margenBar = Math.Min(0.012f, anchoSlot * 0.18f);
            int pasoEtiqueta = count <= 8 ? 1 : (count <= 14 ? 2 : 3);

            for (int i = 0; i < count; i++)
            {
                PuntoHistorialFinanciero pt = puntos[inicio + i];
                float tNorm = Mathf.Clamp01((float)((pt.dineroUSD - minVal) / (double)rango));
                float yTop = Mathf.Lerp(0.16f, 0.92f, Mathf.Max(0.06f, tNorm));
                float xMin = 0.03f + (i * anchoSlot) + margenBar;
                float xMax = 0.03f + ((i + 1) * anchoSlot) - margenBar;

                bool subio = i == 0 || pt.dineroUSD >= puntos[inicio + i - 1].dineroUSD;
                Color colBarra = (i == count - 1)
                    ? p.topAccentStripColor
                    : (subio ? new Color(ColorVerdePos.r, ColorVerdePos.g, ColorVerdePos.b, 0.85f)
                             : new Color(ColorRojoNeg.r, ColorRojoNeg.g, ColorRojoNeg.b, 0.78f));

                GameObject bar = new GameObject($"Bar_{i}", typeof(RectTransform), typeof(Image));
                bar.transform.SetParent(_areaPlotGrafica, false);
                RectTransform bRt = bar.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(xMin, 0.14f);
                bRt.anchorMax = new Vector2(xMax, yTop);
                bRt.offsetMin = Vector2.zero;
                bRt.offsetMax = Vector2.zero;
                Image bImg = bar.GetComponent<Image>();
                bImg.color = colBarra;
                bImg.raycastTarget = false;

                // Etiqueta de fecha debajo
                if (i % pasoEtiqueta == 0 || i == count - 1)
                {
                    TextMeshProUGUI lblX = CrearTexto(_areaPlotGrafica, $"LblX_{i}", pt.EtiquetaCorta, 9.5f, FontStyles.Normal, TextAlignmentOptions.Center);
                    lblX.color = p.cardUnlockedDescText;
                    RectTransform xRt = lblX.rectTransform;
                    xRt.anchorMin = new Vector2(xMin - 0.02f, 0.01f);
                    xRt.anchorMax = new Vector2(xMax + 0.02f, 0.13f);
                    xRt.offsetMin = Vector2.zero;
                    xRt.offsetMax = Vector2.zero;
                }
            }
        }

        private void CrearFilaJuegoCatalogo(Transform parent, VideoJuegos.DatosProyectoVideojuego j, GameCreationModalPalette p)
        {
            GameObject row = new GameObject($"Juego_{j.nombreVideojuego}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement le = row.GetComponent<LayoutElement>();
            le.minHeight = 52f;
            le.preferredHeight = 52f;
            row.GetComponent<Image>().color = p.cardLockedBg;

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(12, 12, 6, 6);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            int nota = Mathf.Clamp(Mathf.RoundToInt(j.calificacionFinal), 0, 100);
            GameObject notaBox = new GameObject("NotaBox", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            notaBox.transform.SetParent(row.transform, false);
            notaBox.GetComponent<LayoutElement>().preferredWidth = 42f;
            notaBox.GetComponent<Image>().color = ObtenerColorNota(nota);
            TextMeshProUGUI notaTxt = CrearTexto(notaBox.transform, "Nota", nota > 0 ? nota.ToString() : "—", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            notaTxt.color = Color.white;
            EstirarRect(notaTxt.rectTransform);

            GameObject mid = new GameObject("InfoJuego", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            mid.transform.SetParent(row.transform, false);
            mid.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup mv = mid.GetComponent<VerticalLayoutGroup>();
            mv.spacing = 1f;
            mv.childControlWidth = true;
            mv.childControlHeight = true;

            TextMeshProUGUI tit = CrearTexto(mid.transform, "Nombre", string.IsNullOrWhiteSpace(j.nombreVideojuego) ? "Sin título" : j.nombreVideojuego, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            tit.color = p.cardUnlockedTitleText;
            TextMeshProUGUI sub = CrearTexto(mid.transform, "Sub", $"{j.anoLanzamiento} • {j.nombreGenero} • {j.siglaEscalaProduccion}", 10.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            sub.color = p.cardUnlockedDescText;

            GameObject der = new GameObject("VentasJuego", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            der.transform.SetParent(row.transform, false);
            der.GetComponent<LayoutElement>().preferredWidth = 106f;
            VerticalLayoutGroup dv = der.GetComponent<VerticalLayoutGroup>();
            dv.spacing = 1f;
            dv.childControlWidth = true;
            dv.childControlHeight = true;

            TextMeshProUGUI ing = CrearTexto(der.transform, "Ingresos", EstadisticasEstudio.FormatearDineroCorto((long)Math.Round(j.ingresosAcumuladosUSD)), 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ing.color = p.topAccentStripColor;
            TextMeshProUGUI cop = CrearTexto(der.transform, "Copias", $"{SistemaHype.FormatearFansCorto(j.unidadesVendidas)} copias", 10.5f, FontStyles.Normal, TextAlignmentOptions.Right);
            cop.color = p.cardUnlockedDescText;
        }

        // ---------------------------------------------------------------------
        // REFRESCO PESTAÑA 2: PREMIOS Y TROFEOS CON PAGINACIÓN
        // ---------------------------------------------------------------------

        private void RefrescarPestanaPremios()
        {
            var r = _resumenActual;
            if (r == null) return;

            int total = r.premiosOrdenados.Count;
            _txtResumenPremios.text =
                $"VITRINA DEL ESTUDIO   •   Oro (GOTY): {r.totalPremiosOro}   •   Plata (2.º): {r.totalPremiosPlata}   •   Bronce (3.º): {r.totalPremiosBronce}   •   Total Top 5: {total}";

            bool hayPremios = total > 0;
            _panelSinPremiosObj.SetActive(!hayPremios);
            _contenedorGridPremios.SetActive(hayPremios);
            _barraPaginacionObj.SetActive(hayPremios);
            if (!hayPremios) return;

            int totalPaginas = Mathf.Max(1, Mathf.CeilToInt(total / (float)PremiosPorPagina));
            _paginaPremiosActual = Mathf.Clamp(_paginaPremiosActual, 0, totalPaginas - 1);

            int inicio = _paginaPremiosActual * PremiosPorPagina;
            for (int i = 0; i < PremiosPorPagina; i++)
            {
                TarjetaPremioUI slot = _slotsPremios[i];
                int idxReal = inicio + i;
                if (idxReal < total)
                {
                    RegistroGoty reg = r.premiosOrdenados[idxReal];
                    slot.root.SetActive(true);
                    slot.posicionObtenida = reg.posicionObtenida;
                    slot.textoAno.text = reg.ano.ToString();
                    slot.textoJuego.text = string.IsNullOrWhiteSpace(reg.nombreJuego) ? "Juego del Estudio" : reg.nombreJuego;
                    slot.textoNota.text = $"{reg.notaGeneral}/100";
                    slot.textoPosicion.text = FormatearEtiquetaPosicionPremio(reg.posicionObtenida);

                    string plat = string.IsNullOrWhiteSpace(reg.plataformaPrincipal) ? "Multiplataforma" : reg.plataformaPrincipal;
                    slot.textoDetalle.text = $"{plat}  •  {SistemaHype.FormatearFansCorto(reg.copiasVendidas)} copias";

                    Color colMedalla = ObtenerColorMedalla(reg.posicionObtenida);
                    slot.franjaTop.color = colMedalla;
                    slot.iconoTrofeo.color = colMedalla;
                    slot.textoAno.color = colMedalla;
                    slot.bgPillPosicion.color = colMedalla;
                    slot.textoPosicion.color = new Color(0.08f, 0.09f, 0.12f, 1f);
                    slot.borde.enabled = reg.posicionObtenida <= 3;
                    slot.borde.effectColor = new Color(colMedalla.r, colMedalla.g, colMedalla.b, 0.72f);
                }
                else
                {
                    // Mantener espacio visual limpio ocultando tarjetas sobrantes en la última página
                    slot.root.SetActive(false);
                }
            }

            // Reconstruir botones numéricos 1, 2, 3... junto a las flechas < y >
            _btnPagAnterior.interactable = _paginaPremiosActual > 0;
            _btnPagSiguiente.interactable = _paginaPremiosActual < totalPaginas - 1;
            _txtIndicadorPagina.text = $"Página {_paginaPremiosActual + 1} / {totalPaginas}";

            LimpiarHijos(_contenedorNumerosPagina);
            _botonesNumeroPagina.Clear();

            int maxBotonesVisibles = 7;
            int rangoInicio = Mathf.Max(0, _paginaPremiosActual - 3);
            int rangoFin = Mathf.Min(totalPaginas - 1, rangoInicio + maxBotonesVisibles - 1);
            rangoInicio = Mathf.Max(0, rangoFin - maxBotonesVisibles + 1);

            for (int pag = rangoInicio; pag <= rangoFin; pag++)
            {
                int pagCap = pag;
                CrearBoton(_contenedorNumerosPagina, $"Pag_{pag + 1}", (pag + 1).ToString(), 12.5f, FontStyles.Bold,
                    out Button bPag, out Image bgPag, out TextMeshProUGUI txtPag);
                LayoutElement bLe = bPag.gameObject.AddComponent<LayoutElement>();
                bLe.preferredWidth = 36f;
                bLe.minWidth = 36f;
                bPag.onClick.AddListener(() =>
                {
                    _paginaPremiosActual = pagCap;
                    RefrescarPestanaPremios();
                    AplicarTemaVisual();
                });
                _botonesNumeroPagina.Add((bPag, bgPag, txtPag, pag));
            }
        }

        private void CambiarPaginaPremios(int delta)
        {
            if (_resumenActual == null) return;
            int totalPaginas = Mathf.Max(1, Mathf.CeilToInt(_resumenActual.premiosOrdenados.Count / (float)PremiosPorPagina));
            _paginaPremiosActual = Mathf.Clamp(_paginaPremiosActual + delta, 0, totalPaginas - 1);
            RefrescarPestanaPremios();
            AplicarTemaVisual();
        }

        // ---------------------------------------------------------------------
        // REFRESCO PESTAÑA 3: RANKING DE LA INDUSTRIA
        // ---------------------------------------------------------------------

        private void CambiarCriterioRanking(CriterioOrdenRanking nuevo)
        {
            _criterioRanking = nuevo;
            FechaCalendario fecha = _resumenActual != null ? _resumenActual.fechaActual : new FechaCalendario(1, 1, 2000);
            _rankingActual = EstadisticasEstudio.ConstruirRankingIndustria(_resumenActual, fecha, _criterioRanking);
            RefrescarPestanaRanking();
            AplicarTemaVisual();
        }

        private void RefrescarPestanaRanking()
        {
            if (_contenedorFilasRanking == null || _rankingActual == null) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            LimpiarHijos(_contenedorFilasRanking);
            _indiceJugadorEnRanking = -1;

            int posJugador = 0;
            for (int i = 0; i < _rankingActual.Count; i++)
            {
                EntradaRankingDesarrolladora e = _rankingActual[i];
                if (e.esJugador)
                {
                    posJugador = e.posicion;
                    _indiceJugadorEnRanking = i;
                }
                CrearFilaRankingIndustria(_contenedorFilasRanking, e, i, p);
            }

            int anoActual = _resumenActual != null ? _resumenActual.fechaActual.ano : 2000;
            string criterioTxt = _criterioRanking switch
            {
                CriterioOrdenRanking.Fans => "Fans",
                CriterioOrdenRanking.PremiosGoty => "Premios GOTY",
                CriterioOrdenRanking.Juegos => "Juegos Lanzados",
                CriterioOrdenRanking.NotaPromedio => "Nota Media",
                _ => "Dinero / Capital"
            };
            _txtMiPosicionRanking.text = posJugador > 0
                ? $"Tu puesto: #{posJugador} de {_rankingActual.Count} estudios activos ({anoActual})   •   Orden: {criterioTxt}"
                : $"Ranking global ({_rankingActual.Count} estudios activos en {anoActual})";

            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorFilasRanking);
        }

        private void CrearFilaRankingIndustria(Transform parent, EntradaRankingDesarrolladora e, int idx, GameCreationModalPalette p)
        {
            GameObject row = new GameObject($"Rank_{e.posicion}_{e.nombreEmpresa}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement le = row.GetComponent<LayoutElement>();
            le.minHeight = e.esJugador ? 48f : 42f;
            le.preferredHeight = e.esJugador ? 48f : 42f;

            Image bg = row.GetComponent<Image>();
            if (e.esJugador)
            {
                // Fondo sólido sutilmente tintado (SIN Outline sobre alpha) + franja lateral izquierda para máxima legibilidad
                Color fondoDestacado = Color.Lerp(p.cardUnlockedBg, p.topAccentStripColor, p.isCoffeeCreamTheme ? 0.14f : 0.20f);
                fondoDestacado.a = 1f;
                bg.color = fondoDestacado;

                GameObject franjaIzq = new GameObject("FranjaJugador", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                franjaIzq.transform.SetParent(row.transform, false);
                LayoutElement fiLe = franjaIzq.GetComponent<LayoutElement>();
                fiLe.preferredWidth = 5f;
                fiLe.minWidth = 5f;
                fiLe.ignoreLayout = true;
                RectTransform fiRt = franjaIzq.GetComponent<RectTransform>();
                fiRt.anchorMin = new Vector2(0f, 0f);
                fiRt.anchorMax = new Vector2(0f, 1f);
                fiRt.pivot = new Vector2(0f, 0.5f);
                fiRt.sizeDelta = new Vector2(5f, 0f);
                fiRt.anchoredPosition = Vector2.zero;
                Image fiImg = franjaIzq.GetComponent<Image>();
                fiImg.color = p.topAccentStripColor;
                fiImg.raycastTarget = false;
            }
            else
            {
                bg.color = (idx % 2 == 0) ? p.cardUnlockedBg : p.cardLockedBg;
            }

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 4, 4);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            Color colorOroLegible = p.moneyGoldAccentColor;
            Color colorDineroLegible = p.isCoffeeCreamTheme ? new Color32(15, 118, 70, 255) : ColorVerdePos;
            string hexSecundario = ColorUtility.ToHtmlStringRGB(p.cardUnlockedDescText);

            // Posición
            TextMeshProUGUI colPos = AgregarColumnaTabla(row.transform, $"#{e.posicion}", 52f, false, TextAlignmentOptions.Center, false);
            colPos.fontStyle = FontStyles.Bold;
            colPos.color = e.posicion == 1
                ? colorOroLegible
                : (e.posicion == 2 ? (p.isCoffeeCreamTheme ? new Color32(71, 85, 105, 255) : ColorPlata)
                    : (e.posicion == 3 ? ColorBronce : (e.esJugador ? p.topAccentStripColor : p.cardUnlockedDescText)));

            // Nombre + País / CEO
            string etiquetaEstudio = e.esJugador
                ? $"★  {e.nombreEmpresa}  <size=10><color=#{ColorUtility.ToHtmlStringRGB(p.topAccentStripColor)}>(TU ESTUDIO)</color></size>"
                : $"{e.nombreEmpresa}  <size=10><color=#{hexSecundario}>• {e.pais} ({e.anoFundacion})</color></size>";
            TextMeshProUGUI colNom = AgregarColumnaTabla(row.transform, etiquetaEstudio, 0f, true, TextAlignmentOptions.Left, false);
            colNom.fontStyle = e.esJugador ? FontStyles.Bold : FontStyles.Normal;
            colNom.color = p.cardUnlockedTitleText;

            // Dinero
            TextMeshProUGUI colDin = AgregarColumnaTabla(row.transform, EstadisticasEstudio.FormatearDineroCorto(e.dineroEstimadoUSD), 155f, false, TextAlignmentOptions.Right, false);
            colDin.fontStyle = FontStyles.Bold;
            colDin.color = e.esJugador ? colorOroLegible : colorDineroLegible;

            // Fans
            TextMeshProUGUI colFans = AgregarColumnaTabla(row.transform, SistemaHype.FormatearFansCorto(e.fansEstimados), 115f, false, TextAlignmentOptions.Right, false);
            colFans.color = p.cardUnlockedTitleText;

            // Juegos
            TextMeshProUGUI colJue = AgregarColumnaTabla(row.transform, e.juegosLanzados.ToString(), 80f, false, TextAlignmentOptions.Center, false);
            colJue.color = p.cardUnlockedTitleText;

            // Premios GOTY
            string premiosTxt = e.premiosGotyOro > 0
                ? $"{e.premiosGotyOro} GOTY ({e.podiosTop3} Pod.)"
                : (e.podiosTop3 > 0 ? $"{e.podiosTop3} Podios" : "—");
            TextMeshProUGUI colPre = AgregarColumnaTabla(row.transform, premiosTxt, 125f, false, TextAlignmentOptions.Center, false);
            colPre.color = e.premiosGotyOro > 0 ? colorOroLegible : p.cardUnlockedDescText;

            // Nota media
            string notaTxt = e.notaPromedio > 0f ? $"{e.notaPromedio:0.0}" : "—";
            TextMeshProUGUI colNota = AgregarColumnaTabla(row.transform, notaTxt, 95f, false, TextAlignmentOptions.Center, false);
            colNota.fontStyle = FontStyles.Bold;
            colNota.color = e.notaPromedio > 0f ? ObtenerColorNota(Mathf.RoundToInt(e.notaPromedio)) : p.cardUnlockedDescText;
        }

        private void DesplazarRankingAMiEstudio()
        {
            if (_scrollRanking == null || _rankingActual == null || _rankingActual.Count <= 1 || _indiceJugadorEnRanking < 0) return;
            float norm = 1f - (_indiceJugadorEnRanking / (float)(_rankingActual.Count - 1));
            _scrollRanking.verticalNormalizedPosition = Mathf.Clamp01(norm);
        }

        // =====================================================================
        // TEMA VISUAL (MenuThemeController)
        // =====================================================================

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            Color fondoBase = theme != null ? theme.primary60Background : new Color32(10, 15, 26, 255);
            _fondoPantallaImage.color = new Color(fondoBase.r, fondoBase.g, fondoBase.b, 0.99f);
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _headerBgImage.color = p.modalPanelBackground;

            _migasText.color = p.topAccentStripColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            for (int i = 0; i < 3; i++)
            {
                bool activa = i == (int)_pestanaActual;
                EstiloBoton(_btnsTab[i], _bgsTab[i], _txtsTab[i],
                    activa ? p.paginationActiveBg : p.paginationInactiveBg,
                    activa ? p.paginationActiveHover : p.paginationInactiveHover,
                    p.cardUnlockedPressedBg,
                    activa ? p.paginationActiveText : p.paginationInactiveText);
            }

            // Pestaña 1
            for (int i = 0; i < _tarjetasKpi.Length; i++)
            {
                if (_tarjetasKpi[i] == null) continue;
                _tarjetasKpi[i].fondo.color = p.modalPanelBackground;
                _tarjetasKpi[i].franjaTop.color = (i == 0 || i == 2) ? p.moneyGoldAccentColor : p.topAccentStripColor;
                _tarjetasKpi[i].etiqueta.color = p.cardUnlockedDescText;
                _tarjetasKpi[i].valor.color = i == 0 ? p.moneyGoldAccentColor : p.cardUnlockedTitleText;
                _tarjetasKpi[i].detalle.color = p.cardUnlockedDescText;
            }
            if (_bgPanelGrafica != null) _bgPanelGrafica.color = p.modalPanelBackground;
            if (_tituloGraficaText != null) _tituloGraficaText.color = p.cardUnlockedTitleText;
            if (_subtituloGraficaText != null) _subtituloGraficaText.color = p.cardUnlockedDescText;
            if (_ejeYMaxText != null) _ejeYMaxText.color = p.topAccentStripColor;
            if (_ejeYMidText != null) _ejeYMidText.color = p.cardUnlockedDescText;
            if (_ejeYMinText != null) _ejeYMinText.color = p.cardUnlockedDescText;
            if (_bgAreaPlotGrafica != null) _bgAreaPlotGrafica.color = p.cardLockedBg;
            if (_bgPanelCatalogo != null) _bgPanelCatalogo.color = p.modalPanelBackground;
            if (_tituloCatalogoText != null) _tituloCatalogoText.color = p.cardUnlockedTitleText;
            if (_textoCatalogoVacio != null) _textoCatalogoVacio.color = p.cardUnlockedDescText;

            // Pestaña 2
            if (_bgResumenPremios != null) _bgResumenPremios.color = p.modalPanelBackground;
            if (_txtResumenPremios != null) _txtResumenPremios.color = p.topAccentStripColor;
            if (_bgSinPremios != null) _bgSinPremios.color = p.modalPanelBackground;
            if (_txtSinPremiosTitulo != null) _txtSinPremiosTitulo.color = p.cardUnlockedTitleText;
            if (_txtSinPremiosDesc != null) _txtSinPremiosDesc.color = p.cardUnlockedDescText;

            for (int i = 0; i < _slotsPremios.Length; i++)
            {
                if (_slotsPremios[i] == null) continue;
                _slotsPremios[i].fondo.color = p.modalPanelBackground;
                _slotsPremios[i].textoJuego.color = p.cardUnlockedTitleText;
                _slotsPremios[i].textoNota.color = p.cardUnlockedTitleText;
                _slotsPremios[i].textoDetalle.color = p.cardUnlockedDescText;
            }

            EstiloBoton(_btnPagAnterior, _bgPagAnterior, _txtPagAnterior, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            EstiloBoton(_btnPagSiguiente, _bgPagSiguiente, _txtPagSiguiente, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            if (_txtIndicadorPagina != null) _txtIndicadorPagina.color = p.cardUnlockedDescText;
            for (int i = 0; i < _botonesNumeroPagina.Count; i++)
            {
                var item = _botonesNumeroPagina[i];
                bool actual = item.pagina == _paginaPremiosActual;
                EstiloBoton(item.btn, item.bg, item.txt,
                    actual ? p.paginationActiveBg : p.paginationInactiveBg,
                    actual ? p.paginationActiveHover : p.paginationInactiveHover,
                    p.cardUnlockedPressedBg,
                    actual ? p.paginationActiveText : p.paginationInactiveText);
            }

            // Pestaña 3
            if (_bgBarraRankingTop != null) _bgBarraRankingTop.color = p.modalPanelBackground;
            if (_txtMiPosicionRanking != null) _txtMiPosicionRanking.color = p.topAccentStripColor;
            EstiloBoton(_btnIrAMiEstudio, _bgBtnIrAMiEstudio, _txtBtnIrAMiEstudio, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
            for (int i = 0; i < 5; i++)
            {
                bool activo = i == (int)_criterioRanking;
                EstiloBoton(_btnsOrdenRanking[i], _bgsOrdenRanking[i], _txtsOrdenRanking[i],
                    activo ? p.paginationActiveBg : p.footerBackBtnBg,
                    activo ? p.paginationActiveHover : p.footerBackBtnHover,
                    p.cardUnlockedPressedBg,
                    activo ? p.paginationActiveText : p.footerBackBtnText);
            }
            if (_bgCabeceraTablaRanking != null) _bgCabeceraTablaRanking.color = p.cardLockedBg;
            for (int i = 0; i < _txtsCabeceraTablaRanking.Count; i++)
            {
                _txtsCabeceraTablaRanking[i].color = p.cardUnlockedDescText;
            }
        }

        // =====================================================================
        // HELPERS UI Y PROCEDURALES
        // =====================================================================

        private ScrollRect CrearScrollVertical(Transform parent, string nombre, out RectTransform contentRt)
        {
            GameObject scrollObj = new GameObject(nombre, typeof(RectTransform), typeof(ScrollRect));
            scrollObj.transform.SetParent(parent, false);
            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 36f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>());
            viewport.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(0, 4, 2, 8);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = contentRt;
            return sr;
        }

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Label", texto, size, style, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 6f, 0f, 6f, 0f);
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

        private static void EstirarRect(RectTransform rt, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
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

        private static void LimpiarHijos(Transform t)
        {
            if (t == null) return;
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                Destroy(t.GetChild(i).gameObject);
            }
        }

        private static Color ObtenerColorMedalla(int pos) => pos switch
        {
            1 => ColorOro,
            2 => ColorPlata,
            3 => ColorBronce,
            _ => ColorFinalista
        };

        private static Color ObtenerColorNota(int nota)
        {
            if (nota >= 85) return ColorVerdePos;
            if (nota >= 70) return new Color(0.95f, 0.72f, 0.14f, 1f);
            return ColorRojoNeg;
        }

        private static string FormatearEtiquetaPosicionPremio(int pos) => pos switch
        {
            1 => "1.º LUGAR  —  JUEGO DEL AÑO (GOTY)",
            2 => "2.º LUGAR  —  MEDALLA DE PLATA",
            3 => "3.º LUGAR  —  MEDALLA DE BRONCE",
            4 => "4.º LUGAR  —  FINALISTA TOP 5",
            _ => "5.º LUGAR  —  FINALISTA TOP 5"
        };

        private static bool PresionoEscapeEsteFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) return true;
#endif
            return Input.GetKeyDown(KeyCode.Escape);
        }

        private static void AsegurarSpriteTrofeo()
        {
            if (_spriteTrofeo != null) return;
            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color[] pix = new Color[s * s];

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float nx = (x - 31.5f) / 31.5f;
                    float ny = (y - 31.5f) / 31.5f;
                    bool dentro = false;

                    // Copa superior
                    if (ny >= -0.05f && ny <= 0.78f)
                    {
                        float anchoCopa = Mathf.Lerp(0.24f, 0.54f, Mathf.Clamp01((ny + 0.05f) / 0.83f));
                        if (Mathf.Abs(nx) <= anchoCopa) dentro = true;
                    }
                    // Asas laterales
                    if (ny >= 0.20f && ny <= 0.66f)
                    {
                        float distAsa = Mathf.Abs(Mathf.Abs(nx) - 0.56f);
                        float dy = Mathf.Abs(ny - 0.43f);
                        if (distAsa <= 0.10f && dy <= 0.22f && (Mathf.Abs(nx) >= 0.46f)) dentro = true;
                    }
                    // Tallo central
                    if (ny >= -0.52f && ny < -0.05f && Mathf.Abs(nx) <= 0.11f) dentro = true;
                    // Pedestal / base
                    if (ny >= -0.78f && ny < -0.52f)
                    {
                        float anchoBase = Mathf.Lerp(0.46f, 0.26f, Mathf.Clamp01((ny + 0.78f) / 0.26f));
                        if (Mathf.Abs(nx) <= anchoBase) dentro = true;
                    }

                    if (dentro)
                    {
                        float brillo = Mathf.Clamp01(0.84f + (nx * -0.18f) + (ny * 0.12f));
                        pix[(y * s) + x] = new Color(brillo, brillo, brillo, 1f);
                    }
                    else
                    {
                        pix[(y * s) + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pix);
            tex.Apply();
            _spriteTrofeo = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
