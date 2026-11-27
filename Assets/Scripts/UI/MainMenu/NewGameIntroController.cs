using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Controls the Year 2000 New Game narrative intro screen:
    /// - Types text letter-by-letter using TextMeshPro maxVisibleCharacters.
    /// - Fades out each narrative block to give entry to the next block.
    /// - Pauses at {PROPIETARIO} and {EMPRESA} to prompt the user for their name and studio name.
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

        [Header("Narrative Text & Fade Group")]
        [SerializeField] private CanvasGroup narrativeTextCanvasGroup;
        [SerializeField] private TextMeshProUGUI narrativeStageLabel;
        [SerializeField] private TextMeshProUGUI narrativeBodyText;
        [SerializeField] private TextMeshProUGUI progressIndicatorText;

        [Header("Interactive Input Prompt ({PROPIETARIO} & {EMPRESA})")]
        [SerializeField] private GameObject inputPromptContainer;
        [SerializeField] private CanvasGroup inputPromptCanvasGroup;
        [SerializeField] private TextMeshProUGUI inputPromptTitleText;
        [SerializeField] private TextMeshProUGUI inputPromptHintText;
        [SerializeField] private TMP_InputField nameInputField;
        [SerializeField] private TextMeshProUGUI inputPlaceholderText;
        [SerializeField] private Button confirmInputButton;
        [SerializeField] private TextMeshProUGUI confirmInputButtonLabel;

        [Header("Final Launch Controls (Shown after Part 3)")]
        [SerializeField] private GameObject finalActionsContainer;
        [SerializeField] private CanvasGroup finalActionsCanvasGroup;
        [SerializeField] private TextMeshProUGUI founderSummaryText;
        [SerializeField] private Button launchStudioButton;
        [SerializeField] private Button cancelToMenuButton;

        [Header("Typewriter & Fade Settings")]
        [SerializeField] private float charactersPerSecond = 38f;
        [SerializeField] private float punctuationPauseSeconds = 0.16f;
        [SerializeField] private float holdBeforeFadeOutSeconds = 1.35f;
        [SerializeField] private float fadeDurationSeconds = 0.45f;
        [SerializeField] private string targetGameplaySceneName = "StudioSetupScene";

        [Header("System References")]
        [SerializeField] private MainMenuController mainMenuController;
        [SerializeField] private MenuThemeController menuThemeController;

        private IntroPhase _currentPhase = IntroPhase.Inactive;
        private Coroutine _narrativeCoroutine;
        private string _ownerName = "";
        private string _companyName = "";
        private bool _inputSubmittedFlag;

        public IntroPhase CurrentPhase => _currentPhase;
        public string OwnerName => _ownerName;
        public string CompanyName => _companyName;

        private void Awake()
        {
            WireControls();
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

        /// <summary>
        /// Starts or restarts the 3-part Year 2000 narrative sequence from the beginning.
        /// </summary>
        public void BeginNarrativeSequence()
        {
            if (_narrativeCoroutine != null)
            {
                StopCoroutine(_narrativeCoroutine);
            }

            _ownerName = "";
            _companyName = "";
            _inputSubmittedFlag = false;

            SetInputPromptVisible(false);
            SetFinalActionsVisible(false);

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
            _currentPhase = IntroPhase.Inactive;
        }

        /// <summary>
        /// Submits the current TMP_InputField text for {PROPIETARIO} or {EMPRESA}.
        /// </summary>
        public void SubmitCurrentInput()
        {
            if (_currentPhase != IntroPhase.Part2_WaitingForOwnerInput &&
                _currentPhase != IntroPhase.Part2_WaitingForCompanyInput)
            {
                return;
            }

            string raw = nameInputField != null ? nameInputField.text : "";
            string cleaned = string.IsNullOrWhiteSpace(raw) ? "" : raw.Trim();

            if (_currentPhase == IntroPhase.Part2_WaitingForOwnerInput)
            {
                if (string.IsNullOrEmpty(cleaned))
                {
                    cleaned = "Alex Mercer";
                }
                _ownerName = cleaned;
                _inputSubmittedFlag = true;
            }
            else if (_currentPhase == IntroPhase.Part2_WaitingForCompanyInput)
            {
                if (string.IsNullOrEmpty(cleaned))
                {
                    cleaned = "NovaByte Studios";
                }
                _companyName = cleaned;
                _inputSubmittedFlag = true;
            }
        }

        /// <summary>
        /// Programmatic helper to fill the input field and submit immediately (useful for testing/verification).
        /// </summary>
        public void SubmitInputWithValue(string value)
        {
            if (nameInputField != null)
            {
                nameInputField.text = value;
            }
            SubmitCurrentInput();
        }

        /// <summary>
        /// Immediately displays a specific phase state for visual inspection or fast-forward.
        /// </summary>
        public void JumpToPhaseForPreview(IntroPhase phase, string sampleOwner = "Alex Mercer", string sampleCompany = "NovaByte Studios")
        {
            if (_narrativeCoroutine != null)
            {
                StopCoroutine(_narrativeCoroutine);
                _narrativeCoroutine = null;
            }

            _ownerName = sampleOwner;
            _companyName = sampleCompany;
            _currentPhase = phase;
            string accentHex = GetActiveTertiaryHex();

            if (narrativeTextCanvasGroup != null)
            {
                narrativeTextCanvasGroup.alpha = 1f;
            }

            switch (phase)
            {
                case IntroPhase.Part1_TypingEra2000:
                    SetStageHeader("PRÓLOGO  •  PARTE 1 DE 3", "1 / 3");
                    narrativeBodyText.text = $"<size=42>{Part1Text}</size>";
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    SetInputPromptVisible(false);
                    SetFinalActionsVisible(false);
                    break;

                case IntroPhase.Part2_WaitingForOwnerInput:
                    SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", "2 / 3");
                    narrativeBodyText.text = $"{Part2SegmentA}<color=#{accentHex}>[ {{PROPIETARIO}} ]</color>";
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    ConfigureInputPrompt(
                        "IDENTIDAD DEL PROPIETARIO ({PROPIETARIO})",
                        "Introduce tu nombre o nombre ficticio de fundador:",
                        "Ej. Alex Mercer...",
                        "CONFIRMAR PROPIETARIO");
                    SetInputPromptVisible(true);
                    SetFinalActionsVisible(false);
                    break;

                case IntroPhase.Part2_WaitingForCompanyInput:
                    SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", "2 / 3");
                    narrativeBodyText.text = $"{Part2SegmentA}<color=#{accentHex}>{_ownerName}</color>{Part2SegmentB}<color=#{accentHex}>[ {{EMPRESA}} ]</color>";
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    ConfigureInputPrompt(
                        "NOMBRE DE LA EMPRESA ({EMPRESA})",
                        "Introduce el nombre de tu empresa desarrolladora:",
                        "Ej. NovaByte Studios...",
                        "CONFIRMAR EMPRESA");
                    SetInputPromptVisible(true);
                    SetFinalActionsVisible(false);
                    break;

                case IntroPhase.Part3_ReadyToLaunch:
                    SetStageHeader("COMIENZA LA LEYENDA  •  PARTE 3 DE 3", "3 / 3");
                    narrativeBodyText.text = Part3Text;
                    narrativeBodyText.maxVisibleCharacters = 99999;
                    SetInputPromptVisible(false);
                    if (founderSummaryText != null)
                    {
                        founderSummaryText.text = $"PROPIETARIO: <color=#{accentHex}>{_ownerName}</color>   •   EMPRESA: <color=#{accentHex}>{_companyName}</color>   •   AÑO 2000";
                    }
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
            SetStageHeader("PRÓLOGO  •  PARTE 1 DE 3", "1 / 3");
            SetInputPromptVisible(false);
            SetFinalActionsVisible(false);

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.6f);
            yield return TypewriteTextCoroutine($"<size=42>{Part1Text}</size>", Part1Text.Length);
            yield return new WaitForSecondsRealtime(holdBeforeFadeOutSeconds);

            // Difuminar Parte 1 para dar entrada a la Parte 2
            _currentPhase = IntroPhase.Part1_FadingOut;
            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 1f, 0f, fadeDurationSeconds);

            // =================================================================
            // PARTE 2A: "...Cansado de ser solo un espectador, {PROPIETARIO}"
            // =================================================================
            _currentPhase = IntroPhase.Part2_TypingBeforeOwner;
            SetStageHeader("FUNDACIÓN  •  PARTE 2 DE 3", "2 / 3");
            string accentHex = GetActiveTertiaryHex();

            string textUpToOwnerPlaceholder = $"{Part2SegmentA}<color=#{accentHex}>[ {{PROPIETARIO}} ]</color>";
            narrativeBodyText.text = textUpToOwnerPlaceholder;
            narrativeBodyText.maxVisibleCharacters = 0;

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.7f);
            yield return RevealCharactersCoroutine(0, Part2SegmentA.Length);

            // Reveal the "[ {PROPIETARIO} ]" token and prompt the user for their name
            narrativeBodyText.maxVisibleCharacters = 99999;
            _currentPhase = IntroPhase.Part2_WaitingForOwnerInput;
            _inputSubmittedFlag = false;

            ConfigureInputPrompt(
                "IDENTIDAD DEL PROPIETARIO ({PROPIETARIO})",
                "Introduce tu nombre o nombre ficticio para continuar la historia:",
                "Escribe tu nombre o nombre ficticio...",
                "CONFIRMAR PROPIETARIO");
            SetInputPromptVisible(true);
            yield return FadeCanvasGroupCoroutine(inputPromptCanvasGroup, 0f, 1f, 0.25f);

            if (nameInputField != null)
            {
                nameInputField.text = "";
                nameInputField.ActivateInputField();
            }

            while (!_inputSubmittedFlag)
            {
                yield return null;
            }

            yield return FadeCanvasGroupCoroutine(inputPromptCanvasGroup, 1f, 0f, 0.2f);
            SetInputPromptVisible(false);

            // =================================================================
            // PARTE 2B: "{PROPIETARIO} decide apostarlo todo para fundar {EMPRESA}."
            // =================================================================
            _currentPhase = IntroPhase.Part2_TypingBeforeCompany;
            accentHex = GetActiveTertiaryHex();

            string prefixWithOwner = $"{Part2SegmentA}<color=#{accentHex}>{_ownerName}</color>";
            int visibleBeforeSegmentB = Part2SegmentA.Length + _ownerName.Length;
            int visibleAfterSegmentB = visibleBeforeSegmentB + Part2SegmentB.Length;

            string textUpToCompanyPlaceholder = $"{prefixWithOwner}{Part2SegmentB}<color=#{accentHex}>[ {{EMPRESA}} ]</color>";
            narrativeBodyText.text = textUpToCompanyPlaceholder;
            narrativeBodyText.maxVisibleCharacters = visibleBeforeSegmentB;

            yield return RevealCharactersCoroutine(visibleBeforeSegmentB, visibleAfterSegmentB);

            // Reveal the "[ {EMPRESA} ]" token and prompt the user for their studio name
            narrativeBodyText.maxVisibleCharacters = 99999;
            _currentPhase = IntroPhase.Part2_WaitingForCompanyInput;
            _inputSubmittedFlag = false;

            ConfigureInputPrompt(
                "NOMBRE DE LA EMPRESA ({EMPRESA})",
                "Introduce el nombre de tu empresa desarrolladora de videojuegos:",
                "Escribe el nombre de tu estudio desarrollador...",
                "CONFIRMAR EMPRESA");
            SetInputPromptVisible(true);
            yield return FadeCanvasGroupCoroutine(inputPromptCanvasGroup, 0f, 1f, 0.25f);

            if (nameInputField != null)
            {
                nameInputField.text = "";
                nameInputField.ActivateInputField();
            }

            while (!_inputSubmittedFlag)
            {
                yield return null;
            }

            yield return FadeCanvasGroupCoroutine(inputPromptCanvasGroup, 1f, 0f, 0.2f);
            SetInputPromptVisible(false);

            // Show completed Part 2 sentence with both {PROPIETARIO} and {EMPRESA}
            accentHex = GetActiveTertiaryHex();
            narrativeBodyText.text =
                $"{Part2SegmentA}<color=#{accentHex}>{_ownerName}</color>{Part2SegmentB}<color=#{accentHex}>{_companyName}</color>.";
            narrativeBodyText.maxVisibleCharacters = 99999;

            yield return new WaitForSecondsRealtime(holdBeforeFadeOutSeconds);

            // Difuminar Parte 2 para dar entrada a la Parte 3
            _currentPhase = IntroPhase.Part2_FadingOut;
            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 1f, 0f, fadeDurationSeconds);

            // =================================================================
            // PARTE 3: "Comienzas desde abajo, en una oficina modesta..."
            // =================================================================
            _currentPhase = IntroPhase.Part3_TypingFinalChallenge;
            SetStageHeader("COMIENZA LA LEYENDA  •  PARTE 3 DE 3", "3 / 3");
            narrativeBodyText.text = Part3Text;
            narrativeBodyText.maxVisibleCharacters = 0;

            yield return FadeCanvasGroupCoroutine(narrativeTextCanvasGroup, 0f, 1f, fadeDurationSeconds * 0.7f);
            yield return RevealCharactersCoroutine(0, Part3Text.Length);

            // Reveal final launch button & founder summary
            _currentPhase = IntroPhase.Part3_ReadyToLaunch;
            accentHex = GetActiveTertiaryHex();
            if (founderSummaryText != null)
            {
                founderSummaryText.text =
                    $"PROPIETARIO: <color=#{accentHex}>{_ownerName}</color>   •   EMPRESA: <color=#{accentHex}>{_companyName}</color>   •   AÑO 2000";
            }

            SetFinalActionsVisible(true);
            yield return FadeCanvasGroupCoroutine(finalActionsCanvasGroup, 0f, 1f, 0.35f);
            _narrativeCoroutine = null;
        }

        private IEnumerator TypewriteTextCoroutine(string richText, int plainCharacterCount)
        {
            if (narrativeBodyText == null)
            {
                yield break;
            }

            narrativeBodyText.text = richText;
            narrativeBodyText.maxVisibleCharacters = 0;
            yield return RevealCharactersCoroutine(0, plainCharacterCount);
        }

        private IEnumerator RevealCharactersCoroutine(int startIndex, int endIndex)
        {
            if (narrativeBodyText == null)
            {
                yield break;
            }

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
            if (cg == null)
            {
                yield break;
            }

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
                float t = Mathf.Clamp01(elapsed / duration);
                cg.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            cg.alpha = to;
        }

        private void ConfigureInputPrompt(string title, string hint, string placeholder, string buttonText)
        {
            if (inputPromptTitleText != null) inputPromptTitleText.text = title;
            if (inputPromptHintText != null) inputPromptHintText.text = hint;
            if (inputPlaceholderText != null) inputPlaceholderText.text = placeholder;
            if (confirmInputButtonLabel != null) confirmInputButtonLabel.text = buttonText;
        }

        private void SetStageHeader(string stageTitle, string stepCounter)
        {
            if (narrativeStageLabel != null) narrativeStageLabel.text = stageTitle;
            if (progressIndicatorText != null) progressIndicatorText.text = $"ETAPA NARRATIVA  {stepCounter}";
        }

        private void SetInputPromptVisible(bool visible)
        {
            if (inputPromptContainer != null)
            {
                inputPromptContainer.SetActive(visible);
            }
            if (inputPromptCanvasGroup != null)
            {
                inputPromptCanvasGroup.alpha = visible ? 1f : 0f;
                inputPromptCanvasGroup.interactable = visible;
                inputPromptCanvasGroup.blocksRaycasts = visible;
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

        private string GetActiveTertiaryHex()
        {
            if (menuThemeController != null && menuThemeController.ActiveThemeIndex == 1)
            {
                return "C85A32"; // 10% Terracotta Copper on Theme 2 (Coffee & Cream)
            }
            return "F59E0B"; // 10% Executive Amber Gold on Theme 1 (Midnight & Slate)
        }

        public void CompleteIntroAndLaunchStudio()
        {
            string finalOwner = string.IsNullOrWhiteSpace(_ownerName) ? "Alex Mercer" : _ownerName;
            string finalCompany = string.IsNullOrWhiteSpace(_companyName) ? "NovaByte Studios" : _companyName;

            SaveSlotData newSlot = new SaveSlotData
            {
                slotId = $"slot_{DateTime.Now:yyyyMMdd_HHmmss_fff}",
                ownerName = finalOwner,
                studioName = finalCompany,
                currentYear = 2000,
                currentMonth = 1,
                money = StudioHUDController.StartingMoneyMxn,
                researchPoints = StudioHUDController.StartingResearchPoints,
                fans = 0,
                activeProjectName = "",
                activeProjectProgress = 0f,
                activeDeal = "Oficina Inicial Independiente",
                lastSavedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            SaveSystemManager.WriteSaveSlot(newSlot);
            Debug.Log($"[NewGameIntroController] Estudio fundado en el Año 2000 -> Propietario: '{finalOwner}', Empresa: '{finalCompany}', Capital: $100,000,000 MXN, Investigación: 100 pts.");

            if (mainMenuController != null)
            {
                mainMenuController.OnNewGameIntroCompleted(finalOwner, finalCompany);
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
