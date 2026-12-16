using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Tarjeta compacta de progreso en vivo en el HUD (esquina superior izquierda bajo la barra superior).
    /// Visible únicamente mientras hay un proyecto en desarrollo o listo para lanzar:
    /// - Nombre del proyecto + fase actual (Fase 1, Fase 2, Fase 3, ¡Listo para Lanzar!)
    /// - Barra de progreso 0%–100% y semanas restantes
    /// - 4 contadores en vivo: Diseño | Tecnología | Bugs | Hype
    /// - Botón LANZAR JUEGO (oculto hasta llegar al 100%)
    /// Compatible con los dos temas 60-30-10 de MenuThemeController.cs.
    /// </summary>
    public class PanelDesarrolloHUD : MonoBehaviour
    {
        private class CeldaContadorUI
        {
            public Image fondo;
            public Image acentoSuperior;
            public TextMeshProUGUI etiqueta;
            public TextMeshProUGUI valor;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private Canvas canvasDestino;

        private GameObject _panelRoot;
        private Image _fondoTarjeta;
        private Outline _bordeTarjeta;
        private Image _franjaSuperior;

        private TextMeshProUGUI _nombreProyectoText;
        private Image _fondoBadgeFase;
        private TextMeshProUGUI _faseText;

        private TextMeshProUGUI _progresoTextoIzq;
        private TextMeshProUGUI _semanasTextoDer;
        private Image _barraPista;
        private RectTransform _barraRellenoRect;
        private Image _barraRellenoImg;

        // Barras duales en vivo: Diseño y Tecnología
        private TextMeshProUGUI _lblBarraDiseno;
        private Image _pistaDiseno;
        private RectTransform _rellenoDisenoRect;
        private Image _rellenoDisenoImg;

        private TextMeshProUGUI _lblBarraTecnologia;
        private Image _pistaTecnologia;
        private RectTransform _rellenoTecnologiaRect;
        private Image _rellenoTecnologiaImg;

        private CeldaContadorUI _celdaDiseno;
        private CeldaContadorUI _celdaTecnologia;
        private CeldaContadorUI _celdaBugs;
        private CeldaContadorUI _celdaHype;

        private GameObject _contenedorBotonLanzar;
        private Button _btnLanzarJuego;
        private Image _bgBtnLanzar;
        private TextMeshProUGUI _txtBtnLanzar;

        private TMP_FontAsset _fuenteUI;
        private CanvasGroup _panelCanvasGroup;
        private bool _uiConstruida;

        private static readonly Color ColorAcentoDiseno = new Color32(0x3B, 0x82, 0xF6, 0xFF);
        private static readonly Color ColorAcentoTecnologia = new Color32(0x10, 0xB9, 0x81, 0xFF);
        private static readonly Color ColorAcentoBugsActivo = new Color32(0xEF, 0x44, 0x44, 0xFF);
        private static readonly Color ColorAcentoBugsLimpio = new Color32(0x22, 0xC5, 0x5E, 0xFF);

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

            SuscribirEventosDesarrollo();
            ActualizarVisibilidadYDatos();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }

            DesuscribirEventosDesarrollo();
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

        private void ResolverReferencias()
        {
            if (desarrolloManager == null)
            {
                desarrolloManager = GetComponent<DesarrolloJuegoManager>()
                    ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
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

        private void SuscribirEventosDesarrollo()
        {
            if (desarrolloManager == null) return;
            desarrolloManager.OnDesarrolloIniciado -= HandleDesarrolloIniciado;
            desarrolloManager.OnProgresoActualizado -= HandleProgresoActualizado;
            desarrolloManager.OnBurbujaGenerada -= HandleBurbujaGenerada;
            desarrolloManager.OnDesarrolloListoParaLanzar -= HandleListoParaLanzar;
            desarrolloManager.OnJuegoLanzado -= HandleJuegoLanzado;
            desarrolloManager.OnHypeProyectoActivoActualizado -= HandleHypeProyectoActualizado;
            desarrolloManager.OnDesarrolloCancelado -= HandleDesarrolloCancelado;

            desarrolloManager.OnDesarrolloIniciado += HandleDesarrolloIniciado;
            desarrolloManager.OnProgresoActualizado += HandleProgresoActualizado;
            desarrolloManager.OnBurbujaGenerada += HandleBurbujaGenerada;
            desarrolloManager.OnDesarrolloListoParaLanzar += HandleListoParaLanzar;
            desarrolloManager.OnJuegoLanzado += HandleJuegoLanzado;
            desarrolloManager.OnHypeProyectoActivoActualizado += HandleHypeProyectoActualizado;
            desarrolloManager.OnDesarrolloCancelado += HandleDesarrolloCancelado;
        }

        private void DesuscribirEventosDesarrollo()
        {
            if (desarrolloManager == null) return;
            desarrolloManager.OnDesarrolloIniciado -= HandleDesarrolloIniciado;
            desarrolloManager.OnProgresoActualizado -= HandleProgresoActualizado;
            desarrolloManager.OnBurbujaGenerada -= HandleBurbujaGenerada;
            desarrolloManager.OnDesarrolloListoParaLanzar -= HandleListoParaLanzar;
            desarrolloManager.OnJuegoLanzado -= HandleJuegoLanzado;
            desarrolloManager.OnHypeProyectoActivoActualizado -= HandleHypeProyectoActualizado;
            desarrolloManager.OnDesarrolloCancelado -= HandleDesarrolloCancelado;
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void HandleDesarrolloIniciado(VideoJuegos.DatosProyectoVideojuego proyecto) => ActualizarVisibilidadYDatos();
        private void HandleProgresoActualizado(float pct, FaseDesarrolloJuego fase) => ActualizarVisibilidadYDatos();
        private void HandleBurbujaGenerada(TipoBurbuja tipo, int cantidad) => ActualizarContadoresEnVivo();
        private void HandleListoParaLanzar(VideoJuegos.DatosProyectoVideojuego proyecto) => ActualizarVisibilidadYDatos();
        private void HandleJuegoLanzado(VideoJuegos.DatosProyectoVideojuego proyecto, int diseno, int tech, int bugs) => ActualizarVisibilidadYDatos();
        private void HandleHypeProyectoActualizado() => ActualizarContadoresEnVivo();
        private void HandleDesarrolloCancelado() => ActualizarVisibilidadYDatos();

        private void OnLanzarJuegoClicked()
        {
            ResolverReferencias();
            if (desarrolloManager == null) return;

            var consolasAfectadas = desarrolloManager.ObtenerConsolasConPenalizacionAlLanzar(
                out string nombreJuego,
                out FechaCalendario fechaActual);

            if (consolasAfectadas != null && consolasAfectadas.Count > 0)
            {
                InterfazAlertaLanzamientoConsolas alerta = FindAnyObjectByType<InterfazAlertaLanzamientoConsolas>(FindObjectsInactive.Include);
                if (alerta == null)
                {
                    alerta = gameObject.AddComponent<InterfazAlertaLanzamientoConsolas>();
                }
                alerta.MostrarAlerta(
                    nombreJuego,
                    fechaActual,
                    consolasAfectadas,
                    onConfirmarLanzamiento: () => desarrolloManager.LanzarJuegoActual());
                return;
            }

            desarrolloManager.LanzarJuegoActual();
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DE LA TARJETA COMPACTA
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida) return;
            ResolverReferencias();
            if (canvasDestino == null) return;

            _panelRoot = new GameObject("PanelDesarrolloHUD_Card", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Outline), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _panelRoot.transform.SetParent(canvasDestino.transform, false);
            _panelCanvasGroup = _panelRoot.GetComponent<CanvasGroup>();

            Transform studioHud = canvasDestino.transform.Find("StudioGameplayHUDPanel");
            if (studioHud != null)
            {
                _panelRoot.transform.SetSiblingIndex(studioHud.GetSiblingIndex() + 1);
            }

            RectTransform rt = _panelRoot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(22f, -84f);
            rt.sizeDelta = new Vector2(360f, 0f);

            _fondoTarjeta = _panelRoot.GetComponent<Image>();
            _bordeTarjeta = _panelRoot.GetComponent<Outline>();
            _bordeTarjeta.effectDistance = new Vector2(1.5f, -1.5f);

            ContentSizeFitter csf = _panelRoot.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup rootVlg = _panelRoot.GetComponent<VerticalLayoutGroup>();
            rootVlg.padding = new RectOffset(0, 0, 0, 12);
            rootVlg.spacing = 8f;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            // Franja superior de acento
            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            franja.transform.SetParent(_panelRoot.transform, false);
            franja.GetComponent<LayoutElement>().preferredHeight = 4f;
            _franjaSuperior = franja.GetComponent<Image>();

            // Contenedor interior con padding lateral
            GameObject cuerpo = new GameObject("Cuerpo", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cuerpo.transform.SetParent(_panelRoot.transform, false);
            VerticalLayoutGroup cuerpoVlg = cuerpo.GetComponent<VerticalLayoutGroup>();
            cuerpoVlg.padding = new RectOffset(14, 14, 2, 0);
            cuerpoVlg.spacing = 8f;
            cuerpoVlg.childControlWidth = true;
            cuerpoVlg.childControlHeight = true;
            cuerpoVlg.childForceExpandWidth = true;
            cuerpoVlg.childForceExpandHeight = false;

            // 1. Cabecera: Nombre del Proyecto + Etiqueta de Fase
            GameObject headerRow = new GameObject("Cabecera", typeof(RectTransform), typeof(VerticalLayoutGroup));
            headerRow.transform.SetParent(cuerpo.transform, false);
            VerticalLayoutGroup hVlg = headerRow.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 4f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true;
            hVlg.childForceExpandHeight = false;

            _nombreProyectoText = CrearTexto(headerRow.transform, "NombreProyecto", "Proyecto Activo", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            _nombreProyectoText.enableAutoSizing = true;
            _nombreProyectoText.fontSizeMin = 11.5f;
            _nombreProyectoText.fontSizeMax = 15.5f;

            GameObject badgeFase = new GameObject("BadgeFase", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            badgeFase.transform.SetParent(headerRow.transform, false);
            _fondoBadgeFase = badgeFase.GetComponent<Image>();
            HorizontalLayoutGroup bfHlg = badgeFase.GetComponent<HorizontalLayoutGroup>();
            bfHlg.padding = new RectOffset(8, 8, 3, 3);
            bfHlg.childControlWidth = true;
            bfHlg.childControlHeight = true;
            bfHlg.childForceExpandWidth = true;
            bfHlg.childForceExpandHeight = false;

            _faseText = CrearTexto(badgeFase.transform, "FaseTexto", "Fase 1: Pre-producción", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);

            // 2. Progreso % + Semanas Restantes + Barra
            GameObject progBlock = new GameObject("BloqueProgreso", typeof(RectTransform), typeof(VerticalLayoutGroup));
            progBlock.transform.SetParent(cuerpo.transform, false);
            VerticalLayoutGroup pVlg = progBlock.GetComponent<VerticalLayoutGroup>();
            pVlg.spacing = 4f;
            pVlg.childControlWidth = true;
            pVlg.childControlHeight = true;
            pVlg.childForceExpandWidth = true;
            pVlg.childForceExpandHeight = false;

            GameObject progLabels = new GameObject("EtiquetasProgreso", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            progLabels.transform.SetParent(progBlock.transform, false);
            HorizontalLayoutGroup plHlg = progLabels.GetComponent<HorizontalLayoutGroup>();
            plHlg.childControlWidth = true;
            plHlg.childControlHeight = true;
            plHlg.childForceExpandWidth = true;
            plHlg.childForceExpandHeight = false;

            _progresoTextoIzq = CrearTexto(progLabels.transform, "ProgresoPct", "Progreso: 0%", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _semanasTextoDer = CrearTexto(progLabels.transform, "SemanasRestantes", "0 sem. restantes", 10.5f, FontStyles.Normal, TextAlignmentOptions.Right);

            GameObject trackObj = new GameObject("BarraPista", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trackObj.transform.SetParent(progBlock.transform, false);
            trackObj.GetComponent<LayoutElement>().preferredHeight = 10f;
            _barraPista = trackObj.GetComponent<Image>();

            GameObject fillObj = new GameObject("BarraRelleno", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(trackObj.transform, false);
            _barraRellenoRect = fillObj.GetComponent<RectTransform>();
            _barraRellenoRect.anchorMin = new Vector2(0f, 0f);
            _barraRellenoRect.anchorMax = new Vector2(0f, 1f);
            _barraRellenoRect.offsetMin = Vector2.zero;
            _barraRellenoRect.offsetMax = Vector2.zero;
            _barraRellenoImg = fillObj.GetComponent<Image>();

            // 2B. Barras individuales de Diseño y Tecnología (el juego termina al llenarse ambas)
            CrearMiniBarraProgreso(progBlock.transform, "MiniBarraDiseno", "DISEÑO: 0 / 0",
                out _lblBarraDiseno, out _pistaDiseno, out _rellenoDisenoRect, out _rellenoDisenoImg);
            CrearMiniBarraProgreso(progBlock.transform, "MiniBarraTecnologia", "TECNOLOGÍA: 0 / 0",
                out _lblBarraTecnologia, out _pistaTecnologia, out _rellenoTecnologiaRect, out _rellenoTecnologiaImg);

            // 3. Cuatro Contadores en Vivo: Diseño | Tecnología | Bugs | Hype
            GameObject gridContadores = new GameObject("ContadoresEnVivo", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            gridContadores.transform.SetParent(cuerpo.transform, false);
            HorizontalLayoutGroup gHlg = gridContadores.GetComponent<HorizontalLayoutGroup>();
            gHlg.spacing = 6f;
            gHlg.childControlWidth = true;
            gHlg.childControlHeight = true;
            gHlg.childForceExpandWidth = true;
            gHlg.childForceExpandHeight = false;

            _celdaDiseno = CrearCeldaContador(gridContadores.transform, "DISEÑO", "0");
            _celdaTecnologia = CrearCeldaContador(gridContadores.transform, "TECNOL.", "0");
            _celdaBugs = CrearCeldaContador(gridContadores.transform, "BUGS", "0");
            _celdaHype = CrearCeldaContador(gridContadores.transform, "HYPE", "0%");

            // 4. Botón LANZAR JUEGO (oculto hasta llegar al 100%)
            _contenedorBotonLanzar = new GameObject("ContenedorLanzar", typeof(RectTransform), typeof(LayoutElement));
            _contenedorBotonLanzar.transform.SetParent(cuerpo.transform, false);
            _contenedorBotonLanzar.GetComponent<LayoutElement>().preferredHeight = 38f;

            GameObject btnObj = new GameObject("BtnLanzarJuego", typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(_contenedorBotonLanzar.transform, false);
            RectTransform btnRt = btnObj.GetComponent<RectTransform>();
            btnRt.anchorMin = Vector2.zero;
            btnRt.anchorMax = Vector2.one;
            btnRt.offsetMin = Vector2.zero;
            btnRt.offsetMax = Vector2.zero;

            _bgBtnLanzar = btnObj.GetComponent<Image>();
            _btnLanzarJuego = btnObj.GetComponent<Button>();
            _btnLanzarJuego.targetGraphic = _bgBtnLanzar;
            _btnLanzarJuego.onClick.AddListener(OnLanzarJuegoClicked);

            _txtBtnLanzar = CrearTexto(btnObj.transform, "Label", "LANZAR JUEGO  >", 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform txtRt = _txtBtnLanzar.GetComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;

            _contenedorBotonLanzar.SetActive(false);
            _panelRoot.SetActive(false);

            _uiConstruida = true;
            AplicarTemaVisual();
        }

        private CeldaContadorUI CrearCeldaContador(Transform parent, string titulo, string valorInicial)
        {
            GameObject card = new GameObject($"Contador_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = 52f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(4, 4, 0, 5);
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject topBar = new GameObject("Acento", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            topBar.transform.SetParent(card.transform, false);
            topBar.GetComponent<LayoutElement>().preferredHeight = 3f;

            TextMeshProUGUI lbl = CrearTexto(card.transform, "Lbl", titulo, 9.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            TextMeshProUGUI val = CrearTexto(card.transform, "Val", valorInicial, 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            val.enableAutoSizing = true;
            val.fontSizeMin = 10f;
            val.fontSizeMax = 14.5f;

            return new CeldaContadorUI
            {
                fondo = card.GetComponent<Image>(),
                acentoSuperior = topBar.GetComponent<Image>(),
                etiqueta = lbl,
                valor = val
            };
        }

        private void CrearMiniBarraProgreso(
            Transform parent,
            string nombre,
            string textoInicial,
            out TextMeshProUGUI lbl,
            out Image pista,
            out RectTransform rellenoRect,
            out Image rellenoImg)
        {
            GameObject wrap = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup));
            wrap.transform.SetParent(parent, false);
            VerticalLayoutGroup v = wrap.GetComponent<VerticalLayoutGroup>();
            v.spacing = 2f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            lbl = CrearTexto(wrap.transform, "Lbl", textoInicial, 9.5f, FontStyles.Bold, TextAlignmentOptions.Left);

            GameObject track = new GameObject("Pista", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(wrap.transform, false);
            LayoutElement tLe = track.GetComponent<LayoutElement>();
            tLe.minHeight = 6f; tLe.preferredHeight = 6f; tLe.flexibleHeight = 0f;
            pista = track.GetComponent<Image>();

            GameObject fill = new GameObject("Relleno", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            rellenoRect = fill.GetComponent<RectTransform>();
            rellenoRect.anchorMin = Vector2.zero;
            rellenoRect.anchorMax = new Vector2(0f, 1f);
            rellenoRect.offsetMin = Vector2.zero;
            rellenoRect.offsetMax = Vector2.zero;
            rellenoImg = fill.GetComponent<Image>();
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

        // =====================================================================
        // ACTUALIZACIÓN EN VIVO Y TEMA 60-30-10
        // =====================================================================

        public void ActualizarVisibilidadYDatos()
        {
            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida || _panelRoot == null) return;

            bool mostrar = desarrolloManager != null && (desarrolloManager.EnDesarrollo || desarrolloManager.ListoParaLanzar);
            _panelRoot.SetActive(mostrar);
            if (!mostrar) return;

            VideoJuegos.DatosProyectoVideojuego proy = desarrolloManager.ProyectoActual;
            _nombreProyectoText.text = proy != null && !string.IsNullOrWhiteSpace(proy.nombreVideojuego)
                ? proy.nombreVideojuego
                : "Proyecto en Desarrollo";

            _faseText.text = desarrolloManager.NombreFaseActual;

            int pctInt = Mathf.RoundToInt(desarrolloManager.ProgresoPorcentaje);
            _progresoTextoIzq.text = $"Progreso: {pctInt}%";
            if (desarrolloManager.EsContratoExternoActivo)
            {
                _semanasTextoDer.text = desarrolloManager.ListoParaLanzar
                    ? "100% Completado"
                    : $"Plazo: {desarrolloManager.DiasRestantesPlazoContrato} día{(desarrolloManager.DiasRestantesPlazoContrato == 1 ? "" : "s")}";
            }
            else
            {
                _semanasTextoDer.text = desarrolloManager.ListoParaLanzar
                    ? "Completado"
                    : $"{desarrolloManager.SemanasRestantes} sem. restantes";
            }

            float norm = Mathf.Clamp01(desarrolloManager.ProgresoPorcentaje / 100f);
            _barraRellenoRect.anchorMax = new Vector2(norm, 1f);

            bool mostrarBtnLanzar = desarrolloManager.ListoParaLanzar || desarrolloManager.PuedeEntregarContratoManualmente;
            if (_contenedorBotonLanzar != null)
            {
                _contenedorBotonLanzar.SetActive(mostrarBtnLanzar);
            }

            if (_txtBtnLanzar != null)
            {
                if (proy != null && proy.esContratoExterno)
                {
                    _txtBtnLanzar.text = desarrolloManager.BugsActuales > 0
                        ? $"ENTREGAR AHORA ({desarrolloManager.BugsActuales} BUGS)"
                        : "ENTREGAR CONTRATO (100%)";
                }
                else if (proy != null && proy.esActualizacionPostLanzamiento)
                {
                    _txtBtnLanzar.text = proy.tipoActualizacionPost switch
                    {
                        TipoActualizacionPostLanzamiento.ParcheCorreccion => "PUBLICAR PARCHE",
                        TipoActualizacionPostLanzamiento.TemporadaGaaS    => "LANZAR TEMPORADA",
                        _                                                 => "LANZAR DLC"
                    };
                }
                else
                {
                    _txtBtnLanzar.text = "LANZAR JUEGO";
                }
            }

            ActualizarContadoresEnVivo();
            AplicarTemaVisual();

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelRoot.GetComponent<RectTransform>());
        }

        private void ActualizarContadoresEnVivo()
        {
            if (!_uiConstruida || desarrolloManager == null) return;

            _celdaDiseno.valor.text = desarrolloManager.PuntosDiseno.ToString("N0");
            _celdaTecnologia.valor.text = desarrolloManager.PuntosTecnologia.ToString("N0");
            _celdaBugs.valor.text = desarrolloManager.BugsActuales.ToString("N0");
            _celdaHype.valor.text = $"{Mathf.RoundToInt(desarrolloManager.PorcentajeHypeProyecto)}%";

            if (_lblBarraDiseno != null && _rellenoDisenoRect != null)
            {
                int pctDis = Mathf.RoundToInt(desarrolloManager.ProgresoDiseno01 * 100f);
                _lblBarraDiseno.text = $"DISEÑO: {desarrolloManager.ProgresoDisenoEntero:N0} / {desarrolloManager.MetaDiseno:N0} ({pctDis}%)";
                _rellenoDisenoRect.anchorMax = new Vector2(desarrolloManager.ProgresoDiseno01, 1f);
            }
            if (_lblBarraTecnologia != null && _rellenoTecnologiaRect != null)
            {
                int pctTech = Mathf.RoundToInt(desarrolloManager.ProgresoTecnologia01 * 100f);
                _lblBarraTecnologia.text = $"TECNOLOGÍA: {desarrolloManager.ProgresoTecnologiaEntero:N0} / {desarrolloManager.MetaTecnologia:N0} ({pctTech}%)";
                _rellenoTecnologiaRect.anchorMax = new Vector2(desarrolloManager.ProgresoTecnologia01, 1f);
            }

            if (_celdaBugs.acentoSuperior != null)
            {
                _celdaBugs.acentoSuperior.color = desarrolloManager.BugsActuales > 0
                    ? ColorAcentoBugsActivo
                    : ColorAcentoBugsLimpio;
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

            _nombreProyectoText.color = p.headerTitleColor;
            _fondoBadgeFase.color = p.cardUnlockedBg;
            _faseText.color = p.topAccentStripColor;

            _progresoTextoIzq.color = p.headerTitleColor;
            _semanasTextoDer.color = p.headerSubtitleColor;

            _barraPista.color = p.cardLockedBg;
            _barraRellenoImg.color = p.topAccentStripColor;

            if (_lblBarraDiseno != null) _lblBarraDiseno.color = p.headerSubtitleColor;
            if (_pistaDiseno != null) _pistaDiseno.color = p.cardLockedBg;
            if (_rellenoDisenoImg != null) _rellenoDisenoImg.color = ColorAcentoDiseno;

            if (_lblBarraTecnologia != null) _lblBarraTecnologia.color = p.headerSubtitleColor;
            if (_pistaTecnologia != null) _pistaTecnologia.color = p.cardLockedBg;
            if (_rellenoTecnologiaImg != null) _rellenoTecnologiaImg.color = ColorAcentoTecnologia;

            AplicarTemaCelda(_celdaDiseno, p, ColorAcentoDiseno);
            AplicarTemaCelda(_celdaTecnologia, p, ColorAcentoTecnologia);
            Color colorBugs = (desarrolloManager != null && desarrolloManager.BugsActuales > 0)
                ? ColorAcentoBugsActivo
                : ColorAcentoBugsLimpio;
            AplicarTemaCelda(_celdaBugs, p, colorBugs);
            AplicarTemaCelda(_celdaHype, p, p.topAccentStripColor);

            if (_btnLanzarJuego != null && _bgBtnLanzar != null && _txtBtnLanzar != null)
            {
                _bgBtnLanzar.color = p.footerNextBtnBg;
                _txtBtnLanzar.color = p.footerNextBtnText;
                ColorBlock cb = _btnLanzarJuego.colors;
                cb.normalColor = p.footerNextBtnBg;
                cb.highlightedColor = p.footerNextBtnHover;
                cb.pressedColor = p.footerNextBtnPressed;
                cb.selectedColor = p.footerNextBtnBg;
                cb.colorMultiplier = 1f;
                _btnLanzarJuego.colors = cb;
            }
        }

        private static void AplicarTemaCelda(CeldaContadorUI celda, GameCreationModalPalette p, Color acento)
        {
            if (celda == null) return;
            celda.fondo.color = p.cardUnlockedBg;
            celda.acentoSuperior.color = acento;
            celda.etiqueta.color = p.headerSubtitleColor;
            celda.valor.color = p.headerTitleColor;
        }
    }
}
