using System;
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

            ConfigurarBotonesBase();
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
                botonCerrarTematicas.onClick.AddListener(CerrarSelectorTematicas);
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
            }

            if (panelTematicasCanvasGroup != null)
            {
                panelTematicasCanvasGroup.alpha = 1f;
                panelTematicasCanvasGroup.interactable = true;
                panelTematicasCanvasGroup.blocksRaycasts = true;
            }

            // Si no hay temática seleccionada aún, preseleccionar la primera desbloqueada
            if (_tematicaActualSeleccionada == null && catalogoTematicas != null)
            {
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
        /// Actualiza los 12 mosaicos (4x3) de la pestaña actual y el indicador de pestañas.
        /// </summary>
        public void RefrescarMosaicosDePaginaActual()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;

            Color colPanel = theme != null ? theme.secondary30Panel : new Color32(29, 45, 68, 255);
            Color colSurface = theme != null ? theme.secondary30Surface : new Color32(38, 59, 89, 255);
            Color colHover = theme != null ? theme.secondary30Hover : new Color32(52, 80, 118, 255);
            Color colPressed = theme != null ? theme.secondary30Pressed : new Color32(18, 28, 46, 255);
            Color colBorder = theme != null ? theme.secondary30Border : new Color32(68, 100, 130, 255);
            Color colAccent = theme != null ? theme.tertiary10Accent : new Color32(245, 158, 11, 255);
            Color colAccentHover = theme != null ? theme.tertiary10Hover : new Color32(251, 191, 36, 255);
            Color colTextPrimary = theme != null ? theme.textOnSecondary30Primary : new Color32(248, 250, 252, 255);
            Color colTextMuted = theme != null ? theme.textOnSecondary30Muted : new Color32(180, 198, 216, 255);
            Color colTextOnAccent = theme != null ? theme.textOnTertiary10Primary : new Color32(13, 19, 33, 255);
            Color colPrimaryBg = theme != null ? theme.primary60Background : new Color32(13, 19, 33, 255);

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

                    if (tile.nombreText != null)
                    {
                        tile.nombreText.text = datos.nombreTematica;
                        tile.nombreText.color = desbloqueada ? colTextPrimary : colTextMuted;
                    }

                    if (tile.descripcionText != null)
                    {
                        tile.descripcionText.text = datos.descripcion;
                        tile.descripcionText.color = colTextMuted;
                    }

                    if (tile.bordeOutline != null)
                    {
                        tile.bordeOutline.effectColor = esSeleccionada ? colAccent : colBorder;
                        tile.bordeOutline.effectDistance = esSeleccionada ? new Vector2(2.5f, -2.5f) : new Vector2(1.5f, -1.5f);
                    }

                    if (tile.franjaLateralImage != null)
                    {
                        tile.franjaLateralImage.color = desbloqueada ? colAccent : colBorder;
                    }

                    if (tile.estadoBadgeFondo != null)
                    {
                        if (esSeleccionada)
                        {
                            tile.estadoBadgeFondo.color = colAccent;
                        }
                        else if (desbloqueada)
                        {
                            tile.estadoBadgeFondo.color = colPrimaryBg;
                        }
                        else
                        {
                            tile.estadoBadgeFondo.color = colPanel;
                        }
                    }

                    if (tile.estadoCostoText != null)
                    {
                        if (esSeleccionada)
                        {
                            tile.estadoCostoText.text = "SELECCIONADA";
                            tile.estadoCostoText.color = colTextOnAccent;
                        }
                        else if (desbloqueada)
                        {
                            tile.estadoCostoText.text = "DESBLOQUEADA";
                            tile.estadoCostoText.color = colAccent;
                        }
                        else
                        {
                            tile.estadoCostoText.text = $"COSTE: {datos.costoInvestigacionDesbloqueo} PTS";
                            tile.estadoCostoText.color = colAccent;
                        }
                    }

                    if (tile.botonMosaico != null)
                    {
                        if (tile.fondoImage != null) tile.fondoImage.color = Color.white;
                        ColorBlock cb = tile.botonMosaico.colors;
                        cb.normalColor = esSeleccionada ? colHover : (desbloqueada ? colSurface : colPanel);
                        cb.highlightedColor = colHover;
                        cb.pressedColor = colPressed;
                        cb.selectedColor = esSeleccionada ? colHover : colSurface;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.1f;
                        tile.botonMosaico.colors = cb;
                    }
                }
            }

            if (indicadorPestanaText != null)
            {
                indicadorPestanaText.text = $"PESTAÑA {_paginaActual + 1} / {TotalPaginas}";
            }

            if (botonesPestanas != null)
            {
                for (int t = 0; t < botonesPestanas.Length; t++)
                {
                    bool activa = (t == _paginaActual);
                    if (fondosPestanas != null && t < fondosPestanas.Length && fondosPestanas[t] != null)
                    {
                        fondosPestanas[t].color = Color.white;
                    }
                    if (botonesPestanas[t] != null)
                    {
                        ColorBlock cb = botonesPestanas[t].colors;
                        cb.normalColor = activa ? colAccent : colSurface;
                        cb.highlightedColor = activa ? colAccentHover : colHover;
                        cb.pressedColor = colPressed;
                        cb.selectedColor = activa ? colAccent : colSurface;
                        cb.colorMultiplier = 1f;
                        botonesPestanas[t].colors = cb;
                    }
                    if (textosPestanas != null && t < textosPestanas.Length && textosPestanas[t] != null)
                    {
                        textosPestanas[t].color = activa ? colTextOnAccent : colTextPrimary;
                    }
                }
            }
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
                int costo = Mathf.Max(0, datos.costoInvestigacionDesbloqueo);
                if (studioHudController != null && studioHudController.TrySpendResearchPoints(costo))
                {
                    datos.desbloqueadaPorDefecto = true;
                    Debug.Log($"[TematicasJuegos] Temática '{datos.nombreTematica}' desbloqueada por {costo} PTS de investigación.");
                }
                else
                {
                    if (tematicaSeleccionadaText != null)
                    {
                        tematicaSeleccionadaText.text = $"Requiere {costo} PTS para desbloquear '{datos.nombreTematica}'";
                    }
                    return;
                }
            }

            SeleccionarTematica(globalIndex);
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
