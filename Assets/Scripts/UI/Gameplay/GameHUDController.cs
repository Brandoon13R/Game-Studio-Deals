using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    [Serializable]
    public class CircularHudButtonBinding
    {
        public string tooltipLabel = "Acción";
        public bool isHeroPrimary;
        public Button button;
        public RectTransform buttonRect;
        public Image circleFillImage;
        public Image circleRingImage;
        public Image iconImage;
        public TextMeshProUGUI symbolText;
        public CanvasGroup tooltipCanvasGroup;
        public RectTransform tooltipRect;
        public Image tooltipBgImage;
        public TextMeshProUGUI tooltipText;

        [NonSerialized] public bool isHovered;
        [NonSerialized] public float hoverProgress;
    }

    public class GameHUDController : MonoBehaviour
    {
        public const long StartingMoneyMxn = 100_000_000L;
        public const int StartingResearchPoints = 100;

        [Header("Theme & Time Systems")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;

        [Header("New Game Creation Flow (Paso 0: Menú de Proyectos y Paso 1: Temáticas)")]
        [SerializeField] private InterfazMenuProyectos interfazMenuProyectos;
        [SerializeField] private TematicasJuegos tematicasJuegos;

        [Header("Personal & Contratación (Ojeadores)")]
        [SerializeField] private InterfazEmpleados interfazEmpleados;

        [Header("Exclusividades & Contratos")]
        [SerializeField] private InterfazExclusividades interfazExclusividades;

        [Header("Estadísticas del Estudio (Pantalla Completa)")]
        [SerializeField] private InterfazEstadisticasEstudio interfazEstadisticas;

        [Header("Plantas y Oficinas (Pantalla Completa)")]
        [SerializeField] private InterfazPlantas interfazPlantas;

        [Header("Marketing, Ofertas y Actualizaciones Post-Lanzamiento")]
        [SerializeField] private InterfazMarketingYOfertas interfazMarketingYOfertas;
        [SerializeField] private InterfazActualizarJuegos interfazActualizarJuegos;

        [Header("Guardar Partida & Menú 3 Rayas")]
        [SerializeField] private GuardarPartida guardarPartida;

        [Header("TopHUD - Continuous Bar Alternating Blocks")]
        [SerializeField] private Image[] topBarEvenBlockImages = Array.Empty<Image>();
        [SerializeField] private Image[] topBarOddBlockImages = Array.Empty<Image>();
        [SerializeField] private TextMeshProUGUI[] topBarHeaderLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private TextMeshProUGUI[] topBarValueLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private Image projectProgressTrackImage;
        [SerializeField] private Image projectProgressFillImage;

        [Header("TopHUD - Left Block (Resources: Money, Fans, Research)")]
        [SerializeField] private TextMeshProUGUI moneyText;
        [SerializeField] private TextMeshProUGUI fansText;
        [SerializeField] private TextMeshProUGUI researchPointsText;

        [Header("TopHUD - Center Block (Active Project & Progress Bar)")]
        [SerializeField] private TextMeshProUGUI projectNameText;
        [SerializeField] private TextMeshProUGUI projectProgressPercentText;
        [SerializeField] private GameObject projectProgressBarContainer;
        [SerializeField] private RectTransform projectProgressBarFillRect;

        [Header("TopHUD - Right Block (Company Name)")]
        [SerializeField] private TextMeshProUGUI companyNameText;

        [Header("BottomHUD - Stage E 6 Main Action Buttons")]
        [SerializeField] private Button newGameActionButton;
        [SerializeField] private Button staffActionButton;
        [SerializeField] private Button exclusivesActionButton;
        [SerializeField] private Button statsActionButton;
        [SerializeField] private Button marketingActionButton;
        [SerializeField] private Button floorsActionButton;

        [Header("BottomHUD - Action Button Icons (Auto-Themed)")]
        [SerializeField] private Image newGameButtonIcon;
        [SerializeField] private Image[] secondaryActionButtonIcons = Array.Empty<Image>();

        [Header("Circular Buttons & Floating Tooltips (Dock + Menu)")]
        [SerializeField] private CircularHudButtonBinding[] circularHudButtons = Array.Empty<CircularHudButtonBinding>();
        [SerializeField] private float hoverScaleMultiplier = 1.08f;
        [SerializeField] private float hoverAnimationSpeed = 16f;

        [Header("Reusable Feature Modal (BaseFeatureModal)")]
        [SerializeField] private GameObject baseFeatureModalRoot;
        [SerializeField] private CanvasGroup baseFeatureModalCanvasGroup;
        [SerializeField] private TextMeshProUGUI modalTitleText;
        [SerializeField] private TextMeshProUGUI modalSubtitleText;
        [SerializeField] private Button modalCloseButton;
        [SerializeField] private Button modalBackdropCloseButton;

        [Header("Footer & Navigation Cleanup")]
        [SerializeField] private GameObject redundantBottomFooterBand;
        [SerializeField] private Button returnToMainMenuButton;
        [SerializeField] private MainMenuController mainMenuController;

        private string _activeModalSectionName = "";
        private Color _normalSecondaryRingColor = new Color(0.58f, 0.72f, 0.88f, 0.42f);
        private Color _normalPrimaryRingColor = new Color(1f, 1f, 1f, 0.42f);
        private Color _hoverRingAccentColor = new Color32(245, 158, 11, 255);
        private Color _hoverPrimaryRingAccentColor = new Color32(254, 240, 138, 255);

        public bool IsFeatureModalOpen => baseFeatureModalRoot != null && baseFeatureModalRoot.activeSelf;
        public string ActiveModalSectionName => _activeModalSectionName;
        public Button BotonDockReferencia => floorsActionButton != null ? floorsActionButton : marketingActionButton;
        public Transform ContenedorDockInferior => BotonDockReferencia != null ? BotonDockReferencia.transform.parent : null;

        private void Awake()
        {
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>();
            }
            if (interfazMenuProyectos == null)
            {
                interfazMenuProyectos = GetComponent<InterfazMenuProyectos>() ?? FindAnyObjectByType<InterfazMenuProyectos>();
            }
            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }
            if (interfazEmpleados == null)
            {
                interfazEmpleados = GetComponent<InterfazEmpleados>() ?? FindAnyObjectByType<InterfazEmpleados>();
            }
            if (interfazExclusividades == null)
            {
                interfazExclusividades = GetComponent<InterfazExclusividades>() ?? FindAnyObjectByType<InterfazExclusividades>();
            }
            if (interfazEstadisticas == null)
            {
                interfazEstadisticas = GetComponent<InterfazEstadisticasEstudio>() ?? FindAnyObjectByType<InterfazEstadisticasEstudio>(FindObjectsInactive.Include);
            }
            if (interfazPlantas == null)
            {
                interfazPlantas = GetComponent<InterfazPlantas>() ?? FindAnyObjectByType<InterfazPlantas>(FindObjectsInactive.Include);
            }
            // Asegurar que EmpresasConsolas, ConsolasJuego y Exclusividad existan desde el arranque
            // para que los contactos orgánicos de exclusividad y las consolas reaccionen al calendario desde el día 1.
            if (FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<EmpresasConsolas>();
            }
            if (FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<ConsolasJuego>();
            }
            if (FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<Exclusividad>();
            }
            if (FindAnyObjectByType<GotyJuego>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<GotyJuego>();
            }
            if (FindAnyObjectByType<JuegosEmpresas>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<JuegosEmpresas>();
            }
            if (FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<Anuncios>();
            }
            if (FindAnyObjectByType<InterfazAnuncios>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazAnuncios>();
            }
            if (FindAnyObjectByType<EmpresaJugador>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<EmpresaJugador>();
            }
            if (FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include) == null)
            {
                VideoJuegos vjExistente = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
                GameObject hostDesarrollo = vjExistente != null ? vjExistente.gameObject : gameObject;
                hostDesarrollo.AddComponent<DesarrolloJuegoManager>();
            }
            if (FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<VentasMensualesJuego>();
            }
            if (FindAnyObjectByType<InterfazGraficaVentas>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazGraficaVentas>();
            }
            if (FindAnyObjectByType<MotoresGraficos>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<MotoresGraficos>();
            }
            if (FindAnyObjectByType<InterfazMotoresGraficos>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazMotoresGraficos>();
            }
            if (FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<PlantasOficinas>();
            }
            if (FindAnyObjectByType<Empleados>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<Empleados>();
            }
            if (FindAnyObjectByType<EventosCiberseguridad>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<EventosCiberseguridad>();
            }
            if (FindAnyObjectByType<InterfazEventosCiberseguridad>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazEventosCiberseguridad>();
            }
            if (FindAnyObjectByType<Oficinas3DManager>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<Oficinas3DManager>();
            }
            if (FindAnyObjectByType<CamaraEstudio3D>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<CamaraEstudio3D>();
            }
            if (FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<SistemaInvestigacion>();
            }
            if (FindAnyObjectByType<InterfazInvestigacion>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazInvestigacion>();
            }
            if (FindAnyObjectByType<ContratosSoftware>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<ContratosSoftware>();
            }
            if (FindAnyObjectByType<TendenciasMercado>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<TendenciasMercado>();
            }
            if (FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<SistemaMarketingYFerias>();
            }
            if (FindAnyObjectByType<InterfazPresentacionEvento>(FindObjectsInactive.Include) == null)
            {
                gameObject.AddComponent<InterfazPresentacionEvento>();
            }
            if (interfazMarketingYOfertas == null)
            {
                interfazMarketingYOfertas = GetComponent<InterfazMarketingYOfertas>() ?? FindAnyObjectByType<InterfazMarketingYOfertas>(FindObjectsInactive.Include);
            }
            if (interfazMarketingYOfertas == null)
            {
                interfazMarketingYOfertas = gameObject.AddComponent<InterfazMarketingYOfertas>();
            }
            if (interfazActualizarJuegos == null)
            {
                interfazActualizarJuegos = GetComponent<InterfazActualizarJuegos>() ?? FindAnyObjectByType<InterfazActualizarJuegos>(FindObjectsInactive.Include);
            }
            if (interfazActualizarJuegos == null)
            {
                interfazActualizarJuegos = gameObject.AddComponent<InterfazActualizarJuegos>();
            }
            if (guardarPartida == null)
            {
                guardarPartida = GetComponent<GuardarPartida>() ?? FindAnyObjectByType<GuardarPartida>();
            }

            WireActionButtons();
            InitializeCircularButtonTriggers();
            CloseFeatureModal();
        }

        private void OnEnable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }

            ResetCircularHoverStatesImmediate();
            ApplySavedThemeImmediate();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void Start()
        {
            ApplySavedThemeImmediate();
            InicializarMenuGuardarPartida();
        }

        private void InicializarMenuGuardarPartida()
        {
            if (guardarPartida == null)
            {
                guardarPartida = GetComponent<GuardarPartida>() ?? FindAnyObjectByType<GuardarPartida>();
            }
            if (guardarPartida == null)
            {
                guardarPartida = gameObject.AddComponent<GuardarPartida>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            guardarPartida.InicializarDesdeHUD(returnToMainMenuButton, circularHudButtons, fuente);
        }

        private void Update()
        {
            UpdateCircularButtonMicroInteractions();
        }

        private void InitializeCircularButtonTriggers()
        {
            if (circularHudButtons == null)
            {
                return;
            }

            for (int i = 0; i < circularHudButtons.Length; i++)
            {
                CircularHudButtonBinding item = circularHudButtons[i];
                if (item == null || item.button == null)
                {
                    continue;
                }

                item.isHovered = false;
                item.hoverProgress = 0f;

                if (item.buttonRect != null)
                {
                    item.buttonRect.localScale = Vector3.one;
                }

                if (item.tooltipCanvasGroup != null)
                {
                    item.tooltipCanvasGroup.alpha = 0f;
                    item.tooltipCanvasGroup.interactable = false;
                    item.tooltipCanvasGroup.blocksRaycasts = false;
                }

                if (item.tooltipText != null && !string.IsNullOrEmpty(item.tooltipLabel))
                {
                    item.tooltipText.text = item.tooltipLabel;
                }

                EventTrigger trigger = item.button.GetComponent<EventTrigger>();
                if (trigger == null)
                {
                    trigger = item.button.gameObject.AddComponent<EventTrigger>();
                }
                if (trigger.triggers == null)
                {
                    trigger.triggers = new List<EventTrigger.Entry>();
                }
                else
                {
                    trigger.triggers.Clear();
                }

                CircularHudButtonBinding captured = item;
                AddEventTriggerEntry(trigger, EventTriggerType.PointerEnter, _ => captured.isHovered = true);
                AddEventTriggerEntry(trigger, EventTriggerType.PointerExit, _ => captured.isHovered = false);
            }
        }

        private static void AddEventTriggerEntry(
            EventTrigger trigger,
            EventTriggerType eventType,
            UnityEngine.Events.UnityAction<BaseEventData> callback)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
            entry.callback.AddListener(callback);
            trigger.triggers.Add(entry);
        }

        public void ResetCircularHoverStatesImmediate()
        {
            if (circularHudButtons == null)
            {
                return;
            }

            for (int i = 0; i < circularHudButtons.Length; i++)
            {
                CircularHudButtonBinding item = circularHudButtons[i];
                if (item == null) continue;

                item.isHovered = false;
                item.hoverProgress = 0f;

                if (item.buttonRect != null)
                {
                    item.buttonRect.localScale = Vector3.one;
                }
                if (item.circleRingImage != null)
                {
                    item.circleRingImage.color = item.isHeroPrimary ? _normalPrimaryRingColor : _normalSecondaryRingColor;
                }
                if (item.tooltipCanvasGroup != null)
                {
                    item.tooltipCanvasGroup.alpha = 0f;
                }
                if (item.tooltipRect != null)
                {
                    item.tooltipRect.anchoredPosition = new Vector2(0f, 6f);
                }
            }
        }

        private void UpdateCircularButtonMicroInteractions()
        {
            if (circularHudButtons == null || circularHudButtons.Length == 0)
            {
                return;
            }

            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.05f);
            float lerpFactor = 1f - Mathf.Exp(-hoverAnimationSpeed * dt);

            for (int i = 0; i < circularHudButtons.Length; i++)
            {
                CircularHudButtonBinding item = circularHudButtons[i];
                if (item == null) continue;

                bool interactable = item.button == null || item.button.interactable;
                float target = (interactable && item.isHovered) ? 1f : 0f;
                item.hoverProgress = Mathf.Lerp(item.hoverProgress, target, lerpFactor);

                if (item.buttonRect != null)
                {
                    float s = Mathf.Lerp(1f, hoverScaleMultiplier, item.hoverProgress);
                    item.buttonRect.localScale = new Vector3(s, s, 1f);
                }

                if (item.circleRingImage != null)
                {
                    Color normalRing = item.isHeroPrimary ? _normalPrimaryRingColor : _normalSecondaryRingColor;
                    Color activeRing = item.isHeroPrimary ? _hoverPrimaryRingAccentColor : _hoverRingAccentColor;
                    item.circleRingImage.color = Color.Lerp(normalRing, activeRing, item.hoverProgress);
                }

                if (item.tooltipCanvasGroup != null)
                {
                    item.tooltipCanvasGroup.alpha = item.hoverProgress;
                }

                if (item.tooltipRect != null)
                {
                    float yOffset = Mathf.Lerp(4f, 10f, item.hoverProgress);
                    item.tooltipRect.anchoredPosition = new Vector2(0f, yOffset);
                }
            }
        }

        public void ApplySavedThemeImmediate()
        {
            if (themeController == null)
            {
                return;
            }

            int savedIndex = PlayerPrefs.GetInt(MenuThemeController.ThemePrefKey, themeController.ActiveThemeIndex);
            themeController.ApplyTheme(savedIndex, false);
            RefreshButtonIconColors(themeController.ActiveTheme);
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefreshButtonIconColors(theme);
            if (timeControlManager != null)
            {
                timeControlManager.RefreshSpeedButtonVisuals();
            }
        }

        private void RefreshButtonIconColors(MenuColorTheme theme)
        {
            if (theme == null)
            {
                return;
            }

            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);
            bool isLightTheme = palette.isCoffeeCreamTheme;

            Color evenBlockColor = new Color(theme.primary60Band.r, theme.primary60Band.g, theme.primary60Band.b, 0.94f);
            Color oddBlockColor = new Color(theme.secondary30Panel.r, theme.secondary30Panel.g, theme.secondary30Panel.b, 0.94f);
            Color topHeaderColor = theme.textOnSecondary30Muted;
            Color topValueColor = theme.textOnSecondary30Primary;
            Color moneyAccentColor = palette.moneyGoldAccentColor;

            if (topBarEvenBlockImages != null)
            {
                for (int i = 0; i < topBarEvenBlockImages.Length; i++)
                {
                    if (topBarEvenBlockImages[i] != null)
                    {
                        topBarEvenBlockImages[i].color = evenBlockColor;
                    }
                }
            }

            if (topBarOddBlockImages != null)
            {
                for (int i = 0; i < topBarOddBlockImages.Length; i++)
                {
                    if (topBarOddBlockImages[i] != null)
                    {
                        topBarOddBlockImages[i].color = oddBlockColor;
                    }
                }
            }

            if (topBarHeaderLabels != null)
            {
                for (int i = 0; i < topBarHeaderLabels.Length; i++)
                {
                    if (topBarHeaderLabels[i] != null)
                    {
                        topBarHeaderLabels[i].color = topHeaderColor;
                    }
                }
            }

            if (topBarValueLabels != null)
            {
                for (int i = 0; i < topBarValueLabels.Length; i++)
                {
                    if (topBarValueLabels[i] != null)
                    {
                        topBarValueLabels[i].color = topValueColor;
                    }
                }
            }

            if (moneyText != null)
            {
                moneyText.color = moneyAccentColor;
            }

            if (projectProgressPercentText != null)
            {
                projectProgressPercentText.color = moneyAccentColor;
            }

            if (projectProgressTrackImage != null)
            {
                projectProgressTrackImage.color = new Color(0f, 0f, 0f, 0.35f);
            }

            if (projectProgressFillImage != null)
            {
                projectProgressFillImage.color = theme.tertiary10Accent;
            }

            Color secondaryCircleFill = new Color(theme.secondary30Surface.r, theme.secondary30Surface.g, theme.secondary30Surface.b, 0.96f);

            _normalSecondaryRingColor = new Color(theme.secondary30Border.r, theme.secondary30Border.g, theme.secondary30Border.b, isLightTheme ? 0.85f : 0.60f);
            _normalPrimaryRingColor = new Color(theme.textOnTertiary10Primary.r, theme.textOnTertiary10Primary.g, theme.textOnTertiary10Primary.b, 0.36f);
            _hoverRingAccentColor = theme.tertiary10Accent;
            _hoverPrimaryRingAccentColor = theme.tertiary10Hover;

            Color tooltipBgColor = new Color(theme.primary60Background.r, theme.primary60Background.g, theme.primary60Background.b, 0.95f);
            Color tooltipTextCol = MenuThemeController.ObtenerTextoContrastado(tooltipBgColor);
            Color secondaryIconCol = MenuThemeController.ObtenerTextoContrastado(secondaryCircleFill);
            Color primaryIconCol = theme.textOnTertiary10Primary;

            if (newGameButtonIcon != null)
            {
                newGameButtonIcon.color = primaryIconCol;
            }

            if (secondaryActionButtonIcons != null)
            {
                for (int i = 0; i < secondaryActionButtonIcons.Length; i++)
                {
                    if (secondaryActionButtonIcons[i] != null)
                    {
                        secondaryActionButtonIcons[i].color = secondaryIconCol;
                    }
                }
            }

            if (circularHudButtons != null)
            {
                for (int i = 0; i < circularHudButtons.Length; i++)
                {
                    CircularHudButtonBinding item = circularHudButtons[i];
                    if (item == null) continue;

                    Color iconCol = item.isHeroPrimary ? primaryIconCol : secondaryIconCol;
                    if (item.circleFillImage != null)
                    {
                        item.circleFillImage.color = item.isHeroPrimary
                            ? theme.tertiary10Accent
                            : secondaryCircleFill;
                    }

                    if (item.iconImage != null)
                    {
                        item.iconImage.color = iconCol;
                    }

                    if (item.symbolText != null)
                    {
                        item.symbolText.color = iconCol;
                    }

                    if (item.circleRingImage != null)
                    {
                        Color normalRing = item.isHeroPrimary ? _normalPrimaryRingColor : _normalSecondaryRingColor;
                        Color activeRing = item.isHeroPrimary ? _hoverPrimaryRingAccentColor : _hoverRingAccentColor;
                        item.circleRingImage.color = Color.Lerp(normalRing, activeRing, item.hoverProgress);
                    }

                    if (item.tooltipBgImage != null)
                    {
                        item.tooltipBgImage.color = tooltipBgColor;
                    }

                    if (item.tooltipText != null)
                    {
                        item.tooltipText.color = tooltipTextCol;
                    }
                }
            }
        }

        private void WireActionButtons()
        {
            if (newGameActionButton != null)
            {
                newGameActionButton.onClick.RemoveAllListeners();
                newGameActionButton.onClick.AddListener(OnNewGameActionButtonClicked);
            }

            if (staffActionButton != null)
            {
                staffActionButton.onClick.RemoveAllListeners();
                staffActionButton.onClick.AddListener(OnStaffActionButtonClicked);
            }

            if (exclusivesActionButton != null)
            {
                exclusivesActionButton.onClick.RemoveAllListeners();
                exclusivesActionButton.onClick.AddListener(OnExclusivesActionButtonClicked);
            }

            if (statsActionButton != null)
            {
                statsActionButton.onClick.RemoveAllListeners();
                statsActionButton.onClick.AddListener(OnStatsActionButtonClicked);
            }

            if (marketingActionButton != null)
            {
                marketingActionButton.onClick.RemoveAllListeners();
                marketingActionButton.onClick.AddListener(OnMarketingActionButtonClicked);
            }

            if (floorsActionButton != null)
            {
                floorsActionButton.onClick.RemoveAllListeners();
                floorsActionButton.onClick.AddListener(OnFloorsActionButtonClicked);
            }

            if (modalCloseButton != null)
            {
                modalCloseButton.onClick.RemoveAllListeners();
                modalCloseButton.onClick.AddListener(CloseFeatureModal);
            }

            if (modalBackdropCloseButton != null)
            {
                modalBackdropCloseButton.onClick.RemoveAllListeners();
                modalBackdropCloseButton.onClick.AddListener(CloseFeatureModal);
            }
        }

        public void OnStaffActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto)
            {
                interfazMenuProyectos.CerrarMenuProyectos();
            }
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto)
            {
                interfazEstadisticas.CerrarEstadisticas();
            }
            if (interfazPlantas != null && interfazPlantas.EstaAbierto)
            {
                interfazPlantas.CerrarInterfazPlantas();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }

            if (interfazEmpleados == null)
            {
                interfazEmpleados = GetComponent<InterfazEmpleados>() ?? FindAnyObjectByType<InterfazEmpleados>();
            }
            if (interfazEmpleados == null)
            {
                interfazEmpleados = gameObject.AddComponent<InterfazEmpleados>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            interfazEmpleados.AbrirInterfazEmpleados(fuente);
        }

        public void OnExclusivesActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto)
            {
                interfazMenuProyectos.CerrarMenuProyectos();
            }
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto)
            {
                interfazEstadisticas.CerrarEstadisticas();
            }
            if (interfazPlantas != null && interfazPlantas.EstaAbierto)
            {
                interfazPlantas.CerrarInterfazPlantas();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }

            if (interfazExclusividades == null)
            {
                interfazExclusividades = GetComponent<InterfazExclusividades>() ?? FindAnyObjectByType<InterfazExclusividades>();
            }
            if (interfazExclusividades == null)
            {
                interfazExclusividades = gameObject.AddComponent<InterfazExclusividades>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            interfazExclusividades.AbrirInterfazExclusividades(fuente);
        }

        public void OnStatsActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto)
            {
                interfazMenuProyectos.CerrarMenuProyectos();
            }
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }

            if (interfazEstadisticas == null)
            {
                interfazEstadisticas = GetComponent<InterfazEstadisticasEstudio>() ?? FindAnyObjectByType<InterfazEstadisticasEstudio>(FindObjectsInactive.Include);
            }
            if (interfazPlantas == null)
            {
                interfazPlantas = GetComponent<InterfazPlantas>() ?? FindAnyObjectByType<InterfazPlantas>(FindObjectsInactive.Include);
            }
            if (interfazEstadisticas == null)
            {
                interfazEstadisticas = gameObject.AddComponent<InterfazEstadisticasEstudio>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            interfazEstadisticas.AbrirEstadisticas(fuente);
        }

        public void OnFloorsActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto)
            {
                interfazMenuProyectos.CerrarMenuProyectos();
            }
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto)
            {
                interfazEstadisticas.CerrarEstadisticas();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }

            if (interfazPlantas == null)
            {
                interfazPlantas = GetComponent<InterfazPlantas>() ?? FindAnyObjectByType<InterfazPlantas>(FindObjectsInactive.Include);
            }
            if (interfazPlantas == null)
            {
                interfazPlantas = gameObject.AddComponent<InterfazPlantas>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            interfazPlantas.AbrirInterfazPlantas(fuente);
        }

        public void OnMarketingActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto) interfazMenuProyectos.CerrarMenuProyectos();
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto) interfazEmpleados.CerrarInterfazEmpleados();
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto) interfazExclusividades.CerrarInterfazExclusividades();
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto) interfazEstadisticas.CerrarEstadisticas();
            if (interfazPlantas != null && interfazPlantas.EstaAbierto) interfazPlantas.CerrarInterfazPlantas();
            if (interfazActualizarJuegos != null && interfazActualizarJuegos.EstaAbierto) interfazActualizarJuegos.CerrarInterfaz();
            if (guardarPartida != null) guardarPartida.EstablecerMenuDesplegableAbierto(false);

            if (interfazMarketingYOfertas == null)
            {
                interfazMarketingYOfertas = GetComponent<InterfazMarketingYOfertas>() ?? FindAnyObjectByType<InterfazMarketingYOfertas>(FindObjectsInactive.Include);
            }
            if (interfazMarketingYOfertas == null)
            {
                interfazMarketingYOfertas = gameObject.AddComponent<InterfazMarketingYOfertas>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            SistemaMarketingYFerias sisMkt = FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            bool tieneProyElegible = sisMkt != null && sisMkt.HayProyectoElegibleParaMarketing(out _, out _);
            var pestanaInicial = tieneProyElegible
                ? InterfazMarketingYOfertas.PestanaComercial.AgenciasMarketing
                : InterfazMarketingYOfertas.PestanaComercial.OfertasYRebajas;
            interfazMarketingYOfertas.AbrirInterfaz(fuente, pestanaInicial);
        }

        public void OnNewGameActionButtonClicked()
        {
            CloseFeatureModal();
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto)
            {
                interfazEstadisticas.CerrarEstadisticas();
            }
            if (interfazPlantas != null && interfazPlantas.EstaAbierto)
            {
                interfazPlantas.CerrarInterfazPlantas();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }
            if (tematicasJuegos != null && tematicasJuegos.EstaAbierto)
            {
                tematicasJuegos.CerrarSelectorTematicas();
            }

            if (interfazMenuProyectos == null)
            {
                interfazMenuProyectos = GetComponent<InterfazMenuProyectos>() ?? FindAnyObjectByType<InterfazMenuProyectos>(FindObjectsInactive.Include);
            }
            if (interfazMenuProyectos == null)
            {
                interfazMenuProyectos = gameObject.AddComponent<InterfazMenuProyectos>();
            }

            TMP_FontAsset fuente = moneyText != null ? moneyText.font : (companyNameText != null ? companyNameText.font : null);
            interfazMenuProyectos.AbrirMenuProyectos(fuente);
        }

        public void OpenFeatureModal(string sectionName, string description = "")
        {
            if (interfazMenuProyectos != null && interfazMenuProyectos.EstaAbierto)
            {
                interfazMenuProyectos.CerrarMenuProyectos();
            }
            if (interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (interfazEstadisticas != null && interfazEstadisticas.EstaAbierto)
            {
                interfazEstadisticas.CerrarEstadisticas();
            }
            if (interfazPlantas != null && interfazPlantas.EstaAbierto)
            {
                interfazPlantas.CerrarInterfazPlantas();
            }
            if (guardarPartida != null)
            {
                guardarPartida.EstablecerMenuDesplegableAbierto(false);
            }

            _activeModalSectionName = sectionName ?? "Módulo";

            if (modalTitleText != null)
            {
                modalTitleText.text = $"{_activeModalSectionName} - Próximamente";
            }

            if (modalSubtitleText != null)
            {
                modalSubtitleText.text = string.IsNullOrWhiteSpace(description)
                    ? $"El módulo de {_activeModalSectionName} estará disponible en la próxima actualización del estudio."
                    : description;
            }

            if (baseFeatureModalRoot != null)
            {
                baseFeatureModalRoot.SetActive(true);
                MenuThemeController.ExpandirModalEscenaAPantallaCompleta(baseFeatureModalRoot, "BaseFeatureModalCard_Panel", themeController);
            }

            if (baseFeatureModalCanvasGroup != null)
            {
                baseFeatureModalCanvasGroup.alpha = 1f;
                baseFeatureModalCanvasGroup.interactable = true;
                baseFeatureModalCanvasGroup.blocksRaycasts = true;
            }

            if (themeController != null && themeController.ActiveTheme != null)
            {
                RefreshButtonIconColors(themeController.ActiveTheme);
            }
        }

        public void CloseFeatureModal()
        {
            _activeModalSectionName = "";

            if (baseFeatureModalCanvasGroup != null)
            {
                baseFeatureModalCanvasGroup.alpha = 0f;
                baseFeatureModalCanvasGroup.interactable = false;
                baseFeatureModalCanvasGroup.blocksRaycasts = false;
            }

            if (baseFeatureModalRoot != null)
            {
                baseFeatureModalRoot.SetActive(false);
            }
        }

        public void SetGameplayBottomCleanMode(bool isGameplayActive)
        {
            if (!isGameplayActive && interfazEmpleados != null && interfazEmpleados.EstaAbierto)
            {
                interfazEmpleados.CerrarInterfazEmpleados();
            }
            if (!isGameplayActive && interfazExclusividades != null && interfazExclusividades.EstaAbierto)
            {
                interfazExclusividades.CerrarInterfazExclusividades();
            }
            if (redundantBottomFooterBand != null)
            {
                redundantBottomFooterBand.SetActive(!isGameplayActive);
            }
        }
    }
}