using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla la interfaz inicial de creación de un nuevo videojuego:
    /// Selección de la Temática del videojuego mediante contenedores de UI.
    /// Se invoca desde GameHUDController al presionar el botón "+ Nuevo Juego".
    /// </summary>
    public class TematicasJuegos : MonoBehaviour
    {
        /// <summary>
        /// Plantilla (molde) de datos para cada temática.
        /// NO necesitas volver a crear esta clase para cada temática nueva;
        /// solo agregas un nuevo elemento dentro del arreglo 'catalogoTematicas' más abajo.
        /// </summary>
        [Serializable]
        public class DatosTematica
        {
            public string idTematica;
            public string nombreTematica;
            [TextArea(2, 3)]
            public string descripcion;
            public int costoInvestigacionDesbloqueo = 10;
            public bool desbloqueadaPorDefecto;

            public DatosTematica() { }

            public DatosTematica(string id, string nombre, string desc, int costoPts = 10, bool desbloqueada = true)
            {
                idTematica = id;
                nombreTematica = nombre;
                descripcion = desc;
                costoInvestigacionDesbloqueo = costoPts;
                desbloqueadaPorDefecto = desbloqueada;
            }
        }

        [Header("Contenedor Principal de la Interfaz de Temáticas")]
        [SerializeField] private GameObject panelTematicasRoot;
        [SerializeField] private CanvasGroup panelTematicasCanvasGroup;

        [Header("Contenedor de Tarjetas / Botones de Temáticas")]
        [SerializeField] private RectTransform contenedorTematicasParent;
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI tematicaSeleccionadaText;
        [SerializeField] private TextMeshProUGUI descripcionTematicaText;

        [Header("Botones de Navegación del Contenedor")]
        [SerializeField] private Button botonConfirmarTematica;
        [SerializeField] private Button botonCerrarTematicas;

        [Header("Catálogo de Temáticas Disponibles")]
        [SerializeField] private DatosTematica[] catalogoTematicas = new DatosTematica[]
        {
            // Temática 1 (Inicial)
            new DatosTematica(
                id: "accion_cyber",
                nombre: "Ciberpunk",
                desc: "Futuro distópico, implantes cibernéticos y megacorporaciones.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 2 (Ejemplo de nueva temática agregada)
            new DatosTematica(
                id: "fantasia_medieval",
                nombre: "Fantasía Medieval",
                desc: "Reinos antiguos, caballeros, dragones y magia arcana.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 3 (Ejemplo de temática bloqueada que cuesta puntos de investigación)
            new DatosTematica(
                id: "terror_espacial",
                nombre: "Terror Espacial",
                desc: "Supervivencia en estaciones orbitales abandonadas y amenazas alienígenas.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 4
            new DatosTematica(
                id: "postapocaliptico",
                nombre: "Postapocalíptico",
                desc: "Mundo devastado por guerras, desastres naturales o pandemias.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 5
            new DatosTematica(
                id: "mechas",
                nombre: "Mechas",
                desc: "Batallas épicas con robots gigantes controlados por pilotos.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 6
            new DatosTematica(
                id: "fantasia_oscura",
                nombre: "Fantasía Oscura",
                desc: "Magia prohibida, maldiciones ancestrales y criaturas infernales.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 7
            new DatosTematica(
                id: "steampunk",
                nombre: "Steampunk",
                desc: "Tecnología de vapor, engranajes y una estética victoriana alternativa.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 8
            new DatosTematica(
                id: "magia_moderna",
                nombre: "Magia Moderna",
                desc: "Magia y lo oculto en el mundo contemporáneo.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 9
            new DatosTematica(
                id: "pandillas",
                nombre: "Pandillas",
                desc: "Combates urbanos, lealtad y dominio de las calles.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 10
            new DatosTematica(
                id: "mafia",
                nombre: "Mafia",
                desc: "Crimen organizado, poder y traición en las familias mafiosas.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 11
            new DatosTematica(
                id: "espionaje",
                nombre: "Espionaje",
                desc: "Misiones de infiltración, misterio y agentes secretos.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 12
            new DatosTematica(
                id: "terror_psicologico",
                nombre: "Terror Psicológico",
                desc: "Historias que exploran la mente humana y el terror psicológico.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 13
            new DatosTematica(
                id: "artes_marciales",
                nombre: "Artes Marciales",
                desc: "Combates cuerpo a cuerpo, honor y disciplina.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 14
            new DatosTematica(
                id: "apocalipsis_zombi",
                nombre: "Apocalipsis Zombi",
                desc: "Un mundo devastado por la infección zombie.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 15
            new DatosTematica(
                id: "horror_cosmico",
                nombre: "Horror Cósmico",
                desc: "Entidades lovecraftianas, locura y el terror de lo desconocido.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 16
            new DatosTematica(
                id: "piratas",
                nombre: "Piratas",
                desc: "Velas, tesoros y aventura en alta mar.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 17
            new DatosTematica(
                id: "futbol",
                nombre: "Fútbol",
                desc: "Partidos intensos, ligas profesionales, táctica en cancha y pasión por el gol.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 18
            new DatosTematica(
                id: "beisbol",
                nombre: "Béisbol",
                desc: "Duelos de pitcheo, cuadrangulares decisivos y estrategia en el diamante.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 19
            new DatosTematica(
                id: "tenis",
                nombre: "Tenis",
                desc: "Torneos de Grand Slam, saques potentes y duelos de precisión en distintas superficies.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 20
            new DatosTematica(
                id: "baloncesto",
                nombre: "Baloncesto",
                desc: "Clavadas espectaculares, triples sobre la bocina y ritmo vertiginoso en la duela.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 21
            new DatosTematica(
                id: "vida_escolar_academia",
                nombre: "Vida Escolar / Academia",
                desc: "Clases, clubes estudiantiles, amistades, exámenes y misterios dentro del campus.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 22
            new DatosTematica(
                id: "segunda_guerra_mundial",
                nombre: "Segunda Guerra Mundial",
                desc: "Batallas históricas por tierra, mar y aire en los frentes más decisivos del siglo XX.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 23
            new DatosTematica(
                id: "carreras_callejeras",
                nombre: "Carreras Callejeras",
                desc: "Velocidad clandestina nocturna, personalización de autos, derrapes y persecuciones.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 24
            new DatosTematica(
                id: "exploracion_espacial",
                nombre: "Exploración Espacial",
                desc: "Viajes interestelares, descubrimiento de planetas desconocidos y colonización galáctica.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 25
            new DatosTematica(
                id: "guerra_moderna",
                nombre: "Guerra Moderna",
                desc: "Operaciones tácticas contemporáneas, armamento avanzado y conflictos geopolíticos.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 26
            new DatosTematica(
                id: "construccion_ciudades",
                nombre: "Construcción de Ciudades",
                desc: "Planificación urbana, redes de transporte, economía municipal y bienestar ciudadano.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 27
            new DatosTematica(
                id: "romance",
                nombre: "Romance",
                desc: "Relaciones profundas, decisiones emocionales y vínculos inolvidables entre personajes.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 28
            new DatosTematica(
                id: "drama",
                nombre: "Drama",
                desc: "Conflictos humanos intensos, dilemas morales y narrativas cargadas de emoción.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 29
            new DatosTematica(
                id: "automovilismo_profesional_circuitos",
                nombre: "Automovilismo Profesional / Circuitos",
                desc: "Campeonatos oficiales en pista, telemetría, paradas en pits y conducción de alta precisión.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 30
            new DatosTematica(
                id: "dinosaurios",
                nombre: "Dinosaurios",
                desc: "Supervivencia prehistórica, bestias colosales, parques jurásicos y exploración salvaje.",
                costoPts: 10,
                desbloqueada: false
            ),

            //Tematica 31
            new DatosTematica(
                id: "samurais",
                nombre: "Samuráis",
                desc: "Duelos de katana, código bushido, honor feudal y batallas en el Japón antiguo.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 32
            new DatosTematica(
                id: "ninjas",
                nombre: "Ninjas",
                desc: "Sigilo en las sombras, acrobacias letales, shurikens e infiltración nocturna.",
                costoPts: 10,
                desbloqueada: true
            ),

            //Tematica 33
            new DatosTematica(
                id: "superheroes",
                nombre: "Superhéroes",
                desc: "Poderes extraordinarios, defensa de la metrópolis y enfrentamientos contra supervillanos.",
                costoPts: 10,
                desbloqueada: false
            ),
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;

        private DatosTematica _tematicaActualSeleccionada;

        public bool TienePanelAsignado => panelTematicasRoot != null;
        public bool EstaAbierto => panelTematicasRoot != null && panelTematicasRoot.activeSelf;
        public DatosTematica TematicaActualSeleccionada => _tematicaActualSeleccionada;

        /// <summary>
        /// Evento que se dispara cuando el jugador confirma la temática elegida
        /// para pasar a la siguiente interfaz del flujo de creación del videojuego.
        /// </summary>
        public event Action<DatosTematica> OnTematicaConfirmada;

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

            ConfigurarBotonesBase();
        }

        private void ConfigurarBotonesBase()
        {
            if (botonCerrarTematicas != null)
            {
                botonCerrarTematicas.onClick.RemoveAllListeners();
                botonCerrarTematicas.onClick.AddListener(CerrarSelectorTematicas);
            }

            if (botonConfirmarTematica != null)
            {
                botonConfirmarTematica.onClick.RemoveAllListeners();
                botonConfirmarTematica.onClick.AddListener(ConfirmarTematicaYContinuar);
            }
        }

        /// <summary>
        /// Abre el contenedor principal para elegir la temática del nuevo videojuego.
        /// Llamado desde GameHUDController al pulsar "+ Nuevo Juego".
        /// </summary>
        public void AbrirSelectorTematicas()
        {
            if (panelTematicasRoot != null)
            {
                panelTematicasRoot.SetActive(true);
            }

            if (panelTematicasCanvasGroup != null)
            {
                panelTematicasCanvasGroup.alpha = 1f;
                panelTematicasCanvasGroup.interactable = true;
                panelTematicasCanvasGroup.blocksRaycasts = true;
            }

            if (botonConfirmarTematica != null)
            {
                botonConfirmarTematica.interactable = _tematicaActualSeleccionada != null;
            }

            Debug.Log("[TematicasJuegos] Abriendo interfaz de selección de temática para Nuevo Juego.");
        }

        /// <summary>
        /// Cierra el contenedor de selección de temáticas.
        /// </summary>
        public void CerrarSelectorTematicas()
        {
            if (panelTematicasCanvasGroup != null)
            {
                panelTematicasCanvasGroup.alpha = 0f;
                panelTematicasCanvasGroup.interactable = false;
                panelTematicasCanvasGroup.blocksRaycasts = false;
            }

            if (panelTematicasRoot != null)
            {
                panelTematicasRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Selecciona una temática del catálogo por su índice.
        /// </summary>
        public void SeleccionarTematica(int indice)
        {
            if (catalogoTematicas == null || indice < 0 || indice >= catalogoTematicas.Length)
            {
                return;
            }

            _tematicaActualSeleccionada = catalogoTematicas[indice];

            if (tematicaSeleccionadaText != null)
            {
                tematicaSeleccionadaText.text = _tematicaActualSeleccionada.nombreTematica;
            }

            if (descripcionTematicaText != null)
            {
                descripcionTematicaText.text = _tematicaActualSeleccionada.descripcion;
            }

            if (botonConfirmarTematica != null)
            {
                botonConfirmarTematica.interactable = true;
            }

            Debug.Log($"[TematicasJuegos] Temática seleccionada: '{_tematicaActualSeleccionada.nombreTematica}'.");
        }

        /// <summary>
        /// Confirma la temática actual y notifica al siguiente paso del flujo de creación.
        /// </summary>
        public void ConfirmarTematicaYContinuar()
        {
            if (_tematicaActualSeleccionada == null)
            {
                return;
            }

            Debug.Log($"[TematicasJuegos] Temática confirmada: '{_tematicaActualSeleccionada.nombreTematica}'. Pasando a la siguiente etapa.");
            CerrarSelectorTematicas();
            OnTematicaConfirmada?.Invoke(_tematicaActualSeleccionada);
        }
    }
}
