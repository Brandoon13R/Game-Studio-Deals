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
    /// Interfaz de pantalla completa para el botón "Plantas":
    /// - Pausa el tiempo del juego automáticamente mientras está abierta.
    /// - Dividida en 4 pestañas: Desarrollo, Tester, Diseño y Ciberseguridad.
    /// - Cada oficina muestra un plano visual de sus escritorios (3 / 6 / 9 puestos ocupados o libres)
    ///   y las 3 tarjetas de nivel progresivo (Nv.1 $10M+80PTS, Nv.2 $15M+100PTS, Nv.3 $20M+150PTS).
    /// </summary>
    public class InterfazPlantas : MonoBehaviour
    {
        private class TarjetaNivelOficinaUI
        {
            public int nivel;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtPlazas;
            public TextMeshProUGUI txtDiseno;
            public TextMeshProUGUI txtCosto;
            public Button btnAccion;
            public Image bgBtnAccion;
            public TextMeshProUGUI txtBtnAccion;
        }

        private class CeldaEscritorioUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNumero;
            public TextMeshProUGUI txtOcupante;
            public TextMeshProUGUI txtDetalle;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private PlantasOficinas plantasManager;
        [SerializeField] private Empleados empleadosManager;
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
        private TextMeshProUGUI _txtResumenGlobal;
        private Button _btnIrAEmpleados;
        private Image _bgBtnIrAEmpleados;
        private TextMeshProUGUI _txtBtnIrAEmpleados;
        private Button _btnIrALabID;
        private Image _bgBtnIrALabID;
        private TextMeshProUGUI _txtBtnIrALabID;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        private readonly Button[] _btnsPestana = new Button[5];
        private readonly Image[] _bgsPestana = new Image[5];
        private readonly TextMeshProUGUI[] _txtsPestana = new TextMeshProUGUI[5];

        private Image _bgInfoDept;
        private TextMeshProUGUI _txtDeptTitulo;
        private TextMeshProUGUI _txtDeptDescripcion;
        private TextMeshProUGUI _txtDeptBonoActivo;

        private Image _bgPlanoOficina;
        private TextMeshProUGUI _txtPlanoTitulo;
        private readonly CeldaEscritorioUI[] _escritorios = new CeldaEscritorioUI[9];

        private readonly TarjetaNivelOficinaUI[] _tarjetasNivel = new TarjetaNivelOficinaUI[3];

        private TextMeshProUGUI _txtFeedback;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _estabaPausadoAntes;
        private TimeControlManager.TimeSpeedState _velocidadAntes = TimeControlManager.TimeSpeedState.Speed1x;
        private TipoOficinaPlanta _oficinaActual = TipoOficinaPlanta.Desarrollo;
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
            if (plantasManager != null) plantasManager.OnPlantasActualizadas += RefrescarSiAbierto;
            if (empleadosManager != null) empleadosManager.OnPersonalActualizado += RefrescarSiAbierto;
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
            if (plantasManager != null) plantasManager.OnPlantasActualizadas -= RefrescarSiAbierto;
            if (empleadosManager != null) empleadosManager.OnPersonalActualizado -= RefrescarSiAbierto;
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
            if (esc) CerrarInterfazPlantas();
        }

        private void ResolverReferencias()
        {
            if (plantasManager == null) plantasManager = GetComponent<PlantasOficinas>() ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            if (plantasManager == null) plantasManager = gameObject.AddComponent<PlantasOficinas>();
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = gameObject.AddComponent<Empleados>();
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            if (gameHudController == null) gameHudController = GetComponent<GameHUDController>() ?? FindAnyObjectByType<GameHUDController>(FindObjectsInactive.Include);
        }

        public void AbrirInterfazPlantas(TMP_FontAsset fuenteReferencia = null)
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
            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarTodo();
        }

        public void CerrarInterfazPlantas()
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

        private void HandleThemeApplied(MenuColorTheme theme, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTemaVisual();
        }

        private void RefrescarSiAbierto()
        {
            if (_uiConstruida && _estaAbierto) RefrescarTodo();
        }

        private void OnClickNivel(int nivelObjetivo)
        {
            ResolverReferencias();
            if (plantasManager.DesbloquearOMejorarOficina(_oficinaActual, nivelObjetivo, out string msg))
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

        private void OnClickIrAEmpleados()
        {
            CerrarInterfazPlantas();
            if (gameHudController != null)
            {
                gameHudController.OnStaffActionButtonClicked();
            }
        }

        private void OnClickIrALabID()
        {
            CerrarInterfazPlantas();
            InterfazInvestigacion lab = GetComponent<InterfazInvestigacion>() ?? FindAnyObjectByType<InterfazInvestigacion>(FindObjectsInactive.Include);
            if (lab != null)
            {
                lab.AbrirInterfazInvestigacion(_fuenteUI);
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN DE PANTALLA COMPLETA (4 PESTAÑAS + PLANO + 3 NIVELES)
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PantallaCompletaPlantas", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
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

            GameObject contenido = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(_root.transform, false);
            EstirarRect(contenido.GetComponent<RectTransform>(), 28f, 20f, 28f, 18f);
            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. HEADER
            GameObject header = CrearFilaHorizontal(contenido.transform, "Header", 56f, 12f);
            GameObject hIzq = new GameObject("HeaderIzq", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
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

            _txtMigas = CrearTexto(hIzq.transform, "Migas", "EXPANSIÓN E INSTALACIONES DEL ESTUDIO • 5 DEPARTAMENTOS", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement mLe = _txtMigas.gameObject.AddComponent<LayoutElement>();
            mLe.minHeight = 16f; mLe.preferredHeight = 16f; mLe.flexibleHeight = 0f;
            _txtTitulo = CrearTexto(hIzq.transform, "Titulo", "Plantas y Oficinas del Estudio", 23f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement tLe = _txtTitulo.gameObject.AddComponent<LayoutElement>();
            tLe.minHeight = 30f; tLe.preferredHeight = 30f; tLe.flexibleHeight = 0f;

            _txtResumenGlobal = CrearTexto(header.transform, "ResumenGlobal", "", 13f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement rgLe = _txtResumenGlobal.gameObject.AddComponent<LayoutElement>();
            rgLe.preferredWidth = 360f; rgLe.minHeight = 36f; rgLe.preferredHeight = 36f; rgLe.flexibleHeight = 0f;

            CrearBoton(header.transform, "BtnLabID", "LABORATORIO I+D", 160f, 38f, OnClickIrALabID,
                out _btnIrALabID, out _bgBtnIrALabID, out _txtBtnIrALabID);
            CrearBoton(header.transform, "BtnEmpleados", "CONTRATAR PERSONAL  →", 200f, 38f, OnClickIrAEmpleados,
                out _btnIrAEmpleados, out _bgBtnIrAEmpleados, out _txtBtnIrAEmpleados);
            CrearBoton(header.transform, "BtnCerrar", "VOLVER AL JUEGO (ESC)", 190f, 38f, CerrarInterfazPlantas,
                out _btnCerrar, out _bgBtnCerrar, out _txtBtnCerrar);

            // 2. BARRA DE 5 PESTAÑAS (DESARROLLO | TESTER | DISEÑO | CIBERSEGURIDAD | INVESTIGACIÓN)
            GameObject barraTabs = CrearFilaHorizontal(contenido.transform, "Barra5Pestanas", 42f, 8f);
            string[] nombresTabs = { "1. DESARROLLO", "2. TESTER", "3. DISEÑO", "4. CIBERSEGURIDAD", "5. INVESTIGACIÓN I+D" };
            for (int i = 0; i < 5; i++)
            {
                TipoOficinaPlanta cap = (TipoOficinaPlanta)i;
                CrearBotonFlexible(barraTabs.transform, $"Tab_{cap}", nombresTabs[i], 42f, () =>
                {
                    _oficinaActual = cap;
                    _mensajeFeedback = "";
                    RefrescarTodo();
                }, out _btnsPestana[i], out _bgsPestana[i], out _txtsPestana[i]);
            }

            // 3. BANNER INFORMATIVO DEL DEPARTAMENTO
            GameObject infoDept = new GameObject("BannerDepartamento", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            infoDept.transform.SetParent(contenido.transform, false);
            LayoutElement infoDeptLe = infoDept.GetComponent<LayoutElement>();
            infoDeptLe.minHeight = 68f;
            infoDeptLe.preferredHeight = 68f;
            infoDeptLe.flexibleHeight = 0f;
            _bgInfoDept = infoDept.GetComponent<Image>();
            VerticalLayoutGroup dv = infoDept.GetComponent<VerticalLayoutGroup>();
            dv.padding = new RectOffset(18, 18, 10, 10);
            dv.spacing = 4f;
            dv.childControlWidth = true;
            dv.childControlHeight = true;
            dv.childForceExpandWidth = true;
            dv.childForceExpandHeight = false;

            GameObject dTop = CrearFilaHorizontal(infoDept.transform, "DeptTop", 22f, 10f);
            _txtDeptTitulo = CrearTexto(dTop.transform, "DeptTit", "Oficina de Desarrollo", 16f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement dtLe = _txtDeptTitulo.gameObject.AddComponent<LayoutElement>();
            dtLe.flexibleWidth = 1f; dtLe.minHeight = 22f; dtLe.preferredHeight = 22f; dtLe.flexibleHeight = 0f;
            _txtDeptBonoActivo = CrearTexto(dTop.transform, "DeptBono", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement dbLe = _txtDeptBonoActivo.gameObject.AddComponent<LayoutElement>();
            dbLe.preferredWidth = 480f; dbLe.minHeight = 22f; dbLe.preferredHeight = 22f; dbLe.flexibleHeight = 0f;

            _txtDeptDescripcion = CrearTexto(infoDept.transform, "DeptDesc", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left);
            _txtDeptDescripcion.textWrappingMode = TextWrappingModes.Normal;
            LayoutElement ddLe = _txtDeptDescripcion.gameObject.AddComponent<LayoutElement>();
            ddLe.minHeight = 22f; ddLe.preferredHeight = 22f; ddLe.flexibleHeight = 0f;

            // 4. CUERPO CENTRAL (IZQ: PLANO DE 9 ESCRITORIOS | DER: 3 TARJETAS DE NIVEL)
            GameObject cuerpo = CrearFilaHorizontal(contenido.transform, "CuerpoPrincipal", 420f, 16f);
            LayoutElement cuerpoLe = cuerpo.GetComponent<LayoutElement>();
            cuerpoLe.minHeight = 320f;
            cuerpoLe.preferredHeight = -1f;
            cuerpoLe.flexibleHeight = 1f;
            cuerpo.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;

            // Columna Izquierda: Plano visual de escritorios (3x3 = 9 plazas)
            GameObject plano = new GameObject("PlanoOficina", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            plano.transform.SetParent(cuerpo.transform, false);
            plano.GetComponent<LayoutElement>().flexibleWidth = 1.15f;
            _bgPlanoOficina = plano.GetComponent<Image>();
            VerticalLayoutGroup pv = plano.GetComponent<VerticalLayoutGroup>();
            pv.padding = new RectOffset(16, 16, 14, 14);
            pv.spacing = 10f;
            pv.childControlWidth = true;
            pv.childControlHeight = true;
            pv.childForceExpandWidth = true;
            pv.childForceExpandHeight = false;

            _txtPlanoTitulo = CrearTexto(plano.transform, "PlanoTit", "DISEÑO DE PLANTA • ESCRITORIOS (0 / 0)", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement ptLe = _txtPlanoTitulo.gameObject.AddComponent<LayoutElement>();
            ptLe.minHeight = 22f; ptLe.preferredHeight = 22f; ptLe.flexibleHeight = 0f;

            // 3 filas de 3 escritorios (Fila 1 = Nivel 1, Fila 2 = Nivel 2, Fila 3 = Nivel 3)
            for (int r = 0; r < 3; r++)
            {
                GameObject filaEsc = CrearFilaHorizontal(plano.transform, $"FilaEscritorios_Nv{r + 1}", 105f, 10f);
                LayoutElement feLe = filaEsc.GetComponent<LayoutElement>();
                feLe.minHeight = 84f;
                feLe.preferredHeight = -1f;
                feLe.flexibleHeight = 1f;
                filaEsc.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
                for (int c = 0; c < 3; c++)
                {
                    int idx = r * 3 + c;
                    _escritorios[idx] = CrearCeldaEscritorio(filaEsc.transform, idx + 1, r + 1);
                }
            }

            // Columna Derecha: 3 Niveles de Desbloqueo / Mejora
            GameObject colNiveles = new GameObject("ColumnaNiveles", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            colNiveles.transform.SetParent(cuerpo.transform, false);
            colNiveles.GetComponent<LayoutElement>().flexibleWidth = 0.85f;
            VerticalLayoutGroup nv = colNiveles.GetComponent<VerticalLayoutGroup>();
            nv.spacing = 12f;
            nv.childControlWidth = true;
            nv.childControlHeight = true;
            nv.childForceExpandWidth = true;
            nv.childForceExpandHeight = true;

            for (int lvl = 1; lvl <= 3; lvl++)
            {
                _tarjetasNivel[lvl - 1] = CrearTarjetaNivel(colNiveles.transform, lvl);
            }

            // 5. FOOTER FEEDBACK
            _txtFeedback = CrearTexto(contenido.transform, "Feedback", "", 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement fbLe = _txtFeedback.gameObject.AddComponent<LayoutElement>();
            fbLe.minHeight = 22f; fbLe.preferredHeight = 22f; fbLe.flexibleHeight = 0f;
        }

        private CeldaEscritorioUI CrearCeldaEscritorio(Transform parent, int numeroPuesto, int nivelRequerido)
        {
            var ui = new CeldaEscritorioUI();
            GameObject card = new GameObject($"Escritorio_{numeroPuesto}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            card.GetComponent<LayoutElement>().flexibleWidth = 1f;
            ui.fondo = card.GetComponent<Image>();

            GameObject topStrip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            topStrip.transform.SetParent(card.transform, false);
            RectTransform rt = topStrip.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, 4f);
            ui.franja = topStrip.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 10f, 10f, 10f, 8f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 4f;
            v.childAlignment = TextAnchor.MiddleCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;

            ui.txtNumero = CrearTexto(inner.transform, "Num", $"ESCRITORIO #{numeroPuesto} • NV.{nivelRequerido}", 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtOcupante = CrearTexto(inner.transform, "Ocupante", "BLOQUEADO", 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            ui.txtDetalle = CrearTexto(inner.transform, "Detalle", "", 10.5f, FontStyles.Normal, TextAlignmentOptions.Center);

            return ui;
        }

        private TarjetaNivelOficinaUI CrearTarjetaNivel(Transform parent, int nivel)
        {
            var ui = new TarjetaNivelOficinaUI { nivel = nivel };
            GameObject card = new GameObject($"TarjetaNivel_{nivel}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            card.GetComponent<LayoutElement>().flexibleHeight = 1f;
            ui.fondo = card.GetComponent<Image>();

            GameObject franja = new GameObject("FranjaIzq", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fr = franja.GetComponent<RectTransform>();
            fr.anchorMin = new Vector2(0f, 0f);
            fr.anchorMax = new Vector2(0f, 1f);
            fr.pivot = new Vector2(0f, 0.5f);
            fr.sizeDelta = new Vector2(5f, 0f);
            ui.franja = franja.GetComponent<Image>();
            ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 16f, 12f, 14f, 12f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 5f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandHeight = false;

            GameObject top = CrearFilaHorizontal(inner.transform, "Top", 24f, 8f);
            ui.txtTitulo = CrearTexto(top.transform, "Tit", $"OFICINA NIVEL {nivel}", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            ui.txtPlazas = CrearTexto(top.transform, "Plazas", $"Máx. {PlantasOficinas.ObtenerCapacidadPorNivel(nivel)} empleados", 12.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            ui.txtPlazas.gameObject.AddComponent<LayoutElement>().preferredWidth = 160f;

            ui.txtDiseno = CrearTexto(inner.transform, "Diseno", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            ui.txtDiseno.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            PlantasOficinas.ObtenerCostoNivel(nivel, out long usd, out _);
            ui.txtCosto = CrearTexto(inner.transform, "Costo", $"Costo: ${usd:N0} USD", 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            ui.txtCosto.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            int capLvl = nivel;
            CrearBotonFlexible(inner.transform, "BtnDesbloquear", $"DESBLOQUEAR NIVEL {nivel}", 34f, () => OnClickNivel(capLvl),
                out ui.btnAccion, out ui.bgBtnAccion, out ui.txtBtnAccion);

            return ui;
        }

        // =====================================================================
        // REFRESCO DE DATOS Y TEMA VISUAL
        // =====================================================================

        private void RefrescarTodo()
        {
            if (!_uiConstruida) return;
            ResolverReferencias();

            long usd = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            int totalEmp = empleadosManager != null ? empleadosManager.TotalContratados : 0;
            int capTotal = plantasManager != null ? plantasManager.CapacidadTotalEstudio : 0;

            _txtResumenGlobal.text = $"${usd:N0} USD  •  Personal: {totalEmp}/{capTotal}";

            // Etiquetas de las 5 pestañas con nivel actual
            for (int i = 0; i < 5; i++)
            {
                TipoOficinaPlanta of = (TipoOficinaPlanta)i;
                int nv = plantasManager.ObtenerNivelOficina(of);
                RolEmpleado rol = PlantasOficinas.ObtenerRolPorOficina(of);
                int empDept = empleadosManager.ContarEmpleadosPorRol(rol);
                int capDept = plantasManager.ObtenerCapacidadOficina(of);
                string estadoTab = nv == 0 ? "BLOQ." : $"NV.{nv} ({empDept}/{capDept})";
                string etiquetaCorta = of == TipoOficinaPlanta.Investigacion ? "I+D" : PlantasOficinas.ObtenerNombreOficina(of).ToUpperInvariant();
                _txtsPestana[i].text = $"{etiquetaCorta} • {estadoTab}";
            }

            // Datos de la pestaña seleccionada
            int nivelActual = plantasManager.ObtenerNivelOficina(_oficinaActual);
            int capActual = plantasManager.ObtenerCapacidadOficina(_oficinaActual);
            RolEmpleado rolActual = PlantasOficinas.ObtenerRolPorOficina(_oficinaActual);
            List<Trabajadores> empLista = empleadosManager.ObtenerEmpleadosPorRol(rolActual);

            _txtDeptTitulo.text = $"Oficina de {PlantasOficinas.ObtenerNombreOficina(_oficinaActual)}  —  " +
                                  (nivelActual == 0 ? "SIN DESBLOQUEAR" : $"NIVEL {nivelActual} ({empLista.Count}/{capActual} empleados)");
            _txtDeptDescripcion.text = PlantasOficinas.ObtenerDescripcionOficina(_oficinaActual);
            _txtDeptBonoActivo.text = ConstruirTextoBonoDepartamento(_oficinaActual);

            _txtPlanoTitulo.text = nivelActual == 0
                ? $"PLANO DE {PlantasOficinas.ObtenerNombreOficina(_oficinaActual).ToUpperInvariant()}  •  DESBLOQUEA EL NIVEL 1 PARA HABILITAR LOS PRIMEROS 3 ESCRITORIOS"
                : $"{PlantasOficinas.ObtenerNombreDisenoNivel(_oficinaActual, nivelActual).ToUpperInvariant()}  •  OCUPADOS: {empLista.Count} / {capActual}";

            // 9 escritorios en el plano
            for (int i = 0; i < 9; i++)
            {
                CeldaEscritorioUI esc = _escritorios[i];
                int nivelPuesto = (i / 3) + 1;
                bool desbloqueado = i < capActual;

                if (!desbloqueado)
                {
                    esc.txtOcupante.text = "BLOQUEADO";
                    esc.txtDetalle.text = $"Requiere Oficina Nv. {nivelPuesto}";
                }
                else if (i < empLista.Count)
                {
                    Trabajadores t = empLista[i];
                    esc.txtOcupante.text = t.nombreCompleto;
                    esc.txtDetalle.text = $"{t.NombreHabilidad1}: {t.ValorHabilidad1} • {t.NombreHabilidad2}: {t.ValorHabilidad2} • ${t.sueldoMensual:N0}/m";
                }
                else
                {
                    esc.txtOcupante.text = "ESCRITORIO LIBRE";
                    esc.txtDetalle.text = $"Disponible para {PlantasOficinas.ObtenerNombreRol(rolActual)}";
                }
            }

            // 3 Tarjetas de Nivel
            for (int lvl = 1; lvl <= 3; lvl++)
            {
                TarjetaNivelOficinaUI card = _tarjetasNivel[lvl - 1];
                card.txtDiseno.text = PlantasOficinas.ObtenerNombreDisenoNivel(_oficinaActual, lvl);
                bool yaDesbloqueado = nivelActual >= lvl;
                bool puede = plantasManager.PuedeDesbloquearOMejorarNivel(_oficinaActual, lvl, out string motivo);

                card.btnAccion.interactable = !yaDesbloqueado && puede;
                if (yaDesbloqueado)
                {
                    card.txtBtnAccion.text = $"NIVEL {lvl} DESBLOQUEADO ✓";
                }
                else if (puede)
                {
                    card.txtBtnAccion.text = lvl == 1 ? "DESBLOQUEAR OFICINA (NIVEL 1)" : $"MEJORAR A NIVEL {lvl}";
                }
                else
                {
                    card.txtBtnAccion.text = motivo;
                }
            }

            _txtFeedback.text = _mensajeFeedback;
            AplicarTemaVisual();
        }

        private string ConstruirTextoBonoDepartamento(TipoOficinaPlanta of)
        {
            if (empleadosManager == null) return "";
            return of switch
            {
                TipoOficinaPlanta.Desarrollo =>
                    $"Bono actual: +{empleadosManager.ObtenerBonoTecnologiaProgramadores01() * 100f:0}% Tecnol. • -{empleadosManager.ObtenerReduccionSemanasPorVelocidadPorcentaje():0.#}% Semanas",
                TipoOficinaPlanta.Tester =>
                    $"Bono actual: -{empleadosManager.ObtenerReduccionBugsTesters01() * 100f:0}% Bugs • Nivel QA {empleadosManager.ObtenerNivelQATesters()}/5",
                TipoOficinaPlanta.Diseno =>
                    $"Bono actual: +{empleadosManager.ObtenerBonoDisenoDisenadores01() * 100f:0}% Diseño • Ritmo burbujas x{empleadosManager.ObtenerFactorVelocidadAcumulacionPuntos():0.00}",
                TipoOficinaPlanta.Ciberseguridad =>
                    $"Defensa: -{empleadosManager.ObtenerFactorDefensaCiberseguridad01() * 72f:0}% riesgo hackeo • Respuesta: -{empleadosManager.ObtenerFactorRespuestaCiberseguridad01() * 72f:0}% pérdidas",
                TipoOficinaPlanta.Investigacion =>
                    $"Bono I+D: +{empleadosManager.ObtenerBonoVelocidadInvestigadores():0.00}x velocidad • -{empleadosManager.ObtenerReduccionCostoInvestigacion01() * 100f:0}% costo USD",
                _ => ""
            };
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
            _txtResumenGlobal.color = p.moneyGoldAccentColor;

            _bgBtnIrALabID.color = new Color(0.55f, 0.36f, 0.96f, 1f);
            _txtBtnIrALabID.color = Color.white;
            _bgBtnIrAEmpleados.color = acento;
            _txtBtnIrAEmpleados.color = txtAcento;
            _bgBtnCerrar.color = cardOpaca;
            _txtBtnCerrar.color = txtCard;

            for (int i = 0; i < 5; i++)
            {
                bool activa = (TipoOficinaPlanta)i == _oficinaActual;
                _bgsPestana[i].color = activa ? acento : surfOpaca;
                _txtsPestana[i].color = activa ? txtAcento : txtSurf;
            }

            _bgInfoDept.color = surfOpaca;
            _txtDeptTitulo.color = txtSurf;
            _txtDeptDescripcion.color = txtMuted;
            _txtDeptBonoActivo.color = PotenciaGraficaHardware.ColorVerde;

            _bgPlanoOficina.color = surfOpaca;
            _txtPlanoTitulo.color = acento;

            int capActual = plantasManager.ObtenerCapacidadOficina(_oficinaActual);
            RolEmpleado rolActual = PlantasOficinas.ObtenerRolPorOficina(_oficinaActual);
            int ocupados = empleadosManager.ContarEmpleadosPorRol(rolActual);

            for (int i = 0; i < 9; i++)
            {
                CeldaEscritorioUI esc = _escritorios[i];
                bool desb = i < capActual;
                bool ocup = desb && i < ocupados;

                if (ocup)
                {
                    esc.fondo.color = Color.Lerp(cardOpaca, acento, 0.22f);
                    esc.franja.color = PotenciaGraficaHardware.ColorVerde;
                    esc.txtOcupante.color = MenuThemeController.ObtenerTextoContrastado(esc.fondo.color);
                    esc.txtDetalle.color = txtMuted;
                }
                else if (desb)
                {
                    esc.fondo.color = cardOpaca;
                    esc.franja.color = acento;
                    esc.txtOcupante.color = acento;
                    esc.txtDetalle.color = txtMuted;
                }
                else
                {
                    esc.fondo.color = new Color(fondoOpaco.r, fondoOpaco.g, fondoOpaco.b, 0.88f);
                    esc.franja.color = new Color(0.5f, 0.5f, 0.5f, 0.35f);
                    esc.txtOcupante.color = txtMuted;
                    esc.txtDetalle.color = txtMuted;
                }
                esc.txtNumero.color = txtMuted;
            }

            int nivelActual = plantasManager.ObtenerNivelOficina(_oficinaActual);
            for (int i = 0; i < 3; i++)
            {
                TarjetaNivelOficinaUI c = _tarjetasNivel[i];
                bool desb = nivelActual >= c.nivel;
                c.fondo.color = desb ? Color.Lerp(surfOpaca, PotenciaGraficaHardware.ColorVerde, 0.14f) : surfOpaca;
                c.franja.color = desb ? PotenciaGraficaHardware.ColorVerde : (c.btnAccion.interactable ? acento : new Color(0.5f, 0.5f, 0.5f, 0.4f));
                c.txtTitulo.color = MenuThemeController.ObtenerTextoContrastado(c.fondo.color);
                c.txtPlazas.color = acento;
                c.txtDiseno.color = txtMuted;
                c.txtCosto.color = p.moneyGoldAccentColor;

                if (desb)
                {
                    c.bgBtnAccion.color = PotenciaGraficaHardware.ColorVerde;
                }
                else
                {
                    c.bgBtnAccion.color = c.btnAccion.interactable ? acento : cardOpaca;
                }
                c.txtBtnAccion.color = MenuThemeController.ObtenerTextoContrastado(c.bgBtnAccion.color);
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
