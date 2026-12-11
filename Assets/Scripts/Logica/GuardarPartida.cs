using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    [Serializable]
    public class DatosDesbloqueosGuardados
    {
        public string slotId = "";
        public long fansTotalesEstudio = 0L;
        public List<string> idsDesbloqueados = new List<string>();
    }

    /// <summary>
    /// Controla el menú desplegable del botón circular inferior izquierdo de 3 rayas (≡)
    /// con sus dos opciones ("Guardar Partida" y "Volver al Menú"), así como la interfaz
    /// y lógica de guardado/sobrescritura de partidas en ranuras ocupadas o en un nuevo espacio.
    /// </summary>
    public class GuardarPartida : MonoBehaviour
    {
        public const int MaxRanurasVisibles = 5;
        private const string PrefsKeyDesbloqueosPermanentes = "GSD_DesbloqueosPermanentes_v1";
        private const string UnlockFilePrefix = "gsd_unlocks_";
        private const string UnlockFileExtension = ".unlocks";

        [Header("Desbloqueos Permanentes y Progreso del Estudio")]
        [SerializeField] private List<string> desbloqueosPermanentes = new List<string>();
        [SerializeField] private long fansTotalesEstudio = 0L;

        [Header("Botón Circular 3 Rayas y Menú Desplegable (Esquina Inferior Izquierda)")]
        [SerializeField] private Button botonMenuTresRayas;
        [SerializeField] private GameObject menuDesplegableRoot;
        [SerializeField] private CanvasGroup menuDesplegableCanvasGroup;
        [SerializeField] private Image menuDesplegableFondoImage;
        [SerializeField] private Outline menuDesplegableBordeOutline;
        [SerializeField] private Button botonOpcionGuardarPartida;
        [SerializeField] private Image botonOpcionGuardarFondoImage;
        [SerializeField] private TextMeshProUGUI botonOpcionGuardarTexto;
        [SerializeField] private Button botonOpcionVolverAlMenu;
        [SerializeField] private Image botonOpcionVolverFondoImage;
        [SerializeField] private TextMeshProUGUI botonOpcionVolverTexto;

        [Header("Panel de Guardado de Partidas (Mismo diseño que Cargar Partida)")]
        [SerializeField] private GameObject panelGuardarPartidaRoot;
        [SerializeField] private CanvasGroup panelGuardarPartidaCanvasGroup;
        [SerializeField] private Image panelGuardarVeloImage;
        [SerializeField] private Image panelGuardarTarjetaImage;
        [SerializeField] private Image panelGuardarFranjaSuperiorImage;
        [SerializeField] private Image panelGuardarCabeceraSurfaceImage;
        [SerializeField] private TextMeshProUGUI cabeceraSubtituloSuperiorText;
        [SerializeField] private TextMeshProUGUI cabeceraTituloPrincipalText;
        [SerializeField] private TextMeshProUGUI cabeceraEstadoContadorText;
        [SerializeField] private SaveSlotEntryBinding[] ranurasGuardadoUI = Array.Empty<SaveSlotEntryBinding>();
        [SerializeField] private Button botonCerrarPanelGuardar;
        [SerializeField] private Image botonCerrarPanelGuardarImage;
        [SerializeField] private TextMeshProUGUI botonCerrarPanelGuardarTexto;

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private SaveSlotChecker saveSlotChecker;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private MainMenuController mainMenuController;

        private readonly List<SaveSlotData> _partidasCargadas = new List<SaveSlotData>();
        private readonly List<Image> _barrasTresRayas = new List<Image>();
        private readonly Dictionary<RectTransform, Vector2> _offsetMaxOriginalDerecha = new Dictionary<RectTransform, Vector2>();
        private readonly Dictionary<RectTransform, Vector2> _anchoredPosOriginalDerecha = new Dictionary<RectTransform, Vector2>();
        private Image _menuDesplegableFranjaSuperior;
        private TMP_FontAsset _fuenteHud;
        private bool _menuDesplegableAbierto;
        private bool _panelGuardarAbierto;
        private bool _uiInicializada;

        // Modal de confirmación de borrado individual dentro de Guardar Partida
        private GameObject _modalConfirmarBorradoRoot;
        private Image _confirmBorradoVeloBg;
        private Image _confirmBorradoCardBg;
        private Image _confirmBorradoFranjaTop;
        private TextMeshProUGUI _confirmBorradoTituloText;
        private TextMeshProUGUI _confirmBorradoMensajeText;
        private Button _btnConfirmarBorradoCancelar;
        private Image _bgConfirmarBorradoCancelar;
        private TextMeshProUGUI _txtConfirmarBorradoCancelar;
        private Button _btnConfirmarBorradoEliminar;
        private Image _bgConfirmarBorradoEliminar;
        private TextMeshProUGUI _txtConfirmarBorradoEliminar;
        private int _indiceRanuraPendienteBorrado = -1;

        public bool MenuDesplegableAbierto => _menuDesplegableAbierto;
        public bool PanelGuardarAbierto => _panelGuardarAbierto;
        public long FansTotalesEstudio => fansTotalesEstudio;

        private void Awake()
        {
            ResolverReferencias();
            // Eliminar clave global antigua de PlayerPrefs para evitar contaminación entre partidas
            if (PlayerPrefs.HasKey(PrefsKeyDesbloqueosPermanentes))
            {
                PlayerPrefs.DeleteKey(PrefsKeyDesbloqueosPermanentes);
                PlayerPrefs.Save();
            }
            ConfigurarBotones();
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied += HandleThemeApplied;
            }
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();
            AplicarTemaVisual();
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void Update()
        {
            if (!_menuDesplegableAbierto && !_panelGuardarAbierto)
            {
                return;
            }

            bool escapePressed = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                escapePressed = true;
            }
#else
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                escapePressed = true;
            }
