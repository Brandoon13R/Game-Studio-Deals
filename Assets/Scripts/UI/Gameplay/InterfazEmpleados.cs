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
    /// Interfaz ampliada (pantalla completa) de Gestión de Personal y Ojeadores por Roles:
    /// - Barra de presupuesto de nómina (contratados/plazas, gasto mensual total y día de cobro: día 4).
    /// - Pestaña 1 (Ojeadores): bloqueada hasta comprar al menos 1 oficina en Plantas.
    ///   * Paso 1: 3 Ojeadores centrados en grande (Nivel 1 Local, Nivel 2 Profesional, Nivel 3 Élite).
    ///   * Paso 2: Selección de los 4 Roles (Programador, Tester QA, Diseñador, Ingeniero en Seguridad) con plazas por oficina.
    ///   * Paso 3: 3 candidatos generados del rol/nivel con sus 2 habilidades predeterminadas y sueldo mensual.
    /// - Pestaña 2 (Contratados): 4 sub-pestañas por rol (Programadores, Testers QA, Diseñadores, Ing. Seguridad),
    ///   resumen de bonos activos y opción de despedir.
    /// </summary>
    public class InterfazEmpleados : MonoBehaviour
    {
        private enum PestanaPrincipal
        {
            Ojeadores = 0,
            Contratados = 1
        }

        private enum PasoOjeador
        {
            ElegirOjeador = 0,
            ElegirRol = 1,
            VerCandidatos = 2
        }

        private class TarjetaOjeadorUI
        {
            public int nivel;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNivel;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtRango;
            public TextMeshProUGUI txtDesc;
            public Button boton;
            public Image bgBoton;
            public TextMeshProUGUI txtBoton;
        }

        private class TarjetaRolUI
        {
            public RolEmpleado rol;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtHabilidades;
            public TextMeshProUGUI txtPlazas;
            public TextMeshProUGUI txtBeneficio;
            public Button boton;
            public Image bgBoton;
            public TextMeshProUGUI txtBoton;
        }

        private class TarjetaCandidatoUI
        {
            public GameObject root;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtRol;
            public TextMeshProUGUI txtHab1;
            public Image bar1Track;
            public Image bar1Fill;
            public RectTransform bar1FillRt;
            public TextMeshProUGUI txtHab2;
            public Image bar2Track;
            public Image bar2Fill;
            public RectTransform bar2FillRt;
            public TextMeshProUGUI txtSueldo;
            public Button btnContratar;
            public Image bgBtnContratar;
            public TextMeshProUGUI txtBtnContratar;
        }

        private class TarjetaContratadoUI
        {
            public GameObject root;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtStats;
            public TextMeshProUGUI txtSueldo;
            public Button btnDespedir;
            public Image bgBtnDespedir;
            public TextMeshProUGUI txtBtnDespedir;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private Empleados logicaEmpleados;
        [SerializeField] private PlantasOficinas plantasOficinas;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private GameHUDController gameHudController;

        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtPresupuestoNomina;
        private Button _btnIrAPlantasTop;
        private Image _bgBtnIrAPlantasTop;
        private TextMeshProUGUI _txtBtnIrAPlantasTop;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // 2 Tabs principales
        private Button _btnTabOjeadores;
        private Image _bgTabOjeadores;
        private TextMeshProUGUI _txtTabOjeadores;
        private Button _btnTabContratados;
        private Image _bgTabContratados;
        private TextMeshProUGUI _txtTabContratados;

        // Vista 1: Ojeadores
        private GameObject _vistaOjeadores;
        private GameObject _panelOjeadoresBloqueados;
        private Image _bgCardBloqueado;
        private TextMeshProUGUI _txtBloqTitulo;
        private TextMeshProUGUI _txtBloqDesc;
        private Button _btnBloqIrPlantas;
        private Image _bgBtnBloqIrPlantas;
        private TextMeshProUGUI _txtBtnBloqIrPlantas;

        // Paso 1: 3 Ojeadores en grande
        private GameObject _panelPasoOjeadores;
        private TextMeshProUGUI _txtPaso1Sub;
        private readonly TarjetaOjeadorUI[] _tarjetasOjeadores = new TarjetaOjeadorUI[3];

        // Paso 2: 5 Roles
        private GameObject _panelPasoRoles;
        private TextMeshProUGUI _txtPaso2Titulo;
        private Button _btnPaso2Volver;
        private Image _bgBtnPaso2Volver;
        private TextMeshProUGUI _txtBtnPaso2Volver;
        private readonly TarjetaRolUI[] _tarjetasRoles = new TarjetaRolUI[5];

        // Paso 3: 3 Candidatos
        private GameObject _panelPasoCandidatos;
        private TextMeshProUGUI _txtPaso3Titulo;
        private Button _btnPaso3CambiarRol;
        private Image _bgBtnPaso3CambiarRol;
        private TextMeshProUGUI _txtBtnPaso3CambiarRol;
        private Button _btnPaso3Refrescar;
        private Image _bgBtnPaso3Refrescar;
        private TextMeshProUGUI _txtBtnPaso3Refrescar;
        private readonly TarjetaCandidatoUI[] _tarjetasCandidatos = new TarjetaCandidatoUI[3];

        // Vista 2: Contratados (5 sub-pestañas por rol)
        private GameObject _vistaContratados;
        private readonly Button[] _btnsRolContratados = new Button[5];
        private readonly Image[] _bgsRolContratados = new Image[5];
        private readonly TextMeshProUGUI[] _txtsRolContratados = new TextMeshProUGUI[5];
        private Image _bgBannerBonoRol;
        private TextMeshProUGUI _txtBannerBonoRol;
        private Image _bgScrollContratados;
        private RectTransform _contenedorContratados;
        private TextMeshProUGUI _txtSinContratados;
        private readonly List<TarjetaContratadoUI> _tarjetasContratados = new List<TarjetaContratadoUI>();

        private TextMeshProUGUI _txtFeedback;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _estabaPausadoAntes;
        private TimeControlManager.TimeSpeedState _velocidadAntes = TimeControlManager.TimeSpeedState.Speed1x;

        private PestanaPrincipal _pestanaActual = PestanaPrincipal.Ojeadores;
        private PasoOjeador _pasoOjeadorActual = PasoOjeador.ElegirOjeador;
        private int _nivelOjeadorSeleccionado = 1;
        private RolEmpleado _rolBuscadoActual = RolEmpleado.Programador;
        private RolEmpleado _rolTabContratados = RolEmpleado.Programador;
        private string _mensajeFeedback = "";
        private bool _feedbackEsError = false;

        public bool EstaAbierto => _estaAbierto;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null) themeController.OnThemeApplied += HandleThemeApplied;
            if (logicaEmpleados != null) logicaEmpleados.OnPersonalActualizado += RefrescarSiAbierto;
            if (plantasOficinas != null) plantasOficinas.OnPlantasActualizadas += RefrescarSiAbierto;
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (logicaEmpleados != null) logicaEmpleados.OnPersonalActualizado -= RefrescarSiAbierto;
            if (plantasOficinas != null) plantasOficinas.OnPlantasActualizadas -= RefrescarSiAbierto;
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
            if (esc) CerrarInterfazEmpleados();
        }

        private void ResolverReferencias()
        {
            if (logicaEmpleados == null) logicaEmpleados = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (logicaEmpleados == null) logicaEmpleados = gameObject.AddComponent<Empleados>();
            if (plantasOficinas == null) plantasOficinas = GetComponent<PlantasOficinas>() ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            if (plantasOficinas == null) plantasOficinas = gameObject.AddComponent<PlantasOficinas>();
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (gameHudController == null) gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
        }

        public void AbrirInterfazEmpleados(TMP_FontAsset fuenteReferencia = null)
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
                ConstruirUI();
                _uiConstruida = true;
            }

            if (!_estaAbierto && timeControlManager != null)
            {
                _estabaPausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
                _velocidadAntes = timeControlManager.CurrentSpeedState;
                if (!_estabaPausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _mensajeFeedback = "";
            _feedbackEsError = false;
            _pasoOjeadorActual = PasoOjeador.ElegirOjeador;
            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarTodo();
        }

        public void CerrarInterfazEmpleados()
        {
            if (!_estaAbierto) return;
            _estaAbierto = false;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_root != null) _root.SetActive(false);

            if (timeControlManager != null && !_estabaPausadoAntes)
            {
                timeControlManager.SetSpeedState(_velocidadAntes != TimeControlManager.TimeSpeedState.Paused
                    ? _velocidadAntes
                    : TimeControlManager.TimeSpeedState.Speed1x);
            }
        }

        private void HandleThemeApplied(MenuColorTheme t, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private void RefrescarSiAbierto()
        {
            if (_uiConstruida && _estaAbierto) RefrescarTodo();
        }

        private void OnClickAbrirPlantas()
        {
            CerrarInterfazEmpleados();
            if (gameHudController != null)
            {
                gameHudController.OnFloorsActionButtonClicked();
            }
        }

        private void OnSeleccionarOjeador(int nivel)
        {
            _nivelOjeadorSeleccionado = Mathf.Clamp(nivel, 1, 3);
            _pasoOjeadorActual = PasoOjeador.ElegirRol;
            _mensajeFeedback = "";
            RefrescarTodo();
        }

        private void OnSeleccionarRolBusqueda(RolEmpleado rol)
        {
            if (!plantasOficinas.EstaDesbloqueadaOficinaParaRol(rol))
            {
                _mensajeFeedback = $"Primero desbloquea la oficina de {PlantasOficinas.ObtenerNombreOficina(PlantasOficinas.ObtenerOficinaPorRol(rol))} en Plantas.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            _rolBuscadoActual = rol;
            logicaEmpleados.GenerarCandidatos(_nivelOjeadorSeleccionado, rol);
            _pasoOjeadorActual = PasoOjeador.VerCandidatos;
            _mensajeFeedback = "";
            RefrescarTodo();
        }

        private void OnContratarCandidato(int idx)
        {
            if (logicaEmpleados.ContratarCandidato(idx, out string error))
            {
                _mensajeFeedback = $"¡Empleado contratado en {PlantasOficinas.ObtenerNombreOficina(PlantasOficinas.ObtenerOficinaPorRol(_rolBuscadoActual))}! Su sueldo se cobrará cada día 4.";
                _feedbackEsError = false;
            }
            else
            {
                _mensajeFeedback = error;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL PANTALLA COMPLETA
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaCompletaEmpleados", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _fondoPantalla = _root.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(_root.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject cont = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cont.transform.SetParent(_root.transform, false);
            EstirarRect(cont.GetComponent<RectTransform>(), 28f, 20f, 28f, 18f);
            VerticalLayoutGroup vlg = cont.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. HEADER + RESUMEN DE PRESUPUESTO Y NÓMINA (DÍA 4)
            GameObject header = CrearFilaHorizontal(cont.transform, "Header", 56f, 12f);
            GameObject hIzq = new GameObject("HIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            LayoutElement hIzqLe = hIzq.GetComponent<LayoutElement>();
            hIzqLe.flexibleWidth = 1f;
            hIzqLe.minHeight = 52f;
            hIzqLe.preferredHeight = 52f;
            hIzqLe.flexibleHeight = 0f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f;
            hv.childAlignment = TextAnchor.MiddleLeft;
            hv.childControlWidth = true;
            hv.childControlHeight = true;
            hv.childForceExpandWidth = true;
            hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "GESTIÓN DE PERSONAL • OJEADORES POR ROL Y NÓMINA MENSUAL (DÍA 4)", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement mLe = _txtMigas.gameObject.AddComponent<LayoutElement>();
            mLe.minHeight = 16f; mLe.preferredHeight = 16f; mLe.flexibleHeight = 0f;
            _txtTitulo = CrearTexto(hIzq.transform, "Tit", "Personal y Contratación", 23f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement tLe = _txtTitulo.gameObject.AddComponent<LayoutElement>();
            tLe.minHeight = 30f; tLe.preferredHeight = 30f; tLe.flexibleHeight = 0f;

            _txtPresupuestoNomina = CrearTexto(header.transform, "Presupuesto", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement pnLe = _txtPresupuestoNomina.gameObject.AddComponent<LayoutElement>();
            pnLe.preferredWidth = 420f; pnLe.minHeight = 36f; pnLe.preferredHeight = 36f; pnLe.flexibleHeight = 0f;

            CrearBoton(header.transform, "BtnPlantas", "PLANTAS / OFICINAS", 175f, 38f, OnClickAbrirPlantas,
                out _btnIrAPlantasTop, out _bgBtnIrAPlantasTop, out _txtBtnIrAPlantasTop);
            CrearBoton(header.transform, "BtnCerrar", "VOLVER (ESC)", 140f, 38f, CerrarInterfazEmpleados,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            // 2. DOS PESTAÑAS PRINCIPALES (OJEADORES | CONTRATADOS)
            GameObject tabs = CrearFilaHorizontal(cont.transform, "TabsPrincipales", 42f, 12f);
            CrearBotonFlexible(tabs.transform, "TabOjeadores", "1. OJEADORES (CONTRATAR PERSONAL)", 42f, () =>
            {
                _pestanaActual = PestanaPrincipal.Ojeadores;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnTabOjeadores, out _bgTabOjeadores, out _txtTabOjeadores);

            CrearBotonFlexible(tabs.transform, "TabContratados", "2. PERSONAL CONTRATADO (0)", 42f, () =>
            {
                _pestanaActual = PestanaPrincipal.Contratados;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnTabContratados, out _bgTabContratados, out _txtTabContratados);

            // 3. ÁREA CENTRAL
            GameObject central = new GameObject("AreaCentral", typeof(RectTransform), typeof(LayoutElement));
            central.transform.SetParent(cont.transform, false);
            LayoutElement cenLe = central.GetComponent<LayoutElement>();
            cenLe.minHeight = 340f;
            cenLe.preferredHeight = -1f;
            cenLe.flexibleHeight = 1f;

            ConstruirVistaOjeadores(central.transform);
            ConstruirVistaContratados(central.transform);

            // 4. FEEDBACK FOOTER
            _txtFeedback = CrearTexto(cont.transform, "Feedback", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement fbLe = _txtFeedback.gameObject.AddComponent<LayoutElement>();
            fbLe.minHeight = 22f; fbLe.preferredHeight = 22f; fbLe.flexibleHeight = 0f;
        }

        private void ConstruirVistaOjeadores(Transform parent)
        {
            _vistaOjeadores = new GameObject("VistaOjeadores", typeof(RectTransform));
            _vistaOjeadores.transform.SetParent(parent, false);
            EstirarRect(_vistaOjeadores.GetComponent<RectTransform>());

            // A) Estado BLOQUEADO (sin oficinas)
            _panelOjeadoresBloqueados = new GameObject("OjeadoresBloqueados", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            _panelOjeadoresBloqueados.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelOjeadoresBloqueados.GetComponent<RectTransform>(), 120f, 44f, 120f, 44f);
            _bgCardBloqueado = _panelOjeadoresBloqueados.GetComponent<Image>();
            VerticalLayoutGroup bv = _panelOjeadoresBloqueados.GetComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(34, 34, 30, 30);
            bv.spacing = 16f;
            bv.childAlignment = TextAnchor.MiddleCenter;
            bv.childControlWidth = true;
            bv.childControlHeight = true;
            bv.childForceExpandHeight = false;

            _txtBloqTitulo = CrearTexto(_panelOjeadoresBloqueados.transform, "BloqTit", "OJEADORES BLOQUEADOS", 24f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtBloqTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            _txtBloqDesc = CrearTexto(_panelOjeadoresBloqueados.transform, "BloqDesc",
                "Para poder contratar empleados y activar a los Ojeadores, primero debes comprar al menos una oficina (Desarrollo, Tester, Diseño o Ciberseguridad) en la sección de Plantas.\n\nCada oficina Nivel 1 incluye 3 escritorios para alojar a tu equipo.",
                14f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtBloqDesc.textWrappingMode = TextWrappingModes.Normal;
            _txtBloqDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 90f;

            GameObject wrapBtn = CrearFilaHorizontal(_panelOjeadoresBloqueados.transform, "WrapBtn", 46f, 0f);
            wrapBtn.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            CrearBoton(wrapBtn.transform, "BtnIrPlantas", "ABRIR PLANTAS Y COMPRAR OFICINA  →", 340f, 46f, OnClickAbrirPlantas,
                out _btnBloqIrPlantas, out _bgBtnBloqIrPlantas, out _txtBtnBloqIrPlantas);

            // B) PASO 1: 3 OJEADORES CENTRADOS EN GRANDE
            _panelPasoOjeadores = new GameObject("Paso1_Ojeadores", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoOjeadores.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoOjeadores.GetComponent<RectTransform>(), 30f, 24f, 30f, 24f);
            VerticalLayoutGroup p1v = _panelPasoOjeadores.GetComponent<VerticalLayoutGroup>();
            p1v.spacing = 18f;
            p1v.childAlignment = TextAnchor.MiddleCenter;
            p1v.childControlWidth = true;
            p1v.childControlHeight = true;
            p1v.childForceExpandHeight = false;

            _txtPaso1Sub = CrearTexto(_panelPasoOjeadores.transform, "Sub1",
                "SELECCIONA UN NIVEL DE OJEADOR PARA BUSCAR TALENTO EN TUS OFICINAS DESBLOQUEADAS",
                14f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtPaso1Sub.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            GameObject filaOj = CrearFilaHorizontal(_panelPasoOjeadores.transform, "Fila3Ojeadores", 320f, 20f);
            LayoutElement fOjLe = filaOj.GetComponent<LayoutElement>();
            fOjLe.minHeight = 260f; fOjLe.preferredHeight = -1f; fOjLe.flexibleHeight = 1f;
            filaOj.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;

            string[] titOj = { "Ojeador Local", "Ojeador Profesional", "Ojeador de Élite" };
            string[] rngOj = { "Habilidades: 50 – 59", "Habilidades: 60 – 69", "Habilidades: 70 – 80" };
            string[] descOj =
            {
                "Talento emergente con nóminas accesibles (~$9K–$11K/mes). Ideal para llenar tus primeras oficinas.",
                "Especialistas equilibrados con sólido rendimiento (~$17K–$20K/mes) para proyectos AA y AAA.",
                "Veteranos de máxima categoría (~$31K–$36K/mes) para dominar la industria y blindar tu ciberseguridad."
            };

            for (int i = 0; i < 3; i++)
            {
                _tarjetasOjeadores[i] = CrearTarjetaOjeador(filaOj.transform, i + 1, titOj[i], rngOj[i], descOj[i]);
            }

            // C) PASO 2: ELEGIR ROL (4 TARJETAS GRANDES 2x2)
            _panelPasoRoles = new GameObject("Paso2_Roles", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoRoles.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoRoles.GetComponent<RectTransform>(), 16f, 8f, 16f, 8f);
            VerticalLayoutGroup p2v = _panelPasoRoles.GetComponent<VerticalLayoutGroup>();
            p2v.spacing = 14f;
            p2v.childControlWidth = true;
            p2v.childControlHeight = true;
            p2v.childForceExpandHeight = false;

            GameObject p2Top = CrearFilaHorizontal(_panelPasoRoles.transform, "P2Top", 40f, 12f);
            CrearBoton(p2Top.transform, "BtnVolOj", "← VOLVER A OJEADORES", 210f, 38f, () =>
            {
                _pasoOjeadorActual = PasoOjeador.ElegirOjeador;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnPaso2Volver, out _bgBtnPaso2Volver, out _txtBtnPaso2Volver);

            _txtPaso2Titulo = CrearTexto(p2Top.transform, "P2Tit", "Elige el rol que buscará el Ojeador", 17f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtPaso2Titulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            GameObject filaR1 = CrearFilaHorizontal(_panelPasoRoles.transform, "FilaRoles1", 190f, 14f);
            LayoutElement r1Le = filaR1.GetComponent<LayoutElement>();
            r1Le.minHeight = 160f; r1Le.preferredHeight = -1f; r1Le.flexibleHeight = 1f;
            filaR1.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;

            GameObject filaR2 = CrearFilaHorizontal(_panelPasoRoles.transform, "FilaRoles2", 190f, 14f);
            LayoutElement r2Le = filaR2.GetComponent<LayoutElement>();
            r2Le.minHeight = 160f; r2Le.preferredHeight = -1f; r2Le.flexibleHeight = 1f;
            filaR2.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;

            _tarjetasRoles[0] = CrearTarjetaRol(filaR1.transform, RolEmpleado.Programador, "Código • Velocidad",
                "Genera puntos de Tecnología con mayor frecuencia y recorta semanas de desarrollo.");
            _tarjetasRoles[1] = CrearTarjetaRol(filaR1.transform, RolEmpleado.TesterQA, "Detección • Velocidad",
                "Reduce los bugs generados, acelera la corrección en Fase 3 y eleva el nivel QA.");
            _tarjetasRoles[2] = CrearTarjetaRol(filaR1.transform, RolEmpleado.Disenador, "Diseño • Velocidad",
                "Aumenta la generación de puntos de Diseño y acelera el ritmo del desarrollo.");
            _tarjetasRoles[3] = CrearTarjetaRol(filaR2.transform, RolEmpleado.IngenieroSeguridad, "Defensa • Respuesta",
                "Reduce la probabilidad de hackeos, mitiga robos de dinero y bloquea filtraciones.");
            _tarjetasRoles[4] = CrearTarjetaRol(filaR2.transform, RolEmpleado.Investigador, "Investigación • Velocidad",
                "Acelera el Laboratorio I+D en paralelo al desarrollo y reduce costos USD de investigación.");

            // D) PASO 3: 3 CANDIDATOS GENERADOS
            _panelPasoCandidatos = new GameObject("Paso3_Candidatos", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoCandidatos.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoCandidatos.GetComponent<RectTransform>(), 16f, 8f, 16f, 8f);
            VerticalLayoutGroup p3v = _panelPasoCandidatos.GetComponent<VerticalLayoutGroup>();
            p3v.spacing = 14f;
            p3v.childControlWidth = true;
            p3v.childControlHeight = true;
            p3v.childForceExpandHeight = false;

            GameObject p3Top = CrearFilaHorizontal(_panelPasoCandidatos.transform, "P3Top", 40f, 12f);
            CrearBoton(p3Top.transform, "BtnCambiarRol", "← CAMBIAR ROL", 160f, 38f, () =>
            {
                _pasoOjeadorActual = PasoOjeador.ElegirRol;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnPaso3CambiarRol, out _bgBtnPaso3CambiarRol, out _txtBtnPaso3CambiarRol);

            _txtPaso3Titulo = CrearTexto(p3Top.transform, "P3Tit", "3 Candidatos encontrados", 17f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtPaso3Titulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(p3Top.transform, "BtnRefrescar3", "BUSCAR OTROS 3", 180f, 38f, () =>
            {
                logicaEmpleados.GenerarCandidatos(_nivelOjeadorSeleccionado, _rolBuscadoActual);
                _mensajeFeedback = "Se generaron 3 nuevos candidatos.";
                _feedbackEsError = false;
                RefrescarTodo();
            }, out _btnPaso3Refrescar, out _bgBtnPaso3Refrescar, out _txtBtnPaso3Refrescar);

            GameObject filaCand = CrearFilaHorizontal(_panelPasoCandidatos.transform, "Fila3Candidatos", 330f, 16f);
            LayoutElement fcLe = filaCand.GetComponent<LayoutElement>();
            fcLe.minHeight = 260f; fcLe.preferredHeight = -1f; fcLe.flexibleHeight = 1f;
            filaCand.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            for (int i = 0; i < 3; i++)
            {
                _tarjetasCandidatos[i] = CrearTarjetaCandidato(filaCand.transform, i);
            }
        }

        private void ConstruirVistaContratados(Transform parent)
        {
            _vistaContratados = new GameObject("VistaContratados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _vistaContratados.transform.SetParent(parent, false);
            EstirarRect(_vistaContratados.GetComponent<RectTransform>());
            VerticalLayoutGroup cv = _vistaContratados.GetComponent<VerticalLayoutGroup>();
            cv.spacing = 10f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            // 5 Sub-pestañas por rol
            GameObject subTabs = CrearFilaHorizontal(_vistaContratados.transform, "SubTabsRoles", 38f, 8f);
            for (int i = 0; i < 5; i++)
            {
                RolEmpleado capRol = (RolEmpleado)i;
                CrearBotonFlexible(subTabs.transform, $"SubRol_{capRol}", PlantasOficinas.ObtenerNombreRolPlural(capRol), 38f, () =>
                {
                    _rolTabContratados = capRol;
                    _mensajeFeedback = "";
                    RefrescarTodo();
                }, out _btnsRolContratados[i], out _bgsRolContratados[i], out _txtsRolContratados[i]);
            }

            // Banner de bonos y nómina del rol
            GameObject banner = new GameObject("BannerBonoRol", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            banner.transform.SetParent(_vistaContratados.transform, false);
            LayoutElement bnLe = banner.GetComponent<LayoutElement>();
            bnLe.minHeight = 36f; bnLe.preferredHeight = 36f; bnLe.flexibleHeight = 0f;
            _bgBannerBonoRol = banner.GetComponent<Image>();
            _txtBannerBonoRol = CrearTexto(banner.transform, "TxtBanner", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtBannerBonoRol.GetComponent<RectTransform>(), 14f, 4f, 14f, 4f);

            // Scroll de empleados contratados en este rol
            GameObject scroll = new GameObject("ScrollContratados", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            scroll.transform.SetParent(_vistaContratados.transform, false);
            LayoutElement scLe = scroll.GetComponent<LayoutElement>();
            scLe.minHeight = 220f; scLe.preferredHeight = -1f; scLe.flexibleHeight = 1f;
            _bgScrollContratados = scroll.GetComponent<Image>();

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scroll.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>(), 10f, 10f, 10f, 10f);

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            _contenedorContratados = content.GetComponent<RectTransform>();
            _contenedorContratados.anchorMin = new Vector2(0f, 1f);
            _contenedorContratados.anchorMax = new Vector2(1f, 1f);
            _contenedorContratados.pivot = new Vector2(0.5f, 1f);
            _contenedorContratados.anchoredPosition = Vector2.zero;
            _contenedorContratados.sizeDelta = Vector2.zero;

            VerticalLayoutGroup listV = content.GetComponent<VerticalLayoutGroup>();
            listV.spacing = 8f;
            listV.childControlWidth = true;
            listV.childControlHeight = true;
            listV.childForceExpandWidth = true;
            listV.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scroll.GetComponent<ScrollRect>();
            sr.viewport = viewport.GetComponent<RectTransform>();
            sr.content = _contenedorContratados;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 28f;

            _txtSinContratados = CrearTexto(viewport.transform, "SinContratados", "No tienes empleados contratados en este rol todavía.", 14f, FontStyles.Italic, TextAlignmentOptions.Center);
            EstirarRect(_txtSinContratados.GetComponent<RectTransform>());
        }

        private TarjetaOjeadorUI CrearTarjetaOjeador(Transform parent, int nivel, string titulo, string rango, string desc)
        {
            var ui = new TarjetaOjeadorUI { nivel = nivel };
            GameObject card = new GameObject($"Ojeador_Nv{nivel}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            card.GetComponent<LayoutElement>().flexibleWidth = 1f;
            ui.fondo = card.GetComponent<Image>();

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform rt = strip.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, 5f);
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 20f, 22f, 20f, 18f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 12f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandHeight = false;

            ui.txtNivel = CrearTexto(inner.transform, "Nv", $"OJEADOR NIVEL {nivel}", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtNivel.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            ui.txtTitulo = CrearTexto(inner.transform, "Tit", titulo, 21f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            ui.txtRango = CrearTexto(inner.transform, "Rango", rango, 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtRango.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            ui.txtDesc = CrearTexto(inner.transform, "Desc", desc, 12.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            ui.txtDesc.textWrappingMode = TextWrappingModes.Normal;
            ui.txtDesc.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            int cap = nivel;
            CrearBotonFlexible(inner.transform, "BtnSel", $"SELECCIONAR NIVEL {nivel}  →", 42f, () => OnSeleccionarOjeador(cap),
                out ui.boton, out ui.bgBoton, out ui.txtBoton);

            return ui;
        }

        private TarjetaRolUI CrearTarjetaRol(Transform parent, RolEmpleado rol, string habs, string beneficio)
        {
            var ui = new TarjetaRolUI { rol = rol };
            GameObject card = new GameObject($"Rol_{rol}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            card.GetComponent<LayoutElement>().flexibleWidth = 1f;
            ui.fondo = card.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaIzq", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform rt = strip.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(5f, 0f);
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 18f, 14f, 16f, 14f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 6f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandHeight = false;

            GameObject top = CrearFilaHorizontal(inner.transform, "Top", 26f, 8f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", PlantasOficinas.ObtenerNombreRol(rol), 18f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            ui.txtPlazas = CrearTexto(top.transform, "Plazas", "0 / 0 plazas", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtPlazas.gameObject.AddComponent<LayoutElement>().preferredWidth = 175f;

            ui.txtHabilidades = CrearTexto(inner.transform, "Habs", $"Habilidades: {habs}", 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtHabilidades.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            ui.txtBeneficio = CrearTexto(inner.transform, "Ben", beneficio, 12f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            ui.txtBeneficio.textWrappingMode = TextWrappingModes.Normal;
            ui.txtBeneficio.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            RolEmpleado cap = rol;
            CrearBotonFlexible(inner.transform, "BtnRol", $"BUSCAR {PlantasOficinas.ObtenerNombreRolPlural(rol).ToUpperInvariant()}  →", 36f,
                () => OnSeleccionarRolBusqueda(cap), out ui.boton, out ui.bgBoton, out ui.txtBoton);

            return ui;
        }

        private TarjetaCandidatoUI CrearTarjetaCandidato(Transform parent, int idx)
        {
            var ui = new TarjetaCandidatoUI();
            GameObject card = new GameObject($"Candidato_{idx}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            card.GetComponent<LayoutElement>().flexibleWidth = 1f;
            ui.root = card;
            ui.fondo = card.GetComponent<Image>();

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform rt = strip.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, 4f);
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 18f, 18f, 18f, 16f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 10f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandHeight = false;

            ui.txtNombre = CrearTexto(inner.transform, "Nom", "Candidato", 18f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtNombre.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

            ui.txtRol = CrearTexto(inner.transform, "Rol", "Rol", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtRol.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            ui.txtHab1 = CrearTexto(inner.transform, "Hab1", "Habilidad 1: 60 / 100", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtHab1.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            CrearBarraProgreso(inner.transform, "Bar1", out ui.bar1Track, out ui.bar1Fill, out ui.bar1FillRt);

            ui.txtHab2 = CrearTexto(inner.transform, "Hab2", "Habilidad 2: 60 / 100", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtHab2.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            CrearBarraProgreso(inner.transform, "Bar2", out ui.bar2Track, out ui.bar2Fill, out ui.bar2FillRt);

            GameObject sp = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(inner.transform, false);
            sp.GetComponent<LayoutElement>().flexibleHeight = 1f;

            ui.txtSueldo = CrearTexto(inner.transform, "Sueldo", "Sueldo: $10,000 USD / mes (Día 4)", 13.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtSueldo.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            int cap = idx;
            CrearBotonFlexible(inner.transform, "BtnContratar", "CONTRATAR", 40f, () => OnContratarCandidato(cap),
                out ui.btnContratar, out ui.bgBtnContratar, out ui.txtBtnContratar);

            return ui;
        }

        private static void CrearBarraProgreso(Transform parent, string nombre, out Image trackImg, out Image fillImg, out RectTransform fillRt)
        {
            GameObject track = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            track.transform.SetParent(parent, false);
            track.GetComponent<LayoutElement>().preferredHeight = 12f;
            trackImg = track.GetComponent<Image>();

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(track.transform, false);
            fillRt = fill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(0.5f, 1f);
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            fillImg = fill.GetComponent<Image>();
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            int totalEmp = logicaEmpleados.TotalContratados;
            int capTotal = plantasOficinas.CapacidadTotalEstudio;
            long nominaMes = logicaEmpleados.CalcularNominaMensualTotalUSD();

            _txtPresupuestoNomina.text = $"Contratados: {totalEmp}/{capTotal}  •  Nómina mensual: ${nominaMes:N0} USD (Cobro día {Empleados.DiaPagoNominaMensual})";
            _txtTabContratados.text = $"2. PERSONAL CONTRATADO ({totalEmp})";

            _vistaOjeadores.SetActive(_pestanaActual == PestanaPrincipal.Ojeadores);
            _vistaContratados.SetActive(_pestanaActual == PestanaPrincipal.Contratados);

            if (_pestanaActual == PestanaPrincipal.Ojeadores)
            {
                RefrescarVistaOjeadores();
            }
            else
            {
                RefrescarVistaContratados();
            }

            _txtFeedback.text = _mensajeFeedback;
            AplicarTemaVisual();
        }

        private void RefrescarVistaOjeadores()
        {
            bool tieneOficina = plantasOficinas.TieneAlgunaOficinaDesbloqueada;
            _panelOjeadoresBloqueados.SetActive(!tieneOficina);
            _panelPasoOjeadores.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.ElegirOjeador);
            _panelPasoRoles.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.ElegirRol);
            _panelPasoCandidatos.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.VerCandidatos);

            if (!tieneOficina) return;

            if (_pasoOjeadorActual == PasoOjeador.ElegirRol)
            {
                _txtPaso2Titulo.text = $"Ojeador Nivel {_nivelOjeadorSeleccionado} — Selecciona el rol a reclutar";
                for (int i = 0; i < 5; i++)
                {
                    TarjetaRolUI tr = _tarjetasRoles[i];
                    int cap = plantasOficinas.ObtenerCapacidadParaRol(tr.rol);
                    int act = logicaEmpleados.ContarEmpleadosPorRol(tr.rol);
                    bool desb = cap > 0;
                    bool hayEspacio = desb && act < cap;

                    tr.txtPlazas.text = desb ? $"{act} / {cap} escritorios" : "OFICINA BLOQUEADA";
                    tr.boton.interactable = desb;
                    if (!desb) tr.txtBoton.text = $"BLOQUEADO (COMPRAR EN PLANTAS)";
                    else if (!hayEspacio) tr.txtBoton.text = $"OFICINA LLENA ({act}/{cap}) — VER CANDIDATOS";
                    else tr.txtBoton.text = $"BUSCAR {PlantasOficinas.ObtenerNombreRolPlural(tr.rol).ToUpperInvariant()}  →";
                }
            }
            else if (_pasoOjeadorActual == PasoOjeador.VerCandidatos)
            {
                int cap = plantasOficinas.ObtenerCapacidadParaRol(_rolBuscadoActual);
                int act = logicaEmpleados.ContarEmpleadosPorRol(_rolBuscadoActual);
                bool hayEspacio = act < cap;
                _txtPaso3Titulo.text = $"Ojeador Nv. {_nivelOjeadorSeleccionado} • {PlantasOficinas.ObtenerNombreRolPlural(_rolBuscadoActual)} (Plazas: {act}/{cap})";

                IReadOnlyList<Trabajadores> cands = logicaEmpleados.CandidatosDisponibles;
                for (int i = 0; i < 3; i++)
                {
                    TarjetaCandidatoUI tc = _tarjetasCandidatos[i];
                    bool existe = i < cands.Count && cands[i] != null;
                    tc.root.SetActive(existe);
                    if (!existe) continue;

                    Trabajadores c = cands[i];
                    tc.txtNombre.text = c.nombreCompleto;
                    tc.txtRol.text = $"{c.NombreRol} • Oficina de {PlantasOficinas.ObtenerNombreOficina(c.OficinaAsignada)}";
                    tc.txtHab1.text = $"{c.NombreHabilidad1}: {c.ValorHabilidad1} / 100";
                    tc.bar1FillRt.anchorMax = new Vector2(Mathf.Clamp01(c.ValorHabilidad1 / 100f), 1f);
                    tc.txtHab2.text = $"{c.NombreHabilidad2}: {c.ValorHabilidad2} / 100";
                    tc.bar2FillRt.anchorMax = new Vector2(Mathf.Clamp01(c.ValorHabilidad2 / 100f), 1f);
                    tc.txtSueldo.text = $"Sueldo: ${c.sueldoMensual:N0} USD / mes (Día {Empleados.DiaPagoNominaMensual})";

                    tc.btnContratar.interactable = hayEspacio;
                    tc.txtBtnContratar.text = hayEspacio ? "CONTRATAR" : $"OFICINA LLENA ({act}/{cap})";
                }
            }
        }

        private void RefrescarVistaContratados()
        {
            for (int i = 0; i < 5; i++)
            {
                RolEmpleado rol = (RolEmpleado)i;
                int act = logicaEmpleados.ContarEmpleadosPorRol(rol);
                int cap = plantasOficinas.ObtenerCapacidadParaRol(rol);
                _txtsRolContratados[i].text = $"{PlantasOficinas.ObtenerNombreRolPlural(rol)} ({act}/{cap})";
            }

            List<Trabajadores> lista = logicaEmpleados.ObtenerEmpleadosPorRol(_rolTabContratados);
            long nominaRol = logicaEmpleados.CalcularNominaMensualPorRolUSD(_rolTabContratados);
            string bono = _rolTabContratados switch
            {
                RolEmpleado.Programador => $"+{logicaEmpleados.ObtenerBonoTecnologiaProgramadores01() * 100f:0}% puntos Tecnología • Velocidad equipo -{logicaEmpleados.ObtenerReduccionSemanasPorVelocidadPorcentaje():0.#}% semanas",
                RolEmpleado.TesterQA => $"-{logicaEmpleados.ObtenerReduccionBugsTesters01() * 100f:0}% bugs en desarrollo • Nivel QA {logicaEmpleados.ObtenerNivelQATesters()}/5",
                RolEmpleado.Disenador => $"+{logicaEmpleados.ObtenerBonoDisenoDisenadores01() * 100f:0}% puntos Diseño • Ritmo acumulación x{logicaEmpleados.ObtenerFactorVelocidadAcumulacionPuntos():0.00}",
                RolEmpleado.IngenieroSeguridad => $"-{logicaEmpleados.ObtenerFactorDefensaCiberseguridad01() * 72f:0}% riesgo hackeo • -{logicaEmpleados.ObtenerFactorRespuestaCiberseguridad01() * 72f:0}% robo y mayor bloqueo de filtraciones",
                RolEmpleado.Investigador => $"+{logicaEmpleados.ObtenerBonoVelocidadInvestigadores():0.00}x velocidad I+D • -{logicaEmpleados.ObtenerReduccionCostoInvestigacion01() * 100f:0}% costo USD de investigaciones",
                _ => ""
            };
            _txtBannerBonoRol.text = $"Nómina del rol: ${nominaRol:N0} USD/mes   •   {bono}";

            // Reconstruir filas
            for (int i = _contenedorContratados.childCount - 1; i >= 0; i--)
            {
                Destroy(_contenedorContratados.GetChild(i).gameObject);
            }
            _tarjetasContratados.Clear();

            _txtSinContratados.gameObject.SetActive(lista.Count == 0);
            for (int i = 0; i < lista.Count; i++)
            {
                Trabajadores emp = lista[i];
                _tarjetasContratados.Add(CrearFilaContratado(_contenedorContratados, emp));
            }
        }

        private TarjetaContratadoUI CrearFilaContratado(Transform parent, Trabajadores emp)
        {
            var ui = new TarjetaContratadoUI();
            GameObject row = new GameObject($"Emp_{emp.nombreCompleto}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 58f;
            ui.root = row;
            ui.fondo = row.GetComponent<Image>();

            HorizontalLayoutGroup hl = row.GetComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(14, 14, 8, 8);
            hl.spacing = 14f;
            hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(row.transform, false);
            strip.GetComponent<LayoutElement>().preferredWidth = 5f;
            ui.franja = strip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            ui.txtNombre = CrearTexto(row.transform, "Nom", emp.nombreCompleto, 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtNombre.gameObject.AddComponent<LayoutElement>().preferredWidth = 240f;

            ui.txtStats = CrearTexto(row.transform, "Stats", $"{emp.NombreHabilidad1}: {emp.ValorHabilidad1}   •   {emp.NombreHabilidad2}: {emp.ValorHabilidad2}   •   Ojeador Nv.{emp.nivelOjeador}", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtStats.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            ui.txtSueldo = CrearTexto(row.transform, "Sueldo", $"${emp.sueldoMensual:N0} / mes", 13.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtSueldo.gameObject.AddComponent<LayoutElement>().preferredWidth = 140f;

            Trabajadores capEmp = emp;
            CrearBoton(row.transform, "BtnDespedir", "DESPEDIR", 115f, 36f, () =>
            {
                logicaEmpleados.DespedirEmpleado(capEmp);
                _mensajeFeedback = $"{capEmp.nombreCompleto} fue despedido. Escritorio liberado.";
                _feedbackEsError = false;
                RefrescarTodo();
            }, out ui.btnDespedir, out ui.bgBtnDespedir, out ui.txtBtnDespedir);

            return ui;
        }

        private void AplicarTemaVisual()
        {
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color fondoOpaco = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surfOpaca = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color cardOpaca = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;

            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondoOpaco);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surfOpaca);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(cardOpaca);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acento);
            Color txtMuted = t.textOnSecondary30Muted;

            _fondoPantalla.color = fondoOpaco;
            _franjaTop.color = acento;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtPresupuestoNomina.color = p.moneyGoldAccentColor;

            _bgBtnIrAPlantasTop.color = acento; _txtBtnIrAPlantasTop.color = txtAcento;
            _bgBtnCerrar.color = cardOpaca; _txtBtnCerrar.color = txtCard;

            bool esOj = _pestanaActual == PestanaPrincipal.Ojeadores;
            _bgTabOjeadores.color = esOj ? acento : surfOpaca; _txtTabOjeadores.color = esOj ? txtAcento : txtSurf;
            _bgTabContratados.color = !esOj ? acento : surfOpaca; _txtTabContratados.color = !esOj ? txtAcento : txtSurf;

            // Bloqueado
            _bgCardBloqueado.color = surfOpaca;
            _txtBloqTitulo.color = PotenciaGraficaHardware.ColorRojo;
            _txtBloqDesc.color = txtSurf;
            _bgBtnBloqIrPlantas.color = acento;
            _txtBtnBloqIrPlantas.color = txtAcento;

            // Paso 1: Ojeadores
            _txtPaso1Sub.color = txtMuted;
            for (int i = 0; i < 3; i++)
            {
                TarjetaOjeadorUI o = _tarjetasOjeadores[i];
                o.fondo.color = surfOpaca;
                o.franja.color = acento;
                o.txtNivel.color = acento;
                o.txtTitulo.color = txtSurf;
                o.txtRango.color = p.moneyGoldAccentColor;
                o.txtDesc.color = txtMuted;
                o.bgBoton.color = acento;
                o.txtBoton.color = txtAcento;
            }

            // Paso 2: Roles
            _bgBtnPaso2Volver.color = cardOpaca; _txtBtnPaso2Volver.color = txtCard;
            _txtPaso2Titulo.color = txtFondo;
            for (int i = 0; i < 5; i++)
            {
                TarjetaRolUI r = _tarjetasRoles[i];
                bool desb = plantasOficinas.EstaDesbloqueadaOficinaParaRol(r.rol);
                r.fondo.color = surfOpaca;
                r.franja.color = desb ? PotenciaGraficaHardware.ColorVerde : PotenciaGraficaHardware.ColorRojo;
                r.txtTitulo.color = txtSurf;
                r.txtHabilidades.color = acento;
                r.txtPlazas.color = desb ? PotenciaGraficaHardware.ColorVerde : PotenciaGraficaHardware.ColorRojo;
                r.txtBeneficio.color = txtMuted;
                r.bgBoton.color = desb ? acento : cardOpaca;
                r.txtBoton.color = MenuThemeController.ObtenerTextoContrastado(r.bgBoton.color);
            }

            // Paso 3: Candidatos
            _bgBtnPaso3CambiarRol.color = cardOpaca; _txtBtnPaso3CambiarRol.color = txtCard;
            _bgBtnPaso3Refrescar.color = cardOpaca; _txtBtnPaso3Refrescar.color = txtCard;
            _txtPaso3Titulo.color = txtFondo;
            for (int i = 0; i < 3; i++)
            {
                TarjetaCandidatoUI c = _tarjetasCandidatos[i];
                c.fondo.color = surfOpaca;
                c.franja.color = acento;
                c.txtNombre.color = txtSurf;
                c.txtRol.color = acento;
                c.txtHab1.color = txtSurf;
                c.bar1Track.color = cardOpaca;
                c.bar1Fill.color = acento;
                c.txtHab2.color = txtSurf;
                c.bar2Track.color = cardOpaca;
                c.bar2Fill.color = PotenciaGraficaHardware.ColorVerde;
                c.txtSueldo.color = p.moneyGoldAccentColor;
                c.bgBtnContratar.color = c.btnContratar.interactable ? PotenciaGraficaHardware.ColorVerde : cardOpaca;
                c.txtBtnContratar.color = MenuThemeController.ObtenerTextoContrastado(c.bgBtnContratar.color);
            }

            // Contratados
            for (int i = 0; i < 5; i++)
            {
                bool act = (RolEmpleado)i == _rolTabContratados;
                _bgsRolContratados[i].color = act ? acento : surfOpaca;
                _txtsRolContratados[i].color = act ? txtAcento : txtSurf;
            }
            _bgBannerBonoRol.color = surfOpaca;
            _txtBannerBonoRol.color = p.moneyGoldAccentColor;
            _bgScrollContratados.color = surfOpaca;
            _txtSinContratados.color = txtMuted;

            for (int i = 0; i < _tarjetasContratados.Count; i++)
            {
                TarjetaContratadoUI f = _tarjetasContratados[i];
                f.fondo.color = cardOpaca;
                f.franja.color = acento;
                f.txtNombre.color = txtCard;
                f.txtStats.color = txtMuted;
                f.txtSueldo.color = p.moneyGoldAccentColor;
                f.bgBtnDespedir.color = PotenciaGraficaHardware.ColorRojo;
                f.txtBtnDespedir.color = MenuThemeController.ObtenerTextoContrastado(PotenciaGraficaHardware.ColorRojo);
            }

            _txtFeedback.color = _feedbackEsError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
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
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 2f, 8f, 2f);
        }
    }
}
