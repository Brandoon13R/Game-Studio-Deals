using System;
using System.Collections.Generic;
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

        [Serializable]
        public class DatosProyectoVideojuego
        {
            [Header("Identidad del Videojuego")]
            public string idProyecto;
            public string nombreVideojuego;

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

            [Header("5. Producción Avanzada (Historia, Calidad Gráfica, Música/Audio y Doblaje)")]
            public DatosHistoriaProyecto historia = new DatosHistoriaProyecto();
            public DatosCalidadGraficaProyecto calidadGrafica = new DatosCalidadGraficaProyecto();
            public DatosMusicaAudioProyecto musicaAudio = new DatosMusicaAudioProyecto();
            public DatosIdiomasDoblajeProyecto idiomasDoblaje = new DatosIdiomasDoblajeProyecto();

            [Header("Costos en USD, Tiempos y Estado Posterior")]
            public float costoBaseGeneroYDimensionUSD;
            public float costoHistoriaUSD;
            public float costoCalidadGraficaUSD;
            public float costoMusicaAudioUSD;
            public float costoDoblajeUSD;
            public float bonusHypeAudioPorcentaje;
            public float costoExtraClasificacionUSD;
            public float costoExtraEscalaUSD;
            public float costoTotalEstimadoUSD;
            public int semanasTotalesEstimadas;
            public int anoInicioDesarrollo;
            public int anoLanzamiento;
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

        public string NombreVideojuegoActual => nombreVideojuegoActual;
        public float CostoTotalProduccionUSD => costoTotalProduccionUSD;
        public DatosProyectoVideojuego ProyectoActualEnConfiguracion => proyectoActualEnConfiguracion;
        public DatosProyectoVideojuego ProyectoActivoEnDesarrollo => proyectoActivoEnDesarrollo;
        public IReadOnlyList<DatosProyectoVideojuego> HistorialVideojuegosCreados => historialVideojuegosCreados;
        public int TotalVideojuegosCreados => historialVideojuegosCreados != null ? historialVideojuegosCreados.Count : 0;

        public PerfilReglasProduccion PerfilReglasActual { get; private set; }
        public int AnoActualJuego => timeControlManager != null ? timeControlManager.CurrentYear : 2000;

        public event Action<string> OnNombreVideojuegoCambiado;
        public event Action<string> OnNombreVideojuegoConfirmado;
        public event Action<float> OnCostoTotalProduccionActualizado;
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

            float costoGeneroYDimension = CalcularCostoPrevioGeneroYDimension();
            float costoHistoria = ReglasProduccion.CalcularCostoHistoriaUSD(proyectoActualEnConfiguracion.historia);
            float costoGraficos = ReglasProduccion.CalcularCostoGraficosUSD(proyectoActualEnConfiguracion.calidadGrafica);
            float costoMusicaAudio = MusicaAudioJuego.CalcularCostoMusicaAudioUSD(proyectoActualEnConfiguracion.musicaAudio);
            float costoDoblaje = IdiomaDoblajeJuegos.CalcularCostoDoblajeUSD(proyectoActualEnConfiguracion.idiomasDoblaje);

            proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD = Mathf.Round(costoGeneroYDimension);
            proyectoActualEnConfiguracion.costoHistoriaUSD = Mathf.Round(costoHistoria);
            proyectoActualEnConfiguracion.costoCalidadGraficaUSD = Mathf.Round(costoGraficos);
            proyectoActualEnConfiguracion.costoMusicaAudioUSD = Mathf.Round(costoMusicaAudio);
            proyectoActualEnConfiguracion.costoDoblajeUSD = Mathf.Round(costoDoblaje);
            proyectoActualEnConfiguracion.bonusHypeAudioPorcentaje = MusicaAudioJuego.CalcularBonusHypePorcentaje(proyectoActualEnConfiguracion.musicaAudio);

            costoTotalProduccionUSD = Mathf.Round(costoGeneroYDimension + costoHistoria + costoGraficos + costoMusicaAudio + costoDoblaje);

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
                ? ReglasProduccion.CalcularSemanasGraficos(proyectoActualEnConfiguracion.calidadGrafica)
                : 0;
            int semanasMusicaAudio = proyectoActualEnConfiguracion != null
                ? MusicaAudioJuego.CalcularSemanasMusicaAudio(proyectoActualEnConfiguracion.musicaAudio)
                : 0;
            int semanasDoblaje = proyectoActualEnConfiguracion != null
                ? IdiomaDoblajeJuegos.CalcularSemanasDoblaje(proyectoActualEnConfiguracion.idiomasDoblaje)
                : 0;

            return semanasBase + semanasHistoria + semanasGraficos + semanasMusicaAudio + semanasDoblaje;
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

            OnDatosProyectoActualizados?.Invoke(proyectoActualEnConfiguracion);
            return proyectoActualEnConfiguracion;
        }

        public bool RegistrarProyectoParaDesarrollo(out DatosProyectoVideojuego proyectoRegistrado, out string mensajeEstado)
        {
            if (!ValidarNombreVideojuego(nombreVideojuegoActual, out mensajeEstado))
            {
                proyectoRegistrado = null;
                return false;
            }

            SincronizarDatosProyectoEnConfiguracion();

            proyectoRegistrado = new DatosProyectoVideojuego
            {
                idProyecto = $"game_{DateTime.UtcNow.Ticks}",
                nombreVideojuego = proyectoActualEnConfiguracion.nombreVideojuego,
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
                costoBaseGeneroYDimensionUSD = proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD,
                costoHistoriaUSD = proyectoActualEnConfiguracion.costoHistoriaUSD,
                costoCalidadGraficaUSD = proyectoActualEnConfiguracion.costoCalidadGraficaUSD,
                costoMusicaAudioUSD = proyectoActualEnConfiguracion.costoMusicaAudioUSD,
                costoDoblajeUSD = proyectoActualEnConfiguracion.costoDoblajeUSD,
                bonusHypeAudioPorcentaje = proyectoActualEnConfiguracion.bonusHypeAudioPorcentaje,
                costoExtraClasificacionUSD = proyectoActualEnConfiguracion.costoExtraClasificacionUSD,
                costoExtraEscalaUSD = proyectoActualEnConfiguracion.costoExtraEscalaUSD,
                costoTotalEstimadoUSD = proyectoActualEnConfiguracion.costoTotalEstimadoUSD,
                semanasTotalesEstimadas = proyectoActualEnConfiguracion.semanasTotalesEstimadas,
                anoInicioDesarrollo = proyectoActualEnConfiguracion.anoInicioDesarrollo,
                anoLanzamiento = proyectoActualEnConfiguracion.anoInicioDesarrollo,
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