using System;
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
    /// Paso 0: Menú de Proyectos.
    /// Modal con 4 tarjetas grandes (2x2) para elegir el tipo de proyecto al pulsar '+':
    /// - Nuevo Juego / Nueva IP (abre el Paso 1: Temáticas)
    /// - Secuela / Continuación de Saga (próximamente, sin navegación)
    /// - Remake (próximamente, sin navegación)
    /// - Actualizar Juego / Contenido en Vivo (próximamente, sin navegación)
    /// </summary>
    public class InterfazMenuProyectos : MonoBehaviour
    {
        private class TarjetaProyectoUI
        {
            public bool habilitada;
            public Button boton;
            public Image fondoTarjeta;
            public Image franjaLateral;
            public Image fondoBadge;
            public TextMeshProUGUI textoBadge;
            public TextMeshProUGUI textoTitulo;
            public TextMeshProUGUI textoDescripcion;
            public TextMeshProUGUI textoAccionInferior;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private InterfazMotoresGraficos interfazMotoresGraficos;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;
        private Image _lineaDivisoriaFooter;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private TextMeshProUGUI _notaFooterText;

        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;
        private Button _btnGestionarMotor;
        private Image _bgBtnGestionarMotor;
        private TextMeshProUGUI _txtBtnGestionarMotor;

        private readonly TarjetaProyectoUI[] _tarjetas = new TarjetaProyectoUI[4];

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
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) escapePressed = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) escapePressed = true;
#endif
            if (escapePressed)
            {
                CerrarMenuProyectos();
            }
        }

        private void ResolverReferencias()
        {
            if (tematicasJuegos == null) tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (interfazMotoresGraficos == null) interfazMotoresGraficos = GetComponent<InterfazMotoresGraficos>() ?? FindAnyObjectByType<InterfazMotoresGraficos>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (gameHudController == null) gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
        }

        public void AbrirMenuProyectos(TMP_FontAsset fuenteReferencia = null)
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

            AplicarTemaVisual();
        }

        public void CerrarMenuProyectos()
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

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            AplicarTemaVisual();
        }

        private void OnNuevoJuegoSeleccionado()
        {
            ResolverReferencias();
            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (vj != null)
            {
                vj.IniciarNuevoProyecto(TipoProyectoHype.NuevaIP);
            }
            CerrarMenuProyectos();

            if (interfazMotoresGraficos == null)
            {
                interfazMotoresGraficos = gameObject.AddComponent<InterfazMotoresGraficos>();
            }

            if (interfazMotoresGraficos != null)
            {
                interfazMotoresGraficos.AbrirParaNuevoProyecto(() =>
                {
                    if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
                    {
                        tematicasJuegos.AbrirSelectorTematicas();
                    }
                    else if (gameHudController != null)
                    {
                        gameHudController.OpenFeatureModal("Nuevo Juego", "Configura el título, género, plataforma objetivo, motor gráfico y presupuesto de desarrollo para iniciar un nuevo proyecto.");
                    }
                }, _fuenteUI);
                return;
            }

            if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
            {
                tematicasJuegos.AbrirSelectorTematicas();
                return;
            }

            if (gameHudController != null)
            {
                gameHudController.OpenFeatureModal("Nuevo Juego", "Configura el título, género, plataforma objetivo, motor gráfico y presupuesto de desarrollo para iniciar un nuevo proyecto.");
            }
        }

        private void OnGestionarMotorSeleccionado()
        {
            ResolverReferencias();
            CerrarMenuProyectos();
            if (interfazMotoresGraficos == null)
            {
                interfazMotoresGraficos = gameObject.AddComponent<InterfazMotoresGraficos>();
            }
            if (interfazMotoresGraficos != null)
            {
                interfazMotoresGraficos.AbrirGestionMotorPropio(_fuenteUI);
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL (PASO 0 - 4 TARJETAS 2x2)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvasPadre = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raizCanvas = canvasPadre != null ? canvasPadre.transform : transform;

            _modalRoot = new GameObject("PanelMenuProyectos_Paso0", typeof(RectTransform), typeof(CanvasGroup));
            _modalRoot.transform.SetParent(raizCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();

            // Velo de fondo (cerrar al pulsar fuera)
            GameObject veloObj = new GameObject("VeloFondo", typeof(RectTransform), typeof(Image), typeof(Button));
            veloObj.transform.SetParent(_modalRoot.transform, false);
            EstirarRect(veloObj.GetComponent<RectTransform>());
            _veloFondoImage = veloObj.GetComponent<Image>();
            Button btnVelo = veloObj.GetComponent<Button>();
            btnVelo.transition = Selectable.Transition.None;
            btnVelo.onClick.AddListener(CerrarMenuProyectos);

            // Panel modal centrado
            GameObject panelObj = new GameObject("PanelModal", typeof(RectTransform), typeof(Image));
            panelObj.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRt = panelObj.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(980f, 560f);
            panelRt.anchoredPosition = new Vector2(0f, 4f);
            _panelPrincipalImage = panelObj.GetComponent<Image>();

            // Franja superior de acento
            GameObject stripObj = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            stripObj.transform.SetParent(panelObj.transform, false);
            RectTransform stripRt = stripObj.GetComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0f, 1f);
            stripRt.anchorMax = new Vector2(1f, 1f);
            stripRt.pivot = new Vector2(0.5f, 1f);
            stripRt.sizeDelta = new Vector2(0f, 4f);
            stripRt.anchoredPosition = Vector2.zero;
            _franjaSuperiorImage = stripObj.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Contenedor interior con padding uniforme
            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(panelObj.transform, false);
            EstirarRect(contenido.GetComponent<RectTransform>(), 28f, 20f, 28f, 20f);
            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 14f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. Header
            GameObject headerObj = new GameObject("Header", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(contenido.transform, false);
            headerObj.GetComponent<LayoutElement>().preferredHeight = 76f;
            VerticalLayoutGroup hVlg = headerObj.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 4f;
            hVlg.childAlignment = TextAnchor.UpperLeft;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true;
            hVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(headerObj.transform, "MigasPan", "PASO 0 • MENÚ DE PROYECTOS", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _migasPanText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _tituloHeaderText = CrearTexto(headerObj.transform, "TituloHeader", "Selecciona el Tipo de Proyecto", 24f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            _subtituloHeaderText = CrearTexto(headerObj.transform, "SubtituloHeader",
                "Elige si desarrollarás una nueva franquicia desde cero o trabajarás sobre tu catálogo existente.",
                13f, FontStyles.Normal, TextAlignmentOptions.Left);
            _subtituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            _lineaDivisoriaHeader = CrearLineaDivisoria(contenido.transform, "LineaDivisoriaHeader");

            // 2. Cuadrícula 2x2 de 4 tarjetas grandes
            GameObject gridCont = new GameObject("CuadriculaProyectos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            gridCont.transform.SetParent(contenido.transform, false);
            LayoutElement gridLe = gridCont.GetComponent<LayoutElement>();
            gridLe.flexibleHeight = 1f;
            gridLe.minHeight = 340f;
            VerticalLayoutGroup gridVlg = gridCont.GetComponent<VerticalLayoutGroup>();
            gridVlg.spacing = 14f;
            gridVlg.childAlignment = TextAnchor.MiddleCenter;
            gridVlg.childControlWidth = true;
            gridVlg.childControlHeight = true;
            gridVlg.childForceExpandWidth = true;
            gridVlg.childForceExpandHeight = true;

            Transform filaSuperior = CrearFilaDosTarjetas(gridCont.transform, "FilaProyectos_1");
            Transform filaInferior = CrearFilaDosTarjetas(gridCont.transform, "FilaProyectos_2");

            _tarjetas[0] = CrearTarjetaProyecto(
                filaSuperior,
                "Tarjeta_NuevaIP",
                titulo: "Nuevo Juego / Nueva IP",
                badge: "PASO 1 • DISPONIBLE",
                descripcion: "Crea una franquicia original desde cero eligiendo temática, género, dimensión, narrativa, gráficos, audio y doblaje. Arranca con Hype base estándar.",
                accionInferior: "ELEGIR MOTOR GRÁFICO Y COMENZAR  >",
                habilitada: true,
                onClick: OnNuevoJuegoSeleccionado);

            _tarjetas[1] = CrearTarjetaProyecto(
                filaSuperior,
                "Tarjeta_Secuela",
                titulo: "Secuela / Continuación",
                badge: "PRÓXIMAMENTE",
                descripcion: "Continúa una saga ya lanzada conservando su temática y género base, con nueva historia, tecnología actualizada y un bono gratuito de Hype inicial.",
                accionInferior: "Sin función activa por el momento",
                habilitada: false,
                onClick: null);

            _tarjetas[2] = CrearTarjetaProyecto(
                filaInferior,
                "Tarjeta_Remake",
                titulo: "Remake",
                badge: "PRÓXIMAMENTE",
                descripcion: "Reconstruye un clásico de tu catálogo con gráficos, audio y doblaje modernos, ahorrando semanas y presupuesto al reutilizar historia, temática y género.",
                accionInferior: "Sin función activa por el momento",
                habilitada: false,
                onClick: null);

            _tarjetas[3] = CrearTarjetaProyecto(
                filaInferior,
                "Tarjeta_ActualizarVivo",
                titulo: "Actualizar Juego / En Vivo",
                badge: "PRÓXIMAMENTE",
                descripcion: "Lanza parches, expansiones y pases de batalla en pocas semanas para dar soporte a lanzamientos recientes y títulos como servicio (MMO, MOBA, Gacha, BR).",
                accionInferior: "Sin función activa por el momento",
                habilitada: false,
                onClick: null);

            _lineaDivisoriaFooter = CrearLineaDivisoria(contenido.transform, "LineaDivisoriaFooter");

            // 3. Footer
            GameObject footerObj = new GameObject("Footer", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footerObj.transform.SetParent(contenido.transform, false);
            footerObj.GetComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup fHlg = footerObj.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 16f;
            fHlg.childAlignment = TextAnchor.MiddleLeft;
            fHlg.childControlWidth = true;
            fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = false;
            fHlg.childForceExpandHeight = true;

            CrearBotonSimple(footerObj.transform, "BtnCerrar", "<  CERRAR", 13.5f, FontStyles.Bold, out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);
            LayoutElement cerrarLe = _btnCerrar.gameObject.AddComponent<LayoutElement>();
            cerrarLe.preferredWidth = 140f;
            cerrarLe.minWidth = 140f;
            _btnCerrar.onClick.AddListener(CerrarMenuProyectos);

            CrearBotonSimple(footerObj.transform, "BtnGestionarMotor", "MI MOTOR GRÁFICO", 13f, FontStyles.Bold, out _btnGestionarMotor, out _bgBtnGestionarMotor, out _txtBtnGestionarMotor);
            LayoutElement motorLe = _btnGestionarMotor.gameObject.AddComponent<LayoutElement>();
            motorLe.preferredWidth = 205f;
            motorLe.minWidth = 205f;
            _btnGestionarMotor.onClick.AddListener(OnGestionarMotorSeleccionado);

            _notaFooterText = CrearTexto(footerObj.transform, "NotaFooter",
                "Selecciona \"Nuevo Juego\" para elegir motor y comenzar, o gestiona y actualiza tu Motor Gráfico Propio.",
                11.5f, FontStyles.Italic, TextAlignmentOptions.Right);
            LayoutElement notaLe = _notaFooterText.gameObject.AddComponent<LayoutElement>();
            notaLe.flexibleWidth = 1f;
        }

        private static Transform CrearFilaDosTarjetas(Transform parent, string nombre)
        {
            GameObject row = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement le = row.GetComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.minHeight = 160f;

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            return row.transform;
        }

        private TarjetaProyectoUI CrearTarjetaProyecto(
            Transform parent,
            string nombreObj,
            string titulo,
            string badge,
            string descripcion,
            string accionInferior,
            bool habilitada,
            Action onClick)
        {
            GameObject cardObj = new GameObject(nombreObj, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            cardObj.transform.SetParent(parent, false);
            LayoutElement cardLe = cardObj.GetComponent<LayoutElement>();
            cardLe.flexibleWidth = 1f;
            cardLe.flexibleHeight = 1f;

            Image cardBg = cardObj.GetComponent<Image>();
            Button cardBtn = cardObj.GetComponent<Button>();
            cardBtn.targetGraphic = cardBg;
            cardBtn.interactable = habilitada;
            if (habilitada && onClick != null)
            {
                cardBtn.onClick.AddListener(() => onClick.Invoke());
            }

            // Franja vertical izquierda
            GameObject stripObj = new GameObject("FranjaLateral", typeof(RectTransform), typeof(Image));
            stripObj.transform.SetParent(cardObj.transform, false);
            RectTransform stripRt = stripObj.GetComponent<RectTransform>();
            stripRt.anchorMin = new Vector2(0f, 0f);
            stripRt.anchorMax = new Vector2(0f, 1f);
            stripRt.pivot = new Vector2(0f, 0.5f);
            stripRt.sizeDelta = new Vector2(5f, 0f);
            stripRt.anchoredPosition = Vector2.zero;
            Image franjaImg = stripObj.GetComponent<Image>();
            franjaImg.raycastTarget = false;

            // Contenido interno
            GameObject inner = new GameObject("ContenidoTarjeta", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(cardObj.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 20f, 14f, 18f, 14f);
            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Fila superior: Título + Badge
            GameObject topRow = new GameObject("CabeceraTarjeta", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(inner.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 28f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 10f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = false;

            TextMeshProUGUI txtTitulo = CrearTexto(topRow.transform, "Titulo", titulo, 17f, FontStyles.Bold, TextAlignmentOptions.Left);
            txtTitulo.enableAutoSizing = true;
            txtTitulo.fontSizeMin = 13f;
            txtTitulo.fontSizeMax = 17f;
            LayoutElement titLe = txtTitulo.gameObject.AddComponent<LayoutElement>();
            titLe.flexibleWidth = 1f;
            titLe.preferredHeight = 26f;

            GameObject badgeObj = new GameObject("BadgeEstado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeObj.transform.SetParent(topRow.transform, false);
            LayoutElement badgeLe = badgeObj.GetComponent<LayoutElement>();
            badgeLe.preferredWidth = habilitada ? 138f : 112f;
            badgeLe.minWidth = habilitada ? 138f : 112f;
            badgeLe.preferredHeight = 22f;
            Image badgeBg = badgeObj.GetComponent<Image>();
            badgeBg.raycastTarget = false;

            TextMeshProUGUI txtBadge = CrearTexto(badgeObj.transform, "TextoBadge", badge, 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txtBadge.rectTransform, 6f, 2f, 6f, 2f);

            // Descripción principal
            TextMeshProUGUI txtDesc = CrearTexto(inner.transform, "Descripcion", descripcion, 12.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            txtDesc.textWrappingMode = TextWrappingModes.Normal;
            txtDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = txtDesc.gameObject.AddComponent<LayoutElement>();
            descLe.flexibleHeight = 1f;
            descLe.minHeight = 62f;

            // Línea de acción inferior
            TextMeshProUGUI txtAccion = CrearTexto(inner.transform, "AccionInferior", accionInferior, 12f,
                habilitada ? FontStyles.Bold : FontStyles.Italic, TextAlignmentOptions.BottomLeft);
            LayoutElement accLe = txtAccion.gameObject.AddComponent<LayoutElement>();
            accLe.preferredHeight = 20f;
            accLe.minHeight = 20f;

            return new TarjetaProyectoUI
            {
                habilitada = habilitada,
                boton = cardBtn,
                fondoTarjeta = cardBg,
                franjaLateral = franjaImg,
                fondoBadge = badgeBg,
                textoBadge = txtBadge,
                textoTitulo = txtTitulo,
                textoDescripcion = txtDesc,
                textoAccionInferior = txtAccion
            };
        }

        // =====================================================================
        // TEMA VISUAL (AZUL/ÁMBAR Y CAFÉ/CREMA)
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
            _lineaDivisoriaFooter.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _notaFooterText.color = p.headerSubtitleColor;

            Color badgeInactivoBg = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.14f)
                : new Color(0.05f, 0.09f, 0.16f, 0.72f);

            for (int i = 0; i < _tarjetas.Length; i++)
            {
                TarjetaProyectoUI t = _tarjetas[i];
                if (t == null) continue;

                if (t.habilitada)
                {
                    t.fondoTarjeta.color = Color.white;
                    ColorBlock cb = t.boton.colors;
                    cb.normalColor = p.cardUnlockedBg;
                    cb.highlightedColor = p.cardUnlockedHoverBg;
                    cb.pressedColor = p.cardUnlockedPressedBg;
                    cb.selectedColor = p.cardUnlockedBg;
                    cb.disabledColor = p.cardLockedBg;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    t.boton.colors = cb;

                    t.franjaLateral.color = p.topAccentStripColor;
                    t.fondoBadge.color = p.paginationActiveBg;
                    t.textoBadge.color = p.paginationActiveText;
                    t.textoTitulo.color = p.cardUnlockedTitleText;
                    t.textoDescripcion.color = p.cardUnlockedDescText;
                    t.textoAccionInferior.color = p.topAccentStripColor;
                }
                else
                {
                    t.fondoTarjeta.color = Color.white;
                    ColorBlock cb = t.boton.colors;
                    cb.normalColor = p.cardLockedBg;
                    cb.highlightedColor = p.cardLockedBg;
                    cb.pressedColor = p.cardLockedBg;
                    cb.selectedColor = p.cardLockedBg;
                    cb.disabledColor = p.cardLockedBg;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    t.boton.colors = cb;

                    t.franjaLateral.color = p.headerDividerColor;
                    t.fondoBadge.color = badgeInactivoBg;
                    t.textoBadge.color = p.cardUnlockedDescText;
                    t.textoTitulo.color = p.cardUnlockedDescText;
                    t.textoDescripcion.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.80f);
                    t.textoAccionInferior.color = new Color(p.cardUnlockedDescText.r, p.cardUnlockedDescText.g, p.cardUnlockedDescText.b, 0.70f);
                }
            }

            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            if (_btnGestionarMotor != null)
            {
                EstiloBoton(_btnGestionarMotor, _bgBtnGestionarMotor, _txtBtnGestionarMotor,
                    p.paginationActiveBg, p.cardUnlockedHoverBg, p.cardUnlockedPressedBg, p.paginationActiveText);
            }
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, FontStyles estilo, TextAlignmentOptions alineacion)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = tamano;
            tmp.fontStyle = estilo;
            tmp.alignment = alineacion;
            tmp.raycastTarget = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private Image CrearLineaDivisoria(Transform parent, string nombre)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            obj.transform.SetParent(parent, false);
            LayoutElement le = obj.GetComponent<LayoutElement>();
            le.preferredHeight = 1.5f;
            le.minHeight = 1.5f;
            Image img = obj.GetComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        private void CrearBotonSimple(Transform parent, string nombre, string texto, float tamano, FontStyles estilo, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Texto", texto, tamano, estilo, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 10f, 4f, 10f, 4f);
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color normal, Color hover, Color pressed, Color textCol)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = normal;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = textCol;
        }

        private static void EstirarRect(RectTransform rt, float izq = 0f, float arr = 0f, float der = 0f, float abj = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(izq, abj);
            rt.offsetMax = new Vector2(-der, -arr);
        }
    }
}
