using System;
using System.Collections.Generic;
using System.Reflection;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Almacena y consolida todos los datos de un videojuego creado por el estudio
    /// (Nombre, Temática, Género, Sinergia, Dimensión, Estilo Visual, Historia, Calidad Gráfica,
    /// Clasificación por Edades, Escala Automática Indie/AA/AAA, Costo Total en USD y Semanas de Desarrollo).
    /// </summary>
    public class VideoJuegos : MonoBehaviour
    {
        public const int LongitudMinimaNombre = 2;
        public const int LongitudMaximaNombre = 45;
        public const float MultiplicadorVentasFinDeCicloProximo = DatosConsola.MultiplicadorVentasFinDeCicloProximo;
        public const float MultiplicadorVentasConsolaRetirada = DatosConsola.MultiplicadorVentasRetirada;
        public const string EtiquetaFinDeCicloProximo = DatosConsola.EtiquetaFinDeCicloProximo;
        public const string EtiquetaUltimoTituloConsola = DatosConsola.EtiquetaUltimoTitulo;

        [Serializable]
        public class ResultadoLanzamientoConsola
        {
            public string idConsola;
            public string nombreConsola;
            public string nombreEmpresa;
            public EstadoCicloConsola estadoAlLanzar;
            public bool finDeCicloProximo;
            public bool ultimoTituloConsola;
            public string etiquetaEstado;
            public float multiplicadorVentasPorCiclo = 1.0f;
        }

        [Serializable]
        public class DatosProyectoVideojuego
        {
            [Header("Identidad del Videojuego")]
            public string idProyecto;
            public string nombreVideojuego;
            public TipoProyectoHype tipoProyecto = TipoProyectoHype.NuevaIP;

            [Header("0. Motor Gráfico Seleccionado")]
            public string idMotorGrafico = "";
            public string nombreMotorGrafico = "";
            public string versionMotorGrafico = "";
            public bool esMotorPropio = false;
            public float costoLicenciaMotorUSD = 0f;
            public float porcentajeRegaliaMotor = 0f;
            public int nivelPotenciaMotor = 1;
            public int nivelOptimizacionMotor = 2;
            public int nivelTecnologiasMotor = 1;
            public int nivelConsolasMotor = 1;
            public int nivelProductividadMotor = 1;

            [Header("1. Temática y 2. Género")]
            public string idTematica;
            public string nombreTematica;
            public string idGenero;
            public string nombreGenero;
            public ResultadoSinergia sinergiaTematicaGenero;

            [Header("3. Dimensión y Estilo Visual")]
            public TipoDimension dimension;
            public string idDimension;
            public string nombreDimension;
            public string idEstiloVisual;
            public string nombreEstiloVisual;

            [Header("4. Clasificación por Edades y Escala Automática (Indie / AA / AAA)")]
            public ClasificacionEdad clasificacionEdadRecomendada;
            public ClasificacionEdad clasificacionEdad;
            public string idClasificacionEdad;
            public string etiquetaClasificacionUI;
            public string subtituloClasificacion;
            public ResultadoEvaluacionContenido evaluacionContenidoEdad;
            public ResultadoSinergiaTono sinergiaTonoEdad;
            public EscalaProduccion escalaProduccion;
            public string idEscalaProduccion;
            public string siglaEscalaProduccion;
            public string nombreEscalaProduccion;

            [Header("5. Producción Avanzada (Historia, Calidad Gráfica, Música/Audio, Doblaje y Mecánicas)")]
            public DatosHistoriaProyecto historia = new DatosHistoriaProyecto();
            public DatosCalidadGraficaProyecto calidadGrafica = new DatosCalidadGraficaProyecto();
            public DatosMusicaAudioProyecto musicaAudio = new DatosMusicaAudioProyecto();
            public DatosIdiomasDoblajeProyecto idiomasDoblaje = new DatosIdiomasDoblajeProyecto();
            public DatosMecanicasSistemasProyecto mecanicasSistemas = new DatosMecanicasSistemasProyecto();
            public DatosJuegoComoServicioProyecto juegoComoServicio = new DatosJuegoComoServicioProyecto();
            public DatosCalidadTecnicaProyecto calidadTecnica = new DatosCalidadTecnicaProyecto();
            public DatosMundoProgresionProyecto mundoProgresion = new DatosMundoProgresionProyecto();
            public DatosLanzamientoProyecto lanzamiento = new DatosLanzamientoProyecto();

            [Header("Costos en USD, Tiempos y Estado Posterior")]
            public float costoBaseGeneroYDimensionUSD;
            public float costoHistoriaUSD;
            public float costoCalidadGraficaUSD;
            public float costoMusicaAudioUSD;
            public float costoDoblajeUSD;
            public float costoMecanicasUSD;
            public float costoJuegoComoServicioUSD;
            public float costoCalidadTecnicaUSD;
            public float costoMundoProgresionUSD;
            public float costoLanzamientoUSD;
            public float costoMantenimientoMensualServicioUSD;
            public ResumenEvaluacionMecanicas evaluacionMecanicas;
            public ResumenCalidadTecnica resumenCalidadTecnica;
            public ResumenMundoProgresion resumenMundoProgresion;
            public ResumenLanzamientoProyecto resumenLanzamiento;
            public float bonusHypeAudioPorcentaje;
            public ResultadoSinergiaMusica sinergiaMusica;

            [Header("Hype y Fans Esperando del Proyecto (Temporal)")]
            public long fansPorMarketingManual;
            public long fansEsperandoProyecto;
            public float porcentajeHypeProyecto;
            public DesgloseHypeProyecto desgloseHype;
            public EstadoMarketingProyecto marketingActivo = new EstadoMarketingProyecto();

            public float costoExtraClasificacionUSD;
            public float costoExtraEscalaUSD;
            public float costoTotalEstimadoUSD;
            public int semanasTotalesEstimadas;
            public int anoInicioDesarrollo;
            public int anoLanzamiento;
            public FechaCalendario fechaLanzamientoExacta;
            public List<string> consolasConservadasAlIniciar = new List<string>();
            public bool ultimoTituloConsola;
            public string etiquetaUltimoTitulo = "";
            public List<ResultadoLanzamientoConsola> resultadosConsolasAlLanzar = new List<ResultadoLanzamientoConsola>();
            public bool enDesarrollo;
            public bool finalizado;
            public float progresoDesarrollo01;
            public float calificacionFinal;
            public long unidadesVendidas;
            public float ingresosAcumuladosUSD;

            [Header("Metadatos de Port a Otras Consolas")]
            public bool esPortConsola = false;
            public string idJuegoOriginalPort = "";
            public string nombreJuegoOriginalPort = "";
            public int anoLanzamientoOriginalPort = 0;
            public int anosDiferenciaPort = 0;
            public float factorAntiguedadPort = 1f;
            public float notaOriginalPort = 0f;

            [Header("Metadatos de Saga / Secuela / Remake")]
            public string nombreSagaBase = "";
            public int numeroEntregaSaga = 1;
            public string idJuegoOrigenSaga = "";
            public string nombreJuegoOrigenSaga = "";
            public int anoLanzamientoOrigen = 0;
            public int exigenciaGraficaOriginalRemake = 0;
            public int misionesSecundariasOriginalesRemake = 0;

            [Header("Estado Vivo Post-Lanzamiento (Bugs persistentes, Parches, DLCs y Temporadas)")]
            public int bugsActualesEnVivo = 0;
            public int parchesPublicados = 0;
            public int dlcsPublicados = 0;
            public int temporadasPublicadas = 0;
            public long ingresosExtraPostLanzamientoUSD = 0L;

            [Header("Metadatos cuando este proyecto es un Parche / DLC / Temporada")]
            public bool esActualizacionPostLanzamiento = false;
            public TipoActualizacionPostLanzamiento tipoActualizacionPost = TipoActualizacionPostLanzamiento.Ninguna;
            public AlcanceActualizacionPost alcanceActualizacionPost = AlcanceActualizacionPost.Estandar;
            public string idJuegoBaseActualizacion = "";
            public string nombreJuegoBaseActualizacion = "";
            public int bugsHeredadosAlIniciar = 0;
            public int bugsNuevosEstimadosActualizacion = 0;
            public int precioVentaDLCUSD = 0;

            [Header("Metadatos cuando este proyecto es un Contrato Externo / Encargo de Software")]
            public bool esContratoExterno = false;
            public string idContratoExterno = "";
            public string nombreEmpresaContrato = "";
            public int metaDisenoContrato = 0;
            public int metaTecnologiaContrato = 0;
            public int bugsInicialesContrato = 0;
            public int diasPlazoContrato = 0;
            public long pagoTotalContratoUSD = 0L;

            public bool EsSecuela => tipoProyecto == TipoProyectoHype.Secuela;
            public bool EsRemake => tipoProyecto == TipoProyectoHype.Remake;
            public bool EsJuegoComoServicio => juegoComoServicio != null && juegoComoServicio.activarJuegoComoServicio;
            public string VersionActualTexto => $"v1.{Math.Max(0, parchesPublicados)}";
        }

        [Header("Nombre y Costo de Producción Total Acumulado (USD)")]
        [SerializeField] private string nombreVideojuegoActual = "Proyecto Sin Nombre";
        [SerializeField] private float costoTotalProduccionUSD;
        [SerializeField] private long fansTotalesEstudioRespaldo = 0L;

        [Header("Almacenamiento de Proyectos del Estudio")]
        [SerializeField] private DatosProyectoVideojuego proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
        [SerializeField] private DatosProyectoVideojuego proyectoActivoEnDesarrollo;
        [SerializeField] private List<DatosProyectoVideojuego> historialVideojuegosCreados = new List<DatosProyectoVideojuego>();
        [SerializeField] private HistorialEstudioResenas historialResenas = new HistorialEstudioResenas();

        [Header("Referencias a los Módulos de Lógica")]
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private DimensionEstiloVisual dimensionEstiloVisual;
        [SerializeField] private ClasificacionesJuegos clasificacionesJuegos;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private EmpresasConsolas empresasConsolas;

        public Exclusividad ExclusividadManager => exclusividadManager;
        public ConsolasJuego ConsolasJuegoManager => consolasJuego;
        public EmpresasConsolas EmpresasConsolasManager => empresasConsolas;

        public string NombreVideojuegoActual => nombreVideojuegoActual;
        public float CostoTotalProduccionUSD => costoTotalProduccionUSD;
        public long FansTotalesEstudio => studioHudController != null ? studioHudController.FansTotalesEstudio : fansTotalesEstudioRespaldo;
        public long UsuariosInteresadosProyecto => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.fansEsperandoProyecto : 0L;
        public long UsuariosInteresadosActuales => UsuariosInteresadosProyecto;
        public long FansEsperandoProyecto => UsuariosInteresadosProyecto;
        public float PorcentajeHypeProyecto => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.porcentajeHypeProyecto : 0f;
        public long FansEsperandoActuales => UsuariosInteresadosProyecto;
        public float PorcentajeHypeActual => PorcentajeHypeProyecto;
        public DesgloseHypeProyecto DesgloseHypeActual => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.desgloseHype : default;
        public DatosProyectoVideojuego ProyectoActualEnConfiguracion => proyectoActualEnConfiguracion;
        public DatosProyectoVideojuego ProyectoActivoEnDesarrollo => proyectoActivoEnDesarrollo;
        public IReadOnlyList<DatosProyectoVideojuego> HistorialVideojuegosCreados => historialVideojuegosCreados;
        public HistorialEstudioResenas HistorialResenas => historialResenas ?? (historialResenas = new HistorialEstudioResenas());
        public int TotalVideojuegosCreados => historialVideojuegosCreados != null ? historialVideojuegosCreados.Count : 0;

        public PerfilReglasProduccion PerfilReglasActual { get; private set; }
        public int AnoActualJuego => timeControlManager != null ? timeControlManager.CurrentYear : 2000;
        public FechaCalendario FechaActualJuego => timeControlManager != null
            ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
            : new FechaCalendario(1, 1, 2000);

        public event Action<string> OnNombreVideojuegoCambiado;
        public event Action<string> OnNombreVideojuegoConfirmado;
        public event Action<float> OnCostoTotalProduccionActualizado;
        public event Action<DesgloseHypeProyecto> OnHypeProyectoActualizado;
        public event Action<DatosProyectoVideojuego> OnDatosProyectoActualizados;
        public event Action<DatosProyectoVideojuego> OnVideojuegoRegistradoParaDesarrollo;

        private void Awake()
        {
            ResolverReferencias();
            SincronizarDatosProyectoEnConfiguracion();
        }

        private void ResolverReferencias()
        {
            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }
            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }
            if (dimensionEstiloVisual == null)
            {
                dimensionEstiloVisual = GetComponent<DimensionEstiloVisual>() ?? FindAnyObjectByType<DimensionEstiloVisual>();
            }
            if (clasificacionesJuegos == null)
            {
                clasificacionesJuegos = GetComponent<ClasificacionesJuegos>() ?? FindAnyObjectByType<ClasificacionesJuegos>();
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }
            if (studioHudController == null)
            {
                studioHudController = FindAnyObjectByType<StudioHUDController>();
            }
            if (gameHudController == null)
            {
                gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>();
            }
            if (exclusividadManager == null)
            {
                exclusividadManager = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = GetComponent<EmpresasConsolas>() ?? FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = gameObject.AddComponent<EmpresasConsolas>();
            }
            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
            if (consolasJuego == null)
            {
                consolasJuego = gameObject.AddComponent<ConsolasJuego>();
            }
        }

        // =====================================================================
        // LÓGICA DE NOMBRE DEL VIDEOJUEGO
        // =====================================================================

        public void EstablecerNombreVideojuego(string nuevoNombre)
        {
            string limpio = string.IsNullOrWhiteSpace(nuevoNombre) ? string.Empty : nuevoNombre.Trim();
            if (limpio.Length > LongitudMaximaNombre)
            {
                limpio = limpio.Substring(0, LongitudMaximaNombre);
            }

            nombreVideojuegoActual = limpio;
            if (proyectoActualEnConfiguracion != null)
            {
                proyectoActualEnConfiguracion.nombreVideojuego = nombreVideojuegoActual;
            }

            OnNombreVideojuegoCambiado?.Invoke(nombreVideojuegoActual);
        }

        public bool ValidarNombreVideojuego(string nombreCandidato, out string mensajeValidacion)
        {
            if (string.IsNullOrWhiteSpace(nombreCandidato))
            {
                mensajeValidacion = "Escribe un nombre para tu videojuego antes de continuar.";
                return false;
            }

            string limpio = nombreCandidato.Trim();
            if (limpio.Length < LongitudMinimaNombre)
            {
                mensajeValidacion = $"El nombre debe tener al menos {LongitudMinimaNombre} caracteres.";
                return false;
            }

            if (limpio.Length > LongitudMaximaNombre)
            {
                mensajeValidacion = $"El nombre no puede exceder {LongitudMaximaNombre} caracteres.";
                return false;
            }

            mensajeValidacion = "Nombre válido.";
            return true;
        }

        public string GenerarNombreSugerido()
        {
            ResolverReferencias();

            string tematicaNombre = (tematicasJuegos != null && tematicasJuegos.TematicaActualSeleccionada != null)
                ? tematicasJuegos.TematicaActualSeleccionada.nombreTematica
                : "Horizonte";

            string[] prefijos = { "Project", "Chronicles of", "Legends of", "Rise of", "Echoes of", "Shadow" };
            int idx = UnityEngine.Random.Range(0, prefijos.Length);
            EstablecerNombreVideojuego($"{prefijos[idx]}: {tematicaNombre}");
            return nombreVideojuegoActual;
        }

        public bool ConfirmarNombreYContinuar(out string mensajeValidacion)
        {
            if (!ValidarNombreVideojuego(nombreVideojuegoActual, out mensajeValidacion))
            {
                return false;
            }

            nombreVideojuegoActual = nombreVideojuegoActual.Trim();
            SincronizarDatosProyectoEnConfiguracion();
            OnNombreVideojuegoConfirmado?.Invoke(nombreVideojuegoActual);
            return true;
        }

        // =====================================================================
        // CÁLCULO Y ALMACENAMIENTO DEL COSTO DE PRODUCCIÓN TOTAL (USD)
        // =====================================================================

        public float CalcularCostoPrevioGeneroYDimension()
        {
            ResolverReferencias();

            GenerosJuegos.DatosGenero genero = ObtenerGeneroSeleccionadoOFallback();
            if (genero == null)
            {
                return 250_000f;
            }

            if (dimensionEstiloVisual != null)
            {
                return dimensionEstiloVisual.CalcularCostoDesarrolloConDimensionYEstilo(genero);
            }

            return genero.costoBaseDesarrollo;
        }

        public float CalcularYActualizarCostoTotalProduccion()
        {
            ResolverReferencias();

            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }
            if (proyectoActualEnConfiguracion.historia == null)
            {
                proyectoActualEnConfiguracion.historia = new DatosHistoriaProyecto();
            }
            if (proyectoActualEnConfiguracion.calidadGrafica == null)
            {
                proyectoActualEnConfiguracion.calidadGrafica = new DatosCalidadGraficaProyecto();
            }
            if (proyectoActualEnConfiguracion.musicaAudio == null)
            {
                proyectoActualEnConfiguracion.musicaAudio = new DatosMusicaAudioProyecto();
            }
            if (proyectoActualEnConfiguracion.idiomasDoblaje == null)
            {
                proyectoActualEnConfiguracion.idiomasDoblaje = new DatosIdiomasDoblajeProyecto();
            }
            if (proyectoActualEnConfiguracion.mecanicasSistemas == null)
            {
                proyectoActualEnConfiguracion.mecanicasSistemas = new DatosMecanicasSistemasProyecto();
            }
            if (proyectoActualEnConfiguracion.juegoComoServicio == null)
            {
                proyectoActualEnConfiguracion.juegoComoServicio = new DatosJuegoComoServicioProyecto();
            }
            if (proyectoActualEnConfiguracion.calidadTecnica == null)
            {
                proyectoActualEnConfiguracion.calidadTecnica = new DatosCalidadTecnicaProyecto();
            }
            if (proyectoActualEnConfiguracion.mundoProgresion == null)
            {
                proyectoActualEnConfiguracion.mundoProgresion = new DatosMundoProgresionProyecto();
            }
            if (proyectoActualEnConfiguracion.lanzamiento == null)
            {
                proyectoActualEnConfiguracion.lanzamiento = new DatosLanzamientoProyecto();
            }

            float costoGeneroYDimension = CalcularCostoPrevioGeneroYDimension();
            float costoHistoria = ReglasProduccion.CalcularCostoHistoriaUSD(proyectoActualEnConfiguracion.historia);
            int anoActual = AnoActualJuego;
            float costoGraficos = ReglasProduccion.CalcularCostoGraficosUSD(proyectoActualEnConfiguracion.calidadGrafica, anoActual);
            float costoMusicaAudio = MusicaAudioJuego.CalcularCostoMusicaAudioUSD(proyectoActualEnConfiguracion.musicaAudio, anoActual);
            float costoDoblaje = IdiomaDoblajeJuegos.CalcularCostoDoblajeUSD(proyectoActualEnConfiguracion.idiomasDoblaje);
            float costoMecanicas = MecanicasSistemasJuegos.CalcularCostoMecanicasUSD(proyectoActualEnConfiguracion.mecanicasSistemas);
            float costoServicio = JuegosDeServicio.CalcularCostoServicioUSD(proyectoActualEnConfiguracion.juegoComoServicio, anoActual);
            float costoTecnica = CalidadTecnicaJuegos.CalcularCostoCalidadTecnicaUSD(
                proyectoActualEnConfiguracion.calidadTecnica,
                proyectoActualEnConfiguracion.mecanicasSistemas,
                proyectoActualEnConfiguracion.juegoComoServicio,
                anoActual);
            float costoMundo = MundoProgresion.CalcularCostoMundoUSD(proyectoActualEnConfiguracion.mundoProgresion, anoActual);
            float costoLanzamiento = LanzamientosJuegos.CalcularCostoLanzamientoUSD(
                proyectoActualEnConfiguracion.lanzamiento, exclusividadManager, anoActual, consolasJuego, FechaActualJuego);
            float mantMensualServicio = JuegosDeServicio.CalcularMantenimientoMensualUSD(proyectoActualEnConfiguracion.juegoComoServicio, anoActual);

            proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD = Mathf.Round(costoGeneroYDimension);
            proyectoActualEnConfiguracion.costoHistoriaUSD = Mathf.Round(costoHistoria);
            proyectoActualEnConfiguracion.costoCalidadGraficaUSD = Mathf.Round(costoGraficos);
            proyectoActualEnConfiguracion.costoMusicaAudioUSD = Mathf.Round(costoMusicaAudio);
            proyectoActualEnConfiguracion.costoDoblajeUSD = Mathf.Round(costoDoblaje);
            proyectoActualEnConfiguracion.costoMecanicasUSD = Mathf.Round(costoMecanicas);
            proyectoActualEnConfiguracion.costoJuegoComoServicioUSD = Mathf.Round(costoServicio);
            proyectoActualEnConfiguracion.costoCalidadTecnicaUSD = Mathf.Round(costoTecnica);
            proyectoActualEnConfiguracion.costoMundoProgresionUSD = Mathf.Round(costoMundo);
            proyectoActualEnConfiguracion.costoLanzamientoUSD = Mathf.Round(costoLanzamiento);
            proyectoActualEnConfiguracion.costoMantenimientoMensualServicioUSD = Mathf.Round(mantMensualServicio);

            ResultadoSinergiaMusica sinMusica = MusicaAudioJuego.EvaluarSinergiaMusica(
                proyectoActualEnConfiguracion.musicaAudio.composicionMusical,
                proyectoActualEnConfiguracion.idTematica,
                proyectoActualEnConfiguracion.idGenero,
                proyectoActualEnConfiguracion.dimension,
                proyectoActualEnConfiguracion.historia.epoca);
            proyectoActualEnConfiguracion.sinergiaMusica = sinMusica;
            proyectoActualEnConfiguracion.bonusHypeAudioPorcentaje =
                MusicaAudioJuego.EstaComposicionDesbloqueada(proyectoActualEnConfiguracion.musicaAudio.composicionMusical)
                    ? sinMusica.bonoHypePorcentaje
                    : 0f;

            float costoMotor = proyectoActualEnConfiguracion != null ? Mathf.Max(0f, proyectoActualEnConfiguracion.costoLicenciaMotorUSD) : 0f;

            // Especialidad CEO Magnate: -10% en costos de marketing y licencias (motor y plataformas)
            if (SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual() == EspecialidadCEO.Magnate)
            {
                costoMotor = Mathf.Round(costoMotor * 0.90f);
                costoLanzamiento = Mathf.Round(costoLanzamiento * 0.90f);
                proyectoActualEnConfiguracion.costoLanzamientoUSD = costoLanzamiento;
            }

            costoTotalProduccionUSD = Mathf.Round(costoMotor + costoGeneroYDimension + costoHistoria + costoGraficos + costoMusicaAudio + costoDoblaje + costoMecanicas + costoServicio + costoTecnica + costoMundo + costoLanzamiento);

            OnCostoTotalProduccionActualizado?.Invoke(costoTotalProduccionUSD);
            return costoTotalProduccionUSD;
        }

        public float CalcularCostoTotalVideojuego()
        {
            return CalcularYActualizarCostoTotalProduccion();
        }

        public int CalcularSemanasPreviasGeneroYDimension()
        {
            ResolverReferencias();

            GenerosJuegos.DatosGenero genero = ObtenerGeneroSeleccionadoOFallback();
            if (genero == null)
            {
                return 24;
            }

            if (dimensionEstiloVisual != null)
            {
                return dimensionEstiloVisual.CalcularSemanasDesarrolloConDimensionYEstilo(genero);
            }

            return genero.semanasBase;
        }

        public int CalcularSemanasTotalesVideojuego()
        {
            int semanasBase = CalcularSemanasPreviasGeneroYDimension();
            int semanasHistoria = proyectoActualEnConfiguracion != null
                ? ReglasProduccion.CalcularSemanasHistoria(proyectoActualEnConfiguracion.historia)
                : 0;
            int semanasGraficos = proyectoActualEnConfiguracion != null
                ? ReglasProduccion.CalcularSemanasGraficos(proyectoActualEnConfiguracion.calidadGrafica, AnoActualJuego)
                : 0;
            int semanasMusicaAudio = proyectoActualEnConfiguracion != null
                ? MusicaAudioJuego.CalcularSemanasMusicaAudio(proyectoActualEnConfiguracion.musicaAudio, AnoActualJuego)
                : 0;
            int semanasDoblaje = proyectoActualEnConfiguracion != null
                ? IdiomaDoblajeJuegos.CalcularSemanasDoblaje(proyectoActualEnConfiguracion.idiomasDoblaje)
                : 0;
            int semanasMecanicas = proyectoActualEnConfiguracion != null
                ? MecanicasSistemasJuegos.CalcularSemanasMecanicas(proyectoActualEnConfiguracion.mecanicasSistemas)
                : 0;
            int semanasServicio = proyectoActualEnConfiguracion != null
                ? JuegosDeServicio.CalcularSemanasServicio(proyectoActualEnConfiguracion.juegoComoServicio, AnoActualJuego)
                : 0;
            int semanasTecnica = proyectoActualEnConfiguracion != null
                ? CalidadTecnicaJuegos.CalcularSemanasCalidadTecnica(
                    proyectoActualEnConfiguracion.calidadTecnica,
                    proyectoActualEnConfiguracion.mecanicasSistemas,
                    proyectoActualEnConfiguracion.juegoComoServicio,
                    AnoActualJuego)
                : 0;
            int semanasMundo = proyectoActualEnConfiguracion != null
                ? MundoProgresion.CalcularSemanasMundo(proyectoActualEnConfiguracion.mundoProgresion, AnoActualJuego)
                : 0;
            int semanasLanzamiento = proyectoActualEnConfiguracion != null
                ? LanzamientosJuegos.CalcularSemanasLanzamiento(proyectoActualEnConfiguracion.lanzamiento, exclusividadManager, AnoActualJuego, consolasJuego, FechaActualJuego)
                : 0;

            // Aplicar ahorro de porteo y productividad del Motor Gráfico seleccionado
            if (proyectoActualEnConfiguracion != null && !string.IsNullOrWhiteSpace(proyectoActualEnConfiguracion.idMotorGrafico))
            {
                if (proyectoActualEnConfiguracion.nivelConsolasMotor >= 5 && semanasLanzamiento > 0)
                {
                    semanasLanzamiento = Mathf.Max(1, Mathf.RoundToInt(semanasLanzamiento * 0.60f));
                }
                else if (proyectoActualEnConfiguracion.nivelConsolasMotor >= 4 && semanasLanzamiento > 0)
                {
                    semanasLanzamiento = Mathf.Max(1, Mathf.RoundToInt(semanasLanzamiento * 0.85f));
                }
            }

            int totalBruto = semanasBase + semanasHistoria + semanasGraficos + semanasMusicaAudio + semanasDoblaje + semanasMecanicas + semanasServicio + semanasTecnica + semanasMundo + semanasLanzamiento;
            if (proyectoActualEnConfiguracion != null && !string.IsNullOrWhiteSpace(proyectoActualEnConfiguracion.idMotorGrafico))
            {
                float redProd = MotoresGraficos.ObtenerReduccionSemanasPorcentaje(proyectoActualEnConfiguracion.nivelProductividadMotor) / 100f;
                if (redProd > 0f)
                {
                    totalBruto = Mathf.Max(4, Mathf.RoundToInt(totalBruto * (1f - redProd)));
                }
            }

            // Calcular duración estimada real según las barras de Diseño + Tecnología y el equipo contratado actual
            Empleados gestorEmpleados = FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            EspecialidadCEO espCEO = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
            MetasDesarrolloProyecto metas = SistemaBarrasDesarrollo.CalcularMetasProyecto(
                proyectoActualEnConfiguracion,
                gestorEmpleados,
                espCEO);

            return Mathf.Max(2, metas.semanasEstimadasConEquipoActual);
        }

        public DatosProyectoVideojuego SincronizarDatosProyectoEnConfiguracion()
        {
            ResolverReferencias();

            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }
            if (proyectoActualEnConfiguracion.historia == null)
            {
                proyectoActualEnConfiguracion.historia = new DatosHistoriaProyecto();
            }
            if (proyectoActualEnConfiguracion.calidadGrafica == null)
            {
                proyectoActualEnConfiguracion.calidadGrafica = new DatosCalidadGraficaProyecto();
            }
            if (proyectoActualEnConfiguracion.musicaAudio == null)
            {
                proyectoActualEnConfiguracion.musicaAudio = new DatosMusicaAudioProyecto();
            }
            if (proyectoActualEnConfiguracion.idiomasDoblaje == null)
            {
                proyectoActualEnConfiguracion.idiomasDoblaje = new DatosIdiomasDoblajeProyecto();
            }
            if (proyectoActualEnConfiguracion.mecanicasSistemas == null)
            {
                proyectoActualEnConfiguracion.mecanicasSistemas = new DatosMecanicasSistemasProyecto();
            }
            if (proyectoActualEnConfiguracion.juegoComoServicio == null)
            {
                proyectoActualEnConfiguracion.juegoComoServicio = new DatosJuegoComoServicioProyecto();
            }
            if (proyectoActualEnConfiguracion.calidadTecnica == null)
            {
                proyectoActualEnConfiguracion.calidadTecnica = new DatosCalidadTecnicaProyecto();
            }
            if (proyectoActualEnConfiguracion.mundoProgresion == null)
            {
                proyectoActualEnConfiguracion.mundoProgresion = new DatosMundoProgresionProyecto();
            }
            if (proyectoActualEnConfiguracion.lanzamiento == null)
            {
                proyectoActualEnConfiguracion.lanzamiento = new DatosLanzamientoProyecto();
            }

            TematicasJuegos.DatosTematica tematica = tematicasJuegos != null ? tematicasJuegos.TematicaActualSeleccionada : null;
            GenerosJuegos.DatosGenero genero = ObtenerGeneroSeleccionadoOFallback();
            DimensionEstiloVisual.DatosDimension dim = dimensionEstiloVisual != null ? dimensionEstiloVisual.DatosDimensionActual : null;
            DimensionEstiloVisual.DatosEstiloVisual estilo = dimensionEstiloVisual != null ? dimensionEstiloVisual.EstiloVisualActualSeleccionado : null;

            string idTematicaActual = tematica != null ? tematica.idTematica : "accion_cyber";
            string idGeneroActual = genero != null ? genero.idGenero : "fps";
            TipoDimension dimActual = dim != null ? dim.tipoDimension : TipoDimension.Dimension2D;
            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;

            // Evaluar y aplicar restricciones automáticas de ReglasProduccion, MusicaAudioJuego e IdiomaDoblajeJuegos
            PerfilReglasActual = ReglasProduccion.EvaluarPerfil(idGeneroActual, dimActual, idTematicaActual, anoActual);
            ReglasProduccion.AplicarRestricciones(
                PerfilReglasActual,
                proyectoActualEnConfiguracion.historia,
                proyectoActualEnConfiguracion.calidadGrafica);
            MusicaAudioJuego.AplicarRestricciones(proyectoActualEnConfiguracion.musicaAudio, anoActual);
            IdiomaDoblajeJuegos.AplicarRestricciones(proyectoActualEnConfiguracion.idiomasDoblaje);
            JuegosDeServicio.AplicarRestricciones(proyectoActualEnConfiguracion.juegoComoServicio, anoActual);
            CalidadTecnicaJuegos.AplicarRestricciones(
                proyectoActualEnConfiguracion.calidadTecnica,
                proyectoActualEnConfiguracion.mecanicasSistemas,
                proyectoActualEnConfiguracion.juegoComoServicio,
                anoActual);
            MundoProgresion.AplicarRestricciones(proyectoActualEnConfiguracion.mundoProgresion, anoActual);
            LanzamientosJuegos.AplicarRestricciones(
                proyectoActualEnConfiguracion.lanzamiento,
                proyectoActualEnConfiguracion.juegoComoServicio,
                exclusividadManager,
                anoActual,
                consolasJuego,
                FechaActualJuego);

            // 1. Actualizar el costo de producción total en USD (incluyendo Historia y Gráficos)
            float costoTotalUSD = CalcularYActualizarCostoTotalProduccion();

            // 2. Asignar automáticamente la escala (Indie / AA / AAA) y recalcular clasificación por edad según Tono Narrativo
            ResultadoSinergiaTono sinergiaTono;
            ClasificacionEdad clasifConTono;
            if (clasificacionesJuegos != null)
            {
                clasificacionesJuegos.EvaluarYAsignarEscalaAutomatica(costoTotalUSD);
                clasifConTono = clasificacionesJuegos.RecalcularClasificacionConTono(
                    idTematicaActual,
                    idGeneroActual,
                    proyectoActualEnConfiguracion.historia.tonoNarrativo);
                sinergiaTono = clasificacionesJuegos.SinergiaTonoActual;
            }
            else
            {
                clasifConTono = NivelContenido.EvaluarClasificacionConTono(
                    idTematicaActual,
                    idGeneroActual,
                    proyectoActualEnConfiguracion.historia.tonoNarrativo,
                    out _,
                    out sinergiaTono);
            }

            ClasificacionesJuegos.DatosClasificacionEdad clasif = clasificacionesJuegos != null ? clasificacionesJuegos.DatosClasificacionActual : null;
            ClasificacionesJuegos.DatosEscalaProduccion escala = clasificacionesJuegos != null ? clasificacionesJuegos.DatosEscalaActual : null;

            if (string.IsNullOrWhiteSpace(proyectoActualEnConfiguracion.idProyecto))
            {
                proyectoActualEnConfiguracion.idProyecto = $"game_{DateTime.UtcNow.Ticks}";
            }

            proyectoActualEnConfiguracion.nombreVideojuego = string.IsNullOrWhiteSpace(nombreVideojuegoActual)
                ? "Proyecto Sin Nombre"
                : nombreVideojuegoActual.Trim();

            if (string.IsNullOrWhiteSpace(proyectoActualEnConfiguracion.idMotorGrafico))
            {
                DatosMotorGrafico motorDef = MotoresGraficos.ObtenerMotorPorDefectoEnAno(anoActual);
                if (motorDef != null)
                {
                    AplicarDatosMotorAProyecto(proyectoActualEnConfiguracion, motorDef);
                }
            }

            proyectoActualEnConfiguracion.idTematica = idTematicaActual;
            proyectoActualEnConfiguracion.nombreTematica = tematica != null ? tematica.nombreTematica : "Ciberpunk";

            proyectoActualEnConfiguracion.idGenero = idGeneroActual;
            proyectoActualEnConfiguracion.nombreGenero = genero != null ? genero.nombreGenero : "Shooter en Primera Persona (FPS)";
            proyectoActualEnConfiguracion.sinergiaTematicaGenero = CompatibilidadJuegos.EvaluarCompatibilidad(
                proyectoActualEnConfiguracion.idTematica,
                proyectoActualEnConfiguracion.idGenero);

            proyectoActualEnConfiguracion.dimension = dimActual;
            proyectoActualEnConfiguracion.idDimension = dim != null ? dim.idDimension : "2d";
            proyectoActualEnConfiguracion.nombreDimension = dim != null ? dim.nombreDimension : "Dimensión 2D";

            proyectoActualEnConfiguracion.idEstiloVisual = estilo != null ? estilo.idEstilo : "pixel_art";
            proyectoActualEnConfiguracion.nombreEstiloVisual = estilo != null ? estilo.nombreEstilo : "Pixel Art";

            // Recalcular sinergia musical ya con Temática, Género, Dimensión y Época sincronizados
            ResultadoSinergiaMusica sinMusicaActual = MusicaAudioJuego.EvaluarSinergiaMusica(
                proyectoActualEnConfiguracion.musicaAudio.composicionMusical,
                proyectoActualEnConfiguracion.idTematica,
                proyectoActualEnConfiguracion.idGenero,
                proyectoActualEnConfiguracion.dimension,
                proyectoActualEnConfiguracion.historia.epoca);
            proyectoActualEnConfiguracion.sinergiaMusica = sinMusicaActual;
            proyectoActualEnConfiguracion.bonusHypeAudioPorcentaje =
                MusicaAudioJuego.EstaComposicionDesbloqueada(proyectoActualEnConfiguracion.musicaAudio.composicionMusical)
                    ? sinMusicaActual.bonoHypePorcentaje
                    : 0f;
            proyectoActualEnConfiguracion.evaluacionMecanicas = MecanicasSistemasJuegos.EvaluarProyectoMecanicas(
                proyectoActualEnConfiguracion.mecanicasSistemas,
                proyectoActualEnConfiguracion.idGenero,
                proyectoActualEnConfiguracion.idTematica);
            proyectoActualEnConfiguracion.resumenCalidadTecnica = CalidadTecnicaJuegos.EvaluarResumenTecnico(
                proyectoActualEnConfiguracion.calidadTecnica,
                proyectoActualEnConfiguracion.mecanicasSistemas,
                proyectoActualEnConfiguracion.juegoComoServicio,
                anoActual);
            proyectoActualEnConfiguracion.resumenMundoProgresion = MundoProgresion.EvaluarResumenMundo(
                proyectoActualEnConfiguracion.mundoProgresion,
                proyectoActualEnConfiguracion.mecanicasSistemas,
                proyectoActualEnConfiguracion.calidadGrafica,
                proyectoActualEnConfiguracion.idGenero,
                anoActual);
            proyectoActualEnConfiguracion.resumenLanzamiento = LanzamientosJuegos.EvaluarResumenLanzamiento(
                proyectoActualEnConfiguracion.lanzamiento,
                exclusividadManager,
                proyectoActualEnConfiguracion.idGenero,
                anoActual,
                consolasJuego,
                FechaActualJuego);

            proyectoActualEnConfiguracion.clasificacionEdadRecomendada = clasificacionesJuegos != null
                ? clasificacionesJuegos.ClasificacionRecomendada
                : clasifConTono;
            proyectoActualEnConfiguracion.clasificacionEdad = clasif != null ? clasif.tipoClasificacion : proyectoActualEnConfiguracion.clasificacionEdadRecomendada;
            proyectoActualEnConfiguracion.idClasificacionEdad = clasif != null ? clasif.idClasificacion : "tp_todos";
            proyectoActualEnConfiguracion.etiquetaClasificacionUI = clasif != null ? clasif.etiquetaUI : FormatearEtiquetaClasificacionFallback(proyectoActualEnConfiguracion.clasificacionEdad);
            proyectoActualEnConfiguracion.subtituloClasificacion = clasif != null ? clasif.subtituloClaro : "Todo Público";
            proyectoActualEnConfiguracion.evaluacionContenidoEdad = clasificacionesJuegos != null
                ? clasificacionesJuegos.EvaluacionContenidoActual
                : NivelContenido.CompararConRecomendada(
                    proyectoActualEnConfiguracion.clasificacionEdad,
                    proyectoActualEnConfiguracion.clasificacionEdadRecomendada);
            proyectoActualEnConfiguracion.sinergiaTonoEdad = sinergiaTono;

            proyectoActualEnConfiguracion.escalaProduccion = escala != null ? escala.tipoEscala : EscalaProduccion.Indie;
            proyectoActualEnConfiguracion.idEscalaProduccion = escala != null ? escala.idEscala : "indie";
            proyectoActualEnConfiguracion.siglaEscalaProduccion = escala != null ? escala.siglaEscala : "INDIE";
            proyectoActualEnConfiguracion.nombreEscalaProduccion = escala != null ? escala.nombreEscala : "Juego Indie";

            proyectoActualEnConfiguracion.costoExtraClasificacionUSD = 0f;
            proyectoActualEnConfiguracion.costoExtraEscalaUSD = 0f;
            proyectoActualEnConfiguracion.costoTotalEstimadoUSD = costoTotalUSD;
            proyectoActualEnConfiguracion.semanasTotalesEstimadas = CalcularSemanasTotalesVideojuego();
            proyectoActualEnConfiguracion.anoInicioDesarrollo = timeControlManager != null ? timeControlManager.CurrentYear : 2000;

            // Recalcular en vivo Fans Esperando y % de Hype (ajustado a Indie/AA/AAA)
            CalcularYActualizarHypeProyecto();

            OnDatosProyectoActualizados?.Invoke(proyectoActualEnConfiguracion);
            return proyectoActualEnConfiguracion;
        }

        // =====================================================================
        // SISTEMA DINÁMICO DE HYPE Y FANS ESPERANDO
        // =====================================================================

        /// <summary>
        /// Limpia el borrador de proyecto y el historial en memoria al comenzar una partida nueva
        /// o cargar otra ranura, asegurando que no se hereden idiomas/opciones de otra partida.
        /// </summary>
        public void ReiniciarParaNuevaPartida()
        {
            ResolverReferencias();
            nombreVideojuegoActual = "Proyecto Sin Nombre";
            proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            proyectoActivoEnDesarrollo = null;
            if (historialVideojuegosCreados != null)
            {
                historialVideojuegosCreados.Clear();
            }
            HistorialResenas.ReiniciarParaNuevaPartida();
            SincronizarDatosProyectoEnConfiguracion();
        }

        /// <summary>
        /// Devuelve una copia de los videojuegos ya finalizados/lanzados por el estudio para persistencia.
        /// </summary>
        public List<DatosProyectoVideojuego> ExportarJuegosDesarrollados()
        {
            var finalizados = new List<DatosProyectoVideojuego>();
            if (historialVideojuegosCreados == null)
            {
                return finalizados;
            }

            for (int i = 0; i < historialVideojuegosCreados.Count; i++)
            {
                DatosProyectoVideojuego j = historialVideojuegosCreados[i];
                if (j != null && j.finalizado)
                {
                    finalizados.Add(j);
                }
            }

            return finalizados;
        }

        /// <summary>
        /// Restaura el catálogo de juegos finalizados y reconecta (por referencia compartida)
        /// el proyecto activo en desarrollo para que al lanzarse actualice automáticamente el historial.
        /// </summary>
        public void RestaurarHistorialYProyectoActivo(
            List<DatosProyectoVideojuego> juegosDesarrollados,
            DatosProyectoVideojuego proyectoActivo)
        {
            if (historialVideojuegosCreados == null)
            {
                historialVideojuegosCreados = new List<DatosProyectoVideojuego>();
            }
            else
            {
                historialVideojuegosCreados.Clear();
            }

            if (juegosDesarrollados != null)
            {
                for (int i = 0; i < juegosDesarrollados.Count; i++)
                {
                    DatosProyectoVideojuego juego = juegosDesarrollados[i];
                    if (juego != null)
                    {
                        historialVideojuegosCreados.Add(juego);
                    }
                }
            }

            proyectoActivoEnDesarrollo = proyectoActivo;

            if (proyectoActivo != null)
            {
                bool yaExiste = false;
                for (int i = 0; i < historialVideojuegosCreados.Count; i++)
                {
                    DatosProyectoVideojuego existente = historialVideojuegosCreados[i];
                    if (existente != null && !string.IsNullOrWhiteSpace(proyectoActivo.idProyecto) &&
                        string.Equals(existente.idProyecto, proyectoActivo.idProyecto, StringComparison.Ordinal))
                    {
                        historialVideojuegosCreados[i] = proyectoActivo;
                        yaExiste = true;
                        break;
                    }
                }

                if (!yaExiste)
                {
                    historialVideojuegosCreados.Add(proyectoActivo);
                }
            }
        }

        public static void AplicarDatosMotorAProyecto(DatosProyectoVideojuego proyecto, DatosMotorGrafico motor)
        {
            if (proyecto == null || motor == null) return;
            proyecto.idMotorGrafico = motor.idMotor ?? "";
            proyecto.nombreMotorGrafico = motor.nombre ?? "";
            proyecto.versionMotorGrafico = motor.versionTexto ?? "v1.0";
            proyecto.esMotorPropio = motor.esMotorPropio;
            proyecto.costoLicenciaMotorUSD = motor.esMotorPropio ? 0f : Mathf.Max(0f, motor.costoLicenciaFijaUSD);
            proyecto.porcentajeRegaliaMotor = motor.esMotorPropio ? 0f : Mathf.Clamp(motor.porcentajeRegaliaVentas, 0f, 30f);
            proyecto.nivelPotenciaMotor = Mathf.Clamp(motor.nivelPotenciaGrafica, 1, 5);
            proyecto.nivelOptimizacionMotor = Mathf.Clamp(motor.nivelOptimizacion, 1, 5);
            proyecto.nivelTecnologiasMotor = Mathf.Clamp(motor.nivelTecnologias, 1, 5);
            proyecto.nivelConsolasMotor = Mathf.Clamp(motor.nivelSoporteConsolas, 1, 5);
            proyecto.nivelProductividadMotor = Mathf.Clamp(motor.nivelProductividad, 1, 5);
        }

        public void EstablecerMotorGraficoProyecto(DatosMotorGrafico motor)
        {
            if (motor == null) return;
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            AplicarDatosMotorAProyecto(proyectoActualEnConfiguracion, motor);
            SincronizarDatosProyectoEnConfiguracion();
        }

        /// <summary>
        /// Registra un proyecto de Port en el historial y como proyecto activo en desarrollo
        /// para que sea rastreado por VentasMensualesJuego y EmpresaJugador.
        /// </summary>
        public void RegistrarPortEnHistorial(DatosProyectoVideojuego port)
        {
            if (port == null) return;
            proyectoActivoEnDesarrollo = port;
            if (historialVideojuegosCreados == null)
            {
                historialVideojuegosCreados = new List<DatosProyectoVideojuego>();
            }
            historialVideojuegosCreados.Add(port);
        }

        /// <summary>
        /// Reinicia los contadores temporales de Hype al iniciar un nuevo proyecto (Nueva IP, Secuela o Remake)
        /// y recalcula en vivo el Hype inicial.
        /// </summary>
        public void IniciarNuevoProyecto(TipoProyectoHype tipoProyecto = TipoProyectoHype.NuevaIP)
        {
            ResolverReferencias();
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            proyectoActualEnConfiguracion.tipoProyecto = tipoProyecto;
            proyectoActualEnConfiguracion.fansPorMarketingManual = 0L;
            proyectoActualEnConfiguracion.fansEsperandoProyecto = 0L;
            proyectoActualEnConfiguracion.porcentajeHypeProyecto = 0f;
            proyectoActualEnConfiguracion.desgloseHype = default;
            proyectoActualEnConfiguracion.marketingActivo = new EstadoMarketingProyecto();

            if (tipoProyecto == TipoProyectoHype.NuevaIP)
            {
                proyectoActualEnConfiguracion.idProyecto = $"game_{DateTime.UtcNow.Ticks}";
                proyectoActualEnConfiguracion.nombreSagaBase = "";
                proyectoActualEnConfiguracion.numeroEntregaSaga = 1;
                proyectoActualEnConfiguracion.idJuegoOrigenSaga = "";
                proyectoActualEnConfiguracion.nombreJuegoOrigenSaga = "";
                proyectoActualEnConfiguracion.anoLanzamientoOrigen = 0;
                proyectoActualEnConfiguracion.exigenciaGraficaOriginalRemake = 0;
                proyectoActualEnConfiguracion.misionesSecundariasOriginalesRemake = 0;
                proyectoActualEnConfiguracion.esPortConsola = false;
                proyectoActualEnConfiguracion.historia = new DatosHistoriaProyecto();
                proyectoActualEnConfiguracion.lanzamiento = new DatosLanzamientoProyecto();
                nombreVideojuegoActual = "Proyecto Sin Nombre";
            }

            CalcularYActualizarHypeProyecto();
        }

        public void EstablecerTipoProyectoActual(TipoProyectoHype tipoProyecto)
        {
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            proyectoActualEnConfiguracion.tipoProyecto = tipoProyecto;
            CalcularYActualizarHypeProyecto();
        }

        public void EstablecerFansPorMarketingExtra(long fansMarketing)
        {
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            proyectoActualEnConfiguracion.fansPorMarketingManual = Math.Max(0L, fansMarketing);
            CalcularYActualizarHypeProyecto();
        }

        /// <summary>
        /// Calcula y actualiza en vivo los usuarios interesados en comprar el proyecto actual y su % de Hype:
        /// - Suma las 4 fuentes (Base del Estudio, Producción, Marketing + bono exposición exclusividad y Sinergias).
        /// - Usa techo dinámico: 15% de la base instalada activa de las consolas seleccionadas o del contrato exclusivo;
        ///   si aún no hay consolas elegidas, usa techo por escala (Indie 500K, AA 2.5M, AAA 10M).
        /// </summary>
        public DesgloseHypeProyecto CalcularYActualizarHypeProyecto(long fansMarketingExtra = 0L)
        {
            ResolverReferencias();
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            Empresas contratoActivo = exclusividadManager != null
                ? exclusividadManager.ObtenerContratoActivoEnCartera()
                : null;

            DesgloseHypeProyecto desglose = SistemaHype.CalcularHypeProyecto(
                FansTotalesEstudio,
                proyectoActualEnConfiguracion,
                AnoActualJuego,
                fansMarketingExtra,
                fechaExacta: FechaActualJuego,
                consolasJuego: consolasJuego,
                contratoExclusividadActivo: contratoActivo);

            proyectoActualEnConfiguracion.fansEsperandoProyecto = desglose.usuariosInteresadosFinal;
            float bonoHypeDisenador = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual() == EspecialidadCEO.Disenador ? 5f : 0f;
            proyectoActualEnConfiguracion.porcentajeHypeProyecto = Mathf.Clamp(desglose.porcentajeHype + bonoHypeDisenador, 0f, 100f);
            desglose.porcentajeHype = proyectoActualEnConfiguracion.porcentajeHypeProyecto;
            proyectoActualEnConfiguracion.desgloseHype = desglose;

            OnHypeProyectoActualizado?.Invoke(desglose);
            return desglose;
        }

        /// <summary>
        /// Genera ofertas de exclusividad usando el Hype (usuarios interesados), la escala del proyecto
        /// y los fans permanentes actuales del estudio.
        /// </summary>
        public void GenerarOfertasExclusividadParaProyectoActual(int notaUltimoJuego = 80)
        {
            ResolverReferencias();
            if (exclusividadManager == null || proyectoActualEnConfiguracion == null)
            {
                return;
            }

            CalcularYActualizarHypeProyecto();
            exclusividadManager.GenerarOfertasPorHype(
                proyectoActualEnConfiguracion.fansEsperandoProyecto,
                notaUltimoJuego,
                AnoActualJuego,
                proyectoActualEnConfiguracion.escalaProduccion,
                FansTotalesEstudio);
        }

        /// <summary>
        /// Invocable al finalizar el periodo de ventas de un juego: convierte copias vendidas en nuevos fans
        /// permanentes del estudio o descuenta fans actuales según la Nota Final (0–100) y el tipo de proyecto.
        /// </summary>
        public ResultadoConversionFans RegistrarResultadoVentasEnFansEstudio(
            DatosProyectoVideojuego proyectoLanzado,
            long copiasVendidas,
            float calificacionFinal0a100)
        {
            ResolverReferencias();

            TipoProyectoHype tipo = proyectoLanzado != null ? proyectoLanzado.tipoProyecto : TipoProyectoHype.NuevaIP;
            ResultadoConversionFans resultado = SistemaFansEstudio.EvaluarConversionFinVentas(
                FansTotalesEstudio,
                copiasVendidas,
                calificacionFinal0a100,
                tipo);

            if (proyectoLanzado != null)
            {
                proyectoLanzado.unidadesVendidas = Math.Max(0L, copiasVendidas);
                proyectoLanzado.calificacionFinal = Mathf.Clamp(calificacionFinal0a100, 0f, 100f);
            }

            if (studioHudController != null)
            {
                studioHudController.EstablecerFansEstudio(resultado.fansResultantes);
            }
            else
            {
                fansTotalesEstudioRespaldo = resultado.fansResultantes;
            }

            return resultado;
        }

        /// <summary>
        /// Compatibilidad heredada: delega en RegistrarResultadoVentasEnFansEstudio usando las copias vendidas
        /// del proyecto (o usuarios interesados como respaldo si aún no se registraron copias).
        /// </summary>
        public long RegistrarCrecimientoFansAlLanzar(DatosProyectoVideojuego proyectoLanzado, float calificacionFinal0a100)
        {
            if (proyectoLanzado == null)
            {
                return 0L;
            }

            long copiasBase = proyectoLanzado.unidadesVendidas > 0L
                ? proyectoLanzado.unidadesVendidas
                : proyectoLanzado.fansEsperandoProyecto;

            ResultadoConversionFans res = RegistrarResultadoVentasEnFansEstudio(proyectoLanzado, copiasBase, calificacionFinal0a100);
            return res.deltaFans;
        }

        // =====================================================================
        // REGLA FLEXIBLE DE RETIRO DE CONSOLAS DURANTE EL DESARROLLO
        // =====================================================================

        /// <summary>
        /// Delega el multiplicador de ventas por ciclo de vida de consola a DatosConsola (fuente única).
        /// </summary>
        public static float ObtenerMultiplicadorVentasPorCiclo(EstadoCicloConsola estado) =>
            DatosConsola.ObtenerMultiplicadorVentasPorEstado(estado);

        public static float ObtenerMultiplicadorVentasPorCiclo(DatosConsola consola, FechaCalendario fechaLanzamiento) =>
            consola != null ? consola.ObtenerMultiplicadorVentasPorCiclo(fechaLanzamiento) : 1.0f;

        /// <summary>
        /// Evalúa todas las consolas conservadas del proyecto al llegar al 100% y presionar LANZAR JUEGO:
        /// - Nunca bloquea ni cancela el lanzamiento si alguna consola se retiró durante el desarrollo.
        /// - Marca cada consola retirada con ultimoTituloConsola = true, etiqueta "Último título de la consola"
        ///   y multiplicadorVentasPorCiclo = 0.330f únicamente para esa consola.
        /// - Las demás consolas activas conservan su multiplicador normal (1.0f).
        /// </summary>
        public List<ResultadoLanzamientoConsola> EvaluarConsolasAlLanzar(
            DatosProyectoVideojuego proyecto,
            FechaCalendario fechaLanzamiento)
        {
            ResolverReferencias();
            return EvaluarConsolasAlLanzar(proyecto, fechaLanzamiento, consolasJuego);
        }

        public static List<ResultadoLanzamientoConsola> EvaluarConsolasAlLanzar(
            DatosProyectoVideojuego proyecto,
            FechaCalendario fechaLanzamiento,
            ConsolasJuego gestorConsolas)
        {
            List<ResultadoLanzamientoConsola> resultados = new List<ResultadoLanzamientoConsola>();
            if (proyecto == null) return resultados;

            proyecto.fechaLanzamientoExacta = fechaLanzamiento;
            proyecto.ultimoTituloConsola = false;
            proyecto.etiquetaUltimoTitulo = "";

            List<string> idsConsolas = (proyecto.consolasConservadasAlIniciar != null && proyecto.consolasConservadasAlIniciar.Count > 0)
                ? proyecto.consolasConservadasAlIniciar
                : proyecto.lanzamiento?.idsConsolasSeleccionadas;

            if (idsConsolas != null)
            {
                for (int i = 0; i < idsConsolas.Count; i++)
                {
                    DatosConsola consola = ConsolasJuego.ObtenerConsolaGlobalPorId(idsConsolas[i], gestorConsolas);
                    if (consola == null) continue;

                    EstadoCicloConsola estado = consola.EvaluarEstadoEnFecha(fechaLanzamiento);
                    bool esRetirada = estado == EstadoCicloConsola.Retirada;
                    bool esFinDeCiclo = estado == EstadoCicloConsola.FinDeCicloProximo;
                    float mult = consola.ObtenerMultiplicadorVentasPorCiclo(fechaLanzamiento);

                    string etiqueta = esRetirada
                        ? EtiquetaUltimoTituloConsola
                        : (esFinDeCiclo ? EtiquetaFinDeCicloProximo : "Vigente");

                    resultados.Add(new ResultadoLanzamientoConsola
                    {
                        idConsola = consola.idConsola,
                        nombreConsola = consola.nombreConsola,
                        nombreEmpresa = consola.nombreEmpresa,
                        estadoAlLanzar = estado,
                        finDeCicloProximo = esFinDeCiclo,
                        ultimoTituloConsola = esRetirada,
                        etiquetaEstado = etiqueta,
                        multiplicadorVentasPorCiclo = mult
                    });

                    if (esRetirada)
                    {
                        proyecto.ultimoTituloConsola = true;
                        proyecto.etiquetaUltimoTitulo = EtiquetaUltimoTituloConsola;
                    }
                }
            }

            proyecto.resultadosConsolasAlLanzar = resultados;
            return resultados;
        }

        public static float ObtenerMultiplicadorVentasConsolaEnProyecto(DatosProyectoVideojuego proyecto, string idConsola)
        {
            if (proyecto?.resultadosConsolasAlLanzar == null || string.IsNullOrWhiteSpace(idConsola))
            {
                return 1.0f;
            }

            string norm = EmpresasConsolas.NormalizarClave(idConsola);
            for (int i = 0; i < proyecto.resultadosConsolasAlLanzar.Count; i++)
            {
                ResultadoLanzamientoConsola r = proyecto.resultadosConsolasAlLanzar[i];
                if (r != null && EmpresasConsolas.NormalizarClave(r.idConsola) == norm)
                {
                    return r.multiplicadorVentasPorCiclo;
                }
            }

            return 1.0f;
        }

        public bool RegistrarProyectoParaDesarrollo(out DatosProyectoVideojuego proyectoRegistrado, out string mensajeEstado)
        {
            if (!ValidarNombreVideojuego(nombreVideojuegoActual, out mensajeEstado))
            {
                proyectoRegistrado = null;
                return false;
            }

            SincronizarDatosProyectoEnConfiguracion();

            if (!ValidarOpcionesDesbloqueadasParaDesarrollo(out mensajeEstado))
            {
                proyectoRegistrado = null;
                return false;
            }

            proyectoRegistrado = new DatosProyectoVideojuego
            {
                idProyecto = $"game_{DateTime.UtcNow.Ticks}",
                nombreVideojuego = proyectoActualEnConfiguracion.nombreVideojuego,
                tipoProyecto = proyectoActualEnConfiguracion.tipoProyecto,
                idTematica = proyectoActualEnConfiguracion.idTematica,
                nombreTematica = proyectoActualEnConfiguracion.nombreTematica,
                idGenero = proyectoActualEnConfiguracion.idGenero,
                nombreGenero = proyectoActualEnConfiguracion.nombreGenero,
                sinergiaTematicaGenero = proyectoActualEnConfiguracion.sinergiaTematicaGenero,
                dimension = proyectoActualEnConfiguracion.dimension,
                idDimension = proyectoActualEnConfiguracion.idDimension,
                nombreDimension = proyectoActualEnConfiguracion.nombreDimension,
                idEstiloVisual = proyectoActualEnConfiguracion.idEstiloVisual,
                nombreEstiloVisual = proyectoActualEnConfiguracion.nombreEstiloVisual,
                clasificacionEdadRecomendada = proyectoActualEnConfiguracion.clasificacionEdadRecomendada,
                clasificacionEdad = proyectoActualEnConfiguracion.clasificacionEdad,
                idClasificacionEdad = proyectoActualEnConfiguracion.idClasificacionEdad,
                etiquetaClasificacionUI = proyectoActualEnConfiguracion.etiquetaClasificacionUI,
                subtituloClasificacion = proyectoActualEnConfiguracion.subtituloClasificacion,
                evaluacionContenidoEdad = proyectoActualEnConfiguracion.evaluacionContenidoEdad,
                sinergiaTonoEdad = proyectoActualEnConfiguracion.sinergiaTonoEdad,
                escalaProduccion = proyectoActualEnConfiguracion.escalaProduccion,
                idEscalaProduccion = proyectoActualEnConfiguracion.idEscalaProduccion,
                siglaEscalaProduccion = proyectoActualEnConfiguracion.siglaEscalaProduccion,
                nombreEscalaProduccion = proyectoActualEnConfiguracion.nombreEscalaProduccion,
                historia = new DatosHistoriaProyecto
                {
                    sinopsis = proyectoActualEnConfiguracion.historia.sinopsis,
                    epoca = proyectoActualEnConfiguracion.historia.epoca,
                    tonoNarrativo = proyectoActualEnConfiguracion.historia.tonoNarrativo,
                    personajes = proyectoActualEnConfiguracion.historia.personajes,
                    cantidadProtagonistas = proyectoActualEnConfiguracion.historia.cantidadProtagonistas,
                    cantidadVillanos = proyectoActualEnConfiguracion.historia.cantidadVillanos,
                    sistemaDialogos = proyectoActualEnConfiguracion.historia.sistemaDialogos,
                    activarCompanerosNPC = proyectoActualEnConfiguracion.historia.activarCompanerosNPC,
                    tipoCompanerosNPC = proyectoActualEnConfiguracion.historia.tipoCompanerosNPC,
                    cantidadAliados = proyectoActualEnConfiguracion.historia.cantidadAliados,
                    duracion = proyectoActualEnConfiguracion.historia.duracion,
                    cinematicas = proyectoActualEnConfiguracion.historia.cinematicas,
                    activarMultiplesFinales = proyectoActualEnConfiguracion.historia.activarMultiplesFinales,
                    cantidadFinalesAlternos = proyectoActualEnConfiguracion.historia.cantidadFinalesAlternos,
                    cantidadMisionesSecundarias = proyectoActualEnConfiguracion.historia.cantidadMisionesSecundarias
                },
                calidadGrafica = new DatosCalidadGraficaProyecto
                {
                    texturas = proyectoActualEnConfiguracion.calidadGrafica.texturas,
                    iluminacion = proyectoActualEnConfiguracion.calidadGrafica.iluminacion,
                    activarSombras = proyectoActualEnConfiguracion.calidadGrafica.activarSombras,
                    sombras = proyectoActualEnConfiguracion.calidadGrafica.sombras,
                    efectosVisuales = proyectoActualEnConfiguracion.calidadGrafica.efectosVisuales,
                    fisica = proyectoActualEnConfiguracion.calidadGrafica.fisica,
                    destruccion = proyectoActualEnConfiguracion.calidadGrafica.destruccion,
                    animaciones = proyectoActualEnConfiguracion.calidadGrafica.animaciones,
                    activarExpresionesFaciales = proyectoActualEnConfiguracion.calidadGrafica.activarExpresionesFaciales,
                    expresionesFaciales = proyectoActualEnConfiguracion.calidadGrafica.expresionesFaciales,
                    activarAgua = proyectoActualEnConfiguracion.calidadGrafica.activarAgua,
                    agua = proyectoActualEnConfiguracion.calidadGrafica.agua,
                    reflejos = proyectoActualEnConfiguracion.calidadGrafica.reflejos,
                    clima = proyectoActualEnConfiguracion.calidadGrafica.clima
                },
                musicaAudio = new DatosMusicaAudioProyecto
                {
                    composicionMusical = proyectoActualEnConfiguracion.musicaAudio.composicionMusical,
                    activarMusicaDinamica = proyectoActualEnConfiguracion.musicaAudio.activarMusicaDinamica,
                    cantidadPistasOST = proyectoActualEnConfiguracion.musicaAudio.cantidadPistasOST,
                    tecnologiaAudio = proyectoActualEnConfiguracion.musicaAudio.tecnologiaAudio,
                    efectosSonidoSFX = proyectoActualEnConfiguracion.musicaAudio.efectosSonidoSFX,
                    activarAcusticaDinamica = proyectoActualEnConfiguracion.musicaAudio.activarAcusticaDinamica
                },
                idiomasDoblaje = new DatosIdiomasDoblajeProyecto
                {
                    activarDoblaje = proyectoActualEnConfiguracion.idiomasDoblaje.activarDoblaje,
                    indiceEmpresaDoblaje = proyectoActualEnConfiguracion.idiomasDoblaje.indiceEmpresaDoblaje,
                    ingles = proyectoActualEnConfiguracion.idiomasDoblaje.ingles,
                    espanol = proyectoActualEnConfiguracion.idiomasDoblaje.espanol,
                    japones = proyectoActualEnConfiguracion.idiomasDoblaje.japones,
                    chinoMandarin = proyectoActualEnConfiguracion.idiomasDoblaje.chinoMandarin,
                    frances = proyectoActualEnConfiguracion.idiomasDoblaje.frances,
                    aleman = proyectoActualEnConfiguracion.idiomasDoblaje.aleman,
                    portugues = proyectoActualEnConfiguracion.idiomasDoblaje.portugues
                },
                mecanicasSistemas = proyectoActualEnConfiguracion.mecanicasSistemas != null
                    ? proyectoActualEnConfiguracion.mecanicasSistemas.Clonar()
                    : new DatosMecanicasSistemasProyecto(),
                juegoComoServicio = proyectoActualEnConfiguracion.juegoComoServicio != null
                    ? proyectoActualEnConfiguracion.juegoComoServicio.Clonar()
                    : new DatosJuegoComoServicioProyecto(),
                calidadTecnica = proyectoActualEnConfiguracion.calidadTecnica != null
                    ? proyectoActualEnConfiguracion.calidadTecnica.Clonar()
                    : new DatosCalidadTecnicaProyecto(),
                mundoProgresion = proyectoActualEnConfiguracion.mundoProgresion != null
                    ? proyectoActualEnConfiguracion.mundoProgresion.Clonar()
                    : new DatosMundoProgresionProyecto(),
                lanzamiento = proyectoActualEnConfiguracion.lanzamiento != null
                    ? proyectoActualEnConfiguracion.lanzamiento.Clonar()
                    : new DatosLanzamientoProyecto(),
                costoBaseGeneroYDimensionUSD = proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD,
                costoHistoriaUSD = proyectoActualEnConfiguracion.costoHistoriaUSD,
                costoCalidadGraficaUSD = proyectoActualEnConfiguracion.costoCalidadGraficaUSD,
                costoMusicaAudioUSD = proyectoActualEnConfiguracion.costoMusicaAudioUSD,
                costoDoblajeUSD = proyectoActualEnConfiguracion.costoDoblajeUSD,
                costoMecanicasUSD = proyectoActualEnConfiguracion.costoMecanicasUSD,
                costoJuegoComoServicioUSD = proyectoActualEnConfiguracion.costoJuegoComoServicioUSD,
                costoCalidadTecnicaUSD = proyectoActualEnConfiguracion.costoCalidadTecnicaUSD,
                costoMundoProgresionUSD = proyectoActualEnConfiguracion.costoMundoProgresionUSD,
                costoLanzamientoUSD = proyectoActualEnConfiguracion.costoLanzamientoUSD,
                costoMantenimientoMensualServicioUSD = proyectoActualEnConfiguracion.costoMantenimientoMensualServicioUSD,
                evaluacionMecanicas = proyectoActualEnConfiguracion.evaluacionMecanicas,
                resumenCalidadTecnica = proyectoActualEnConfiguracion.resumenCalidadTecnica,
                resumenMundoProgresion = proyectoActualEnConfiguracion.resumenMundoProgresion,
                resumenLanzamiento = proyectoActualEnConfiguracion.resumenLanzamiento,
                bonusHypeAudioPorcentaje = proyectoActualEnConfiguracion.bonusHypeAudioPorcentaje,
                sinergiaMusica = proyectoActualEnConfiguracion.sinergiaMusica,
                fansPorMarketingManual = proyectoActualEnConfiguracion.fansPorMarketingManual,
                fansEsperandoProyecto = proyectoActualEnConfiguracion.fansEsperandoProyecto,
                porcentajeHypeProyecto = proyectoActualEnConfiguracion.porcentajeHypeProyecto,
                desgloseHype = proyectoActualEnConfiguracion.desgloseHype,
                costoExtraClasificacionUSD = proyectoActualEnConfiguracion.costoExtraClasificacionUSD,
                costoExtraEscalaUSD = proyectoActualEnConfiguracion.costoExtraEscalaUSD,
                idMotorGrafico = proyectoActualEnConfiguracion.idMotorGrafico,
                nombreMotorGrafico = proyectoActualEnConfiguracion.nombreMotorGrafico,
                versionMotorGrafico = proyectoActualEnConfiguracion.versionMotorGrafico,
                esMotorPropio = proyectoActualEnConfiguracion.esMotorPropio,
                costoLicenciaMotorUSD = proyectoActualEnConfiguracion.costoLicenciaMotorUSD,
                porcentajeRegaliaMotor = proyectoActualEnConfiguracion.porcentajeRegaliaMotor,
                nivelPotenciaMotor = proyectoActualEnConfiguracion.nivelPotenciaMotor,
                nivelOptimizacionMotor = proyectoActualEnConfiguracion.nivelOptimizacionMotor,
                nivelTecnologiasMotor = proyectoActualEnConfiguracion.nivelTecnologiasMotor,
                nivelConsolasMotor = proyectoActualEnConfiguracion.nivelConsolasMotor,
                nivelProductividadMotor = proyectoActualEnConfiguracion.nivelProductividadMotor,
                costoTotalEstimadoUSD = proyectoActualEnConfiguracion.costoTotalEstimadoUSD,
                semanasTotalesEstimadas = proyectoActualEnConfiguracion.semanasTotalesEstimadas,
                anoInicioDesarrollo = proyectoActualEnConfiguracion.anoInicioDesarrollo,
                anoLanzamiento = proyectoActualEnConfiguracion.anoInicioDesarrollo,
                consolasConservadasAlIniciar = proyectoActualEnConfiguracion.lanzamiento?.idsConsolasSeleccionadas != null
                    ? new List<string>(proyectoActualEnConfiguracion.lanzamiento.idsConsolasSeleccionadas)
                    : new List<string>(),
                enDesarrollo = true,
                finalizado = false,
                progresoDesarrollo01 = 0f
            };

            proyectoActivoEnDesarrollo = proyectoRegistrado;
            if (historialVideojuegosCreados == null)
            {
                historialVideojuegosCreados = new List<DatosProyectoVideojuego>();
            }
            historialVideojuegosCreados.Add(proyectoRegistrado);

            mensajeEstado =
                $"Proyecto '{proyectoRegistrado.nombreVideojuego}' ({proyectoRegistrado.siglaEscalaProduccion} • {proyectoRegistrado.etiquetaClasificacionUI}) almacenado. " +
                $"Costo total: ${proyectoRegistrado.costoTotalEstimadoUSD:N0} USD • Tiempo: {proyectoRegistrado.semanasTotalesEstimadas} semanas.";

            OnVideojuegoRegistradoParaDesarrollo?.Invoke(proyectoRegistrado);
            Debug.Log($"[VideoJuegos] {mensajeEstado}");
            return true;
        }

        // =====================================================================
        // INVESTIGACIÓN Y DESBLOQUEO PERMANENTE (CALIDAD GRÁFICA Y DOBLAJE)
        // =====================================================================

        public bool TieneRecursosParaDesbloquear(int costoPTS, long costoUSD)
        {
            ResolverReferencias();
            if (studioHudController == null) return false;
            return studioHudController.CurrentResearchPoints >= costoPTS &&
                   studioHudController.CurrentMoneyMxn >= costoUSD;
        }

        /// <summary>
        /// Plantilla única OOP para cualquier desbloqueo permanente (evita duplicar la lógica de
        /// validación por año, cobro PTS/USD, persistencia y refresco en 12 métodos distintos).
        /// </summary>
        private bool EjecutarDesbloqueoPermanente(
            string nombreVisible,
            EstadoDesbloqueoOpcion estado,
            int anoRequerido,
            int costoPTS,
            long costoUSD,
            Action aplicarDesbloqueo,
            out string mensaje,
            string mensajeExitoPersonalizado = null)
        {
            ResolverReferencias();

            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombreVisible} ya está desbloqueado.";
                return true;
            }

            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombreVisible} estará disponible a partir del año {anoRequerido}.";
                return false;
            }

            if (!TryGastarRecursosInvestigacion(costoPTS, costoUSD, out mensaje))
            {
                return false;
            }

            aplicarDesbloqueo?.Invoke();
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            if (!string.IsNullOrEmpty(mensajeExitoPersonalizado))
            {
                mensaje = mensajeExitoPersonalizado;
            }
            else
            {
                string costeTexto = costoUSD > 0L
                    ? $"-{costoPTS} PTS • -{IdiomaDoblajeJuegos.FormatearCostoCorto(costoUSD)}"
                    : $"-{costoPTS} PTS";
                mensaje = $"¡{nombreVisible} desbloqueado permanentemente! ({costeTexto})";
            }

            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearTecnologiaGrafica(string claveOpcion, int nivel, out string mensaje)
        {
            EstadoDesbloqueoOpcion estado = ReglasProduccion.EvaluarEstadoGrafico(claveOpcion, nivel, AnoActualJuego, out DatosDesbloqueoTecnologia info);
            return EjecutarDesbloqueoPermanente(
                info.nombreVisible, estado, info.anoDesbloqueo, info.costoPTS, info.costoUSD,
                () => ReglasProduccion.MarcarTecnologiaGraficaDesbloqueada(info.idTecnologia), out mensaje);
        }

        public bool IntentarDesbloquearEstudioDoblaje(int indiceEstudio, out string mensaje)
        {
            DatosEmpresaDoblaje empresa = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(indiceEstudio);
            EstadoDesbloqueoOpcion estado = IdiomaDoblajeJuegos.EstaEstudioDesbloqueado(indiceEstudio)
                ? EstadoDesbloqueoOpcion.Desbloqueado : EstadoDesbloqueoOpcion.ListoParaInvestigar;
            return EjecutarDesbloqueoPermanente(
                $"Estudio '{empresa.nombre}'", estado, 2000,
                IdiomaDoblajeJuegos.CostoDesbloqueoEstudioPTS, IdiomaDoblajeJuegos.CostoDesbloqueoEstudioUSD,
                () => IdiomaDoblajeJuegos.MarcarEstudioDesbloqueado(indiceEstudio), out mensaje);
        }

        public bool IntentarDesbloquearComposicionMusical(NivelComposicionMusical nivel, out string mensaje)
        {
            EstadoDesbloqueoOpcion estado = MusicaAudioJuego.EstaComposicionDesbloqueada(nivel)
                ? EstadoDesbloqueoOpcion.Desbloqueado : EstadoDesbloqueoOpcion.ListoParaInvestigar;
            return EjecutarDesbloqueoPermanente(
                MusicaAudioJuego.FormatearComposicion(nivel), estado, 2000,
                MusicaAudioJuego.CostoDesbloqueoComposicionPTS, 0L,
                () => MusicaAudioJuego.MarcarComposicionDesbloqueada(nivel), out mensaje);
        }

        public bool IntentarDesbloquearTecnologiaAudio(TecnologiaAudio tech, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                MusicaAudioJuego.FormatearTecnologiaAudio(tech),
                MusicaAudioJuego.EvaluarEstadoTecnologiaAudio(tech, AnoActualJuego),
                MusicaAudioJuego.ObtenerAnoDesbloqueoTecnologia(tech),
                MusicaAudioJuego.CostoDesbloqueoTecnologiaPTS, 0L,
                () => MusicaAudioJuego.MarcarTecnologiaAudioDesbloqueada(tech), out mensaje);
        }

        public bool IntentarDesbloquearSiguienteTramoPistasOST(out string mensaje)
        {
            if (!MusicaAudioJuego.ObtenerSiguienteTramoPistas(out string idTramo, out int nuevoTope, out int pistasExtra, out int costoPTS))
            {
                mensaje = "Ya tienes las 40 pistas OST desbloqueadas.";
                return true;
            }
            return EjecutarDesbloqueoPermanente(
                "Pistas OST", EstadoDesbloqueoOpcion.ListoParaInvestigar, 2000, costoPTS, 0L,
                () => MusicaAudioJuego.MarcarTramoPistasDesbloqueado(idTramo), out mensaje,
                $"¡+{pistasExtra} pistas OST desbloqueadas! Ahora puedes usar hasta {nuevoTope} pistas (-{costoPTS} PTS).");
        }

        public bool IntentarDesbloquearSFX(NivelEfectosSonidoSFX sfx, out string mensaje)
        {
            MusicaAudioJuego.ObtenerCostoDesbloqueoSFX(sfx, out int costoPTS, out long costoUSD);
            EstadoDesbloqueoOpcion estado = MusicaAudioJuego.EstaSFXDesbloqueado(sfx)
                ? EstadoDesbloqueoOpcion.Desbloqueado : EstadoDesbloqueoOpcion.ListoParaInvestigar;
            return EjecutarDesbloqueoPermanente(
                MusicaAudioJuego.FormatearSFX(sfx), estado, 2000, costoPTS, costoUSD,
                () => MusicaAudioJuego.MarcarSFXDesbloqueado(sfx), out mensaje);
        }

        public bool IntentarDesbloquearIdiomaDoblaje(IdiomaDoblaje idioma, out string mensaje)
        {
            EstadoDesbloqueoOpcion estado = IdiomaDoblajeJuegos.EstaIdiomaDesbloqueado(idioma)
                ? EstadoDesbloqueoOpcion.Desbloqueado : EstadoDesbloqueoOpcion.ListoParaInvestigar;
            return EjecutarDesbloqueoPermanente(
                $"Idioma {IdiomaDoblajeJuegos.FormatearNombreIdioma(idioma)}", estado, 2000,
                IdiomaDoblajeJuegos.CostoDesbloqueoIdiomaPTS, IdiomaDoblajeJuegos.CostoDesbloqueoIdiomaUSD,
                () =>
                {
                    IdiomaDoblajeJuegos.MarcarIdiomaDesbloqueado(idioma);
                    if (proyectoActualEnConfiguracion?.idiomasDoblaje != null)
                    {
                        IdiomaDoblajeJuegos.EstablecerIdiomaActivo(proyectoActualEnConfiguracion.idiomasDoblaje, idioma, true);
                        IdiomaDoblajeJuegos.AplicarRestricciones(proyectoActualEnConfiguracion.idiomasDoblaje);
                    }
                }, out mensaje);
        }

        public bool IntentarDesbloquearResolucion(ResolucionObjetivo res, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                $"Resolución {CalidadTecnicaJuegos.FormatearResolucion(res)}",
                CalidadTecnicaJuegos.EvaluarEstadoResolucion(res, AnoActualJuego),
                CalidadTecnicaJuegos.ObtenerAnoResolucion(res),
                CalidadTecnicaJuegos.ObtenerCostoPTSResolucion(res), 0L,
                () => CalidadTecnicaJuegos.MarcarResolucionDesbloqueada(res), out mensaje);
        }

        public bool IntentarDesbloquearFPS(RendimientoFPS fps, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                CalidadTecnicaJuegos.FormatearFPS(fps),
                CalidadTecnicaJuegos.EvaluarEstadoFPS(fps, AnoActualJuego),
                CalidadTecnicaJuegos.ObtenerAnoFPS(fps),
                CalidadTecnicaJuegos.ObtenerCostoPTSFPS(fps), 0L,
                () => CalidadTecnicaJuegos.MarcarFPSDesbloqueado(fps), out mensaje);
        }

        public bool IntentarDesbloquearSwitchTecnico(TipoSwitchTecnico sw, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                CalidadTecnicaJuegos.FormatearNombreSwitch(sw),
                CalidadTecnicaJuegos.EvaluarEstadoSwitch(sw, AnoActualJuego),
                CalidadTecnicaJuegos.ObtenerAnoSwitch(sw),
                CalidadTecnicaJuegos.ObtenerCostoPTSSwitch(sw), 0L,
                () =>
                {
                    CalidadTecnicaJuegos.MarcarSwitchDesbloqueado(sw);
                    if (proyectoActualEnConfiguracion?.calidadTecnica != null)
                        CalidadTecnicaJuegos.EstablecerSwitchActivo(proyectoActualEnConfiguracion.calidadTecnica, sw, true);
                }, out mensaje);
        }

        public bool IntentarDesbloquearEstructuraMapa(EstructuraMapa mapa, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                MundoProgresion.FormatearEstructuraMapa(mapa),
                MundoProgresion.EvaluarEstadoEstructuraMapa(mapa, AnoActualJuego),
                MundoProgresion.ObtenerAnoEstructuraMapa(mapa),
                MundoProgresion.ObtenerCostoPTSEstructuraMapa(mapa), 0L,
                () => MundoProgresion.MarcarEstructuraMapaDesbloqueada(mapa), out mensaje);
        }

        public bool IntentarDesbloquearSwitchMundo(TipoSwitchMundo sw, out string mensaje)
        {
            return EjecutarDesbloqueoPermanente(
                MundoProgresion.FormatearNombreSwitch(sw),
                MundoProgresion.EvaluarEstadoSwitch(sw, AnoActualJuego),
                MundoProgresion.ObtenerAnoSwitch(sw),
                MundoProgresion.ObtenerCostoPTSSwitch(sw), 0L,
                () =>
                {
                    MundoProgresion.MarcarSwitchDesbloqueado(sw);
                    if (proyectoActualEnConfiguracion?.mundoProgresion != null)
                        MundoProgresion.EstablecerSwitchActivo(proyectoActualEnConfiguracion.mundoProgresion, sw, true);
                }, out mensaje);
        }

        public bool ValidarOpcionesDesbloqueadasParaDesarrollo(out string mensajeBloqueo)
        {
            List<string> pendientes = new List<string>();
            if (proyectoActualEnConfiguracion != null)
            {
                pendientes.AddRange(ReglasProduccion.ObtenerOpcionesGraficasPendientes(
                    proyectoActualEnConfiguracion.calidadGrafica,
                    AnoActualJuego));

                pendientes.AddRange(MusicaAudioJuego.ObtenerOpcionesAudioPendientes(
                    proyectoActualEnConfiguracion.musicaAudio,
                    AnoActualJuego));

                var dob = proyectoActualEnConfiguracion.idiomasDoblaje;
                if (dob != null && dob.activarDoblaje && !IdiomaDoblajeJuegos.EstaEstudioDesbloqueado(dob.indiceEmpresaDoblaje))
                {
                    DatosEmpresaDoblaje emp = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(dob.indiceEmpresaDoblaje);
                    pendientes.Add($"Estudio {emp.nombre} (Investigar en Laboratorio I+D)");
                }

                pendientes.AddRange(CalidadTecnicaJuegos.ObtenerOpcionesTecnicasPendientes(
                    proyectoActualEnConfiguracion.calidadTecnica,
                    proyectoActualEnConfiguracion.mecanicasSistemas,
                    AnoActualJuego));

                pendientes.AddRange(MundoProgresion.ObtenerOpcionesMundoPendientes(
                    proyectoActualEnConfiguracion.mundoProgresion,
                    AnoActualJuego));
            }

            if (pendientes.Count == 0)
            {
                mensajeBloqueo = "";
                return true;
            }

            mensajeBloqueo = pendientes.Count == 1
                ? $"No puedes iniciar desarrollo: {pendientes[0]}."
                : $"No puedes iniciar desarrollo: {pendientes[0]} (+{pendientes.Count - 1} más sin desbloquear).";
            return false;
        }

        private bool TryGastarRecursosInvestigacion(int costoPTS, long costoUSD, out string mensajeError)
        {
            if (studioHudController == null)
            {
                mensajeError = "No se encontró el HUD de economía del estudio.";
                return false;
            }

            if (studioHudController.CurrentResearchPoints < costoPTS)
            {
                mensajeError = $"Puntos insuficientes: necesitas {costoPTS} PTS (tienes {studioHudController.CurrentResearchPoints} PTS).";
                return false;
            }

            if (studioHudController.CurrentMoneyMxn < costoUSD)
            {
                mensajeError = $"Fondos insuficientes: necesitas ${costoUSD:N0} USD (tienes ${studioHudController.CurrentMoneyMxn:N0} USD).";
                return false;
            }

            if (costoPTS > 0 && !studioHudController.TrySpendResearchPoints(costoPTS))
            {
                mensajeError = $"No se pudieron descontar {costoPTS} PTS.";
                return false;
            }

            if (costoUSD > 0 && !studioHudController.TrySpendMoney(costoUSD))
            {
                mensajeError = $"No se pudieron descontar ${costoUSD:N0} USD.";
                return false;
            }

            mensajeError = "";
            return true;
        }

        private GenerosJuegos.DatosGenero ObtenerGeneroSeleccionadoOFallback()
        {
            if (generosJuegos == null) return null;

            if (generosJuegos.GeneroActualSeleccionado != null)
            {
                return generosJuegos.GeneroActualSeleccionado;
            }

            if (generosJuegos.CatalogoGeneros != null && generosJuegos.CatalogoGeneros.Length > 0)
            {
                return generosJuegos.CatalogoGeneros[0];
            }

            return null;
        }

        private static string FormatearEtiquetaClasificacionFallback(ClasificacionEdad tipo) => tipo switch
        {
            ClasificacionEdad.Mas10_InfantilFantasia => "+10",
            ClasificacionEdad.Mas13_Adolescentes => "+13",
            ClasificacionEdad.Mas16_JovenesAccion => "+16",
            ClasificacionEdad.Mas18_SoloAdultos => "+18",
            _ => "TP (Todos)"
        };
    }
}