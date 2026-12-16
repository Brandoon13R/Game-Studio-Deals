using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla el catálogo y la interfaz de selección de Géneros de Videojuegos (25 géneros)
    /// en formato de mosaico 4x3 (12 por pestaña) con flechas de paginación inferiores:
    /// - Botón "Atrás": regresa a la interfaz de Temáticas (TematicasJuegosPanel).
    /// - Botón "Siguiente": por el momento no realiza ninguna acción de cambio de pantalla.
    /// - Soporta dinámicamente ambos temas 60-30-10 del juego.
    /// </summary>
    public class GenerosJuegos : MonoBehaviour
    {
        public const int ColumnasPorFila = 4;
        public const int FilasPorColumna = 3;
        public const int MosaicosPorPagina = ColumnasPorFila * FilasPorColumna; // 12 mosaicos por pestaña
        public const int CantidadGenerosInicialesAleatorios = 10;
        public const int CostoDesbloqueoGeneroPorDefectoPTS = 10;
        public const string MarcadorSetCompletoGeneros = "generos_set_completo";

        /// <summary>
        /// Estructura de datos para cada género de videojuego.
        /// </summary>
        [Serializable]
        public class DatosGenero
        {
            public string idGenero;
            public string nombreGenero;
            [TextArea(2, 3)]
            public string descripcion;

            [Header("Auge Histórico y Sistema de Pionero")]
            public int anoAugeHistorico;
            public bool fuePioneroJugador;
            public string estudioPionero;
            public string directorPionero;

            [Header("Costos y Tiempos Base de Desarrollo")]
            public float costoBaseDesarrollo;
            public int semanasBase;

            [Header("Desbloqueo con Puntos de Investigación")]
            public int costoInvestigacionDesbloqueo = CostoDesbloqueoGeneroPorDefectoPTS;
            public bool desbloqueadoPorDefecto = true;

            public DatosGenero() { }

            public DatosGenero(
                string id,
                string nombre,
                string desc,
                int anoAuge,
                bool pioneroJugador,
                string estudioRivalPorDefecto,
                string directorRivalPorDefecto,
                float costoBase,
                int semanas)
            {
                idGenero = id;
                nombreGenero = nombre;
                descripcion = desc;
                anoAugeHistorico = anoAuge;
                fuePioneroJugador = pioneroJugador;
                estudioPionero = estudioRivalPorDefecto;
                directorPionero = directorRivalPorDefecto;
                costoBaseDesarrollo = costoBase;
                semanasBase = semanas;
            }
        }

        [Serializable]
        public class MosaicoGeneroUI
        {
            public GameObject rootObject;
            public Button botonMosaico;
            public Image fondoImage;
            public Outline bordeOutline;
            public Image franjaLateralImage;
            public TextMeshProUGUI nombreText;
            public TextMeshProUGUI descripcionText;
            public Image estadoBadgeFondo;
            public TextMeshProUGUI estadoCostoSemanasText;
        }

        [Header("Contenedor Principal de la Interfaz de Géneros")]
        [SerializeField] private GameObject panelGenerosRoot;
        [SerializeField] private CanvasGroup panelGenerosCanvasGroup;

        [Header("Textos de Cabecera y Estado")]
        [SerializeField] private RectTransform contenedorGenerosParent;
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI subtituloPantallaText;
        [SerializeField] private TextMeshProUGUI generoSeleccionadoText;
        [SerializeField] private TextMeshProUGUI descripcionGeneroText;
        [SerializeField] private TextMeshProUGUI costoYSemanasGeneroText;

        [Header("Mosaicos 4x3 (12 Tarjetas por Pestaña)")]
        [SerializeField] private MosaicoGeneroUI[] mosaicosUI = Array.Empty<MosaicoGeneroUI>();

        [Header("Paginación / Pestañas con Flechas Inferiores")]
        [SerializeField] private Button botonFlechaAnterior;
        [SerializeField] private Button botonFlechaSiguiente;
        [SerializeField] private TextMeshProUGUI indicadorPestanaText;
        [SerializeField] private Button[] botonesPestanas = Array.Empty<Button>();
        [SerializeField] private Image[] fondosPestanas = Array.Empty<Image>();
        [SerializeField] private TextMeshProUGUI[] textosPestanas = Array.Empty<TextMeshProUGUI>();

        [Header("Botones Inferiores Derecha (Atrás y Siguiente)")]
        [SerializeField] private Button botonVolverATematicas;   // Botón "Atrás" -> vuelve a Temáticas
        [SerializeField] private Button botonConfirmarGenero;    // Botón "Siguiente" -> sin acción por el momento
        [SerializeField] private Button botonCerrarGeneros;

        [Header("Catálogo de 25 Géneros de Videojuegos")]
        [SerializeField] private DatosGenero[] catalogoGeneros = new DatosGenero[]
        {
            // =================================================================
            // 1. ACCIÓN Y DISPAROS (1 - 7)
            // =================================================================

            // Género 1
            new DatosGenero(
                id: "fps",
                nombre: "Shooter en Primera Persona (FPS)",
                desc: "Acción táctica y frenética desde la perspectiva del protagonista con armamento variado (auge temprano 2000-2004).",
                anoAuge: 2001,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Vanguard Interactive",
                directorRivalPorDefecto: "Marcus Vance",
                costoBase: 250_000f,
                semanas: 9
            ),

            // Género 2
            new DatosGenero(
                id: "tps",
                nombre: "Shooter en Tercera Persona (TPS)",
                desc: "Combate de disparos con cámara sobre el hombro, movilidad táctica y sistemas de cobertura (auge 2006-2011).",
                anoAuge: 2006,
                pioneroJugador: false,
                estudioRivalPorDefecto: "IronGear Studios",
                directorRivalPorDefecto: "Cliff Mercer",
                costoBase: 280_000f,
                semanas: 10
            ),

            // Género 3
            new DatosGenero(
                id: "accion_aventura",
                nombre: "Acción y Aventura",
                desc: "Combinación clásica y equilibrada de exploración, resolución de acertijos y combate dinámico.",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Crestfall Games",
                directorRivalPorDefecto: "Elena Rostova",
                costoBase: 200_000f,
                semanas: 8
            ),

            // Género 4
            new DatosGenero(
                id: "hack_and_slash",
                nombre: "Hack and Slash",
                desc: "Combate cuerpo a cuerpo frenético, combos aéreos espectaculares y hordas de enemigos.",
                anoAuge: 2001,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Crimson Blade Works",
                directorRivalPorDefecto: "Kenji Takahashi",
                costoBase: 220_000f,
                semanas: 9
            ),

            // Género 5
            new DatosGenero(
                id: "sigilo_infiltracion",
                nombre: "Sigilo / Infiltración",
                desc: "Infiltración silenciosa, uso de las sombras, distracciones y ejecución táctica sin ser detectado.",
                anoAuge: 2002,
                pioneroJugador: false,
                estudioRivalPorDefecto: "ShadowFox Entertainment",
                directorRivalPorDefecto: "Hideo Kuroda",
                costoBase: 200_000f,
                semanas: 9
            ),

            // Género 6
            new DatosGenero(
                id: "battle_royale",
                nombre: "Battle Royale",
                desc: "Cien jugadores luchan por sobrevivir en una zona que se reduce constantemente hasta quedar solo uno (auge histórico en 2017).",
                anoAuge: 2017,
                pioneroJugador: false,
                estudioRivalPorDefecto: "BlueDrop Horizon",
                directorRivalPorDefecto: "Brendan Thorne",
                costoBase: 600_000f,
                semanas: 11
            ),

            // Género 7
            new DatosGenero(
                id: "extraction_shooter",
                nombre: "Extraction Shooter",
                desc: "Incursiones de alto riesgo donde debes recolectar botín valioso y lograr extraer con vida (auge moderno 2022-2026).",
                anoAuge: 2022,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Norvinsk Tactical Labs",
                directorRivalPorDefecto: "Nikita Orlov",
                costoBase: 650_000f,
                semanas: 12
            ),

            // =================================================================
            // 2. ROL (RPG) Y NARRATIVA (8 - 13)
            // =================================================================

            // Género 8
            new DatosGenero(
                id: "arpg",
                nombre: "RPG de Acción (ARPG)",
                desc: "Progresión profunda de personaje, árboles de habilidades y botín combinados con combate en tiempo real (auge 2007-2015).",
                anoAuge: 2007,
                pioneroJugador: false,
                estudioRivalPorDefecto: "NorthStar RPG",
                directorRivalPorDefecto: "Todd Sterling",
                costoBase: 350_000f,
                semanas: 12
            ),

            // Género 9
            new DatosGenero(
                id: "rpg_turnos",
                nombre: "RPG por Turnos",
                desc: "Combates estratégicos por turnos, gestión de grupo de héroes y mundos ricos en historia.",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "AetherSquare Enixia",
                directorRivalPorDefecto: "Hironobu Sakamoto",
                costoBase: 150_000f,
                semanas: 9
            ),

            // Género 10
            new DatosGenero(
                id: "soulslike",
                nombre: "Soulslike (Rol de Acción Desafiante)",
                desc: "Combate metódico de alta dificultad, jefes imponentes y narrativa ambiental fragmentada (pionero antes de 2009-2011).",
                anoAuge: 2009,
                pioneroJugador: false,
                estudioRivalPorDefecto: "FromShadow Software",
                directorRivalPorDefecto: "Hidetaka Mizuno",
                costoBase: 400_000f,
                semanas: 13
            ),

            // Género 11
            new DatosGenero(
                id: "mmorpg",
                nombre: "MMORPG (Rol Multijugador Masivo)",
                desc: "Mundos persistentes en línea con miles de jugadores simultáneos, gremios, mazmorras y economía viva (auge 2004-2009).",
                anoAuge: 2004,
                pioneroJugador: false,
                estudioRivalPorDefecto: "FrostStorm Entertainment",
                directorRivalPorDefecto: "Rob Pardo-Vega",
                costoBase: 1_200_000f,
                semanas: 17
            ),

            // Género 12
            new DatosGenero(
                id: "novela_visual",
                nombre: "Novela Visual (Visual Novel)",
                desc: "Experiencia centrada en la lectura interactiva, ilustración de personajes y rutas ramificadas.",
                anoAuge: 2004,
                pioneroJugador: false,
                estudioRivalPorDefecto: "SakuraLeaf Works",
                directorRivalPorDefecto: "Kotaro Uchida",
                costoBase: 25_000f,
                semanas: 5
            ),

            // Género 13
            new DatosGenero(
                id: "aventura_narrativa",
                nombre: "Aventura Narrativa (Toma de Decisiones)",
                desc: "Historia cinematográfica donde cada diálogo y elección moral altera el destino de los protagonistas (auge 2012-2016).",
                anoAuge: 2012,
                pioneroJugador: false,
                estudioRivalPorDefecto: "ChronicleTale Games",
                directorRivalPorDefecto: "David Cage-Moreau",
                costoBase: 120_000f,
                semanas: 7
            ),

            // =================================================================
            // 3. TERROR Y SUPERVIVENCIA (14 - 15)
            // =================================================================

            // Género 14
            new DatosGenero(
                id: "survival_horror",
                nombre: "Survival Horror",
                desc: "Tensión constante, munición escasa, acertijos claustrofóbicos y atmósfera opresiva (auge temprano 2000-2003).",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "UmbraCap Studios",
                directorRivalPorDefecto: "Shinji Mikawa",
                costoBase: 180_000f,
                semanas: 8
            ),

            // Género 15
            new DatosGenero(
                id: "survival_crafting",
                nombre: "Supervivencia y Fabricación (Survival Crafting)",
                desc: "Recolección de recursos, construcción de refugios y gestión de hambre y clima en entornos hostiles (auge 2011-2015).",
                anoAuge: 2011,
                pioneroJugador: false,
                estudioRivalPorDefecto: "MojangForge Labs",
                directorRivalPorDefecto: "Markus Lindqvist",
                costoBase: 250_000f,
                semanas: 10
            ),

            // =================================================================
            // 4. MUNDO ABIERTO Y ESTRATEGIA (16 - 19)
            // =================================================================

            // Género 16
            new DatosGenero(
                id: "mundo_abierto_sandbox",
                nombre: "Mundo Abierto / Sandbox",
                desc: "Libertad total para explorar mapas gigantescos, misiones emergentes y sistemas vivos interactivos (auge 2001-2005).",
                anoAuge: 2001,
                pioneroJugador: false,
                estudioRivalPorDefecto: "RockNova North",
                directorRivalPorDefecto: "Sam Houser-Cross",
                costoBase: 800_000f,
                semanas: 16
            ),

            // Género 17
            new DatosGenero(
                id: "rts",
                nombre: "Estrategia en Tiempo Real (RTS)",
                desc: "Construcción de bases, recolección de recursos y mando de ejércitos en tiempo real (clásico de PC 2000-2006).",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Westwood Ensemble",
                directorRivalPorDefecto: "Bruce Shelley-Grant",
                costoBase: 200_000f,
                semanas: 9
            ),

            // Género 18
            new DatosGenero(
                id: "estrategia_turnos_tactica",
                nombre: "Estrategia por Turnos / Táctica",
                desc: "Planificación meticulosa en cuadrícula, posicionamiento de escuadrones y gestión de probabilidades.",
                anoAuge: 2002,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Firaxis Tactical",
                directorRivalPorDefecto: "Sidney Solomon",
                costoBase: 150_000f,
                semanas: 9
            ),

            // Género 19
            new DatosGenero(
                id: "moba",
                nombre: "MOBA (Arena de Batalla en Línea)",
                desc: "Combate competitivo 5 contra 5 por carriles con héroes únicos, sinergias y destrucción del núcleo rival (auge 2010-2014).",
                anoAuge: 2010,
                pioneroJugador: false,
                estudioRivalPorDefecto: "RiotPulse Games",
                directorRivalPorDefecto: "Brandon Beck-Feak",
                costoBase: 500_000f,
                semanas: 11
            ),

            // =================================================================
            // 5. SIMULACIÓN, DEPORTES Y ARCADE (20 - 25)
            // =================================================================

            // Género 20
            new DatosGenero(
                id: "deportes_directo",
                nombre: "Deportes (Jugabilidad Directa)",
                desc: "Control directo en la cancha o estadio, físicas de balón realistas y torneos competitivos.",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "ApexSports Canada",
                directorRivalPorDefecto: "David Rutter-Cole",
                costoBase: 220_000f,
                semanas: 7
            ),

            // Género 21
            new DatosGenero(
                id: "carreras_conduccion",
                nombre: "Carreras / Conducción",
                desc: "Físicas de vehículos a alta velocidad, derrapes, tuneo de motores y circuitos o rutas urbanas.",
                anoAuge: 2001,
                pioneroJugador: false,
                estudioRivalPorDefecto: "Polyphony Velocity",
                directorRivalPorDefecto: "Kazunori Yamauchi-Ren",
                costoBase: 240_000f,
                semanas: 8
            ),

            // Género 22
            new DatosGenero(
                id: "simulacion_gestion_tycoon",
                nombre: "Simulación y Gestión (Tycoon / Manager)",
                desc: "Administración económica profunda, optimización de recursos, finanzas y crecimiento estratégico.",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "MaxisBullfrog Interactive",
                directorRivalPorDefecto: "Chris Sawyer-Wright",
                costoBase: 120_000f,
                semanas: 7
            ),

            // Género 23
            new DatosGenero(
                id: "simulador_vida",
                nombre: "Simulador de Vida (Life Sim)",
                desc: "Rutinas diarias, relaciones sociales, personalización de hogares y desarrollo vocacional (auge 2000-2005).",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "SimHorizon Studio",
                directorRivalPorDefecto: "Will Wright-Bell",
                costoBase: 200_000f,
                semanas: 9
            ),

            // Género 24
            new DatosGenero(
                id: "lucha_combate_1v1",
                nombre: "Lucha / Combate 1v1",
                desc: "Duelos uno contra uno de reflejos precisos, combos, bloqueos y ataques especiales.",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "ArcNamco Fighters",
                directorRivalPorDefecto: "Katsuhiro Harada-Jin",
                costoBase: 180_000f,
                semanas: 7
            ),

            // Género 25
            new DatosGenero(
                id: "plataformas_3d",
                nombre: "Plataformas 3D",
                desc: "Saltos de precisión tridimensionales, niveles coloridos, coleccionables y acrobacias (clásico 2000-2003).",
                anoAuge: 2000,
                pioneroJugador: false,
                estudioRivalPorDefecto: "NaughtyInsomniac Dog",
                directorRivalPorDefecto: "Jason Rubin-Price",
                costoBase: 120_000f,
                semanas: 7
            )
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private DimensionEstiloVisual dimensionEstiloVisual;
        [SerializeField] private InterfazDimensionVisual interfazDimensionVisual;

        private DatosGenero _generoActualSeleccionado;
        private int _indiceGeneroSeleccionado = -1;
        private int _paginaActual = 0;

        public bool TienePanelAsignado => panelGenerosRoot != null;
        public bool EstaAbierto => panelGenerosRoot != null && panelGenerosRoot.activeSelf;
        public DatosGenero GeneroActualSeleccionado => _generoActualSeleccionado;
        public DatosGenero[] CatalogoGeneros => catalogoGeneros;
        public int PaginaActual => _paginaActual;
        public int TotalPaginas => (catalogoGeneros != null && catalogoGeneros.Length > 0)
            ? Mathf.CeilToInt(catalogoGeneros.Length / (float)MosaicosPorPagina)
            : 1;

        /// <summary>
        /// Evento que se dispara cuando el jugador confirma el género elegido.
        /// </summary>
        public event Action<DatosGenero> OnGeneroConfirmado;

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

            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            SincronizarCostosBaseUSD();
            SincronizarSemanasBaseRebalanceadas();
            OrdenarCatalogoDesbloqueadosPrimero();
            ConfigurarBotonesBase();
            CerrarSelectorGeneros();
        }

        /// <summary>
        /// Sincroniza en tiempo de ejecución los costos base en USD de los 25 géneros
        /// para actualizar cualquier instancia previamente serializada en las escenas.
        /// </summary>
        public void SincronizarCostosBaseUSD()
        {
            if (catalogoGeneros == null) return;

            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                DatosGenero g = catalogoGeneros[i];
                if (g == null || string.IsNullOrWhiteSpace(g.idGenero)) continue;

                switch (g.idGenero.Trim().ToLowerInvariant())
                {
                    case "novela_visual": g.costoBaseDesarrollo = 40_000f; break;
                    case "aventura_narrativa": g.costoBaseDesarrollo = 180_000f; break;
                    case "simulacion_gestion_tycoon": g.costoBaseDesarrollo = 180_000f; break;
                    case "plataformas_3d": g.costoBaseDesarrollo = 180_000f; break;
                    case "rpg_turnos": g.costoBaseDesarrollo = 225_000f; break;
                    case "estrategia_turnos_tactica": g.costoBaseDesarrollo = 225_000f; break;
                    case "survival_horror": g.costoBaseDesarrollo = 270_000f; break;
                    case "lucha_combate_1v1": g.costoBaseDesarrollo = 270_000f; break;
                    case "accion_aventura": g.costoBaseDesarrollo = 300_000f; break;
                    case "sigilo_infiltracion": g.costoBaseDesarrollo = 300_000f; break;
                    case "rts": g.costoBaseDesarrollo = 300_000f; break;
                    case "simulador_vida": g.costoBaseDesarrollo = 300_000f; break;
                    case "hack_and_slash": g.costoBaseDesarrollo = 330_000f; break;
                    case "deportes_directo": g.costoBaseDesarrollo = 330_000f; break;
                    case "carreras_conduccion": g.costoBaseDesarrollo = 360_000f; break;
                    case "fps": g.costoBaseDesarrollo = 375_000f; break;
                    case "survival_crafting": g.costoBaseDesarrollo = 375_000f; break;
                    case "tps": g.costoBaseDesarrollo = 420_000f; break;
                    case "arpg": g.costoBaseDesarrollo = 525_000f; break;
                    case "soulslike": g.costoBaseDesarrollo = 600_000f; break;
                    case "moba": g.costoBaseDesarrollo = 750_000f; break;
                    case "battle_royale": g.costoBaseDesarrollo = 900_000f; break;
                    case "extraction_shooter": g.costoBaseDesarrollo = 980_000f; break;
                    case "mundo_abierto_sandbox": g.costoBaseDesarrollo = 1_200_000f; break;
                    case "mmorpg": g.costoBaseDesarrollo = 1_800_000f; break;
                }
            }
        }

        /// <summary>
        /// Sincroniza en tiempo de ejecución las semanas base rebalanceadas por tramos de los 25 géneros
        /// para actualizar cualquier instancia previamente serializada en las escenas sin alterar costos USD.
        /// </summary>
        public void SincronizarSemanasBaseRebalanceadas()
        {
            if (catalogoGeneros == null) return;

            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                DatosGenero g = catalogoGeneros[i];
                if (g == null || string.IsNullOrWhiteSpace(g.idGenero)) continue;

                switch (g.idGenero.Trim().ToLowerInvariant())
                {
                    case "novela_visual": g.semanasBase = 5; break;                 // antes 12
                    case "aventura_narrativa": g.semanasBase = 7; break;            // antes 20
                    case "plataformas_3d": g.semanasBase = 7; break;                // antes 20
                    case "deportes_directo": g.semanasBase = 7; break;              // antes 22
                    case "simulacion_gestion_tycoon": g.semanasBase = 7; break;     // antes 22
                    case "lucha_combate_1v1": g.semanasBase = 7; break;             // antes 22
                    case "accion_aventura": g.semanasBase = 8; break;               // antes 24
                    case "survival_horror": g.semanasBase = 8; break;               // antes 24
                    case "carreras_conduccion": g.semanasBase = 8; break;           // antes 24
                    case "hack_and_slash": g.semanasBase = 9; break;                // antes 26
                    case "sigilo_infiltracion": g.semanasBase = 9; break;           // antes 26
                    case "estrategia_turnos_tactica": g.semanasBase = 9; break;     // antes 26
                    case "fps": g.semanasBase = 9; break;                           // antes 28
                    case "rpg_turnos": g.semanasBase = 9; break;                    // antes 28
                    case "rts": g.semanasBase = 9; break;                           // antes 28
                    case "simulador_vida": g.semanasBase = 9; break;                // antes 28
                    case "tps": g.semanasBase = 10; break;                          // antes 30
                    case "survival_crafting": g.semanasBase = 10; break;            // antes 30
                    case "battle_royale": g.semanasBase = 11; break;                // antes 34
                    case "moba": g.semanasBase = 11; break;                         // antes 34
                    case "extraction_shooter": g.semanasBase = 12; break;           // antes 36
                    case "arpg": g.semanasBase = 12; break;                         // antes 36
                    case "soulslike": g.semanasBase = 13; break;                    // antes 38
                    case "mundo_abierto_sandbox": g.semanasBase = 16; break;        // antes 48
                    case "mmorpg": g.semanasBase = 17; break;                       // antes 52
                }
            }
        }

        private void OnEnable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefrescarMosaicosDePaginaActual();
        }

        private void ConfigurarBotonesBase()
        {
            if (botonVolverATematicas != null)
            {
                botonVolverATematicas.onClick.RemoveAllListeners();
                botonVolverATematicas.onClick.AddListener(VolverASelectorTematicas);
            }

            if (botonCerrarGeneros != null && botonCerrarGeneros != botonVolverATematicas)
            {
                botonCerrarGeneros.onClick.RemoveAllListeners();
                botonCerrarGeneros.onClick.AddListener(VolverASelectorTematicas);
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.onClick.RemoveAllListeners();
                botonConfirmarGenero.onClick.AddListener(ConfirmarGeneroYContinuar);
            }

            if (botonFlechaAnterior != null)
            {
                botonFlechaAnterior.onClick.RemoveAllListeners();
                botonFlechaAnterior.onClick.AddListener(() => CambiarPagina(-1));
            }

            if (botonFlechaSiguiente != null)
            {
                botonFlechaSiguiente.onClick.RemoveAllListeners();
                botonFlechaSiguiente.onClick.AddListener(() => CambiarPagina(1));
            }

            if (botonesPestanas != null)
            {
                for (int i = 0; i < botonesPestanas.Length; i++)
                {
                    int tabIndex = i;
                    if (botonesPestanas[i] != null)
                    {
                        botonesPestanas[i].onClick.RemoveAllListeners();
                        botonesPestanas[i].onClick.AddListener(() => IrAPagina(tabIndex));
                    }
                }
            }

            if (mosaicosUI != null)
            {
                for (int i = 0; i < mosaicosUI.Length; i++)
                {
                    int localIndex = i;
                    MosaicoGeneroUI tile = mosaicosUI[i];
                    if (tile != null && tile.botonMosaico != null)
                    {
                        tile.botonMosaico.onClick.RemoveAllListeners();
                        tile.botonMosaico.onClick.AddListener(() => OnMosaicoClicked(localIndex));
                    }
                }
            }
        }

        /// <summary>
        /// Abre el contenedor de selección de géneros (4x3 mosaicos).
        /// </summary>
        public void AbrirSelectorGeneros()
        {
            if (panelGenerosRoot != null)
            {
                panelGenerosRoot.SetActive(true);
                MenuThemeController.ExpandirModalEscenaAPantallaCompleta(panelGenerosRoot, "GenerosMainCard_Panel", themeController);
            }

            if (panelGenerosCanvasGroup != null)
            {
                panelGenerosCanvasGroup.alpha = 1f;
                panelGenerosCanvasGroup.interactable = true;
                panelGenerosCanvasGroup.blocksRaycasts = true;
            }

            OrdenarCatalogoDesbloqueadosPrimero();

            if ((_generoActualSeleccionado == null || !_generoActualSeleccionado.desbloqueadoPorDefecto) && catalogoGeneros != null && catalogoGeneros.Length > 0)
            {
                _indiceGeneroSeleccionado = -1;
                _generoActualSeleccionado = null;
                for (int i = 0; i < catalogoGeneros.Length; i++)
                {
                    if (catalogoGeneros[i] != null && catalogoGeneros[i].desbloqueadoPorDefecto)
                    {
                        _indiceGeneroSeleccionado = i;
                        _generoActualSeleccionado = catalogoGeneros[i];
                        break;
                    }
                }
            }

            IrAPagina(_paginaActual);
            ActualizarResumenSeleccion();
            Debug.Log("[GenerosJuegos] Abriendo interfaz de selección de género de videojuego (mosaico 4x3).");
        }

        /// <summary>
        /// Cierra el contenedor de selección de géneros.
        /// </summary>
        public void CerrarSelectorGeneros()
        {
            if (panelGenerosCanvasGroup != null)
            {
                panelGenerosCanvasGroup.alpha = 0f;
                panelGenerosCanvasGroup.interactable = false;
                panelGenerosCanvasGroup.blocksRaycasts = false;
            }

            if (panelGenerosRoot != null)
            {
                panelGenerosRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Botón "Atrás": cierra la interfaz de Géneros y devuelve al jugador a la interfaz de Temáticas.
        /// </summary>
        public void VolverASelectorTematicas()
        {
            CerrarSelectorGeneros();
            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }
            if (tematicasJuegos != null)
            {
                tematicasJuegos.AbrirSelectorTematicas();
            }
        }

        public void CambiarPagina(int delta)
        {
            int total = TotalPaginas;
            int nueva = (_paginaActual + delta) % total;
            if (nueva < 0) nueva += total;
            IrAPagina(nueva);
        }

        public void IrAPagina(int indicePagina)
        {
            _paginaActual = Mathf.Clamp(indicePagina, 0, Mathf.Max(0, TotalPaginas - 1));
            RefrescarMosaicosDePaginaActual();
        }

        /// <summary>
        /// Actualiza los 12 mosaicos (4x3) de la pestaña actual utilizando la plantilla centralizada
        /// GameCreationModalPalette de MenuThemeController.
        /// </summary>
        public void RefrescarMosaicosDePaginaActual()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);

            if (tituloPantallaText != null)
            {
                tituloPantallaText.text = "Elige el género de tu juego";
                tituloPantallaText.color = palette.headerTitleColor;
            }

            TendenciasMercado tendencias = TendenciasMercado.ObtenerInstanciaGlobal();
            if (tendencias != null && !tendencias.TieneOlaActiva) tendencias.AsegurarOlaInicial(emitirNoticia: false);

            if (subtituloPantallaText != null)
            {
                string resumenTrend = tendencias != null ? tendencias.ConstruirResumenCortoBarraGeneros() : "";
                subtituloPantallaText.text = !string.IsNullOrEmpty(resumenTrend)
                    ? resumenTrend
                    : "Elige el género adecuado que quieres para tu próximo videojuego";
                subtituloPantallaText.color = !string.IsNullOrEmpty(resumenTrend)
                    ? palette.topAccentStripColor
                    : palette.headerSubtitleColor;
            }

            int inicio = _paginaActual * MosaicosPorPagina;
            int totalGeneros = catalogoGeneros != null ? catalogoGeneros.Length : 0;

            if (mosaicosUI != null)
            {
                for (int i = 0; i < mosaicosUI.Length; i++)
                {
                    MosaicoGeneroUI tile = mosaicosUI[i];
                    if (tile == null || tile.rootObject == null) continue;

                    int globalIndex = inicio + i;
                    if (globalIndex >= totalGeneros)
                    {
                        tile.rootObject.SetActive(false);
                        continue;
                    }

                    tile.rootObject.SetActive(true);
                    DatosGenero datos = catalogoGeneros[globalIndex];
                    bool desbloqueado = datos.desbloqueadoPorDefecto;
                    bool esSeleccionado = (globalIndex == _indiceGeneroSeleccionado) && desbloqueado;
                    EstadoTendenciaItem estTrend = tendencias != null
                        ? tendencias.ObtenerEstadoGenero(datos.idGenero)
                        : EstadoTendenciaItem.Normal;

                    if (tile.nombreText != null)
                    {
                        tile.nombreText.text = datos.nombreGenero;
                    }

                    if (tile.descripcionText != null)
                    {
                        tile.descripcionText.text = datos.descripcion;
                    }

                    if (tile.estadoCostoSemanasText != null)
                    {
                        string montoCorto = datos.costoBaseDesarrollo >= 1_000_000f
                            ? $"${datos.costoBaseDesarrollo / 1_000_000f:0.0}M USD"
                            : $"${datos.costoBaseDesarrollo / 1_000f:0}K USD";
                        string costoStr = $"{montoCorto}  •  {datos.semanasBase} SEM";
                        string tagTrend = estTrend == EstadoTendenciaItem.EnTendencia
                            ? "  •  EN TENDENCIA (+20%)"
                            : (estTrend == EstadoTendenciaItem.Saturado ? "  •  SATURADO (-18%)" : "");

                        if (!desbloqueado)
                        {
                            tile.estadoCostoSemanasText.text = $"INVESTIGAR I+D  •  {costoStr}{tagTrend}";
                        }
                        else
                        {
                            tile.estadoCostoSemanasText.text = esSeleccionado
                                ? $"SELECCIONADO  •  {costoStr}{tagTrend}"
                                : $"{costoStr}{tagTrend}";
                        }
                    }

                    MenuThemeController.StyleCreationModalCard(
                        in palette,
                        tile.botonMosaico,
                        tile.fondoImage,
                        tile.bordeOutline,
                        tile.franjaLateralImage,
                        tile.nombreText,
                        tile.descripcionText,
                        tile.estadoBadgeFondo,
                        tile.estadoCostoSemanasText,
                        isUnlocked: desbloqueado,
                        isSelected: esSeleccionado);

                    if (estTrend == EstadoTendenciaItem.EnTendencia)
                    {
                        if (tile.franjaLateralImage != null) tile.franjaLateralImage.color = PotenciaGraficaHardware.ColorVerde;
                        if (tile.estadoCostoSemanasText != null && !esSeleccionado) tile.estadoCostoSemanasText.color = PotenciaGraficaHardware.ColorVerde;
                    }
                    else if (estTrend == EstadoTendenciaItem.Saturado)
                    {
                        if (tile.franjaLateralImage != null) tile.franjaLateralImage.color = PotenciaGraficaHardware.ColorRojo;
                        if (tile.estadoCostoSemanasText != null && !esSeleccionado) tile.estadoCostoSemanasText.color = PotenciaGraficaHardware.ColorRojo;
                    }
                }
            }

            if (indicadorPestanaText != null)
            {
                indicadorPestanaText.text = $"{_paginaActual + 1} / {TotalPaginas}";
            }

            MenuThemeController.StyleCreationModalPagination(
                in palette,
                botonFlechaAnterior,
                botonFlechaSiguiente,
                botonesPestanas,
                fondosPestanas,
                textosPestanas,
                _paginaActual);
        }

        private void OnMosaicoClicked(int localIndex)
        {
            int globalIndex = (_paginaActual * MosaicosPorPagina) + localIndex;
            if (catalogoGeneros == null || globalIndex < 0 || globalIndex >= catalogoGeneros.Length)
            {
                return;
            }

            DatosGenero datos = catalogoGeneros[globalIndex];
            if (datos == null) return;

            if (!datos.desbloqueadoPorDefecto)
            {
                if (generoSeleccionadoText != null)
                {
                    generoSeleccionadoText.text = $"'{datos.nombreGenero}' bloqueado — Investígalo en el Laboratorio I+D";
                }
                return;
            }

            SeleccionarGenero(globalIndex);
        }

        /// <summary>
        /// Desbloquea permanentemente un género por su ID (invocado por SistemaInvestigacion al terminar I+D).
        /// </summary>
        public bool DesbloquearGeneroPorId(string idGenero)
        {
            if (catalogoGeneros == null || string.IsNullOrWhiteSpace(idGenero)) return false;
            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                if (catalogoGeneros[i] != null &&
                    string.Equals(catalogoGeneros[i].idGenero, idGenero, StringComparison.OrdinalIgnoreCase))
                {
                    catalogoGeneros[i].desbloqueadoPorDefecto = true;
                    OrdenarCatalogoDesbloqueadosPrimero();
                    if (EstaAbierto) RefrescarMosaicosDePaginaActual();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Selecciona un género desbloqueado del catálogo por su índice global.
        /// </summary>
        public void SeleccionarGenero(int indiceGlobal)
        {
            if (catalogoGeneros == null || indiceGlobal < 0 || indiceGlobal >= catalogoGeneros.Length)
            {
                return;
            }

            DatosGenero candidato = catalogoGeneros[indiceGlobal];
            if (candidato == null || !candidato.desbloqueadoPorDefecto)
            {
                return;
            }

            _indiceGeneroSeleccionado = indiceGlobal;
            _generoActualSeleccionado = candidato;

            ActualizarResumenSeleccion();
            RefrescarMosaicosDePaginaActual();

            Debug.Log($"[GenerosJuegos] Género seleccionado: '{_generoActualSeleccionado.nombreGenero}' (Costo: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} USD, {_generoActualSeleccionado.semanasBase} semanas).");
        }

        /// <summary>
        /// Preselecciona un género por su ID (usado por Secuelas y Remakes) y enfoca su página.
        /// </summary>
        public bool SeleccionarGeneroPorId(string idGenero)
        {
            if (catalogoGeneros == null || string.IsNullOrWhiteSpace(idGenero)) return false;

            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                DatosGenero g = catalogoGeneros[i];
                if (g != null && string.Equals(g.idGenero, idGenero, StringComparison.OrdinalIgnoreCase))
                {
                    _indiceGeneroSeleccionado = i;
                    _generoActualSeleccionado = g;
                    _paginaActual = i / Mathf.Max(1, MosaicosPorPagina);
                    ActualizarResumenSeleccion();
                    RefrescarMosaicosDePaginaActual();
                    return true;
                }
            }
            return false;
        }

        private int BuscarIndiceDeGenero(DatosGenero objetivo)
        {
            if (catalogoGeneros == null || objetivo == null) return -1;
            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                if (catalogoGeneros[i] == objetivo ||
                    (catalogoGeneros[i] != null && string.Equals(catalogoGeneros[i].idGenero, objetivo.idGenero, StringComparison.OrdinalIgnoreCase)))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Ordena el catálogo colocando SIEMPRE primero los géneros desbloqueados (1..N)
        /// y después los bloqueados, para evitar que aparezcan dispersos entre pestañas.
        /// </summary>
        public void OrdenarCatalogoDesbloqueadosPrimero()
        {
            if (catalogoGeneros == null || catalogoGeneros.Length <= 1) return;

            DatosGenero prevSel = _generoActualSeleccionado;

            Array.Sort(catalogoGeneros, (a, b) =>
            {
                if (ReferenceEquals(a, b)) return 0;
                if (a == null) return 1;
                if (b == null) return -1;

                int cmpDesb = b.desbloqueadoPorDefecto.CompareTo(a.desbloqueadoPorDefecto);
                if (cmpDesb != 0) return cmpDesb;

                return string.Compare(a.nombreGenero, b.nombreGenero, StringComparison.CurrentCultureIgnoreCase);
            });

            if (prevSel != null)
            {
                int idx = BuscarIndiceDeGenero(prevSel);
                _indiceGeneroSeleccionado = idx;
                _generoActualSeleccionado = idx >= 0 ? catalogoGeneros[idx] : null;
            }
        }

        /// <summary>
        /// Para cada partida nueva selecciona aleatoriamente 10 géneros desbloqueados,
        /// bloquea los demás (requieren PTS para desbloquearse) y los ordena dejando
        /// los 10 desbloqueados primero (posiciones 1 a 10 en la Pestaña 1).
        /// </summary>
        public void GenerarDesbloqueosAleatoriosNuevaPartida(int cantidadInicial = CantidadGenerosInicialesAleatorios)
        {
            if (catalogoGeneros == null || catalogoGeneros.Length == 0) return;

            int total = catalogoGeneros.Length;
            int objetivo = Mathf.Clamp(cantidadInicial, 1, total);

            int[] indices = new int[total];
            for (int i = 0; i < total; i++)
            {
                indices[i] = i;
                if (catalogoGeneros[i] != null)
                {
                    catalogoGeneros[i].desbloqueadoPorDefecto = false;
                    if (catalogoGeneros[i].costoInvestigacionDesbloqueo <= 0)
                    {
                        catalogoGeneros[i].costoInvestigacionDesbloqueo = CostoDesbloqueoGeneroPorDefectoPTS;
                    }
                }
            }

            System.Random rng = new System.Random(Guid.NewGuid().GetHashCode());
            for (int i = total - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                int tmp = indices[i];
                indices[i] = indices[j];
                indices[j] = tmp;
            }

            for (int i = 0; i < objetivo; i++)
            {
                DatosGenero g = catalogoGeneros[indices[i]];
                if (g != null)
                {
                    g.desbloqueadoPorDefecto = true;
                }
            }

            _indiceGeneroSeleccionado = -1;
            _generoActualSeleccionado = null;
            _paginaActual = 0;

            OrdenarCatalogoDesbloqueadosPrimero();
            if (EstaAbierto)
            {
                RefrescarMosaicosDePaginaActual();
            }
        }

        public List<string> ObtenerIdsGenerosDesbloqueados()
        {
            List<string> ids = new List<string>();
            if (catalogoGeneros == null) return ids;

            ids.Add(MarcadorSetCompletoGeneros);
            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                if (catalogoGeneros[i] != null && catalogoGeneros[i].desbloqueadoPorDefecto &&
                    !string.IsNullOrWhiteSpace(catalogoGeneros[i].idGenero))
                {
                    ids.Add($"genero_{catalogoGeneros[i].idGenero}");
                }
            }
            return ids;
        }

        public void CargarGenerosDesbloqueados(IEnumerable<string> ids)
        {
            if (catalogoGeneros == null) return;

            bool esSetCompleto = false;
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (ids != null)
            {
                foreach (string id in ids)
                {
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string limpio = id.Trim();
                    if (string.Equals(limpio, MarcadorSetCompletoGeneros, StringComparison.OrdinalIgnoreCase))
                    {
                        esSetCompleto = true;
                    }
                    else if (limpio.StartsWith("genero_", StringComparison.OrdinalIgnoreCase))
                    {
                        set.Add(limpio.Substring("genero_".Length));
                    }
                }
            }

            if (esSetCompleto && set.Count > 0)
            {
                for (int i = 0; i < catalogoGeneros.Length; i++)
                {
                    if (catalogoGeneros[i] != null)
                    {
                        catalogoGeneros[i].desbloqueadoPorDefecto = set.Contains(catalogoGeneros[i].idGenero);
                        if (catalogoGeneros[i].costoInvestigacionDesbloqueo <= 0)
                        {
                            catalogoGeneros[i].costoInvestigacionDesbloqueo = CostoDesbloqueoGeneroPorDefectoPTS;
                        }
                    }
                }
            }
            else
            {
                // Retrocompatibilidad para partidas antiguas sin set completo de géneros
                for (int i = 0; i < catalogoGeneros.Length; i++)
                {
                    if (catalogoGeneros[i] != null)
                    {
                        catalogoGeneros[i].desbloqueadoPorDefecto = true;
                        if (catalogoGeneros[i].costoInvestigacionDesbloqueo <= 0)
                        {
                            catalogoGeneros[i].costoInvestigacionDesbloqueo = CostoDesbloqueoGeneroPorDefectoPTS;
                        }
                    }
                }
            }

            _indiceGeneroSeleccionado = -1;
            _generoActualSeleccionado = null;
            _paginaActual = 0;
            OrdenarCatalogoDesbloqueadosPrimero();
        }

        private void ActualizarResumenSeleccion()
        {
            if (generoSeleccionadoText != null)
            {
                generoSeleccionadoText.text = _generoActualSeleccionado != null
                    ? $"Género elegido: {_generoActualSeleccionado.nombreGenero}"
                    : "Ningún género seleccionado";
            }

            if (descripcionGeneroText != null && _generoActualSeleccionado != null)
            {
                descripcionGeneroText.text = _generoActualSeleccionado.descripcion;
            }

            if (costoYSemanasGeneroText != null && _generoActualSeleccionado != null)
            {
                costoYSemanasGeneroText.text =
                    $"Costo Base: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} USD   •   Tiempo Base: {_generoActualSeleccionado.semanasBase} semanas   •   Auge: {_generoActualSeleccionado.anoAugeHistorico}";
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.interactable = _generoActualSeleccionado != null;
            }
        }

        /// <summary>
        /// Botón "Siguiente": confirma el género elegido, cierra Géneros y abre la interfaz de Dimensión y Estilo Visual.
        /// </summary>
        public void ConfirmarGeneroYContinuar()
        {
            if (_generoActualSeleccionado == null)
            {
                return;
            }

            OnGeneroConfirmado?.Invoke(_generoActualSeleccionado);
            CerrarSelectorGeneros();

            if (interfazDimensionVisual == null)
            {
                interfazDimensionVisual = GetComponent<InterfazDimensionVisual>() ?? FindAnyObjectByType<InterfazDimensionVisual>();
            }

            if (interfazDimensionVisual != null && interfazDimensionVisual.TienePanelAsignado)
            {
                interfazDimensionVisual.AbrirSelectorDimensionYEstilo();
            }
        }

        /// <summary>
        /// Verifica si el jugador se convirtió en pionero histórico al lanzar un juego decente de este género
        /// antes de su año de auge histórico (anoAugeHistorico). Si es así, activa fuePioneroJugador = true
        /// y sobrescribe estudioPionero y directorPionero con los datos del jugador.
        /// </summary>
        public bool VerificarYRegistrarPionero(
            string idGenero,
            int anoLanzamiento,
            float calificacionObtenida,
            string nombreEmpresaJugador,
            string nombrePropietarioJugador,
            float calificacionMinimaDecente = 7.0f)
        {
            DatosGenero genero = ObtenerGeneroPorId(idGenero);
            if (genero == null)
            {
                return false;
            }

            if (!genero.fuePioneroJugador &&
                anoLanzamiento < genero.anoAugeHistorico &&
                calificacionObtenida >= calificacionMinimaDecente)
            {
                genero.fuePioneroJugador = true;
                genero.estudioPionero = string.IsNullOrWhiteSpace(nombreEmpresaJugador) ? "Mi Estudio" : nombreEmpresaJugador.Trim();
                genero.directorPionero = string.IsNullOrWhiteSpace(nombrePropietarioJugador) ? "Fundador" : nombrePropietarioJugador.Trim();

                Debug.Log($"[GenerosJuegos] ¡HITO PIONERO! '{genero.estudioPionero}' ({genero.directorPionero}) se adelantó al auge de '{genero.nombreGenero}' en el año {anoLanzamiento} (Auge histórico: {genero.anoAugeHistorico}).");
                return true;
            }

            return false;
        }

        public DatosGenero ObtenerGeneroPorId(string idGenero)
        {
            if (catalogoGeneros == null || string.IsNullOrWhiteSpace(idGenero))
            {
                return null;
            }

            for (int i = 0; i < catalogoGeneros.Length; i++)
            {
                if (catalogoGeneros[i] != null &&
                    string.Equals(catalogoGeneros[i].idGenero, idGenero, StringComparison.OrdinalIgnoreCase))
                {
                    return catalogoGeneros[i];
                }
            }

            return null;
        }
    }
}
