using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Controls navigation between static 2D panels (MainMenuPanel, PlayOptionsPanel,
    /// SettingsPanelPlaceholder, NewGameIntroPanel) using a 60-30-10 color architecture.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public enum MenuPanelState
        {
            MainMenu,
            PlayOptions,
            Settings,
            NewGameIntro
        }

        [Header("Panels (CanvasGroup & RectTransform)")]
        [SerializeField] private CanvasGroup mainMenuPanel;
        [SerializeField] private RectTransform mainMenuRect;
        [SerializeField] private CanvasGroup playOptionsPanel;
        [SerializeField] private RectTransform playOptionsRect;
        [SerializeField] private CanvasGroup settingsPanelPlaceholder;
        [SerializeField] private RectTransform settingsPanelRect;
        [SerializeField] private CanvasGroup newGameIntroPanel;
        [SerializeField] private RectTransform newGameIntroRect;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Play Options Subpanel Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueGameButton;
        [SerializeField] private Button backToMainButton;

        [Header("Settings Placeholder Buttons")]
        [SerializeField] private Button closeSettingsButton;

        [Header("Systems")]
        [SerializeField] private SaveSlotChecker saveSlotChecker;
        [SerializeField] private MenuThemeController menuThemeController;
        [SerializeField] private NewGameIntroController newGameIntroController;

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
        private Vector2 _settingsAnchoredOrigin;
        private Vector2 _newGameIntroAnchoredOrigin;

        public MenuPanelState CurrentState => _currentState;

        private void Awake()
        {
            if (mainMenuRect != null) _mainMenuAnchoredOrigin = mainMenuRect.anchoredPosition;
            if (playOptionsRect != null) _playOptionsAnchoredOrigin = playOptionsRect.anchoredPosition;
            if (settingsPanelRect != null) _settingsAnchoredOrigin = settingsPanelRect.anchoredPosition;
            if (newGameIntroRect != null) _newGameIntroAnchoredOrigin = newGameIntroRect.anchoredPosition;

            WireButtons();

            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotSelectedCallback(OnSaveSlotSelected);
            }
        }

        private void Start()
        {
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
            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotsDrawerVisible(false);
            }
            UpdateStatusText("Era 2000 - 2026 • Simulación de Estudio de Videojuegos y Contratos de Exclusividad");
            TransitionToState(MenuPanelState.MainMenu);
        }

        /// <summary>
        /// Opens the Year 2000 narrative intro interface where the text types out letter-by-letter,
        /// prompts for {PROPIETARIO} and {EMPRESA}, and fades between paragraphs.
        /// </summary>
        public void StartNewGame()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            Debug.Log("[MainMenuController] StartNewGame() -> Abriendo interfaz narrativa Año 2000 (NewGameIntroPanel).");
            UpdateStatusText("Año 2000 • Introduce el nombre del propietario y de tu empresa desarrolladora.");

            TransitionToState(MenuPanelState.NewGameIntro);

            if (newGameIntroController != null)
            {
                newGameIntroController.BeginNarrativeSequence();
            }
        }

        public void OnNewGameIntroCompleted(string ownerName, string companyName)
        {
            UpdateStatusText($"Estudio '{companyName}' fundado por {ownerName} (Año 2000) • Partida inicial guardada.");
            OpenPlayOptionsPanel();
        }

        public void OnContinueGameClicked()
        {
            PlayUiSound(buttonClickClip);
            if (saveSlotChecker == null)
            {
                return;
            }

            bool hasSaves = saveSlotChecker.RefreshSaveSlots();
            if (!hasSaves)
            {
                UpdateStatusText("No hay partidas guardadas en Application.persistentDataPath.");
                return;
            }

            saveSlotChecker.ToggleSaveSlotsDrawer();
            UpdateStatusText("Selecciona una ranura guardada para reanudar tu estudio.");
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

            PlayUiSound(buttonClickClip);
            UpdateStatusText($"Cargando '{slot.studioName}' • Año {slot.currentYear} ({SaveSlotChecker.FormatCurrency(slot.money)})");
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
            SetCanvasGroupState(mainMenuPanel, mainMenuRect, _mainMenuAnchoredOrigin, state == MenuPanelState.MainMenu);
            SetCanvasGroupState(playOptionsPanel, playOptionsRect, _playOptionsAnchoredOrigin, state == MenuPanelState.PlayOptions);
            SetCanvasGroupState(settingsPanelPlaceholder, settingsPanelRect, _settingsAnchoredOrigin, state == MenuPanelState.Settings);
            SetCanvasGroupState(newGameIntroPanel, newGameIntroRect, _newGameIntroAnchoredOrigin, state == MenuPanelState.NewGameIntro);
        }

        private IEnumerator AnimatePanelsCoroutine(MenuPanelState targetState)
        {
            PreparePanelForTransition(mainMenuPanel, targetState == MenuPanelState.MainMenu);
            PreparePanelForTransition(playOptionsPanel, targetState == MenuPanelState.PlayOptions);
            PreparePanelForTransition(settingsPanelPlaceholder, targetState == MenuPanelState.Settings);
            PreparePanelForTransition(newGameIntroPanel, targetState == MenuPanelState.NewGameIntro);

            float startMainAlpha = mainMenuPanel != null ? mainMenuPanel.alpha : 0f;
            float startPlayAlpha = playOptionsPanel != null ? playOptionsPanel.alpha : 0f;
            float startSettingsAlpha = settingsPanelPlaceholder != null ? settingsPanelPlaceholder.alpha : 0f;
            float startIntroAlpha = newGameIntroPanel != null ? newGameIntroPanel.alpha : 0f;

            float endMainAlpha = targetState == MenuPanelState.MainMenu ? 1f : 0f;
            float endPlayAlpha = targetState == MenuPanelState.PlayOptions ? 1f : 0f;
            float endSettingsAlpha = targetState == MenuPanelState.Settings ? 1f : 0f;
            float endIntroAlpha = targetState == MenuPanelState.NewGameIntro ? 1f : 0f;

            Vector2 startMainPos = mainMenuRect != null ? mainMenuRect.anchoredPosition : Vector2.zero;
            Vector2 startPlayPos = playOptionsRect != null ? playOptionsRect.anchoredPosition : Vector2.zero;
            Vector2 startSettingsPos = settingsPanelRect != null ? settingsPanelRect.anchoredPosition : Vector2.zero;
            Vector2 startIntroPos = newGameIntroRect != null ? newGameIntroRect.anchoredPosition : Vector2.zero;

            Vector2 endMainPos = targetState == MenuPanelState.MainMenu
                ? _mainMenuAnchoredOrigin
                : _mainMenuAnchoredOrigin + new Vector2(0f, -panelSlideOffset);
            Vector2 endPlayPos = targetState == MenuPanelState.PlayOptions
                ? _playOptionsAnchoredOrigin
                : _playOptionsAnchoredOrigin + new Vector2(0f, -panelSlideOffset);
            Vector2 endSettingsPos = targetState == MenuPanelState.Settings
                ? _settingsAnchoredOrigin
                : _settingsAnchoredOrigin + new Vector2(0f, -panelSlideOffset);
            Vector2 endIntroPos = targetState == MenuPanelState.NewGameIntro
                ? _newGameIntroAnchoredOrigin
                : _newGameIntroAnchoredOrigin + new Vector2(0f, -panelSlideOffset);

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                float smooth = 1f - Mathf.Pow(1f - t, 3f);

                if (mainMenuPanel != null) mainMenuPanel.alpha = Mathf.Lerp(startMainAlpha, endMainAlpha, smooth);
                if (playOptionsPanel != null) playOptionsPanel.alpha = Mathf.Lerp(startPlayAlpha, endPlayAlpha, smooth);
                if (settingsPanelPlaceholder != null) settingsPanelPlaceholder.alpha = Mathf.Lerp(startSettingsAlpha, endSettingsAlpha, smooth);
                if (newGameIntroPanel != null) newGameIntroPanel.alpha = Mathf.Lerp(startIntroAlpha, endIntroAlpha, smooth);

                if (mainMenuRect != null) mainMenuRect.anchoredPosition = Vector2.Lerp(startMainPos, endMainPos, smooth);
                if (playOptionsRect != null) playOptionsRect.anchoredPosition = Vector2.Lerp(startPlayPos, endPlayPos, smooth);
                if (settingsPanelRect != null) settingsPanelRect.anchoredPosition = Vector2.Lerp(startSettingsPos, endSettingsPos, smooth);
                if (newGameIntroRect != null) newGameIntroRect.anchoredPosition = Vector2.Lerp(startIntroPos, endIntroPos, smooth);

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
