using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Panel flotante dinámico en la esquina superior derecha (debajo del calendario).
    /// - Muestra juegos en Estreno (M1–M6) y en Cola Larga (M7+ hasta el retiro de sus consolas).
    /// - Ventana deslizante de 6 meses con animación fluida en tiempo real: cada mes nace en 0
    ///   y crece progresivamente día a día hasta su objetivo mensual (o se dispara con Parches/Ofertas).
    /// - Incluye botones interactivos de PARCHE post-lanzamiento y OFERTA -35% temporal.
    /// - Respeta los 3 temas profesionales de MenuThemeController.cs.
    /// </summary>
    public class InterfazGraficaVentas : MonoBehaviour
    {
        private class CeldaResumenUI
        {
            public Image fondo;
            public Image acentoSuperior;
            public TextMeshProUGUI etiqueta;
            public TextMeshProUGUI valor;
        }

        private class ColumnaMesUI
        {
            public RectTransform pistaRect;
            public Image pistaImg;
            public RectTransform barraRect;
            public Image barraImg;
            public RectTransform puntoRect;
            public Image puntoImg;
            public TextMeshProUGUI valorTexto;
            public TextMeshProUGUI etiquetaMes;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VentasMensualesJuego ventasManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private Canvas canvasDestino;

        private const float AnchoPanel = 362f;
        private const float AnchoAreaPlot = 290f;
        private const float AltoAreaPlot = 104f;
        private const int TotalMeses = VentasMensualesJuego.DuracionCicloMeses;

        private GameObject _panelRoot;
        private CanvasGroup _panelCanvasGroup;
        private Image _fondoTarjeta;
        private Image _franjaSuperior;

        private TextMeshProUGUI _nombreJuegoText;
        private Image _fondoBadgeMes;
        private TextMeshProUGUI _badgeMesText;

        private GameObject _contenedorNavegacion;
        private Button _btnAnterior;
        private Button _btnSiguiente;
        private Image _bgBtnAnterior;
        private Image _bgBtnSiguiente;
        private TextMeshProUGUI _txtBtnAnterior;
        private TextMeshProUGUI _txtBtnSiguiente;
        private TextMeshProUGUI _indicadorPaginaText;

        private Image _fondoGrafica;
        private RectTransform _areaPlotRect;
        private RectTransform _lineaRef100Rect;
        private Image _lineaRef100Img;
        private Image _lineaRef50Img;
        private Image _lineaRef0Img;
        private TextMeshProUGUI _ejeYMaxText;
        private TextMeshProUGUI _ejeY100Text;
        private TextMeshProUGUI _ejeY0Text;

        private readonly ColumnaMesUI[] _columnasMes = new ColumnaMesUI[TotalMeses];
        private readonly RectTransform[] _segmentosLinea = new RectTransform[TotalMeses - 1];
        private readonly Image[] _segmentosLineaImg = new Image[TotalMeses - 1];

        private CeldaResumenUI _celdaUltimoMes;
        private CeldaResumenUI _celdaAcumuladas;
        private CeldaResumenUI _celdaIngresoNeto;

        // Controles interactivos de Parche y Oferta
        private Button _btnParche;
        private Image _bgBtnParche;
        private TextMeshProUGUI _txtBtnParche;
        private Button _btnOferta;
        private Image _bgBtnOferta;
        private TextMeshProUGUI _txtBtnOferta;

        private TextMeshProUGUI _notaComisionText;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private int _indiceCicloVisible = 0;

        // Estado de animación en vivo
        private string _ultimoIdJuegoAnimado = "";
        private int _ultimoInicioVentanaAnimado = -1;
        private int _puntosVisiblesActuales = 0;
        private readonly float[] _valoresVisuales = new float[TotalMeses];
        private readonly float[] _valoresObjetivo = new float[TotalMeses];
        private float _maxEscalaVisual = 112f;
        private float _maxEscalaObjetivo = 112f;
        private string _mensajeFeedbackTemporal = "";
        private float _tiempoFeedbackRestante = 0f;
        private float _pulsoAnimacion = 0f;

        private static Sprite _spritePuntoCache;

        private static readonly Color ColorAcentoCopias = new Color32(0x3B, 0x82, 0xF6, 0xFF);
        private static readonly Color ColorAcentoAcumuladas = new Color32(0xA8, 0x55, 0xF7, 0xFF);
        private static readonly Color ColorAcentoNeto = new Color32(0x10, 0xB9, 0x81, 0xFF);
        private static readonly Color ColorPicoSobreCien = new Color32(0x22, 0xC5, 0x5E, 0xFF);

        public bool EsVisible => _panelRoot != null && _panelRoot.activeSelf;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarUIConstruida();
            ActualizarVisibilidadYDatos();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            AsegurarUIConstruida();

            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }

            SuscribirEventosVentas();
            ActualizarVisibilidadYDatos();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }

            DesuscribirEventosVentas();
        }

        private void LateUpdate()
        {
            if (!_uiConstruida || _panelCanvasGroup == null || _panelRoot == null || !_panelRoot.activeSelf) return;

            bool ocultarPorModal = CamaraEstudio3D.HayAlgunModalAbierto();
            float alphaObj = ocultarPorModal ? 0f : 1f;
            if (!Mathf.Approximately(_panelCanvasGroup.alpha, alphaObj))
            {
                _panelCanvasGroup.alpha = alphaObj;
                _panelCanvasGroup.interactable = !ocultarPorModal;
                _panelCanvasGroup.blocksRaycasts = !ocultarPorModal;
            }
        }

        private void Update()
        {
            if (!_uiConstruida || _panelRoot == null || !_panelRoot.activeSelf) return;

            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.05f);
            _pulsoAnimacion += dt * 4.5f;

            // Temporizador de feedback corto tras aplicar Parche u Oferta
            if (_tiempoFeedbackRestante > 0f)
            {
                _tiempoFeedbackRestante -= dt;
                if (_tiempoFeedbackRestante <= 0f)
                {
                    _mensajeFeedbackTemporal = "";
                    RefrescarTextoPie();
                }
            }

            // Interpolar suavemente escala Y y alturas de cada barra para movimiento vivo y orgánico
            float factorLerp = 1f - Mathf.Exp(-9.5f * dt);
            _maxEscalaVisual = Mathf.Lerp(_maxEscalaVisual, _maxEscalaObjetivo, factorLerp);

            for (int i = 0; i < TotalMeses; i++)
            {
                _valoresVisuales[i] = Mathf.Lerp(_valoresVisuales[i], _valoresObjetivo[i], factorLerp);
                if (Mathf.Abs(_valoresVisuales[i] - _valoresObjetivo[i]) < 0.05f)
                {
                    _valoresVisuales[i] = _valoresObjetivo[i];
                }
            }

            RenderizarGeometriaAnimada();
        }

        private void ResolverReferencias()
        {
            if (ventasManager == null)
            {
                ventasManager = GetComponent<VentasMensualesJuego>()
                    ?? FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            }

            if (studioHudController == null)
            {
                studioHudController = FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }

            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }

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
                if (canvasDestino == null && canvases.Length > 0)
                {
                    canvasDestino = canvases[0];
                }
            }

            if (_fuenteUI == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null) _fuenteUI = cualquierTmp.font;
            }
        }

        private void SuscribirEventosVentas()
        {
            if (ventasManager == null) return;
            ventasManager.OnCicloVentasIniciado -= HandleCicloIniciado;
            ventasManager.OnMesLiquidado -= HandleMesLiquidado;
            ventasManager.OnProgresoDiarioActualizado -= HandleProgresoDiario;
            ventasManager.OnCicloVentasFinalizado -= HandleCicloFinalizado;
            ventasManager.OnListaCiclosActualizada -= HandleListaActualizada;

            ventasManager.OnCicloVentasIniciado += HandleCicloIniciado;
            ventasManager.OnMesLiquidado += HandleMesLiquidado;
            ventasManager.OnProgresoDiarioActualizado += HandleProgresoDiario;
            ventasManager.OnCicloVentasFinalizado += HandleCicloFinalizado;
            ventasManager.OnListaCiclosActualizada += HandleListaActualizada;
        }

        private void DesuscribirEventosVentas()
        {
            if (ventasManager == null) return;
            ventasManager.OnCicloVentasIniciado -= HandleCicloIniciado;
            ventasManager.OnMesLiquidado -= HandleMesLiquidado;
            ventasManager.OnProgresoDiarioActualizado -= HandleProgresoDiario;
            ventasManager.OnCicloVentasFinalizado -= HandleCicloFinalizado;
            ventasManager.OnListaCiclosActualizada -= HandleListaActualizada;
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void HandleCicloIniciado(CicloVentasActivo ciclo)
        {
            if (ventasManager != null && ventasManager.CiclosActivos != null && ventasManager.CiclosActivos.Count > 0)
            {
                _indiceCicloVisible = ventasManager.CiclosActivos.Count - 1;
            }
            ReiniciarValoresAnimadosACero();
            ActualizarVisibilidadYDatos();
        }

        private void HandleMesLiquidado(CicloVentasActivo ciclo, int mes, long copias, long neto) => ActualizarVisibilidadYDatos();
        private void HandleProgresoDiario(CicloVentasActivo ciclo) => ActualizarVisibilidadYDatos(esTickDiario: true);
        private void HandleCicloFinalizado(CicloVentasActivo ciclo) => ActualizarVisibilidadYDatos();
        private void HandleListaActualizada() => ActualizarVisibilidadYDatos();

        private void ReiniciarValoresAnimadosACero()
        {
            for (int i = 0; i < TotalMeses; i++)
            {
                _valoresVisuales[i] = 0f;
            }
        }

        private void CambiarJuegoVisible(int delta)
        {
            if (ventasManager == null || ventasManager.CiclosActivos == null || ventasManager.CiclosActivos.Count <= 1)
            {
                return;
            }

            int total = ventasManager.CiclosActivos.Count;
            _indiceCicloVisible = (_indiceCicloVisible + delta + total) % total;
            _mensajeFeedbackTemporal = "";
            _tiempoFeedbackRestante = 0f;
            ReiniciarValoresAnimadosACero();
            ActualizarVisibilidadYDatos();
        }

        private void OnClickParche()
        {
            CicloVentasActivo ciclo = ObtenerCicloVisibleActual();
            if (ciclo == null || ventasManager == null) return;

            ventasManager.AplicarParchePostLanzamiento(ciclo.idJuego, out string msg);
            MostrarFeedbackTemporal(msg);
            ActualizarVisibilidadYDatos();
        }

        private void OnClickOferta()
        {
            CicloVentasActivo ciclo = ObtenerCicloVisibleActual();
            if (ciclo == null || ventasManager == null) return;

            ventasManager.ActivarOfertaTemporal(ciclo.idJuego, VentasMensualesJuego.PorcentajeDescuentoOfertaEstandar, out string msg);
            MostrarFeedbackTemporal(msg);
            ActualizarVisibilidadYDatos();
        }

        private void MostrarFeedbackTemporal(string msg)
        {
            if (string.IsNullOrWhiteSpace(msg)) return;
            _mensajeFeedbackTemporal = msg;
            _tiempoFeedbackRestante = 4.2f;
            RefrescarTextoPie();
        }

        private CicloVentasActivo ObtenerCicloVisibleActual()
        {
            if (ventasManager == null || ventasManager.CiclosActivos == null || ventasManager.CiclosActivos.Count == 0) return null;
            _indiceCicloVisible = Mathf.Clamp(_indiceCicloVisible, 0, ventasManager.CiclosActivos.Count - 1);
            return ventasManager.CiclosActivos[_indiceCicloVisible];
        }

        public void OcultarPanel()
        {
            if (_panelRoot != null)
            {
                _panelRoot.SetActive(false);
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL PANEL FLOTANTE (ESQUINA SUPERIOR DERECHA)
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida) return;
            ResolverReferencias();
            if (canvasDestino == null) return;

            _panelRoot = new GameObject("PanelGraficaVentasHUD_Card", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _panelRoot.transform.SetParent(canvasDestino.transform, false);
            _panelCanvasGroup = _panelRoot.GetComponent<CanvasGroup>();

            Transform studioHud = canvasDestino.transform.Find("StudioGameplayHUDPanel");
            if (studioHud != null)
            {
                _panelRoot.transform.SetSiblingIndex(studioHud.GetSiblingIndex() + 1);
            }

            RectTransform rt = _panelRoot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-22f, -84f);
            rt.sizeDelta = new Vector2(AnchoPanel, 0f);

            _fondoTarjeta = _panelRoot.GetComponent<Image>();

            ContentSizeFitter csf = _panelRoot.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup rootVlg = _panelRoot.GetComponent<VerticalLayoutGroup>();
            rootVlg.padding = new RectOffset(0, 0, 0, 10);
            rootVlg.spacing = 6f;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            // Franja superior de acento
            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            franja.transform.SetParent(_panelRoot.transform, false);
            franja.GetComponent<LayoutElement>().preferredHeight = 4f;
            _franjaSuperior = franja.GetComponent<Image>();

            // Cuerpo principal
            GameObject cuerpo = new GameObject("Cuerpo", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cuerpo.transform.SetParent(_panelRoot.transform, false);
            VerticalLayoutGroup cuerpoVlg = cuerpo.GetComponent<VerticalLayoutGroup>();
            cuerpoVlg.padding = new RectOffset(14, 14, 2, 0);
            cuerpoVlg.spacing = 7f;
            cuerpoVlg.childControlWidth = true;
            cuerpoVlg.childControlHeight = true;
            cuerpoVlg.childForceExpandWidth = true;
            cuerpoVlg.childForceExpandHeight = false;

            // Fila 1: Cabecera (Nombre del juego + Badge Mes / Estado + flechas)
            GameObject filaCabecera = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaCabecera.transform.SetParent(cuerpo.transform, false);
            filaCabecera.GetComponent<LayoutElement>().preferredHeight = 26f;
            HorizontalLayoutGroup hCab = filaCabecera.GetComponent<HorizontalLayoutGroup>();
            hCab.spacing = 6f;
            hCab.childAlignment = TextAnchor.MiddleLeft;
            hCab.childControlWidth = true;
            hCab.childControlHeight = true;
            hCab.childForceExpandWidth = false;
            hCab.childForceExpandHeight = false;

            _nombreJuegoText = CrearTexto(filaCabecera.transform, "NombreJuego", "Juego", 14f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _nombreJuegoText.overflowMode = TextOverflowModes.Ellipsis;
            _nombreJuegoText.textWrappingMode = TextWrappingModes.NoWrap;
            LayoutElement leNom = _nombreJuegoText.gameObject.AddComponent<LayoutElement>();
            leNom.flexibleWidth = 1f;
            leNom.minWidth = 72f;
            leNom.preferredHeight = 24f;

            // Badge Mes X • Estreno / Cola Larga
            GameObject badgeObj = new GameObject("BadgeMes", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            badgeObj.transform.SetParent(filaCabecera.transform, false);
            _fondoBadgeMes = badgeObj.GetComponent<Image>();
            LayoutElement leBadge = badgeObj.GetComponent<LayoutElement>();
            leBadge.preferredWidth = 104f;
            leBadge.preferredHeight = 22f;
            HorizontalLayoutGroup hBadge = badgeObj.GetComponent<HorizontalLayoutGroup>();
            hBadge.padding = new RectOffset(6, 6, 2, 2);
            hBadge.childControlWidth = true;
            hBadge.childControlHeight = true;
            _badgeMesText = CrearTexto(badgeObj.transform, "TextoMes", "Mes 1 • Estreno", 9.8f, FontStyles.Bold, TextAlignmentOptions.Center);
            _badgeMesText.enableAutoSizing = true;
            _badgeMesText.fontSizeMin = 8f;
            _badgeMesText.fontSizeMax = 10f;

            // Navegación compacta (< 1/2 >)
            _contenedorNavegacion = new GameObject("NavegacionMultiJuego", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _contenedorNavegacion.transform.SetParent(filaCabecera.transform, false);
            _contenedorNavegacion.GetComponent<LayoutElement>().preferredHeight = 22f;
            HorizontalLayoutGroup hNav = _contenedorNavegacion.GetComponent<HorizontalLayoutGroup>();
            hNav.spacing = 3f;
            hNav.childAlignment = TextAnchor.MiddleCenter;
            hNav.childControlWidth = false;
            hNav.childControlHeight = true;

            CrearBotonFlecha(_contenedorNavegacion.transform, "BtnPrev", "<", () => CambiarJuegoVisible(-1), out _btnAnterior, out _bgBtnAnterior, out _txtBtnAnterior);
            _indicadorPaginaText = CrearTexto(_contenedorNavegacion.transform, "Pagina", "1/2", 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            _indicadorPaginaText.GetComponent<RectTransform>().sizeDelta = new Vector2(24f, 20f);
            CrearBotonFlecha(_contenedorNavegacion.transform, "BtnNext", ">", () => CambiarJuegoVisible(1), out _btnSiguiente, out _bgBtnSiguiente, out _txtBtnSiguiente);
            _contenedorNavegacion.SetActive(false);

            // Fila 2: Caja de la Gráfica Viva (ventana deslizante de 6 meses)
            GameObject cajaGrafica = new GameObject("CajaGraficaVentas", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            cajaGrafica.transform.SetParent(cuerpo.transform, false);
            _fondoGrafica = cajaGrafica.GetComponent<Image>();
            cajaGrafica.GetComponent<LayoutElement>().preferredHeight = 136f;

            _ejeYMaxText = CrearTextoPosicionFija(cajaGrafica.transform, "EjeYMax", "", 8.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, AltoAreaPlot + 14f), new Vector2(30f, 14f));
            _ejeY100Text = CrearTextoPosicionFija(cajaGrafica.transform, "EjeY100", "100", 8.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, AltoAreaPlot + 6f), new Vector2(30f, 14f));
            _ejeY0Text = CrearTextoPosicionFija(cajaGrafica.transform, "EjeY0", "0", 8.5f, FontStyles.Normal, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, 18f), new Vector2(30f, 14f));

            GameObject plotObj = new GameObject("AreaPlot", typeof(RectTransform));
            plotObj.transform.SetParent(cajaGrafica.transform, false);
            _areaPlotRect = plotObj.GetComponent<RectTransform>();
            _areaPlotRect.anchorMin = new Vector2(0f, 0f);
            _areaPlotRect.anchorMax = new Vector2(0f, 0f);
            _areaPlotRect.pivot = new Vector2(0f, 0f);
            _areaPlotRect.anchoredPosition = new Vector2(38f, 22f);
            _areaPlotRect.sizeDelta = new Vector2(AnchoAreaPlot, AltoAreaPlot);

            _lineaRef0Img = CrearLineaGuia(_areaPlotRect, "Linea0", 0f, 1.2f, out _);
            _lineaRef50Img = CrearLineaGuia(_areaPlotRect, "Linea50", AltoAreaPlot * 0.5f, 1f, out _);
            _lineaRef100Img = CrearLineaGuia(_areaPlotRect, "Linea100", AltoAreaPlot * 0.90f, 1.2f, out _lineaRef100Rect);

            float anchoCol = AnchoAreaPlot / TotalMeses;
            float anchoBarra = 22f;
            for (int i = 0; i < TotalMeses; i++)
            {
                float centroX = (i + 0.5f) * anchoCol;

                GameObject pistaObj = new GameObject($"Pista_M{i + 1}", typeof(RectTransform), typeof(Image));
                pistaObj.transform.SetParent(_areaPlotRect, false);
                RectTransform pRt = pistaObj.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(0f, 0f);
                pRt.anchorMax = new Vector2(0f, 0f);
                pRt.pivot = new Vector2(0.5f, 0f);
                pRt.anchoredPosition = new Vector2(centroX, 0f);
                pRt.sizeDelta = new Vector2(anchoBarra, AltoAreaPlot);

                GameObject barraObj = new GameObject($"Barra_M{i + 1}", typeof(RectTransform), typeof(Image));
                barraObj.transform.SetParent(_areaPlotRect, false);
                RectTransform bRt = barraObj.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0f, 0f);
                bRt.anchorMax = new Vector2(0f, 0f);
                bRt.pivot = new Vector2(0.5f, 0f);
                bRt.anchoredPosition = new Vector2(centroX, 0f);
                bRt.sizeDelta = new Vector2(anchoBarra, 0f);

                TextMeshProUGUI lblMes = CrearTextoPosicionFija(cajaGrafica.transform, $"LblM{i + 1}", $"M{i + 1}", 9.5f, FontStyles.Bold, TextAlignmentOptions.Center,
                    new Vector2(38f + centroX - 18f, 4f), new Vector2(36f, 15f));

                _columnasMes[i] = new ColumnaMesUI
                {
                    pistaRect = pRt,
                    pistaImg = pistaObj.GetComponent<Image>(),
                    barraRect = bRt,
                    barraImg = barraObj.GetComponent<Image>(),
                    etiquetaMes = lblMes
                };
            }

            for (int i = 0; i < TotalMeses - 1; i++)
            {
                GameObject segObj = new GameObject($"LineaSeg_{i + 1}_{i + 2}", typeof(RectTransform), typeof(Image));
                segObj.transform.SetParent(_areaPlotRect, false);
                RectTransform sRt = segObj.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0f, 0f);
                sRt.anchorMax = new Vector2(0f, 0f);
                sRt.pivot = new Vector2(0f, 0.5f);
                sRt.sizeDelta = new Vector2(0f, 2.4f);
                Image sImg = segObj.GetComponent<Image>();
                sImg.raycastTarget = false;
                segObj.SetActive(false);

                _segmentosLinea[i] = sRt;
                _segmentosLineaImg[i] = sImg;
            }

            Sprite spritePunto = ObtenerSpriteCirculo();
            for (int i = 0; i < TotalMeses; i++)
            {
                float centroX = (i + 0.5f) * anchoCol;

                GameObject puntoObj = new GameObject($"Punto_M{i + 1}", typeof(RectTransform), typeof(Image));
                puntoObj.transform.SetParent(_areaPlotRect, false);
                RectTransform ptRt = puntoObj.GetComponent<RectTransform>();
                ptRt.anchorMin = new Vector2(0f, 0f);
                ptRt.anchorMax = new Vector2(0f, 0f);
                ptRt.pivot = new Vector2(0.5f, 0.5f);
                ptRt.anchoredPosition = new Vector2(centroX, 0f);
                ptRt.sizeDelta = new Vector2(8.5f, 8.5f);
                Image ptImg = puntoObj.GetComponent<Image>();
                ptImg.sprite = spritePunto;
                ptImg.raycastTarget = false;
                puntoObj.SetActive(false);

                TextMeshProUGUI valTxt = CrearTexto(_areaPlotRect, $"Val_M{i + 1}", "", 8.5f, FontStyles.Bold, TextAlignmentOptions.Center);
                RectTransform vRt = valTxt.GetComponent<RectTransform>();
                vRt.anchorMin = new Vector2(0f, 0f);
                vRt.anchorMax = new Vector2(0f, 0f);
                vRt.pivot = new Vector2(0.5f, 0f);
                vRt.sizeDelta = new Vector2(44f, 14f);
                valTxt.gameObject.SetActive(false);

                _columnasMes[i].puntoRect = ptRt;
                _columnasMes[i].puntoImg = ptImg;
                _columnasMes[i].valorTexto = valTxt;
            }

            // Fila 3: 3 celdas compactas de resumen (Mes Actual | Acumuladas | Ingreso Neto)
            GameObject filaMetricas = new GameObject("ResumenMetricas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaMetricas.transform.SetParent(cuerpo.transform, false);
            filaMetricas.GetComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup hMet = filaMetricas.GetComponent<HorizontalLayoutGroup>();
            hMet.spacing = 6f;
            hMet.childControlWidth = true;
            hMet.childControlHeight = true;
            hMet.childForceExpandWidth = true;
            hMet.childForceExpandHeight = true;

            _celdaUltimoMes = CrearCeldaResumen(filaMetricas.transform, "ESTE MES", "0");
            _celdaAcumuladas = CrearCeldaResumen(filaMetricas.transform, "ACUMULADAS", "0");
            _celdaIngresoNeto = CrearCeldaResumen(filaMetricas.transform, "NETO (−30%)", "$0");

            // Fila 4: Botones interactivos PARCHE y OFERTA -35%
            GameObject filaAcciones = new GameObject("AccionesPostLanzamiento", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaAcciones.transform.SetParent(cuerpo.transform, false);
            filaAcciones.GetComponent<LayoutElement>().preferredHeight = 28f;
            HorizontalLayoutGroup hAcc = filaAcciones.GetComponent<HorizontalLayoutGroup>();
            hAcc.spacing = 6f;
            hAcc.childControlWidth = true;
            hAcc.childControlHeight = true;
            hAcc.childForceExpandWidth = true;
            hAcc.childForceExpandHeight = true;

            CrearBotonAccion(filaAcciones.transform, "BtnParche", "PARCHE", OnClickParche, out _btnParche, out _bgBtnParche, out _txtBtnParche);
            CrearBotonAccion(filaAcciones.transform, "BtnOferta", $"OFERTA -{VentasMensualesJuego.PorcentajeDescuentoOfertaEstandar}%", OnClickOferta, out _btnOferta, out _bgBtnOferta, out _txtBtnOferta);

            // Fila 5: Pie informativo dinámico (estado de consolas / oferta / feedback temporal)
            _notaComisionText = CrearTexto(cuerpo.transform, "NotaComision", "Comisión plataforma −30%", 9.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            _notaComisionText.enableAutoSizing = true;
            _notaComisionText.fontSizeMin = 8f;
            _notaComisionText.fontSizeMax = 9.8f;
            LayoutElement leNota = _notaComisionText.gameObject.AddComponent<LayoutElement>();
            leNota.preferredHeight = 16f;

            _panelRoot.SetActive(false);
            _uiConstruida = true;
            AplicarTemaVisual();
        }

        private void CrearBotonAccion(
            Transform parent,
            string nombre,
            string etiqueta,
            Action onClick,
            out Button btn,
            out Image bg,
            out TextMeshProUGUI txt)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick?.Invoke());

            txt = CrearTexto(obj.transform, "Lbl", etiqueta, 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            txt.enableAutoSizing = true;
            txt.fontSizeMin = 8.2f;
            txt.fontSizeMax = 10.2f;
            RectTransform tRt = txt.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.offsetMin = new Vector2(4f, 0f);
            tRt.offsetMax = new Vector2(-4f, 0f);
        }

        private void CrearBotonFlecha(
            Transform parent,
            string nombre,
            string simbolo,
            Action onClick,
            out Button btn,
            out Image bg,
            out TextMeshProUGUI txt)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            obj.GetComponent<RectTransform>().sizeDelta = new Vector2(20f, 20f);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick?.Invoke());

            txt = CrearTexto(obj.transform, "Lbl", simbolo, 11f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform tRt = txt.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.offsetMin = Vector2.zero;
            tRt.offsetMax = Vector2.zero;
        }

        private Image CrearLineaGuia(RectTransform parent, string nombre, float yPos, float grosor, out RectTransform rtOut)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, yPos);
            rt.sizeDelta = new Vector2(AnchoAreaPlot, grosor);
            Image img = obj.GetComponent<Image>();
            img.raycastTarget = false;
            rtOut = rt;
            return img;
        }

        private CeldaResumenUI CrearCeldaResumen(Transform parent, string titulo, string valorInicial)
        {
            GameObject card = new GameObject($"Resumen_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = 46f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 4, 0, 4);
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject topBar = new GameObject("Acento", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            topBar.transform.SetParent(card.transform, false);
            topBar.GetComponent<LayoutElement>().preferredHeight = 3f;

            TextMeshProUGUI lbl = CrearTexto(card.transform, "Lbl", titulo, 8.6f, FontStyles.Bold, TextAlignmentOptions.Center);
            TextMeshProUGUI val = CrearTexto(card.transform, "Val", valorInicial, 12.8f, FontStyles.Bold, TextAlignmentOptions.Center);
            val.enableAutoSizing = true;
            val.fontSizeMin = 9.5f;
            val.fontSizeMax = 13f;

            return new CeldaResumenUI
            {
                fondo = card.GetComponent<Image>(),
                acentoSuperior = topBar.GetComponent<Image>(),
                etiqueta = lbl,
                valor = val
            };
        }

        private TextMeshProUGUI CrearTextoPosicionFija(
            Transform parent,
            string nombre,
            string contenido,
            float size,
            FontStyles style,
            TextAlignmentOptions align,
            Vector2 anchoredPos,
            Vector2 sizeDelta)
        {
            TextMeshProUGUI tmp = CrearTexto(parent, nombre, contenido, size, style, align);
            RectTransform rt = tmp.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return tmp;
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
            return tmp;
        }

        private static Sprite ObtenerSpriteCirculo()
        {
            if (_spritePuntoCache != null) return _spritePuntoCache;

            const int size = 24;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - r;
                    float dy = (y + 0.5f) - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((r - 0.5f) - d + 0.5f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _spritePuntoCache = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _spritePuntoCache;
        }

        // =====================================================================
        // ACTUALIZACIÓN EN VIVO DE DATOS, VENTANA DESLIZANTE Y ANIMACIÓN
        // =====================================================================

        public void ActualizarVisibilidadYDatos(bool esTickDiario = false)
        {
            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida || _panelRoot == null) return;

            bool hudActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            bool tieneCiclos = ventasManager != null && ventasManager.TieneCiclosActivos;
            bool mostrar = hudActivo && tieneCiclos;

            _panelRoot.SetActive(mostrar);
            if (!mostrar) return;

            var ciclos = ventasManager.CiclosActivos;
            _indiceCicloVisible = Mathf.Clamp(_indiceCicloVisible, 0, ciclos.Count - 1);
            CicloVentasActivo ciclo = ciclos[_indiceCicloVisible];
            if (ciclo == null)
            {
                _panelRoot.SetActive(false);
                return;
            }

            // Cabecera
            _nombreJuegoText.text = string.IsNullOrWhiteSpace(ciclo.nombreJuego) ? "Juego Lanzado" : ciclo.nombreJuego;
            _badgeMesText.text = ciclo.mesActual <= TotalMeses
                ? $"Mes {Mathf.Max(1, ciclo.mesActual)} • Estreno"
                : $"Mes {ciclo.mesActual} • Cola Larga";

            bool multiJuego = ciclos.Count > 1;
            _contenedorNavegacion.SetActive(multiJuego);
            if (multiJuego)
            {
                _indicadorPaginaText.text = $"{_indiceCicloVisible + 1}/{ciclos.Count}";
            }

            // Sincronizar objetivos de la ventana deslizante de 6 meses
            ActualizarObjetivosGrafica(ciclo);

            // Resumen inferior en vivo
            _celdaUltimoMes.valor.text = SistemaHype.FormatearFansCorto(ciclo.ventasUltimoMes);
            _celdaAcumuladas.valor.text = SistemaHype.FormatearFansCorto(ciclo.ventasAcumuladas);
            _celdaIngresoNeto.valor.text = FormatearDineroCorto(ciclo.ingresosNetosAcumulados);

            // Actualizar estado de botones Parche y Oferta
            ActualizarBotonesPostLanzamiento(ciclo);
            RefrescarTextoPie();

            if (!esTickDiario)
            {
                AplicarTemaVisual();
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRoot.GetComponent<RectTransform>());
            }
            else
            {
                RenderizarGeometriaAnimada();
            }
        }

        private void ActualizarBotonesPostLanzamiento(CicloVentasActivo ciclo)
        {
            if (ciclo == null || ventasManager == null) return;

            bool puedeParche = ventasManager.PuedeAplicarParche(ciclo, out _);
            long costoParche = ventasManager.ObtenerCostoParcheUSD(ciclo);
            if (_btnParche != null)
            {
                _btnParche.interactable = puedeParche;
                if (ciclo.parchesAplicados >= VentasMensualesJuego.MaxParchesPorJuego)
                {
                    _txtBtnParche.text = $"PARCHES ({ciclo.parchesAplicados}/{VentasMensualesJuego.MaxParchesPorJuego})";
                }
                else if (puedeParche)
                {
                    _txtBtnParche.text = $"PARCHE v1.{ciclo.parchesAplicados + 1} ({FormatearDineroCorto(costoParche)})";
                }
                else
                {
                    int rest = VentasMensualesJuego.CooldownMesesParche - (ciclo.mesActual - ciclo.ultimoMesParche);
                    _txtBtnParche.text = rest > 0 ? $"PARCHE ({rest}m)" : $"PARCHE ({FormatearDineroCorto(costoParche)})";
                }
            }

            bool puedeOferta = ventasManager.PuedeActivarOferta(ciclo, out _);
            if (_btnOferta != null)
            {
                _btnOferta.interactable = puedeOferta;
                if (ciclo.porcentajeOfertaActiva > 0)
                {
                    _txtBtnOferta.text = $"OFERTA -{ciclo.porcentajeOfertaActiva}% ACTIVA";
                }
                else if (puedeOferta)
                {
                    _txtBtnOferta.text = $"OFERTA -{VentasMensualesJuego.PorcentajeDescuentoOfertaEstandar}%";
                }
                else if (ciclo.precioVenta <= 9f)
                {
                    _txtBtnOferta.text = "OFERTA (F2P)";
                }
                else
                {
                    int rest = VentasMensualesJuego.CooldownMesesOferta - (ciclo.mesActual - ciclo.ultimoMesOferta);
                    _txtBtnOferta.text = $"OFERTA ({Mathf.Max(1, rest)}m)";
                }
            }
        }

        private void RefrescarTextoPie()
        {
            if (_notaComisionText == null) return;
            if (!string.IsNullOrEmpty(_mensajeFeedbackTemporal))
            {
                _notaComisionText.text = _mensajeFeedbackTemporal;
                return;
            }

            CicloVentasActivo ciclo = ObtenerCicloVisibleActual();
            if (ciclo == null) return;

            string estadoPlat = string.IsNullOrWhiteSpace(ciclo.etiquetaEstadoCiclo) ? "En Venta" : ciclo.etiquetaEstadoCiclo;
            string ofertaTag = ciclo.porcentajeOfertaActiva > 0 ? $" • −{ciclo.porcentajeOfertaActiva}%" : "";
            string regMotorTag = ciclo.porcentajeRegaliaMotor > 0.05f ? $" −{ciclo.porcentajeRegaliaMotor:0.#}% motor" : "";
            _notaComisionText.text = $"{estadoPlat}{ofertaTag}  •  Mes: +{FormatearDineroCorto(ciclo.ingresosNetosUltimoMes)} (−30%{regMotorTag})";
        }

        private void ActualizarObjetivosGrafica(CicloVentasActivo ciclo)
        {
            int totalPuntos = ciclo.historialCurva != null ? ciclo.historialCurva.Count : 0;
            int inicioVentana = Math.Max(0, totalPuntos - TotalMeses);
            int visibles = Math.Min(totalPuntos, TotalMeses);

            bool cambioJuego = !string.Equals(_ultimoIdJuegoAnimado, ciclo.idJuego, StringComparison.OrdinalIgnoreCase);
            bool deslizoVentana = inicioVentana != _ultimoInicioVentanaAnimado;

            if (cambioJuego)
            {
                _ultimoIdJuegoAnimado = ciclo.idJuego;
                _ultimoInicioVentanaAnimado = inicioVentana;
                ReiniciarValoresAnimadosACero();
            }
            else if (deslizoVentana)
            {
                // Desplazar suavemente los valores visuales hacia la izquierda cuando entra M7, M8...
                int shift = Math.Clamp(inicioVentana - _ultimoInicioVentanaAnimado, 1, TotalMeses);
                for (int i = 0; i < TotalMeses; i++)
                {
                    _valoresVisuales[i] = (i + shift < TotalMeses) ? _valoresVisuales[i + shift] : 0f;
                }
                _ultimoInicioVentanaAnimado = inicioVentana;
            }
            else if (visibles > _puntosVisiblesActuales && visibles >= 1 && visibles <= TotalMeses)
            {
                // Nuevo mes dentro de M1..M6: asegurar que su barra arranque desde 0 y crezca progresivamente!
                _valoresVisuales[visibles - 1] = 0f;
            }

            _puntosVisiblesActuales = visibles;

            float picoVentana = 0f;
            for (int i = 0; i < TotalMeses; i++)
            {
                int numeroMesReal = inicioVentana + i + 1;
                _columnasMes[i].etiquetaMes.text = $"M{numeroMesReal}";

                if (i < visibles)
                {
                    float val = Mathf.Max(0f, ciclo.historialCurva[inicioVentana + i]);
                    _valoresObjetivo[i] = val;
                    if (val > picoVentana) picoVentana = val;
                }
                else
                {
                    _valoresObjetivo[i] = 0f;
                }
            }

            // Zoom dinámico: en Estreno (M1..M6) referencia en 100 (o más si un impulso supera 100);
            // en Cola Larga (cuando los 6 meses visibles están por debajo de 60) hace zoom para que la curva siga siendo muy legible.
            if (inicioVentana == 0)
            {
                _maxEscalaObjetivo = picoVentana > 100.5f
                    ? Mathf.Ceil((picoVentana * 1.15f) / 10f) * 10f
                    : 112f;
            }
            else
            {
                float techoCola = Mathf.Max(20f, Mathf.Ceil((picoVentana * 1.25f) / 5f) * 5f);
                _maxEscalaObjetivo = techoCola;
            }
        }

        private void RenderizarGeometriaAnimada()
        {
            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);

            float maxEscalaY = Mathf.Max(15f, _maxEscalaVisual);
            bool mostrarRef100 = maxEscalaY >= 100f;

            if (mostrarRef100)
            {
                float yLinea100 = Mathf.Clamp01(100f / maxEscalaY) * AltoAreaPlot;
                _lineaRef100Rect.gameObject.SetActive(true);
                _lineaRef100Rect.anchoredPosition = new Vector2(0f, yLinea100);
                _ejeY100Text.gameObject.SetActive(true);
                _ejeY100Text.text = "100";
                _ejeY100Text.GetComponent<RectTransform>().anchoredPosition = new Vector2(4f, 22f + yLinea100 - 7f);
            }
            else
            {
                _lineaRef100Rect.gameObject.SetActive(false);
                _ejeY100Text.gameObject.SetActive(false);
            }

            if (maxEscalaY > 114f || !mostrarRef100)
            {
                _ejeYMaxText.gameObject.SetActive(true);
                _ejeYMaxText.text = Mathf.RoundToInt(maxEscalaY).ToString();
                _ejeYMaxText.GetComponent<RectTransform>().anchoredPosition = new Vector2(4f, 22f + AltoAreaPlot - 7f);
            }
            else
            {
                _ejeYMaxText.gameObject.SetActive(false);
            }

            float anchoCol = AnchoAreaPlot / TotalMeses;
            Vector2[] posicionesPuntos = new Vector2[TotalMeses];

            for (int i = 0; i < TotalMeses; i++)
            {
                ColumnaMesUI col = _columnasMes[i];
                float centroX = (i + 0.5f) * anchoCol;

                if (i < _puntosVisiblesActuales)
                {
                    float valorVis = Mathf.Max(0f, _valoresVisuales[i]);
                    float alturaPx = Mathf.Clamp((valorVis / maxEscalaY) * AltoAreaPlot, 2.5f, AltoAreaPlot);
                    bool esMesActualVivo = (i == _puntosVisiblesActuales - 1);
                    bool superaBase100 = valorVis > 100.5f;

                    col.barraRect.sizeDelta = new Vector2(22f, alturaPx);
                    Color colorBarra = superaBase100 ? ColorPicoSobreCien : p.topAccentStripColor;
                    colorBarra.a = esMesActualVivo ? 0.68f : 0.34f;
                    col.barraImg.color = colorBarra;

                    Vector2 posPunto = new Vector2(centroX, alturaPx);
                    posicionesPuntos[i] = posPunto;

                    col.puntoRect.anchoredPosition = posPunto;
                    float escalaPunto = esMesActualVivo ? (1f + (0.14f * Mathf.Sin(_pulsoAnimacion))) : 1f;
                    col.puntoRect.localScale = new Vector3(escalaPunto, escalaPunto, 1f);
                    col.puntoImg.color = superaBase100 ? ColorPicoSobreCien : p.topAccentStripColor;
                    col.puntoRect.gameObject.SetActive(true);

                    col.valorTexto.text = valorVis < 10f && valorVis > 0.1f
                        ? $"{valorVis:0.0}"
                        : Mathf.RoundToInt(valorVis).ToString();
                    col.valorTexto.color = superaBase100 ? ColorPicoSobreCien : p.headerTitleColor;
                    float yEtiqueta = Mathf.Min(AltoAreaPlot - 10f, alturaPx + 5f);
                    col.valorTexto.GetComponent<RectTransform>().anchoredPosition = new Vector2(centroX, yEtiqueta);
                    col.valorTexto.gameObject.SetActive(true);
                }
                else
                {
                    col.barraRect.sizeDelta = new Vector2(22f, 0f);
                    col.puntoRect.gameObject.SetActive(false);
                    col.valorTexto.gameObject.SetActive(false);
                }
            }

            // Conectar puntos consecutivos con segmentos de línea en vivo
            for (int i = 0; i < TotalMeses - 1; i++)
            {
                if (i + 1 < _puntosVisiblesActuales)
                {
                    Vector2 a = posicionesPuntos[i];
                    Vector2 b = posicionesPuntos[i + 1];
                    Vector2 diff = b - a;
                    float dist = diff.magnitude;
                    float angulo = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

                    RectTransform seg = _segmentosLinea[i];
                    seg.anchoredPosition = a;
                    seg.sizeDelta = new Vector2(dist, 2.4f);
                    seg.localRotation = Quaternion.Euler(0f, 0f, angulo);
                    _segmentosLineaImg[i].color = p.topAccentStripColor;
                    seg.gameObject.SetActive(true);
                }
                else
                {
                    _segmentosLinea[i].gameObject.SetActive(false);
                }
            }
        }

        public void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);

            Color fondoPanel = p.modalPanelBackground;
            fondoPanel.a = 0.96f;
            _fondoTarjeta.color = fondoPanel;
            _franjaSuperior.color = p.topAccentStripColor;

            _nombreJuegoText.color = p.headerTitleColor;
            _fondoBadgeMes.color = p.cardUnlockedBg;
            _badgeMesText.color = p.topAccentStripColor;

            if (_indicadorPaginaText != null) _indicadorPaginaText.color = p.headerSubtitleColor;
            AplicarTemaFlecha(_btnAnterior, _bgBtnAnterior, _txtBtnAnterior, p);
            AplicarTemaFlecha(_btnSiguiente, _bgBtnSiguiente, _txtBtnSiguiente, p);

            Color fondoGraf = p.cardLockedBg;
            fondoGraf.a = 0.78f;
            _fondoGrafica.color = fondoGraf;

            _ejeYMaxText.color = ColorPicoSobreCien;
            _ejeY100Text.color = p.topAccentStripColor;
            _ejeY0Text.color = p.headerSubtitleColor;

            Color guiaSuave = p.headerDividerColor;
            guiaSuave.a = 0.35f;
            _lineaRef0Img.color = guiaSuave;
            _lineaRef50Img.color = guiaSuave;

            Color guia100 = p.topAccentStripColor;
            guia100.a = 0.45f;
            _lineaRef100Img.color = guia100;

            Color pistaCol = p.cardUnlockedBg;
            pistaCol.a = 0.24f;
            for (int i = 0; i < TotalMeses; i++)
            {
                _columnasMes[i].pistaImg.color = pistaCol;
                _columnasMes[i].etiquetaMes.color = p.headerSubtitleColor;
            }

            AplicarTemaCelda(_celdaUltimoMes, p, ColorAcentoCopias);
            AplicarTemaCelda(_celdaAcumuladas, p, ColorAcentoAcumuladas);
            AplicarTemaCelda(_celdaIngresoNeto, p, ColorAcentoNeto);

            // Botones Parche y Oferta con contraste garantizado
            CicloVentasActivo ciclo = ObtenerCicloVisibleActual();
            bool ofertaActiva = ciclo != null && ciclo.porcentajeOfertaActiva > 0;
            AplicarTemaBotonAccion(_btnParche, _bgBtnParche, _txtBtnParche, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            if (ofertaActiva)
            {
                AplicarTemaBotonAccion(_btnOferta, _bgBtnOferta, _txtBtnOferta, ColorPicoSobreCien, ColorPicoSobreCien, ColorPicoSobreCien, new Color32(10, 15, 26, 255));
            }
            else
            {
                AplicarTemaBotonAccion(_btnOferta, _bgBtnOferta, _txtBtnOferta, p.paginationActiveBg, p.paginationActiveHover, p.footerNextBtnPressed, p.paginationActiveText);
            }

            _notaComisionText.color = !string.IsNullOrEmpty(_mensajeFeedbackTemporal) ? ColorPicoSobreCien : p.headerSubtitleColor;
            RenderizarGeometriaAnimada();
        }

        private static void AplicarTemaBotonAccion(Button btn, Image bg, TextMeshProUGUI txt, Color norm, Color hov, Color press, Color txtCol)
        {
            if (btn == null || bg == null || txt == null) return;
            bg.color = Color.white;
            txt.color = txtCol;
            ColorBlock cb = btn.colors;
            cb.normalColor = norm;
            cb.highlightedColor = hov;
            cb.pressedColor = press;
            cb.selectedColor = norm;
            cb.disabledColor = new Color(norm.r, norm.g, norm.b, 0.35f);
            cb.colorMultiplier = 1f;
            btn.colors = cb;
        }

        private static void AplicarTemaFlecha(Button btn, Image bg, TextMeshProUGUI txt, GameCreationModalPalette p)
        {
            if (btn == null || bg == null || txt == null) return;
            bg.color = Color.white;
            txt.color = p.headerTitleColor;
            ColorBlock cb = btn.colors;
            cb.normalColor = p.footerBackBtnBg;
            cb.highlightedColor = p.footerBackBtnHover;
            cb.pressedColor = p.footerBackBtnPressed;
            cb.selectedColor = p.footerBackBtnBg;
            cb.colorMultiplier = 1f;
            btn.colors = cb;
        }

        private static void AplicarTemaCelda(CeldaResumenUI celda, GameCreationModalPalette p, Color acento)
        {
            if (celda == null) return;
            celda.fondo.color = p.cardUnlockedBg;
            celda.acentoSuperior.color = acento;
            celda.etiqueta.color = p.headerSubtitleColor;
            celda.valor.color = p.headerTitleColor;
        }

        private static string FormatearDineroCorto(long usd)
        {
            long abs = Math.Abs(usd);
            string signo = usd < 0 ? "-" : "";
            if (abs >= 1_000_000_000L) return $"{signo}${abs / 1_000_000_000d:0.##}B";
            if (abs >= 1_000_000L) return $"{signo}${abs / 1_000_000d:0.##}M";
            if (abs >= 1_000L) return $"{signo}${abs / 1_000d:0.#}K";
            return $"{signo}${abs:N0}";
        }
    }
}
