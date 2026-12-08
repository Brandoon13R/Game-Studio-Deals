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
        public const float MultiplicadorVentasConsolaRetirada = 0.330f;
        public const string EtiquetaUltimoTituloConsola = "Último título de la consola";

        [Serializable]
        public class ResultadoLanzamientoConsola
        {
            public string idConsola;
            public string nombreConsola;
            public string nombreEmpresa;
            public EstadoCicloConsola estadoAlLanzar;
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
        }

        [Header("Nombre y Costo de Producción Total Acumulado (USD)")]
        [SerializeField] private string nombreVideojuegoActual = "Proyecto Sin Nombre";
        [SerializeField] private float costoTotalProduccionUSD;
        [SerializeField] private long fansTotalesEstudioRespaldo = 0L;

        [Header("Almacenamiento de Proyectos del Estudio")]
        [SerializeField] private DatosProyectoVideojuego proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
        [SerializeField] private DatosProyectoVideojuego proyectoActivoEnDesarrollo;
        [SerializeField] private List<DatosProyectoVideojuego> historialVideojuegosCreados = new List<DatosProyectoVideojuego>();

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
        public long FansEsperandoProyecto => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.fansEsperandoProyecto : 0L;
        public float PorcentajeHypeProyecto => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.porcentajeHypeProyecto : 0f;
        public long FansEsperandoActuales => FansEsperandoProyecto;
        public float PorcentajeHypeActual => PorcentajeHypeProyecto;
        public DesgloseHypeProyecto DesgloseHypeActual => proyectoActualEnConfiguracion != null ? proyectoActualEnConfiguracion.desgloseHype : default;
        public DatosProyectoVideojuego ProyectoActualEnConfiguracion => proyectoActualEnConfiguracion;
        public DatosProyectoVideojuego ProyectoActivoEnDesarrollo => proyectoActivoEnDesarrollo;
        public IReadOnlyList<DatosProyectoVideojuego> HistorialVideojuegosCreados => historialVideojuegosCreados;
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

            costoTotalProduccionUSD = Mathf.Round(costoGeneroYDimension + costoHistoria + costoGraficos + costoMusicaAudio + costoDoblaje + costoMecanicas + costoServicio + costoTecnica + costoMundo + costoLanzamiento);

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

            return semanasBase + semanasHistoria + semanasGraficos + semanasMusicaAudio + semanasDoblaje + semanasMecanicas + semanasServicio + semanasTecnica + semanasMundo + semanasLanzamiento;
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
        /// Calcula y actualiza en vivo fansEsperandoProyecto y porcentajeHypeProyecto
        /// sumando las 4 fuentes (Base del Estudio, Producción, Marketing y Sinergias)
        /// y aplicando el techo de fans de la escala actual (Indie 500K, AA 2.5M, AAA 10M).
        /// </summary>
        public DesgloseHypeProyecto CalcularYActualizarHypeProyecto(long fansMarketingExtra = 0L)
        {
            ResolverReferencias();
            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            DesgloseHypeProyecto desglose = SistemaHype.CalcularHypeProyecto(
                FansTotalesEstudio,
                proyectoActualEnConfiguracion,
                AnoActualJuego,
                fansMarketingExtra);

            proyectoActualEnConfiguracion.fansEsperandoProyecto = desglose.fansEsperandoFinal;
            proyectoActualEnConfiguracion.porcentajeHypeProyecto = desglose.porcentajeHype;
            proyectoActualEnConfiguracion.desgloseHype = desglose;

            OnHypeProyectoActualizado?.Invoke(desglose);
            return desglose;
        }

        /// <summary>
        /// Genera ofertas de exclusividad usando el Hype y la escala real del proyecto actual.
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
                proyectoActualEnConfiguracion.escalaProduccion);
        }

        /// <summary>
        /// Al lanzar un juego bien valorado, convierte parte de los fans esperando en fans permanentes del estudio
        /// y los sincroniza con StudioHUDController (y por tanto con GuardarPartida).
        /// </summary>
        public long RegistrarCrecimientoFansAlLanzar(DatosProyectoVideojuego proyectoLanzado, float calificacionFinal0a100)
        {
            ResolverReferencias();
            if (proyectoLanzado == null)
            {
                return 0L;
            }

            long nuevosFans = SistemaHype.CalcularNuevosFansEstudioAlLanzar(
                proyectoLanzado.fansEsperandoProyecto,
                calificacionFinal0a100,
                proyectoLanzado.escalaProduccion);

            if (nuevosFans > 0L)
            {
                if (studioHudController != null)
                {
                    studioHudController.SumarFansEstudio(nuevosFans);
                }
                else
                {
                    fansTotalesEstudioRespaldo += nuevosFans;
                }
            }

            return nuevosFans;
        }

        // =====================================================================
        // REGLA FLEXIBLE DE RETIRO DE CONSOLAS DURANTE EL DESARROLLO
        // =====================================================================

        /// <summary>
        /// Devuelve el multiplicador de ventas por ciclo de vida de una consola:
        /// - Consola retirada al lanzar: 0.330f (penalización aplicada únicamente a esa consola).
        /// - Consola activa/vigente: 1.0f (conserva su multiplicador normal).
        /// </summary>
        public static float ObtenerMultiplicadorVentasPorCiclo(EstadoCicloConsola estado)
        {
            return estado == EstadoCicloConsola.Retirada
                ? MultiplicadorVentasConsolaRetirada
                : 1.0f;
        }

        public static float ObtenerMultiplicadorVentasPorCiclo(DatosConsola consola, FechaCalendario fechaLanzamiento)
        {
            if (consola == null) return 1.0f;
            return ObtenerMultiplicadorVentasPorCiclo(consola.EvaluarEstadoEnFecha(fechaLanzamiento));
        }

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

            // Usar la lista conservada al iniciar el desarrollo (o la de lanzamiento si no se copió previamente)
            List<string> idsConsolas = (proyecto.consolasConservadasAlIniciar != null && proyecto.consolasConservadasAlIniciar.Count > 0)
                ? proyecto.consolasConservadasAlIniciar
                : proyecto.lanzamiento?.idsConsolasSeleccionadas;

            if (idsConsolas != null)
            {
                List<DatosConsola> catalogoFallback = gestorConsolas == null
                    ? ConsolasJuego.CrearCatalogoHistoricoPorDefecto()
                    : null;

                for (int i = 0; i < idsConsolas.Count; i++)
                {
                    string id = idsConsolas[i];
                    if (string.IsNullOrWhiteSpace(id)) continue;

                    DatosConsola consola = gestorConsolas != null
                        ? gestorConsolas.ObtenerConsolaPorId(id)
                        : BuscarConsolaEnLista(catalogoFallback, id);

                    if (consola == null) continue;

                    EstadoCicloConsola estado = consola.EvaluarEstadoEnFecha(fechaLanzamiento);
                    bool esRetirada = estado == EstadoCicloConsola.Retirada;
                    float mult = ObtenerMultiplicadorVentasPorCiclo(estado);

                    ResultadoLanzamientoConsola res = new ResultadoLanzamientoConsola
                    {
                        idConsola = consola.idConsola,
                        nombreConsola = consola.nombreConsola,
                        nombreEmpresa = consola.nombreEmpresa,
                        estadoAlLanzar = estado,
                        ultimoTituloConsola = esRetirada,
                        etiquetaEstado = esRetirada ? EtiquetaUltimoTituloConsola : "Vigente",
                        multiplicadorVentasPorCiclo = mult
                    };

                    if (esRetirada)
                    {
                        proyecto.ultimoTituloConsola = true;
                        proyecto.etiquetaUltimoTitulo = EtiquetaUltimoTituloConsola;
                    }

                    resultados.Add(res);
                }
            }

            proyecto.resultadosConsolasAlLanzar = resultados;
            return resultados;
        }

        /// <summary>
        /// Devuelve el multiplicador de ventas aplicable a una consola concreta de un proyecto ya lanzado
        /// (0.330f si esa consola se retiró durante el desarrollo; 1.0f para consolas activas o PC/móvil).
        /// </summary>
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

        private static DatosConsola BuscarConsolaEnLista(List<DatosConsola> lista, string idConsola)
        {
            if (lista == null || string.IsNullOrWhiteSpace(idConsola)) return null;
            string norm = EmpresasConsolas.NormalizarClave(idConsola);
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] != null && EmpresasConsolas.NormalizarClave(lista[i].idConsola) == norm)
                {
                    return lista[i];
                }
            }
            return null;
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

        public bool IntentarDesbloquearTecnologiaGrafica(string claveOpcion, int nivel, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            EstadoDesbloqueoOpcion estado = ReglasProduccion.EvaluarEstadoGrafico(claveOpcion, nivel, anoActual, out DatosDesbloqueoTecnologia info);

            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{info.nombreVisible} ya está desbloqueado.";
                return true;
            }

            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{info.nombreVisible} estará disponible a partir del año {info.anoDesbloqueo}.";
                return false;
            }

            if (!TryGastarRecursosInvestigacion(info.costoPTS, info.costoUSD, out mensaje))
            {
                return false;
            }

            ReglasProduccion.MarcarTecnologiaGraficaDesbloqueada(info.idTecnologia);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡{info.nombreVisible} desbloqueado permanentemente! (-{info.costoPTS} PTS, -${info.costoUSD:N0} USD)";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearEstudioDoblaje(int indiceEstudio, out string mensaje)
        {
            ResolverReferencias();
            DatosEmpresaDoblaje empresa = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(indiceEstudio);

            if (IdiomaDoblajeJuegos.EstaEstudioDesbloqueado(indiceEstudio))
            {
                mensaje = $"{empresa.nombre} ya está desbloqueado.";
                return true;
            }

            int costoPTS = IdiomaDoblajeJuegos.CostoDesbloqueoEstudioPTS;
            if (!TryGastarRecursosInvestigacion(costoPTS, IdiomaDoblajeJuegos.CostoDesbloqueoEstudioUSD, out mensaje))
            {
                return false;
            }

            IdiomaDoblajeJuegos.MarcarEstudioDesbloqueado(indiceEstudio);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡Estudio '{empresa.nombre}' desbloqueado permanentemente! (-{costoPTS} PTS)";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearComposicionMusical(NivelComposicionMusical nivel, out string mensaje)
        {
            ResolverReferencias();
            string nombre = MusicaAudioJuego.FormatearComposicion(nivel);

            if (MusicaAudioJuego.EstaComposicionDesbloqueada(nivel))
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }

            int costoPTS = MusicaAudioJuego.CostoDesbloqueoComposicionPTS;
            if (!TryGastarRecursosInvestigacion(costoPTS, 0L, out mensaje))
            {
                return false;
            }

            MusicaAudioJuego.MarcarComposicionDesbloqueada(nivel);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{costoPTS} PTS)";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearTecnologiaAudio(TecnologiaAudio tech, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = MusicaAudioJuego.FormatearTecnologiaAudio(tech);
            EstadoDesbloqueoOpcion estado = MusicaAudioJuego.EvaluarEstadoTecnologiaAudio(tech, anoActual);

            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }

            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {MusicaAudioJuego.ObtenerAnoDesbloqueoTecnologia(tech)}.";
                return false;
            }

            int costoPTS = MusicaAudioJuego.CostoDesbloqueoTecnologiaPTS;
            if (!TryGastarRecursosInvestigacion(costoPTS, 0L, out mensaje))
            {
                return false;
            }

            MusicaAudioJuego.MarcarTecnologiaAudioDesbloqueada(tech);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{costoPTS} PTS)";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearSiguienteTramoPistasOST(out string mensaje)
        {
            ResolverReferencias();
            if (!MusicaAudioJuego.ObtenerSiguienteTramoPistas(out string idTramo, out int nuevoTope, out int pistasExtra, out int costoPTS))
            {
                mensaje = "Ya tienes las 40 pistas OST desbloqueadas.";
                return true;
            }

            if (!TryGastarRecursosInvestigacion(costoPTS, 0L, out mensaje))
            {
                return false;
            }

            MusicaAudioJuego.MarcarTramoPistasDesbloqueado(idTramo);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡+{pistasExtra} pistas OST desbloqueadas! Ahora puedes usar hasta {nuevoTope} pistas (-{costoPTS} PTS).";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearSFX(NivelEfectosSonidoSFX sfx, out string mensaje)
        {
            ResolverReferencias();
            string nombre = MusicaAudioJuego.FormatearSFX(sfx);
            if (MusicaAudioJuego.EstaSFXDesbloqueado(sfx))
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }

            MusicaAudioJuego.ObtenerCostoDesbloqueoSFX(sfx, out int costoPTS, out long costoUSD);
            if (!TryGastarRecursosInvestigacion(costoPTS, costoUSD, out mensaje))
            {
                return false;
            }

            MusicaAudioJuego.MarcarSFXDesbloqueado(sfx);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{costoPTS} PTS • -{IdiomaDoblajeJuegos.FormatearCostoCorto(costoUSD)})";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearIdiomaDoblaje(IdiomaDoblaje idioma, out string mensaje)
        {
            ResolverReferencias();
            string nombre = IdiomaDoblajeJuegos.FormatearNombreIdioma(idioma);
            if (IdiomaDoblajeJuegos.EstaIdiomaDesbloqueado(idioma))
            {
                mensaje = $"El idioma {nombre} ya está desbloqueado.";
                return true;
            }

            int costoPTS = IdiomaDoblajeJuegos.CostoDesbloqueoIdiomaPTS;
            long costoUSD = IdiomaDoblajeJuegos.CostoDesbloqueoIdiomaUSD;
            if (!TryGastarRecursosInvestigacion(costoPTS, costoUSD, out mensaje))
            {
                return false;
            }

            IdiomaDoblajeJuegos.MarcarIdiomaDesbloqueado(idioma);
            if (proyectoActualEnConfiguracion?.idiomasDoblaje != null)
            {
                IdiomaDoblajeJuegos.EstablecerIdiomaActivo(proyectoActualEnConfiguracion.idiomasDoblaje, idioma, true);
                IdiomaDoblajeJuegos.AplicarRestricciones(proyectoActualEnConfiguracion.idiomasDoblaje);
            }
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();

            mensaje = $"¡Idioma {nombre} desbloqueado permanentemente! (-{costoPTS} PTS)";
            Debug.Log($"[VideoJuegos] {mensaje}");
            return true;
        }

        public bool IntentarDesbloquearResolucion(ResolucionObjetivo res, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = CalidadTecnicaJuegos.FormatearResolucion(res);
            EstadoDesbloqueoOpcion estado = CalidadTecnicaJuegos.EvaluarEstadoResolucion(res, anoActual);
            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {CalidadTecnicaJuegos.ObtenerAnoResolucion(res)}.";
                return false;
            }

            int pts = CalidadTecnicaJuegos.ObtenerCostoPTSResolucion(res);
            if (!TryGastarRecursosInvestigacion(pts, 0L, out mensaje)) return false;

            CalidadTecnicaJuegos.MarcarResolucionDesbloqueada(res);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();
            mensaje = $"¡Resolución {nombre} desbloqueada permanentemente! (-{pts} PTS)";
            return true;
        }

        public bool IntentarDesbloquearFPS(RendimientoFPS fps, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = CalidadTecnicaJuegos.FormatearFPS(fps);
            EstadoDesbloqueoOpcion estado = CalidadTecnicaJuegos.EvaluarEstadoFPS(fps, anoActual);
            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {CalidadTecnicaJuegos.ObtenerAnoFPS(fps)}.";
                return false;
            }

            int pts = CalidadTecnicaJuegos.ObtenerCostoPTSFPS(fps);
            if (!TryGastarRecursosInvestigacion(pts, 0L, out mensaje)) return false;

            CalidadTecnicaJuegos.MarcarFPSDesbloqueado(fps);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();
            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{pts} PTS)";
            return true;
        }

        public bool IntentarDesbloquearSwitchTecnico(TipoSwitchTecnico sw, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = CalidadTecnicaJuegos.FormatearNombreSwitch(sw);
            EstadoDesbloqueoOpcion estado = CalidadTecnicaJuegos.EvaluarEstadoSwitch(sw, anoActual);
            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {CalidadTecnicaJuegos.ObtenerAnoSwitch(sw)}.";
                return false;
            }

            int pts = CalidadTecnicaJuegos.ObtenerCostoPTSSwitch(sw);
            if (!TryGastarRecursosInvestigacion(pts, 0L, out mensaje)) return false;

            CalidadTecnicaJuegos.MarcarSwitchDesbloqueado(sw);
            if (proyectoActualEnConfiguracion?.calidadTecnica != null)
            {
                CalidadTecnicaJuegos.EstablecerSwitchActivo(proyectoActualEnConfiguracion.calidadTecnica, sw, true);
            }
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();
            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{pts} PTS)";
            return true;
        }

        public bool IntentarDesbloquearEstructuraMapa(EstructuraMapa mapa, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = MundoProgresion.FormatearEstructuraMapa(mapa);
            EstadoDesbloqueoOpcion estado = MundoProgresion.EvaluarEstadoEstructuraMapa(mapa, anoActual);
            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {MundoProgresion.ObtenerAnoEstructuraMapa(mapa)}.";
                return false;
            }

            int pts = MundoProgresion.ObtenerCostoPTSEstructuraMapa(mapa);
            if (!TryGastarRecursosInvestigacion(pts, 0L, out mensaje)) return false;

            MundoProgresion.MarcarEstructuraMapaDesbloqueada(mapa);
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();
            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{pts} PTS)";
            return true;
        }

        public bool IntentarDesbloquearSwitchMundo(TipoSwitchMundo sw, out string mensaje)
        {
            ResolverReferencias();
            int anoActual = AnoActualJuego;
            string nombre = MundoProgresion.FormatearNombreSwitch(sw);
            EstadoDesbloqueoOpcion estado = MundoProgresion.EvaluarEstadoSwitch(sw, anoActual);
            if (estado == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                mensaje = $"{nombre} ya está desbloqueado.";
                return true;
            }
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                mensaje = $"{nombre} estará disponible a partir del año {MundoProgresion.ObtenerAnoSwitch(sw)}.";
                return false;
            }

            int pts = MundoProgresion.ObtenerCostoPTSSwitch(sw);
            if (!TryGastarRecursosInvestigacion(pts, 0L, out mensaje)) return false;

            MundoProgresion.MarcarSwitchDesbloqueado(sw);
            if (proyectoActualEnConfiguracion?.mundoProgresion != null)
            {
                MundoProgresion.EstablecerSwitchActivo(proyectoActualEnConfiguracion.mundoProgresion, sw, true);
            }
            GuardarPartida.RegistrarYGuardarDesbloqueosActuales();
            SincronizarDatosProyectoEnConfiguracion();
            mensaje = $"¡{nombre} desbloqueado permanentemente! (-{pts} PTS)";
            return true;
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
                    pendientes.Add($"Estudio {emp.nombre} (Falta desbloquear: {IdiomaDoblajeJuegos.CostoDesbloqueoEstudioPTS} PTS)");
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