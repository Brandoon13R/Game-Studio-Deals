using System;
using System.Collections;
using GameStudioDeals.UI.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.MainMenu
{
    [Serializable]
    public class LeftMenuOptionBinding
    {
        public Button button;
        public CanvasGroup highlightGroup;
        public Image leftAccentBar;
        public Image hoverGradientImage;
        public TextMeshProUGUI titleText;
        public RectTransform titleRect;

        [NonSerialized] public bool isHovered;
        [NonSerialized] public bool isSelected;
    }

    /// <summary>
    /// Controls navigation between the Main Menu (centered title + 360° 3D office turntable + left vertical menu),
    /// translucent right/center overlay panels (ContinueSavedGamesPanel, SettingsPanelPlaceholder),
    /// NewGameIntroPanel, and StudioGameplayHUDPanel.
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

        [Header("Left Vertical Menu Options (FFVII Remake / RDR Style)")]
        [SerializeField] private LeftMenuOptionBinding newGameOption = new LeftMenuOptionBinding();
        [SerializeField] private LeftMenuOptionBinding continueGameOption = new LeftMenuOptionBinding();
        [SerializeField] private LeftMenuOptionBinding settingsOption = new LeftMenuOptionBinding();
        [SerializeField] private LeftMenuOptionBinding quitOption = new LeftMenuOptionBinding();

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
            InitializeLeftMenuOptions();
            ActualizarEncabezadoMenuPrincipal();

            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotSelectedCallback(OnSaveSlotSelected);
            }
        }

        private void ActualizarEncabezadoMenuPrincipal()
        {
            TextMeshProUGUI[] textos = FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include);
            for (int i = 0; i < textos.Length; i++)
            {
                TextMeshProUGUI tmp = textos[i];
                if (tmp == null) continue;

                string contenido = tmp.text ?? string.Empty;

                // 1. Ocultar la pastilla superior derecha "ERA 2000 - 2026"
                if (string.Equals(tmp.gameObject.name, "EraPillText", System.StringComparison.OrdinalIgnoreCase) ||
                    contenido.IndexOf("ERA 2000 - 2026", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (tmp.transform.parent != null &&
                        tmp.transform.parent.name.IndexOf("Era", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        tmp.transform.parent.gameObject.SetActive(false);
                    }
                    else
                    {
                        tmp.gameObject.SetActive(false);
                    }
                    continue;
                }

                // 2. Simplificar el título superior izquierdo a "SIMULADOR DE ESTUDIO INDEPENDIENTE"
                if (contenido.IndexOf("ESTUDIO INDEPENDIENTE", System.StringComparison.OrdinalIgnoreCase) >= 0 &&
                    contenido.IndexOf("SIMULADOR DE DESARROLLO", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    tmp.text = "SIMULADOR DE ESTUDIO INDEPENDIENTE";
                }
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
                studioHudController.LimpiarDesarrolloYSesionActiva(pausarReloj: true);
                studioHudController.SetOffice3DVisible(false);
            }
            UpdateStatusText("Selecciona una opción para comenzar.");
            ApplyPanelStateImmediate(MenuPanelState.MainMenu);
            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
            }
        }

        private void Update()
        {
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
                if (_currentState == MenuPanelState.Settings)
                {
                    if (menuThemeController != null && menuThemeController.IsDropdownOpen)
                    {
                        menuThemeController.SetDropdownOpen(false);
                    }
                    else
                    {
                        CloseSettingsPanel();
                    }
                }
                else if (_currentState == MenuPanelState.ContinueSavedGames || _currentState == MenuPanelState.PlayOptions)
                {
                    ReturnToMainMenu();
                }
            }

            UpdateLeftMenuOptionVisual(newGameOption, false);
            UpdateLeftMenuOptionVisual(continueGameOption, _currentState == MenuPanelState.ContinueSavedGames);
            UpdateLeftMenuOptionVisual(settingsOption, _currentState == MenuPanelState.Settings);
            UpdateLeftMenuOptionVisual(quitOption, false);
        }

        private void InitializeLeftMenuOptions()
        {
            RegisterLeftOptionTrigger(newGameOption);
            RegisterLeftOptionTrigger(continueGameOption);
            RegisterLeftOptionTrigger(settingsOption);
            RegisterLeftOptionTrigger(quitOption);
        }

        private static void RegisterLeftOptionTrigger(LeftMenuOptionBinding option)
        {
            if (option == null || option.button == null)
            {
                return;
            }

            if (option.highlightGroup != null)
            {
                option.highlightGroup.alpha = 0f;
                option.highlightGroup.interactable = false;
                option.highlightGroup.blocksRaycasts = false;
            }

            if (option.titleRect != null)
            {
                Vector2 pos = option.titleRect.anchoredPosition;
                pos.x = 14f;
                option.titleRect.anchoredPosition = pos;
            }

            if (option.titleText != null)
            {
                option.titleText.color = new Color32(226, 232, 240, 255);
            }

            EventTrigger trigger = option.button.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = option.button.gameObject.AddComponent<EventTrigger>();
            }
            if (trigger.triggers == null)
            {
                trigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();
            }
            else
            {
                trigger.triggers.Clear();
            }

            AddTriggerEntry(trigger, EventTriggerType.PointerEnter, _ => option.isHovered = true);
            AddTriggerEntry(trigger, EventTriggerType.PointerExit, _ => option.isHovered = false);
            AddTriggerEntry(trigger, EventTriggerType.Select, _ => option.isSelected = true);
            AddTriggerEntry(trigger, EventTriggerType.Deselect, _ => option.isSelected = false);
        }

        private static void AddTriggerEntry(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> callback)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(callback);
            trigger.triggers.Add(entry);
        }

        private static void UpdateLeftMenuOptionVisual(LeftMenuOptionBinding option, bool isPanelActive)
        {
            if (option == null)
            {
                return;
            }

            bool interactable = option.button == null || option.button.interactable;
            bool highlighted = interactable && (option.isHovered || option.isSelected || isPanelActive);
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 0f, 0.05f);
            float lerpFactor = 1f - Mathf.Exp(-18f * dt);

            if (option.highlightGroup != null)
            {
                float targetAlpha = highlighted ? 1f : 0f;
                option.highlightGroup.alpha = Mathf.Lerp(option.highlightGroup.alpha, targetAlpha, lerpFactor);
            }

            if (option.titleRect != null)
            {
                Vector2 pos = option.titleRect.anchoredPosition;
                float targetX = highlighted ? 22f : 14f;
                pos.x = Mathf.Lerp(pos.x, targetX, lerpFactor);
                option.titleRect.anchoredPosition = pos;
            }

            if (option.titleText != null)
            {
                Color normalCol = new Color32(226, 232, 240, 255);
                Color activeCol = Color.white;
                option.titleText.color = Color.Lerp(option.titleText.color, highlighted ? activeCol : normalCol, lerpFactor);
            }
        }

        private void WireButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
                playButton.onClick.AddListener(StartNewGame);
            }

            if (newGameButton != null)
            {
                newGameButton.onClick.RemoveAllListeners();
                newGameButton.onClick.AddListener(StartNewGame);
            }

            if (newGameOption != null && newGameOption.button != null)
            {
                newGameOption.button.onClick.RemoveAllListeners();
                newGameOption.button.onClick.AddListener(StartNewGame);
            }

            if (continueGameButton != null)
            {
                continueGameButton.onClick.RemoveAllListeners();
                continueGameButton.onClick.AddListener(OnContinueGameClicked);
            }

            if (continueGameOption != null && continueGameOption.button != null)
            {
                continueGameOption.button.onClick.RemoveAllListeners();
                continueGameOption.button.onClick.AddListener(OnContinueGameClicked);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(OpenSettingsPanel);
            }

            if (settingsOption != null && settingsOption.button != null)
            {
                settingsOption.button.onClick.RemoveAllListeners();
                settingsOption.button.onClick.AddListener(OpenSettingsPanel);
            }

            if (quitButton != null)
            {
                quitButton.onClick.RemoveAllListeners();
                quitButton.onClick.AddListener(QuitApplication);
            }

            if (quitOption != null && quitOption.button != null)
            {
                quitOption.button.onClick.RemoveAllListeners();
                quitOption.button.onClick.AddListener(QuitApplication);
            }

            if (backToMainButton != null)
            {
                backToMainButton.onClick.RemoveAllListeners();
                backToMainButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (backFromContinueToPlayButton != null)
            {
                backFromContinueToPlayButton.onClick.RemoveAllListeners();
                backFromContinueToPlayButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (closeSettingsButton != null)
            {
                closeSettingsButton.onClick.RemoveAllListeners();
                closeSettingsButton.onClick.AddListener(CloseSettingsPanel);
            }
        }

        public void OpenPlayOptionsPanel()
        {
            ReturnToMainMenu();
        }

        public void OpenSettingsPanel()
        {
            if (_currentState == MenuPanelState.Settings)
            {
                CloseSettingsPanel();
                return;
            }

            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.LimpiarDesarrolloYSesionActiva(pausarReloj: true);
                studioHudController.SetOffice3DVisible(false);
            }
            UpdateStatusText("Panel de Ajustes: Tema 60-30-10, Audio, Vídeo y Preferencias. (Esc o Volver para cerrar)");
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
                studioHudController.LimpiarDesarrolloYSesionActiva(pausarReloj: true);
                studioHudController.SetOffice3DVisible(false);
            }
            if (saveSlotChecker != null)
            {
                saveSlotChecker.SetSlotsDrawerVisible(false);
            }
            UpdateStatusText("Selecciona una opción para comenzar.");
            TransitionToState(MenuPanelState.MainMenu);
        }

        public void StartNewGame()
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.LimpiarDesarrolloYSesionActiva(pausarReloj: true);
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
        /// Opens the Studio Gameplay HUD with $100,000,000 USD, 100 Research Points,
        /// 0 Fans, "Sin proyecto", and activates the 3D Programmer Office with static character.
        /// </summary>
        public void OnNewGameIntroCompleted(string ownerName, string companyName, EspecialidadCEO especialidadCEO = EspecialidadCEO.Programador)
        {
            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (studioHudController != null)
            {
                studioHudController.InitializeNewCompany(ownerName, companyName, especialidadCEO);
            }
            string rolTxt = SistemaBarrasDesarrollo.ObtenerInfoEspecialidad(especialidadCEO).nombreCorto;
            UpdateStatusText($"Oficina de Programación (Año 2000) • Propietario: {ownerName} ({rolTxt}) • Empresa: {companyName}");
            TransitionToState(MenuPanelState.StudioGameplayHUD);
        }

        public void OnContinueGameClicked()
        {
            if (_currentState == MenuPanelState.ContinueSavedGames)
            {
                ReturnToMainMenu();
                return;
            }

            PlayUiSound(panelOpenClip != null ? panelOpenClip : buttonClickClip);
            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
                saveSlotChecker.SetSlotsDrawerVisible(true);
            }

            UpdateStatusText("Selecciona una partida guardada de la lista para continuar tu estudio. (Esc o Volver para cerrar)");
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

        private static bool IsMainMenuBackdropActive(MenuPanelState state)
        {
            return state == MenuPanelState.MainMenu
                || state == MenuPanelState.ContinueSavedGames
                || state == MenuPanelState.Settings;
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
            bool keepMainMenuVisible = IsMainMenuBackdropActive(state);

            ActualizarMusicaSegunEstado(state);

            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(isStudioHud);
            }

            if (topMenuHeaderElements != null)
            {
                topMenuHeaderElements.SetActive(!isStudioHud);
                Transform backdrop = topMenuHeaderElements.transform.parent;
                if (backdrop != null)
                {
                    Transform topBand = backdrop.Find("PrimaryTopFrameBand");
                    if (topBand != null)
                    {
                        topBand.gameObject.SetActive(!isStudioHud);
                    }
                }
            }

            SetBottomFooterVisible(!isStudioHud);

            SetCanvasGroupState(mainMenuPanel, mainMenuRect, _mainMenuAnchoredOrigin, keepMainMenuVisible);
            SetCanvasGroupState(playOptionsPanel, playOptionsRect, _playOptionsAnchoredOrigin, state == MenuPanelState.PlayOptions);
            SetCanvasGroupState(continueSavedGamesPanel, continueSavedGamesRect, _continueSavedGamesAnchoredOrigin, state == MenuPanelState.ContinueSavedGames);
            SetCanvasGroupState(settingsPanelPlaceholder, settingsPanelRect, _settingsAnchoredOrigin, state == MenuPanelState.Settings);
            SetCanvasGroupState(newGameIntroPanel, newGameIntroRect, _newGameIntroAnchoredOrigin, state == MenuPanelState.NewGameIntro);
            SetCanvasGroupState(studioGameplayHudPanel, studioGameplayHudRect, _studioHudAnchoredOrigin, isStudioHud);
        }

        private IEnumerator AnimatePanelsCoroutine(MenuPanelState targetState)
        {
            bool isStudioHud = targetState == MenuPanelState.StudioGameplayHUD;
            bool keepMainMenuVisible = IsMainMenuBackdropActive(targetState);

            ActualizarMusicaSegunEstado(targetState);

            if (studioHudController != null)
            {
                studioHudController.SetOffice3DVisible(isStudioHud);
            }
            if (topMenuHeaderElements != null)
            {
                topMenuHeaderElements.SetActive(!isStudioHud);
                Transform backdrop = topMenuHeaderElements.transform.parent;
                if (backdrop != null)
                {
                    Transform topBand = backdrop.Find("PrimaryTopFrameBand");
                    if (topBand != null)
                    {
                        topBand.gameObject.SetActive(!isStudioHud);
                    }
                }
            }
            SetBottomFooterVisible(!isStudioHud);

            PreparePanelForTransition(mainMenuPanel, keepMainMenuVisible);
            PreparePanelForTransition(playOptionsPanel, targetState == MenuPanelState.PlayOptions);
            PreparePanelForTransition(continueSavedGamesPanel, targetState == MenuPanelState.ContinueSavedGames);
            PreparePanelForTransition(settingsPanelPlaceholder, targetState == MenuPanelState.Settings);
            PreparePanelForTransition(newGameIntroPanel, targetState == MenuPanelState.NewGameIntro);
            PreparePanelForTransition(studioGameplayHudPanel, isStudioHud);

            // Keep left menu interactive during transitions between MainMenu, ContinueSavedGames, and Settings
            if (mainMenuPanel != null && keepMainMenuVisible)
            {
                mainMenuPanel.interactable = true;
            }

            float startMainAlpha = mainMenuPanel != null ? mainMenuPanel.alpha : 0f;
            float startPlayAlpha = playOptionsPanel != null ? playOptionsPanel.alpha : 0f;
            float startContinueAlpha = continueSavedGamesPanel != null ? continueSavedGamesPanel.alpha : 0f;
            float startSettingsAlpha = settingsPanelPlaceholder != null ? settingsPanelPlaceholder.alpha : 0f;
            float startIntroAlpha = newGameIntroPanel != null ? newGameIntroPanel.alpha : 0f;
            float startHudAlpha = studioGameplayHudPanel != null ? studioGameplayHudPanel.alpha : 0f;

            float endMainAlpha = keepMainMenuVisible ? 1f : 0f;
            float endPlayAlpha = targetState == MenuPanelState.PlayOptions ? 1f : 0f;
            float endContinueAlpha = targetState == MenuPanelState.ContinueSavedGames ? 1f : 0f;
            float endSettingsAlpha = targetState == MenuPanelState.Settings ? 1f : 0f;
            float endIntroAlpha = targetState == MenuPanelState.NewGameIntro ? 1f : 0f;
            float endHudAlpha = isStudioHud ? 1f : 0f;

            Vector2 continueStartPos = _continueSavedGamesAnchoredOrigin + new Vector2(targetState == MenuPanelState.ContinueSavedGames ? panelSlideOffset : 0f, 0f);
            Vector2 continueEndPos = _continueSavedGamesAnchoredOrigin + new Vector2(targetState == MenuPanelState.ContinueSavedGames ? 0f : panelSlideOffset * 0.6f, 0f);

            Vector2 settingsStartPos = _settingsAnchoredOrigin + new Vector2(targetState == MenuPanelState.Settings ? panelSlideOffset : 0f, 0f);
            Vector2 settingsEndPos = _settingsAnchoredOrigin + new Vector2(targetState == MenuPanelState.Settings ? 0f : panelSlideOffset * 0.6f, 0f);

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / transitionDuration);
                float smooth = 1f - Mathf.Pow(1f - t, 3f);

                if (mainMenuPanel != null) mainMenuPanel.alpha = Mathf.Lerp(startMainAlpha, endMainAlpha, smooth);
                if (playOptionsPanel != null) playOptionsPanel.alpha = Mathf.Lerp(startPlayAlpha, endPlayAlpha, smooth);
                if (continueSavedGamesPanel != null)
                {
                    continueSavedGamesPanel.alpha = Mathf.Lerp(startContinueAlpha, endContinueAlpha, smooth);
                    if (continueSavedGamesRect != null && (startContinueAlpha > 0.01f || endContinueAlpha > 0.01f))
                    {
                        continueSavedGamesRect.anchoredPosition = Vector2.Lerp(continueStartPos, continueEndPos, smooth);
                    }
                }
                if (settingsPanelPlaceholder != null)
                {
                    settingsPanelPlaceholder.alpha = Mathf.Lerp(startSettingsAlpha, endSettingsAlpha, smooth);
                    if (settingsPanelRect != null && (startSettingsAlpha > 0.01f || endSettingsAlpha > 0.01f))
                    {
                        settingsPanelRect.anchoredPosition = Vector2.Lerp(settingsStartPos, settingsEndPos, smooth);
                    }
                }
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

        private void ActualizarMusicaSegunEstado(MenuPanelState state)
        {
            MusicaFondoManager musica = MusicaFondoManager.ObtenerOCrear(gameObject);
            if (musica == null) return;

            if (state == MenuPanelState.StudioGameplayHUD)
            {
                musica.ReproducirOficinaGameplay();
            }
            else
            {
                musica.ReproducirMenuPrincipal();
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
