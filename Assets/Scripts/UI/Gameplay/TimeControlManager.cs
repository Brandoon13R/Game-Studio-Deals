using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controls the in-game studio calendar (starting at 01 / Ene / 2000) and the 4 compact
    /// time speed buttons: || (Pause), 1x, 2x, and 3x.
    /// Highlights the active speed button using the active theme's 10% Tertiary accent color
    /// and updates dynamically when switching between Azul Noche & Ámbar and Café, Crema & Terracota.
    /// </summary>
    public class TimeControlManager : MonoBehaviour
    {
        public enum TimeSpeedState
        {
            Paused = 0,
            Speed1x = 1,
            Speed2x = 2,
            Speed3x = 3
        }

        private static readonly string[] SpanishMonthNames =
        {
            "Ene", "Feb", "Mar", "Abr", "May", "Jun",
            "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"
        };

        private static readonly int[] DaysInMonths =
        {
            31, 28, 31, 30, 31, 30,
            31, 31, 30, 31, 30, 31
        };

        [Header("Calendar UI")]
        [SerializeField] private TextMeshProUGUI calendarDateText;

        [Header("Speed Control Buttons (||, 1x, 2x, 3x)")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button speed1xButton;
        [SerializeField] private Button speed2xButton;
        [SerializeField] private Button speed3xButton;

        [Header("Speed Button Backgrounds & Labels")]
        [SerializeField] private Image pauseButtonImage;
        [SerializeField] private Image speed1xButtonImage;
        [SerializeField] private Image speed2xButtonImage;
        [SerializeField] private Image speed3xButtonImage;
        [SerializeField] private TextMeshProUGUI pauseButtonLabel;
        [SerializeField] private TextMeshProUGUI speed1xButtonLabel;
        [SerializeField] private TextMeshProUGUI speed2xButtonLabel;
        [SerializeField] private TextMeshProUGUI speed3xButtonLabel;

        [Header("Theme & Timing Configuration")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private float baseSecondsPerDayAt1x = 1.5f;
        [SerializeField] private TimeSpeedState currentSpeedState = TimeSpeedState.Speed1x;

        private int _day = 1;
        private int _month = 1;
        private int _year = 2000;
        private float _dayTimer;

        public int CurrentDay => _day;
        public int CurrentMonth => _month;
        public int CurrentYear => _year;
        public TimeSpeedState CurrentSpeedState => currentSpeedState;

        public event Action<int, int, int> OnDateChanged;
        public event Action<TimeSpeedState> OnSpeedChanged;

        private void Awake()
        {
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }

            WireSpeedButtons();
        }

        private void OnEnable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }
            RefreshCalendarDisplay();
            RefreshSpeedButtonVisuals();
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
            RefreshCalendarDisplay();
            RefreshSpeedButtonVisuals();
        }

        private void Update()
        {
            if (currentSpeedState == TimeSpeedState.Paused)
            {
                return;
            }

            float speedMultiplier = currentSpeedState switch
            {
                TimeSpeedState.Speed1x => 1f,
                TimeSpeedState.Speed2x => 2.2f,
                TimeSpeedState.Speed3x => 4.0f,
                _ => 0f
            };

            if (speedMultiplier <= 0f)
            {
                return;
            }

            float interval = Mathf.Max(0.1f, baseSecondsPerDayAt1x) / speedMultiplier;
            _dayTimer += Time.unscaledDeltaTime;

            while (_dayTimer >= interval)
            {
                _dayTimer -= interval;
                AdvanceOneDay();
            }
        }

        private void WireSpeedButtons()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveAllListeners();
                pauseButton.onClick.AddListener(() => SetSpeedState(TimeSpeedState.Paused));
            }

            if (speed1xButton != null)
            {
                speed1xButton.onClick.RemoveAllListeners();
                speed1xButton.onClick.AddListener(() => SetSpeedState(TimeSpeedState.Speed1x));
            }

            if (speed2xButton != null)
            {
                speed2xButton.onClick.RemoveAllListeners();
                speed2xButton.onClick.AddListener(() => SetSpeedState(TimeSpeedState.Speed2x));
            }

            if (speed3xButton != null)
            {
                speed3xButton.onClick.RemoveAllListeners();
                speed3xButton.onClick.AddListener(() => SetSpeedState(TimeSpeedState.Speed3x));
            }
        }

        /// <summary>
        /// Resets the calendar to 01 / Ene / 2000 (or a specified year) and sets the speed state.
        /// </summary>
        public void InitializeCalendar(int startDay = 1, int startMonth = 1, int startYear = 2000, TimeSpeedState initialSpeed = TimeSpeedState.Speed1x)
        {
            _year = Mathf.Clamp(startYear, 2000, 2030);
            _month = Mathf.Clamp(startMonth, 1, 12);
            int maxDays = GetDaysInMonth(_month, _year);
            _day = Mathf.Clamp(startDay, 1, maxDays);
            _dayTimer = 0f;

            RefreshCalendarDisplay();
            SetSpeedState(initialSpeed);
        }

        public void SetSpeedState(TimeSpeedState newState)
        {
            currentSpeedState = newState;
            RefreshSpeedButtonVisuals();
            OnSpeedChanged?.Invoke(currentSpeedState);
        }

        public void AdvanceOneDay()
        {
            _day++;
            int maxDays = GetDaysInMonth(_month, _year);
            if (_day > maxDays)
            {
                _day = 1;
                _month++;
                if (_month > 12)
                {
                    _month = 1;
                    _year++;
                }
            }

            RefreshCalendarDisplay();
            OnDateChanged?.Invoke(_day, _month, _year);
        }

        public void RefreshCalendarDisplay()
        {
            if (calendarDateText != null)
            {
                calendarDateText.text = FormatSpanishDate(_day, _month, _year);
            }
        }

        public static string FormatSpanishDate(int day, int month, int year)
        {
            int clampedMonth = Mathf.Clamp(month, 1, 12);
            string monthName = SpanishMonthNames[clampedMonth - 1];
            return $"{day:00} / {monthName} / {year:0000}";
        }

        private static int GetDaysInMonth(int month, int year)
        {
            int clampedMonth = Mathf.Clamp(month, 1, 12);
            if (clampedMonth == 2 && DateTime.IsLeapYear(Mathf.Clamp(year, 1, 9999)))
            {
                return 29;
            }
            return DaysInMonths[clampedMonth - 1];
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefreshSpeedButtonVisuals();
        }

        /// <summary>
        /// Highlights the selected time speed button with the 10% Tertiary accent color
        /// and styles inactive buttons with the 30% Secondary surface color and high-contrast text.
        /// </summary>
        public void RefreshSpeedButtonVisuals()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;

            Color activeBg = theme != null ? theme.tertiary10Accent : new Color32(245, 158, 11, 255);
            Color activeHover = theme != null ? theme.tertiary10Hover : new Color32(251, 191, 36, 255);
            Color activePressed = theme != null ? theme.tertiary10Pressed : new Color32(217, 119, 6, 255);
            Color activeText = theme != null ? theme.textOnTertiary10Primary : new Color32(13, 19, 33, 255);

            Color inactiveBg = theme != null ? theme.secondary30Panel : new Color32(29, 45, 68, 255);
            Color inactiveHover = theme != null ? theme.secondary30Hover : new Color32(50, 76, 112, 255);
            Color inactivePressed = theme != null ? theme.secondary30Pressed : new Color32(13, 19, 33, 255);
            Color inactiveText = theme != null ? theme.textOnSecondary30Primary : new Color32(248, 250, 252, 255);
            Color disabledCol = theme != null ? theme.secondary30Disabled : new Color32(20, 31, 48, 180);

            StyleSpeedButton(pauseButton, pauseButtonImage, pauseButtonLabel,
                currentSpeedState == TimeSpeedState.Paused,
                activeBg, activeHover, activePressed, activeText,
                inactiveBg, inactiveHover, inactivePressed, inactiveText, disabledCol);

            StyleSpeedButton(speed1xButton, speed1xButtonImage, speed1xButtonLabel,
                currentSpeedState == TimeSpeedState.Speed1x,
                activeBg, activeHover, activePressed, activeText,
                inactiveBg, inactiveHover, inactivePressed, inactiveText, disabledCol);

            StyleSpeedButton(speed2xButton, speed2xButtonImage, speed2xButtonLabel,
                currentSpeedState == TimeSpeedState.Speed2x,
                activeBg, activeHover, activePressed, activeText,
                inactiveBg, inactiveHover, inactivePressed, inactiveText, disabledCol);

            StyleSpeedButton(speed3xButton, speed3xButtonImage, speed3xButtonLabel,
                currentSpeedState == TimeSpeedState.Speed3x,
                activeBg, activeHover, activePressed, activeText,
                inactiveBg, inactiveHover, inactivePressed, inactiveText, disabledCol);
        }

        private static void StyleSpeedButton(
            Button button,
            Image image,
            TextMeshProUGUI label,
            bool isSelected,
            Color activeBg,
            Color activeHover,
            Color activePressed,
            Color activeText,
            Color inactiveBg,
            Color inactiveHover,
            Color inactivePressed,
            Color inactiveText,
            Color disabledCol)
        {
            if (image != null)
            {
                image.color = Color.white;
            }

            if (button != null)
            {
                ColorBlock cb = button.colors;
                cb.normalColor = isSelected ? activeBg : inactiveBg;
                cb.highlightedColor = isSelected ? activeHover : inactiveHover;
                cb.pressedColor = isSelected ? activePressed : inactivePressed;
                cb.selectedColor = isSelected ? activeBg : inactiveBg;
                cb.disabledColor = disabledCol;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.1f;
                button.colors = cb;
            }

            if (label != null)
            {
                label.color = isSelected ? activeText : inactiveText;
            }
        }
    }
}
