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
    /// Controla la interfaz modal de Exclusividades del Estudio:
    /// - Barra lateral izquierda con 2 botones funcionando como pestañas:
    ///   1. Botón superior (OFRECIDAS): muestra a la derecha las exclusividades que ofrecen las empresas
    ///      (nombre, duración, pago en USD, puntos de investigación y botón ACEPTAR).
    ///   2. Botón inferior (FIRMADAS): muestra a la derecha las exclusividades que ya tenemos activas
    ///      con su duración, beneficios y botón CANCELAR (con advertencia de conflicto comercial).
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.cs (GameCreationModalPalette).
    /// </summary>
    public class InterfazExclusividades : MonoBehaviour
    {
        private enum PestanaExclusividad
        {
            Ofrecidas = 0,
            Firmadas = 1
        }

        private class TarjetaExclusividadUI
        {
            public GameObject root;
            public Image fondo;
            public Image franjaSuperior;
            public TextMeshProUGUI etiquetaEstado;
            public TextMeshProUGUI nombreEmpresaText;
            public TextMeshProUGUI duracionText;
            public Image dineroBg;
            public TextMeshProUGUI dineroText;
            public Image puntosBg;
            public TextMeshProUGUI puntosText;
            public Button botonAccion;
            public Image botonAccionBg;
            public TextMeshProUGUI botonAccionText;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private Exclusividad logicaExclusividad;
        [SerializeField] private MenuThemeController themeController;

        [Header("Recursos Visuales (Opcionales)")]
        [SerializeField] private TMP_FontAsset fuenteBold;
        [SerializeField] private TMP_FontAsset fuenteRegular;
        [SerializeField] private Sprite spriteTarjetaRedondeada;

        // Raíz y estructura base del modal
        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;

        // Encabezado
        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private TextMeshProUGUI _resumenHeaderText;

        // Barra lateral izquierda (2 botones funcionando como pestañas)
        private Image _sidebarFondoImage;
        private Button _btnTabOfrecidas;
        private Image _bgTabOfrecidas;
        private Image _franjaTabOfrecidas;
        private TextMeshProUGUI _txtTabOfrecidas;

        private Button _btnTabFirmadas;
        private Image _bgTabFirmadas;
        private Image _franjaTabFirmadas;
        private TextMeshProUGUI _txtTabFirmadas;

        // Pestaña 1: Exclusividades Ofrecidas
        private GameObject _panelOfrecidasObj;
        private TextMeshProUGUI _tituloSeccionOfrecidas;
        private Button _btnSimularOfertas;
        private Image _bgBtnSimularOfertas;
        private TextMeshProUGUI _txtBtnSimularOfertas;
        private GameObject _estadoVacioOfrecidasObj;
        private Image _estadoVacioOfrecidasBg;
        private TextMeshProUGUI _estadoVacioOfrecidasText;
        private GameObject _scrollOfrecidasObj;
        private Image _scrollOfrecidasBg;
        private RectTransform _gridOfrecidasContent;
        private readonly List<TarjetaExclusividadUI> _tarjetasOfrecidas = new List<TarjetaExclusividadUI>();

        // Pestaña 2: Exclusividades Firmadas (que ya tenemos)
        private GameObject _panelFirmadasObj;
        private TextMeshProUGUI _tituloSeccionFirmadas;
        private TextMeshProUGUI _estadoConfianzaFirmadasText;
        private GameObject _estadoVacioFirmadasObj;
        private Image _estadoVacioFirmadasBg;
        private TextMeshProUGUI _estadoVacioFirmadasText;
        private GameObject _scrollFirmadasObj;
        private Image _scrollFirmadasBg;
        private RectTransform _gridFirmadasContent;
        private readonly List<TarjetaExclusividadUI> _tarjetasFirmadas = new List<TarjetaExclusividadUI>();

        // Pie de página
        private TextMeshProUGUI _mensajeEstadoFooterText;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        private PestanaExclusividad _pestanaActiva = PestanaExclusividad.Ofrecidas;
        private int _cicloSimulacionHype = 0;
        private bool _uiConstruida;
        private bool _estaAbierto;

        private static readonly long[] FansSimulacionPrueba = { 5_500_000L, 6_500_000L, 7_500_000L, 9_500_000L };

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
            if (logicaExclusividad != null)
            {
                logicaExclusividad.OnExclusividadesActualizadas += HandleExclusividadesActualizadas;
            }
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
            if (logicaExclusividad != null)
            {
                logicaExclusividad.OnExclusividadesActualizadas -= HandleExclusividadesActualizadas;
            }
        }

        private void Update()
        {
            if (!_estaAbierto)
            {
                return;
            }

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
                CerrarInterfazExclusividades();
            }
        }

        private void ResolverReferencias()
        {
            if (logicaExclusividad == null)
            {
                logicaExclusividad = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>();
            }
            if (logicaExclusividad == null)
            {
                logicaExclusividad = gameObject.AddComponent<Exclusividad>();
            }

            if (themeController == null)
            {
                themeController = GetComponent<MenuThemeController>() ?? FindAnyObjectByType<MenuThemeController>();
            }
        }

        /// <summary>
        /// Abre el modal de Exclusividades (Ofrecidas y Firmadas).
        /// </summary>
        public void AbrirInterfazExclusividades(TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();

            if (fuenteReferencia != null)
            {
                if (fuenteBold == null) fuenteBold = fuenteReferencia;
                if (fuenteRegular == null) fuenteRegular = fuenteReferencia;
            }
            else if (fuenteBold == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null)
                {
                    fuenteBold = cualquierTmp.font;
                    if (fuenteRegular == null) fuenteRegular = cualquierTmp.font;
                }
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

            if (logicaExclusividad != null)
            {
                logicaExclusividad.LimpiarOfertasDeEmpresasInactivas();
            }

            ActualizarMensajeEstado("Revisa las exclusividades ofrecidas por las plataformas o consulta tus contratos activos.");
            CambiarPestana(PestanaExclusividad.Ofrecidas);
        }

        public void CerrarInterfazExclusividades()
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

        public void SeleccionarPestanaOfrecidas() => CambiarPestana(PestanaExclusividad.Ofrecidas);
        public void SeleccionarPestanaFirmadas() => CambiarPestana(PestanaExclusividad.Firmadas);

        private void CambiarPestana(PestanaExclusividad nuevaPestana)
        {
            _pestanaActiva = nuevaPestana;

            if (_panelOfrecidasObj != null)
            {
                _panelOfrecidasObj.SetActive(_pestanaActiva == PestanaExclusividad.Ofrecidas);
            }
            if (_panelFirmadasObj != null)
            {
                _panelFirmadasObj.SetActive(_pestanaActiva == PestanaExclusividad.Firmadas);
            }

            RefrescarContenidoCompleto();
            AplicarTemaVisual();
        }

        private void OnSimularOfertasClicked()
        {
            ResolverReferencias();
            if (logicaExclusividad == null) return;

            long fansPrueba = FansSimulacionPrueba[_cicloSimulacionHype % FansSimulacionPrueba.Length];
            _cicloSimulacionHype++;

            int anoActual = logicaExclusividad.ObtenerAnoActualJuego();
            StudioHUDController hud = FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            long fansEstudio = hud != null ? hud.FansTotalesEstudio : 0L;

            logicaExclusividad.GenerarOfertasPorHype(fansPrueba, notaUltimoJuego: 80, anoActual: anoActual, fansEstudioOverride: fansEstudio);
            float hypePct = logicaExclusividad.AyudaHype(fansPrueba);

            if (logicaExclusividad.ExclusividadDisponibles.Count == 0 && fansEstudio < 10_000L)
            {
                ActualizarMensajeEstado($"Sin ofertas ({anoActual}): necesitas al menos 10,000 fans permanentes del estudio (actual: {fansEstudio:N0}).");
            }
            else
            {
                ActualizarMensajeEstado($"Ofertas actualizadas ({anoActual}) • Fans Estudio: {fansEstudio:N0} • Hype: {hypePct:0}% ({logicaExclusividad.ExclusividadDisponibles.Count} ofertas).");
            }
        }

        private void OnAceptarOfertaClicked(int indiceOferta)
        {
            ResolverReferencias();
            if (logicaExclusividad == null) return;

            IReadOnlyList<Empresas> ofertas = logicaExclusividad.ExclusividadDisponibles;
            if (indiceOferta < 0 || indiceOferta >= ofertas.Count) return;

            Empresas oferta = ofertas[indiceOferta];
            string empresa = oferta.nombreEmpresa;
            float pago = oferta.pagoExclusividadUSD;
            int pts = oferta.pntInvestigacion;

            if (logicaExclusividad.AceptarExclusividad(indiceOferta))
            {
                ActualizarMensajeEstado($"¡Exclusividad firmada con {empresa}! Recibiste +${pago:N0} USD y +{pts} PTS.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void OnCancelarContratoClicked(int indiceFirmada)
        {
            ResolverReferencias();
            if (logicaExclusividad == null) return;

            IReadOnlyList<Empresas> firmadas = logicaExclusividad.ExclusividadFirmadas;
            if (indiceFirmada < 0 || indiceFirmada >= firmadas.Count) return;

            string empresa = firmadas[indiceFirmada].nombreEmpresa;
            if (logicaExclusividad.CancelarExclusividad(indiceFirmada))
            {
                int confianzaPct = Mathf.RoundToInt(logicaExclusividad.FactorConfianza * 100f);
                ActualizarMensajeEstado($"Contrato con {empresa} cancelado. Conflictos: {logicaExclusividad.ConflictosAcumulados} • Confianza comercial: {confianzaPct}%.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void HandleExclusividadesActualizadas()
        {
            if (_uiConstruida && _estaAbierto)
            {
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida)
            {
                AplicarTemaVisual();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN DE LA INTERFAZ MODAL
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parentCanvas = canvas != null ? canvas.transform : transform;
            Transform hudParent = parentCanvas.Find("StudioGameplayHUDPanel");
            if (hudParent != null)
            {
                parentCanvas = hudParent;
            }

            // 1. Velo oscuro semitransparente
            _modalRoot = new GameObject("PanelExclusividadesModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            // 2. Contenedor modal principal
            GameObject panel = new GameObject("VentanaExclusividades", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(1040f, 610f);
            panelRt.anchoredPosition = new Vector2(0f, -6f);
            _panelPrincipalImage = panel.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_panelPrincipalImage);

            // Franja superior de acento (4px)
            GameObject franja = new GameObject("FranjaSuperiorAcento", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform franjaRt = franja.GetComponent<RectTransform>();
            franjaRt.anchorMin = new Vector2(0f, 1f);
            franjaRt.anchorMax = new Vector2(1f, 1f);
            franjaRt.pivot = new Vector2(0.5f, 1f);
            franjaRt.sizeDelta = new Vector2(0f, 4f);
            franjaRt.anchoredPosition = Vector2.zero;
            _franjaSuperiorImage = franja.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Layout Vertical Principal
            GameObject layoutRoot = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutRoot.transform.SetParent(panel.transform, false);
            RectTransform layoutRt = layoutRoot.GetComponent<RectTransform>();
            layoutRt.anchorMin = Vector2.zero;
            layoutRt.anchorMax = Vector2.one;
            layoutRt.offsetMin = new Vector2(24f, 18f);
            layoutRt.offsetMax = new Vector2(-24f, -16f);

            VerticalLayoutGroup mainVlg = layoutRoot.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 3. Encabezado limpio
            ConstruirEncabezado(layoutRoot.transform);

            // Línea divisoria horizontal sutil
            GameObject dividerObj = new GameObject("LineaDivisoriaHeader", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            dividerObj.transform.SetParent(layoutRoot.transform, false);
            LayoutElement divLe = dividerObj.GetComponent<LayoutElement>();
            divLe.preferredHeight = 1.5f;
            divLe.minHeight = 1.5f;
            _lineaDivisoriaHeader = dividerObj.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 4. Área Central Dividida: Izquierda (2 botones-pestaña) + Derecha (Contenido activo)
            GameObject areaCentral = new GameObject("AreaCentralDividida", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            areaCentral.transform.SetParent(layoutRoot.transform, false);
            LayoutElement areaLe = areaCentral.GetComponent<LayoutElement>();
            areaLe.flexibleHeight = 1f;
            areaLe.minHeight = 400f;

            HorizontalLayoutGroup areaHlg = areaCentral.GetComponent<HorizontalLayoutGroup>();
            areaHlg.spacing = 16f;
            areaHlg.childControlWidth = true;
            areaHlg.childControlHeight = true;
            areaHlg.childForceExpandWidth = false;
            areaHlg.childForceExpandHeight = true;

            ConstruirBarraLateralIzquierda(areaCentral.transform);
            ConstruirColumnaContenidoDerecha(areaCentral.transform);

            // 5. Pie de página
            ConstruirBarraInferior(layoutRoot.transform);
        }

        private void ConstruirEncabezado(Transform parent)
        {
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(parent, false);
            LayoutElement headerLe = header.GetComponent<LayoutElement>();
            headerLe.preferredHeight = 68f;
            headerLe.minHeight = 68f;
            headerLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = header.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            GameObject leftCol = new GameObject("HeaderIzquierda", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            leftCol.transform.SetParent(header.transform, false);
            leftCol.GetComponent<LayoutElement>().flexibleWidth = 1f;

            VerticalLayoutGroup leftVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            leftVlg.spacing = 2f;
            leftVlg.childControlWidth = true;
            leftVlg.childControlHeight = true;
            leftVlg.childForceExpandWidth = true;
            leftVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(leftCol.transform, "MigasPan", "CONTRATOS Y PLATAFORMAS  •  EXCLUSIVIDADES", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _migasPanText.characterSpacing = 2.4f;
            _migasPanText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement migasLe = _migasPanText.gameObject.AddComponent<LayoutElement>();
            migasLe.preferredHeight = 16f;
            migasLe.minHeight = 16f;

            _tituloHeaderText = CrearTexto(leftCol.transform, "Titulo", "Exclusividades del Estudio", 22f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement titLe = _tituloHeaderText.gameObject.AddComponent<LayoutElement>();
            titLe.preferredHeight = 32f;
            titLe.minHeight = 32f;

            _subtituloHeaderText = CrearTexto(leftCol.transform, "Subtitulo", "Negocia contratos con fabricantes de consolas según el Hype de tus juegos", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _subtituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement subLe = _subtituloHeaderText.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 16f;
            subLe.minHeight = 16f;

            GameObject rightCol = new GameObject("HeaderDerecha", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            rightCol.transform.SetParent(header.transform, false);
            LayoutElement rightLe = rightCol.GetComponent<LayoutElement>();
            rightLe.preferredWidth = 340f;
            rightLe.flexibleWidth = 0f;

            VerticalLayoutGroup rightVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rightVlg.childAlignment = TextAnchor.MiddleRight;
            rightVlg.childControlWidth = true;
            rightVlg.childControlHeight = true;

            _resumenHeaderText = CrearTexto(rightCol.transform, "ResumenContratos", "Firmadas: 0  •  Confianza: 100%", 13.5f, FontStyles.Bold, TextAlignmentOptions.Right, usarBold: true);
        }

        private void ConstruirBarraLateralIzquierda(Transform parent)
        {
            GameObject sidebar = new GameObject("BarraLateralPestanas", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            sidebar.transform.SetParent(parent, false);
            LayoutElement sideLe = sidebar.GetComponent<LayoutElement>();
            sideLe.preferredWidth = 204f;
            sideLe.minWidth = 204f;
            sideLe.flexibleWidth = 0f;

            _sidebarFondoImage = sidebar.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_sidebarFondoImage);

            VerticalLayoutGroup vlg = sidebar.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 12, 12);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Botón 1 (Arriba): Exclusividades Ofrecidas
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Ofrecidas",
                "OFRECIDAS (0)\n<size=11>Ofertas recibidas</size>",
                out _btnTabOfrecidas,
                out _bgTabOfrecidas,
                out _franjaTabOfrecidas,
                out _txtTabOfrecidas);
            _btnTabOfrecidas.onClick.AddListener(SeleccionarPestanaOfrecidas);

            // Botón 2 (Abajo): Exclusividades que ya tenemos (Firmadas)
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Firmadas",
                "FIRMADAS (0)\n<size=11>Contratos activos</size>",
                out _btnTabFirmadas,
                out _bgTabFirmadas,
                out _franjaTabFirmadas,
                out _txtTabFirmadas);
            _btnTabFirmadas.onClick.AddListener(SeleccionarPestanaFirmadas);
        }

        private void CrearBotonPestanaLateral(
            Transform parent,
            string nombre,
            string texto,
            out Button btn,
            out Image bg,
            out Image franjaIzq,
            out TextMeshProUGUI label)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredHeight = 62f;
            le.minHeight = 62f;
            le.flexibleHeight = 0f;

            bg = go.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            btn = go.GetComponent<Button>();
            btn.targetGraphic = bg;

            GameObject strip = new GameObject("FranjaActiva", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(go.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0f);
            sRt.anchorMax = new Vector2(0f, 1f);
            sRt.pivot = new Vector2(0f, 0.5f);
            sRt.anchoredPosition = new Vector2(3f, 0f);
            sRt.sizeDelta = new Vector2(4f, -12f);
            franjaIzq = strip.GetComponent<Image>();
            franjaIzq.raycastTarget = false;

            label = CrearTexto(go.transform, "TextoPestana", texto, 13.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            label.textWrappingMode = TextWrappingModes.Normal;
            RectTransform lRt = label.rectTransform;
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = new Vector2(16f, 4f);
            lRt.offsetMax = new Vector2(-10f, -4f);
        }

        private void ConstruirColumnaContenidoDerecha(Transform parent)
        {
            GameObject colDer = new GameObject("ColumnaContenido", typeof(RectTransform), typeof(LayoutElement));
            colDer.transform.SetParent(parent, false);
            colDer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            ConstruirPanelOfrecidas(colDer.transform);
            ConstruirPanelFirmadas(colDer.transform);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 1: EXCLUSIVIDADES OFRECIDAS (DERECHA)
        // ---------------------------------------------------------------------
        private void ConstruirPanelOfrecidas(Transform parent)
        {
            _panelOfrecidasObj = new GameObject("Panel_Ofrecidas", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelOfrecidasObj.transform.SetParent(parent, false);
            EstirarRect(_panelOfrecidasObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelOfrecidasObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Cabecera de Ofrecidas + botón de prueba/búsqueda por Hype
            GameObject headerRow = new GameObject("CabeceraOfrecidas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelOfrecidasObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 30f;
            hrLe.minHeight = 30f;
            hrLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _tituloSeccionOfrecidas = CrearTexto(headerRow.transform, "TituloOfrecidas", "EXCLUSIVIDADES OFRECIDAS (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionOfrecidas.characterSpacing = 1.8f;
            _tituloSeccionOfrecidas.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(headerRow.transform, "BtnSimularOfertas", "Buscar ofertas (Hype)", 12f, FontStyles.Bold,
                out _btnSimularOfertas, out _bgBtnSimularOfertas, out _txtBtnSimularOfertas);
            _btnSimularOfertas.gameObject.AddComponent<LayoutElement>().preferredWidth = 176f;
            _btnSimularOfertas.onClick.AddListener(OnSimularOfertasClicked);

            // Zona de tarjetas ofrecidas
            GameObject zonaLista = new GameObject("ZonaMosaicoOfrecidas", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelOfrecidasObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f;
            zlLe.minHeight = 360f;

            _estadoVacioOfrecidasObj = new GameObject("EstadoVacioOfrecidas", typeof(RectTransform), typeof(Image));
            _estadoVacioOfrecidasObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioOfrecidasObj.GetComponent<RectTransform>());
            _estadoVacioOfrecidasBg = _estadoVacioOfrecidasObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioOfrecidasBg);

            _estadoVacioOfrecidasText = CrearTexto(
                _estadoVacioOfrecidasObj.transform,
                "TextoVacioOfrecidas",
                "Aún no tienes ofertas de exclusividad.\nCuando tu proyecto alcance al menos 50% de Hype (5,000,000 fans), las plataformas te enviarán propuestas.\nPuedes pulsar 'Buscar ofertas (Hype)' arriba para simular propuestas.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioOfrecidasText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform eoRt = _estadoVacioOfrecidasText.rectTransform;
            eoRt.anchorMin = Vector2.zero;
            eoRt.anchorMax = Vector2.one;
            eoRt.offsetMin = new Vector2(36f, 20f);
            eoRt.offsetMax = new Vector2(-36f, -20f);

            CrearScrollMosaico(zonaLista.transform, "ScrollMosaicoOfrecidas",
                out _scrollOfrecidasObj, out _scrollOfrecidasBg, out _gridOfrecidasContent);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 2: EXCLUSIVIDADES FIRMADAS / QUE YA TENEMOS (DERECHA)
        // ---------------------------------------------------------------------
        private void ConstruirPanelFirmadas(Transform parent)
        {
            _panelFirmadasObj = new GameObject("Panel_Firmadas", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelFirmadasObj.transform.SetParent(parent, false);
            EstirarRect(_panelFirmadasObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelFirmadasObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject headerRow = new GameObject("CabeceraFirmadas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelFirmadasObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 30f;
            hrLe.minHeight = 30f;
            hrLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _tituloSeccionFirmadas = CrearTexto(headerRow.transform, "TituloFirmadas", "EXCLUSIVIDADES FIRMADAS (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionFirmadas.characterSpacing = 1.8f;
            _tituloSeccionFirmadas.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _estadoConfianzaFirmadasText = CrearTexto(headerRow.transform, "ConfianzaComercial", "Confianza comercial: 100%", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            _estadoConfianzaFirmadasText.gameObject.AddComponent<LayoutElement>().preferredWidth = 280f;

            GameObject zonaLista = new GameObject("ZonaMosaicoFirmadas", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelFirmadasObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f;
            zlLe.minHeight = 360f;

            _estadoVacioFirmadasObj = new GameObject("EstadoVacioFirmadas", typeof(RectTransform), typeof(Image));
            _estadoVacioFirmadasObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioFirmadasObj.GetComponent<RectTransform>());
            _estadoVacioFirmadasBg = _estadoVacioFirmadasObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioFirmadasBg);

            _estadoVacioFirmadasText = CrearTexto(
                _estadoVacioFirmadasObj.transform,
                "TextoVacioFirmadas",
                "Todavía no tienes exclusividades firmadas.\nAbre la pestaña 'OFRECIDAS' a la izquierda para revisar propuestas y firmar un contrato.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioFirmadasText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform efRt = _estadoVacioFirmadasText.rectTransform;
            efRt.anchorMin = Vector2.zero;
            efRt.anchorMax = Vector2.one;
            efRt.offsetMin = new Vector2(36f, 20f);
            efRt.offsetMax = new Vector2(-36f, -20f);

            CrearScrollMosaico(zonaLista.transform, "ScrollMosaicoFirmadas",
                out _scrollFirmadasObj, out _scrollFirmadasBg, out _gridFirmadasContent);
        }

        private void CrearScrollMosaico(
            Transform parent,
            string nombre,
            out GameObject scrollObj,
            out Image scrollBg,
            out RectTransform gridContent)
        {
            scrollObj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(parent, false);
            EstirarRect(scrollObj.GetComponent<RectTransform>());
            scrollBg = scrollObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(scrollBg);

            ScrollRect scroll = scrollObj.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(12f, 12f);
            vpRt.offsetMax = new Vector2(-12f, -12f);

            GameObject content = new GameObject("MosaicoGridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            gridContent = content.GetComponent<RectTransform>();
            gridContent.anchorMin = new Vector2(0f, 1f);
            gridContent.anchorMax = new Vector2(1f, 1f);
            gridContent.pivot = new Vector2(0.5f, 1f);
            gridContent.anchoredPosition = Vector2.zero;
            gridContent.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = content.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(362f, 170f);
            glg.spacing = new Vector2(14f, 12f);
            glg.padding = new RectOffset(4, 4, 2, 2);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            glg.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = vpRt;
            scroll.content = gridContent;
        }

        private TarjetaExclusividadUI CrearTarjetaExclusividad(Transform parent, int indice, bool esOferta)
        {
            string prefijo = esOferta ? "OfertaCard" : "FirmadaCard";
            GameObject card = new GameObject($"{prefijo}_{indice + 1}", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(parent, false);

            Image bg = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);

            GameObject strip = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 3.5f);
            sRt.anchoredPosition = Vector2.zero;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject inner = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform iRt = inner.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(14f, 10f);
            iRt.offsetMax = new Vector2(-14f, -10f);

            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Fila superior: Etiqueta + Duración
            GameObject topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(inner.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 16f;

            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 8f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI estadoTxt = CrearTexto(topRow.transform, "Estado", esOferta ? "OFERTA DISPONIBLE" : "CONTRATO ACTIVO", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            estadoTxt.characterSpacing = 1.4f;
            estadoTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI duracionTxt = CrearTexto(topRow.transform, "Duracion", "Duración: 1 año", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            duracionTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 148f;

            // Nombre de la empresa
            TextMeshProUGUI nombreTxt = CrearTexto(inner.transform, "NombreEmpresa", "Empresa", 18.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            nombreTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            // Fila de métricas (Dinero USD + Puntos de Investigación)
            GameObject metricsRow = new GameObject("MetricasRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            metricsRow.transform.SetParent(inner.transform, false);
            metricsRow.GetComponent<LayoutElement>().preferredHeight = 46f;

            HorizontalLayoutGroup mHlg = metricsRow.GetComponent<HorizontalLayoutGroup>();
            mHlg.spacing = 10f;
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = true;
            mHlg.childForceExpandHeight = true;

            // Caja Pago USD
            GameObject dineroBox = new GameObject("PagoBox", typeof(RectTransform), typeof(Image));
            dineroBox.transform.SetParent(metricsRow.transform, false);
            Image dineroBg = dineroBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(dineroBg);
            dineroBg.raycastTarget = false;
            TextMeshProUGUI dineroTxt = CrearTexto(dineroBox.transform, "PagoText", "$0 USD", 13f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            dineroTxt.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(dineroTxt.rectTransform);

            // Caja Puntos de Investigación
            GameObject puntosBox = new GameObject("PuntosBox", typeof(RectTransform), typeof(Image));
            puntosBox.transform.SetParent(metricsRow.transform, false);
            Image puntosBg = puntosBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(puntosBg);
            puntosBg.raycastTarget = false;
            TextMeshProUGUI puntosTxt = CrearTexto(puntosBox.transform, "PuntosText", "+0 PTS", 13f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            puntosTxt.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(puntosTxt.rectTransform);

            // Espaciador flexible
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(inner.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            // Botón de acción (ACEPTAR CONTRATO o CANCELAR CONTRATO)
            string textoBoton = esOferta ? "ACEPTAR EXCLUSIVIDAD" : "CANCELAR EXCLUSIVIDAD";
            CrearBoton(inner.transform, esOferta ? "BtnAceptar" : "BtnCancelar", textoBoton, 12.5f, FontStyles.Bold,
                out Button btnAccion, out Image btnBg, out TextMeshProUGUI btnTxt);
            LayoutElement btnLe = btnAccion.gameObject.AddComponent<LayoutElement>();
            btnLe.preferredHeight = 34f;
            btnLe.minHeight = 34f;

            int idxCapturado = indice;
            if (esOferta)
            {
                btnAccion.onClick.AddListener(() => OnAceptarOfertaClicked(idxCapturado));
            }
            else
            {
                btnAccion.onClick.AddListener(() => OnCancelarContratoClicked(idxCapturado));
            }

            return new TarjetaExclusividadUI
            {
                root = card,
                fondo = bg,
                franjaSuperior = stripImg,
                etiquetaEstado = estadoTxt,
                nombreEmpresaText = nombreTxt,
                duracionText = duracionTxt,
                dineroBg = dineroBg,
                dineroText = dineroTxt,
                puntosBg = puntosBg,
                puntosText = puntosTxt,
                botonAccion = btnAccion,
                botonAccionBg = btnBg,
                botonAccionText = btnTxt
            };
        }

        private void ConstruirBarraInferior(Transform parent)
        {
            GameObject footer = new GameObject("BarraInferior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(parent, false);
            LayoutElement fLe = footer.GetComponent<LayoutElement>();
            fLe.preferredHeight = 42f;
            fLe.minHeight = 42f;
            fLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = footer.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _mensajeEstadoFooterText = CrearTexto(footer.transform, "MensajeEstado", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _mensajeEstadoFooterText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnCerrar", "CERRAR (ESC)", 13.5f, FontStyles.Bold,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);
            _btnCerrar.gameObject.AddComponent<LayoutElement>().preferredWidth = 156f;
            _btnCerrar.onClick.AddListener(CerrarInterfazExclusividades);
        }

        // =====================================================================
        // ACTUALIZACIÓN DE CONTENIDO Y TEMA 60-30-10
        // =====================================================================

        private void RefrescarContenidoCompleto()
        {
            if (!_uiConstruida || logicaExclusividad == null)
            {
                return;
            }

            IReadOnlyList<Empresas> ofrecidas = logicaExclusividad.ExclusividadDisponibles;
            IReadOnlyList<Empresas> firmadas = logicaExclusividad.ExclusividadFirmadas;
            int confianzaPct = Mathf.RoundToInt(logicaExclusividad.FactorConfianza * 100f);
            int conflictos = logicaExclusividad.ConflictosAcumulados;

            // Cabecera y botones laterales
            if (_resumenHeaderText != null)
            {
                _resumenHeaderText.text = conflictos > 0
                    ? $"Firmadas: {firmadas.Count}  •  Confianza: {confianzaPct}% ({conflictos} conf.)"
                    : $"Firmadas: {firmadas.Count}  •  Confianza: {confianzaPct}%";
            }

            if (_txtTabOfrecidas != null)
            {
                _txtTabOfrecidas.text = $"OFRECIDAS ({ofrecidas.Count})\n<size=11>Ofertas recibidas</size>";
            }

            if (_txtTabFirmadas != null)
            {
                _txtTabFirmadas.text = $"FIRMADAS ({firmadas.Count})\n<size=11>Contratos activos</size>";
            }

            // 1. Refrescar Ofrecidas
            if (_tituloSeccionOfrecidas != null)
            {
                string sufijoHype = logicaExclusividad.UltimoPorcentajeHype >= 50f
                    ? $"  •  HYPE {logicaExclusividad.UltimoPorcentajeHype:0}%"
                    : "";
                _tituloSeccionOfrecidas.text = $"EXCLUSIVIDADES OFRECIDAS ({ofrecidas.Count}){sufijoHype}";
            }

            bool hayOfrecidas = ofrecidas.Count > 0;
            _estadoVacioOfrecidasObj.SetActive(!hayOfrecidas);
            _scrollOfrecidasObj.SetActive(hayOfrecidas);

            while (_tarjetasOfrecidas.Count < ofrecidas.Count)
            {
                _tarjetasOfrecidas.Add(CrearTarjetaExclusividad(_gridOfrecidasContent, _tarjetasOfrecidas.Count, esOferta: true));
            }

            for (int i = 0; i < _tarjetasOfrecidas.Count; i++)
            {
                TarjetaExclusividadUI card = _tarjetasOfrecidas[i];
                if (i < ofrecidas.Count)
                {
                    Empresas datos = ofrecidas[i];
                    card.root.SetActive(true);
                    int bonoExpoPct = Mathf.RoundToInt(datos.bonoExposicionMarketingPorcentaje * 100f);
                    card.etiquetaEstado.text = datos.esProximaConsolaDevKit
                        ? "DEVKIT / TÍTULO DE LANZAMIENTO"
                        : $"OFERTA • +{bonoExpoPct}% EXPO • {datos.ObtenerResumenRequisitosTecnicos()}";
                    card.nombreEmpresaText.text = !string.IsNullOrWhiteSpace(datos.nombreConsolaObjetivo)
                        ? $"{datos.nombreEmpresa} — {datos.nombreConsolaObjetivo}"
                        : datos.nombreEmpresa;
                    card.duracionText.text = $"Plazo: {datos.ObtenerTextoDuracion()}";
                    card.dineroText.text = $"<size=10>PAGO OFRECIDO</size>\n<b>${datos.pagoExclusividadUSD:N0} USD</b>";
                    card.puntosText.text = $"<size=10>INVESTIGACIÓN</size>\n<b>+{datos.pntInvestigacion} PTS</b>";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            // 2. Refrescar Firmadas
            if (_tituloSeccionFirmadas != null)
            {
                _tituloSeccionFirmadas.text = $"EXCLUSIVIDADES FIRMADAS ({firmadas.Count})";
            }

            if (_estadoConfianzaFirmadasText != null)
            {
                _estadoConfianzaFirmadasText.text = conflictos > 0
                    ? $"Conflictos: {conflictos}  •  Confianza: {confianzaPct}%"
                    : $"Confianza comercial: {confianzaPct}%";
            }

            bool hayFirmadas = firmadas.Count > 0;
            _estadoVacioFirmadasObj.SetActive(!hayFirmadas);
            _scrollFirmadasObj.SetActive(hayFirmadas);

            while (_tarjetasFirmadas.Count < firmadas.Count)
            {
                _tarjetasFirmadas.Add(CrearTarjetaExclusividad(_gridFirmadasContent, _tarjetasFirmadas.Count, esOferta: false));
            }

            for (int i = 0; i < _tarjetasFirmadas.Count; i++)
            {
                TarjetaExclusividadUI card = _tarjetasFirmadas[i];
                if (i < firmadas.Count)
                {
                    Empresas datos = firmadas[i];
                    card.root.SetActive(true);
                    int bonoExpoPct = Mathf.RoundToInt(datos.bonoExposicionMarketingPorcentaje * 100f);
                    card.etiquetaEstado.text = datos.esProximaConsolaDevKit
                        ? "DEVKIT ACTIVO • TÍTULO DE LANZAMIENTO"
                        : $"CONTRATO ACTIVO • +{bonoExpoPct}% EXPO • {datos.ObtenerResumenRequisitosTecnicos()}";
                    card.nombreEmpresaText.text = !string.IsNullOrWhiteSpace(datos.nombreConsolaObjetivo)
                        ? $"{datos.nombreEmpresa} — {datos.nombreConsolaObjetivo}"
                        : datos.nombreEmpresa;
                    card.duracionText.text = $"Plazo: {datos.ObtenerTextoDuracion()}";
                    card.dineroText.text = $"<size=10>PAGO RECIBIDO</size>\n<b>${datos.pagoExclusividadUSD:N0} USD</b>";
                    card.puntosText.text = $"<size=10>INVESTIGACIÓN</size>\n<b>+{datos.pntInvestigacion} PTS</b>";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            ScrollRect srOf = _scrollOfrecidasObj.GetComponent<ScrollRect>();
            if (srOf != null) srOf.verticalNormalizedPosition = 1f;
            ScrollRect srFi = _scrollFirmadasObj.GetComponent<ScrollRect>();
            if (srFi != null) srFi.verticalNormalizedPosition = 1f;
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida)
            {
                return;
            }

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = p.modalPanelBackground;
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _resumenHeaderText.color = p.topAccentStripColor;

            Color panelContenedorSutil = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.05f, 0.10f, 0.36f);

            _sidebarFondoImage.color = panelContenedorSutil;

            bool tabOfrecidasActiva = _pestanaActiva == PestanaExclusividad.Ofrecidas;
            AplicarEstiloPestanaLateral(_btnTabOfrecidas, _bgTabOfrecidas, _franjaTabOfrecidas, _txtTabOfrecidas, tabOfrecidasActiva, in p);
            AplicarEstiloPestanaLateral(_btnTabFirmadas, _bgTabFirmadas, _franjaTabFirmadas, _txtTabFirmadas, !tabOfrecidasActiva, in p);

            // Pestaña 1: Ofrecidas
            _tituloSeccionOfrecidas.color = p.headerSubtitleColor;
            EstiloBoton(_btnSimularOfertas, _bgBtnSimularOfertas, _txtBtnSimularOfertas,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            _estadoVacioOfrecidasBg.color = panelContenedorSutil;
            _estadoVacioOfrecidasText.color = p.headerSubtitleColor;
            _scrollOfrecidasBg.color = panelContenedorSutil;

            for (int i = 0; i < _tarjetasOfrecidas.Count; i++)
            {
                AplicarEstiloTarjeta(_tarjetasOfrecidas[i], esOferta: true, in p);
            }

            // Pestaña 2: Firmadas
            _tituloSeccionFirmadas.color = p.headerSubtitleColor;
            _estadoConfianzaFirmadasText.color = p.topAccentStripColor;
            _estadoVacioFirmadasBg.color = panelContenedorSutil;
            _estadoVacioFirmadasText.color = p.headerSubtitleColor;
            _scrollFirmadasBg.color = panelContenedorSutil;

            for (int i = 0; i < _tarjetasFirmadas.Count; i++)
            {
                AplicarEstiloTarjeta(_tarjetasFirmadas[i], esOferta: false, in p);
            }

            // Pie de página
            _mensajeEstadoFooterText.color = p.headerSubtitleColor;
            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
        }

        private static void AplicarEstiloTarjeta(TarjetaExclusividadUI card, bool esOferta, in GameCreationModalPalette p)
        {
            if (card == null) return;

            card.fondo.color = p.cardUnlockedBg;
            card.franjaSuperior.color = p.topAccentStripColor;
            card.etiquetaEstado.color = p.topAccentStripColor;
            card.nombreEmpresaText.color = p.cardUnlockedTitleText;
            card.duracionText.color = p.cardUnlockedDescText;

            card.dineroBg.color = p.cardUnlockedBadgeBg;
            card.dineroText.color = p.topAccentStripColor;

            card.puntosBg.color = p.cardUnlockedBadgeBg;
            card.puntosText.color = p.cardUnlockedTitleText;

            if (esOferta)
            {
                EstiloBoton(card.botonAccion, card.botonAccionBg, card.botonAccionText,
                    p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
            }
            else
            {
                Color dangerBg = p.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
                Color dangerHover = p.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
                Color dangerPressed = p.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
                Color dangerText = new Color32(252, 248, 248, 255);

                EstiloBoton(card.botonAccion, card.botonAccionBg, card.botonAccionText,
                    dangerBg, dangerHover, dangerPressed, dangerText);
            }
        }

        private static void AplicarEstiloPestanaLateral(
            Button btn,
            Image bg,
            Image franjaIzq,
            TextMeshProUGUI lbl,
            bool activa,
            in GameCreationModalPalette p)
        {
            EstiloBoton(
                btn, bg, lbl,
                activa ? p.paginationActiveBg : p.cardUnlockedBg,
                activa ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                p.cardUnlockedPressedBg,
                activa ? p.paginationActiveText : p.cardUnlockedTitleText);

            if (franjaIzq != null)
            {
                franjaIzq.gameObject.SetActive(activa);
                franjaIzq.color = p.paginationActiveText;
            }
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private void ActualizarMensajeEstado(string mensaje)
        {
            if (_mensajeEstadoFooterText != null)
            {
                _mensajeEstadoFooterText.text = mensaje;
            }
        }

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Label", texto, size, style, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(lbl.rectTransform);
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align, bool usarBold)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset fuente = usarBold ? (fuenteBold != null ? fuenteBold : fuenteRegular) : (fuenteRegular != null ? fuenteRegular : fuenteBold);
            if (fuente != null) tmp.font = fuente;
            tmp.text = contenido;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private void ConfigurarSpriteRedondeado(Image img)
        {
            if (img != null && spriteTarjetaRedondeada != null)
            {
                img.sprite = spriteTarjetaRedondeada;
                img.type = Image.Type.Sliced;
            }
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
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = txt;
        }
    }
}
