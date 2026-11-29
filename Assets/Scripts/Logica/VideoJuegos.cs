using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Almacena y consolida todos los datos de un videojuego creado por el estudio
    /// (Nombre, Temática, Género, Sinergia, Dimensión, Estilo Visual, Clasificación por Edades,
    /// Escala Automática Indie/AA/AAA, Costo Total de Producción en USD y Semanas de Desarrollo)
    /// para su uso posterior en el juego.
    /// </summary>
    public class VideoJuegos : MonoBehaviour
    {
        public const int LongitudMinimaNombre = 2;
        public const int LongitudMaximaNombre = 45;

        /// <summary>
        /// Estructura serializable que guarda todos los datos configurados y de progreso de un videojuego.
        /// </summary>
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
            public EscalaProduccion escalaProduccion;
            public string idEscalaProduccion;
            public string siglaEscalaProduccion;
            public string nombreEscalaProduccion;

            [Header("Costos en USD, Tiempos y Estado Posterior")]
            public float costoBaseGeneroYDimensionUSD;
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

        /// <summary>
        /// Variable que almacena el costo de producción total en USD de todas las cosas implementadas en el videojuego.
        /// </summary>
        public float CostoTotalProduccionUSD => costoTotalProduccionUSD;

        public DatosProyectoVideojuego ProyectoActualEnConfiguracion => proyectoActualEnConfiguracion;
        public DatosProyectoVideojuego ProyectoActivoEnDesarrollo => proyectoActivoEnDesarrollo;
        public IReadOnlyList<DatosProyectoVideojuego> HistorialVideojuegosCreados => historialVideojuegosCreados;
        public int TotalVideojuegosCreados => historialVideojuegosCreados != null ? historialVideojuegosCreados.Count : 0;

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

        /// <summary>
        /// Establece el nombre del videojuego actual y actualiza el contenedor de datos en configuración.
        /// </summary>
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

        /// <summary>
        /// Valida que el título del videojuego cumpla con la longitud mínima y máxima antes de pasar a Clasificaciones.
        /// </summary>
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

        /// <summary>
        /// Genera un nombre sugerido utilizando la temática seleccionada actualmente.
        /// </summary>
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

        /// <summary>
        /// Confirma el nombre en su interfaz individual para avanzar a la pantalla de Clasificaciones y Escala (Indie/AA/AAA).
        /// </summary>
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

        /// <summary>
        /// Calcula el costo acumulado de Género + Dimensión + Estilo Visual en USD.
        /// </summary>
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

        /// <summary>
        /// Calcula y actualiza la variable 'costoTotalProduccionUSD' sumando todas las características
        /// implementadas hasta el momento para el videojuego.
        /// </summary>
        public float CalcularYActualizarCostoTotalProduccion()
        {
            ResolverReferencias();

            float costoGeneroYDimension = CalcularCostoPrevioGeneroYDimension();
            costoTotalProduccionUSD = Mathf.Round(costoGeneroYDimension);

            OnCostoTotalProduccionActualizado?.Invoke(costoTotalProduccionUSD);
            return costoTotalProduccionUSD;
        }

        /// <summary>
        /// Devuelve el costo total de producción en USD almacenado y actualizado.
        /// </summary>
        public float CalcularCostoTotalVideojuego()
        {
            return CalcularYActualizarCostoTotalProduccion();
        }

        /// <summary>
        /// Calcula las semanas previas acumuladas hasta Dimensión y Estilo Visual.
        /// </summary>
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

        /// <summary>
        /// Calcula las Semanas Totales del Videojuego integrando Género, Dimensión y Estilo Visual.
        /// </summary>
        public int CalcularSemanasTotalesVideojuego()
        {
            return CalcularSemanasPreviasGeneroYDimension();
        }

        /// <summary>
        /// Sincroniza y almacena en 'proyectoActualEnConfiguracion' todas las elecciones actuales
        /// de Temática, Género, Compatibilidad, Dimensión, Estilo Visual, Nombre, Costo Total de Producción (USD),
        /// Clasificación por Edades y la Escala asignada automáticamente (Indie, AA o AAA).
        /// </summary>
        public DatosProyectoVideojuego SincronizarDatosProyectoEnConfiguracion()
        {
            ResolverReferencias();

            if (proyectoActualEnConfiguracion == null)
            {
                proyectoActualEnConfiguracion = new DatosProyectoVideojuego();
            }

            TematicasJuegos.DatosTematica tematica = tematicasJuegos != null ? tematicasJuegos.TematicaActualSeleccionada : null;
            GenerosJuegos.DatosGenero genero = ObtenerGeneroSeleccionadoOFallback();
            DimensionEstiloVisual.DatosDimension dim = dimensionEstiloVisual != null ? dimensionEstiloVisual.DatosDimensionActual : null;
            DimensionEstiloVisual.DatosEstiloVisual estilo = dimensionEstiloVisual != null ? dimensionEstiloVisual.EstiloVisualActualSeleccionado : null;

            // 1. Actualizar la variable del costo de producción total en USD
            float costoTotalUSD = CalcularYActualizarCostoTotalProduccion();

            // 2. Asignar automáticamente la escala (Indie <= 10M, AA <= 50M, AAA > 50M) en ClasificacionesJuegos
            if (clasificacionesJuegos != null)
            {
                clasificacionesJuegos.EvaluarYAsignarEscalaAutomatica(costoTotalUSD);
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

            proyectoActualEnConfiguracion.idTematica = tematica != null ? tematica.idTematica : "accion_cyber";
            proyectoActualEnConfiguracion.nombreTematica = tematica != null ? tematica.nombreTematica : "Ciberpunk";

            proyectoActualEnConfiguracion.idGenero = genero != null ? genero.idGenero : "fps";
            proyectoActualEnConfiguracion.nombreGenero = genero != null ? genero.nombreGenero : "Shooter en Primera Persona (FPS)";
            proyectoActualEnConfiguracion.sinergiaTematicaGenero = CompatibilidadJuegos.EvaluarCompatibilidad(
                proyectoActualEnConfiguracion.idTematica,
                proyectoActualEnConfiguracion.idGenero);

            proyectoActualEnConfiguracion.dimension = dim != null ? dim.tipoDimension : TipoDimension.Dimension2D;
            proyectoActualEnConfiguracion.idDimension = dim != null ? dim.idDimension : "2d";
            proyectoActualEnConfiguracion.nombreDimension = dim != null ? dim.nombreDimension : "Dimensión 2D";

            proyectoActualEnConfiguracion.idEstiloVisual = estilo != null ? estilo.idEstilo : "pixel_art";
            proyectoActualEnConfiguracion.nombreEstiloVisual = estilo != null ? estilo.nombreEstilo : "Pixel Art";

            proyectoActualEnConfiguracion.clasificacionEdadRecomendada = clasificacionesJuegos != null
                ? clasificacionesJuegos.ClasificacionRecomendada
                : NivelContenido.EvaluarClasificacion(proyectoActualEnConfiguracion.idTematica, proyectoActualEnConfiguracion.idGenero);
            proyectoActualEnConfiguracion.clasificacionEdad = clasif != null ? clasif.tipoClasificacion : proyectoActualEnConfiguracion.clasificacionEdadRecomendada;
            proyectoActualEnConfiguracion.idClasificacionEdad = clasif != null ? clasif.idClasificacion : "tp_todos";
            proyectoActualEnConfiguracion.etiquetaClasificacionUI = clasif != null ? clasif.etiquetaUI : "TP (Todos)";
            proyectoActualEnConfiguracion.subtituloClasificacion = clasif != null ? clasif.subtituloClaro : "Todo Público";
            proyectoActualEnConfiguracion.evaluacionContenidoEdad = clasificacionesJuegos != null
                ? clasificacionesJuegos.EvaluacionContenidoActual
                : NivelContenido.EvaluarAdecuacionSeleccion(
                    proyectoActualEnConfiguracion.idTematica,
                    proyectoActualEnConfiguracion.idGenero,
                    proyectoActualEnConfiguracion.clasificacionEdad);

            proyectoActualEnConfiguracion.escalaProduccion = escala != null ? escala.tipoEscala : EscalaProduccion.Indie;
            proyectoActualEnConfiguracion.idEscalaProduccion = escala != null ? escala.idEscala : "indie";
            proyectoActualEnConfiguracion.siglaEscalaProduccion = escala != null ? escala.siglaEscala : "INDIE";
            proyectoActualEnConfiguracion.nombreEscalaProduccion = escala != null ? escala.nombreEscala : "Juego Indie";

            proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD = costoTotalUSD;
            proyectoActualEnConfiguracion.costoExtraClasificacionUSD = 0f;
            proyectoActualEnConfiguracion.costoExtraEscalaUSD = 0f;
            proyectoActualEnConfiguracion.costoTotalEstimadoUSD = costoTotalUSD;
            proyectoActualEnConfiguracion.semanasTotalesEstimadas = CalcularSemanasTotalesVideojuego();
            proyectoActualEnConfiguracion.anoInicioDesarrollo = timeControlManager != null ? timeControlManager.CurrentYear : 2000;

            OnDatosProyectoActualizados?.Invoke(proyectoActualEnConfiguracion);
            return proyectoActualEnConfiguracion;
        }

        /// <summary>
        /// Guarda definitivamente el proyecto configurado como el videojuego activo en desarrollo
        /// y lo añade al historial de videojuegos del estudio para su uso posterior.
        /// </summary>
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
                escalaProduccion = proyectoActualEnConfiguracion.escalaProduccion,
                idEscalaProduccion = proyectoActualEnConfiguracion.idEscalaProduccion,
                siglaEscalaProduccion = proyectoActualEnConfiguracion.siglaEscalaProduccion,
                nombreEscalaProduccion = proyectoActualEnConfiguracion.nombreEscalaProduccion,
                costoBaseGeneroYDimensionUSD = proyectoActualEnConfiguracion.costoBaseGeneroYDimensionUSD,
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
            if (generosJuegos == null)
            {
                return null;
            }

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
    }
}