#endif
            if (escapePressed)
            {
                if (_panelGuardarAbierto)
                {
                    CerrarPanelGuardarPartida();
                }
                else if (_menuDesplegableAbierto)
                {
                    EstablecerMenuDesplegableAbierto(false);
                }
            }
        }

        /// <summary>
        /// Llamado automáticamente por GameHUDController al iniciar para transformar el botón '<'
        /// en el botón de 3 rayas (≡) y construir el menú desplegable + modal de guardado si no existen.
        /// </summary>
        public void InicializarDesdeHUD(
            Button botonMenuInferiorIzquierdo,
            CircularHudButtonBinding[] botonesCirculares,
            TMP_FontAsset fuenteReferencia)
        {
            ResolverReferencias();

            if (fuenteReferencia != null)
            {
                _fuenteHud = fuenteReferencia;
            }

            if (botonMenuTresRayas == null && botonMenuInferiorIzquierdo != null)
            {
                botonMenuTresRayas = botonMenuInferiorIzquierdo;
            }

            if (botonMenuTresRayas == null)
            {
                Debug.LogWarning("[GuardarPartida] No se encontró el botón inferior izquierdo del HUD.");
                return;
            }

            TransformarBotonATresRayas(botonesCirculares);

            if (!_uiInicializada)
            {
                Transform contenedorRaiz = ObtenerContenedorCanvas(botonMenuTresRayas.transform);
                if (menuDesplegableRoot == null)
                {
                    ConstruirMenuDesplegableUI(contenedorRaiz);
                }

                if (panelGuardarPartidaRoot == null)
                {
                    ConstruirPanelGuardarPartidaUI(contenedorRaiz);
                }

                _uiInicializada = true;
            }

            ConfigurarBotones();
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();
            AplicarTemaVisual();

            // Reafirma el listener un frame después por si StudioHUDController.Start() corrió después
            if (isActiveAndEnabled)
            {
                StartCoroutine(ReafirmarListenerBotonMenuSiguienteFrame());
            }
        }

        private IEnumerator ReafirmarListenerBotonMenuSiguienteFrame()
        {
            yield return null;
            if (botonMenuTresRayas != null)
            {
                botonMenuTresRayas.onClick.RemoveAllListeners();
                botonMenuTresRayas.onClick.AddListener(AlternarMenuDesplegable);
            }
        }

        private void TransformarBotonATresRayas(CircularHudButtonBinding[] botonesCirculares)
        {
            if (botonMenuTresRayas == null) return;

            // Oculta el símbolo '<' anterior si existía como texto dentro del botón
            TextMeshProUGUI[] textosHijos = botonMenuTresRayas.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < textosHijos.Length; i++)
            {
                TextMeshProUGUI txt = textosHijos[i];
                if (txt == null) continue;

                // No ocultar el tooltip flotante
                bool esTooltip = txt.name.IndexOf("Tooltip", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                 (txt.transform.parent != null && txt.transform.parent.name.IndexOf("Tooltip", StringComparison.OrdinalIgnoreCase) >= 0);
                if (!esTooltip)
                {
                    txt.gameObject.SetActive(false);
                }
            }

            if (botonesCirculares != null)
            {
                for (int i = 0; i < botonesCirculares.Length; i++)
                {
                    CircularHudButtonBinding b = botonesCirculares[i];
                    if (b != null && b.button == botonMenuTresRayas)
                    {
                        if (b.symbolText != null) b.symbolText.gameObject.SetActive(false);
                        if (b.iconImage != null) b.iconImage.gameObject.SetActive(false);
                        if (b.tooltipText != null) b.tooltipText.text = "Menú";
                        b.tooltipLabel = "Menú";
                    }
                }
            }

            // Crea las 3 barras horizontales limpias si aún no existen
            Transform existente = botonMenuTresRayas.transform.Find("IconoTresRayas");
            _barrasTresRayas.Clear();

            if (existente != null)
            {
                Image[] imgs = existente.GetComponentsInChildren<Image>(true);
                _barrasTresRayas.AddRange(imgs);
                return;
            }

            GameObject contenedor = new GameObject("IconoTresRayas", typeof(RectTransform));
            contenedor.transform.SetParent(botonMenuTresRayas.transform, false);
            RectTransform contRect = contenedor.GetComponent<RectTransform>();
            contRect.anchorMin = new Vector2(0.5f, 0.5f);
            contRect.anchorMax = new Vector2(0.5f, 0.5f);
            contRect.pivot = new Vector2(0.5f, 0.5f);
            contRect.sizeDelta = new Vector2(22f, 16f);
            contRect.anchoredPosition = Vector2.zero;

            float[] offsetsY = { 6f, 0f, -6f };
            for (int i = 0; i < offsetsY.Length; i++)
            {
                GameObject barraObj = new GameObject($"Barra_{i + 1}", typeof(RectTransform), typeof(Image));
                barraObj.transform.SetParent(contenedor.transform, false);
                RectTransform rect = barraObj.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(20f, 2.6f);
                rect.anchoredPosition = new Vector2(0f, offsetsY[i]);

                Image img = barraObj.GetComponent<Image>();
                img.color = new Color32(248, 250, 252, 255);
                img.raycastTarget = false;
                _barrasTresRayas.Add(img);
            }
        }

        private static Transform ObtenerContenedorCanvas(Transform origen)
        {
            Canvas canvas = origen.GetComponentInParent<Canvas>();
            return canvas != null ? canvas.transform : origen.root;
        }

        private void ConstruirMenuDesplegableUI(Transform parent)
        {
            GameObject root = new GameObject("MenuDesplegableInferiorIzq", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Outline));
            root.transform.SetParent(parent, false);

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0f, 0f);
            rootRect.anchorMax = new Vector2(0f, 0f);
            rootRect.pivot = new Vector2(0f, 0f);
            rootRect.sizeDelta = new Vector2(220f, 114f);

            // Posiciona justo arriba del botón de 3 rayas
            RectTransform btnRect = botonMenuTresRayas.GetComponent<RectTransform>();
            if (btnRect != null)
            {
                Vector2 pos = btnRect.anchoredPosition;
                float altoBtn = btnRect.rect.height > 0f ? btnRect.rect.height : 54f;
                float anchoBtn = btnRect.rect.width > 0f ? btnRect.rect.width : 54f;
                float leftX = Mathf.Max(16f, pos.x - (anchoBtn * btnRect.pivot.x));
                float bottomY = Mathf.Max(82f, pos.y + (altoBtn * (1f - btnRect.pivot.y)) + 12f);
                rootRect.anchoredPosition = new Vector2(leftX, bottomY);
            }
            else
            {
                rootRect.anchoredPosition = new Vector2(20f, 84f);
            }

            menuDesplegableRoot = root;
            menuDesplegableCanvasGroup = root.GetComponent<CanvasGroup>();
            menuDesplegableFondoImage = root.GetComponent<Image>();
            menuDesplegableBordeOutline = root.GetComponent<Outline>();
            menuDesplegableBordeOutline.effectDistance = new Vector2(1f, -1f);

            // Franja superior de acento (igual al resto de los paneles)
            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(root.transform, false);
            RectTransform franjaRect = franja.GetComponent<RectTransform>();
            franjaRect.anchorMin = new Vector2(0f, 1f);
            franjaRect.anchorMax = new Vector2(1f, 1f);
            franjaRect.pivot = new Vector2(0.5f, 1f);
            franjaRect.sizeDelta = new Vector2(0f, 4f);
            franjaRect.anchoredPosition = Vector2.zero;
            _menuDesplegableFranjaSuperior = franja.GetComponent<Image>();
            _menuDesplegableFranjaSuperior.raycastTarget = false;

            // Contenedor vertical para los 2 botones
            GameObject lista = new GameObject("ListaOpciones", typeof(RectTransform), typeof(VerticalLayoutGroup));
            lista.transform.SetParent(root.transform, false);
            RectTransform listaRect = lista.GetComponent<RectTransform>();
            listaRect.anchorMin = Vector2.zero;
            listaRect.anchorMax = Vector2.one;
            listaRect.offsetMin = new Vector2(10f, 10f);
            listaRect.offsetMax = new Vector2(-10f, -14f);

            VerticalLayoutGroup vlg = lista.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = true;

            CrearBotonSimple(lista.transform, "BtnGuardarPartida", "GUARDAR PARTIDA", 14f, FontStyles.Bold,
                out botonOpcionGuardarPartida, out botonOpcionGuardarFondoImage, out botonOpcionGuardarTexto);

            CrearBotonSimple(lista.transform, "BtnVolverAlMenu", "VOLVER AL MENÚ", 14f, FontStyles.Bold,
                out botonOpcionVolverAlMenu, out botonOpcionVolverFondoImage, out botonOpcionVolverTexto);
        }

        private void ConstruirPanelGuardarPartidaUI(Transform parent)
        {
            // 1. Raíz + Velo oscuro semitransparente
            GameObject root = new GameObject("PanelGuardarPartidaModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Button));
            root.transform.SetParent(parent, false);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.offsetMin = Vector2.zero;
            rootRect.offsetMax = Vector2.zero;

            panelGuardarPartidaRoot = root;
            panelGuardarPartidaCanvasGroup = root.GetComponent<CanvasGroup>();
            panelGuardarVeloImage = root.GetComponent<Image>();
            panelGuardarVeloImage.raycastTarget = true;

            // Clic fuera de la tarjeta cierra el panel
            Button veloBtn = root.GetComponent<Button>();
            veloBtn.transition = Selectable.Transition.None;
            veloBtn.onClick.AddListener(CerrarPanelGuardarPartida);

            // 2. Tarjeta central (mismo estilo que Partidas Guardadas / Ajustes)
            GameObject tarjeta = new GameObject("TarjetaGuardarPartida", typeof(RectTransform), typeof(Image));
            tarjeta.transform.SetParent(root.transform, false);
            RectTransform tarjetaRect = tarjeta.GetComponent<RectTransform>();
            tarjetaRect.anchorMin = new Vector2(0.5f, 0.5f);
            tarjetaRect.anchorMax = new Vector2(0.5f, 0.5f);
            tarjetaRect.pivot = new Vector2(0.5f, 0.5f);
            tarjetaRect.sizeDelta = new Vector2(680f, 540f);
            tarjetaRect.anchoredPosition = Vector2.zero;
            panelGuardarTarjetaImage = tarjeta.GetComponent<Image>();

            // Franja superior de acento
            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(tarjeta.transform, false);
            RectTransform franjaRect = franja.GetComponent<RectTransform>();
            franjaRect.anchorMin = new Vector2(0f, 1f);
            franjaRect.anchorMax = new Vector2(1f, 1f);
            franjaRect.pivot = new Vector2(0.5f, 1f);
            franjaRect.sizeDelta = new Vector2(0f, 5f);
            franjaRect.anchoredPosition = Vector2.zero;
            panelGuardarFranjaSuperiorImage = franja.GetComponent<Image>();
            panelGuardarFranjaSuperiorImage.raycastTarget = false;

            // Layout interno de la tarjeta
            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(tarjeta.transform, false);
            RectTransform contRect = contenido.GetComponent<RectTransform>();
            contRect.anchorMin = Vector2.zero;
            contRect.anchorMax = Vector2.one;
            contRect.offsetMin = new Vector2(24f, 20f);
            contRect.offsetMax = new Vector2(-24f, -22f);

            VerticalLayoutGroup mainVlg = contenido.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 10f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 3. Cabecera
            GameObject cabecera = new GameObject("Cabecera", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            cabecera.transform.SetParent(contenido.transform, false);
            panelGuardarCabeceraSurfaceImage = cabecera.GetComponent<Image>();
            LayoutElement cabLe = cabecera.GetComponent<LayoutElement>();
            cabLe.preferredHeight = 68f;
            cabLe.minHeight = 68f;

            HorizontalLayoutGroup cabHlg = cabecera.AddComponent<HorizontalLayoutGroup>();
            cabHlg.padding = new RectOffset(16, 16, 10, 10);
            cabHlg.childAlignment = TextAnchor.MiddleLeft;
            cabHlg.childControlWidth = true;
            cabHlg.childControlHeight = true;
            cabHlg.childForceExpandWidth = false;
            cabHlg.childForceExpandHeight = true;

            GameObject cabIzq = new GameObject("Titulos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cabIzq.transform.SetParent(cabecera.transform, false);
            cabIzq.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup cabIzqVlg = cabIzq.GetComponent<VerticalLayoutGroup>();
            cabIzqVlg.spacing = 2f;
            cabIzqVlg.childAlignment = TextAnchor.MiddleLeft;
            cabIzqVlg.childControlWidth = true;
            cabIzqVlg.childControlHeight = true;

            cabeceraSubtituloSuperiorText = CrearTexto(cabIzq.transform, "Subtitulo", "SOBRESCRIBE UN ESPACIO OCUPADO O ELIGE UNO NUEVO", 10f, FontStyles.Bold, TextAlignmentOptions.Left);
            cabeceraTituloPrincipalText = CrearTexto(cabIzq.transform, "Titulo", "GUARDAR PARTIDA", 20f, FontStyles.Bold, TextAlignmentOptions.Left);

            GameObject cabDer = new GameObject("Contador", typeof(RectTransform), typeof(LayoutElement));
            cabDer.transform.SetParent(cabecera.transform, false);
            LayoutElement cabDerLe = cabDer.GetComponent<LayoutElement>();
            cabDerLe.preferredWidth = 220f;
            cabDerLe.minWidth = 160f;
            cabeceraEstadoContadorText = CrearTexto(cabDer.transform, "EstadoText", "OCUPADOS: 0 / 5", 12f, FontStyles.Bold, TextAlignmentOptions.Right);
            RectTransform estRect = cabeceraEstadoContadorText.rectTransform;
            estRect.anchorMin = Vector2.zero;
            estRect.anchorMax = Vector2.one;
            estRect.offsetMin = Vector2.zero;
            estRect.offsetMax = Vector2.zero;

            // 4. Las 5 Ranuras de Guardado
            ranurasGuardadoUI = new SaveSlotEntryBinding[MaxRanurasVisibles];
            for (int i = 0; i < MaxRanurasVisibles; i++)
            {
                ranurasGuardadoUI[i] = CrearFilaRanuraUI(contenido.transform, i);
            }

            // 5. Botón Volver al Juego
            CrearBotonSimple(contenido.transform, "BtnCerrarGuardar", "VOLVER AL JUEGO (ESC)", 14f, FontStyles.Bold,
                out botonCerrarPanelGuardar, out botonCerrarPanelGuardarImage, out botonCerrarPanelGuardarTexto);
            LayoutElement cerrarLe = botonCerrarPanelGuardar.gameObject.AddComponent<LayoutElement>();
            cerrarLe.preferredHeight = 44f;
            cerrarLe.minHeight = 44f;
        }

        private SaveSlotEntryBinding CrearFilaRanuraUI(Transform parent, int index)
        {
            GameObject row = new GameObject($"RanuraGuardado_{index + 1}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(parent, false);

            LayoutElement le = row.GetComponent<LayoutElement>();
            le.preferredHeight = 64f;
            le.minHeight = 64f;

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(16, 16, 8, 8);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Columna Izquierda: Estudio + Propietario
            GameObject colIzq = new GameObject("ColumnaIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colIzq.transform.SetParent(row.transform, false);
            colIzq.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup izqVlg = colIzq.GetComponent<VerticalLayoutGroup>();
            izqVlg.spacing = 2f;
            izqVlg.childAlignment = TextAnchor.MiddleLeft;
            izqVlg.childControlWidth = true;
            izqVlg.childControlHeight = true;

            TextMeshProUGUI studioTxt = CrearTexto(colIzq.transform, "StudioName", "+ NUEVO ESPACIO", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            TextMeshProUGUI ownerTxt = CrearTexto(colIzq.transform, "OwnerName", "Espacio disponible", 12f, FontStyles.Normal, TextAlignmentOptions.Left);

            // Columna Derecha: Dinero + Investigación
            GameObject colDer = new GameObject("ColumnaDer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colDer.transform.SetParent(row.transform, false);
            LayoutElement derLe = colDer.GetComponent<LayoutElement>();
            derLe.preferredWidth = 195f;
            derLe.minWidth = 160f;
            VerticalLayoutGroup derVlg = colDer.GetComponent<VerticalLayoutGroup>();
            derVlg.spacing = 2f;
            derVlg.childAlignment = TextAnchor.MiddleRight;
            derVlg.childControlWidth = true;
            derVlg.childControlHeight = true;

            TextMeshProUGUI moneyTxt = CrearTexto(colDer.transform, "MoneyText", "ESPACIO LIBRE", 14f, FontStyles.Bold, TextAlignmentOptions.Right);
            TextMeshProUGUI researchTxt = CrearTexto(colDer.transform, "ResearchText", "Crear nuevo archivo .json", 12f, FontStyles.Normal, TextAlignmentOptions.Right);

            // Botón individual BORRAR (solo visible cuando la ranura está ocupada)
            GameObject delCol = new GameObject("ColumnaBorrar", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            delCol.transform.SetParent(row.transform, false);
            LayoutElement delColLe = delCol.GetComponent<LayoutElement>();
            delColLe.preferredWidth = 74f;
            delColLe.minWidth = 74f;
            delColLe.flexibleWidth = 0f;
            VerticalLayoutGroup delVlg = delCol.GetComponent<VerticalLayoutGroup>();
            delVlg.padding = new RectOffset(0, 0, 0, 0);
            delVlg.childAlignment = TextAnchor.MiddleCenter;
            delVlg.childControlWidth = true;
            delVlg.childControlHeight = true;
            delVlg.childForceExpandWidth = true;
            delVlg.childForceExpandHeight = false;

            CrearBotonSimple(delCol.transform, "BtnBorrarRanura", "BORRAR", 11f, FontStyles.Bold,
                out Button delBtn, out Image delBg, out TextMeshProUGUI delTxt);
            LayoutElement delBtnLe = delBtn.gameObject.AddComponent<LayoutElement>();
            delBtnLe.preferredHeight = 28f;
            delBtnLe.minHeight = 28f;
            delBtnLe.flexibleHeight = 0f;
            int idxBorrar = index;
            delBtn.onClick.AddListener(() => SolicitarBorradoRanura(idxBorrar));
            delCol.SetActive(false);

            return new SaveSlotEntryBinding
            {
                rowRoot = row,
                selectSlotButton = row.GetComponent<Button>(),
                studioNameText = studioTxt,
                ownerNameText = ownerTxt,
                moneyText = moneyTxt,
                researchPointsText = researchTxt,
                deleteSlotButton = delBtn,
                deleteSlotBgImage = delBg,
                deleteSlotLabel = delTxt
            };
        }

        private void CrearBotonSimple(
            Transform parent,
            string nombre,
            string etiqueta,
            float fontSize,
            FontStyles style,
            out Button btn,
            out Image bgImg,
            out TextMeshProUGUI txt)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);

            bgImg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bgImg;

            txt = CrearTexto(obj.transform, "Label", etiqueta, fontSize, style, TextAlignmentOptions.Center);
            RectTransform txtRect = txt.rectTransform;
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(10f, 4f);
            txtRect.offsetMax = new Vector2(-10f, -4f);
        }

        private TextMeshProUGUI CrearTexto(
            Transform parent,
            string nombre,
            string contenido,
            float fontSize,
            FontStyles style,
            TextAlignmentOptions alignment)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);

            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteHud != null)
            {
                tmp.font = _fuenteHud;
            }
            tmp.text = contenido;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (saveSlotChecker == null)
            {
                saveSlotChecker = GetComponent<SaveSlotChecker>() ?? FindAnyObjectByType<SaveSlotChecker>(FindObjectsInactive.Include);
            }
            if (themeController == null)
            {
                themeController = GetComponent<MenuThemeController>() ?? FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (mainMenuController == null)
            {
                mainMenuController = GetComponent<MainMenuController>() ?? FindAnyObjectByType<MainMenuController>(FindObjectsInactive.Include);
            }
        }

        private void ConfigurarBotones()
        {
            if (botonMenuTresRayas != null)
            {
                botonMenuTresRayas.onClick.RemoveAllListeners();
                botonMenuTresRayas.onClick.AddListener(AlternarMenuDesplegable);
            }

            if (botonOpcionGuardarPartida != null)
            {
                botonOpcionGuardarPartida.onClick.RemoveAllListeners();
                botonOpcionGuardarPartida.onClick.AddListener(OnBotonGuardarPartidaClicked);
            }

            if (botonOpcionVolverAlMenu != null)
            {
                botonOpcionVolverAlMenu.onClick.RemoveAllListeners();
                botonOpcionVolverAlMenu.onClick.AddListener(OnBotonVolverAlMenuClicked);
            }

            if (botonCerrarPanelGuardar != null)
            {
                botonCerrarPanelGuardar.onClick.RemoveAllListeners();
                botonCerrarPanelGuardar.onClick.AddListener(CerrarPanelGuardarPartida);
            }

            if (ranurasGuardadoUI != null)
            {
                for (int i = 0; i < ranurasGuardadoUI.Length; i++)
                {
                    int slotIndex = i;
                    SaveSlotEntryBinding entry = ranurasGuardadoUI[i];
                    if (entry != null && entry.selectSlotButton != null)
                    {
                        entry.selectSlotButton.onClick.RemoveAllListeners();
                        entry.selectSlotButton.onClick.AddListener(() => GuardarOSobrescribirEnRanura(slotIndex));
                    }
                }
            }
        }

        /// <summary>
        /// Abre o cierra el pequeño menú desplegable de 2 botones ("Guardar Partida" y "Volver al Menú").
        /// </summary>
        public void AlternarMenuDesplegable()
        {
            if (_panelGuardarAbierto)
            {
                CerrarPanelGuardarPartida();
            }
            EstablecerMenuDesplegableAbierto(!_menuDesplegableAbierto);
        }

        public void EstablecerMenuDesplegableAbierto(bool abierto)
        {
            _menuDesplegableAbierto = abierto;

            if (menuDesplegableRoot != null)
            {
                menuDesplegableRoot.SetActive(abierto);
                if (abierto)
                {
                    menuDesplegableRoot.transform.SetAsLastSibling();
                }
            }

            if (menuDesplegableCanvasGroup != null)
            {
                menuDesplegableCanvasGroup.alpha = abierto ? 1f : 0f;
                menuDesplegableCanvasGroup.interactable = abierto;
                menuDesplegableCanvasGroup.blocksRaycasts = abierto;
            }

            if (abierto)
            {
                AplicarTemaVisual();
            }
        }

        /// <summary>
        /// 1er botón del menú desplegable: cierra el desplegable y abre el menú de ranuras para Guardar / Sobrescribir.
        /// </summary>
        public void OnBotonGuardarPartidaClicked()
        {
            EstablecerMenuDesplegableAbierto(false);
            AbrirPanelGuardarPartida();
        }

        /// <summary>
        /// 2do botón del menú desplegable: cierra el desplegable y regresa al Menú Principal.
        /// </summary>
        public void OnBotonVolverAlMenuClicked()
        {
            EstablecerMenuDesplegableAbierto(false);
            CerrarPanelGuardarPartida();

            if (studioHudController != null)
            {
                studioHudController.ConfirmarVolverAlMenuPrincipal();
            }
            else if (mainMenuController != null)
            {
                mainMenuController.ReturnToMainMenu();
            }
        }

        /// <summary>
        /// Abre la interfaz de ranuras de guardado (mismo diseño que Cargar Partida),
        /// permitiendo sobrescribir una partida existente o guardar en un nuevo espacio libre.
        /// </summary>
        public void AbrirPanelGuardarPartida()
        {
            ResolverReferencias();
            _panelGuardarAbierto = true;

            if (panelGuardarPartidaRoot != null)
            {
                panelGuardarPartidaRoot.SetActive(true);
                panelGuardarPartidaRoot.transform.SetAsLastSibling();
            }

            if (panelGuardarPartidaCanvasGroup != null)
            {
                panelGuardarPartidaCanvasGroup.alpha = 1f;
                panelGuardarPartidaCanvasGroup.interactable = true;
                panelGuardarPartidaCanvasGroup.blocksRaycasts = true;
            }

            RefrescarRanurasParaGuardar();
            AplicarTemaVisual();
        }

        public void CerrarPanelGuardarPartida()
        {
            CerrarConfirmacionBorradoRanura();
            _panelGuardarAbierto = false;

            if (panelGuardarPartidaCanvasGroup != null)
            {
                panelGuardarPartidaCanvasGroup.alpha = 0f;
                panelGuardarPartidaCanvasGroup.interactable = false;
                panelGuardarPartidaCanvasGroup.blocksRaycasts = false;
            }

            if (panelGuardarPartidaRoot != null)
            {
                panelGuardarPartidaRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Carga las partidas actuales desde SaveSystemManager y rellena las 5 tarjetas:
        /// - Las ranuras ocupadas muestran los datos actuales y permiten sobrescribir.
        /// - Las ranuras libres muestran "+ NUEVO ESPACIO" para crear un archivo nuevo.
        /// </summary>
        public void RefrescarRanurasParaGuardar(string mensajeConfirmacion = null)
        {
            _partidasCargadas.Clear();
            List<SaveSlotData> existentes = SaveSystemManager.LoadAllSaveSlots();
            if (existentes != null)
            {
                _partidasCargadas.AddRange(existentes);
            }

            if (cabeceraSubtituloSuperiorText != null)
            {
                cabeceraSubtituloSuperiorText.text = "SOBRESCRIBE UN ESPACIO OCUPADO O ELIGE UNO NUEVO";
            }

            if (cabeceraTituloPrincipalText != null)
            {
                cabeceraTituloPrincipalText.text = "GUARDAR PARTIDA";
            }

            if (cabeceraEstadoContadorText != null)
            {
                cabeceraEstadoContadorText.text = !string.IsNullOrEmpty(mensajeConfirmacion)
                    ? mensajeConfirmacion
                    : $"OCUPADOS: {Mathf.Min(_partidasCargadas.Count, MaxRanurasVisibles)} / {MaxRanurasVisibles}";
            }

            if (ranurasGuardadoUI == null)
            {
                return;
            }

            for (int i = 0; i < ranurasGuardadoUI.Length; i++)
            {
                SaveSlotEntryBinding binding = ranurasGuardadoUI[i];
                if (binding == null || binding.rowRoot == null)
                {
                    continue;
                }

                binding.rowRoot.SetActive(true);

                bool estaOcupada = i < _partidasCargadas.Count;
                TextMeshProUGUI ownerLabel = binding.ownerNameText != null ? binding.ownerNameText : binding.yearAndDealText;
                TextMeshProUGUI researchLabel = binding.researchPointsText != null ? binding.researchPointsText : binding.fansText;

                if (estaOcupada)
                {
                    SaveSlotData data = _partidasCargadas[i];
                    string nombreEstudio = string.IsNullOrWhiteSpace(data.studioName) ? "Mi Empresa" : data.studioName;
                    string nombrePropietario = string.IsNullOrWhiteSpace(data.ownerName) ? "Fundador" : data.ownerName;
                    long dinero = data.money;
                    int puntosInv = Mathf.Max(0, data.researchPoints);

                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = $"{nombreEstudio}  <size=12>(Espacio #{i + 1} • Sobrescribir)</size>";
                    }

                    if (ownerLabel != null)
                    {
                        ownerLabel.text = $"Propietario: {nombrePropietario}   •   Año {data.currentYear}";
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.text = SaveSlotChecker.FormatCurrency(dinero);
                    }

                    if (researchLabel != null)
                    {
                        researchLabel.text = $"Investigación: {puntosInv:N0} PTS";
                    }
                }
                else
                {
                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.text = $"+ NUEVO ESPACIO  <size=12>(#{i + 1})</size>";
                    }

                    if (ownerLabel != null)
                    {
                        ownerLabel.text = "Espacio disponible • Clic para guardar aquí";
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.text = "ESPACIO LIBRE";
                    }

                    if (researchLabel != null)
                    {
                        researchLabel.text = "Crear nuevo archivo .json";
                    }
                }

                AsegurarBotonBorrarEnRanura(binding, i);
                if (binding.deleteSlotButton != null && binding.deleteSlotButton.transform.parent != null)
                {
                    binding.deleteSlotButton.transform.parent.gameObject.SetActive(estaOcupada);
                }
                AjustarDesplazamientoDerechoRanura(binding, estaOcupada);
            }
        }

        private void AsegurarBotonBorrarEnRanura(SaveSlotEntryBinding binding, int index)
        {
            if (binding == null || binding.rowRoot == null || binding.deleteSlotButton != null) return;

            bool usaHorizontalLayout = binding.rowRoot.GetComponent<HorizontalLayoutGroup>() != null;
            Button delBtn;
            Image delBg;
            TextMeshProUGUI delTxt;

            if (usaHorizontalLayout)
            {
                GameObject delCol = new GameObject("ColumnaBorrar", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
                delCol.transform.SetParent(binding.rowRoot.transform, false);
                LayoutElement delColLe = delCol.GetComponent<LayoutElement>();
                delColLe.preferredWidth = 74f;
                delColLe.minWidth = 74f;
                delColLe.flexibleWidth = 0f;
                VerticalLayoutGroup delVlg = delCol.GetComponent<VerticalLayoutGroup>();
                delVlg.padding = new RectOffset(0, 0, 0, 0);
                delVlg.childAlignment = TextAnchor.MiddleCenter;
                delVlg.childControlWidth = true;
                delVlg.childControlHeight = true;
                delVlg.childForceExpandWidth = true;
                delVlg.childForceExpandHeight = false;

                CrearBotonSimple(delCol.transform, "BtnBorrarRanura", "BORRAR", 11f, FontStyles.Bold,
                    out delBtn, out delBg, out delTxt);
                LayoutElement delBtnLe = delBtn.gameObject.AddComponent<LayoutElement>();
                delBtnLe.preferredHeight = 28f;
                delBtnLe.minHeight = 28f;
                delBtnLe.flexibleHeight = 0f;
            }
            else
            {
                // Ranuras prearmadas en escena (sin HorizontalLayoutGroup): anclar nítidamente al borde derecho
                GameObject delCol = new GameObject("ColumnaBorrar", typeof(RectTransform));
                delCol.transform.SetParent(binding.rowRoot.transform, false);
                RectTransform colRt = delCol.GetComponent<RectTransform>();
                colRt.anchorMin = new Vector2(1f, 0.5f);
                colRt.anchorMax = new Vector2(1f, 0.5f);
                colRt.pivot = new Vector2(1f, 0.5f);
                colRt.sizeDelta = new Vector2(74f, 28f);
                colRt.anchoredPosition = new Vector2(-12f, 0f);

                CrearBotonSimple(delCol.transform, "BtnBorrarRanura", "BORRAR", 11f, FontStyles.Bold,
                    out delBtn, out delBg, out delTxt);
                RectTransform btnRt = delBtn.GetComponent<RectTransform>();
                btnRt.anchorMin = Vector2.zero;
                btnRt.anchorMax = Vector2.one;
                btnRt.offsetMin = Vector2.zero;
                btnRt.offsetMax = Vector2.zero;
            }

            int idxBorrar = index;
            delBtn.onClick.AddListener(() => SolicitarBorradoRanura(idxBorrar));

            binding.deleteSlotButton = delBtn;
            binding.deleteSlotBgImage = delBg;
            binding.deleteSlotLabel = delTxt;
        }

        private void AjustarDesplazamientoDerechoRanura(SaveSlotEntryBinding binding, bool reservarEspacioBorrar)
        {
            if (binding == null || binding.rowRoot == null) return;
            if (binding.rowRoot.GetComponent<HorizontalLayoutGroup>() != null) return;

            const float desplazamientoIzq = 86f;
            HashSet<RectTransform> objetivos = new HashSet<RectTransform>();

            void RegistrarObjetivoTexto(TMP_Text texto)
            {
                if (texto == null) return;
                Transform parent = texto.transform.parent;
                if (parent != null && parent != binding.rowRoot.transform && parent is RectTransform parentRt)
                {
                    objetivos.Add(parentRt);
                }
                else if (texto.rectTransform != null)
                {
                    objetivos.Add(texto.rectTransform);
                }
            }

            RegistrarObjetivoTexto(binding.moneyText);
            RegistrarObjetivoTexto(binding.researchPointsText);

            foreach (RectTransform rt in objetivos)
            {
                bool estiradoHorizontal = !Mathf.Approximately(rt.anchorMin.x, rt.anchorMax.x);
                if (estiradoHorizontal)
                {
                    if (!_offsetMaxOriginalDerecha.TryGetValue(rt, out Vector2 origMax))
                    {
                        origMax = rt.offsetMax;
                        _offsetMaxOriginalDerecha[rt] = origMax;
                    }
                    rt.offsetMax = new Vector2(origMax.x - (reservarEspacioBorrar ? desplazamientoIzq : 0f), origMax.y);
                }
                else
                {
                    if (!_anchoredPosOriginalDerecha.TryGetValue(rt, out Vector2 origPos))
                    {
                        origPos = rt.anchoredPosition;
                        _anchoredPosOriginalDerecha[rt] = origPos;
                    }
                    rt.anchoredPosition = new Vector2(origPos.x - (reservarEspacioBorrar ? desplazamientoIzq : 0f), origPos.y);
                }
            }
        }

        private void AsegurarModalConfirmarBorradoRanura()
        {
            if (_modalConfirmarBorradoRoot != null || panelGuardarPartidaRoot == null) return;

            _modalConfirmarBorradoRoot = new GameObject("ModalConfirmarBorradoRanura", typeof(RectTransform), typeof(Image));
            _modalConfirmarBorradoRoot.transform.SetParent(panelGuardarPartidaRoot.transform, false);
            RectTransform rt = _modalConfirmarBorradoRoot.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            _confirmBorradoVeloBg = _modalConfirmarBorradoRoot.GetComponent<Image>();
            _confirmBorradoVeloBg.raycastTarget = true;

            GameObject card = new GameObject("VentanaConfirmarBorrado", typeof(RectTransform), typeof(Image), typeof(Outline));
            card.transform.SetParent(_modalConfirmarBorradoRoot.transform, false);
            RectTransform cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.pivot = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(460f, 224f);
            _confirmBorradoCardBg = card.GetComponent<Image>();
            Outline outl = card.GetComponent<Outline>();
            outl.effectDistance = new Vector2(1.5f, -1.5f);
            outl.effectColor = new Color(1f, 1f, 1f, 0.16f);

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            _confirmBorradoFranjaTop = strip.GetComponent<Image>();
            _confirmBorradoFranjaTop.raycastTarget = false;

            GameObject body = new GameObject("Body", typeof(RectTransform), typeof(VerticalLayoutGroup));
            body.transform.SetParent(card.transform, false);
            RectTransform bRt = body.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.offsetMin = new Vector2(22f, 18f);
            bRt.offsetMax = new Vector2(-22f, -18f);

            VerticalLayoutGroup vlg = body.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            _confirmBorradoTituloText = CrearTexto(body.transform, "Titulo", "¿ELIMINAR PARTIDA PERMANENTEMENTE?", 16f, FontStyles.Bold, TextAlignmentOptions.Center);
            _confirmBorradoTituloText.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            _confirmBorradoMensajeText = CrearTexto(body.transform, "Mensaje", "", 13f, FontStyles.Normal, TextAlignmentOptions.Center);
            _confirmBorradoMensajeText.textWrappingMode = TextWrappingModes.Normal;
            _confirmBorradoMensajeText.overflowMode = TextOverflowModes.Overflow;
            _confirmBorradoMensajeText.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject btnRow = new GameObject("Botones", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            btnRow.transform.SetParent(body.transform, false);
            btnRow.GetComponent<LayoutElement>().preferredHeight = 40f;
            HorizontalLayoutGroup bHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 12f;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = true;
            bHlg.childForceExpandHeight = true;

            CrearBotonSimple(btnRow.transform, "BtnCancelarBorrado", "CANCELAR", 13f, FontStyles.Bold,
                out _btnConfirmarBorradoCancelar, out _bgConfirmarBorradoCancelar, out _txtConfirmarBorradoCancelar);
            _btnConfirmarBorradoCancelar.onClick.AddListener(CerrarConfirmacionBorradoRanura);

            CrearBotonSimple(btnRow.transform, "BtnConfirmarEliminar", "ELIMINAR", 13f, FontStyles.Bold,
                out _btnConfirmarBorradoEliminar, out _bgConfirmarBorradoEliminar, out _txtConfirmarBorradoEliminar);
            _btnConfirmarBorradoEliminar.onClick.AddListener(ConfirmarBorradoRanuraSeleccionada);

            _modalConfirmarBorradoRoot.SetActive(false);
        }

        private void SolicitarBorradoRanura(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _partidasCargadas.Count) return;

            _indiceRanuraPendienteBorrado = slotIndex;
            AsegurarModalConfirmarBorradoRanura();
            if (_modalConfirmarBorradoRoot == null) return;

            SaveSlotData data = _partidasCargadas[slotIndex];
            string empresa = string.IsNullOrWhiteSpace(data.studioName) ? "Mi Empresa" : data.studioName;
            string owner = string.IsNullOrWhiteSpace(data.ownerName) ? "Fundador" : data.ownerName;
            int dia = data.currentDay >= 1 ? Mathf.Clamp(data.currentDay, 1, 31) : 1;
            int mes = Mathf.Clamp(data.currentMonth, 1, 12);
            int ano = data.currentYear >= 2000 ? data.currentYear : 2000;

            _confirmBorradoMensajeText.text =
                $"¿Seguro que deseas eliminar permanentemente <b>{empresa}</b> (Espacio #{slotIndex + 1})?\n" +
                $"Propietario: {owner}  •  Fecha: {dia:00}/{mes:00}/{ano}\n" +
                $"Esta acción borrará todos los archivos de la partida y no se puede deshacer.";

            _modalConfirmarBorradoRoot.SetActive(true);
            _modalConfirmarBorradoRoot.transform.SetAsLastSibling();
            AplicarTemaVisual();
        }

        private void CerrarConfirmacionBorradoRanura()
        {
            _indiceRanuraPendienteBorrado = -1;
            if (_modalConfirmarBorradoRoot != null)
            {
                _modalConfirmarBorradoRoot.SetActive(false);
            }
        }

        private void ConfirmarBorradoRanuraSeleccionada()
        {
            int idx = _indiceRanuraPendienteBorrado;
            CerrarConfirmacionBorradoRanura();

            if (idx < 0 || idx >= _partidasCargadas.Count) return;

            SaveSlotData objetivo = _partidasCargadas[idx];
            string nombre = string.IsNullOrWhiteSpace(objetivo.studioName) ? "Partida" : objetivo.studioName;

            if (SaveSystemManager.DeleteSaveSlot(objetivo))
            {
                if (saveSlotChecker != null)
                {
                    saveSlotChecker.RefreshSaveSlots();
                }

                RefrescarRanurasParaGuardar($"¡'{nombre}' ELIMINADA!");
                AplicarTemaVisual();
            }
        }

        /// <summary>
        /// Guarda los datos actuales del estudio en la ranura seleccionada:
        /// - Si la ranura ya está ocupada, sobrescribe su mismo slotId.
        /// - Si es un espacio nuevo, crea un nuevo slotId y lo guarda en disco.
        /// </summary>
        public void GuardarOSobrescribirEnRanura(int slotIndex)
        {
            ResolverReferencias();

            bool esSobrescritura = slotIndex >= 0 && slotIndex < _partidasCargadas.Count;
            string targetSlotId = esSobrescritura && !string.IsNullOrWhiteSpace(_partidasCargadas[slotIndex].slotId)
                ? _partidasCargadas[slotIndex].slotId
                : $"slot_{slotIndex + 1}_{DateTime.Now:yyyyMMdd_HHmmss_fff}";

            SaveSlotData datosActuales = ConstruirDatosPartidaActual(targetSlotId);
            string rutaGuardada = SaveSystemManager.WriteSaveSlot(datosActuales);
            RegistrarYGuardarDesbloqueosActuales(targetSlotId);

            string accionTexto = esSobrescritura
                ? $"¡SOBRESCRITO EN ESPACIO #{slotIndex + 1}!"
                : $"¡GUARDADO EN NUEVO ESPACIO #{slotIndex + 1}!";

            Debug.Log($"[GuardarPartida] {accionTexto} Estudio: '{datosActuales.studioName}', Propietario: '{datosActuales.ownerName}', Capital: ${datosActuales.money:N0} USD, Investigación: {datosActuales.researchPoints} PTS -> Archivo: {rutaGuardada}");

            if (saveSlotChecker != null)
            {
                saveSlotChecker.RefreshSaveSlots();
            }

            RefrescarRanurasParaGuardar(accionTexto);
            AplicarTemaVisual();
        }

        private SaveSlotData ConstruirDatosPartidaActual(string slotId)
        {
            string owner = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.OwnerName)
                ? studioHudController.OwnerName
                : "Alex Mercer";

            string company = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName
                : "NovaByte Studios";

            long money = studioHudController != null
                ? studioHudController.CurrentMoneyMxn
                : StudioHUDController.StartingMoneyMxn;

            int research = studioHudController != null
                ? studioHudController.CurrentResearchPoints
                : StudioHUDController.StartingResearchPoints;

            long fansActualesEstudio = studioHudController != null
                ? studioHudController.FansTotalesEstudio
                : fansTotalesEstudio;
            fansTotalesEstudio = Math.Max(0L, fansActualesEstudio);

            string activeProj = (studioHudController != null && studioHudController.HasActiveProject)
                ? studioHudController.ActiveProjectTitle
                : "";

            float activeProg = (studioHudController != null && studioHudController.HasActiveProject)
                ? studioHudController.ActiveProjectProgress01
                : 0f;

            int year = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            int month = timeControlManager != null ? timeControlManager.CurrentMonth : 1;
            int day = timeControlManager != null ? Mathf.Clamp(timeControlManager.CurrentDay, 1, 31) : 1;

            EmpresasConsolas gestorEmpresas = FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            List<string> empresasPartida = gestorEmpresas != null
                ? new List<string>(gestorEmpresas.IdsEmpresasActivasEnPartida)
                : new List<string>();

            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            string resenasJson = vj != null
                ? JsonUtility.ToJson(vj.HistorialResenas.ExportarDatos())
                : "";

            GotyJuego goty = FindAnyObjectByType<GotyJuego>(FindObjectsInactive.Include);
            string gotyJson = goty != null
                ? JsonUtility.ToJson(goty.HistorialTrofeos.ExportarDatos())
                : "";

            Anuncios gestorAnuncios = FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            string anunciosJson = gestorAnuncios != null
                ? JsonUtility.ToJson(gestorAnuncios.ExportarDatos())
                : "";

            VentasMensualesJuego ventasMensuales = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            string ventasMensualesJson = ventasMensuales != null
                ? JsonUtility.ToJson(ventasMensuales.ExportarDatos())
                : "";

            EmpresaJugador empresaJugador = FindAnyObjectByType<EmpresaJugador>(FindObjectsInactive.Include);
            if (empresaJugador == null)
            {
                GameObject hostEmpresa = studioHudController != null ? studioHudController.gameObject : gameObject;
                empresaJugador = hostEmpresa.AddComponent<EmpresaJugador>();
            }
            DatosEmpresaJugador datosEmpresa = empresaJugador.ExportarDatos();
            string empresaJugadorJson = datosEmpresa != null ? JsonUtility.ToJson(datosEmpresa) : "";

            // Mantener coherencia exacta entre el desarrollo en vivo y los metadatos rápidos del slot
            if (datosEmpresa != null && datosEmpresa.juegoEnDesarrollo != null &&
                datosEmpresa.juegoEnDesarrollo.tieneProyectoActivo &&
                datosEmpresa.juegoEnDesarrollo.proyecto != null)
            {
                activeProj = datosEmpresa.juegoEnDesarrollo.proyecto.nombreVideojuego ?? "";
                activeProg = Mathf.Clamp01(datosEmpresa.juegoEnDesarrollo.progresoPorcentaje / 100f);
            }
            else
            {
                activeProj = "";
                activeProg = 0f;
            }

            return new SaveSlotData
            {
                slotId = slotId,
                ownerName = owner,
                studioName = company,
                currentYear = year,
                currentMonth = month,
                currentDay = day,
                money = money,
                researchPoints = research,
                fans = fansTotalesEstudio,
                fansTotalesEstudio = fansTotalesEstudio,
                activeProjectName = activeProj,
                activeProjectProgress = activeProg,
                activeDeal = "Oficina Independiente",
                lastSavedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                idsEmpresasConsolas = empresasPartida,
                idsDesbloqueados = RecopilarTodosLosDesbloqueosActuales(),
                datosResenasJson = resenasJson,
                datosGotyJson = gotyJson,
                datosAnunciosJson = anunciosJson,
                datosEmpresaJugadorJson = empresaJugadorJson,
                datosVentasMensualesJson = ventasMensualesJson
            };
        }

        private void HandleThemeApplied(MenuColorTheme theme, int themeIndex)
        {
            AplicarTemaVisual();
        }

        public void AplicarTemaVisual()
        {
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette palette = MenuThemeController.BuildCreationModalPalette(theme);

            // Barras del ícono de 3 rayas
            Color iconColor = new Color32(248, 250, 252, 255);
            for (int i = 0; i < _barrasTresRayas.Count; i++)
            {
                if (_barrasTresRayas[i] != null)
                {
                    _barrasTresRayas[i].color = iconColor;
                }
            }

            // 1. Estilo del pequeño menú desplegable (esquina inferior izquierda)
            if (menuDesplegableFondoImage != null)
            {
                menuDesplegableFondoImage.color = palette.modalPanelBackground;
            }

            if (_menuDesplegableFranjaSuperior != null)
            {
                _menuDesplegableFranjaSuperior.color = palette.topAccentStripColor;
            }

            if (menuDesplegableBordeOutline != null)
            {
                menuDesplegableBordeOutline.effectColor = palette.headerDividerColor;
            }

            // 1er botón: Guardar Partida (destacado con acento naranja/ámbar)
            StyleDropdownButton(
                botonOpcionGuardarPartida,
                botonOpcionGuardarFondoImage,
                botonOpcionGuardarTexto,
                palette.footerNextBtnBg,
                palette.footerNextBtnHover,
                palette.footerNextBtnPressed,
                palette.footerNextBtnText);

            // 2do botón: Volver al Menú (estilo secundario limpio)
            StyleDropdownButton(
                botonOpcionVolverAlMenu,
                botonOpcionVolverFondoImage,
                botonOpcionVolverTexto,
                palette.footerBackBtnBg,
                palette.footerBackBtnHover,
                palette.footerBackBtnPressed,
                palette.footerBackBtnText);

            // 2. Estilo del panel de Guardado de Partidas (mismo acabado translúcido que Continuar Juego)
            if (panelGuardarVeloImage != null)
            {
                panelGuardarVeloImage.color = palette.backdropVeilColor;
            }

            if (panelGuardarTarjetaImage != null)
            {
                panelGuardarTarjetaImage.color = palette.modalPanelBackground;
            }

            if (panelGuardarFranjaSuperiorImage != null)
            {
                panelGuardarFranjaSuperiorImage.color = palette.topAccentStripColor;
            }

            if (panelGuardarCabeceraSurfaceImage != null)
            {
                panelGuardarCabeceraSurfaceImage.color = palette.cardUnlockedBg;
            }

            if (cabeceraSubtituloSuperiorText != null)
            {
                cabeceraSubtituloSuperiorText.color = palette.topAccentStripColor;
            }

            if (cabeceraTituloPrincipalText != null)
            {
                cabeceraTituloPrincipalText.color = palette.headerTitleColor;
            }

            if (cabeceraEstadoContadorText != null)
            {
                cabeceraEstadoContadorText.color = palette.topAccentStripColor;
            }

            if (ranurasGuardadoUI != null)
            {
                for (int i = 0; i < ranurasGuardadoUI.Length; i++)
                {
                    SaveSlotEntryBinding binding = ranurasGuardadoUI[i];
                    if (binding == null || binding.rowRoot == null) continue;

                    bool ocupada = i < _partidasCargadas.Count;
                    Image rowImg = binding.rowRoot.GetComponent<Image>();
                    if (rowImg != null) rowImg.color = Color.white;

                    if (binding.selectSlotButton != null)
                    {
                        ColorBlock cb = binding.selectSlotButton.colors;
                        cb.normalColor = ocupada ? palette.cardUnlockedBg : palette.cardLockedBg;
                        cb.highlightedColor = palette.cardUnlockedHoverBg;
                        cb.pressedColor = palette.cardUnlockedPressedBg;
                        cb.selectedColor = ocupada ? palette.cardUnlockedBg : palette.cardLockedBg;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        binding.selectSlotButton.colors = cb;
                    }

                    if (binding.studioNameText != null)
                    {
                        binding.studioNameText.color = ocupada ? palette.cardUnlockedTitleText : palette.topAccentStripColor;
                    }

                    TextMeshProUGUI ownerLabel = binding.ownerNameText != null ? binding.ownerNameText : binding.yearAndDealText;
                    if (ownerLabel != null)
                    {
                        ownerLabel.color = palette.cardUnlockedDescText;
                    }

                    if (binding.moneyText != null)
                    {
                        binding.moneyText.color = palette.topAccentStripColor;
                    }

                    TextMeshProUGUI researchLabel = binding.researchPointsText != null ? binding.researchPointsText : binding.fansText;
                    if (researchLabel != null)
                    {
                        researchLabel.color = palette.cardUnlockedDescText;
                    }

                    if (binding.deleteSlotButton != null && binding.deleteSlotBgImage != null && binding.deleteSlotLabel != null)
                    {
                        Color dangerBg = palette.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
                        Color dangerHover = palette.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
                        Color dangerPressed = palette.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
                        StyleDropdownButton(
                            binding.deleteSlotButton,
                            binding.deleteSlotBgImage,
                            binding.deleteSlotLabel,
                            dangerBg, dangerHover, dangerPressed,
                            new Color32(252, 248, 248, 255));
                    }
                }
            }

            StyleDropdownButton(
                botonCerrarPanelGuardar,
                botonCerrarPanelGuardarImage,
                botonCerrarPanelGuardarTexto,
                palette.footerBackBtnBg,
                palette.footerBackBtnHover,
                palette.footerBackBtnPressed,
                palette.footerBackBtnText);

            if (_modalConfirmarBorradoRoot != null)
            {
                Color velo = palette.backdropVeilColor;
                velo.a = Mathf.Max(velo.a, 0.75f);
                _confirmBorradoVeloBg.color = velo;
                _confirmBorradoCardBg.color = palette.modalPanelBackground;

                Color dangerBg = palette.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
                Color dangerHover = palette.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
                Color dangerPressed = palette.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
                Color dangerText = new Color32(252, 248, 248, 255);

                _confirmBorradoFranjaTop.color = dangerBg;
                _confirmBorradoTituloText.color = palette.headerTitleColor;
                _confirmBorradoMensajeText.color = palette.headerSubtitleColor;

                StyleDropdownButton(
                    _btnConfirmarBorradoCancelar,
                    _bgConfirmarBorradoCancelar,
                    _txtConfirmarBorradoCancelar,
                    palette.footerBackBtnBg,
                    palette.footerBackBtnHover,
                    palette.footerBackBtnPressed,
                    palette.footerBackBtnText);

                StyleDropdownButton(
                    _btnConfirmarBorradoEliminar,
                    _bgConfirmarBorradoEliminar,
                    _txtConfirmarBorradoEliminar,
                    dangerBg,
                    dangerHover,
                    dangerPressed,
                    dangerText);
            }
        }

        private static void StyleDropdownButton(
            Button btn,
            Image bgImg,
            TextMeshProUGUI label,
            Color normalBg,
            Color hoverBg,
            Color pressedBg,
            Color textCol)
        {
            if (bgImg != null)
            {
                bgImg.color = Color.white;
            }

            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normalBg;
                cb.highlightedColor = hoverBg;
                cb.pressedColor = pressedBg;
                cb.selectedColor = normalBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }

            if (label != null)
            {
                label.color = textCol;
            }
        }

        // =====================================================================
        // PERSISTENCIA DE DESBLOQUEOS PERMANENTES (CALIDAD GRÁFICA Y DOBLAJE)
        // =====================================================================

        public IReadOnlyList<string> DesbloqueosPermanentes => desbloqueosPermanentes;

        public static List<string> RecopilarTodosLosDesbloqueosActuales()
        {
            HashSet<string> conjunto = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            List<string> grafIds = ReglasProduccion.ObtenerIdsTecnologiasGraficasDesbloqueadas();
            for (int i = 0; i < grafIds.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(grafIds[i])) conjunto.Add(grafIds[i]);
            }

            List<string> dobIds = IdiomaDoblajeJuegos.ObtenerIdsEstudiosDesbloqueados();
            for (int i = 0; i < dobIds.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(dobIds[i])) conjunto.Add(dobIds[i]);
            }

            List<string> audioIds = MusicaAudioJuego.ObtenerIdsAudioDesbloqueados();
            for (int i = 0; i < audioIds.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(audioIds[i])) conjunto.Add(audioIds[i]);
            }

            List<string> tecIds = CalidadTecnicaJuegos.ObtenerIdsTecnicosDesbloqueados();
            for (int i = 0; i < tecIds.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(tecIds[i])) conjunto.Add(tecIds[i]);
            }

            List<string> mundoIds = MundoProgresion.ObtenerIdsMundoDesbloqueados();
            for (int i = 0; i < mundoIds.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(mundoIds[i])) conjunto.Add(mundoIds[i]);
            }

            TematicasJuegos tematicas = FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (tematicas != null)
            {
                List<string> temIds = tematicas.ObtenerIdsTematicasDesbloqueadasExtra();
                for (int i = 0; i < temIds.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(temIds[i])) conjunto.Add(temIds[i]);
                }
            }

            GenerosJuegos generos = FindAnyObjectByType<GenerosJuegos>(FindObjectsInactive.Include);
            if (generos != null)
            {
                List<string> genIds = generos.ObtenerIdsGenerosDesbloqueados();
                for (int i = 0; i < genIds.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(genIds[i])) conjunto.Add(genIds[i]);
                }
            }

            DimensionEstiloVisual dimEst = FindAnyObjectByType<DimensionEstiloVisual>(FindObjectsInactive.Include);
            if (dimEst != null)
            {
                List<string> estIds = dimEst.ObtenerIdsEstilosDesbloqueadosExtra();
                for (int i = 0; i < estIds.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(estIds[i])) conjunto.Add(estIds[i]);
                }
            }

            return new List<string>(conjunto);
        }

        public static void AplicarListaDesbloqueosASistemas(IEnumerable<string> ids)
        {
            List<string> lista = ids != null ? new List<string>(ids) : new List<string>();
            ReglasProduccion.CargarTecnologiasGraficasDesbloqueadas(lista);
            IdiomaDoblajeJuegos.CargarEstudiosDesbloqueados(lista);
            MusicaAudioJuego.CargarAudioDesbloqueado(lista);
            CalidadTecnicaJuegos.CargarTecnicosDesbloqueados(lista);
            MundoProgresion.CargarMundoDesbloqueado(lista);

            TematicasJuegos tematicas = FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (tematicas != null)
            {
                tematicas.CargarTematicasDesbloqueadasExtra(lista);
            }

            GenerosJuegos generos = FindAnyObjectByType<GenerosJuegos>(FindObjectsInactive.Include);
            if (generos != null)
            {
                generos.CargarGenerosDesbloqueados(lista);
            }

            DimensionEstiloVisual dimEst = FindAnyObjectByType<DimensionEstiloVisual>(FindObjectsInactive.Include);
            if (dimEst != null)
            {
                dimEst.CargarEstilosDesbloqueadosExtra(lista);
            }
        }

        /// <summary>
        /// Reinicia absolutamente todos los desbloqueos de todos los sistemas al estado inicial
        /// de una partida nueva (sin heredar desbloqueos de partidas anteriores).
        /// </summary>
        public static void ReiniciarTodosLosDesbloqueos()
        {
            AplicarListaDesbloqueosASistemas(Array.Empty<string>());

            GuardarPartida instancia = FindAnyObjectByType<GuardarPartida>(FindObjectsInactive.Include);
            if (instancia != null)
            {
                instancia.desbloqueosPermanentes = new List<string>();
                instancia.fansTotalesEstudio = 0L;
            }

            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (vj != null)
            {
                vj.ReiniciarParaNuevaPartida();
            }
        }

        /// <summary>
        /// Sincroniza la lista en memoria de la partida actual y, únicamente cuando se guarda en una
        /// ranura específica (slotId), persiste el archivo dedicado a esa ranura (nunca en PlayerPrefs global).
        /// </summary>
        public static void RegistrarYGuardarDesbloqueosActuales(string slotId = null)
        {
            List<string> actuales = RecopilarTodosLosDesbloqueosActuales();

            GuardarPartida instancia = FindAnyObjectByType<GuardarPartida>(FindObjectsInactive.Include);
            long fansGuardar = 0L;
            if (instancia != null)
            {
                instancia.ResolverReferencias();
                instancia.desbloqueosPermanentes = new List<string>(actuales);
                if (instancia.studioHudController != null)
                {
                    instancia.fansTotalesEstudio = instancia.studioHudController.FansTotalesEstudio;
                }
                fansGuardar = instancia.fansTotalesEstudio;
            }

            // Solo escribir a disco cuando se guarda explícitamente una ranura de partida (aislamiento total por partida)
            if (string.IsNullOrWhiteSpace(slotId))
            {
                return;
            }

            DatosDesbloqueosGuardados payload = new DatosDesbloqueosGuardados
            {
                slotId = slotId,
                fansTotalesEstudio = fansGuardar,
                idsDesbloqueados = actuales
            };

            string json = JsonUtility.ToJson(payload, true);

            try
            {
                string ruta = ObtenerRutaArchivoDesbloqueos(slotId);
                string dir = Path.GetDirectoryName(ruta);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.WriteAllText(ruta, json);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[GuardarPartida] No se pudo guardar archivo de desbloqueos para '{slotId}': {ex.Message}");
            }
        }

        /// <summary>
        /// Carga EXCLUSIVAMENTE los desbloqueos pertenecientes a la ranura indicada (reemplazando
        /// completamente cualquier estado previo en memoria; nunca mezcla desbloqueos de otras partidas).
        /// </summary>
        public void CargarDesbloqueosGuardados(string slotId, IEnumerable<string> idsDesdeSlot = null)
        {
            DatosDesbloqueosGuardados cargados = null;

            if (!string.IsNullOrWhiteSpace(slotId))
            {
                string ruta = ObtenerRutaArchivoDesbloqueos(slotId);
                if (File.Exists(ruta))
                {
                    try
                    {
                        string jsonArchivo = File.ReadAllText(ruta);
                        if (!string.IsNullOrWhiteSpace(jsonArchivo))
                        {
                            cargados = JsonUtility.FromJson<DatosDesbloqueosGuardados>(jsonArchivo);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[GuardarPartida] Error al leer desbloqueos de '{ruta}': {ex.Message}");
                    }
                }
            }

            HashSet<string> idsDeEstaPartida = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (cargados != null && cargados.idsDesbloqueados != null)
            {
                for (int i = 0; i < cargados.idsDesbloqueados.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(cargados.idsDesbloqueados[i]))
                        idsDeEstaPartida.Add(cargados.idsDesbloqueados[i].Trim());
                }
            }
            if (idsDesdeSlot != null)
            {
                foreach (string id in idsDesdeSlot)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                        idsDeEstaPartida.Add(id.Trim());
                }
            }

            // Reemplazo estricto (NUNCA unión con otra sesión previa)
            desbloqueosPermanentes = new List<string>(idsDeEstaPartida);
            AplicarListaDesbloqueosASistemas(desbloqueosPermanentes);

            VideoJuegos vj = FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (vj != null)
            {
                vj.ReiniciarParaNuevaPartida();
            }

            if (cargados != null && cargados.fansTotalesEstudio > 0L)
            {
                fansTotalesEstudio = cargados.fansTotalesEstudio;
                if (studioHudController != null && studioHudController.FansTotalesEstudio <= 0L)
                {
                    studioHudController.EstablecerFansEstudio(fansTotalesEstudio);
                }
            }
            else if (studioHudController != null)
            {
                fansTotalesEstudio = studioHudController.FansTotalesEstudio;
            }
        }

        private static string ObtenerRutaArchivoDesbloqueos(string slotId)
        {
            string safeId = string.IsNullOrWhiteSpace(slotId) ? "slot_1" : slotId.Trim();
            string dir = SaveSystemManager.GetSaveDirectory();
            return Path.Combine(dir, $"{UnlockFilePrefix}{safeId}{UnlockFileExtension}");
        }
    }
}