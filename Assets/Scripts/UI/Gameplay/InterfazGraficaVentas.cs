using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Panel flotante compacto en la esquina superior derecha (justo debajo de la barra de calendario/fechas).
    /// - Solo visible cuando existe al menos 1 juego en su ciclo activo de ventas de 6 meses.
    /// - Si hay varios juegos activos, permite alternar entre ellos con flechas compactas (< >).
    /// - Muestra gráfica en vivo (barras + curva conectada) de M1 a M6 partiendo de 100,
    ///   con línea de referencia 100 y escalado dinámico si un impulso supera 100.
    /// - Muestra resumen compacto debajo: copias del último mes, acumuladas e ingresos netos (−30% comisión).
    /// - Respeta ambos temas 60-30-10 de MenuThemeController.cs.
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

        private const float AnchoPanel = 356f;
        private const float AnchoAreaPlot = 286f;
        private const float AltoAreaPlot = 104f;
        private const int TotalMeses = VentasMensualesJuego.DuracionCicloMeses;

        private GameObject _panelRoot;
        private Image _fondoTarjeta;
        private Outline _bordeTarjeta;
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
        private TextMeshProUGUI _notaComisionText;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private int _indiceCicloVisible = 0;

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
            ventasManager.OnCicloVentasFinalizado -= HandleCicloFinalizado;
            ventasManager.OnListaCiclosActualizada -= HandleListaActualizada;

            ventasManager.OnCicloVentasIniciado += HandleCicloIniciado;
            ventasManager.OnMesLiquidado += HandleMesLiquidado;
            ventasManager.OnCicloVentasFinalizado += HandleCicloFinalizado;
            ventasManager.OnListaCiclosActualizada += HandleListaActualizada;
        }

        private void DesuscribirEventosVentas()
        {
            if (ventasManager == null) return;
            ventasManager.OnCicloVentasIniciado -= HandleCicloIniciado;
            ventasManager.OnMesLiquidado -= HandleMesLiquidado;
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
                // Mostrar el juego recién lanzado automáticamente
                _indiceCicloVisible = ventasManager.CiclosActivos.Count - 1;
            }
            ActualizarVisibilidadYDatos();
        }

        private void HandleMesLiquidado(CicloVentasActivo ciclo, int mes, long copias, long neto) => ActualizarVisibilidadYDatos();
        private void HandleCicloFinalizado(CicloVentasActivo ciclo) => ActualizarVisibilidadYDatos();
        private void HandleListaActualizada() => ActualizarVisibilidadYDatos();

        private void CambiarJuegoVisible(int delta)
        {
            if (ventasManager == null || ventasManager.CiclosActivos == null || ventasManager.CiclosActivos.Count <= 1)
            {
                return;
            }

            int total = ventasManager.CiclosActivos.Count;
            _indiceCicloVisible = (_indiceCicloVisible + delta + total) % total;
            ActualizarVisibilidadYDatos();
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

            _panelRoot = new GameObject("PanelGraficaVentasHUD_Card", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _panelRoot.transform.SetParent(canvasDestino.transform, false);

            // Esquina superior derecha, justo debajo de la barra de calendario/fechas (simétrico a PanelDesarrolloHUD)
            RectTransform rt = _panelRoot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-22f, -84f);
            rt.sizeDelta = new Vector2(AnchoPanel, 0f);

            _fondoTarjeta = _panelRoot.GetComponent<Image>();
            _bordeTarjeta = _panelRoot.GetComponent<Outline>();
            _bordeTarjeta.effectDistance = new Vector2(1.5f, -1.5f);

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
            cuerpoVlg.spacing = 8f;
            cuerpoVlg.childControlWidth = true;
            cuerpoVlg.childControlHeight = true;
            cuerpoVlg.childForceExpandWidth = true;
            cuerpoVlg.childForceExpandHeight = false;

            // Fila 1: Cabecera (Nombre del juego + Badge Mes X/6 + flechas opcionales)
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

            _nombreJuegoText = CrearTexto(filaCabecera.transform, "NombreJuego", "Juego", 14.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _nombreJuegoText.overflowMode = TextOverflowModes.Ellipsis;
            _nombreJuegoText.textWrappingMode = TextWrappingModes.NoWrap;
            LayoutElement leNom = _nombreJuegoText.gameObject.AddComponent<LayoutElement>();
            leNom.flexibleWidth = 1f;
            leNom.minWidth = 80f;
            leNom.preferredHeight = 24f;

            // Badge Mes X / 6
            GameObject badgeObj = new GameObject("BadgeMes", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            badgeObj.transform.SetParent(filaCabecera.transform, false);
            _fondoBadgeMes = badgeObj.GetComponent<Image>();
            LayoutElement leBadge = badgeObj.GetComponent<LayoutElement>();
            leBadge.preferredWidth = 72f;
            leBadge.preferredHeight = 22f;
            HorizontalLayoutGroup hBadge = badgeObj.GetComponent<HorizontalLayoutGroup>();
            hBadge.padding = new RectOffset(6, 6, 2, 2);
            hBadge.childControlWidth = true;
            hBadge.childControlHeight = true;
            _badgeMesText = CrearTexto(badgeObj.transform, "TextoMes", "Mes 1 / 6", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center);

            // Navegación compacta (< 1/2 >) cuando hay múltiples juegos activos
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

            // Fila 2: Caja de la Gráfica en Vivo (M1..M6)
            GameObject cajaGrafica = new GameObject("CajaGraficaVentas", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            cajaGrafica.transform.SetParent(cuerpo.transform, false);
            _fondoGrafica = cajaGrafica.GetComponent<Image>();
            cajaGrafica.GetComponent<LayoutElement>().preferredHeight = 136f;

            // Etiquetas del Eje Y (izquierda)
            _ejeYMaxText = CrearTextoPosicionFija(cajaGrafica.transform, "EjeYMax", "", 8.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, AltoAreaPlot + 14f), new Vector2(30f, 14f));
            _ejeY100Text = CrearTextoPosicionFija(cajaGrafica.transform, "EjeY100", "100", 8.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, AltoAreaPlot + 6f), new Vector2(30f, 14f));
            _ejeY0Text = CrearTextoPosicionFija(cajaGrafica.transform, "EjeY0", "0", 8.5f, FontStyles.Normal, TextAlignmentOptions.MidlineRight,
                new Vector2(4f, 18f), new Vector2(30f, 14f));

            // Área de trazado (Plot) con dimensiones exactas
            GameObject plotObj = new GameObject("AreaPlot", typeof(RectTransform));
            plotObj.transform.SetParent(cajaGrafica.transform, false);
            _areaPlotRect = plotObj.GetComponent<RectTransform>();
            _areaPlotRect.anchorMin = new Vector2(0f, 0f);
            _areaPlotRect.anchorMax = new Vector2(0f, 0f);
            _areaPlotRect.pivot = new Vector2(0f, 0f);
            _areaPlotRect.anchoredPosition = new Vector2(38f, 22f);
            _areaPlotRect.sizeDelta = new Vector2(AnchoAreaPlot, AltoAreaPlot);

            // Líneas horizontales de guía (0, 50 y 100 base)
            _lineaRef0Img = CrearLineaGuia(_areaPlotRect, "Linea0", 0f, 1.2f, out _);
            _lineaRef50Img = CrearLineaGuia(_areaPlotRect, "Linea50", AltoAreaPlot * 0.5f, 1f, out _);
            _lineaRef100Img = CrearLineaGuia(_areaPlotRect, "Linea100", AltoAreaPlot * 0.90f, 1.2f, out _lineaRef100Rect);

            // 6 columnas (pista + barra + etiqueta M1..M6)
            float anchoCol = AnchoAreaPlot / TotalMeses;
            float anchoBarra = 22f;
            for (int i = 0; i < TotalMeses; i++)
            {
                float centroX = (i + 0.5f) * anchoCol;

                // Pista de fondo (placeholder para meses futuros)
                GameObject pistaObj = new GameObject($"Pista_M{i + 1}", typeof(RectTransform), typeof(Image));
                pistaObj.transform.SetParent(_areaPlotRect, false);
                RectTransform pRt = pistaObj.GetComponent<RectTransform>();
                pRt.anchorMin = new Vector2(0f, 0f);
                pRt.anchorMax = new Vector2(0f, 0f);
                pRt.pivot = new Vector2(0.5f, 0f);
                pRt.anchoredPosition = new Vector2(centroX, 0f);
                pRt.sizeDelta = new Vector2(anchoBarra, AltoAreaPlot);

                // Barra de valor del mes
                GameObject barraObj = new GameObject($"Barra_M{i + 1}", typeof(RectTransform), typeof(Image));
                barraObj.transform.SetParent(_areaPlotRect, false);
                RectTransform bRt = barraObj.GetComponent<RectTransform>();
                bRt.anchorMin = new Vector2(0f, 0f);
                bRt.anchorMax = new Vector2(0f, 0f);
                bRt.pivot = new Vector2(0.5f, 0f);
                bRt.anchoredPosition = new Vector2(centroX, 0f);
                bRt.sizeDelta = new Vector2(anchoBarra, 0f);

                // Etiqueta M1..M6 debajo del eje X
                TextMeshProUGUI lblMes = CrearTextoPosicionFija(cajaGrafica.transform, $"LblM{i + 1}", $"M{i + 1}", 9.5f, FontStyles.Bold, TextAlignmentOptions.Center,
                    new Vector2(38f + centroX - 16f, 4f), new Vector2(32f, 15f));

                _columnasMes[i] = new ColumnaMesUI
                {
                    pistaRect = pRt,
                    pistaImg = pistaObj.GetComponent<Image>(),
                    barraRect = bRt,
                    barraImg = barraObj.GetComponent<Image>(),
                    etiquetaMes = lblMes
                };
            }

            // 5 segmentos de línea conectando M_i -> M_{i+1} (encima de barras, debajo de puntos)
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

            // Puntos circulares + etiquetas numéricas (siempre por encima de la línea)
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
                vRt.sizeDelta = new Vector2(42f, 14f);
                valTxt.gameObject.SetActive(false);

                _columnasMes[i].puntoRect = ptRt;
                _columnasMes[i].puntoImg = ptImg;
                _columnasMes[i].valorTexto = valTxt;
            }

            // Fila 3: 3 celdas compactas de resumen (Último Mes | Acumuladas | Ingreso Neto)
            GameObject filaMetricas = new GameObject("ResumenMetricas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaMetricas.transform.SetParent(cuerpo.transform, false);
            filaMetricas.GetComponent<LayoutElement>().preferredHeight = 48f;
            HorizontalLayoutGroup hMet = filaMetricas.GetComponent<HorizontalLayoutGroup>();
            hMet.spacing = 6f;
            hMet.childControlWidth = true;
            hMet.childControlHeight = true;
            hMet.childForceExpandWidth = true;
            hMet.childForceExpandHeight = true;

            _celdaUltimoMes = CrearCeldaResumen(filaMetricas.transform, "ÚLT. MES", "0");
            _celdaAcumuladas = CrearCeldaResumen(filaMetricas.transform, "ACUMULADAS", "0");
            _celdaIngresoNeto = CrearCeldaResumen(filaMetricas.transform, "NETO (−30%)", "$0");

            // Fila 4: Pie informativo de comisión de plataforma y detalle del último mes
            _notaComisionText = CrearTexto(cuerpo.transform, "NotaComision", "Comisión plataforma −30% aplicada cada mes", 9.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            LayoutElement leNota = _notaComisionText.gameObject.AddComponent<LayoutElement>();
            leNota.preferredHeight = 14f;

            _panelRoot.SetActive(false);
            _uiConstruida = true;
            AplicarTemaVisual();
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
            le.preferredHeight = 48f;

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

            TextMeshProUGUI lbl = CrearTexto(card.transform, "Lbl", titulo, 8.8f, FontStyles.Bold, TextAlignmentOptions.Center);
            TextMeshProUGUI val = CrearTexto(card.transform, "Val", valorInicial, 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            val.enableAutoSizing = true;
            val.fontSizeMin = 9.5f;
            val.fontSizeMax = 13.5f;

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
        // ACTUALIZACIÓN EN VIVO DE LA GRÁFICA Y TEMA 60-30-10
        // =====================================================================

        public void ActualizarVisibilidadYDatos()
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
            _badgeMesText.text = $"Mes {Mathf.Clamp(ciclo.mesActual, 1, TotalMeses)} / {TotalMeses}";

            bool multiJuego = ciclos.Count > 1;
            _contenedorNavegacion.SetActive(multiJuego);
            if (multiJuego)
            {
                _indicadorPaginaText.text = $"{_indiceCicloVisible + 1}/{ciclos.Count}";
            }

            // Redibujar gráfica en vivo
            RedibujarGrafica(ciclo);

            // Resumen inferior
            _celdaUltimoMes.valor.text = SistemaHype.FormatearFansCorto(ciclo.ventasUltimoMes);
            _celdaAcumuladas.valor.text = SistemaHype.FormatearFansCorto(ciclo.ventasAcumuladas);
            _celdaIngresoNeto.valor.text = FormatearDineroCorto(ciclo.ingresosNetosAcumulados);

            _notaComisionText.text = $"Últ. mes neto: +{FormatearDineroCorto(ciclo.ingresosNetosUltimoMes)}  •  −30% comisión plataforma";

            AplicarTemaVisual();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRoot.GetComponent<RectTransform>());
        }

        private void RedibujarGrafica(CicloVentasActivo ciclo)
        {
            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);

            int puntosCount = ciclo.historialCurva != null ? Mathf.Min(ciclo.historialCurva.Count, TotalMeses) : 0;

            float picoMaximo = 100f;
            for (int i = 0; i < puntosCount; i++)
            {
                if (ciclo.historialCurva[i] > picoMaximo)
                {
                    picoMaximo = ciclo.historialCurva[i];
                }
            }

            // Escala dinámica: normalmente techo en 112 (para dejar aire sobre 100),
            // y se expande automáticamente si un impulso supera 100.
            float maxEscalaY = picoMaximo > 100.5f ? Mathf.Ceil((picoMaximo * 1.15f) / 10f) * 10f : 112f;

            // Posicionar la línea de referencia 100 proporcionalmente a la escala Y actual
            float yLinea100 = Mathf.Clamp01(100f / maxEscalaY) * AltoAreaPlot;
            _lineaRef100Rect.anchoredPosition = new Vector2(0f, yLinea100);

            RectTransform rtEje100 = _ejeY100Text.GetComponent<RectTransform>();
            rtEje100.anchoredPosition = new Vector2(4f, 22f + yLinea100 - 7f);

            if (picoMaximo > 100.5f)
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

                if (i < puntosCount)
                {
                    float valorIndice = Mathf.Max(0f, ciclo.historialCurva[i]);
                    float alturaPx = Mathf.Clamp((valorIndice / maxEscalaY) * AltoAreaPlot, 3f, AltoAreaPlot);
                    bool superaBase100 = valorIndice > 100.5f;

                    col.barraRect.sizeDelta = new Vector2(22f, alturaPx);
                    Color colorBarra = superaBase100 ? ColorPicoSobreCien : p.topAccentStripColor;
                    colorBarra.a = (i == puntosCount - 1) ? 0.58f : 0.34f;
                    col.barraImg.color = colorBarra;

                    Vector2 posPunto = new Vector2(centroX, alturaPx);
                    posicionesPuntos[i] = posPunto;

                    col.puntoRect.anchoredPosition = posPunto;
                    col.puntoImg.color = superaBase100 ? ColorPicoSobreCien : p.topAccentStripColor;
                    col.puntoRect.gameObject.SetActive(true);

                    col.valorTexto.text = Mathf.RoundToInt(valorIndice).ToString();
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

            // Conectar puntos consecutivos con segmentos de línea
            for (int i = 0; i < TotalMeses - 1; i++)
            {
                if (i + 1 < puntosCount)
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
            fondoPanel.a = 0.94f;
            _fondoTarjeta.color = fondoPanel;
            _bordeTarjeta.effectColor = p.topAccentStripColor;
            _franjaSuperior.color = p.topAccentStripColor;

            _nombreJuegoText.color = p.headerTitleColor;
            _fondoBadgeMes.color = p.cardUnlockedBg;
            _badgeMesText.color = p.topAccentStripColor;

            if (_indicadorPaginaText != null) _indicadorPaginaText.color = p.headerSubtitleColor;
            AplicarTemaFlecha(_btnAnterior, _bgBtnAnterior, _txtBtnAnterior, p);
            AplicarTemaFlecha(_btnSiguiente, _bgBtnSiguiente, _txtBtnSiguiente, p);

            Color fondoGraf = p.cardLockedBg;
            fondoGraf.a = 0.72f;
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
            pistaCol.a = 0.22f;
            for (int i = 0; i < TotalMeses; i++)
            {
                _columnasMes[i].pistaImg.color = pistaCol;
                _columnasMes[i].etiquetaMes.color = p.headerSubtitleColor;
            }

            AplicarTemaCelda(_celdaUltimoMes, p, ColorAcentoCopias);
            AplicarTemaCelda(_celdaAcumuladas, p, ColorAcentoAcumuladas);
            AplicarTemaCelda(_celdaIngresoNeto, p, ColorAcentoNeto);

            _notaComisionText.color = p.headerSubtitleColor;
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
