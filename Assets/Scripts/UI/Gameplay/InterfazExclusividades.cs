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
    /// Controla la interfaz modal de Exclusividades del Estudio:
    /// - Barra lateral izquierda con 2 botones funcionando como pestañas:
    ///   1. Botón superior (OFRECIDAS): muestra a la derecha las exclusividades que ofrecen las empresas
    ///      (nombre, duración, pago en USD, puntos de investigación y botón ACEPTAR).
    ///   2. Botón inferior (FIRMADAS): muestra a la derecha las exclusividades que ya tenemos activas
    ///      con su duración, beneficios y botón CANCELAR (con advertencia de conflicto comercial).
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.cs (GameCreationModalPalette).
    /// </summary>
    public class InterfazExclusividades : MonoBehaviour
    {
        private enum PestanaExclusividad
        {
            Ofrecidas = 0,
            Firmadas = 1,
            Encargos = 2
        }

        private class TarjetaEncargoSoftwareUI
        {
            public DatosContratoSoftware contrato;
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI txtNivelEmpresa;
            public TextMeshProUGUI txtCaducidad;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtDesc;
            public TextMeshProUGUI txtRequisitos;
            public TextMeshProUGUI txtPago;
            public Button btnAceptar;
            public Image bgBtnAceptar;
            public TextMeshProUGUI txtBtnAceptar;
        }

        private class TarjetaExclusividadUI
        {
            public GameObject root;
            public Image fondo;
            public Button botonTarjeta;
            public Image franjaSuperior;
            public TextMeshProUGUI etiquetaEstado;
            public TextMeshProUGUI nombreEmpresaText;
            public TextMeshProUGUI duracionText;
            public Image dineroBg;
            public TextMeshProUGUI dineroText;
            public Image puntosBg;
            public TextMeshProUGUI puntosText;
            public TextMeshProUGUI textoPieSeleccion;
            public Button botonAccion;
            public Image botonAccionBg;
            public TextMeshProUGUI botonAccionText;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private Exclusividad logicaExclusividad;
        [SerializeField] private ContratosSoftware logicaContratosSoftware;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;

        [Header("Recursos Visuales (Opcionales)")]
        [SerializeField] private TMP_FontAsset fuenteBold;
        [SerializeField] private TMP_FontAsset fuenteRegular;
        [SerializeField] private Sprite spriteTarjetaRedondeada;

        // Raíz y estructura base del modal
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
        private TextMeshProUGUI _resumenHeaderText;

        // Barra lateral izquierda (3 botones funcionando como pestañas: Encargos | Ofrecidas | Firmadas)
        private Image _sidebarFondoImage;
        private Button _btnTabEncargos;
        private Image _bgTabEncargos;
        private Image _franjaTabEncargos;
        private TextMeshProUGUI _txtTabEncargos;

        private Button _btnTabOfrecidas;
        private Image _bgTabOfrecidas;
        private Image _franjaTabOfrecidas;
        private TextMeshProUGUI _txtTabOfrecidas;

        private Button _btnTabFirmadas;
        private Image _bgTabFirmadas;
        private Image _franjaTabFirmadas;
        private TextMeshProUGUI _txtTabFirmadas;

        // Pestaña 0: Encargos de Software (Contratos Externos)
        private GameObject _panelEncargosObj;
        private TextMeshProUGUI _tituloSeccionEncargos;
        private TextMeshProUGUI _resumenStatsEncargosText;
        private GameObject _estadoVacioEncargosObj;
        private Image _estadoVacioEncargosBg;
        private TextMeshProUGUI _estadoVacioEncargosText;
        private GameObject _scrollEncargosObj;
        private Image _scrollEncargosBg;
        private RectTransform _contentEncargos;
        private readonly List<TarjetaEncargoSoftwareUI> _tarjetasEncargos = new List<TarjetaEncargoSoftwareUI>();

        // Modal compacto de resultado de entrega de contrato externo
        private GameObject _modalResContratoRoot;
        private CanvasGroup _modalResContratoCg;
        private Image _veloResContrato;
        private Image _ventanaResContratoBg;
        private Image _franjaResContrato;
        private TextMeshProUGUI _txtResCtrEtiqueta;
        private TextMeshProUGUI _txtResCtrTitulo;
        private TextMeshProUGUI _txtResCtrCumplimiento;
        private TextMeshProUGUI _txtResCtrDesglose;
        private TextMeshProUGUI _txtResCtrMonto;
        private TextMeshProUGUI _txtResCtrResumen;
        private Button _btnCerrarResContrato;
        private Image _bgBtnCerrarResContrato;
        private TextMeshProUGUI _txtBtnCerrarResContrato;
        private bool _modalResContratoConstruido;
        private bool _modalResContratoAbierto;
        private bool _resCtrEsFalloGrave;
        private bool _resCtrPausadoAntes;
        private TimeControlManager.TimeSpeedState _resCtrVelAntes = TimeControlManager.TimeSpeedState.Speed1x;

        // Pestaña 1: Exclusividades Ofrecidas
        private GameObject _panelOfrecidasObj;
        private TextMeshProUGUI _tituloSeccionOfrecidas;
        private TextMeshProUGUI _estadoFansOfrecidasText;
        private GameObject _estadoVacioOfrecidasObj;
        private Image _estadoVacioOfrecidasBg;
        private TextMeshProUGUI _estadoVacioOfrecidasText;
        private GameObject _scrollOfrecidasObj;
        private Image _scrollOfrecidasBg;
        private RectTransform _gridOfrecidasContent;
        private readonly List<TarjetaExclusividadUI> _tarjetasOfrecidas = new List<TarjetaExclusividadUI>();

        // Pestaña 2: Exclusividades Firmadas (que ya tenemos)
        private GameObject _panelFirmadasObj;
        private TextMeshProUGUI _tituloSeccionFirmadas;
        private TextMeshProUGUI _estadoConfianzaFirmadasText;
        private GameObject _estadoVacioFirmadasObj;
        private Image _estadoVacioFirmadasBg;
        private TextMeshProUGUI _estadoVacioFirmadasText;
        private GameObject _scrollFirmadasObj;
        private Image _scrollFirmadasBg;
        private RectTransform _gridFirmadasContent;
        private readonly List<TarjetaExclusividadUI> _tarjetasFirmadas = new List<TarjetaExclusividadUI>();

        // Pie de página
        private TextMeshProUGUI _mensajeEstadoFooterText;
        private Button _btnCerrar;
        private Image _bgBtnCerrar;
        private TextMeshProUGUI _txtBtnCerrar;

        // Modal de detalle al seleccionar una exclusividad ofrecida
        private GameObject _modalDetalleRoot;
        private Image _detalleVeloBg;
        private Image _detallePanelBg;
        private Image _detalleFranjaTop;
        private Image _detalleLineaDiv;
        private Button _btnCerrarDetalleX;
        private Image _bgBtnCerrarDetalleX;
        private TextMeshProUGUI _txtBtnCerrarDetalleX;
        private TextMeshProUGUI _detalleEtiquetaText;
        private TextMeshProUGUI _detalleEmpresaText;
        private TextMeshProUGUI _detalleConsolaText;
        private Image _detallePagoBoxBg;
        private TextMeshProUGUI _detallePagoText;
        private Image _detallePuntosBoxBg;
        private TextMeshProUGUI _detallePuntosText;
        private Image _detalleIndicacionesBoxBg;
        private TextMeshProUGUI _detalleTituloIndicacionesText;
        private TextMeshProUGUI _detalleIndicacionesText;
        private ScrollRect _detalleIndicacionesScroll;
        private Button _btnAceptarDetalle;
        private Image _bgBtnAceptarDetalle;
        private TextMeshProUGUI _txtBtnAceptarDetalle;
        private int _indiceOfertaDetalle = -1;
        private bool _detalleEsFirmada;
        private bool _modalDetalleAbierto;

        private PestanaExclusividad _pestanaActiva = PestanaExclusividad.Encargos;
        private bool _uiConstruida;
        private bool _estaAbierto;

        public bool EstaAbierto => _estaAbierto || _modalResContratoAbierto;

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
            if (logicaExclusividad != null)
            {
                logicaExclusividad.OnExclusividadesActualizadas += HandleExclusividadesActualizadas;
            }
            if (logicaContratosSoftware != null)
            {
                logicaContratosSoftware.OnContratosActualizados -= HandleExclusividadesActualizadas;
                logicaContratosSoftware.OnContratosActualizados += HandleExclusividadesActualizadas;
            }
        }

        private void OnDisable()
        {
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
            if (logicaExclusividad != null)
            {
                logicaExclusividad.OnExclusividadesActualizadas -= HandleExclusividadesActualizadas;
            }
            if (logicaContratosSoftware != null)
            {
                logicaContratosSoftware.OnContratosActualizados -= HandleExclusividadesActualizadas;
            }
        }

        private void Update()
        {
            if (!_estaAbierto && !_modalResContratoAbierto)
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
                if (_modalResContratoAbierto)
                {
                    CerrarModalResultadoContrato();
                }
                else if (_modalDetalleAbierto)
                {
                    CerrarModalDetalleOferta();
                }
                else
                {
                    CerrarInterfazExclusividades();
                }
            }
        }

        private void ResolverReferencias()
        {
            if (logicaExclusividad == null)
            {
                logicaExclusividad = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>();
            }
            if (logicaExclusividad == null)
            {
                logicaExclusividad = gameObject.AddComponent<Exclusividad>();
            }

            if (logicaContratosSoftware == null)
            {
                logicaContratosSoftware = GetComponent<ContratosSoftware>() ?? FindAnyObjectByType<ContratosSoftware>(FindObjectsInactive.Include);
            }
            if (logicaContratosSoftware == null)
            {
                logicaContratosSoftware = gameObject.AddComponent<ContratosSoftware>();
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }

            if (themeController == null)
            {
                themeController = GetComponent<MenuThemeController>() ?? FindAnyObjectByType<MenuThemeController>();
            }
        }

        /// <summary>
        /// Abre el modal de Exclusividades (Ofrecidas y Firmadas).
        /// </summary>
        public void AbrirInterfazExclusividades(TMP_FontAsset fuenteReferencia = null)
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

            if (logicaExclusividad != null)
            {
                logicaExclusividad.LimpiarOfertasDeEmpresasInactivas();
            }
            if (logicaContratosSoftware != null)
            {
                logicaContratosSoftware.AsegurarOfertasInicialesSiVacio();
            }

            ActualizarMensajeEstado("Acepta encargos de software para generar ingresos rápidos o negocia exclusividades con fabricantes de consolas.");
            CambiarPestana(PestanaExclusividad.Encargos);
        }

        public void CerrarInterfazExclusividades()
        {
            CerrarModalDetalleOferta();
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

        private void AbrirModalDetalleOferta(int indiceOferta, bool esFirmada = false)
        {
            ResolverReferencias();
            if (!_uiConstruida || logicaExclusividad == null) return;

            IReadOnlyList<Empresas> lista = esFirmada
                ? logicaExclusividad.ExclusividadFirmadas
                : logicaExclusividad.ExclusividadDisponibles;
            if (indiceOferta < 0 || indiceOferta >= lista.Count) return;

            Empresas contrato = lista[indiceOferta];
            if (contrato == null) return;

            _indiceOfertaDetalle = indiceOferta;
            _detalleEsFirmada = esFirmada;
            _modalDetalleAbierto = true;

            int bonoExpoPct = Mathf.RoundToInt(contrato.bonoExposicionMarketingPorcentaje * 100f);
            if (esFirmada)
            {
                _detalleEtiquetaText.text = contrato.esProximaConsolaDevKit
                    ? "CONTRATO ACTIVO  •  DEVKIT PRÓXIMA GENERACIÓN"
                    : $"CONTRATO ACTIVO  •  +{bonoExpoPct}% EXPOSICIÓN GRATUITA";
            }
            else
            {
                _detalleEtiquetaText.text = contrato.esProximaConsolaDevKit
                    ? "EXCLUSIVIDAD DE LANZAMIENTO  •  DEVKIT PRÓXIMA GENERACIÓN"
                    : $"PROPUESTA DE EXCLUSIVIDAD  •  +{bonoExpoPct}% EXPOSICIÓN GRATUITA";
            }

            _detalleEmpresaText.text = contrato.nombreEmpresa;
            string consolaNom = !string.IsNullOrWhiteSpace(contrato.nombreConsolaObjetivo)
                ? contrato.nombreConsolaObjetivo
                : contrato.nombreEmpresa;
            _detalleConsolaText.text = $"Consola exclusiva: <b>{consolaNom}</b>  •  Plazo: {contrato.ObtenerTextoDuracion()}";

            string tituloPago = esFirmada ? "PAGO RECIBIDO" : "PAGO EN USD";
            _detallePagoText.text = $"<size=11>{tituloPago}</size>\n<b>${contrato.pagoExclusividadUSD:N0} USD</b>";
            _detallePuntosText.text = "<size=11>BECA I+D</size>\n<b>+25% AVANCE I+D</b>";

            _detalleIndicacionesText.text = contrato.ConstruirTextoIndicacionesDetalladas();
            _txtBtnAceptarDetalle.text = esFirmada ? "CANCELAR EXCLUSIVIDAD" : "ACEPTAR EXCLUSIVIDAD";

            _modalDetalleRoot.SetActive(true);
            _modalDetalleRoot.transform.SetAsLastSibling();

            AplicarTemaVisual();

            if (_detalleIndicacionesScroll != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_detalleIndicacionesScroll.content);
                _detalleIndicacionesScroll.verticalNormalizedPosition = 1f;
            }
        }

        private void CerrarModalDetalleOferta()
        {
            _modalDetalleAbierto = false;
            _indiceOfertaDetalle = -1;
            _detalleEsFirmada = false;
            if (_modalDetalleRoot != null)
            {
                _modalDetalleRoot.SetActive(false);
            }
        }

        private void OnConfirmarAceptarDesdeDetalle()
        {
            if (_indiceOfertaDetalle < 0) return;
            int idx = _indiceOfertaDetalle;
            bool esFirmada = _detalleEsFirmada;
            CerrarModalDetalleOferta();
            if (esFirmada)
            {
                OnCancelarContratoClicked(idx);
            }
            else
            {
                OnAceptarOfertaClicked(idx);
            }
        }

        public void SeleccionarPestanaEncargos() => CambiarPestana(PestanaExclusividad.Encargos);
        public void SeleccionarPestanaOfrecidas() => CambiarPestana(PestanaExclusividad.Ofrecidas);
        public void SeleccionarPestanaFirmadas() => CambiarPestana(PestanaExclusividad.Firmadas);

        private void CambiarPestana(PestanaExclusividad nuevaPestana)
        {
            _pestanaActiva = nuevaPestana;

            if (_panelEncargosObj != null)
            {
                _panelEncargosObj.SetActive(_pestanaActiva == PestanaExclusividad.Encargos);
            }
            if (_panelOfrecidasObj != null)
            {
                _panelOfrecidasObj.SetActive(_pestanaActiva == PestanaExclusividad.Ofrecidas);
            }
            if (_panelFirmadasObj != null)
            {
                _panelFirmadasObj.SetActive(_pestanaActiva == PestanaExclusividad.Firmadas);
            }

            RefrescarContenidoCompleto();
            AplicarTemaVisual();
        }

        private void OnAceptarEncargoSoftwareClicked(DatosContratoSoftware contrato)
        {
            if (contrato == null) return;
            ResolverReferencias();
            if (logicaContratosSoftware == null) return;

            if (logicaContratosSoftware.AceptarContrato(contrato.idContrato, out string error))
            {
                CerrarInterfazExclusividades();
            }
            else
            {
                ActualizarMensajeEstado(error);
            }
        }

        public void MostrarResultadoEntregaContrato(ResultadoEntregaContrato res)
        {
            ResolverReferencias();
            if (fuenteBold == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null)
                {
                    fuenteBold = cualquierTmp.font;
                    if (fuenteRegular == null) fuenteRegular = cualquierTmp.font;
                }
            }

            if (!_modalResContratoConstruido)
            {
                ConstruirModalResultadoContrato();
                _modalResContratoConstruido = true;
            }

            if (!_modalResContratoAbierto && timeControlManager != null)
            {
                _resCtrPausadoAntes = timeControlManager.CurrentSpeedState == TimeControlManager.TimeSpeedState.Paused;
                _resCtrVelAntes = timeControlManager.CurrentSpeedState;
                if (!_resCtrPausadoAntes) timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
            }

            _resCtrEsFalloGrave = res.esIncumplimientoGrave;
            _txtResCtrEtiqueta.text = res.esIncumplimientoGrave
                ? "CONTRATO EXTERNO  •  INCUMPLIMIENTO GRAVE"
                : (res.porcentajeCumplimiento == 100
                    ? "CONTRATO EXTERNO  •  ENTREGA IMPECABLE (100%)"
                    : "CONTRATO EXTERNO  •  ENTREGA PARCIAL");
            _txtResCtrTitulo.text = $"{res.tituloEncargo}";
            _txtResCtrCumplimiento.text = $"Cumplimiento final: {res.porcentajeCumplimiento}%   •   Duración: {res.diasUsados} / {res.diasPlazo} días";
            _txtResCtrDesglose.text = $"Diseño: {res.disenoLogrado} / {res.metaDiseno}   •   Tecnología: {res.techLograda} / {res.metaTecnologia}   •   Bugs restantes: {res.bugsRestantes}";
            _txtResCtrMonto.text = res.esIncumplimientoGrave
                ? $"MULTA APLICADA (-20%):  -${Math.Abs(res.montoFinalUSD):N0} USD"
                : $"PAGO RECIBIDO:  +${res.montoFinalUSD:N0} USD  (de ${res.pagoPactadoUSD:N0} pactados)";
            _txtResCtrResumen.text = res.resumen;

            _modalResContratoAbierto = true;
            _modalResContratoRoot.SetActive(true);
            _modalResContratoRoot.transform.SetAsLastSibling();
            _modalResContratoCg.alpha = 1f;
            _modalResContratoCg.interactable = true;
            _modalResContratoCg.blocksRaycasts = true;

            AplicarTemaResultadoContrato();
        }

        private void CerrarModalResultadoContrato()
        {
            if (!_modalResContratoAbierto) return;
            _modalResContratoAbierto = false;
            if (_modalResContratoCg != null)
            {
                _modalResContratoCg.alpha = 0f;
                _modalResContratoCg.interactable = false;
                _modalResContratoCg.blocksRaycasts = false;
            }
            if (_modalResContratoRoot != null) _modalResContratoRoot.SetActive(false);

            if (timeControlManager != null && !_resCtrPausadoAntes)
            {
                timeControlManager.SetSpeedState(_resCtrVelAntes != TimeControlManager.TimeSpeedState.Paused
                    ? _resCtrVelAntes
                    : TimeControlManager.TimeSpeedState.Speed1x);
            }
        }

        private void OnAceptarOfertaClicked(int indiceOferta)
        {
            ResolverReferencias();
            if (logicaExclusividad == null) return;

            IReadOnlyList<Empresas> ofertas = logicaExclusividad.ExclusividadDisponibles;
            if (indiceOferta < 0 || indiceOferta >= ofertas.Count) return;

            Empresas oferta = ofertas[indiceOferta];
            string empresa = oferta.nombreEmpresa;
            float pago = oferta.pagoExclusividadUSD;
            int pts = oferta.pntInvestigacion;

            if (logicaExclusividad.AceptarExclusividad(indiceOferta))
            {
                ActualizarMensajeEstado($"¡Exclusividad firmada con {empresa}! Recibiste +${pago:N0} USD y +25% Beca I+D.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void OnCancelarContratoClicked(int indiceFirmada)
        {
            ResolverReferencias();
            if (logicaExclusividad == null) return;

            IReadOnlyList<Empresas> firmadas = logicaExclusividad.ExclusividadFirmadas;
            if (indiceFirmada < 0 || indiceFirmada >= firmadas.Count) return;

            string empresa = firmadas[indiceFirmada].nombreEmpresa;
            if (logicaExclusividad.CancelarExclusividad(indiceFirmada))
            {
                int confianzaPct = Mathf.RoundToInt(logicaExclusividad.FactorConfianza * 100f);
                ActualizarMensajeEstado($"Contrato con {empresa} cancelado. Conflictos: {logicaExclusividad.ConflictosAcumulados} • Confianza comercial: {confianzaPct}%.");
                RefrescarContenidoCompleto();
                AplicarTemaVisual();
            }
        }

        private void HandleExclusividadesActualizadas()
        {
            if (_uiConstruida && _estaAbierto)
            {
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
        // CONSTRUCCIÓN DE LA INTERFAZ MODAL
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

            // 1. Velo oscuro semitransparente
            _modalRoot = new GameObject("PanelExclusividadesModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(parentCanvas, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            // 2. Contenedor principal a pantalla completa (responsivo para PC y móviles)
            GameObject panel = new GameObject("VentanaExclusividades", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            EstirarRect(panelRt);
            _panelPrincipalImage = panel.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_panelPrincipalImage);

            // Franja superior de acento (4px)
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

            // 3. Encabezado limpio
            ConstruirEncabezado(layoutRoot.transform);

            // Línea divisoria horizontal sutil
            GameObject dividerObj = new GameObject("LineaDivisoriaHeader", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            dividerObj.transform.SetParent(layoutRoot.transform, false);
            LayoutElement divLe = dividerObj.GetComponent<LayoutElement>();
            divLe.preferredHeight = 1.5f;
            divLe.minHeight = 1.5f;
            _lineaDivisoriaHeader = dividerObj.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 4. Área Central Dividida: Izquierda (2 botones-pestaña) + Derecha (Contenido activo)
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

            // 6. Modal secundario de detalle de oferta (al hacer clic en una exclusividad ofrecida)
            ConstruirModalDetalleOferta(_modalRoot.transform);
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

            GameObject leftCol = new GameObject("HeaderIzquierda", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            leftCol.transform.SetParent(header.transform, false);
            leftCol.GetComponent<LayoutElement>().flexibleWidth = 1f;

            VerticalLayoutGroup leftVlg = leftCol.GetComponent<VerticalLayoutGroup>();
            leftVlg.spacing = 2f;
            leftVlg.childControlWidth = true;
            leftVlg.childControlHeight = true;
            leftVlg.childForceExpandWidth = true;
            leftVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(leftCol.transform, "MigasPan", "CONTRATOS EXTERNOS Y PLATAFORMAS  •  ENCARGOS Y EXCLUSIVIDADES", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _migasPanText.characterSpacing = 2.4f;
            _migasPanText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement migasLe = _migasPanText.gameObject.AddComponent<LayoutElement>();
            migasLe.preferredHeight = 16f;
            migasLe.minHeight = 16f;

            _tituloHeaderText = CrearTexto(leftCol.transform, "Titulo", "Contratos y Exclusividades", 22f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement titLe = _tituloHeaderText.gameObject.AddComponent<LayoutElement>();
            titLe.preferredHeight = 32f;
            titLe.minHeight = 32f;

            _subtituloHeaderText = CrearTexto(leftCol.transform, "Subtitulo", "Acepta encargos de software por plazo para ganar dinero o negocia exclusividades de consola", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _subtituloHeaderText.overflowMode = TextOverflowModes.Overflow;
            LayoutElement subLe = _subtituloHeaderText.gameObject.AddComponent<LayoutElement>();
            subLe.preferredHeight = 16f;
            subLe.minHeight = 16f;

            GameObject rightCol = new GameObject("HeaderDerecha", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            rightCol.transform.SetParent(header.transform, false);
            LayoutElement rightLe = rightCol.GetComponent<LayoutElement>();
            rightLe.preferredWidth = 340f;
            rightLe.flexibleWidth = 0f;

            VerticalLayoutGroup rightVlg = rightCol.GetComponent<VerticalLayoutGroup>();
            rightVlg.childAlignment = TextAnchor.MiddleRight;
            rightVlg.childControlWidth = true;
            rightVlg.childControlHeight = true;

            _resumenHeaderText = CrearTexto(rightCol.transform, "ResumenContratos", "Firmadas: 0  •  Confianza: 100%", 13.5f, FontStyles.Bold, TextAlignmentOptions.Right, usarBold: true);
        }

        private void ConstruirBarraLateralIzquierda(Transform parent)
        {
            GameObject sidebar = new GameObject("BarraLateralPestanas", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            sidebar.transform.SetParent(parent, false);
            LayoutElement sideLe = sidebar.GetComponent<LayoutElement>();
            sideLe.preferredWidth = 204f;
            sideLe.minWidth = 204f;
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

            // Botón 0 (Arriba): Encargos de Software Externos
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Encargos",
                "ENCARGOS (0)\n<size=11>Contratos software</size>",
                out _btnTabEncargos,
                out _bgTabEncargos,
                out _franjaTabEncargos,
                out _txtTabEncargos);
            _btnTabEncargos.onClick.AddListener(SeleccionarPestanaEncargos);

            // Botón 1 (Medio): Exclusividades Ofrecidas
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Ofrecidas",
                "EXCLUSIVAS (0)\n<size=11>Ofertas consolas</size>",
                out _btnTabOfrecidas,
                out _bgTabOfrecidas,
                out _franjaTabOfrecidas,
                out _txtTabOfrecidas);
            _btnTabOfrecidas.onClick.AddListener(SeleccionarPestanaOfrecidas);

            // Botón 2 (Abajo): Exclusividades que ya tenemos (Firmadas)
            CrearBotonPestanaLateral(
                sidebar.transform,
                "TabBtn_Firmadas",
                "FIRMADAS (0)\n<size=11>Contratos activos</size>",
                out _btnTabFirmadas,
                out _bgTabFirmadas,
                out _franjaTabFirmadas,
                out _txtTabFirmadas);
            _btnTabFirmadas.onClick.AddListener(SeleccionarPestanaFirmadas);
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
            le.preferredHeight = 62f;
            le.minHeight = 62f;
            le.flexibleHeight = 0f;

            bg = go.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);
            btn = go.GetComponent<Button>();
            btn.targetGraphic = bg;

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

            ConstruirPanelEncargos(colDer.transform);
            ConstruirPanelOfrecidas(colDer.transform);
            ConstruirPanelFirmadas(colDer.transform);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 0: ENCARGOS DE SOFTWARE (CONTRATOS EXTERNOS)
        // ---------------------------------------------------------------------
        private void ConstruirPanelEncargos(Transform parent)
        {
            _panelEncargosObj = new GameObject("Panel_EncargosSoftware", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelEncargosObj.transform.SetParent(parent, false);
            EstirarRect(_panelEncargosObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelEncargosObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject headerRow = new GameObject("CabeceraEncargos", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelEncargosObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 30f; hrLe.minHeight = 30f; hrLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f; hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

            _tituloSeccionEncargos = CrearTexto(headerRow.transform, "TituloEncargos", "ENCARGOS DE SOFTWARE DISPONIBLES (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionEncargos.characterSpacing = 1.6f;
            _tituloSeccionEncargos.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _resumenStatsEncargosText = CrearTexto(headerRow.transform, "ResumenEncargos", "Completados: 0  •  Ganado: $0 USD", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            _resumenStatsEncargosText.gameObject.AddComponent<LayoutElement>().preferredWidth = 340f;

            GameObject zonaLista = new GameObject("ZonaListaEncargos", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelEncargosObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f; zlLe.minHeight = 340f;

            _estadoVacioEncargosObj = new GameObject("EstadoVacioEncargos", typeof(RectTransform), typeof(Image));
            _estadoVacioEncargosObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioEncargosObj.GetComponent<RectTransform>());
            _estadoVacioEncargosBg = _estadoVacioEncargosObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioEncargosBg);

            _estadoVacioEncargosText = CrearTexto(
                _estadoVacioEncargosObj.transform,
                "TextoVacioEncargos",
                "No hay contratos externos disponibles en este momento.\nLlegarán nuevas ofertas de empresas tecnológicas en los próximos días.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioEncargosText.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_estadoVacioEncargosText.rectTransform);

            _scrollEncargosObj = new GameObject("ScrollEncargos", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            _scrollEncargosObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_scrollEncargosObj.GetComponent<RectTransform>());
            _scrollEncargosBg = _scrollEncargosObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_scrollEncargosBg);

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(_scrollEncargosObj.transform, false);
            RectTransform vpRt = vp.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(10f, 10f); vpRt.offsetMax = new Vector2(-10f, -10f);

            GameObject cnt = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            cnt.transform.SetParent(vp.transform, false);
            _contentEncargos = cnt.GetComponent<RectTransform>();
            _contentEncargos.anchorMin = new Vector2(0f, 1f); _contentEncargos.anchorMax = new Vector2(1f, 1f);
            _contentEncargos.pivot = new Vector2(0.5f, 1f); _contentEncargos.anchoredPosition = Vector2.zero; _contentEncargos.sizeDelta = Vector2.zero;
            VerticalLayoutGroup cntVlg = cnt.GetComponent<VerticalLayoutGroup>();
            cntVlg.spacing = 8f; cntVlg.padding = new RectOffset(2, 2, 2, 8);
            cntVlg.childControlWidth = true; cntVlg.childControlHeight = true;
            cntVlg.childForceExpandWidth = true; cntVlg.childForceExpandHeight = false;
            cnt.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = _scrollEncargosObj.GetComponent<ScrollRect>();
            sr.viewport = vpRt; sr.content = _contentEncargos;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 36f;
        }

        private TarjetaEncargoSoftwareUI CrearTarjetaEncargo(Transform parent, DatosContratoSoftware c)
        {
            var ui = new TarjetaEncargoSoftwareUI { contrato = c };

            GameObject card = new GameObject($"Contrato_{c.idContrato}", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cLe = card.GetComponent<LayoutElement>();
            cLe.minWidth = 0f; cLe.preferredWidth = 0f; cLe.flexibleWidth = 1f;
            cLe.minHeight = 148f; cLe.preferredHeight = 148f; cLe.flexibleHeight = 0f;
            ui.fondo = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(ui.fondo);

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform stRt = strip.GetComponent<RectTransform>();
            stRt.anchorMin = new Vector2(0f, 0f); stRt.anchorMax = new Vector2(0f, 1f);
            stRt.pivot = new Vector2(0f, 0.5f); stRt.sizeDelta = new Vector2(4f, 0f);
            ui.franja = strip.GetComponent<Image>(); ui.franja.raycastTarget = false;

            GameObject inner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform inRt = inner.GetComponent<RectTransform>();
            inRt.anchorMin = Vector2.zero; inRt.anchorMax = Vector2.one;
            inRt.offsetMin = new Vector2(14f, 8f); inRt.offsetMax = new Vector2(-12f, -8f);
            VerticalLayoutGroup v = inner.GetComponent<VerticalLayoutGroup>();
            v.spacing = 4f; v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;

            // Fila 1: Nivel + Empresa | Caducidad
            GameObject r1 = new GameObject("R1", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            r1.transform.SetParent(inner.transform, false);
            LayoutElement r1Le = r1.GetComponent<LayoutElement>(); r1Le.minHeight = 18f; r1Le.preferredHeight = 18f; r1Le.flexibleHeight = 0f;
            HorizontalLayoutGroup r1H = r1.GetComponent<HorizontalLayoutGroup>();
            r1H.spacing = 8f; r1H.childControlWidth = true; r1H.childControlHeight = true; r1H.childForceExpandWidth = false;

            ui.txtNivelEmpresa = CrearTexto(r1.transform, "Emp", $"{c.EtiquetaNivel}  •  {c.nombreEmpresaCliente}", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            ui.txtNivelEmpresa.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            ui.txtCaducidad = CrearTexto(r1.transform, "Cad", $"Caduca en {c.diasParaCaducarOferta}d", 10f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            ui.txtCaducidad.gameObject.AddComponent<LayoutElement>().preferredWidth = 115f;

            // Fila 2: Título del encargo
            ui.txtTitulo = CrearTexto(inner.transform, "Tit", c.tituloEncargo, 14.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            ui.txtTitulo.enableAutoSizing = true; ui.txtTitulo.fontSizeMin = 11f; ui.txtTitulo.fontSizeMax = 14.5f;
            LayoutElement tLe = ui.txtTitulo.gameObject.AddComponent<LayoutElement>(); tLe.minHeight = 20f; tLe.preferredHeight = 20f; tLe.flexibleHeight = 0f;

            // Fila 3: Descripción
            ui.txtDesc = CrearTexto(inner.transform, "Desc", c.descripcion, 10.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft, usarBold: false);
            ui.txtDesc.textWrappingMode = TextWrappingModes.Normal; ui.txtDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement dLe = ui.txtDesc.gameObject.AddComponent<LayoutElement>(); dLe.minHeight = 26f; dLe.preferredHeight = 26f; dLe.flexibleHeight = 0f;

            // Fila 4: Requisitos exactos (Diseño, Tecnología, Bugs y Plazo)
            ui.txtRequisitos = CrearTexto(inner.transform, "Req",
                $"Diseño: {c.metaDiseno}  •  Tecnología: {c.metaTecnologia}  •  Bugs: {c.bugsObjetivo}  •  Plazo: {c.diasPlazoEntrega} días (~{c.SemanasPlazoAprox} sem.)",
                10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            LayoutElement rqLe = ui.txtRequisitos.gameObject.AddComponent<LayoutElement>(); rqLe.minHeight = 18f; rqLe.preferredHeight = 18f; rqLe.flexibleHeight = 0f;

            // Fila 5: Pago total + Botón Aceptar
            GameObject r5 = new GameObject("R5", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            r5.transform.SetParent(inner.transform, false);
            LayoutElement r5Le = r5.GetComponent<LayoutElement>(); r5Le.minHeight = 32f; r5Le.preferredHeight = 32f; r5Le.flexibleHeight = 0f;
            HorizontalLayoutGroup r5H = r5.GetComponent<HorizontalLayoutGroup>();
            r5H.spacing = 10f; r5H.childAlignment = TextAnchor.MiddleLeft;
            r5H.childControlWidth = true; r5H.childControlHeight = true; r5H.childForceExpandWidth = false;

            ui.txtPago = CrearTexto(r5.transform, "Pago", $"<b>${c.pagoTotalUSD:N0} USD</b>  <size=9.5>(% cumplido • multa -20% si <50%)</size>", 13f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            ui.txtPago.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            GameObject btnObj = new GameObject("BtnAceptarContrato", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnObj.transform.SetParent(r5.transform, false);
            LayoutElement bLe = btnObj.GetComponent<LayoutElement>(); bLe.minWidth = 148f; bLe.preferredWidth = 148f; bLe.minHeight = 30f; bLe.preferredHeight = 30f;
            ui.bgBtnAceptar = btnObj.GetComponent<Image>(); ConfigurarSpriteRedondeado(ui.bgBtnAceptar);
            ui.btnAceptar = btnObj.GetComponent<Button>(); ui.btnAceptar.targetGraphic = ui.bgBtnAceptar;
            DatosContratoSoftware capC = c;
            ui.btnAceptar.onClick.AddListener(() => OnAceptarEncargoSoftwareClicked(capC));
            ui.txtBtnAceptar = CrearTexto(btnObj.transform, "Lbl", "ACEPTAR CONTRATO", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(ui.txtBtnAceptar.rectTransform);

            return ui;
        }

        private void ConstruirModalResultadoContrato()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _modalResContratoRoot = new GameObject("ModalResultadoContratoSoftware", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalResContratoRoot.transform.SetParent(raiz, false);
            EstirarRect(_modalResContratoRoot.GetComponent<RectTransform>());
            _modalResContratoCg = _modalResContratoRoot.GetComponent<CanvasGroup>();
            _veloResContrato = _modalResContratoRoot.GetComponent<Image>();
            _veloResContrato.raycastTarget = true;

            GameObject win = new GameObject("VentanaResContrato", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            win.transform.SetParent(_modalResContratoRoot.transform, false);
            RectTransform wRt = win.GetComponent<RectTransform>();
            wRt.anchorMin = new Vector2(0.5f, 0.5f); wRt.anchorMax = new Vector2(0.5f, 0.5f);
            wRt.pivot = new Vector2(0.5f, 0.5f); wRt.sizeDelta = new Vector2(620f, 320f);
            _ventanaResContratoBg = win.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_ventanaResContratoBg);

            VerticalLayoutGroup wVlg = win.GetComponent<VerticalLayoutGroup>();
            wVlg.padding = new RectOffset(22, 22, 16, 18); wVlg.spacing = 8f;
            wVlg.childControlWidth = true; wVlg.childControlHeight = true;
            wVlg.childForceExpandWidth = true; wVlg.childForceExpandHeight = false;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(win.transform, false);
            LayoutElement sLe = strip.GetComponent<LayoutElement>(); sLe.minHeight = 4f; sLe.preferredHeight = 4f; sLe.flexibleHeight = 0f;
            _franjaResContrato = strip.GetComponent<Image>();

            _txtResCtrEtiqueta = CrearTexto(win.transform, "Etiq", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _txtResCtrEtiqueta.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _txtResCtrTitulo = CrearTexto(win.transform, "Tit", "", 19f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _txtResCtrTitulo.enableAutoSizing = true; _txtResCtrTitulo.fontSizeMin = 13f; _txtResCtrTitulo.fontSizeMax = 19f;
            _txtResCtrTitulo.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            _txtResCtrCumplimiento = CrearTexto(win.transform, "Cump", "", 14f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _txtResCtrCumplimiento.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            _txtResCtrDesglose = CrearTexto(win.transform, "Desg", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left, usarBold: false);
            _txtResCtrDesglose.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            _txtResCtrMonto = CrearTexto(win.transform, "Monto", "", 15f, FontStyles.Bold, TextAlignmentOptions.Left, usarBold: true);
            _txtResCtrMonto.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

            _txtResCtrResumen = CrearTexto(win.transform, "Res", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft, usarBold: false);
            _txtResCtrResumen.textWrappingMode = TextWrappingModes.Normal;
            _txtResCtrResumen.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject foot = new GameObject("Foot", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            foot.transform.SetParent(win.transform, false);
            LayoutElement fLe = foot.GetComponent<LayoutElement>(); fLe.minHeight = 40f; fLe.preferredHeight = 40f; fLe.flexibleHeight = 0f;
            HorizontalLayoutGroup fH = foot.GetComponent<HorizontalLayoutGroup>();
            fH.childAlignment = TextAnchor.MiddleRight; fH.childControlWidth = true; fH.childControlHeight = true; fH.childForceExpandWidth = false;

            GameObject sp = new GameObject("Sp", typeof(RectTransform), typeof(LayoutElement));
            sp.transform.SetParent(foot.transform, false);
            sp.GetComponent<LayoutElement>().flexibleWidth = 1f;

            GameObject btnOk = new GameObject("BtnOk", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnOk.transform.SetParent(foot.transform, false);
            LayoutElement okLe = btnOk.GetComponent<LayoutElement>(); okLe.minWidth = 165f; okLe.preferredWidth = 165f; okLe.minHeight = 38f; okLe.preferredHeight = 38f;
            _bgBtnCerrarResContrato = btnOk.GetComponent<Image>(); ConfigurarSpriteRedondeado(_bgBtnCerrarResContrato);
            _btnCerrarResContrato = btnOk.GetComponent<Button>(); _btnCerrarResContrato.targetGraphic = _bgBtnCerrarResContrato;
            _btnCerrarResContrato.onClick.AddListener(CerrarModalResultadoContrato);
            _txtBtnCerrarResContrato = CrearTexto(btnOk.transform, "Lbl", "CONTINUAR", 12.5f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            EstirarRect(_txtBtnCerrarResContrato.rectTransform);

            _modalResContratoRoot.SetActive(false);
        }

        private void AplicarTemaResultadoContrato()
        {
            if (!_modalResContratoConstruido) return;
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloResContrato.color = p.backdropVeilColor;
            _ventanaResContratoBg.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            Color acentoRes = _resCtrEsFalloGrave ? PotenciaGraficaHardware.ColorRojo : PotenciaGraficaHardware.ColorVerde;
            _franjaResContrato.color = acentoRes;
            _txtResCtrEtiqueta.color = acentoRes;
            _txtResCtrTitulo.color = p.headerTitleColor;
            _txtResCtrCumplimiento.color = p.topAccentStripColor;
            _txtResCtrDesglose.color = p.headerSubtitleColor;
            _txtResCtrMonto.color = acentoRes;
            _txtResCtrResumen.color = p.cardUnlockedDescText;
            EstiloBoton(_btnCerrarResContrato, _bgBtnCerrarResContrato, _txtBtnCerrarResContrato,
                p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 1: EXCLUSIVIDADES OFRECIDAS (DERECHA)
        // ---------------------------------------------------------------------
        private void ConstruirPanelOfrecidas(Transform parent)
        {
            _panelOfrecidasObj = new GameObject("Panel_Ofrecidas", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelOfrecidasObj.transform.SetParent(parent, false);
            EstirarRect(_panelOfrecidasObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelOfrecidasObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Cabecera de Ofrecidas + indicador real de fans permanentes del estudio (sin botón manual)
            GameObject headerRow = new GameObject("CabeceraOfrecidas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelOfrecidasObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 30f;
            hrLe.minHeight = 30f;
            hrLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _tituloSeccionOfrecidas = CrearTexto(headerRow.transform, "TituloOfrecidas", "EXCLUSIVIDADES OFRECIDAS (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionOfrecidas.characterSpacing = 1.8f;
            _tituloSeccionOfrecidas.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _estadoFansOfrecidasText = CrearTexto(headerRow.transform, "EstadoFansOfrecidas", "Fans del estudio: 0", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            _estadoFansOfrecidasText.gameObject.AddComponent<LayoutElement>().preferredWidth = 240f;

            // Zona de tarjetas ofrecidas
            GameObject zonaLista = new GameObject("ZonaMosaicoOfrecidas", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelOfrecidasObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f;
            zlLe.minHeight = 360f;

            _estadoVacioOfrecidasObj = new GameObject("EstadoVacioOfrecidas", typeof(RectTransform), typeof(Image));
            _estadoVacioOfrecidasObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioOfrecidasObj.GetComponent<RectTransform>());
            _estadoVacioOfrecidasBg = _estadoVacioOfrecidasObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioOfrecidasBg);

            _estadoVacioOfrecidasText = CrearTexto(
                _estadoVacioOfrecidasObj.transform,
                "TextoVacioOfrecidas",
                "Aún no tienes ofertas de exclusividad.\nLas fabricantes de consolas te contactarán de forma espontánea cuando tu estudio alcance sus requisitos de fans permanentes.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioOfrecidasText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform eoRt = _estadoVacioOfrecidasText.rectTransform;
            eoRt.anchorMin = Vector2.zero;
            eoRt.anchorMax = Vector2.one;
            eoRt.offsetMin = new Vector2(36f, 20f);
            eoRt.offsetMax = new Vector2(-36f, -20f);

            CrearScrollMosaico(zonaLista.transform, "ScrollMosaicoOfrecidas",
                out _scrollOfrecidasObj, out _scrollOfrecidasBg, out _gridOfrecidasContent);
        }

        // ---------------------------------------------------------------------
        // PESTAÑA 2: EXCLUSIVIDADES FIRMADAS / QUE YA TENEMOS (DERECHA)
        // ---------------------------------------------------------------------
        private void ConstruirPanelFirmadas(Transform parent)
        {
            _panelFirmadasObj = new GameObject("Panel_Firmadas", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelFirmadasObj.transform.SetParent(parent, false);
            EstirarRect(_panelFirmadasObj.GetComponent<RectTransform>());

            VerticalLayoutGroup vlg = _panelFirmadasObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject headerRow = new GameObject("CabeceraFirmadas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerRow.transform.SetParent(_panelFirmadasObj.transform, false);
            LayoutElement hrLe = headerRow.GetComponent<LayoutElement>();
            hrLe.preferredHeight = 30f;
            hrLe.minHeight = 30f;
            hrLe.flexibleHeight = 0f;

            HorizontalLayoutGroup hlg = headerRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            _tituloSeccionFirmadas = CrearTexto(headerRow.transform, "TituloFirmadas", "EXCLUSIVIDADES FIRMADAS (0)", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _tituloSeccionFirmadas.characterSpacing = 1.8f;
            _tituloSeccionFirmadas.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _estadoConfianzaFirmadasText = CrearTexto(headerRow.transform, "ConfianzaComercial", "Confianza comercial: 100%", 12.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            _estadoConfianzaFirmadasText.gameObject.AddComponent<LayoutElement>().preferredWidth = 280f;

            GameObject zonaLista = new GameObject("ZonaMosaicoFirmadas", typeof(RectTransform), typeof(LayoutElement));
            zonaLista.transform.SetParent(_panelFirmadasObj.transform, false);
            LayoutElement zlLe = zonaLista.GetComponent<LayoutElement>();
            zlLe.flexibleHeight = 1f;
            zlLe.minHeight = 360f;

            _estadoVacioFirmadasObj = new GameObject("EstadoVacioFirmadas", typeof(RectTransform), typeof(Image));
            _estadoVacioFirmadasObj.transform.SetParent(zonaLista.transform, false);
            EstirarRect(_estadoVacioFirmadasObj.GetComponent<RectTransform>());
            _estadoVacioFirmadasBg = _estadoVacioFirmadasObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_estadoVacioFirmadasBg);

            _estadoVacioFirmadasText = CrearTexto(
                _estadoVacioFirmadasObj.transform,
                "TextoVacioFirmadas",
                "Todavía no tienes exclusividades firmadas.\nAbre la pestaña 'OFRECIDAS' a la izquierda para revisar propuestas y firmar un contrato.",
                13.5f, FontStyles.Normal, TextAlignmentOptions.Center, usarBold: false);
            _estadoVacioFirmadasText.textWrappingMode = TextWrappingModes.Normal;
            RectTransform efRt = _estadoVacioFirmadasText.rectTransform;
            efRt.anchorMin = Vector2.zero;
            efRt.anchorMax = Vector2.one;
            efRt.offsetMin = new Vector2(36f, 20f);
            efRt.offsetMax = new Vector2(-36f, -20f);

            CrearScrollMosaico(zonaLista.transform, "ScrollMosaicoFirmadas",
                out _scrollFirmadasObj, out _scrollFirmadasBg, out _gridFirmadasContent);
        }

        private void CrearScrollMosaico(
            Transform parent,
            string nombre,
            out GameObject scrollObj,
            out Image scrollBg,
            out RectTransform gridContent)
        {
            scrollObj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObj.transform.SetParent(parent, false);
            EstirarRect(scrollObj.GetComponent<RectTransform>());
            scrollBg = scrollObj.GetComponent<Image>();
            ConfigurarSpriteRedondeado(scrollBg);

            ScrollRect scroll = scrollObj.GetComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = new Vector2(12f, 12f);
            vpRt.offsetMax = new Vector2(-12f, -12f);

            GameObject content = new GameObject("MosaicoGridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            gridContent = content.GetComponent<RectTransform>();
            gridContent.anchorMin = new Vector2(0f, 1f);
            gridContent.anchorMax = new Vector2(1f, 1f);
            gridContent.pivot = new Vector2(0.5f, 1f);
            gridContent.anchoredPosition = Vector2.zero;
            gridContent.sizeDelta = Vector2.zero;

            GridLayoutGroup glg = content.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(280f, 174f);
            glg.spacing = new Vector2(14f, 14f);
            glg.padding = new RectOffset(6, 6, 4, 4);
            glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
            glg.startAxis = GridLayoutGroup.Axis.Horizontal;
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 4;
            glg.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = vpRt;
            scroll.content = gridContent;
        }

        private TarjetaExclusividadUI CrearTarjetaExclusividad(Transform parent, int indice, bool esOferta)
        {
            string prefijo = esOferta ? "OfertaCard" : "FirmadaCard";
            GameObject card = new GameObject($"{prefijo}_{indice + 1}", typeof(RectTransform), typeof(Image), typeof(Button));
            card.transform.SetParent(parent, false);

            Image bg = card.GetComponent<Image>();
            ConfigurarSpriteRedondeado(bg);

            int idxCapturado = indice;
            bool esFirmadaCapturada = !esOferta;
            Button botonTarjeta = card.GetComponent<Button>();
            botonTarjeta.targetGraphic = bg;
            botonTarjeta.onClick.AddListener(() => AbrirModalDetalleOferta(idxCapturado, esFirmadaCapturada));

            GameObject strip = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            strip.transform.SetParent(card.transform, false);
            RectTransform sRt = strip.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0f, 1f);
            sRt.anchorMax = new Vector2(1f, 1f);
            sRt.pivot = new Vector2(0.5f, 1f);
            sRt.sizeDelta = new Vector2(0f, 3.5f);
            sRt.anchoredPosition = Vector2.zero;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject inner = new GameObject("Contenido", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            RectTransform iRt = inner.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.offsetMin = new Vector2(14f, 10f);
            iRt.offsetMax = new Vector2(-14f, -10f);

            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Fila superior: Etiqueta + Duración
            GameObject topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(inner.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 16f;

            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 8f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI estadoTxt = CrearTexto(topRow.transform, "Estado", esOferta ? "OFERTA DISPONIBLE" : "CONTRATO ACTIVO", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            estadoTxt.characterSpacing = 1.4f;
            estadoTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI duracionTxt = CrearTexto(topRow.transform, "Duracion", "Duración: 1 año", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight, usarBold: true);
            duracionTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 148f;

            // Nombre de la empresa
            TextMeshProUGUI nombreTxt = CrearTexto(inner.transform, "NombreEmpresa", "Empresa", 18.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            nombreTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

            // Fila de métricas (Dinero USD + Puntos de Investigación)
            GameObject metricsRow = new GameObject("MetricasRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            metricsRow.transform.SetParent(inner.transform, false);
            metricsRow.GetComponent<LayoutElement>().preferredHeight = 46f;

            HorizontalLayoutGroup mHlg = metricsRow.GetComponent<HorizontalLayoutGroup>();
            mHlg.spacing = 10f;
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = true;
            mHlg.childForceExpandHeight = true;

            // Caja Pago USD
            GameObject dineroBox = new GameObject("PagoBox", typeof(RectTransform), typeof(Image));
            dineroBox.transform.SetParent(metricsRow.transform, false);
            Image dineroBg = dineroBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(dineroBg);
            dineroBg.raycastTarget = false;
            TextMeshProUGUI dineroTxt = CrearTexto(dineroBox.transform, "PagoText", "$0 USD", 13f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            dineroTxt.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(dineroTxt.rectTransform);

            // Caja Puntos de Investigación
            GameObject puntosBox = new GameObject("PuntosBox", typeof(RectTransform), typeof(Image));
            puntosBox.transform.SetParent(metricsRow.transform, false);
            Image puntosBg = puntosBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(puntosBg);
            puntosBg.raycastTarget = false;
            TextMeshProUGUI puntosTxt = CrearTexto(puntosBox.transform, "PuntosText", "+0 PTS", 13f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            puntosTxt.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(puntosTxt.rectTransform);

            // Espaciador flexible
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(inner.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

            string textoPie = esOferta
                ? "Seleccionar para ver indicaciones y requisitos  ›"
                : "Seleccionar para ver especificaciones y gestionar  ›";
            TextMeshProUGUI pieSeleccion = CrearTexto(inner.transform, "PieSeleccion", textoPie, 11.5f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            LayoutElement pieLe = pieSeleccion.gameObject.AddComponent<LayoutElement>();
            pieLe.preferredHeight = 26f;
            pieLe.minHeight = 26f;

            return new TarjetaExclusividadUI
            {
                root = card,
                fondo = bg,
                botonTarjeta = botonTarjeta,
                franjaSuperior = stripImg,
                etiquetaEstado = estadoTxt,
                nombreEmpresaText = nombreTxt,
                duracionText = duracionTxt,
                dineroBg = dineroBg,
                dineroText = dineroTxt,
                puntosBg = puntosBg,
                puntosText = puntosTxt,
                textoPieSeleccion = pieSeleccion,
                botonAccion = null,
                botonAccionBg = null,
                botonAccionText = null
            };
        }

        private void ConstruirModalDetalleOferta(Transform parent)
        {
            _modalDetalleRoot = new GameObject("ModalDetalleExclusividad", typeof(RectTransform), typeof(Image));
            _modalDetalleRoot.transform.SetParent(parent, false);
            EstirarRect(_modalDetalleRoot.GetComponent<RectTransform>());
            _detalleVeloBg = _modalDetalleRoot.GetComponent<Image>();
            _detalleVeloBg.raycastTarget = true;

            GameObject ventana = new GameObject("VentanaDetalleOferta", typeof(RectTransform), typeof(Image), typeof(Outline));
            ventana.transform.SetParent(_modalDetalleRoot.transform, false);
            RectTransform vRt = ventana.GetComponent<RectTransform>();
            vRt.anchorMin = new Vector2(0.08f, 0.06f);
            vRt.anchorMax = new Vector2(0.92f, 0.94f);
            vRt.offsetMin = Vector2.zero;
            vRt.offsetMax = Vector2.zero;
            _detallePanelBg = ventana.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_detallePanelBg);
            Outline outline = ventana.GetComponent<Outline>();
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.effectColor = new Color(1f, 1f, 1f, 0.14f);

            // Franja superior de acento
            GameObject franja = new GameObject("FranjaTopDetalle", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(ventana.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 4f);
            fRt.anchoredPosition = Vector2.zero;
            _detalleFranjaTop = franja.GetComponent<Image>();
            _detalleFranjaTop.raycastTarget = false;

            // Botón "X" en la esquina superior derecha
            CrearBoton(ventana.transform, "BtnCerrarDetalleX", "X", 15f, FontStyles.Bold,
                out _btnCerrarDetalleX, out _bgBtnCerrarDetalleX, out _txtBtnCerrarDetalleX);
            RectTransform xRt = _btnCerrarDetalleX.GetComponent<RectTransform>();
            xRt.anchorMin = new Vector2(1f, 1f);
            xRt.anchorMax = new Vector2(1f, 1f);
            xRt.pivot = new Vector2(1f, 1f);
            xRt.sizeDelta = new Vector2(34f, 34f);
            xRt.anchoredPosition = new Vector2(-14f, -14f);
            _btnCerrarDetalleX.onClick.AddListener(CerrarModalDetalleOferta);

            // Contenido vertical interior
            GameObject contenido = new GameObject("ContenidoDetalle", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contenido.transform.SetParent(ventana.transform, false);
            RectTransform cRt = contenido.GetComponent<RectTransform>();
            cRt.anchorMin = Vector2.zero;
            cRt.anchorMax = Vector2.one;
            cRt.offsetMin = new Vector2(24f, 20f);
            cRt.offsetMax = new Vector2(-24f, -18f);

            VerticalLayoutGroup vlg = contenido.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Cabecera (dejando margen derecho libre para la "X")
            GameObject headerBox = new GameObject("CabeceraDetalle", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            headerBox.transform.SetParent(contenido.transform, false);
            headerBox.GetComponent<LayoutElement>().preferredHeight = 76f;
            VerticalLayoutGroup hVlg = headerBox.GetComponent<VerticalLayoutGroup>();
            hVlg.padding = new RectOffset(0, 44, 0, 0);
            hVlg.spacing = 3f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true;
            hVlg.childForceExpandHeight = false;

            _detalleEtiquetaText = CrearTexto(headerBox.transform, "Etiqueta", "PROPUESTA DE EXCLUSIVIDAD", 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _detalleEtiquetaText.characterSpacing = 1.8f;
            _detalleEtiquetaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;

            _detalleEmpresaText = CrearTexto(headerBox.transform, "Empresa", "Empresa", 23f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _detalleEmpresaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            _detalleConsolaText = CrearTexto(headerBox.transform, "Consola", "Consola exclusiva:", 13.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft, usarBold: false);
            _detalleConsolaText.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            // Divisor
            GameObject div = new GameObject("DivisorDetalle", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(contenido.transform, false);
            div.GetComponent<LayoutElement>().preferredHeight = 1.5f;
            _detalleLineaDiv = div.GetComponent<Image>();
            _detalleLineaDiv.raycastTarget = false;

            // Fila de Pago USD + Puntos de Investigación
            GameObject metricas = new GameObject("MetricasDetalle", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            metricas.transform.SetParent(contenido.transform, false);
            metricas.GetComponent<LayoutElement>().preferredHeight = 58f;
            HorizontalLayoutGroup mHlg = metricas.GetComponent<HorizontalLayoutGroup>();
            mHlg.spacing = 12f;
            mHlg.childControlWidth = true;
            mHlg.childControlHeight = true;
            mHlg.childForceExpandWidth = true;
            mHlg.childForceExpandHeight = true;

            GameObject pagoBox = new GameObject("PagoDetalleBox", typeof(RectTransform), typeof(Image));
            pagoBox.transform.SetParent(metricas.transform, false);
            _detallePagoBoxBg = pagoBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_detallePagoBoxBg);
            _detallePagoBoxBg.raycastTarget = false;
            _detallePagoText = CrearTexto(pagoBox.transform, "PagoDetalleText", "$0 USD", 15f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            _detallePagoText.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_detallePagoText.rectTransform);

            GameObject ptsBox = new GameObject("PuntosDetalleBox", typeof(RectTransform), typeof(Image));
            ptsBox.transform.SetParent(metricas.transform, false);
            _detallePuntosBoxBg = ptsBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_detallePuntosBoxBg);
            _detallePuntosBoxBg.raycastTarget = false;
            _detallePuntosText = CrearTexto(ptsBox.transform, "PuntosDetalleText", "+0 PTS", 15f, FontStyles.Bold, TextAlignmentOptions.Center, usarBold: true);
            _detallePuntosText.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_detallePuntosText.rectTransform);

            // Caja de Indicaciones del Videojuego (con scroll por seguridad si crece el texto)
            GameObject indicacionesBox = new GameObject("IndicacionesBox", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            indicacionesBox.transform.SetParent(contenido.transform, false);
            LayoutElement indLe = indicacionesBox.GetComponent<LayoutElement>();
            indLe.flexibleHeight = 1f;
            indLe.minHeight = 200f;
            _detalleIndicacionesBoxBg = indicacionesBox.GetComponent<Image>();
            ConfigurarSpriteRedondeado(_detalleIndicacionesBoxBg);

            VerticalLayoutGroup indVlg = indicacionesBox.GetComponent<VerticalLayoutGroup>();
            indVlg.padding = new RectOffset(16, 16, 12, 12);
            indVlg.spacing = 8f;
            indVlg.childControlWidth = true;
            indVlg.childControlHeight = true;
            indVlg.childForceExpandWidth = true;
            indVlg.childForceExpandHeight = false;

            _detalleTituloIndicacionesText = CrearTexto(indicacionesBox.transform, "TituloIndicaciones", "INDICACIONES Y REQUISITOS DEL VIDEOJUEGO", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft, usarBold: true);
            _detalleTituloIndicacionesText.characterSpacing = 1.6f;
            _detalleTituloIndicacionesText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            GameObject scrollObj = new GameObject("ScrollIndicaciones", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(indicacionesBox.transform, false);
            scrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            _detalleIndicacionesScroll = scrollObj.GetComponent<ScrollRect>();
            _detalleIndicacionesScroll.horizontal = false;
            _detalleIndicacionesScroll.vertical = true;
            _detalleIndicacionesScroll.movementType = ScrollRect.MovementType.Clamped;
            _detalleIndicacionesScroll.scrollSensitivity = 24f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            EstirarRect(viewport.GetComponent<RectTransform>());

            GameObject contentTxtObj = new GameObject("ContentIndicaciones", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentTxtObj.transform.SetParent(viewport.transform, false);
            RectTransform ctRt = contentTxtObj.GetComponent<RectTransform>();
            ctRt.anchorMin = new Vector2(0f, 1f);
            ctRt.anchorMax = new Vector2(1f, 1f);
            ctRt.pivot = new Vector2(0.5f, 1f);
            ctRt.anchoredPosition = Vector2.zero;
            ctRt.sizeDelta = Vector2.zero;

            VerticalLayoutGroup ctVlg = contentTxtObj.GetComponent<VerticalLayoutGroup>();
            ctVlg.childControlWidth = true;
            ctVlg.childControlHeight = true;
            ctVlg.childForceExpandWidth = true;
            ctVlg.childForceExpandHeight = false;
            contentTxtObj.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _detalleIndicacionesText = CrearTexto(contentTxtObj.transform, "TextoIndicaciones", "", 13f, FontStyles.Normal, TextAlignmentOptions.TopLeft, usarBold: false);
            _detalleIndicacionesText.textWrappingMode = TextWrappingModes.Normal;
            _detalleIndicacionesText.overflowMode = TextOverflowModes.Overflow;
            _detalleIndicacionesText.lineSpacing = 4f;

            _detalleIndicacionesScroll.viewport = viewport.GetComponent<RectTransform>();
            _detalleIndicacionesScroll.content = ctRt;

            // Botón inferior ACEPTAR EXCLUSIVIDAD
            CrearBoton(contenido.transform, "BtnAceptarDesdeDetalle", "ACEPTAR EXCLUSIVIDAD", 14f, FontStyles.Bold,
                out _btnAceptarDetalle, out _bgBtnAceptarDetalle, out _txtBtnAceptarDetalle);
            LayoutElement acLe = _btnAceptarDetalle.gameObject.AddComponent<LayoutElement>();
            acLe.preferredHeight = 44f;
            acLe.minHeight = 44f;
            _btnAceptarDetalle.onClick.AddListener(OnConfirmarAceptarDesdeDetalle);

            // Asegurar que la "X" siempre quede al frente sobre el contenido
            _btnCerrarDetalleX.transform.SetAsLastSibling();

            _modalDetalleRoot.SetActive(false);
        }

        private void ConstruirBarraInferior(Transform parent)
        {
            GameObject footer = new GameObject("BarraInferior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(parent, false);
            LayoutElement fLe = footer.GetComponent<LayoutElement>();
            fLe.preferredHeight = 42f;
            fLe.minHeight = 42f;
            fLe.flexibleHeight = 0f;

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
            _btnCerrar.onClick.AddListener(CerrarInterfazExclusividades);
        }

        // =====================================================================
        // ACTUALIZACIÓN DE CONTENIDO Y TEMA 60-30-10
        // =====================================================================

        private void RefrescarContenidoCompleto()
        {
            if (!_uiConstruida || logicaExclusividad == null)
            {
                return;
            }

            IReadOnlyList<Empresas> ofrecidas = logicaExclusividad.ExclusividadDisponibles;
            IReadOnlyList<Empresas> firmadas = logicaExclusividad.ExclusividadFirmadas;

            if (_modalDetalleAbierto)
            {
                int totalListaDetalle = _detalleEsFirmada ? firmadas.Count : ofrecidas.Count;
                if (_indiceOfertaDetalle < 0 || _indiceOfertaDetalle >= totalListaDetalle)
                {
                    CerrarModalDetalleOferta();
                }
            }
            int confianzaPct = Mathf.RoundToInt(logicaExclusividad.FactorConfianza * 100f);
            int conflictos = logicaExclusividad.ConflictosAcumulados;

            // Cabecera y botones laterales
            if (_resumenHeaderText != null)
            {
                _resumenHeaderText.text = conflictos > 0
                    ? $"Firmadas: {firmadas.Count}  •  Confianza: {confianzaPct}% ({conflictos} conf.)"
                    : $"Firmadas: {firmadas.Count}  •  Confianza: {confianzaPct}%";
            }

            IReadOnlyList<DatosContratoSoftware> encargos = logicaContratosSoftware != null
                ? logicaContratosSoftware.OfertasDisponibles
                : Array.Empty<DatosContratoSoftware>();

            if (_txtTabEncargos != null)
            {
                _txtTabEncargos.text = $"ENCARGOS ({encargos.Count})\n<size=11>Contratos software</size>";
            }

            if (_txtTabOfrecidas != null)
            {
                _txtTabOfrecidas.text = $"EXCLUSIVAS ({ofrecidas.Count})\n<size=11>Ofertas consolas</size>";
            }

            if (_txtTabFirmadas != null)
            {
                _txtTabFirmadas.text = $"FIRMADAS ({firmadas.Count})\n<size=11>Contratos activos</size>";
            }

            // 0. Refrescar Encargos de Software Externos (2 columnas compactas)
            if (_tituloSeccionEncargos != null)
            {
                _tituloSeccionEncargos.text = $"ENCARGOS DE SOFTWARE DISPONIBLES ({encargos.Count})";
            }
            if (_resumenStatsEncargosText != null && logicaContratosSoftware != null)
            {
                _resumenStatsEncargosText.text = $"Completados: {logicaContratosSoftware.ContratosCompletados}  •  Ganado: ${logicaContratosSoftware.IngresosTotalesContratosUSD:N0} USD";
            }
            if (_contentEncargos != null)
            {
                for (int i = _contentEncargos.childCount - 1; i >= 0; i--)
                {
                    Destroy(_contentEncargos.GetChild(i).gameObject);
                }
                _tarjetasEncargos.Clear();

                bool hayEncargos = encargos.Count > 0;
                if (_estadoVacioEncargosObj != null) _estadoVacioEncargosObj.SetActive(!hayEncargos);
                if (_scrollEncargosObj != null) _scrollEncargosObj.SetActive(hayEncargos);

                for (int i = 0; i < encargos.Count; i += 2)
                {
                    GameObject row = new GameObject($"FilaEncargo_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                    row.transform.SetParent(_contentEncargos, false);
                    row.GetComponent<LayoutElement>().flexibleHeight = 0f;
                    HorizontalLayoutGroup rHlg = row.GetComponent<HorizontalLayoutGroup>();
                    rHlg.spacing = 10f; rHlg.childAlignment = TextAnchor.UpperCenter;
                    rHlg.childControlWidth = true; rHlg.childControlHeight = true;
                    rHlg.childForceExpandWidth = true; rHlg.childForceExpandHeight = false;

                    _tarjetasEncargos.Add(CrearTarjetaEncargo(row.transform, encargos[i]));
                    if (i + 1 < encargos.Count)
                    {
                        _tarjetasEncargos.Add(CrearTarjetaEncargo(row.transform, encargos[i + 1]));
                    }
                    else
                    {
                        GameObject sp = new GameObject("SpacerEncargo", typeof(RectTransform), typeof(LayoutElement));
                        sp.transform.SetParent(row.transform, false);
                        LayoutElement spLe = sp.GetComponent<LayoutElement>();
                        spLe.minWidth = 0f; spLe.preferredWidth = 0f; spLe.flexibleWidth = 1f;
                        spLe.minHeight = 148f; spLe.preferredHeight = 148f; spLe.flexibleHeight = 0f;
                    }
                }
                Canvas.ForceUpdateCanvases();
                LayoutRebuilder.ForceRebuildLayoutImmediate(_contentEncargos);
            }

            // 1. Refrescar Ofrecidas (estrictamente basadas en fans permanentes reales del estudio)
            long fansEstudio = logicaExclusividad.ObtenerFansEstudioActuales();
            if (_tituloSeccionOfrecidas != null)
            {
                _tituloSeccionOfrecidas.text = $"EXCLUSIVIDADES OFRECIDAS ({ofrecidas.Count})";
            }
            if (_estadoFansOfrecidasText != null)
            {
                _estadoFansOfrecidasText.text = $"Fans del estudio: {fansEstudio:N0}";
            }

            bool hayOfrecidas = ofrecidas.Count > 0;
            _estadoVacioOfrecidasObj.SetActive(!hayOfrecidas);
            _scrollOfrecidasObj.SetActive(hayOfrecidas);

            if (!hayOfrecidas && _estadoVacioOfrecidasText != null)
            {
                long proxUmbral = Exclusividad.ObtenerProximoUmbralFans(fansEstudio, out string proxEmpresas);
                List<string> elegibles = logicaExclusividad.ObtenerNombresEmpresasElegiblesActualmente();

                if (elegibles.Count == 0)
                {
                    _estadoVacioOfrecidasText.text =
                        $"Aún no tienes ofertas de exclusividad.\nLas fabricantes de consolas te contactarán de forma aleatoria cuando ganes más fans permanentes lanzando juegos.\n\nFans actuales: {fansEstudio:N0}  •  Próximo umbral: {proxUmbral:N0} fans ({proxEmpresas}).";
                }
                else
                {
                    string textoProx = proxUmbral > 0L
                        ? $"\nPróximo umbral: {proxUmbral:N0} fans ({proxEmpresas})."
                        : "\nYa cumples el requisito de fans de todas las fabricantes.";
                    _estadoVacioOfrecidasText.text =
                        $"No hay propuestas pendientes en este momento.\nCon {fansEstudio:N0} fans permanentes, compañías como {string.Join(", ", elegibles)} pueden contactarte de forma espontánea, especialmente meses antes de lanzar una nueva consola.{textoProx}";
                }
            }

            while (_tarjetasOfrecidas.Count < ofrecidas.Count)
            {
                _tarjetasOfrecidas.Add(CrearTarjetaExclusividad(_gridOfrecidasContent, _tarjetasOfrecidas.Count, esOferta: true));
            }

            for (int i = 0; i < _tarjetasOfrecidas.Count; i++)
            {
                TarjetaExclusividadUI card = _tarjetasOfrecidas[i];
                if (i < ofrecidas.Count)
                {
                    Empresas datos = ofrecidas[i];
                    card.root.SetActive(true);
                    int bonoExpoPct = Mathf.RoundToInt(datos.bonoExposicionMarketingPorcentaje * 100f);
                    string encargoTxt = datos.EsEncargoEspecifico
                        ? $" • Pide: {(!string.IsNullOrEmpty(datos.idGeneroRequerido) ? datos.idGeneroRequerido : "Libre")}"
                        : "";
                    card.etiquetaEstado.text = datos.esProximaConsolaDevKit
                        ? $"DEVKIT / LANZAMIENTO{encargoTxt}"
                        : $"OFERTA • +{bonoExpoPct}% EXPO{encargoTxt}";
                    card.nombreEmpresaText.text = !string.IsNullOrWhiteSpace(datos.nombreConsolaObjetivo)
                        ? $"{datos.nombreEmpresa} — {datos.nombreConsolaObjetivo}"
                        : datos.nombreEmpresa;
                    card.duracionText.text = $"Plazo: {datos.ObtenerTextoDuracion()}";
                    card.dineroText.text = $"<size=10>PAGO OFRECIDO</size>\n<b>${datos.pagoExclusividadUSD:N0} USD</b>";
                    card.puntosText.text = "<size=10>BECA I+D</size>\n<b>+25% AVANCE</b>";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            // 2. Refrescar Firmadas
            if (_tituloSeccionFirmadas != null)
            {
                _tituloSeccionFirmadas.text = $"EXCLUSIVIDADES FIRMADAS ({firmadas.Count})";
            }

            if (_estadoConfianzaFirmadasText != null)
            {
                _estadoConfianzaFirmadasText.text = conflictos > 0
                    ? $"Conflictos: {conflictos}  •  Confianza: {confianzaPct}%"
                    : $"Confianza comercial: {confianzaPct}%";
            }

            bool hayFirmadas = firmadas.Count > 0;
            _estadoVacioFirmadasObj.SetActive(!hayFirmadas);
            _scrollFirmadasObj.SetActive(hayFirmadas);

            while (_tarjetasFirmadas.Count < firmadas.Count)
            {
                _tarjetasFirmadas.Add(CrearTarjetaExclusividad(_gridFirmadasContent, _tarjetasFirmadas.Count, esOferta: false));
            }

            for (int i = 0; i < _tarjetasFirmadas.Count; i++)
            {
                TarjetaExclusividadUI card = _tarjetasFirmadas[i];
                if (i < firmadas.Count)
                {
                    Empresas datos = firmadas[i];
                    card.root.SetActive(true);
                    int bonoExpoPct = Mathf.RoundToInt(datos.bonoExposicionMarketingPorcentaje * 100f);
                    card.etiquetaEstado.text = datos.esProximaConsolaDevKit
                        ? "DEVKIT ACTIVO • TÍTULO DE LANZAMIENTO"
                        : $"CONTRATO ACTIVO • +{bonoExpoPct}% EXPO • {datos.ObtenerResumenRequisitosTecnicos()}";
                    card.nombreEmpresaText.text = !string.IsNullOrWhiteSpace(datos.nombreConsolaObjetivo)
                        ? $"{datos.nombreEmpresa} — {datos.nombreConsolaObjetivo}"
                        : datos.nombreEmpresa;
                    card.duracionText.text = $"Plazo: {datos.ObtenerTextoDuracion()}";
                    card.dineroText.text = $"<size=10>PAGO RECIBIDO</size>\n<b>${datos.pagoExclusividadUSD:N0} USD</b>";
                    card.puntosText.text = "<size=10>BECA I+D</size>\n<b>+25% AVANCE</b>";
                }
                else
                {
                    card.root.SetActive(false);
                }
            }

            ScrollRect srOf = _scrollOfrecidasObj.GetComponent<ScrollRect>();
            if (srOf != null) srOf.verticalNormalizedPosition = 1f;
            ScrollRect srFi = _scrollFirmadasObj.GetComponent<ScrollRect>();
            if (srFi != null) srFi.verticalNormalizedPosition = 1f;

            AjustarCeldasCuadricula4Columnas(_gridOfrecidasContent);
            AjustarCeldasCuadricula4Columnas(_gridFirmadasContent);
        }

        private static void AjustarCeldasCuadricula4Columnas(RectTransform gridContent)
        {
            if (gridContent == null) return;
            GridLayoutGroup glg = gridContent.GetComponent<GridLayoutGroup>();
            RectTransform viewport = gridContent.parent as RectTransform;
            if (glg == null || viewport == null) return;

            Canvas.ForceUpdateCanvases();
            float anchoDisponible = viewport.rect.width;
            if (anchoDisponible < 400f) anchoDisponible = 1200f;

            const int columnas = 4;
            float espaciadoTotal = glg.padding.left + glg.padding.right + (glg.spacing.x * (columnas - 1));
            float anchoCelda = Mathf.Max(220f, Mathf.Floor((anchoDisponible - espaciadoTotal) / columnas));
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = columnas;
            glg.cellSize = new Vector2(anchoCelda, 174f);
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida)
            {
                return;
            }

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _resumenHeaderText.color = p.topAccentStripColor;

            Color panelContenedorSutil = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.05f, 0.10f, 0.36f);

            _sidebarFondoImage.color = panelContenedorSutil;

            AplicarEstiloPestanaLateral(_btnTabEncargos, _bgTabEncargos, _franjaTabEncargos, _txtTabEncargos, _pestanaActiva == PestanaExclusividad.Encargos, in p);
            AplicarEstiloPestanaLateral(_btnTabOfrecidas, _bgTabOfrecidas, _franjaTabOfrecidas, _txtTabOfrecidas, _pestanaActiva == PestanaExclusividad.Ofrecidas, in p);
            AplicarEstiloPestanaLateral(_btnTabFirmadas, _bgTabFirmadas, _franjaTabFirmadas, _txtTabFirmadas, _pestanaActiva == PestanaExclusividad.Firmadas, in p);

            // Pestaña 0: Encargos de Software
            if (_tituloSeccionEncargos != null) _tituloSeccionEncargos.color = p.headerSubtitleColor;
            if (_resumenStatsEncargosText != null) _resumenStatsEncargosText.color = p.moneyGoldAccentColor;
            if (_estadoVacioEncargosBg != null) _estadoVacioEncargosBg.color = panelContenedorSutil;
            if (_estadoVacioEncargosText != null) _estadoVacioEncargosText.color = p.headerSubtitleColor;
            if (_scrollEncargosBg != null) _scrollEncargosBg.color = panelContenedorSutil;

            for (int i = 0; i < _tarjetasEncargos.Count; i++)
            {
                var c = _tarjetasEncargos[i];
                if (c == null || c.fondo == null) continue;
                c.fondo.color = p.cardUnlockedBg;
                c.franja.color = c.contrato.nivel == NivelContratoSoftware.Corporativo
                    ? p.moneyGoldAccentColor
                    : (c.contrato.nivel == NivelContratoSoftware.Mediano ? p.topAccentStripColor : PotenciaGraficaHardware.ColorVerde);
                c.txtNivelEmpresa.color = c.franja.color;
                c.txtCaducidad.color = c.contrato.diasParaCaducarOferta <= 15
                    ? PotenciaGraficaHardware.ColorRojo
                    : (c.contrato.diasParaCaducarOferta <= 30 ? PotenciaGraficaHardware.ColorAmarillo : p.headerSubtitleColor);
                c.txtTitulo.color = p.cardUnlockedTitleText;
                c.txtDesc.color = p.cardUnlockedDescText;
                c.txtRequisitos.color = p.topAccentStripColor;
                c.txtPago.color = p.moneyGoldAccentColor;
                EstiloBoton(c.btnAceptar, c.bgBtnAceptar, c.txtBtnAceptar,
                    p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
            }

            // Pestaña 1: Ofrecidas
            _tituloSeccionOfrecidas.color = p.headerSubtitleColor;
            if (_estadoFansOfrecidasText != null) _estadoFansOfrecidasText.color = p.topAccentStripColor;
            _estadoVacioOfrecidasBg.color = panelContenedorSutil;
            _estadoVacioOfrecidasText.color = p.headerSubtitleColor;
            _scrollOfrecidasBg.color = panelContenedorSutil;

            for (int i = 0; i < _tarjetasOfrecidas.Count; i++)
            {
                AplicarEstiloTarjeta(_tarjetasOfrecidas[i], esOferta: true, in p);
            }

            // Pestaña 2: Firmadas
            _tituloSeccionFirmadas.color = p.headerSubtitleColor;
            _estadoConfianzaFirmadasText.color = p.topAccentStripColor;
            _estadoVacioFirmadasBg.color = panelContenedorSutil;
            _estadoVacioFirmadasText.color = p.headerSubtitleColor;
            _scrollFirmadasBg.color = panelContenedorSutil;

            for (int i = 0; i < _tarjetasFirmadas.Count; i++)
            {
                AplicarEstiloTarjeta(_tarjetasFirmadas[i], esOferta: false, in p);
            }

            // Pie de página
            _mensajeEstadoFooterText.color = p.headerSubtitleColor;
            EstiloBoton(_btnCerrar, _bgBtnCerrar, _txtBtnCerrar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            // Modal de detalle de oferta
            if (_modalDetalleRoot != null)
            {
                Color veloDet = p.backdropVeilColor;
                veloDet.a = Mathf.Max(veloDet.a, 0.74f);
                _detalleVeloBg.color = veloDet;
                _detallePanelBg.color = p.modalPanelBackground;
                _detalleFranjaTop.color = p.topAccentStripColor;
                _detalleLineaDiv.color = p.headerDividerColor;

                _detalleEtiquetaText.color = p.topAccentStripColor;
                _detalleEmpresaText.color = p.headerTitleColor;
                _detalleConsolaText.color = p.headerSubtitleColor;

                _detallePagoBoxBg.color = p.cardUnlockedBadgeBg;
                _detallePagoText.color = p.topAccentStripColor;
                _detallePuntosBoxBg.color = p.cardUnlockedBadgeBg;
                _detallePuntosText.color = p.cardUnlockedTitleText;

                _detalleIndicacionesBoxBg.color = panelContenedorSutil;
                _detalleTituloIndicacionesText.color = p.topAccentStripColor;
                _detalleIndicacionesText.color = p.cardUnlockedTitleText;

                EstiloBoton(_btnCerrarDetalleX, _bgBtnCerrarDetalleX, _txtBtnCerrarDetalleX,
                    p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

                if (_detalleEsFirmada)
                {
                    Color dangerBg = p.isCoffeeCreamTheme ? new Color32(178, 56, 48, 255) : new Color32(185, 48, 58, 255);
                    Color dangerHover = p.isCoffeeCreamTheme ? new Color32(204, 68, 58, 255) : new Color32(220, 62, 74, 255);
                    Color dangerPressed = p.isCoffeeCreamTheme ? new Color32(138, 38, 32, 255) : new Color32(142, 32, 42, 255);
                    Color dangerText = new Color32(252, 248, 248, 255);

                    EstiloBoton(_btnAceptarDetalle, _bgBtnAceptarDetalle, _txtBtnAceptarDetalle,
                        dangerBg, dangerHover, dangerPressed, dangerText);
                }
                else
                {
                    EstiloBoton(_btnAceptarDetalle, _bgBtnAceptarDetalle, _txtBtnAceptarDetalle,
                        p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
                }
            }
        }

        private static void AplicarEstiloTarjeta(TarjetaExclusividadUI card, bool esOferta, in GameCreationModalPalette p)
        {
            if (card == null) return;

            card.franjaSuperior.color = p.topAccentStripColor;
            card.etiquetaEstado.color = p.topAccentStripColor;
            card.nombreEmpresaText.color = p.cardUnlockedTitleText;
            card.duracionText.color = p.cardUnlockedDescText;

            card.dineroBg.color = p.cardUnlockedBadgeBg;
            card.dineroText.color = p.topAccentStripColor;

            card.puntosBg.color = p.cardUnlockedBadgeBg;
            card.puntosText.color = p.cardUnlockedTitleText;

            if (card.botonTarjeta != null)
            {
                card.fondo.color = Color.white;
                ColorBlock cb = card.botonTarjeta.colors;
                cb.normalColor = p.cardUnlockedBg;
                cb.highlightedColor = p.cardUnlockedHoverBg;
                cb.pressedColor = p.cardUnlockedPressedBg;
                cb.selectedColor = p.cardUnlockedBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                card.botonTarjeta.colors = cb;
            }
            else
            {
                card.fondo.color = p.cardUnlockedBg;
            }

            if (card.textoPieSeleccion != null)
            {
                card.textoPieSeleccion.color = p.topAccentStripColor;
            }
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
