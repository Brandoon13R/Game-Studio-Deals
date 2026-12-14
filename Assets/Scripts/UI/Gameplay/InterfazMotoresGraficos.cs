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
    /// Interfaz modal POO del Sistema de Motores Gráficos (1998–2026):
    /// - Tab 1: Motores Independientes / de Terceros (vigentes primero, obsoletos al final),
    ///   con inspector de estadísticas (5 barras Nv. 1..5), compatibilidad de consolas y licencia/regalía.
    /// - Tab 2: Mi Motor Gráfico Propio:
    ///   * Bloqueado: creación con PTS + USD y nombre personalizado.
    ///   * Desbloqueado: sub-vista "Actualizar Motor" (5 módulos seleccionables Nv. 1→5),
    ///     sub-vista "Licenciar a Terceros" (barra de atractivo 0–100%, tarifa fija o regalía %, ingresos)
    ///     y botón directo para continuar con el desarrollo del videojuego.
    /// Respeta dinámicamente los 3 temas de MenuThemeController sin usar Outline traslúcidos.
    /// </summary>
    public class InterfazMotoresGraficos : MonoBehaviour
    {
        private enum PestanaPrincipalMotor
        {
            MotoresTerceros = 0,
            MotorPropio = 1
        }

        private enum SubVistaMotorPropio
        {
            ActualizarModulos = 0,
            LicenciarTerceros = 1
        }

        private class FilaListaMotorUI
        {
            public string idMotor;
            public bool obsoleto;
            public GameObject root;
            public Button boton;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtMeta;
            public Image bgBadge;
            public TextMeshProUGUI txtBadge;
        }

        private class BarraStatUI
        {
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtValor;
            public Image[] pips = new Image[5];
        }

        private class FilaModuloPropioUI
        {
            public ModuloMotorPropio modulo;
            public Image fondo;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtDescripcion;
            public TextMeshProUGUI txtSiguiente;
            public Image[] pips = new Image[5];
            public Button btnMejorar;
            public Image bgBtnMejorar;
            public TextMeshProUGUI txtBtnMejorar;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private MotoresGraficos motoresManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _modalRoot;
        private CanvasGroup _canvasGroup;
        private Image _veloBg;
        private Image _panelBg;
        private Image _franjaTop;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtRecursos;
        private Button _btnCerrarX;
        private Image _bgBtnCerrarX;
        private TextMeshProUGUI _txtBtnCerrarX;

        // 2 Tabs principales
        private Button _btnTabTerceros;
        private Image _bgTabTerceros;
        private TextMeshProUGUI _txtTabTerceros;
        private Button _btnTabPropio;
        private Image _bgTabPropio;
        private TextMeshProUGUI _txtTabPropio;

        // Contenedor Tab 1: Motores Terceros
        private GameObject _panelTercerosRoot;
        private RectTransform _contenedorListaTerceros;
        private Image _fondoScrollTerceros;
        private readonly List<FilaListaMotorUI> _filasTerceros = new List<FilaListaMotorUI>();

        // Inspector derecho Tab 1
        private Image _bgInspectorTercero;
        private TextMeshProUGUI _txtInspNombre;
        private TextMeshProUGUI _txtInspSubtitulo;
        private TextMeshProUGUI _txtInspDesc;
        private Image _bgInspLicencia;
        private TextMeshProUGUI _txtInspLicencia;
        private TextMeshProUGUI _txtInspConsolas;
        private readonly BarraStatUI[] _barrasInspector = new BarraStatUI[5];

        // Contenedor Tab 2: Motor Propio
        private GameObject _panelPropioRoot;

        // Estado 2A: Bloqueado (crear motor propio)
        private GameObject _panelPropioBloqueado;
        private Image _bgCardBloqueado;
        private TextMeshProUGUI _txtBloqTitulo;
        private TextMeshProUGUI _txtBloqDesc;
        private TMP_InputField _inputNombreMotorPropio;
        private Image _bgInputNombreMotor;
        private TextMeshProUGUI _txtInputNombreMotor;
        private TextMeshProUGUI _txtPlaceholderNombreMotor;
        private TextMeshProUGUI _txtCostoCrearMotor;
        private Button _btnCrearMotorPropio;
        private Image _bgBtnCrearMotorPropio;
        private TextMeshProUGUI _txtBtnCrearMotorPropio;

        // Estado 2B: Desbloqueado (actualizar + licenciar)
        private GameObject _panelPropioActivo;
        private Image _bgCabeceraPropio;
        private TextMeshProUGUI _txtPropioNombreVersion;
        private TextMeshProUGUI _txtPropioVigencia;
        private Button _btnSubActualizar;
        private Image _bgBtnSubActualizar;
        private TextMeshProUGUI _txtBtnSubActualizar;
        private Button _btnSubLicenciar;
        private Image _bgBtnSubLicenciar;
        private TextMeshProUGUI _txtBtnSubLicenciar;

        // Sub-vista 2B.1: 5 Módulos
        private GameObject _panelSubModulos;
        private readonly FilaModuloPropioUI[] _filasModulos = new FilaModuloPropioUI[5];

        // Sub-vista 2B.2: Licenciamiento a terceros
        private GameObject _panelSubLicenciar;
        private Image _bgCardLicTop;
        private Button _btnToggleLicenciar;
        private Image _bgBtnToggleLicenciar;
        private TextMeshProUGUI _txtBtnToggleLicenciar;
        private TextMeshProUGUI _txtAtractivoTitulo;
        private Image _trackAtractivo;
        private Image _fillAtractivo;
        private RectTransform _fillAtractivoRect;
        private TextMeshProUGUI _txtAtractivoDetalle;

        private Image _bgCardCobro;
        private Button _btnModoRegalia;
        private Image _bgBtnModoRegalia;
        private TextMeshProUGUI _txtBtnModoRegalia;
        private Button _btnModoFijo;
        private Image _bgBtnModoFijo;
        private TextMeshProUGUI _txtBtnModoFijo;
        private Button _btnValorMenos;
        private Image _bgBtnValorMenos;
        private TextMeshProUGUI _txtBtnValorMenos;
        private TextMeshProUGUI _txtValorCobroActual;
        private Button _btnValorMas;
        private Image _bgBtnValorMas;
        private TextMeshProUGUI _txtBtnValorMas;

        private Image _bgCardResumenLic;
        private TextMeshProUGUI _txtStatsLicenciamiento;
        private TextMeshProUGUI _txtHistorialLicenciamiento;

        // Footer
        private Image _lineaFooter;
        private TextMeshProUGUI _txtFeedback;
        private Button _btnVolver;
        private Image _bgBtnVolver;
        private TextMeshProUGUI _txtBtnVolver;
        private Button _btnContinuarDesarrollo;
        private Image _bgBtnContinuarDesarrollo;
        private TextMeshProUGUI _txtBtnContinuarDesarrollo;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _modoCreacionNuevoJuego = true;
        private PestanaPrincipalMotor _pestanaActual = PestanaPrincipalMotor.MotoresTerceros;
        private SubVistaMotorPropio _subVistaPropia = SubVistaMotorPropio.ActualizarModulos;
        private string _idMotorTerceroSeleccionado = "";
        private string _mensajeFeedback = "";
        private bool _feedbackEsError = false;
        private Action _callbackAlContinuar;

        public bool EstaAbierto => _estaAbierto;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null) themeController.OnThemeApplied += HandleThemeApplied;
            if (motoresManager != null) motoresManager.OnMotorPropioActualizado += HandleMotorActualizado;
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (motoresManager != null) motoresManager.OnMotorPropioActualizado -= HandleMotorActualizado;
        }

        private void Update()
        {
            if (!_estaAbierto) return;
            bool esc = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) esc = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape)) esc = true;
