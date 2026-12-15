using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Sistema visual no intrusivo de Noticias de la Industria y del Estudio:
    /// 1. Notificaciones tipo burbuja (toasts) en el lado derecho de la pantalla:
    ///    - Aparecen y se apilan conforme llegan noticias sin pausar el juego ni trabar la partida.
    ///    - Se desvanecen y retiran automáticamente tras unos segundos (o al hacer clic para abrir el historial).
    /// 2. Botón dedicado "NOTICIAS" en la esquina inferior derecha del HUD:
    ///    - Muestra una burbujita (badge) con el contador de noticias nuevas sin leer.
    ///    - Al presionarlo abre el Modal de Historial de Noticias.
    /// 3. Modal de Historial de Noticias:
    ///    - Lista todas las noticias recibidas en la partida (más recientes primero) con filtros por categoría y scroll.
    ///    - Compatible con ambos temas 60-30-10 de MenuThemeController.
    /// </summary>
    public class InterfazAnuncios : MonoBehaviour
    {
        private enum FiltroCategoriaNoticias
        {
            Todas = 0,
            Juegos = 1,
            PreReservas = 2,
            Consolas = 3,
            Estudio = 4
        }

        private class BurbujaNoticiaActiva
        {
            public RegistroAnuncio anuncio;
            public GameObject root;
            public RectTransform rect;
            public CanvasGroup canvasGroup;
            public Image fondo;
            public Outline borde;
            public Image franjaIzquierda;
            public Image badgeFondo;
            public TextMeshProUGUI badgeTexto;
            public TextMeshProUGUI fechaTexto;
            public TextMeshProUGUI titularTexto;
            public TextMeshProUGUI mensajeTexto;
            public RectTransform barraTiempoFill;
            public Image barraTiempoImg;
            public float edadSegundos;
            public float duracionTotal;
            public bool cerrandoManual;
        }

        private class TarjetaHistorialUI
        {
            public GameObject root;
            public Image fondo;
            public Image franjaIzquierda;
            public Image badgeFondo;
            public TextMeshProUGUI badgeTexto;
            public TextMeshProUGUI fechaTexto;
            public TextMeshProUGUI titularTexto;
            public TextMeshProUGUI mensajeTexto;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private Anuncios sistemaAnuncios;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private MainMenuController mainMenuController;
        [SerializeField] private Canvas canvasDestino;

        private GameObject _studioGameplayHudPanel;

        [Header("Configuración de Notificaciones Burbuja (Lado Derecho)")]
        [SerializeField, Range(3f, 20f)] private float duracionBurbujaSegundos = 7.5f;
        [SerializeField, Range(1, 6)] private int maxBurbujasSimultaneas = 4;
        [SerializeField] private float duracionEntradaBurbuja = 0.22f;
        [SerializeField] private float duracionSalidaBurbuja = 0.30f;

        private readonly HashSet<string> _idsNotificados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<BurbujaNoticiaActiva> _burbujasActivas = new List<BurbujaNoticiaActiva>();
        private readonly Queue<RegistroAnuncio> _colaBurbujasDiferidas = new Queue<RegistroAnuncio>();
        private readonly List<GameObject> _filasHistorial = new List<GameObject>();
        private readonly List<TarjetaHistorialUI> _tarjetasHistorial = new List<TarjetaHistorialUI>();

        // 1. Botón circular flotante de Noticias (esquina inferior derecha, mismo estilo que los botones del HUD)
        private GameObject _botonNoticiasRoot;
        private RectTransform _botonNoticiasRect;
        private Button _btnAbrirNoticias;
        private Image _bgBtnNoticias;
        private Image _anilloBtnNoticias;
        private Image _iconoBtnNoticias;
        private CanvasGroup _tooltipNoticiasCg;
        private RectTransform _tooltipNoticiasRect;
        private Image _tooltipNoticiasBg;
        private TextMeshProUGUI _tooltipNoticiasText;
        private bool _hoverBtnNoticias;
        private float _hoverProgressNoticias;
        private GameObject _badgeNoLeidasObj;
        private Image _badgeNoLeidasBg;
        private TextMeshProUGUI _badgeNoLeidasText;
        private float _pulsoBadgeTimer;

        // 2. Contenedor de burbujas / toasts (lado derecho, encima del botón Noticias)
        private GameObject _contenedorBurbujasRoot;
        private RectTransform _contenedorBurbujasRect;

        // 3. Modal de Historial de Noticias
        private GameObject _modalHistorialRoot;
        private CanvasGroup _modalHistorialCanvasGroup;
        private Image _veloHistorialBg;
        private Image _ventanaHistorialBg;
        private Outline _ventanaHistorialOutline;
        private Image _franjaTopHistorial;
        private Image _lineaDivHistorial;
        private TextMeshProUGUI _subtituloHistorialText;
        private TextMeshProUGUI _tituloHistorialText;
        private TextMeshProUGUI _contadorHistorialText;
        private Button _btnCerrarHistorialX;
        private Image _bgBtnCerrarX;
        private TextMeshProUGUI _txtBtnCerrarX;

        private readonly List<Button> _botonesFiltro = new List<Button>();
        private readonly List<Image> _bgFiltros = new List<Image>();
        private readonly List<TextMeshProUGUI> _txtFiltros = new List<TextMeshProUGUI>();
        private FiltroCategoriaNoticias _filtroActivo = FiltroCategoriaNoticias.Todas;

        private Image _scrollHistorialBg;
        private ScrollRect _scrollHistorial;
        private RectTransform _contentHistorialRect;
        private Image _scrollbarTrackBg;
        private Image _scrollbarHandleImg;
        private Scrollbar _scrollbarHistorial;
        private GameObject _estadoVacioHistorialObj;
        private TextMeshProUGUI _estadoVacioHistorialText;

        private Button _btnCerrarHistorialFooter;
        private Image _bgBtnCerrarFooter;
        private TextMeshProUGUI _txtBtnCerrarFooter;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _modalHistorialAbierto;
        private int _noticiasSinLeer;

        private static Sprite _spriteCirculoBadge;
        private static Sprite _spriteAnilloCircular;
        private static Sprite _spriteIconoNoticias;

        private Color _colorAnilloNormal = new Color(0.58f, 0.72f, 0.88f, 0.42f);
        private Color _colorAnilloHover = new Color32(245, 158, 11, 255);

        // Paleta de categorías
        private static readonly Color ColorCatNuevaEmpresa = new Color32(0xF5, 0x9E, 0x0B, 255); // Ámbar dorado
        private static readonly Color ColorCatDesarrollo = new Color32(0x02, 0x84, 0xC7, 255);   // Azul eléctrico
        private static readonly Color ColorCatPreReservas = new Color32(0x93, 0x33, 0xEA, 255);  // Púrpura vibrante
        private static readonly Color ColorCatLanzJuego = new Color32(0x05, 0x96, 0x69, 255);    // Verde esmeralda
        private static readonly Color ColorCatPreConsola = new Color32(0xD9, 0x77, 0x06, 255);   // Naranja cálido
        private static readonly Color ColorCatLanzConsola = new Color32(0x08, 0x91, 0xB2, 255);  // Cian intenso
        private static readonly Color ColorBadgeAlerta = new Color32(0xEF, 0x44, 0x44, 255);     // Rojo notificación

        public bool EstaAbierto => _modalHistorialAbierto;
        public int NoticiasSinLeer => _noticiasSinLeer;
        public int AnunciosPendientesEnCola => _colaBurbujasDiferidas.Count + _burbujasActivas.Count;

        private void Awake()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void OnDisable()
        {
            DesuscribirEventos();
        }

        private void OnDestroy()
        {
            DesuscribirEventos();
        }

        private void ResolverReferencias()
        {
            if (sistemaAnuncios == null)
            {
                sistemaAnuncios = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            }
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (studioHudController == null)
            {
                studioHudController = FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (gameHudController == null)
            {
                gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
            }
            if (mainMenuController == null)
            {
                mainMenuController = FindAnyObjectByType<MainMenuController>(FindObjectsInactive.Include);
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
                if (canvasDestino == null && canvases.Length > 0) canvasDestino = canvases[0];
            }
            if (_studioGameplayHudPanel == null && canvasDestino != null)
            {
                Transform hudTr = canvasDestino.transform.Find("StudioGameplayHUDPanel");
                if (hudTr != null)
                {
                    _studioGameplayHudPanel = hudTr.gameObject;
                }
            }
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }
        }

        private void SuscribirEventos()
        {
            if (sistemaAnuncios != null)
            {
                sistemaAnuncios.OnNuevoAnuncio -= HandleNuevoAnuncio;
                sistemaAnuncios.OnNuevoAnuncio += HandleNuevoAnuncio;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void DesuscribirEventos()
        {
            if (sistemaAnuncios != null)
            {
                sistemaAnuncios.OnNuevoAnuncio -= HandleNuevoAnuncio;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void HandleNuevoAnuncio(RegistroAnuncio anuncio)
        {
            EncolarAnuncio(anuncio);
        }

        // =====================================================================
        // API PÚBLICA: NOTIFICACIONES BURBUJA, HISTORIAL Y REINICIO
        // =====================================================================

        private bool EstaEnGameplayActivo()
        {
            if (mainMenuController != null && mainMenuController.CurrentState != MainMenuController.MenuPanelState.StudioGameplayHUD)
            {
                return false;
            }
            if (_studioGameplayHudPanel != null)
            {
                return _studioGameplayHudPanel.activeInHierarchy;
            }
            if (gameHudController != null && gameHudController.ContenedorDockInferior != null)
            {
                return gameHudController.ContenedorDockInferior.gameObject.activeInHierarchy;
            }
            return studioHudController != null && studioHudController.gameObject.activeInHierarchy;
        }

        /// <summary>
        /// Registra una nueva noticia recibida: muestra una notificación burbuja no intrusiva
        /// en el lado derecho de la pantalla y actualiza el contador del botón NOTICIAS.
        /// Nunca pausa el juego ni bloquea la partida.
        /// </summary>
        public void EncolarAnuncio(RegistroAnuncio anuncio)
        {
            if (anuncio == null) return;

            if (!string.IsNullOrWhiteSpace(anuncio.idAnuncio))
            {
                if (!_idsNotificados.Add(anuncio.idAnuncio.Trim()))
                {
                    return;
                }
            }

            if (_modalHistorialAbierto)
            {
                RefrescarListadoHistorial();
                return;
            }

            _noticiasSinLeer++;
            _pulsoBadgeTimer = 0.45f;
            ActualizarBadgeNoLeidas();

            if (EstaEnGameplayActivo())
            {
                MostrarBurbujaNoticia(anuncio);
            }
            else
            {
                _colaBurbujasDiferidas.Enqueue(anuncio);
            }
        }

        /// <summary>
        /// Abre el modal de Historial de Noticias y limpia el contador de noticias sin leer.
        /// </summary>
        public void AbrirHistorialNoticias()
        {
            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            _modalHistorialAbierto = true;
            _noticiasSinLeer = 0;
            ActualizarBadgeNoLeidas();

            _modalHistorialRoot.SetActive(true);
            _modalHistorialRoot.transform.SetAsLastSibling();
            _modalHistorialCanvasGroup.alpha = 1f;
            _modalHistorialCanvasGroup.interactable = true;
            _modalHistorialCanvasGroup.blocksRaycasts = true;

            RefrescarListadoHistorial();
            AplicarTemaVisual();
        }

        public void CerrarHistorialNoticias()
        {
            _modalHistorialAbierto = false;
            if (_modalHistorialCanvasGroup != null)
            {
                _modalHistorialCanvasGroup.alpha = 0f;
                _modalHistorialCanvasGroup.interactable = false;
                _modalHistorialCanvasGroup.blocksRaycasts = false;
            }
            if (_modalHistorialRoot != null)
            {
                _modalHistorialRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Limpia burbujas activas, contador de no leídas y cierra el modal (al iniciar/cargar partida o volver al menú).
        /// </summary>
        public void ReiniciarYCerrar()
        {
            _idsNotificados.Clear();
            _colaBurbujasDiferidas.Clear();
            _noticiasSinLeer = 0;
            _pulsoBadgeTimer = 0f;

            LimpiarTodasLasBurbujas();
            CerrarHistorialNoticias();
            ActualizarBadgeNoLeidas();
        }

        private void Update()
        {
            if (sistemaAnuncios == null)
            {
                ResolverReferencias();
                SuscribirEventos();
            }

            bool gameplayActivo = EstaEnGameplayActivo();

            if (gameplayActivo && !_uiConstruida)
            {
                AsegurarUIConstruida();
            }

            if (_uiConstruida)
            {
                if (_botonNoticiasRoot != null && _botonNoticiasRoot.activeSelf != gameplayActivo)
                {
                    _botonNoticiasRoot.SetActive(gameplayActivo);
                }
                if (_contenedorBurbujasRoot != null && _contenedorBurbujasRoot.activeSelf != gameplayActivo)
                {
                    _contenedorBurbujasRoot.SetActive(gameplayActivo);
                }
            }

            if (!gameplayActivo)
            {
                if (_modalHistorialAbierto)
                {
                    CerrarHistorialNoticias();
                }
                if (_burbujasActivas.Count > 0)
                {
                    LimpiarTodasLasBurbujas();
                }
                return;
            }

            // Despachar burbujas que llegaron justo antes de activarse el HUD (ej. Día 1 de nueva partida)
            while (_colaBurbujasDiferidas.Count > 0)
            {
                MostrarBurbujaNoticia(_colaBurbujasDiferidas.Dequeue());
            }

            // Pulso sutil en la burbujita del contador de noticias sin leer
            if (_pulsoBadgeTimer > 0f && _badgeNoLeidasObj != null && _badgeNoLeidasObj.activeSelf)
            {
                _pulsoBadgeTimer = Mathf.Max(0f, _pulsoBadgeTimer - Time.unscaledDeltaTime);
                float k = _pulsoBadgeTimer / 0.45f;
                float escala = 1f + Mathf.Sin(k * Mathf.PI) * 0.28f;
                _badgeNoLeidasObj.transform.localScale = new Vector3(escala, escala, 1f);
            }
            else if (_badgeNoLeidasObj != null && _badgeNoLeidasObj.transform.localScale != Vector3.one)
            {
                _badgeNoLeidasObj.transform.localScale = Vector3.one;
            }

            // Micro-interacción hover idéntica a los botones circulares del HUD (escala 1.08x + aro acento + tooltip)
            ActualizarHoverBotonCircular(Time.unscaledDeltaTime);

            // Actualizar ciclo de vida de cada burbuja de notificación en el lado derecho
            ActualizarBurbujasActivas(Time.unscaledDeltaTime);

            // Atajo ESC para cerrar el modal de Historial de Noticias
            if (_modalHistorialAbierto)
            {
                bool esc = false;
#if ENABLE_INPUT_SYSTEM
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
                if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
                if (esc)
                {
                    CerrarHistorialNoticias();
                }
            }
        }

        // =====================================================================
        // GESTIÓN DE BURBUJAS / TOASTS LATERALES (LADO DERECHO)
        // =====================================================================

        private void MostrarBurbujaNoticia(RegistroAnuncio anuncio)
        {
            if (anuncio == null) return;
            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida || _contenedorBurbujasRect == null) return;

            // Si ya hay demasiadas burbujas en pantalla, retirar la más antigua para mantener el HUD limpio
            while (_burbujasActivas.Count >= Mathf.Max(1, maxBurbujasSimultaneas))
            {
                DestruirBurbujaEnIndice(0);
            }

            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);
            Color colorCat = ObtenerColorCategoria(anuncio.tipo);

            GameObject card = new GameObject($"NoticiaToast_{_burbujasActivas.Count + 1}",
                typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Outline), typeof(Button), typeof(LayoutElement));
            card.transform.SetParent(_contenedorBurbujasRect, false);

            LayoutElement cardLe = card.GetComponent<LayoutElement>();
            cardLe.minWidth = 336f;
            cardLe.preferredWidth = 336f;

            ContentSizeFitter csf = card.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup rootVlg = card.AddComponent<VerticalLayoutGroup>();
            rootVlg.padding = new RectOffset(0, 0, 0, 0);
            rootVlg.spacing = 0f;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            CanvasGroup cg = card.GetComponent<CanvasGroup>();
            cg.alpha = 0f;

            Image bg = card.GetComponent<Image>();
            Color fondoCol = p.modalPanelBackground;
            fondoCol.a = 0.95f;
            bg.color = fondoCol;

            Outline outl = card.GetComponent<Outline>();
            outl.effectDistance = new Vector2(1.4f, -1.4f);
            outl.effectColor = colorCat;

            Button btnCard = card.GetComponent<Button>();
            btnCard.targetGraphic = bg;
            btnCard.onClick.AddListener(AbrirHistorialNoticias);

            // Cuerpo horizontal: franja izquierda de color + contenido
            GameObject filaBody = new GameObject("FilaBody", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            filaBody.transform.SetParent(card.transform, false);
            HorizontalLayoutGroup bodyHlg = filaBody.GetComponent<HorizontalLayoutGroup>();
            bodyHlg.spacing = 0f;
            bodyHlg.childControlWidth = true;
            bodyHlg.childControlHeight = true;
            bodyHlg.childForceExpandWidth = false;
            bodyHlg.childForceExpandHeight = true;

            GameObject stripObj = new GameObject("FranjaCat", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stripObj.transform.SetParent(filaBody.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 5f;
            Image stripImg = stripObj.GetComponent<Image>();
            stripImg.color = colorCat;
            stripImg.raycastTarget = false;

            GameObject colTxt = new GameObject("ColTexto", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colTxt.transform.SetParent(filaBody.transform, false);
            colTxt.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup txtVlg = colTxt.GetComponent<VerticalLayoutGroup>();
            txtVlg.padding = new RectOffset(10, 10, 8, 8);
            txtVlg.spacing = 4f;
            txtVlg.childControlWidth = true;
            txtVlg.childControlHeight = true;
            txtVlg.childForceExpandWidth = true;
            txtVlg.childForceExpandHeight = false;

            // Fila meta: Badge categoría + Fecha + botón × cerrar
            GameObject metaRow = new GameObject("MetaRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            metaRow.transform.SetParent(colTxt.transform, false);
            metaRow.GetComponent<LayoutElement>().preferredHeight = 18f;
            HorizontalLayoutGroup mHlg = metaRow.GetComponent<HorizontalLayoutGroup>();
            mHlg.spacing = 6f;
            mHlg.childAlignment = TextAnchor.MiddleLeft;
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = false;
            mHlg.childForceExpandHeight = true;

            GameObject badgeObj = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            badgeObj.transform.SetParent(metaRow.transform, false);
            Image badgeBg = badgeObj.GetComponent<Image>();
            badgeBg.color = colorCat;
            badgeBg.raycastTarget = false;
            HorizontalLayoutGroup bHlg = badgeObj.GetComponent<HorizontalLayoutGroup>();
            bHlg.padding = new RectOffset(6, 6, 1, 1);
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            TextMeshProUGUI badgeTxt = CrearTexto(badgeObj.transform, "LblCat", ObtenerEtiquetaCategoriaCorta(anuncio.tipo), 9f, FontStyles.Bold, TextAlignmentOptions.Center);
            badgeTxt.color = Color.white;

            string fechaStr = anuncio.fecha.EsValida
                ? TimeControlManager.FormatSpanishDate(anuncio.fecha.dia, anuncio.fecha.mes, anuncio.fecha.ano)
                : "";
            TextMeshProUGUI fechaTxt = CrearTexto(metaRow.transform, "Fecha", fechaStr, 9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineRight);
            fechaTxt.color = p.headerSubtitleColor;
            fechaTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // Botón discreto "×" para cerrar esta burbuja sin abrir historial
            GameObject closeObj = new GameObject("BtnDismiss", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            closeObj.transform.SetParent(metaRow.transform, false);
            closeObj.GetComponent<LayoutElement>().preferredWidth = 18f;
            Image closeBg = closeObj.GetComponent<Image>();
            closeBg.color = new Color(1f, 1f, 1f, 0.08f);
            Button closeBtn = closeObj.GetComponent<Button>();
            closeBtn.targetGraphic = closeBg;
            TextMeshProUGUI closeTxt = CrearTexto(closeObj.transform, "X", "×", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            closeTxt.color = p.headerSubtitleColor;
            EstirarRect(closeTxt.rectTransform);

            // Titular
            string titular = !string.IsNullOrWhiteSpace(anuncio.titular) ? anuncio.titular : "Noticia de la Industria";
            TextMeshProUGUI titularTxt = CrearTexto(colTxt.transform, "Titular", titular, 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            titularTxt.color = p.headerTitleColor;
            titularTxt.textWrappingMode = TextWrappingModes.Normal;

            // Mensaje (compacto, 2–3 líneas máx.)
            TextMeshProUGUI mensajeTxt = CrearTexto(colTxt.transform, "Mensaje", anuncio.mensaje ?? "", 11f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            mensajeTxt.color = p.cardUnlockedDescText;
            mensajeTxt.textWrappingMode = TextWrappingModes.Normal;
            mensajeTxt.overflowMode = TextOverflowModes.Ellipsis;
            mensajeTxt.maxVisibleLines = 3;

            // Barra inferior de tiempo restante
            GameObject barTrack = new GameObject("BarraTiempo", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            barTrack.transform.SetParent(card.transform, false);
            barTrack.GetComponent<LayoutElement>().preferredHeight = 3f;
            Image trackImg = barTrack.GetComponent<Image>();
            trackImg.color = new Color(0f, 0f, 0f, 0.25f);
            trackImg.raycastTarget = false;

            GameObject barFill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barTrack.transform, false);
            RectTransform fillRt = barFill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image fillImg = barFill.GetComponent<Image>();
            fillImg.color = colorCat;
            fillImg.raycastTarget = false;

            BurbujaNoticiaActiva burbuja = new BurbujaNoticiaActiva
            {
                anuncio = anuncio,
                root = card,
                rect = card.GetComponent<RectTransform>(),
                canvasGroup = cg,
                fondo = bg,
                borde = outl,
                franjaIzquierda = stripImg,
                badgeFondo = badgeBg,
                badgeTexto = badgeTxt,
                fechaTexto = fechaTxt,
                titularTexto = titularTxt,
                mensajeTexto = mensajeTxt,
                barraTiempoFill = fillRt,
                barraTiempoImg = fillImg,
                edadSegundos = 0f,
                duracionTotal = Mathf.Max(3f, duracionBurbujaSegundos),
                cerrandoManual = false
            };

            closeBtn.onClick.AddListener(() =>
            {
                burbuja.cerrandoManual = true;
                burbuja.edadSegundos = Mathf.Max(burbuja.edadSegundos, burbuja.duracionTotal - duracionSalidaBurbuja);
            });

            _burbujasActivas.Add(burbuja);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorBurbujasRect);
        }

        private void ActualizarBurbujasActivas(float dt)
        {
            if (_burbujasActivas.Count == 0) return;

            bool huboEliminacion = false;
            for (int i = _burbujasActivas.Count - 1; i >= 0; i--)
            {
                BurbujaNoticiaActiva b = _burbujasActivas[i];
                if (b == null || b.root == null)
                {
                    _burbujasActivas.RemoveAt(i);
                    huboEliminacion = true;
                    continue;
                }

                b.edadSegundos += dt;

                float restante01 = Mathf.Clamp01(1f - (b.edadSegundos / b.duracionTotal));
                if (b.barraTiempoFill != null)
                {
                    b.barraTiempoFill.anchorMax = new Vector2(restante01, 1f);
                }

                if (b.edadSegundos < duracionEntradaBurbuja)
                {
                    float kIn = Mathf.Clamp01(b.edadSegundos / Mathf.Max(0.05f, duracionEntradaBurbuja));
                    b.canvasGroup.alpha = kIn;
                    float sc = Mathf.Lerp(0.92f, 1f, kIn);
                    b.rect.localScale = new Vector3(sc, sc, 1f);
                }
                else if (b.edadSegundos >= b.duracionTotal - duracionSalidaBurbuja)
                {
                    float tOut = b.edadSegundos - (b.duracionTotal - duracionSalidaBurbuja);
                    float kOut = 1f - Mathf.Clamp01(tOut / Mathf.Max(0.05f, duracionSalidaBurbuja));
                    b.canvasGroup.alpha = kOut;
                    if (b.edadSegundos >= b.duracionTotal)
                    {
                        Destroy(b.root);
                        _burbujasActivas.RemoveAt(i);
                        huboEliminacion = true;
                    }
                }
                else
                {
                    b.canvasGroup.alpha = 1f;
                    b.rect.localScale = Vector3.one;
                }
            }

            if (huboEliminacion && _contenedorBurbujasRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorBurbujasRect);
            }
        }

        private void DestruirBurbujaEnIndice(int idx)
        {
            if (idx < 0 || idx >= _burbujasActivas.Count) return;
            BurbujaNoticiaActiva b = _burbujasActivas[idx];
            if (b != null && b.root != null)
            {
                Destroy(b.root);
            }
            _burbujasActivas.RemoveAt(idx);
        }

        private void LimpiarTodasLasBurbujas()
        {
            for (int i = 0; i < _burbujasActivas.Count; i++)
            {
                if (_burbujasActivas[i] != null && _burbujasActivas[i].root != null)
                {
                    Destroy(_burbujasActivas[i].root);
                }
            }
            _burbujasActivas.Clear();
        }

        private void ActualizarBadgeNoLeidas()
        {
            if (_badgeNoLeidasObj == null || _badgeNoLeidasText == null) return;

            bool mostrar = _noticiasSinLeer > 0;
            _badgeNoLeidasObj.SetActive(mostrar);
            if (mostrar)
            {
                _badgeNoLeidasText.text = _noticiasSinLeer > 99 ? "99+" : _noticiasSinLeer.ToString();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DE BOTÓN HUD, CONTENEDOR TOASTS Y MODAL HISTORIAL
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida) return;
            ResolverReferencias();
            if (canvasDestino == null) return;

            Transform contenedorGameplay = _studioGameplayHudPanel != null
                ? _studioGameplayHudPanel.transform
                : canvasDestino.transform;

            ConstruirBotonNoticiasHUD(contenedorGameplay);
            ConstruirContenedorBurbujasDerecha(contenedorGameplay);
            ConstruirModalHistorialNoticias(contenedorGameplay);

            _uiConstruida = true;
            ActualizarBadgeNoLeidas();
            AplicarTemaVisual();
        }

        private void ActualizarHoverBotonCircular(float dt)
        {
            if (_botonNoticiasRect == null) return;

            float dtClamped = Mathf.Clamp(dt, 0f, 0.05f);
            float lerpFactor = 1f - Mathf.Exp(-16f * dtClamped);
            float target = _hoverBtnNoticias ? 1f : 0f;
            _hoverProgressNoticias = Mathf.Lerp(_hoverProgressNoticias, target, lerpFactor);

            float s = Mathf.Lerp(1f, 1.08f, _hoverProgressNoticias);
            _botonNoticiasRect.localScale = new Vector3(s, s, 1f);

            if (_anilloBtnNoticias != null)
            {
                _anilloBtnNoticias.color = Color.Lerp(_colorAnilloNormal, _colorAnilloHover, _hoverProgressNoticias);
            }

            if (_tooltipNoticiasCg != null)
            {
                _tooltipNoticiasCg.alpha = _hoverProgressNoticias;
            }

            if (_tooltipNoticiasRect != null)
            {
                float yOffset = Mathf.Lerp(4f, 10f, _hoverProgressNoticias);
                _tooltipNoticiasRect.anchoredPosition = new Vector2(0f, yOffset);
            }
        }

        private void ConstruirBotonNoticiasHUD(Transform parentFallback)
        {
            // Colocar directamente en el dock inferior centrado junto a los demás 6 botones circulares
            Transform dockParent = gameHudController != null ? gameHudController.ContenedorDockInferior : null;
            Button botonRef = gameHudController != null ? gameHudController.BotonDockReferencia : null;

            float diametro = 54f;
            if (botonRef != null)
            {
                RectTransform refRt = botonRef.GetComponent<RectTransform>();
                if (refRt != null && refRt.sizeDelta.x > 10f)
                {
                    diametro = refRt.sizeDelta.x;
                }
            }

            _botonNoticiasRoot = new GameObject("BotonNoticiasHUD", typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));

            if (dockParent != null)
            {
                _botonNoticiasRoot.transform.SetParent(dockParent, false);
                _botonNoticiasRoot.transform.SetAsLastSibling();

                LayoutElement le = _botonNoticiasRoot.AddComponent<LayoutElement>();
                le.minWidth = diametro;
                le.minHeight = diametro;
                le.preferredWidth = diametro;
                le.preferredHeight = diametro;
                le.flexibleWidth = 0f;
                le.flexibleHeight = 0f;

                _botonNoticiasRect = _botonNoticiasRoot.GetComponent<RectTransform>();
                _botonNoticiasRect.anchorMin = new Vector2(0.5f, 0.5f);
                _botonNoticiasRect.anchorMax = new Vector2(0.5f, 0.5f);
                _botonNoticiasRect.pivot = new Vector2(0.5f, 0.5f);
                _botonNoticiasRect.sizeDelta = new Vector2(diametro, diametro);
                _botonNoticiasRect.anchoredPosition = Vector2.zero;
            }
            else
            {
                _botonNoticiasRoot.transform.SetParent(parentFallback, false);
                _botonNoticiasRect = _botonNoticiasRoot.GetComponent<RectTransform>();
                _botonNoticiasRect.anchorMin = new Vector2(0.5f, 0f);
                _botonNoticiasRect.anchorMax = new Vector2(0.5f, 0f);
                _botonNoticiasRect.pivot = new Vector2(0.5f, 0.5f);
                _botonNoticiasRect.sizeDelta = new Vector2(diametro, diametro);
                _botonNoticiasRect.anchoredPosition = new Vector2(220f, 44f);
            }

            // Relleno circular (igual a circleFillImage del dock)
            _bgBtnNoticias = _botonNoticiasRoot.GetComponent<Image>();
            _bgBtnNoticias.sprite = ObtenerSpriteCirculo();
            _bgBtnNoticias.preserveAspect = true;

            _btnAbrirNoticias = _botonNoticiasRoot.GetComponent<Button>();
            _btnAbrirNoticias.targetGraphic = _bgBtnNoticias;
            _btnAbrirNoticias.onClick.AddListener(AbrirHistorialNoticias);

            // Hover triggers idénticos a GameHUDController
            EventTrigger trigger = _botonNoticiasRoot.GetComponent<EventTrigger>();
            var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enterEntry.callback.AddListener(_ => _hoverBtnNoticias = true);
            trigger.triggers.Add(enterEntry);

            var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exitEntry.callback.AddListener(_ => _hoverBtnNoticias = false);
            trigger.triggers.Add(exitEntry);

            // Aro exterior fino (igual a circleRingImage del dock)
            GameObject ringObj = new GameObject("CircleRing", typeof(RectTransform), typeof(Image));
            ringObj.transform.SetParent(_botonNoticiasRoot.transform, false);
            EstirarRect(ringObj.GetComponent<RectTransform>());
            _anilloBtnNoticias = ringObj.GetComponent<Image>();
            _anilloBtnNoticias.sprite = ObtenerSpriteAnilloCircular();
            _anilloBtnNoticias.color = _colorAnilloNormal;
            _anilloBtnNoticias.raycastTarget = false;

            // Ícono minimalista blanco de periódico/noticias centrado dentro del círculo
            GameObject iconObj = new GameObject("IconoNoticias", typeof(RectTransform), typeof(Image));
            iconObj.transform.SetParent(_botonNoticiasRoot.transform, false);
            RectTransform iRt = iconObj.GetComponent<RectTransform>();
            iRt.anchorMin = new Vector2(0.5f, 0.5f);
            iRt.anchorMax = new Vector2(0.5f, 0.5f);
            iRt.pivot = new Vector2(0.5f, 0.5f);
            iRt.sizeDelta = new Vector2(24f, 24f);
            iRt.anchoredPosition = Vector2.zero;
            _iconoBtnNoticias = iconObj.GetComponent<Image>();
            _iconoBtnNoticias.sprite = ObtenerSpriteIconoNoticias();
            _iconoBtnNoticias.preserveAspect = true;
            _iconoBtnNoticias.color = new Color32(248, 250, 252, 255);
            _iconoBtnNoticias.raycastTarget = false;

            // Tooltip flotante encima del botón al pasar el cursor ("Noticias")
            GameObject ttObj = new GameObject("TooltipNoticias", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            ttObj.transform.SetParent(_botonNoticiasRoot.transform, false);
            _tooltipNoticiasRect = ttObj.GetComponent<RectTransform>();
            _tooltipNoticiasRect.anchorMin = new Vector2(0.5f, 1f);
            _tooltipNoticiasRect.anchorMax = new Vector2(0.5f, 1f);
            _tooltipNoticiasRect.pivot = new Vector2(0.5f, 0f);
            _tooltipNoticiasRect.sizeDelta = new Vector2(82f, 24f);
            _tooltipNoticiasRect.anchoredPosition = new Vector2(0f, 6f);

            _tooltipNoticiasCg = ttObj.GetComponent<CanvasGroup>();
            _tooltipNoticiasCg.alpha = 0f;
            _tooltipNoticiasCg.interactable = false;
            _tooltipNoticiasCg.blocksRaycasts = false;

            _tooltipNoticiasBg = ttObj.GetComponent<Image>();
            _tooltipNoticiasBg.raycastTarget = false;

            _tooltipNoticiasText = CrearTexto(ttObj.transform, "TooltipLabel", "Noticias", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_tooltipNoticiasText.rectTransform);

            // Burbujita roja indicadora de noticias sin leer (esquina superior derecha del círculo)
            _badgeNoLeidasObj = new GameObject("BadgeSinLeer", typeof(RectTransform), typeof(Image));
            _badgeNoLeidasObj.transform.SetParent(_botonNoticiasRoot.transform, false);
            RectTransform bRt = _badgeNoLeidasObj.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 1f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.pivot = new Vector2(0.5f, 0.5f);
            bRt.anchoredPosition = new Vector2(-4f, -4f);
            bRt.sizeDelta = new Vector2(22f, 22f);

            _badgeNoLeidasBg = _badgeNoLeidasObj.GetComponent<Image>();
            _badgeNoLeidasBg.sprite = ObtenerSpriteCirculo();
            _badgeNoLeidasBg.color = ColorBadgeAlerta;
            _badgeNoLeidasBg.raycastTarget = false;

            _badgeNoLeidasText = CrearTexto(_badgeNoLeidasObj.transform, "Count", "0", 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            _badgeNoLeidasText.color = Color.white;
            EstirarRect(_badgeNoLeidasText.rectTransform);
            _badgeNoLeidasObj.SetActive(false);

            bool gameplayActivo = EstaEnGameplayActivo();
            _botonNoticiasRoot.SetActive(gameplayActivo);

            if (dockParent is RectTransform dockRt)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(dockRt);
            }
        }

        private void ConstruirContenedorBurbujasDerecha(Transform parent)
        {
            _contenedorBurbujasRoot = new GameObject("ContenedorNotificacionesNoticias", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _contenedorBurbujasRoot.transform.SetParent(parent, false);

            // Lado derecho inferior (espacio libre sin tocar la gráfica de ventas ni el dock central)
            _contenedorBurbujasRect = _contenedorBurbujasRoot.GetComponent<RectTransform>();
            _contenedorBurbujasRect.anchorMin = new Vector2(1f, 0f);
            _contenedorBurbujasRect.anchorMax = new Vector2(1f, 0f);
            _contenedorBurbujasRect.pivot = new Vector2(1f, 0f);
            _contenedorBurbujasRect.anchoredPosition = new Vector2(-22f, 24f);
            _contenedorBurbujasRect.sizeDelta = new Vector2(340f, 0f);

            VerticalLayoutGroup vlg = _contenedorBurbujasRoot.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.LowerRight;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = _contenedorBurbujasRoot.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            bool gameplayActivo = EstaEnGameplayActivo();
            _contenedorBurbujasRoot.SetActive(gameplayActivo);
        }

        private void ConstruirModalHistorialNoticias(Transform parent)
        {
            _modalHistorialRoot = new GameObject("ModalHistorialNoticias", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalHistorialRoot.transform.SetParent(parent, false);
            EstirarRect(_modalHistorialRoot.GetComponent<RectTransform>());
            _modalHistorialCanvasGroup = _modalHistorialRoot.GetComponent<CanvasGroup>();
            _veloHistorialBg = _modalHistorialRoot.GetComponent<Image>();
            _veloHistorialBg.raycastTarget = true;

            // Ventana principal a pantalla completa (responsiva para PC y móviles)
            GameObject win = new GameObject("VentanaHistorialNoticias", typeof(RectTransform), typeof(Image), typeof(Outline));
            win.transform.SetParent(_modalHistorialRoot.transform, false);
            RectTransform wRt = win.GetComponent<RectTransform>();
            EstirarRect(wRt);

            _ventanaHistorialBg = win.GetComponent<Image>();
            _ventanaHistorialOutline = win.GetComponent<Outline>();
            _ventanaHistorialOutline.effectDistance = new Vector2(1.5f, -1.5f);

            // Franja superior de acento
            GameObject topStrip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            topStrip.transform.SetParent(win.transform, false);
            RectTransform tsRt = topStrip.GetComponent<RectTransform>();
            tsRt.anchorMin = new Vector2(0f, 1f);
            tsRt.anchorMax = new Vector2(1f, 1f);
            tsRt.pivot = new Vector2(0.5f, 1f);
            tsRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTopHistorial = topStrip.GetComponent<Image>();
            _franjaTopHistorial.raycastTarget = false;

            // Botón "X" esquina superior derecha
            CrearBoton(win.transform, "BtnCerrarHistorialX", "X", 14.5f, FontStyles.Bold,
                out _btnCerrarHistorialX, out _bgBtnCerrarX, out _txtBtnCerrarX);
            RectTransform xRt = _btnCerrarHistorialX.GetComponent<RectTransform>();
            xRt.anchorMin = new Vector2(1f, 1f);
            xRt.anchorMax = new Vector2(1f, 1f);
            xRt.pivot = new Vector2(1f, 1f);
            xRt.sizeDelta = new Vector2(34f, 34f);
            xRt.anchoredPosition = new Vector2(-14f, -14f);
            _btnCerrarHistorialX.onClick.AddListener(CerrarHistorialNoticias);

            // Layout interno
            GameObject layout = new GameObject("LayoutInterior", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layout.transform.SetParent(win.transform, false);
            RectTransform lRt = layout.GetComponent<RectTransform>();
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = new Vector2(22f, 18f);
            lRt.offsetMax = new Vector2(-22f, -16f);

            VerticalLayoutGroup mainVlg = layout.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 10f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // Cabecera
            GameObject header = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layout.transform, false);
            LayoutElement cabLe = header.GetComponent<LayoutElement>();
            cabLe.minHeight = 52f;
            cabLe.preferredHeight = 52f;
            cabLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hHlg = header.GetComponent<HorizontalLayoutGroup>();
            hHlg.padding = new RectOffset(0, 44, 0, 0);
            hHlg.spacing = 10f;
            hHlg.childAlignment = TextAnchor.MiddleLeft;
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;
            hHlg.childForceExpandWidth = false;
            hHlg.childForceExpandHeight = true;

            GameObject hLeft = new GameObject("Titulos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hLeft.transform.SetParent(header.transform, false);
            hLeft.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup hlVlg = hLeft.GetComponent<VerticalLayoutGroup>();
            hlVlg.spacing = 2f;
            hlVlg.childControlWidth = true;
            hlVlg.childControlHeight = true;

            _subtituloHistorialText = CrearTexto(hLeft.transform, "Sub", "PRENSA Y MERCADO  •  HISTORIAL DE ANUNCIOS", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _subtituloHistorialText.characterSpacing = 2.0f;
            _tituloHistorialText = CrearTexto(hLeft.transform, "Tit", "Noticias de la Industria", 21f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);

            _contadorHistorialText = CrearTexto(header.transform, "Contador", "0 noticias", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            _contadorHistorialText.gameObject.AddComponent<LayoutElement>().preferredWidth = 160f;

            // Divisor
            GameObject div = new GameObject("Divisor", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(layout.transform, false);
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 1.5f;
            divLe.preferredHeight = 1.5f;
            divLe.flexibleHeight = 0f;
            _lineaDivHistorial = div.GetComponent<Image>();
            _lineaDivHistorial.raycastTarget = false;

            // Barra de filtros por categoría
            GameObject filtrosRow = new GameObject("FiltrosNoticias", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filtrosRow.transform.SetParent(layout.transform, false);
            LayoutElement filtLe = filtrosRow.GetComponent<LayoutElement>();
            filtLe.minHeight = 36f;
            filtLe.preferredHeight = 36f;
            filtLe.flexibleHeight = 0f;
            HorizontalLayoutGroup fHlg = filtrosRow.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 8f;
            fHlg.childControlWidth = true;
            fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = true;
            fHlg.childForceExpandHeight = true;

            (FiltroCategoriaNoticias filtro, string etiqueta)[] defsFiltro =
            {
                (FiltroCategoriaNoticias.Todas, "TODAS"),
                (FiltroCategoriaNoticias.Juegos, "JUEGOS"),
                (FiltroCategoriaNoticias.PreReservas, "PRE-RESERVAS"),
                (FiltroCategoriaNoticias.Consolas, "CONSOLAS"),
                (FiltroCategoriaNoticias.Estudio, "MI ESTUDIO")
            };

            _botonesFiltro.Clear();
            _bgFiltros.Clear();
            _txtFiltros.Clear();
            for (int i = 0; i < defsFiltro.Length; i++)
            {
                FiltroCategoriaNoticias filtroCapturado = defsFiltro[i].filtro;
                CrearBoton(filtrosRow.transform, $"Filtro_{filtroCapturado}", defsFiltro[i].etiqueta, 11f, FontStyles.Bold,
                    out Button fBtn, out Image fBg, out TextMeshProUGUI fTxt);
                fBtn.onClick.AddListener(() =>
                {
                    _filtroActivo = filtroCapturado;
                    RefrescarListadoHistorial();
                    AplicarTemaVisual();
                });
                _botonesFiltro.Add(fBtn);
                _bgFiltros.Add(fBg);
                _txtFiltros.Add(fTxt);
            }

            // Área Scrollable de Historial (ocupa 100% del alto restante)
            GameObject scrollContainer = new GameObject("ScrollHistorialNoticias", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            scrollContainer.transform.SetParent(layout.transform, false);
            LayoutElement scLe = scrollContainer.GetComponent<LayoutElement>();
            scLe.minHeight = 200f;
            scLe.preferredHeight = 0f;
            scLe.flexibleHeight = 1f;
            _scrollHistorialBg = scrollContainer.GetComponent<Image>();

            _scrollHistorial = scrollContainer.GetComponent<ScrollRect>();
            _scrollHistorial.horizontal = false;
            _scrollHistorial.vertical = true;
            _scrollHistorial.movementType = ScrollRect.MovementType.Clamped;
            _scrollHistorial.inertia = true;
            _scrollHistorial.scrollSensitivity = 32f;

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            vp.transform.SetParent(scrollContainer.transform, false);
            RectTransform vpRt = vp.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(10f, 10f);
            vpRt.offsetMax = new Vector2(-24f, -10f);
            vp.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.001f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            _contentHistorialRect = content.GetComponent<RectTransform>();
            _contentHistorialRect.anchorMin = new Vector2(0f, 1f);
            _contentHistorialRect.anchorMax = new Vector2(1f, 1f);
            _contentHistorialRect.pivot = new Vector2(0.5f, 1f);
            _contentHistorialRect.anchoredPosition = Vector2.zero;
            _contentHistorialRect.sizeDelta = Vector2.zero;

            VerticalLayoutGroup cVlg = content.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f;
            cVlg.padding = new RectOffset(2, 4, 2, 6);
            cVlg.childControlWidth = true;
            cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true;
            cVlg.childForceExpandHeight = false;

            ContentSizeFitter cCsf = content.GetComponent<ContentSizeFitter>();
            cCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            cCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Estado vacío
            _estadoVacioHistorialObj = new GameObject("EstadoVacio", typeof(RectTransform), typeof(LayoutElement));
            _estadoVacioHistorialObj.transform.SetParent(_contentHistorialRect, false);
            _estadoVacioHistorialObj.GetComponent<LayoutElement>().preferredHeight = 140f;
            _estadoVacioHistorialText = CrearTexto(_estadoVacioHistorialObj.transform, "TextoVacio",
                "Todavía no se han registrado noticias en esta categoría.", 13.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            _estadoVacioHistorialText.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_estadoVacioHistorialText.rectTransform);

            // Scrollbar vertical derecha
            GameObject sbObj = new GameObject("ScrollbarHistorial", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            sbObj.transform.SetParent(scrollContainer.transform, false);
            RectTransform sbRt = sbObj.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.anchoredPosition = new Vector2(-6f, 0f);
            sbRt.sizeDelta = new Vector2(10f, -20f);
            _scrollbarTrackBg = sbObj.GetComponent<Image>();
            _scrollbarHistorial = sbObj.GetComponent<Scrollbar>();
            _scrollbarHistorial.direction = Scrollbar.Direction.BottomToTop;

            GameObject slideArea = new GameObject("SlidingArea", typeof(RectTransform));
            slideArea.transform.SetParent(sbObj.transform, false);
            EstirarRect(slideArea.GetComponent<RectTransform>());

            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(slideArea.transform, false);
            EstirarRect(handle.GetComponent<RectTransform>());
            _scrollbarHandleImg = handle.GetComponent<Image>();
            _scrollbarHistorial.handleRect = handle.GetComponent<RectTransform>();
            _scrollbarHistorial.targetGraphic = _scrollbarHandleImg;

            _scrollHistorial.viewport = vpRt;
            _scrollHistorial.content = _contentHistorialRect;
            _scrollHistorial.verticalScrollbar = _scrollbarHistorial;
            _scrollHistorial.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

            // Pie fijo con botón Cerrar (alto estrictamente bloqueado para que no se estire)
            GameObject footer = new GameObject("Footer", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(layout.transform, false);
            LayoutElement ftLe = footer.GetComponent<LayoutElement>();
            ftLe.minHeight = 40f;
            ftLe.preferredHeight = 40f;
            ftLe.flexibleHeight = 0f;
            HorizontalLayoutGroup ftHlg = footer.GetComponent<HorizontalLayoutGroup>();
            ftHlg.childAlignment = TextAnchor.MiddleRight;
            ftHlg.childControlWidth = true;
            ftHlg.childControlHeight = true;
            ftHlg.childForceExpandWidth = false;
            ftHlg.childForceExpandHeight = false;

            GameObject ftSpacer = new GameObject("FooterSpacer", typeof(RectTransform), typeof(LayoutElement));
            ftSpacer.transform.SetParent(footer.transform, false);
            ftSpacer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnCerrarHistorial", "CERRAR (ESC)", 12.5f, FontStyles.Bold,
                out _btnCerrarHistorialFooter, out _bgBtnCerrarFooter, out _txtBtnCerrarFooter);
            LayoutElement btnFtLe = _btnCerrarHistorialFooter.gameObject.AddComponent<LayoutElement>();
            btnFtLe.minWidth = 156f;
            btnFtLe.preferredWidth = 156f;
            btnFtLe.flexibleWidth = 0f;
            btnFtLe.minHeight = 38f;
            btnFtLe.preferredHeight = 38f;
            btnFtLe.flexibleHeight = 0f;
            _btnCerrarHistorialFooter.onClick.AddListener(CerrarHistorialNoticias);

            _btnCerrarHistorialX.transform.SetAsLastSibling();
            _modalHistorialRoot.SetActive(false);
        }

        private void AsegurarFilaHistorial(int indiceFila)
        {
            while (_filasHistorial.Count <= indiceFila)
            {
                int f = _filasHistorial.Count;
                GameObject row = new GameObject($"FilaHistorial_{f + 1}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                row.transform.SetParent(_contentHistorialRect, false);
                LayoutElement rLe = row.GetComponent<LayoutElement>();
                rLe.minHeight = 88f;
                rLe.preferredHeight = 88f;
                rLe.flexibleHeight = 0f;

                HorizontalLayoutGroup rHlg = row.GetComponent<HorizontalLayoutGroup>();
                rHlg.spacing = 8f;
                rHlg.childAlignment = TextAnchor.UpperCenter;
                rHlg.childControlWidth = true;
                rHlg.childControlHeight = true;
                rHlg.childForceExpandWidth = true;
                rHlg.childForceExpandHeight = true;

                _filasHistorial.Add(row);
                _tarjetasHistorial.Add(CrearTarjetaHistorial(row.transform, f * 2));
                _tarjetasHistorial.Add(CrearTarjetaHistorial(row.transform, f * 2 + 1));
            }
        }

        private TarjetaHistorialUI CrearTarjetaHistorial(Transform parent, int idx)
        {
            GameObject card = new GameObject($"HistorialNoticia_{idx + 1}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cardLe = card.GetComponent<LayoutElement>();
            cardLe.minWidth = 0f;
            cardLe.preferredWidth = 0f;
            cardLe.flexibleWidth = 1f;
            cardLe.minHeight = 88f;
            cardLe.preferredHeight = 88f;
            cardLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = card.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 0f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            Image bg = card.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaCat", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(card.transform, false);
            LayoutElement stripLe = strip.GetComponent<LayoutElement>();
            stripLe.minWidth = 4f;
            stripLe.preferredWidth = 4f;
            stripLe.flexibleWidth = 0f;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            body.transform.SetParent(card.transform, false);
            body.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 6, 6);
            vlg.spacing = 3f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Meta: Pastilla compacta de categoría + Fecha a la derecha
            GameObject meta = new GameObject("Meta", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            meta.transform.SetParent(body.transform, false);
            LayoutElement metaLe = meta.GetComponent<LayoutElement>();
            metaLe.minHeight = 18f;
            metaLe.preferredHeight = 18f;
            metaLe.flexibleHeight = 0f;
            HorizontalLayoutGroup mHlg = meta.GetComponent<HorizontalLayoutGroup>();
            mHlg.spacing = 8f;
            mHlg.childAlignment = TextAnchor.MiddleLeft;
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = false;
            mHlg.childForceExpandHeight = true;

            GameObject badge = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            badge.transform.SetParent(meta.transform, false);
            LayoutElement badgeLe = badge.GetComponent<LayoutElement>();
            badgeLe.minWidth = 112f;
            badgeLe.preferredWidth = 152f;
            badgeLe.flexibleWidth = 0f;
            Image badgeBg = badge.GetComponent<Image>();
            badgeBg.raycastTarget = false;
            HorizontalLayoutGroup bHlg = badge.GetComponent<HorizontalLayoutGroup>();
            bHlg.padding = new RectOffset(6, 6, 1, 1);
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            TextMeshProUGUI badgeTxt = CrearTexto(badge.transform, "Cat", "", 9f, FontStyles.Bold, TextAlignmentOptions.Center);
            badgeTxt.enableAutoSizing = true;
            badgeTxt.fontSizeMin = 7.5f;
            badgeTxt.fontSizeMax = 9.5f;
            badgeTxt.color = Color.white;

            TextMeshProUGUI fechaTxt = CrearTexto(meta.transform, "Fecha", "", 10f, FontStyles.Normal, TextAlignmentOptions.MidlineRight);
            fechaTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI titularTxt = CrearTexto(body.transform, "Titular", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            titularTxt.enableAutoSizing = true;
            titularTxt.fontSizeMin = 10f;
            titularTxt.fontSizeMax = 12.5f;
            titularTxt.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement titLe = titularTxt.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 18f;
            titLe.preferredHeight = 18f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI mensajeTxt = CrearTexto(body.transform, "Mensaje", "", 10.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            mensajeTxt.textWrappingMode = TextWrappingModes.Normal;
            mensajeTxt.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement msgLe = mensajeTxt.gameObject.AddComponent<LayoutElement>();
            msgLe.minHeight = 32f;
            msgLe.preferredHeight = 34f;
            msgLe.flexibleHeight = 0f;

            return new TarjetaHistorialUI
            {
                root = card,
                fondo = bg,
                franjaIzquierda = stripImg,
                badgeFondo = badgeBg,
                badgeTexto = badgeTxt,
                fechaTexto = fechaTxt,
                titularTexto = titularTxt,
                mensajeTexto = mensajeTxt
            };
        }

        private void RefrescarListadoHistorial()
        {
            if (!_uiConstruida || _contentHistorialRect == null) return;

            List<RegistroAnuncio> filtradas = new List<RegistroAnuncio>();
            IReadOnlyList<RegistroAnuncio> todas = sistemaAnuncios != null ? sistemaAnuncios.HistorialAnuncios : null;
            int totalGeneral = todas != null ? todas.Count : 0;

            if (todas != null)
            {
                // Orden inverso: las más recientes primero arriba
                for (int i = todas.Count - 1; i >= 0; i--)
                {
                    RegistroAnuncio r = todas[i];
                    if (r == null) continue;
                    if (CoincideConFiltro(r.tipo, _filtroActivo))
                    {
                        filtradas.Add(r);
                    }
                }
            }

            if (_contadorHistorialText != null)
            {
                _contadorHistorialText.text = _filtroActivo == FiltroCategoriaNoticias.Todas
                    ? $"{totalGeneral} {(totalGeneral == 1 ? "noticia" : "noticias")}"
                    : $"{filtradas.Count} de {totalGeneral}";
            }

            bool hayNoticias = filtradas.Count > 0;
            _estadoVacioHistorialObj.SetActive(!hayNoticias);

            int filasNecesarias = (filtradas.Count + 1) / 2;
            if (filasNecesarias > 0)
            {
                AsegurarFilaHistorial(filasNecesarias - 1);
            }

            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);

            for (int f = 0; f < _filasHistorial.Count; f++)
            {
                bool filaActiva = f < filasNecesarias;
                _filasHistorial[f].SetActive(filaActiva);
                if (!filaActiva) continue;

                for (int col = 0; col < 2; col++)
                {
                    int idx = f * 2 + col;
                    TarjetaHistorialUI ui = _tarjetasHistorial[idx];
                    if (idx < filtradas.Count)
                    {
                        RegistroAnuncio reg = filtradas[idx];
                        ui.root.SetActive(true);
                        Color cCat = ObtenerColorCategoria(reg.tipo);

                        ui.fondo.color = p.cardUnlockedBg;
                        ui.franjaIzquierda.color = cCat;
                        ui.badgeFondo.color = cCat;
                        ui.badgeTexto.text = !string.IsNullOrWhiteSpace(reg.categoriaTexto)
                            ? reg.categoriaTexto.ToUpperInvariant()
                            : ObtenerEtiquetaCategoriaCorta(reg.tipo);
                        ui.badgeTexto.color = MenuThemeController.ObtenerTextoContrastado(cCat);

                        ui.fechaTexto.text = reg.fecha.EsValida
                            ? TimeControlManager.FormatSpanishDate(reg.fecha.dia, reg.fecha.mes, reg.fecha.ano)
                            : "";
                        ui.fechaTexto.color = p.headerSubtitleColor;

                        ui.titularTexto.text = !string.IsNullOrWhiteSpace(reg.titular) ? reg.titular : "Noticia de la Industria";
                        ui.titularTexto.color = p.cardUnlockedTitleText;

                        string cuerpo = reg.mensaje ?? "";
                        if (reg.tipo == TipoAnuncioSistema.PreReservasJuego && reg.cantidadPreReservas > 0L)
                        {
                            cuerpo += $"  •  <b>Pre-reservas:</b> {GeneradorTextosAnuncios.FormatearCantidadReservas(reg.cantidadPreReservas)}";
                        }
                        ui.mensajeTexto.text = cuerpo;
                        ui.mensajeTexto.color = p.cardUnlockedDescText;
                    }
                    else
                    {
                        // Hueco derecho vacío cuando la cantidad de noticias es impar (mantiene alineación 50/50)
                        ui.root.SetActive(true);
                        ui.fondo.color = new Color(0f, 0f, 0f, 0f);
                        ui.franjaIzquierda.color = new Color(0f, 0f, 0f, 0f);
                        ui.badgeFondo.color = new Color(0f, 0f, 0f, 0f);
                        ui.badgeTexto.text = "";
                        ui.fechaTexto.text = "";
                        ui.titularTexto.text = "";
                        ui.mensajeTexto.text = "";
                    }
                }
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentHistorialRect);
            if (_scrollHistorial != null)
            {
                _scrollHistorial.verticalNormalizedPosition = 1f;
            }
        }

        private static bool CoincideConFiltro(TipoAnuncioSistema tipo, FiltroCategoriaNoticias filtro) => filtro switch
        {
            FiltroCategoriaNoticias.Juegos => tipo == TipoAnuncioSistema.DesarrolloJuego || tipo == TipoAnuncioSistema.LanzamientoJuego,
            FiltroCategoriaNoticias.PreReservas => tipo == TipoAnuncioSistema.PreReservasJuego,
            FiltroCategoriaNoticias.Consolas => tipo == TipoAnuncioSistema.PreLanzamientoConsola || tipo == TipoAnuncioSistema.LanzamientoConsola,
            FiltroCategoriaNoticias.Estudio => tipo == TipoAnuncioSistema.NuevaEmpresaJugador,
            _ => true
        };

        // =====================================================================
        // TEMA VISUAL 60-30-10
        // =====================================================================

        public void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme tema = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(tema);

            // 1. Botón circular NOTICIAS (mismo estilo exacto que el botón de 3 rayas y los del dock)
            if (_btnAbrirNoticias != null && _bgBtnNoticias != null)
            {
                Color fillNormal = tema != null ? tema.secondary30Surface : p.cardUnlockedBg;
                Color fillHover = tema != null ? tema.secondary30Hover : p.cardUnlockedHoverBg;
                Color fillPressed = tema != null ? tema.secondary30Pressed : p.cardUnlockedPressedBg;
                _colorAnilloHover = tema != null ? tema.tertiary10Accent : p.topAccentStripColor;
                _colorAnilloNormal = p.isCoffeeCreamTheme
                    ? new Color(0.75f, 0.58f, 0.44f, 0.52f)
                    : new Color(0.58f, 0.72f, 0.88f, 0.42f);

                _bgBtnNoticias.color = Color.white;
                ColorBlock cb = _btnAbrirNoticias.colors;
                cb.normalColor = fillNormal;
                cb.highlightedColor = fillHover;
                cb.pressedColor = fillPressed;
                cb.selectedColor = fillNormal;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                _btnAbrirNoticias.colors = cb;

                if (_anilloBtnNoticias != null)
                {
                    _anilloBtnNoticias.color = Color.Lerp(_colorAnilloNormal, _colorAnilloHover, _hoverProgressNoticias);
                }

                if (_iconoBtnNoticias != null)
                {
                    _iconoBtnNoticias.color = tema != null ? tema.textOnSecondary30Primary : new Color32(248, 250, 252, 255);
                }

                if (_tooltipNoticiasBg != null)
                {
                    Color ttBg = p.modalPanelBackground;
                    ttBg.a = 0.94f;
                    _tooltipNoticiasBg.color = ttBg;
                }
                if (_tooltipNoticiasText != null)
                {
                    _tooltipNoticiasText.color = p.headerTitleColor;
                }
            }

            // 2. Burbujas activas en el lado derecho
            for (int i = 0; i < _burbujasActivas.Count; i++)
            {
                BurbujaNoticiaActiva b = _burbujasActivas[i];
                if (b == null || b.root == null) continue;
                Color fondoCol = p.modalPanelBackground;
                fondoCol.a = 0.95f;
                b.fondo.color = fondoCol;
                b.fechaTexto.color = p.headerSubtitleColor;
                b.titularTexto.color = p.headerTitleColor;
                b.mensajeTexto.color = p.cardUnlockedDescText;
            }

            // 3. Modal de Historial
            if (_modalHistorialRoot != null)
            {
                _veloHistorialBg.color = p.backdropVeilColor;
                _ventanaHistorialBg.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
                _ventanaHistorialOutline.effectColor = p.headerDividerColor;
                _franjaTopHistorial.color = p.topAccentStripColor;
                _lineaDivHistorial.color = p.headerDividerColor;

                _subtituloHistorialText.color = p.topAccentStripColor;
                _tituloHistorialText.color = p.headerTitleColor;
                _contadorHistorialText.color = p.topAccentStripColor;

                Color contSutil = p.isCoffeeCreamTheme
                    ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                    : new Color(0.03f, 0.05f, 0.10f, 0.36f);
                _scrollHistorialBg.color = contSutil;
                _estadoVacioHistorialText.color = p.headerSubtitleColor;

                Color track = p.cardLockedBg;
                track.a = 0.65f;
                _scrollbarTrackBg.color = track;
                _scrollbarHandleImg.color = Color.white;
                ColorBlock scb = _scrollbarHistorial.colors;
                scb.normalColor = p.topAccentStripColor;
                scb.highlightedColor = p.footerNextBtnHover;
                scb.pressedColor = p.footerNextBtnPressed;
                scb.selectedColor = p.topAccentStripColor;
                scb.colorMultiplier = 1f;
                _scrollbarHistorial.colors = scb;

                for (int i = 0; i < _botonesFiltro.Count; i++)
                {
                    bool activo = (int)_filtroActivo == i;
                    EstiloBoton(_botonesFiltro[i], _bgFiltros[i], _txtFiltros[i],
                        activo ? p.paginationActiveBg : p.cardUnlockedBg,
                        activo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                        p.cardUnlockedPressedBg,
                        activo ? p.paginationActiveText : p.cardUnlockedTitleText);
                }

                EstiloBoton(_btnCerrarHistorialX, _bgBtnCerrarX, _txtBtnCerrarX,
                    p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

                EstiloBoton(_btnCerrarHistorialFooter, _bgBtnCerrarFooter, _txtBtnCerrarFooter,
                    p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

                for (int i = 0; i < _tarjetasHistorial.Count; i++)
                {
                    TarjetaHistorialUI ui = _tarjetasHistorial[i];
                    if (ui == null || ui.root == null || !ui.root.activeInHierarchy) continue;
                    if (string.IsNullOrEmpty(ui.titularTexto.text))
                    {
                        ui.fondo.color = new Color(0f, 0f, 0f, 0f);
                        continue;
                    }
                    ui.fondo.color = p.cardUnlockedBg;
                    ui.fechaTexto.color = p.headerSubtitleColor;
                    ui.titularTexto.color = p.cardUnlockedTitleText;
                    ui.mensajeTexto.color = p.cardUnlockedDescText;
                }
            }
        }

        // =====================================================================
        // HELPERS VISUALES
        // =====================================================================

        private static Color ObtenerColorCategoria(TipoAnuncioSistema tipo) => tipo switch
        {
            TipoAnuncioSistema.NuevaEmpresaJugador => ColorCatNuevaEmpresa,
            TipoAnuncioSistema.DesarrolloJuego => ColorCatDesarrollo,
            TipoAnuncioSistema.PreReservasJuego => ColorCatPreReservas,
            TipoAnuncioSistema.LanzamientoJuego => ColorCatLanzJuego,
            TipoAnuncioSistema.PreLanzamientoConsola => ColorCatPreConsola,
            TipoAnuncioSistema.LanzamientoConsola => ColorCatLanzConsola,
            _ => ColorCatDesarrollo
        };

        private static string ObtenerEtiquetaCategoriaCorta(TipoAnuncioSistema tipo) => tipo switch
        {
            TipoAnuncioSistema.NuevaEmpresaJugador => "NUEVO ESTUDIO",
            TipoAnuncioSistema.DesarrolloJuego => "EN DESARROLLO",
            TipoAnuncioSistema.PreReservasJuego => "PRE-RESERVAS",
            TipoAnuncioSistema.LanzamientoJuego => "LANZAMIENTO",
            TipoAnuncioSistema.PreLanzamientoConsola => "NUEVA CONSOLA",
            TipoAnuncioSistema.LanzamientoConsola => "ESTRENO HARDWARE",
            _ => "NOTICIA"
        };

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(go.transform, "Label", texto, size, style, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform);
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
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
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = txt;
        }

        private static Sprite ObtenerSpriteCirculo()
        {
            if (_spriteCirculoBadge != null) return _spriteCirculoBadge;

            const int size = 128;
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
                    float a = Mathf.Clamp01((r - 1.5f) - d + 1.0f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            _spriteCirculoBadge = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _spriteCirculoBadge;
        }

        private static Sprite ObtenerSpriteAnilloCircular()
        {
            if (_spriteAnilloCircular != null) return _spriteAnilloCircular;

            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float r = size * 0.5f;
            float radioExterno = r - 1.5f;
            float radioInterno = radioExterno - 3.6f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - r;
                    float dy = (y + 0.5f) - r;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float aOut = Mathf.Clamp01(radioExterno - d + 0.8f);
                    float aIn = Mathf.Clamp01(d - radioInterno + 0.8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, aOut * aIn));
                }
            }
            tex.Apply();
            _spriteAnilloCircular = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _spriteAnilloCircular;
        }

        /// <summary>
        /// Genera un ícono vectorial limpio de periódico/noticias (blanco sobre transparente, 64x64)
        /// con la misma estética minimalista que los íconos del dock inferior.
        /// </summary>
        private static Sprite ObtenerSpriteIconoNoticias()
        {
            if (_spriteIconoNoticias != null) return _spriteIconoNoticias;

            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;

            Color clear = new Color(1f, 1f, 1f, 0f);
            Color white = Color.white;

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    tex.SetPixel(x, y, clear);
                }
            }

            void FillRect(int x0, int y0, int x1, int y1, Color col)
            {
                for (int y = Mathf.Max(0, y0); y < Mathf.Min(s, y1); y++)
                {
                    for (int x = Mathf.Max(0, x0); x < Mathf.Min(s, x1); x++)
                    {
                        tex.SetPixel(x, y, col);
                    }
                }
            }

            // Cuerpo principal del periódico (marco exterior redondeado)
            FillRect(12, 12, 54, 52, white);
            FillRect(16, 16, 50, 48, clear);

            // Pestaña lateral izquierda (efecto hoja doblada de periódico)
            FillRect(8, 12, 14, 44, white);
            FillRect(11, 16, 14, 40, clear);

            // Bloque titular superior + foto destacada izquierda
            FillRect(20, 38, 46, 44, white); // Encabezado principal
            FillRect(20, 22, 31, 34, white); // Foto/recuadro de noticia

            // 3 líneas de texto a la derecha de la foto
            FillRect(34, 31, 46, 34, white);
            FillRect(34, 26, 46, 29, white);
            FillRect(34, 21, 43, 24, white);

            tex.Apply();
            _spriteIconoNoticias = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
            return _spriteIconoNoticias;
        }
    }
}
