using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Clasificación por edades del videojuego según la tabla de descriptores de contenido:
    /// TP (Todos), +10, +13, +16 y +18. Cada categoría incrementa el costo del juego.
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
    /// Cada nivel incrementa progresivamente el costo y las semanas de desarrollo.
    /// </summary>
    public enum EscalaProduccion
    {
        Indie = 0,
        DobleA = 1,
        TripleA = 2
    }

    /// <summary>
    /// Gestiona la lógica del catálogo de Clasificaciones por Edades (TP, +10, +13, +16, +18)
    /// junto con el catálogo de Escala de Producción (Indie, Doble A y Triple A), sus incrementos de costo,
    /// y la integración con NivelContenido.cs para preseleccionar automáticamente la clasificación sugerida
    /// y evaluar advertencias si el jugador la cambia a una menor o mayor.
    /// </summary>
    public class ClasificacionesJuegos : MonoBehaviour
    {
        [Serializable]
        public class DatosClasificacionEdad
        {
            public ClasificacionEdad tipoClasificacion;
            public string idClasificacion;
            public string etiquetaUI;
            public string subtituloClaro;
            [TextArea(2, 3)]
            public string descriptoresContenido;
            public float costoAdicionalMXN = 500_000f;
            public float multiplicadorCosto = 1.05f;
            public int semanasAdicionales = 1;
            public float multiplicadorAlcancePublico = 1.00f;

            public DatosClasificacionEdad() { }

            public DatosClasificacionEdad(
                ClasificacionEdad tipo,
                string id,
                string etiqueta,
                string subtitulo,
                string descriptores,
                float costoExtra,
                float multCosto,
                int semanasExtra,
                float multAlcance)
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
            public float costoAdicionalMXN = 2_000_000f;
            public float multiplicadorCosto = 1.10f;
            public int semanasAdicionales = 4;
            public float multiplicadorSemanas = 1.00f;
            public float multiplicadorCalidadPotencial = 1.00f;

            public DatosEscalaProduccion() { }

            public DatosEscalaProduccion(
                EscalaProduccion tipo,
                string id,
                string sigla,
                string nombre,
                string subtitulo,
                string desc,
                float costoExtra,
                float multCosto,
                int semanasExtra,
                float multSemanas,
                float multCalidad)
            {
                tipoEscala = tipo;
                idEscala = id;
                siglaEscala = sigla;
                nombreEscala = nombre;
                subtituloEscala = subtitulo;
                descripcion = desc;
                costoAdicionalMXN = costoExtra;
                multiplicadorCosto = multCosto;
                semanasAdicionales = semanasExtra;
                multiplicadorSemanas = multSemanas;
                multiplicadorCalidadPotencial = multCalidad;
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
                descriptores: "Sin violencia ni lenguaje fuerte.",
                costoExtra: 5_000f,
                multCosto: 1.04f,
                semanasExtra: 1,
                multAlcance: 1.05f
            ),

            // 2. +10 - Infantil / Fantasía
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas10_InfantilFantasia,
                id: "mas_10",
                etiqueta: "+10",
                subtitulo: "Infantil / Fantasía",
                descriptores: "Violencia de caricatura o fantasía leve.",
                costoExtra: 12_000f,
                multCosto: 1.08f,
                semanasExtra: 1,
                multAlcance: 1.08f
            ),

            // 3. +13 - Adolescentes
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas13_Adolescentes,
                id: "mas_13",
                etiqueta: "+13",
                subtitulo: "Adolescentes",
                descriptores: "Acción moderada, lenguaje leve, humor picante.",
                costoExtra: 22_500f,
                multCosto: 1.14f,
                semanasExtra: 2,
                multAlcance: 1.14f
            ),

            // 4. +16 - Jóvenes / Acción
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas16_JovenesAccion,
                id: "mas_16",
                etiqueta: "+16",
                subtitulo: "Jóvenes / Acción",
                descriptores: "Violencia realista moderada, temas oscuros, tabaco/alcohol.",
                costoExtra: 40_000f,
                multCosto: 1.22f,
                semanasExtra: 3,
                multAlcance: 1.18f
            ),

            // 5. +18 - Solo Adultos
            new DatosClasificacionEdad(
                tipo: ClasificacionEdad.Mas18_SoloAdultos,
                id: "mas_18",
                etiqueta: "+18",
                subtitulo: "Solo Adultos",
                descriptores: "Sangre explícita, gore, crimen, lenguaje fuerte, drogas.",
                costoExtra: 68_000f,
                multCosto: 1.32f,
                semanasExtra: 4,
                multAlcance: 0.92f
            )
        };

        [Header("Catálogo de Escala de Producción: Indie, Doble A (AA) y Triple A (AAA)")]
        [SerializeField] private DatosEscalaProduccion[] catalogoEscalasProduccion = new DatosEscalaProduccion[]
        {
            // 1. Juego Indie
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.Indie,
                id: "indie",
                sigla: "INDIE",
                nombre: "Juego Indie",
                subtitulo: "Producción Independiente",
                desc: "Equipo pequeño, enfoque creativo y ágil con presupuesto accesible para estudios emergentes.",
                costoExtra: 25_000f,
                multCosto: 1.10f,
                semanasExtra: 4,
                multSemanas: 1.00f,
                multCalidad: 1.00f
            ),

            // 2. Juego Doble A (AA)
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.DobleA,
                id: "aa",
                sigla: "AA",
                nombre: "Juego Doble A (AA)",
                subtitulo: "Producción Media Profesional",
                desc: "Equipo consolidado, actuación de voz, control de calidad extendido y valores de producción competitivos.",
                costoExtra: 140_000f,
                multCosto: 1.45f,
                semanasExtra: 10,
                multSemanas: 1.25f,
                multCalidad: 1.20f
            ),

            // 3. Juego Triple A (AAA)
            new DatosEscalaProduccion(
                tipo: EscalaProduccion.TripleA,
                id: "aaa",
                sigla: "AAA",
                nombre: "Juego Triple A (AAA)",
                subtitulo: "Superproducción Blockbuster",
                desc: "Presupuesto multimillonario, tecnología de vanguardia, captura de movimiento, orquesta y máxima ambición comercial.",
                costoExtra: 380_000f,
                multCosto: 2.15f,
                semanasExtra: 20,
                multSemanas: 1.60f,
                multCalidad: 1.50f
            )
        };

        [Header("Selección Actual y Clasificación Recomendada (NivelContenido)")]
        [SerializeField] private ClasificacionEdad clasificacionRecomendada = ClasificacionEdad.TP_Todos;
        [SerializeField] private ClasificacionEdad clasificacionSeleccionada = ClasificacionEdad.TP_Todos;
        [SerializeField] private EscalaProduccion escalaSeleccionada = EscalaProduccion.Indie;
        [SerializeField] private ResultadoEvaluacionContenido evaluacionContenidoActual;

        [Header("Referencias a Temáticas y Géneros")]
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;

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
            SincronizarCostosUSD();
            AplicarClasificacionRecomendadaSegunSeleccionActual();
            SeleccionarEscalaProduccion(escalaSeleccionada);
        }

        public void SincronizarCostosUSD()
        {
            if (catalogoClasificaciones != null)
            {
                for (int i = 0; i < catalogoClasificaciones.Length; i++)
                {
                    DatosClasificacionEdad c = catalogoClasificaciones[i];
                    if (c == null) continue;
                    switch (c.tipoClasificacion)
                    {
                        case ClasificacionEdad.TP_Todos: c.costoAdicionalMXN = 5_000f; break;
                        case ClasificacionEdad.Mas10_InfantilFantasia: c.costoAdicionalMXN = 12_000f; break;
                        case ClasificacionEdad.Mas13_Adolescentes: c.costoAdicionalMXN = 22_500f; break;
                        case ClasificacionEdad.Mas16_JovenesAccion: c.costoAdicionalMXN = 40_000f; break;
                        case ClasificacionEdad.Mas18_SoloAdultos: c.costoAdicionalMXN = 68_000f; break;
                    }
                }
            }

            if (catalogoEscalasProduccion != null)
            {
                for (int i = 0; i < catalogoEscalasProduccion.Length; i++)
                {
                    DatosEscalaProduccion e = catalogoEscalasProduccion[i];
                    if (e == null) continue;
                    switch (e.tipoEscala)
                    {
                        case EscalaProduccion.Indie: e.costoAdicionalMXN = 25_000f; break;
                        case EscalaProduccion.DobleA: e.costoAdicionalMXN = 140_000f; break;
                        case EscalaProduccion.TripleA: e.costoAdicionalMXN = 380_000f; break;
                    }
                }
            }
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
        }

        private void HandleTematicaConfirmada(TematicasJuegos.DatosTematica tematica)
        {
            string idTematica = tematica != null ? tematica.idTematica : string.Empty;
            string idGenero = (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                ? generosJuegos.GeneroActualSeleccionado.idGenero
                : string.Empty;

            CalcularYPreseleccionarClasificacionSugerida(idTematica, idGenero);
        }

        private void HandleGeneroConfirmado(GenerosJuegos.DatosGenero genero)
        {
            string idTematica = (tematicasJuegos != null && tematicasJuegos.TematicaActualSeleccionada != null)
                ? tematicasJuegos.TematicaActualSeleccionada.idTematica
                : string.Empty;
            string idGenero = genero != null ? genero.idGenero : string.Empty;

            CalcularYPreseleccionarClasificacionSugerida(idTematica, idGenero);
        }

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

        /// <summary>
        /// Selecciona la escala de producción del videojuego (Indie, Doble A o Triple A).
        /// </summary>
        public void SeleccionarEscalaProduccion(EscalaProduccion nuevaEscala)
        {
            escalaSeleccionada = nuevaEscala;
            _datosEscalaActual = ObtenerDatosEscala(nuevaEscala);
            OnEscalaProduccionCambiada?.Invoke(_datosEscalaActual);
        }

        /// <summary>
        /// Selecciona la escala de producción por su índice (0 = Indie, 1 = AA, 2 = AAA).
        /// </summary>
        public void SeleccionarEscalaProduccionPorIndice(int indice)
        {
            if (catalogoEscalasProduccion == null || indice < 0 || indice >= catalogoEscalasProduccion.Length)
            {
                return;
            }

            DatosEscalaProduccion datos = catalogoEscalasProduccion[indice];
            if (datos != null)
            {
                SeleccionarEscalaProduccion(datos.tipoEscala);
            }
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
        /// Calcula el incremento de costo en MXN que aporta la Clasificación por Edades actual sobre el costo previo.
        /// </summary>
        public float CalcularIncrementoCostoPorClasificacion(float costoPrevio)
        {
            DatosClasificacionEdad clasif = DatosClasificacionActual;
            if (clasif == null)
            {
                return 0f;
            }

            float extraPorcentual = Mathf.Max(0f, costoPrevio) * Mathf.Max(0f, clasif.multiplicadorCosto - 1.0f);
            return Mathf.Round(clasif.costoAdicionalMXN + extraPorcentual);
        }

        /// <summary>
        /// Calcula el incremento de costo en MXN que aporta la Escala de Producción (Indie, AA o AAA) sobre el costo acumulado.
        /// </summary>
        public float CalcularIncrementoCostoPorEscala(float costoPrevioConClasificacion)
        {
            DatosEscalaProduccion escala = DatosEscalaActual;
            if (escala == null)
            {
                return 0f;
            }

            float extraPorcentual = Mathf.Max(0f, costoPrevioConClasificacion) * Mathf.Max(0f, escala.multiplicadorCosto - 1.0f);
            return Mathf.Round(escala.costoAdicionalMXN + extraPorcentual);
        }

        /// <summary>
        /// Calcula el costo total sumando el costo previo (Género + Dimensión + Estilo Visual)
        /// más los incrementos de Clasificación por Edades y Escala de Producción (Indie, AA o AAA).
        /// </summary>
        public float CalcularCostoTotalConClasificacionYEscala(float costoPrevio)
        {
            float extraClasif = CalcularIncrementoCostoPorClasificacion(costoPrevio);
            float extraEscala = CalcularIncrementoCostoPorEscala(costoPrevio + extraClasif);
            return Mathf.Round(costoPrevio + extraClasif + extraEscala);
        }

        /// <summary>
        /// Calcula las semanas totales aplicando los modificadores de Clasificación por Edades y Escala de Producción.
        /// </summary>
        public int CalcularSemanasTotalesConClasificacionYEscala(int semanasPrevias)
        {
            DatosClasificacionEdad clasif = DatosClasificacionActual;
            DatosEscalaProduccion escala = DatosEscalaActual;

            int semClasif = clasif != null ? Mathf.Max(0, clasif.semanasAdicionales) : 0;
            float multEscala = escala != null ? Mathf.Max(0.5f, escala.multiplicadorSemanas) : 1.0f;
            int semEscala = escala != null ? Mathf.Max(0, escala.semanasAdicionales) : 0;

            return Mathf.Max(4, Mathf.RoundToInt((semanasPrevias + semClasif) * multEscala) + semEscala);
        }

        /// <summary>
        /// Confirma la selección actual de Clasificación por Edades y Escala de Producción.
        /// </summary>
        public void ConfirmarClasificacionYEscala()
        {
            OnClasificacionYEscalaConfirmadas?.Invoke(DatosClasificacionActual, DatosEscalaActual);
        }
    }
}
