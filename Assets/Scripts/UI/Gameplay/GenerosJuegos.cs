using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla el catálogo y la interfaz de selección de Géneros de Videojuegos (25 géneros),
    /// incluyendo el sistema de Auge Histórico, detección de Estudio/Director Pionero,
    /// Costo Base de Desarrollo y Semanas Base.
    /// </summary>
    public class GenerosJuegos : MonoBehaviour
    {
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

        [Header("Contenedor Principal de la Interfaz de Géneros")]
        [SerializeField] private GameObject panelGenerosRoot;
        [SerializeField] private CanvasGroup panelGenerosCanvasGroup;

        [Header("Contenedor de Tarjetas / Botones de Géneros")]
        [SerializeField] private RectTransform contenedorGenerosParent;
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI generoSeleccionadoText;
        [SerializeField] private TextMeshProUGUI descripcionGeneroText;
        [SerializeField] private TextMeshProUGUI costoYSemanasGeneroText;

        [Header("Botones de Navegación del Contenedor")]
        [SerializeField] private Button botonConfirmarGenero;
        [SerializeField] private Button botonVolverATematicas;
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
                costoBase: 18_000_000f,
                semanas: 28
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
                costoBase: 19_500_000f,
                semanas: 30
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
                costoBase: 15_000_000f,
                semanas: 24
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
                costoBase: 16_000_000f,
                semanas: 26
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
                costoBase: 15_500_000f,
                semanas: 26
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
                costoBase: 22_000_000f,
                semanas: 34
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
                costoBase: 24_000_000f,
                semanas: 36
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
                costoBase: 22_000_000f,
                semanas: 36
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
                costoBase: 14_000_000f,
                semanas: 28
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
                costoBase: 23_000_000f,
                semanas: 38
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
                costoBase: 35_000_000f,
                semanas: 52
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
                costoBase: 3_500_000f,
                semanas: 12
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
                costoBase: 9_500_000f,
                semanas: 20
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
                costoBase: 13_500_000f,
                semanas: 24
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
                costoBase: 16_500_000f,
                semanas: 30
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
                costoBase: 32_000_000f,
                semanas: 48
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
                costoBase: 15_000_000f,
                semanas: 28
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
                costoBase: 13_000_000f,
                semanas: 26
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
                costoBase: 21_000_000f,
                semanas: 34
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
                costoBase: 14_000_000f,
                semanas: 22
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
                costoBase: 14_500_000f,
                semanas: 24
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
                costoBase: 11_000_000f,
                semanas: 22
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
                costoBase: 16_000_000f,
                semanas: 28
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
                costoBase: 12_500_000f,
                semanas: 22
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
                costoBase: 11_500_000f,
                semanas: 20
            )
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private TematicasJuegos tematicasJuegos;

        private DatosGenero _generoActualSeleccionado;

        public bool TienePanelAsignado => panelGenerosRoot != null;
        public bool EstaAbierto => panelGenerosRoot != null && panelGenerosRoot.activeSelf;
        public DatosGenero GeneroActualSeleccionado => _generoActualSeleccionado;
        public DatosGenero[] CatalogoGeneros => catalogoGeneros;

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

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            ConfigurarBotonesBase();
        }

        private void ConfigurarBotonesBase()
        {
            if (botonCerrarGeneros != null)
            {
                botonCerrarGeneros.onClick.RemoveAllListeners();
                botonCerrarGeneros.onClick.AddListener(CerrarSelectorGeneros);
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.onClick.RemoveAllListeners();
                botonConfirmarGenero.onClick.AddListener(ConfirmarGeneroYContinuar);
            }

            if (botonVolverATematicas != null)
            {
                botonVolverATematicas.onClick.RemoveAllListeners();
                botonVolverATematicas.onClick.AddListener(VolverASelectorTematicas);
            }
        }

        /// <summary>
        /// Abre el contenedor de selección de géneros.
        /// </summary>
        public void AbrirSelectorGeneros()
        {
            if (panelGenerosRoot != null)
            {
                panelGenerosRoot.SetActive(true);
            }

            if (panelGenerosCanvasGroup != null)
            {
                panelGenerosCanvasGroup.alpha = 1f;
                panelGenerosCanvasGroup.interactable = true;
                panelGenerosCanvasGroup.blocksRaycasts = true;
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.interactable = _generoActualSeleccionado != null;
            }

            Debug.Log("[GenerosJuegos] Abriendo interfaz de selección de género de videojuego.");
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
        /// Regresa al contenedor anterior de selección de temáticas.
        /// </summary>
        public void VolverASelectorTematicas()
        {
            CerrarSelectorGeneros();
            if (tematicasJuegos != null)
            {
                tematicasJuegos.AbrirSelectorTematicas();
            }
        }

        /// <summary>
        /// Selecciona un género del catálogo por su índice.
        /// </summary>
        public void SeleccionarGenero(int indice)
        {
            if (catalogoGeneros == null || indice < 0 || indice >= catalogoGeneros.Length)
            {
                return;
            }

            _generoActualSeleccionado = catalogoGeneros[indice];

            if (generoSeleccionadoText != null)
            {
                generoSeleccionadoText.text = _generoActualSeleccionado.nombreGenero;
            }

            if (descripcionGeneroText != null)
            {
                descripcionGeneroText.text = _generoActualSeleccionado.descripcion;
            }

            if (costoYSemanasGeneroText != null)
            {
                costoYSemanasGeneroText.text =
                    $"Costo Base: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} MXN   •   Tiempo Base: {_generoActualSeleccionado.semanasBase} semanas";
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.interactable = true;
            }

            Debug.Log($"[GenerosJuegos] Género seleccionado: '{_generoActualSeleccionado.nombreGenero}' (Costo: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} MXN, {_generoActualSeleccionado.semanasBase} semanas).");
        }

        /// <summary>
        /// Confirma el género actual y notifica al siguiente paso del flujo de creación.
        /// </summary>
        public void ConfirmarGeneroYContinuar()
        {
            if (_generoActualSeleccionado == null)
            {
                return;
            }

            Debug.Log($"[GenerosJuegos] Género confirmado: '{_generoActualSeleccionado.nombreGenero}'.");
            CerrarSelectorGeneros();
            OnGeneroConfirmado?.Invoke(_generoActualSeleccionado);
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

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla el catálogo y la interfaz de selección de Géneros de Videojuegos (25 géneros),
    /// incluyendo el sistema de Auge Histórico, detección de Estudio/Director Pionero,
    /// Costo Base de Desarrollo y Semanas Base.
    /// </summary>
    public class GenerosJuegos : MonoBehaviour
    {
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

        [Header("Contenedor Principal de la Interfaz de Géneros")]
        [SerializeField] private GameObject panelGenerosRoot;
        [SerializeField] private CanvasGroup panelGenerosCanvasGroup;

        [Header("Contenedor de Tarjetas / Botones de Géneros")]
        [SerializeField] private RectTransform contenedorGenerosParent;
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI generoSeleccionadoText;
        [SerializeField] private TextMeshProUGUI descripcionGeneroText;
        [SerializeField] private TextMeshProUGUI costoYSemanasGeneroText;

        [Header("Botones de Navegación del Contenedor")]
        [SerializeField] private Button botonConfirmarGenero;
        [SerializeField] private Button botonVolverATematicas;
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
                costoBase: 18_000_000f,
                semanas: 28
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
                costoBase: 19_500_000f,
                semanas: 30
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
                costoBase: 15_000_000f,
                semanas: 24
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
                costoBase: 16_000_000f,
                semanas: 26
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
                costoBase: 15_500_000f,
                semanas: 26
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
                costoBase: 22_000_000f,
                semanas: 34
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
                costoBase: 24_000_000f,
                semanas: 36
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
                costoBase: 22_000_000f,
                semanas: 36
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
                costoBase: 14_000_000f,
                semanas: 28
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
                costoBase: 23_000_000f,
                semanas: 38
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
                costoBase: 35_000_000f,
                semanas: 52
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
                costoBase: 3_500_000f,
                semanas: 12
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
                costoBase: 9_500_000f,
                semanas: 20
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
                costoBase: 13_500_000f,
                semanas: 24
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
                costoBase: 16_500_000f,
                semanas: 30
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
                costoBase: 32_000_000f,
                semanas: 48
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
                costoBase: 15_000_000f,
                semanas: 28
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
                costoBase: 13_000_000f,
                semanas: 26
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
                costoBase: 21_000_000f,
                semanas: 34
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
                costoBase: 14_000_000f,
                semanas: 22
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
                costoBase: 14_500_000f,
                semanas: 24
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
                costoBase: 11_000_000f,
                semanas: 22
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
                costoBase: 16_000_000f,
                semanas: 28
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
                costoBase: 12_500_000f,
                semanas: 22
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
                costoBase: 11_500_000f,
                semanas: 20
            )
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;
        [SerializeField] private TematicasJuegos tematicasJuegos;

        private DatosGenero _generoActualSeleccionado;

        public bool TienePanelAsignado => panelGenerosRoot != null;
        public bool EstaAbierto => panelGenerosRoot != null && panelGenerosRoot.activeSelf;
        public DatosGenero GeneroActualSeleccionado => _generoActualSeleccionado;
        public DatosGenero[] CatalogoGeneros => catalogoGeneros;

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

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            ConfigurarBotonesBase();
        }

        private void ConfigurarBotonesBase()
        {
            if (botonCerrarGeneros != null)
            {
                botonCerrarGeneros.onClick.RemoveAllListeners();
                botonCerrarGeneros.onClick.AddListener(CerrarSelectorGeneros);
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.onClick.RemoveAllListeners();
                botonConfirmarGenero.onClick.AddListener(ConfirmarGeneroYContinuar);
            }

            if (botonVolverATematicas != null)
            {
                botonVolverATematicas.onClick.RemoveAllListeners();
                botonVolverATematicas.onClick.AddListener(VolverASelectorTematicas);
            }
        }

        /// <summary>
        /// Abre el contenedor de selección de géneros.
        /// </summary>
        public void AbrirSelectorGeneros()
        {
            if (panelGenerosRoot != null)
            {
                panelGenerosRoot.SetActive(true);
            }

            if (panelGenerosCanvasGroup != null)
            {
                panelGenerosCanvasGroup.alpha = 1f;
                panelGenerosCanvasGroup.interactable = true;
                panelGenerosCanvasGroup.blocksRaycasts = true;
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.interactable = _generoActualSeleccionado != null;
            }

            Debug.Log("[GenerosJuegos] Abriendo interfaz de selección de género de videojuego.");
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
        /// Regresa al contenedor anterior de selección de temáticas.
        /// </summary>
        public void VolverASelectorTematicas()
        {
            CerrarSelectorGeneros();
            if (tematicasJuegos != null)
            {
                tematicasJuegos.AbrirSelectorTematicas();
            }
        }

        /// <summary>
        /// Selecciona un género del catálogo por su índice.
        /// </summary>
        public void SeleccionarGenero(int indice)
        {
            if (catalogoGeneros == null || indice < 0 || indice >= catalogoGeneros.Length)
            {
                return;
            }

            _generoActualSeleccionado = catalogoGeneros[indice];

            if (generoSeleccionadoText != null)
            {
                generoSeleccionadoText.text = _generoActualSeleccionado.nombreGenero;
            }

            if (descripcionGeneroText != null)
            {
                descripcionGeneroText.text = _generoActualSeleccionado.descripcion;
            }

            if (costoYSemanasGeneroText != null)
            {
                costoYSemanasGeneroText.text =
                    $"Costo Base: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} MXN   •   Tiempo Base: {_generoActualSeleccionado.semanasBase} semanas";
            }

            if (botonConfirmarGenero != null)
            {
                botonConfirmarGenero.interactable = true;
            }

            Debug.Log($"[GenerosJuegos] Género seleccionado: '{_generoActualSeleccionado.nombreGenero}' (Costo: ${_generoActualSeleccionado.costoBaseDesarrollo:N0} MXN, {_generoActualSeleccionado.semanasBase} semanas).");
        }

        /// <summary>
        /// Confirma el género actual y notifica al siguiente paso del flujo de creación.
        /// </summary>
        public void ConfirmarGeneroYContinuar()
        {
            if (_generoActualSeleccionado == null)
            {
                return;
            }

            Debug.Log($"[GenerosJuegos] Género confirmado: '{_generoActualSeleccionado.nombreGenero}'.");
            CerrarSelectorGeneros();
            OnGeneroConfirmado?.Invoke(_generoActualSeleccionado);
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
