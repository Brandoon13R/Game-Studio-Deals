using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Controla la cámara isométrica del estudio 3D (PC y Móvil):
    /// - Amplía farClipPlane a 140 para visualizar el campus expandido sin recortes.
    /// - Permite moverse suavemente por las salas (arrastrar mouse o 1 dedo en móvil) y hacer zoom (rueda / pellizco).
    /// - Muestra una barra discreta de salto rápido (Todo | CEO | Dev | QA | Diseño | Ciber)
    ///   únicamente cuando el jugador ha desbloqueado al menos 1 oficina adicional.
    /// </summary>
    public class CamaraEstudio3D : MonoBehaviour
    {
        public enum VistaCamaraEstudio
        {
            CEO = 0,
            VistaGeneral = 1,
            Desarrollo = 2,
            Tester = 3,
            Diseno = 4,
            Ciberseguridad = 5,
            Investigacion = 6
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private Camera camaraPrincipal;
        [SerializeField] private Oficinas3DManager oficinas3DManager;
        [SerializeField] private PlantasOficinas plantasManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private MenuThemeController themeController;

        [Header("Límites de Zoom (FOV Isométrico)")]
        [SerializeField] private float fovMinimo = 14f;
        [SerializeField] private float fovPorDefecto = 20f;
        [SerializeField] private float fovMaximo = 44f;
        [SerializeField] private float velocidadSuavizado = 8f;

        private Vector3 _offsetCamaraBase = new Vector3(-10.54195f, 11.21909f, -10.541948f);
        private Vector3 _objetivoFocoActual = new Vector3(0f, 0.55f, 0f);
        private Vector3 _objetivoFocoDeseado = new Vector3(0f, 0.55f, 0f);
        private float _fovDeseado = 20f;
        private bool _camaraInicializada;
        private bool _arrastrando;
        private Vector2 _ultimaPosPuntero;
        private float _ultimaDistanciaPinch;

        // Barra discreta de salto rápido (7 botones: Todo | CEO | Dev | QA | Diseño | Ciber | I+D)
        private GameObject _barraRoot;
        private Image _bgBarra;
        private readonly Button[] _botonesVista = new Button[7];
        private readonly Image[] _bgsVista = new Image[7];
        private readonly TextMeshProUGUI[] _txtsVista = new TextMeshProUGUI[7];
        private VistaCamaraEstudio _vistaActiva = VistaCamaraEstudio.CEO;
        private bool _uiConstruida;
        private TMP_FontAsset _fuenteUI;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void Start()
        {
            ResolverReferencias();
            InicializarCamaraSiFalta();
            SuscribirEventos();
            RefrescarBarraSaltoRapido();
        }

        private void OnDisable()
        {
            if (plantasManager != null) plantasManager.OnPlantasActualizadas -= HandleCampusCambiado;
            if (oficinas3DManager != null) oficinas3DManager.OnCampus3DActualizado -= HandleCampusCambiado;
            if (themeController != null) themeController.OnThemeApplied -= HandleTemaAplicado;
        }

        private void ResolverReferencias()
        {
            if (camaraPrincipal == null) camaraPrincipal = Camera.main;
            if (oficinas3DManager == null) oficinas3DManager = GetComponent<Oficinas3DManager>() ?? FindAnyObjectByType<Oficinas3DManager>(FindObjectsInactive.Include);
            if (plantasManager == null) plantasManager = GetComponent<PlantasOficinas>() ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        private void SuscribirEventos()
        {
            if (plantasManager != null)
            {
                plantasManager.OnPlantasActualizadas -= HandleCampusCambiado;
                plantasManager.OnPlantasActualizadas += HandleCampusCambiado;
            }
            if (oficinas3DManager != null)
            {
                oficinas3DManager.OnCampus3DActualizado -= HandleCampusCambiado;
                oficinas3DManager.OnCampus3DActualizado += HandleCampusCambiado;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleTemaAplicado;
                themeController.OnThemeApplied += HandleTemaAplicado;
            }
        }

        private void InicializarCamaraSiFalta()
        {
            if (_camaraInicializada) return;
            if (camaraPrincipal == null) camaraPrincipal = Camera.main;
            if (camaraPrincipal == null) return;

            camaraPrincipal.farClipPlane = Mathf.Max(camaraPrincipal.farClipPlane, 140f);
            fovPorDefecto = camaraPrincipal.fieldOfView > 5f ? camaraPrincipal.fieldOfView : 20f;
            _fovDeseado = fovPorDefecto;

            Vector3 focoInicial = oficinas3DManager != null ? oficinas3DManager.CentroOficinaCEO : new Vector3(0f, 0.45f, 0f);
            _offsetCamaraBase = camaraPrincipal.transform.position - focoInicial;
            _objetivoFocoActual = focoInicial;
            _objetivoFocoDeseado = focoInicial;
            _camaraInicializada = true;
        }

        private void HandleCampusCambiado()
        {
            RefrescarBarraSaltoRapido();
        }

        private void HandleTemaAplicado(MenuColorTheme t, int idx)
        {
            if (_uiConstruida) AplicarTemaBarra();
        }

        private void Update()
        {
            InicializarCamaraSiFalta();
            if (!_camaraInicializada || camaraPrincipal == null) return;

            bool hudActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            bool modalAbierto = HayAlgunModalAbierto();
            bool mostrarBarra = hudActivo && !modalAbierto && plantasManager != null && plantasManager.TieneAlgunaOficinaDesbloqueada;
            if (_barraRoot != null && _barraRoot.activeSelf != mostrarBarra)
            {
                _barraRoot.SetActive(mostrarBarra);
            }

            if (mostrarBarra)
            {
                ProcesarEntradaPanYZoom();
            }
            else
            {
                _arrastrando = false;
            }

            // Limitar foco a los límites reales del campus desbloqueado
            if (oficinas3DManager != null)
            {
                Bounds lim = oficinas3DManager.ObtenerLimitesCampusMundo();
                _objetivoFocoDeseado.x = Mathf.Clamp(_objetivoFocoDeseado.x, lim.min.x, lim.max.x);
                _objetivoFocoDeseado.z = Mathf.Clamp(_objetivoFocoDeseado.z, lim.min.z, lim.max.z);
                _objetivoFocoDeseado.y = oficinas3DManager.CentroOficinaCEO.y;
            }

            float dt = Time.unscaledDeltaTime;
            float lerpT = 1f - Mathf.Exp(-velocidadSuavizado * dt);
            _objetivoFocoActual = Vector3.Lerp(_objetivoFocoActual, _objetivoFocoDeseado, lerpT);
            camaraPrincipal.fieldOfView = Mathf.Lerp(camaraPrincipal.fieldOfView, _fovDeseado, lerpT);

            // Al alejar mucho (Vista General), retrocedemos el offset para que quepan las 5 salas espaciadas sin recortes
            float factorDist = Mathf.Lerp(1f, 1.90f, Mathf.InverseLerp(fovPorDefecto, fovMaximo, camaraPrincipal.fieldOfView));
            camaraPrincipal.transform.position = _objetivoFocoActual + (_offsetCamaraBase * factorDist);
        }

        private static int _ultimoFrameCheckModal = -1;
        private static bool _cacheModalAbierto;

        /// <summary>
        /// Indica si existe algún modal de pantalla completa abierto (cacheado 1 vez por frame).
        /// Lo usan la cámara 3D, las burbujas flotantes, el panel de desarrollo y la gráfica de ventas
        /// para no solaparse nunca por encima de las ventanas de gestión.
        /// </summary>
        public static bool HayAlgunModalAbierto()
        {
            int frame = Time.frameCount;
            if (_ultimoFrameCheckModal == frame) return _cacheModalAbierto;
            _ultimoFrameCheckModal = frame;
            _cacheModalAbierto = EvaluarAlgunModalAbierto();
            return _cacheModalAbierto;
        }

        private static bool EvaluarAlgunModalAbierto()
        {
            GameHUDController hud = FindAnyObjectByType<GameHUDController>();
            if (hud != null && hud.IsFeatureModalOpen) return true;

            TematicasJuegos tem = FindAnyObjectByType<TematicasJuegos>();
            if (tem != null && tem.EstaAbierto) return true;

            GenerosJuegos gen = FindAnyObjectByType<GenerosJuegos>();
            if (gen != null && gen.EstaAbierto) return true;

            InterfazDimensionVisual dim = FindAnyObjectByType<InterfazDimensionVisual>();
            if (dim != null && dim.EstaAbierto) return true;

            InterfazNombreJuego nom = FindAnyObjectByType<InterfazNombreJuego>();
            if (nom != null && nom.EstaAbierto) return true;

            InterfazMenuProyectos menuP = FindAnyObjectByType<InterfazMenuProyectos>();
            if (menuP != null && menuP.EstaAbierto) return true;

            InterfazProduccionAvanzada prod = FindAnyObjectByType<InterfazProduccionAvanzada>();
            if (prod != null && prod.EstaAbierto) return true;

            InterfazEtapaLanzamiento lanz = FindAnyObjectByType<InterfazEtapaLanzamiento>();
            if (lanz != null && lanz.EstaAbierto) return true;

            InterfazMotoresGraficos mot = FindAnyObjectByType<InterfazMotoresGraficos>();
            if (mot != null && mot.EstaAbierto) return true;

            InterfazPlantas pl = FindAnyObjectByType<InterfazPlantas>();
            if (pl != null && pl.EstaAbierto) return true;

            InterfazEmpleados emp = FindAnyObjectByType<InterfazEmpleados>();
            if (emp != null && emp.EstaAbierto) return true;

            InterfazExclusividades excl = FindAnyObjectByType<InterfazExclusividades>();
            if (excl != null && excl.EstaAbierto) return true;

            InterfazEstadisticasEstudio est = FindAnyObjectByType<InterfazEstadisticasEstudio>();
            if (est != null && est.EstaAbierto) return true;

            InterfazInvestigacion inv = FindAnyObjectByType<InterfazInvestigacion>();
            if (inv != null && inv.EstaAbierto) return true;

            InterfazPortJuego port = FindAnyObjectByType<InterfazPortJuego>();
            if (port != null && port.EstaAbierto) return true;

            InterfazSelectorSagaRemake saga = FindAnyObjectByType<InterfazSelectorSagaRemake>();
            if (saga != null && saga.EstaAbierto) return true;

            InterfazActualizarJuegos actPost = FindAnyObjectByType<InterfazActualizarJuegos>();
            if (actPost != null && actPost.EstaAbierto) return true;

            InterfazMarketingYOfertas mktOf = FindAnyObjectByType<InterfazMarketingYOfertas>();
            if (mktOf != null && mktOf.EstaAbierto) return true;

            InterfazPresentacionEvento presEvt = FindAnyObjectByType<InterfazPresentacionEvento>();
            if (presEvt != null && presEvt.EstaAbierto) return true;

            InterfazAnuncios an = FindAnyObjectByType<InterfazAnuncios>();
            if (an != null && an.EstaAbierto) return true;

            InterfazResenasLanzamiento res = FindAnyObjectByType<InterfazResenasLanzamiento>();
            if (res != null && res.EstaAbierto) return true;

            InterfazGalaGoty goty = FindAnyObjectByType<InterfazGalaGoty>();
            if (goty != null && goty.EstaAbierto) return true;

            InterfazAlertaLanzamientoConsolas alerta = FindAnyObjectByType<InterfazAlertaLanzamientoConsolas>();
            if (alerta != null && alerta.EstaAbierto) return true;

            InterfazEventosCiberseguridad ciber = FindAnyObjectByType<InterfazEventosCiberseguridad>();
            if (ciber != null && ciber.EstaAbierto) return true;

            return false;
        }

        private void ProcesarEntradaPanYZoom()
        {
            bool sobreUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

#if ENABLE_INPUT_SYSTEM
            // Zoom con rueda del ratón
            if (Mouse.current != null && !sobreUI)
            {
                float scroll = Mouse.current.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    _fovDeseado = Mathf.Clamp(_fovDeseado - Mathf.Sign(scroll) * 2.2f, fovMinimo, fovMaximo);
                }

                bool botonArrastre = Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed || Mouse.current.middleButton.isPressed;
                bool inicioArrastre = Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.middleButton.wasPressedThisFrame;

                if (inicioArrastre && !sobreUI)
                {
                    _arrastrando = true;
                    _ultimaPosPuntero = Mouse.current.position.ReadValue();
                }
                else if (!botonArrastre)
                {
                    _arrastrando = false;
                }

                if (_arrastrando && botonArrastre)
                {
                    Vector2 actual = Mouse.current.position.ReadValue();
                    Vector2 delta = actual - _ultimaPosPuntero;
                    _ultimaPosPuntero = actual;
                    AplicarDesplazamientoPan(delta);
                }
            }

            // Soporte táctil móvil (1 dedo = Pan, 2 dedos = Pinch Zoom)
            if (Touchscreen.current != null)
            {
                var t0 = Touchscreen.current.touches[0];
                var t1 = Touchscreen.current.touches[1];
                bool p0 = t0.press.isPressed;
                bool p1 = t1.press.isPressed;

                if (p0 && p1)
                {
                    _arrastrando = false;
                    float dist = Vector2.Distance(t0.position.ReadValue(), t1.position.ReadValue());
                    if (_ultimaDistanciaPinch > 1f)
                    {
                        float diff = dist - _ultimaDistanciaPinch;
                        _fovDeseado = Mathf.Clamp(_fovDeseado - (diff * 0.045f), fovMinimo, fovMaximo);
                    }
                    _ultimaDistanciaPinch = dist;
                }
                else
                {
                    _ultimaDistanciaPinch = 0f;
                    if (p0 && !sobreUI)
                    {
                        Vector2 delta = t0.delta.ReadValue();
                        if (delta.sqrMagnitude > 0.1f)
                        {
                            AplicarDesplazamientoPan(delta);
                        }
                    }
                }
            }
#else
            if (!sobreUI)
            {
                float scroll = Input.mouseScrollDelta.y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    _fovDeseado = Mathf.Clamp(_fovDeseado - Mathf.Sign(scroll) * 2.2f, fovMinimo, fovMaximo);
                }
            }

            if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) && !sobreUI)
            {
                _arrastrando = true;
                _ultimaPosPuntero = Input.mousePosition;
            }
            else if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
            {
                _arrastrando = false;
            }

            if (_arrastrando)
            {
                Vector2 actual = Input.mousePosition;
                Vector2 delta = actual - _ultimaPosPuntero;
                _ultimaPosPuntero = actual;
                AplicarDesplazamientoPan(delta);
            }
