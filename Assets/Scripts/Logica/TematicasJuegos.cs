using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla la interfaz de selección de Temática para un Nuevo Videojuego:
    /// - Muestra las 33 temáticas en un mosaico central de 4 columnas x 3 filas (12 por pestaña/página).
    /// - Permite cambiar de pestaña mediante flechas inferiores (< / >) y botones de pestaña.
    /// - Muestra desbloqueadas las temáticas en true, y en las que están en false muestra su coste (10 PTS)
    ///   permitiendo desbloquearlas con puntos de investigación.
    /// - Incluye los botones "Atrás" y "Siguiente" en la esquina inferior derecha.
    /// </summary>
    public class TematicasJuegos : MonoBehaviour
    {
        public const int ColumnasPorFila = 4;
        public const int FilasPorColumna = 3;
        public const int MosaicosPorPagina = ColumnasPorFila * FilasPorColumna; // 12 mosaicos por pestaña
        public const int CantidadTematicasInicialesAleatorias = 10;
        public const string MarcadorSetCompletoTematicas = "tematicas_set_completo";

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

        [Serializable]
        public class MosaicoTematicaUI
        {
            public GameObject rootObject;
            public Button botonMosaico;
            public Image fondoImage;
            public Outline bordeOutline;
            public Image franjaLateralImage;
            public TextMeshProUGUI nombreText;
            public TextMeshProUGUI descripcionText;
            public Image estadoBadgeFondo;
            public TextMeshProUGUI estadoCostoText;
        }

        [Header("Contenedor Principal de la Interfaz de Temáticas")]
        [SerializeField] private GameObject panelTematicasRoot;
        [SerializeField] private CanvasGroup panelTematicasCanvasGroup;

        [Header("Textos de Cabecera y Estado")]
        [SerializeField] private RectTransform contenedorTematicasParent;
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI subtituloPantallaText;
        [SerializeField] private TextMeshProUGUI tematicaSeleccionadaText;
        [SerializeField] private TextMeshProUGUI descripcionTematicaText;

        [Header("Mosaicos 4x3 (12 Tarjetas por Pestaña)")]
        [SerializeField] private MosaicoTematicaUI[] mosaicosUI = Array.Empty<MosaicoTematicaUI>();

        [Header("Paginación / Pestañas con Flechas Inferiores")]
        [SerializeField] private Button botonFlechaAnterior;
        [SerializeField] private Button botonFlechaSiguiente;
        [SerializeField] private TextMeshProUGUI indicadorPestanaText;
        [SerializeField] private Button[] botonesPestanas = Array.Empty<Button>();
        [SerializeField] private Image[] fondosPestanas = Array.Empty<Image>();
        [SerializeField] private TextMeshProUGUI[] textosPestanas = Array.Empty<TextMeshProUGUI>();

        [Header("Botones Inferiores Derecha (Atrás y Siguiente)")]
        [SerializeField] private Button botonCerrarTematicas;    // Botón "Atrás"
        [SerializeField] private Button botonConfirmarTematica;  // Botón "Siguiente"

        [Header("Catálogo de 33 Temáticas Disponibles")]
        [SerializeField] private DatosTematica[] catalogoTematicas = new DatosTematica[]
        {
            // Temática 1
            new DatosTematica(
                id: "accion_cyber",
                nombre: "Ciberpunk",
                desc: "Futuro distópico, implantes cibernéticos y megacorporaciones.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 2
            new DatosTematica(
                id: "fantasia_medieval",
                nombre: "Fantasía Medieval",
                desc: "Reinos antiguos, caballeros, dragones y magia arcana.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 3
            new DatosTematica(
                id: "terror_espacial",
                nombre: "Terror Espacial",
                desc: "Supervivencia en estaciones orbitales abandonadas y amenazas alienígenas.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 4
            new DatosTematica(
                id: "postapocaliptico",
                nombre: "Postapocalíptico",
                desc: "Mundo devastado por guerras, desastres naturales o pandemias.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 5
            new DatosTematica(
                id: "mechas",
                nombre: "Mechas",
                desc: "Batallas épicas con robots gigantes controlados por pilotos.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 6
            new DatosTematica(
                id: "fantasia_oscura",
                nombre: "Fantasía Oscura",
                desc: "Magia prohibida, maldiciones ancestrales y criaturas infernales.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 7
            new DatosTematica(
                id: "steampunk",
                nombre: "Steampunk",
                desc: "Tecnología de vapor, engranajes y una estética victoriana alternativa.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 8
            new DatosTematica(
                id: "magia_moderna",
                nombre: "Magia Moderna",
                desc: "Magia y lo oculto en el mundo contemporáneo.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 9
            new DatosTematica(
                id: "pandillas",
                nombre: "Pandillas",
                desc: "Combates urbanos, lealtad y dominio de las calles.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 10
            new DatosTematica(
                id: "mafia",
                nombre: "Mafia",
                desc: "Crimen organizado, poder y traición en las familias mafiosas.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 11
            new DatosTematica(
                id: "espionaje",
                nombre: "Espionaje",
                desc: "Misiones de infiltración, misterio y agentes secretos.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 12
            new DatosTematica(
                id: "terror_psicologico",
                nombre: "Terror Psicológico",
                desc: "Historias que exploran la mente humana y el terror psicológico.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 13
            new DatosTematica(
                id: "artes_marciales",
                nombre: "Artes Marciales",
                desc: "Combates cuerpo a cuerpo, honor y disciplina.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 14
            new DatosTematica(
                id: "apocalipsis_zombi",
                nombre: "Apocalipsis Zombi",
                desc: "Un mundo devastado por la infección zombie.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 15
            new DatosTematica(
                id: "horror_cosmico",
                nombre: "Horror Cósmico",
                desc: "Entidades lovecraftianas, locura y el terror de lo desconocido.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 16
            new DatosTematica(
                id: "piratas",
                nombre: "Piratas",
                desc: "Velas, tesoros y aventura en alta mar.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 17
            new DatosTematica(
                id: "futbol",
                nombre: "Fútbol",
                desc: "Partidos intensos, ligas profesionales, táctica en cancha y pasión por el gol.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 18
            new DatosTematica(
                id: "beisbol",
                nombre: "Béisbol",
                desc: "Duelos de pitcheo, cuadrangulares decisivos y estrategia en el diamante.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 19
            new DatosTematica(
                id: "tenis",
                nombre: "Tenis",
                desc: "Torneos de Grand Slam, saques potentes y duelos de precisión en distintas superficies.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 20
            new DatosTematica(
                id: "baloncesto",
                nombre: "Baloncesto",
                desc: "Clavadas espectaculares, triples sobre la bocina y ritmo vertiginoso en la duela.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 21
            new DatosTematica(
                id: "vida_escolar_academia",
                nombre: "Vida Escolar / Academia",
                desc: "Clases, clubes estudiantiles, amistades, exámenes y misterios dentro del campus.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 22
            new DatosTematica(
                id: "segunda_guerra_mundial",
                nombre: "Segunda Guerra Mundial",
                desc: "Batallas históricas por tierra, mar y aire en los frentes más decisivos del siglo XX.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 23
            new DatosTematica(
                id: "carreras_callejeras",
                nombre: "Carreras Callejeras",
                desc: "Velocidad clandestina nocturna, personalización de autos, derrapes y persecuciones.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 24
            new DatosTematica(
                id: "exploracion_espacial",
                nombre: "Exploración Espacial",
                desc: "Viajes interestelares, descubrimiento de planetas desconocidos y colonización galáctica.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 25
            new DatosTematica(
                id: "guerra_moderna",
                nombre: "Guerra Moderna",
                desc: "Operaciones tácticas contemporáneas, armamento avanzado y conflictos geopolíticos.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 26
            new DatosTematica(
                id: "construccion_ciudades",
                nombre: "Construcción de Ciudades",
                desc: "Planificación urbana, redes de transporte, economía municipal y bienestar ciudadano.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 27
            new DatosTematica(
                id: "romance",
                nombre: "Romance",
                desc: "Relaciones profundas, decisiones emocionales y vínculos inolvidables entre personajes.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 28
            new DatosTematica(
                id: "drama",
                nombre: "Drama",
                desc: "Conflictos humanos intensos, dilemas morales y narrativas cargadas de emoción.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 29
            new DatosTematica(
                id: "automovilismo_profesional_circuitos",
                nombre: "Automovilismo Profesional / Circuitos",
                desc: "Campeonatos oficiales en pista, telemetría, paradas en pits y conducción de alta precisión.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 30
            new DatosTematica(
                id: "dinosaurios",
                nombre: "Dinosaurios",
                desc: "Supervivencia prehistórica, bestias colosales, parques jurásicos y exploración salvaje.",
                costoPts: 10,
                desbloqueada: false
            ),

            // Temática 31
            new DatosTematica(
                id: "samurais",
                nombre: "Samuráis",
                desc: "Duelos de katana, código bushido, honor feudal y batallas en el Japón antiguo.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 32
            new DatosTematica(
                id: "ninjas",
                nombre: "Ninjas",
                desc: "Sigilo en las sombras, acrobacias letales, shurikens e infiltración nocturna.",
                costoPts: 10,
                desbloqueada: true
            ),

            // Temática 33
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
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private GenerosJuegos generosJuegos;

        private DatosTematica _tematicaActualSeleccionada;
        private int _indiceTematicaSeleccionada = -1;
        private int _paginaActual = 0;

        public bool TienePanelAsignado => panelTematicasRoot != null;
        public bool EstaAbierto => panelTematicasRoot != null && panelTematicasRoot.activeSelf;
        public DatosTematica TematicaActualSeleccionada => _tematicaActualSeleccionada;
        public int PaginaActual => _paginaActual;
        public int TotalPaginas => (catalogoTematicas != null && catalogoTematicas.Length > 0)
            ? Mathf.CeilToInt(catalogoTematicas.Length / (float)MosaicosPorPagina)
            : 1;

        /// <summary>
        /// Evento que se dispara cuando el jugador presiona "Siguiente" con una temática confirmada.
        /// </summary>
        public event Action<DatosTematica> OnTematicaConfirmada;

        private void Awake()
        {
            CapturarEstadoDesbloqueoInicial();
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
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>();
            }

            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }

            OrdenarCatalogoDesbloqueadasPrimero();
            ConfigurarBotonesBase();
            CerrarSelectorTematicas();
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
            if (botonCerrarTematicas != null)
            {
                botonCerrarTematicas.onClick.RemoveAllListeners();
                botonCerrarTematicas.onClick.AddListener(VolverAMenuProyectosDesdeTematicas);
            }

            if (botonConfirmarTematica != null)
            {
                botonConfirmarTematica.onClick.RemoveAllListeners();
                botonConfirmarTematica.onClick.AddListener(ConfirmarTematicaYContinuar);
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
                    MosaicoTematicaUI tile = mosaicosUI[i];
                    if (tile != null && tile.botonMosaico != null)
                    {
                        tile.botonMosaico.onClick.RemoveAllListeners();
                        tile.botonMosaico.onClick.AddListener(() => OnMosaicoClicked(localIndex));
                    }
                }
            }
        }

        /// <summary>
        /// Abre la interfaz de mosaicos 4x3 para elegir la temática del nuevo videojuego.
        /// </summary>
        public void AbrirSelectorTematicas()
        {
            if (panelTematicasRoot != null)
            {
                panelTematicasRoot.SetActive(true);
                MenuThemeController.ExpandirModalEscenaAPantallaCompleta(panelTematicasRoot, "TematicasMainCard_Panel", themeController);
            }

            if (panelTematicasCanvasGroup != null)
            {
                panelTematicasCanvasGroup.alpha = 1f;
                panelTematicasCanvasGroup.interactable = true;
                panelTematicasCanvasGroup.blocksRaycasts = true;
            }

            OrdenarCatalogoDesbloqueadasPrimero();

            // Si no hay temática seleccionada o quedó bloqueada, preseleccionar la primera desbloqueada
            if ((_tematicaActualSeleccionada == null || !_tematicaActualSeleccionada.desbloqueadaPorDefecto) && catalogoTematicas != null)
            {
                _indiceTematicaSeleccionada = -1;
                _tematicaActualSeleccionada = null;
                for (int i = 0; i < catalogoTematicas.Length; i++)
                {
                    if (catalogoTematicas[i] != null && catalogoTematicas[i].desbloqueadaPorDefecto)
                    {
                        _indiceTematicaSeleccionada = i;
                        _tematicaActualSeleccionada = catalogoTematicas[i];
                        break;
                    }
                }
            }

            IrAPagina(_paginaActual);
            ActualizarResumenSeleccion();
            Debug.Log("[TematicasJuegos] Abriendo interfaz de selección de temática (mosaico 4x3).");
        }

        /// <summary>
        /// Cierra el contenedor de selección de temáticas (Botón "Atrás").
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

        private void VolverAMenuProyectosDesdeTematicas()
        {
            CerrarSelectorTematicas();

            InterfazMenuProyectos menuProyectos = GetComponent<InterfazMenuProyectos>()
                ?? FindAnyObjectByType<InterfazMenuProyectos>(FindObjectsInactive.Include);
            if (menuProyectos != null)
            {
                menuProyectos.AbrirMenuProyectos();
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
        /// Actualiza los 12 mosaicos (4x3) de la pestaña actual y el indicador de pestañas
        /// utilizando la plantilla centralizada GameCreationModalPalette de MenuThemeController.
        /// </summary>
        public void RefrescarMosaicosDePaginaActual()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);

            if (tituloPantallaText != null)
            {
                tituloPantallaText.text = "Elige la temática de tu juego";
                tituloPantallaText.color = palette.headerTitleColor;
            }

            TendenciasMercado tendencias = TendenciasMercado.ObtenerInstanciaGlobal();
            if (tendencias != null && !tendencias.TieneOlaActiva) tendencias.AsegurarOlaInicial(emitirNoticia: false);

            if (subtituloPantallaText != null)
            {
                string resumenTrend = tendencias != null ? tendencias.ConstruirResumenCortoBarraTematicas() : "";
                subtituloPantallaText.text = !string.IsNullOrEmpty(resumenTrend)
                    ? resumenTrend
                    : "Elige la temática adecuada que quieres para tu próximo videojuego";
                subtituloPantallaText.color = !string.IsNullOrEmpty(resumenTrend)
                    ? palette.topAccentStripColor
                    : palette.headerSubtitleColor;
            }

            int inicio = _paginaActual * MosaicosPorPagina;
            int totalTematicas = catalogoTematicas != null ? catalogoTematicas.Length : 0;

            if (mosaicosUI != null)
            {
                for (int i = 0; i < mosaicosUI.Length; i++)
                {
                    MosaicoTematicaUI tile = mosaicosUI[i];
                    if (tile == null || tile.rootObject == null) continue;

                    int globalIndex = inicio + i;
                    if (globalIndex >= totalTematicas)
                    {
                        tile.rootObject.SetActive(false);
                        continue;
                    }

                    tile.rootObject.SetActive(true);
                    DatosTematica datos = catalogoTematicas[globalIndex];
                    bool desbloqueada = datos.desbloqueadaPorDefecto;
                    bool esSeleccionada = (globalIndex == _indiceTematicaSeleccionada) && desbloqueada;
                    EstadoTendenciaItem estTrend = tendencias != null
                        ? tendencias.ObtenerEstadoTematica(datos.idTematica)
                        : EstadoTendenciaItem.Normal;

                    if (tile.nombreText != null)
                    {
                        tile.nombreText.text = datos.nombreTematica;
                    }

                    if (tile.descripcionText != null)
                    {
                        tile.descripcionText.text = datos.descripcion;
                    }

                    if (tile.estadoCostoText != null)
                    {
                        if (esSeleccionada)
                        {
                            tile.estadoCostoText.text = estTrend == EstadoTendenciaItem.EnTendencia
                                ? "SELECCIONADA • EN TENDENCIA (+20%)"
                                : (estTrend == EstadoTendenciaItem.Saturado ? "SELECCIONADA • SATURADO (-18%)" : "SELECCIONADA");
                        }
                        else if (desbloqueada)
                        {
                            tile.estadoCostoText.text = estTrend == EstadoTendenciaItem.EnTendencia
                                ? "EN TENDENCIA (+20% VENTAS)"
                                : (estTrend == EstadoTendenciaItem.Saturado ? "SATURADO (-18% VENTAS)" : "DISPONIBLE");
                        }
                        else
                        {
                            tile.estadoCostoText.text = estTrend == EstadoTendenciaItem.EnTendencia
                                ? "INVESTIGAR I+D • EN TENDENCIA"
                                : "INVESTIGAR EN I+D";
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
                        tile.estadoCostoText,
                        desbloqueada,
                        esSeleccionada);

                    if (estTrend == EstadoTendenciaItem.EnTendencia)
                    {
                        if (tile.franjaLateralImage != null) tile.franjaLateralImage.color = PotenciaGraficaHardware.ColorVerde;
                        if (tile.estadoCostoText != null && !esSeleccionada) tile.estadoCostoText.color = PotenciaGraficaHardware.ColorVerde;
                    }
                    else if (estTrend == EstadoTendenciaItem.Saturado)
                    {
                        if (tile.franjaLateralImage != null) tile.franjaLateralImage.color = PotenciaGraficaHardware.ColorRojo;
                        if (tile.estadoCostoText != null && !esSeleccionada) tile.estadoCostoText.color = PotenciaGraficaHardware.ColorRojo;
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
            if (catalogoTematicas == null || globalIndex < 0 || globalIndex >= catalogoTematicas.Length)
            {
                return;
            }

            DatosTematica datos = catalogoTematicas[globalIndex];
            if (!datos.desbloqueadaPorDefecto)
            {
                if (tematicaSeleccionadaText != null)
                {
                    tematicaSeleccionadaText.text = $"'{datos.nombreTematica}' bloqueada — Investígala en el Laboratorio I+D";
                }
                return;
            }

            SeleccionarTematica(globalIndex);
        }

        public DatosTematica[] CatalogoTematicas => catalogoTematicas;

        /// <summary>
        /// Desbloquea permanentemente una temática por su ID (invocado por SistemaInvestigacion al terminar I+D).
        /// </summary>
        public bool DesbloquearTematicaPorId(string idTematica)
        {
            if (catalogoTematicas == null || string.IsNullOrWhiteSpace(idTematica)) return false;
            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                if (catalogoTematicas[i] != null &&
                    string.Equals(catalogoTematicas[i].idTematica, idTematica, StringComparison.OrdinalIgnoreCase))
                {
                    catalogoTematicas[i].desbloqueadaPorDefecto = true;
                    OrdenarCatalogoDesbloqueadasPrimero();
                    if (EstaAbierto) RefrescarMosaicosDePaginaActual();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Selecciona una temática desbloqueada del catálogo por su índice global.
        /// </summary>
        public void SeleccionarTematica(int indiceGlobal)
        {
            if (catalogoTematicas == null || indiceGlobal < 0 || indiceGlobal >= catalogoTematicas.Length)
            {
                return;
            }

            DatosTematica candidata = catalogoTematicas[indiceGlobal];
            if (candidata == null || !candidata.desbloqueadaPorDefecto)
            {
                return;
            }

            _indiceTematicaSeleccionada = indiceGlobal;
            _tematicaActualSeleccionada = candidata;

            ActualizarResumenSeleccion();
            RefrescarMosaicosDePaginaActual();

            Debug.Log($"[TematicasJuegos] Temática seleccionada: '{_tematicaActualSeleccionada.nombreTematica}'.");
        }

        /// <summary>
        /// Preselecciona una temática por su ID (usado por Secuelas y Remakes) y enfoca su página.
        /// Si estaba bloqueada en el catálogo actual (ej. partida legacy), permite igualmente fijarla.
        /// </summary>
        public bool SeleccionarTematicaPorId(string idTematica)
        {
            if (catalogoTematicas == null || string.IsNullOrWhiteSpace(idTematica)) return false;

            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                DatosTematica t = catalogoTematicas[i];
                if (t != null && string.Equals(t.idTematica, idTematica, StringComparison.OrdinalIgnoreCase))
                {
                    _indiceTematicaSeleccionada = i;
                    _tematicaActualSeleccionada = t;
                    _paginaActual = i / Mathf.Max(1, MosaicosPorPagina);
                    ActualizarResumenSeleccion();
                    RefrescarMosaicosDePaginaActual();
                    return true;
                }
            }
            return false;
        }

        private void ActualizarResumenSeleccion()
        {
            if (tematicaSeleccionadaText != null)
            {
                tematicaSeleccionadaText.text = _tematicaActualSeleccionada != null
                    ? $"Temática elegida: {_tematicaActualSeleccionada.nombreTematica}"
                    : "Ninguna temática seleccionada";
            }

            if (descripcionTematicaText != null && _tematicaActualSeleccionada != null)
            {
                descripcionTematicaText.text = _tematicaActualSeleccionada.descripcion;
            }

            if (botonConfirmarTematica != null)
            {
                botonConfirmarTematica.interactable = _tematicaActualSeleccionada != null;
            }
        }

        private Dictionary<string, bool> _estadoDesbloqueoInicialPorId;

        private void CapturarEstadoDesbloqueoInicial()
        {
            if (_estadoDesbloqueoInicialPorId != null || catalogoTematicas == null) return;
            _estadoDesbloqueoInicialPorId = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                if (catalogoTematicas[i] != null && !string.IsNullOrWhiteSpace(catalogoTematicas[i].idTematica))
                {
                    _estadoDesbloqueoInicialPorId[catalogoTematicas[i].idTematica] = catalogoTematicas[i].desbloqueadaPorDefecto;
                }
            }
        }

        private int BuscarIndiceDeTematica(DatosTematica objetivo)
        {
            if (catalogoTematicas == null || objetivo == null) return -1;
            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                if (catalogoTematicas[i] == objetivo ||
                    (catalogoTematicas[i] != null && string.Equals(catalogoTematicas[i].idTematica, objetivo.idTematica, StringComparison.OrdinalIgnoreCase)))
                {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Ordena el catálogo colocando SIEMPRE primero las temáticas desbloqueadas (1..N)
        /// y después las bloqueadas, evitando que aparezcan dispersas entre pestañas.
        /// No modifica ningún ID ni rompe sinergias o compatibilidades.
        /// </summary>
        public void OrdenarCatalogoDesbloqueadasPrimero()
        {
            if (catalogoTematicas == null || catalogoTematicas.Length <= 1) return;

            DatosTematica prevSel = _tematicaActualSeleccionada;

            Array.Sort(catalogoTematicas, (a, b) =>
            {
                if (ReferenceEquals(a, b)) return 0;
                if (a == null) return 1;
                if (b == null) return -1;

                int cmpDesb = b.desbloqueadaPorDefecto.CompareTo(a.desbloqueadaPorDefecto);
                if (cmpDesb != 0) return cmpDesb;

                return string.Compare(a.nombreTematica, b.nombreTematica, StringComparison.CurrentCultureIgnoreCase);
            });

            if (prevSel != null)
            {
                int idx = BuscarIndiceDeTematica(prevSel);
                _indiceTematicaSeleccionada = idx;
                _tematicaActualSeleccionada = idx >= 0 ? catalogoTematicas[idx] : null;
            }
        }

        /// <summary>
        /// Para cada partida nueva selecciona aleatoriamente 10 temáticas desbloqueadas,
        /// bloquea las demás (requieren PTS para desbloquearse) y las ordena poniendo
        /// las 10 desbloqueadas primero (posiciones 1 a 10 en la Pestaña 1).
        /// </summary>
        public void GenerarDesbloqueosAleatoriosNuevaPartida(int cantidadInicial = CantidadTematicasInicialesAleatorias)
        {
            CapturarEstadoDesbloqueoInicial();
            if (catalogoTematicas == null || catalogoTematicas.Length == 0) return;

            int total = catalogoTematicas.Length;
            int objetivo = Mathf.Clamp(cantidadInicial, 1, total);

            int[] indices = new int[total];
            for (int i = 0; i < total; i++)
            {
                indices[i] = i;
                if (catalogoTematicas[i] != null)
                {
                    catalogoTematicas[i].desbloqueadaPorDefecto = false;
                    if (catalogoTematicas[i].costoInvestigacionDesbloqueo <= 0)
                    {
                        catalogoTematicas[i].costoInvestigacionDesbloqueo = 10;
                    }
                }
            }

            // Fisher-Yates con semilla única por partida nueva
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
                DatosTematica t = catalogoTematicas[indices[i]];
                if (t != null)
                {
                    t.desbloqueadaPorDefecto = true;
                }
            }

            _indiceTematicaSeleccionada = -1;
            _tematicaActualSeleccionada = null;
            _paginaActual = 0;

            OrdenarCatalogoDesbloqueadasPrimero();
            if (EstaAbierto)
            {
                RefrescarMosaicosDePaginaActual();
            }
        }

        public void ReiniciarDesbloqueosPorDefecto()
        {
            CapturarEstadoDesbloqueoInicial();
            if (catalogoTematicas == null || _estadoDesbloqueoInicialPorId == null) return;
            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                DatosTematica t = catalogoTematicas[i];
                if (t != null && !string.IsNullOrWhiteSpace(t.idTematica) &&
                    _estadoDesbloqueoInicialPorId.TryGetValue(t.idTematica, out bool inicial))
                {
                    t.desbloqueadaPorDefecto = inicial;
                }
            }
            _indiceTematicaSeleccionada = -1;
            _tematicaActualSeleccionada = null;
            _paginaActual = 0;
            OrdenarCatalogoDesbloqueadasPrimero();
        }

        public List<string> ObtenerIdsTematicasDesbloqueadasExtra()
        {
            CapturarEstadoDesbloqueoInicial();
            List<string> ids = new List<string>();
            if (catalogoTematicas == null) return ids;

            // Guardar el conjunto completo de temáticas desbloqueadas de esta partida (10 aleatorias + investigadas)
            ids.Add(MarcadorSetCompletoTematicas);
            for (int i = 0; i < catalogoTematicas.Length; i++)
            {
                if (catalogoTematicas[i] != null && catalogoTematicas[i].desbloqueadaPorDefecto &&
                    !string.IsNullOrWhiteSpace(catalogoTematicas[i].idTematica))
                {
                    ids.Add($"tematica_{catalogoTematicas[i].idTematica}");
                }
            }
            return ids;
        }

        public void CargarTematicasDesbloqueadasExtra(IEnumerable<string> ids)
        {
            CapturarEstadoDesbloqueoInicial();
            if (catalogoTematicas == null) return;

            bool esSetCompleto = false;
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (ids != null)
            {
                foreach (string id in ids)
                {
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string limpio = id.Trim();
                    if (string.Equals(limpio, MarcadorSetCompletoTematicas, StringComparison.OrdinalIgnoreCase))
                    {
                        esSetCompleto = true;
                    }
                    else if (limpio.StartsWith("tematica_", StringComparison.OrdinalIgnoreCase))
                    {
                        set.Add(limpio.Substring("tematica_".Length));
                    }
                }
            }

            if (esSetCompleto && set.Count > 0)
            {
                for (int i = 0; i < catalogoTematicas.Length; i++)
                {
                    if (catalogoTematicas[i] != null)
                    {
                        catalogoTematicas[i].desbloqueadaPorDefecto = set.Contains(catalogoTematicas[i].idTematica);
                    }
                }
            }
            else
            {
                ReiniciarDesbloqueosPorDefecto();
                for (int i = 0; i < catalogoTematicas.Length; i++)
                {
                    if (catalogoTematicas[i] != null && set.Contains(catalogoTematicas[i].idTematica))
                    {
                        catalogoTematicas[i].desbloqueadaPorDefecto = true;
                    }
                }
            }

            _indiceTematicaSeleccionada = -1;
            _tematicaActualSeleccionada = null;
            _paginaActual = 0;
            OrdenarCatalogoDesbloqueadasPrimero();
        }

        /// <summary>
        /// Botón "Siguiente": confirma la temática actual y avanza a la futura pantalla de Géneros.
        /// </summary>
        public void ConfirmarTematicaYContinuar()
        {
            if (_tematicaActualSeleccionada == null)
            {
                return;
            }

            DatosTematica confirmada = _tematicaActualSeleccionada;
            Debug.Log($"[TematicasJuegos] Temática confirmada: '{confirmada.nombreTematica}'. Avanzando a selección de género.");
            CerrarSelectorTematicas();
            OnTematicaConfirmada?.Invoke(confirmada);

            if (generosJuegos != null && generosJuegos.TienePanelAsignado)
            {
                generosJuegos.AbrirSelectorGeneros();
            }
            else if (gameHudController != null)
            {
                gameHudController.OpenFeatureModal(
                    "Géneros de Videojuego",
                    $"Temática seleccionada: {confirmada.nombreTematica}.\nLa interfaz de selección de Género (GenerosJuegos.cs) se conectará en el siguiente paso.");
            }
        }
    }
}
