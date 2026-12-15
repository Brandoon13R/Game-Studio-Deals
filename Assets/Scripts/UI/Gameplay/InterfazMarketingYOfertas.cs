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

        private static readonly int[] NivelesDescuento = { 20, 35, 50, 75 };

        [Header("Referencias del Sistema")]
        [SerializeField] private VentasMensualesJuego ventasMensuales;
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

        // Panel 2: Agencias de Marketing (base preparada para siguiente expansión)
        private GameObject _panelMarketing;
        private Image _bgPanelMarketing;
        private TextMeshProUGUI _txtTituloMarketing;
        private TextMeshProUGUI _txtDescMarketing;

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
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (ventasMensuales != null) ventasMensuales.OnListaCiclosActualizada -= HandleVentasActualizadas;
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

            CrearBotonFlexible(tabsRow.transform, "TabMarketing", "2. AGENCIAS DE MARKETING (PRÓXIMAMENTE)", 36f, () =>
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

            // Panel 2: Agencias de Marketing (preparado para futura implementación)
            _panelMarketing = new GameObject("PanelAgenciasMarketing", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            _panelMarketing.transform.SetParent(body.transform, false);
            EstirarRect(_panelMarketing.GetComponent<RectTransform>());
            _bgPanelMarketing = _panelMarketing.GetComponent<Image>();
            VerticalLayoutGroup pmVlg = _panelMarketing.GetComponent<VerticalLayoutGroup>();
            pmVlg.padding = new RectOffset(40, 40, 40, 40); pmVlg.spacing = 12f;
            pmVlg.childAlignment = TextAnchor.MiddleCenter;
            pmVlg.childControlWidth = true; pmVlg.childControlHeight = true;
            pmVlg.childForceExpandHeight = false;

            _txtTituloMarketing = CrearTexto(_panelMarketing.transform, "TitMkt", "Agencias de Marketing Externas", 22f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_txtTituloMarketing.gameObject, 32f);
            _txtDescMarketing = CrearTexto(_panelMarketing.transform, "DescMkt",
                "Aquí podrás contratar compañías especializadas de marketing para impulsar el Hype y las pre-reservas del juego que tengas actualmente en desarrollo (tráilers, prensa global, ferias y campañas virales).\n\nMódulo listo para implementar en el siguiente paso.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtDescMarketing.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtDescMarketing.gameObject, 110f);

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
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentOfertas);
            AplicarTemaVisual();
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

            _bgPanelMarketing.color = surf;
            _txtTituloMarketing.color = txtSurf;
            _txtDescMarketing.color = t.textOnSecondary30Muted;

            _bgBtnCerrar.color = card;
            _txtBtnCerrar.color = txtCard;
            _txtFeedback.color = _feedbackError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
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
