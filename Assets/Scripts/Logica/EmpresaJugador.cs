using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Fotografía serializable del proyecto en desarrollo activo (estado completo de DesarrolloJuegoManager).
    /// Permite guardar y reanudar exactamente en el mismo día, fase, progreso, puntos y bugs.
    /// </summary>
    [Serializable]
    public class DatosDesarrolloGuardado
    {
        public bool tieneProyectoActivo;
        public VideoJuegos.DatosProyectoVideojuego proyecto;
        public bool enDesarrollo;
        public bool listoParaLanzar;
        public FaseDesarrolloJuego faseActual = FaseDesarrolloJuego.Inactivo;
        public int puntosDiseno;
        public int puntosTecnologia;
        public int bugsActuales;
        public float progresoPorcentaje;
        public int semanasTotales;
        public int diasTotales = 1;
        public int diasTranscurridos;
        public int contadorDiasBurbuja;
        public int diasRestantesPlazoContrato;
        public EstadoDepuracionBugs estadoBugs = new EstadoDepuracionBugs();
        public EstadoBarrasDesarrollo estadoBarras = new EstadoBarrasDesarrollo();
    }

    /// <summary>
    /// Punto mensual del historial financiero y de fans del estudio del jugador (para la gráfica de rendimiento).
    /// </summary>
    [Serializable]
    public class PuntoHistorialFinanciero
    {
        public int mes = 1;
        public int ano = 2000;
        public long dineroUSD = 0L;
        public long fans = 0L;

        public PuntoHistorialFinanciero() { }

        public PuntoHistorialFinanciero(int mes, int ano, long dineroUSD, long fans)
        {
            this.mes = Mathf.Clamp(mes, 1, 12);
            this.ano = Mathf.Max(2000, ano);
            this.dineroUSD = dineroUSD;
            this.fans = Math.Max(0L, fans);
        }

        public string EtiquetaCorta => $"{mes:00}/{ano % 100:00}";
    }

    /// <summary>
    /// Modelo POO serializable de la empresa del jugador.
    /// Centraliza identidad, fecha de fundación, economía, puntos, fans,
    /// historial de juegos desarrollados, juego en desarrollo, ciclos de ventas activos (6 meses),
    /// contratos de exclusividad e historial de premios GOTY.
    /// </summary>
    [Serializable]
    public class DatosEmpresaJugador
    {
        public string nombreEmpresa = "NovaByte Studios";
        public string nombrePropietario = "Alex Mercer";
        public FechaCalendario fechaFundacion = new FechaCalendario(1, 1, 2000);
        public FechaCalendario fechaActualPartida = new FechaCalendario(1, 1, 2000);
        public long dineroActualUSD = StudioHUDController.StartingMoneyMxn;
        public int puntosInvestigacionActuales = StudioHUDController.StartingResearchPoints;
        public long fansTotalesEstudio = 0L;

        public List<VideoJuegos.DatosProyectoVideojuego> juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
        public DatosDesarrolloGuardado juegoEnDesarrollo = new DatosDesarrolloGuardado();

        [Header("Sistemas Conectados de la Empresa")]
        public List<CicloVentasActivo> ciclosVentasActivos = new List<CicloVentasActivo>();
        public DatosPersistenciaExclusividades contratosExclusividad = new DatosPersistenciaExclusividades();
        public DatosPersistenciaGoty historialPremiosGoty = new DatosPersistenciaGoty();
        public List<PuntoHistorialFinanciero> historialFinanciero = new List<PuntoHistorialFinanciero>();
        public DatosMotorPropio motorGraficoPropio = new DatosMotorPropio();
        public DatosPersistenciaPlantas plantasOficinas = new DatosPersistenciaPlantas();
        public DatosPersistenciaEmpleados personalEstudio = new DatosPersistenciaEmpleados();
        public DatosPersistenciaCiberseguridad ciberseguridad = new DatosPersistenciaCiberseguridad();
        public DatosPersistenciaInvestigacion investigacionEstudio = new DatosPersistenciaInvestigacion();
        public DatosPersistenciaContratosSoftware contratosSoftware = new DatosPersistenciaContratosSoftware();
        public DatosPersistenciaTendenciasMercado tendenciasMercado = new DatosPersistenciaTendenciasMercado();
        public DatosPersistenciaMarketingYFerias marketingYFerias = new DatosPersistenciaMarketingYFerias();
    }

    /// <summary>
    /// Componente POO central de la empresa del jugador.
    /// Mantiene sincronizados en vivo y persistidos en partida:
    /// - Identidad (nombre, propietario, fecha de fundación), dinero, PTS y fans.
    /// - Catálogo de juegos desarrollados y proyecto actualmente en desarrollo.
    /// - ciclosVentasActivos (ciclos de ventas mensuales de 6 meses).
    /// - contratosExclusividad (ofertas pendientes, contratos firmados/en cartera/cumplidos/fallidos, relaciones y conflictos).
    /// - historialPremiosGoty (trofeos GOTY, registros de podio 1.º–5.º, nominaciones y años celebrados).
    /// </summary>
    public class EmpresaJugador : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private VentasMensualesJuego ventasMensualesManager;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private GotyJuego gotyManager;
        [SerializeField] private MotoresGraficos motoresGraficosManager;
        [SerializeField] private PlantasOficinas plantasManager;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private EventosCiberseguridad ciberseguridadManager;
        [SerializeField] private SistemaInvestigacion investigacionManager;
        [SerializeField] private ContratosSoftware contratosSoftwareManager;
        [SerializeField] private TendenciasMercado tendenciasMercadoManager;
        [SerializeField] private SistemaMarketingYFerias marketingYFeriasManager;

        [Header("Estado de la Empresa del Jugador")]
        [SerializeField] private DatosEmpresaJugador datosEmpresa = new DatosEmpresaJugador();

        public DatosEmpresaJugador Datos => datosEmpresa ?? (datosEmpresa = new DatosEmpresaJugador());
        public string NombreEmpresa => Datos.nombreEmpresa;
        public string NombrePropietario => Datos.nombrePropietario;
        public FechaCalendario FechaFundacion => Datos.fechaFundacion;
        public FechaCalendario FechaActualPartida => Datos.fechaActualPartida;
        public long DineroActualUSD => Datos.dineroActualUSD;
        public int PuntosInvestigacionActuales => Datos.puntosInvestigacionActuales;
        public long FansTotalesEstudio => Datos.fansTotalesEstudio;

        public IReadOnlyList<VideoJuegos.DatosProyectoVideojuego> JuegosDesarrollados =>
            Datos.juegosDesarrollados ?? (Datos.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>());
        public DatosDesarrolloGuardado JuegoEnDesarrollo =>
            Datos.juegoEnDesarrollo ?? (Datos.juegoEnDesarrollo = new DatosDesarrolloGuardado());
        public bool TieneJuegoEnDesarrollo => JuegoEnDesarrollo != null && JuegoEnDesarrollo.tieneProyectoActivo;

        public IReadOnlyList<CicloVentasActivo> CiclosVentasActivos =>
            Datos.ciclosVentasActivos ?? (Datos.ciclosVentasActivos = new List<CicloVentasActivo>());
        public DatosPersistenciaExclusividades ContratosExclusividad =>
            Datos.contratosExclusividad ?? (Datos.contratosExclusividad = new DatosPersistenciaExclusividades());
        public IReadOnlyList<Empresas> ContratosExclusividadFirmados =>
            ContratosExclusividad.contratosFirmados ?? (ContratosExclusividad.contratosFirmados = new List<Empresas>());
        public IReadOnlyList<Empresas> OfertasExclusividadDisponibles =>
            ContratosExclusividad.ofertasDisponibles ?? (ContratosExclusividad.ofertasDisponibles = new List<Empresas>());
        public DatosPersistenciaGoty HistorialPremiosGoty =>
            Datos.historialPremiosGoty ?? (Datos.historialPremiosGoty = new DatosPersistenciaGoty());
        public IReadOnlyList<TrofeoGotyEstudio> TrofeosGoty =>
            HistorialPremiosGoty.trofeosGoty ?? (HistorialPremiosGoty.trofeosGoty = new List<TrofeoGotyEstudio>());
        public IReadOnlyList<RegistroGoty> RegistrosPodioGoty =>
            HistorialPremiosGoty.registrosGoty ?? (HistorialPremiosGoty.registrosGoty = new List<RegistroGoty>());
        public IReadOnlyList<PuntoHistorialFinanciero> HistorialFinanciero =>
            Datos.historialFinanciero ?? (Datos.historialFinanciero = new List<PuntoHistorialFinanciero>());

        private int _ultimoMesRegistradoFinanzas = -1;
        private int _ultimoAnoRegistradoFinanzas = -1;

        public event Action<DatosEmpresaJugador> OnDatosEmpresaActualizados;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventosConectados();
        }

        private void OnDisable()
        {
            DesuscribirEventosConectados();
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>()
                    ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>()
                    ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }

            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>()
                    ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            }

            if (desarrolloManager == null)
            {
                desarrolloManager = GetComponent<DesarrolloJuegoManager>()
                    ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            }

            if (ventasMensualesManager == null)
            {
                ventasMensualesManager = GetComponent<VentasMensualesJuego>()
                    ?? FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            }

            if (exclusividadManager == null)
            {
                exclusividadManager = GetComponent<Exclusividad>()
                    ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            }

            if (gotyManager == null)
            {
                gotyManager = GetComponent<GotyJuego>()
                    ?? FindAnyObjectByType<GotyJuego>(FindObjectsInactive.Include);
            }

            if (motoresGraficosManager == null)
            {
                motoresGraficosManager = GetComponent<MotoresGraficos>()
                    ?? FindAnyObjectByType<MotoresGraficos>(FindObjectsInactive.Include);
            }

            if (plantasManager == null)
            {
                plantasManager = GetComponent<PlantasOficinas>()
                    ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            }

            if (empleadosManager == null)
            {
                empleadosManager = GetComponent<Empleados>()
                    ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            }

            if (ciberseguridadManager == null)
            {
                ciberseguridadManager = GetComponent<EventosCiberseguridad>()
                    ?? FindAnyObjectByType<EventosCiberseguridad>(FindObjectsInactive.Include);
            }

            if (investigacionManager == null)
            {
                investigacionManager = GetComponent<SistemaInvestigacion>()
                    ?? FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
            }

            if (contratosSoftwareManager == null)
            {
                contratosSoftwareManager = GetComponent<ContratosSoftware>()
                    ?? FindAnyObjectByType<ContratosSoftware>(FindObjectsInactive.Include);
            }

            if (tendenciasMercadoManager == null)
            {
                tendenciasMercadoManager = GetComponent<TendenciasMercado>()
                    ?? FindAnyObjectByType<TendenciasMercado>(FindObjectsInactive.Include);
            }

            if (marketingYFeriasManager == null)
            {
                marketingYFeriasManager = GetComponent<SistemaMarketingYFerias>()
                    ?? FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            }
        }

        private void SuscribirEventosConectados()
        {
            if (ventasMensualesManager != null)
            {
                ventasMensualesManager.OnListaCiclosActualizada -= HandleVentasMensualesActualizadas;
                ventasMensualesManager.OnListaCiclosActualizada += HandleVentasMensualesActualizadas;
            }

            if (exclusividadManager != null)
            {
                exclusividadManager.OnExclusividadesActualizadas -= HandleExclusividadesActualizadas;
                exclusividadManager.OnExclusividadesActualizadas += HandleExclusividadesActualizadas;
            }

            if (gotyManager != null)
            {
                gotyManager.OnGalaGotyCelebrada -= HandleGotyActualizado;
                gotyManager.OnGalaGotyCelebrada += HandleGotyActualizado;
                gotyManager.OnTrofeoGotyObtenido -= HandleTrofeoGotyObtenido;
                gotyManager.OnTrofeoGotyObtenido += HandleTrofeoGotyObtenido;
            }

            if (motoresGraficosManager != null)
            {
                motoresGraficosManager.OnMotorPropioActualizado -= HandleMotorPropioActualizado;
                motoresGraficosManager.OnMotorPropioActualizado += HandleMotorPropioActualizado;
            }

            if (desarrolloManager != null)
            {
                desarrolloManager.OnDesarrolloIniciado -= HandleDesarrolloCambioProyecto;
                desarrolloManager.OnDesarrolloIniciado += HandleDesarrolloCambioProyecto;
                desarrolloManager.OnPostLanzamientoCompletado -= HandlePostLanzamientoCompletado;
                desarrolloManager.OnPostLanzamientoCompletado += HandlePostLanzamientoCompletado;
                desarrolloManager.OnDesarrolloCancelado -= HandleDesarrolloCancelado;
                desarrolloManager.OnDesarrolloCancelado += HandleDesarrolloCancelado;
            }

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleFechaCalendarioCambiada;
                timeControlManager.OnDateChanged += HandleFechaCalendarioCambiada;
            }
        }

        private void DesuscribirEventosConectados()
        {
            if (ventasMensualesManager != null)
            {
                ventasMensualesManager.OnListaCiclosActualizada -= HandleVentasMensualesActualizadas;
            }

            if (exclusividadManager != null)
            {
                exclusividadManager.OnExclusividadesActualizadas -= HandleExclusividadesActualizadas;
            }

            if (gotyManager != null)
            {
                gotyManager.OnGalaGotyCelebrada -= HandleGotyActualizado;
                gotyManager.OnTrofeoGotyObtenido -= HandleTrofeoGotyObtenido;
            }

            if (motoresGraficosManager != null)
            {
                motoresGraficosManager.OnMotorPropioActualizado -= HandleMotorPropioActualizado;
            }

            if (desarrolloManager != null)
            {
                desarrolloManager.OnDesarrolloIniciado -= HandleDesarrolloCambioProyecto;
                desarrolloManager.OnPostLanzamientoCompletado -= HandlePostLanzamientoCompletado;
                desarrolloManager.OnDesarrolloCancelado -= HandleDesarrolloCancelado;
            }

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleFechaCalendarioCambiada;
            }
        }

        private void HandleFechaCalendarioCambiada(int day, int month, int year)
        {
            if (year < 2000) return;
            if (month != _ultimoMesRegistradoFinanzas || year != _ultimoAnoRegistradoFinanzas)
            {
                RegistrarInstantaneaFinanciera(month, year);
            }
        }

        public void RegistrarInstantaneaFinanciera(int mes, int ano)
        {
            ResolverReferencias();
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();
            if (datosEmpresa.historialFinanciero == null) datosEmpresa.historialFinanciero = new List<PuntoHistorialFinanciero>();

            SincronizarEconomiaYCatalogoBasico();
            int m = Mathf.Clamp(mes, 1, 12);
            int a = Mathf.Max(2000, ano);
            _ultimoMesRegistradoFinanzas = m;
            _ultimoAnoRegistradoFinanzas = a;

            List<PuntoHistorialFinanciero> hist = datosEmpresa.historialFinanciero;
            if (hist.Count > 0 && hist[hist.Count - 1].mes == m && hist[hist.Count - 1].ano == a)
            {
                hist[hist.Count - 1].dineroUSD = datosEmpresa.dineroActualUSD;
                hist[hist.Count - 1].fans = datosEmpresa.fansTotalesEstudio;
            }
            else
            {
                hist.Add(new PuntoHistorialFinanciero(m, a, datosEmpresa.dineroActualUSD, datosEmpresa.fansTotalesEstudio));
                if (hist.Count > 48)
                {
                    hist.RemoveRange(0, hist.Count - 48);
                }
            }
        }

        private void HandleVentasMensualesActualizadas()
        {
            SincronizarCiclosVentasActivos();
            SincronizarEconomiaYCatalogoBasico();
            OnDatosEmpresaActualizados?.Invoke(Datos);
        }

        private void HandleExclusividadesActualizadas()
        {
            SincronizarContratosExclusividad();
            OnDatosEmpresaActualizados?.Invoke(Datos);
        }

        private void HandleGotyActualizado(ResultadoGalaGoty resultado)
        {
            SincronizarHistorialPremiosGoty();
            OnDatosEmpresaActualizados?.Invoke(Datos);
        }

        private void HandleTrofeoGotyObtenido(TrofeoGotyEstudio trofeo)
        {
            SincronizarHistorialPremiosGoty();
            OnDatosEmpresaActualizados?.Invoke(Datos);
        }

        private void HandleDesarrolloCambioProyecto(VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            SincronizarDesdeEstadoActual();
        }

        private void HandlePostLanzamientoCompletado(VideoJuegos.DatosProyectoVideojuego proyecto, InformeResenasLanzamiento informe)
        {
            SincronizarDesdeEstadoActual();
        }

        private void HandleDesarrolloCancelado()
        {
            SincronizarDesdeEstadoActual();
        }

        private DesarrolloJuegoManager AsegurarDesarrolloManager()
        {
            ResolverReferencias();
            if (desarrolloManager != null) return desarrolloManager;

            GameObject host = logicaVideoJuegos != null ? logicaVideoJuegos.gameObject : gameObject;
            desarrolloManager = host.GetComponent<DesarrolloJuegoManager>()
                ?? host.AddComponent<DesarrolloJuegoManager>();
            return desarrolloManager;
        }

        private VentasMensualesJuego AsegurarVentasMensualesManager()
        {
            ResolverReferencias();
            if (ventasMensualesManager != null) return ventasMensualesManager;

            ventasMensualesManager = gameObject.GetComponent<VentasMensualesJuego>()
                ?? gameObject.AddComponent<VentasMensualesJuego>();
            return ventasMensualesManager;
        }

        private Exclusividad AsegurarExclusividadManager()
        {
            ResolverReferencias();
            if (exclusividadManager != null) return exclusividadManager;

            exclusividadManager = gameObject.GetComponent<Exclusividad>()
                ?? gameObject.AddComponent<Exclusividad>();
            return exclusividadManager;
        }

        private GotyJuego AsegurarGotyManager()
        {
            ResolverReferencias();
            if (gotyManager != null) return gotyManager;

            gotyManager = gameObject.GetComponent<GotyJuego>()
                ?? gameObject.AddComponent<GotyJuego>();
            return gotyManager;
        }

        private MotoresGraficos AsegurarMotoresGraficosManager()
        {
            ResolverReferencias();
            if (motoresGraficosManager != null) return motoresGraficosManager;

            motoresGraficosManager = gameObject.GetComponent<MotoresGraficos>()
                ?? gameObject.AddComponent<MotoresGraficos>();
            return motoresGraficosManager;
        }

        private PlantasOficinas AsegurarPlantasManager()
        {
            ResolverReferencias();
            if (plantasManager != null) return plantasManager;

            plantasManager = gameObject.GetComponent<PlantasOficinas>()
                ?? gameObject.AddComponent<PlantasOficinas>();
            return plantasManager;
        }

        private Empleados AsegurarEmpleadosManager()
        {
            ResolverReferencias();
            if (empleadosManager != null) return empleadosManager;

            empleadosManager = gameObject.GetComponent<Empleados>()
                ?? gameObject.AddComponent<Empleados>();
            return empleadosManager;
        }

        private EventosCiberseguridad AsegurarCiberseguridadManager()
        {
            ResolverReferencias();
            if (ciberseguridadManager != null) return ciberseguridadManager;

            ciberseguridadManager = gameObject.GetComponent<EventosCiberseguridad>()
                ?? gameObject.AddComponent<EventosCiberseguridad>();
            return ciberseguridadManager;
        }

        private SistemaInvestigacion AsegurarInvestigacionManager()
        {
            ResolverReferencias();
            if (investigacionManager == null)
            {
                investigacionManager = gameObject.AddComponent<SistemaInvestigacion>();
            }
            return investigacionManager;
        }

        private ContratosSoftware AsegurarContratosSoftwareManager()
        {
            ResolverReferencias();
            if (contratosSoftwareManager == null)
            {
                contratosSoftwareManager = gameObject.GetComponent<ContratosSoftware>()
                    ?? gameObject.AddComponent<ContratosSoftware>();
            }
            return contratosSoftwareManager;
        }

        private SistemaMarketingYFerias AsegurarMarketingYFeriasManager()
        {
            ResolverReferencias();
            if (marketingYFeriasManager == null)
            {
                marketingYFeriasManager = gameObject.GetComponent<SistemaMarketingYFerias>()
                    ?? gameObject.AddComponent<SistemaMarketingYFerias>();
            }
            return marketingYFeriasManager;
        }

        private TendenciasMercado AsegurarTendenciasMercadoManager()
        {
            ResolverReferencias();
            if (tendenciasMercadoManager == null)
            {
                tendenciasMercadoManager = gameObject.GetComponent<TendenciasMercado>()
                    ?? gameObject.AddComponent<TendenciasMercado>();
            }
            return tendenciasMercadoManager;
        }

        private void HandleMotorPropioActualizado(DatosMotorPropio _)
        {
            SincronizarMotorGraficoPropio();
            OnDatosEmpresaActualizados?.Invoke(datosEmpresa);
        }

        /// <summary>
        /// Inicializa los datos de la empresa al fundar una nueva partida (incluyendo ventas, exclusividades y GOTY limpios).
        /// </summary>
        public void IniciarNuevaEmpresa(
            string nombrePropietario,
            string nombreEmpresa,
            FechaCalendario fechaFundacion,
            long dineroInicialUSD,
            int puntosIniciales,
            long fansIniciales = 0L)
        {
            ResolverReferencias();
            SuscribirEventosConectados();

            FechaCalendario fundacionValida = fechaFundacion.ano >= 2000
                ? fechaFundacion
                : new FechaCalendario(1, 1, 2000);

            datosEmpresa = new DatosEmpresaJugador
            {
                nombrePropietario = string.IsNullOrWhiteSpace(nombrePropietario) ? "Alex Mercer" : nombrePropietario.Trim(),
                nombreEmpresa = string.IsNullOrWhiteSpace(nombreEmpresa) ? "NovaByte Studios" : nombreEmpresa.Trim(),
                fechaFundacion = fundacionValida,
                fechaActualPartida = fundacionValida,
                dineroActualUSD = dineroInicialUSD,
                puntosInvestigacionActuales = Math.Max(0, puntosIniciales),
                fansTotalesEstudio = Math.Max(0L, fansIniciales),
                juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>(),
                juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false },
                ciclosVentasActivos = new List<CicloVentasActivo>(),
                contratosExclusividad = new DatosPersistenciaExclusividades(),
                historialPremiosGoty = new DatosPersistenciaGoty(),
                motorGraficoPropio = new DatosMotorPropio(),
                plantasOficinas = new DatosPersistenciaPlantas(),
                personalEstudio = new DatosPersistenciaEmpleados(),
                ciberseguridad = new DatosPersistenciaCiberseguridad(),
                investigacionEstudio = new DatosPersistenciaInvestigacion(),
                contratosSoftware = new DatosPersistenciaContratosSoftware(),
                tendenciasMercado = new DatosPersistenciaTendenciasMercado(),
                historialFinanciero = new List<PuntoHistorialFinanciero>
                {
                    new PuntoHistorialFinanciero(fundacionValida.mes, fundacionValida.ano, dineroInicialUSD, Math.Max(0L, fansIniciales))
                }
            };
            _ultimoMesRegistradoFinanzas = fundacionValida.mes;
            _ultimoAnoRegistradoFinanzas = fundacionValida.ano;

            MotoresGraficos gestorMotores = AsegurarMotoresGraficosManager();
            if (gestorMotores != null) gestorMotores.ReiniciarParaNuevaPartida();
            PlantasOficinas gestorPlantas = AsegurarPlantasManager();
            if (gestorPlantas != null) gestorPlantas.ReiniciarParaNuevaPartida();
            Empleados gestorEmp = AsegurarEmpleadosManager();
            if (gestorEmp != null) gestorEmp.ReiniciarParaNuevaPartida();
            EventosCiberseguridad gestorCiber = AsegurarCiberseguridadManager();
            if (gestorCiber != null) gestorCiber.ReiniciarParaNuevaPartida();
            SistemaInvestigacion gestorInv = AsegurarInvestigacionManager();
            if (gestorInv != null) gestorInv.ReiniciarParaNuevaPartida();
            ContratosSoftware gestorCtr = AsegurarContratosSoftwareManager();
            if (gestorCtr != null) gestorCtr.ReiniciarParaNuevaPartida();
            TendenciasMercado gestorTend = AsegurarTendenciasMercadoManager();
            if (gestorTend != null) gestorTend.ReiniciarParaNuevaPartida();
            SistemaMarketingYFerias gestorMkt = AsegurarMarketingYFeriasManager();
            if (gestorMkt != null) gestorMkt.ReiniciarParaNuevaPartida();

            OnDatosEmpresaActualizados?.Invoke(datosEmpresa);
        }

        private void SincronizarEconomiaYCatalogoBasico()
        {
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();

            if (datosEmpresa.fechaFundacion.ano < 2000)
            {
                datosEmpresa.fechaFundacion = new FechaCalendario(1, 1, 2000);
            }

            if (studioHudController != null)
            {
                if (!string.IsNullOrWhiteSpace(studioHudController.CompanyName))
                {
                    datosEmpresa.nombreEmpresa = studioHudController.CompanyName.Trim();
                }
                if (!string.IsNullOrWhiteSpace(studioHudController.OwnerName))
                {
                    datosEmpresa.nombrePropietario = studioHudController.OwnerName.Trim();
                }

                datosEmpresa.dineroActualUSD = studioHudController.CurrentMoneyMxn;
                datosEmpresa.puntosInvestigacionActuales = Math.Max(0, studioHudController.CurrentResearchPoints);
                datosEmpresa.fansTotalesEstudio = Math.Max(0L, studioHudController.FansTotalesEstudio);
            }

            if (timeControlManager != null)
            {
                int dia = Mathf.Clamp(timeControlManager.CurrentDay, 1, 31);
                int mes = Mathf.Clamp(timeControlManager.CurrentMonth, 1, 12);
                int ano = timeControlManager.CurrentYear >= 2000 ? timeControlManager.CurrentYear : 2000;
                datosEmpresa.fechaActualPartida = new FechaCalendario(dia, mes, ano);
            }

            if (logicaVideoJuegos != null)
            {
                datosEmpresa.juegosDesarrollados = logicaVideoJuegos.ExportarJuegosDesarrollados();
            }
            else if (datosEmpresa.juegosDesarrollados == null)
            {
                datosEmpresa.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
            }
        }

        public void SincronizarCiclosVentasActivos()
        {
            ResolverReferencias();
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();

            if (ventasMensualesManager != null)
            {
                DatosPersistenciaVentasMensuales exp = ventasMensualesManager.ExportarDatos();
                datosEmpresa.ciclosVentasActivos = exp != null && exp.ciclosActivos != null
                    ? exp.ciclosActivos
                    : new List<CicloVentasActivo>();
            }
            else if (datosEmpresa.ciclosVentasActivos == null)
            {
                datosEmpresa.ciclosVentasActivos = new List<CicloVentasActivo>();
            }
        }

        public void SincronizarContratosExclusividad()
        {
            ResolverReferencias();
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();

            if (exclusividadManager != null)
            {
                datosEmpresa.contratosExclusividad = exclusividadManager.ExportarDatos();
            }
            else if (datosEmpresa.contratosExclusividad == null)
            {
                datosEmpresa.contratosExclusividad = new DatosPersistenciaExclusividades();
            }
        }

        public void SincronizarHistorialPremiosGoty()
        {
            ResolverReferencias();
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();

            if (gotyManager != null)
            {
                datosEmpresa.historialPremiosGoty = gotyManager.HistorialTrofeos.ExportarDatos();
            }
            else if (datosEmpresa.historialPremiosGoty == null)
            {
                datosEmpresa.historialPremiosGoty = new DatosPersistenciaGoty();
            }
        }

        public void SincronizarMotorGraficoPropio()
        {
            ResolverReferencias();
            if (datosEmpresa == null) datosEmpresa = new DatosEmpresaJugador();

            if (motoresGraficosManager != null)
            {
                datosEmpresa.motorGraficoPropio = motoresGraficosManager.ExportarDatos();
            }
            else if (datosEmpresa.motorGraficoPropio == null)
            {
                datosEmpresa.motorGraficoPropio = new DatosMotorPropio();
            }
        }

        /// <summary>
        /// Sincroniza la fotografía completa de la empresa desde todos los módulos conectados:
        /// StudioHUDController, TimeControlManager, VideoJuegos, DesarrolloJuegoManager,
        /// VentasMensualesJuego, Exclusividad y GotyJuego.
        /// </summary>
        public void SincronizarDesdeEstadoActual()
        {
            ResolverReferencias();
            SuscribirEventosConectados();

            SincronizarEconomiaYCatalogoBasico();

            // Proyecto actualmente en desarrollo
            datosEmpresa.juegoEnDesarrollo = desarrolloManager != null
                ? desarrolloManager.ExportarEstadoDesarrollo()
                : new DatosDesarrolloGuardado { tieneProyectoActivo = false };

            // Sistemas conectados
            SincronizarCiclosVentasActivos();
            SincronizarContratosExclusividad();
            SincronizarHistorialPremiosGoty();
            SincronizarMotorGraficoPropio();
            if (plantasManager != null) datosEmpresa.plantasOficinas = plantasManager.ExportarDatos();
            if (empleadosManager != null) datosEmpresa.personalEstudio = empleadosManager.ExportarDatos();
            if (ciberseguridadManager != null) datosEmpresa.ciberseguridad = ciberseguridadManager.ExportarDatos();
            if (investigacionManager != null) datosEmpresa.investigacionEstudio = investigacionManager.ExportarDatos();
            if (contratosSoftwareManager != null) datosEmpresa.contratosSoftware = contratosSoftwareManager.ExportarEstado();
            if (tendenciasMercadoManager != null) datosEmpresa.tendenciasMercado = tendenciasMercadoManager.ExportarDatos();
            if (marketingYFeriasManager != null) datosEmpresa.marketingYFerias = marketingYFeriasManager.ExportarDatos();

            OnDatosEmpresaActualizados?.Invoke(datosEmpresa);
        }

        /// <summary>
        /// Sincroniza y devuelve los datos listos para serializar a JSON en el archivo de guardado.
        /// </summary>
        public DatosEmpresaJugador ExportarDatos()
        {
            SincronizarDesdeEstadoActual();
            return datosEmpresa;
        }

        /// <summary>
        /// Restaura el estado completo de la empresa del jugador desde un archivo guardado y reconecta:
        /// - VideoJuegos (historial de juegos desarrollados)
        /// - DesarrolloJuegoManager (juego en desarrollo)
        /// - VentasMensualesJuego (ciclosVentasActivos de 6 meses + panel de gráfica)
        /// - Exclusividad (contratosExclusividad: ofertas, contratos firmados, relaciones y conflictos)
        /// - GotyJuego (historialPremiosGoty: trofeos, podios, nominaciones y años celebrados)
        /// Totalmente compatible con partidas guardadas anteriormente.
        /// </summary>
        public void ImportarYRestaurarDatos(DatosEmpresaJugador datosGuardados, SaveSlotData respaldoSlot)
        {
            ResolverReferencias();

            int diaRespaldo = respaldoSlot != null && respaldoSlot.currentDay >= 1 ? Mathf.Clamp(respaldoSlot.currentDay, 1, 31) : 1;
            int mesRespaldo = respaldoSlot != null ? Mathf.Clamp(respaldoSlot.currentMonth, 1, 12) : 1;
            int anoRespaldo = respaldoSlot != null && respaldoSlot.currentYear >= 2000 ? respaldoSlot.currentYear : 2000;
            FechaCalendario fechaRespaldo = new FechaCalendario(diaRespaldo, mesRespaldo, anoRespaldo);

            bool vinoDeEmpresaGuardada = datosGuardados != null;
            if (vinoDeEmpresaGuardada)
            {
                datosEmpresa = datosGuardados;
                if (datosEmpresa.fechaFundacion.ano < 2000)
                {
                    datosEmpresa.fechaFundacion = new FechaCalendario(1, 1, 2000);
                }
                if (datosEmpresa.fechaActualPartida.ano < 2000)
                {
                    datosEmpresa.fechaActualPartida = fechaRespaldo;
                }
                if (datosEmpresa.juegosDesarrollados == null)
                {
                    datosEmpresa.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
                }
                if (datosEmpresa.juegoEnDesarrollo == null)
                {
                    datosEmpresa.juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false };
                }
                if (datosEmpresa.ciclosVentasActivos == null)
                {
                    datosEmpresa.ciclosVentasActivos = new List<CicloVentasActivo>();
                }
                if (datosEmpresa.contratosExclusividad == null)
                {
                    datosEmpresa.contratosExclusividad = new DatosPersistenciaExclusividades();
                }
                if (datosEmpresa.historialPremiosGoty == null)
                {
                    datosEmpresa.historialPremiosGoty = new DatosPersistenciaGoty();
                }
                if (datosEmpresa.historialFinanciero == null)
                {
                    datosEmpresa.historialFinanciero = new List<PuntoHistorialFinanciero>();
                }
                if (datosEmpresa.historialFinanciero.Count == 0)
                {
                    datosEmpresa.historialFinanciero.Add(new PuntoHistorialFinanciero(
                        datosEmpresa.fechaActualPartida.mes,
                        datosEmpresa.fechaActualPartida.ano,
                        datosEmpresa.dineroActualUSD,
                        datosEmpresa.fansTotalesEstudio));
                }
                var ult = datosEmpresa.historialFinanciero[datosEmpresa.historialFinanciero.Count - 1];
                _ultimoMesRegistradoFinanzas = ult.mes;
                _ultimoAnoRegistradoFinanzas = ult.ano;
            }
            else
            {
                // Respaldo compatible para partidas guardadas antes de implementar EmpresaJugador
                long fansRespaldo = respaldoSlot != null
                    ? (respaldoSlot.fansTotalesEstudio > 0L ? respaldoSlot.fansTotalesEstudio : respaldoSlot.fans)
                    : 0L;

                datosEmpresa = new DatosEmpresaJugador
                {
                    nombreEmpresa = respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.studioName)
                        ? respaldoSlot.studioName.Trim()
                        : "NovaByte Studios",
                    nombrePropietario = respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.ownerName)
                        ? respaldoSlot.ownerName.Trim()
                        : "Alex Mercer",
                    fechaFundacion = new FechaCalendario(1, 1, 2000),
                    fechaActualPartida = fechaRespaldo,
                    dineroActualUSD = respaldoSlot != null ? respaldoSlot.money : StudioHUDController.StartingMoneyMxn,
                    puntosInvestigacionActuales = respaldoSlot != null ? Math.Max(0, respaldoSlot.researchPoints) : StudioHUDController.StartingResearchPoints,
                    fansTotalesEstudio = Math.Max(0L, fansRespaldo),
                    juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>(),
                    juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false },
                    ciclosVentasActivos = new List<CicloVentasActivo>(),
                    contratosExclusividad = new DatosPersistenciaExclusividades(),
                    historialPremiosGoty = new DatosPersistenciaGoty()
                };
            }

            // Respaldo retrocompatible: si ciclosVentasActivos está vacío pero el slot antiguo tiene datosVentasMensualesJson
            if (datosEmpresa.ciclosVentasActivos.Count == 0 &&
                respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.datosVentasMensualesJson))
            {
                try
                {
                    DatosPersistenciaVentasMensuales legacyVentas = JsonUtility.FromJson<DatosPersistenciaVentasMensuales>(respaldoSlot.datosVentasMensualesJson);
                    if (legacyVentas != null && legacyVentas.ciclosActivos != null && legacyVentas.ciclosActivos.Count > 0)
                    {
                        datosEmpresa.ciclosVentasActivos = legacyVentas.ciclosActivos;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[EmpresaJugador] No se pudo leer respaldo datosVentasMensualesJson: {ex.Message}");
                }
            }

            // Respaldo retrocompatible: si historialPremiosGoty está vacío pero el slot tiene datosGotyJson
            bool gotyVacioEnEmpresa =
                (datosEmpresa.historialPremiosGoty.trofeosGoty == null || datosEmpresa.historialPremiosGoty.trofeosGoty.Count == 0) &&
                (datosEmpresa.historialPremiosGoty.registrosGoty == null || datosEmpresa.historialPremiosGoty.registrosGoty.Count == 0) &&
                (datosEmpresa.historialPremiosGoty.anosCelebrados == null || datosEmpresa.historialPremiosGoty.anosCelebrados.Count == 0);
            if (gotyVacioEnEmpresa && respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.datosGotyJson))
            {
                try
                {
                    DatosPersistenciaGoty legacyGoty = JsonUtility.FromJson<DatosPersistenciaGoty>(respaldoSlot.datosGotyJson);
                    if (legacyGoty != null)
                    {
                        datosEmpresa.historialPremiosGoty = legacyGoty;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[EmpresaJugador] No se pudo leer respaldo datosGotyJson: {ex.Message}");
                }
            }

            // 1. Restaurar catálogo de juegos desarrollados + referencia compartida al proyecto activo
            bool tieneDesarrolloValido =
                datosEmpresa.juegoEnDesarrollo != null &&
                datosEmpresa.juegoEnDesarrollo.tieneProyectoActivo &&
                datosEmpresa.juegoEnDesarrollo.proyecto != null &&
                !string.IsNullOrWhiteSpace(datosEmpresa.juegoEnDesarrollo.proyecto.nombreVideojuego);

            VideoJuegos.DatosProyectoVideojuego proyectoActivo = tieneDesarrolloValido
                ? datosEmpresa.juegoEnDesarrollo.proyecto
                : null;

            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.RestaurarHistorialYProyectoActivo(datosEmpresa.juegosDesarrollados, proyectoActivo);
            }

            // 2. Restaurar proyecto en desarrollo (HUD superior, PanelDesarrolloHUD, burbujas, fase y contadores)
            if (tieneDesarrolloValido)
            {
                DesarrolloJuegoManager gestorDesarrollo = AsegurarDesarrolloManager();
                if (gestorDesarrollo != null)
                {
                    bool restaurado = gestorDesarrollo.RestaurarDesarrolloDesdeGuardado(datosEmpresa.juegoEnDesarrollo);
                    if (!restaurado && studioHudController != null)
                    {
                        studioHudController.SetNoActiveProject();
                    }
                }
            }
            else
            {
                if (studioHudController != null)
                {
                    studioHudController.SetNoActiveProject();
                }

                if (respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.activeProjectName))
                {
                    Debug.LogWarning($"[EmpresaJugador] La partida antigua '{respaldoSlot.slotId}' tenía '{respaldoSlot.activeProjectName}' sin datos de desarrollo serializados; se limpió a 'Sin proyecto' para evitar bloqueo.");
                }
            }

            // 3. Restaurar ciclos de ventas activos (6 meses) y refrescar gráfica superior derecha
            VentasMensualesJuego gestorVentas = AsegurarVentasMensualesManager();
            if (gestorVentas != null)
            {
                gestorVentas.ImportarDatos(new DatosPersistenciaVentasMensuales
                {
                    ciclosActivos = datosEmpresa.ciclosVentasActivos
                });
                InterfazGraficaVentas panelGrafica = FindAnyObjectByType<InterfazGraficaVentas>(FindObjectsInactive.Include);
                if (panelGrafica != null)
                {
                    panelGrafica.ActualizarVisibilidadYDatos();
                }
            }

            // 4. Restaurar contratos de exclusividad (ofertas, firmados, historial, relaciones y conflictos)
            Exclusividad gestorExclusividad = AsegurarExclusividadManager();
            if (gestorExclusividad != null)
            {
                gestorExclusividad.ImportarDatos(datosEmpresa.contratosExclusividad, datosEmpresa.fechaActualPartida);
            }

            // 5. Restaurar historial de premios GOTY (trofeos, registros de podio, nominaciones y años celebrados)
            GotyJuego gestorGoty = AsegurarGotyManager();
            if (gestorGoty != null)
            {
                gestorGoty.ReiniciarParaNuevaPartida();
                gestorGoty.HistorialTrofeos.ImportarDatos(datosEmpresa.historialPremiosGoty);
            }

            // 6. Restaurar Motor Gráfico Propio (módulos Nv. 1..5, versión, vigencia y licenciamiento a terceros)
            MotoresGraficos gestorMotores = AsegurarMotoresGraficosManager();
            if (gestorMotores != null)
            {
                gestorMotores.ImportarDatos(datosEmpresa.motorGraficoPropio);
            }

            // 7. Restaurar Plantas/Oficinas, Personal Contratado (y nómina día 4) y Ciberseguridad
            PlantasOficinas gestorPlantas = AsegurarPlantasManager();
            if (gestorPlantas != null)
            {
                gestorPlantas.ImportarDatos(datosEmpresa.plantasOficinas);
            }

            Empleados gestorEmp = AsegurarEmpleadosManager();
            if (gestorEmp != null)
            {
                gestorEmp.ImportarDatos(datosEmpresa.personalEstudio);
            }

            EventosCiberseguridad gestorCiber = AsegurarCiberseguridadManager();
            if (gestorCiber != null)
            {
                gestorCiber.ImportarDatos(datosEmpresa.ciberseguridad);
            }

            SistemaInvestigacion gestorInv = AsegurarInvestigacionManager();
            if (gestorInv != null)
            {
                gestorInv.ImportarDatos(datosEmpresa.investigacionEstudio);
            }

            ContratosSoftware gestorCtr = AsegurarContratosSoftwareManager();
            if (gestorCtr != null)
            {
                gestorCtr.ImportarEstado(datosEmpresa.contratosSoftware);
            }

            TendenciasMercado gestorTend = AsegurarTendenciasMercadoManager();
            if (gestorTend != null)
            {
                gestorTend.ImportarDatos(datosEmpresa.tendenciasMercado);
            }

            SistemaMarketingYFerias gestorMkt = AsegurarMarketingYFeriasManager();
            if (gestorMkt != null)
            {
                gestorMkt.ImportarDatos(datosEmpresa.marketingYFerias);
            }

            SuscribirEventosConectados();
            OnDatosEmpresaActualizados?.Invoke(datosEmpresa);
        }
    }
}