#endif
        }

        private void AplicarDesplazamientoPan(Vector2 deltaPixeles)
        {
            if (camaraPrincipal == null || deltaPixeles.sqrMagnitude < 0.01f) return;

            // Proyectar los ejes derecha/adelante de la cámara isométrica sobre el plano XZ
            Vector3 right = camaraPrincipal.transform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 forward = camaraPrincipal.transform.forward;
            forward.y = 0f;
            forward.Normalize();

            float sensibilidad = 0.016f * (_fovDeseado / 20f);
            _objetivoFocoDeseado -= (right * deltaPixeles.x + forward * deltaPixeles.y) * sensibilidad;
        }

        public void EnfocarVista(VistaCamaraEstudio vista)
        {
            ResolverReferencias();
            InicializarCamaraSiFalta();
            _vistaActiva = vista;

            switch (vista)
            {
                case VistaCamaraEstudio.VistaGeneral:
                    if (oficinas3DManager != null)
                    {
                        Bounds b = oficinas3DManager.ObtenerLimitesCampusMundo();
                        _objetivoFocoDeseado = new Vector3(b.center.x, oficinas3DManager.CentroOficinaCEO.y, b.center.z);
                    }
                    _fovDeseado = 38f;
                    break;

                case VistaCamaraEstudio.CEO:
                    _objetivoFocoDeseado = oficinas3DManager != null ? oficinas3DManager.CentroOficinaCEO : new Vector3(0f, 0.45f, 0f);
                    _fovDeseado = fovPorDefecto;
                    break;

                case VistaCamaraEstudio.Desarrollo:
                    EnfocarOficinaEspecifica(TipoOficinaPlanta.Desarrollo);
                    break;
                case VistaCamaraEstudio.Tester:
                    EnfocarOficinaEspecifica(TipoOficinaPlanta.Tester);
                    break;
                case VistaCamaraEstudio.Diseno:
                    EnfocarOficinaEspecifica(TipoOficinaPlanta.Diseno);
                    break;
                case VistaCamaraEstudio.Ciberseguridad:
                    EnfocarOficinaEspecifica(TipoOficinaPlanta.Ciberseguridad);
                    break;
                case VistaCamaraEstudio.Investigacion:
                    EnfocarOficinaEspecifica(TipoOficinaPlanta.Investigacion);
                    break;
            }

            if (_uiConstruida) AplicarTemaBarra();
        }

        private void EnfocarOficinaEspecifica(TipoOficinaPlanta tipo)
        {
            if (oficinas3DManager != null && oficinas3DManager.TryObtenerCentroSala(tipo, out Vector3 centro))
            {
                _objetivoFocoDeseado = centro;
                _fovDeseado = 22f;
            }
        }

        // =====================================================================
        // BARRA DISCRETA DE SALTO RÁPIDO ENTRE SALAS (SOLO SI HAY OFICINAS)
        // =====================================================================

        private void RefrescarBarraSaltoRapido()
        {
            ResolverReferencias();
            if (!_uiConstruida)
            {
                ConstruirBarraSaltoRapido();
                _uiConstruida = true;
            }
            if (_barraRoot == null) return;

            bool mostrar = (studioHudController == null || studioHudController.gameObject.activeInHierarchy) &&
                           !HayAlgunModalAbierto() &&
                           plantasManager != null && plantasManager.TieneAlgunaOficinaDesbloqueada;
            _barraRoot.SetActive(mostrar);
            if (!mostrar) return;

            // Mostrar solo los botones de oficinas ya desbloqueadas (+ TODO y CEO)
            _botonesVista[0].gameObject.SetActive(true); // TODO
            _botonesVista[1].gameObject.SetActive(true); // CEO
            _botonesVista[2].gameObject.SetActive(plantasManager.ObtenerNivelOficina(TipoOficinaPlanta.Desarrollo) > 0);
            _botonesVista[3].gameObject.SetActive(plantasManager.ObtenerNivelOficina(TipoOficinaPlanta.Tester) > 0);
            _botonesVista[4].gameObject.SetActive(plantasManager.ObtenerNivelOficina(TipoOficinaPlanta.Diseno) > 0);
            _botonesVista[5].gameObject.SetActive(plantasManager.ObtenerNivelOficina(TipoOficinaPlanta.Ciberseguridad) > 0);
            _botonesVista[6].gameObject.SetActive(plantasManager.ObtenerNivelOficina(TipoOficinaPlanta.Investigacion) > 0);

            AplicarTemaBarra();
        }

        private void ConstruirBarraSaltoRapido()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }

            Transform padre = canvas.transform.Find("StudioGameplayHUDPanel") ?? canvas.transform;

            _barraRoot = new GameObject("BarraSaltoSalas3D", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            _barraRoot.transform.SetParent(padre, false);
            _barraRoot.transform.SetAsFirstSibling();
            RectTransform rt = _barraRoot.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -66f);
            rt.sizeDelta = new Vector2(400f, 30f);

            _bgBarra = _barraRoot.GetComponent<Image>();
            HorizontalLayoutGroup hl = _barraRoot.GetComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(6, 6, 4, 4);
            hl.spacing = 6f;
            hl.childAlignment = TextAnchor.MiddleCenter;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = false;
            hl.childForceExpandHeight = false;

            ContentSizeFitter csf = _barraRoot.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

            string[] etiquetas = { "TODO", "CEO", "DEV", "QA", "DISEÑO", "CIBER", "I+D" };
            VistaCamaraEstudio[] vistas =
            {
                VistaCamaraEstudio.VistaGeneral,
                VistaCamaraEstudio.CEO,
                VistaCamaraEstudio.Desarrollo,
                VistaCamaraEstudio.Tester,
                VistaCamaraEstudio.Diseno,
                VistaCamaraEstudio.Ciberseguridad,
                VistaCamaraEstudio.Investigacion
            };

            for (int i = 0; i < 7; i++)
            {
                VistaCamaraEstudio capVista = vistas[i];
                GameObject btnObj = new GameObject($"BtnVista_{etiquetas[i]}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                btnObj.transform.SetParent(_barraRoot.transform, false);
                LayoutElement le = btnObj.GetComponent<LayoutElement>();
                le.minWidth = 58f;
                le.preferredWidth = 64f;
                le.minHeight = 22f;
                le.preferredHeight = 22f;

                _bgsVista[i] = btnObj.GetComponent<Image>();
                _botonesVista[i] = btnObj.GetComponent<Button>();
                _botonesVista[i].transition = Selectable.Transition.None;
                _botonesVista[i].onClick.AddListener(() => EnfocarVista(capVista));

                GameObject txtObj = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
                txtObj.transform.SetParent(btnObj.transform, false);
                RectTransform tRt = txtObj.GetComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero; tRt.anchorMax = Vector2.one;
                tRt.offsetMin = new Vector2(4f, 0f); tRt.offsetMax = new Vector2(-4f, 0f);
                TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
                if (_fuenteUI != null) tmp.font = _fuenteUI;
                tmp.text = etiquetas[i];
                tmp.fontSize = 10f;
                tmp.fontStyle = FontStyles.Bold;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.raycastTarget = false;
                _txtsVista[i] = tmp;
            }

            _barraRoot.SetActive(false);
        }

        private void AplicarTemaBarra()
        {
            if (!_uiConstruida || _bgBarra == null) return;
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];

            Color bg = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 0.90f);
            Color surf = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;

            _bgBarra.color = bg;

            VistaCamaraEstudio[] vistas =
            {
                VistaCamaraEstudio.VistaGeneral,
                VistaCamaraEstudio.CEO,
                VistaCamaraEstudio.Desarrollo,
                VistaCamaraEstudio.Tester,
                VistaCamaraEstudio.Diseno,
                VistaCamaraEstudio.Ciberseguridad,
                VistaCamaraEstudio.Investigacion
            };

            for (int i = 0; i < 7; i++)
            {
                bool activa = vistas[i] == _vistaActiva;
                _bgsVista[i].color = activa ? acento : surf;
                _txtsVista[i].color = MenuThemeController.ObtenerTextoContrastado(_bgsVista[i].color);
            }
        }
    }
}
