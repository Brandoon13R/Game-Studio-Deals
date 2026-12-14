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
    /// Pantalla modal de selección para iniciar una Secuela (numeración romana automática)
    /// o un Remake Clásico (regla de mínimo 5 años en el mercado).
    /// Respeta la arquitectura POO y los temas de MenuThemeController.
    /// </summary>
    public class InterfazSelectorSagaRemake : MonoBehaviour
    {
        private class FilaCandidatoUI
        {
            public int indice;
            public bool elegible;
            public bool seleccionada;
            public Image fondo;
            public Image franja;
            public Button boton;
            public TextMeshProUGUI txtTitulo;
            public TextMeshProUGUI txtSubtitulo;
            public Image bgBadge;
            public TextMeshProUGUI txtBadge;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private DimensionEstiloVisual dimensionEstiloVisual;
        [SerializeField] private InterfazDimensionVisual interfazDimensionVisual;
        [SerializeField] private InterfazMotoresGraficos interfazMotoresGraficos;
        [SerializeField] private InterfazMenuProyectos interfazMenuProyectos;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private MenuThemeController themeController;

        private GameObject _root;
        private CanvasGroup _canvasGroup;
        private Image _fondoPantalla;
        private Image _franjaTop;

        private TextMeshProUGUI _txtMigas;
        private TextMeshProUGUI _txtTitulo;
        private TextMeshProUGUI _txtSubtitulo;
        private Image _lineaHeader;

        // Izquierda: Lista de sagas / clásicos
        private Image _bgColIzq;
        private TextMeshProUGUI _txtTitColIzq;
        private RectTransform _contenedorLista;
        private TextMeshProUGUI _txtSinJuegos;
        private readonly List<FilaCandidatoUI> _filas = new List<FilaCandidatoUI>();

        // Derecha: Detalle del proyecto a generar
        private Image _bgColDer;
        private Image _bgBannerTitulo;
        private TextMeshProUGUI _txtEtiquetaModo;
        private TextMeshProUGUI _txtTituloNuevo;
        private TextMeshProUGUI _txtResumenOrigen;
        private Image _bgCajaReglas;
        private TextMeshProUGUI _txtTituloReglas;
        private TextMeshProUGUI _txtCuerpoReglas;
        private Image _bgCajaAviso;
        private TextMeshProUGUI _txtAvisoEstado;

        // Footer
        private Image _lineaFooter;
        private Button _btnVolver;
        private Image _bgBtnVolver;
        private TextMeshProUGUI _txtBtnVolver;
        private TextMeshProUGUI _txtFeedback;
        private Button _btnContinuar;
        private Image _bgBtnContinuar;
        private TextMeshProUGUI _txtBtnContinuar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private ModoSelectorSaga _modoActual = ModoSelectorSaga.Secuela;

        private List<InfoElegibilidadSecuela> _candidatosSecuela = new List<InfoElegibilidadSecuela>();
        private List<InfoElegibilidadRemake> _candidatosRemake = new List<InfoElegibilidadRemake>();
        private int _indiceSeleccionado = -1;

        public bool EstaAbierto => _estaAbierto;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null) themeController.OnThemeApplied += HandleThemeApplied;
        }

        private void OnDisable()
        {
            if (themeController != null) themeController.OnThemeApplied -= HandleThemeApplied;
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
            if (esc) VolverAMenuProyectos();
        }

        private void ResolverReferencias()
        {
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (tematicasJuegos == null) tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (generosJuegos == null) generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>(FindObjectsInactive.Include);
            if (dimensionEstiloVisual == null) dimensionEstiloVisual = GetComponent<DimensionEstiloVisual>() ?? FindAnyObjectByType<DimensionEstiloVisual>(FindObjectsInactive.Include);
            if (interfazDimensionVisual == null) interfazDimensionVisual = GetComponent<InterfazDimensionVisual>() ?? FindAnyObjectByType<InterfazDimensionVisual>(FindObjectsInactive.Include);
            if (interfazMotoresGraficos == null) interfazMotoresGraficos = GetComponent<InterfazMotoresGraficos>() ?? FindAnyObjectByType<InterfazMotoresGraficos>(FindObjectsInactive.Include);
            if (interfazMenuProyectos == null) interfazMenuProyectos = GetComponent<InterfazMenuProyectos>() ?? FindAnyObjectByType<InterfazMenuProyectos>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (themeController == null) themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
        }

        public void AbrirSelector(ModoSelectorSaga modo, TMP_FontAsset fuenteReferencia = null)
        {
            ResolverReferencias();
            _modoActual = modo;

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

            _estaAbierto = true;
            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            RefrescarCatalogoYDetalle();
            AplicarTemaVisual();
        }

        public void CerrarSelector()
        {
            _estaAbierto = false;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            if (_root != null) _root.SetActive(false);
        }

        private void VolverAMenuProyectos()
        {
            CerrarSelector();
            if (interfazMenuProyectos != null)
            {
                interfazMenuProyectos.AbrirMenuProyectos(_fuenteUI);
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private int ObtenerAnoActual()
        {
            if (timeControlManager != null) return timeControlManager.CurrentYear;
            return logicaVideoJuegos != null ? logicaVideoJuegos.AnoActualJuego : 2000;
        }

        // =====================================================================
        // REFRESCO DE CANDIDATOS Y PANEL DE DETALLE
        // =====================================================================

        private void RefrescarCatalogoYDetalle()
        {
            int ano = ObtenerAnoActual();
            LimpiarListaUI();
            _indiceSeleccionado = -1;

            if (_modoActual == ModoSelectorSaga.Secuela)
            {
                _txtMigas.text = "PASO 0 • SECUELA / FRANQUICIA";
                _txtTitulo.text = "Elige la Saga a Continuar";
                _txtSubtitulo.text = "La numeración romana (II, III, IV...) se asignará automáticamente y las opciones base vendrán preseleccionadas.";
                _txtTitColIzq.text = "FRANQUICIAS Y JUEGOS LANZADOS";
                _txtBtnContinuar.text = "ELEGIR MOTOR GRÁFICO  >";

                _candidatosSecuela = SistemaSagasYRemakes.ObtenerCandidatosSecuela(logicaVideoJuegos, ano);
                bool hay = _candidatosSecuela.Count > 0;
                _txtSinJuegos.gameObject.SetActive(!hay);
                if (!hay)
                {
                    _txtSinJuegos.text = "Todavía no has lanzado ningún juego.\nLanza primero una Nueva IP para poder crear secuelas y construir tus sagas.";
                }

                for (int i = 0; i < _candidatosSecuela.Count; i++)
                {
                    var info = _candidatosSecuela[i];
                    var j = info.juegoReferencia;
                    string sub = $"Última entrega: {j.nombreVideojuego} ({j.anoLanzamiento}) • Nota {Mathf.RoundToInt(j.calificacionFinal)} • {j.nombreGenero}";
                    string badge = $"→ {info.tituloSugerido}";
                    CrearFilaCandidato(i, info.nombreSagaBase, sub, badge, elegible: true);
                }

                if (hay) _indiceSeleccionado = 0;
            }
            else
            {
                _txtMigas.text = "PASO 0 • REMAKE CLÁSICO";
                _txtTitulo.text = "Elige un Clásico para Hacer Remake";
                _txtSubtitulo.text = $"Solo los juegos con al menos {SistemaSagasYRemakes.AnosMinimosRemake} años en el mercado son elegibles para un Remake moderno.";
                _txtTitColIzq.text = $"CATÁLOGO DEL ESTUDIO (AÑO {ano})";
                _txtBtnContinuar.text = "ELEGIR MOTOR MODERNO  >";

                _candidatosRemake = SistemaSagasYRemakes.ObtenerCandidatosRemake(logicaVideoJuegos, ano);
                bool hay = _candidatosRemake.Count > 0;
                _txtSinJuegos.gameObject.SetActive(!hay);
                if (!hay)
                {
                    _txtSinJuegos.text = $"Todavía no tienes juegos lanzados en tu catálogo.\nUn juego debe cumplir al menos {SistemaSagasYRemakes.AnosMinimosRemake} años en el mercado para poder rehacerlo como Remake.";
                }

                for (int i = 0; i < _candidatosRemake.Count; i++)
                {
                    var info = _candidatosRemake[i];
                    var j = info.juegoOriginal;
                    string sub = $"Estrenado en {j.anoLanzamiento} ({info.anosEnMercado} años) • Nota {Mathf.RoundToInt(j.calificacionFinal)} • Gráf. orig: {info.exigenciaGraficaOriginal}/100";
                    string badge = info.esElegible ? "REMAKE LISTO" : $"FALTAN {info.anosFaltantes} AÑOS";
                    CrearFilaCandidato(i, j.nombreVideojuego, sub, badge, elegible: info.esElegible);
                    if (_indiceSeleccionado < 0 && info.esElegible)
                    {
                        _indiceSeleccionado = i;
                    }
                }

                // Si ninguno cumple los 5 años, previsualizar el primero para explicar cuántos años le faltan
                if (_indiceSeleccionado < 0 && hay) _indiceSeleccionado = 0;
            }

            ActualizarPanelDetalle();
        }

        private void SeleccionarCandidato(int idx)
        {
            _indiceSeleccionado = idx;
            ActualizarPanelDetalle();
            AplicarTemaVisual();
        }

        private void ActualizarPanelDetalle()
        {
            for (int i = 0; i < _filas.Count; i++)
            {
                _filas[i].seleccionada = _filas[i].indice == _indiceSeleccionado;
            }

            if (_modoActual == ModoSelectorSaga.Secuela)
            {
                if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _candidatosSecuela.Count)
                {
                    MostrarDetalleVacio("Selecciona una franquicia a la izquierda para continuar la saga.");
                    _btnContinuar.interactable = false;
                    return;
                }

                var info = _candidatosSecuela[_indiceSeleccionado];
                var prev = info.juegoReferencia;

                _txtEtiquetaModo.text = $"SECUELA DE FRANQUICIA  •  ENTREGA #{info.siguienteNumeroEntrega} ({SistemaSagasYRemakes.ConvertirARomano(info.siguienteNumeroEntrega)})";
                _txtTituloNuevo.text = info.tituloSugerido;
                _txtResumenOrigen.text =
                    $"Entrega anterior: <b>{prev.nombreVideojuego}</b> ({prev.anoLanzamiento})  •  Nota: <b>{Mathf.RoundToInt(prev.calificacionFinal)}/100</b>\n" +
                    $"Temática base: <b>{prev.nombreTematica}</b>  •  Género base: <b>{prev.nombreGenero}</b>\n" +
                    $"Dimensión previa: <b>{prev.nombreDimension}</b> ({prev.nombreEstiloVisual})";

                _txtTituloReglas.text = "QUÉ SE MANTIENE Y QUÉ PUEDES CAMBIAR";
                _txtCuerpoReglas.text =
                    $"• <b>Numeración automática:</b> El título inicia como \"{info.tituloSugerido}\" (editable si deseas añadir subtítulo).\n" +
                    $"• <b>Preselección flexible:</b> La Temática ({prev.nombreTematica}), Género ({prev.nombreGenero}) y Dimensión vienen preseleccionados del anterior, pero <b>NO están bloqueados</b>; puedes conservarlos o cambiarlos libremente.\n" +
                    $"• <b>Historia nueva:</b> Se reinicia la narrativa, protagonistas y villanos para escribir el nuevo capítulo.\n" +
                    $"• <b>Impulso de saga:</b> Arrancas con <b>70% de tus fans permanentes</b> como base de Hype inicial.";

                _txtAvisoEstado.text = info.etiquetaDescanso;
                _txtFeedback.text = info.tieneDescansoOptimo
                    ? $"Listo para comenzar la producción de {info.tituloSugerido}."
                    : $"Aviso: Han pasado menos de {SistemaSagasYRemakes.AnosDescansoOptimoSecuela} años desde {prev.nombreVideojuego}.";
                _btnContinuar.interactable = true;
            }
            else
            {
                if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _candidatosRemake.Count)
                {
                    MostrarDetalleVacio("Selecciona un juego de tu catálogo para revisar su elegibilidad de Remake.");
                    _btnContinuar.interactable = false;
                    return;
                }

                var info = _candidatosRemake[_indiceSeleccionado];
                var orig = info.juegoOriginal;
                int misionesOrig = orig.historia != null ? orig.historia.cantidadMisionesSecundarias : 0;
                int protsOrig = orig.historia != null ? orig.historia.cantidadProtagonistas : 1;
                int villOrig = orig.historia != null ? orig.historia.cantidadVillanos : 0;

                _txtEtiquetaModo.text = $"REMAKE CLÁSICO  •  {info.anosEnMercado} AÑOS EN EL MERCADO";
                _txtTituloNuevo.text = info.tituloSugerido;
                _txtResumenOrigen.text =
                    $"Clásico original: <b>{orig.nombreVideojuego}</b> ({orig.anoLanzamiento})  •  Nota original: <b>{Mathf.RoundToInt(orig.calificacionFinal)}/100</b>\n" +
                    $"Temática y Género: <b>{orig.nombreTematica}</b> / <b>{orig.nombreGenero}</b>\n" +
                    $"Gráficos originales: <b>{info.exigenciaGraficaOriginal}/100</b> ({orig.nombreDimension})  •  Protagonistas: <b>{protsOrig}</b>  •  Villanos: <b>{villOrig}</b>  •  Misiones sec.: <b>{misionesOrig}</b>";

                _txtTituloReglas.text = "REGLAS DEL REMAKE CLÁSICO";
                _txtCuerpoReglas.text =
                    $"• <b>Narrativa fiel (bloqueada):</b> La historia principal, sinopsis, época, tono, protagonistas ({protsOrig}) y villanos ({villOrig}) se heredan del clásico y <b>quedan bloqueados</b>.\n" +
                    $"• <b>Contenido ampliable:</b> Puedes añadir más <b>Misiones Secundarias</b> y mejorar <b>Cinemáticas</b>.\n" +
                    $"• <b>Salto técnico y gráfico:</b> Elige un motor moderno, pasa de 2D a 3D si quieres y sube Gráficos, Audio, Doblaje, Mecánicas, QA y Mundo por encima de <b>{info.exigenciaGraficaOriginal}/100</b> para obtener bono de crítica.\n" +
                    $"• <b>Ventaja de producción:</b> Ahorra <b>-20% semanas</b> de desarrollo y parte con <b>65% de tus fans</b> en Hype.";

                _txtAvisoEstado.text = info.etiquetaEstado;
                _txtFeedback.text = info.esElegible
                    ? $"Elegible: puedes iniciar el Remake moderno de {orig.nombreVideojuego}."
                    : $"Bloqueado: deben pasar al menos {SistemaSagasYRemakes.AnosMinimosRemake} años desde su salida ({orig.anoLanzamiento} → disponible en {orig.anoLanzamiento + SistemaSagasYRemakes.AnosMinimosRemake}).";
                _btnContinuar.interactable = info.esElegible;
            }
        }

        private void MostrarDetalleVacio(string mensaje)
        {
            _txtEtiquetaModo.text = _modoActual == ModoSelectorSaga.Secuela ? "SECUELA DE FRANQUICIA" : "REMAKE CLÁSICO";
            _txtTituloNuevo.text = "Ningún juego seleccionado";
            _txtResumenOrigen.text = mensaje;
            _txtTituloReglas.text = "INFORMACIÓN";
            _txtCuerpoReglas.text = _modoActual == ModoSelectorSaga.Secuela
                ? "Lanza primero un juego original (Nueva IP) para poder crear su secuela (II, III, IV...)."
                : $"Espera al menos {SistemaSagasYRemakes.AnosMinimosRemake} años tras lanzar un juego para desbloquear su Remake.";
            _txtAvisoEstado.text = "Sin candidatos disponibles";
            _txtFeedback.text = "";
        }

        // =====================================================================
        // ACCIÓN PRINCIPAL: INICIAR FLUJO DE SECUELA O REMAKE
        // =====================================================================

        private void OnContinuarClicked()
        {
            ResolverReferencias();
            if (logicaVideoJuegos == null) return;

            if (_modoActual == ModoSelectorSaga.Secuela)
            {
                if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _candidatosSecuela.Count) return;
                var info = _candidatosSecuela[_indiceSeleccionado];

                bool ok = SistemaSagasYRemakes.PrepararBorradorSecuela(
                    logicaVideoJuegos, tematicasJuegos, generosJuegos, dimensionEstiloVisual, info);
                if (!ok) return;

                CerrarSelector();
                AbrirMotorYLuego(() =>
                {
                    if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
                    {
                        tematicasJuegos.AbrirSelectorTematicas();
                    }
                });
            }
            else
            {
                if (_indiceSeleccionado < 0 || _indiceSeleccionado >= _candidatosRemake.Count) return;
                var info = _candidatosRemake[_indiceSeleccionado];
                if (!info.esElegible) return;

                bool ok = SistemaSagasYRemakes.PrepararBorradorRemake(
                    logicaVideoJuegos, tematicasJuegos, generosJuegos, dimensionEstiloVisual, info);
                if (!ok) return;

                CerrarSelector();
                // En Remake la Temática y el Género se conservan del clásico: pasamos directo a Motor -> Dimensión/Estilo -> Nombre -> Producción Avanzada
                AbrirMotorYLuego(() =>
                {
                    if (interfazDimensionVisual == null)
                    {
                        interfazDimensionVisual = GetComponent<InterfazDimensionVisual>() ?? FindAnyObjectByType<InterfazDimensionVisual>(FindObjectsInactive.Include);
                    }
                    if (interfazDimensionVisual != null)
                    {
                        interfazDimensionVisual.AbrirSelectorDimensionYEstilo();
                    }
                    else if (tematicasJuegos != null && tematicasJuegos.TienePanelAsignado)
                    {
                        tematicasJuegos.AbrirSelectorTematicas();
                    }
                });
            }
        }

        private void AbrirMotorYLuego(Action alContinuar)
        {
            if (interfazMotoresGraficos == null)
            {
                interfazMotoresGraficos = gameObject.AddComponent<InterfazMotoresGraficos>();
            }
            if (interfazMotoresGraficos != null)
            {
                interfazMotoresGraficos.AbrirParaNuevoProyecto(alContinuar, _fuenteUI);
            }
            else
            {
                alContinuar?.Invoke();
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DE LA UI (PANTALLA COMPLETA, MINIMALISTA)
        // =====================================================================

        private void ConstruirUI()
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindAnyObjectByType<Canvas>();
            Transform raiz = canvas != null ? canvas.transform : transform;

            _root = new GameObject("PanelSelectorSagaRemake", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _root.transform.SetParent(raiz, false);
            EstirarRect(_root.GetComponent<RectTransform>());
            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _fondoPantalla = _root.GetComponent<Image>();
            _fondoPantalla.raycastTarget = true;

            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(_root.transform, false);
            RectTransform frRt = franja.GetComponent<RectTransform>();
            frRt.anchorMin = new Vector2(0f, 1f);
            frRt.anchorMax = new Vector2(1f, 1f);
            frRt.pivot = new Vector2(0.5f, 1f);
            frRt.sizeDelta = new Vector2(0f, 4f);
            frRt.anchoredPosition = Vector2.zero;
            _franjaTop = franja.GetComponent<Image>();
            _franjaTop.raycastTarget = false;

            GameObject main = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            main.transform.SetParent(_root.transform, false);
            EstirarRect(main.GetComponent<RectTransform>(), 28f, 20f, 28f, 18f);
            VerticalLayoutGroup mainVlg = main.GetComponent<VerticalLayoutGroup>();
            mainVlg.spacing = 12f;
            mainVlg.childControlWidth = true;
            mainVlg.childControlHeight = true;
            mainVlg.childForceExpandWidth = true;
            mainVlg.childForceExpandHeight = false;

            // 1. Header
            GameObject header = new GameObject("Header", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(main.transform, false);
            LayoutElement hLe = header.GetComponent<LayoutElement>();
            hLe.minHeight = 64f; hLe.preferredHeight = 64f; hLe.flexibleHeight = 0f;
            VerticalLayoutGroup hVlg = header.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 2f;
            hVlg.childControlWidth = true; hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = true; hVlg.childForceExpandHeight = false;

            _txtMigas = CrearTexto(header.transform, "Migas", "PASO 0 • SECUELA", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtMigas.gameObject, 16f);
            _txtTitulo = CrearTexto(header.transform, "Titulo", "Elige la Saga a Continuar", 20f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitulo.gameObject, 28f);
            _txtSubtitulo = CrearTexto(header.transform, "Subtitulo", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(_txtSubtitulo.gameObject, 16f);

            _lineaHeader = CrearLineaDivisoria(main.transform, "LineaHeader");

            // 2. Cuerpo en 2 columnas (46% Lista | 54% Detalle)
            GameObject cuerpo = new GameObject("CuerpoDosColumnas", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            cuerpo.transform.SetParent(main.transform, false);
            LayoutElement cuerpoLe = cuerpo.GetComponent<LayoutElement>();
            cuerpoLe.flexibleHeight = 1f;
            cuerpoLe.minHeight = 320f;
            HorizontalLayoutGroup cuerpoHlg = cuerpo.GetComponent<HorizontalLayoutGroup>();
            cuerpoHlg.spacing = 14f;
            cuerpoHlg.childControlWidth = true; cuerpoHlg.childControlHeight = true;
            cuerpoHlg.childForceExpandWidth = true; cuerpoHlg.childForceExpandHeight = true;

            ConstruirColumnaLista(cuerpo.transform);
            ConstruirColumnaDetalle(cuerpo.transform);

            _lineaFooter = CrearLineaDivisoria(main.transform, "LineaFooter");

            // 3. Footer
            GameObject footer = new GameObject("Footer", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(main.transform, false);
            FijarAlto(footer, 46f);
            HorizontalLayoutGroup fHlg = footer.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 14f;
            fHlg.childAlignment = TextAnchor.MiddleCenter;
            fHlg.childControlWidth = true; fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = false; fHlg.childForceExpandHeight = true;

            CrearBoton(footer.transform, "BtnVolver", "<  VOLVER", 13f, FontStyles.Bold, out _btnVolver, out _bgBtnVolver, out _txtBtnVolver);
            LayoutElement volLe = _btnVolver.gameObject.AddComponent<LayoutElement>();
            volLe.preferredWidth = 140f; volLe.minWidth = 140f;
            _btnVolver.onClick.AddListener(VolverAMenuProyectos);

            _txtFeedback = CrearTexto(footer.transform, "Feedback", "", 12f, FontStyles.Italic, TextAlignmentOptions.Center);
            _txtFeedback.textWrappingMode = TextWrappingModes.Normal;
            _txtFeedback.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnContinuar", "ELEGIR MOTOR GRÁFICO  >", 13f, FontStyles.Bold, out _btnContinuar, out _bgBtnContinuar, out _txtBtnContinuar);
            LayoutElement contLe = _btnContinuar.gameObject.AddComponent<LayoutElement>();
            contLe.preferredWidth = 240f; contLe.minWidth = 220f;
            _btnContinuar.onClick.AddListener(OnContinuarClicked);
        }

        private void ConstruirColumnaLista(Transform parent)
        {
            GameObject col = new GameObject("ColumnaLista", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            col.GetComponent<LayoutElement>().flexibleWidth = 0.46f;
            _bgColIzq = col.GetComponent<Image>();

            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 14, 12, 12);
            vlg.spacing = 8f;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            _txtTitColIzq = CrearTexto(col.transform, "TitLista", "CATÁLOGO DEL ESTUDIO", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTitColIzq.gameObject, 18f);

            GameObject scrollObj = new GameObject("ScrollLista", typeof(RectTransform), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(col.transform, false);
            scrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(scrollObj.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>());

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            _contenedorLista = content.GetComponent<RectTransform>();
            _contenedorLista.anchorMin = new Vector2(0f, 1f);
            _contenedorLista.anchorMax = new Vector2(1f, 1f);
            _contenedorLista.pivot = new Vector2(0.5f, 1f);
            _contenedorLista.offsetMin = Vector2.zero;
            _contenedorLista.offsetMax = Vector2.zero;

            VerticalLayoutGroup cVlg = content.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f;
            cVlg.childControlWidth = true; cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true; cVlg.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>();
            sr.content = _contenedorLista;
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 36f;

            _txtSinJuegos = CrearTexto(vp.transform, "SinJuegos", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            _txtSinJuegos.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtSinJuegos.rectTransform, 20f, 20f, 20f, 20f);
            _txtSinJuegos.gameObject.SetActive(false);
        }

        private void ConstruirColumnaDetalle(Transform parent)
        {
            GameObject col = new GameObject("ColumnaDetalle", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            col.GetComponent<LayoutElement>().flexibleWidth = 0.54f;
            _bgColDer = col.GetComponent<Image>();

            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(18, 18, 16, 16);
            vlg.spacing = 12f;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

            // Banner de título resultante
            GameObject banner = new GameObject("BannerNuevoTitulo", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            banner.transform.SetParent(col.transform, false);
            FijarAlto(banner, 118f);
            _bgBannerTitulo = banner.GetComponent<Image>();
            VerticalLayoutGroup bVlg = banner.GetComponent<VerticalLayoutGroup>();
            bVlg.padding = new RectOffset(16, 16, 10, 10);
            bVlg.spacing = 4f;
            bVlg.childControlWidth = true; bVlg.childControlHeight = true;
            bVlg.childForceExpandWidth = true; bVlg.childForceExpandHeight = false;

            _txtEtiquetaModo = CrearTexto(banner.transform, "EtiquetaModo", "", 10.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtEtiquetaModo.gameObject, 15f);
            _txtTituloNuevo = CrearTexto(banner.transform, "TituloNuevo", "", 21f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTituloNuevo.gameObject, 28f);
            _txtResumenOrigen = CrearTexto(banner.transform, "ResumenOrigen", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtResumenOrigen.textWrappingMode = TextWrappingModes.Normal;
            FijarAlto(_txtResumenOrigen.gameObject, 52f);

            // Caja de reglas
            GameObject cajaReglas = new GameObject("CajaReglas", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            cajaReglas.transform.SetParent(col.transform, false);
            cajaReglas.GetComponent<LayoutElement>().flexibleHeight = 1f;
            _bgCajaReglas = cajaReglas.GetComponent<Image>();
            VerticalLayoutGroup rVlg = cajaReglas.GetComponent<VerticalLayoutGroup>();
            rVlg.padding = new RectOffset(16, 16, 12, 12);
            rVlg.spacing = 8f;
            rVlg.childControlWidth = true; rVlg.childControlHeight = true;
            rVlg.childForceExpandWidth = true; rVlg.childForceExpandHeight = false;

            _txtTituloReglas = CrearTexto(cajaReglas.transform, "TitReglas", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(_txtTituloReglas.gameObject, 18f);
            _txtCuerpoReglas = CrearTexto(cajaReglas.transform, "CuerpoReglas", "", 12f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _txtCuerpoReglas.textWrappingMode = TextWrappingModes.Normal;
            _txtCuerpoReglas.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            // Caja de estado/aviso
            GameObject cajaAviso = new GameObject("CajaAvisoEstado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            cajaAviso.transform.SetParent(col.transform, false);
            FijarAlto(cajaAviso, 40f);
            _bgCajaAviso = cajaAviso.GetComponent<Image>();
            _txtAvisoEstado = CrearTexto(cajaAviso.transform, "TxtAviso", "", 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            EstirarRect(_txtAvisoEstado.rectTransform, 14f, 4f, 14f, 4f);
        }

        private void LimpiarListaUI()
        {
            _filas.Clear();
            if (_contenedorLista == null) return;
            for (int i = _contenedorLista.childCount - 1; i >= 0; i--)
            {
                Destroy(_contenedorLista.GetChild(i).gameObject);
            }
        }

        private void CrearFilaCandidato(int idx, string titulo, string subtitulo, string badge, bool elegible)
        {
            GameObject row = new GameObject($"Candidato_{idx}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(_contenedorLista, false);
            FijarAlto(row, 64f);

            Image bg = row.GetComponent<Image>();
            Button btn = row.GetComponent<Button>();
            btn.targetGraphic = bg;
            int idxCap = idx;
            btn.onClick.AddListener(() => SeleccionarCandidato(idxCap));

            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 12, 0, 0);
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

            GameObject strip = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            strip.transform.SetParent(row.transform, false);
            strip.GetComponent<LayoutElement>().preferredWidth = 4f;
            Image stripImg = strip.GetComponent<Image>();
            stripImg.raycastTarget = false;

            GameObject txtCol = new GameObject("Textos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            txtCol.transform.SetParent(row.transform, false);
            txtCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tVlg = txtCol.GetComponent<VerticalLayoutGroup>();
            tVlg.padding = new RectOffset(0, 0, 8, 8);
            tVlg.spacing = 3f;
            tVlg.childAlignment = TextAnchor.MiddleLeft;
            tVlg.childControlWidth = true; tVlg.childControlHeight = true;
            tVlg.childForceExpandWidth = true; tVlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(txtCol.transform, "Titulo", titulo, 13.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            FijarAlto(lblTit.gameObject, 20f);
            TextMeshProUGUI lblSub = CrearTexto(txtCol.transform, "Sub", subtitulo, 10.2f, FontStyles.Normal, TextAlignmentOptions.Left);
            FijarAlto(lblSub.gameObject, 16f);

            GameObject badgeObj = new GameObject("Badge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeObj.transform.SetParent(row.transform, false);
            LayoutElement bLe = badgeObj.GetComponent<LayoutElement>();
            bLe.preferredWidth = 152f;
            bLe.minWidth = 128f;
            Image bgBadge = badgeObj.GetComponent<Image>();
            bgBadge.raycastTarget = false;

            TextMeshProUGUI txtBadge = CrearTexto(badgeObj.transform, "TxtBadge", badge, 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            txtBadge.enableAutoSizing = true;
            txtBadge.fontSizeMin = 8.5f;
            txtBadge.fontSizeMax = 10.5f;
            EstirarRect(txtBadge.rectTransform, 6f, 4f, 6f, 4f);

            _filas.Add(new FilaCandidatoUI
            {
                indice = idx,
                elegible = elegible,
                fondo = bg,
                franja = stripImg,
                boton = btn,
                txtTitulo = lblTit,
                txtSubtitulo = lblSub,
                bgBadge = bgBadge,
                txtBadge = txtBadge
            });
        }

        // =====================================================================
        // TEMA VISUAL (MenuThemeController)
        // =====================================================================

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;
            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _fondoPantalla.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            _franjaTop.color = p.topAccentStripColor;
            _lineaHeader.color = p.headerDividerColor;
            _lineaFooter.color = p.headerDividerColor;

            _txtMigas.color = p.breadcrumbStepColor;
            _txtTitulo.color = p.headerTitleColor;
            _txtSubtitulo.color = p.headerSubtitleColor;

            Color panelSec = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.08f)
                : new Color(0.04f, 0.07f, 0.14f, 0.72f);

            _bgColIzq.color = panelSec;
            _bgColDer.color = panelSec;
            _txtTitColIzq.color = p.topAccentStripColor;
            _txtSinJuegos.color = p.headerSubtitleColor;

            _bgBannerTitulo.color = p.cardUnlockedBg;
            _txtEtiquetaModo.color = p.topAccentStripColor;
            _txtTituloNuevo.color = p.headerTitleColor;
            _txtResumenOrigen.color = p.cardUnlockedDescText;

            _bgCajaReglas.color = p.cardUnlockedBg;
            _txtTituloReglas.color = p.topAccentStripColor;
            _txtCuerpoReglas.color = p.cardUnlockedTitleText;

            _bgCajaAviso.color = p.cardLockedBg;
            _txtAvisoEstado.color = p.topAccentStripColor;
            _txtFeedback.color = p.headerSubtitleColor;

            for (int i = 0; i < _filas.Count; i++)
            {
                var f = _filas[i];
                Color bgNormal = f.seleccionada ? p.cardSelectedBg : (f.elegible ? p.cardUnlockedBg : p.cardLockedBg);
                Color bgHover = f.seleccionada ? p.cardSelectedBg : (f.elegible ? p.cardUnlockedHoverBg : p.cardLockedBg);
                EstiloBoton(f.boton, f.fondo, null, bgNormal, bgHover, p.cardUnlockedPressedBg, Color.white);
                f.franja.color = f.seleccionada ? p.topAccentStripColor : (f.elegible ? p.headerDividerColor : p.cardLockedBg);
                f.txtTitulo.color = f.elegible ? p.cardUnlockedTitleText : p.cardLockedTitleText;
                f.txtSubtitulo.color = f.elegible ? p.cardUnlockedDescText : p.cardLockedDescText;
                f.bgBadge.color = f.seleccionada ? p.paginationActiveBg : (f.elegible ? p.cardUnlockedBadgeBg : p.cardLockedBadgeBg);
                f.txtBadge.color = f.seleccionada ? p.paginationActiveText : (f.elegible ? p.cardUnlockedBadgeText : p.cardLockedBadgeText);
            }

            EstiloBoton(_btnVolver, _bgBtnVolver, _txtBtnVolver, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
            EstiloBoton(_btnContinuar, _bgBtnContinuar, _txtBtnContinuar, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        // =====================================================================
        // HELPERS UI
        // =====================================================================

        private static void FijarAlto(GameObject obj, float alto)
        {
            LayoutElement le = obj.GetComponent<LayoutElement>() ?? obj.AddComponent<LayoutElement>();
            le.minHeight = alto;
            le.preferredHeight = alto;
            le.flexibleHeight = 0f;
        }

        private Image CrearLineaDivisoria(Transform parent, string nombre)
        {
            GameObject div = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(parent, false);
            FijarAlto(div, 1.5f);
            Image img = div.GetComponent<Image>();
            img.raycastTarget = false;
            return img;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string texto, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = texto;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Texto", texto, size, style, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 8f, 4f, 8f, 4f);
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color normal, Color hover, Color pressed, Color textCol)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = normal;
                cb.disabledColor = new Color(normal.r, normal.g, normal.b, 0.42f);
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = textCol;
        }

        private static void EstirarRect(RectTransform rt, float izq = 0f, float arr = 0f, float der = 0f, float abj = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(izq, abj);
            rt.offsetMax = new Vector2(-der, -arr);
        }
    }
}