#endif
            if (esc && (_inputNombreMotorPropio == null || !_inputNombreMotorPropio.isFocused))
            {
                CerrarModal();
            }
        }

        private void ResolverReferencias()
        {
            if (motoresManager == null) motoresManager = GetComponent<MotoresGraficos>() ?? FindAnyObjectByType<MotoresGraficos>(FindObjectsInactive.Include);
            if (motoresManager == null) motoresManager = gameObject.AddComponent<MotoresGraficos>();
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (tematicasJuegos == null) tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        public void AbrirParaNuevoProyecto(Action alContinuar = null, TMP_FontAsset fuenteReferencia = null)
        {
            _modoCreacionNuevoJuego = true;
            _callbackAlContinuar = alContinuar;
            _pestanaActual = PestanaPrincipalMotor.MotoresTerceros;
            AbrirInterno(fuenteReferencia);
        }

        public void AbrirGestionMotorPropio(TMP_FontAsset fuenteReferencia = null)
        {
            _modoCreacionNuevoJuego = false;
            _callbackAlContinuar = null;
            _pestanaActual = PestanaPrincipalMotor.MotorPropio;
            AbrirInterno(fuenteReferencia);
        }

        private void AbrirInterno(TMP_FontAsset fuenteReferencia)
        {
            ResolverReferencias();
            if (fuenteReferencia != null) _fuenteUI = fuenteReferencia;
            else if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }

            if (!_uiConstruida)
            {
                ConstruirInterfazCompleta();
                _uiConstruida = true;
            }

            _mensajeFeedback = "";
            _feedbackEsError = false;
            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            if (_inputNombreMotorPropio != null && string.IsNullOrWhiteSpace(_inputNombreMotorPropio.text))
            {
                string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                    ? studioHudController.CompanyName : "NovaByte";
                _inputNombreMotorPropio.text = $"{emp} Engine";
            }

            RefrescarTodo();
        }

        public void CerrarModal()
        {
            _estaAbierto = false;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null) _modalRoot.SetActive(false);
        }

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private void HandleMotorActualizado(DatosMotorPropio _)
        {
            if (_uiConstruida && _estaAbierto) RefrescarTodo();
        }

        // =====================================================================
        // ACCIONES DEL USUARIO
        // =====================================================================

        private void SeleccionarPestana(PestanaPrincipalMotor tab)
        {
            _pestanaActual = tab;
            _mensajeFeedback = "";
            RefrescarTodo();
        }

        private void SeleccionarSubVistaPropia(SubVistaMotorPropio sub)
        {
            _subVistaPropia = sub;
            _mensajeFeedback = "";
            RefrescarTodo();
        }

        private void OnClickCrearMotorPropio()
        {
            ResolverReferencias();
            string nombre = _inputNombreMotorPropio != null ? _inputNombreMotorPropio.text : "";
            if (motoresManager.CrearMotorPropio(nombre, out string msg))
            {
                _mensajeFeedback = msg;
                _feedbackEsError = false;
                _subVistaPropia = SubVistaMotorPropio.ActualizarModulos;
            }
            else
            {
                _mensajeFeedback = msg;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        private void OnClickMejorarModulo(ModuloMotorPropio modulo)
        {
            ResolverReferencias();
            if (motoresManager.MejorarModuloMotorPropio(modulo, out string msg))
            {
                _mensajeFeedback = msg;
                _feedbackEsError = false;
            }
            else
            {
                _mensajeFeedback = msg;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        private void OnClickToggleLicenciar()
        {
            if (motoresManager == null || !motoresManager.TieneMotorPropioCreado) return;
            DatosMotorPropio mp = motoresManager.MotorPropio;
            motoresManager.ConfigurarLicenciamientoTerceros(!mp.licenciamientoHabilitado, mp.modalidadCobro, mp.tarifaFijaProyectoUSD, mp.porcentajeRegaliaTerceros);
            _mensajeFeedback = mp.licenciamientoHabilitado
                ? "Licenciamiento externo ACTIVADO: otros estudios podrán adoptar tu motor cada mes."
                : "Licenciamiento externo pausado.";
            _feedbackEsError = false;
            RefrescarTodo();
        }

        private void OnClickCambiarModalidadCobro(ModalidadCobroMotorPropio mod)
        {
            if (motoresManager == null || !motoresManager.TieneMotorPropioCreado) return;
            DatosMotorPropio mp = motoresManager.MotorPropio;
            motoresManager.ConfigurarLicenciamientoTerceros(mp.licenciamientoHabilitado, mod, mp.tarifaFijaProyectoUSD, mp.porcentajeRegaliaTerceros);
            RefrescarTodo();
        }

        private void OnClickAjustarValorCobro(int direccion)
        {
            if (motoresManager == null || !motoresManager.TieneMotorPropioCreado) return;
            DatosMotorPropio mp = motoresManager.MotorPropio;
            if (mp.modalidadCobro == ModalidadCobroMotorPropio.RegaliaPorCopia)
            {
                float nueva = Mathf.Clamp(mp.porcentajeRegaliaTerceros + (direccion * 5f), 5f, 30f);
                motoresManager.ConfigurarLicenciamientoTerceros(mp.licenciamientoHabilitado, mp.modalidadCobro, mp.tarifaFijaProyectoUSD, nueva);
            }
            else
            {
                long[] tarifas = MotoresGraficos.TarifasFijasPermitidasUSD;
                int idx = 0;
                for (int i = 0; i < tarifas.Length; i++)
                {
                    if (tarifas[i] == mp.tarifaFijaProyectoUSD) { idx = i; break; }
                }
                idx = Mathf.Clamp(idx + direccion, 0, tarifas.Length - 1);
                motoresManager.ConfigurarLicenciamientoTerceros(mp.licenciamientoHabilitado, mp.modalidadCobro, tarifas[idx], mp.porcentajeRegaliaTerceros);
            }
            RefrescarTodo();
        }

        private void OnClickContinuarConDesarrollo()
        {
            ResolverReferencias();
            int ano = motoresManager != null ? motoresManager.AnoActualJuego : 2000;
            DatosMotorGrafico elegido;

            if (_pestanaActual == PestanaPrincipalMotor.MotorPropio)
            {
                if (motoresManager == null || !motoresManager.TieneMotorPropioCreado)
                {
                    _mensajeFeedback = "Primero debes investigar y crear tu motor propio, o elegir un motor independiente.";
                    _feedbackEsError = true;
                    RefrescarTodo();
                    return;
                }
                elegido = motoresManager.ConstruirDatosMotorPropioActual();
            }
            else
            {
                elegido = MotoresGraficos.ObtenerMotorTerceroPorId(_idMotorTerceroSeleccionado)
                          ?? MotoresGraficos.ObtenerMotorPorDefectoEnAno(ano);
            }

            if (logicaVideoJuegos != null && elegido != null)
            {
                logicaVideoJuegos.EstablecerMotorGraficoProyecto(elegido);
            }

            Action cb = _callbackAlContinuar;
            CerrarModal();

            if (cb != null)
            {
                cb.Invoke();
                return;
            }

            if (_modoCreacionNuevoJuego && tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
            {
                tematicasJuegos.AbrirSelectorTematicas();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DE LA INTERFAZ (60-30-10 SIN OUTLINE TRASLÚCIDO)
        // =====================================================================

        private void ConstruirInterfazCompleta()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raizCanvas = canvas != null ? canvas.transform : transform;

            _modalRoot = new GameObject("PanelMotoresGraficosModal", typeof(RectTransform), typeof(CanvasGroup));
            _modalRoot.transform.SetParent(raizCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _canvasGroup = _modalRoot.GetComponent<CanvasGroup>();

            GameObject velo = new GameObject("VeloFondo", typeof(RectTransform), typeof(Image), typeof(Button));
            velo.transform.SetParent(_modalRoot.transform, false);
            EstirarRect(velo.GetComponent<RectTransform>());
            _veloBg = velo.GetComponent<Image>();
            Button btnVelo = velo.GetComponent<Button>();
            btnVelo.transition = Selectable.Transition.None;
            btnVelo.onClick.AddListener(CerrarModal);

            GameObject panel = new GameObject("VentanaMotores", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            EstirarRect(pRt);
            _panelBg = panel.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(panel.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            sRt.anchoredPosition = Vector2.zero;
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(panel.transform, false);
            EstirarRect(contenido.GetComponent<RectTransform>(), 24f, 18f, 24f, 16f);
            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. HEADER
            GameObject header = CrearFilaHorizontal(contenido.transform, "Header", 54f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            LayoutElement hIzqLe = hIzq.GetComponent<LayoutElement>();
            hIzqLe.flexibleWidth = 1f;
            hIzqLe.minHeight = 50f;
            hIzqLe.preferredHeight = 50f;
            hIzqLe.flexibleHeight = 0f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f;
            hv.childAlignment = TextAnchor.MiddleLeft;
            hv.childControlWidth = true;
            hv.childControlHeight = true;
            hv.childForceExpandWidth = true;
            hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "PASO 1 • MOTOR GRÁFICO", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement mLe = _txtMigas.gameObject.AddComponent<LayoutElement>();
            mLe.minHeight = 15f; mLe.preferredHeight = 15f; mLe.flexibleHeight = 0f;
            _txtTitulo = CrearTexto(hIzq.transform, "Titulo", "Motores Gráficos (1998–2026)", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement tLe = _txtTitulo.gameObject.AddComponent<LayoutElement>();
            tLe.minHeight = 30f; tLe.preferredHeight = 30f; tLe.flexibleHeight = 0f;

            _txtRecursos = CrearTexto(header.transform, "Recursos", "Año 2000 • 100 PTS • $100M USD", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement rLe = _txtRecursos.gameObject.AddComponent<LayoutElement>();
            rLe.preferredWidth = 310f;
            rLe.minHeight = 36f;
            rLe.preferredHeight = 36f;
            rLe.flexibleHeight = 0f;

            CrearBoton(header.transform, "BtnCerrarX", "X", 36f, 36f, CerrarModal, out _btnCerrarX, out _bgBtnCerrarX, out _txtBtnCerrarX);

            // 2. DOS PESTAÑAS PRINCIPALES (MOTORES INDEPENDIENTES vs MI MOTOR PROPIO)
            GameObject filaTabs = CrearFilaHorizontal(contenido.transform, "TabsPrincipales", 40f, 10f);
            CrearBotonFlexible(filaTabs.transform, "TabTerceros", "1. MOTORES INDEPENDIENTES (TERCEROS)", 40f,
                () => SeleccionarPestana(PestanaPrincipalMotor.MotoresTerceros), out _btnTabTerceros, out _bgTabTerceros, out _txtTabTerceros);
            CrearBotonFlexible(filaTabs.transform, "TabPropio", "2. MI MOTOR GRÁFICO PROPIO", 40f,
                () => SeleccionarPestana(PestanaPrincipalMotor.MotorPropio), out _btnTabPropio, out _bgTabPropio, out _txtTabPropio);

            // 3. ÁREA CENTRAL (FLEXIBLE)
            GameObject areaCentral = new GameObject("AreaCentral", typeof(RectTransform), typeof(LayoutElement));
            areaCentral.transform.SetParent(contenido.transform, false);
            LayoutElement acLe = areaCentral.AddComponent<LayoutElement>();
            acLe.flexibleHeight = 1f;
            acLe.minHeight = 420f;

            ConstruirVistaTerceros(areaCentral.transform);
            ConstruirVistaMotorPropio(areaCentral.transform);

            // 4. LÍNEA DIVISORIA + FOOTER
            GameObject div = new GameObject("DivisorFooter", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(contenido.transform, false);
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 1f; divLe.preferredHeight = 1f; divLe.flexibleHeight = 0f;
            _lineaFooter = div.GetComponent<Image>();
            _lineaFooter.raycastTarget = false;

            GameObject footer = CrearFilaHorizontal(contenido.transform, "Footer", 42f, 10f);
            _txtFeedback = CrearTexto(footer.transform, "Feedback", "", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement fbLe = _txtFeedback.gameObject.AddComponent<LayoutElement>();
            fbLe.flexibleWidth = 1f;
            fbLe.minHeight = 36f;
            fbLe.preferredHeight = 36f;
            fbLe.flexibleHeight = 0f;

            CrearBoton(footer.transform, "BtnVolver", "CERRAR", 120f, 38f, CerrarModal, out _btnVolver, out _bgBtnVolver, out _txtBtnVolver);
            CrearBoton(footer.transform, "BtnContinuar", "USAR MOTOR Y CONTINUAR  →", 310f, 38f, OnClickContinuarConDesarrollo,
                out _btnContinuarDesarrollo, out _bgBtnContinuarDesarrollo, out _txtBtnContinuarDesarrollo);
        }

        private void ConstruirVistaTerceros(Transform parent)
        {
            _panelTercerosRoot = new GameObject("VistaMotoresTerceros", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            _panelTercerosRoot.transform.SetParent(parent, false);
            EstirarRect(_panelTercerosRoot.GetComponent<RectTransform>());
            HorizontalLayoutGroup hlg = _panelTercerosRoot.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            // Columna Izquierda (AMPLIA ~62%): Cuadrícula de 2 columnas (1-2, 3-4, 5-6 de izquierda a derecha)
            GameObject scrollObj = new GameObject("ScrollTerceros", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(_panelTercerosRoot.transform, false);
            LayoutElement scLe = scrollObj.GetComponent<LayoutElement>();
            scLe.flexibleWidth = 1.65f;
            scLe.minWidth = 520f;
            scLe.flexibleHeight = 1f;
            _fondoScrollTerceros = scrollObj.GetComponent<Image>();

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>(), 10f, 10f, 10f, 10f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            _contenedorListaTerceros = content.GetComponent<RectTransform>();
            _contenedorListaTerceros.anchorMin = new Vector2(0f, 1f);
            _contenedorListaTerceros.anchorMax = new Vector2(1f, 1f);
            _contenedorListaTerceros.pivot = new Vector2(0.5f, 1f);
            _contenedorListaTerceros.anchoredPosition = Vector2.zero;
            _contenedorListaTerceros.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = content.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(340f, 76f);
            glg.spacing = new Vector2(12f, 10f);
            glg.padding = new RectOffset(4, 4, 4, 4);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 2;
            glg.childAlignment = TextAnchor.UpperLeft;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = _contenedorListaTerceros;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;

            // Columna Derecha (COMPACTA ~38%): Inspector de potencias y estadísticas del motor seleccionado
            GameObject insp = new GameObject("InspectorMotorTercero", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            insp.transform.SetParent(_panelTercerosRoot.transform, false);
            LayoutElement inspLe = insp.GetComponent<LayoutElement>();
            inspLe.preferredWidth = 460f;
            inspLe.minWidth = 410f;
            inspLe.flexibleWidth = 0.85f;
            _bgInspectorTercero = insp.GetComponent<Image>();
            VerticalLayoutGroup iv = insp.GetComponent<VerticalLayoutGroup>();
            iv.padding = new RectOffset(18, 18, 14, 14);
            iv.spacing = 9f;
            iv.childControlWidth = true;
            iv.childControlHeight = true;
            iv.childForceExpandWidth = true;
            iv.childForceExpandHeight = false;

            _txtInspNombre = CrearTexto(insp.transform, "InspNombre", "Motor Gráfico", 20f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtInspNombre.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            _txtInspSubtitulo = CrearTexto(insp.transform, "InspSub", "Creador • Año", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtInspSubtitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            _txtInspDesc = CrearTexto(insp.transform, "InspDesc", "", 12f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtInspDesc.textWrappingMode = TextWrappingModes.Normal;
            _txtInspDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            // Banner licencia
            GameObject licBox = new GameObject("BannerLicencia", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            licBox.transform.SetParent(insp.transform, false);
            licBox.GetComponent<LayoutElement>().preferredHeight = 34f;
            _bgInspLicencia = licBox.GetComponent<Image>();
            _txtInspLicencia = CrearTexto(licBox.transform, "TxtLic", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtInspLicencia.GetComponent<RectTransform>(), 12f, 4f, 12f, 4f);

            // 5 barras de estadísticas (Nv. 1..5)
            string[] nombresStats =
            {
                "Potencia Gráfica",
                "Optimización y Estabilidad",
                "Tecnologías (Audio / Física / IA)",
                "Soporte de Consolas",
                "Productividad (Ahorro Semanas)"
            };
            for (int i = 0; i < 5; i++)
            {
                _barrasInspector[i] = CrearBarraStat5Pips(insp.transform, nombresStats[i]);
            }

            _txtInspConsolas = CrearTexto(insp.transform, "InspConsolas", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtInspConsolas.textWrappingMode = TextWrappingModes.Normal;
            _txtInspConsolas.gameObject.AddComponent<LayoutElement>().preferredHeight = 34f;
        }

        private void ConstruirVistaMotorPropio(Transform parent)
        {
            _panelPropioRoot = new GameObject("VistaMotorPropio", typeof(RectTransform));
            _panelPropioRoot.transform.SetParent(parent, false);
            EstirarRect(_panelPropioRoot.GetComponent<RectTransform>());

            // --- ESTADO A: BLOQUEADO (INVESTIGAR Y CREAR MOTOR PROPIO) ---
            _panelPropioBloqueado = new GameObject("MotorPropioBloqueado", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            _panelPropioBloqueado.transform.SetParent(_panelPropioRoot.transform, false);
            EstirarRect(_panelPropioBloqueado.GetComponent<RectTransform>(), 90f, 30f, 90f, 30f);
            _bgCardBloqueado = _panelPropioBloqueado.GetComponent<Image>();
            VerticalLayoutGroup bv = _panelPropioBloqueado.GetComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(28, 28, 24, 24);
            bv.spacing = 14f;
            bv.childAlignment = TextAnchor.MiddleCenter;
            bv.childControlWidth = true;
            bv.childControlHeight = true;
            bv.childForceExpandWidth = true;
            bv.childForceExpandHeight = false;

            _txtBloqTitulo = CrearTexto(_panelPropioBloqueado.transform, "BloqTitulo", "Crea tu Propio Motor Gráfico", 22f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtBloqTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 30f;

            _txtBloqDesc = CrearTexto(_panelPropioBloqueado.transform, "BloqDesc",
                "Desarrolla tecnología propietaria con 0% regalías en tus juegos, mejóralo en 5 módulos independientes (Potencia Gráfica, Optimización, Tecnologías, Soporte de Consolas y Productividad) y licéncialo a otros estudios para generar ingresos pasivos mensuales.\n\nNota: La v1.0 inicial arranca con +35% bugs y tope gráfico básico; actualízalo para liderar cada generación.",
                12.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtBloqDesc.textWrappingMode = TextWrappingModes.Normal;
            _txtBloqDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 86f;

            // Campo nombre del motor
            GameObject inputRow = new GameObject("InputNombreMotorObj", typeof(RectTransform), typeof(Image), typeof(TMP_InputField), typeof(LayoutElement));
            inputRow.transform.SetParent(_panelPropioBloqueado.transform, false);
            inputRow.GetComponent<LayoutElement>().preferredHeight = 42f;
            _bgInputNombreMotor = inputRow.GetComponent<Image>();

            GameObject textArea = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(inputRow.transform, false);
            EstirarRect(textArea.GetComponent<RectTransform>(), 14f, 6f, 14f, 6f);

            _txtPlaceholderNombreMotor = CrearTexto(textArea.transform, "Placeholder", "Escribe el nombre de tu motor gráfico...", 13.5f, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtPlaceholderNombreMotor.GetComponent<RectTransform>());
            _txtInputNombreMotor = CrearTexto(textArea.transform, "Text", "", 14.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtInputNombreMotor.GetComponent<RectTransform>());

            _inputNombreMotorPropio = inputRow.GetComponent<TMP_InputField>();
            _inputNombreMotorPropio.textViewport = textArea.GetComponent<RectTransform>();
            _inputNombreMotorPropio.textComponent = _txtInputNombreMotor;
            _inputNombreMotorPropio.placeholder = _txtPlaceholderNombreMotor;
            _inputNombreMotorPropio.characterLimit = 28;

            _txtCostoCrearMotor = CrearTexto(_panelPropioBloqueado.transform, "CostoCrear",
                $"Inversión de ingeniería: ${MotoresGraficos.CostoCrearMotorPropioUSD:N0} USD (requiere investigar Arquitectura de Motor Propio en I+D)",
                14f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtCostoCrearMotor.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            GameObject btnWrap = CrearFilaHorizontal(_panelPropioBloqueado.transform, "WrapCrearBtn", 44f, 0f);
            btnWrap.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            CrearBoton(btnWrap.transform, "BtnCrearMotor", "INVESTIGAR Y CREAR MI MOTOR v1.0", 340f, 44f, OnClickCrearMotorPropio,
                out _btnCrearMotorPropio, out _bgBtnCrearMotorPropio, out _txtBtnCrearMotorPropio);

            // --- ESTADO B: DESBLOQUEADO (GESTIÓN, 5 MÓDULOS Y LICENCIAMIENTO) ---
            _panelPropioActivo = new GameObject("MotorPropioActivo", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPropioActivo.transform.SetParent(_panelPropioRoot.transform, false);
            EstirarRect(_panelPropioActivo.GetComponent<RectTransform>());
            VerticalLayoutGroup av = _panelPropioActivo.GetComponent<VerticalLayoutGroup>();
            av.spacing = 10f;
            av.childControlWidth = true;
            av.childControlHeight = true;
            av.childForceExpandWidth = true;
            av.childForceExpandHeight = false;

            // Barra superior del motor propio
            GameObject cabProp = new GameObject("CabeceraPropio", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            cabProp.transform.SetParent(_panelPropioActivo.transform, false);
            cabProp.GetComponent<LayoutElement>().preferredHeight = 52f;
            _bgCabeceraPropio = cabProp.GetComponent<Image>();
            HorizontalLayoutGroup ch = cabProp.GetComponent<HorizontalLayoutGroup>();
            ch.padding = new RectOffset(14, 14, 8, 8);
            ch.spacing = 10f;
            ch.childAlignment = TextAnchor.MiddleLeft;
            ch.childControlWidth = true;
            ch.childControlHeight = true;
            ch.childForceExpandWidth = false;

            GameObject infoNom = new GameObject("InfoNom", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            infoNom.transform.SetParent(cabProp.transform, false);
            infoNom.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup inv = infoNom.GetComponent<VerticalLayoutGroup>();
            inv.spacing = 1f;
            inv.childControlWidth = true;
            inv.childControlHeight = true;
            _txtPropioNombreVersion = CrearTexto(infoNom.transform, "NomVer", "Mi Motor v1.0", 16f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtPropioVigencia = CrearTexto(infoNom.transform, "Vigencia", "VIGENTE • Última actualización: 2000", 11f, FontStyles.Bold, TextAlignmentOptions.Left);

            CrearBoton(cabProp.transform, "BtnSubAct", "ACTUALIZAR MOTOR (5 MÓDULOS)", 225f, 34f,
                () => SeleccionarSubVistaPropia(SubVistaMotorPropio.ActualizarModulos), out _btnSubActualizar, out _bgBtnSubActualizar, out _txtBtnSubActualizar);
            CrearBoton(cabProp.transform, "BtnSubLic", "LICENCIAR A TERCEROS", 185f, 34f,
                () => SeleccionarSubVistaPropia(SubVistaMotorPropio.LicenciarTerceros), out _btnSubLicenciar, out _bgBtnSubLicenciar, out _txtBtnSubLicenciar);

            // Contenedor de sub-vistas
            GameObject subWrap = new GameObject("ContenedorSubVistasProp", typeof(RectTransform), typeof(LayoutElement));
            subWrap.transform.SetParent(_panelPropioActivo.transform, false);
            subWrap.GetComponent<LayoutElement>().flexibleHeight = 1f;

            // Sub-vista 1: Los 5 Módulos Nv. 1 → Nv. 5
            _panelSubModulos = new GameObject("SubModulos5", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelSubModulos.transform.SetParent(subWrap.transform, false);
            EstirarRect(_panelSubModulos.GetComponent<RectTransform>());
            VerticalLayoutGroup mv = _panelSubModulos.GetComponent<VerticalLayoutGroup>();
            mv.spacing = 7f;
            mv.childControlWidth = true;
            mv.childControlHeight = true;
            mv.childForceExpandWidth = true;
            mv.childForceExpandHeight = true;

            for (int i = 0; i < 5; i++)
            {
                _filasModulos[i] = CrearFilaModuloPropio(_panelSubModulos.transform, (ModuloMotorPropio)i);
            }

            // Sub-vista 2: Licenciar a Terceros
            ConstruirSubVistaLicenciamiento(subWrap.transform);
        }

        private void ConstruirSubVistaLicenciamiento(Transform parent)
        {
            _panelSubLicenciar = new GameObject("SubLicenciarTerceros", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelSubLicenciar.transform.SetParent(parent, false);
            EstirarRect(_panelSubLicenciar.GetComponent<RectTransform>());
            VerticalLayoutGroup lv = _panelSubLicenciar.GetComponent<VerticalLayoutGroup>();
            lv.spacing = 10f;
            lv.childControlWidth = true;
            lv.childControlHeight = true;
            lv.childForceExpandWidth = true;
            lv.childForceExpandHeight = false;

            // Tarjeta 1: Toggle + Barra de Atractivo / Adopción (0–100%)
            GameObject cardTop = new GameObject("CardAtractivo", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cardTop.transform.SetParent(_panelSubLicenciar.transform, false);
            cardTop.GetComponent<LayoutElement>().preferredHeight = 114f;
            _bgCardLicTop = cardTop.GetComponent<Image>();
            VerticalLayoutGroup tv = cardTop.GetComponent<VerticalLayoutGroup>();
            tv.padding = new RectOffset(16, 16, 12, 12);
            tv.spacing = 8f;
            tv.childControlWidth = true;
            tv.childControlHeight = true;
            tv.childForceExpandHeight = false;

            GameObject filaTopLic = CrearFilaHorizontal(cardTop.transform, "FilaTopLic", 32f, 10f);
            _txtAtractivoTitulo = CrearTexto(filaTopLic.transform, "AtractivoTit", "ATRACTIVO DEL MOTOR PARA ESTUDIOS: 0%", 13.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtAtractivoTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            CrearBoton(filaTopLic.transform, "BtnToggleLic", "LICENCIAMIENTO: INACTIVO", 230f, 32f, OnClickToggleLicenciar,
                out _btnToggleLicenciar, out _bgBtnToggleLicenciar, out _txtBtnToggleLicenciar);

            GameObject track = new GameObject("TrackAtractivo", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(cardTop.transform, false);
            track.GetComponent<LayoutElement>().preferredHeight = 16f;
            _trackAtractivo = track.GetComponent<Image>();
            GameObject fill = new GameObject("FillAtractivo", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            _fillAtractivoRect = fill.GetComponent<RectTransform>();
            _fillAtractivoRect.anchorMin = Vector2.zero;
            _fillAtractivoRect.anchorMax = new Vector2(0.5f, 1f);
            _fillAtractivoRect.offsetMin = Vector2.zero;
            _fillAtractivoRect.offsetMax = Vector2.zero;
            _fillAtractivo = fill.GetComponent<Image>();

            _txtAtractivoDetalle = CrearTexto(cardTop.transform, "AtractivoDet", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _txtAtractivoDetalle.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            // Tarjeta 2: Modalidad de cobro (Regalía % vs Tarifa fija USD) + Steppers
            GameObject cardCobro = new GameObject("CardCobro", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            cardCobro.transform.SetParent(_panelSubLicenciar.transform, false);
            cardCobro.GetComponent<LayoutElement>().preferredHeight = 64f;
            _bgCardCobro = cardCobro.GetComponent<Image>();
            HorizontalLayoutGroup ch = cardCobro.GetComponent<HorizontalLayoutGroup>();
            ch.padding = new RectOffset(16, 16, 12, 12);
            ch.spacing = 10f;
            ch.childAlignment = TextAnchor.MiddleLeft;
            ch.childControlWidth = true;
            ch.childControlHeight = true;
            ch.childForceExpandWidth = false;

            CrearBoton(cardCobro.transform, "BtnModoReg", "REGALÍA POR COPIA (%)", 210f, 36f,
                () => OnClickCambiarModalidadCobro(ModalidadCobroMotorPropio.RegaliaPorCopia), out _btnModoRegalia, out _bgBtnModoRegalia, out _txtBtnModoRegalia);
            CrearBoton(cardCobro.transform, "BtnModoFijo", "TARIFA FIJA POR PROYECTO", 210f, 36f,
                () => OnClickCambiarModalidadCobro(ModalidadCobroMotorPropio.TarifaFijaPorProyecto), out _btnModoFijo, out _bgBtnModoFijo, out _txtBtnModoFijo);

            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(cardCobro.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(cardCobro.transform, "BtnMenos", "-", 38f, 36f, () => OnClickAjustarValorCobro(-1), out _btnValorMenos, out _bgBtnValorMenos, out _txtBtnValorMenos);
            _txtValorCobroActual = CrearTexto(cardCobro.transform, "ValCobro", "10% por venta", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtValorCobroActual.gameObject.AddComponent<LayoutElement>().preferredWidth = 190f;
            CrearBoton(cardCobro.transform, "BtnMas", "+", 38f, 36f, () => OnClickAjustarValorCobro(1), out _btnValorMas, out _bgBtnValorMas, out _txtBtnValorMas);

            // Tarjeta 3: Resumen de ingresos pasivos y adopciones recientes
            GameObject cardRes = new GameObject("CardResumenLic", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cardRes.transform.SetParent(_panelSubLicenciar.transform, false);
            cardRes.GetComponent<LayoutElement>().flexibleHeight = 1f;
            _bgCardResumenLic = cardRes.GetComponent<Image>();
            VerticalLayoutGroup rv = cardRes.GetComponent<VerticalLayoutGroup>();
            rv.padding = new RectOffset(16, 16, 12, 12);
            rv.spacing = 8f;
            rv.childControlWidth = true;
            rv.childControlHeight = true;
            rv.childForceExpandHeight = false;

            _txtStatsLicenciamiento = CrearTexto(cardRes.transform, "StatsLic", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtStatsLicenciamiento.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

            _txtHistorialLicenciamiento = CrearTexto(cardRes.transform, "HistLic", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtHistorialLicenciamiento.textWrappingMode = TextWrappingModes.Normal;
            _txtHistorialLicenciamiento.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        }

        private FilaModuloPropioUI CrearFilaModuloPropio(Transform parent, ModuloMotorPropio modulo)
        {
            var ui = new FilaModuloPropioUI { modulo = modulo };

            GameObject row = new GameObject($"Modulo_{modulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 64f;
            ui.fondo = row.GetComponent<Image>();
            HorizontalLayoutGroup hl = row.GetComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(14, 14, 8, 8);
            hl.spacing = 12f;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;

            // Columna izquierda: título + 5 pips + descripción actual / siguiente
            GameObject info = new GameObject("Info", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            info.transform.SetParent(row.transform, false);
            info.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup iv = info.GetComponent<VerticalLayoutGroup>();
            iv.spacing = 3f;
            iv.childControlWidth = true;
            iv.childControlHeight = true;
            iv.childForceExpandHeight = false;

            GameObject topRow = CrearFilaHorizontal(info.transform, "TopMod", 20f, 8f);
            ui.txtTitulo = CrearTexto(topRow.transform, "Tit", MotoresGraficos.ObtenerNombreModulo(modulo), 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().preferredWidth = 285f;

            GameObject pipsRow = CrearFilaHorizontal(topRow.transform, "Pips", 14f, 4f);
            pipsRow.GetComponent<LayoutElement>().preferredWidth = 140f;
            for (int p = 0; p < 5; p++)
            {
                GameObject pip = new GameObject($"Pip{p}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                pip.transform.SetParent(pipsRow.transform, false);
                pip.GetComponent<LayoutElement>().preferredWidth = 22f;
                pip.GetComponent<LayoutElement>().preferredHeight = 10f;
                ui.pips[p] = pip.GetComponent<Image>();
            }

            ui.txtDescripcion = CrearTexto(info.transform, "DescActual", "", 11f, FontStyles.Normal, TextAlignmentOptions.Left);
            ui.txtDescripcion.gameObject.AddComponent<LayoutElement>().preferredHeight = 15f;

            ui.txtSiguiente = CrearTexto(info.transform, "DescSig", "", 10.5f, FontStyles.Italic, TextAlignmentOptions.Left);
            ui.txtSiguiente.gameObject.AddComponent<LayoutElement>().preferredHeight = 14f;

            // Botón seleccionable de mejora
            ModuloMotorPropio cap = modulo;
            CrearBoton(row.transform, "BtnMejorar", "MEJORAR → NV. 2", 250f, 42f, () => OnClickMejorarModulo(cap),
                out ui.btnMejorar, out ui.bgBtnMejorar, out ui.txtBtnMejorar);
            ui.txtBtnMejorar.fontSize = 11.5f;

            return ui;
        }

        private BarraStatUI CrearBarraStat5Pips(Transform parent, string titulo)
        {
            var ui = new BarraStatUI();
            GameObject cont = new GameObject($"Stat_{titulo}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cont.transform.SetParent(parent, false);
            cont.GetComponent<LayoutElement>().preferredHeight = 32f;
            VerticalLayoutGroup v = cont.GetComponent<VerticalLayoutGroup>();
            v.spacing = 3f;
            v.childControlWidth = true;
            v.childControlHeight = true;

            GameObject top = CrearFilaHorizontal(cont.transform, "Top", 16f, 6f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", titulo, 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().preferredWidth = 210f;
            ui.txtValor = CrearTexto(top.transform, "Val", "Nv. 1/5", 11f, FontStyles.Normal, TextAlignmentOptions.Right);
            ui.txtValor.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            GameObject pips = CrearFilaHorizontal(cont.transform, "Pips", 10f, 5f);
            for (int i = 0; i < 5; i++)
            {
                GameObject pip = new GameObject($"P{i}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                pip.transform.SetParent(pips.transform, false);
                pip.GetComponent<LayoutElement>().flexibleWidth = 1f;
                pip.GetComponent<LayoutElement>().preferredHeight = 9f;
                ui.pips[i] = pip.GetComponent<Image>();
            }
            return ui;
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            int ano = motoresManager != null ? motoresManager.AnoActualJuego : 2000;
            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;

            _txtMigas.text = _modoCreacionNuevoJuego
                ? "PASO 1 DE CONFIGURACIÓN • SELECCIÓN DE MOTOR GRÁFICO"
                : "INGENIERÍA Y TECNOLOGÍA • GESTIÓN DE MOTOR GRÁFICO";
            _txtTitulo.text = _modoCreacionNuevoJuego
                ? "Elige el Motor Gráfico para tu Videojuego"
                : "Motores Gráficos e Ingeniería Propia";
            _txtRecursos.text = $"Año {ano}  •  ${usd:N0} USD";

            bool tienePropio = motoresManager != null && motoresManager.TieneMotorPropioCreado;
            bool investigadoPropio = SistemaInvestigacion.EstaCapacidadInvestigadaGlobal(SistemaInvestigacion.CapMotorPropio);
            _txtTabPropio.text = tienePropio
                ? $"2. MI MOTOR PROPIO ({motoresManager.MotorPropio.nombreMotor} {motoresManager.MotorPropio.VersionFormateada})"
                : (investigadoPropio
                    ? $"2. MI MOTOR GRÁFICO PROPIO (LISTO PARA CREAR • ${MotoresGraficos.CostoCrearMotorPropioUSD:N0} USD)"
                    : "2. MI MOTOR GRÁFICO PROPIO (REQUIERE I+D)");

            _panelTercerosRoot.SetActive(_pestanaActual == PestanaPrincipalMotor.MotoresTerceros);
            _panelPropioRoot.SetActive(_pestanaActual == PestanaPrincipalMotor.MotorPropio);

            if (_pestanaActual == PestanaPrincipalMotor.MotoresTerceros)
            {
                RefrescarVistaTerceros(ano);
            }
            else
            {
                RefrescarVistaMotorPropio(ano);
            }

            // Botón continuar
            _btnContinuarDesarrollo.gameObject.SetActive(_modoCreacionNuevoJuego);
            if (_modoCreacionNuevoJuego)
            {
                bool puedeContinuar = _pestanaActual == PestanaPrincipalMotor.MotoresTerceros || tienePropio;
                _btnContinuarDesarrollo.interactable = puedeContinuar;
                _txtBtnContinuarDesarrollo.text = _pestanaActual == PestanaPrincipalMotor.MotorPropio
                    ? "USAR MI MOTOR Y CONTINUAR  →"
                    : "USAR MOTOR ELEGIDO Y CONTINUAR  →";
            }

            _txtFeedback.text = _mensajeFeedback;
            AplicarTemaVisual();
        }

        private void RefrescarVistaTerceros(int anoActual)
        {
            List<DatosMotorGrafico> lista = MotoresGraficos.ObtenerMotoresTercerosOrdenados(anoActual);
            if (lista.Count == 0) return;

            bool seleccionValida = false;
            for (int i = 0; i < lista.Count; i++)
            {
                if (string.Equals(lista[i].idMotor, _idMotorTerceroSeleccionado, StringComparison.OrdinalIgnoreCase))
                {
                    seleccionValida = true;
                    break;
                }
            }
            if (!seleccionValida) _idMotorTerceroSeleccionado = lista[0].idMotor;

            // Reconstruir filas si cambió la cantidad
            if (_filasTerceros.Count != lista.Count)
            {
                for (int i = _contenedorListaTerceros.childCount - 1; i >= 0; i--)
                {
                    Destroy(_contenedorListaTerceros.GetChild(i).gameObject);
                }
                _filasTerceros.Clear();

                for (int i = 0; i < lista.Count; i++)
                {
                    _filasTerceros.Add(CrearFilaListaMotorTercero(_contenedorListaTerceros));
                }
            }

            DatosMotorGrafico seleccionado = lista[0];
            for (int i = 0; i < lista.Count; i++)
            {
                DatosMotorGrafico m = lista[i];
                FilaListaMotorUI fila = _filasTerceros[i];
                bool obs = m.EstaObsoletoEnAno(anoActual);

                fila.idMotor = m.idMotor;
                fila.obsoleto = obs;
                fila.txtNombre.text = $"{m.nombre} ({m.versionTexto})";
                fila.txtMeta.text = $"{m.creador} • {m.anoLanzamiento} • {m.ObtenerTextoLicenciaCorto()}";
                fila.txtBadge.text = obs ? "OBSOLETO" : "VIGENTE";

                string capId = m.idMotor;
                fila.boton.onClick.RemoveAllListeners();
                fila.boton.onClick.AddListener(() =>
                {
                    _idMotorTerceroSeleccionado = capId;
                    _mensajeFeedback = "";
                    RefrescarTodo();
                });

                if (string.Equals(m.idMotor, _idMotorTerceroSeleccionado, StringComparison.OrdinalIgnoreCase))
                {
                    seleccionado = m;
                }
            }

            // Actualizar Inspector Derecho
            bool selObs = seleccionado.EstaObsoletoEnAno(anoActual);
            _txtInspNombre.text = $"{seleccionado.nombre} {seleccionado.versionTexto}" + (selObs ? "  [OBSOLETO]" : "");
            _txtInspSubtitulo.text = $"{seleccionado.creador}  •  Estreno: {seleccionado.anoLanzamiento}" +
                                     (seleccionado.anoObsolescencia > 0 ? $"  •  Fin soporte: {seleccionado.anoObsolescencia}" : "  •  Soporte activo");
            _txtInspDesc.text = seleccionado.descripcion;
            _txtInspLicencia.text = seleccionado.ObtenerTextoLicencia();

            int bugsPct = Mathf.RoundToInt((seleccionado.MultiplicadorBugsDesarrollo - 1f) * 100f);
            string bugsTxt = bugsPct > 0 ? $"+{bugsPct}% bugs" : (bugsPct < 0 ? $"{bugsPct}% bugs" : "Bugs normal");

            _barrasInspector[0].txtValor.text = $"Nv. {seleccionado.nivelPotenciaGrafica}/5 (Tope {seleccionado.PotenciaGraficaMaxima}/100)";
            _barrasInspector[1].txtValor.text = $"Nv. {seleccionado.nivelOptimizacion}/5 ({bugsTxt})";
            _barrasInspector[2].txtValor.text = $"Nv. {seleccionado.nivelTecnologias}/5 (+{seleccionado.BonoTecnologiaPorcentaje:0}% Tecnología)";
            _barrasInspector[3].txtValor.text = $"Nv. {seleccionado.nivelSoporteConsolas}/5 ({seleccionado.ObtenerEtiquetaGeneraciones()})";
            _barrasInspector[4].txtValor.text = $"Nv. {seleccionado.nivelProductividad}/5 (-{seleccionado.ReduccionSemanasPorcentaje:0}% semanas)";

            int[] niveles =
            {
                seleccionado.nivelPotenciaGrafica,
                seleccionado.nivelOptimizacion,
                seleccionado.nivelTecnologias,
                seleccionado.nivelSoporteConsolas,
                seleccionado.nivelProductividad
            };
            Color acento = ObtenerTemaActual().tertiary10Accent;
            Color pipOff = new Color(0.5f, 0.5f, 0.5f, 0.22f);
            for (int s = 0; s < 5; s++)
            {
                for (int p = 0; p < 5; p++)
                {
                    _barrasInspector[s].pips[p].color = p < niveles[s] ? acento : pipOff;
                }
            }

            int minHw = seleccionado.PotenciaMinimaHardwareRequerida;
            _txtInspConsolas.text = minHw > 0
                ? $"Compatibilidad: {seleccionado.ObtenerEtiquetaGeneraciones()}. Consolas con potencia inferior a {minHw} (ej. PlayMax 1/2) quedarán incompatibles."
                : $"Compatibilidad: {seleccionado.ObtenerEtiquetaGeneraciones()}. Compatible con consolas clásicas dentro de su generación.";

            AjustarCeldasCuadricula2ColumnasMotores();
        }

        private void AjustarCeldasCuadricula2ColumnasMotores()
        {
            if (_contenedorListaTerceros == null) return;
            GridLayoutGroup glg = _contenedorListaTerceros.GetComponent<GridLayoutGroup>();
            RectTransform vp = _contenedorListaTerceros.parent as RectTransform;
            if (glg == null || vp == null) return;

            Canvas.ForceUpdateCanvases();
            float ancho = vp.rect.width;
            if (ancho < 320f) ancho = 740f;

            const int columnas = 2;
            float esp = glg.padding.left + glg.padding.right + (glg.spacing.x * (columnas - 1));
            float celdaAncho = Mathf.Max(220f, Mathf.Floor((ancho - esp) / columnas));
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = columnas;
            glg.cellSize = new Vector2(celdaAncho, 76f);
        }

        private void RefrescarVistaMotorPropio(int anoActual)
        {
            bool creado = motoresManager != null && motoresManager.TieneMotorPropioCreado;
            _panelPropioBloqueado.SetActive(!creado);
            _panelPropioActivo.SetActive(creado);

            if (!creado)
            {
                string motivo = "";
                bool puede = motoresManager != null && motoresManager.PuedeCrearMotorPropio(out motivo);
                _btnCrearMotorPropio.interactable = puede;
                _txtCostoCrearMotor.text = puede
                    ? $"Inversión de ingeniería: ${MotoresGraficos.CostoCrearMotorPropioUSD:N0} USD  (I+D completada ✓)"
                    : $"Inversión de ingeniería: ${MotoresGraficos.CostoCrearMotorPropioUSD:N0} USD  —  {motivo}";
                return;
            }

            DatosMotorPropio mp = motoresManager.MotorPropio;
            ResumenAtractivoMotorPropio atr = motoresManager.EvaluarAtractivoMotorPropio(anoActual);

            _txtPropioNombreVersion.text = $"{mp.nombreMotor}  {mp.VersionFormateada}";
            _txtPropioVigencia.text = $"{atr.estadoVigencia}  •  Fundado {mp.anoCreacion}  •  Última mejora: {mp.anoUltimaActualizacion}";

            _panelSubModulos.SetActive(_subVistaPropia == SubVistaMotorPropio.ActualizarModulos);
            _panelSubLicenciar.SetActive(_subVistaPropia == SubVistaMotorPropio.LicenciarTerceros);

            if (_subVistaPropia == SubVistaMotorPropio.ActualizarModulos)
            {
                Color acento = ObtenerTemaActual().tertiary10Accent;
                Color pipOff = new Color(0.5f, 0.5f, 0.5f, 0.22f);

                for (int i = 0; i < 5; i++)
                {
                    FilaModuloPropioUI f = _filasModulos[i];
                    int nv = mp.ObtenerNivelModulo(f.modulo);
                    f.txtTitulo.text = $"{MotoresGraficos.ObtenerNombreModulo(f.modulo)}  (Nv. {nv}/5)";
                    f.txtDescripcion.text = $"Actual: {MotoresGraficos.ObtenerDescripcionNivelModulo(f.modulo, nv)}";
                    f.txtSiguiente.text = nv < 5
                        ? $"Siguiente (Nv. {nv + 1}): {MotoresGraficos.ObtenerDescripcionNivelModulo(f.modulo, nv + 1)}"
                        : "Este módulo ya alcanzó su nivel máximo de ingeniería.";

                    for (int p = 0; p < 5; p++)
                    {
                        f.pips[p].color = p < nv ? acento : pipOff;
                    }

                    bool puede = motoresManager.PuedeMejorarModulo(f.modulo, out string motivo, out _, out long usd);
                    f.btnMejorar.interactable = puede;
                    if (nv >= 5)
                    {
                        f.txtBtnMejorar.text = "MÁXIMO (NV. 5)";
                    }
                    else if (puede)
                    {
                        f.txtBtnMejorar.text = $"MEJORAR → NV. {nv + 1}\n{IdiomaDoblajeJuegos.FormatearCostoCorto(usd)}";
                    }
                    else
                    {
                        f.txtBtnMejorar.text = $"NV. {nv + 1} BLOQUEADO\n{motivo}";
                    }
                }
            }
            else
            {
                _txtBtnToggleLicenciar.text = mp.licenciamientoHabilitado ? "LICENCIAMIENTO: ACTIVO" : "LICENCIAMIENTO: INACTIVO";
                _txtAtractivoTitulo.text = $"ATRACTIVO PARA OTROS ESTUDIOS: {atr.puntajeTotal0100:0}%  ({atr.etiquetaDemanda})";
                _fillAtractivoRect.anchorMax = new Vector2(Mathf.Clamp01(atr.puntajeTotal0100 / 100f), 1f);
                _fillAtractivo.color = atr.puntajeTotal0100 >= 65f ? PotenciaGraficaHardware.ColorVerde
                    : (atr.puntajeTotal0100 >= 35f ? PotenciaGraficaHardware.ColorAmarillo : PotenciaGraficaHardware.ColorRojo);
                _txtAtractivoDetalle.text = atr.detalleFactores;

                _txtValorCobroActual.text = mp.modalidadCobro == ModalidadCobroMotorPropio.RegaliaPorCopia
                    ? $"{mp.porcentajeRegaliaTerceros:0.#}% por copia"
                    : $"${mp.tarifaFijaProyectoUSD:N0} / juego";

                _txtStatsLicenciamiento.text =
                    $"Estudios activos: {mp.estudiosLicenciatariosActivos}   •   Juegos creados: {mp.juegosTercerosCreados}   •   " +
                    $"Último mes: +${mp.ingresosUltimoMesLicenciasUSD:N0}   •   Total ganado: ${mp.ingresosTotalesLicenciasUSD:N0} USD";

                if (mp.historialAdopciones == null || mp.historialAdopciones.Count == 0)
                {
                    _txtHistorialLicenciamiento.text = mp.licenciamientoHabilitado
                        ? "Licenciamiento activo. Al avanzar los meses, estudios externos y socios de consolas comenzarán a desarrollar juegos con tu motor y pagar licencias."
                        : "Activa el licenciamiento externo para que otros estudios paguen por usar tu motor gráfico cada mes.";
                }
                else
                {
                    var lineas = new List<string>();
                    int max = Mathf.Min(5, mp.historialAdopciones.Count);
                    for (int i = 0; i < max; i++)
                    {
                        RegistroAdopcionMotor r = mp.historialAdopciones[i];
                        lineas.Add($"• [{r.fecha.mes:00}/{r.fecha.ano}] {r.nombreEstudio} — '{r.nombreJuego}' ({r.consolaObjetivo}): +${r.ingresoUSD:N0} USD ({r.detalleCobro})");
                    }
                    _txtHistorialLicenciamiento.text = "Adopciones recientes:\n" + string.Join("\n", lineas);
                }
            }
        }

        private FilaListaMotorUI CrearFilaListaMotorTercero(Transform parent)
        {
            var ui = new FilaListaMotorUI();
            GameObject row = new GameObject("FilaMotor", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 56f;
            ui.root = row;
            ui.fondo = row.GetComponent<Image>();
            ui.boton = row.GetComponent<Button>();
            ui.boton.transition = Selectable.Transition.None;

            GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(row.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 0f);
            fRt.anchorMax = new Vector2(0f, 1f);
            fRt.pivot = new Vector2(0f, 0.5f);
            fRt.sizeDelta = new Vector2(4f, 0f);
            ui.franja = franja.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            inner.transform.SetParent(row.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 6f, 10f, 6f);
            HorizontalLayoutGroup hl = inner.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = 8f;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;

            GameObject txts = new GameObject("Txts", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            txts.transform.SetParent(inner.transform, false);
            txts.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tv = txts.GetComponent<VerticalLayoutGroup>();
            tv.spacing = 2f;
            tv.childControlWidth = true;
            tv.childControlHeight = true;

            ui.txtNombre = CrearTexto(txts.transform, "Nom", "Motor", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtMeta = CrearTexto(txts.transform, "Meta", "Meta", 10.5f, FontStyles.Normal, TextAlignmentOptions.Left);

            GameObject badge = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badge.transform.SetParent(inner.transform, false);
            badge.GetComponent<LayoutElement>().preferredWidth = 76f;
            badge.GetComponent<LayoutElement>().preferredHeight = 22f;
            ui.bgBadge = badge.GetComponent<Image>();
            ui.txtBadge = CrearTexto(badge.transform, "TxtBadge", "VIGENTE", 9.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(ui.txtBadge.GetComponent<RectTransform>());

            return ui;
        }

        private MenuColorTheme ObtenerTemaActual()
        {
            if (themeController != null && themeController.ActiveTheme != null) return themeController.ActiveTheme;
            return MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
        }

        private void AplicarTemaVisual()
        {
            MenuColorTheme t = ObtenerTemaActual();
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color panelOpaco = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surfaceOpaca = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color cardOpaca = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;

            Color txtPrim = MenuThemeController.ObtenerTextoContrastado(panelOpaco);
            Color txtSec = t.textOnSecondary30Muted;
            Color txtEnSurf = MenuThemeController.ObtenerTextoContrastado(surfaceOpaca);
            Color txtEnCard = MenuThemeController.ObtenerTextoContrastado(cardOpaca);
            Color txtEnAcento = MenuThemeController.ObtenerTextoContrastado(acento);

            _veloBg.color = new Color(0f, 0f, 0f, 0.68f);
            _panelBg.color = panelOpaco;
            _franjaTop.color = acento;
            _lineaFooter.color = new Color(t.secondary30Border.r, t.secondary30Border.g, t.secondary30Border.b, 0.65f);

            _txtMigas.color = acento;
            _txtTitulo.color = txtPrim;
            _txtRecursos.color = p.moneyGoldAccentColor;
            _bgBtnCerrarX.color = cardOpaca;
            _txtBtnCerrarX.color = txtEnCard;

            // Tabs principales
            PintarBotonTab(_bgTabTerceros, _txtTabTerceros, _pestanaActual == PestanaPrincipalMotor.MotoresTerceros, acento, surfaceOpaca, txtEnAcento, txtEnSurf);
            PintarBotonTab(_bgTabPropio, _txtTabPropio, _pestanaActual == PestanaPrincipalMotor.MotorPropio, acento, surfaceOpaca, txtEnAcento, txtEnSurf);

            // Terceros
            _fondoScrollTerceros.color = surfaceOpaca;
            _bgInspectorTercero.color = surfaceOpaca;
            _txtInspNombre.color = txtEnSurf;
            _txtInspSubtitulo.color = acento;
            _txtInspDesc.color = txtSec;
            _bgInspLicencia.color = cardOpaca;
            _txtInspLicencia.color = p.moneyGoldAccentColor;
            _txtInspConsolas.color = txtEnSurf;

            for (int i = 0; i < _barrasInspector.Length; i++)
            {
                _barrasInspector[i].txtTitulo.color = txtEnSurf;
                _barrasInspector[i].txtValor.color = txtSec;
            }

            for (int i = 0; i < _filasTerceros.Count; i++)
            {
                FilaListaMotorUI f = _filasTerceros[i];
                bool sel = string.Equals(f.idMotor, _idMotorTerceroSeleccionado, StringComparison.OrdinalIgnoreCase);

                // Botones estilo traslúcido con tinte verde/azul para vigentes y rojo para obsoletos
                Color tinteEstado = f.obsoleto ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
                Color bgBase = f.obsoleto
                    ? Color.Lerp(cardOpaca, PotenciaGraficaHardware.ColorRojo, sel ? 0.34f : 0.16f)
                    : Color.Lerp(cardOpaca, sel ? acento : PotenciaGraficaHardware.ColorVerde, sel ? 0.34f : 0.17f);
                Color bgFila = new Color(bgBase.r, bgBase.g, bgBase.b, sel ? 0.94f : 0.78f);

                f.fondo.color = bgFila;
                f.franja.color = sel ? acento : tinteEstado;
                f.txtNombre.color = MenuThemeController.ObtenerTextoContrastado(bgBase);
                f.txtMeta.color = txtSec;
                f.bgBadge.color = f.obsoleto
                    ? new Color(PotenciaGraficaHardware.ColorRojo.r, PotenciaGraficaHardware.ColorRojo.g, PotenciaGraficaHardware.ColorRojo.b, 0.85f)
                    : new Color(PotenciaGraficaHardware.ColorVerde.r, PotenciaGraficaHardware.ColorVerde.g, PotenciaGraficaHardware.ColorVerde.b, 0.85f);
                f.txtBadge.color = MenuThemeController.ObtenerTextoContrastado(tinteEstado);
            }

            // Motor Propio Bloqueado
            _bgCardBloqueado.color = surfaceOpaca;
            _txtBloqTitulo.color = txtEnSurf;
            _txtBloqDesc.color = txtSec;
            _bgInputNombreMotor.color = cardOpaca;
            _txtInputNombreMotor.color = txtEnCard;
            _txtPlaceholderNombreMotor.color = txtSec;
            _txtCostoCrearMotor.color = p.moneyGoldAccentColor;
            _bgBtnCrearMotorPropio.color = _btnCrearMotorPropio.interactable ? acento : cardOpaca;
            _txtBtnCrearMotorPropio.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnCrearMotorPropio.color);

            // Motor Propio Activo
            _bgCabeceraPropio.color = surfaceOpaca;
            _txtPropioNombreVersion.color = txtEnSurf;
            _txtPropioVigencia.color = acento;
            PintarBotonTab(_bgBtnSubActualizar, _txtBtnSubActualizar, _subVistaPropia == SubVistaMotorPropio.ActualizarModulos, acento, cardOpaca, txtEnAcento, txtEnCard);
            PintarBotonTab(_bgBtnSubLicenciar, _txtBtnSubLicenciar, _subVistaPropia == SubVistaMotorPropio.LicenciarTerceros, acento, cardOpaca, txtEnAcento, txtEnCard);

            for (int i = 0; i < _filasModulos.Length; i++)
            {
                FilaModuloPropioUI fm = _filasModulos[i];
                fm.fondo.color = surfaceOpaca;
                fm.txtTitulo.color = txtEnSurf;
                fm.txtDescripcion.color = txtSec;
                fm.txtSiguiente.color = acento;
                fm.bgBtnMejorar.color = fm.btnMejorar.interactable ? acento : cardOpaca;
                fm.txtBtnMejorar.color = MenuThemeController.ObtenerTextoContrastado(fm.bgBtnMejorar.color);
            }

            // Licenciamiento
            _bgCardLicTop.color = surfaceOpaca;
            _txtAtractivoTitulo.color = txtEnSurf;
            _txtAtractivoDetalle.color = txtSec;
            _trackAtractivo.color = cardOpaca;
            bool licOn = motoresManager != null && motoresManager.TieneMotorPropioCreado && motoresManager.MotorPropio.licenciamientoHabilitado;
            _bgBtnToggleLicenciar.color = licOn ? PotenciaGraficaHardware.ColorVerde : cardOpaca;
            _txtBtnToggleLicenciar.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnToggleLicenciar.color);

            _bgCardCobro.color = surfaceOpaca;
            bool esReg = motoresManager == null || motoresManager.MotorPropio.modalidadCobro == ModalidadCobroMotorPropio.RegaliaPorCopia;
            PintarBotonTab(_bgBtnModoRegalia, _txtBtnModoRegalia, esReg, acento, cardOpaca, txtEnAcento, txtEnCard);
            PintarBotonTab(_bgBtnModoFijo, _txtBtnModoFijo, !esReg, acento, cardOpaca, txtEnAcento, txtEnCard);
            _bgBtnValorMenos.color = cardOpaca; _txtBtnValorMenos.color = txtEnCard;
            _bgBtnValorMas.color = cardOpaca; _txtBtnValorMas.color = txtEnCard;
            _txtValorCobroActual.color = p.moneyGoldAccentColor;

            _bgCardResumenLic.color = surfaceOpaca;
            _txtStatsLicenciamiento.color = p.moneyGoldAccentColor;
            _txtHistorialLicenciamiento.color = txtEnSurf;

            // Footer
            _txtFeedback.color = _feedbackEsError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
            _bgBtnVolver.color = cardOpaca;
            _txtBtnVolver.color = txtEnCard;
            _bgBtnContinuarDesarrollo.color = _btnContinuarDesarrollo.interactable ? acento : cardOpaca;
            _txtBtnContinuarDesarrollo.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnContinuarDesarrollo.color);
        }

        private static void PintarBotonTab(Image bg, TextMeshProUGUI txt, bool activo, Color acento, Color inactivo, Color txtAct, Color txtInact)
        {
            bg.color = activo ? acento : inactivo;
            txt.color = activo ? txtAct : txtInact;
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private static void EstirarRect(RectTransform rt, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static GameObject CrearFilaHorizontal(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, FontStyles estilo, TextAlignmentOptions alineacion)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = tamano;
            tmp.fontStyle = estilo;
            tmp.alignment = alineacion;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string etiqueta, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.preferredWidth = ancho;
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 2f, 8f, 2f);
        }

        private void CrearBotonFlexible(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 12.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 10f, 2f, 10f, 2f);
        }
    }
}
