using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla exclusivamente el diseño y comportamiento visual de la interfaz
    /// de Dimensión (2D, 2.5D y 3D en la parte superior) y Estilos Visuales (mosaicos cuadrados
    /// centrados de izquierda a derecha), consumiendo la lógica pura de DimensionEstiloVisual.cs.
    /// </summary>
    public class InterfazDimensionVisual : MonoBehaviour
    {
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

        [Header("Contenedor Principal de la Interfaz")]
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
        [SerializeField] private Button botonVolverAGeneros;
        [SerializeField] private Button botonConfirmarEstilo;

        [Header("Referencias del Sistema y Lógica")]
        [SerializeField] private DimensionEstiloVisual logicaDimension;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private InterfazNombreJuego interfazNombreJuego;

        public bool TienePanelAsignado => panelDimensionRoot != null;
        public bool EstaAbierto => panelDimensionRoot != null && panelDimensionRoot.activeSelf;

        private void Awake()
        {
            ResolverReferencias();
            ConfigurarBotonesUI();
            CerrarSelectorDimensionYEstilo();
        }

        private void OnEnable()
        {
            ResolverReferencias();

            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged += HandleDateChanged;
            }

            if (logicaDimension != null)
            {
                logicaDimension.OnDimensionCambiada += HandleDimensionCambiada;
                logicaDimension.OnEstiloVisualCambiado += HandleEstiloVisualCambiado;
                logicaDimension.SincronizarDesbloqueosPorAno(ObtenerAnoActual());
            }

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

            if (logicaDimension != null)
            {
                logicaDimension.OnDimensionCambiada -= HandleDimensionCambiada;
                logicaDimension.OnEstiloVisualCambiado -= HandleEstiloVisualCambiado;
            }
        }

        private void ResolverReferencias()
        {
            if (logicaDimension == null)
            {
                logicaDimension = GetComponent<DimensionEstiloVisual>() ?? FindAnyObjectByType<DimensionEstiloVisual>();
            }

            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>();
            }

            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }

            if (interfazNombreJuego == null)
            {
                interfazNombreJuego = GetComponent<InterfazNombreJuego>() ?? FindAnyObjectByType<InterfazNombreJuego>();
            }
        }

        private int ObtenerAnoActual()
        {
            if (timeControlManager != null)
            {
                return timeControlManager.CurrentYear;
            }

            return logicaDimension != null ? logicaDimension.AnoActualJuego : 2000;
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefrescarInterfazCompleta();
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (logicaDimension != null && logicaDimension.SincronizarDesbloqueosPorAno(year) && EstaAbierto)
            {
                RefrescarInterfazCompleta();
            }
        }

        private void HandleDimensionCambiada(
            DimensionEstiloVisual.DatosDimension dimension,
            IReadOnlyList<DimensionEstiloVisual.DatosEstiloVisual> estilos)
        {
            RefrescarInterfazCompleta();
        }

        private void HandleEstiloVisualCambiado(DimensionEstiloVisual.DatosEstiloVisual estilo)
        {
            RefrescarInterfazCompleta();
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
                        btnUI.botonDimension.onClick.AddListener(() =>
                        {
                            if (logicaDimension != null)
                            {
                                logicaDimension.SeleccionarDimensionPorIndice(index);
                            }
                        });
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
                botonConfirmarEstilo.onClick.AddListener(ConfirmarDimensionYAvanzarANombre);
            }
        }

        /// <summary>
        /// Botón "Siguiente": confirma la Dimensión y Estilo Visual seleccionados,
        /// cierra esta interfaz y abre la interfaz individual de Elección de Nombre.
        /// </summary>
        public void ConfirmarDimensionYAvanzarANombre()
        {
            ResolverReferencias();

            if (logicaDimension != null)
            {
                if (logicaDimension.EstiloVisualActualSeleccionado == null ||
                    !logicaDimension.EstaDisponiblePorEpoca(logicaDimension.EstiloVisualActualSeleccionado, ObtenerAnoActual()))
                {
                    return;
                }

                logicaDimension.ConfirmarDimensionYEstilo();
            }

            CerrarSelectorDimensionYEstilo();

            if (interfazNombreJuego != null && interfazNombreJuego.TienePanelAsignado)
            {
                interfazNombreJuego.AbrirSelectorNombreJuego();
            }
        }

        /// <summary>
        /// Abre el contenedor de la interfaz de Dimensión y Estilo Visual.
        /// </summary>
        public void AbrirSelectorDimensionYEstilo()
        {
            ResolverReferencias();

            if (logicaDimension != null)
            {
                logicaDimension.SincronizarDesbloqueosPorAno(ObtenerAnoActual());
                if (logicaDimension.DatosDimensionActual == null)
                {
                    logicaDimension.SeleccionarDimension(TipoDimension.Dimension2D);
                }
            }

            if (panelDimensionRoot != null)
            {
                panelDimensionRoot.SetActive(true);
                MenuThemeController.ExpandirModalEscenaAPantallaCompleta(panelDimensionRoot, "DimensionMainCard_Panel", themeController);
            }

            if (panelDimensionCanvasGroup != null)
            {
                panelDimensionCanvasGroup.alpha = 1f;
                panelDimensionCanvasGroup.interactable = true;
                panelDimensionCanvasGroup.blocksRaycasts = true;
            }

            RefrescarInterfazCompleta();
        }

        /// <summary>
        /// Cierra el contenedor de la interfaz de Dimensión y Estilo Visual.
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
        /// Botón "Atrás": cierra esta interfaz y devuelve al jugador a la interfaz de Géneros.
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

        private void OnMosaicoEstiloClicked(int indiceEnDimension)
        {
            if (logicaDimension == null)
            {
                return;
            }

            IReadOnlyList<DimensionEstiloVisual.DatosEstiloVisual> estilos = logicaDimension.EstilosDeDimensionActual;
            if (estilos == null || indiceEnDimension < 0 || indiceEnDimension >= estilos.Count)
            {
                return;
            }

            DimensionEstiloVisual.DatosEstiloVisual estilo = estilos[indiceEnDimension];
            if (estilo == null)
            {
                return;
            }

            int anoActual = ObtenerAnoActual();
            if (!logicaDimension.EstaDisponiblePorEpoca(estilo, anoActual))
            {
                if (detalleMultiplicadoresText != null)
                {
                    detalleMultiplicadoresText.text =
                        $"Bloqueado por época: '{estilo.nombreEstilo}' se desbloqueará en el año {estilo.anoDisponible} (Año actual: {anoActual}).";
                }
                return;
            }

            logicaDimension.SeleccionarEstiloDeDimensionActualPorIndice(indiceEnDimension);
        }

        /// <summary>
        /// Actualiza visualmente los 3 botones superiores de Dimensión, los mosaicos cuadrados centrales
        /// y los textos de cabecera/pie respetando el tema activo 60-30-10.
        /// </summary>
        public void RefrescarInterfazCompleta()
        {
            ResolverReferencias();
            if (logicaDimension == null)
            {
                return;
            }

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);

            if (tituloPantallaText != null)
            {
                tituloPantallaText.color = palette.headerTitleColor;
            }
            if (subtituloPantallaText != null)
            {
                subtituloPantallaText.color = palette.headerSubtitleColor;
            }

            TipoDimension dimActiva = logicaDimension.DimensionActualSeleccionada;
            DimensionEstiloVisual.DatosDimension datosDimActiva = logicaDimension.DatosDimensionActual;
            DimensionEstiloVisual.DatosEstiloVisual estiloActivo = logicaDimension.EstiloVisualActualSeleccionado;
            IReadOnlyList<DimensionEstiloVisual.DatosEstiloVisual> estilosDeDim = logicaDimension.EstilosDeDimensionActual;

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
                    DimensionEstiloVisual.DatosDimension datosDim = logicaDimension.ObtenerDatosDimension(tipo);
                    bool esActiva = tipo == dimActiva;

                    if (btnUI.tituloText != null && datosDim != null)
                    {
                        btnUI.tituloText.text = datosDim.nombreDimension.ToUpperInvariant();
                        btnUI.tituloText.color = esActiva ? palette.paginationActiveText : palette.cardUnlockedTitleText;
                    }

                    if (btnUI.subtituloText != null && datosDim != null)
                    {
                        btnUI.subtituloText.text = datosDim.subtituloDimension;
                        btnUI.subtituloText.color = esActiva
                            ? new Color(palette.paginationActiveText.r, palette.paginationActiveText.g, palette.paginationActiveText.b, 0.88f)
                            : palette.cardUnlockedDescText;
                    }

                    if (btnUI.fondoImage != null)
                    {
                        btnUI.fondoImage.color = Color.white;
                    }

                    if (btnUI.botonDimension != null)
                    {
                        ColorBlock cb = btnUI.botonDimension.colors;
                        cb.normalColor = esActiva ? palette.paginationActiveBg : palette.cardUnlockedBg;
                        cb.highlightedColor = esActiva ? palette.paginationActiveHover : palette.cardUnlockedHoverBg;
                        cb.pressedColor = palette.cardUnlockedPressedBg;
                        cb.selectedColor = esActiva ? palette.paginationActiveBg : palette.cardUnlockedBg;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        btnUI.botonDimension.colors = cb;
                    }

                    if (btnUI.bordeOutline != null)
                    {
                        btnUI.bordeOutline.enabled = false;
                    }

                    if (btnUI.franjaSuperiorImage != null)
                    {
                        btnUI.franjaSuperiorImage.gameObject.SetActive(false);
                    }
                }
            }

            // 2. Actualizar los Mosaicos Cuadrados Centrales (de izquierda a derecha, del más antiguo al más actual)
            int anoActual = ObtenerAnoActual();
            if (mosaicosEstilosUI != null)
            {
                if (mosaicosEstilosUI.Length > 0 && mosaicosEstilosUI[0] != null && mosaicosEstilosUI[0].rootObject != null)
                {
                    Transform rowTr = mosaicosEstilosUI[0].rootObject.transform.parent;
                    Transform arenaTr = rowTr != null ? rowTr.parent : null;
                    if (arenaTr != null)
                    {
                        Image arenaImg = arenaTr.GetComponent<Image>();
                        if (arenaImg != null)
                        {
                            arenaImg.color = palette.isCoffeeCreamTheme
                                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                                : new Color(0.03f, 0.05f, 0.10f, 0.42f);
                        }
                    }
                }

                for (int i = 0; i < mosaicosEstilosUI.Length; i++)
                {
                    MosaicoEstiloCuadradoUI tile = mosaicosEstilosUI[i];
                    if (tile == null || tile.rootObject == null)
                    {
                        continue;
                    }

                    if (estilosDeDim == null || i >= estilosDeDim.Count)
                    {
                        tile.rootObject.SetActive(false);
                        continue;
                    }

                    tile.rootObject.SetActive(true);
                    DimensionEstiloVisual.DatosEstiloVisual estilo = estilosDeDim[i];
                    bool disponiblePorAno = logicaDimension.EstaDisponiblePorEpoca(estilo, anoActual);
                    bool esSeleccionado = estiloActivo != null &&
                        string.Equals(estiloActivo.idEstilo, estilo.idEstilo, StringComparison.OrdinalIgnoreCase);

                    if (tile.epocaText != null)
                    {
                        tile.epocaText.text = $"ERA {estilo.anoDisponible}+";
                        tile.epocaText.color = esSeleccionado
                            ? palette.topAccentStripColor
                            : (disponiblePorAno ? palette.cardUnlockedDescText : palette.cardLockedDescText);
                    }

                    if (tile.nombreText != null)
                    {
                        tile.nombreText.text = estilo.nombreEstilo;
                    }

                    if (tile.descripcionText != null)
                    {
                        tile.descripcionText.text = estilo.descripcion;
                    }

                    if (tile.estadoBadgeText != null)
                    {
                        if (esSeleccionado)
                        {
                            tile.estadoBadgeText.text = $"SELECCIONADO • {estilo.multiplicadorCostoDesarrollo:0.00}x";
                        }
                        else if (disponiblePorAno)
                        {
                            tile.estadoBadgeText.text = $"DISPONIBLE • {estilo.multiplicadorCostoDesarrollo:0.00}x";
                        }
                        else
                        {
                            tile.estadoBadgeText.text = $"BLOQUEADO • AÑO {estilo.anoDisponible}";
                        }
                    }

                    MenuThemeController.StyleCreationModalCard(
                        in palette,
                        tile.botonMosaico,
                        tile.fondoImage,
                        tile.bordeOutline,
                        tile.franjaSuperiorImage,
                        tile.nombreText,
                        tile.descripcionText,
                        tile.estadoBadgeFondo,
                        tile.estadoBadgeText,
                        disponiblePorAno,
                        esSeleccionado);
                }
            }

            // 3. Actualizar textos de resumen superior e inferior
            if (seleccionActualResumenText != null)
            {
                string dimNombre = datosDimActiva != null ? datosDimActiva.nombreDimension : "Dimensión 2D";
                string estNombre = estiloActivo != null ? estiloActivo.nombreEstilo : "Ninguno";
                seleccionActualResumenText.text = $"{dimNombre}  •  Estilo: {estNombre}";
            }

            if (detalleMultiplicadoresText != null && estiloActivo != null && datosDimActiva != null)
            {
                float multCostoTotal = datosDimActiva.multiplicadorCostoDimension * estiloActivo.multiplicadorCostoDesarrollo;
                float multSemanasTotal = datosDimActiva.multiplicadorSemanasDimension * estiloActivo.multiplicadorSemanasDesarrollo;

                if (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                {
                    float costoFinal = logicaDimension.CalcularCostoDesarrolloConDimensionYEstilo(generosJuegos.GeneroActualSeleccionado);
                    int semanasFinal = logicaDimension.CalcularSemanasDesarrolloConDimensionYEstilo(generosJuegos.GeneroActualSeleccionado);
                    detalleMultiplicadoresText.text =
                        $"Costo Estimado: ${costoFinal:N0} USD ({multCostoTotal:0.00}x)   •   Tiempo Estimado: {semanasFinal} semanas ({multSemanasTotal:0.00}x)   •   Año: {anoActual}";
                }
                else
                {
                    detalleMultiplicadoresText.text =
                        $"Modificador Costo: {multCostoTotal:0.00}x   •   Modificador Tiempo: {multSemanasTotal:0.00}x   •   Año: {anoActual}";
                }
            }

            if (infoPieIzquierdoText != null && estilosDeDim != null)
            {
                int desbloqueados = 0;
                for (int i = 0; i < estilosDeDim.Count; i++)
                {
                    if (logicaDimension.EstaDisponiblePorEpoca(estilosDeDim[i], anoActual))
                    {
                        desbloqueados++;
                    }
                }

                string dimCorta = dimActiva switch
                {
                    TipoDimension.Dimension2D => "2D",
                    TipoDimension.Dimension2_5D => "2.5D",
                    TipoDimension.Dimension3D => "3D",
                    _ => "2D"
                };

                infoPieIzquierdoText.text =
                    $"ESTILOS {dimCorta}: {desbloqueados}/{estilosDeDim.Count} DISPONIBLES EN {anoActual}  (ORDENADOS DE MÁS ANTIGUO A MÁS ACTUAL)";
            }

            if (botonConfirmarEstilo != null)
            {
                botonConfirmarEstilo.interactable = estiloActivo != null &&
                    logicaDimension.EstaDisponiblePorEpoca(estiloActivo, anoActual);
            }
        }
    }
}
