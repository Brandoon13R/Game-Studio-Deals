using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    /// Controla la lógica y la interfaz de selección de Dimensión (2D, 2.5D y 3D en la parte superior)
    /// y sus Estilos Visuales en mosaicos cuadrados centrados de izquierda a derecha
    /// (del más antiguo al más actual), que se desbloquean automáticamente conforme avanzan los años.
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

        [Serializable]
        public class BotonDimensionSuperiorUI
        {
            public GameObject rootObject;
            public Button botonDimension;
            public Image fondoImage;
            public Outline bordeOutline;
            public Image franjaSuperiorImage;
            public TextMeshProUGUI tituloText;
            public TextMeshProUGUI subtituloText;
        }

        [Serializable]
        public class MosaicoEstiloCuadradoUI
        {
            public GameObject rootObject;
            public Button botonMosaico;
            public Image fondoImage;
            public Outline bordeOutline;
            public Image franjaSuperiorImage;
            public TextMeshProUGUI epocaText;
            public TextMeshProUGUI nombreText;
            public TextMeshProUGUI descripcionText;
            public Image estadoBadgeFondo;
            public TextMeshProUGUI estadoBadgeText;
        }

        [Header("Contenedor Principal de la Interfaz de Dimensión y Estilo Visual")]
        [SerializeField] private GameObject panelDimensionRoot;
        [SerializeField] private CanvasGroup panelDimensionCanvasGroup;

        [Header("Textos de Cabecera y Resumen")]
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI subtituloPantallaText;
        [SerializeField] private TextMeshProUGUI seleccionActualResumenText;
        [SerializeField] private TextMeshProUGUI detalleMultiplicadoresText;
        [SerializeField] private TextMeshProUGUI infoPieIzquierdoText;

        [Header("Selector Superior de 3 Dimensiones (2D, 2.5D, 3D)")]
        [SerializeField] private BotonDimensionSuperiorUI[] botonesDimensionesUI = Array.Empty<BotonDimensionSuperiorUI>();

        [Header("Mosaicos Cuadrados Centrales (Izquierda a Derecha: Más Antiguo -> Más Actual)")]
        [SerializeField] private MosaicoEstiloCuadradoUI[] mosaicosEstilosUI = Array.Empty<MosaicoEstiloCuadradoUI>();

        [Header("Botones Inferiores Derecha (Atrás y Siguiente)")]
        [SerializeField] private Button botonVolverAGeneros;     // Botón "Atrás" -> vuelve a Géneros
        [SerializeField] private Button botonConfirmarEstilo;    // Botón "Siguiente"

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

        [Header("Catálogo de 11 Estilos Visuales (Ordenados del más antiguo al más actual por dimensión)")]
        [SerializeField] private DatosEstiloVisual[] catalogoEstilosVisuales = new DatosEstiloVisual[]
        {
            // =================================================================
            // OPCIÓN A: DIMENSIÓN 2D (3 Estilos de izquierda a derecha: 2000 -> 2001 -> 2003)
            // =================================================================

            // Estilo 2D - 1: Pixel Art (Era 2000+)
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

            // Estilo 2D - 2: 2D Minimalista / Geométrico (Era 2001+)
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

            // Estilo 2D - 3: Ilustración 2D / Pintado a Mano (Era 2003+)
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
            // OPCIÓN B: DIMENSIÓN 2.5D (3 Estilos de izquierda a derecha: 2000 -> 2002 -> 2005)
            // =================================================================

            // Estilo 2.5D - 1: Isométrico Clásico / Prerrenderizado (Era 2000+)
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

            // Estilo 2.5D - 2: Modelos 3D en Plano 2D (Era 2002+)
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

            // Estilo 2.5D - 3: HD-2D / Diorama Moderno (Era 2005+)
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
            // OPCIÓN C: DIMENSIÓN 3D (5 Estilos de izquierda a derecha: 2000 -> 2001 -> 2003 -> 2006 -> 2018)
            // =================================================================

            // Estilo 3D - 1: 3D Poligonal / Low-Poly (Era 2000+)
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

            // Estilo 3D - 2: 3D Anime / Cel-Shading (Era 2001+)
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

            // Estilo 3D - 3: 3D Semi-Realista / Estilizado (Era 2003+)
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

            // Estilo 3D - 4: 3D Realista HD (Era 2006+)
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

            // Estilo 3D - 5: 3D Fotorrealista Next-Gen (Era 2018+)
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

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;

        private TipoDimension _dimensionActualSeleccionada = TipoDimension.Dimension2D;
        private DatosDimension _datosDimensionActual;
        private DatosEstiloVisual _estiloVisualActualSeleccionado;
        private readonly List<DatosEstiloVisual> _estilosDeDimensionActual = new List<DatosEstiloVisual>(8);

        public bool TienePanelAsignado => panelDimensionRoot != null;
        public bool EstaAbierto => panelDimensionRoot != null && panelDimensionRoot.activeSelf;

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
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }

            if (gameHudController == null)
            {
                gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>();
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }

            SincronizarDesbloqueosPorAno(AnoActualJuego);
            ConfigurarBotonesUI();
            SeleccionarDimension(TipoDimension.Dimension2D);
        }

        private void OnEnable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged += HandleDateChanged;
            }

            SincronizarDesbloqueosPorAno(AnoActualJuego);
            RefrescarInterfazCompleta();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefrescarInterfazCompleta();
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (SincronizarDesbloqueosPorAno(year) && EstaAbierto)
            {
                RefrescarInterfazCompleta();
            }
        }

        private void ConfigurarBotonesUI()
        {
            if (botonesDimensionesUI != null)
            {
                for (int i = 0; i < botonesDimensionesUI.Length; i++)
                {
                    int index = i;
                    BotonDimensionSuperiorUI btnUI = botonesDimensionesUI[i];
                    if (btnUI != null && btnUI.botonDimension != null)
                    {
                        btnUI.botonDimension.onClick.RemoveAllListeners();
                        btnUI.botonDimension.onClick.AddListener(() => SeleccionarDimensionPorIndice(index));
                    }
                }
            }

            if (mosaicosEstilosUI != null)
            {
                for (int i = 0; i < mosaicosEstilosUI.Length; i++)
                {
                    int index = i;
                    MosaicoEstiloCuadradoUI tileUI = mosaicosEstilosUI[i];
                    if (tileUI != null && tileUI.botonMosaico != null)
                    {
                        tileUI.botonMosaico.onClick.RemoveAllListeners();
                        tileUI.botonMosaico.onClick.AddListener(() => OnMosaicoEstiloClicked(index));
                    }
                }
            }

            if (botonVolverAGeneros != null)
            {
                botonVolverAGeneros.onClick.RemoveAllListeners();
                botonVolverAGeneros.onClick.AddListener(VolverASelectorGeneros);
            }

            if (botonConfirmarEstilo != null)
            {
                botonConfirmarEstilo.onClick.RemoveAllListeners();
                botonConfirmarEstilo.onClick.AddListener(ConfirmarDimensionYEstilo);
            }
        }

        /// <summary>
        /// Abre la interfaz de selección de Dimensión y Estilo Visual.
        /// </summary>
        public void AbrirSelectorDimensionYEstilo()
        {
            SincronizarDesbloqueosPorAno(AnoActualJuego);

            if (panelDimensionRoot != null)
            {
                panelDimensionRoot.SetActive(true);
            }

            if (panelDimensionCanvasGroup != null)
            {
                panelDimensionCanvasGroup.alpha = 1f;
                panelDimensionCanvasGroup.interactable = true;
                panelDimensionCanvasGroup.blocksRaycasts = true;
            }

            if (_datosDimensionActual == null)
            {
                SeleccionarDimension(TipoDimension.Dimension2D);
            }
            else
            {
                RefrescarInterfazCompleta();
            }

            Debug.Log("[DimensionEstiloVisual] Abriendo interfaz de Dimensión (2D, 2.5D, 3D) y Estilos Visuales.");
        }

        /// <summary>
        /// Cierra la interfaz de selección de Dimensión y Estilo Visual.
        /// </summary>
        public void CerrarSelectorDimensionYEstilo()
        {
            if (panelDimensionCanvasGroup != null)
            {
                panelDimensionCanvasGroup.alpha = 0f;
                panelDimensionCanvasGroup.interactable = false;
                panelDimensionCanvasGroup.blocksRaycasts = false;
            }

            if (panelDimensionRoot != null)
            {
                panelDimensionRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Botón "Atrás": cierra la interfaz de Dimensión y Estilo Visual y devuelve al jugador a la interfaz de Géneros.
        /// </summary>
        public void VolverASelectorGeneros()
        {
            CerrarSelectorDimensionYEstilo();

            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }

            if (generosJuegos != null)
            {
                generosJuegos.AbrirSelectorGeneros();
            }
        }

        /// <summary>
        /// Desbloquea automáticamente los estilos visuales cuyo año histórico (anoDisponible)
        /// sea menor o igual al año actual del calendario del juego.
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
        /// Cambia la dimensión activa (2D, 2.5D o 3D), actualiza la lista desplegada de estilos visuales
        /// ordenados de izquierda a derecha (del más antiguo al más actual) y selecciona el primer estilo disponible.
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

            RefrescarInterfazCompleta();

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

        private void OnMosaicoEstiloClicked(int indiceEnDimension)
        {
            if (indiceEnDimension < 0 || indiceEnDimension >= _estilosDeDimensionActual.Count)
            {
                return;
            }

            DatosEstiloVisual estilo = _estilosDeDimensionActual[indiceEnDimension];
            if (estilo == null)
            {
                return;
            }

            int anoActual = AnoActualJuego;
            if (!EstaDisponiblePorEpoca(estilo, anoActual))
            {
                if (detalleMultiplicadoresText != null)
                {
                    detalleMultiplicadoresText.text =
                        $"Bloqueado por época: '{estilo.nombreEstilo}' se desbloqueará en el año {estilo.anoDisponible} (Año actual: {anoActual}).";
                }
                return;
            }

            _estiloVisualActualSeleccionado = estilo;
            RefrescarInterfazCompleta();
            OnEstiloVisualCambiado?.Invoke(_estiloVisualActualSeleccionado);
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
            RefrescarInterfazCompleta();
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
            RefrescarInterfazCompleta();
            OnEstiloVisualCambiado?.Invoke(_estiloVisualActualSeleccionado);
            return true;
        }

        /// <summary>
        /// Actualiza visualmente los 3 botones superiores de Dimensión, los mosaicos cuadrados centrales
        /// (3 para 2D/2.5D o 5 para 3D) y los textos de cabecera/pie respetando el tema activo 60-30-10.
        /// </summary>
        public void RefrescarInterfazCompleta()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;

            bool esTemaCrema = theme != null &&
                ((0.2126f * theme.secondary30Panel.r) + (0.7152f * theme.secondary30Panel.g) + (0.0722f * theme.secondary30Panel.b)) > 0.5f;

            Color accent10 = theme != null ? theme.tertiary10Accent : new Color32(245, 158, 11, 255);
            Color accentHover = theme != null ? theme.tertiary10Hover : new Color32(251, 191, 36, 255);
            Color accentPressed = theme != null ? theme.tertiary10Pressed : new Color32(217, 119, 6, 255);
            Color accentBorder = theme != null ? theme.tertiary10Accent : new Color32(245, 158, 11, 220);
            Color textOnAccent = theme != null ? theme.textOnTertiary10Primary : new Color32(13, 19, 33, 255);

            Color tileNormalBg = esTemaCrema
                ? new Color32(233, 214, 193, 255)
                : new Color32(29, 45, 68, 255);
            Color tileSelectedBg = esTemaCrema
                ? new Color32(250, 238, 224, 255)
                : new Color32(41, 63, 94, 255);
            Color tileLockedBg = esTemaCrema
                ? new Color32(212, 192, 170, 225)
                : new Color32(18, 28, 44, 235);

            Color tileHoverBg = theme != null ? theme.secondary30Hover : new Color32(50, 76, 112, 255);
            Color tilePressedBg = theme != null ? theme.secondary30Pressed : new Color32(13, 19, 33, 255);
            Color tileSubtleBorder = theme != null ? theme.secondary30Border : new Color32(71, 98, 138, 180);

            Color primaryTextCol = theme != null ? theme.textOnSecondary30Primary : new Color32(248, 250, 252, 255);
            Color secondaryTextCol = theme != null ? theme.textOnSecondary30Muted : new Color32(203, 213, 225, 255);
            Color mutedTextCol = new Color(secondaryTextCol.r, secondaryTextCol.g, secondaryTextCol.b, 0.72f);

            Color badgeUnlockedBg = esTemaCrema
                ? new Color32(38, 23, 16, 235)
                : new Color32(13, 19, 33, 235);

            // 1. Actualizar los 3 botones superiores de Dimensión (2D, 2.5D, 3D)
            if (botonesDimensionesUI != null)
            {
                for (int i = 0; i < botonesDimensionesUI.Length; i++)
                {
                    BotonDimensionSuperiorUI btnUI = botonesDimensionesUI[i];
                    if (btnUI == null)
                    {
                        continue;
                    }

                    TipoDimension tipo = (TipoDimension)i;
                    DatosDimension datosDim = ObtenerDatosDimension(tipo);
                    bool esActiva = tipo == _dimensionActualSeleccionada;

                    if (btnUI.tituloText != null && datosDim != null)
                    {
                        btnUI.tituloText.text = datosDim.nombreDimension.ToUpperInvariant();
                        btnUI.tituloText.color = esActiva ? textOnAccent : primaryTextCol;
                    }

                    if (btnUI.subtituloText != null && datosDim != null)
                    {
                        btnUI.subtituloText.text = datosDim.subtituloDimension;
                        btnUI.subtituloText.color = esActiva
                            ? new Color(textOnAccent.r, textOnAccent.g, textOnAccent.b, 0.88f)
                            : secondaryTextCol;
                    }

                    if (btnUI.fondoImage != null)
                    {
                        btnUI.fondoImage.color = Color.white;
                    }

                    if (btnUI.botonDimension != null)
                    {
                        ColorBlock cb = btnUI.botonDimension.colors;
                        cb.normalColor = esActiva ? accent10 : tileNormalBg;
                        cb.highlightedColor = esActiva ? accentHover : tileHoverBg;
                        cb.pressedColor = esActiva ? accentPressed : tilePressedBg;
                        cb.selectedColor = esActiva ? accent10 : tileNormalBg;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        btnUI.botonDimension.colors = cb;
                    }

                    if (btnUI.bordeOutline != null)
                    {
                        btnUI.bordeOutline.effectColor = esActiva ? accentBorder : tileSubtleBorder;
                        btnUI.bordeOutline.effectDistance = esActiva ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
                    }

                    if (btnUI.franjaSuperiorImage != null)
                    {
                        btnUI.franjaSuperiorImage.color = esActiva ? textOnAccent : accent10;
                    }
                }
            }

            // 2. Actualizar los Mosaicos Cuadrados Centrales (de izquierda a derecha, del más antiguo al más actual)
            int anoActual = AnoActualJuego;
            if (mosaicosEstilosUI != null)
            {
                for (int i = 0; i < mosaicosEstilosUI.Length; i++)
                {
                    MosaicoEstiloCuadradoUI tile = mosaicosEstilosUI[i];
                    if (tile == null || tile.rootObject == null)
                    {
                        continue;
                    }

                    if (i >= _estilosDeDimensionActual.Count)
                    {
                        tile.rootObject.SetActive(false);
                        continue;
                    }

                    tile.rootObject.SetActive(true);
                    DatosEstiloVisual estilo = _estilosDeDimensionActual[i];
                    bool disponiblePorAno = EstaDisponiblePorEpoca(estilo, anoActual);
                    bool esSeleccionado = _estiloVisualActualSeleccionado != null &&
                        string.Equals(_estiloVisualActualSeleccionado.idEstilo, estilo.idEstilo, StringComparison.OrdinalIgnoreCase);

                    if (tile.epocaText != null)
                    {
                        tile.epocaText.text = $"ERA {estilo.anoDisponible}+";
                        tile.epocaText.color = esSeleccionado
                            ? accent10
                            : (disponiblePorAno ? secondaryTextCol : mutedTextCol);
                    }

                    if (tile.nombreText != null)
                    {
                        tile.nombreText.text = estilo.nombreEstilo;
                        tile.nombreText.color = disponiblePorAno ? primaryTextCol : mutedTextCol;
                    }

                    if (tile.descripcionText != null)
                    {
                        tile.descripcionText.text = estilo.descripcion;
                        tile.descripcionText.color = disponiblePorAno ? secondaryTextCol : mutedTextCol;
                    }

                    if (tile.fondoImage != null)
                    {
                        tile.fondoImage.color = Color.white;
                    }

                    if (tile.botonMosaico != null)
                    {
                        Color baseBg = esSeleccionado
                            ? tileSelectedBg
                            : (disponiblePorAno ? tileNormalBg : tileLockedBg);

                        ColorBlock cb = tile.botonMosaico.colors;
                        cb.normalColor = baseBg;
                        cb.highlightedColor = disponiblePorAno ? tileHoverBg : tileLockedBg;
                        cb.pressedColor = disponiblePorAno ? tilePressedBg : tileLockedBg;
                        cb.selectedColor = baseBg;
                        cb.disabledColor = tileLockedBg;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        tile.botonMosaico.colors = cb;
                    }

                    if (tile.bordeOutline != null)
                    {
                        tile.bordeOutline.effectColor = esSeleccionado ? accentBorder : tileSubtleBorder;
                        tile.bordeOutline.effectDistance = esSeleccionado ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
                    }

                    if (tile.franjaSuperiorImage != null)
                    {
                        tile.franjaSuperiorImage.color = esSeleccionado
                            ? accent10
                            : (disponiblePorAno
                                ? new Color(accent10.r, accent10.g, accent10.b, 0.55f)
                                : tileSubtleBorder);
                    }

                    if (tile.estadoBadgeFondo != null)
                    {
                        tile.estadoBadgeFondo.color = esSeleccionado ? accent10 : badgeUnlockedBg;
                    }

                    if (tile.estadoBadgeText != null)
                    {
                        if (esSeleccionado)
                        {
                            tile.estadoBadgeText.text = $"SELECCIONADO • {estilo.multiplicadorCostoDesarrollo:0.00}x";
                            tile.estadoBadgeText.color = textOnAccent;
                        }
                        else if (disponiblePorAno)
                        {
                            tile.estadoBadgeText.text = $"DISPONIBLE • COSTO {estilo.multiplicadorCostoDesarrollo:0.00}x";
                            tile.estadoBadgeText.color = accent10;
                        }
                        else
                        {
                            tile.estadoBadgeText.text = $"BLOQUEADO • AÑO {estilo.anoDisponible}";
                            tile.estadoBadgeText.color = secondaryTextCol;
                        }
                    }
                }
            }

            // 3. Actualizar textos de resumen superior e inferior
            if (seleccionActualResumenText != null)
            {
                string dimNombre = _datosDimensionActual != null ? _datosDimensionActual.nombreDimension : "Dimensión 2D";
                string estNombre = _estiloVisualActualSeleccionado != null ? _estiloVisualActualSeleccionado.nombreEstilo : "Ninguno";
                seleccionActualResumenText.text = $"{dimNombre}  •  Estilo: {estNombre}";
            }

            if (detalleMultiplicadoresText != null && _estiloVisualActualSeleccionado != null && _datosDimensionActual != null)
            {
                float multCostoTotal = _datosDimensionActual.multiplicadorCostoDimension * _estiloVisualActualSeleccionado.multiplicadorCostoDesarrollo;
                float multSemanasTotal = _datosDimensionActual.multiplicadorSemanasDimension * _estiloVisualActualSeleccionado.multiplicadorSemanasDesarrollo;

                if (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                {
                    float costoFinal = CalcularCostoDesarrolloConDimensionYEstilo(generosJuegos.GeneroActualSeleccionado);
                    int semanasFinal = CalcularSemanasDesarrolloConDimensionYEstilo(generosJuegos.GeneroActualSeleccionado);
                    detalleMultiplicadoresText.text =
                        $"Costo Estimado: ${costoFinal:N0} MXN ({multCostoTotal:0.00}x)   •   Tiempo Estimado: {semanasFinal} semanas ({multSemanasTotal:0.00}x)   •   Año Actual: {anoActual}";
                }
                else
                {
                    detalleMultiplicadoresText.text =
                        $"Modificador Costo: {multCostoTotal:0.00}x   •   Modificador Tiempo: {multSemanasTotal:0.00}x   •   Año Actual: {anoActual}";
                }
            }

            if (infoPieIzquierdoText != null)
            {
                int desbloqueados = 0;
                for (int i = 0; i < _estilosDeDimensionActual.Count; i++)
                {
                    if (EstaDisponiblePorEpoca(_estilosDeDimensionActual[i], anoActual))
                    {
                        desbloqueados++;
                    }
                }

                string dimCorta = _dimensionActualSeleccionada switch
                {
                    TipoDimension.Dimension2D => "2D",
                    TipoDimension.Dimension2_5D => "2.5D",
                    TipoDimension.Dimension3D => "3D",
                    _ => "2D"
                };

                infoPieIzquierdoText.text =
                    $"ESTILOS {dimCorta}: {desbloqueados}/{_estilosDeDimensionActual.Count} DISPONIBLES EN {anoActual}  (ORDENADOS DE MÁS ANTIGUO A MÁS ACTUAL)";
            }

            if (botonConfirmarEstilo != null)
            {
                botonConfirmarEstilo.interactable = _estiloVisualActualSeleccionado != null &&
                    EstaDisponiblePorEpoca(_estiloVisualActualSeleccionado, anoActual);
            }
        }

        /// <summary>
        /// Devuelve los datos de configuración de una dimensión (2D, 2.5D o 3D).
        /// </summary>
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

        /// <summary>
        /// Devuelve todos los estilos visuales que pertenecen a una dimensión específica,
        /// ordenados cronológicamente de izquierda a derecha (del más antiguo al más actual).
        /// </summary>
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

        /// <summary>
        /// Busca un estilo visual en el catálogo por su ID en minúsculas.
        /// </summary>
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

        /// <summary>
        /// Verifica si un estilo visual ya alcanzó su año histórico de disponibilidad.
        /// </summary>
        public bool EstaDisponiblePorEpoca(DatosEstiloVisual estilo, int anoActualJuego)
        {
            if (estilo == null)
            {
                return false;
            }

            return anoActualJuego >= estilo.anoDisponible;
        }

        /// <summary>
        /// Intenta desbloquear un estilo visual verificando que se haya alcanzado su época (año disponible)
        /// y descontando sus puntos de investigación si corresponde.
        /// </summary>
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

        /// <summary>
        /// Calcula el costo total estimado de desarrollo combinando el costo base del género
        /// con los multiplicadores de la dimensión y del estilo visual elegidos.
        /// </summary>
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

        /// <summary>
        /// Calcula las semanas estimadas de desarrollo combinando las semanas base del género
        /// con los multiplicadores de la dimensión y del estilo visual elegidos.
        /// </summary>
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

        /// <summary>
        /// Botón "Siguiente": confirma la selección actual de Dimensión y Estilo Visual.
        /// </summary>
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
            Debug.Log($"[DimensionEstiloVisual] Confirmado: {_datosDimensionActual.nombreDimension} -> {_estiloVisualActualSeleccionado.nombreEstilo}.");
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

            // Ordenar estrictamente de izquierda a derecha: del más antiguo al más actual
            _estilosDeDimensionActual.Sort((a, b) => a.anoDisponible.CompareTo(b.anoDisponible));
        }
    }
}
