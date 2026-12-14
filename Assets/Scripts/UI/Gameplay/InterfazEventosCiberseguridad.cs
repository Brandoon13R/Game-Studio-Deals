using System;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Modal emergente para los mini-eventos de Ciberseguridad:
    /// - Evento 1 (Robo de Dinero): muestra el ataque, cuánto mitigaron tus ingenieros (Respuesta) y pérdida final.
    /// - Evento 2 (Amenaza de Filtración): muestra el rescate exigido (<= $50M) y deja elegir entre Pagar Rescate
    ///   o No Pagar y confiar en tus Ingenieros en Ciberseguridad (resolución booleana: se filtra o se bloquea).
    /// Pausa automáticamente el tiempo al abrirse y lo reanuda al cerrar.
    /// </summary>
    public class InterfazEventosCiberseguridad : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private EventosCiberseguridad eventosManager;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _modalRoot;
        private CanvasGroup _canvasGroup;
        private Image _veloBg;
        private Image _panelBg;
        private Image _franjaTop;

        private TextMeshProUGUI _txtCategoria;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtDescripcion;
        private Image _bgCajaDatos;
        private TextMeshProUGUI _txtDatosDetalle;
        private Image _bgCajaResultado;
        private TextMeshProUGUI _txtResultado;

        private GameObject _filaOpcionesFiltracion;
        private Button _btnPagarRescate;
        private Image _bgBtnPagar;
        private TextMeshProUGUI _txtBtnPagar;
        private Button _btnNoPagar;
        private Image _bgBtnNoPagar;
        private TextMeshProUGUI _txtBtnNoPagar;

        private GameObject _filaContinuar;
        private Button _btnContinuar;
        private Image _bgBtnContinuar;
        private TextMeshProUGUI _txtBtnContinuar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _estabaPausadoAntes;
        private TimeControlManager.TimeSpeedState _velocidadAntes = TimeControlManager.TimeSpeedState.Speed1x;
        private DatosEventoCiberseguridadActivo _eventoActual;

        public bool EstaAbierto => _estaAbierto;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void OnDisable()
        {
            if (eventosManager != null) eventosManager.OnEventoCiberseguridadIniciado -= HandleEventoIniciado;
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
        }

        private void ResolverReferencias()
        {
            if (eventosManager == null) eventosManager = GetComponent<EventosCiberseguridad>() ?? FindAnyObjectByType<EventosCiberseguridad>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        private void SuscribirEventos()
        {
            if (eventosManager != null)
            {
                eventosManager.OnEventoCiberseguridadIniciado -= HandleEventoIniciado;
                eventosManager.OnEventoCiberseguridadIniciado += HandleEventoIniciado;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void HandleThemeApplied(MenuColorTheme t, int idx)
        {
            if (_uiConstruida && _estaAbierto) AplicarTema();
        }

        private void HandleEventoIniciado(DatosEventoCiberseguridadActivo evento)
        {
            if (evento == null) return;
            AbrirConEvento(evento);
        }

        public void AbrirConEvento(DatosEventoCiberseguridadActivo evento)
        {
            ResolverReferencias();
            if (_fuenteUI == null)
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

            _eventoActual = evento;
            _estaAbierto = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarContenido();
        }

        private void CerrarModal()
        {
            if (!_estaAbierto) return;
            _estaAbierto = false;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null) _modalRoot.SetActive(false);

            if (eventosManager != null) eventosManager.LimpiarEventoPendienteSiResuelto();
            _eventoActual = null;

            if (timeControlManager != null && !_estabaPausadoAntes)
            {
                timeControlManager.SetSpeedState(_velocidadAntes != TimeControlManager.TimeSpeedState.Paused
                    ? _velocidadAntes
                    : TimeControlManager.TimeSpeedState.Speed1x);
            }
        }

        private void OnClickPagarRescate()
        {
            if (eventosManager == null) return;
            eventosManager.ResolverFiltracionPagandoRescate(out _);
            RefrescarContenido();
        }

        private void OnClickNoPagar()
        {
            if (eventosManager == null) return;
            eventosManager.ResolverFiltracionSinPagar(out _);
            RefrescarContenido();
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _modalRoot = new GameObject("ModalEventoCiberseguridad", typeof(RectTransform), typeof(CanvasGroup));
            _modalRoot.transform.SetParent(raiz, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _canvasGroup = _modalRoot.GetComponent<CanvasGroup>();

            GameObject velo = new GameObject("Velo", typeof(RectTransform), typeof(Image));
            velo.transform.SetParent(_modalRoot.transform, false);
            EstirarRect(velo.GetComponent<RectTransform>());
            _veloBg = velo.GetComponent<Image>();

            GameObject panel = new GameObject("VentanaCiber", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0.5f);
            pRt.anchorMax = new Vector2(0.5f, 0.5f);
            pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.sizeDelta = new Vector2(720f, 440f);
            _panelBg = panel.GetComponent<Image>();

            GameObject strip = new GameObject("FranjaTop", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(panel.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 5f);
            _franjaTop = strip.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject cont = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            cont.transform.SetParent(panel.transform, false);
            EstirarRect(cont.GetComponent<RectTransform>(), 26f, 22f, 26f, 20f);
            VerticalLayoutGroup v = cont.GetComponent<VerticalLayoutGroup>();
            v.spacing = 12f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            _txtCategoria = CrearTexto(cont.transform, "Cat", "ALERTA DE CIBERSEGURIDAD", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtCategoria.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _txtTitulo = CrearTexto(cont.transform, "Tit", "Evento de Seguridad", 21f, FontStyles.Bold, TextAlignmentOptions.Left);
            _txtTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            _txtDescripcion = CrearTexto(cont.transform, "Desc", "", 13f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtDescripcion.textWrappingMode = TextWrappingModes.Normal;
            _txtDescripcion.gameObject.AddComponent<LayoutElement>().preferredHeight = 94f;

            // Caja de métricas del ataque
            GameObject boxDatos = new GameObject("CajaDatos", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            boxDatos.transform.SetParent(cont.transform, false);
            boxDatos.GetComponent<LayoutElement>().preferredHeight = 82f;
            _bgCajaDatos = boxDatos.GetComponent<Image>();
            _txtDatosDetalle = CrearTexto(boxDatos.transform, "TxtDatos", "", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _txtDatosDetalle.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtDatosDetalle.GetComponent<RectTransform>(), 14f, 8f, 14f, 8f);

            // Caja de resultado (visible cuando se resuelve)
            GameObject boxRes = new GameObject("CajaResultado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            boxRes.transform.SetParent(cont.transform, false);
            boxRes.GetComponent<LayoutElement>().preferredHeight = 76f;
            _bgCajaResultado = boxRes.GetComponent<Image>();
            _txtResultado = CrearTexto(boxRes.transform, "TxtRes", "", 13f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _txtResultado.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtResultado.GetComponent<RectTransform>(), 14f, 8f, 14f, 8f);

            // Fila 1: Opciones de Filtración (Pagar vs No Pagar)
            _filaOpcionesFiltracion = new GameObject("FilaOpciones", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _filaOpcionesFiltracion.transform.SetParent(cont.transform, false);
            _filaOpcionesFiltracion.GetComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup hl = _filaOpcionesFiltracion.GetComponent<HorizontalLayoutGroup>();
            hl.spacing = 12f;
            hl.childControlWidth = true;
            hl.childControlHeight = true;
            hl.childForceExpandWidth = true;

            CrearBotonFlex(_filaOpcionesFiltracion.transform, "BtnPagar", "PAGAR RESCATE", 46f, OnClickPagarRescate,
                out _btnPagarRescate, out _bgBtnPagar, out _txtBtnPagar);
            CrearBotonFlex(_filaOpcionesFiltracion.transform, "BtnNoPagar", "NO PAGAR — CONFIAR EN SEGURIDAD", 46f, OnClickNoPagar,
                out _btnNoPagar, out _bgBtnNoPagar, out _txtBtnNoPagar);

            // Fila 2: Continuar
            _filaContinuar = new GameObject("FilaContinuar", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _filaContinuar.transform.SetParent(cont.transform, false);
            _filaContinuar.GetComponent<LayoutElement>().preferredHeight = 44f;
            HorizontalLayoutGroup h2 = _filaContinuar.GetComponent<HorizontalLayoutGroup>();
            h2.childAlignment = TextAnchor.MiddleCenter;
            h2.childControlWidth = false;
            h2.childControlHeight = true;

            GameObject btnC = new GameObject("BtnContinuar", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnC.transform.SetParent(_filaContinuar.transform, false);
            btnC.GetComponent<LayoutElement>().preferredWidth = 240f;
            btnC.GetComponent<LayoutElement>().preferredHeight = 44f;
            _bgBtnContinuar = btnC.GetComponent<Image>();
            _btnContinuar = btnC.GetComponent<Button>();
            _btnContinuar.transition = Selectable.Transition.None;
            _btnContinuar.onClick.AddListener(CerrarModal);
            _txtBtnContinuar = CrearTexto(btnC.transform, "Lbl", "ENTENDIDO / CONTINUAR", 13f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_txtBtnContinuar.GetComponent<RectTransform>(), 10f, 4f, 10f, 4f);
        }

        private void RefrescarContenido()
        {
            if (_eventoActual == null) return;

            _txtCategoria.text = $"CIBERSEGURIDAD • {_eventoActual.fecha.dia:00}/{_eventoActual.fecha.mes:00}/{_eventoActual.fecha.ano}";
            _txtTitulo.text = _eventoActual.titulo;
            _txtDescripcion.text = _eventoActual.descripcion;

            if (_eventoActual.tipo == TipoEventoCiberseguridad.RoboDinero)
            {
                _txtDatosDetalle.text =
                    $"Monto objetivo del ataque: ${_eventoActual.montoBaseObjetivoUSD:N0} USD\n" +
                    $"Mitigado por tus {_eventoActual.cantidadIngenierosSeguridad} ingenieros (Respuesta): +${_eventoActual.montoMitigadoPorSeguridadUSD:N0} USD\n" +
                    $"Pérdida neta final: -${_eventoActual.montoFinalPerdidoUSD:N0} USD";

                _bgCajaResultado.gameObject.SetActive(true);
                _txtResultado.text = _eventoActual.resumenResultado;
                _filaOpcionesFiltracion.SetActive(false);
                _filaContinuar.SetActive(true);
            }
            else
            {
                float pctBloqueo = _eventoActual.probabilidadBloquearSinPagar01 * 100f;
                _txtDatosDetalle.text =
                    $"Objetivo amenazado: {_eventoActual.nombreJuegoObjetivo}\n" +
                    $"Rescate exigido: ${_eventoActual.rescateExigidoUSD:N0} USD   •   Ingenieros en Seguridad: {_eventoActual.cantidadIngenierosSeguridad}\n" +
                    $"Probabilidad de bloquear sin pagar (según Respuesta): {pctBloqueo:0}%";

                bool resuelto = _eventoActual.resuelto;
                _bgCajaResultado.gameObject.SetActive(resuelto);
                _txtResultado.text = resuelto ? _eventoActual.resumenResultado : "";
                _filaOpcionesFiltracion.SetActive(!resuelto);
                _filaContinuar.SetActive(resuelto);

                if (!resuelto)
                {
                    long saldo = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
                    bool puedePagar = saldo >= _eventoActual.rescateExigidoUSD;
                    _btnPagarRescate.interactable = puedePagar;
                    _txtBtnPagar.text = puedePagar
                        ? $"PAGAR RESCATE (${_eventoActual.rescateExigidoUSD:N0})"
                        : "FONDOS INSUFICIENTES PARA PAGAR";
                    _txtBtnNoPagar.text = $"NO PAGAR (CONFIAR EN SEGURIDAD • {pctBloqueo:0}%)";
                }
            }

            AplicarTema();
        }

        private void AplicarTema()
        {
            MenuColorTheme t = (themeController != null && themeController.ActiveTheme != null)
                ? themeController.ActiveTheme
                : MenuThemeController.CrearTemasProfesionalesPorDefecto()[0];
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(t);

            Color panelOpaco = new Color(t.primary60Background.r, t.primary60Background.g, t.primary60Background.b, 0.99f);
            Color surfOpaca = new Color(t.secondary30Panel.r, t.secondary30Panel.g, t.secondary30Panel.b, 1f);
            Color cardOpaca = new Color(t.secondary30Surface.r, t.secondary30Surface.g, t.secondary30Surface.b, 1f);
            Color acento = t.tertiary10Accent;

            Color txtPanel = MenuThemeController.ObtenerTextoContrastado(panelOpaco);
            Color txtSurf = MenuThemeController.ObtenerTextoContrastado(surfOpaca);
            Color txtMuted = t.textOnSecondary30Muted;

            _veloBg.color = new Color(0f, 0f, 0f, 0.74f);
            _panelBg.color = panelOpaco;
            _franjaTop.color = PotenciaGraficaHardware.ColorRojo;

            _txtCategoria.color = PotenciaGraficaHardware.ColorRojo;
            _txtTitulo.color = txtPanel;
            _txtDescripcion.color = txtMuted;

            _bgCajaDatos.color = surfOpaca;
            _txtDatosDetalle.color = p.moneyGoldAccentColor;

            bool resultadoPositivo = _eventoActual != null && _eventoActual.resuelto &&
                                     _eventoActual.tipo == TipoEventoCiberseguridad.AmenazaFiltracion &&
                                     !_eventoActual.filtracionOcurrida && !_eventoActual.pagoRescate;
            _bgCajaResultado.color = resultadoPositivo
                ? Color.Lerp(surfOpaca, PotenciaGraficaHardware.ColorVerde, 0.25f)
                : Color.Lerp(surfOpaca, PotenciaGraficaHardware.ColorRojo, 0.22f);
            _txtResultado.color = MenuThemeController.ObtenerTextoContrastado(_bgCajaResultado.color);

            _bgBtnPagar.color = _btnPagarRescate.interactable ? PotenciaGraficaHardware.ColorAmarillo : cardOpaca;
            _txtBtnPagar.color = MenuThemeController.ObtenerTextoContrastado(_bgBtnPagar.color);
            _bgBtnNoPagar.color = acento;
            _txtBtnNoPagar.color = MenuThemeController.ObtenerTextoContrastado(acento);

            _bgBtnContinuar.color = acento;
            _txtBtnContinuar.color = MenuThemeController.ObtenerTextoContrastado(acento);
        }

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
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
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBotonFlex(Transform parent, string nombre, string etiqueta, float alto, Action onClick,
            out Button btn, out Image bg, out TextMeshProUGUI txt)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1f;
            go.GetComponent<LayoutElement>().preferredHeight = alto;
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            txt = CrearTexto(go.transform, "Lbl", etiqueta, 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(txt.GetComponent<RectTransform>(), 8f, 4f, 8f, 4f);
        }
    }
}
