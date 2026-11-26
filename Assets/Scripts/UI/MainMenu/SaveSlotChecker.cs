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
        public TextMeshProUGUI studioNameText;
        public TextMeshProUGUI yearAndDealText;
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI fansText;
    }

    /// <summary>
    /// Detects local JSON save files via SaveSystemManager, updates the Continue button's
    /// interactable state and opacity, and populates the saved slots list panel.
    /// </summary>
    public class SaveSlotChecker : MonoBehaviour
    {
        [Header("Continue Button References")]
        [SerializeField] private Button continueButton;
        [SerializeField] private CanvasGroup continueButtonCanvasGroup;
        [SerializeField] private TextMeshProUGUI continueSubtitleText;

        [Header("Save Slots List Subpanel")]
        [SerializeField] private GameObject saveSlotsDrawerRoot;
        [SerializeField] private CanvasGroup saveSlotsDrawerCanvasGroup;
        [SerializeField] private TextMeshProUGUI drawerHeaderText;
        [SerializeField] private SaveSlotEntryBinding[] slotEntries = Array.Empty<SaveSlotEntryBinding>();

        [Header("Visual State Settings")]
        [SerializeField] private float enabledAlpha = 1f;
        [SerializeField] private float disabledAlpha = 0.42f;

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
        /// and updates the Continue button state and slot rows.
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
                    ? $"{_cachedSlots.Count} ranura(s) local(es) disponible(s) en JSON"
                    : "No se encontraron archivos .json en persistentDataPath";
            }

            if (!hasAnySave)
            {
                SetSlotsDrawerVisible(false);
            }

            PopulateSlotRows();
            return hasAnySave;
        }

        public void ToggleSaveSlotsDrawer()
        {
            if (!HasSaves)
            {
                SetSlotsDrawerVisible(false);
                return;
            }

            bool currentlyOpen = saveSlotsDrawerRoot != null && saveSlotsDrawerRoot.activeSelf;
            SetSlotsDrawerVisible(!currentlyOpen);
        }

        public void SetSlotsDrawerVisible(bool visible)
        {
            bool shouldShow = visible && HasSaves;

            if (saveSlotsDrawerRoot != null)
            {
                saveSlotsDrawerRoot.SetActive(shouldShow);
            }

            if (saveSlotsDrawerCanvasGroup != null)
            {
                saveSlotsDrawerCanvasGroup.alpha = shouldShow ? 1f : 0f;
                saveSlotsDrawerCanvasGroup.interactable = shouldShow;
                saveSlotsDrawerCanvasGroup.blocksRaycasts = shouldShow;
            }

            if (shouldShow)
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
                    ? $"RANURAS GUARDADAS ({_cachedSlots.Count})"
                    : "SIN PARTIDAS GUARDADAS";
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

                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = data.studioName;
                    }

                    if (binding.yearAndDealText != null)
                    {
                        string dealInfo = string.IsNullOrWhiteSpace(data.activeDeal) ? "Estudio Independiente" : data.activeDeal;
                        binding.yearAndDealText.text = $"Año {data.currentYear}  •  {dealInfo}";
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.text = FormatCurrency(data.money);
                    }

                    if (binding.fansText != null)
                    {
                        binding.fansText.text = $"{FormatCompactNumber(data.fans)} Fans";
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
            Debug.Log($"[SaveSlotChecker] Cargando partida '{chosen.studioName}' (Año {chosen.currentYear}, {FormatCurrency(chosen.money)}, {chosen.fans} fans).");
            _onSlotSelectedCallback?.Invoke(chosen);
        }

        public static string FormatCurrency(long amount)
        {
            return "$" + amount.ToString("N0");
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
