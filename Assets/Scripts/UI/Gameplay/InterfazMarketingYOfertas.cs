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
    /// Centro Comercial del Estudio (conectado al botón circular Marketing del dock inferior):
    /// - Pestaña 1: Ofertas y Rebajas (activa): permite aplicar descuentos (-20%, -35%, -50%, -75%)
    ///   a cualquier juego actualmente en venta o lanzar una Rebaja de Catálogo completa.
    /// - Pestaña 2: Agencias de Marketing (estructura lista para contratar agencias sobre el proyecto vigente).
    /// </summary>
    public class InterfazMarketingYOfertas : MonoBehaviour
    {
        public enum PestanaComercial
        {
            OfertasYRebajas = 0,
            AgenciasMarketing = 1
        }

        private class TarjetaOfertaJuegoUI
        {
            public CicloVentasActivo ciclo;
            public int descuentoElegido = 35;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtEstado;
            public TextMeshProUGUI txtPrecios;
            public TextMeshProUGUI txtStats;
            public readonly Button[] btnsDesc = new Button[4];
            public readonly Image[] bgsDesc = new Image[4];
            public readonly TextMeshProUGUI[] txtsDesc = new TextMeshProUGUI[4];
            public Button btnAplicar;
            public Image bgBtnAplicar;
            public TextMeshProUGUI txtBtnAplicar;
        }

        private class TarjetaAccionMarketingUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtMeta;
            public TextMeshProUGUI txtDesc;
            public Button boton;
            public Image bgBoton;
            public TextMeshProUGUI txtBoton;
            public bool ejecutada;
            public bool bloqueada;
            public bool advertenciaRiesgo;
        }

        private static readonly int[] NivelesDescuento = { 20, 35, 50, 75 };

        [Header("Referencias del Sistema")]
        [SerializeField] private VentasMensualesJuego ventasMensuales;
        [SerializeField] private SistemaMarketingYFerias sistemaMarketing;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;
        private Image _divisorHeader;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtResumenSuperior;

        private readonly Button[] _btnsTab = new Button[2];
        private readonly Image[] _bgsTab = new Image[2];
        private readonly TextMeshProUGUI[] _txtsTab = new TextMeshProUGUI[2];

        // Panel 1: Ofertas y Rebajas
        private GameObject _panelOfertas;
        private Image _bgBarraCatalogo;
        private TextMeshProUGUI _txtResumenCatalogo;
        private Button _btnRebajaCatalogo;
        private Image _bgBtnRebajaCatalogo;
        private TextMeshProUGUI _txtBtnRebajaCatalogo;
        private Image _bgScrollOfertas;
        private RectTransform _contentOfertas;
        private TextMeshProUGUI _txtSinJuegosVenta;
        private readonly List<TarjetaOfertaJuegoUI> _tarjetasOfertas = new List<TarjetaOfertaJuegoUI>();
        private readonly Dictionary<string, int> _descuentoSeleccionadoPorJuego = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Panel 2: Campañas de Marketing, Hitos de Desarrollo y Ferias
        private GameObject _panelMarketing;
        private GameObject _panelSinProyectoMkt;
        private Image _bgSinProyectoMkt;
        private TextMeshProUGUI _txtTituloSinProy;
        private TextMeshProUGUI _txtDescSinProy;

        private GameObject _panelConProyectoMkt;
        private Image _bgBarraProyectoMkt;
        private TextMeshProUGUI _txtNombreProyMkt;
        private TextMeshProUGUI _txtStatsProyMkt;
        private Image _trackHypeMkt;
        private RectTransform _fillHypeMktRect;
        private Image _fillHypeMktImg;
        private TextMeshProUGUI _txtHypeProyMkt;

        private Image _bgColCanales;
        private TextMeshProUGUI _txtHeaderCanales;
        private RectTransform _contentCanales;
        private readonly List<TarjetaAccionMarketingUI> _tarjetasCanales = new List<TarjetaAccionMarketingUI>();

        private Image _bgColHitos;
        private TextMeshProUGUI _txtHeaderHitos;
        private RectTransform _contentHitos;
        private readonly List<TarjetaAccionMarketingUI> _tarjetasHitos = new List<TarjetaAccionMarketingUI>();
        private Image _bgCajaFerias;
        private TextMeshProUGUI _txtTituloFerias;
        private TextMeshProUGUI _txtEstadoFerias;
        private TextMeshProUGUI _txtHistorialMkt;

        // Footer
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;
        private TextMeshProUGUI _txtFeedback;

        private PestanaComercial _pestanaActual = PestanaComercial.OfertasYRebajas;
        private string _mensajeFeedback = "";
        private bool _feedbackError;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _pausadoAntes;
        private TimeControlManager.TimeSpeedState _velAntes = TimeControlManager.TimeSpeedState.Speed1x;

        public bool EstaAbierto => _estaAbierto;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
            if (ventasMensuales != null)
            {
                ventasMensuales.OnListaCiclosActualizada -= HandleVentasActualizadas;
                ventasMensuales.OnListaCiclosActualizada += HandleVentasActualizadas;
            }
            if (sistemaMarketing != null)
            {
                sistemaMarketing.OnMarketingActualizado -= HandleVentasActualizadas;
                sistemaMarketing.OnMarketingActualizado += HandleVentasActualizadas;
            }
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (ventasMensuales != null) ventasMensuales.OnListaCiclosActualizada -= HandleVentasActualizadas;
            if (sistemaMarketing != null) sistemaMarketing.OnMarketingActualizado -= HandleVentasActualizadas;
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
            if (esc) CerrarInterfaz();
        }

        private void ResolverReferencias()
        {
            if (ventasMensuales == null) ventasMensuales = GetComponent<VentasMensualesJuego>() ?? FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            if (sistemaMarketing == null) sistemaMarketing = GetComponent<SistemaMarketingYFerias>() ?? FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private void HandleVentasActualizadas()
        {
            if (_uiConstruida && _estaAbierto) RefrescarTodo();
        }

        public void AbrirInterfaz(TMP_FontAsset fuente = null, PestanaComercial pestanaInicial = PestanaComercial.OfertasYRebajas)
        {
            ResolverReferencias();
            if (fuente != null) _fuenteUI = fuente;

            if (!_uiConstruida)
            {
                ConstruirUI();
                _uiConstruida = true;
            }

            _pestanaActual = pestanaInicial;

            if (!_estaAbierto && timeControlManager != null)
            {
                _pausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
                _velAntes = timeControlManager.CurrentSpeedState;
                if (!_pausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _mensajeFeedback = "";
            _feedbackError = false;
            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarTodo();
        }

        public void CerrarInterfaz()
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

            if (timeControlManager != null && !_pausadoAntes)
            {
                timeControlManager.SetSpeedState(_velAntes != TimeControlManager.TimeSpeedState.Paused
                    ? _velAntes
                    : TimeControlManager.TimeSpeedState.Speed1x);
            }
        }

        // =====================================================================
        // ACCIONES DE OFERTAS
        // =====================================================================

        private void SeleccionarDescuentoJuego(string idJuego, int porcentaje)
        {
            _descuentoSeleccionadoPorJuego[idJuego] = porcentaje;
            RefrescarTodo();
        }

        private void OnClickActivarOfertaIndividual(CicloVentasActivo ciclo)
        {
            if (ciclo == null || ventasMensuales == null) return;
            int desc = _descuentoSeleccionadoPorJuego.TryGetValue(ciclo.idJuego, out int d) ? d : 35;

            if (ventasMensuales.ActivarOfertaTemporal(ciclo.idJuego, desc, out string msg))
            {
                _mensajeFeedback = msg;
                _feedbackError = false;
            }
            else
            {
                _mensajeFeedback = msg;
                _feedbackError = true;
            }
            RefrescarTodo();
        }

        private void OnClickRebajaCatalogo()
        {
            if (ventasMensuales == null || ventasMensuales.CiclosActivos == null) return;
            int aplicados = 0;
            for (int i = 0; i < ventasMensuales.CiclosActivos.Count; i++)
            {
                CicloVentasActivo c = ventasMensuales.CiclosActivos[i];
                if (c != null && ventasMensuales.PuedeActivarOferta(c, out _))
                {
                    if (ventasMensuales.ActivarOfertaTemporal(c.idJuego, 35, out _))
                    {
                        aplicados++;
                    }
                }
            }

            if (aplicados > 0)
            {
                _mensajeFeedback = $"¡Rebaja de Catálogo (-35%) activada en {aplicados} juego{(aplicados == 1 ? "" : "s")}!";
                _feedbackError = false;
            }
            else
            {
                _mensajeFeedback = "Ningún juego en venta está elegible para una nueva oferta este mes (espera cooldown).";
                _feedbackError = true;
            }
            RefrescarTodo();
        }

        // =====================================================================
        // CONSTRUCCIÓN UI PANTALLA COMPLETA
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaMarketingYOfertas", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _fondoPantalla = _root.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(_root.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f); sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f); sRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject layout = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layout.transform.SetParent(_root.transform, false);
            EstirarRect(layout.GetComponent<RectTransform>(), 24f, 18f, 24f, 16f);
            VerticalLayoutGroup mainVlg = layout.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 10f;
            mainVlg.childControlWidth = true; mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true; mainVlg.childForceExpandHeight = false;

            // 1. Header
            GameObject header = CrearFilaH(layout.transform, "Header", 50f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            hIzq.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f; hv.childControlWidth = true; hv.childControlHeight = true; hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "ÁREA COMERCIAL • OFERTAS, REBAJAS Y CAMPAÑAS DE MARKETING", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtMigas.gameObject, 15f);
            _txtTitulo = CrearTexto(hIzq.transform, "Tit", "Marketing y Ofertas Comerciales", 21f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitulo.gameObject, 28f);

            _txtResumenSuperior = CrearTexto(header.transform, "ResSup", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement rsLe = _txtResumenSuperior.gameObject.AddComponent<LayoutElement>();
            rsLe.preferredWidth = 380f; rsLe.minHeight = 32f; rsLe.preferredHeight = 32f;

            GameObject div = new GameObject("Divisor", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(layout.transform, false);
            FijarAlto(div, 1.5f);
            _divisorHeader = div.GetComponent<Image>();
            _divisorHeader.raycastTarget = false;

            // 2. Dos Pestañas: Ofertas y Rebajas | Agencias de Marketing
            GameObject tabsRow = CrearFilaH(layout.transform, "BarraTabs", 36f, 10f);
            CrearBotonFlexible(tabsRow.transform, "TabOfertas", "1. OFERTAS Y REBAJAS DE CATÁLOGO", 36f, () =>
            {
                _pestanaActual = PestanaComercial.OfertasYRebajas;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnsTab[0], out _bgsTab[0], out _txtsTab[0]);

            CrearBotonFlexible(tabsRow.transform, "TabMarketing", "2. CAMPAÑAS, HITOS Y FERIAS", 36f, () =>
            {
                _pestanaActual = PestanaComercial.AgenciasMarketing;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnsTab[1], out _bgsTab[1], out _txtsTab[1]);

            // 3. Contenedor Central
            GameObject body = new GameObject("ContenedorCentral", typeof(RectTransform), typeof(LayoutElement));
            body.transform.SetParent(layout.transform, false);
            LayoutElement bLe = body.GetComponent<LayoutElement>();
            bLe.minHeight = 260f; bLe.preferredHeight = 0f; bLe.flexibleHeight = 1f;

            // Panel 1: Ofertas
            _panelOfertas = new GameObject("PanelOfertas", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelOfertas.transform.SetParent(body.transform, false);
            EstirarRect(_panelOfertas.GetComponent<RectTransform>());
            VerticalLayoutGroup poVlg = _panelOfertas.GetComponent<VerticalLayoutGroup>();
            poVlg.spacing = 8f; poVlg.childControlWidth = true; poVlg.childControlHeight = true;
            poVlg.childForceExpandWidth = true; poVlg.childForceExpandHeight = false;

            // Barra de Oferta de Catálogo
            GameObject barraCat = new GameObject("BarraCatalogo", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            barraCat.transform.SetParent(_panelOfertas.transform, false);
            FijarAlto(barraCat, 46f);
            _bgBarraCatalogo = barraCat.GetComponent<Image>();
            HorizontalLayoutGroup bcHlg = barraCat.GetComponent<HorizontalLayoutGroup>();
            bcHlg.padding = new RectOffset(14, 12, 6, 6); bcHlg.spacing = 12f;
            bcHlg.childAlignment = TextAnchor.MiddleLeft;
            bcHlg.childControlWidth = true; bcHlg.childControlHeight = true;
            bcHlg.childForceExpandWidth = false; bcHlg.childForceExpandHeight = false;

            _txtResumenCatalogo = CrearTexto(barraCat.transform, "ResCat", "", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            _txtResumenCatalogo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(barraCat.transform, "BtnRebajaAll", "REBAJA DE CATÁLOGO (-35% A TODOS)", 260f, 32f, OnClickRebajaCatalogo,
                out _btnRebajaCatalogo, out _bgBtnRebajaCatalogo, out _txtBtnRebajaCatalogo);

            // Scroll 2 columnas de juegos en venta
            GameObject scrollObj = new GameObject("ScrollOfertas", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(_panelOfertas.transform, false);
            LayoutElement scLe = scrollObj.GetComponent<LayoutElement>();
            scLe.minHeight = 180f; scLe.preferredHeight = 0f; scLe.flexibleHeight = 1f;
            _bgScrollOfertas = scrollObj.GetComponent<Image>();

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(scrollObj.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>(), 10f, 10f, 10f, 10f);

            GameObject cnt = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cnt.transform.SetParent(vp.transform, false);
            _contentOfertas = cnt.GetComponent<RectTransform>();
            _contentOfertas.anchorMin = new Vector2(0f, 1f); _contentOfertas.anchorMax = new Vector2(1f, 1f);
            _contentOfertas.pivot = new Vector2(0.5f, 1f); _contentOfertas.anchoredPosition = Vector2.zero; _contentOfertas.sizeDelta = Vector2.zero;
            VerticalLayoutGroup cntVlg = cnt.GetComponent<VerticalLayoutGroup>();
            cntVlg.spacing = 8f; cntVlg.padding = new RectOffset(2, 2, 2, 8);
            cntVlg.childControlWidth = true; cntVlg.childControlHeight = true;
            cntVlg.childForceExpandWidth = true; cntVlg.childForceExpandHeight = false;
            cnt.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>(); sr.content = _contentOfertas;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 36f;

            _txtSinJuegosVenta = CrearTexto(_contentOfertas, "SinVenta",
                "No tienes juegos activos en venta en este momento.\nLanza un videojuego para poder gestionar sus ofertas y rebajas aquí.",
                13f, FontStyles.Italic, TextAlignmentOptions.Center);
            _txtSinJuegosVenta.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtSinJuegosVenta.gameObject, 120f);

            // Panel 2: Campañas de Publicidad, Hitos de Desarrollo y Ferias
            ConstruirPanelCampanasYFerias(body.transform);

            // 4. Footer fijo (sin estirarse)
            GameObject footer = CrearFilaH(layout.transform, "Footer", 42f, 12f);
            _txtFeedback = CrearTexto(footer.transform, "Feedback", "", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtFeedback.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnCerrar", "CERRAR (ESC)", 155f, 38f, CerrarInterfaz,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            _root.SetActive(false);
        }

        private TarjetaOfertaJuegoUI CrearTarjetaOferta(Transform parent, CicloVentasActivo ciclo)
        {
            int descElegido = _descuentoSeleccionadoPorJuego.TryGetValue(ciclo.idJuego, out int d) ? d : 35;
            var ui = new TarjetaOfertaJuegoUI { ciclo = ciclo, descuentoElegido = descElegido };

            GameObject card = new GameObject($"Oferta_{ciclo.idJuego}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cLe = card.GetComponent<LayoutElement>();
            cLe.minWidth = 0f; cLe.preferredWidth = 0f; cLe.flexibleWidth = 1f;
            cLe.minHeight = 114f; cLe.preferredHeight = 114f; cLe.flexibleHeight = 0f;
            ui.fondo = card.GetComponent<Image>();

            GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fr = franja.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f); fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f); fr.sizeDelta = new Vector2(4f, 0f);
            ui.franja = franja.GetComponent<Image>(); franja.GetComponent<Image>().raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 8f, 10f, 8f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 4f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            // Fila 1: Título + Estado
            GameObject r1 = CrearFilaH(inner.transform, "R1", 20f, 8f);
            ui.txtTitulo = CrearTexto(r1.transform, "Tit", ciclo.nombreJuego, 13.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.enableAutoSizing = true; ui.txtTitulo.fontSizeMin = 10f; ui.txtTitulo.fontSizeMax = 13.5f;
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string estTxt = ciclo.porcentajeOfertaActiva > 0
                ? $"EN OFERTA (-{ciclo.porcentajeOfertaActiva}%)"
                : $"Mes {ciclo.mesActual} • {ciclo.etiquetaEstadoCiclo}";
            ui.txtEstado = CrearTexto(r1.transform, "Est", estTxt, 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtEstado.gameObject.AddComponent<LayoutElement>().preferredWidth = 180f;

            // Fila 2: Precios + Repunte proyectado
            float precioRebajado = Mathf.Max(1f, ciclo.precioVenta * (1f - (descElegido / 100f)));
            int repuntePct = VentasMensualesJuego.CalcularRepunteEstimadoOfertaPorcentaje(ciclo, descElegido);
            string preciosTxt = ciclo.precioVenta <= 9f
                ? "Modelo Free-to-Play (no aplica rebaja de precio base)"
                : $"Precio normal: ${ciclo.precioVenta:0}  →  Con -{descElegido}%: ${precioRebajado:0.##} USD  (Demanda est.: +{repuntePct}%)";
            ui.txtPrecios = CrearTexto(inner.transform, "Precios", preciosTxt, 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(ui.txtPrecios.gameObject, 17f);

            // Fila 3: Stats
            ui.txtStats = CrearTexto(inner.transform, "Stats",
                $"Nota: {ciclo.notaFinal}/100  •  Vendidas: {ciclo.ventasAcumuladas:N0}  •  Neto: ${ciclo.ingresosNetosAcumulados:N0}  •  Bugs vivos: {ciclo.bugsRestantes}",
                10f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(ui.txtStats.gameObject, 16f);

            // Fila 4: Selector de descuento (-20/-35/-50/-75) + Botón Activar
            GameObject r4 = CrearFilaH(inner.transform, "R4", 28f, 6f);
            string motivo = "No disponible";
            bool puede = ventasMensuales != null && ventasMensuales.PuedeActivarOferta(ciclo, out motivo);

            for (int dIdx = 0; dIdx < NivelesDescuento.Length; dIdx++)
            {
                int pct = NivelesDescuento[dIdx];
                string idCap = ciclo.idJuego;
                CrearBoton(r4.transform, $"Desc_{pct}", $"-{pct}%", 54f, 26f, () => SeleccionarDescuentoJuego(idCap, pct),
                    out ui.btnsDesc[dIdx], out ui.bgsDesc[dIdx], out ui.txtsDesc[dIdx]);
                ui.btnsDesc[dIdx].interactable = puede;
            }

            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(r4.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;

            string txtBtn = puede ? $"ACTIVAR -{descElegido}%" : motivo;
            CicloVentasActivo capCiclo = ciclo;
            CrearBoton(r4.transform, "BtnAplicar", txtBtn, 168f, 26f, () => OnClickActivarOfertaIndividual(capCiclo),
                out ui.btnAplicar, out ui.bgBtnAplicar, out ui.txtBtnAplicar);
            ui.txtBtnAplicar.enableAutoSizing = true; ui.txtBtnAplicar.fontSizeMin = 8.5f; ui.txtBtnAplicar.fontSizeMax = 10.5f;
            ui.btnAplicar.interactable = puede;

            return ui;
        }

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            _panelOfertas.SetActive(_pestanaActual == PestanaComercial.OfertasYRebajas);
            _panelMarketing.SetActive(_pestanaActual == PestanaComercial.AgenciasMarketing);

            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            int activos = ventasMensuales != null && ventasMensuales.CiclosActivos != null ? ventasMensuales.CiclosActivos.Count : 0;
            _txtResumenSuperior.text = $"${usd:N0} USD  •  {activos} juego{(activos == 1 ? "" : "s")} en venta";

            // Reconstruir tarjetas de ofertas en 2 columnas
            for (int i = _contentOfertas.childCount - 1; i >= 0; i--)
            {
                GameObject ch = _contentOfertas.GetChild(i).gameObject;
                if (ch == _txtSinJuegosVenta.gameObject) continue;
                Destroy(ch);
            }
            _tarjetasOfertas.Clear();

            var lista = ventasMensuales != null ? ventasMensuales.CiclosActivos : null;
            int total = lista != null ? lista.Count : 0;
            int elegiblesOferta = 0;
            int enOfertaAhora = 0;

            if (lista != null)
            {
                for (int i = 0; i < lista.Count; i++)
                {
                    if (lista[i] == null) continue;
                    if (lista[i].porcentajeOfertaActiva > 0) enOfertaAhora++;
                    if (ventasMensuales.PuedeActivarOferta(lista[i], out _)) elegiblesOferta++;
                }
            }

            _txtResumenCatalogo.text = $"Juegos en venta: {total}  •  Con oferta activa este mes: {enOfertaAhora}  •  Listos para rebaja: {elegiblesOferta}";
            _btnRebajaCatalogo.interactable = elegiblesOferta > 0;
            _txtSinJuegosVenta.gameObject.SetActive(total == 0);

            if (total > 0)
            {
                for (int i = 0; i < total; i += 2)
                {
                    GameObject row = new GameObject($"FilaOferta_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                    row.transform.SetParent(_contentOfertas, false);
                    row.GetComponent<LayoutElement>().flexibleHeight = 0f;
                    HorizontalLayoutGroup rHlg = row.GetComponent<HorizontalLayoutGroup>();
                    rHlg.spacing = 8f; rHlg.childAlignment = TextAnchor.UpperCenter;
                    rHlg.childControlWidth = true; rHlg.childControlHeight = true;
                    rHlg.childForceExpandWidth = true; rHlg.childForceExpandHeight = false;

                    _tarjetasOfertas.Add(CrearTarjetaOferta(row.transform, lista[i]));
                    if (i + 1 < total)
                    {
                        _tarjetasOfertas.Add(CrearTarjetaOferta(row.transform, lista[i + 1]));
                    }
                    else
                    {
                        GameObject sp = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
                        sp.transform.SetParent(row.transform, false);
                        LayoutElement spLe = sp.GetComponent<LayoutElement>();
                        spLe.minWidth = 0f; spLe.preferredWidth = 0f; spLe.flexibleWidth = 1f;
                        spLe.minHeight = 114f; spLe.preferredHeight = 114f; spLe.flexibleHeight = 0f;
                    }
                }
            }

            _txtFeedback.text = _mensajeFeedback;
            RefrescarPanelCampanasYFerias();
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentOfertas);
            if (_contentCanales != null) LayoutRebuilder.ForceRebuildLayoutImmediate(_contentCanales);
            if (_contentHitos != null) LayoutRebuilder.ForceRebuildLayoutImmediate(_contentHitos);
            AplicarTemaVisual();
        }

        private void ConstruirPanelCampanasYFerias(Transform parent)
        {
            _panelMarketing = new GameObject("PanelCampanasYFerias", typeof(RectTransform));
            _panelMarketing.transform.SetParent(parent, false);
            EstirarRect(_panelMarketing.GetComponent<RectTransform>());

            // Estado A: Sin proyecto propio en desarrollo
            _panelSinProyectoMkt = new GameObject("SinProyectoMkt", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            _panelSinProyectoMkt.transform.SetParent(_panelMarketing.transform, false);
            EstirarRect(_panelSinProyectoMkt.GetComponent<RectTransform>());
            _bgSinProyectoMkt = _panelSinProyectoMkt.GetComponent<Image>();
            VerticalLayoutGroup sv = _panelSinProyectoMkt.GetComponent<VerticalLayoutGroup>();
            sv.padding = new RectOffset(40, 40, 40, 40); sv.spacing = 10f;
            sv.childAlignment = TextAnchor.MiddleCenter;
            sv.childControlWidth = true; sv.childControlHeight = true; sv.childForceExpandHeight = false;

            _txtTituloSinProy = CrearTexto(_panelSinProyectoMkt.transform, "TitSinProy", "Sin Proyecto Propio en Desarrollo", 20f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_txtTituloSinProy.gameObject, 28f);
            _txtDescSinProy = CrearTexto(_panelSinProyectoMkt.transform, "DescSinProy", "", 13f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtDescSinProy.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtDescSinProy.gameObject, 80f);

            // Estado B: Con proyecto propio en desarrollo
            _panelConProyectoMkt = new GameObject("ConProyectoMkt", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelConProyectoMkt.transform.SetParent(_panelMarketing.transform, false);
            EstirarRect(_panelConProyectoMkt.GetComponent<RectTransform>());
            VerticalLayoutGroup cv = _panelConProyectoMkt.GetComponent<VerticalLayoutGroup>();
            cv.spacing = 8f; cv.childControlWidth = true; cv.childControlHeight = true;
            cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;

            // Barra superior del proyecto activo + barra de Hype en vivo
            GameObject barraProy = new GameObject("BarraProyectoMkt", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            barraProy.transform.SetParent(_panelConProyectoMkt.transform, false);
            FijarAlto(barraProy, 64f);
            _bgBarraProyectoMkt = barraProy.GetComponent<Image>();
            VerticalLayoutGroup bpv = barraProy.GetComponent<VerticalLayoutGroup>();
            bpv.padding = new RectOffset(14, 14, 8, 8); bpv.spacing = 5f;
            bpv.childControlWidth = true; bpv.childControlHeight = true; bpv.childForceExpandHeight = false;

            GameObject rowInfo = CrearFilaH(barraProy.transform, "RowInfo", 20f, 10f);
            _txtNombreProyMkt = CrearTexto(rowInfo.transform, "NomProy", "", 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtNombreProyMkt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            _txtStatsProyMkt = CrearTexto(rowInfo.transform, "StatsProy", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            _txtStatsProyMkt.gameObject.AddComponent<LayoutElement>().preferredWidth = 420f;

            GameObject rowHype = CrearFilaH(barraProy.transform, "RowHype", 18f, 10f);
            GameObject track = new GameObject("TrackHype", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(rowHype.transform, false);
            LayoutElement trLe = track.GetComponent<LayoutElement>();
            trLe.flexibleWidth = 1f; trLe.minHeight = 12f; trLe.preferredHeight = 12f;
            _trackHypeMkt = track.GetComponent<Image>();

            GameObject fill = new GameObject("FillHype", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            _fillHypeMktRect = fill.GetComponent<RectTransform>();
            _fillHypeMktRect.anchorMin = Vector2.zero; _fillHypeMktRect.anchorMax = new Vector2(0.2f, 1f);
            _fillHypeMktRect.offsetMin = Vector2.zero; _fillHypeMktRect.offsetMax = Vector2.zero;
            _fillHypeMktImg = fill.GetComponent<Image>();

            _txtHypeProyMkt = CrearTexto(rowHype.transform, "TxtHype", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            _txtHypeProyMkt.gameObject.AddComponent<LayoutElement>().preferredWidth = 310f;

            // Dos columnas lado a lado: Izq = Medios y Publicidad | Der = Hitos y Ferias
            GameObject cols = new GameObject("ColsMarketing", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            cols.transform.SetParent(_panelConProyectoMkt.transform, false);
            cols.GetComponent<LayoutElement>().flexibleHeight = 1f;
            HorizontalLayoutGroup ch = cols.GetComponent<HorizontalLayoutGroup>();
            ch.spacing = 10f; ch.childControlWidth = true; ch.childControlHeight = true;
            ch.childForceExpandWidth = true; ch.childForceExpandHeight = true;

            CrearColumnaScrollMarketing(cols.transform, "ColCanales", "MEDIOS Y PUBLICIDAD EN VIVO", out _bgColCanales, out _txtHeaderCanales, out _contentCanales);
            CrearColumnaScrollMarketing(cols.transform, "ColHitos", "HITOS DE DESARROLLO Y ESCENARIOS", out _bgColHitos, out _txtHeaderHitos, out _contentHitos);
        }

        private void CrearColumnaScrollMarketing(
            Transform parent, string nombre, string titulo,
            out Image bgCol, out TextMeshProUGUI txtHeader, out RectTransform contentRt)
        {
            GameObject col = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            col.GetComponent<LayoutElement>().flexibleWidth = 1f;
            bgCol = col.GetComponent<Image>();
            VerticalLayoutGroup v = col.GetComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(10, 10, 10, 10); v.spacing = 8f;
            v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            txtHeader = CrearTexto(col.transform, "Header", titulo, 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(txtHeader.gameObject, 18f);

            GameObject scroll = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scroll.transform.SetParent(col.transform, false);
            scroll.GetComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(scroll.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>());

            GameObject cnt = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cnt.transform.SetParent(vp.transform, false);
            contentRt = cnt.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f); contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f); contentRt.anchoredPosition = Vector2.zero; contentRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup cv = cnt.GetComponent<VerticalLayoutGroup>();
            cv.spacing = 7f; cv.padding = new RectOffset(0, 4, 0, 6);
            cv.childControlWidth = true; cv.childControlHeight = true;
            cv.childForceExpandWidth = true; cv.childForceExpandHeight = false;
            cnt.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scroll.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>(); sr.content = contentRt;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 32f;
        }

        private void RefrescarPanelCampanasYFerias()
        {
            if (_panelMarketing == null) return;
            if (sistemaMarketing == null)
            {
                sistemaMarketing = FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            }

            VideoJuegos.DatosProyectoVideojuego proy = null;
            string motivo = "No tienes ningún videojuego propio en desarrollo en este momento.";
            bool elegible = sistemaMarketing != null &&
                sistemaMarketing.HayProyectoElegibleParaMarketing(out proy, out motivo);

            _panelSinProyectoMkt.SetActive(!elegible);
            _panelConProyectoMkt.SetActive(elegible);

            if (!elegible)
            {
                _txtDescSinProy.text =
                    $"{motivo}\n\nInicia el desarrollo de un videojuego propio para lanzar campañas en Prensa, TV, Redes Sociales, Streamers o Compañía Global, publicar Teasers, Gameplay y Demos Jugables, y presentar tu juego en la Feria de Junio (Gamescom) o World Premiere de los GOTY.";
                return;
            }

            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            int mesActual = timeControlManager != null ? timeControlManager.CurrentMonth : 1;
            long saldo = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            float progreso = desarrolloManager != null ? desarrolloManager.ProgresoPorcentaje : 0f;
            int bugs = desarrolloManager != null ? desarrolloManager.BugsActuales : 0;
            int bugsProg = Mathf.Max(1, desarrolloManager != null ? desarrolloManager.BugsTotalesProgramados : 20);
            float ratioBugs = bugs / (float)bugsProg;

            EstadoMarketingProyecto mk = proy.marketingActivo ?? (proy.marketingActivo = new EstadoMarketingProyecto());
            float hypePct = Mathf.Clamp(proy.porcentajeHypeProyecto, 0f, 100f);
            float orgPct = proy.desgloseHype.porcentajeHypeOrganico;
            float mktPct = mk.deltaHypeMarketingPorcentaje;
            string signoMkt = mktPct >= 0f ? "+" : "";

            string tagGlobal = mk.tieneCompaniaGlobalActiva ? "  •  ★ CAMPAÑA GLOBAL ACTIVA (+25% HITOS/FERIAS)" : "";
            _txtNombreProyMkt.text = $"{proy.nombreVideojuego}  ({proy.siglaEscalaProduccion}){tagGlobal}";
            _txtStatsProyMkt.text = $"Avance: {progreso:0}%   •   Bugs actuales: {bugs}   •   Invertido Mkt: ${mk.inversionMarketingTotalUSD:N0}";
            _fillHypeMktRect.anchorMax = new Vector2(Mathf.Clamp01(hypePct / 100f), 1f);
            _txtHypeProyMkt.text = $"HYPE: {hypePct:0}%  (Orgánico {orgPct:0}%  {signoMkt}{mktPct:0.#}% Mkt)";

            // Limpiar listas
            for (int i = _contentCanales.childCount - 1; i >= 0; i--) Destroy(_contentCanales.GetChild(i).gameObject);
            for (int i = _contentHitos.childCount - 1; i >= 0; i--) Destroy(_contentHitos.GetChild(i).gameObject);
            _tarjetasCanales.Clear();
            _tarjetasHitos.Clear();
            _bgCajaFerias = null;

            // Columna Izquierda: 5 Medios y Publicidad
            for (int i = 0; i < SistemaMarketingYFerias.CatalogoCanales.Length; i++)
            {
                DefinicionCanalPublicidad def = SistemaMarketingYFerias.CatalogoCanales[i];
                bool ejecutada = mk.FueCanalEjecutado(def.tipo);
                bool dispAno = anoActual >= def.anoDesbloqueo;
                long costo = SistemaMarketingYFerias.CalcularCostoCanalUSD(def, proy.escalaProduccion);
                bool alcanza = saldo >= costo;

                string meta = def.esCampanaContinuaMensual
                    ? $"${costo:N0} USD  •  +{def.bonoHypeMin:0}–{def.bonoHypeMax:0}% + {def.bonoHypeMensualContinuo:0.#}%/mes"
                    : $"${costo:N0} USD  •  +{def.bonoHypeMin:0}–{def.bonoHypeMax:0}% Hype";
                if (!dispAno) meta = $"Disponible en {def.anoDesbloqueo}  •  ${costo:N0} USD";

                bool riesgo = def.evaluaBugsEnVivo && (progreso < 35f || (bugs >= 24 && ratioBugs > 0.45f));
                string desc = def.descripcion;
                if (riesgo && !ejecutada)
                {
                    desc += "  ⚠ Riesgo actual: avance bajo o demasiados bugs.";
                }

                string txtBtn = ejecutada
                    ? (def.esCampanaContinuaMensual ? "ACTIVA MENSUAL ✓" : "COMPLETADA ✓")
                    : (!dispAno ? $"AÑO {def.anoDesbloqueo}" : (alcanza ? "LANZAR CAMPAÑA" : "SIN FONDOS"));

                TipoCanalPublicidad capTipo = def.tipo;
                var card = CrearTarjetaAccionMarketing(_contentCanales, def.nombre, meta, desc, txtBtn,
                    interactable: !ejecutada && dispAno && alcanza,
                    ejecutada: ejecutada,
                    bloqueada: !dispAno || (!ejecutada && !alcanza),
                    advertencia: riesgo && !ejecutada,
                    onClick: () =>
                    {
                        if (sistemaMarketing.EjecutarCanalPublicidad(capTipo, out string msg, out float d))
                        {
                            _mensajeFeedback = msg;
                            _feedbackError = d < 0f;
                        }
                        else
                        {
                            _mensajeFeedback = msg;
                            _feedbackError = true;
                        }
                        RefrescarTodo();
                    });
                _tarjetasCanales.Add(card);
            }

            // Columna Derecha: 3 Hitos del Desarrollo
            for (int i = 0; i < SistemaMarketingYFerias.CatalogoHitos.Length; i++)
            {
                DefinicionHitoDesarrollo def = SistemaMarketingYFerias.CatalogoHitos[i];
                bool ejecutado = mk.FueHitoEjecutado(def.tipo);
                long costo = SistemaMarketingYFerias.CalcularCostoHitoUSD(def, proy.escalaProduccion);
                bool alcanza = saldo >= costo;

                bool muyTemprano = progreso < def.progresoMinimoSeguro;
                bool muchosBugs = def.evaluaBugsEnVivo && bugs >= 24 && ratioBugs > 0.45f;
                bool riesgo = !ejecutado && (muyTemprano || muchosBugs);

                string meta = $"${costo:N0} USD  •  {def.rangoOptimoTexto}";
                string desc = def.descripcion;
                if (riesgo)
                {
                    desc += muyTemprano
                        ? $"  ⚠ Avance actual {progreso:0}% (<{def.progresoMinimoSeguro:0}%): penalización de prensa."
                        : $"  ⚠ Tienes {bugs} bugs activos: riesgo de mala recepción.";
                }

                string txtBtn = ejecutado ? "PUBLICADO ✓" : (alcanza ? "PUBLICAR HITO" : "SIN FONDOS");
                TipoHitoDesarrollo capHito = def.tipo;
                var card = CrearTarjetaAccionMarketing(_contentHitos, def.nombre, meta, desc, txtBtn,
                    interactable: !ejecutado && alcanza,
                    ejecutada: ejecutado,
                    bloqueada: !ejecutado && !alcanza,
                    advertencia: riesgo,
                    onClick: () =>
                    {
                        if (sistemaMarketing.EjecutarHitoDesarrollo(capHito, out string msg, out float d))
                        {
                            _mensajeFeedback = msg;
                            _feedbackError = d < 0f;
                        }
                        else
                        {
                            _mensajeFeedback = msg;
                            _feedbackError = true;
                        }
                        RefrescarTodo();
                    });
                _tarjetasHitos.Add(card);
            }

            // Tarjeta informativa de Grandes Escenarios (Gamescom Junio & World Premiere GOTY) + Historial
            GameObject boxFerias = new GameObject("CajaEscenariosYHistorial", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            boxFerias.transform.SetParent(_contentHitos, false);
            boxFerias.GetComponent<LayoutElement>().flexibleHeight = 0f;
            _bgCajaFerias = boxFerias.GetComponent<Image>();
            VerticalLayoutGroup fv = boxFerias.GetComponent<VerticalLayoutGroup>();
            fv.padding = new RectOffset(12, 12, 10, 10); fv.spacing = 5f;
            fv.childControlWidth = true; fv.childControlHeight = true; fv.childForceExpandHeight = false;

            _txtTituloFerias = CrearTexto(boxFerias.transform, "TitFerias", "GRANDES ESCENARIOS (INVITACIONES AUTOMÁTICAS)", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTituloFerias.gameObject, 17f);

            string estJunio = mk.presentadoEnFeriaJunio
                ? "✓ Ya presentado en Gamescom (Junio)"
                : (mesActual <= 6 ? $"Próxima invitación: 12 de Junio ({anoActual})" : $"Próxima invitación: 12 de Junio ({anoActual + 1})");
            string estGoty = mk.presentadoEnWorldPremiereGoty
                ? "✓ Ya presentado en World Premiere (GOTY)"
                : $"Disponible en la Gala GOTY: 10 de Diciembre ({anoActual})";

            _txtEstadoFerias = CrearTexto(boxFerias.transform, "EstFerias",
                $"• Feria Gamescom (Junio): {estJunio}\n• World Premiere en los Game Awards (10 Dic): {estGoty} (50% OFF si nominas / GRATIS si ganas GOTY).",
                10.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _txtEstadoFerias.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtEstadoFerias.gameObject, 42f);

            string histTxt = mk.historialAcciones != null && mk.historialAcciones.Count > 0
                ? "Últimas acciones:\n• " + string.Join("\n• ", mk.historialAcciones.GetRange(0, Mathf.Min(4, mk.historialAcciones.Count)))
                : "Aún no has ejecutado campañas ni hitos para este proyecto.";
            _txtHistorialMkt = CrearTexto(boxFerias.transform, "HistMkt", histTxt, 10f, FontStyles.Italic, TextAlignmentOptions.Left);
            _txtHistorialMkt.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtHistorialMkt.gameObject, 66f);
        }

        private TarjetaAccionMarketingUI CrearTarjetaAccionMarketing(
            Transform parent, string titulo, string meta, string desc, string txtBtn,
            bool interactable, bool ejecutada, bool bloqueada, bool advertencia, Action onClick)
        {
            var ui = new TarjetaAccionMarketingUI
            {
                ejecutada = ejecutada,
                bloqueada = bloqueada,
                advertenciaRiesgo = advertencia
            };

            GameObject card = new GameObject($"CardMkt_{titulo}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minHeight = 92f; le.preferredHeight = 92f; le.flexibleHeight = 0f;
            ui.fondo = card.GetComponent<Image>();

            GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            fr.transform.SetParent(card.transform, false);
            RectTransform frRt = fr.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 0f); frRt.anchorMax = new Vector2(0f, 1f);
            frRt.pivot = new Vector2(0f, 0.5f); frRt.sizeDelta = new Vector2(4f, 0f);
            ui.franja = fr.GetComponent<Image>(); ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 7f, 10f, 7f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 4f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            GameObject top = CrearFilaH(inner.transform, "Top", 20f, 8f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            ui.txtMeta = CrearTexto(top.transform, "Meta", meta, 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtMeta.gameObject.AddComponent<LayoutElement>().preferredWidth = 220f;

            ui.txtDesc = CrearTexto(inner.transform, "Desc", desc, 10f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            ui.txtDesc.textWrappingMode = TextWrappingModes.Normal;
            ui.txtDesc.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject foot = CrearFilaH(inner.transform, "Foot", 26f, 6f);
            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(foot.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(foot.transform, "BtnAccion", txtBtn, 155f, 24f, onClick, out ui.boton, out ui.bgBoton, out ui.txtBoton);
            ui.boton.interactable = interactable;

            return ui;
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color fondo = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surf = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color card = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;
            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondo);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surf);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(card);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acento);

            _fondoPantalla.color = fondo;
            _franjaTop.color = acento;
            _divisorHeader.color = p.headerDividerColor;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtResumenSuperior.color = p.moneyGoldAccentColor;

            for (int i = 0; i < 2; i++)
            {
                bool act = (int)_pestanaActual == i;
                _bgsTab[i].color = act ? acento : surf;
                _txtsTab[i].color = act ? txtAcento : txtSurf;
            }

            _bgBarraCatalogo.color = surf;
            _txtResumenCatalogo.color = txtSurf;
            _bgBtnRebajaCatalogo.color = _btnRebajaCatalogo.interactable ? acento : card;
            _txtBtnRebajaCatalogo.color = _btnRebajaCatalogo.interactable ? txtAcento : t.textOnSecondary30Muted;

            _bgScrollOfertas.color = surf;
            _txtSinJuegosVenta.color = t.textOnSecondary30Muted;

            for (int i = 0; i < _tarjetasOfertas.Count; i++)
            {
                var c = _tarjetasOfertas[i];
                bool ofertaActiva = c.ciclo.porcentajeOfertaActiva > 0;
                c.fondo.color = ofertaActiva ? Color.Lerp(card, PotenciaGraficaHardware.ColorVerde, 0.14f) : card;
                c.franja.color = ofertaActiva ? PotenciaGraficaHardware.ColorVerde : acento;
                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtEstado.color = ofertaActiva ? PotenciaGraficaHardware.ColorVerde : acento;
                c.txtPrecios.color = p.moneyGoldAccentColor;
                c.txtStats.color = t.textOnSecondary30Muted;

                for (int d = 0; d < NivelesDescuento.Length; d++)
                {
                    bool sel = c.descuentoElegido == NivelesDescuento[d];
                    c.bgsDesc[d].color = sel ? acento : fondo;
                    c.txtsDesc[d].color = sel ? txtAcento : txtFondo;
                }

                c.bgBtnAplicar.color = c.btnAplicar.interactable ? acento : fondo;
                c.txtBtnAplicar.color = c.btnAplicar.interactable ? txtAcento : t.textOnSecondary30Muted;
            }

            if (_bgSinProyectoMkt != null) _bgSinProyectoMkt.color = surf;
            if (_txtTituloSinProy != null) _txtTituloSinProy.color = txtSurf;
            if (_txtDescSinProy != null) _txtDescSinProy.color = t.textOnSecondary30Muted;

            if (_bgBarraProyectoMkt != null) _bgBarraProyectoMkt.color = surf;
            if (_txtNombreProyMkt != null) _txtNombreProyMkt.color = txtSurf;
            if (_txtStatsProyMkt != null) _txtStatsProyMkt.color = p.moneyGoldAccentColor;
            if (_trackHypeMkt != null) _trackHypeMkt.color = fondo;
            if (_fillHypeMktImg != null) _fillHypeMktImg.color = acento;
            if (_txtHypeProyMkt != null) _txtHypeProyMkt.color = acento;

            if (_bgColCanales != null) _bgColCanales.color = surf;
            if (_txtHeaderCanales != null) _txtHeaderCanales.color = acento;
            if (_bgColHitos != null) _bgColHitos.color = surf;
            if (_txtHeaderHitos != null) _txtHeaderHitos.color = acento;

            AplicarTemaTarjetasMkt(_tarjetasCanales, fondo, card, acento, txtAcento, p.moneyGoldAccentColor, t.textOnSecondary30Muted);
            AplicarTemaTarjetasMkt(_tarjetasHitos, fondo, card, acento, txtAcento, p.moneyGoldAccentColor, t.textOnSecondary30Muted);

            if (_bgCajaFerias != null) _bgCajaFerias.color = card;
            if (_txtTituloFerias != null) _txtTituloFerias.color = p.moneyGoldAccentColor;
            if (_txtEstadoFerias != null) _txtEstadoFerias.color = MenuThemeController.ObtenerTextoContrastado(card);
            if (_txtHistorialMkt != null) _txtHistorialMkt.color = t.textOnSecondary30Muted;

            _bgBtnCerrar.color = card;
            _txtBtnCerrar.color = txtCard;
            _txtFeedback.color = _feedbackError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
        }

        private static void AplicarTemaTarjetasMkt(
            List<TarjetaAccionMarketingUI> lista,
            Color fondo, Color card, Color acento, Color txtAcento, Color oro, Color muted)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                var c = lista[i];
                if (c == null || c.fondo == null) continue;

                c.fondo.color = c.ejecutada
                    ? Color.Lerp(card, PotenciaGraficaHardware.ColorVerde, 0.14f)
                    : (c.advertenciaRiesgo ? Color.Lerp(card, PotenciaGraficaHardware.ColorAmarillo, 0.10f) : card);
                c.franja.color = c.ejecutada
                    ? PotenciaGraficaHardware.ColorVerde
                    : (c.advertenciaRiesgo ? PotenciaGraficaHardware.ColorAmarillo : (c.bloqueada ? muted : acento));

                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtMeta.color = c.bloqueada ? muted : oro;
                c.txtDesc.color = c.advertenciaRiesgo ? PotenciaGraficaHardware.ColorAmarillo : muted;

                c.bgBoton.color = c.ejecutada
                    ? PotenciaGraficaHardware.ColorVerde
                    : (c.boton.interactable ? acento : fondo);
                c.txtBoton.color = c.ejecutada
                    ? MenuThemeController.ObtenerTextoContrastado(PotenciaGraficaHardware.ColorVerde)
                    : (c.boton.interactable ? txtAcento : muted);
            }
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        private static void FijarAlto(GameObject go, float alto)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
        }

        private static GameObject CrearFilaH(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            FijarAlto(go, alto);
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido; tmp.fontSize = size; tmp.fontStyle = style; tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.NoWrap; tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string etiqueta, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minWidth = ancho; le.preferredWidth = ancho; le.flexibleWidth = 0f;
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }

        private void CrearBotonFlexible(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f; le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }
    }
}
