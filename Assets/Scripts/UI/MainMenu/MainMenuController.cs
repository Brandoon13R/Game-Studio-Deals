using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Controls navigation between static 2D panels (MainMenuPanel, PlayOptionsPanel,
    /// SettingsPanelPlaceholder, NewGameIntroPanel) and the Studio Gameplay HUD (StudioGameplayHUDPanel)
    /// with its 3D Programmer Office backdrop.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public enum MenuPanelState
        {
            MainMenu,
            PlayOptions,
            ContinueSavedGames,
            Settings,
            NewGameIntro,
            StudioGameplayHUD
        }

        [Header("Panels (CanvasGroup & RectTransform)")]
        [SerializeField] private CanvasGroup mainMenuPanel;
        [SerializeField] private RectTransform mainMenuRect;
        [SerializeField] private CanvasGroup playOptionsPanel;
        [SerializeField] private RectTransform playOptionsRect;
        [SerializeField] private CanvasGroup continueSavedGamesPanel;
        [SerializeField] private RectTransform continueSavedGamesRect;
        [SerializeField] private CanvasGroup settingsPanelPlaceholder;
        [SerializeField] private RectTransform settingsPanelRect;
        [SerializeField] private CanvasGroup newGameIntroPanel;
        [SerializeField] private RectTransform newGameIntroRect;
        [SerializeField] private CanvasGroup studioGameplayHudPanel;
        [SerializeField] private RectTransform studioGameplayHudRect;
        [SerializeField] private GameObject topMenuHeaderElements;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Play Options Subpanel Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueGameButton;
        [SerializeField] private Button backToMainButton;
        [SerializeField] private Button backFromContinueToPlayButton;

        [Header("Settings Placeholder Buttons")]
        [SerializeField] private Button closeSettingsButton;

        [Header("Systems")]
        [SerializeField] private SaveSlotChecker saveSlotChecker;
        [SerializeField] private MenuThemeController menuThemeController;
        [SerializeField] private NewGameIntroController newGameIntroController;
        [SerializeField] private StudioHUDController studioHudController;

        [Header("Navigation & Transition Settings")]
        [SerializeField] private string studioSetupSceneName = "StudioSetupScene";
        [SerializeField] private float transitionDuration = 0.18f;
        [SerializeField] private float panelSlideOffset = 20f;

        [Header("Status & Audio Hooks")]
        [SerializeField] private TextMeshProUGUI statusBannerText;
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField] private AudioClip panelOpenClip;

        private MenuPanelState _currentState = MenuPanelState.MainMenu;
        private Coroutine _activeTransition;
        private Vector2 _mainMenuAnchoredOrigin;
        private Vector2 _playOptionsAnchoredOrigin;
        private Vector2 _continueSavedGamesAnchoredOrigin;
        private Vector2 _settingsAnchoredOrigin;
        private Vector2 _newGameIntroAnchoredOrigin;
        private Vector2 _studioHudAnchoredOrigin;

        public MenuPanelState CurrentState => _currentState;

        private void Awake()
        {
            if (mainMenuRect != null) _mainMenuAnchoredOrigin = mainMenuRect.anchoredPosition;
            if (playOptionsRect != null) _playOptionsAnchoredOrigin = playOptionsRect.anchoredPosition;
            if (continueSavedGamesRect != null) _continueSavedGamesAnchoredOrigin = continueSavedGamesRect.anchoredPosition;
            if (settingsPanelRect != null) _settingsAnchoredOrigin = settingsPanelRect.anchoredPosition;
            if (newGameIntroRect != null) _newGameIntroAnchoredOrigin = newGameIntroRect.anchoredPosition;
            if (studioGameplayHudRect != null) _studioHudAnchoredOrigin = studioGameplayHudRect.anchoredPosition;

            WireButtons();

            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotSelectedCallback(OnSaveSlotSelected);
            }
        }

        private void Start()
        {
            bool isDirectGameplayScene = string.Equals(
                SceneManager.GetActiveScene().name,
                "GameplayScene",
                System.StringComparison.OrdinalIgnoreCase);

            if (isDirectGameplayScene)
            {
                if (menuThemeController != null)
                {
                    int savedTheme = PlayerPrefs.GetInt(MenuThemeController.ThemePrefKey, menuThemeController.ActiveThemeIndex);
                    menuThemeController.ApplyTheme(savedTheme, false);
                }

                var saves = SaveSystemManager.LoadAllSaveSlots();
                if (saves != null && saves.Count > 0 && studioHudController != null)
                {
                    studioHudController.LoadFromSaveSlot(saves[0]);
                }
                else if (studioHudController != null)
                {
                    studioHudController.InitializeNewCompany("Fundador", "NovaByte Studios");
                }

                ApplyPanelStateImmediate(MenuPanelState.StudioGameplayHUD);
                return;
            }

            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(false);
            }
            ApplyPanelStateImmediate(MenuPanelState.MainMenu);
            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
            }
        }

        private void WireButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
                playButton.onClick.AddListener(OpenPlayOptionsPanel);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(OpenSettingsPanel);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(QuitApplication);
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.RemoveAllListeners();
                newGameButton.onClick.AddListener(StartNewGame);
            }

            if (continueGameButton != null)
            {
                continueGameButton.onClick.RemoveAllListeners();
                continueGameButton.onClick.AddListener(OnContinueGameClicked);
            }

            if (backToMainButton != null)
            {
                backToMainButton.onClick.RemoveAllListeners();
                backToMainButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (backFromContinueToPlayButton != null)
            {
                backFromContinueToPlayButton.onClick.RemoveAllListeners();
                backFromContinueToPlayButton.onClick.AddListener(OpenPlayOptionsPanel);
            }

            if (closeSettingsButton != null)
            {
                closeSettingsButton.onClick.RemoveAllListeners();
                closeSettingsButton.onClick.AddListener(CloseSettingsPanel);
            }
        }

        public void OpenPlayOptionsPanel()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);

            if (newGameIntroController != null)
            {
                newGameIntroController.StopNarrativeSequence();
            }
            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(false);
            }

            if (saveSlotChecker != null)
            {
                bool hasSaves = saveSlotChecker.RefreshSaveSlots();
                saveSlotChecker.SetSlotsDrawerVisible(hasSaves);
            }

            UpdateStatusText("Selecciona Nueva Partida (Año 2000) o continúa un estudio existente.");
            TransitionToState(MenuPanelState.PlayOptions);
        }

        public void OpenSettingsPanel()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(false);
            }
            UpdateStatusText("Panel de Ajustes: Tema 60-30-10, Audio, Vídeo y Preferencias.");
            TransitionToState(MenuPanelState.Settings);
        }

        public void CloseSettingsPanel()
        {
            PlayUiSound(buttonClickClip);
            if (menuThemeController != null)
            {
                menuThemeController.SetDropdownOpen(false);
            }
            ReturnToMainMenu();
        }

        public void ReturnToMainMenu()
        {
            PlayUiSound(buttonClickClip);
            if (newGameIntroController != null)
            {
                newGameIntroController.StopNarrativeSequence();
            }
            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(false);
            }
            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotsDrawerVisible(false);
            }
            UpdateStatusText("Era 2000 - 2026 • Simulación de Estudio de Videojuegos y Contratos de Exclusividad");
            TransitionToState(MenuPanelState.MainMenu);
        }

        public void StartNewGame()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(false);
            }
            Debug.Log("[MainMenuController] StartNewGame() -> Abriendo interfaz narrativa Año 2000 (NewGameIntroPanel).");
            UpdateStatusText("Año 2000 • Introduce el nombre del propietario y de tu empresa desarrolladora.");

            TransitionToState(MenuPanelState.NewGameIntro);

            if (newGameIntroController != null)
            {
                newGameIntroController.BeginNarrativeSequence();
            }
        }

        /// <summary>
        /// Called when the company is created in NewGameIntroController:
        /// Opens the Studio Gameplay HUD with $100,000,000 MXN, 100 Research Points,
        /// 0 Fans, "Sin proyecto", and activates the 3D Programmer Office with static character.
        /// </summary>
        public void OnNewGameIntroCompleted(string ownerName, string companyName)
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.InitializeNewCompany(ownerName, companyName);
            }
            UpdateStatusText($"Oficina de Programación (Año 2000) • Propietario: {ownerName} • Empresa: {companyName}");
            TransitionToState(MenuPanelState.StudioGameplayHUD);
        }

        public void OnContinueGameClicked()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
                saveSlotChecker.SetSlotsDrawerVisible(true);
            }

            UpdateStatusText("Selecciona una partida guardada de la lista para continuar tu estudio.");
            TransitionToState(MenuPanelState.ContinueSavedGames);
        }

        public void QuitApplication()
        {
            PlayUiSound(buttonClickClip);
            Debug.Log("[MainMenuController] Saliendo de Game Studio & Deals (Application.Quit).");
            UpdateStatusText("Cerrando aplicación...");
            Application.Quit();
        }

        private void OnSaveSlotSelected(SaveSlotData slot)
        {
            if (slot == null)
            {
                return;
            }

            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.LoadFromSaveSlot(slot);
            }
            UpdateStatusText($"Estudio '{slot.studioName}' • Año {slot.currentYear} • Capital: {StudioHUDController.FormatMxnCurrency(slot.money)}");
            TransitionToState(MenuPanelState.StudioGameplayHUD);
        }

        private void TransitionToState(MenuPanelState targetState)
        {
            _currentState = targetState;

            if (!isActiveAndEnabled || transitionDuration <= 0.001f)
            {
                ApplyPanelStateImmediate(targetState);
                return;
            }

            if (_activeTransition != null)
            {
                StopCoroutine(_activeTransition);
            }

            _activeTransition = StartCoroutine(AnimatePanelsCoroutine(targetState));
        }

        public void ApplyPanelStateImmediate(MenuPanelState state)
        {
            _currentState = state;
            bool isStudioHud = state == MenuPanelState.StudioGameplayHUD;

            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(isStudioHud);
            }

            if (topMenuHeaderElements != null)
            {
                topMenuHeaderElements.SetActive(!isStudioHud);
            }

            SetBottomFooterVisible(!isStudioHud);

            SetCanvasGroupState(mainMenuPanel, mainMenuRect, _mainMenuAnchoredOrigin, state == MenuPanelState.MainMenu);
            SetCanvasGroupState(playOptionsPanel, playOptionsRect, _playOptionsAnchoredOrigin, state == MenuPanelState.PlayOptions);
            SetCanvasGroupState(continueSavedGamesPanel, continueSavedGamesRect, _continueSavedGamesAnchoredOrigin, state == MenuPanelState.ContinueSavedGames);
            SetCanvasGroupState(settingsPanelPlaceholder, settingsPanelRect, _settingsAnchoredOrigin, state == MenuPanelState.Settings);
            SetCanvasGroupState(newGameIntroPanel, newGameIntroRect, _newGameIntroAnchoredOrigin, state == MenuPanelState.NewGameIntro);
            SetCanvasGroupState(studioGameplayHudPanel, studioGameplayHudRect, _studioHudAnchoredOrigin, isStudioHud);
        }

        private IEnumerator AnimatePanelsCoroutine(MenuPanelState targetState)
        {
            bool isStudioHud = targetState == MenuPanelState.StudioGameplayHUD;
            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(isStudioHud);
            }
            if (topMenuHeaderElements != null)
            {
                topMenuHeaderElements.SetActive(!isStudioHud);
            }
            SetBottomFooterVisible(!isStudioHud);

            PreparePanelForTransition(mainMenuPanel, targetState == MenuPanelState.MainMenu);
            PreparePanelForTransition(playOptionsPanel, targetState == MenuPanelState.PlayOptions);
            PreparePanelForTransition(continueSavedGamesPanel, targetState == MenuPanelState.ContinueSavedGames);
            PreparePanelForTransition(settingsPanelPlaceholder, targetState == MenuPanelState.Settings);
            PreparePanelForTransition(newGameIntroPanel, targetState == MenuPanelState.NewGameIntro);
            PreparePanelForTransition(studioGameplayHudPanel, isStudioHud);

            float startMainAlpha = mainMenuPanel != null ? mainMenuPanel.alpha : 0f;
            float startPlayAlpha = playOptionsPanel != null ? playOptionsPanel.alpha : 0f;
            float startContinueAlpha = continueSavedGamesPanel != null ? continueSavedGamesPanel.alpha : 0f;
            float startSettingsAlpha = settingsPanelPlaceholder != null ? settingsPanelPlaceholder.alpha : 0f;
            float startIntroAlpha = newGameIntroPanel != null ? newGameIntroPanel.alpha : 0f;
            float startHudAlpha = studioGameplayHudPanel != null ? studioGameplayHudPanel.alpha : 0f;

            float endMainAlpha = targetState == MenuPanelState.MainMenu ? 1f : 0f;
            float endPlayAlpha = targetState == MenuPanelState.PlayOptions ? 1f : 0f;
            float endContinueAlpha = targetState == MenuPanelState.ContinueSavedGames ? 1f : 0f;
            float endSettingsAlpha = targetState == MenuPanelState.Settings ? 1f : 0f;
            float endIntroAlpha = targetState == MenuPanelState.NewGameIntro ? 1f : 0f;
            float endHudAlpha = isStudioHud ? 1f : 0f;

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                float smooth = 1f - Mathf.Pow(1f - t, 3f);

                if (mainMenuPanel != null) mainMenuPanel.alpha = Mathf.Lerp(startMainAlpha, endMainAlpha, smooth);
                if (playOptionsPanel != null) playOptionsPanel.alpha = Mathf.Lerp(startPlayAlpha, endPlayAlpha, smooth);
                if (continueSavedGamesPanel != null) continueSavedGamesPanel.alpha = Mathf.Lerp(startContinueAlpha, endContinueAlpha, smooth);
                if (settingsPanelPlaceholder != null) settingsPanelPlaceholder.alpha = Mathf.Lerp(startSettingsAlpha, endSettingsAlpha, smooth);
                if (newGameIntroPanel != null) newGameIntroPanel.alpha = Mathf.Lerp(startIntroAlpha, endIntroAlpha, smooth);
                if (studioGameplayHudPanel != null) studioGameplayHudPanel.alpha = Mathf.Lerp(startHudAlpha, endHudAlpha, smooth);

                yield return null;
            }

            ApplyPanelStateImmediate(targetState);
            _activeTransition = null;
        }

        private static void PreparePanelForTransition(CanvasGroup group, bool becomingVisible)
        {
            if (group == null)
            {
                return;
            }

            if (becomingVisible && !group.gameObject.activeSelf)
            {
                group.gameObject.SetActive(true);
            }

            group.interactable = false;
            group.blocksRaycasts = becomingVisible;
        }

        private static void SetCanvasGroupState(CanvasGroup group, RectTransform rect, Vector2 origin, bool active)
        {
            if (group == null)
            {
                return;
            }

            group.gameObject.SetActive(active);
            group.alpha = active ? 1f : 0f;
            group.interactable = active;
            group.blocksRaycasts = active;

            if (rect != null)
            {
                rect.anchoredPosition = origin;
            }
        }

        private void SetBottomFooterVisible(bool visible)
        {
            if (statusBannerText == null)
            {
                return;
            }

            statusBannerText.gameObject.SetActive(visible);
            Transform parent = statusBannerText.transform.parent;
            if (parent == null)
            {
                return;
            }

            if (parent.name != "MainMenuCanvas" && parent.name != "PrimaryBackdrop_60Percent")
            {
                parent.gameObject.SetActive(visible);
            }

            Transform backdrop = parent.name == "PrimaryBackdrop_60Percent" ? parent : parent.parent;
            if (backdrop != null && backdrop.name == "PrimaryBackdrop_60Percent")
            {
                for (int i = 0; i < backdrop.childCount; i++)
                {
                    Transform sibling = backdrop.GetChild(i);
                    if (sibling.name == "BottomMenuFooterElements")
                    {
                        sibling.gameObject.SetActive(visible);
                        continue;
                    }

                    RectTransform rt = sibling as RectTransform;
                    if (rt != null && rt.anchorMin.y == 0f && rt.anchorMax.y == 0f)
                    {
                        sibling.gameObject.SetActive(visible);
                    }
                }
            }
        }

        private void UpdateStatusText(string message)
        {
            if (statusBannerText != null && !string.IsNullOrEmpty(message))
            {
                statusBannerText.text = message;
            }
        }

        private void PlayUiSound(AudioClip clip)
        {
            if (uiAudioSource != null && clip != null)
            {
                uiAudioSource.PlayOneShot(clip);
            }
        }
    }
}
