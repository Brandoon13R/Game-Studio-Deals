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
    /// Centralized, reusable visual template for all Video Game Creation modal screens
    /// (Paso 1: Temática, Paso 2: Género, Paso 3: Dimensión y Estilo Visual, Paso 4: Nombre y Clasificación,
    /// and future modals: Historia, Calidad Gráfica, Música e Idioma).
    /// </summary>
    [Serializable]
    public struct GameCreationModalPalette
    {
        public const float StandardVeilAlpha = 0.60f;
        public const float StandardModalPanelAlpha = 0.92f;
        public const float StandardLockedVisualOpacity = 0.65f;

        public bool isCoffeeCreamTheme;
        public Color moneyGoldAccentColor;

        // 1. Backdrop Veil & Main Modal Container
        public Color backdropVeilColor;
        public Color modalPanelBackground;
        public Color topAccentStripColor;
        public Color headerDividerColor;
        public Color breadcrumbStepColor;
        public Color headerTitleColor;
        public Color headerSubtitleColor;

        // 2. Card Hierarchy (Unlocked, Selected, Locked)
        public Color cardUnlockedBg;
        public Color cardUnlockedHoverBg;
        public Color cardUnlockedPressedBg;
        public Color cardUnlockedTitleText;
        public Color cardUnlockedDescText;
        public Color cardUnlockedBadgeBg;
        public Color cardUnlockedBadgeText;

        public Color cardSelectedBg;
        public Color cardSelectedBorder;
        public Color cardSelectedBadgeBg;
        public Color cardSelectedBadgeText;

        public Color cardLockedBg;
        public Color cardLockedTitleText;
        public Color cardLockedDescText;
        public Color cardLockedBadgeBg;
        public Color cardLockedBadgeText;

        // 3. Bottom Bar (Left: Back, Center: Pagination, Right: Next CTA)
        public Color footerBackBtnBg;
        public Color footerBackBtnHover;
        public Color footerBackBtnPressed;
        public Color footerBackBtnText;

        public Color paginationInactiveBg;
        public Color paginationInactiveHover;
        public Color paginationInactiveText;
        public Color paginationActiveBg;
        public Color paginationActiveHover;
        public Color paginationActiveText;

        public Color footerNextBtnBg;
        public Color footerNextBtnHover;
        public Color footerNextBtnPressed;
        public Color footerNextBtnText;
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

        [Header("Game Creation Modal Template Targets (Alpha ~0.92 & Veil ~0.60)")]
        [SerializeField] private Image[] creationModalPanelImages = Array.Empty<Image>();
        [SerializeField] private Image[] creationModalVeilImages = Array.Empty<Image>();
        [SerializeField] private Image[] creationModalHeaderDividerImages = Array.Empty<Image>();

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
            AsegurarTemasProfesionalesYDropdown();
            if (PlayerPrefs.HasKey(ThemePrefKey))
            {
                activeThemeIndex = PlayerPrefs.GetInt(ThemePrefKey, activeThemeIndex);
            }
            activeThemeIndex = Mathf.Clamp(activeThemeIndex, 0, Mathf.Max(0, ThemeCount - 1));
            WireDropdownControls();
        }

        private void Start()
        {
            SetDropdownOpen(false);
            if (PlayerPrefs.HasKey(ThemePrefKey))
            {
                activeThemeIndex = PlayerPrefs.GetInt(ThemePrefKey, activeThemeIndex);
            }
            activeThemeIndex = Mathf.Clamp(activeThemeIndex, 0, Mathf.Max(0, ThemeCount - 1));
            ApplyTheme(activeThemeIndex);
        }

        /// <summary>
        /// Carga el catálogo profesional de 3 temas 60-30-10 con contraste WCAG garantizado
        /// (1. Midgar Tech, 2. Obsidian Studio, 3. Marfil & Cobalto) y sincroniza el dropdown de Ajustes.
        /// </summary>
        private void AsegurarTemasProfesionalesYDropdown()
        {
            themes = CrearTemasProfesionalesPorDefecto();
            SincronizarOpcionesDropdownConTemas();
        }

        public static MenuColorTheme[] CrearTemasProfesionalesPorDefecto()
        {
            return new MenuColorTheme[]
            {
                // 1. Midgar Tech — Estilo FFVII Remake (Azul Grafito + Cian Mako + Oro para economía)
                new MenuColorTheme
                {
                    themeId = "theme_midgar_tech",
                    displayName = "1. Midgar Tech (Cian & Oro)",
                    primary60Background = new Color32(10, 15, 26, 255),
                    primary60Band = new Color32(14, 21, 37, 255),
                    textOnPrimary60 = new Color32(168, 186, 209, 255),

                    secondary30Panel = new Color32(19, 28, 46, 255),
                    secondary30Surface = new Color32(27, 39, 63, 255),
                    secondary30Hover = new Color32(36, 52, 84, 255),
                    secondary30Pressed = new Color32(12, 18, 31, 255),
                    secondary30Disabled = new Color32(16, 24, 40, 200),
                    secondary30Border = new Color32(45, 65, 104, 255),
                    textOnSecondary30Primary = new Color32(241, 245, 249, 255),
                    textOnSecondary30Muted = new Color32(148, 163, 184, 255),

                    tertiary10Accent = new Color32(56, 189, 248, 255),
                    tertiary10Hover = new Color32(103, 211, 255, 255),
                    tertiary10Pressed = new Color32(14, 165, 233, 255),
                    tertiary10HeroLeftStrip = new Color32(8, 16, 29, 255),
                    textOnTertiary10Primary = new Color32(8, 16, 29, 255),
                    textOnTertiary10Subtitle = new Color32(19, 28, 46, 240)
                },

                // 2. Obsidian Studio — Oscuro elegante estilo Gala de Premios / Ejecutivo
                new MenuColorTheme
                {
                    themeId = "theme_obsidian_studio",
                    displayName = "2. Obsidian Studio (Carbón & Oro)",
                    primary60Background = new Color32(14, 16, 21, 255),
                    primary60Band = new Color32(19, 22, 30, 255),
                    textOnPrimary60 = new Color32(166, 173, 186, 255),

                    secondary30Panel = new Color32(24, 28, 36, 255),
                    secondary30Surface = new Color32(34, 40, 52, 255),
                    secondary30Hover = new Color32(45, 53, 70, 255),
                    secondary30Pressed = new Color32(15, 18, 24, 255),
                    secondary30Disabled = new Color32(20, 23, 30, 200),
                    secondary30Border = new Color32(57, 67, 87, 255),
                    textOnSecondary30Primary = new Color32(248, 250, 252, 255),
                    textOnSecondary30Muted = new Color32(156, 163, 175, 255),

                    tertiary10Accent = new Color32(234, 179, 8, 255),
                    tertiary10Hover = new Color32(250, 204, 21, 255),
                    tertiary10Pressed = new Color32(202, 138, 4, 255),
                    tertiary10HeroLeftStrip = new Color32(14, 16, 21, 255),
                    textOnTertiary10Primary = new Color32(14, 16, 21, 255),
                    textOnTertiary10Subtitle = new Color32(28, 32, 42, 240)
                },

                // 3. Marfil & Cobalto — Tema Claro Profesional de alto contraste
                new MenuColorTheme
                {
                    themeId = "theme_ivory_cobalt",
                    displayName = "3. Marfil & Cobalto (Claro)",
                    primary60Background = new Color32(239, 236, 228, 255),
                    primary60Band = new Color32(229, 224, 213, 255),
                    textOnPrimary60 = new Color32(63, 63, 70, 255),

                    secondary30Panel = new Color32(247, 245, 240, 255),
                    secondary30Surface = new Color32(255, 255, 255, 255),
                    secondary30Hover = new Color32(234, 230, 220, 255),
                    secondary30Pressed = new Color32(218, 213, 202, 255),
                    secondary30Disabled = new Color32(226, 222, 214, 210),
                    secondary30Border = new Color32(198, 191, 176, 255),
                    textOnSecondary30Primary = new Color32(24, 24, 27, 255),
                    textOnSecondary30Muted = new Color32(82, 82, 91, 255),

                    tertiary10Accent = new Color32(29, 78, 216, 255),
                    tertiary10Hover = new Color32(37, 99, 235, 255),
                    tertiary10Pressed = new Color32(30, 64, 175, 255),
                    tertiary10HeroLeftStrip = new Color32(255, 255, 255, 255),
                    textOnTertiary10Primary = new Color32(255, 255, 255, 255),
                    textOnTertiary10Subtitle = new Color32(224, 236, 255, 245)
                }
            };
        }

        private void SincronizarOpcionesDropdownConTemas()
        {
            if (themes == null || themes.Length == 0 || dropdownOptionButtons == null || dropdownOptionButtons.Length == 0)
            {
                return;
            }

            // Si la escena solo tenía 2 botones en el dropdown, clonar el último botón para agregar los temas faltantes
            if (dropdownOptionButtons.Length < themes.Length)
            {
                Button plantilla = dropdownOptionButtons[dropdownOptionButtons.Length - 1];
                if (plantilla != null && plantilla.transform.parent != null)
                {
                    var listaBtns = new System.Collections.Generic.List<Button>(dropdownOptionButtons);
                    var listaInds = new System.Collections.Generic.List<Image>(dropdownOptionIndicators ?? Array.Empty<Image>());
                    var listaSecBtns = new System.Collections.Generic.List<Button>(secondary30Buttons ?? Array.Empty<Button>());
                    var listaSecLbls = new System.Collections.Generic.List<TextMeshProUGUI>(textOnSecondary30PrimaryLabels ?? Array.Empty<TextMeshProUGUI>());

                    RectTransform plantRt = plantilla.GetComponent<RectTransform>();
                    float altoOpcion = plantRt != null && plantRt.rect.height > 10f ? plantRt.rect.height : 40f;

                    while (listaBtns.Count < themes.Length)
                    {
                        int nuevoIdx = listaBtns.Count;
                        GameObject clonObj = Instantiate(plantilla.gameObject, plantilla.transform.parent);
                        clonObj.name = $"ThemeOptionButton_{nuevoIdx + 1}";
                        Button clonBtn = clonObj.GetComponent<Button>();
                        listaBtns.Add(clonBtn);
                        if (!listaSecBtns.Contains(clonBtn)) listaSecBtns.Add(clonBtn);

                        // Encontrar indicador (Image hija que no sea el fondo del botón) y texto
                        Image indClon = null;
                        Image[] imgs = clonObj.GetComponentsInChildren<Image>(true);
                        for (int k = 0; k < imgs.Length; k++)
                        {
                            if (imgs[k] != null && imgs[k].gameObject != clonObj)
                            {
                                indClon = imgs[k];
                                break;
                            }
                        }
                        listaInds.Add(indClon);

                        TextMeshProUGUI txtClon = clonObj.GetComponentInChildren<TextMeshProUGUI>(true);
                        if (txtClon != null && !listaSecLbls.Contains(txtClon))
                        {
                            listaSecLbls.Add(txtClon);
                        }
                    }

                    // Expandir ligeramente el contenedor del dropdown si tiene tamaño fijo y no usa ContentSizeFitter
                    if (dropdownMenuListRoot != null && dropdownMenuListRoot.GetComponent<ContentSizeFitter>() == null)
                    {
                        RectTransform listRt = dropdownMenuListRoot.GetComponent<RectTransform>();
                        if (listRt != null)
                        {
                            int extras = themes.Length - dropdownOptionButtons.Length;
                            listRt.sizeDelta = new Vector2(listRt.sizeDelta.x, listRt.sizeDelta.y + (extras * (altoOpcion + 6f)));
                        }
                    }

                    dropdownOptionButtons = listaBtns.ToArray();
                    dropdownOptionIndicators = listaInds.ToArray();
                    secondary30Buttons = listaSecBtns.ToArray();
                    textOnSecondary30PrimaryLabels = listaSecLbls.ToArray();
                }
            }

            // Actualizar etiquetas de texto de cada botón del dropdown
            for (int i = 0; i < dropdownOptionButtons.Length && i < themes.Length; i++)
            {
                if (dropdownOptionButtons[i] == null || themes[i] == null) continue;
                TextMeshProUGUI lbl = dropdownOptionButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
                if (lbl != null)
                {
                    lbl.text = themes[i].displayName;
                }
            }
        }

        /// <summary>
        /// Devuelve automáticamente texto oscuro o blanco hielo con máximo contraste W3C sobre cualquier color de fondo.
        /// </summary>
        public static Color ObtenerTextoContrastado(Color fondo)
        {
            float lum = (0.2126f * fondo.r) + (0.7152f * fondo.g) + (0.0722f * fondo.b);
            return lum > 0.48f
                ? new Color32(14, 18, 28, 255)
                : new Color32(248, 250, 252, 255);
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

            // 2d. Apply Reusable Game Creation Modal Template (Panel alpha ~0.92, Veil alpha ~0.60, Dividers)
            GameCreationModalPalette modalPalette = BuildCreationModalPalette(theme);
            ApplyImageColors(creationModalPanelImages, modalPalette.modalPanelBackground);
            ApplyImageColors(creationModalVeilImages, modalPalette.backdropVeilColor);
            ApplyImageColors(creationModalHeaderDividerImages, modalPalette.headerDividerColor);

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

            // Update rich-text "&" accent color in GAME STUDIO & DEALS (contrastado sobre el fondo 60%)
            if (gameTitleRichTextLabel != null)
            {
                string hexAccent = ColorUtility.ToHtmlStringRGB(theme.tertiary10Accent);
                gameTitleRichTextLabel.text = $"GAME STUDIO <color=#{hexAccent}>&</color> DEALS";
                gameTitleRichTextLabel.color = ObtenerTextoContrastado(theme.primary60Background);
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

        /// <summary>
        /// Returns the unified visual palette for the currently active theme across all game-creation modals.
        /// </summary>
        public GameCreationModalPalette GetCreationModalPalette()
        {
            return BuildCreationModalPalette(ActiveTheme);
        }

        /// <summary>
        /// Builds the centralized GameCreationModalPalette from a MenuColorTheme so all present and future
        /// game-creation modal screens share identical opacities, card states, and 3-zone footer colors.
        /// </summary>
        public static GameCreationModalPalette BuildCreationModalPalette(MenuColorTheme theme)
        {
            bool isLightTheme = theme != null &&
                ((0.2126f * theme.secondary30Panel.r) + (0.7152f * theme.secondary30Panel.g) + (0.0722f * theme.secondary30Panel.b)) > 0.5f;

            Color accent = theme != null ? theme.tertiary10Accent : new Color32(56, 189, 248, 255);
            Color accentHover = theme != null ? theme.tertiary10Hover : new Color32(103, 211, 255, 255);
            Color accentPressed = theme != null ? theme.tertiary10Pressed : new Color32(14, 165, 233, 255);
            Color textOnAccent = theme != null ? theme.textOnTertiary10Primary : ObtenerTextoContrastado(accent);

            // Derivar superficies directamente del tema activo (soportando Midgar Tech, Obsidian y Marfil & Cobalto)
            Color basePanel = theme != null ? theme.secondary30Panel : new Color32(19, 28, 46, 255);
            Color panelBase = new Color(basePanel.r, basePanel.g, basePanel.b, isLightTheme ? 0.96f : 0.94f);

            Color titleCol = theme != null
                ? theme.textOnSecondary30Primary
                : (isLightTheme ? new Color32(24, 24, 27, 255) : new Color32(241, 245, 249, 255));

            Color subtitleCol = theme != null
                ? theme.textOnSecondary30Muted
                : (isLightTheme ? new Color32(82, 82, 91, 245) : new Color32(148, 163, 184, 245));

            Color borderBase = theme != null ? theme.secondary30Border : new Color32(45, 65, 104, 255);
            Color dividerCol = new Color(borderBase.r, borderBase.g, borderBase.b, isLightTheme ? 0.60f : 0.52f);

            Color unlockedBg = theme != null ? theme.secondary30Surface : new Color32(27, 39, 63, 255);
            Color unlockedHover = theme != null ? theme.secondary30Hover : new Color32(36, 52, 84, 255);
            Color unlockedPressed = theme != null ? theme.secondary30Pressed : new Color32(12, 18, 31, 255);

            Color unlockedBadgeBg = isLightTheme
                ? new Color(0.10f, 0.12f, 0.18f, 0.08f)
                : new Color(0.03f, 0.05f, 0.10f, 0.55f);

            Color selectedBg = isLightTheme
                ? Color.Lerp(unlockedBg, accent, 0.10f)
                : Color.Lerp(unlockedBg, accent, 0.16f);
            selectedBg.a = 1f;

            Color lockedBase = theme != null ? theme.primary60Band : new Color32(14, 21, 37, 255);
            Color lockedBg = isLightTheme
                ? new Color(lockedBase.r, lockedBase.g, lockedBase.b, 0.82f)
                : new Color(lockedBase.r, lockedBase.g, lockedBase.b, 0.78f);

            Color lockedTitle = new Color(titleCol.r, titleCol.g, titleCol.b, 0.58f);
            Color lockedDesc = new Color(subtitleCol.r, subtitleCol.g, subtitleCol.b, 0.62f);
            Color lockedBadgeBg = isLightTheme
                ? new Color(0.12f, 0.12f, 0.16f, 0.12f)
                : new Color(0.03f, 0.05f, 0.09f, 0.50f);
            Color lockedBadgeText = isLightTheme
                ? new Color(0.32f, 0.34f, 0.40f, 0.85f)
                : new Color(0.64f, 0.73f, 0.84f, 0.78f);

            // Oro de economía/premios (contraste perfecto en modo oscuro y tono dorado-ámbar profundo en modo claro)
            Color moneyGold = isLightTheme
                ? new Color32(180, 108, 12, 255)
                : new Color32(245, 178, 32, 255);

            return new GameCreationModalPalette
            {
                isCoffeeCreamTheme = isLightTheme,
                moneyGoldAccentColor = moneyGold,
                backdropVeilColor = isLightTheme
                    ? new Color(0.08f, 0.09f, 0.12f, 0.52f)
                    : new Color(0.02f, 0.03f, 0.06f, GameCreationModalPalette.StandardVeilAlpha),
                modalPanelBackground = panelBase,
                topAccentStripColor = accent,
                headerDividerColor = dividerCol,
                breadcrumbStepColor = accent,
                headerTitleColor = titleCol,
                headerSubtitleColor = subtitleCol,

                cardUnlockedBg = unlockedBg,
                cardUnlockedHoverBg = unlockedHover,
                cardUnlockedPressedBg = unlockedPressed,
                cardUnlockedTitleText = titleCol,
                cardUnlockedDescText = subtitleCol,
                cardUnlockedBadgeBg = unlockedBadgeBg,
                cardUnlockedBadgeText = isLightTheme ? new Color32(30, 58, 138, 255) : new Color32(203, 219, 238, 255),

                cardSelectedBg = selectedBg,
                cardSelectedBorder = accent,
                cardSelectedBadgeBg = accent,
                cardSelectedBadgeText = textOnAccent,

                cardLockedBg = lockedBg,
                cardLockedTitleText = lockedTitle,
                cardLockedDescText = lockedDesc,
                cardLockedBadgeBg = lockedBadgeBg,
                cardLockedBadgeText = lockedBadgeText,

                footerBackBtnBg = unlockedBg,
                footerBackBtnHover = unlockedHover,
                footerBackBtnPressed = unlockedPressed,
                footerBackBtnText = titleCol,

                paginationInactiveBg = unlockedBg,
                paginationInactiveHover = unlockedHover,
                paginationInactiveText = titleCol,
                paginationActiveBg = accent,
                paginationActiveHover = accentHover,
                paginationActiveText = textOnAccent,

                footerNextBtnBg = accent,
                footerNextBtnHover = accentHover,
                footerNextBtnPressed = accentPressed,
                footerNextBtnText = textOnAccent
            };
        }

        /// <summary>
        /// Applies the unified 3-state card hierarchy (Unlocked, Selected, Locked) to any modal card/mosaic.
        /// </summary>
        public static void StyleCreationModalCard(
            in GameCreationModalPalette palette,
            Button cardButton,
            Image cardBgImage,
            Outline cardBorderOutline,
            Image cardAccentStrip,
            TextMeshProUGUI titleText,
            TextMeshProUGUI descText,
            Image badgeBgImage,
            TextMeshProUGUI badgeText,
            bool isUnlocked,
            bool isSelected)
        {
            if (titleText != null)
            {
                titleText.color = isUnlocked ? palette.cardUnlockedTitleText : palette.cardLockedTitleText;
            }

            if (descText != null)
            {
                descText.color = isUnlocked ? palette.cardUnlockedDescText : palette.cardLockedDescText;
            }

            // Only Selected cards show the orange border and orange accent strip
            if (cardBorderOutline != null)
            {
                cardBorderOutline.enabled = isSelected;
                if (isSelected)
                {
                    cardBorderOutline.effectColor = palette.cardSelectedBorder;
                    cardBorderOutline.effectDistance = new Vector2(2f, -2f);
                }
            }

            if (cardAccentStrip != null)
            {
                cardAccentStrip.gameObject.SetActive(isSelected);
                if (isSelected)
                {
                    cardAccentStrip.color = palette.topAccentStripColor;
                }
            }

            if (badgeBgImage != null)
            {
                Outline badgeOut = badgeBgImage.GetComponent<Outline>();
                if (badgeOut != null) badgeOut.enabled = false;

                badgeBgImage.color = isSelected
                    ? palette.cardSelectedBadgeBg
                    : (isUnlocked ? palette.cardUnlockedBadgeBg : palette.cardLockedBadgeBg);
            }

            if (badgeText != null)
            {
                badgeText.color = isSelected
                    ? palette.cardSelectedBadgeText
                    : (isUnlocked ? palette.cardUnlockedBadgeText : palette.cardLockedBadgeText);
            }

            if (cardButton != null)
            {
                if (cardBgImage != null)
                {
                    cardBgImage.color = Color.white;
                }

                Color baseCol = isSelected
                    ? palette.cardSelectedBg
                    : (isUnlocked ? palette.cardUnlockedBg : palette.cardLockedBg);

                ColorBlock cb = cardButton.colors;
                cb.normalColor = baseCol;
                cb.highlightedColor = isUnlocked ? palette.cardUnlockedHoverBg : palette.cardLockedBg;
                cb.pressedColor = isUnlocked ? palette.cardUnlockedPressedBg : palette.cardLockedBg;
                cb.selectedColor = baseCol;
                cb.disabledColor = palette.cardLockedBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                cardButton.colors = cb;
            }
        }

        /// <summary>
        /// Styles the compact center pagination buttons (< 1 2 3 >) highlighting only the active page number in orange.
        /// </summary>
        public static void StyleCreationModalPagination(
            in GameCreationModalPalette palette,
            Button prevArrowBtn,
            Button nextArrowBtn,
            Button[] pageButtons,
            Image[] pageButtonBgs,
            TextMeshProUGUI[] pageButtonLabels,
            int activePageIndex)
        {
            StyleSinglePaginationButton(prevArrowBtn, null, null, false, palette);
            StyleSinglePaginationButton(nextArrowBtn, null, null, false, palette);

            if (pageButtons == null) return;
            for (int i = 0; i < pageButtons.Length; i++)
            {
                bool isActive = (i == activePageIndex);
                Image bg = (pageButtonBgs != null && i < pageButtonBgs.Length) ? pageButtonBgs[i] : null;
                TextMeshProUGUI lbl = (pageButtonLabels != null && i < pageButtonLabels.Length) ? pageButtonLabels[i] : null;
                if (lbl != null)
                {
                    lbl.text = (i + 1).ToString();
                }
                StyleSinglePaginationButton(pageButtons[i], bg, lbl, isActive, palette);
            }
        }

        private static void StyleSinglePaginationButton(
            Button btn,
            Image bg,
            TextMeshProUGUI label,
            bool isActive,
            in GameCreationModalPalette palette)
        {
            if (btn == null) return;

            Outline outComp = btn.GetComponent<Outline>();
            if (outComp != null) outComp.enabled = false;

            Image targetImg = bg != null ? bg : btn.GetComponent<Image>();
            if (targetImg != null) targetImg.color = Color.white;

            ColorBlock cb = btn.colors;
            cb.normalColor = isActive ? palette.paginationActiveBg : palette.paginationInactiveBg;
            cb.highlightedColor = isActive ? palette.paginationActiveHover : palette.paginationInactiveHover;
            cb.pressedColor = palette.cardUnlockedPressedBg;
            cb.selectedColor = isActive ? palette.paginationActiveBg : palette.paginationInactiveBg;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            TextMeshProUGUI targetLbl = label != null ? label : btn.GetComponentInChildren<TextMeshProUGUI>();
            if (targetLbl != null)
            {
                targetLbl.color = isActive ? palette.paginationActiveText : palette.paginationInactiveText;
            }
        }

        /// <summary>
        /// Expande un modal de escena (Temáticas, Géneros, Dimensión, Nombre o FeatureModal) para cubrir
        /// toda la pantalla de forma proporcional y legible tanto en PC como en dispositivos móviles,
        /// conservando intacta la alineación interna de sus cuadrículas y botones.
        /// </summary>
        public static void ExpandirModalEscenaAPantallaCompleta(
            GameObject modalRoot,
            string nombreTarjetaPrincipal,
            MenuThemeController themeController = null)
        {
            if (modalRoot == null) return;

            RectTransform rootRt = modalRoot.GetComponent<RectTransform>();
            if (rootRt != null)
            {
                rootRt.anchorMin = Vector2.zero;
                rootRt.anchorMax = Vector2.one;
                rootRt.offsetMin = Vector2.zero;
                rootRt.offsetMax = Vector2.zero;
            }

            // Velo de fondo sólido/opaco acorde al tema activo para aspecto nativo a pantalla completa
            Image rootImg = modalRoot.GetComponent<Image>();
            if (rootImg != null)
            {
                MenuColorTheme theme = (themeController != null && themeController.ActiveTheme != null)
                    ? themeController.ActiveTheme
                    : CrearTemasProfesionalesPorDefecto()[0];
                rootImg.color = new Color(theme.primary60Background.r, theme.primary60Background.g, theme.primary60Background.b, 0.96f);
            }

            if (string.IsNullOrWhiteSpace(nombreTarjetaPrincipal)) return;

            Transform cardTr = modalRoot.transform.Find(nombreTarjetaPrincipal);
            if (cardTr == null)
            {
                Transform[] all = modalRoot.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && string.Equals(all[i].name, nombreTarjetaPrincipal, StringComparison.Ordinal))
                    {
                        cardTr = all[i];
                        break;
                    }
                }
            }

            RectTransform cardRt = cardTr as RectTransform;
            if (cardRt == null || rootRt == null) return;

            Canvas.ForceUpdateCanvases();

            float rootW = rootRt.rect.width;
            float rootH = rootRt.rect.height;
            if (rootW < 100f || rootH < 100f)
            {
                Canvas canvas = modalRoot.GetComponentInParent<Canvas>();
                RectTransform cRt = canvas != null ? canvas.GetComponent<RectTransform>() : null;
                if (cRt != null)
                {
                    rootW = cRt.rect.width;
                    rootH = cRt.rect.height;
                }
            }

            float cardW = cardRt.sizeDelta.x > 10f ? cardRt.sizeDelta.x : cardRt.rect.width;
            float cardH = cardRt.sizeDelta.y > 10f ? cardRt.sizeDelta.y : cardRt.rect.height;

            if (rootW > 100f && rootH > 100f && cardW > 10f && cardH > 10f)
            {
                float escala = Mathf.Clamp(Mathf.Min(rootW / cardW, rootH / cardH) * 0.96f, 0.85f, 2.25f);
                cardRt.anchoredPosition = Vector2.zero;
                cardRt.localScale = new Vector3(escala, escala, 1f);
            }
        }
    }
}
