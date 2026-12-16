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
    /// Interfaz rediseñada de Gestión de Personal, Ojeadores, Moral/Crunch y Entrenamiento:
    /// - Proporción 20% Lateral Izquierdo (3 botones flotantes: Ojeadores, Personal Contratado, Entrenamiento)
    ///   y 80% Espacio Derecho dedicado a mostrar cada módulo con tarjetas compactas y centradas.
    /// - Ojeadores: 3 tarjetas compactas centradas -> 5 roles compactos centrados (con Volver a Ojeadores) -> 3 candidatos centrados.
    /// - Personal Contratado: Barra de Moral/Cansancio, toggle Modo Crunch (+35% vel., +40% bugs, desgaste diario),
    ///   bonos/descansos individuales y de equipo para evitar renuncias, y sub-filtros por rol.
    /// - Entrenamiento y Ascensos: 3 cursos de capacitación (Práctico, Intensivo, Masterclass) para subir habilidades
    ///   y ascender empleados automáticamente de Junior -> Senior -> Leyenda.
    /// </summary>
    public class InterfazEmpleados : MonoBehaviour
    {
        private enum PestanaPrincipal
        {
            Ojeadores = 0,
            Contratados = 1,
            Entrenamiento = 2
        }

        private enum PasoOjeador
        {
            ElegirOjeador = 0,
            ElegirRol = 1,
            VerCandidatos = 2
        }

        private class BotonLateralUI
        {
            public PestanaPrincipal pestana;
            public Button boton;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI texto;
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
            public Trabajadores emp;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtRango;
            public TextMeshProUGUI txtStats;
            public TextMeshProUGUI txtMoral;
            public Image barMoralTrack;
            public Image barMoralFill;
            public RectTransform barMoralFillRt;
            public TextMeshProUGUI txtCansancio;
            public Image barCansTrack;
            public Image barCansFill;
            public RectTransform barCansFillRt;
            public Button btnBono;
            public Image bgBtnBono;
            public TextMeshProUGUI txtBtnBono;
            public Button btnDescanso;
            public Image bgBtnDescanso;
            public TextMeshProUGUI txtBtnDescanso;
            public Button btnDespedir;
            public Image bgBtnDespedir;
            public TextMeshProUGUI txtBtnDespedir;
        }

        private class TarjetaCursoUI
        {
            public NivelCursoEntrenamiento curso;
            public Button boton;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtCosto;
            public TextMeshProUGUI txtDetalle;
        }

        private class TarjetaEntrenarEmpUI
        {
            public Trabajadores emp;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNombre;
            public TextMeshProUGUI txtRango;
            public TextMeshProUGUI txtStats;
            public TextMeshProUGUI txtEstado;
            public Button btnEntrenar;
            public Image bgBtnEntrenar;
            public TextMeshProUGUI txtBtnEntrenar;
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
        private Image _divisorHeader;

        // Header
        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtPresupuestoNomina;
        private Button _btnIrAPlantasTop;
        private Image _bgBtnIrAPlantasTop;
        private TextMeshProUGUI _txtBtnIrAPlantasTop;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // Lateral izquierdo (20%): 3 botones flotantes + monitor compacto de moral/crunch
        private Image _bgSidebarIzq;
        private readonly BotonLateralUI[] _botonesLaterales = new BotonLateralUI[3];
        private Image _bgResumenLateral;
        private TextMeshProUGUI _txtResumenLateralTit;
        private TextMeshProUGUI _txtResumenLateralDatos;

        // Contenedor derecho (80%)
        private Image _bgContenedorDer;

        // Vista 1: Ojeadores (compactos centrados)
        private GameObject _vistaOjeadores;
        private GameObject _panelOjeadoresBloqueados;
        private Image _bgCardBloqueado;
        private TextMeshProUGUI _txtBloqTitulo;
        private TextMeshProUGUI _txtBloqDesc;
        private Button _btnBloqIrPlantas;
        private Image _bgBtnBloqIrPlantas;
        private TextMeshProUGUI _txtBtnBloqIrPlantas;

        private GameObject _panelPasoOjeadores;
        private TextMeshProUGUI _txtPaso1Sub;
        private readonly TarjetaOjeadorUI[] _tarjetasOjeadores = new TarjetaOjeadorUI[3];

        private GameObject _panelPasoRoles;
        private TextMeshProUGUI _txtPaso2Titulo;
        private Button _btnPaso2Volver;
        private Image _bgBtnPaso2Volver;
        private TextMeshProUGUI _txtBtnPaso2Volver;
        private readonly TarjetaRolUI[] _tarjetasRoles = new TarjetaRolUI[5];

        private GameObject _panelPasoCandidatos;
        private TextMeshProUGUI _txtPaso3Titulo;
        private Button _btnPaso3CambiarRol;
        private Image _bgBtnPaso3CambiarRol;
        private TextMeshProUGUI _txtBtnPaso3CambiarRol;
        private Button _btnPaso3Refrescar;
        private Image _bgBtnPaso3Refrescar;
        private TextMeshProUGUI _txtBtnPaso3Refrescar;
        private readonly TarjetaCandidatoUI[] _tarjetasCandidatos = new TarjetaCandidatoUI[3];

        // Vista 2: Personal Contratado + Moral / Crunch
        private GameObject _vistaContratados;
        private Image _bgBarraCrunch;
        private TextMeshProUGUI _txtEstadoCrunch;
        private Button _btnToggleCrunch;
        private Image _bgBtnToggleCrunch;
        private TextMeshProUGUI _txtBtnToggleCrunch;
        private Button _btnDescansoEquipo;
        private Image _bgBtnDescansoEquipo;
        private TextMeshProUGUI _txtBtnDescansoEquipo;

        private readonly Button[] _btnsRolContratados = new Button[5];
        private readonly Image[] _bgsRolContratados = new Image[5];
        private readonly TextMeshProUGUI[] _txtsRolContratados = new TextMeshProUGUI[5];
        private Image _bgBannerBonoRol;
        private TextMeshProUGUI _txtBannerBonoRol;
        private Image _bgScrollContratados;
        private RectTransform _contenedorContratados;
        private TextMeshProUGUI _txtSinContratados;
        private readonly List<TarjetaContratadoUI> _tarjetasContratados = new List<TarjetaContratadoUI>();

        // Vista 3: Entrenamiento y Ascensos (Junior -> Senior -> Leyenda)
        private GameObject _vistaEntrenamiento;
        private Image _bgBannerRangos;
        private TextMeshProUGUI _txtBannerRangos;
        private readonly TarjetaCursoUI[] _tarjetasCursos = new TarjetaCursoUI[3];
        private Image _bgScrollEntrenar;
        private RectTransform _contenedorEntrenar;
        private TextMeshProUGUI _txtSinPersonalEntrenar;
        private readonly List<TarjetaEntrenarEmpUI> _tarjetasEntrenar = new List<TarjetaEntrenarEmpUI>();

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
        private NivelCursoEntrenamiento _cursoSeleccionado = NivelCursoEntrenamiento.CursoRapido;
        private string _mensajeFeedback = "";
        private bool _feedbackEsError = false;

        public bool EstaAbierto => _estaAbierto;

        private void Awake() => ResolverReferencias();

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

        // =====================================================================
        // ACCIONES DE USUARIO
        // =====================================================================

        private void OnClickAbrirPlantas()
        {
            CerrarInterfazEmpleados();
            if (gameHudController != null) gameHudController.OnFloorsActionButtonClicked();
        }

        private void CambiarPestana(PestanaPrincipal pestana)
        {
            _pestanaActual = pestana;
            if (pestana == PestanaPrincipal.Ojeadores) _pasoOjeadorActual = PasoOjeador.ElegirOjeador;
            _mensajeFeedback = "";
            _feedbackEsError = false;
            RefrescarTodo();
        }

        private void OnSeleccionarOjeador(int nivel)
        {
            _nivelOjeadorSeleccionado = Mathf.Clamp(nivel, 1, 3);
            _pasoOjeadorActual = PasoOjeador.ElegirRol;
            _mensajeFeedback = "";
            RefrescarTodo();
        }

        private void OnSeleccionarRolParaReclutar(RolEmpleado rol)
        {
            ResolverReferencias();
            TipoOficinaPlanta ofi = PlantasOficinas.ObtenerOficinaPorRol(rol);
            int cap = plantasOficinas.ObtenerCapacidadOficina(ofi);
            int ocup = logicaEmpleados.ContarEmpleadosPorRol(rol);
            if (cap <= 0)
            {
                _mensajeFeedback = $"Primero desbloquea la oficina de {PlantasOficinas.ObtenerNombreOficina(ofi)} en Plantas.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }
            if (ocup >= cap)
            {
                _mensajeFeedback = $"Oficina de {PlantasOficinas.ObtenerNombreOficina(ofi)} llena ({ocup}/{cap}). Mejora el nivel en Plantas.";
                _feedbackEsError = true;
                RefrescarTodo();
                return;
            }

            _rolBuscadoActual = rol;
            logicaEmpleados.GenerarCandidatos(_nivelOjeadorSeleccionado, rol);
            _pasoOjeadorActual = PasoOjeador.VerCandidatos;
            _mensajeFeedback = "";
            _feedbackEsError = false;
            RefrescarTodo();
        }

        private void OnContratarCandidato(int idx)
        {
            ResolverReferencias();
            if (idx < 0 || idx >= logicaEmpleados.CandidatosDisponibles.Count) return;
            Trabajadores cand = logicaEmpleados.CandidatosDisponibles[idx];
            if (logicaEmpleados.ContratarCandidato(idx, out string error))
            {
                _mensajeFeedback = $"¡{cand.nombreCompleto} contratado como {cand.NombreRol} (${cand.sueldoMensual:N0}/mes)!";
                _feedbackEsError = false;
            }
            else
            {
                _mensajeFeedback = error;
                _feedbackEsError = true;
            }
            RefrescarTodo();
        }

        private void OnToggleModoCrunch()
        {
            ResolverReferencias();
            bool nuevo = !logicaEmpleados.ModoCrunchActivo;
            logicaEmpleados.EstablecerModoCrunch(nuevo);
            _mensajeFeedback = nuevo
                ? "⚠ MODO CRUNCH ACTIVADO: +35% velocidad en barras, pero +40% bugs y fuerte desgaste de moral/cansancio."
                : "Modo Crunch desactivado. El equipo vuelve a su ritmo sostenible normal.";
            _feedbackEsError = nuevo;
            RefrescarTodo();
        }

        private void OnClickDescansoTodoEquipo()
        {
            ResolverReferencias();
            bool ok = logicaEmpleados.DarBonoYDescansoATodoElEquipo(out string msg);
            _mensajeFeedback = msg;
            _feedbackEsError = !ok;
            RefrescarTodo();
        }

        private void OnClickBonoIndividual(Trabajadores emp)
        {
            ResolverReferencias();
            bool ok = logicaEmpleados.DarBonoEmpleado(emp, out string msg);
            _mensajeFeedback = msg;
            _feedbackEsError = !ok;
            RefrescarTodo();
        }

        private void OnClickDescansoIndividual(Trabajadores emp)
        {
            ResolverReferencias();
            bool ok = logicaEmpleados.DarDescansoEmpleado(emp, out string msg);
            _mensajeFeedback = msg;
            _feedbackEsError = !ok;
            RefrescarTodo();
        }

        private void OnClickDespedir(Trabajadores emp)
        {
            ResolverReferencias();
            if (logicaEmpleados.DespedirEmpleado(emp))
            {
                _mensajeFeedback = $"{emp.nombreCompleto} fue despedido del estudio.";
                _feedbackEsError = false;
                RefrescarTodo();
            }
        }

        private void OnClickEntrenarEmpleado(Trabajadores emp)
        {
            ResolverReferencias();
            bool ok = logicaEmpleados.EntrenarEmpleado(emp, _cursoSeleccionado, out string msg);
            _mensajeFeedback = msg;
            _feedbackEsError = !ok;
            RefrescarTodo();
        }

        // =====================================================================
        // CONSTRUCCIÓN UI (20% LATERAL IZQUIERDO / 80% CONTENIDO DERECHO)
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
            sRt.anchorMin = new Vector2(0f, 1f); sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f); sRt.sizeDelta = new Vector2(0f, 4f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject cont = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cont.transform.SetParent(_root.transform, false);
            EstirarRect(cont.GetComponent<RectTransform>(), 24f, 18f, 24f, 16f);
            VerticalLayoutGroup vlg = cont.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            // 1. HEADER
            GameObject header = CrearFilaH(cont.transform, "Header", 50f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            hIzq.transform.SetParent(header.transform, false);
            hIzq.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup hv = hIzq.GetComponent<VerticalLayoutGroup>();
            hv.spacing = 2f; hv.childControlWidth = true; hv.childControlHeight = true; hv.childForceExpandHeight = false;

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "RECURSOS HUMANOS • RECLUTAMIENTO, MORAL, CRUNCH Y CAPACITACIÓN", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtMigas.gameObject, 15f);
            _txtTitulo = CrearTexto(hIzq.transform, "Tit", "Personal y Contratación", 21f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitulo.gameObject, 28f);

            _txtPresupuestoNomina = CrearTexto(header.transform, "Nomina", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            _txtPresupuestoNomina.enableAutoSizing = true; _txtPresupuestoNomina.fontSizeMin = 9.5f; _txtPresupuestoNomina.fontSizeMax = 12f;
            LayoutElement nomLe = _txtPresupuestoNomina.gameObject.AddComponent<LayoutElement>();
            nomLe.preferredWidth = 390f; nomLe.minHeight = 32f; nomLe.preferredHeight = 32f;

            CrearBoton(header.transform, "BtnPlantas", "PLANTAS / OFICINAS", 160f, 36f, OnClickAbrirPlantas,
                out _btnIrAPlantasTop, out _bgBtnIrAPlantasTop, out _txtBtnIrAPlantasTop);
            CrearBoton(header.transform, "BtnCerrar", "VOLVER (ESC)", 125f, 36f, CerrarInterfazEmpleados,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            GameObject div = new GameObject("Divisor", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(cont.transform, false);
            FijarAlto(div, 1.5f);
            _divisorHeader = div.GetComponent<Image>();
            _divisorHeader.raycastTarget = false;

            // 2. ÁREA CENTRAL DIVIDIDA: 20% LATERAL IZQUIERDO | 80% CONTENIDO DERECHO
            GameObject split = new GameObject("AreaDividida_20_80", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            split.transform.SetParent(cont.transform, false);
            LayoutElement spLe = split.GetComponent<LayoutElement>();
            spLe.minHeight = 300f; spLe.preferredHeight = 0f; spLe.flexibleHeight = 1f;
            HorizontalLayoutGroup spHlg = split.GetComponent<HorizontalLayoutGroup>();
            spHlg.spacing = 14f;
            spHlg.childControlWidth = true; spHlg.childControlHeight = true;
            spHlg.childForceExpandWidth = true; spHlg.childForceExpandHeight = true;

            ConstruirSidebarIzquierdo20(split.transform);
            ConstruirContenedorDerecho80(split.transform);

            // 3. FEEDBACK FOOTER
            _txtFeedback = CrearTexto(cont.transform, "Feedback", "", 12f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtFeedback.gameObject, 22f);

            _root.SetActive(false);
        }

        private void ConstruirSidebarIzquierdo20(Transform parent)
        {
            GameObject side = new GameObject("LateralIzquierdo_20", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            side.transform.SetParent(parent, false);
            LayoutElement le = side.GetComponent<LayoutElement>();
            le.minWidth = 220f; le.preferredWidth = 0f; le.flexibleWidth = 0.20f;
            _bgSidebarIzq = side.GetComponent<Image>();

            VerticalLayoutGroup vlg = side.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 12, 14, 14);
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            (PestanaPrincipal pestana, string titulo)[] defs =
            {
                (PestanaPrincipal.Ojeadores,     "OJEADORES\n<size=10>Contratar personal</size>"),
                (PestanaPrincipal.Contratados,   "PERSONAL (0)\n<size=10>Moral, Crunch y equipo</size>"),
                (PestanaPrincipal.Entrenamiento, "ENTRENAMIENTO\n<size=10>Cursos y Ascensos</size>")
            };

            for (int i = 0; i < 3; i++)
            {
                PestanaPrincipal capP = defs[i].pestana;
                GameObject btnObj = new GameObject($"BtnLat_{capP}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                btnObj.transform.SetParent(side.transform, false);
                FijarAlto(btnObj, 62f);

                Image bg = btnObj.GetComponent<Image>();
                Button btn = btnObj.GetComponent<Button>();
                btn.transition = Selectable.Transition.None;
                btn.onClick.AddListener(() => CambiarPestana(capP));

                GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
                fr.transform.SetParent(btnObj.transform, false);
                RectTransform frRt = fr.GetComponent<RectTransform>();
                frRt.anchorMin = new Vector2(0f, 0f); frRt.anchorMax = new Vector2(0f, 1f);
                frRt.pivot = new Vector2(0f, 0.5f); frRt.sizeDelta = new Vector2(4f, 0f);
                Image frImg = fr.GetComponent<Image>(); frImg.raycastTarget = false;

                TextMeshProUGUI lbl = CrearTexto(btnObj.transform, "Lbl", defs[i].titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                lbl.textWrappingMode = TextWrappingModes.Normal;
                EstirarRect(lbl.rectTransform, 14f, 6f, 8f, 6f);

                _botonesLaterales[i] = new BotonLateralUI
                {
                    pestana = capP,
                    boton = btn,
                    fondo = bg,
                    franja = frImg,
                    texto = lbl
                };
            }

            // Espaciador flexible para empujar el monitor de moral/crunch al pie del lateral
            GameObject spacer = new GameObject("SpacerLat", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(side.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            // Monitor compacto de estado del equipo en el lateral
            GameObject cardRes = new GameObject("MonitorEquipoLat", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cardRes.transform.SetParent(side.transform, false);
            FijarAlto(cardRes, 114f);
            _bgResumenLateral = cardRes.GetComponent<Image>();
            VerticalLayoutGroup rVlg = cardRes.GetComponent<VerticalLayoutGroup>();
            rVlg.padding = new RectOffset(10, 10, 8, 8); rVlg.spacing = 4f;
            rVlg.childControlWidth = true; rVlg.childControlHeight = true; rVlg.childForceExpandHeight = false;

            _txtResumenLateralTit = CrearTexto(cardRes.transform, "Tit", "ESTADO DEL EQUIPO", 10f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtResumenLateralTit.gameObject, 15f);
            _txtResumenLateralDatos = CrearTexto(cardRes.transform, "Dat", "", 10.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtResumenLateralDatos.textWrappingMode = TextWrappingModes.Normal;
            _txtResumenLateralDatos.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;
        }

        private void ConstruirContenedorDerecho80(Transform parent)
        {
            GameObject der = new GameObject("PanelDerecho_80", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            der.transform.SetParent(parent, false);
            LayoutElement le = der.GetComponent<LayoutElement>();
            le.minWidth = 480f; le.preferredWidth = 0f; le.flexibleWidth = 0.80f;
            _bgContenedorDer = der.GetComponent<Image>();

            GameObject innerDer = new GameObject("InnerDerecho", typeof(RectTransform));
            innerDer.transform.SetParent(der.transform, false);
            EstirarRect(innerDer.GetComponent<RectTransform>(), 16f, 14f, 16f, 14f);

            ConstruirVistaOjeadoresCentrada(innerDer.transform);
            ConstruirVistaContratados(innerDer.transform);
            ConstruirVistaEntrenamiento(innerDer.transform);
        }

        // ---------------------------------------------------------------------
        // VISTA 1: OJEADORES (TARJETAS COMPACTAS CENTRADAS EN EL 80% DERECHO)
        // ---------------------------------------------------------------------

        private void ConstruirVistaOjeadoresCentrada(Transform parent)
        {
            _vistaOjeadores = new GameObject("VistaOjeadores", typeof(RectTransform));
            _vistaOjeadores.transform.SetParent(parent, false);
            EstirarRect(_vistaOjeadores.GetComponent<RectTransform>());

            // Estado bloqueado sin oficinas
            _panelOjeadoresBloqueados = new GameObject("BloqueadoSinOficina", typeof(RectTransform));
            _panelOjeadoresBloqueados.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelOjeadoresBloqueados.GetComponent<RectTransform>());

            GameObject cardBloq = new GameObject("CardBloq", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            cardBloq.transform.SetParent(_panelOjeadoresBloqueados.transform, false);
            RectTransform cbRt = cardBloq.GetComponent<RectTransform>();
            cbRt.anchorMin = new Vector2(0.5f, 0.5f); cbRt.anchorMax = new Vector2(0.5f, 0.5f);
            cbRt.pivot = new Vector2(0.5f, 0.5f); cbRt.sizeDelta = new Vector2(540f, 220f);
            _bgCardBloqueado = cardBloq.GetComponent<Image>();
            VerticalLayoutGroup cbVlg = cardBloq.GetComponent<VerticalLayoutGroup>();
            cbVlg.padding = new RectOffset(24, 24, 22, 22); cbVlg.spacing = 12f;
            cbVlg.childAlignment = TextAnchor.MiddleCenter;
            cbVlg.childControlWidth = true; cbVlg.childControlHeight = true; cbVlg.childForceExpandHeight = false;

            _txtBloqTitulo = CrearTexto(cardBloq.transform, "Tit", "Necesitas una Oficina para Contratar", 18f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_txtBloqTitulo.gameObject, 26f);
            _txtBloqDesc = CrearTexto(cardBloq.transform, "Desc",
                "Primero desbloquea al menos una oficina Nivel 1 (Desarrollo, Tester QA, Diseño, Ciberseguridad o Laboratorio I+D) en el botón de Plantas.",
                12f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtBloqDesc.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtBloqDesc.gameObject, 52f);
            CrearBoton(cardBloq.transform, "BtnIrPlantas", "IR A PLANTAS Y OFICINAS  →", 260f, 38f, OnClickAbrirPlantas,
                out _btnBloqIrPlantas, out _bgBtnBloqIrPlantas, out _txtBtnBloqIrPlantas);

            // --- PASO 1: 3 OJEADORES COMPACTOS Y CENTRADOS ---
            _panelPasoOjeadores = new GameObject("Paso1_OjeadoresCentrados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoOjeadores.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoOjeadores.GetComponent<RectTransform>());
            VerticalLayoutGroup p1Vlg = _panelPasoOjeadores.GetComponent<VerticalLayoutGroup>();
            p1Vlg.spacing = 18f;
            p1Vlg.childAlignment = TextAnchor.MiddleCenter;
            p1Vlg.childControlWidth = true; p1Vlg.childControlHeight = true;
            p1Vlg.childForceExpandWidth = true; p1Vlg.childForceExpandHeight = false;

            _txtPaso1Sub = CrearTexto(_panelPasoOjeadores.transform, "Sub",
                "ELIGE UN NIVEL DE OJEADOR PARA BUSCAR TALENTO", 12.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(_txtPaso1Sub.gameObject, 22f);

            GameObject rowOj = new GameObject("FilaOjeadoresCompactos", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            rowOj.transform.SetParent(_panelPasoOjeadores.transform, false);
            FijarAlto(rowOj, 270f);
            HorizontalLayoutGroup rOjH = rowOj.GetComponent<HorizontalLayoutGroup>();
            rOjH.spacing = 18f;
            rOjH.childAlignment = TextAnchor.MiddleCenter;
            rOjH.childControlWidth = true; rOjH.childControlHeight = true;
            rOjH.childForceExpandWidth = false; rOjH.childForceExpandHeight = false;

            (int nv, string tit, string rng, string desc)[] defsOj =
            {
                (1, "Ojeador Local", "Habilidades: 50 – 59", "Talento emergente con nóminas accesibles (~$9K–$11K/mes). Ideal para iniciar tu estudio."),
                (2, "Ojeador Profesional", "Habilidades: 60 – 69", "Especialistas equilibrados (~$17K–$20K/mes) con buen ritmo para proyectos AA y AAA."),
                (3, "Ojeador de Élite", "Habilidades: 70 – 80", "Veteranos Senior (~$31K–$36K/mes) listos para dominar la industria y llegar a Leyenda.")
            };

            for (int i = 0; i < 3; i++)
            {
                int nvCap = defsOj[i].nv;
                GameObject card = new GameObject($"Ojeador_{nvCap}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                card.transform.SetParent(rowOj.transform, false);
                LayoutElement cLe = card.GetComponent<LayoutElement>();
                cLe.minWidth = 260f; cLe.preferredWidth = 278f; cLe.flexibleWidth = 0f;
                cLe.minHeight = 264f; cLe.preferredHeight = 264f; cLe.flexibleHeight = 0f;

                GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
                fr.transform.SetParent(card.transform, false);
                RectTransform frRt = fr.GetComponent<RectTransform>();
                frRt.anchorMin = new Vector2(0f, 1f); frRt.anchorMax = new Vector2(1f, 1f);
                frRt.pivot = new Vector2(0.5f, 1f); frRt.sizeDelta = new Vector2(0f, 4f);

                GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
                inner.transform.SetParent(card.transform, false);
                EstirarRect(inner.GetComponent<RectTransform>(), 16f, 16f, 16f, 14f);
                VerticalLayoutGroup iv = inner.GetComponent<VerticalLayoutGroup>();
                iv.spacing = 8f; iv.childAlignment = TextAnchor.UpperCenter;
                iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandHeight = false;

                TextMeshProUGUI tNv = CrearTexto(inner.transform, "Nv", $"OJEADOR NIVEL {nvCap}", 10f, FontStyles.Bold, TextAlignmentOptions.Center);
                FijarAlto(tNv.gameObject, 15f);
                TextMeshProUGUI tTit = CrearTexto(inner.transform, "Tit", defsOj[i].tit, 17f, FontStyles.Bold, TextAlignmentOptions.Center);
                FijarAlto(tTit.gameObject, 24f);
                TextMeshProUGUI tRng = CrearTexto(inner.transform, "Rng", defsOj[i].rng, 12f, FontStyles.Bold, TextAlignmentOptions.Center);
                FijarAlto(tRng.gameObject, 18f);
                TextMeshProUGUI tDesc = CrearTexto(inner.transform, "Desc", defsOj[i].desc, 11f, FontStyles.Normal, TextAlignmentOptions.Center);
                tDesc.textWrappingMode = TextWrappingModes.Normal;
                tDesc.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

                CrearBotonFlexible(inner.transform, "BtnSel", $"SELECCIONAR NIVEL {nvCap}  →", 36f, () => OnSeleccionarOjeador(nvCap),
                    out Button btn, out Image bgBtn, out TextMeshProUGUI txtBtn);

                _tarjetasOjeadores[i] = new TarjetaOjeadorUI
                {
                    nivel = nvCap, fondo = card.GetComponent<Image>(), franja = fr.GetComponent<Image>(),
                    txtNivel = tNv, txtTitulo = tTit, txtRango = tRng, txtDesc = tDesc,
                    boton = btn, bgBoton = bgBtn, txtBoton = txtBtn
                };
            }

            // --- PASO 2: 5 ROLES EN BOTONES COMPACTOS CENTRADOS + VOLVER A OJEADORES ---
            _panelPasoRoles = new GameObject("Paso2_RolesCompactosCentrados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoRoles.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoRoles.GetComponent<RectTransform>());
            VerticalLayoutGroup p2Vlg = _panelPasoRoles.GetComponent<VerticalLayoutGroup>();
            p2Vlg.spacing = 14f;
            p2Vlg.childAlignment = TextAnchor.MiddleCenter;
            p2Vlg.childControlWidth = true; p2Vlg.childControlHeight = true;
            p2Vlg.childForceExpandWidth = true; p2Vlg.childForceExpandHeight = false;

            GameObject bar2 = CrearFilaH(_panelPasoRoles.transform, "BarPaso2", 34f, 12f);
            bar2.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            CrearBoton(bar2.transform, "BtnVolverOj", "←  VOLVER A OJEADORES", 185f, 32f, () =>
            {
                _pasoOjeadorActual = PasoOjeador.ElegirOjeador;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnPaso2Volver, out _bgBtnPaso2Volver, out _txtBtnPaso2Volver);
            _txtPaso2Titulo = CrearTexto(bar2.transform, "TitP2", "Selecciona el rol a reclutar", 14.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _txtPaso2Titulo.gameObject.AddComponent<LayoutElement>().preferredWidth = 420f;

            (RolEmpleado rol, string tit, string habs, string ben)[] defsRoles =
            {
                (RolEmpleado.Programador,        "Programador",            "Código • Velocidad",        "Acelera puntos de Tecnología y acorta el desarrollo."),
                (RolEmpleado.TesterQA,           "Tester (QA)",            "Detección • Velocidad",     "Elimina bugs en Fase 3 y eleva el nivel QA."),
                (RolEmpleado.Disenador,          "Diseñador",              "Diseño • Velocidad",        "Acelera la barra de Diseño y la calidad creativa."),
                (RolEmpleado.IngenieroSeguridad, "Ingeniero en Seguridad", "Defensa • Respuesta",       "Bloquea hackeos y mitiga robos de dinero."),
                (RolEmpleado.Investigador,       "Investigador (I+D)",     "Investigación • Velocidad", "Acelera el Laboratorio I+D y reduce costos USD.")
            };

            GameObject filaTop = new GameObject("RolesFilaTop", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaTop.transform.SetParent(_panelPasoRoles.transform, false);
            FijarAlto(filaTop, 174f);
            HorizontalLayoutGroup ftH = filaTop.GetComponent<HorizontalLayoutGroup>();
            ftH.spacing = 14f; ftH.childAlignment = TextAnchor.MiddleCenter;
            ftH.childControlWidth = true; ftH.childControlHeight = true;
            ftH.childForceExpandWidth = false; ftH.childForceExpandHeight = false;

            GameObject filaBot = new GameObject("RolesFilaBot", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaBot.transform.SetParent(_panelPasoRoles.transform, false);
            FijarAlto(filaBot, 174f);
            HorizontalLayoutGroup fbH = filaBot.GetComponent<HorizontalLayoutGroup>();
            fbH.spacing = 14f; fbH.childAlignment = TextAnchor.MiddleCenter;
            fbH.childControlWidth = true; fbH.childControlHeight = true;
            fbH.childForceExpandWidth = false; fbH.childForceExpandHeight = false;

            for (int i = 0; i < 5; i++)
            {
                Transform rowParent = i < 3 ? filaTop.transform : filaBot.transform;
                RolEmpleado rolCap = defsRoles[i].rol;

                GameObject card = new GameObject($"Rol_{rolCap}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                card.transform.SetParent(rowParent, false);
                LayoutElement rLe = card.GetComponent<LayoutElement>();
                rLe.minWidth = 278f; rLe.preferredWidth = 296f; rLe.flexibleWidth = 0f;
                rLe.minHeight = 168f; rLe.preferredHeight = 168f; rLe.flexibleHeight = 0f;

                GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
                fr.transform.SetParent(card.transform, false);
                RectTransform frRt = fr.GetComponent<RectTransform>();
                frRt.anchorMin = new Vector2(0f, 0f); frRt.anchorMax = new Vector2(0f, 1f);
                frRt.pivot = new Vector2(0f, 0.5f); frRt.sizeDelta = new Vector2(4f, 0f);

                GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
                inner.transform.SetParent(card.transform, false);
                EstirarRect(inner.GetComponent<RectTransform>(), 14f, 10f, 12f, 10f);
                VerticalLayoutGroup iv = inner.GetComponent<VerticalLayoutGroup>();
                iv.spacing = 4f; iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandHeight = false;

                GameObject topR = CrearFilaH(inner.transform, "Top", 22f, 6f);
                TextMeshProUGUI tTit = CrearTexto(topR.transform, "Tit", defsRoles[i].tit, 14f, FontStyles.Bold, TextAlignmentOptions.Left);
                tTit.enableAutoSizing = true; tTit.fontSizeMin = 11f; tTit.fontSizeMax = 14f;
                tTit.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                TextMeshProUGUI tPlz = CrearTexto(topR.transform, "Plz", "0 / 0", 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
                tPlz.gameObject.AddComponent<LayoutElement>().preferredWidth = 98f;

                TextMeshProUGUI tHab = CrearTexto(inner.transform, "Hab", defsRoles[i].habs, 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
                FijarAlto(tHab.gameObject, 15f);
                TextMeshProUGUI tBen = CrearTexto(inner.transform, "Ben", defsRoles[i].ben, 10f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
                tBen.textWrappingMode = TextWrappingModes.Normal;
                tBen.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

                CrearBotonFlexible(inner.transform, "BtnRol", $"BUSCAR {defsRoles[i].tit.ToUpperInvariant()}  →", 32f,
                    () => OnSeleccionarRolParaReclutar(rolCap), out Button btn, out Image bgB, out TextMeshProUGUI txtB);
                txtB.fontSize = 10.5f;

                _tarjetasRoles[i] = new TarjetaRolUI
                {
                    rol = rolCap, fondo = card.GetComponent<Image>(), franja = fr.GetComponent<Image>(),
                    txtTitulo = tTit, txtHabilidades = tHab, txtPlazas = tPlz, txtBeneficio = tBen,
                    boton = btn, bgBoton = bgB, txtBoton = txtB
                };
            }

            // --- PASO 3: 3 CANDIDATOS COMPACTOS Y CENTRADOS ---
            _panelPasoCandidatos = new GameObject("Paso3_CandidatosCentrados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelPasoCandidatos.transform.SetParent(_vistaOjeadores.transform, false);
            EstirarRect(_panelPasoCandidatos.GetComponent<RectTransform>());
            VerticalLayoutGroup p3Vlg = _panelPasoCandidatos.GetComponent<VerticalLayoutGroup>();
            p3Vlg.spacing = 16f;
            p3Vlg.childAlignment = TextAnchor.MiddleCenter;
            p3Vlg.childControlWidth = true; p3Vlg.childControlHeight = true;
            p3Vlg.childForceExpandWidth = true; p3Vlg.childForceExpandHeight = false;

            GameObject bar3 = CrearFilaH(_panelPasoCandidatos.transform, "BarPaso3", 34f, 10f);
            bar3.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            CrearBoton(bar3.transform, "BtnVolverRoles", "←  CAMBIAR ROL", 155f, 32f, () =>
            {
                _pasoOjeadorActual = PasoOjeador.ElegirRol;
                _mensajeFeedback = "";
                RefrescarTodo();
            }, out _btnPaso3CambiarRol, out _bgBtnPaso3CambiarRol, out _txtBtnPaso3CambiarRol);

            _txtPaso3Titulo = CrearTexto(bar3.transform, "TitP3", "Candidatos encontrados", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtPaso3Titulo.gameObject.AddComponent<LayoutElement>().preferredWidth = 380f;

            CrearBoton(bar3.transform, "BtnRefrescar", "↻  BUSCAR OTROS 3", 170f, 32f, () =>
            {
                logicaEmpleados.GenerarCandidatos(_nivelOjeadorSeleccionado, _rolBuscadoActual);
                _mensajeFeedback = "Se encontraron 3 nuevos candidatos.";
                _feedbackEsError = false;
                RefrescarTodo();
            }, out _btnPaso3Refrescar, out _bgBtnPaso3Refrescar, out _txtBtnPaso3Refrescar);

            GameObject rowCand = new GameObject("FilaCandidatos", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            rowCand.transform.SetParent(_panelPasoCandidatos.transform, false);
            FijarAlto(rowCand, 286f);
            HorizontalLayoutGroup rcH = rowCand.GetComponent<HorizontalLayoutGroup>();
            rcH.spacing = 16f; rcH.childAlignment = TextAnchor.MiddleCenter;
            rcH.childControlWidth = true; rcH.childControlHeight = true;
            rcH.childForceExpandWidth = false; rcH.childForceExpandHeight = false;

            for (int i = 0; i < 3; i++)
            {
                _tarjetasCandidatos[i] = CrearTarjetaCandidatoCompacta(rowCand.transform, i);
            }
        }

        private TarjetaCandidatoUI CrearTarjetaCandidatoCompacta(Transform parent, int idx)
        {
            var ui = new TarjetaCandidatoUI();
            GameObject card = new GameObject($"Cand_{idx}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cLe = card.GetComponent<LayoutElement>();
            cLe.minWidth = 278f; cLe.preferredWidth = 294f; cLe.flexibleWidth = 0f;
            cLe.minHeight = 280f; cLe.preferredHeight = 280f; cLe.flexibleHeight = 0f;
            ui.root = card;
            ui.fondo = card.GetComponent<Image>();

            GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            fr.transform.SetParent(card.transform, false);
            RectTransform frRt = fr.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 1f); frRt.anchorMax = new Vector2(1f, 1f);
            frRt.pivot = new Vector2(0.5f, 1f); frRt.sizeDelta = new Vector2(0f, 4f);
            ui.franja = fr.GetComponent<Image>();

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 16f, 14f, 16f, 14f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 8f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            ui.txtNombre = CrearTexto(inner.transform, "Nom", "Candidato", 16f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(ui.txtNombre.gameObject, 22f);
            ui.txtRol = CrearTexto(inner.transform, "Rol", "Programador • JUNIOR", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(ui.txtRol.gameObject, 16f);

            CrearBarraStat(inner.transform, "H1", out ui.txtHab1, out ui.bar1Track, out ui.bar1Fill, out ui.bar1FillRt);
            CrearBarraStat(inner.transform, "H2", out ui.txtHab2, out ui.bar2Track, out ui.bar2Fill, out ui.bar2FillRt);

            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(inner.transform, false);
            sp.GetComponent<LayoutElement>().flexibleHeight = 1f;

            ui.txtSueldo = CrearTexto(inner.transform, "Sueldo", "$10,000 USD / mes", 13.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            FijarAlto(ui.txtSueldo.gameObject, 20f);

            int capIdx = idx;
            CrearBotonFlexible(inner.transform, "BtnCont", "CONTRATAR", 36f, () => OnContratarCandidato(capIdx),
                out ui.btnContratar, out ui.bgBtnContratar, out ui.txtBtnContratar);

            return ui;
        }

        // ---------------------------------------------------------------------
        // VISTA 2: PERSONAL CONTRATADO (MORAL, CANSANCIO Y MODO CRUNCH)
        // ---------------------------------------------------------------------

        private void ConstruirVistaContratados(Transform parent)
        {
            _vistaContratados = new GameObject("VistaContratados", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _vistaContratados.transform.SetParent(parent, false);
            EstirarRect(_vistaContratados.GetComponent<RectTransform>());
            VerticalLayoutGroup v = _vistaContratados.GetComponent<VerticalLayoutGroup>();
            v.spacing = 8f; v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            // Barra de Moral / Modo Crunch / Descanso del equipo
            GameObject barCr = new GameObject("BarraCrunchYMoral", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            barCr.transform.SetParent(_vistaContratados.transform, false);
            FijarAlto(barCr, 48f);
            _bgBarraCrunch = barCr.GetComponent<Image>();
            HorizontalLayoutGroup crH = barCr.GetComponent<HorizontalLayoutGroup>();
            crH.padding = new RectOffset(12, 10, 6, 6); crH.spacing = 10f;
            crH.childAlignment = TextAnchor.MiddleLeft;
            crH.childControlWidth = true; crH.childControlHeight = true;
            crH.childForceExpandWidth = false; crH.childForceExpandHeight = false;

            _txtEstadoCrunch = CrearTexto(barCr.transform, "EstCr", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _txtEstadoCrunch.enableAutoSizing = true; _txtEstadoCrunch.fontSizeMin = 9.5f; _txtEstadoCrunch.fontSizeMax = 11.5f;
            _txtEstadoCrunch.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(barCr.transform, "BtnDescansoAll", "BONO + DESCANSO EQUIPO", 195f, 34f, OnClickDescansoTodoEquipo,
                out _btnDescansoEquipo, out _bgBtnDescansoEquipo, out _txtBtnDescansoEquipo);
            CrearBoton(barCr.transform, "BtnCrunch", "MODO CRUNCH: OFF", 195f, 34f, OnToggleModoCrunch,
                out _btnToggleCrunch, out _bgBtnToggleCrunch, out _txtBtnToggleCrunch);

            // 5 Sub-pestañas por rol
            GameObject subRow = CrearFilaH(_vistaContratados.transform, "SubTabsRol", 34f, 6f);
            RolEmpleado[] roles = { RolEmpleado.Programador, RolEmpleado.TesterQA, RolEmpleado.Disenador, RolEmpleado.IngenieroSeguridad, RolEmpleado.Investigador };
            for (int i = 0; i < 5; i++)
            {
                RolEmpleado rolCap = roles[i];
                CrearBotonFlexible(subRow.transform, $"SubRol_{rolCap}", PlantasOficinas.ObtenerNombreRol(rolCap), 34f, () =>
                {
                    _rolTabContratados = rolCap;
                    RefrescarTodo();
                }, out _btnsRolContratados[i], out _bgsRolContratados[i], out _txtsRolContratados[i]);
                _txtsRolContratados[i].fontSize = 11f;
            }

            // Banner de bono del rol
            GameObject ban = new GameObject("BannerBonoRol", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            ban.transform.SetParent(_vistaContratados.transform, false);
            FijarAlto(ban, 30f);
            _bgBannerBonoRol = ban.GetComponent<Image>();
            _txtBannerBonoRol = CrearTexto(ban.transform, "TxtBono", "", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtBannerBonoRol.rectTransform, 12f, 2f, 12f, 2f);

            // Scroll de empleados contratados
            GameObject sc = new GameObject("ScrollContratados", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            sc.transform.SetParent(_vistaContratados.transform, false);
            LayoutElement scLe = sc.GetComponent<LayoutElement>();
            scLe.minHeight = 160f; scLe.preferredHeight = 0f; scLe.flexibleHeight = 1f;
            _bgScrollContratados = sc.GetComponent<Image>();

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(sc.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);

            GameObject cnt = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cnt.transform.SetParent(vp.transform, false);
            _contenedorContratados = cnt.GetComponent<RectTransform>();
            _contenedorContratados.anchorMin = new Vector2(0f, 1f); _contenedorContratados.anchorMax = new Vector2(1f, 1f);
            _contenedorContratados.pivot = new Vector2(0.5f, 1f); _contenedorContratados.anchoredPosition = Vector2.zero; _contenedorContratados.sizeDelta = Vector2.zero;
            VerticalLayoutGroup cVlg = cnt.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f; cVlg.childControlWidth = true; cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true; cVlg.childForceExpandHeight = false;
            cnt.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = sc.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>(); sr.content = _contenedorContratados;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 32f;

            _txtSinContratados = CrearTexto(_contenedorContratados, "SinCont", "No tienes empleados contratados en este rol.", 12.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            FijarAlto(_txtSinContratados.gameObject, 80f);
        }

        private TarjetaContratadoUI CrearTarjetaContratado(Trabajadores emp)
        {
            var ui = new TarjetaContratadoUI { emp = emp };
            GameObject card = new GameObject($"Emp_{emp.nombreCompleto}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(_contenedorContratados, false);
            FijarAlto(card, 92f);
            ui.fondo = card.GetComponent<Image>();

            GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            fr.transform.SetParent(card.transform, false);
            RectTransform frRt = fr.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 0f); frRt.anchorMax = new Vector2(0f, 1f);
            frRt.pivot = new Vector2(0f, 0.5f); frRt.sizeDelta = new Vector2(4f, 0f);
            ui.franja = fr.GetComponent<Image>();

            GameObject row = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(card.transform, false);
            EstirarRect(row.GetComponent<RectTransform>(), 14f, 8f, 10f, 8f);
            HorizontalLayoutGroup h = row.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 12f; h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true; h.childControlHeight = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            // Izq: Info + barras Moral y Cansancio
            GameObject info = new GameObject("Info", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            info.transform.SetParent(row.transform, false);
            LayoutElement iLe = info.GetComponent<LayoutElement>();
            iLe.flexibleWidth = 1f; iLe.minHeight = 76f; iLe.preferredHeight = 76f;
            VerticalLayoutGroup iv = info.GetComponent<VerticalLayoutGroup>();
            iv.spacing = 4f; iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandHeight = false;

            GameObject r1 = CrearFilaH(info.transform, "R1", 20f, 8f);
            ui.txtNombre = CrearTexto(r1.transform, "Nom", emp.nombreCompleto, 14f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtNombre.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string avisoRiesgo = emp.EnRiesgoDeRenuncia ? "  •  ⚠ RIESGO DE FUGA" : "";
            ui.txtRango = CrearTexto(r1.transform, "Rng",
                $"{emp.EtiquetaRango} (x{emp.MultiplicadorRendimientoActual:0.00}) • ${emp.sueldoMensual:N0}/mes{avisoRiesgo}",
                10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtRango.gameObject.AddComponent<LayoutElement>().preferredWidth = 320f;

            ui.txtStats = CrearTexto(info.transform, "St",
                $"{emp.NombreHabilidad1}: {emp.ValorHabilidad1}/100  •  {emp.NombreHabilidad2}: {emp.ValorHabilidad2}/100  •  Cursos: {emp.cursosCompletados}",
                11f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(ui.txtStats.gameObject, 16f);

            GameObject barsRow = CrearFilaH(info.transform, "BarsMoralCans", 28f, 16f);
            CrearMiniBarraInline(barsRow.transform, "Moral", $"Moral: {emp.moral:0}%", emp.moral / 100f,
                out ui.txtMoral, out ui.barMoralTrack, out ui.barMoralFill, out ui.barMoralFillRt);
            CrearMiniBarraInline(barsRow.transform, "Cansancio", $"Cansancio: {emp.cansancio:0}%", emp.cansancio / 100f,
                out ui.txtCansancio, out ui.barCansTrack, out ui.barCansFill, out ui.barCansFillRt);

            // Der: Acciones Bono / Descanso / Despedir
            GameObject acc = new GameObject("Acciones", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            acc.transform.SetParent(row.transform, false);
            LayoutElement aLe = acc.GetComponent<LayoutElement>();
            aLe.preferredWidth = 305f; aLe.minHeight = 36f; aLe.preferredHeight = 36f;
            HorizontalLayoutGroup aH = acc.GetComponent<HorizontalLayoutGroup>();
            aH.spacing = 6f; aH.childAlignment = TextAnchor.MiddleRight;
            aH.childControlWidth = true; aH.childControlHeight = true; aH.childForceExpandWidth = false;

            Trabajadores cap = emp;
            long costoBono = logicaEmpleados.ObtenerCostoBonoEmpleado(emp);
            long costoDesc = logicaEmpleados.ObtenerCostoDescansoEmpleado(emp);
            CrearBoton(acc.transform, "BtnBono", $"BONO\n<size=9>${costoBono / 1000}K</size>", 96f, 36f, () => OnClickBonoIndividual(cap),
                out ui.btnBono, out ui.bgBtnBono, out ui.txtBtnBono);
            CrearBoton(acc.transform, "BtnDesc", $"DESCANSO\n<size=9>${costoDesc / 1000}K</size>", 102f, 36f, () => OnClickDescansoIndividual(cap),
                out ui.btnDescanso, out ui.bgBtnDescanso, out ui.txtBtnDescanso);
            CrearBoton(acc.transform, "BtnDesp", "DESPEDIR", 92f, 36f, () => OnClickDespedir(cap),
                out ui.btnDespedir, out ui.bgBtnDespedir, out ui.txtBtnDespedir);

            return ui;
        }

        // ---------------------------------------------------------------------
        // VISTA 3: ENTRENAMIENTO Y ASCENSOS (JUNIOR -> SENIOR -> LEYENDA)
        // ---------------------------------------------------------------------

        private void ConstruirVistaEntrenamiento(Transform parent)
        {
            _vistaEntrenamiento = new GameObject("VistaEntrenamiento", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _vistaEntrenamiento.transform.SetParent(parent, false);
            EstirarRect(_vistaEntrenamiento.GetComponent<RectTransform>());
            VerticalLayoutGroup v = _vistaEntrenamiento.GetComponent<VerticalLayoutGroup>();
            v.spacing = 10f; v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            // Banner de rangos de ascenso
            GameObject ban = new GameObject("BannerRangos", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            ban.transform.SetParent(_vistaEntrenamiento.transform, false);
            FijarAlto(ban, 34f);
            _bgBannerRangos = ban.GetComponent<Image>();
            _txtBannerRangos = CrearTexto(ban.transform, "TxtRng",
                "ESCALERA DE ASCENSOS:   JUNIOR (prom. <70)   →   SENIOR (70–84 • +10% rend.)   →   LEYENDA (85+ • +22% rend.)",
                11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_txtBannerRangos.rectTransform, 10f, 2f, 10f, 2f);

            // Selector de 3 Cursos
            GameObject cursosRow = CrearFilaH(_vistaEntrenamiento.transform, "FilaCursos", 84f, 10f);
            cursosRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            NivelCursoEntrenamiento[] cursos = { NivelCursoEntrenamiento.CursoRapido, NivelCursoEntrenamiento.SeminarioIntensivo, NivelCursoEntrenamiento.MasterclassElite };
            for (int i = 0; i < 3; i++)
            {
                NivelCursoEntrenamiento capC = cursos[i];
                Empleados.ObtenerDatosCurso(capC, out string nomC, out long costoC, out int g1, out int g2, out float cansC);

                GameObject card = new GameObject($"Curso_{capC}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                card.transform.SetParent(cursosRow.transform, false);
                LayoutElement le = card.GetComponent<LayoutElement>();
                le.flexibleWidth = 1f; le.minHeight = 82f; le.preferredHeight = 82f; le.flexibleHeight = 0f;

                Button btn = card.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
                btn.onClick.AddListener(() => { _cursoSeleccionado = capC; RefrescarTodo(); });

                GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
                fr.transform.SetParent(card.transform, false);
                RectTransform frRt = fr.GetComponent<RectTransform>();
                frRt.anchorMin = new Vector2(0f, 1f); frRt.anchorMax = new Vector2(1f, 1f);
                frRt.pivot = new Vector2(0.5f, 1f); frRt.sizeDelta = new Vector2(0f, 3.5f);

                GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
                inner.transform.SetParent(card.transform, false);
                EstirarRect(inner.GetComponent<RectTransform>(), 12f, 8f, 12f, 8f);
                VerticalLayoutGroup iv = inner.GetComponent<VerticalLayoutGroup>();
                iv.spacing = 3f; iv.childControlWidth = true; iv.childControlHeight = true; iv.childForceExpandHeight = false;

                GameObject r1 = CrearFilaH(inner.transform, "R1", 20f, 6f);
                TextMeshProUGUI tTit = CrearTexto(r1.transform, "Tit", nomC, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
                tTit.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                TextMeshProUGUI tCost = CrearTexto(r1.transform, "Cost", $"${costoC:N0} USD", 12f, FontStyles.Bold, TextAlignmentOptions.Right);
                tCost.gameObject.AddComponent<LayoutElement>().preferredWidth = 120f;

                TextMeshProUGUI tDet = CrearTexto(inner.transform, "Det",
                    $"+{g1} Hab. Principal  •  +{g2} Hab. Secundaria  •  +{cansC:0}% cansancio  •  +6% moral",
                    10.5f, FontStyles.Normal, TextAlignmentOptions.Left);
                tDet.textWrappingMode = TextWrappingModes.Normal;
                tDet.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

                _tarjetasCursos[i] = new TarjetaCursoUI
                {
                    curso = capC, boton = btn, fondo = card.GetComponent<Image>(), franja = fr.GetComponent<Image>(),
                    txtTitulo = tTit, txtCosto = tCost, txtDetalle = tDet
                };
            }

            // Scroll 2 columnas de empleados entrenables
            GameObject sc = new GameObject("ScrollEntrenar", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
            sc.transform.SetParent(_vistaEntrenamiento.transform, false);
            LayoutElement scLe = sc.GetComponent<LayoutElement>();
            scLe.minHeight = 160f; scLe.preferredHeight = 0f; scLe.flexibleHeight = 1f;
            _bgScrollEntrenar = sc.GetComponent<Image>();

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(sc.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);

            GameObject cnt = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cnt.transform.SetParent(vp.transform, false);
            _contenedorEntrenar = cnt.GetComponent<RectTransform>();
            _contenedorEntrenar.anchorMin = new Vector2(0f, 1f); _contenedorEntrenar.anchorMax = new Vector2(1f, 1f);
            _contenedorEntrenar.pivot = new Vector2(0.5f, 1f); _contenedorEntrenar.anchoredPosition = Vector2.zero; _contenedorEntrenar.sizeDelta = Vector2.zero;
            VerticalLayoutGroup cVlg = cnt.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f; cVlg.childControlWidth = true; cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true; cVlg.childForceExpandHeight = false;
            cnt.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = sc.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>(); sr.content = _contenedorEntrenar;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 32f;

            _txtSinPersonalEntrenar = CrearTexto(_contenedorEntrenar, "SinEnt",
                "Aún no tienes personal contratado para entrenar. Contrata empleados en Ojeadores.",
                12.5f, FontStyles.Italic, TextAlignmentOptions.Center);
            FijarAlto(_txtSinPersonalEntrenar.gameObject, 80f);
        }

        private TarjetaEntrenarEmpUI CrearTarjetaEntrenar(Transform parent, Trabajadores emp)
        {
            var ui = new TarjetaEntrenarEmpUI { emp = emp };
            GameObject card = new GameObject($"Ent_{emp.nombreCompleto}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cLe = card.GetComponent<LayoutElement>();
            cLe.minWidth = 0f; cLe.preferredWidth = 0f; cLe.flexibleWidth = 1f;
            cLe.minHeight = 86f; cLe.preferredHeight = 86f; cLe.flexibleHeight = 0f;
            ui.fondo = card.GetComponent<Image>();

            GameObject fr = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            fr.transform.SetParent(card.transform, false);
            RectTransform frRt = fr.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 0f); frRt.anchorMax = new Vector2(0f, 1f);
            frRt.pivot = new Vector2(0f, 0.5f); frRt.sizeDelta = new Vector2(4f, 0f);
            ui.franja = fr.GetComponent<Image>();

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 7f, 10f, 7f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 3f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            GameObject r1 = CrearFilaH(inner.transform, "R1", 19f, 6f);
            ui.txtNombre = CrearTexto(r1.transform, "Nom", $"{emp.nombreCompleto}  •  {emp.NombreRol}", 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtNombre.enableAutoSizing = true; ui.txtNombre.fontSizeMin = 9.5f; ui.txtNombre.fontSizeMax = 12.5f;
            ui.txtNombre.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            ui.txtRango = CrearTexto(r1.transform, "Rng", emp.EtiquetaRango, 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtRango.gameObject.AddComponent<LayoutElement>().preferredWidth = 80f;

            ui.txtStats = CrearTexto(inner.transform, "St",
                $"{emp.NombreHabilidad1}: {emp.ValorHabilidad1}/100  •  {emp.NombreHabilidad2}: {emp.ValorHabilidad2}/100  •  Prom: {emp.PromedioHabilidades:0.#}",
                10.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(ui.txtStats.gameObject, 16f);

            GameObject r3 = CrearFilaH(inner.transform, "R3", 28f, 8f);
            string motivo = "";
            bool puede = logicaEmpleados.PuedeEntrenarEmpleado(emp, out motivo);
            Empleados.ObtenerDatosCurso(_cursoSeleccionado, out _, out long costoC, out _, out _, out _);

            string metaEst = puede
                ? $"Cansancio: {emp.cansancio:0}%  •  Listo para capacitar"
                : motivo;
            ui.txtEstado = CrearTexto(r3.transform, "Est", metaEst, 10f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            ui.txtEstado.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            Trabajadores cap = emp;
            CrearBoton(r3.transform, "BtnEnt", puede ? $"ENTRENAR (${costoC / 1000}K)" : "NO DISP.", 142f, 26f, () => OnClickEntrenarEmpleado(cap),
                out ui.btnEntrenar, out ui.bgBtnEntrenar, out ui.txtBtnEntrenar);
            ui.txtBtnEntrenar.fontSize = 10f;
            ui.btnEntrenar.interactable = puede;

            return ui;
        }

        // =====================================================================
        // REFRESCO Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            int totalCont = logicaEmpleados.TotalContratados;
            int totalCap = plantasOficinas.CapacidadTotalEstudio;
            long nomina = logicaEmpleados.CalcularNominaMensualTotalUSD();
            _txtPresupuestoNomina.text = $"Contratados: {totalCont}/{totalCap}  •  Nómina: ${nomina:N0}/mes (Día {Empleados.DiaPagoNominaMensual})";

            _botonesLaterales[1].texto.text = $"PERSONAL ({totalCont})\n<size=10>Moral, Crunch y equipo</size>";

            float moralAvg = logicaEmpleados.ObtenerMoralPromedioEquipo();
            float cansAvg = logicaEmpleados.ObtenerCansancioPromedioEquipo();
            int enRiesgo = logicaEmpleados.ContarEmpleadosEnRiesgo();
            string crTxt = logicaEmpleados.ModoCrunchActivo ? "<color=#EF4444>CRUNCH ACTIVO</color>" : "Ritmo normal";
            string riesgoTxt = enRiesgo > 0 ? $"\n<color=#EF4444>⚠ {enRiesgo} en riesgo de fuga</color>" : "\nEquipo estable";
            _txtResumenLateralDatos.text = $"Moral media: <b>{moralAvg:0}%</b>\nCansancio: <b>{cansAvg:0}%</b>\nEstado: {crTxt}{riesgoTxt}";

            _vistaOjeadores.SetActive(_pestanaActual == PestanaPrincipal.Ojeadores);
            _vistaContratados.SetActive(_pestanaActual == PestanaPrincipal.Contratados);
            _vistaEntrenamiento.SetActive(_pestanaActual == PestanaPrincipal.Entrenamiento);

            // 1. Ojeadores
            bool tieneOficina = plantasOficinas.TieneAlgunaOficinaDesbloqueada;
            _panelOjeadoresBloqueados.SetActive(!tieneOficina);
            _panelPasoOjeadores.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.ElegirOjeador);
            _panelPasoRoles.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.ElegirRol);
            _panelPasoCandidatos.SetActive(tieneOficina && _pasoOjeadorActual == PasoOjeador.VerCandidatos);

            if (tieneOficina && _pasoOjeadorActual == PasoOjeador.ElegirRol)
            {
                _txtPaso2Titulo.text = $"Ojeador Nivel {_nivelOjeadorSeleccionado} — Selecciona el rol a reclutar";
                for (int i = 0; i < 5; i++)
                {
                    TarjetaRolUI tr = _tarjetasRoles[i];
                    TipoOficinaPlanta ofi = PlantasOficinas.ObtenerOficinaPorRol(tr.rol);
                    int cap = plantasOficinas.ObtenerCapacidadOficina(ofi);
                    int ocup = logicaEmpleados.ContarEmpleadosPorRol(tr.rol);
                    bool disp = cap > 0 && ocup < cap;
                    tr.txtPlazas.text = cap > 0 ? $"{ocup} / {cap} plazas" : "BLOQUEADA";
                    tr.boton.interactable = disp;
                    tr.txtBoton.text = cap <= 0
                        ? "COMPRAR EN PLANTAS"
                        : (ocup >= cap ? "OFICINA LLENA" : $"BUSCAR {PlantasOficinas.ObtenerNombreRol(tr.rol).ToUpperInvariant()}  →");
                }
            }

            if (tieneOficina && _pasoOjeadorActual == PasoOjeador.VerCandidatos)
            {
                _txtPaso3Titulo.text = $"{PlantasOficinas.ObtenerNombreRol(_rolBuscadoActual)} — Ojeador Nivel {_nivelOjeadorSeleccionado}";
                var cands = logicaEmpleados.CandidatosDisponibles;
                for (int i = 0; i < 3; i++)
                {
                    TarjetaCandidatoUI ui = _tarjetasCandidatos[i];
                    bool hay = i < cands.Count;
                    ui.root.SetActive(hay);
                    if (!hay) continue;
                    Trabajadores c = cands[i];
                    ui.txtNombre.text = c.nombreCompleto;
                    ui.txtRol.text = $"{c.NombreRol}  •  {c.EtiquetaRango}";
                    ui.txtHab1.text = $"{c.NombreHabilidad1}: {c.ValorHabilidad1}/100";
                    ui.bar1FillRt.anchorMax = new Vector2(Mathf.Clamp01(c.ValorHabilidad1 / 100f), 1f);
                    ui.txtHab2.text = $"{c.NombreHabilidad2}: {c.ValorHabilidad2}/100";
                    ui.bar2FillRt.anchorMax = new Vector2(Mathf.Clamp01(c.ValorHabilidad2 / 100f), 1f);
                    ui.txtSueldo.text = $"${c.sueldoMensual:N0} USD / mes";
                }
            }

            // 2. Personal Contratado
            _txtEstadoCrunch.text = logicaEmpleados.ModoCrunchActivo
                ? $"⚠ MODO CRUNCH ACTIVO (+35% vel., +40% bugs)  •  Moral: {moralAvg:0}%  •  Cansancio: {cansAvg:0}%"
                : $"Ritmo normal  •  Moral media: {moralAvg:0}%  •  Cansancio medio: {cansAvg:0}%  •  En riesgo: {enRiesgo}";
            _txtBtnToggleCrunch.text = logicaEmpleados.ModoCrunchActivo ? "DESACTIVAR CRUNCH" : "ACTIVAR MODO CRUNCH";
            _btnDescansoEquipo.interactable = totalCont > 0;

            RolEmpleado[] roles = { RolEmpleado.Programador, RolEmpleado.TesterQA, RolEmpleado.Disenador, RolEmpleado.IngenieroSeguridad, RolEmpleado.Investigador };
            for (int i = 0; i < 5; i++)
            {
                int cnt = logicaEmpleados.ContarEmpleadosPorRol(roles[i]);
                int cap = plantasOficinas.ObtenerCapacidadOficina(PlantasOficinas.ObtenerOficinaPorRol(roles[i]));
                _txtsRolContratados[i].text = $"{PlantasOficinas.ObtenerNombreRol(roles[i])} ({cnt}/{cap})";
            }

            _txtBannerBonoRol.text = _rolTabContratados switch
            {
                RolEmpleado.Programador        => $"Programadores: +{logicaEmpleados.ObtenerBonoTecnologiaProgramadores01() * 100f:0}% calidad Tech  •  Nómina rol: ${logicaEmpleados.CalcularNominaMensualPorRolUSD(RolEmpleado.Programador):N0}/mes",
                RolEmpleado.TesterQA           => $"Testers QA: Nivel QA {logicaEmpleados.ObtenerNivelQATesters()}/5  •  Nómina rol: ${logicaEmpleados.CalcularNominaMensualPorRolUSD(RolEmpleado.TesterQA):N0}/mes",
                RolEmpleado.Disenador          => $"Diseñadores: +{logicaEmpleados.ObtenerBonoDisenoDisenadores01() * 100f:0}% calidad Diseño  •  Nómina rol: ${logicaEmpleados.CalcularNominaMensualPorRolUSD(RolEmpleado.Disenador):N0}/mes",
                RolEmpleado.IngenieroSeguridad => $"Ciberseguridad: {logicaEmpleados.ObtenerFactorDefensaCiberseguridad01() * 100f:0}% Defensa • {logicaEmpleados.ObtenerFactorRespuestaCiberseguridad01() * 100f:0}% Respuesta",
                _                              => $"Investigadores: +{logicaEmpleados.ObtenerBonoVelocidadInvestigadores():0.00}x vel. I+D • -{logicaEmpleados.ObtenerReduccionCostoInvestigacion01() * 100f:0}% costo USD"
            };

            for (int i = _contenedorContratados.childCount - 1; i >= 0; i--)
            {
                GameObject ch = _contenedorContratados.GetChild(i).gameObject;
                if (ch == _txtSinContratados.gameObject) continue;
                Destroy(ch);
            }
            _tarjetasContratados.Clear();

            List<Trabajadores> delRol = logicaEmpleados.ObtenerEmpleadosPorRol(_rolTabContratados);
            _txtSinContratados.gameObject.SetActive(delRol.Count == 0);
            for (int i = 0; i < delRol.Count; i++)
            {
                _tarjetasContratados.Add(CrearTarjetaContratado(delRol[i]));
            }

            // 3. Entrenamiento (2 columnas de toda la plantilla)
            for (int i = _contenedorEntrenar.childCount - 1; i >= 0; i--)
            {
                GameObject ch = _contenedorEntrenar.GetChild(i).gameObject;
                if (ch == _txtSinPersonalEntrenar.gameObject) continue;
                Destroy(ch);
            }
            _tarjetasEntrenar.Clear();

            var todos = logicaEmpleados.PersonalContratado;
            _txtSinPersonalEntrenar.gameObject.SetActive(todos == null || todos.Count == 0);
            if (todos != null && todos.Count > 0)
            {
                for (int i = 0; i < todos.Count; i += 2)
                {
                    GameObject row = new GameObject($"FilaEnt_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                    row.transform.SetParent(_contenedorEntrenar, false);
                    row.GetComponent<LayoutElement>().flexibleHeight = 0f;
                    HorizontalLayoutGroup rH = row.GetComponent<HorizontalLayoutGroup>();
                    rH.spacing = 8f; rH.childControlWidth = true; rH.childControlHeight = true;
                    rH.childForceExpandWidth = true; rH.childForceExpandHeight = false;

                    _tarjetasEntrenar.Add(CrearTarjetaEntrenar(row.transform, todos[i]));
                    if (i + 1 < todos.Count)
                    {
                        _tarjetasEntrenar.Add(CrearTarjetaEntrenar(row.transform, todos[i + 1]));
                    }
                    else
                    {
                        GameObject sp = new GameObject("SpEnt", typeof(RectTransform), typeof(LayoutElement));
                        sp.transform.SetParent(row.transform, false);
                        LayoutElement sle = sp.GetComponent<LayoutElement>();
                        sle.minWidth = 0f; sle.preferredWidth = 0f; sle.flexibleWidth = 1f;
                        sle.minHeight = 86f; sle.preferredHeight = 86f; sle.flexibleHeight = 0f;
                    }
                }
            }

            _txtFeedback.text = _mensajeFeedback;
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorContratados);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenedorEntrenar);
            AplicarTemaVisual();
        }

        private void AplicarTemaVisual()
        {
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color fondo = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 1f);
            Color surf = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color card = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;
            Color txtFondo = MenuThemeController.ObtenerTextoContrastado(fondo);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surf);
            Color txtCard = MenuThemeController.ObtenerTextoContrastado(card);
            Color txtAcento = MenuThemeController.ObtenerTextoContrastado(acento);

            _fondoPantalla.color = fondo;
            _franjaTop.color = acento;
            _divisorHeader.color = p.headerDividerColor;
            _txtMigas.color = acento;
            _txtTitulo.color = txtFondo;
            _txtPresupuestoNomina.color = p.moneyGoldAccentColor;
            _bgBtnIrAPlantasTop.color = acento; _txtBtnIrAPlantasTop.color = txtAcento;
            _bgBtnCerrar.color = card; _txtBtnCerrar.color = txtCard;

            // Sidebar 20%
            _bgSidebarIzq.color = surf;
            for (int i = 0; i < 3; i++)
            {
                bool act = _botonesLaterales[i].pestana == _pestanaActual;
                _botonesLaterales[i].fondo.color = act ? acento : card;
                _botonesLaterales[i].franja.color = act ? txtAcento : acento;
                _botonesLaterales[i].texto.color = act ? txtAcento : txtCard;
            }
            _bgResumenLateral.color = card;
            _txtResumenLateralTit.color = acento;
            _txtResumenLateralDatos.color = txtCard;

            // Contenedor Derecho 80%
            _bgContenedorDer.color = surf;

            // Vista 1: Ojeadores
            _bgCardBloqueado.color = card; _txtBloqTitulo.color = txtCard; _txtBloqDesc.color = t.textOnSecondary30Muted;
            _bgBtnBloqIrPlantas.color = acento; _txtBtnBloqIrPlantas.color = txtAcento;

            _txtPaso1Sub.color = t.textOnSecondary30Muted;
            for (int i = 0; i < 3; i++)
            {
                var oj = _tarjetasOjeadores[i];
                oj.fondo.color = card; oj.franja.color = acento;
                oj.txtNivel.color = acento; oj.txtTitulo.color = txtCard;
                oj.txtRango.color = p.moneyGoldAccentColor; oj.txtDesc.color = t.textOnSecondary30Muted;
                oj.bgBoton.color = acento; oj.txtBoton.color = txtAcento;
            }

            _txtPaso2Titulo.color = txtSurf;
            _bgBtnPaso2Volver.color = card; _txtBtnPaso2Volver.color = txtCard;
            for (int i = 0; i < 5; i++)
            {
                var tr = _tarjetasRoles[i];
                bool disp = tr.boton.interactable;
                tr.fondo.color = disp ? card : fondo;
                tr.franja.color = disp ? PotenciaGraficaHardware.ColorVerde : PotenciaGraficaHardware.ColorRojo;
                tr.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(tr.fondo.color);
                tr.txtHabilidades.color = acento;
                tr.txtPlazas.color = disp ? PotenciaGraficaHardware.ColorVerde : PotenciaGraficaHardware.ColorRojo;
                tr.txtBeneficio.color = t.textOnSecondary30Muted;
                tr.bgBoton.color = disp ? acento : surf;
                tr.txtBoton.color = disp ? txtAcento : t.textOnSecondary30Muted;
            }

            _txtPaso3Titulo.color = txtSurf;
            _bgBtnPaso3CambiarRol.color = card; _txtBtnPaso3CambiarRol.color = txtCard;
            _bgBtnPaso3Refrescar.color = acento; _txtBtnPaso3Refrescar.color = txtAcento;
            for (int i = 0; i < 3; i++)
            {
                var c = _tarjetasCandidatos[i];
                c.fondo.color = card; c.franja.color = acento;
                c.txtNombre.color = txtCard; c.txtRol.color = acento;
                c.txtHab1.color = txtCard; c.bar1Track.color = fondo; c.bar1Fill.color = acento;
                c.txtHab2.color = txtCard; c.bar2Track.color = fondo; c.bar2Fill.color = PotenciaGraficaHardware.ColorVerde;
                c.txtSueldo.color = p.moneyGoldAccentColor;
                c.bgBtnContratar.color = acento; c.txtBtnContratar.color = txtAcento;
            }

            // Vista 2: Contratados
            bool crunch = logicaEmpleados.ModoCrunchActivo;
            _bgBarraCrunch.color = crunch ? Color.Lerp(card, PotenciaGraficaHardware.ColorRojo, 0.22f) : card;
            _txtEstadoCrunch.color = MenuThemeController.ObtenerTextoContrastado(_bgBarraCrunch.color);
            _bgBtnToggleCrunch.color = crunch ? PotenciaGraficaHardware.ColorRojo : acento;
            _txtBtnToggleCrunch.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnToggleCrunch.color);
            _bgBtnDescansoEquipo.color = _btnDescansoEquipo.interactable ? PotenciaGraficaHardware.ColorVerde : fondo;
            _txtBtnDescansoEquipo.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnDescansoEquipo.color);

            RolEmpleado[] roles = { RolEmpleado.Programador, RolEmpleado.TesterQA, RolEmpleado.Disenador, RolEmpleado.IngenieroSeguridad, RolEmpleado.Investigador };
            for (int i = 0; i < 5; i++)
            {
                bool act = roles[i] == _rolTabContratados;
                _bgsRolContratados[i].color = act ? acento : card;
                _txtsRolContratados[i].color = act ? txtAcento : txtCard;
            }
            _bgBannerBonoRol.color = card; _txtBannerBonoRol.color = acento;
            _bgScrollContratados.color = fondo; _txtSinContratados.color = t.textOnSecondary30Muted;

            for (int i = 0; i < _tarjetasContratados.Count; i++)
            {
                var c = _tarjetasContratados[i];
                Color colRango = c.emp.RangoActual == RangoEmpleado.Leyenda ? p.moneyGoldAccentColor
                    : (c.emp.RangoActual == RangoEmpleado.Senior ? acento : PotenciaGraficaHardware.ColorVerde);
                c.fondo.color = c.emp.EnRiesgoDeRenuncia ? Color.Lerp(card, PotenciaGraficaHardware.ColorRojo, 0.16f) : card;
                c.franja.color = c.emp.EnRiesgoDeRenuncia ? PotenciaGraficaHardware.ColorRojo : colRango;
                c.txtNombre.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtRango.color = c.emp.EnRiesgoDeRenuncia ? PotenciaGraficaHardware.ColorRojo : colRango;
                c.txtStats.color = t.textOnSecondary30Muted;

                Color colMoral = c.emp.moral >= 65f ? PotenciaGraficaHardware.ColorVerde
                    : (c.emp.moral >= 35f ? PotenciaGraficaHardware.ColorAmarillo : PotenciaGraficaHardware.ColorRojo);
                Color colCans = c.emp.cansancio <= 45f ? PotenciaGraficaHardware.ColorVerde
                    : (c.emp.cansancio <= 75f ? PotenciaGraficaHardware.ColorAmarillo : PotenciaGraficaHardware.ColorRojo);

                c.txtMoral.color = colMoral; c.barMoralTrack.color = fondo; c.barMoralFill.color = colMoral;
                c.txtCansancio.color = colCans; c.barCansTrack.color = fondo; c.barCansFill.color = colCans;

                c.bgBtnBono.color = acento; c.txtBtnBono.color = txtAcento;
                c.bgBtnDescanso.color = PotenciaGraficaHardware.ColorVerde; c.txtBtnDescanso.color = MenuThemeController.ObtenerTextoContrastado(PotenciaGraficaHardware.ColorVerde);
                c.bgBtnDespedir.color = PotenciaGraficaHardware.ColorRojo; c.txtBtnDespedir.color = MenuThemeController.ObtenerTextoContrastado(PotenciaGraficaHardware.ColorRojo);
            }

            // Vista 3: Entrenamiento
            _bgBannerRangos.color = card; _txtBannerRangos.color = p.moneyGoldAccentColor;
            for (int i = 0; i < 3; i++)
            {
                var cur = _tarjetasCursos[i];
                bool sel = cur.curso == _cursoSeleccionado;
                cur.fondo.color = sel ? Color.Lerp(card, acento, 0.24f) : card;
                cur.franja.color = sel ? acento : p.headerDividerColor;
                cur.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(cur.fondo.color);
                cur.txtCosto.color = p.moneyGoldAccentColor;
                cur.txtDetalle.color = t.textOnSecondary30Muted;
            }
            _bgScrollEntrenar.color = fondo; _txtSinPersonalEntrenar.color = t.textOnSecondary30Muted;

            for (int i = 0; i < _tarjetasEntrenar.Count; i++)
            {
                var c = _tarjetasEntrenar[i];
                Color colRango = c.emp.RangoActual == RangoEmpleado.Leyenda ? p.moneyGoldAccentColor
                    : (c.emp.RangoActual == RangoEmpleado.Senior ? acento : PotenciaGraficaHardware.ColorVerde);
                c.fondo.color = card; c.franja.color = colRango;
                c.txtNombre.color = txtCard; c.txtRango.color = colRango;
                c.txtStats.color = t.textOnSecondary30Muted;
                c.txtEstado.color = c.btnEntrenar.interactable ? PotenciaGraficaHardware.ColorVerde : t.textOnSecondary30Muted;
                c.bgBtnEntrenar.color = c.btnEntrenar.interactable ? acento : surf;
                c.txtBtnEntrenar.color = c.btnEntrenar.interactable ? txtAcento : t.textOnSecondary30Muted;
            }

            _txtFeedback.color = _feedbackEsError ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private void CrearBarraStat(Transform parent, string id, out TextMeshProUGUI lbl, out Image track, out Image fill, out RectTransform fillRt)
        {
            GameObject cont = new GameObject($"Bar_{id}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cont.transform.SetParent(parent, false);
            FijarAlto(cont, 32f);
            VerticalLayoutGroup v = cont.GetComponent<VerticalLayoutGroup>();
            v.spacing = 4f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            lbl = CrearTexto(cont.transform, "Lbl", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(lbl.gameObject, 16f);

            GameObject trObj = new GameObject("Track", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trObj.transform.SetParent(cont.transform, false);
            FijarAlto(trObj, 10f);
            track = trObj.GetComponent<Image>();

            GameObject fObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fObj.transform.SetParent(trObj.transform, false);
            fillRt = fObj.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = new Vector2(0.5f, 1f);
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            fill = fObj.GetComponent<Image>();
        }

        private void CrearMiniBarraInline(Transform parent, string id, string texto, float ratio01, out TextMeshProUGUI lbl, out Image track, out Image fill, out RectTransform fillRt)
        {
            GameObject cont = new GameObject($"MiniBar_{id}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cont.transform.SetParent(parent, false);
            LayoutElement le = cont.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f; le.minHeight = 26f; le.preferredHeight = 26f; le.flexibleHeight = 0f;
            VerticalLayoutGroup v = cont.GetComponent<VerticalLayoutGroup>();
            v.spacing = 3f; v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandHeight = false;

            lbl = CrearTexto(cont.transform, "Lbl", texto, 10f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(lbl.gameObject, 14f);

            GameObject trObj = new GameObject("Track", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            trObj.transform.SetParent(cont.transform, false);
            FijarAlto(trObj, 7f);
            track = trObj.GetComponent<Image>();

            GameObject fObj = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fObj.transform.SetParent(trObj.transform, false);
            fillRt = fObj.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = new Vector2(Mathf.Clamp01(ratio01), 1f);
            fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;
            fill = fObj.GetComponent<Image>();
        }

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        private static void FijarAlto(GameObject go, float alto)
        {
            LayoutElement le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
        }

        private static GameObject CrearFilaH(Transform parent, string nombre, float alto, float spacing)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            FijarAlto(go, alto);
            HorizontalLayoutGroup hl = go.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = spacing; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true;
            hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
            return go;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido; tmp.fontSize = size; tmp.fontStyle = style; tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.NoWrap; tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string etiqueta, float ancho, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.minWidth = ancho; le.preferredWidth = ancho; le.flexibleWidth = 0f;
            le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11f, FontStyles.Bold, TextAlignmentOptions.Center);
            txt.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }

        private void CrearBotonFlexible(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f; le.minHeight = alto; le.preferredHeight = alto; le.flexibleHeight = 0f;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>(); btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.rectTransform, 6f, 2f, 6f, 2f);
        }
    }
}
