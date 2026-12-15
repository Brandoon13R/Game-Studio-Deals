using System;
using GameStudioDeals.UI.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Controls the Studio Gameplay HUD created once a company is founded:
    /// - Grants 100,000,000 MXN and 100 Research Points on new company creation.
    /// - Top-Left: Money (MXN) and Research Points side by side.
    /// - Top-Center: Active Video Game project name & progress, or "Sin proyecto" when idle.
    /// - Top-Right: Company Name and Fans count side by side.
    /// - Background: Default theme background with the 3D Programmer Office and static character at a computer.
    /// </summary>
    public class StudioHUDController : MonoBehaviour
    {
        public const long StartingMoneyMxn = 100_000_000L;
        public const int StartingResearchPoints = 100;

        [Header("Top-Left HUD: Money (MXN) & Research Points")]
        [SerializeField] private TextMeshProUGUI moneyText;
        [SerializeField] private TextMeshProUGUI researchPointsText;

        [Header("Top-Center HUD: Active Project & Progress")]
        [SerializeField] private TextMeshProUGUI projectNameText;
        [SerializeField] private TextMeshProUGUI projectProgressPercentText;
        [SerializeField] private GameObject projectProgressBarContainer;
        [SerializeField] private RectTransform projectProgressBarFillRect;

        [Header("Top-Right HUD: Company Name & Fans")]
        [SerializeField] private TextMeshProUGUI companyNameText;
        [SerializeField] private TextMeshProUGUI fansText;

        [Header("3D Programmer Office & Backdrop Switching")]
        [SerializeField] private GameObject programmerOffice3DRoot;
        [SerializeField] private GameObject staticMenuCenterBackdrop;
        [SerializeField] private GameObject redundantBottomFooterBand;
        [SerializeField] private Camera mainCamera;

        [Header("Stage E Gameplay HUD & Time Controllers")]
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private TimeControlManager timeControlManager;

        [Header("Bottom HUD: Create Game Action (+)")]
        [SerializeField] private Button createGameButton;

        [Header("Optional Navigation")]
        [SerializeField] private Button returnToMainMenuButton;
        [SerializeField] private MainMenuController mainMenuController;

        public event Action OnCreateGameRequested;
        public event Action<long> OnFansEstudioCambiados;

        private string _ownerName = "Fundador";
        private string _companyName = "Mi Estudio";
        private long _currentMoneyMxn = StartingMoneyMxn;
        private int _currentResearchPoints = StartingResearchPoints;
        private string _estadoInvestigacionHud = "I+D: Libre (CEO)";
        private long _currentFans = 0L;
        private bool _hasActiveProject = false;
        private string _activeProjectTitle = "";
        private float _activeProjectProgress01 = 0f;

        public string OwnerName => _ownerName;
        public string CompanyName => _companyName;
        public long CurrentMoneyMxn => _currentMoneyMxn;
        public int CurrentResearchPoints => _currentResearchPoints;
        public long CurrentFans => _currentFans;
        public long FansTotalesEstudio => _currentFans;
        public bool HasActiveProject => _hasActiveProject;
        public string ActiveProjectTitle => _activeProjectTitle;
        public float ActiveProjectProgress01 => _activeProjectProgress01;

        private void Awake()
        {
            if (returnToMainMenuButton != null)
            {
                returnToMainMenuButton.onClick.RemoveAllListeners();
                returnToMainMenuButton.onClick.AddListener(OnReturnToMainMenuClicked);
            }

            if (createGameButton != null)
            {
                createGameButton.onClick.RemoveAllListeners();
                createGameButton.onClick.AddListener(OnCreateGameButtonClicked);
            }
        }

        /// <summary>
        /// Placeholder handler for the bottom circular '+' button to start creating a new video game.
        /// </summary>
        public void OnCreateGameButtonClicked()
        {
            Debug.Log($"[StudioHUDController] Botón '+' (Crear Videojuego) presionado en {_companyName}.");
            OnCreateGameRequested?.Invoke();
        }

        /// <summary>
        /// Initializes the newly created company with 100,000,000 MXN, 100 Research Points,
        /// 0 Fans, and "Sin proyecto" state, and activates the 3D Programmer Office background.
        /// </summary>
        public void InitializeNewCompany(string ownerName, string companyName, EspecialidadCEO especialidadCEO = EspecialidadCEO.Programador)
        {
            LimpiarDesarrolloYSesionActiva(pausarReloj: false);
            GuardarPartida.ReiniciarTodosLosDesbloqueos();

            // Generar 10 temáticas y 10 géneros desbloqueados aleatoriamente y ordenados primero para cada nueva partida
            TematicasJuegos gestorTematicas = FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (gestorTematicas != null)
            {
                gestorTematicas.GenerarDesbloqueosAleatoriosNuevaPartida();
            }

            GenerosJuegos gestorGeneros = FindAnyObjectByType<GenerosJuegos>(FindObjectsInactive.Include);
            if (gestorGeneros != null)
            {
                gestorGeneros.GenerarDesbloqueosAleatoriosNuevaPartida();
            }

            VideoJuegos gestorVideoJuegos = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (gestorVideoJuegos != null)
            {
                gestorVideoJuegos.ReiniciarParaNuevaPartida();
            }

            Exclusividad gestorExcl = FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            if (gestorExcl != null)
            {
                gestorExcl.ReiniciarParaNuevaPartida();
            }

            GotyJuego gestorGoty = FindAnyObjectByType<GotyJuego>(FindObjectsInactive.Include);
            if (gestorGoty != null)
            {
                gestorGoty.ReiniciarParaNuevaPartida();
            }

            VentasMensualesJuego gestorVentas = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            if (gestorVentas != null)
            {
                gestorVentas.ReiniciarParaNuevaPartida();
            }

            JuegosEmpresas gestorJuegosEmp = FindAnyObjectByType<JuegosEmpresas>(FindObjectsInactive.Include);
            if (gestorJuegosEmp != null)
            {
                gestorJuegosEmp.ReiniciarParaNuevaPartida();
                gestorJuegosEmp.SincronizarFechaInicial(new FechaMercado(1, 1, 2000));
            }

            _ownerName = string.IsNullOrWhiteSpace(ownerName) ? "Alex Mercer" : ownerName.Trim();
            _companyName = string.IsNullOrWhiteSpace(companyName) ? "NovaByte Studios" : companyName.Trim();
            _currentMoneyMxn = SistemaBarrasDesarrollo.CalcularCapitalInicialConEspecialidad(StartingMoneyMxn, especialidadCEO);
            _currentResearchPoints = StartingResearchPoints;
            _estadoInvestigacionHud = "I+D: Libre (CEO)";
            _currentFans = 0L;

            SistemaInvestigacion gestorInv = FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
            if (gestorInv != null)
            {
                gestorInv.EstablecerEspecialidadCEO(especialidadCEO);
            }

            SetOffice3DVisible(true);
            RefreshTopBarMetrics();
            SetNoActiveProject();

            if (timeControlManager != null)
            {
                timeControlManager.InitializeCalendar(1, 1, 2000, TimeControlManager.TimeSpeedState.Speed1x);
            }

            // Cada nueva partida mantiene las 4 primordiales y rota las empresas aleatorias
            EmpresasConsolas gestorEmpresas = FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            if (gestorEmpresas != null)
            {
                gestorEmpresas.GenerarEmpresasParaNuevaPartida();
            }

            // Reiniciar sistema de anuncios anti-spam y emitir anuncio de inauguración del estudio en el Día 1 (01/01/2000)
            GameObject hostAnuncios = gameHudController != null ? gameHudController.gameObject : gameObject;
            EmpresaJugador empresaJugador = FindAnyObjectByType<EmpresaJugador>(FindObjectsInactive.Include);
            if (empresaJugador == null)
            {
                empresaJugador = hostAnuncios.AddComponent<EmpresaJugador>();
            }
            empresaJugador.IniciarNuevaEmpresa(
                _ownerName,
                _companyName,
                new FechaCalendario(1, 1, 2000),
                _currentMoneyMxn,
                _currentResearchPoints,
                _currentFans);

            Anuncios gestorAnuncios = FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            if (gestorAnuncios == null)
            {
                gestorAnuncios = hostAnuncios.AddComponent<Anuncios>();
            }
            InterfazAnuncios interfazAnuncios = FindAnyObjectByType<InterfazAnuncios>(FindObjectsInactive.Include);
            if (interfazAnuncios == null)
            {
                interfazAnuncios = hostAnuncios.AddComponent<InterfazAnuncios>();
            }
            interfazAnuncios.ReiniciarYCerrar();
            RegistroAnuncio anuncioInicio = gestorAnuncios.IniciarNuevaPartida(_companyName, _ownerName, new FechaCalendario(1, 1, 2000));
            if (anuncioInicio != null)
            {
                interfazAnuncios.EncolarAnuncio(anuncioInicio);
            }
            if (gameHudController != null)
            {
                gameHudController.CloseFeatureModal();
                gameHudController.ApplySavedThemeImmediate();
            }
        }

        /// <summary>
        /// Initializes the Studio HUD from an existing saved slot.
        /// </summary>
        public void LoadFromSaveSlot(SaveSlotData slot)
        {
            if (slot == null)
            {
                InitializeNewCompany("Alex Mercer", "NovaByte Studios");
                return;
            }

            LimpiarDesarrolloYSesionActiva(pausarReloj: false);

            _ownerName = string.IsNullOrWhiteSpace(slot.ownerName) ? "Alex Mercer" : slot.ownerName;
            _companyName = string.IsNullOrWhiteSpace(slot.studioName) ? "NovaByte Studios" : slot.studioName;
            _currentMoneyMxn = slot.money;
            _currentResearchPoints = Math.Max(0, slot.researchPoints);
            long fansGuardados = slot.fansTotalesEstudio > 0L ? slot.fansTotalesEstudio : slot.fans;
            _currentFans = Math.Max(0L, fansGuardados);

            SetOffice3DVisible(true);
            RefreshTopBarMetrics();
            SetNoActiveProject();

            int year = slot.currentYear >= 2000 ? slot.currentYear : 2000;
            int month = Mathf.Clamp(slot.currentMonth, 1, 12);
            int day = slot.currentDay >= 1 ? Mathf.Clamp(slot.currentDay, 1, 31) : 1;

            if (timeControlManager != null)
            {
                timeControlManager.InitializeCalendar(day, month, year, TimeControlManager.TimeSpeedState.Speed1x);

                JuegosEmpresas gestorJuegosEmp = FindAnyObjectByType<JuegosEmpresas>(FindObjectsInactive.Include);
                if (gestorJuegosEmp != null)
                {
                    gestorJuegosEmp.ReiniciarParaNuevaPartida();
                    gestorJuegosEmp.SincronizarFechaInicial(new FechaMercado(day, month, year));
                }
            }

            EmpresasConsolas gestorEmpresas = FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            if (gestorEmpresas != null)
            {
                gestorEmpresas.RestaurarEmpresasDePartida(slot.idsEmpresasConsolas);
            }
            if (gameHudController != null)
            {
                gameHudController.CloseFeatureModal();
                gameHudController.ApplySavedThemeImmediate();
            }

            GuardarPartida.ReiniciarTodosLosDesbloqueos();
            GuardarPartida gestorGuardado = FindAnyObjectByType<GuardarPartida>(FindObjectsInactive.Include);
            if (gestorGuardado != null)
            {
                gestorGuardado.CargarDesbloqueosGuardados(slot.slotId, slot.idsDesbloqueados);
            }

            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (vj != null)
            {
                vj.ReiniciarParaNuevaPartida();
                if (!string.IsNullOrWhiteSpace(slot.datosResenasJson))
                {
                    try
                    {
                        DatosPersistenciaResenas datosRes = JsonUtility.FromJson<DatosPersistenciaResenas>(slot.datosResenasJson);
                        vj.HistorialResenas.ImportarDatos(datosRes);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[StudioHUDController] No se pudo restaurar historial de reseñas: {ex.Message}");
                    }
                }
            }

            // Restaurar estado completo de la empresa del jugador conectado a:
            // juegos desarrollados, juego en desarrollo, ciclosVentasActivos (6 meses),
            // contratosExclusividad e historialPremiosGoty.
            GameObject hostEmpresaCarga = gameHudController != null ? gameHudController.gameObject : gameObject;
            EmpresaJugador empresaCargada = FindAnyObjectByType<EmpresaJugador>(FindObjectsInactive.Include);
            if (empresaCargada == null)
            {
                empresaCargada = hostEmpresaCarga.AddComponent<EmpresaJugador>();
            }
            DatosEmpresaJugador datosEmpresaGuardados = null;
            if (!string.IsNullOrWhiteSpace(slot.datosEmpresaJugadorJson))
            {
                try
                {
                    datosEmpresaGuardados = JsonUtility.FromJson<DatosEmpresaJugador>(slot.datosEmpresaJugadorJson);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[StudioHUDController] No se pudo deserializar datosEmpresaJugadorJson: {ex.Message}");
                }
            }
            empresaCargada.ImportarYRestaurarDatos(datosEmpresaGuardados, slot);

            GameObject hostAnunciosCarga = gameHudController != null ? gameHudController.gameObject : gameObject;
            Anuncios anunciosCargados = FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            if (anunciosCargados == null)
            {
                anunciosCargados = hostAnunciosCarga.AddComponent<Anuncios>();
            }
            InterfazAnuncios interfazAnunciosCarga = FindAnyObjectByType<InterfazAnuncios>(FindObjectsInactive.Include);
            if (interfazAnunciosCarga == null)
            {
                interfazAnunciosCarga = hostAnunciosCarga.AddComponent<InterfazAnuncios>();
            }
            interfazAnunciosCarga.ReiniciarYCerrar();
            anunciosCargados.CargarDesdePartida(slot.datosAnunciosJson, new FechaCalendario(day, month, year));
        }

        public void RefreshTopBarMetrics()
        {
            if (moneyText != null)
            {
                moneyText.text = FormatMxnCurrency(_currentMoneyMxn);
            }

            if (researchPointsText != null)
            {
                researchPointsText.text = string.IsNullOrWhiteSpace(_estadoInvestigacionHud)
                    ? "I+D: Libre (CEO)"
                    : _estadoInvestigacionHud;
            }

            if (companyNameText != null)
            {
                companyNameText.text = _companyName;
            }

            if (fansText != null)
            {
                fansText.text = $"{FormatFansCount(_currentFans)}";
            }
        }

        public void ActualizarEstadoInvestigacionHUD(string textoEstado)
        {
            _estadoInvestigacionHud = string.IsNullOrWhiteSpace(textoEstado) ? "I+D: Libre (CEO)" : textoEstado.Trim();
            if (researchPointsText != null)
            {
                researchPointsText.text = _estadoInvestigacionHud;
            }
        }

        /// <summary>
        /// Attempts to spend the specified amount of Research Points (e.g. 10 PTS to unlock a game theme).
        /// Returns true and refreshes the TopHUD if the studio has enough points.
        /// </summary>
        public bool TrySpendResearchPoints(int pointsCost)
        {
            if (pointsCost <= 0)
            {
                return true;
            }

            if (_currentResearchPoints < pointsCost)
            {
                return false;
            }

            _currentResearchPoints -= pointsCost;
            RefreshTopBarMetrics();
            return true;
        }

        /// <summary>
        /// Suma puntos de investigación al estudio (ej. al firmar una exclusividad) y actualiza el HUD superior.
        /// </summary>
        public void SumarPuntosInvestigacion(int cantidadPuntos)
        {
            if (cantidadPuntos <= 0)
            {
                return;
            }

            _currentResearchPoints += cantidadPuntos;
            RefreshTopBarMetrics();
        }

        /// <summary>
        /// Suma fondos en USD al capital del estudio (ej. pago por contrato de exclusividad) y actualiza el HUD superior.
        /// </summary>
        public void SumarDinero(long cantidadUSD)
        {
            if (cantidadUSD <= 0)
            {
                return;
            }

            _currentMoneyMxn += cantidadUSD;
            RefreshTopBarMetrics();
        }

        /// <summary>
        /// Descuenta fondos en USD del capital del estudio (si alcanza) y actualiza el HUD superior.
        /// </summary>
        public bool TrySpendMoney(long amountUSD)
        {
            if (amountUSD <= 0)
            {
                return true;
            }

            if (_currentMoneyMxn < amountUSD)
            {
                return false;
            }

            _currentMoneyMxn -= amountUSD;
            RefreshTopBarMetrics();
            return true;
        }

        /// <summary>
        /// Descuenta un gasto obligatorio (ej. nómina del día 4 o robo de ciberseguridad) sin bloquear
        /// si el saldo es menor, bajando como mínimo hasta 0 USD y devolviendo el monto realmente descontado.
        /// </summary>
        public long DescontarDineroObligatorio(long cantidadUSD)
        {
            if (cantidadUSD <= 0L) return 0L;
            long real = Math.Min(_currentMoneyMxn, cantidadUSD);
            _currentMoneyMxn = Math.Max(0L, _currentMoneyMxn - cantidadUSD);
            RefreshTopBarMetrics();
            return real;
        }

        /// <summary>
        /// Suma fans permanentes al estudio (fansTotalesEstudio) y actualiza el HUD superior.
        /// </summary>
        public void SumarFansEstudio(long cantidadFans)
        {
            if (cantidadFans == 0L)
            {
                return;
            }

            _currentFans = Math.Max(0L, _currentFans + cantidadFans);
            RefreshTopBarMetrics();
            OnFansEstudioCambiados?.Invoke(_currentFans);
        }

        /// <summary>
        /// Establece directamente el total permanente de fans del estudio y actualiza el HUD superior.
        /// </summary>
        public void EstablecerFansEstudio(long totalFans)
        {
            _currentFans = Math.Max(0L, totalFans);
            RefreshTopBarMetrics();
            OnFansEstudioCambiados?.Invoke(_currentFans);
        }

        /// <summary>
        /// Sets the top-center project indicator to idle ("Sin proyecto", "0%" and empty progress bar).
        /// </summary>
        public void SetNoActiveProject()
        {
            _hasActiveProject = false;
            _activeProjectTitle = "";
            _activeProjectProgress01 = 0f;

            if (projectNameText != null)
            {
                projectNameText.text = "Sin proyecto";
            }

            if (projectProgressPercentText != null)
            {
                projectProgressPercentText.gameObject.SetActive(true);
                projectProgressPercentText.text = "0%";
            }

            if (projectProgressBarContainer != null)
            {
                projectProgressBarContainer.SetActive(true);
            }

            if (projectProgressBarFillRect != null)
            {
                projectProgressBarFillRect.anchorMax = new Vector2(0f, 1f);
            }
        }

        /// <summary>
        /// Sets an active video game project in the top-center HUD with its name and 0..1 progress.
        /// </summary>
        public void SetActiveProject(string gameTitle, float progress01)
        {
            if (string.IsNullOrWhiteSpace(gameTitle))
            {
                SetNoActiveProject();
                return;
            }

            _hasActiveProject = true;
            _activeProjectTitle = gameTitle.Trim();
            _activeProjectProgress01 = Mathf.Clamp01(progress01);
            int percentInt = Mathf.RoundToInt(_activeProjectProgress01 * 100f);

            if (projectNameText != null)
            {
                projectNameText.text = _activeProjectTitle;
            }

            if (projectProgressPercentText != null)
            {
                projectProgressPercentText.gameObject.SetActive(true);
                projectProgressPercentText.text = $"{percentInt}%";
            }

            if (projectProgressBarContainer != null)
            {
                projectProgressBarContainer.SetActive(true);
            }

            if (projectProgressBarFillRect != null)
            {
                projectProgressBarFillRect.anchorMax = new Vector2(_activeProjectProgress01, 1f);
            }
        }

        /// <summary>
        /// Toggles the 3D Programmer Office model over the default theme camera background
        /// and hides the redundant bottom text bar while in Gameplay HUD.
        /// </summary>
        public void SetOffice3DVisible(bool visible)
        {
            if (programmerOffice3DRoot != null)
            {
                programmerOffice3DRoot.SetActive(visible);
            }

            if (staticMenuCenterBackdrop != null)
            {
                staticMenuCenterBackdrop.SetActive(!visible);
            }

            if (redundantBottomFooterBand != null)
            {
                redundantBottomFooterBand.SetActive(!visible);
            }

            if (gameHudController != null)
            {
                gameHudController.SetGameplayBottomCleanMode(visible);
                if (!visible)
                {
                    gameHudController.CloseFeatureModal();
                }
            }

            if (mainCamera != null)
            {
                mainCamera.cullingMask = visible ? ~0 : 0;
            }
        }

        /// <summary>
        /// Detiene cualquier desarrollo activo no guardado, limpia contadores y burbujas en pantalla,
        /// oculta la tarjeta de progreso del HUD y opcionalmente pausa el calendario del juego.
        /// </summary>
        public void LimpiarDesarrolloYSesionActiva(bool pausarReloj = true)
        {
            if (pausarReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
                // Al salir al Menú Principal, descartar desbloqueos no guardados en memoria
                GuardarPartida.ReiniciarTodosLosDesbloqueos();
            }

            DesarrolloJuegoManager gestorDesarrollo = FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (gestorDesarrollo != null)
            {
                gestorDesarrollo.CancelarYReiniciarDesarrollo(limpiarTopHud: true);
            }

            BurbujasProgresoUI burbujas = FindAnyObjectByType<BurbujasProgresoUI>(FindObjectsInactive.Include);
            if (burbujas != null)
            {
                burbujas.DetenerYLimpiarBurbujas();
            }

            PanelDesarrolloHUD panelDesarrollo = FindAnyObjectByType<PanelDesarrolloHUD>(FindObjectsInactive.Include);
            if (panelDesarrollo != null)
            {
                panelDesarrollo.ActualizarVisibilidadYDatos();
            }

            VentasMensualesJuego gestorVentasActivas = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            if (gestorVentasActivas != null)
            {
                gestorVentasActivas.ReiniciarParaNuevaPartida();
            }

            InterfazGraficaVentas panelGraficaVentas = FindAnyObjectByType<InterfazGraficaVentas>(FindObjectsInactive.Include);
            if (panelGraficaVentas != null)
            {
                panelGraficaVentas.OcultarPanel();
            }

            InterfazMenuProyectos menuProyectos = FindAnyObjectByType<InterfazMenuProyectos>(FindObjectsInactive.Include);
            if (menuProyectos != null) menuProyectos.CerrarMenuProyectos();

            InterfazAnuncios interfazAnuncios = FindAnyObjectByType<InterfazAnuncios>(FindObjectsInactive.Include);
            if (interfazAnuncios != null) interfazAnuncios.ReiniciarYCerrar();

            InterfazAlertaLanzamientoConsolas alertaConsolas = FindAnyObjectByType<InterfazAlertaLanzamientoConsolas>(FindObjectsInactive.Include);
            if (alertaConsolas != null) alertaConsolas.CerrarSinAccion();

            InterfazProduccionAvanzada prodAvanzada = FindAnyObjectByType<InterfazProduccionAvanzada>(FindObjectsInactive.Include);
            if (prodAvanzada != null) prodAvanzada.CerrarProduccionAvanzada();

            InterfazEtapaLanzamiento etapaLanz = FindAnyObjectByType<InterfazEtapaLanzamiento>(FindObjectsInactive.Include);
            if (etapaLanz != null) etapaLanz.CerrarEtapaLanzamiento();

            if (gameHudController != null)
            {
                gameHudController.CloseFeatureModal();
            }
        }

        /// <summary>
        /// Llamado por el menú desplegable de 3 rayas ("Volver al Menú") para regresar al Menú Principal.
        /// </summary>
        public void ConfirmarVolverAlMenuPrincipal()
        {
            OnReturnToMainMenuClicked();
        }

        private void OnReturnToMainMenuClicked()
        {
            LimpiarDesarrolloYSesionActiva(pausarReloj: true);
            SetOffice3DVisible(false);
            if (mainMenuController != null)
            {
                mainMenuController.ReturnToMainMenu();
            }
        }

        public static string FormatMxnCurrency(long amountMxn)
        {
            return $"${amountMxn:N0} USD";
        }

        public static string FormatFansCount(long fans)
        {
            if (fans >= 1_000_000)
            {
                return (fans / 1_000_000f).ToString("0.0") + "M";
            }
            if (fans >= 10_000)
            {
                return (fans / 1_000f).ToString("0.0") + "K";
            }
            return fans.ToString("N0");
        }
    }
}
