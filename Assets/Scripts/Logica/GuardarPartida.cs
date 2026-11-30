using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla el menú desplegable del botón circular inferior izquierdo de 3 rayas (≡)
    /// con sus dos opciones ("Guardar Partida" y "Volver al Menú"), así como la interfaz
    /// y lógica de guardado/sobrescritura de partidas en ranuras ocupadas o en un nuevo espacio.
    /// </summary>
    public class GuardarPartida : MonoBehaviour
    {
        public const int MaxRanurasVisibles = 5;

        [Header("Botón Circular 3 Rayas y Menú Desplegable (Esquina Inferior Izquierda)")]
        [SerializeField] private Button botonMenuTresRayas;
        [SerializeField] private GameObject menuDesplegableRoot;
        [SerializeField] private CanvasGroup menuDesplegableCanvasGroup;
        [SerializeField] private Image menuDesplegableFondoImage;
        [SerializeField] private Outline menuDesplegableBordeOutline;
        [SerializeField] private Button botonOpcionGuardarPartida;
        [SerializeField] private Image botonOpcionGuardarFondoImage;
        [SerializeField] private TextMeshProUGUI botonOpcionGuardarTexto;
        [SerializeField] private Button botonOpcionVolverAlMenu;
        [SerializeField] private Image botonOpcionVolverFondoImage;
        [SerializeField] private TextMeshProUGUI botonOpcionVolverTexto;

        [Header("Panel de Guardado de Partidas (Mismo diseño que Cargar Partida)")]
        [SerializeField] private GameObject panelGuardarPartidaRoot;
        [SerializeField] private CanvasGroup panelGuardarPartidaCanvasGroup;
        [SerializeField] private Image panelGuardarVeloImage;
        [SerializeField] private Image panelGuardarTarjetaImage;
        [SerializeField] private Image panelGuardarFranjaSuperiorImage;
        [SerializeField] private Image panelGuardarCabeceraSurfaceImage;
        [SerializeField] private TextMeshProUGUI cabeceraSubtituloSuperiorText;
        [SerializeField] private TextMeshProUGUI cabeceraTituloPrincipalText;
        [SerializeField] private TextMeshProUGUI cabeceraEstadoContadorText;
        [SerializeField] private SaveSlotEntryBinding[] ranurasGuardadoUI = Array.Empty<SaveSlotEntryBinding>();
        [SerializeField] private Button botonCerrarPanelGuardar;
        [SerializeField] private Image botonCerrarPanelGuardarImage;
        [SerializeField] private TextMeshProUGUI botonCerrarPanelGuardarTexto;

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private SaveSlotChecker saveSlotChecker;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private MainMenuController mainMenuController;

        private readonly List<SaveSlotData> _partidasCargadas = new List<SaveSlotData>();
        private bool _menuDesplegableAbierto;
        private bool _panelGuardarAbierto;

        public bool MenuDesplegableAbierto => _menuDesplegableAbierto;
        public bool PanelGuardarAbierto => _panelGuardarAbierto;

        private void Awake()
        {
            ResolverReferencias();
            ConfigurarBotones();
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();
            AplicarTemaVisual();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void Update()
        {
            if (!_menuDesplegableAbierto && !_panelGuardarAbierto)
            {
                return;
            }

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
                if (_panelGuardarAbierto)
                {
                    CerrarPanelGuardarPartida();
                }
                else if (_menuDesplegableAbierto)
                {
                    EstablecerMenuDesplegableAbierto(false);
                }
            }
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>();
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }
            if (saveSlotChecker == null)
            {
                saveSlotChecker = GetComponent<SaveSlotChecker>() ?? FindAnyObjectByType<SaveSlotChecker>();
            }
            if (themeController == null)
            {
                themeController = GetComponent<MenuThemeController>() ?? FindAnyObjectByType<MenuThemeController>();
            }
            if (mainMenuController == null)
            {
                mainMenuController = GetComponent<MainMenuController>() ?? FindAnyObjectByType<MainMenuController>();
            }
        }

        private void ConfigurarBotones()
        {
            if (botonMenuTresRayas != null)
            {
                botonMenuTresRayas.onClick.RemoveAllListeners();
                botonMenuTresRayas.onClick.AddListener(AlternarMenuDesplegable);
            }

            if (botonOpcionGuardarPartida != null)
            {
                botonOpcionGuardarPartida.onClick.RemoveAllListeners();
                botonOpcionGuardarPartida.onClick.AddListener(OnBotonGuardarPartidaClicked);
            }

            if (botonOpcionVolverAlMenu != null)
            {
                botonOpcionVolverAlMenu.onClick.RemoveAllListeners();
                botonOpcionVolverAlMenu.onClick.AddListener(OnBotonVolverAlMenuClicked);
            }

            if (botonCerrarPanelGuardar != null)
            {
                botonCerrarPanelGuardar.onClick.RemoveAllListeners();
                botonCerrarPanelGuardar.onClick.AddListener(CerrarPanelGuardarPartida);
            }

            if (ranurasGuardadoUI != null)
            {
                for (int i = 0; i < ranurasGuardadoUI.Length; i++)
                {
                    int slotIndex = i;
                    SaveSlotEntryBinding entry = ranurasGuardadoUI[i];
                    if (entry != null && entry.selectSlotButton != null)
                    {
                        entry.selectSlotButton.onClick.RemoveAllListeners();
                        entry.selectSlotButton.onClick.AddListener(() => GuardarOSobrescribirEnRanura(slotIndex));
                    }
                }
            }
        }

        /// <summary>
        /// Abre o cierra el pequeño menú desplegable de 2 botones ("Guardar Partida" y "Volver al Menú").
        /// </summary>
        public void AlternarMenuDesplegable()
        {
            if (_panelGuardarAbierto)
            {
                CerrarPanelGuardarPartida();
            }
            EstablecerMenuDesplegableAbierto(!_menuDesplegableAbierto);
        }

        public void EstablecerMenuDesplegableAbierto(bool abierto)
        {
            _menuDesplegableAbierto = abierto;

            if (menuDesplegableRoot != null)
            {
                menuDesplegableRoot.SetActive(abierto);
            }

            if (menuDesplegableCanvasGroup != null)
            {
                menuDesplegableCanvasGroup.alpha = abierto ? 1f : 0f;
                menuDesplegableCanvasGroup.interactable = abierto;
                menuDesplegableCanvasGroup.blocksRaycasts = abierto;
            }

            if (abierto)
            {
                AplicarTemaVisual();
            }
        }

        /// <summary>
        /// 1er botón del menú desplegable: cierra el desplegable y abre el menú de ranuras para Guardar / Sobrescribir.
        /// </summary>
        public void OnBotonGuardarPartidaClicked()
        {
            EstablecerMenuDesplegableAbierto(false);
            AbrirPanelGuardarPartida();
        }

        /// <summary>
        /// 2do botón del menú desplegable: cierra el desplegable y regresa al Menú Principal.
        /// </summary>
        public void OnBotonVolverAlMenuClicked()
        {
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();

            if (studioHudController != null)
            {
                studioHudController.ConfirmarVolverAlMenuPrincipal();
            }
            else if (mainMenuController != null)
            {
                mainMenuController.ReturnToMainMenu();
            }
        }

        /// <summary>
        /// Abre la interfaz de ranuras de guardado (mismo diseño que Cargar Partida),
        /// permitiendo sobrescribir una partida existente o guardar en un nuevo espacio libre.
        /// </summary>
        public void AbrirPanelGuardarPartida()
        {
            ResolverReferencias();
            _panelGuardarAbierto = true;

            if (panelGuardarPartidaRoot != null)
            {
                panelGuardarPartidaRoot.SetActive(true);
                panelGuardarPartidaRoot.transform.SetAsLastSibling();
            }

            if (panelGuardarPartidaCanvasGroup != null)
            {
                panelGuardarPartidaCanvasGroup.alpha = 1f;
                panelGuardarPartidaCanvasGroup.interactable = true;
                panelGuardarPartidaCanvasGroup.blocksRaycasts = true;
            }

            RefrescarRanurasParaGuardar();
            AplicarTemaVisual();
        }

        public void CerrarPanelGuardarPartida()
        {
            _panelGuardarAbierto = false;

            if (panelGuardarPartidaCanvasGroup != null)
            {
                panelGuardarPartidaCanvasGroup.alpha = 0f;
                panelGuardarPartidaCanvasGroup.interactable = false;
                panelGuardarPartidaCanvasGroup.blocksRaycasts = false;
            }

            if (panelGuardarPartidaRoot != null)
            {
                panelGuardarPartidaRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Carga las partidas actuales desde SaveSystemManager y rellena las 5 tarjetas:
        /// - Las ranuras ocupadas muestran los datos actuales y permiten sobrescribir.
        /// - Las ranuras libres muestran "+ NUEVO ESPACIO DE GUARDADO" para crear un archivo nuevo.
        /// </summary>
        public void RefrescarRanurasParaGuardar(string mensajeConfirmacion = null)
        {
            _partidasCargadas.Clear();
            List<SaveSlotData> existentes = SaveSystemManager.LoadAllSaveSlots();
            if (existentes != null)
            {
                _partidasCargadas.AddRange(existentes);
            }

            if (cabeceraSubtituloSuperiorText != null)
            {
                cabeceraSubtituloSuperiorText.text = "SOBRESCRIBE UN ESPACIO OCUPADO O ELIGE UNO NUEVO";
            }

            if (cabeceraTituloPrincipalText != null)
            {
                cabeceraTituloPrincipalText.text = "GUARDAR PARTIDA";
            }

            if (cabeceraEstadoContadorText != null)
            {
                cabeceraEstadoContadorText.text = !string.IsNullOrEmpty(mensajeConfirmacion)
                    ? mensajeConfirmacion
                    : $"OCUPADOS: {Mathf.Min(_partidasCargadas.Count, MaxRanurasVisibles)} / {MaxRanurasVisibles}";
            }

            if (ranurasGuardadoUI == null)
            {
                return;
            }

            for (int i = 0; i < ranurasGuardadoUI.Length; i++)
            {
                SaveSlotEntryBinding binding = ranurasGuardadoUI[i];
                if (binding == null || binding.rowRoot == null)
                {
                    continue;
                }

                // Siempre mostramos las 5 ranuras: ocupadas primero y espacios nuevos después
                binding.rowRoot.SetActive(true);

                bool estaOcupada = i < _partidasCargadas.Count;
                TextMeshProUGUI ownerLabel = binding.ownerNameText != null ? binding.ownerNameText : binding.yearAndDealText;
                TextMeshProUGUI researchLabel = binding.researchPointsText != null ? binding.researchPointsText : binding.fansText;

                if (estaOcupada)
                {
                    SaveSlotData data = _partidasCargadas[i];
                    string nombreEstudio = string.IsNullOrWhiteSpace(data.studioName) ? "Mi Empresa" : data.studioName;
                    string nombrePropietario = string.IsNullOrWhiteSpace(data.ownerName) ? "Fundador" : data.ownerName;
                    long dinero = data.money > 0 ? data.money : StudioHUDController.StartingMoneyMxn;
                    int puntosInv = data.researchPoints >= 0 ? data.researchPoints : StudioHUDController.StartingResearchPoints;

                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = $"{nombreEstudio}  <size=12>(Espacio #{i + 1} • Sobrescribir)</size>";
                    }

                    if (ownerLabel != null)
                    {
                        ownerLabel.text = $"Propietario: {nombrePropietario}   •   Año {data.currentYear}";
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.text = SaveSlotChecker.FormatCurrency(dinero);
                    }

                    if (researchLabel != null)
                    {
                        researchLabel.text = $"Investigación: {puntosInv:N0} PTS";
                    }
                }
                else
                {
                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = $"+ NUEVO ESPACIO  <size=12>(#{i + 1})</size>";
                    }

                    if (ownerLabel != null)
                    {
                        ownerLabel.text = "Espacio disponible • Clic para guardar aquí";
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.text = "ESPACIO LIBRE";
                    }

                    if (researchLabel != null)
                    {
                        researchLabel.text = "Crear nuevo archivo .json";
                    }
                }
            }
        }

        /// <summary>
        /// Guarda los datos actuales del estudio en la ranura seleccionada:
        /// - Si la ranura ya está ocupada, sobrescribe su mismo slotId.
        /// - Si es un espacio nuevo, crea un nuevo slotId y lo guarda en disco.
        /// </summary>
        public void GuardarOSobrescribirEnRanura(int slotIndex)
        {
            ResolverReferencias();

            bool esSobrescritura = slotIndex >= 0 && slotIndex < _partidasCargadas.Count;
            string targetSlotId = esSobrescritura && !string.IsNullOrWhiteSpace(_partidasCargadas[slotIndex].slotId)
                ? _partidasCargadas[slotIndex].slotId
                : $"slot_{slotIndex + 1}_{DateTime.Now:yyyyMMdd_HHmmss_fff}";

            SaveSlotData datosActuales = ConstruirDatosPartidaActual(targetSlotId);
            string rutaGuardada = SaveSystemManager.WriteSaveSlot(datosActuales);

            string accionTexto = esSobrescritura
                ? $"¡SOBRESCRITO EN ESPACIO #{slotIndex + 1}!"
                : $"¡GUARDADO EN NUEVO ESPACIO #{slotIndex + 1}!";

            Debug.Log($"[GuardarPartida] {accionTexto} Estudio: '{datosActuales.studioName}', Propietario: '{datosActuales.ownerName}', Capital: ${datosActuales.money:N0} USD, Investigación: {datosActuales.researchPoints} PTS -> Archivo: {rutaGuardada}");

            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
            }

            RefrescarRanurasParaGuardar(accionTexto);
            AplicarTemaVisual();
        }

        private SaveSlotData ConstruirDatosPartidaActual(string slotId)
        {
            string owner = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.OwnerName)
                ? studioHudController.OwnerName
                : "Alex Mercer";

            string company = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName
                : "NovaByte Studios";

            long money = studioHudController != null
                ? studioHudController.CurrentMoneyMxn
                : StudioHUDController.StartingMoneyMxn;

            int research = studioHudController != null
                ? studioHudController.CurrentResearchPoints
                : StudioHUDController.StartingResearchPoints;

            long fans = studioHudController != null
                ? studioHudController.CurrentFans
                : 0L;

            string activeProj = (studioHudController != null && studioHudController.HasActiveProject)
                ? studioHudController.ActiveProjectTitle
                : "";

            float activeProg = (studioHudController != null && studioHudController.HasActiveProject)
                ? studioHudController.ActiveProjectProgress01
                : 0f;

            int year = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            int month = timeControlManager != null ? timeControlManager.CurrentMonth : 1;

            return new SaveSlotData
            {
                slotId = slotId,
                ownerName = owner,
                studioName = company,
                currentYear = year,
                currentMonth = month,
                money = money,
                researchPoints = research,
                fans = fans,
                activeProjectName = activeProj,
                activeProjectProgress = activeProg,
                activeDeal = "Oficina Independiente",
                lastSavedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            AplicarTemaVisual();
        }

        public void AplicarTemaVisual()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);

            // 1. Estilo del pequeño menú desplegable (esquina inferior izquierda)
            if (menuDesplegableFondoImage != null)
            {
                menuDesplegableFondoImage.color = palette.modalPanelBackground;
            }

            if (menuDesplegableBordeOutline != null)
            {
                menuDesplegableBordeOutline.effectColor = palette.topAccentStripColor;
            }

            // 1er botón: Guardar Partida (destacado con acento naranja/ámbar)
            StyleDropdownButton(
                botonOpcionGuardarPartida,
                botonOpcionGuardarFondoImage,
                botonOpcionGuardarTexto,
                palette.footerNextBtnBg,
                palette.footerNextBtnHover,
                palette.footerNextBtnPressed,
                palette.footerNextBtnText);

            // 2do botón: Volver al Menú (estilo secundario limpio)
            StyleDropdownButton(
                botonOpcionVolverAlMenu,
                botonOpcionVolverFondoImage,
                botonOpcionVolverTexto,
                palette.footerBackBtnBg,
                palette.footerBackBtnHover,
                palette.footerBackBtnPressed,
                palette.footerBackBtnText);

            // 2. Estilo del panel de Guardado de Partidas (mismo acabado translúcido que Continuar Juego)
            if (panelGuardarVeloImage != null)
            {
                panelGuardarVeloImage.color = palette.backdropVeilColor;
            }

            if (panelGuardarTarjetaImage != null)
            {
                panelGuardarTarjetaImage.color = palette.modalPanelBackground;
            }

            if (panelGuardarFranjaSuperiorImage != null)
            {
                panelGuardarFranjaSuperiorImage.color = palette.topAccentStripColor;
            }

            if (panelGuardarCabeceraSurfaceImage != null)
            {
                panelGuardarCabeceraSurfaceImage.color = palette.cardUnlockedBg;
            }

            if (cabeceraSubtituloSuperiorText != null)
            {
                cabeceraSubtituloSuperiorText.color = palette.topAccentStripColor;
            }

            if (cabeceraTituloPrincipalText != null)
            {
                cabeceraTituloPrincipalText.color = palette.headerTitleColor;
            }

            if (cabeceraEstadoContadorText != null)
            {
                cabeceraEstadoContadorText.color = palette.topAccentStripColor;
            }

            if (ranurasGuardadoUI != null)
            {
                for (int i = 0; i < ranurasGuardadoUI.Length; i++)
                {
                    SaveSlotEntryBinding binding = ranurasGuardadoUI[i];
                    if (binding == null || binding.rowRoot == null) continue;

                    bool ocupada = i < _partidasCargadas.Count;
                    Image rowImg = binding.rowRoot.GetComponent<Image>();
                    if (rowImg != null) rowImg.color = Color.white;

                    if (binding.selectSlotButton != null)
                    {
                        ColorBlock cb = binding.selectSlotButton.colors;
                        cb.normalColor = ocupada ? palette.cardUnlockedBg : palette.cardLockedBg;
                        cb.highlightedColor = palette.cardUnlockedHoverBg;
                        cb.pressedColor = palette.cardUnlockedPressedBg;
                        cb.selectedColor = ocupada ? palette.cardUnlockedBg : palette.cardLockedBg;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        binding.selectSlotButton.colors = cb;
                    }

                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.color = ocupada ? palette.cardUnlockedTitleText : palette.topAccentStripColor;
                    }

                    TextMeshProUGUI ownerLabel = binding.ownerNameText != null ? binding.ownerNameText : binding.yearAndDealText;
                    if (ownerLabel != null)
                    {
                        ownerLabel.color = palette.cardUnlockedDescText;
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.color = palette.topAccentStripColor;
                    }

                    TextMeshProUGUI researchLabel = binding.researchPointsText != null ? binding.researchPointsText : binding.fansText;
                    if (researchLabel != null)
                    {
                        researchLabel.color = palette.cardUnlockedDescText;
                    }
                }
            }

            StyleDropdownButton(
                botonCerrarPanelGuardar,
                botonCerrarPanelGuardarImage,
                botonCerrarPanelGuardarTexto,
                palette.footerBackBtnBg,
                palette.footerBackBtnHover,
                palette.footerBackBtnPressed,
                palette.footerBackBtnText);
        }

        private static void StyleDropdownButton(
            Button btn,
            Image bgImg,
            TextMeshProUGUI label,
            Color normalBg,
            Color hoverBg,
            Color pressedBg,
            Color textCol)
        {
            if (bgImg != null)
            {
                bgImg.color = Color.white;
            }

            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normalBg;
                cb.highlightedColor = hoverBg;
                cb.pressedColor = pressedBg;
                cb.selectedColor = normalBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }

            if (label != null)
            {
                label.color = textCol;
            }
        }
    }
}
