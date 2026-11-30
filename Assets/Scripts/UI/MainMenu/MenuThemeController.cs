using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    [Serializable]
    public class MenuColorTheme
    {
        public string themeId = "theme_default";
        public string displayName = "1. Azul Noche & Ámbar";

        [Header("60% Primary (Dominant Backdrop)")]
        public Color primary60Background = new Color32(13, 19, 33, 255);
        public Color primary60Band = new Color32(17, 25, 43, 255);
        public Color textOnPrimary60 = new Color32(163, 184, 204, 255);

        [Header("30% Secondary (Panels, Cards & Secondary Controls)")]
        public Color secondary30Panel = new Color32(29, 45, 68, 255);
        public Color secondary30Surface = new Color32(38, 59, 89, 255);
        public Color secondary30Hover = new Color32(50, 76, 112, 255);
        public Color secondary30Pressed = new Color32(13, 19, 33, 255);
        public Color secondary30Disabled = new Color32(20, 31, 48, 180);
        public Color secondary30Border = new Color32(62, 92, 118, 255);
        public Color textOnSecondary30Primary = new Color32(248, 250, 252, 255);
        public Color textOnSecondary30Muted = new Color32(163, 184, 204, 255);

        [Header("10% Tertiary (Focal Accents & Primary CTAs)")]
        public Color tertiary10Accent = new Color32(245, 158, 11, 255);
        public Color tertiary10Hover = new Color32(251, 191, 36, 255);
        public Color tertiary10Pressed = new Color32(217, 119, 6, 255);
        public Color tertiary10HeroLeftStrip = new Color32(13, 19, 33, 255);
        public Color textOnTertiary10Primary = new Color32(13, 19, 33, 255);
        public Color textOnTertiary10Subtitle = new Color32(29, 45, 68, 240);
    }

    /// <summary>
    /// Manages the 60-30-10 color themes across MainMenuPanel, PlayOptionsPanel, and SettingsPanelPlaceholder,
    /// and drives the interactive theme dropdown selector inside the Settings panel.
    /// </summary>
    public class MenuThemeController : MonoBehaviour
    {
        [Header("Available 60-30-10 Themes")]
        [SerializeField] private MenuColorTheme[] themes = Array.Empty<MenuColorTheme>();
        [SerializeField] private int activeThemeIndex = 0;

        [Header("Settings Dropdown UI References")]
        [SerializeField] private Button dropdownToggleButton;
        [SerializeField] private TextMeshProUGUI dropdownSelectedLabel;
        [SerializeField] private TextMeshProUGUI dropdownArrowLabel;
        [SerializeField] private GameObject dropdownMenuListRoot;
        [SerializeField] private CanvasGroup dropdownMenuCanvasGroup;
        [SerializeField] private Button[] dropdownOptionButtons = Array.Empty<Button>();
        [SerializeField] private Image[] dropdownOptionIndicators = Array.Empty<Image>();

        [Header("60% Primary Targets (Backdrop & Frame Bands)")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private Image[] primary60BackgroundImages = Array.Empty<Image>();
        [SerializeField] private Image[] primary60BandImages = Array.Empty<Image>();
        [SerializeField] private TextMeshProUGUI[] textOnPrimary60Labels = Array.Empty<TextMeshProUGUI>();

        [Header("30% Secondary Targets (Panels, Surfaces & Secondary Buttons)")]
        [SerializeField] private Image[] secondary30PanelImages = Array.Empty<Image>();
        [SerializeField] private Image[] secondary30SurfaceImages = Array.Empty<Image>();
        [SerializeField] private Outline[] secondary30BorderOutlines = Array.Empty<Outline>();
        [SerializeField] private Button[] secondary30Buttons = Array.Empty<Button>();
        [SerializeField] private TextMeshProUGUI[] textOnSecondary30PrimaryLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private TextMeshProUGUI[] textOnSecondary30MutedLabels = Array.Empty<TextMeshProUGUI>();

        [Header("Translucent 30% Secondary Targets (Glass Overlay Panels & Rows)")]
        [SerializeField] private Image[] translucentSecondary30PanelImages = Array.Empty<Image>();
        [SerializeField] private Image[] translucentSecondary30SurfaceImages = Array.Empty<Image>();
        [SerializeField, Range(0.3f, 0.95f)] private float translucentPanelAlpha = 0.70f;
        [SerializeField, Range(0.3f, 0.95f)] private float translucentSurfaceAlpha = 0.66f;

        [Header("Left Vertical Menu Gradient Targets")]
        [SerializeField] private Image[] leftMenuBackdropGradientImages = Array.Empty<Image>();
        [SerializeField] private Image[] leftMenuButtonHoverGradientImages = Array.Empty<Image>();
        [SerializeField, Range(0.2f, 1f)] private float leftMenuBackdropAlpha = 0.85f;
        [SerializeField, Range(0.2f, 1f)] private float leftMenuButtonHoverAlpha = 0.86f;

        [Header("10% Tertiary Targets (Hero CTAs & Focal Accents)")]
        [SerializeField] private Image[] tertiary10AccentImages = Array.Empty<Image>();
        [SerializeField] private Outline[] tertiary10BorderOutlines = Array.Empty<Outline>();
        [SerializeField] private TextMeshProUGUI[] tertiary10AccentLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private Button[] tertiary10HeroButtons = Array.Empty<Button>();
        [SerializeField] private Image[] tertiary10HeroLeftStrips = Array.Empty<Image>();
        [SerializeField] private TextMeshProUGUI[] textOnTertiary10PrimaryLabels = Array.Empty<TextMeshProUGUI>();
        [SerializeField] private TextMeshProUGUI[] textOnTertiary10SubtitleLabels = Array.Empty<TextMeshProUGUI>();

        [Header("Special Rich-Text Title Label")]
        [SerializeField] private TextMeshProUGUI gameTitleRichTextLabel;

        public const string ThemePrefKey = "GSD_SelectedThemeIndex";

        public event Action<MenuColorTheme, int> OnThemeApplied;

        private bool _isDropdownOpen;

        public int ActiveThemeIndex => activeThemeIndex;
        public bool IsDropdownOpen => _isDropdownOpen;
        public int ThemeCount => themes != null ? themes.Length : 0;
        public MenuColorTheme ActiveTheme => (themes != null && themes.Length > 0)
            ? themes[Mathf.Clamp(activeThemeIndex, 0, themes.Length - 1)]
            : null;

        private void Awake()
        {
            if (PlayerPrefs.HasKey(ThemePrefKey))
            {
                activeThemeIndex = PlayerPrefs.GetInt(ThemePrefKey, activeThemeIndex);
            }
            WireDropdownControls();
        }

        private void Start()
        {
            SetDropdownOpen(false);
            if (PlayerPrefs.HasKey(ThemePrefKey))
            {
                activeThemeIndex = PlayerPrefs.GetInt(ThemePrefKey, activeThemeIndex);
            }
            ApplyTheme(activeThemeIndex);
        }

        private void WireDropdownControls()
        {
            if (dropdownToggleButton != null)
            {
                dropdownToggleButton.onClick.RemoveAllListeners();
                dropdownToggleButton.onClick.AddListener(ToggleDropdownMenu);
            }

            if (dropdownOptionButtons != null)
            {
                for (int i = 0; i < dropdownOptionButtons.Length; i++)
                {
                    int optionIndex = i;
                    Button optBtn = dropdownOptionButtons[i];
                    if (optBtn != null)
                    {
                        optBtn.onClick.RemoveAllListeners();
                        optBtn.onClick.AddListener(() => OnThemeOptionClicked(optionIndex));
                    }
                }
            }
        }

        public void ToggleDropdownMenu()
        {
            SetDropdownOpen(!_isDropdownOpen);
        }

        public void SetDropdownOpen(bool open)
        {
            _isDropdownOpen = open;

            if (dropdownMenuListRoot != null)
            {
                dropdownMenuListRoot.SetActive(open);
            }

            if (dropdownMenuCanvasGroup != null)
            {
                dropdownMenuCanvasGroup.alpha = open ? 1f : 0f;
                dropdownMenuCanvasGroup.interactable = open;
                dropdownMenuCanvasGroup.blocksRaycasts = open;
            }

            if (dropdownArrowLabel != null)
            {
                dropdownArrowLabel.text = open ? "▲" : "▼";
            }
        }

        private void OnThemeOptionClicked(int index)
        {
            ApplyTheme(index, true);
            SetDropdownOpen(false);
        }

        /// <summary>
        /// Applies the selected 60-30-10 color theme across all panels (MainMenu, PlayOptions, Settings, GameplayHUD).
        /// </summary>
        public void ApplyTheme(int index, bool savePreference = true)
        {
            if (themes == null || themes.Length == 0)
            {
                return;
            }

            activeThemeIndex = Mathf.Clamp(index, 0, themes.Length - 1);
            if (savePreference)
            {
                PlayerPrefs.SetInt(ThemePrefKey, activeThemeIndex);
                PlayerPrefs.Save();
            }
            MenuColorTheme theme = themes[activeThemeIndex];

            // 1. Apply 60% Primary (Backdrop & Frame Bands)
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = theme.primary60Background;
            }

            ApplyImageColors(primary60BackgroundImages, theme.primary60Background);
            ApplyImageColors(primary60BandImages, theme.primary60Band);
            ApplyTextColors(textOnPrimary60Labels, theme.textOnPrimary60);

            // 2. Apply 30% Secondary (Structural Panels, Cards & Secondary Controls)
            ApplyImageColors(secondary30PanelImages, theme.secondary30Panel);
            ApplyImageColors(secondary30SurfaceImages, theme.secondary30Surface);
            ApplyOutlineColors(secondary30BorderOutlines, theme.secondary30Border);
            ApplyButtonColorBlock(
                secondary30Buttons,
                theme.secondary30Surface,
                theme.secondary30Hover,
                theme.secondary30Pressed,
                theme.secondary30Disabled);
            ApplyTextColors(textOnSecondary30PrimaryLabels, theme.textOnSecondary30Primary);
            ApplyTextColors(textOnSecondary30MutedLabels, theme.textOnSecondary30Muted);

            // 2b. Apply Translucent 30% Secondary (ContinueSavedGamesPanel & SettingsPanelPlaceholder overlays)
            Color translucentPanelColor = theme.secondary30Panel;
            translucentPanelColor.a = translucentPanelAlpha;
            ApplyImageColors(translucentSecondary30PanelImages, translucentPanelColor);

            ApplyTranslucentSurfaceColors(
                translucentSecondary30SurfaceImages,
                secondary30Buttons,
                theme.secondary30Surface,
                translucentSurfaceAlpha);

            // 2c. Apply Left Vertical Menu Gradient Backdrop & Hover Gradients
            Color leftBackdropColor = Color.Lerp(Color.black, theme.primary60Background, 0.72f);
            leftBackdropColor.a = leftMenuBackdropAlpha;
            ApplyImageColors(leftMenuBackdropGradientImages, leftBackdropColor);

            Color hoverGradColor = Color.Lerp(theme.primary60Band, theme.tertiary10Accent, 0.42f);
            hoverGradColor.a = leftMenuButtonHoverAlpha;
            ApplyImageColors(leftMenuButtonHoverGradientImages, hoverGradColor);

            // 3. Apply 10% Tertiary (Focal Accents & Hero CTA Buttons)
            ApplyImageColors(tertiary10AccentImages, theme.tertiary10Accent);
            ApplyOutlineColors(tertiary10BorderOutlines, theme.tertiary10Accent);
            ApplyTextColors(tertiary10AccentLabels, theme.tertiary10Accent);
            ApplyButtonColorBlock(
                tertiary10HeroButtons,
                theme.tertiary10Accent,
                theme.tertiary10Hover,
                theme.tertiary10Pressed,
                theme.secondary30Disabled);
            ApplyImageColors(tertiary10HeroLeftStrips, theme.tertiary10HeroLeftStrip);
            ApplyTextColors(textOnTertiary10PrimaryLabels, theme.textOnTertiary10Primary);
            ApplyTextColors(textOnTertiary10SubtitleLabels, theme.textOnTertiary10Subtitle);

            // Update rich-text "&" accent color in GAME STUDIO & DEALS (sits directly over the dark 60% backdrop)
            if (gameTitleRichTextLabel != null)
            {
                string hexAccent = ColorUtility.ToHtmlStringRGB(theme.tertiary10Accent);
                gameTitleRichTextLabel.text = $"GAME STUDIO <color=#{hexAccent}>&</color> DEALS";
                gameTitleRichTextLabel.color = new Color32(248, 250, 252, 255);
            }

            // Update dropdown caption & active checkmarks
            if (dropdownSelectedLabel != null)
            {
                dropdownSelectedLabel.text = theme.displayName;
            }

            if (dropdownOptionIndicators != null)
            {
                for (int i = 0; i < dropdownOptionIndicators.Length; i++)
                {
                    if (dropdownOptionIndicators[i] != null)
                    {
                        dropdownOptionIndicators[i].color = (i == activeThemeIndex)
                            ? theme.tertiary10Accent
                            : theme.secondary30Border;
                    }
                }
            }

            OnThemeApplied?.Invoke(theme, activeThemeIndex);
        }

        private static void ApplyImageColors(Image[] images, Color color)
        {
            if (images == null) return;
            for (int i = 0; i < images.Length; i++)
            {
                if (images[i] != null)
                {
                    images[i].color = color;
                }
            }
        }

        private static void ApplyOutlineColors(Outline[] outlines, Color color)
        {
            if (outlines == null) return;
            for (int i = 0; i < outlines.Length; i++)
            {
                if (outlines[i] != null)
                {
                    outlines[i].effectColor = color;
                }
            }
        }

        private static void ApplyTextColors(TextMeshProUGUI[] labels, Color color)
        {
            if (labels == null) return;
            for (int i = 0; i < labels.Length; i++)
            {
                if (labels[i] != null)
                {
                    labels[i].color = color;
                }
            }
        }

        private static void ApplyButtonColorBlock(Button[] buttons, Color normal, Color hover, Color pressed, Color disabled)
        {
            if (buttons == null) return;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                if (btn == null) continue;

                if (btn.targetGraphic != null)
                {
                    btn.targetGraphic.color = Color.white;
                }

                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = hover;
                cb.disabledColor = disabled;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.12f;
                btn.colors = cb;
            }
        }
        private static void ApplyTranslucentSurfaceColors(Image[] images, Button[] buttons, Color surfaceColor, float alpha)
        {
            if (images == null) return;

            for (int i = 0; i < images.Length; i++)
            {
                Image img = images[i];
                if (img == null) continue;

                bool isButtonTargetGraphic = false;
                if (buttons != null)
                {
                    for (int b = 0; b < buttons.Length; b++)
                    {
                        if (buttons[b] != null && buttons[b].targetGraphic == img)
                        {
                            isButtonTargetGraphic = true;
                            break;
                        }
                    }
                }

                if (isButtonTargetGraphic)
                {
                    img.color = new Color(1f, 1f, 1f, alpha);
                }
                else
                {
                    Color c = surfaceColor;
                    c.a = alpha;
                    img.color = c;
                }
            }
        }
    }
}
