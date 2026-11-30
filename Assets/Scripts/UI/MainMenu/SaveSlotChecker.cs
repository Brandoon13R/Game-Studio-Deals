using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    [Serializable]
    public class SaveSlotEntryBinding
    {
        public GameObject rowRoot;
        public Button selectSlotButton;

        [Header("Left Side (Top: Company Name, Bottom: Owner Name)")]
        public TextMeshProUGUI studioNameText;
        public TextMeshProUGUI ownerNameText;

        [Header("Right Side (Top: Current Money, Bottom: Research Points)")]
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI researchPointsText;

        // Legacy optional fields kept for backwards serialized compatibility
        [HideInInspector] public TextMeshProUGUI yearAndDealText;
        [HideInInspector] public TextMeshProUGUI fansText;
    }

    /// <summary>
    /// Detects local JSON save files via SaveSystemManager and populates the dedicated
    /// Continue Game interface (ContinueSavedGamesPanel) in descending vertical order (top to bottom):
    /// - Left side: Company Name (top) and Owner Name (bottom).
    /// - Right side: Current Money (top) and Current Research Points (bottom).
    /// </summary>
    public class SaveSlotChecker : MonoBehaviour
    {
        [Header("Continue Button References (PlayOptionsPanel)")]
        [SerializeField] private Button continueButton;
        [SerializeField] private CanvasGroup continueButtonCanvasGroup;
        [SerializeField] private TextMeshProUGUI continueSubtitleText;

        [Header("Dedicated Continue Saved Games Interface")]
        [SerializeField] private GameObject saveSlotsDrawerRoot;
        [SerializeField] private CanvasGroup saveSlotsDrawerCanvasGroup;
        [SerializeField] private TextMeshProUGUI drawerHeaderText;
        [SerializeField] private GameObject emptySavesStateCard;
        [SerializeField] private SaveSlotEntryBinding[] slotEntries = Array.Empty<SaveSlotEntryBinding>();

        [Header("Visual State Settings")]
        [SerializeField] private float enabledAlpha = 1f;
        [SerializeField] private float disabledAlpha = 0.45f;

        private readonly List<SaveSlotData> _cachedSlots = new List<SaveSlotData>();
        private Action<SaveSlotData> _onSlotSelectedCallback;

        public bool HasSaves => _cachedSlots.Count > 0;
        public IReadOnlyList<SaveSlotData> CachedSlots => _cachedSlots;

        private void Awake()
        {
            WireSlotButtons();
        }

        private void OnEnable()
        {
            RefreshSaveSlots();
        }

        public void SetSlotSelectedCallback(Action<SaveSlotData> callback)
        {
            _onSlotSelectedCallback = callback;
        }

        /// <summary>
        /// Queries SaveSystemManager for .json save files in Application.persistentDataPath
        /// (sorted descending from top to bottom) and populates the vertical saved game cards.
        /// </summary>
        public bool RefreshSaveSlots()
        {
            _cachedSlots.Clear();
            List<SaveSlotData> loaded = SaveSystemManager.LoadAllSaveSlots();
            _cachedSlots.AddRange(loaded);

            bool hasAnySave = _cachedSlots.Count > 0;

            if (continueButton != null)
            {
                continueButton.interactable = hasAnySave;
            }

            if (continueButtonCanvasGroup != null)
            {
                continueButtonCanvasGroup.alpha = hasAnySave ? enabledAlpha : disabledAlpha;
                continueButtonCanvasGroup.interactable = hasAnySave;
            }

            if (continueSubtitleText != null)
            {
                continueSubtitleText.text = hasAnySave
                    ? $"{_cachedSlots.Count} partida(s) guardada(s) disponible(s)"
                    : "Sin partidas guardadas";
            }

            PopulateSlotRows();
            return hasAnySave;
        }

        public void ToggleSaveSlotsDrawer()
        {
            bool currentlyOpen = saveSlotsDrawerRoot != null && saveSlotsDrawerRoot.activeSelf;
            SetSlotsDrawerVisible(!currentlyOpen);
        }

        public void SetSlotsDrawerVisible(bool visible)
        {
            if (saveSlotsDrawerRoot != null)
            {
                saveSlotsDrawerRoot.SetActive(visible);
            }

            if (saveSlotsDrawerCanvasGroup != null)
            {
                saveSlotsDrawerCanvasGroup.alpha = visible ? 1f : 0f;
                saveSlotsDrawerCanvasGroup.interactable = visible;
                saveSlotsDrawerCanvasGroup.blocksRaycasts = visible;
            }

            if (visible)
            {
                PopulateSlotRows();
            }
        }

        private void WireSlotButtons()
        {
            if (slotEntries == null)
            {
                return;
            }

            for (int i = 0; i < slotEntries.Length; i++)
            {
                int slotIndex = i;
                SaveSlotEntryBinding entry = slotEntries[i];
                if (entry != null && entry.selectSlotButton != null)
                {
                    entry.selectSlotButton.onClick.RemoveAllListeners();
                    entry.selectSlotButton.onClick.AddListener(() => OnSlotEntryClicked(slotIndex));
                }
            }
        }

        private void PopulateSlotRows()
        {
            if (drawerHeaderText != null)
            {
                drawerHeaderText.text = HasSaves
                    ? $"PARTIDAS GUARDADAS ({_cachedSlots.Count})"
                    : "SIN PARTIDAS GUARDADAS";
            }

            if (emptySavesStateCard != null)
            {
                emptySavesStateCard.SetActive(!HasSaves);
            }

            if (slotEntries == null)
            {
                return;
            }

            for (int i = 0; i < slotEntries.Length; i++)
            {
                SaveSlotEntryBinding binding = slotEntries[i];
                if (binding == null || binding.rowRoot == null)
                {
                    continue;
                }

                if (i < _cachedSlots.Count)
                {
                    SaveSlotData data = _cachedSlots[i];
                    binding.rowRoot.SetActive(true);

                    // Left Top: Company Name (Nombre de la empresa)
                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = string.IsNullOrWhiteSpace(data.studioName)
                            ? "Mi Empresa"
                            : data.studioName;
                    }

                    // Left Bottom: Owner Name (Nombre del propietario / dueño)
                    TextMeshProUGUI ownerLabel = binding.ownerNameText != null ? binding.ownerNameText : binding.yearAndDealText;
                    if (ownerLabel != null)
                    {
                        string owner = string.IsNullOrWhiteSpace(data.ownerName) ? "Fundador" : data.ownerName;
                        ownerLabel.text = $"Propietario: {owner}";
                    }

                    // Right Top: Current Money (Dinero al momento)
                    if (binding.moneyText != null)
                    {
                        long moneyVal = data.money > 0 ? data.money : StudioHUDController.StartingMoneyMxn;
                        binding.moneyText.text = FormatCurrency(moneyVal);
                    }

                    // Right Bottom: Current Research Points (Puntos de investigación hasta el momento)
                    TextMeshProUGUI researchLabel = binding.researchPointsText != null ? binding.researchPointsText : binding.fansText;
                    if (researchLabel != null)
                    {
                        int rpVal = data.researchPoints > 0 ? data.researchPoints : StudioHUDController.StartingResearchPoints;
                        researchLabel.text = $"Investigación: {rpVal:N0} PTS";
                    }
                }
                else
                {
                    binding.rowRoot.SetActive(false);
                }
            }
        }

        private void OnSlotEntryClicked(int index)
        {
            if (index < 0 || index >= _cachedSlots.Count)
            {
                return;
            }

            SaveSlotData chosen = _cachedSlots[index];
            Debug.Log($"[SaveSlotChecker] Cargando partida '{chosen.studioName}' (Propietario: {chosen.ownerName}, Dinero: {FormatCurrency(chosen.money)}, Investigación: {chosen.researchPoints} PTS).");
            _onSlotSelectedCallback?.Invoke(chosen);
        }

        public static string FormatCurrency(long amount)
        {
            return $"${amount:N0} USD";
        }

        public static string FormatCompactNumber(long number)
        {
            if (number >= 1_000_000)
            {
                return (number / 1_000_000f).ToString("0.0") + "M";
            }
            if (number >= 1_000)
            {
                return (number / 1_000f).ToString("0.0") + "K";
            }
            return number.ToString("N0");
        }
    }
}
