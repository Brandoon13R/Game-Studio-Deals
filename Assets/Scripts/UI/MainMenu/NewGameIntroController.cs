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
    /// <summary>
    /// Controls the Year 2000 New Game narrative intro screen:
    /// - Types text letter-by-letter using TextMeshPro maxVisibleCharacters.
    /// - Eliminates the bulky bottom input box: {PROPIETARIO} and {EMPRESA} are edited directly inline
    ///   inside the narrative text by clicking on the highlighted word, typing over it, and clicking
    ///   anywhere else on the screen (or pressing Enter) to confirm and advance the story.
    /// - Features a polished, theme-aware Part 3 studio charter summary and clear CTA hierarchy.
    /// </summary>
    public class NewGameIntroController : MonoBehaviour
    {
        public enum IntroPhase
        {
            Inactive,
            Part1_TypingEra2000,
            Part1_FadingOut,
            Part2_TypingBeforeOwner,
            Part2_WaitingForOwnerInput,
            Part2_TypingBeforeCompany,
            Part2_WaitingForCompanyInput,
            Part2_FadingOut,
            Part3_TypingFinalChallenge,
            Part3_ReadyToLaunch
        }

        private const string Part1Text = "Año 2000. El inicio de una nueva era.";

        private const string Part2SegmentA =
            "Los gráficos en 3D dominan el mercado y la guerra entre consolas apenas comienza. Cansado de ser solo un espectador, ";

        private const string Part2SegmentB =
            " decide apostarlo todo para fundar ";

        private const string Part3Text =
            "Comienzas desde abajo, en una oficina modesta y con recursos limitados. Cada línea de código, cada campaña de marketing y cada contrato de exclusividad que negocies definirá si tu estudio queda en el olvido o se convierte en una leyenda de los videojuegos.";

        private const string ActiveSlotLinkId = "active_inline_slot";
        private const int MaxNameLength = 26;

        [Header("Narrative Text & Fade Group")]
        [SerializeField] private CanvasGroup narrativeTextCanvasGroup;
        [SerializeField] private TextMeshProUGUI narrativeStageLabel;
        [SerializeField] private TextMeshProUGUI narrativeBodyText;
        [SerializeField] private TextMeshProUGUI progressIndicatorText;

        [Header("Legacy Input Prompt (Kept serialized for scene compatibility, hidden at runtime)")]
        [SerializeField] private GameObject inputPromptContainer;
        [SerializeField] private CanvasGroup inputPromptCanvasGroup;
        [SerializeField] private TextMeshProUGUI inputPromptTitleText;
        [SerializeField] private TextMeshProUGUI inputPromptHintText;
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private TextMeshProUGUI inputPlaceholderText;
        [SerializeField] private UnityEngine.UI.Button confirmInputButton;
        [SerializeField] private TextMeshProUGUI confirmInputButtonLabel;

        [Header("Final Launch Controls (Shown after Part 3)")]
        [SerializeField] private GameObject finalActionsContainer;
        [SerializeField] private CanvasGroup finalActionsCanvasGroup;
        [SerializeField] private TextMeshProUGUI founderSummaryText;
        [SerializeField] private UnityEngine.UI.Button launchStudioButton;
        [SerializeField] private UnityEngine.UI.Button cancelToMenuButton;

        [Header("Typewriter & Fade Settings")]
        [SerializeField] private float charactersPerSecond = 40f;
        [SerializeField] private float punctuationPauseSeconds = 0.14f;
        [SerializeField] private float holdBeforeFadeOutSeconds = 1.25f;
        [SerializeField] private float fadeDurationSeconds = 0.42f;
        [SerializeField] private string targetGameplaySceneName = "StudioSetupScene";

        [Header("System References")]
        [SerializeField] private MainMenuController mainMenuController;
        [SerializeField] private MenuThemeController menuThemeController;

        private IntroPhase _currentPhase = IntroPhase.Inactive;
        private Coroutine _narrativeCoroutine;
        private string _ownerName = "";
        private string _companyName = "";
        private EspecialidadCEO _selectedEspecialidadCEO = EspecialidadCEO.Programador;
        private bool _inputSubmittedFlag;

        // Estado de edición inline sobre PROPIETARIO / EMPRESA
        private bool _isEditingInline;
        private bool _isHoveringInlineSlot;
        private string _inlineTypedText = "";
        private float _caretBlinkTimer;
        private bool _caretVisible = true;
        private float _inlineNudgeTimer;
        private bool _suppressClickUntilRelease;

        // Referencias procedurales estilizadas (construidas una vez sobre el panel existente)
        private bool _uiMejoradaConstruida;
        private RectTransform _narrativeBoxRect;
        private TMP_InputField _hiddenInlineInput;
        private UnityEngine.UI.Image _inlineSlotHighlightBg;
        private UnityEngine.UI.Image _inlineSlotUnderline;
        private RectTransform _inlineSlotHighlightRect;
        private TextMeshProUGUI _inlineHintText;
        private CanvasGroup _inlineHintCg;
        private readonly UnityEngine.UI.Image[] _stepProgressSegments = new UnityEngine.UI.Image[3];

        // Selector de Especialidad del CEO (5 habilidades en Parte 3)
        private TextMeshProUGUI _ceoSpecialtyHeaderText;
        private readonly UnityEngine.UI.Button[] _ceoRoleBtns = new UnityEngine.UI.Button[5];
        private readonly UnityEngine.UI.Image[] _ceoRoleBgs = new UnityEngine.UI.Image[5];
        private readonly UnityEngine.UI.Image[] _ceoRoleStrips = new UnityEngine.UI.Image[5];
        private readonly TextMeshProUGUI[] _ceoRoleTitles = new TextMeshProUGUI[5];
        private readonly TextMeshProUGUI[] _ceoRoleBonuses = new TextMeshProUGUI[5];
        private readonly EspecialidadCEO[] _ceoRoleValues =
        {
            EspecialidadCEO.Programador,
            EspecialidadCEO.Disenador,
            EspecialidadCEO.Tester,
            EspecialidadCEO.Investigador,
            EspecialidadCEO.Magnate
        };

        // Parte 3 mejorada (Selector CEO + Dossier 3 columnas + CTAs con jerarquía clara)
        private GameObject _part3PolishedRoot;
        private UnityEngine.UI.Image _part3DividerImage;
        private readonly UnityEngine.UI.Image[] _dossierCardBgs = new UnityEngine.UI.Image[3];
        private readonly UnityEngine.UI.Image[] _dossierCardStrips = new UnityEngine.UI.Image[3];
        private readonly TextMeshProUGUI[] _dossierLabels = new TextMeshProUGUI[3];
        private readonly TextMeshProUGUI[] _dossierValues = new TextMeshProUGUI[3];
        private TextMeshProUGUI _dossierCapitalSubtext;

        private UnityEngine.UI.Button _btnPolishedBack;
        private UnityEngine.UI.Image _bgPolishedBack;
        private TextMeshProUGUI _txtPolishedBack;

        private UnityEngine.UI.Button _btnPolishedLaunch;
        private UnityEngine.UI.Image _bgPolishedLaunch;
        private TextMeshProUGUI _txtPolishedLaunchTitle;
        private TextMeshProUGUI _txtPolishedLaunchSubtitle;
        private TextMeshProUGUI _txtPolishedLaunchArrow;

        private Canvas _rootCanvas;
        private TMP_FontAsset _uiFont;

        public IntroPhase CurrentPhase => _currentPhase;
        public string OwnerName => _ownerName;
        public string CompanyName => _companyName;
        public bool IsEditingInline => _isEditingInline;

        private void Awake()
        {
            WireControls();
            EnsurePolishedUI();
        }

        private void OnEnable()
        {
            if (menuThemeController == null)
            {
                menuThemeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (menuThemeController != null)
            {
                menuThemeController.OnThemeApplied -= HandleThemeApplied;
                menuThemeController.OnThemeApplied += HandleThemeApplied;
            }
            EnsurePolishedUI();
            ApplyPolishedTheme();
        }

        private void OnDisable()
        {
            if (menuThemeController != null)
            {
                menuThemeController.OnThemeApplied -= HandleThemeApplied;
            }
            DeactivateInlineEditing();
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            ApplyPolishedTheme();
            if (IsWaitingForInlineInput())
            {
                RefreshInlineNarrativeMarkup();
            }
        }

        private void WireControls()
        {
            if (confirmInputButton != null)
            {
                confirmInputButton.onClick.RemoveAllListeners();
                confirmInputButton.onClick.AddListener(SubmitCurrentInput);
            }

            if (nameInputField != null)
            {
                nameInputField.onSubmit.RemoveAllListeners();
                nameInputField.onSubmit.AddListener(_ => SubmitCurrentInput());
            }

            if (launchStudioButton != null)
            {
                launchStudioButton.onClick.RemoveAllListeners();
                launchStudioButton.onClick.AddListener(CompleteIntroAndLaunchStudio);
            }

            if (cancelToMenuButton != null)
            {
                cancelToMenuButton.onClick.RemoveAllListeners();
                cancelToMenuButton.onClick.AddListener(ReturnToPlayOptions);
            }
        }

        // =====================================================================
        // BUCLE INTERACTIVO: HOVER, CLIC EN PALABRA INLINE Y CLIC FUERA PARA AVANZAR
        // =====================================================================

        private void Update()
        {
            if (!IsWaitingForInlineInput())
            {
                if (_inlineSlotHighlightBg != null && _inlineSlotHighlightBg.gameObject.activeSelf)
                {
                    _inlineSlotHighlightBg.gameObject.SetActive(false);
                }
                return;
            }

            // Parpadeo suave del cursor mientras el usuario escribe inline
            if (_isEditingInline)
            {
                _caretBlinkTimer += Time.unscaledDeltaTime;
                if (_caretBlinkTimer >= 0.48f)
                {
                    _caretBlinkTimer = 0f;
                    _caretVisible = !_caretVisible;
                    RefreshInlineNarrativeMarkup();
                }

                // Sincronizar en caso de que el campo oculto pierda foco por tecla Tab/Enter
                if (_hiddenInlineInput != null && _hiddenInlineInput.text != _inlineTypedText)
                {
                    _inlineTypedText = SanitizeTypedText(_hiddenInlineInput.text);
                    RefreshInlineNarrativeMarkup();
                }
            }

            // Temporizador del aviso suave si intentaron avanzar sin escribir nada
            if (_inlineNudgeTimer > 0f)
            {
                _inlineNudgeTimer = Mathf.Max(0f, _inlineNudgeTimer - Time.unscaledDeltaTime);
            }

            Vector2 pointerPos = GetPointerScreenPosition();
            bool overSlot = IsPointerOverActiveInlineSlot(pointerPos);
            if (overSlot != _isHoveringInlineSlot)
            {
                _isHoveringInlineSlot = overSlot;
                RefreshInlineNarrativeMarkup();
                UpdateInlineHighlightVisuals();
            }

            // Mantener el marco interactivo perfectamente alineado a los glifos actuales
            UpdateInlineHighlightRect();

            // Tecla Enter confirma el campo inline si el usuario ya escribió
            if (_isEditingInline && WasSubmitKeyPressedThisFrame())
            {
                TryConfirmInlineOrNudge();
                return;
            }

            // Manejo de clic izquierdo
            if (WasPrimaryPointerPressedThisFrame())
            {
                if (_suppressClickUntilRelease) return;

                if (overSlot)
                {
                    // El usuario dirigió el cursor a PROPIETARIO o EMPRESA y dio clic -> activar escritura directa
                    if (!_isEditingInline)
                    {
                        ActivateInlineEditing();
                    }
                    else if (_hiddenInlineInput != null)
                    {
                        _hiddenInlineInput.ActivateInputField();
                        _hiddenInlineInput.MoveTextEnd(false);
                    }
                }
                else
                {
                    // El usuario dio clic en otra parte de la pantalla
                    if (_isEditingInline)
                    {
                        // Si ya escribió un nombre, confirmar y seguir avanzando la narrativa automáticamente
                        TryConfirmInlineOrNudge();
                    }
                    else if (!string.IsNullOrWhiteSpace(_inlineTypedText))
                    {
                        TryConfirmInlineOrNudge();
                    }
                    else
                    {
                        // Todavía no ha hecho clic sobre la palabra: pulsar el resaltado para guiar su atención
                        TriggerInlineNudge();
                    }
                }
            }
            else if (!IsPrimaryPointerHeld())
            {
                _suppressClickUntilRelease = false;
            }
        }

        private bool IsWaitingForInlineInput()
        {
            if (_inputSubmittedFlag) return false;
            return _currentPhase == IntroPhase.Part2_WaitingForOwnerInput ||
                   _currentPhase == IntroPhase.Part2_WaitingForCompanyInput;
        }

        private void ActivateInlineEditing()
        {
            EnsurePolishedUI();
            _isEditingInline = true;
            _caretBlinkTimer = 0f;
            _caretVisible = true;
            _inlineNudgeTimer = 0f;

            if (_hiddenInlineInput != null)
            {
                _hiddenInlineInput.gameObject.SetActive(true);
                _hiddenInlineInput.SetTextWithoutNotify(_inlineTypedText);
                _hiddenInlineInput.Select();
                _hiddenInlineInput.ActivateInputField();
                _hiddenInlineInput.MoveTextEnd(false);
            }

            string etiqueta = _currentPhase == IntroPhase.Part2_WaitingForOwnerInput ? "tu nombre" : "el nombre de tu estudio";
            SetInlineHint($"Escribiendo {etiqueta}... Haz clic en cualquier parte de la pantalla (o pulsa Enter) para continuar.");
            RefreshInlineNarrativeMarkup();
            UpdateInlineHighlightVisuals();
        }

        private void DeactivateInlineEditing()
        {
            _isEditingInline = false;
            _isHoveringInlineSlot = false;
            if (_hiddenInlineInput != null)
            {
                _hiddenInlineInput.DeactivateInputField();
                _hiddenInlineInput.gameObject.SetActive(false);
            }
            if (_inlineSlotHighlightBg != null)
            {
                _inlineSlotHighlightBg.gameObject.SetActive(false);
            }
        }

        private void TryConfirmInlineOrNudge()
        {
            string raw = _hiddenInlineInput != null ? _hiddenInlineInput.text : _inlineTypedText;
            string cleaned = SanitizeTypedText(raw).Trim();

            if (string.IsNullOrEmpty(cleaned))
            {
                TriggerInlineNudge();
                if (_isEditingInline && _hiddenInlineInput != null)
                {
                    _hiddenInlineInput.Select();
                    _hiddenInlineInput.ActivateInputField();
                }
                return;
            }

            _inlineTypedText = cleaned;
            ConfirmInlineValue(cleaned);
        }

        private void ConfirmInlineValue(string cleaned)
        {
            DeactivateInlineEditing();

            if (_currentPhase == IntroPhase.Part2_WaitingForOwnerInput)
            {
                _ownerName = cleaned;
                _inputSubmittedFlag = true;
            }
            else if (_currentPhase == IntroPhase.Part2_WaitingForCompanyInput)
            {
                _companyName = cleaned;
                _inputSubmittedFlag = true;
            }
        }

        private void TriggerInlineNudge()
        {
            _inlineNudgeTimer = 1.6f;
            string palabra = _currentPhase == IntroPhase.Part2_WaitingForOwnerInput ? "PROPIETARIO" : "EMPRESA";
            if (_isEditingInline)
            {
                SetInlineHint($"Escribe un nombre para {palabra} antes de hacer clic fuera para continuar.");
            }
            else
            {
                SetInlineHint($"Haz clic directamente sobre {palabra} en el texto para escribir tu nombre.");
            }
            UpdateInlineHighlightVisuals();
        }

        private void HandleHiddenInputValueChanged(string newText)
        {
            if (!_isEditingInline || !IsWaitingForInlineInput()) return;

            string sanitized = SanitizeTypedText(newText);
            if (sanitized != newText && _hiddenInlineInput != null)
            {
                _hiddenInlineInput.SetTextWithoutNotify(sanitized);
            }

            _inlineTypedText = sanitized;
            _caretBlinkTimer = 0f;
            _caretVisible = true;
            RefreshInlineNarrativeMarkup();
        }

        private void HandleHiddenInputSubmit(string submittedText)
        {
            if (!_isEditingInline || !IsWaitingForInlineInput()) return;
            _inlineTypedText = SanitizeTypedText(submittedText);
            TryConfirmInlineOrNudge();
        }

        private static string SanitizeTypedText(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            // Evitar etiquetas rich-text accidentales o saltos de línea que rompan el párrafo
            string clean = raw.Replace("<", "").Replace(">", "").Replace("\n", "").Replace("\r", "");
            if (clean.Length > MaxNameLength) clean = clean.Substring(0, MaxNameLength);
            return clean;
        }

        private void RefreshInlineNarrativeMarkup()
        {
            if (narrativeBodyText == null || !IsWaitingForInlineInput()) return;

            string accentHex = GetActiveAccentHex();
            string activeHex = GetActiveHighlightAccentHex();
            string slotColor = (_isEditingInline || _isHoveringInlineSlot) ? activeHex : accentHex;

            string placeholderWord = _currentPhase == IntroPhase.Part2_WaitingForOwnerInput
                ? "PROPIETARIO"
                : "EMPRESA";

            string slotDisplay;
            if (_isEditingInline)
            {
                string caret = _caretVisible ? "|" : " ";
                if (string.IsNullOrEmpty(_inlineTypedText))
                {
                    slotDisplay = $"<link=\"{ActiveSlotLinkId}\"><color=#{slotColor}><u><b>  {caret}  </b></u></color></link>";
                }
                else
                {
                    slotDisplay = $"<link=\"{ActiveSlotLinkId}\"><color=#{slotColor}><u><b>{_inlineTypedText}{caret}</b></u></color></link>";
                }
            }
            else
            {
                string shown = string.IsNullOrWhiteSpace(_inlineTypedText) ? placeholderWord : _inlineTypedText;
                slotDisplay = $"<link=\"{ActiveSlotLinkId}\"><color=#{slotColor}><u><b> {shown} </b></u></color></link>";
            }

            if (_currentPhase == IntroPhase.Part2_WaitingForOwnerInput)
            {
                narrativeBodyText.text = $"{Part2SegmentA}{slotDisplay}";
            }
            else
            {
                narrativeBodyText.text = $"{Part2SegmentA}<color=#{accentHex}><b>{_ownerName}</b></color>{Part2SegmentB}{slotDisplay}";
            }

            narrativeBodyText.maxVisibleCharacters = 99999;
            narrativeBodyText.ForceMeshUpdate();
            UpdateInlineHighlightRect();
            UpdateInlineHighlightVisuals();
        }

        private bool IsPointerOverActiveInlineSlot(Vector2 screenPos)
        {
            if (narrativeBodyText == null) return false;

            Camera cam = GetCanvasEventCamera();

            // 1. Verificar intersección directa con el <link> de TMP
            int linkIdx = TMP_TextUtilities.FindIntersectingLink(narrativeBodyText, screenPos, cam);
            if (linkIdx >= 0 && narrativeBodyText.textInfo != null && linkIdx < narrativeBodyText.textInfo.linkCount)
            {
                if (narrativeBodyText.textInfo.linkInfo[linkIdx].GetLinkID() == ActiveSlotLinkId)
                {
                    return true;
                }
            }

            // 2. Respaldo generoso usando el rectángulo de la píldora resaltada (mejor ergonomía de clic)
            if (_inlineSlotHighlightRect != null && _inlineSlotHighlightRect.gameObject.activeInHierarchy)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(_inlineSlotHighlightRect, screenPos, cam))
                {
                    return true;
                }
            }

            return false;
        }

        private void UpdateInlineHighlightRect()
        {
            if (_inlineSlotHighlightRect == null || narrativeBodyText == null || !IsWaitingForInlineInput())
            {
                if (_inlineSlotHighlightBg != null) _inlineSlotHighlightBg.gameObject.SetActive(false);
                return;
            }

            TMP_TextInfo ti = narrativeBodyText.textInfo;
            if (ti == null || ti.linkCount <= 0)
            {
                _inlineSlotHighlightBg.gameObject.SetActive(false);
                return;
            }

            int targetLink = -1;
            for (int i = 0; i < ti.linkCount; i++)
            {
                if (ti.linkInfo[i].GetLinkID() == ActiveSlotLinkId)
                {
                    targetLink = i;
                    break;
                }
            }

            if (targetLink < 0)
            {
                _inlineSlotHighlightBg.gameObject.SetActive(false);
                return;
            }

            TMP_LinkInfo link = ti.linkInfo[targetLink];
            int firstIdx = link.linkTextfirstCharacterIndex;
            int lastIdx = firstIdx + link.linkTextLength - 1;
            if (firstIdx < 0 || lastIdx >= ti.characterCount)
            {
                _inlineSlotHighlightBg.gameObject.SetActive(false);
                return;
            }

            bool foundBounds = false;
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;
            int firstLine = -1;

            for (int c = firstIdx; c <= lastIdx; c++)
            {
                TMP_CharacterInfo ch = ti.characterInfo[c];
                if (firstLine < 0) firstLine = ch.lineNumber;
                // Limitar el resaltado a la línea principal del slot para evitar rectángulos gigantes al hacer salto de línea
                if (ch.lineNumber != firstLine) continue;

                float x0 = Mathf.Min(ch.bottomLeft.x, ch.topLeft.x);
                float x1 = Mathf.Max(ch.bottomRight.x, ch.topRight.x);
                float y0 = Mathf.Min(ch.descender, ch.bottomLeft.y);
                float y1 = Mathf.Max(ch.ascender, ch.topLeft.y);

                if (x1 <= x0 && !ch.isVisible)
                {
                    x0 = ch.origin;
                    x1 = ch.xAdvance;
                }

                if (x1 > x0)
                {
                    minX = Mathf.Min(minX, x0);
                    maxX = Mathf.Max(maxX, x1);
                    minY = Mathf.Min(minY, y0);
                    maxY = Mathf.Max(maxY, y1);
                    foundBounds = true;
                }
            }

            if (!foundBounds)
            {
                _inlineSlotHighlightBg.gameObject.SetActive(false);
                return;
            }

            const float padX = 10f;
            const float padY = 5f;
            float width = Mathf.Max(92f, (maxX - minX) + padX * 2f);
            float height = Mathf.Max(34f, (maxY - minY) + padY * 2f);
            Vector2 centerLocal = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);

            // Convertir del espacio local de narrativeBodyText al padre de _inlineSlotHighlightRect
            Vector3 worldCenter = narrativeBodyText.rectTransform.TransformPoint(new Vector3(centerLocal.x, centerLocal.y, 0f));
            RectTransform parentRt = _inlineSlotHighlightRect.parent as RectTransform;
            if (parentRt != null)
            {
                Vector3 localInParent = parentRt.InverseTransformPoint(worldCenter);
                _inlineSlotHighlightRect.anchoredPosition = new Vector2(localInParent.x, localInParent.y);
                _inlineSlotHighlightRect.sizeDelta = new Vector2(width, height);
                _inlineSlotHighlightBg.gameObject.SetActive(true);
            }
        }

        private void UpdateInlineHighlightVisuals()
        {
            if (_inlineSlotHighlightBg == null) return;

            Color accent = GetActiveAccentColor();
            bool pulse = _inlineNudgeTimer > 0f;
            float pulseBoost = pulse ? (0.12f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 10f))) : 0f;

            if (_isEditingInline)
            {
                _inlineSlotHighlightBg.color = new Color(accent.r, accent.g, accent.b, 0.20f + pulseBoost);
                if (_inlineSlotUnderline != null) _inlineSlotUnderline.color = new Color(accent.r, accent.g, accent.b, 0.95f);
            }
            else if (_isHoveringInlineSlot)
            {
                _inlineSlotHighlightBg.color = new Color(accent.r, accent.g, accent.b, 0.15f + pulseBoost);
                if (_inlineSlotUnderline != null) _inlineSlotUnderline.color = new Color(accent.r, accent.g, accent.b, 0.80f);
            }
            else
            {
                _inlineSlotHighlightBg.color = new Color(accent.r, accent.g, accent.b, 0.08f + pulseBoost);
                if (_inlineSlotUnderline != null) _inlineSlotUnderline.color = new Color(accent.r, accent.g, accent.b, 0.52f + pulseBoost);
            }
        }

        // =====================================================================
        // SECUENCIA NARRATIVA DE 3 PARTES
        // =====================================================================

        /// <summary>
        /// Starts or restarts the 3-part Year 2000 narrative sequence from the beginning.
        /// </summary>
        public void BeginNarrativeSequence()
        {
            EnsurePolishedUI();
            ApplyPolishedTheme();

            if (_narrativeCoroutine != null)
            {
                StopCoroutine(_narrativeCoroutine);
                _narrativeCoroutine = null;
            }

            DeactivateInlineEditing();
            _ownerName = "";
            _companyName = "";
            _inlineTypedText = "";
            _inputSubmittedFlag = false;
            _suppressClickUntilRelease = true;

            SetLegacyInputPromptHidden();
            SetFinalActionsVisible(false);
            SetNarrativeBoxExpanded(true);
            SetInlineHint("");

            if (narrativeTextCanvasGroup != null)
            {
                narrativeTextCanvasGroup.alpha = 1f;
            }

            _narrativeCoroutine = StartCoroutine(RunNarrativeSequenceCoroutine());
        }

        public void StopNarrativeSequence()
        {
            if (_narrativeCoroutine != null)
            {
                StopCoroutine(_narrativeCoroutine);
                _narrativeCoroutine = null;
            }
            DeactivateInlineEditing();
            _currentPhase = IntroPhase.Inactive;
        }

        /// <summary>
        /// Submits the current inline (or legacy) input for {PROPIETARIO} or {EMPRESA}.
        /// </summary>
        public void SubmitCurrentInput()
        {
            if (!IsWaitingForInlineInput()) return;

            string raw = _hiddenInlineInput != null && !string.IsNullOrWhiteSpace(_hiddenInlineInput.text)
                ? _hiddenInlineInput.text
                : (!string.IsNullOrWhiteSpace(_inlineTypedText) ? _inlineTypedText : (nameInputField != null ? nameInputField.text : ""));

            string cleaned = SanitizeTypedText(raw).Trim();
            if (string.IsNullOrEmpty(cleaned))
            {
                cleaned = _currentPhase == IntroPhase.Part2_WaitingForOwnerInput ? "Alex Mercer" : "NovaByte Studios";
            }

            ConfirmInlineValue(cleaned);
        }

        /// <summary>
        /// Programmatic helper to fill the inline slot and submit immediately (useful for testing/verification).
        /// </summary>
        public void SubmitInputWithValue(string value)
        {
            _inlineTypedText = SanitizeTypedText(value);
            if (_hiddenInlineInput != null) _hiddenInlineInput.SetTextWithoutNotify(_inlineTypedText);
            if (nameInputField != null) nameInputField.text = _inlineTypedText;
            SubmitCurrentInput();
        }

        /// <summary>
        /// Immediately displays a specific phase state for visual inspection or fast-forward.
        /// </summary>
        public void JumpToPhaseForPreview(IntroPhase phase, string sampleOwner = "Alex Mercer", string sampleCompany = "NovaByte Studios")
        {
            EnsurePolishedUI();
            ApplyPolishedTheme();

            if (_narrativeCoroutine != null)
            {
                StopCoroutine(_narrativeCoroutine);
                _narrativeCoroutine = null;
            }

            DeactivateInlineEditing();
            _ownerName = sampleOwner;
            _companyName = sampleCompany;
            _inlineTypedText = "";
            _currentPhase = phase;
            SetLegacyInputPromptHidden();

            if (narrativeTextCanvasGroup != null)
            {
                narrativeTextCanvasGroup.alpha = 1f;
            }

            switch (phase)
            {
                case IntroPhase.Part1_TypingEra2000:
                    SetStageHeader("PRÓLOGO  •  PARTE 1 DE 3", 1);
                    SetNarrativeBoxExpanded(true);
                    narrativeBodyText.text = $"<size=42><b>{Part1Text}</b></size>";
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    SetInlineHint("");
                    SetFinalActionsVisible(false);
                    break;

                case IntroPhase.Part2_WaitingForOwnerInput:
                    SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", 2);
                    SetNarrativeBoxExpanded(true);
                    SetFinalActionsVisible(false);
                    SetInlineHint("Haz clic sobre PROPIETARIO en el texto para escribir tu nombre.");
                    RefreshInlineNarrativeMarkup();
                    break;

                case IntroPhase.Part2_WaitingForCompanyInput:
                    SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", 2);
                    SetNarrativeBoxExpanded(true);
                    SetFinalActionsVisible(false);
                    SetInlineHint("Haz clic sobre EMPRESA en el texto para nombrar tu estudio.");
                    RefreshInlineNarrativeMarkup();
                    break;

                case IntroPhase.Part3_ReadyToLaunch:
                    SetStageHeader("COMIENZA LA LEYENDA  •  PARTE 3 DE 3", 3);
                    SetNarrativeBoxExpanded(false);
                    narrativeBodyText.text = Part3Text;
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    SetInlineHint("");
                    PopulatePart3Dossier();
                    SetFinalActionsVisible(true);
                    break;
            }
        }

        private IEnumerator RunNarrativeSequenceCoroutine()
        {
            // =================================================================
            // PARTE 1: "Año 2000. El inicio de una nueva era."
            // =================================================================
            _currentPhase = IntroPhase.Part1_TypingEra2000;
            SetStageHeader("PRÓLOGO  •  PARTE 1 DE 3", 1);
            SetLegacyInputPromptHidden();
            SetFinalActionsVisible(false);
            SetNarrativeBoxExpanded(true);
            SetInlineHint("");

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.55f);
            yield return TypewriteTextCoroutine($"<size=42><b>{Part1Text}</b></size>", Part1Text.Length);
            yield return new WaitForSecondsRealtime(holdBeforeFadeOutSeconds);

            // Difuminar Parte 1 para dar entrada a la Parte 2
            _currentPhase = IntroPhase.Part1_FadingOut;
            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 1f, 0f, fadeDurationSeconds);

            // =================================================================
            // PARTE 2A: "...Cansado de ser solo un espectador, [PROPIETARIO]"
            // =================================================================
            _currentPhase = IntroPhase.Part2_TypingBeforeOwner;
            SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", 2);
            string accentHex = GetActiveAccentHex();

            narrativeBodyText.text = $"{Part2SegmentA}<link=\"{ActiveSlotLinkId}\"><color=#{accentHex}><u><b> PROPIETARIO </b></u></color></link>";
            narrativeBodyText.maxVisibleCharacters = 0;

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.65f);
            yield return RevealCharactersCoroutine(0, Part2SegmentA.Length);

            // Revelar el slot interactivo inline "PROPIETARIO" (sin panel de input inferior)
            _currentPhase = IntroPhase.Part2_WaitingForOwnerInput;
            _inlineTypedText = "";
            _inputSubmittedFlag = false;
            _suppressClickUntilRelease = IsPrimaryPointerHeld();

            RefreshInlineNarrativeMarkup();
            SetInlineHint("Haz clic sobre PROPIETARIO en el texto para escribir tu nombre.");

            while (!_inputSubmittedFlag)
            {
                yield return null;
            }

            DeactivateInlineEditing();
            SetInlineHint("");

            // =================================================================
            // PARTE 2B: "{PROPIETARIO} decide apostarlo todo para fundar [EMPRESA]"
            // =================================================================
            _currentPhase = IntroPhase.Part2_TypingBeforeCompany;
            accentHex = GetActiveAccentHex();

            string prefixWithOwner = $"{Part2SegmentA}<color=#{accentHex}><b>{_ownerName}</b></color>";
            int visibleBeforeSegmentB = Part2SegmentA.Length + _ownerName.Length;
            int visibleAfterSegmentB = visibleBeforeSegmentB + Part2SegmentB.Length;

            narrativeBodyText.text = $"{prefixWithOwner}{Part2SegmentB}<link=\"{ActiveSlotLinkId}\"><color=#{accentHex}><u><b> EMPRESA </b></u></color></link>";
            narrativeBodyText.maxVisibleCharacters = visibleBeforeSegmentB;

            yield return RevealCharactersCoroutine(visibleBeforeSegmentB, visibleAfterSegmentB);

            // Revelar el slot interactivo inline "EMPRESA"
            _currentPhase = IntroPhase.Part2_WaitingForCompanyInput;
            _inlineTypedText = "";
            _inputSubmittedFlag = false;
            _suppressClickUntilRelease = IsPrimaryPointerHeld();

            RefreshInlineNarrativeMarkup();
            SetInlineHint("Haz clic sobre EMPRESA en el texto para nombrar tu estudio.");

            while (!_inputSubmittedFlag)
            {
                yield return null;
            }

            DeactivateInlineEditing();
            SetInlineHint("");

            // Mostrar la oración completa de Parte 2 ya personalizada
            accentHex = GetActiveAccentHex();
            narrativeBodyText.text =
                $"{Part2SegmentA}<color=#{accentHex}><b>{_ownerName}</b></color>{Part2SegmentB}<color=#{accentHex}><b>{_companyName}</b></color>.";
            narrativeBodyText.maxVisibleCharacters = 99999;

            yield return new WaitForSecondsRealtime(holdBeforeFadeOutSeconds);

            // Difuminar Parte 2 para dar entrada a la Parte 3
            _currentPhase = IntroPhase.Part2_FadingOut;
            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 1f, 0f, fadeDurationSeconds);

            // =================================================================
            // PARTE 3: "Comienzas desde abajo..." + Dossier estilizado y CTAs
            // =================================================================
            _currentPhase = IntroPhase.Part3_TypingFinalChallenge;
            SetStageHeader("COMIENZA LA LEYENDA  •  PARTE 3 DE 3", 3);
            SetNarrativeBoxExpanded(false);

            narrativeBodyText.text = Part3Text;
            narrativeBodyText.maxVisibleCharacters = 0;

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.65f);
            yield return RevealCharactersCoroutine(0, Part3Text.Length);

            // Mostrar Dossier de Fundación y botones estilizados
            _currentPhase = IntroPhase.Part3_ReadyToLaunch;
            PopulatePart3Dossier();
            SetFinalActionsVisible(true);
            yield return FadeCanvasGroupCoroutine(finalActionsCanvasGroup, 0f, 1f, 0.35f);

            _narrativeCoroutine = null;
        }

        private IEnumerator TypewriteTextCoroutine(string richText, int plainCharacterCount)
        {
            if (narrativeBodyText == null) yield break;
            narrativeBodyText.text = richText;
            narrativeBodyText.maxVisibleCharacters = 0;
            yield return RevealCharactersCoroutine(0, plainCharacterCount);
        }

        private IEnumerator RevealCharactersCoroutine(int startIndex, int endIndex)
        {
            if (narrativeBodyText == null) yield break;

            narrativeBodyText.ForceMeshUpdate();
            int totalParsed = narrativeBodyText.textInfo != null ? narrativeBodyText.textInfo.characterCount : endIndex;
            int targetCount = Mathf.Min(endIndex, totalParsed);

            float charDelay = 1f / Mathf.Max(5f, charactersPerSecond);

            for (int c = startIndex + 1; c <= targetCount; c++)
            {
                narrativeBodyText.maxVisibleCharacters = c;

                char currentChar = ' ';
                if (narrativeBodyText.textInfo != null && c - 1 < narrativeBodyText.textInfo.characterCount && c - 1 >= 0)
                {
                    currentChar = narrativeBodyText.textInfo.characterInfo[c - 1].character;
                }

                if (currentChar == '.' || currentChar == ',')
                {
                    yield return new WaitForSecondsRealtime(punctuationPauseSeconds);
                }
                else
                {
                    yield return new WaitForSecondsRealtime(charDelay);
                }
            }

            narrativeBodyText.maxVisibleCharacters = targetCount;
        }

        private static IEnumerator FadeCanvasGroupCoroutine(CanvasGroup cg, float from, float to, float duration)
        {
            if (cg == null) yield break;

            if (duration <= 0.001f)
            {
                cg.alpha = to;
                yield break;
            }

            float elapsed = 0f;
            cg.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }
            cg.alpha = to;
        }

        // =====================================================================
        // CONSTRUCCIÓN DE MEJORAS VISUALES (INLINE + BARRA PROGRESO + PARTE 3)
        // =====================================================================

        private void EnsurePolishedUI()
        {
            if (_uiMejoradaConstruida) return;

            if (narrativeBodyText != null)
            {
                _uiFont = narrativeBodyText.font;
                _rootCanvas = narrativeBodyText.GetComponentInParent<Canvas>();
                if (_rootCanvas != null) _rootCanvas = _rootCanvas.rootCanvas;
            }

            // 1. Mantener permanentemente oculto el panel antiguo de inserción de nombre
            SetLegacyInputPromptHidden();

            // 2. Localizar el contenedor narrativo EXTERIOR (padre de narrativeTextCanvasGroup)
            //    y crear highlight inline + campo oculto + micro-hint
            if (narrativeBodyText != null)
            {
                if (narrativeTextCanvasGroup != null && narrativeTextCanvasGroup.transform.parent != null)
                {
                    _narrativeBoxRect = narrativeTextCanvasGroup.transform.parent as RectTransform;
                }
                else
                {
                    _narrativeBoxRect = narrativeBodyText.rectTransform.parent as RectTransform;
                }

                // Suavizar outline del contenedor narrativo para quitar aspecto de cajas recargadas
                if (_narrativeBoxRect != null)
                {
                    UnityEngine.UI.Outline boxOutline = _narrativeBoxRect.GetComponent<UnityEngine.UI.Outline>();
                    if (boxOutline != null) boxOutline.enabled = false;
                }

                Transform textParent = narrativeBodyText.transform.parent;
                if (textParent != null)
                {
                    // Píldora sutil de resaltado + subrayado inferior detrás del texto interactivo (SIN Outline sobre alpha)
                    GameObject hlObj = new GameObject("InlineSlotHighlight", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                    hlObj.transform.SetParent(textParent, false);
                    hlObj.transform.SetSiblingIndex(narrativeBodyText.transform.GetSiblingIndex());
                    _inlineSlotHighlightRect = hlObj.GetComponent<RectTransform>();
                    _inlineSlotHighlightRect.anchorMin = new Vector2(0.5f, 0.5f);
                    _inlineSlotHighlightRect.anchorMax = new Vector2(0.5f, 0.5f);
                    _inlineSlotHighlightRect.pivot = new Vector2(0.5f, 0.5f);
                    _inlineSlotHighlightBg = hlObj.GetComponent<UnityEngine.UI.Image>();
                    _inlineSlotHighlightBg.raycastTarget = false;

                    GameObject ulObj = new GameObject("Underline", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                    ulObj.transform.SetParent(hlObj.transform, false);
                    RectTransform ulRt = ulObj.GetComponent<RectTransform>();
                    ulRt.anchorMin = new Vector2(0f, 0f);
                    ulRt.anchorMax = new Vector2(1f, 0f);
                    ulRt.pivot = new Vector2(0.5f, 0f);
                    ulRt.sizeDelta = new Vector2(0f, 2.5f);
                    ulRt.anchoredPosition = Vector2.zero;
                    _inlineSlotUnderline = ulObj.GetComponent<UnityEngine.UI.Image>();
                    _inlineSlotUnderline.raycastTarget = false;
                    hlObj.SetActive(false);

                    // Micro-hint discreto en la base del cuadro narrativo
                    GameObject hintObj = new GameObject("InlineContextualHint", typeof(RectTransform), typeof(CanvasGroup), typeof(TextMeshProUGUI));
                    hintObj.transform.SetParent(_narrativeBoxRect != null ? _narrativeBoxRect : textParent, false);
                    RectTransform hRt = hintObj.GetComponent<RectTransform>();
                    hRt.anchorMin = new Vector2(0f, 0f);
                    hRt.anchorMax = new Vector2(1f, 0f);
                    hRt.pivot = new Vector2(0.5f, 0f);
                    hRt.anchoredPosition = new Vector2(0f, 14f);
                    hRt.sizeDelta = new Vector2(-56f, 26f);
                    _inlineHintCg = hintObj.GetComponent<CanvasGroup>();
                    _inlineHintText = hintObj.GetComponent<TextMeshProUGUI>();
                    if (_uiFont != null) _inlineHintText.font = _uiFont;
                    _inlineHintText.fontSize = 13f;
                    _inlineHintText.fontStyle = FontStyles.Italic;
                    _inlineHintText.alignment = TextAlignmentOptions.MidlineLeft;
                    _inlineHintText.raycastTarget = false;
                    _inlineHintText.text = "";
                    _inlineHintCg.alpha = 0f;

                    // TMP_InputField invisible para capturar teclado nativo (tildes, borrar, pegar, IME)
                    // mientras renderizamos los caracteres directamente inline en narrativeBodyText
                    GameObject hiddenObj = new GameObject("HiddenInlineInputCapture", typeof(RectTransform), typeof(TMP_InputField));
                    hiddenObj.transform.SetParent(textParent, false);
                    RectTransform hidRt = hiddenObj.GetComponent<RectTransform>();
                    hidRt.anchorMin = new Vector2(0f, 1f);
                    hidRt.anchorMax = new Vector2(0f, 1f);
                    hidRt.sizeDelta = new Vector2(2f, 2f);
                    hidRt.anchoredPosition = new Vector2(-5000f, 5000f);

                    GameObject textArea = new GameObject("TextArea", typeof(RectTransform));
                    textArea.transform.SetParent(hiddenObj.transform, false);
                    StretchRect(textArea.GetComponent<RectTransform>());

                    GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                    txtObj.transform.SetParent(textArea.transform, false);
                    StretchRect(txtObj.GetComponent<RectTransform>());
                    TextMeshProUGUI hiddenTmp = txtObj.GetComponent<TextMeshProUGUI>();
                    if (_uiFont != null) hiddenTmp.font = _uiFont;
                    hiddenTmp.color = Color.clear;
                    hiddenTmp.raycastTarget = false;

                    _hiddenInlineInput = hiddenObj.GetComponent<TMP_InputField>();
                    _hiddenInlineInput.textViewport = textArea.GetComponent<RectTransform>();
                    _hiddenInlineInput.textComponent = hiddenTmp;
                    _hiddenInlineInput.characterLimit = MaxNameLength;
                    _hiddenInlineInput.lineType = TMP_InputField.LineType.SingleLine;
                    _hiddenInlineInput.caretColor = Color.clear;
                    _hiddenInlineInput.selectionColor = Color.clear;
                    _hiddenInlineInput.onValueChanged.AddListener(HandleHiddenInputValueChanged);
                    _hiddenInlineInput.onSubmit.AddListener(HandleHiddenInputSubmit);
                    hiddenObj.SetActive(false);
                }
            }

            // 3. Barra visual de progreso de 3 segmentos en la base del encabezado
            if (narrativeStageLabel != null && narrativeStageLabel.transform.parent != null)
            {
                Transform headerParent = narrativeStageLabel.transform.parent;
                UnityEngine.UI.Outline headerOutline = headerParent.GetComponent<UnityEngine.UI.Outline>();
                if (headerOutline != null) headerOutline.enabled = false;

                GameObject progRow = new GameObject("StepProgressSegments", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                progRow.transform.SetParent(headerParent, false);
                RectTransform prRt = progRow.GetComponent<RectTransform>();
                prRt.anchorMin = new Vector2(0f, 0f);
                prRt.anchorMax = new Vector2(1f, 0f);
                prRt.pivot = new Vector2(0.5f, 0f);
                prRt.anchoredPosition = new Vector2(0f, 6f);
                prRt.sizeDelta = new Vector2(-36f, 4f);

                HorizontalLayoutGroup prHlg = progRow.GetComponent<HorizontalLayoutGroup>();
                prHlg.spacing = 8f;
                prHlg.childControlWidth = true;
                prHlg.childControlHeight = true;
                prHlg.childForceExpandWidth = true;
                prHlg.childForceExpandHeight = true;

                for (int i = 0; i < 3; i++)
                {
                    GameObject seg = new GameObject($"Segment_{i + 1}", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                    seg.transform.SetParent(progRow.transform, false);
                    UnityEngine.UI.Image img = seg.GetComponent<UnityEngine.UI.Image>();
                    img.raycastTarget = false;
                    _stepProgressSegments[i] = img;
                }
            }

            // 4. Reconstruir de forma estilizada el bloque de Parte 3 dentro de finalActionsContainer
            BuildPolishedPart3UI();

            _uiMejoradaConstruida = true;
        }

        private void BuildPolishedPart3UI()
        {
            if (finalActionsContainer == null) return;

            // Ocultar los hijos antiguos de FinalActionsContainer para reemplazarlos por la versión pulida
            // (conservando intactos los GameObjects originales y sus referencias serializadas de escena)
            for (int i = 0; i < finalActionsContainer.transform.childCount; i++)
            {
                Transform child = finalActionsContainer.transform.GetChild(i);
                if (child != null && child.name != "Part3PolishedRoot")
                {
                    child.gameObject.SetActive(false);
                }
            }

            RectTransform faRt = finalActionsContainer.GetComponent<RectTransform>();
            if (faRt != null)
            {
                faRt.anchoredPosition = new Vector2(0f, 22f);
                faRt.sizeDelta = new Vector2(-72f, 356f);
            }

            _part3PolishedRoot = new GameObject("Part3PolishedRoot", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _part3PolishedRoot.transform.SetParent(finalActionsContainer.transform, false);
            StretchRect(_part3PolishedRoot.GetComponent<RectTransform>());
            VerticalLayoutGroup rootVlg = _part3PolishedRoot.GetComponent<VerticalLayoutGroup>();
            rootVlg.spacing = 10f;
            rootVlg.childAlignment = TextAnchor.LowerCenter;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            // Separador superior sutil
            GameObject div = new GameObject("Part3Divider", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            div.transform.SetParent(_part3PolishedRoot.transform, false);
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 1.5f; divLe.preferredHeight = 1.5f; divLe.flexibleHeight = 0f;
            _part3DividerImage = div.GetComponent<UnityEngine.UI.Image>();
            _part3DividerImage.raycastTarget = false;

            // 0) Selector de Habilidad / Especialidad del CEO (5 perfiles seleccionables)
            _ceoSpecialtyHeaderText = CreateTMP(_part3PolishedRoot.transform, "CeoSpecialtyHeader",
                "ELIGE LA HABILIDAD ESPECIAL DE TU CEO", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement shLe = _ceoSpecialtyHeaderText.gameObject.AddComponent<LayoutElement>();
            shLe.minHeight = 16f; shLe.preferredHeight = 16f; shLe.flexibleHeight = 0f;

            GameObject ceoRow = new GameObject("CeoSpecialtyRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            ceoRow.transform.SetParent(_part3PolishedRoot.transform, false);
            LayoutElement crLe = ceoRow.GetComponent<LayoutElement>();
            crLe.minHeight = 96f; crLe.preferredHeight = 96f; crLe.flexibleHeight = 0f;
            HorizontalLayoutGroup crHlg = ceoRow.GetComponent<HorizontalLayoutGroup>();
            crHlg.spacing = 10f;
            crHlg.childControlWidth = true;
            crHlg.childControlHeight = true;
            crHlg.childForceExpandWidth = true;
            crHlg.childForceExpandHeight = true;

            for (int i = 0; i < _ceoRoleValues.Length; i++)
            {
                EspecialidadCEO rolCap = _ceoRoleValues[i];
                InfoEspecialidadCEO info = SistemaBarrasDesarrollo.ObtenerInfoEspecialidad(rolCap);

                GameObject roleCard = new GameObject($"CeoRole_{rolCap}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
                roleCard.transform.SetParent(ceoRow.transform, false);
                _ceoRoleBgs[i] = roleCard.GetComponent<UnityEngine.UI.Image>();
                _ceoRoleBtns[i] = roleCard.GetComponent<UnityEngine.UI.Button>();
                _ceoRoleBtns[i].targetGraphic = _ceoRoleBgs[i];
                _ceoRoleBtns[i].onClick.AddListener(() => SelectCeoSpecialty(rolCap));

                GameObject rStrip = new GameObject("TopStrip", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                rStrip.transform.SetParent(roleCard.transform, false);
                RectTransform rsRt = rStrip.GetComponent<RectTransform>();
                rsRt.anchorMin = new Vector2(0f, 1f); rsRt.anchorMax = new Vector2(1f, 1f);
                rsRt.pivot = new Vector2(0.5f, 1f); rsRt.sizeDelta = new Vector2(0f, 3f);
                _ceoRoleStrips[i] = rStrip.GetComponent<UnityEngine.UI.Image>();
                _ceoRoleStrips[i].raycastTarget = false;

                GameObject rIn = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
                rIn.transform.SetParent(roleCard.transform, false);
                StretchRect(rIn.GetComponent<RectTransform>(), 10f, 10f, 10f, 8f);
                VerticalLayoutGroup rVlg = rIn.GetComponent<VerticalLayoutGroup>();
                rVlg.spacing = 4f;
                rVlg.childAlignment = TextAnchor.UpperLeft;
                rVlg.childControlWidth = true; rVlg.childControlHeight = true;
                rVlg.childForceExpandWidth = true; rVlg.childForceExpandHeight = false;

                _ceoRoleTitles[i] = CreateTMP(rIn.transform, "RoleTitle", info.nombreCorto.ToUpperInvariant(), 12f, FontStyles.Bold, TextAlignmentOptions.Left);
                LayoutElement rtLe = _ceoRoleTitles[i].gameObject.AddComponent<LayoutElement>();
                rtLe.minHeight = 18f; rtLe.preferredHeight = 18f; rtLe.flexibleHeight = 0f;

                _ceoRoleBonuses[i] = CreateTMP(rIn.transform, "RoleBonus", info.resumenBono, 10f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
                _ceoRoleBonuses[i].textWrappingMode = TextWrappingModes.Normal;
                _ceoRoleBonuses[i].overflowMode = TextOverflowModes.Ellipsis;
                LayoutElement rbLe = _ceoRoleBonuses[i].gameObject.AddComponent<LayoutElement>();
                rbLe.minHeight = 46f; rbLe.preferredHeight = 50f; rbLe.flexibleHeight = 1f;
            }

            // A) Dossier de Fundación: 3 tarjetas limpias (Propietario / Estudio / Inicio)
            GameObject dossierRow = new GameObject("FounderDossierRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            dossierRow.transform.SetParent(_part3PolishedRoot.transform, false);
            LayoutElement dosLe = dossierRow.GetComponent<LayoutElement>();
            dosLe.minHeight = 82f; dosLe.preferredHeight = 82f; dosLe.flexibleHeight = 0f;
            HorizontalLayoutGroup dHlg = dossierRow.GetComponent<HorizontalLayoutGroup>();
            dHlg.spacing = 14f;
            dHlg.childControlWidth = true;
            dHlg.childControlHeight = true;
            dHlg.childForceExpandWidth = true;
            dHlg.childForceExpandHeight = true;

            string[] headers = { "PROPIETARIO / CEO", "ESTUDIO DESARROLLADOR", "INICIO DE OPERACIONES" };
            for (int i = 0; i < 3; i++)
            {
                GameObject card = new GameObject($"DossierCard_{i + 1}", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                card.transform.SetParent(dossierRow.transform, false);
                _dossierCardBgs[i] = card.GetComponent<UnityEngine.UI.Image>();
                _dossierCardBgs[i].raycastTarget = false;

                // Franja fina superior
                GameObject strip = new GameObject("TopStrip", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                strip.transform.SetParent(card.transform, false);
                RectTransform sRt = strip.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0f, 1f);
                sRt.anchorMax = new Vector2(1f, 1f);
                sRt.pivot = new Vector2(0.5f, 1f);
                sRt.sizeDelta = new Vector2(0f, 3f);
                _dossierCardStrips[i] = strip.GetComponent<UnityEngine.UI.Image>();
                _dossierCardStrips[i].raycastTarget = false;

                GameObject inner = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
                inner.transform.SetParent(card.transform, false);
                StretchRect(inner.GetComponent<RectTransform>(), 16f, 14f, 16f, 12f);
                VerticalLayoutGroup inVlg = inner.GetComponent<VerticalLayoutGroup>();
                inVlg.spacing = 4f;
                inVlg.childAlignment = TextAnchor.MiddleLeft;
                inVlg.childControlWidth = true;
                inVlg.childControlHeight = true;
                inVlg.childForceExpandWidth = true;
                inVlg.childForceExpandHeight = false;

                _dossierLabels[i] = CreateTMP(inner.transform, "Label", headers[i], 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                _dossierValues[i] = CreateTMP(inner.transform, "Value", "—", i == 2 ? 17f : 18.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                _dossierValues[i].overflowMode = TextOverflowModes.Ellipsis;

                if (i == 2)
                {
                    _dossierCapitalSubtext = CreateTMP(inner.transform, "SubValue", "$100M USD  •  100 PTS", 11f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
                }
            }

            // B) Barra de Acciones Finales (VOLVER discreto a la izquierda + CTA Hero a la derecha)
            GameObject actionsRow = new GameObject("Part3ActionsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            actionsRow.transform.SetParent(_part3PolishedRoot.transform, false);
            actionsRow.GetComponent<LayoutElement>().preferredHeight = 76f;
            HorizontalLayoutGroup aHlg = actionsRow.GetComponent<HorizontalLayoutGroup>();
            aHlg.spacing = 14f;
            aHlg.childControlWidth = true;
            aHlg.childControlHeight = true;
            aHlg.childForceExpandWidth = false;
            aHlg.childForceExpandHeight = true;

            // Botón Secundario: VOLVER
            GameObject backObj = new GameObject("BtnVolverPulido", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button), typeof(LayoutElement));
            backObj.transform.SetParent(actionsRow.transform, false);
            backObj.GetComponent<LayoutElement>().preferredWidth = 176f;
            _bgPolishedBack = backObj.GetComponent<UnityEngine.UI.Image>();
            _btnPolishedBack = backObj.GetComponent<UnityEngine.UI.Button>();
            _btnPolishedBack.targetGraphic = _bgPolishedBack;
            _btnPolishedBack.onClick.AddListener(ReturnToPlayOptions);
            _txtPolishedBack = CreateTMP(backObj.transform, "Label", "VOLVER", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            StretchRect(_txtPolishedBack.rectTransform, 10f, 6f, 10f, 6f);

            // Botón Principal Hero: FUNDAR ESTUDIO Y COMENZAR
            GameObject launchObj = new GameObject("BtnFundarPulido", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button), typeof(LayoutElement));
            launchObj.transform.SetParent(actionsRow.transform, false);
            launchObj.GetComponent<LayoutElement>().flexibleWidth = 1f;
            _bgPolishedLaunch = launchObj.GetComponent<UnityEngine.UI.Image>();
            _btnPolishedLaunch = launchObj.GetComponent<UnityEngine.UI.Button>();
            _btnPolishedLaunch.targetGraphic = _bgPolishedLaunch;
            _btnPolishedLaunch.onClick.AddListener(CompleteIntroAndLaunchStudio);

            GameObject launchLayout = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            launchLayout.transform.SetParent(launchObj.transform, false);
            StretchRect(launchLayout.GetComponent<RectTransform>(), 24f, 10f, 22f, 10f);
            HorizontalLayoutGroup lHlg = launchLayout.GetComponent<HorizontalLayoutGroup>();
            lHlg.spacing = 12f;
            lHlg.childAlignment = TextAnchor.MiddleCenter;
            lHlg.childControlWidth = true;
            lHlg.childControlHeight = true;
            lHlg.childForceExpandWidth = false;
            lHlg.childForceExpandHeight = true;

            GameObject launchTextCol = new GameObject("Texts", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            launchTextCol.transform.SetParent(launchLayout.transform, false);
            launchTextCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup ltVlg = launchTextCol.GetComponent<VerticalLayoutGroup>();
            ltVlg.spacing = 2f;
            ltVlg.childAlignment = TextAnchor.MiddleLeft;
            ltVlg.childControlWidth = true;
            ltVlg.childControlHeight = true;
            ltVlg.childForceExpandWidth = true;
            ltVlg.childForceExpandHeight = false;

            _txtPolishedLaunchTitle = CreateTMP(launchTextCol.transform, "Title", "FUNDAR ESTUDIO Y COMENZAR", 16.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _txtPolishedLaunchSubtitle = CreateTMP(launchTextCol.transform, "Subtitle", "Registrar estudio, guardar partida inicial y arrancar en el Año 2000", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);

            _txtPolishedLaunchArrow = CreateTMP(launchLayout.transform, "Arrow", ">", 24f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtPolishedLaunchArrow.gameObject.AddComponent<LayoutElement>().preferredWidth = 28f;
        }

        private void SelectCeoSpecialty(EspecialidadCEO nuevaEsp)
        {
            _selectedEspecialidadCEO = nuevaEsp;
            PopulatePart3Dossier();
        }

        private void PopulatePart3Dossier()
        {
            string finalOwner = string.IsNullOrWhiteSpace(_ownerName) ? "Alex Mercer" : _ownerName;
            string finalCompany = string.IsNullOrWhiteSpace(_companyName) ? "NovaByte Studios" : _companyName;
            InfoEspecialidadCEO infoCeo = SistemaBarrasDesarrollo.ObtenerInfoEspecialidad(_selectedEspecialidadCEO);
            long capitalInicial = SistemaBarrasDesarrollo.CalcularCapitalInicialConEspecialidad(StudioHUDController.StartingMoneyMxn, _selectedEspecialidadCEO);

            if (_dossierValues[0] != null) _dossierValues[0].text = $"{finalOwner}  •  {infoCeo.nombreCorto}";
            if (_dossierValues[1] != null) _dossierValues[1].text = finalCompany;
            if (_dossierValues[2] != null) _dossierValues[2].text = "01 / ENE / 2000";
            if (_dossierCapitalSubtext != null)
            {
                string extraCap = _selectedEspecialidadCEO == EspecialidadCEO.Magnate ? " (x2 Magnate)" : "";
                _dossierCapitalSubtext.text = $"${capitalInicial:N0} USD{extraCap}  •  Lab I+D Activo";
            }

            if (founderSummaryText != null)
            {
                string accentHex = GetActiveAccentHex();
                founderSummaryText.text = $"PROPIETARIO: <color=#{accentHex}>{finalOwner}</color> ({infoCeo.nombreCorto})   •   EMPRESA: <color=#{accentHex}>{finalCompany}</color>   •   AÑO 2000";
            }

            ApplyPolishedTheme();
        }

        private void ApplyPolishedTheme()
        {
            if (!_uiMejoradaConstruida) return;

            MenuColorTheme theme = menuThemeController != null ? menuThemeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            if (_inlineHintText != null)
            {
                _inlineHintText.color = p.cardUnlockedDescText;
            }

            UpdateStepProgressVisuals(GetCurrentStepNumber());
            UpdateInlineHighlightVisuals();

            if (_part3DividerImage != null)
            {
                _part3DividerImage.color = p.headerDividerColor;
            }
            if (_ceoSpecialtyHeaderText != null)
            {
                _ceoSpecialtyHeaderText.color = p.topAccentStripColor;
            }
            for (int i = 0; i < _ceoRoleValues.Length; i++)
            {
                bool sel = _ceoRoleValues[i] == _selectedEspecialidadCEO;
                StyleButton(_ceoRoleBtns[i], _ceoRoleBgs[i],
                    sel ? p.cardSelectedBg : p.cardUnlockedBg,
                    sel ? p.cardSelectedBg : p.cardUnlockedHoverBg,
                    p.cardUnlockedPressedBg);
                if (_ceoRoleStrips[i] != null) _ceoRoleStrips[i].color = sel ? p.topAccentStripColor : p.headerDividerColor;
                if (_ceoRoleTitles[i] != null) _ceoRoleTitles[i].color = sel ? p.topAccentStripColor : p.cardUnlockedTitleText;
                if (_ceoRoleBonuses[i] != null) _ceoRoleBonuses[i].color = sel ? p.cardUnlockedTitleText : p.cardUnlockedDescText;
            }

            for (int i = 0; i < 3; i++)
            {
                if (_dossierCardBgs[i] != null) _dossierCardBgs[i].color = p.cardUnlockedBg;
                if (_dossierCardStrips[i] != null)
                {
                    _dossierCardStrips[i].color = i < 2 ? p.topAccentStripColor : p.headerDividerColor;
                }
                if (_dossierLabels[i] != null) _dossierLabels[i].color = p.cardUnlockedDescText;
                if (_dossierValues[i] != null)
                {
                    _dossierValues[i].color = i < 2 ? p.topAccentStripColor : p.cardUnlockedTitleText;
                }
            }
            if (_dossierCapitalSubtext != null)
            {
                _dossierCapitalSubtext.color = p.cardUnlockedDescText;
            }

            StyleButton(_btnPolishedBack, _bgPolishedBack,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed);
            if (_txtPolishedBack != null) _txtPolishedBack.color = p.footerBackBtnText;

            StyleButton(_btnPolishedLaunch, _bgPolishedLaunch,
                p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed);
            if (_txtPolishedLaunchTitle != null) _txtPolishedLaunchTitle.color = p.footerNextBtnText;
            if (_txtPolishedLaunchSubtitle != null)
            {
                Color sub = p.footerNextBtnText;
                sub.a = 0.80f;
                _txtPolishedLaunchSubtitle.color = sub;
            }
            if (_txtPolishedLaunchArrow != null) _txtPolishedLaunchArrow.color = p.footerNextBtnText;
        }

        private void SetStageHeader(string stageTitle, int stepNumber)
        {
            if (narrativeStageLabel != null) narrativeStageLabel.text = stageTitle;
            if (progressIndicatorText != null) progressIndicatorText.text = $"ETAPA NARRATIVA  {stepNumber} / 3";
            UpdateStepProgressVisuals(stepNumber);
        }

        private int GetCurrentStepNumber() => _currentPhase switch
        {
            IntroPhase.Part1_TypingEra2000 or IntroPhase.Part1_FadingOut => 1,
            IntroPhase.Part2_TypingBeforeOwner or IntroPhase.Part2_WaitingForOwnerInput or
            IntroPhase.Part2_TypingBeforeCompany or IntroPhase.Part2_WaitingForCompanyInput or
            IntroPhase.Part2_FadingOut => 2,
            IntroPhase.Part3_TypingFinalChallenge or IntroPhase.Part3_ReadyToLaunch => 3,
            _ => 1
        };

        private void UpdateStepProgressVisuals(int activeStep)
        {
            MenuColorTheme theme = menuThemeController != null ? menuThemeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            for (int i = 0; i < _stepProgressSegments.Length; i++)
            {
                if (_stepProgressSegments[i] == null) continue;
                bool active = (i + 1) <= activeStep;
                _stepProgressSegments[i].color = active ? p.topAccentStripColor : p.headerDividerColor;
            }
        }

        private void SetNarrativeBoxExpanded(bool expanded)
        {
            if (_narrativeBoxRect == null) return;
            // En Partes 1 y 2 sin el panel de input inferior, la caja narrativa aprovecha el espacio con elegancia;
            // en Parte 3 se ajusta para mostrar el Dossier de Fundación y los botones de lanzamiento.
            _narrativeBoxRect.sizeDelta = new Vector2(_narrativeBoxRect.sizeDelta.x, expanded ? 470f : 152f);
        }

        private void SetInlineHint(string text)
        {
            if (_inlineHintText == null || _inlineHintCg == null) return;
            _inlineHintText.text = text ?? "";
            _inlineHintCg.alpha = string.IsNullOrEmpty(text) ? 0f : 0.92f;
        }

        private void SetLegacyInputPromptHidden()
        {
            if (inputPromptContainer != null) inputPromptContainer.SetActive(false);
            if (inputPromptCanvasGroup != null)
            {
                inputPromptCanvasGroup.alpha = 0f;
                inputPromptCanvasGroup.interactable = false;
                inputPromptCanvasGroup.blocksRaycasts = false;
            }
        }

        private void SetFinalActionsVisible(bool visible)
        {
            if (finalActionsContainer != null)
            {
                finalActionsContainer.SetActive(visible);
            }
            if (finalActionsCanvasGroup != null)
            {
                finalActionsCanvasGroup.alpha = visible ? 1f : 0f;
                finalActionsCanvasGroup.interactable = visible;
                finalActionsCanvasGroup.blocksRaycasts = visible;
            }
        }

        private string GetActiveAccentHex()
        {
            return ColorUtility.ToHtmlStringRGB(GetActiveAccentColor());
        }

        private string GetActiveHighlightAccentHex()
        {
            if (menuThemeController != null && menuThemeController.ActiveTheme != null)
            {
                return ColorUtility.ToHtmlStringRGB(menuThemeController.ActiveTheme.tertiary10Hover);
            }
            return "67D3FF";
        }

        private Color GetActiveAccentColor()
        {
            if (menuThemeController != null && menuThemeController.ActiveTheme != null)
            {
                return menuThemeController.ActiveTheme.tertiary10Accent;
            }
            return new Color32(56, 189, 248, 255);
        }

        private Camera GetCanvasEventCamera()
        {
            if (_rootCanvas == null || _rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return null;
            }
            return _rootCanvas.worldCamera != null ? _rootCanvas.worldCamera : Camera.main;
        }

        // =====================================================================
        // ENTRADA MULTI-SISTEMA (INPUT SYSTEM + LEGACY FALLBACK)
        // =====================================================================

        private static Vector2 GetPointerScreenPosition()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null) return Mouse.current.position.ReadValue();
            return Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }

        private static bool WasPrimaryPointerPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        private static bool IsPrimaryPointerHeld()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
            return Input.GetMouseButton(0);
#endif
        }

        private static bool WasSubmitKeyPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null) return false;
            return Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
#endif
        }

        // =====================================================================
        // UTILIDADES UI
        // =====================================================================

        private TextMeshProUGUI CreateTMP(Transform parent, string name, string text, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_uiFont != null) tmp.font = _uiFont;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static void StyleButton(UnityEngine.UI.Button btn, UnityEngine.UI.Image bg, Color normal, Color hover, Color pressed)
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
        }

        private static void StretchRect(RectTransform rt, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        // =====================================================================
        // CIERRE Y FUNDACIÓN DEL ESTUDIO
        // =====================================================================

        public void CompleteIntroAndLaunchStudio()
        {
            string finalOwner = string.IsNullOrWhiteSpace(_ownerName) ? "Alex Mercer" : _ownerName;
            string finalCompany = string.IsNullOrWhiteSpace(_companyName) ? "NovaByte Studios" : _companyName;

            long capitalInicial = SistemaBarrasDesarrollo.CalcularCapitalInicialConEspecialidad(StudioHUDController.StartingMoneyMxn, _selectedEspecialidadCEO);

            SaveSlotData newSlot = new SaveSlotData
            {
                slotId = $"slot_{DateTime.Now:yyyyMMdd_HHmmss_fff}",
                ownerName = finalOwner,
                studioName = finalCompany,
                currentYear = 2000,
                currentMonth = 1,
                money = capitalInicial,
                researchPoints = StudioHUDController.StartingResearchPoints,
                fans = 0,
                activeProjectName = "",
                activeProjectProgress = 0f,
                activeDeal = $"Oficina Inicial • CEO {SistemaBarrasDesarrollo.ObtenerInfoEspecialidad(_selectedEspecialidadCEO).nombreCorto}",
                lastSavedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            SaveSystemManager.WriteSaveSlot(newSlot);
            Debug.Log($"[NewGameIntroController] Estudio fundado en el Año 2000 -> Propietario: '{finalOwner}' ({_selectedEspecialidadCEO}), Empresa: '{finalCompany}', Capital: ${capitalInicial:N0} USD.");

            if (mainMenuController != null)
            {
                mainMenuController.OnNewGameIntroCompleted(finalOwner, finalCompany, _selectedEspecialidadCEO);
            }
            else if (Application.CanStreamedLevelBeLoaded(targetGameplaySceneName))
            {
                SceneManager.LoadScene(targetGameplaySceneName);
            }
        }

        public void ReturnToPlayOptions()
        {
            StopNarrativeSequence();
            if (mainMenuController != null)
            {
                mainMenuController.OpenPlayOptionsPanel();
            }
        }
    }
}
