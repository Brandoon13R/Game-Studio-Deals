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
            int anoActual = ObtenerAnoActual();
            if (mosaicosEstilosUI != null)
            {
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
                        $"Costo Estimado: ${costoFinal:N0} MXN ({multCostoTotal:0.00}x)   •   Tiempo Estimado: {semanasFinal} semanas ({multSemanasTotal:0.00}x)   •   Año: {anoActual}";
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
