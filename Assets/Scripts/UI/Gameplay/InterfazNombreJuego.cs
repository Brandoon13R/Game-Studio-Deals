using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla la interfaz individual de Elección de Nombre del Videojuego (NombreVideojuegoPanel):
    /// - Muestra en el centro una barra horizontal interactiva (TMP_InputField) donde al pulsar se escribe el nombre.
    /// - Muestra el texto con la Temática y el Género elegidos, además del Precio de Producción Actual acumulado.
    /// - Incluye en la esquina inferior derecha el botón "Siguiente" (y "Atrás" para volver a Dimensión y Estilo Visual).
    /// - Soporta dinámicamente los dos temas visuales 60-30-10.
    /// </summary>
    public class InterfazNombreJuego : MonoBehaviour
    {
        [Header("Contenedor Principal de la Interfaz de Nombre")]
        [SerializeField] private GameObject panelNombreRoot;
        [SerializeField] private CanvasGroup panelNombreCanvasGroup;

        [Header("Textos de Cabecera")]
        [SerializeField] private TextMeshProUGUI tituloPantallaText;
        [SerializeField] private TextMeshProUGUI subtituloPantallaText;

        [Header("Textos de Resumen: Temática, Género y Precio de Producción Actual")]
        [SerializeField] private TextMeshProUGUI tematicaYGeneroHeaderText;
        [SerializeField] private TextMeshProUGUI precioProduccionHeaderText;
        [SerializeField] private TextMeshProUGUI tematicaElegidaCardText;
        [SerializeField] private TextMeshProUGUI generoElegidoCardText;
        [SerializeField] private TextMeshProUGUI precioProduccionActualCardText;

        [Header("Barra Horizontal Central de Entrada de Nombre")]
        [SerializeField] private TMP_InputField barraNombreInputField;
        [SerializeField] private Image barraNombreFondoImage;
        [SerializeField] private Outline barraNombreBordeOutline;
        [SerializeField] private TextMeshProUGUI barraNombreTexto;
        [SerializeField] private TextMeshProUGUI barraNombrePlaceholder;
        [SerializeField] private TextMeshProUGUI estadoValidacionNombreText;
        [SerializeField] private TextMeshProUGUI infoPieIzquierdoText;

        [Header("Botones Inferiores Derecha (Atrás y Siguiente)")]
        [SerializeField] private Button botonVolverADimension;
        [SerializeField] private Button botonConfirmarNombre;

        [Header("Referencias del Sistema y Lógica")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private DimensionEstiloVisual dimensionEstiloVisual;
        [SerializeField] private InterfazDimensionVisual interfazDimensionVisual;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private InterfazProduccionAvanzada interfazProduccionAvanzada;

        private bool _inicializadoPrimeraVez;

        public bool TienePanelAsignado => panelNombreRoot != null;
        public bool EstaAbierto => panelNombreRoot != null && panelNombreRoot.activeSelf;

        private void Awake()
        {
            ResolverReferencias();
            ConfigurarControlesUI();
            CerrarSelectorNombreJuego();
        }

        private void OnEnable()
        {
            ResolverReferencias();

            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }

            RefrescarInterfazCompleta();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>();
            }

            if (tematicasJuegos == null)
            {
                tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>();
            }

            if (generosJuegos == null)
            {
                generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>();
            }

            if (dimensionEstiloVisual == null)
            {
                dimensionEstiloVisual = GetComponent<DimensionEstiloVisual>() ?? FindAnyObjectByType<DimensionEstiloVisual>();
            }

            if (interfazDimensionVisual == null)
            {
                interfazDimensionVisual = GetComponent<InterfazDimensionVisual>() ?? FindAnyObjectByType<InterfazDimensionVisual>();
            }

            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>();
            }
        }

        private void ConfigurarControlesUI()
        {
            if (barraNombreInputField != null)
            {
                barraNombreInputField.characterLimit = VideoJuegos.LongitudMaximaNombre;
                barraNombreInputField.onValueChanged.RemoveAllListeners();
                barraNombreInputField.onValueChanged.AddListener(OnInputNombreChanged);
            }

            if (botonVolverADimension != null)
            {
                botonVolverADimension.onClick.RemoveAllListeners();
                botonVolverADimension.onClick.AddListener(VolverADimensionYEstilo);
            }

            if (botonConfirmarNombre != null)
            {
                botonConfirmarNombre.onClick.RemoveAllListeners();
                botonConfirmarNombre.onClick.AddListener(ConfirmarNombreYAvanzar);
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            RefrescarInterfazCompleta();
        }

        /// <summary>
        /// Abre la interfaz individual de elección de nombre del videojuego.
        /// </summary>
        public void AbrirSelectorNombreJuego()
        {
            ResolverReferencias();

            if (panelNombreRoot != null)
            {
                panelNombreRoot.SetActive(true);
                MenuThemeController.ExpandirModalEscenaAPantallaCompleta(panelNombreRoot, "NombreMainCard_Panel", themeController);
            }

            if (panelNombreCanvasGroup != null)
            {
                panelNombreCanvasGroup.alpha = 1f;
                panelNombreCanvasGroup.interactable = true;
                panelNombreCanvasGroup.blocksRaycasts = true;
            }

            if (!_inicializadoPrimeraVez)
            {
                _inicializadoPrimeraVez = true;
                if (barraNombreInputField != null)
                {
                    string nombreInicial = (logicaVideoJuegos != null &&
                        !string.IsNullOrWhiteSpace(logicaVideoJuegos.NombreVideojuegoActual) &&
                        !string.Equals(logicaVideoJuegos.NombreVideojuegoActual, "Proyecto Sin Nombre", System.StringComparison.OrdinalIgnoreCase))
                        ? logicaVideoJuegos.NombreVideojuegoActual
                        : string.Empty;

                    barraNombreInputField.SetTextWithoutNotify(nombreInicial);
                    if (logicaVideoJuegos != null)
                    {
                        logicaVideoJuegos.EstablecerNombreVideojuego(nombreInicial);
                    }
                }
            }
            else if (barraNombreInputField != null && logicaVideoJuegos != null)
            {
                string actual = string.Equals(logicaVideoJuegos.NombreVideojuegoActual, "Proyecto Sin Nombre", System.StringComparison.OrdinalIgnoreCase)
                    ? string.Empty
                    : logicaVideoJuegos.NombreVideojuegoActual;
                barraNombreInputField.SetTextWithoutNotify(actual);
            }

            RefrescarInterfazCompleta();
            Debug.Log("[InterfazNombreJuego] Abriendo interfaz de elección de nombre del videojuego.");
        }

        /// <summary>
        /// Cierra la interfaz individual de elección de nombre del videojuego.
        /// </summary>
        public void CerrarSelectorNombreJuego()
        {
            if (panelNombreCanvasGroup != null)
            {
                panelNombreCanvasGroup.alpha = 0f;
                panelNombreCanvasGroup.interactable = false;
                panelNombreCanvasGroup.blocksRaycasts = false;
            }

            if (panelNombreRoot != null)
            {
                panelNombreRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Botón "Atrás": cierra la pantalla de Nombre y regresa a la interfaz de Dimensión y Estilo Visual.
        /// </summary>
        public void VolverADimensionYEstilo()
        {
            CerrarSelectorNombreJuego();

            if (interfazDimensionVisual == null)
            {
                interfazDimensionVisual = GetComponent<InterfazDimensionVisual>() ?? FindAnyObjectByType<InterfazDimensionVisual>();
            }

            if (interfazDimensionVisual != null)
            {
                interfazDimensionVisual.AbrirSelectorDimensionYEstilo();
            }
        }

        private void OnInputNombreChanged(string nuevoTexto)
        {
            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.EstablecerNombreVideojuego(nuevoTexto);
            }

            ActualizarEstadoValidacionYBoton(nuevoTexto);
        }

        /// <summary>
        /// Permite establecer un nombre por código o prueba automatizada y sincronizar la barra horizontal.
        /// </summary>
        public void EstablecerNombreEnBarra(string nuevoNombre)
        {
            if (barraNombreInputField != null)
            {
                barraNombreInputField.text = nuevoNombre ?? string.Empty;
            }
            else
            {
                OnInputNombreChanged(nuevoNombre ?? string.Empty);
            }
        }

        /// <summary>
        /// Botón "Siguiente": valida el nombre escrito en la barra horizontal central y confirma para pasar a la siguiente interfaz.
        /// </summary>
        public void ConfirmarNombreYAvanzar()
        {
            ResolverReferencias();

            string textoActual = barraNombreInputField != null
                ? barraNombreInputField.text
                : (logicaVideoJuegos != null ? logicaVideoJuegos.NombreVideojuegoActual : string.Empty);

            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.EstablecerNombreVideojuego(textoActual);
                if (!logicaVideoJuegos.ConfirmarNombreYContinuar(out string mensajeValidacion))
                {
                    if (estadoValidacionNombreText != null)
                    {
                        estadoValidacionNombreText.text = mensajeValidacion;
                    }
                    return;
                }
            }

            CerrarSelectorNombreJuego();

            if (interfazProduccionAvanzada == null)
            {
                interfazProduccionAvanzada = GetComponent<InterfazProduccionAvanzada>()
                    ?? FindAnyObjectByType<InterfazProduccionAvanzada>()
                    ?? gameObject.AddComponent<InterfazProduccionAvanzada>();
            }

            TMP_FontAsset fuente = tituloPantallaText != null ? tituloPantallaText.font : null;
            interfazProduccionAvanzada.AbrirProduccionAvanzada(fuente);
        }

        /// <summary>
        /// Actualiza los textos de Temática elegida, Género elegido, Precio de Producción Actual
        /// y los colores del tema activo 60-30-10 en la barra horizontal central.
        /// </summary>
        public void RefrescarInterfazCompleta()
        {
            ResolverReferencias();

            string nombreTematica = (tematicasJuegos != null && tematicasJuegos.TematicaActualSeleccionada != null)
                ? tematicasJuegos.TematicaActualSeleccionada.nombreTematica
                : "Ciberpunk";

            string nombreGenero = (generosJuegos != null && generosJuegos.GeneroActualSeleccionado != null)
                ? generosJuegos.GeneroActualSeleccionado.nombreGenero
                : "Shooter en Primera Persona (FPS)";

            float precioProduccionActual = logicaVideoJuegos != null
                ? logicaVideoJuegos.CalcularCostoPrevioGeneroYDimension()
                : 250_000f;

            int semanasActuales = logicaVideoJuegos != null
                ? logicaVideoJuegos.CalcularSemanasPreviasGeneroYDimension()
                : 24;

            if (tematicaYGeneroHeaderText != null)
            {
                tematicaYGeneroHeaderText.text = $"Temática: {nombreTematica}   •   Género: {nombreGenero}";
            }

            if (precioProduccionHeaderText != null)
            {
                precioProduccionHeaderText.text =
                    $"Precio de producción actual: ${precioProduccionActual:N0} USD   •   Tiempo base: {semanasActuales} semanas";
            }

            if (tematicaElegidaCardText != null)
            {
                tematicaElegidaCardText.text = $"TEMÁTICA ELEGIDA\n<size=18><b>{nombreTematica}</b></size>";
            }

            if (generoElegidoCardText != null)
            {
                generoElegidoCardText.text = $"GÉNERO ELEGIDO\n<size=18><b>{nombreGenero}</b></size>";
            }

            if (precioProduccionActualCardText != null)
            {
                precioProduccionActualCardText.text =
                    $"PRECIO DE PRODUCCIÓN ACTUAL\n<size=20><b>${precioProduccionActual:N0} USD</b></size>";
            }

            // Aplicar colores de la plantilla centralizada GameCreationModalPalette (60-30-10)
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

            StyleSummaryCard(tematicaElegidaCardText, palette, isAccentValue: false);
            StyleSummaryCard(generoElegidoCardText, palette, isAccentValue: false);
            StyleSummaryCard(precioProduccionActualCardText, palette, isAccentValue: true);

            if (barraNombreInputField != null && barraNombreInputField.transform.parent != null)
            {
                Image arenaImg = barraNombreInputField.transform.parent.GetComponent<Image>();
                if (arenaImg != null)
                {
                    arenaImg.color = palette.isCoffeeCreamTheme
                        ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                        : new Color(0.03f, 0.05f, 0.10f, 0.42f);
                }
            }

            Color inputBarBg = palette.isCoffeeCreamTheme
                ? new Color32(252, 244, 234, 255)
                : new Color32(15, 24, 40, 255);

            if (barraNombreFondoImage != null)
            {
                barraNombreFondoImage.color = inputBarBg;
            }

            if (barraNombreBordeOutline != null)
            {
                barraNombreBordeOutline.effectColor = palette.topAccentStripColor;
                barraNombreBordeOutline.effectDistance = new Vector2(2f, -2f);
            }

            if (barraNombreTexto != null)
            {
                barraNombreTexto.color = palette.cardUnlockedTitleText;
            }

            if (barraNombrePlaceholder != null)
            {
                barraNombrePlaceholder.color = new Color(
                    palette.cardUnlockedDescText.r,
                    palette.cardUnlockedDescText.g,
                    palette.cardUnlockedDescText.b,
                    0.65f);
            }

            if (barraNombreInputField != null)
            {
                barraNombreInputField.caretColor = palette.topAccentStripColor;
                barraNombreInputField.customCaretColor = true;
                barraNombreInputField.selectionColor = new Color(
                    palette.topAccentStripColor.r,
                    palette.topAccentStripColor.g,
                    palette.topAccentStripColor.b,
                    0.28f);
            }

            string textoActual = barraNombreInputField != null
                ? barraNombreInputField.text
                : (logicaVideoJuegos != null ? logicaVideoJuegos.NombreVideojuegoActual : string.Empty);

            ActualizarEstadoValidacionYBoton(textoActual);
        }

        private void ActualizarEstadoValidacionYBoton(string textoActual)
        {
            string limpio = string.IsNullOrWhiteSpace(textoActual) ? string.Empty : textoActual.Trim();
            bool esValido = limpio.Length >= VideoJuegos.LongitudMinimaNombre &&
                            limpio.Length <= VideoJuegos.LongitudMaximaNombre;

            if (estadoValidacionNombreText != null)
            {
                if (limpio.Length == 0)
                {
                    estadoValidacionNombreText.text =
                        $"Pulsa en la barra central y escribe entre {VideoJuegos.LongitudMinimaNombre} y {VideoJuegos.LongitudMaximaNombre} caracteres.";
                }
                else if (!esValido)
                {
                    estadoValidacionNombreText.text =
                        $"El nombre debe tener al menos {VideoJuegos.LongitudMinimaNombre} caracteres ({limpio.Length}/{VideoJuegos.LongitudMaximaNombre}).";
                }
                else
                {
                    estadoValidacionNombreText.text =
                        $"Título válido ({limpio.Length}/{VideoJuegos.LongitudMaximaNombre} caracteres)  •  Pulsa 'Siguiente' para continuar.";
                }
            }

            if (infoPieIzquierdoText != null)
            {
                string nombreMostrado = esValido ? $"\"{limpio}\"" : "SIN DEFINIR";
                infoPieIzquierdoText.text = $"NOMBRE DEL PROYECTO: {nombreMostrado}";
            }
        }

        private static void StyleSummaryCard(TextMeshProUGUI cardLabel, in GameCreationModalPalette palette, bool isAccentValue)
        {
            if (cardLabel == null) return;
            cardLabel.color = isAccentValue ? palette.topAccentStripColor : palette.cardUnlockedTitleText;
            if (cardLabel.transform.parent != null)
            {
                Image cardBg = cardLabel.transform.parent.GetComponent<Image>();
                if (cardBg != null)
                {
                    cardBg.color = palette.cardUnlockedBg;
                }
            }
        }
    }
}
