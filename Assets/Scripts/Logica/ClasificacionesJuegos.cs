using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Clasificación por edades del videojuego según la tabla de descriptores de contenido:
    /// TP (Todos), +10, +13, +16 y +18.
    /// </summary>
    public enum ClasificacionEdad
    {
        TP_Todos = 0,
        Mas10_InfantilFantasia = 1,
        Mas13_Adolescentes = 2,
        Mas16_JovenesAccion = 3,
        Mas18_SoloAdultos = 4
    }

    /// <summary>
    /// Escala o tamaño de producción del proyecto: Juego Indie, Doble A (AA) o Triple A (AAA).
    /// Se asigna automáticamente según el costo de producción total acumulado en VideoJuegos.cs:
    /// - Indie: <= 10,000,000 USD
    /// - AA:    <= 50,000,000 USD
    /// - AAA:   >  50,000,000 USD
    /// </summary>
    public enum EscalaProduccion
    {
        Indie = 0,
        DobleA = 1,
        TripleA = 2
    }

    /// <summary>
    /// Gestiona la lógica del catálogo de Clasificaciones por Edades (TP, +10, +13, +16, +18) integrada con NivelContenido.cs,
    /// y la asignación automática de Escala de Producción (Indie, AA o AAA) por rangos de costo total en USD.
    /// </summary>
    public class ClasificacionesJuegos : MonoBehaviour
    {
        public const float LimiteMaximoIndieUSD = 10_000_000f;
        public const float LimiteMaximoDobleAUSD = 50_000_000f;

        [Serializable]
        public class DatosClasificacionEdad
        {
            public ClasificacionEdad tipoClasificacion;
            public string idClasificacion;
            public string etiquetaUI;
            public string subtituloClaro;
            [TextArea(2, 3)]
            public string descriptoresContenido;
            public float costoAdicionalMXN = 0f;
            public float multiplicadorCosto = 1.00f;
            public int semanasAdicionales = 1;
            public float multiplicadorAlcancePublico = 1.00f;

            public DatosClasificacionEdad() { }

            public DatosClasificacionEdad(
                ClasificacionEdad tipo,
                string id,
                string etiqueta,
                string subtitulo,
                string descriptores,
                float costoExtra = 0f,
                float multCosto = 1.00f,
                int semanasExtra = 1,
                float multAlcance = 1.00f)
            {
                tipoClasificacion = tipo;
                idClasificacion = id;
                etiquetaUI = etiqueta;
                subtituloClaro = subtitulo;
                descriptoresContenido = descriptores;
                costoAdicionalMXN = costoExtra;
                multiplicadorCosto = multCosto;
                semanasAdicionales = semanasExtra;
                multiplicadorAlcancePublico = multAlcance;
            }
        }

        [Serializable]
        public class DatosEscalaProduccion
        {
            public EscalaProduccion tipoEscala;
            public string idEscala;
            public string siglaEscala;
            public string nombreEscala;
            public string subtituloEscala;
            [TextArea(2, 3)]
            public string descripcion;

            public DatosEscalaProduccion() { }

            public DatosEscalaProduccion(
                EscalaProduccion tipo,
                string id,
                string sigla,
                string nombre,
                string subtitulo,
                string desc)
            {
                tipoEscala = tipo;
                idEscala = id;
                siglaEscala = sigla;
                nombreEscala = nombre;
                subtituloEscala = subtitulo;
                descripcion = desc;
            }
        }

        [Header("Catálogo de 5 Clasificaciones por Edades (TP, +10, +13, +16, +18)")]
        [SerializeField] private DatosClasificacionEdad[] catalogoClasificaciones = new DatosClasificacionEdad[]
        {
            // 1. TP (Todos) - Todo Público
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.TP_Todos,
                id: "tp_todos",
                etiqueta: "TP (Todos)",
                subtitulo: "Todo Público",
                descriptores: "Sin violencia ni lenguaje fuerte."
            ),

            // 2. +10 - Infantil / Fantasía
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas10_InfantilFantasia,
                id: "mas_10",
                etiqueta: "+10",
                subtitulo: "Infantil / Fantasía",
                descriptores: "Violencia de caricatura o fantasía leve."
            ),

            // 3. +13 - Adolescentes
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas13_Adolescentes,
                id: "mas_13",
                etiqueta: "+13",
                subtitulo: "Adolescentes",
                descriptores: "Acción moderada, lenguaje leve, humor picante."
            ),

            // 4. +16 - Jóvenes / Acción
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas16_JovenesAccion,
                id: "mas_16",
                etiqueta: "+16",
                subtitulo: "Jóvenes / Acción",
                descriptores: "Violencia realista moderada, temas oscuros, tabaco/alcohol."
            ),

            // 5. +18 - Solo Adultos
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas18_SoloAdultos,
                id: "mas_18",
                etiqueta: "+18",
                subtitulo: "Solo Adultos",
                descriptores: "Sangre explícita, gore, crimen, lenguaje fuerte, drogas."
            )
        };

        [Header("Catálogo de Escala de Producción: Indie, Doble A (AA) y Triple A (AAA)")]
        [SerializeField] private DatosEscalaProduccion[] catalogoEscalasProduccion = new DatosEscalaProduccion[]
        {
            // 1. Juego Indie (<= 10,000,000 USD)
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.Indie,
                id: "indie",
                sigla: "INDIE",
                nombre: "Juego Indie",
                subtitulo: "Producción Independiente (<= $10,000,000 USD)",
                desc: "Equipo pequeño, enfoque creativo y ágil con presupuesto de hasta $10,000,000 USD."
            ),

            // 2. Juego Doble A (AA) (<= 50,000,000 USD)
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.DobleA,
                id: "aa",
                sigla: "AA",
                nombre: "Juego Doble A (AA)",
                subtitulo: "Producción Media Profesional (<= $50,000,000 USD)",
                desc: "Equipo consolidado, actuación de voz, control de calidad extendido y presupuesto de hasta $50,000,000 USD."
            ),

            // 3. Juego Triple A (AAA) (> 50,000,000 USD)
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.TripleA,
                id: "aaa",
                sigla: "AAA",
                nombre: "Juego Triple A (AAA)",
                subtitulo: "Superproducción Blockbuster (> $50,000,000 USD)",
                desc: "Presupuesto superior a $50,000,000 USD, tecnología de vanguardia, captura de movimiento y máxima ambición comercial."
            )
        };

        [Header("Selección Actual y Clasificación Recomendada (NivelContenido)")]
        [SerializeField] private ClasificacionEdad clasificacionRecomendada = ClasificacionEdad.TP_Todos;
        [SerializeField] private ClasificacionEdad clasificacionSeleccionada = ClasificacionEdad.TP_Todos;
        [SerializeField] private EscalaProduccion escalaSeleccionada = EscalaProduccion.Indie;
        [SerializeField] private ResultadoEvaluacionContenido evaluacionContenidoActual;
        [SerializeField] private ResultadoSinergiaTono sinergiaTonoActual;

        [Header("Referencias a Módulos de Lógica")]
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private VideoJuegos videoJuegos;

        private DatosClasificacionEdad _datosClasificacionActual;
        private DatosClasificacionEdad _datosClasificacionRecomendada;
        private DatosEscalaProduccion _datosEscalaActual;
        private bool _fueExcepcionExactaRecomendada;

        public DatosClasificacionEdad[] CatalogoClasificaciones => catalogoClasificaciones;
        public DatosEscalaProduccion[] CatalogoEscalasProduccion => catalogoEscalasProduccion;

        public ClasificacionEdad ClasificacionRecomendada => clasificacionRecomendada;
        public ClasificacionEdad ClasificacionSeleccionada => clasificacionSeleccionada;
        public EscalaProduccion EscalaSeleccionada => escalaSeleccionada;

        public DatosClasificacionEdad DatosClasificacionRecomendada =>
            _datosClasificacionRecomendada ?? ObtenerDatosClasificacion(clasificacionRecomendada);

        public DatosClasificacionEdad DatosClasificacionActual =>
            _datosClasificacionActual ?? ObtenerDatosClasificacion(clasificacionSeleccionada);

        public DatosEscalaProduccion DatosEscalaActual =>
            _datosEscalaActual ?? ObtenerDatosEscala(escalaSeleccionada);

        public ResultadoEvaluacionContenido EvaluacionContenidoActual => evaluacionContenidoActual;
        public ResultadoSinergiaTono SinergiaTonoActual => sinergiaTonoActual;
        public EstadoAdecuacionClasificacion EstadoAdecuacionActual => evaluacionContenidoActual.estadoAdecuacion;
        public bool EsClasificacionOptima => evaluacionContenidoActual.EsOptima;
        public bool TienePenalizacionPorCensura => evaluacionContenidoActual.EsMenorALaRecomendada;
        public bool TieneAdvertenciaRestriccionAudiencia => evaluacionContenidoActual.EsMayorALaRecomendada;
        public string MensajeAdvertenciaClasificacion => evaluacionContenidoActual.mensajeFeedback;

        public event Action<DatosClasificacionEdad> OnClasificacionEdadCambiada;
        public event Action<DatosClasificacionEdad, ResultadoEvaluacionContenido> OnEvaluacionContenidoActualizada;
        public event Action<DatosEscalaProduccion> OnEscalaProduccionCambiada;
        public event Action<DatosClasificacionEdad, DatosEscalaProduccion> OnClasificacionYEscalaConfirmadas;

        private void Awake()
        {
            ResolverReferencias();
            AplicarClasificacionRecomendadaSegunSeleccionActual();
            EvaluarYAsignarEscalaAutomaticaSegunVideoJuego();
        }

        private void OnEnable()
        {
            ResolverReferencias();

            if (tematicasJuegos != null)
            {
                tematicasJuegos.OnTematicaConfirmada += HandleTematicaConfirmada;
            }

            if (generosJuegos != null)
            {
                generosJuegos.OnGeneroConfirmado += HandleGeneroConfirmado;
            }
        }

        private void OnDisable()
        {
            if (tematicasJuegos != null)
            {
                tematicasJuegos.OnTematicaConfirmada -= HandleTematicaConfirmada;
            }

            if (generosJuegos != null)
            {
                generosJuegos.OnGeneroConfirmado -= HandleGeneroConfirmado;
            }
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

            if (videoJuegos == null)
            {
                videoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>();
            }
        }

        private void HandleTematicaConfirmada(TematicasJuegos.DatosTematica tematica)
        {
            string idTematica = tematica != null ? tematica.idTematica : string.Empty;
            string idGenero = (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                ? generosJuegos.GeneroActualSeleccionado.idGenero
                : string.Empty;

            CalcularYPreseleccionarClasificacionSugerida(idTematica, idGenero);
            EvaluarYAsignarEscalaAutomaticaSegunVideoJuego();
        }

        private void HandleGeneroConfirmado(GenerosJuegos.DatosGenero genero)
        {
            string idTematica = (tematicasJuegos != null && tematicasJuegos.TematicaActualSeleccionada != null)
                ? tematicasJuegos.TematicaActualSeleccionada.idTematica
                : string.Empty;
            string idGenero = genero != null ? genero.idGenero : string.Empty;

            CalcularYPreseleccionarClasificacionSugerida(idTematica, idGenero);
            EvaluarYAsignarEscalaAutomaticaSegunVideoJuego();
        }

        // =====================================================================
        // CLASIFICACIÓN AUTOMÁTICA DE ESCALA (INDIE, AA, AAA) POR COSTO EN USD
        // =====================================================================

        /// <summary>
        /// Evalúa el costo total de producción en USD mediante una estructura if / else if / else
        /// y asigna automáticamente la clasificación de escala del videojuego:
        /// - Indie: costoTotalProduccionUSD <= 10,000,000 USD
        /// - AA:    costoTotalProduccionUSD <= 50,000,000 USD
        /// - AAA:   costoTotalProduccionUSD >  50,000,000 USD
        /// </summary>
        public EscalaProduccion EvaluarYAsignarEscalaAutomatica(float costoTotalProduccionUSD)
        {
            EscalaProduccion escalaCalculada;

            if (costoTotalProduccionUSD <= LimiteMaximoIndieUSD)
            {
                escalaCalculada = EscalaProduccion.Indie;
            }
            else if (costoTotalProduccionUSD <= LimiteMaximoDobleAUSD)
            {
                escalaCalculada = EscalaProduccion.DobleA;
            }
            else
            {
                escalaCalculada = EscalaProduccion.TripleA;
            }

            escalaSeleccionada = escalaCalculada;
            _datosEscalaActual = ObtenerDatosEscala(escalaSeleccionada);
            OnEscalaProduccionCambiada?.Invoke(_datosEscalaActual);

            return escalaSeleccionada;
        }

        /// <summary>
        /// Toma el costo total de producción almacenado en VideoJuegos.cs y asigna automáticamente Indie, AA o AAA.
        /// </summary>
        public EscalaProduccion EvaluarYAsignarEscalaAutomaticaSegunVideoJuego()
        {
            ResolverReferencias();

            float costoTotalUSD = videoJuegos != null
                ? videoJuegos.CalcularYActualizarCostoTotalProduccion()
                : 0f;

            return EvaluarYAsignarEscalaAutomatica(costoTotalUSD);
        }

        // =====================================================================
        // CLASIFICACIÓN POR EDADES (TP, +10, +13, +16, +18) - NIVEL CONTENIDO
        // =====================================================================

        /// <summary>
        /// Toma la temática y el género seleccionados actualmente en TematicasJuegos y GenerosJuegos,
        /// calcula la clasificación sugerida mediante NivelContenido.cs y la preselecciona automáticamente.
        /// </summary>
        public ClasificacionEdad AplicarClasificacionRecomendadaSegunSeleccionActual()
        {
            ResolverReferencias();

            string idTematica = (tematicasJuegos != null && tematicasJuegos.TematicaActualSeleccionada != null)
                ? tematicasJuegos.TematicaActualSeleccionada.idTematica
                : string.Empty;

            string idGenero = (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                ? generosJuegos.GeneroActualSeleccionado.idGenero
                : string.Empty;

            return CalcularYPreseleccionarClasificacionSugerida(idTematica, idGenero);
        }

        /// <summary>
        /// Calcula la clasificación de edad recomendada usando NivelContenido.EvaluarClasificacion(idTematica, idGenero),
        /// la guarda como referencia recomendada y la preselecciona automáticamente en estado óptimo.
        /// </summary>
        public ClasificacionEdad CalcularYPreseleccionarClasificacionSugerida(string idTematica, string idGenero)
        {
            clasificacionRecomendada = NivelContenido.EvaluarClasificacionDetallada(
                idTematica,
                idGenero,
                out _fueExcepcionExactaRecomendada);

            _datosClasificacionRecomendada = ObtenerDatosClasificacion(clasificacionRecomendada);

            // Preseleccionar automáticamente la clasificación sugerida
            SeleccionarClasificacionEdad(clasificacionRecomendada);
            return clasificacionRecomendada;
        }

        /// <summary>
        /// Recalcula la clasificación por edad integrando el Tono Narrativo elegido en Historia y Narrativa,
        /// actualizando la clasificación sugerida, la seleccionada y la sinergia Tono/Edad.
        /// </summary>
        public ClasificacionEdad RecalcularClasificacionConTono(string idTematica, string idGenero, TonoNarrativo tono)
        {
            clasificacionRecomendada = NivelContenido.EvaluarClasificacionConTono(
                idTematica,
                idGenero,
                tono,
                out _fueExcepcionExactaRecomendada,
                out sinergiaTonoActual);

            _datosClasificacionRecomendada = ObtenerDatosClasificacion(clasificacionRecomendada);
            SeleccionarClasificacionEdad(clasificacionRecomendada);
            return clasificacionRecomendada;
        }

        /// <summary>
        /// Permite al jugador seleccionar o cambiar manualmente la clasificación por edades (TP, +10, +13, +16, +18).
        /// Compara la elección frente a la clasificación recomendada para activar advertencias si es menor o mayor.
        /// </summary>
        public void SeleccionarClasificacionEdad(ClasificacionEdad nuevaClasificacion)
        {
            clasificacionSeleccionada = nuevaClasificacion;
            _datosClasificacionActual = ObtenerDatosClasificacion(nuevaClasificacion);
            _datosClasificacionRecomendada = ObtenerDatosClasificacion(clasificacionRecomendada);

            evaluacionContenidoActual = NivelContenido.CompararConRecomendada(
                clasificacionSeleccionada,
                clasificacionRecomendada,
                _fueExcepcionExactaRecomendada);

            OnClasificacionEdadCambiada?.Invoke(_datosClasificacionActual);
            OnEvaluacionContenidoActualizada?.Invoke(_datosClasificacionActual, evaluacionContenidoActual);
        }

        /// <summary>
        /// Selecciona una clasificación por edades a partir de su índice (0 = TP, 1 = +10, 2 = +13, 3 = +16, 4 = +18).
        /// </summary>
        public void SeleccionarClasificacionEdadPorIndice(int indice)
        {
            if (catalogoClasificaciones == null || indice < 0 || indice >= catalogoClasificaciones.Length)
            {
                return;
            }

            DatosClasificacionEdad datos = catalogoClasificaciones[indice];
            if (datos != null)
            {
                SeleccionarClasificacionEdad(datos.tipoClasificacion);
            }
        }

        /// <summary>
        /// Restablece la clasificación seleccionada al valor recomendado automáticamente por NivelContenido.
        /// </summary>
        public void RestaurarClasificacionRecomendada()
        {
            SeleccionarClasificacionEdad(clasificacionRecomendada);
        }

        public DatosClasificacionEdad ObtenerDatosClasificacion(ClasificacionEdad tipo)
        {
            if (catalogoClasificaciones == null)
            {
                return null;
            }

            for (int i = 0; i < catalogoClasificaciones.Length; i++)
            {
                if (catalogoClasificaciones[i] != null && catalogoClasificaciones[i].tipoClasificacion == tipo)
                {
                    return catalogoClasificaciones[i];
                }
            }

            return null;
        }

        public DatosClasificacionEdad ObtenerClasificacionPorId(string idClasificacion)
        {
            if (string.IsNullOrWhiteSpace(idClasificacion) || catalogoClasificaciones == null)
            {
                return null;
            }

            string idNorm = idClasificacion.Trim().ToLowerInvariant();
            for (int i = 0; i < catalogoClasificaciones.Length; i++)
            {
                DatosClasificacionEdad item = catalogoClasificaciones[i];
                if (item != null && string.Equals(item.idClasificacion, idNorm, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        public DatosEscalaProduccion ObtenerDatosEscala(EscalaProduccion tipo)
        {
            if (catalogoEscalasProduccion == null)
            {
                return null;
            }

            for (int i = 0; i < catalogoEscalasProduccion.Length; i++)
            {
                if (catalogoEscalasProduccion[i] != null && catalogoEscalasProduccion[i].tipoEscala == tipo)
                {
                    return catalogoEscalasProduccion[i];
                }
            }

            return null;
        }

        public DatosEscalaProduccion ObtenerEscalaPorId(string idEscala)
        {
            if (string.IsNullOrWhiteSpace(idEscala) || catalogoEscalasProduccion == null)
            {
                return null;
            }

            string idNorm = idEscala.Trim().ToLowerInvariant();
            for (int i = 0; i < catalogoEscalasProduccion.Length; i++)
            {
                DatosEscalaProduccion item = catalogoEscalasProduccion[i];
                if (item != null && string.Equals(item.idEscala, idNorm, StringComparison.OrdinalIgnoreCase))
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>
        /// Confirma la selección actual de Clasificación por Edades y la Escala de Producción asignada automáticamente.
        /// </summary>
        public void ConfirmarClasificacionYEscala()
        {
            EvaluarYAsignarEscalaAutomaticaSegunVideoJuego();
            OnClasificacionYEscalaConfirmadas?.Invoke(DatosClasificacionActual, DatosEscalaActual);
        }
    }
}
