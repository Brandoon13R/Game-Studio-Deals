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
        public UnityEngine.UI.Button selectSlotButton;

        [Header("Left Side (Top: Company Name, Bottom: Owner Name)")]
        public TextMeshProUGUI studioNameText;
        public TextMeshProUGUI ownerNameText;

        [Header("Right Side (Top: Current Money, Bottom: Research Points)")]
        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI researchPointsText;
        public UnityEngine.UI.Button deleteSlotButton;
        public UnityEngine.UI.Image deleteSlotBgImage;
        public TextMeshProUGUI deleteSlotLabel;

        // Legacy optional fields kept for backwards serialized compatibility
        [HideInInspector] public TextMeshProUGUI yearAndDealText;
        [HideInInspector] public TextMeshProUGUI fansText;
    }

    /// <summary>
    /// Detects local JSON save files via SaveSystemManager and populates the dedicated
    /// Continue Game interface (ContinueSavedGamesPanel) inside a properly masked ScrollRect
    /// with a vertical lateral Scrollbar so saved games never overflow the panel frame:
    /// - Left side: Company Name (top) and Owner Name + Year/Date (bottom).
    /// - Right side: Current Money (top) and Research Points + Fans (bottom).
    /// </summary>
    public class SaveSlotChecker : MonoBehaviour
    {
        private class DynamicSlotRowUI
        {
            public GameObject root;
            public UnityEngine.UI.Button button;
            public UnityEngine.UI.Image bgImage;
            public UnityEngine.UI.Outline outline;
            public UnityEngine.UI.Image leftAccentStrip;
            public TextMeshProUGUI studioNameText;
            public TextMeshProUGUI ownerMetaText;
            public TextMeshProUGUI moneyText;
            public TextMeshProUGUI researchFansText;
            public UnityEngine.UI.Button deleteButton;
            public UnityEngine.UI.Image deleteBgImage;
            public TextMeshProUGUI deleteButtonText;
        }

        [Header("Continue Button References (PlayOptionsPanel)")]
        [SerializeField] private UnityEngine.UI.Button continueButton;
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
        private readonly List<DynamicSlotRowUI> _dynamicRows = new List<DynamicSlotRowUI>();
        private Action<SaveSlotData> _onSlotSelectedCallback;

        // Referencias de ScrollRect + RectMask2D + Scrollbar lateral construidos dinámicamente
        private bool _scrollUIConstruida;
        private MenuThemeController _themeController;
        private TMP_FontAsset _uiFont;
        private ScrollRect _scrollRect;
        private RectTransform _viewportRect;
        private RectTransform _contentRect;
        private UnityEngine.UI.Scrollbar _verticalScrollbar;
        private UnityEngine.UI.Image _scrollbarTrackBg;
        private UnityEngine.UI.Image _scrollbarHandleImg;

        // Modal de confirmación de borrado individual permanente
        private GameObject _confirmDeleteRoot;
        private UnityEngine.UI.Image _confirmVeloBg;
        private UnityEngine.UI.Image _confirmCardBg;
        private UnityEngine.UI.Image _confirmTopStrip;
        private TextMeshProUGUI _confirmTitleText;
        private TextMeshProUGUI _confirmMessageText;
        private UnityEngine.UI.Button _confirmCancelBtn;
        private UnityEngine.UI.Image _confirmCancelBg;
        private TextMeshProUGUI _confirmCancelText;
        private UnityEngine.UI.Button _confirmDeleteBtn;
        private UnityEngine.UI.Image _confirmDeleteBg;
        private TextMeshProUGUI _confirmDeleteText;
        private SaveSlotData _slotPendienteBorrado;

        public bool HasSaves => _cachedSlots.Count > 0;
        public IReadOnlyList<SaveSlotData> CachedSlots => _cachedSlots;

        private void Awake()
        {
            ResolverReferenciasVisuales();
            AsegurarContenedorScroll();
            WireSlotButtons();
        }

        private void OnEnable()
        {
            ResolverReferenciasVisuales();
            AsegurarContenedorScroll();
            if (_themeController != null)
            {
                _themeController.OnThemeApplied -= HandleThemeApplied;
                _themeController.OnThemeApplied += HandleThemeApplied;
            }
            RefreshSaveSlots();
            AplicarTemaScrollYTarjetas();
        }

        private void OnDisable()
        {
            CerrarConfirmacionBorrado();
            if (_themeController != null)
            {
                _themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            AplicarTemaScrollYTarjetas();
        }

        private void ResolverReferenciasVisuales()
        {
            if (_themeController == null)
            {
                _themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (_uiFont == null)
            {
                if (drawerHeaderText != null) _uiFont = drawerHeaderText.font;
                else if (slotEntries != null && slotEntries.Length > 0 && slotEntries[0]?.studioNameText != null)
                    _uiFont = slotEntries[0].studioNameText.font;
                else
                {
                    TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>(FindObjectsInactive.Include);
                    if (tmp != null) _uiFont = tmp.font;
                }
            }
        }

        public void SetSlotSelectedCallback(Action<SaveSlotData> callback)
        {
            _onSlotSelectedCallback = callback;
        }

        /// <summary>
        /// Queries SaveSystemManager for .json save files in Application.persistentDataPath
        /// (sorted descending from top to bottom) and populates the scrollable saved game list.
        /// </summary>
        public bool RefreshSaveSlots()
        {
            ResolverReferenciasVisuales();
            AsegurarContenedorScroll();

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
                AsegurarContenedorScroll();
                PopulateSlotRows();
                if (_scrollRect != null)
                {
                    _scrollRect.verticalNormalizedPosition = 1f;
                }
            }
        }

        private void WireSlotButtons()
        {
            if (slotEntries == null) return;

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

        // =====================================================================
        // CONSTRUCCIÓN DE SCROLLRECT + RECTMASK2D + SCROLLBAR LATERAL
        // =====================================================================

        private void AsegurarContenedorScroll()
        {
            if (_scrollUIConstruida || saveSlotsDrawerRoot == null) return;

            // Mantener la altura y posición exacta del marco padre (para respetar la animación de MainMenuController
            // y jamás tocar el subtítulo superior), ampliando solo ligeramente el ancho para mayor legibilidad
            RectTransform panelPadreRt = saveSlotsDrawerRoot.transform.parent as RectTransform;
            if (panelPadreRt != null)
            {
                Vector2 sz = panelPadreRt.sizeDelta;
                panelPadreRt.sizeDelta = new Vector2(Mathf.Max(sz.x, 760f), sz.y);
            }

            // Anclar saveSlotsDrawerRoot estrictamente entre la cabecera (top: 108px) y el botón Volver (bottom: 66px)
            // para que ninguna tarjeta pueda tocar el botón inferior ni salirse del marco
            RectTransform drawerRt = saveSlotsDrawerRoot.GetComponent<RectTransform>();
            if (drawerRt != null)
            {
                drawerRt.anchorMin = Vector2.zero;
                drawerRt.anchorMax = Vector2.one;
                drawerRt.pivot = new Vector2(0.5f, 0.5f);
                drawerRt.offsetMin = new Vector2(20f, 66f);
                drawerRt.offsetMax = new Vector2(-20f, -108f);
            }

            // Desactivar el VerticalLayoutGroup antiguo en la raíz (era el causante del desbordamiento)
            VerticalLayoutGroup oldVlg = saveSlotsDrawerRoot.GetComponent<VerticalLayoutGroup>();
            if (oldVlg != null) oldVlg.enabled = false;

            // Ocultar las filas estáticas legadas (mantenemos sus GameObjects intactos por compatibilidad de escena)
            if (slotEntries != null)
            {
                for (int i = 0; i < slotEntries.Length; i++)
                {
                    if (slotEntries[i] != null && slotEntries[i].rowRoot != null)
                    {
                        slotEntries[i].rowRoot.SetActive(false);
                    }
                }
            }

            // Configurar ScrollRect en saveSlotsDrawerRoot
            _scrollRect = saveSlotsDrawerRoot.GetComponent<ScrollRect>();
            if (_scrollRect == null)
            {
                _scrollRect = saveSlotsDrawerRoot.AddComponent<ScrollRect>();
            }
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.inertia = true;
            _scrollRect.decelerationRate = 0.12f;
            _scrollRect.scrollSensitivity = 36f;

            // 1. Viewport con RectMask2D estricto (recorta todo dentro del marco) dejando margen derecho para el Scrollbar
            GameObject vpObj = new GameObject("SavedGamesScrollViewport", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(RectMask2D));
            vpObj.transform.SetParent(saveSlotsDrawerRoot.transform, false);
            _viewportRect = vpObj.GetComponent<RectTransform>();
            _viewportRect.anchorMin = Vector2.zero;
            _viewportRect.anchorMax = Vector2.one;
            _viewportRect.offsetMin = Vector2.zero;
            _viewportRect.offsetMax = new Vector2(-18f, 0f); // 18px reservados para la barra lateral

            UnityEngine.UI.Image vpImg = vpObj.GetComponent<UnityEngine.UI.Image>();
            vpImg.color = new Color(0f, 0f, 0f, 0.001f); // Transparente pero captura la rueda del mouse en toda el área
            vpImg.raycastTarget = true;

            // 2. Content vertical autoajustable (ContentSizeFitter)
            GameObject contentObj = new GameObject("SavedGamesScrollContent", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(vpObj.transform, false);
            _contentRect = contentObj.GetComponent<RectTransform>();
            _contentRect.anchorMin = new Vector2(0f, 1f);
            _contentRect.anchorMax = new Vector2(1f, 1f);
            _contentRect.pivot = new Vector2(0.5f, 1f);
            _contentRect.anchoredPosition = Vector2.zero;
            _contentRect.sizeDelta = new Vector2(0f, 0f);

            VerticalLayoutGroup contentVlg = contentObj.GetComponent<VerticalLayoutGroup>();
            contentVlg.padding = new RectOffset(2, 4, 2, 6);
            contentVlg.spacing = 8f;
            contentVlg.childAlignment = TextAnchor.UpperCenter;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentObj.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Mover emptySavesStateCard dentro del Content si existe
            if (emptySavesStateCard != null)
            {
                emptySavesStateCard.transform.SetParent(_contentRect, false);
            }

            // 3. Scrollbar lateral derecha (estilizada y arrastrable)
            GameObject sbObj = new GameObject("SavedGamesLateralScrollbar", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Scrollbar));
            sbObj.transform.SetParent(saveSlotsDrawerRoot.transform, false);
            RectTransform sbRt = sbObj.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.anchoredPosition = new Vector2(-2f, 0f);
            sbRt.sizeDelta = new Vector2(10f, 0f);

            _scrollbarTrackBg = sbObj.GetComponent<UnityEngine.UI.Image>();
            _verticalScrollbar = sbObj.GetComponent<UnityEngine.UI.Scrollbar>();
            _verticalScrollbar.direction = UnityEngine.UI.Scrollbar.Direction.BottomToTop;

            GameObject slidingArea = new GameObject("SlidingArea", typeof(RectTransform));
            slidingArea.transform.SetParent(sbObj.transform, false);
            RectTransform saRt = slidingArea.GetComponent<RectTransform>();
            saRt.anchorMin = Vector2.zero;
            saRt.anchorMax = Vector2.one;
            saRt.offsetMin = new Vector2(1f, 2f);
            saRt.offsetMax = new Vector2(-1f, -2f);

            GameObject handleObj = new GameObject("Handle", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            handleObj.transform.SetParent(slidingArea.transform, false);
            RectTransform hRt = handleObj.GetComponent<RectTransform>();
            hRt.anchorMin = Vector2.zero;
            hRt.anchorMax = Vector2.one;
            hRt.offsetMin = Vector2.zero;
            hRt.offsetMax = Vector2.zero;
            _scrollbarHandleImg = handleObj.GetComponent<UnityEngine.UI.Image>();

            _verticalScrollbar.handleRect = hRt;
            _verticalScrollbar.targetGraphic = _scrollbarHandleImg;

            _scrollRect.viewport = _viewportRect;
            _scrollRect.content = _contentRect;
            _scrollRect.verticalScrollbar = _verticalScrollbar;
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            _scrollRect.verticalScrollbarSpacing = 6f;

            _scrollUIConstruida = true;
            AplicarTemaScrollYTarjetas();
        }

        private DynamicSlotRowUI CrearTarjetaPartidaDinamica(int index)
        {
            GameObject row = new GameObject($"PartidaGuardadaRow_{index + 1}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline), typeof(UnityEngine.UI.Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(_contentRect, false);

            LayoutElement rLe = row.GetComponent<LayoutElement>();
            rLe.minHeight = 76f;
            rLe.preferredHeight = 76f;

            UnityEngine.UI.Image bg = row.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Outline outline = row.GetComponent<UnityEngine.UI.Outline>();
            outline.effectDistance = new Vector2(1.2f, -1.2f);

            UnityEngine.UI.Button btn = row.GetComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = bg;
            int capturedIndex = index;
            btn.onClick.AddListener(() => OnSlotEntryClicked(capturedIndex));

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 10, 0, 0);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Franja izquierda de acento
            GameObject stripObj = new GameObject("FranjaAcento", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            stripObj.transform.SetParent(row.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 5f;
            UnityEngine.UI.Image stripImg = stripObj.GetComponent<UnityEngine.UI.Image>();
            stripImg.raycastTarget = false;

            // Columna izquierda: Nombre de Empresa + Propietario / Fecha
            GameObject leftCol = new GameObject("ColumnaIzquierda", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            leftCol.transform.SetParent(row.transform, false);
            leftCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup lVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            lVlg.padding = new RectOffset(2, 4, 10, 10);
            lVlg.spacing = 4f;
            lVlg.childAlignment = TextAnchor.MiddleLeft;
            lVlg.childControlWidth = true;
            lVlg.childControlHeight = true;

            TextMeshProUGUI studioTxt = CrearTexto(leftCol.transform, "StudioName", "Mi Estudio", 16.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            studioTxt.overflowMode = TextOverflowModes.Ellipsis;

            TextMeshProUGUI ownerTxt = CrearTexto(leftCol.transform, "OwnerMeta", "Propietario: Fundador", 11.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            ownerTxt.overflowMode = TextOverflowModes.Ellipsis;

            // Columna derecha: Dinero + Investigación / Fans
            GameObject rightCol = new GameObject("ColumnaDerecha", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            rightCol.transform.SetParent(row.transform, false);
            rightCol.GetComponent<LayoutElement>().preferredWidth = 212f;
            VerticalLayoutGroup rVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rVlg.padding = new RectOffset(4, 2, 10, 10);
            rVlg.spacing = 4f;
            rVlg.childAlignment = TextAnchor.MiddleRight;
            rVlg.childControlWidth = true;
            rVlg.childControlHeight = true;

            TextMeshProUGUI moneyTxt = CrearTexto(rightCol.transform, "Money", "$100,000,000 USD", 15f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            TextMeshProUGUI rpTxt = CrearTexto(rightCol.transform, "ResearchAndFans", "Investigación: 100 PTS", 11f, FontStyles.Normal, TextAlignmentOptions.MidlineRight);

            // Columna de acción: botón individual BORRAR
            GameObject delCol = new GameObject("ColumnaBorrar", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            delCol.transform.SetParent(row.transform, false);
            LayoutElement delColLe = delCol.GetComponent<LayoutElement>();
            delColLe.preferredWidth = 76f;
            delColLe.minWidth = 76f;
            VerticalLayoutGroup dVlg = delCol.GetComponent<VerticalLayoutGroup>();
            dVlg.padding = new RectOffset(0, 0, 19, 19);
            dVlg.childAlignment = TextAnchor.MiddleCenter;
            dVlg.childControlWidth = true;
            dVlg.childControlHeight = true;

            GameObject delBtnObj = new GameObject("BtnBorrarPartida", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            delBtnObj.transform.SetParent(delCol.transform, false);
            UnityEngine.UI.Image delBg = delBtnObj.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Button delBtn = delBtnObj.GetComponent<UnityEngine.UI.Button>();
            delBtn.targetGraphic = delBg;
            delBtn.onClick.AddListener(() => SolicitarBorradoPartida(capturedIndex));

            TextMeshProUGUI delTxt = CrearTexto(delBtnObj.transform, "Label", "BORRAR", 11f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform dTxtRt = delTxt.rectTransform;
            dTxtRt.anchorMin = Vector2.zero;
            dTxtRt.anchorMax = Vector2.one;
            dTxtRt.offsetMin = Vector2.zero;
            dTxtRt.offsetMax = Vector2.zero;

            return new DynamicSlotRowUI
            {
                root = row,
                button = btn,
                bgImage = bg,
                outline = outline,
                leftAccentStrip = stripImg,
                studioNameText = studioTxt,
                ownerMetaText = ownerTxt,
                moneyText = moneyTxt,
                researchFansText = rpTxt,
                deleteButton = delBtn,
                deleteBgImage = delBg,
                deleteButtonText = delTxt
            };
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

            if (!_scrollUIConstruida || _contentRect == null)
            {
                return;
            }

            // Garantizar que existan suficientes tarjetas dinámicas para TODAS las partidas guardadas (sin límite de 5)
            while (_dynamicRows.Count < _cachedSlots.Count)
            {
                _dynamicRows.Add(CrearTarjetaPartidaDinamica(_dynamicRows.Count));
            }

            for (int i = 0; i < _dynamicRows.Count; i++)
            {
                DynamicSlotRowUI row = _dynamicRows[i];
                if (row == null || row.root == null) continue;

                if (i < _cachedSlots.Count)
                {
                    SaveSlotData data = _cachedSlots[i];
                    row.root.SetActive(true);

                    string empresa = string.IsNullOrWhiteSpace(data.studioName) ? "Mi Empresa" : data.studioName;
                    string owner = string.IsNullOrWhiteSpace(data.ownerName) ? "Fundador" : data.ownerName;
                    int ano = data.currentYear >= 2000 ? data.currentYear : 2000;
                    int mes = Mathf.Clamp(data.currentMonth, 1, 12);
                    int dia = data.currentDay >= 1 ? Mathf.Clamp(data.currentDay, 1, 31) : 1;
                    string fechaGuardado = !string.IsNullOrWhiteSpace(data.lastSavedTimestamp) ? $"  •  {data.lastSavedTimestamp}" : "";

                    row.studioNameText.text = empresa;
                    row.ownerMetaText.text = $"Propietario: {owner}  •  {dia:00}/{mes:00}/{ano}{fechaGuardado}";
                    row.moneyText.text = FormatCurrency(data.money);

                    long fansVal = data.fansTotalesEstudio > 0L ? data.fansTotalesEstudio : data.fans;
                    int rpVal = Mathf.Max(0, data.researchPoints);
                    row.researchFansText.text = fansVal > 0L
                        ? $"Investigación: {rpVal:N0} PTS  •  Fans: {FormatCompactNumber(fansVal)}"
                        : $"Investigación: {rpVal:N0} PTS";
                }
                else
                {
                    row.root.SetActive(false);
                }
            }

            AplicarTemaScrollYTarjetas();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRect);
            if (_scrollRect != null)
            {
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void AplicarTemaScrollYTarjetas()
        {
            if (!_scrollUIConstruida) return;

            MenuColorTheme theme = _themeController != null ? _themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            if (_scrollbarTrackBg != null)
            {
                Color track = p.cardLockedBg;
                track.a = 0.65f;
                _scrollbarTrackBg.color = track;
            }

            if (_scrollbarHandleImg != null && _verticalScrollbar != null)
            {
                _scrollbarHandleImg.color = Color.white;
                ColorBlock scb = _verticalScrollbar.colors;
                scb.normalColor = p.topAccentStripColor;
                scb.highlightedColor = p.footerNextBtnHover;
                scb.pressedColor = p.footerNextBtnPressed;
                scb.selectedColor = p.topAccentStripColor;
                scb.colorMultiplier = 1f;
                _verticalScrollbar.colors = scb;
            }

            for (int i = 0; i < _dynamicRows.Count; i++)
            {
                DynamicSlotRowUI row = _dynamicRows[i];
                if (row == null) continue;

                row.bgImage.color = Color.white;
                ColorBlock cb = row.button.colors;
                cb.normalColor = p.cardUnlockedBg;
                cb.highlightedColor = p.cardUnlockedHoverBg;
                cb.pressedColor = p.cardUnlockedPressedBg;
                cb.selectedColor = p.cardUnlockedHoverBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                row.button.colors = cb;

                row.outline.effectColor = p.headerDividerColor;
                row.leftAccentStrip.color = p.topAccentStripColor;
                row.studioNameText.color = p.cardUnlockedTitleText;
                row.ownerMetaText.color = p.cardUnlockedDescText;
                row.moneyText.color = p.topAccentStripColor;
                row.researchFansText.color = p.cardUnlockedDescText;

                if (row.deleteButton != null && row.deleteBgImage != null && row.deleteButtonText != null)
                {
                    Color dangerBg = p.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
                    Color dangerHover = p.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
                    Color dangerPressed = p.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
                    row.deleteBgImage.color = Color.white;
                    ColorBlock dcb = row.deleteButton.colors;
                    dcb.normalColor = dangerBg;
                    dcb.highlightedColor = dangerHover;
                    dcb.pressedColor = dangerPressed;
                    dcb.selectedColor = dangerBg;
                    dcb.colorMultiplier = 1f;
                    dcb.fadeDuration = 0.08f;
                    row.deleteButton.colors = dcb;
                    row.deleteButtonText.color = new Color32(252, 248, 248, 255);
                }
            }

            AplicarTemaConfirmacionBorrado(in p);
        }

        private void AsegurarModalConfirmacionBorrado()
        {
            if (_confirmDeleteRoot != null) return;

            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parent = canvas != null ? canvas.transform : (saveSlotsDrawerRoot != null ? saveSlotsDrawerRoot.transform.parent : transform);

            _confirmDeleteRoot = new GameObject("ModalConfirmarBorradoPartida", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            _confirmDeleteRoot.transform.SetParent(parent, false);
            RectTransform rootRt = _confirmDeleteRoot.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;
            _confirmVeloBg = _confirmDeleteRoot.GetComponent<UnityEngine.UI.Image>();
            _confirmVeloBg.raycastTarget = true;

            GameObject card = new GameObject("VentanaConfirmacion", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
            card.transform.SetParent(_confirmDeleteRoot.transform, false);
            RectTransform cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.pivot = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(460f, 224f);
            _confirmCardBg = card.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Outline outl = card.GetComponent<UnityEngine.UI.Outline>();
            outl.effectDistance = new Vector2(1.5f, -1.5f);
            outl.effectColor = new Color(1f, 1f, 1f, 0.16f);

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            _confirmTopStrip = strip.GetComponent<UnityEngine.UI.Image>();
            _confirmTopStrip.raycastTarget = false;

            GameObject body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(card.transform, false);
            RectTransform bRt = body.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.offsetMin = new Vector2(22f, 18f);
            bRt.offsetMax = new Vector2(-22f, -18f);

            VerticalLayoutGroup vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _confirmTitleText = CrearTexto(body.transform, "Titulo", "¿ELIMINAR PARTIDA PERMANENTEMENTE?", 16f, FontStyles.Bold, TextAlignmentOptions.Center);
            _confirmTitleText.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            _confirmMessageText = CrearTexto(body.transform, "Mensaje", "", 13f, FontStyles.Normal, TextAlignmentOptions.Center);
            _confirmMessageText.textWrappingMode = TextWrappingModes.Normal;
            _confirmMessageText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject btnRow = new GameObject("Botones", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            btnRow.transform.SetParent(body.transform, false);
            btnRow.GetComponent<LayoutElement>().preferredHeight = 40f;
            HorizontalLayoutGroup bHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 12f;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = true;
            bHlg.childForceExpandHeight = true;

            CrearBotonConfirmacion(btnRow.transform, "BtnCancelar", "CANCELAR", CerrarConfirmacionBorrado,
                out _confirmCancelBtn, out _confirmCancelBg, out _confirmCancelText);
            CrearBotonConfirmacion(btnRow.transform, "BtnEliminar", "ELIMINAR", ConfirmarBorradoPartida,
                out _confirmDeleteBtn, out _confirmDeleteBg, out _confirmDeleteText);

            _confirmDeleteRoot.SetActive(false);
        }

        private void CrearBotonConfirmacion(
            Transform parent,
            string nombre,
            string etiqueta,
            Action onClick,
            out UnityEngine.UI.Button btn,
            out UnityEngine.UI.Image bg,
            out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            go.transform.SetParent(parent, false);
            bg = go.GetComponent<UnityEngine.UI.Image>();
            btn = go.GetComponent<UnityEngine.UI.Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick?.Invoke());

            txt = CrearTexto(go.transform, "Label", etiqueta, 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform rt = txt.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private void AplicarTemaConfirmacionBorrado(in GameCreationModalPalette p)
        {
            if (_confirmDeleteRoot == null) return;

            Color velo = p.backdropVeilColor;
            velo.a = Mathf.Max(velo.a, 0.75f);
            _confirmVeloBg.color = velo;
            _confirmCardBg.color = p.modalPanelBackground;

            Color dangerBg = p.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
            Color dangerHover = p.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
            Color dangerPressed = p.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
            Color dangerText = new Color32(252, 248, 248, 255);

            _confirmTopStrip.color = dangerBg;
            _confirmTitleText.color = p.headerTitleColor;
            _confirmMessageText.color = p.headerSubtitleColor;

            _confirmCancelBg.color = Color.white;
            ColorBlock ccb = _confirmCancelBtn.colors;
            ccb.normalColor = p.footerBackBtnBg;
            ccb.highlightedColor = p.footerBackBtnHover;
            ccb.pressedColor = p.footerBackBtnPressed;
            ccb.selectedColor = p.footerBackBtnBg;
            ccb.colorMultiplier = 1f;
            _confirmCancelBtn.colors = ccb;
            _confirmCancelText.color = p.footerBackBtnText;

            _confirmDeleteBg.color = Color.white;
            ColorBlock dcb = _confirmDeleteBtn.colors;
            dcb.normalColor = dangerBg;
            dcb.highlightedColor = dangerHover;
            dcb.pressedColor = dangerPressed;
            dcb.selectedColor = dangerBg;
            dcb.colorMultiplier = 1f;
            _confirmDeleteBtn.colors = dcb;
            _confirmDeleteText.color = dangerText;
        }

        private void SolicitarBorradoPartida(int index)
        {
            if (index < 0 || index >= _cachedSlots.Count) return;

            _slotPendienteBorrado = _cachedSlots[index];
            AsegurarModalConfirmacionBorrado();

            string empresa = string.IsNullOrWhiteSpace(_slotPendienteBorrado.studioName) ? "Mi Empresa" : _slotPendienteBorrado.studioName;
            string owner = string.IsNullOrWhiteSpace(_slotPendienteBorrado.ownerName) ? "Fundador" : _slotPendienteBorrado.ownerName;
            int dia = _slotPendienteBorrado.currentDay >= 1 ? Mathf.Clamp(_slotPendienteBorrado.currentDay, 1, 31) : 1;
            int mes = Mathf.Clamp(_slotPendienteBorrado.currentMonth, 1, 12);
            int ano = _slotPendienteBorrado.currentYear >= 2000 ? _slotPendienteBorrado.currentYear : 2000;

            _confirmMessageText.text =
                $"¿Seguro que deseas borrar permanentemente la partida <b>{empresa}</b>?\n" +
                $"Propietario: {owner}  •  Fecha: {dia:00}/{mes:00}/{ano}\n" +
                $"Se eliminarán por completo todos sus datos y no podrá recuperarse.";

            _confirmDeleteRoot.SetActive(true);
            _confirmDeleteRoot.transform.SetAsLastSibling();
            AplicarTemaScrollYTarjetas();
        }

        private void CerrarConfirmacionBorrado()
        {
            _slotPendienteBorrado = null;
            if (_confirmDeleteRoot != null)
            {
                _confirmDeleteRoot.SetActive(false);
            }
        }

        private void ConfirmarBorradoPartida()
        {
            SaveSlotData objetivo = _slotPendienteBorrado;
            CerrarConfirmacionBorrado();
            if (objetivo == null) return;

            SaveSystemManager.DeleteSaveSlot(objetivo);
            RefreshSaveSlots();
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string texto, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_uiFont != null) tmp.font = _uiFont;
            tmp.text = texto;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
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
