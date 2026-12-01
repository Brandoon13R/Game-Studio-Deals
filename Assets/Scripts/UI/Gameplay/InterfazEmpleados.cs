using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla la interfaz modal de Gestión de Personal y Contratación mediante Ojeadores:
    /// - Barra lateral izquierda con 2 botones funcionando como pestañas:
    ///   1. Ojeadores: muestra los 3 niveles de ojeador en forma de mosaico y, al seleccionar uno,
    ///      despliega los 3 empleados candidatos generados con sus estadísticas y pago mensual.
    ///   2. Contratados: muestra en formato de mosaico (con scroll) todos los empleados contratados.
    /// - Integrado con Empleados.cs y con la plantilla visual GameCreationModalPalette de MenuThemeController.cs.
    /// </summary>
    public class InterfazEmpleados : MonoBehaviour
    {
        private enum PestanaPersonal
        {
            Ojeadores = 0,
            Contratados = 1
        }

        private class TarjetaOjeadorUI
        {
            public int nivel;
            public Button boton;
            public Image fondo;
            public Outline borde;
            public Image franjaSuperior;
            public TextMeshProUGUI etiquetaNivel;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI rangoStats;
            public TextMeshProUGUI descripcion;
            public Image badgeFondo;
            public TextMeshProUGUI badgeTexto;
        }

        private class TarjetaCandidatoUI
        {
            public GameObject root;
            public Image fondo;
            public Outline borde;
            public Image franjaSuperior;
            public TextMeshProUGUI nombreText;
            public TextMeshProUGUI codigoValText;
            public TextMeshProUGUI disenoValText;
            public TextMeshProUGUI velocidadValText;
            public Image codigoBarBg;
            public Image codigoBarFill;
            public Image disenoBarBg;
            public Image disenoBarFill;
            public Image velocidadBarBg;
            public Image velocidadBarFill;
            public Image pagoBg;
            public TextMeshProUGUI pagoMensualText;
            public Button botonContratar;
            public Image botonContratarBg;
            public TextMeshProUGUI botonContratarText;
        }

        private class TarjetaContratadoUI
        {
            public GameObject root;
            public Image fondo;
            public Image franjaSuperior;
            public TextMeshProUGUI nombreText;
            public TextMeshProUGUI statsResumenText;
            public Image codigoBarBg;
            public Image codigoBarFill;
            public Image disenoBarBg;
            public Image disenoBarFill;
            public Image velocidadBarBg;
            public Image velocidadBarFill;
            public Image pagoBg;
            public TextMeshProUGUI pagoMensualText;
            public Button botonDespedir;
            public Image botonDespedirBg;
            public TextMeshProUGUI botonDespedirText;
        }

        private struct InfoOjeador
        {
            public int nivel;
            public string titulo;
            public string rangoStats;
            public string descripcion;
        }

        private static readonly InfoOjeador[] CatalogoOjeadores =
        {
            new InfoOjeador
            {
                nivel = 1,
                titulo = "Ojeador Local",
                rangoStats = "Habilidades: 50 - 59",
                descripcion = "Talento emergente con nóminas accesibles."
            },
            new InfoOjeador
            {
                nivel = 2,
                titulo = "Ojeador Profesional",
                rangoStats = "Habilidades: 60 - 69",
                descripcion = "Equilibrio entre calidad y velocidad."
            },
            new InfoOjeador
            {
                nivel = 3,
                titulo = "Ojeador de Élite",
                rangoStats = "Habilidades: 70 - 80",
                descripcion = "Veteranos para proyectos ambiciosos."
            }
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private Empleados logicaEmpleados;
        [SerializeField] private MenuThemeController themeController;

        [Header("Recursos Visuales (Opcionales)")]
        [SerializeField] private TMP_FontAsset fuenteBold;
        [SerializeField] private TMP_FontAsset fuenteRegular;
        [SerializeField] private Sprite spriteTarjetaRedondeada;

        // Raíz y contenedor principal del modal
        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;

        // Encabezado
        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private TextMeshProUGUI _resumenPlantillaHeaderText;

        // Barra lateral izquierda (2 botones funcionando como pestañas)
        private Image _sidebarFondoImage;
        private Button _btnTabOjeadores;
        private Image _bgTabOjeadores;
        private Image _franjaTabOjeadores;
        private TextMeshProUGUI _txtTabOjeadores;

        private Button _btnTabContratados;
        private Image _bgTabContratados;
        private Image _franjaTabContratados;
        private TextMeshProUGUI _txtTabContratados;

        // Panel 1: Ojeadores + 3 Candidatos
        private GameObject _panelOjeadoresObj;
        private TextMeshProUGUI _tituloSeccionOjeadores;
        private readonly TarjetaOjeadorUI[] _tarjetasOjeadores = new TarjetaOjeadorUI[3];
        private TextMeshProUGUI _tituloSeccionCandidatos;
        private Button _btnBuscarNuevos;
        private Image _bgBtnBuscarNuevos;
        private TextMeshProUGUI _txtBtnBuscarNuevos;
        private GameObject _estadoVacioCandidatosObj;
        private Image _estadoVacioCandidatosBg;
        private TextMeshProUGUI _estadoVacioCandidatosText;
        private GameObject _filaCandidatosObj;
        private readonly TarjetaCandidatoUI[] _tarjetasCandidatos = new TarjetaCandidatoUI[3];

        // Panel 2: Empleados Contratados en Mosaico
        private GameObject _panelContratadosObj;
        private TextMeshProUGUI _tituloSeccionContratados;
        private TextMeshProUGUI _nominaTotalContratadosText;
        private GameObject _estadoVacioContratadosObj;
        private Image _estadoVacioContratadosBg;
        private TextMeshProUGUI _estadoVacioContratadosText;
        private GameObject _scrollContratadosObj;
        private Image _scrollContratadosBg;
        private RectTransform _gridContratadosContent;
        private readonly List<TarjetaContratadoUI> _tarjetasContratados = new List<TarjetaContratadoUI>();

        // Pie de página
        private TextMeshProUGUI _mensajeEstadoFooterText;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        private PestanaPersonal _pestanaActiva = PestanaPersonal.Ojeadores;
        private int _nivelOjeadorSeleccionado = 0; // 0 = ninguno aún, 1..3 = seleccionado
        private bool _uiConstruida;
        private bool _estaAbierto;

        public bool EstaAbierto => _estaAbierto;
        public int NivelOjeadorSeleccionado => _nivelOjeadorSeleccionado;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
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

        private void Update()
        {
            if (!_estaAbierto)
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
                CerrarInterfazEmpleados();
            }
        }

        private void ResolverReferencias()
        {
            if (logicaEmpleados == null)
            {
                logicaEmpleados = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>();
            }
            if (logicaEmpleados == null)
            {
                logicaEmpleados = gameObject.AddComponent<Empleados>();
            }

            if (themeController == null)
            {
                themeController = GetComponent<MenuThemeController>() ?? FindAnyObjectByType<MenuThemeController>();
            }
        }

        /// <summary>
        /// Abre el modal de Gestión de Personal (Ojeadores y Empleados Contratados).
        /// </summary>
        public void AbrirInterfazEmpleados(TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();

            if (fuenteReferencia != null)
            {
                if (fuenteBold == null) fuenteBold = fuenteReferencia;
                if (fuenteRegular == null) fuenteRegular = fuenteReferencia;
            }
            else if (fuenteBold == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null)
                {
                    fuenteBold = cualquierTmp.font;
                    if (fuenteRegular == null) fuenteRegular = cualquierTmp.font;
                }
            }

            if (!_uiConstruida)
            {
                ConstruirInterfazCompleta();
                _uiConstruida = true;
            }

            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            ActualizarMensajeEstado("Selecciona un ojeador para buscar 3 empleados disponibles o revisa tu equipo contratado.");
            CambiarPestana(PestanaPersonal.Ojeadores);
        }

        public void CerrarInterfazEmpleados()
        {
            _estaAbierto = false;
            if (_modalCanvasGroup != null)
            {
                _modalCanvasGroup.alpha = 0f;
                _modalCanvasGroup.interactable = false;
                _modalCanvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null)
            {
                _modalRoot.SetActive(false);
            }
        }

        public void SeleccionarPestanaOjeadores() => CambiarPestana(PestanaPersonal.Ojeadores);
        public void SeleccionarPestanaContratados() => CambiarPestana(PestanaPersonal.Contratados);

        private void CambiarPestana(PestanaPersonal nuevaPestana)
        {
            _pestanaActiva = nuevaPestana;

            if (_panelOjeadoresObj != null)
            {
                _panelOjeadoresObj.SetActive(_pestanaActiva == PestanaPersonal.Ojeadores);
            }
            if (_panelContratadosObj != null)
            {
                _panelContratadosObj.SetActive(_pestanaActiva == PestanaPersonal.Contratados);
            }

            RefrescarContenidoCompleto();
            AplicarTemaVisual();
        }

        /// <summary>
        /// Al seleccionar un ojeador (Nivel 1, 2 o 3), genera y muestra los 3 empleados a elegir.
        /// </summary>
        public void SeleccionarOjeador(int nivel)
        {
            ResolverReferencias();
            _nivelOjeadorSeleccionado = Mathf.Clamp(nivel, 1, 3);

            if (logicaEmpleados != null)
            {
                logicaEmpleados.GenerarCandidatos(_nivelOjeadorSeleccionado);
            }

            string nombreOjeador = CatalogoOjeadores[_nivelOjeadorSeleccionado - 1].titulo;
            ActualizarMensajeEstado($"{nombreOjeador} (Nivel {_nivelOjeadorSeleccionado}) ha encontrado 3 candidatos disponibles.");

            RefrescarContenidoCompleto();
            AplicarTemaVisual();
        }

        private void OnContratarCandidatoClicked(int indiceCandidato)
        {
            ResolverReferencias();
            if (logicaEmpleados == null)
            {
                return;
            }

            IReadOnlyList<Trabajadores> candidatos = logicaEmpleados.CandidatosDisponibles;
            if (indiceCandidato < 0 || indiceCandidato >= candidatos.Count)
            {
                return;
            }

            Trabajadores elegido = candidatos[indiceCandidato];
            string nombre = elegido.nombreCompleto;
            float sueldo = elegido.sueldoMensual;

            if (logicaEmpleados.ContratarCandidato(indiceCandidato))
            {
                ActualizarMensajeEstado($"¡{nombre} contratado! Pago mensual: ${sueldo:N0} USD / mes.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void OnDespedirEmpleadoClicked(int indiceEmpleado)
        {
            ResolverReferencias();
            if (logicaEmpleados == null)
            {
                return;
            }

            IReadOnlyList<Trabajadores> contratados = logicaEmpleados.PersonalContratado;
            if (indiceEmpleado < 0 || indiceEmpleado >= contratados.Count)
            {
                return;
            }

            Trabajadores empleado = contratados[indiceEmpleado];
            string nombre = empleado.nombreCompleto;
            float sueldo = empleado.sueldoMensual;

            if (logicaEmpleados.DespedirEmpleado(indiceEmpleado))
            {
                ActualizarMensajeEstado($"{nombre} ha sido despedido. Ahorro en nómina: ${sueldo:N0} USD / mes.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida)
            {
                AplicarTemaVisual();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN DE LA INTERFAZ MODAL (UNIFICADA CON GAME CREATION MODALS)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform parentCanvas = canvas != null ? canvas.transform : transform;
            Transform hudParent = parentCanvas.Find("StudioGameplayHUDPanel");
            if (hudParent != null)
            {
                parentCanvas = hudParent;
            }

            // 1. Velo oscuro de pantalla completa
            _modalRoot = new GameObject("PanelEmpleadosModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            // 2. Contenedor modal centrado
            GameObject panel = new GameObject("VentanaEmpleados", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(1040f, 610f);
            panelRt.anchoredPosition = new Vector2(0f, -6f);
            _panelPrincipalImage = panel.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_panelPrincipalImage);

            // Franja superior de acento (4px, mismo estilo que los modales de creación)
            GameObject franja = new GameObject("FranjaSuperiorAcento", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform franjaRt = franja.GetComponent<RectTransform>();
            franjaRt.anchorMin = new Vector2(0f, 1f);
            franjaRt.anchorMax = new Vector2(1f, 1f);
            franjaRt.pivot = new Vector2(0.5f, 1f);
            franjaRt.sizeDelta = new Vector2(0f, 4f);
            franjaRt.anchoredPosition = Vector2.zero;
            _franjaSuperiorImage = franja.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Layout Vertical Principal
            GameObject layoutRoot = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutRoot.transform.SetParent(panel.transform, false);
            RectTransform layoutRt = layoutRoot.GetComponent<RectTransform>();
            layoutRt.anchorMin = Vector2.zero;
            layoutRt.anchorMax = Vector2.one;
            layoutRt.offsetMin = new Vector2(24f, 18f);
            layoutRt.offsetMax = new Vector2(-24f, -16f);

            VerticalLayoutGroup mainVlg = layoutRoot.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 3. Encabezado limpio (sin caja dentro de caja)
            ConstruirEncabezado(layoutRoot.transform);

            // Línea divisoria horizontal sutil
            GameObject dividerObj = new GameObject("LineaDivisoriaHeader", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            dividerObj.transform.SetParent(layoutRoot.transform, false);
            LayoutElement divLe = dividerObj.GetComponent<LayoutElement>();
            divLe.preferredHeight = 1.5f;
            divLe.minHeight = 1.5f;
            _lineaDivisoriaHeader = dividerObj.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 4. Área Central Dividida: Izquierda (2 Pestañas) + Derecha (Contenido)
            GameObject areaCentral = new GameObject("AreaCentralDividida", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            areaCentral.transform.SetParent(layoutRoot.transform, false);
            LayoutElement areaLe = areaCentral.GetComponent<LayoutElement>();
            areaLe.flexibleHeight = 1f;
            areaLe.minHeight = 400f;

            HorizontalLayoutGroup areaHlg = areaCentral.GetComponent<HorizontalLayoutGroup>();
            areaHlg.spacing = 16f;
            areaHlg.childControlWidth = true;
            areaHlg.childControlHeight = true;
            areaHlg.childForceExpandWidth = false;
            areaHlg.childForceExpandHeight = true;

            ConstruirBarraLateralIzquierda(areaCentral.transform);
            ConstruirColumnaContenidoDerecha(areaCentral.transform);

            // 5. Pie de página
            ConstruirBarraInferior(layoutRoot.transform);
        }

        private void ConstruirEncabezado(Transform parent)
        {
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(parent, false);
            LayoutElement headerLe = header.GetComponent<LayoutElement>();
            headerLe.preferredHeight = 68f;
            headerLe.minHeight = 68f;
            headerLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = header.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Bloque Izquierdo: Breadcrumb + Título + Subtítulo
            GameObject leftCol = new GameObject("HeaderIzquierda", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            leftCol.transform.SetParent(header.transform, false);
            leftCol.GetComponent<LayoutElement>().flexibleWidth = 1f;

            VerticalLayoutGroup leftVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            leftVlg.spacing = 2f;
            leftVlg.childControlWidth = true;
            leftVlg.childControlHeight = true;
            leftVlg.childForceExpandWidth = true;
            leftVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(leftCol.transform, "MigasPan", "GESTIÓN DE PERSONAL  •  OJEADORES Y PLANTILLA", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _migasPanText.characterSpacing = 2.4f;
            _migasPanText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement migasLe = _migasPanText.gameObject.AddComponent<LayoutElement>();
            migasLe.preferredHeight = 16f;
            migasLe.minHeight = 16f;

            _tituloHeaderText = CrearTexto(leftCol.transform, "Titulo", "Personal del Estudio", 22f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement titLe = _tituloHeaderText.gameObject.AddComponent<LayoutElement>();
            titLe.preferredHeight = 32f;
            titLe.minHeight = 32f;

            _subtituloHeaderText = CrearTexto(leftCol.transform, "Subtitulo", "Contrata talento por nivel de ojeador o administra tus empleados actuales", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _subtituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement subLe = _subtituloHeaderText.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 16f;
            subLe.minHeight = 16f;

            // Bloque Derecho: Resumen rápido (Plantilla y Nómina Mensual)
            GameObject rightCol = new GameObject("HeaderDerecha", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            rightCol.transform.SetParent(header.transform, false);
            LayoutElement rightLe = rightCol.GetComponent<LayoutElement>();
            rightLe.preferredWidth = 340f;
            rightLe.flexibleWidth = 0f;

            VerticalLayoutGroup rightVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rightVlg.childAlignment = TextAnchor.MiddleRight;
            rightVlg.childControlWidth = true;
            rightVlg.childControlHeight = true;

            _resumenPlantillaHeaderText = CrearTexto(rightCol.transform, "ResumenPlantilla", "Plantilla: 0  •  Nómina: $0 USD/mes", 13.5f, FontStyles.Bold, TextAlignmentOptions.Right, usarBold: true);
        }

        private void ConstruirBarraLateralIzquierda(Transform parent)
        {
            GameObject sidebar = new GameObject("BarraLateralPestanas", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            sidebar.transform.SetParent(parent, false);
            LayoutElement sideLe = sidebar.GetComponent<LayoutElement>();
            sideLe.preferredWidth = 196f;
            sideLe.minWidth = 196f;
            sideLe.flexibleWidth = 0f;

            _sidebarFondoImage = sidebar.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_sidebarFondoImage);

            VerticalLayoutGroup vlg = sidebar.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(10, 10, 12, 12);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Botón Pestaña 1: Ojeadores
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Ojeadores",
                "OJEADORES\n<size=11>Buscar talento</size>",
                out _btnTabOjeadores,
                out _bgTabOjeadores,
                out _franjaTabOjeadores,
                out _txtTabOjeadores);
            _btnTabOjeadores.onClick.AddListener(SeleccionarPestanaOjeadores);

            // Botón Pestaña 2: Empleados Contratados
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Contratados",
                "CONTRATADOS (0)\n<size=11>Equipo actual</size>",
                out _btnTabContratados,
                out _bgTabContratados,
                out _franjaTabContratados,
                out _txtTabContratados);
            _btnTabContratados.onClick.AddListener(SeleccionarPestanaContratados);
        }

        private void CrearBotonPestanaLateral(
            Transform parent,
            string nombre,
            string texto,
            out Button btn,
            out Image bg,
            out Image franjaIzq,
            out TextMeshProUGUI label)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);

            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredHeight = 60f;
            le.minHeight = 60f;
            le.flexibleHeight = 0f;

            bg = go.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            btn = go.GetComponent<Button>();
            btn.targetGraphic = bg;

            // Franja lateral izquierda indicadora de pestaña activa
            GameObject strip = new GameObject("FranjaActiva", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(go.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 0f);
            sRt.anchorMax = new Vector2(0f, 1f);
            sRt.pivot = new Vector2(0f, 0.5f);
            sRt.anchoredPosition = new Vector2(3f, 0f);
            sRt.sizeDelta = new Vector2(4f, -12f);
            franjaIzq = strip.GetComponent<Image>();
            franjaIzq.raycastTarget = false;

            label = CrearTexto(go.transform, "TextoPestana", texto, 13.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            label.textWrappingMode = TextWrappingModes.Normal;
            RectTransform lRt = label.rectTransform;
            lRt.anchorMin = Vector2.zero;
            lRt.anchorMax = Vector2.one;
            lRt.offsetMin = new Vector2(16f, 4f);
            lRt.offsetMax = new Vector2(-10f, -4f);
        }

        private void ConstruirColumnaContenidoDerecha(Transform parent)
        {
            GameObject colDer = new GameObject("ColumnaContenido", typeof(RectTransform), typeof(LayoutElement));
            colDer.transform.SetParent(parent, false);
            colDer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            ConstruirPanelOjeadores(colDer.transform);
            ConstruirPanelContratados(colDer.transform);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 1: MOSAICO DE OJEADORES + 3 EMPLEADOS A ELEGIR
        // ---------------------------------------------------------------------
        private void ConstruirPanelOjeadores(Transform parent)
        {
            _panelOjeadoresObj = new GameObject("Panel_Ojeadores", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelOjeadoresObj.transform.SetParent(parent, false);
            EstirarRect(_panelOjeadoresObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelOjeadoresObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Subtítulo sección Ojeadores
            _tituloSeccionOjeadores = CrearTexto(_panelOjeadoresObj.transform, "TituloOjeadores", "1. SELECCIONA UN OJEADOR", 12f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _tituloSeccionOjeadores.characterSpacing = 1.8f;
            _tituloSeccionOjeadores.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            // Fila Mosaico de 3 Ojeadores (Nivel 1, Nivel 2, Nivel 3)
            GameObject filaOjeadores = new GameObject("MosaicoOjeadores", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaOjeadores.transform.SetParent(_panelOjeadoresObj.transform, false);
            LayoutElement ojLe = filaOjeadores.GetComponent<LayoutElement>();
            ojLe.preferredHeight = 142f;
            ojLe.minHeight = 142f;

            HorizontalLayoutGroup ojHlg = filaOjeadores.GetComponent<HorizontalLayoutGroup>();
            ojHlg.spacing = 12f;
            ojHlg.childControlWidth = true;
            ojHlg.childControlHeight = true;
            ojHlg.childForceExpandWidth = true;
            ojHlg.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                _tarjetasOjeadores[i] = CrearTarjetaOjeador(filaOjeadores.transform, CatalogoOjeadores[i]);
            }

            // Cabecera sección 3 Candidatos + Botón "Buscar 3 nuevos"
            GameObject headerCand = new GameObject("CabeceraCandidatos", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerCand.transform.SetParent(_panelOjeadoresObj.transform, false);
            LayoutElement hcLe = headerCand.GetComponent<LayoutElement>();
            hcLe.preferredHeight = 30f;
            hcLe.minHeight = 30f;

            HorizontalLayoutGroup hcHlg = headerCand.GetComponent<HorizontalLayoutGroup>();
            hcHlg.spacing = 10f;
            hcHlg.childAlignment = TextAnchor.MiddleLeft;
            hcHlg.childControlWidth = true;
            hcHlg.childControlHeight = true;
            hcHlg.childForceExpandWidth = false;
            hcHlg.childForceExpandHeight = true;

            _tituloSeccionCandidatos = CrearTexto(headerCand.transform, "TituloCandidatos", "2. CANDIDATOS DISPONIBLES (3 A ELEGIR)", 12f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _tituloSeccionCandidatos.characterSpacing = 1.8f;
            _tituloSeccionCandidatos.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(headerCand.transform, "BtnBuscarNuevos", "Buscar 3 nuevos", 12f, FontStyles.Bold,
                out _btnBuscarNuevos, out _bgBtnBuscarNuevos, out _txtBtnBuscarNuevos);
            _btnBuscarNuevos.gameObject.AddComponent<LayoutElement>().preferredWidth = 148f;
            _btnBuscarNuevos.onClick.AddListener(() =>
            {
                if (_nivelOjeadorSeleccionado >= 1 && _nivelOjeadorSeleccionado <= 3)
                {
                    SeleccionarOjeador(_nivelOjeadorSeleccionado);
                }
            });

            // Zona Inferior: Contenedor de Candidatos (Estado vacío o 3 Tarjetas)
            GameObject zonaCandidatos = new GameObject("ZonaCandidatos", typeof(RectTransform), typeof(LayoutElement));
            zonaCandidatos.transform.SetParent(_panelOjeadoresObj.transform, false);
            LayoutElement zcLe = zonaCandidatos.GetComponent<LayoutElement>();
            zcLe.flexibleHeight = 1f;
            zcLe.minHeight = 216f;

            // Estado vacío antes de elegir ojeador
            _estadoVacioCandidatosObj = new GameObject("EstadoVacioCandidatos", typeof(RectTransform), typeof(Image));
            _estadoVacioCandidatosObj.transform.SetParent(zonaCandidatos.transform, false);
            EstirarRect(_estadoVacioCandidatosObj.GetComponent<RectTransform>());
            _estadoVacioCandidatosBg = _estadoVacioCandidatosObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioCandidatosBg);

            _estadoVacioCandidatosText = CrearTexto(
                _estadoVacioCandidatosObj.transform,
                "TextoVacioCandidatos",
                "Selecciona un ojeador arriba para descubrir 3 empleados disponibles con su pago mensual.",
                14f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioCandidatosText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform vcRt = _estadoVacioCandidatosText.rectTransform;
            vcRt.anchorMin = Vector2.zero;
            vcRt.anchorMax = Vector2.one;
            vcRt.offsetMin = new Vector2(28f, 16f);
            vcRt.offsetMax = new Vector2(-28f, -16f);

            // Fila con los 3 candidatos en mosaico
            _filaCandidatosObj = new GameObject("MosaicoCandidatos_3", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            _filaCandidatosObj.transform.SetParent(zonaCandidatos.transform, false);
            EstirarRect(_filaCandidatosObj.GetComponent<RectTransform>());

            HorizontalLayoutGroup candHlg = _filaCandidatosObj.GetComponent<HorizontalLayoutGroup>();
            candHlg.spacing = 12f;
            candHlg.childControlWidth = true;
            candHlg.childControlHeight = true;
            candHlg.childForceExpandWidth = true;
            candHlg.childForceExpandHeight = true;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                _tarjetasCandidatos[i] = CrearTarjetaCandidato(_filaCandidatosObj.transform, idx);
            }
        }

        private TarjetaOjeadorUI CrearTarjetaOjeador(Transform parent, InfoOjeador info)
        {
            GameObject card = new GameObject($"Ojeador_Nivel_{info.nivel}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            card.transform.SetParent(parent, false);

            Image bg = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            Button btn = card.GetComponent<Button>();
            btn.targetGraphic = bg;
            Outline outline = card.GetComponent<Outline>();
            outline.enabled = false;

            // Franja superior de acento (visible cuando está seleccionado)
            GameObject strip = new GameObject("FranjaSeleccion", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            sRt.anchoredPosition = Vector2.zero;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            // Contenido interno con padding limpio
            GameObject inner = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform iRt = inner.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(14f, 10f);
            iRt.offsetMax = new Vector2(-14f, -12f);

            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblNivel = CrearTexto(inner.transform, "Nivel", $"OJEADOR NIVEL {info.nivel}", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            lblNivel.characterSpacing = 1.6f;
            lblNivel.gameObject.AddComponent<LayoutElement>().preferredHeight = 15f;

            TextMeshProUGUI lblTitulo = CrearTexto(inner.transform, "Titulo", info.titulo, 16f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            lblTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            TextMeshProUGUI lblRango = CrearTexto(inner.transform, "RangoStats", info.rangoStats, 12f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            lblRango.gameObject.AddComponent<LayoutElement>().preferredHeight = 17f;

            TextMeshProUGUI lblDesc = CrearTexto(inner.transform, "Descripcion", info.descripcion, 11f, FontStyles.Normal, TextAlignmentOptions.TopLeft, usarBold: false);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Badge inferior
            GameObject badge = new GameObject("BadgeEstado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badge.transform.SetParent(inner.transform, false);
            badge.GetComponent<LayoutElement>().preferredHeight = 24f;
            Image badgeImg = badge.GetComponent<Image>();
            ConfigurarSpriteRedondeado(badgeImg);
            badgeImg.raycastTarget = false;

            TextMeshProUGUI badgeTxt = CrearTexto(badge.transform, "BadgeTexto", "BUSCAR 3 CANDIDATOS", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(badgeTxt.rectTransform);

            int nivelCapturado = info.nivel;
            btn.onClick.AddListener(() => SeleccionarOjeador(nivelCapturado));

            return new TarjetaOjeadorUI
            {
                nivel = info.nivel,
                boton = btn,
                fondo = bg,
                borde = outline,
                franjaSuperior = stripImg,
                etiquetaNivel = lblNivel,
                titulo = lblTitulo,
                rangoStats = lblRango,
                descripcion = lblDesc,
                badgeFondo = badgeImg,
                badgeTexto = badgeTxt
            };
        }

        private TarjetaCandidatoUI CrearTarjetaCandidato(Transform parent, int indice)
        {
            GameObject card = new GameObject($"CandidatoCard_{indice + 1}", typeof(RectTransform), typeof(Image), typeof(Outline));
            card.transform.SetParent(parent, false);

            Image bg = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            Outline outline = card.GetComponent<Outline>();
            outline.enabled = false;

            GameObject strip = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 3f);
            sRt.anchoredPosition = Vector2.zero;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject inner = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform iRt = inner.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(14f, 12f);
            iRt.offsetMax = new Vector2(-14f, -12f);

            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI nombreTxt = CrearTexto(inner.transform, "Nombre", "Nombre Apellido", 16f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            nombreTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            // Barras de estadísticas: Código, Diseño, Velocidad
            CrearFilaStat(inner.transform, "Código", out TextMeshProUGUI codVal, out Image codBg, out Image codFill);
            CrearFilaStat(inner.transform, "Diseño", out TextMeshProUGUI disVal, out Image disBg, out Image disFill);
            CrearFilaStat(inner.transform, "Velocidad", out TextMeshProUGUI velVal, out Image velBg, out Image velFill);

            // Espaciador flexible para anclar pago + botón abajo
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(inner.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            // Caja de Pago Mensual
            GameObject pagoBox = new GameObject("PagoMensualBox", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            pagoBox.transform.SetParent(inner.transform, false);
            pagoBox.GetComponent<LayoutElement>().preferredHeight = 32f;
            Image pagoBg = pagoBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(pagoBg);
            pagoBg.raycastTarget = false;

            TextMeshProUGUI pagoTxt = CrearTexto(pagoBox.transform, "PagoMensualText", "$0 USD / mes", 13.5f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(pagoTxt.rectTransform);

            // Botón Contratar
            CrearBoton(inner.transform, "BtnContratar", "CONTRATAR", 13f, FontStyles.Bold,
                out Button btnContratar, out Image btnContratarBg, out TextMeshProUGUI btnContratarTxt);
            btnContratar.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
            int idxCapturado = indice;
            btnContratar.onClick.AddListener(() => OnContratarCandidatoClicked(idxCapturado));

            return new TarjetaCandidatoUI
            {
                root = card,
                fondo = bg,
                borde = outline,
                franjaSuperior = stripImg,
                nombreText = nombreTxt,
                codigoValText = codVal,
                disenoValText = disVal,
                velocidadValText = velVal,
                codigoBarBg = codBg,
                codigoBarFill = codFill,
                disenoBarBg = disBg,
                disenoBarFill = disFill,
                velocidadBarBg = velBg,
                velocidadBarFill = velFill,
                pagoBg = pagoBg,
                pagoMensualText = pagoTxt,
                botonContratar = btnContratar,
                botonContratarBg = btnContratarBg,
                botonContratarText = btnContratarTxt
            };
        }

        private void CrearFilaStat(Transform parent, string etiqueta, out TextMeshProUGUI valorText, out Image barBg, out Image barFill)
        {
            GameObject row = new GameObject($"Stat_{etiqueta}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 24f;

            VerticalLayoutGroup vlg = row.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 2f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            valorText = CrearTexto(row.transform, "Label", $"{etiqueta}: 0 / 100", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left, usarBold: false);
            valorText.gameObject.AddComponent<LayoutElement>().preferredHeight = 15f;

            GameObject track = new GameObject("Track", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(row.transform, false);
            track.GetComponent<LayoutElement>().preferredHeight = 6f;
            barBg = track.GetComponent<Image>();
            barBg.raycastTarget = false;

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            RectTransform fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = new Vector2(0.5f, 1f);
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            barFill = fill.GetComponent<Image>();
            barFill.raycastTarget = false;
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 2: MOSAICO DE EMPLEADOS CONTRATADOS
        // ---------------------------------------------------------------------
        private void ConstruirPanelContratados(Transform parent)
        {
            _panelContratadosObj = new GameObject("Panel_Contratados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelContratadosObj.transform.SetParent(parent, false);
            EstirarRect(_panelContratadosObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelContratadosObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Cabecera de Contratados
            GameObject headerRow = new GameObject("CabeceraContratados", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelContratadosObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 26f;
            hrLe.minHeight = 26f;
            hrLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _tituloSeccionContratados = CrearTexto(headerRow.transform, "TituloContratados", "EMPLEADOS CONTRATADOS (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionContratados.characterSpacing = 1.8f;
            _tituloSeccionContratados.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _nominaTotalContratadosText = CrearTexto(headerRow.transform, "NominaTotal", "Gasto mensual total: $0 USD / mes", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            _nominaTotalContratadosText.gameObject.AddComponent<LayoutElement>().preferredWidth = 280f;

            // Contenedor de la zona de mosaico (estado vacío o ScrollRect con GridLayoutGroup 3 columnas)
            GameObject zonaLista = new GameObject("ZonaMosaicoContratados", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelContratadosObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f;
            zlLe.minHeight = 360f;

            // Estado vacío
            _estadoVacioContratadosObj = new GameObject("EstadoVacioContratados", typeof(RectTransform), typeof(Image));
            _estadoVacioContratadosObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioContratadosObj.GetComponent<RectTransform>());
            _estadoVacioContratadosBg = _estadoVacioContratadosObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioContratadosBg);

            _estadoVacioContratadosText = CrearTexto(
                _estadoVacioContratadosObj.transform,
                "TextoVacioContratados",
                "Todavía no tienes empleados contratados.\nAbre la pestaña 'OJEADORES' a la izquierda para buscar y contratar a tu primer trabajador.",
                14f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioContratadosText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform ecRt = _estadoVacioContratadosText.rectTransform;
            ecRt.anchorMin = Vector2.zero;
            ecRt.anchorMax = Vector2.one;
            ecRt.offsetMin = new Vector2(36f, 20f);
            ecRt.offsetMax = new Vector2(-36f, -20f);

            // ScrollRect + Viewport (RectMask2D) + GridLayoutGroup (3 columnas en mosaico)
            _scrollContratadosObj = new GameObject("ScrollMosaicoContratados", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            _scrollContratadosObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_scrollContratadosObj.GetComponent<RectTransform>());
            _scrollContratadosBg = _scrollContratadosObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_scrollContratadosBg);

            ScrollRect scroll = _scrollContratadosObj.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(_scrollContratadosObj.transform, false);
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(10f, 10f);
            vpRt.offsetMax = new Vector2(-10f, -10f);

            GameObject content = new GameObject("MosaicoGridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            _gridContratadosContent = content.GetComponent<RectTransform>();
            _gridContratadosContent.anchorMin = new Vector2(0f, 1f);
            _gridContratadosContent.anchorMax = new Vector2(1f, 1f);
            _gridContratadosContent.pivot = new Vector2(0.5f, 1f);
            _gridContratadosContent.anchoredPosition = Vector2.zero;
            _gridContratadosContent.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = content.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(242f, 184f);
            glg.spacing = new Vector2(12f, 12f);
            glg.padding = new RectOffset(4, 4, 4, 4);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 3;
            glg.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = vpRt;
            scroll.content = _gridContratadosContent;
        }

        private TarjetaContratadoUI CrearTarjetaContratado(Transform parent, int indice)
        {
            GameObject card = new GameObject($"ContratadoCard_{indice + 1}", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(parent, false);

            Image bg = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);

            GameObject strip = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 3f);
            sRt.anchoredPosition = Vector2.zero;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject inner = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform iRt = inner.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(12f, 10f);
            iRt.offsetMax = new Vector2(-12f, -10f);

            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI nombreTxt = CrearTexto(inner.transform, "Nombre", "Nombre Apellido", 14.5f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            nombreTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            TextMeshProUGUI statsTxt = CrearTexto(inner.transform, "StatsResumen", "COD 0  •  DIS 0  •  VEL 0", 11f, FontStyles.Normal, TextAlignmentOptions.Left, usarBold: false);
            statsTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            // Mini barras de rendimiento
            CrearMiniBarra(inner.transform, "BarCodigo", out Image codBg, out Image codFill);
            CrearMiniBarra(inner.transform, "BarDiseno", out Image disBg, out Image disFill);
            CrearMiniBarra(inner.transform, "BarVelocidad", out Image velBg, out Image velFill);

            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(inner.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject pagoBox = new GameObject("PagoBox", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            pagoBox.transform.SetParent(inner.transform, false);
            pagoBox.GetComponent<LayoutElement>().preferredHeight = 26f;
            Image pagoBg = pagoBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(pagoBg);
            pagoBg.raycastTarget = false;

            TextMeshProUGUI pagoTxt = CrearTexto(pagoBox.transform, "PagoMensual", "$0 USD / mes", 12f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(pagoTxt.rectTransform);

            // Botón Despedir sobre el mosaico del empleado contratado
            CrearBoton(inner.transform, "BtnDespedir", "DESPEDIR", 11.5f, FontStyles.Bold,
                out Button btnDespedir, out Image btnDespedirBg, out TextMeshProUGUI btnDespedirTxt);
            LayoutElement despLe = btnDespedir.gameObject.AddComponent<LayoutElement>();
            despLe.preferredHeight = 28f;
            despLe.minHeight = 28f;
            int idxCapturado = indice;
            btnDespedir.onClick.AddListener(() => OnDespedirEmpleadoClicked(idxCapturado));

            return new TarjetaContratadoUI
            {
                root = card,
                fondo = bg,
                franjaSuperior = stripImg,
                nombreText = nombreTxt,
                statsResumenText = statsTxt,
                codigoBarBg = codBg,
                codigoBarFill = codFill,
                disenoBarBg = disBg,
                disenoBarFill = disFill,
                velocidadBarBg = velBg,
                velocidadBarFill = velFill,
                pagoBg = pagoBg,
                pagoMensualText = pagoTxt,
                botonDespedir = btnDespedir,
                botonDespedirBg = btnDespedirBg,
                botonDespedirText = btnDespedirTxt
            };
        }

        private static void CrearMiniBarra(Transform parent, string nombre, out Image barBg, out Image barFill)
        {
            GameObject track = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(parent, false);
            track.GetComponent<LayoutElement>().preferredHeight = 5f;
            barBg = track.GetComponent<Image>();
            barBg.raycastTarget = false;

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            RectTransform fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = new Vector2(0.5f, 1f);
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            barFill = fill.GetComponent<Image>();
            barFill.raycastTarget = false;
        }

        private void ConstruirBarraInferior(Transform parent)
        {
            GameObject footer = new GameObject("BarraInferior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(parent, false);
            LayoutElement fLe = footer.GetComponent<LayoutElement>();
            fLe.preferredHeight = 42f;
            fLe.minHeight = 42f;

            HorizontalLayoutGroup hlg = footer.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _mensajeEstadoFooterText = CrearTexto(footer.transform, "MensajeEstado", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _mensajeEstadoFooterText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnCerrar", "CERRAR (ESC)", 13.5f, FontStyles.Bold,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);
            _btnCerrar.gameObject.AddComponent<LayoutElement>().preferredWidth = 156f;
            _btnCerrar.onClick.AddListener(CerrarInterfazEmpleados);
        }

        // =====================================================================
        // ACTUALIZACIÓN DE DATOS Y TEMA VISUAL (60-30-10)
        // =====================================================================

        private void RefrescarContenidoCompleto()
        {
            if (!_uiConstruida || logicaEmpleados == null)
            {
                return;
            }

            IReadOnlyList<Trabajadores> contratados = logicaEmpleados.PersonalContratado;
            IReadOnlyList<Trabajadores> candidatos = logicaEmpleados.CandidatosDisponibles;

            // Calcular nómina total mensual
            float nominaTotal = 0f;
            for (int i = 0; i < contratados.Count; i++)
            {
                nominaTotal += contratados[i].sueldoMensual;
            }

            // Actualizar cabecera y etiqueta de pestaña Contratados
            if (_resumenPlantillaHeaderText != null)
            {
                _resumenPlantillaHeaderText.text = $"Plantilla: {contratados.Count}  •  Nómina: ${nominaTotal:N0} USD/mes";
            }
            if (_txtTabContratados != null)
            {
                _txtTabContratados.text = $"CONTRATADOS ({contratados.Count})\n<size=11>Equipo actual</size>";
            }

            // 1. Refrescar badges de los 3 ojeadores
            for (int i = 0; i < _tarjetasOjeadores.Length; i++)
            {
                TarjetaOjeadorUI oj = _tarjetasOjeadores[i];
                if (oj == null) continue;
                bool seleccionado = oj.nivel == _nivelOjeadorSeleccionado;
                if (oj.badgeTexto != null)
                {
                    oj.badgeTexto.text = seleccionado ? "OJEADOR ACTIVO" : "BUSCAR 3 CANDIDATOS";
                }
            }

            // 2. Refrescar los 3 candidatos en Pestaña 1
            bool hayCandidatos = candidatos.Count > 0;
            if (_btnBuscarNuevos != null)
            {
                _btnBuscarNuevos.gameObject.SetActive(_nivelOjeadorSeleccionado >= 1 && _nivelOjeadorSeleccionado <= 3);
            }
            if (_tituloSeccionCandidatos != null)
            {
                _tituloSeccionCandidatos.text = _nivelOjeadorSeleccionado > 0
                    ? $"2. CANDIDATOS DEL OJEADOR NIVEL {_nivelOjeadorSeleccionado} ({candidatos.Count} DISPONIBLES)"
                    : "2. CANDIDATOS DISPONIBLES (3 A ELEGIR)";
            }

            if (_estadoVacioCandidatosObj != null)
            {
                _estadoVacioCandidatosObj.SetActive(!hayCandidatos);
                if (!hayCandidatos && _estadoVacioCandidatosText != null)
                {
                    _estadoVacioCandidatosText.text = _nivelOjeadorSeleccionado > 0
                        ? "Ya contrataste a todos los candidatos de esta búsqueda.\nPulsa 'Buscar 3 nuevos' o selecciona otro ojeador arriba."
                        : "Selecciona un ojeador arriba para descubrir 3 empleados disponibles con su pago mensual.";
                }
            }

            if (_filaCandidatosObj != null)
            {
                _filaCandidatosObj.SetActive(hayCandidatos);
            }

            for (int i = 0; i < _tarjetasCandidatos.Length; i++)
            {
                TarjetaCandidatoUI card = _tarjetasCandidatos[i];
                if (card == null || card.root == null) continue;

                if (i < candidatos.Count)
                {
                    Trabajadores t = candidatos[i];
                    card.root.SetActive(true);
                    card.nombreText.text = t.nombreCompleto;
                    card.codigoValText.text = $"Código: <b>{t.codigo}</b> / 100";
                    card.disenoValText.text = $"Diseño: <b>{t.diseno}</b> / 100";
                    card.velocidadValText.text = $"Velocidad: <b>{t.velocidad}</b> / 100";

                    AjustarAnchoBarra(card.codigoBarFill, t.codigo / 100f);
                    AjustarAnchoBarra(card.disenoBarFill, t.diseno / 100f);
                    AjustarAnchoBarra(card.velocidadBarFill, t.velocidad / 100f);

                    card.pagoMensualText.text = $"Pago mensual: ${t.sueldoMensual:N0} USD";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            // 3. Refrescar mosaico de empleados contratados en Pestaña 2
            if (_tituloSeccionContratados != null)
            {
                _tituloSeccionContratados.text = $"EMPLEADOS CONTRATADOS ({contratados.Count})";
            }
            if (_nominaTotalContratadosText != null)
            {
                _nominaTotalContratadosText.text = $"Gasto mensual total: ${nominaTotal:N0} USD / mes";
            }

            bool hayContratados = contratados.Count > 0;
            if (_estadoVacioContratadosObj != null)
            {
                _estadoVacioContratadosObj.SetActive(!hayContratados);
            }
            if (_scrollContratadosObj != null)
            {
                _scrollContratadosObj.SetActive(hayContratados);
            }

            // Asegurar pool de tarjetas contratadas suficiente
            while (_tarjetasContratados.Count < contratados.Count)
            {
                _tarjetasContratados.Add(CrearTarjetaContratado(_gridContratadosContent, _tarjetasContratados.Count));
            }

            for (int i = 0; i < _tarjetasContratados.Count; i++)
            {
                TarjetaContratadoUI card = _tarjetasContratados[i];
                if (i < contratados.Count)
                {
                    Trabajadores emp = contratados[i];
                    card.root.SetActive(true);
                    card.nombreText.text = emp.nombreCompleto;
                    card.statsResumenText.text = $"COD <b>{emp.codigo}</b>  •  DIS <b>{emp.diseno}</b>  •  VEL <b>{emp.velocidad}</b>";

                    AjustarAnchoBarra(card.codigoBarFill, emp.codigo / 100f);
                    AjustarAnchoBarra(card.disenoBarFill, emp.diseno / 100f);
                    AjustarAnchoBarra(card.velocidadBarFill, emp.velocidad / 100f);

                    card.pagoMensualText.text = $"${emp.sueldoMensual:N0} USD / mes";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            // Asegurar que el scroll siempre inicie arriba al refrescar
            if (_scrollContratadosObj != null)
            {
                ScrollRect sr = _scrollContratadosObj.GetComponent<ScrollRect>();
                if (sr != null) sr.verticalNormalizedPosition = 1f;
            }
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida)
            {
                return;
            }

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            // Estructura base del modal
            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = p.modalPanelBackground;
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            // Encabezado
            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _resumenPlantillaHeaderText.color = p.topAccentStripColor;

            // Barra lateral izquierda y sus 2 botones-pestaña
            Color panelContenedorSutil = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.05f, 0.10f, 0.36f);

            _sidebarFondoImage.color = panelContenedorSutil;

            bool tabOjeadoresActiva = _pestanaActiva == PestanaPersonal.Ojeadores;
            AplicarEstiloPestanaLateral(_btnTabOjeadores, _bgTabOjeadores, _franjaTabOjeadores, _txtTabOjeadores, tabOjeadoresActiva, in p);
            AplicarEstiloPestanaLateral(_btnTabContratados, _bgTabContratados, _franjaTabContratados, _txtTabContratados, !tabOjeadoresActiva, in p);

            // Pestaña 1: Ojeadores
            _tituloSeccionOjeadores.color = p.headerSubtitleColor;
            _tituloSeccionCandidatos.color = p.headerSubtitleColor;

            for (int i = 0; i < _tarjetasOjeadores.Length; i++)
            {
                TarjetaOjeadorUI oj = _tarjetasOjeadores[i];
                if (oj == null) continue;

                bool seleccionada = oj.nivel == _nivelOjeadorSeleccionado;
                MenuThemeController.StyleCreationModalCard(
                    in p,
                    oj.boton,
                    oj.fondo,
                    oj.borde,
                    oj.franjaSuperior,
                    oj.titulo,
                    oj.descripcion,
                    oj.badgeFondo,
                    oj.badgeTexto,
                    isUnlocked: true,
                    isSelected: seleccionada);

                oj.etiquetaNivel.color = p.topAccentStripColor;
                oj.rangoStats.color = p.cardUnlockedTitleText;
            }

            EstiloBoton(_btnBuscarNuevos, _bgBtnBuscarNuevos, _txtBtnBuscarNuevos,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            _estadoVacioCandidatosBg.color = panelContenedorSutil;
            _estadoVacioCandidatosText.color = p.headerSubtitleColor;

            Color trackColor = p.isCoffeeCreamTheme
                ? new Color(0.20f, 0.12f, 0.08f, 0.22f)
                : new Color(0.04f, 0.07f, 0.13f, 0.65f);

            for (int i = 0; i < _tarjetasCandidatos.Length; i++)
            {
                TarjetaCandidatoUI c = _tarjetasCandidatos[i];
                if (c == null) continue;

                c.fondo.color = p.cardUnlockedBg;
                c.franjaSuperior.color = p.topAccentStripColor;
                c.nombreText.color = p.cardUnlockedTitleText;
                c.codigoValText.color = p.cardUnlockedDescText;
                c.disenoValText.color = p.cardUnlockedDescText;
                c.velocidadValText.color = p.cardUnlockedDescText;

                c.codigoBarBg.color = trackColor;
                c.disenoBarBg.color = trackColor;
                c.velocidadBarBg.color = trackColor;

                c.codigoBarFill.color = p.topAccentStripColor;
                c.disenoBarFill.color = p.isCoffeeCreamTheme ? new Color32(180, 95, 52, 255) : new Color32(56, 189, 248, 255);
                c.velocidadBarFill.color = p.isCoffeeCreamTheme ? new Color32(122, 148, 86, 255) : new Color32(52, 211, 153, 255);

                c.pagoBg.color = p.cardUnlockedBadgeBg;
                c.pagoMensualText.color = p.topAccentStripColor;

                EstiloBoton(c.botonContratar, c.botonContratarBg, c.botonContratarText,
                    p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
            }

            // Pestaña 2: Contratados
            _tituloSeccionContratados.color = p.headerSubtitleColor;
            _nominaTotalContratadosText.color = p.topAccentStripColor;
            _estadoVacioContratadosBg.color = panelContenedorSutil;
            _estadoVacioContratadosText.color = p.headerSubtitleColor;
            _scrollContratadosBg.color = panelContenedorSutil;

            Color dangerBg = p.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
            Color dangerHover = p.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
            Color dangerPressed = p.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
            Color dangerText = new Color32(252, 248, 248, 255);

            for (int i = 0; i < _tarjetasContratados.Count; i++)
            {
                TarjetaContratadoUI emp = _tarjetasContratados[i];
                if (emp == null) continue;

                emp.fondo.color = p.cardUnlockedBg;
                emp.franjaSuperior.color = p.topAccentStripColor;
                emp.nombreText.color = p.cardUnlockedTitleText;
                emp.statsResumenText.color = p.cardUnlockedDescText;

                emp.codigoBarBg.color = trackColor;
                emp.disenoBarBg.color = trackColor;
                emp.velocidadBarBg.color = trackColor;

                emp.codigoBarFill.color = p.topAccentStripColor;
                emp.disenoBarFill.color = p.isCoffeeCreamTheme ? new Color32(180, 95, 52, 255) : new Color32(56, 189, 248, 255);
                emp.velocidadBarFill.color = p.isCoffeeCreamTheme ? new Color32(122, 148, 86, 255) : new Color32(52, 211, 153, 255);

                emp.pagoBg.color = p.cardUnlockedBadgeBg;
                emp.pagoMensualText.color = p.topAccentStripColor;

                EstiloBoton(emp.botonDespedir, emp.botonDespedirBg, emp.botonDespedirText,
                    dangerBg, dangerHover, dangerPressed, dangerText);
            }

            // Pie de página
            _mensajeEstadoFooterText.color = p.headerSubtitleColor;
            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
        }

        private static void AplicarEstiloPestanaLateral(
            Button btn,
            Image bg,
            Image franjaIzq,
            TextMeshProUGUI lbl,
            bool activa,
            in GameCreationModalPalette p)
        {
            EstiloBoton(
                btn, bg, lbl,
                activa ? p.paginationActiveBg : p.cardUnlockedBg,
                activa ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                p.cardUnlockedPressedBg,
                activa ? p.paginationActiveText : p.cardUnlockedTitleText);

            if (franjaIzq != null)
            {
                franjaIzq.gameObject.SetActive(activa);
                franjaIzq.color = p.paginationActiveText;
            }
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private void ActualizarMensajeEstado(string mensaje)
        {
            if (_mensajeEstadoFooterText != null)
            {
                _mensajeEstadoFooterText.text = mensaje;
            }
        }

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Label", texto, size, style, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(lbl.rectTransform);
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align, bool usarBold)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            TMP_FontAsset fuente = usarBold ? (fuenteBold != null ? fuenteBold : fuenteRegular) : (fuenteRegular != null ? fuenteRegular : fuenteBold);
            if (fuente != null) tmp.font = fuente;
            tmp.text = contenido;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private void ConfigurarSpriteRedondeado(Image img)
        {
            if (img != null && spriteTarjetaRedondeada != null)
            {
                img.sprite = spriteTarjetaRedondeada;
                img.type = Image.Type.Sliced;
            }
        }

        private static void AjustarAnchoBarra(Image fillImg, float ratio01)
        {
            if (fillImg == null) return;
            RectTransform rt = fillImg.rectTransform;
            rt.anchorMax = new Vector2(Mathf.Clamp01(ratio01), 1f);
        }

        private static void EstirarRect(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color norm, Color hov, Color press, Color txt)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = norm;
                cb.highlightedColor = hov;
                cb.pressedColor = press;
                cb.selectedColor = norm;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = txt;
        }
    }
}
