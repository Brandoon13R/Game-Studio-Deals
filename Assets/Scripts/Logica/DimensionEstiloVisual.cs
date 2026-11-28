using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Tipos de dimensión espacial disponibles para el desarrollo de un videojuego.
    /// </summary>
    public enum TipoDimension
    {
        Dimension2D = 0,
        Dimension2_5D = 1,
        Dimension3D = 2
    }

    /// <summary>
    /// Contiene únicamente la lógica y los catálogos de datos para las Dimensiones (2D, 2.5D y 3D)
    /// y sus 11 Estilos Visuales (desbloqueo histórico por año, costos y tiempos de desarrollo).
    /// La representación visual de la interfaz se maneja por separado en InterfazDimensionVisual.cs.
    /// </summary>
    public class DimensionEstiloVisual : MonoBehaviour
    {
        public const int MaxMosaicosEstilos = 5;

        [Serializable]
        public class DatosDimension
        {
            public TipoDimension tipoDimension;
            public string idDimension;
            public string nombreDimension;
            public string subtituloDimension;
            [TextArea(2, 3)]
            public string descripcion;
            public float multiplicadorCostoDimension = 1.0f;
            public float multiplicadorSemanasDimension = 1.0f;

            public DatosDimension() { }

            public DatosDimension(
                TipoDimension tipo,
                string id,
                string nombre,
                string subtitulo,
                string desc,
                float multCosto,
                float multSemanas)
            {
                tipoDimension = tipo;
                idDimension = id;
                nombreDimension = nombre;
                subtituloDimension = subtitulo;
                descripcion = desc;
                multiplicadorCostoDimension = multCosto;
                multiplicadorSemanasDimension = multSemanas;
            }
        }

        [Serializable]
        public class DatosEstiloVisual
        {
            public string idEstilo;
            public string nombreEstilo;
            public TipoDimension dimensionPadre;
            [TextArea(2, 3)]
            public string descripcion;
            public string ejemplosReferencia;
            public int anoDisponible = 2000;
            public int costoInvestigacionDesbloqueo = 0;
            public bool desbloqueadoPorDefecto = true;
            public float multiplicadorCostoDesarrollo = 1.0f;
            public float multiplicadorSemanasDesarrollo = 1.0f;

            public DatosEstiloVisual() { }

            public DatosEstiloVisual(
                string id,
                string nombre,
                TipoDimension dimension,
                string desc,
                string ejemplos,
                int anoDisp,
                int costoPts,
                bool desbloqueado,
                float multCosto,
                float multSemanas)
            {
                idEstilo = id;
                nombreEstilo = nombre;
                dimensionPadre = dimension;
                descripcion = desc;
                ejemplosReferencia = ejemplos;
                anoDisponible = anoDisp;
                costoInvestigacionDesbloqueo = costoPts;
                desbloqueadoPorDefecto = desbloqueado;
                multiplicadorCostoDesarrollo = multCosto;
                multiplicadorSemanasDesarrollo = multSemanas;
            }
        }

        [Header("Catálogo de 3 Dimensiones (2D, 2.5D y 3D)")]
        [SerializeField] private DatosDimension[] catalogoDimensiones = new DatosDimension[]
        {
            // Opción A: Dimensión 2D
            new DatosDimension(
                tipo: TipoDimension.Dimension2D,
                id: "2d",
                nombre: "Dimensión 2D",
                subtitulo: "Espacio plano (3 estilos)",
                desc: "Desarrollo en dos ejes con sprites, arte ilustrado o geometría limpia. Ideal para producciones ágiles y estilos artísticos atemporales.",
                multCosto: 0.80f,
                multSemanas: 0.85f
            ),

            // Opción B: Dimensión 2.5D
            new DatosDimension(
                tipo: TipoDimension.Dimension2_5D,
                id: "2_5d",
                nombre: "Dimensión 2.5D",
                subtitulo: "Profundidad simulada o plano híbrido (3 estilos)",
                desc: "Combinación de jugabilidad en plano o vista isométrica con sensación de volumen, dioramas e iluminación tridimensional.",
                multCosto: 1.00f,
                multSemanas: 1.00f
            ),

            // Opción C: Dimensión 3D
            new DatosDimension(
                tipo: TipoDimension.Dimension3D,
                id: "3d",
                nombre: "Dimensión 3D",
                subtitulo: "Libertad total en los tres ejes (5 estilos)",
                desc: "Mundos y cámaras completamente tridimensionales, desde el modelado poligonal clásico del año 2000 hasta el fotorrealismo Next-Gen.",
                multCosto: 1.25f,
                multSemanas: 1.20f
            )
        };

        [Header("Catálogo de 11 Estilos Visuales (Ordenados del más antiguo al más actual)")]
        [SerializeField] private DatosEstiloVisual[] catalogoEstilosVisuales = new DatosEstiloVisual[]
        {
            // =================================================================
            // OPCIÓN A: DIMENSIÓN 2D (3 Estilos: 2000 -> 2001 -> 2003)
            // =================================================================
            new DatosEstiloVisual(
                id: "pixel_art",
                nombre: "Pixel Art",
                dimension: TipoDimension.Dimension2D,
                desc: "Estética retro o indie detallada (Blasphemous, Celeste). Bajo costo, rápido de desarrollar.",
                ejemplos: "Blasphemous, Celeste",
                anoDisp: 2000,
                costoPts: 0,
                desbloqueado: true,
                multCosto: 0.70f,
                multSemanas: 0.75f
            ),
            new DatosEstiloVisual(
                id: "2d_minimalista_geometrico",
                nombre: "2D Minimalista / Geométrico",
                dimension: TipoDimension.Dimension2D,
                desc: "Formas limpias y colores planos; ideal para gestión, puzles o estrategia ligera.",
                ejemplos: "Gestión, Puzles, Estrategia Ligera",
                anoDisp: 2001,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 0.65f,
                multSemanas: 0.70f
            ),
            new DatosEstiloVisual(
                id: "ilustracion_2d_pintado_mano",
                nombre: "Ilustración 2D / Pintado a Mano",
                dimension: TipoDimension.Dimension2D,
                desc: "Arte vectorial o dibujado en HD con animaciones fluidas (Hollow Knight, Cuphead, Novelas Visuales).",
                ejemplos: "Hollow Knight, Cuphead, Novelas Visuales",
                anoDisp: 2003,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 0.90f,
                multSemanas: 0.95f
            ),

            // =================================================================
            // OPCIÓN B: DIMENSIÓN 2.5D (3 Estilos: 2000 -> 2002 -> 2005)
            // =================================================================
            new DatosEstiloVisual(
                id: "isometrico_clasico_prerrenderizado",
                nombre: "Isométrico Clásico / Prerrenderizado",
                dimension: TipoDimension.Dimension2_5D,
                desc: "Vista en diagonal desde arriba (Age of Empires II, Diablo II, Project Zomboid).",
                ejemplos: "Age of Empires II, Diablo II, Project Zomboid",
                anoDisp: 2000,
                costoPts: 0,
                desbloqueado: true,
                multCosto: 0.95f,
                multSemanas: 0.95f
            ),
            new DatosEstiloVisual(
                id: "modelos_3d_plano_2d",
                nombre: "Modelos 3D en Plano 2D",
                dimension: TipoDimension.Dimension2_5D,
                desc: "Personajes tridimensionales peleando o avanzando en dos ejes (Street Fighter, Super Smash Bros., Metroid Dread).",
                ejemplos: "Street Fighter, Super Smash Bros., Metroid Dread",
                anoDisp: 2002,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.05f,
                multSemanas: 1.00f
            ),
            new DatosEstiloVisual(
                id: "hd_2d_diorama_moderno",
                nombre: "HD-2D / Diorama Moderno",
                dimension: TipoDimension.Dimension2_5D,
                desc: "Sprites 2D dentro de escenarios 3D con iluminación avanzada y profundidad de campo (Octopath Traveler).",
                ejemplos: "Octopath Traveler",
                anoDisp: 2005,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.10f,
                multSemanas: 1.10f
            ),

            // =================================================================
            // OPCIÓN C: DIMENSIÓN 3D (5 Estilos: 2000 -> 2001 -> 2003 -> 2006 -> 2018)
            // =================================================================
            new DatosEstiloVisual(
                id: "3d_poligonal_low_poly",
                nombre: "3D Poligonal / Low-Poly",
                dimension: TipoDimension.Dimension3D,
                desc: "Modelado angular clásico con texturas estándar (Halo: Combat Evolved, GTA III, Resident Evil 4 clásico).",
                ejemplos: "Halo: Combat Evolved, GTA III, Resident Evil 4 clásico",
                anoDisp: 2000,
                costoPts: 0,
                desbloqueado: true,
                multCosto: 1.00f,
                multSemanas: 1.00f
            ),
            new DatosEstiloVisual(
                id: "3d_anime_cel_shading",
                nombre: "3D Anime / Cel-Shading",
                dimension: TipoDimension.Dimension3D,
                desc: "Personajes estilo anime con sombreado plano y colores vibrantes (Dragon Quest, Genshin Impact, Zenless Zone Zero).",
                ejemplos: "Dragon Quest, Genshin Impact, Zenless Zone Zero",
                anoDisp: 2001,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.15f,
                multSemanas: 1.10f
            ),
            new DatosEstiloVisual(
                id: "3d_semi_realista_estilizado",
                nombre: "3D Semi-Realista / Estilizado",
                dimension: TipoDimension.Dimension3D,
                desc: "Acabado detallado en materiales e iluminación pero con diseño artístico estilizado (Final Fantasy VII Remake, Monster Hunter).",
                ejemplos: "Final Fantasy VII Remake, Monster Hunter",
                anoDisp: 2003,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.30f,
                multSemanas: 1.20f
            ),
            new DatosEstiloVisual(
                id: "3d_realista_hd",
                nombre: "3D Realista HD",
                dimension: TipoDimension.Dimension3D,
                desc: "Físicas avanzadas, shaders complejos e iluminación dinámica (GTA IV, GTA V, Left 4 Dead, The Last of Us).",
                ejemplos: "GTA IV, GTA V, Left 4 Dead, The Last of Us",
                anoDisp: 2006,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.55f,
                multSemanas: 1.35f
            ),
            new DatosEstiloVisual(
                id: "3d_fotorrealista_next_gen",
                nombre: "3D Fotorrealista Next-Gen",
                dimension: TipoDimension.Dimension3D,
                desc: "Detalle cinematográfico extremo, captura facial y trazado de rayos (Red Dead Redemption 2, Cyberpunk 2077, Alan Wake 2).",
                ejemplos: "Red Dead Redemption 2, Cyberpunk 2077, Alan Wake 2",
                anoDisp: 2018,
                costoPts: 0,
                desbloqueado: false,
                multCosto: 1.90f,
                multSemanas: 1.60f
            )
        };

        [Header("Referencia de Calendario")]
        [SerializeField] private TimeControlManager timeControlManager;

        private TipoDimension _dimensionActualSeleccionada = TipoDimension.Dimension2D;
        private DatosDimension _datosDimensionActual;
        private DatosEstiloVisual _estiloVisualActualSeleccionado;
        private readonly List<DatosEstiloVisual> _estilosDeDimensionActual = new List<DatosEstiloVisual>(8);

        public DatosDimension[] CatalogoDimensiones => catalogoDimensiones;
        public DatosEstiloVisual[] CatalogoEstilosVisuales => catalogoEstilosVisuales;

        public TipoDimension DimensionActualSeleccionada => _dimensionActualSeleccionada;
        public DatosDimension DatosDimensionActual => _datosDimensionActual;
        public DatosEstiloVisual EstiloVisualActualSeleccionado => _estiloVisualActualSeleccionado;
        public IReadOnlyList<DatosEstiloVisual> EstilosDeDimensionActual => _estilosDeDimensionActual;

        public int AnoActualJuego => timeControlManager != null ? timeControlManager.CurrentYear : 2000;

        public event Action<DatosDimension, IReadOnlyList<DatosEstiloVisual>> OnDimensionCambiada;
        public event Action<DatosEstiloVisual> OnEstiloVisualCambiado;
        public event Action<DatosDimension, DatosEstiloVisual> OnDimensionYEstiloConfirmados;

        private void Awake()
        {
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }

            SincronizarDesbloqueosPorAno(AnoActualJuego);
            SeleccionarDimension(TipoDimension.Dimension2D);
        }

        /// <summary>
        /// Actualiza el estado de desbloqueo de cada estilo visual según el año actual de la partida.
        /// </summary>
        public bool SincronizarDesbloqueosPorAno(int anoActual)
        {
            if (catalogoEstilosVisuales == null)
            {
                return false;
            }

            bool huboCambios = false;
            for (int i = 0; i < catalogoEstilosVisuales.Length; i++)
            {
                DatosEstiloVisual estilo = catalogoEstilosVisuales[i];
                if (estilo == null)
                {
                    continue;
                }

                bool disponibleAhora = anoActual >= estilo.anoDisponible;
                if (estilo.desbloqueadoPorDefecto != disponibleAhora)
                {
                    estilo.desbloqueadoPorDefecto = disponibleAhora;
                    huboCambios = true;
                }
            }

            return huboCambios;
        }

        /// <summary>
        /// Cambia la dimensión activa (2D, 2.5D o 3D), ordena sus estilos visuales de más antiguo a más actual
        /// y selecciona por defecto el primer estilo disponible en el año actual.
        /// </summary>
        public void SeleccionarDimension(TipoDimension nuevaDimension)
        {
            SincronizarDesbloqueosPorAno(AnoActualJuego);

            _dimensionActualSeleccionada = nuevaDimension;
            _datosDimensionActual = ObtenerDatosDimension(nuevaDimension);

            ActualizarListaEstilosDeDimension(nuevaDimension);

            DatosEstiloVisual estiloPorDefecto = null;
            for (int i = 0; i < _estilosDeDimensionActual.Count; i++)
            {
                DatosEstiloVisual candidato = _estilosDeDimensionActual[i];
                if (candidato != null && EstaDisponiblePorEpoca(candidato, AnoActualJuego))
                {
                    estiloPorDefecto = candidato;
                    break;
                }
            }

            if (estiloPorDefecto == null && _estilosDeDimensionActual.Count > 0)
            {
                estiloPorDefecto = _estilosDeDimensionActual[0];
            }

            _estiloVisualActualSeleccionado = estiloPorDefecto;

            OnDimensionCambiada?.Invoke(_datosDimensionActual, _estilosDeDimensionActual);
            if (_estiloVisualActualSeleccionado != null)
            {
                OnEstiloVisualCambiado?.Invoke(_estiloVisualActualSeleccionado);
            }
        }

        /// <summary>
        /// Selecciona una dimensión a partir de su índice (0 = 2D, 1 = 2.5D, 2 = 3D).
        /// </summary>
        public void SeleccionarDimensionPorIndice(int indiceDimension)
        {
            if (indiceDimension < 0 || indiceDimension > 2)
            {
                return;
            }

            SeleccionarDimension((TipoDimension)indiceDimension);
        }

        /// <summary>
        /// Selecciona un estilo visual por su ID en minúsculas.
        /// </summary>
        public bool SeleccionarEstiloVisual(string idEstilo)
        {
            DatosEstiloVisual estilo = ObtenerEstiloPorId(idEstilo);
            if (estilo == null)
            {
                return false;
            }

            if (estilo.dimensionPadre != _dimensionActualSeleccionada)
            {
                _dimensionActualSeleccionada = estilo.dimensionPadre;
                _datosDimensionActual = ObtenerDatosDimension(_dimensionActualSeleccionada);
                ActualizarListaEstilosDeDimension(_dimensionActualSeleccionada);
                OnDimensionCambiada?.Invoke(_datosDimensionActual, _estilosDeDimensionActual);
            }

            _estiloVisualActualSeleccionado = estilo;
            OnEstiloVisualCambiado?.Invoke(_estiloVisualActualSeleccionado);
            return true;
        }

        /// <summary>
        /// Selecciona un estilo visual dentro de los estilos desplegados para la dimensión activa.
        /// </summary>
        public bool SeleccionarEstiloDeDimensionActualPorIndice(int indiceEnDimension)
        {
            if (indiceEnDimension < 0 || indiceEnDimension >= _estilosDeDimensionActual.Count)
            {
                return false;
            }

            DatosEstiloVisual estilo = _estilosDeDimensionActual[indiceEnDimension];
            if (estilo == null)
            {
                return false;
            }

            _estiloVisualActualSeleccionado = estilo;
            OnEstiloVisualCambiado?.Invoke(_estiloVisualActualSeleccionado);
            return true;
        }

        public DatosDimension ObtenerDatosDimension(TipoDimension dimension)
        {
            if (catalogoDimensiones == null)
            {
                return null;
            }

            for (int i = 0; i < catalogoDimensiones.Length; i++)
            {
                if (catalogoDimensiones[i] != null && catalogoDimensiones[i].tipoDimension == dimension)
                {
                    return catalogoDimensiones[i];
                }
            }

            return null;
        }

        public List<DatosEstiloVisual> ObtenerEstilosPorDimension(TipoDimension dimension)
        {
            var resultado = new List<DatosEstiloVisual>();
            if (catalogoEstilosVisuales == null)
            {
                return resultado;
            }

            for (int i = 0; i < catalogoEstilosVisuales.Length; i++)
            {
                DatosEstiloVisual estilo = catalogoEstilosVisuales[i];
                if (estilo != null && estilo.dimensionPadre == dimension)
                {
                    resultado.Add(estilo);
                }
            }

            resultado.Sort((a, b) => a.anoDisponible.CompareTo(b.anoDisponible));
            return resultado;
        }

        public DatosEstiloVisual ObtenerEstiloPorId(string idEstilo)
        {
            if (string.IsNullOrWhiteSpace(idEstilo) || catalogoEstilosVisuales == null)
            {
                return null;
            }

            string idNormalizado = idEstilo.Trim().ToLowerInvariant();
            for (int i = 0; i < catalogoEstilosVisuales.Length; i++)
            {
                DatosEstiloVisual estilo = catalogoEstilosVisuales[i];
                if (estilo != null && string.Equals(estilo.idEstilo, idNormalizado, StringComparison.OrdinalIgnoreCase))
                {
                    return estilo;
                }
            }

            return null;
        }

        public bool EstaDisponiblePorEpoca(DatosEstiloVisual estilo, int anoActualJuego)
        {
            return estilo != null && anoActualJuego >= estilo.anoDisponible;
        }

        public bool IntentarDesbloquearEstilo(
            DatosEstiloVisual estilo,
            int anoActualJuego,
            StudioHUDController studioHudController,
            out string mensajeEstado)
        {
            if (estilo == null)
            {
                mensajeEstado = "Estilo visual no válido.";
                return false;
            }

            if (!EstaDisponiblePorEpoca(estilo, anoActualJuego))
            {
                mensajeEstado = $"Requiere tecnología de la Era {estilo.anoDisponible}+ (Año actual: {anoActualJuego}).";
                return false;
            }

            int costoPts = Mathf.Max(0, estilo.costoInvestigacionDesbloqueo);
            if (costoPts > 0 && studioHudController != null)
            {
                if (!studioHudController.TrySpendResearchPoints(costoPts))
                {
                    mensajeEstado = $"Puntos de investigación insuficientes. Requiere {costoPts} PTS.";
                    return false;
                }
            }

            estilo.desbloqueadoPorDefecto = true;
            mensajeEstado = $"¡Estilo visual '{estilo.nombreEstilo}' desbloqueado!";
            return true;
        }

        public float CalcularCostoDesarrolloConDimensionYEstilo(GenerosJuegos.DatosGenero genero)
        {
            if (genero == null)
            {
                return 0f;
            }

            float multDimension = _datosDimensionActual != null ? _datosDimensionActual.multiplicadorCostoDimension : 1.0f;
            float multEstilo = _estiloVisualActualSeleccionado != null ? _estiloVisualActualSeleccionado.multiplicadorCostoDesarrollo : 1.0f;

            return Mathf.Round(genero.costoBaseDesarrollo * multDimension * multEstilo);
        }

        public int CalcularSemanasDesarrolloConDimensionYEstilo(GenerosJuegos.DatosGenero genero)
        {
            if (genero == null)
            {
                return 0;
            }

            float multDimension = _datosDimensionActual != null ? _datosDimensionActual.multiplicadorSemanasDimension : 1.0f;
            float multEstilo = _estiloVisualActualSeleccionado != null ? _estiloVisualActualSeleccionado.multiplicadorSemanasDesarrollo : 1.0f;

            return Mathf.Max(4, Mathf.RoundToInt(genero.semanasBase * multDimension * multEstilo));
        }

        public void ConfirmarDimensionYEstilo()
        {
            if (_datosDimensionActual == null || _estiloVisualActualSeleccionado == null)
            {
                return;
            }

            if (!EstaDisponiblePorEpoca(_estiloVisualActualSeleccionado, AnoActualJuego))
            {
                return;
            }

            OnDimensionYEstiloConfirmados?.Invoke(_datosDimensionActual, _estiloVisualActualSeleccionado);
        }

        private void ActualizarListaEstilosDeDimension(TipoDimension dimension)
        {
            _estilosDeDimensionActual.Clear();
            if (catalogoEstilosVisuales == null)
            {
                return;
            }

            for (int i = 0; i < catalogoEstilosVisuales.Length; i++)
            {
                DatosEstiloVisual estilo = catalogoEstilosVisuales[i];
                if (estilo != null && estilo.dimensionPadre == dimension)
                {
                    _estilosDeDimensionActual.Add(estilo);
                }
            }

            _estilosDeDimensionActual.Sort((a, b) => a.anoDisponible.CompareTo(b.anoDisponible));
        }
    }
}
