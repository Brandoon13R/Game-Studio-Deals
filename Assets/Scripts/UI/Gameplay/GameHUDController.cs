using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controls the refined TopHUD (Money, Fans, Research Points | Active Project & Progress Bar |
    /// Company Name, Calendar & Time Speed Controls), the Stage E BottomHUD (6 main action buttons:
    /// + Nuevo Juego, Personal, Exclusividades, Estadísticas, Marketing, Plantas), and the reusable
    /// BaseFeatureModal with dynamic dual-theme support (60-30-10 rule).
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        public const long StartingMoneyMxn = 100_000_000L;
        public const int StartingResearchPoints = 100;

        [Header("Theme & Time Systems")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;

        [Header("New Game Creation Flow (Temáticas)")]
        [SerializeField] private TematicasJuegos tematicasJuegos;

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

        public bool IsFeatureModalOpen => baseFeatureModalRoot != null && baseFeatureModalRoot.activeSelf;
        public string ActiveModalSectionName => _activeModalSectionName;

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
            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            WireActionButtons();
            CloseFeatureModal();
        }

        private void OnEnable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }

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
        }

        /// <summary>
        /// Reads and applies the saved 60-30-10 theme from Ajustes immediately upon starting or enabling the HUD.
        /// </summary>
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

            if (newGameButtonIcon != null)
            {
                newGameButtonIcon.color = theme.textOnTertiary10Primary;
            }

            if (secondaryActionButtonIcons != null)
            {
                for (int i = 0; i < secondaryActionButtonIcons.Length; i++)
                {
                    if (secondaryActionButtonIcons[i] != null)
                    {
                        secondaryActionButtonIcons[i].color = theme.tertiary10Accent;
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
                staffActionButton.onClick.AddListener(() =>
                    OpenFeatureModal("Personal", "Contrata, capacita y asigna programadores, diseñadores, artistas 3D y compositores para tu estudio."));
            }

            if (exclusivesActionButton != null)
            {
                exclusivesActionButton.onClick.RemoveAllListeners();
                exclusivesActionButton.onClick.AddListener(() =>
                    OpenFeatureModal("Exclusividades", "Negocia contratos de exclusividad temporal o total con fabricantes de consolas y distribuidoras globales (2000 - 2026)."));
            }

            if (statsActionButton != null)
            {
                statsActionButton.onClick.RemoveAllListeners();
                statsActionButton.onClick.AddListener(() =>
                    OpenFeatureModal("Estadísticas", "Consulta el historial financiero, ventas acumuladas, crecimiento de fans, cuota de mercado y calificaciones de la prensa."));
            }

            if (marketingActionButton != null)
            {
                marketingActionButton.onClick.RemoveAllListeners();
                marketingActionButton.onClick.AddListener(() =>
                    OpenFeatureModal("Marketing", "Lanza campañas en revistas especializadas, televisión, demos en ferias y eventos internacionales para aumentar el hype."));
            }

            if (floorsActionButton != null)
            {
                floorsActionButton.onClick.RemoveAllListeners();
                floorsActionButton.onClick.AddListener(() =>
                    OpenFeatureModal("Plantas", "Expande las instalaciones de tu estudio, desbloquea nuevas oficinas y mejora el equipamiento de tus equipos de desarrollo."));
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

        /// <summary>
        /// Handler for the "+ Nuevo Juego" button: opens TematicasJuegos if assigned and configured,
        /// otherwise falls back to the BaseFeatureModal placeholder.
        /// </summary>
        public void OnNewGameActionButtonClicked()
        {
            CloseFeatureModal();

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
            {
                tematicasJuegos.AbrirSelectorTematicas();
                return;
            }

            OpenFeatureModal("Nuevo Juego", "Configura el título, género, plataforma objetivo, motor gráfico y presupuesto de desarrollo para iniciar un nuevo proyecto.");
        }

        /// <summary>
        /// Opens the centered reusable BaseFeatureModal with "{sectionName} - Próximamente".
        /// </summary>
        public void OpenFeatureModal(string sectionName, string description = "")
        {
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

        /// <summary>
        /// Closes the reusable BaseFeatureModal.
        /// </summary>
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

        /// <summary>
        /// Hides the redundant bottom text bar ("Estudio • Año 2000 • Capital") while in the gameplay HUD.
        /// </summary>
        public void SetGameplayBottomCleanMode(bool isGameplayActive)
        {
            if (redundantBottomFooterBand != null)
            {
                redundantBottomFooterBand.SetActive(!isGameplayActive);
            }
        }
    }
}
