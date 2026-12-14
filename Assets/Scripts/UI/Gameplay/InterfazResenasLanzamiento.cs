using System;
using System.Collections;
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
    /// Pantalla modal de Reseñas de Lanzamiento:
    /// - Se abre automáticamente al presionar LANZAR JUEGO.
    /// - Revela secuencialmente las 5 tarjetas de empresas (PixelCritics, ArcadePulse, LoreMaster, TechForge, PlayerVoice)
    ///   con su nombre, enfoque, comentario breve y calificación numérica 0–100 coloreada según rango.
    /// - Muestra la Nota Final destacada y etiquetas de aviso especial (Fatiga, Sobrecarga, Último título, etc.).
    /// - Al confirmar/cerrar, ejecuta el cierre post-lanzamiento (ventas, conversión a fans y contratos de exclusividad).
    /// - Respeta ambos temas 60-30-10 de MenuThemeController.cs.
    /// </summary>
    public class InterfazResenasLanzamiento : MonoBehaviour
    {
        private class TarjetaEmpresaUI
        {
            public GameObject root;
            public CanvasGroup canvasGroup;
            public RectTransform rect;
            public Image fondo;
            public Image franjaIzquierda;
            public TextMeshProUGUI nombreEmpresaText;
            public TextMeshProUGUI enfoqueText;
            public TextMeshProUGUI comentarioText;
            public Image badgeNotaBg;
            public TextMeshProUGUI notaNumeroText;
            public int notaActual;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private Canvas canvasDestino;

        [Header("Animación de Revelado Secuencial")]
        [SerializeField] private float pausaEntreTarjetas = 0.30f;
        [SerializeField] private float duracionAparicionTarjeta = 0.22f;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        private readonly TarjetaEmpresaUI[] _tarjetasEmpresas = new TarjetaEmpresaUI[5];

        // Panel inferior: Nota Final + Avisos + Botón Confirmar
        private GameObject _bloqueFinalObj;
        private CanvasGroup _bloqueFinalCg;
        private Image _fondoBloqueFinal;
        private Image _badgeNotaFinalBg;
        private TextMeshProUGUI _notaFinalNumeroText;
        private TextMeshProUGUI _notaFinalCategoriaText;
        private TextMeshProUGUI _resumenVentasText;

        private GameObject _panelAvisosObj;
        private Image _panelAvisosBg;
        private TextMeshProUGUI _textoAvisosEspeciales;

        private Button _btnConfirmar;
        private Image _bgBtnConfirmar;
        private TextMeshProUGUI _txtBtnConfirmar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _reveladoCompleto;

        private InformeResenasLanzamiento _informeActual;
        private Action<InformeResenasLanzamiento> _onConfirmado;
        private Coroutine _corrutinaRevelado;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private bool _pausoReloj;

        public bool EstaAbierto => _estaAbierto;
        public InformeResenasLanzamiento InformeActual => _informeActual;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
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
            if (!_estaAbierto) return;

            bool escapePressed = false;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                escapePressed = true;
#else
            if (Input.GetKeyDown(KeyCode.Escape))
                escapePressed = true;
#endif
            if (escapePressed)
            {
                if (!_reveladoCompleto)
                {
                    RevelarTodoInmediatamente();
                }
                else
                {
                    ConfirmarYCerrar();
                }
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void ResolverReferencias()
        {
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (timeControlManager == null)
            {
                timeControlManager = FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (canvasDestino == null)
            {
                Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
                for (int i = 0; i < canvases.Length; i++)
                {
                    if (canvases[i] != null && canvases[i].isRootCanvas && canvases[i].gameObject.activeInHierarchy)
                    {
                        canvasDestino = canvases[i];
                        break;
                    }
                }
                if (canvasDestino == null && canvases.Length > 0) canvasDestino = canvases[0];
            }
            if (_fuenteUI == null)
            {
                TextMeshProUGUI tmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (tmp != null) _fuenteUI = tmp.font;
            }
        }

        /// <summary>
        /// Abre el modal de reseñas con el informe calculado y ejecuta la revelación secuencial de las 5 empresas.
        /// Al pulsar Confirmar/Cerrar, invoca onConfirmado con el informe para disparar ventas, fans y exclusividades.
        /// </summary>
        public void MostrarInformeResenas(InformeResenasLanzamiento informe, Action<InformeResenasLanzamiento> onConfirmado)
        {
            if (informe == null) return;

            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            _informeActual = informe;
            _onConfirmado = onConfirmado;
            _reveladoCompleto = false;
            _estaAbierto = true;

            // Pausar reloj mientras el jugador lee sus reseñas
            if (timeControlManager != null && timeControlManager.CurrentSpeedState != TimeControlManager.TimeSpeedState.Paused)
            {
                _velocidadPrevia = timeControlManager.CurrentSpeedState;
                timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
                _pausoReloj = true;
            }
            else
            {
                _pausoReloj = false;
            }

            PoblarContenido(informe);

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            AplicarTemaVisual();

            if (_corrutinaRevelado != null) StopCoroutine(_corrutinaRevelado);
            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaRevelado = StartCoroutine(CorrutinaRevelarSecuencialmente());
            }
            else
            {
                RevelarTodoInmediatamente();
            }
        }

        public void ConfirmarYCerrar()
        {
            if (!_estaAbierto) return;

            if (!_reveladoCompleto)
            {
                RevelarTodoInmediatamente();
                return;
            }

            if (_corrutinaRevelado != null)
            {
                StopCoroutine(_corrutinaRevelado);
                _corrutinaRevelado = null;
            }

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

            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }

            Action<InformeResenasLanzamiento> cb = _onConfirmado;
            InformeResenasLanzamiento inf = _informeActual;
            _onConfirmado = null;
            cb?.Invoke(inf);
        }

        public void CerrarSinConfirmar()
        {
            if (_corrutinaRevelado != null)
            {
                StopCoroutine(_corrutinaRevelado);
                _corrutinaRevelado = null;
            }
            _estaAbierto = false;
            _onConfirmado = null;
            if (_modalRoot != null) _modalRoot.SetActive(false);
        }

        private void PoblarContenido(InformeResenasLanzamiento inf)
        {
            _tituloHeaderText.text = $"Reseñas de \"{inf.nombreVideojuego}\"";
            _subtituloHeaderText.text =
                $"Año {inf.anoLanzamiento}  •  Escala: {FormatearEscala(inf.escala)}  •  Diseño: {inf.puntosDiseno}  |  Tecnología: {inf.puntosTecnologia}  |  Bugs: {inf.bugsRestantes}  |  Meta: {inf.metaPuntosEsperada} pts";

            for (int i = 0; i < _tarjetasEmpresas.Length; i++)
            {
                TarjetaEmpresaUI ui = _tarjetasEmpresas[i];
                if (inf.resenas != null && i < inf.resenas.Count)
                {
                    ResenaIndividual r = inf.resenas[i];
                    ui.root.SetActive(true);
                    ui.nombreEmpresaText.text = r.nombreEmpresa;
                    ui.enfoqueText.text = r.enfoqueCorto;
                    ui.comentarioText.text = r.comentario;
                    ui.notaNumeroText.text = r.calificacionFinal.ToString();
                    ui.notaActual = r.calificacionFinal;

                    Color colNota = ObtenerColorPorNota(r.calificacionFinal);
                    ui.badgeNotaBg.color = colNota;
                    ui.franjaIzquierda.color = colNota;
                    ui.notaNumeroText.color = Color.white;

                    ui.canvasGroup.alpha = 0f;
                    ui.rect.localScale = new Vector3(0.92f, 0.92f, 1f);
                }
                else
                {
                    ui.root.SetActive(false);
                }
            }

            // Bloque Nota Final
            Color colFinal = ObtenerColorPorNota(inf.notaFinal);
            _badgeNotaFinalBg.color = colFinal;
            _notaFinalNumeroText.text = inf.notaFinal.ToString();
            _notaFinalNumeroText.color = Color.white;
            _notaFinalCategoriaText.text = $"{SistemaFansEstudio.FormatearCategoria(inf.categoriaRecepcion).ToUpperInvariant()}  •  NOTA FINAL";
            long ingresosNetosProy = (long)Math.Round(inf.ingresosEstimadosUSD * VentasMensualesJuego.FactorIngresoNeto);
            _resumenVentasText.text =
                $"Proyección 6 meses: ~{SistemaHype.FormatearFansCorto(inf.copiasVendidasEstimadas)} copias  •  Neto est. (−30%): +${ingresosNetosProy:N0} USD";

            // Avisos especiales
            bool hayAvisos = inf.etiquetasAvisoEspeciales != null && inf.etiquetasAvisoEspeciales.Count > 0;
            _panelAvisosObj.SetActive(hayAvisos);
            if (hayAvisos)
            {
                _textoAvisosEspeciales.text = "AVISOS:  " + string.Join("   •   ", inf.etiquetasAvisoEspeciales);
            }

            _bloqueFinalCg.alpha = 0f;
            _txtBtnConfirmar.text = "REVELAR TODO";
        }

        private IEnumerator CorrutinaRevelarSecuencialmente()
        {
            for (int i = 0; i < _tarjetasEmpresas.Length; i++)
            {
                TarjetaEmpresaUI ui = _tarjetasEmpresas[i];
                if (!ui.root.activeSelf) continue;

                float elapsed = 0f;
                float dur = Mathf.Max(0.05f, duracionAparicionTarjeta);
                while (elapsed < dur)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = Mathf.Clamp01(elapsed / dur);
                    float ease = 1f - Mathf.Pow(1f - t, 3f);
                    ui.canvasGroup.alpha = ease;
                    float sc = Mathf.Lerp(0.90f, 1.0f, ease);
                    ui.rect.localScale = new Vector3(sc, sc, 1f);
                    yield return null;
                }
                ui.canvasGroup.alpha = 1f;
                ui.rect.localScale = Vector3.one;

                yield return new WaitForSecondsRealtime(Mathf.Max(0.05f, pausaEntreTarjetas));
            }

            // Revelar Nota Final destacada
            float elFinal = 0f;
            while (elFinal < 0.28f)
            {
                elFinal += Time.unscaledDeltaTime;
                _bloqueFinalCg.alpha = Mathf.Clamp01(elFinal / 0.28f);
                yield return null;
            }
            _bloqueFinalCg.alpha = 1f;
            _reveladoCompleto = true;
            _txtBtnConfirmar.text = "CONFIRMAR Y CONTINUAR";
            _corrutinaRevelado = null;
        }

        private void RevelarTodoInmediatamente()
        {
            if (_corrutinaRevelado != null)
            {
                StopCoroutine(_corrutinaRevelado);
                _corrutinaRevelado = null;
            }

            for (int i = 0; i < _tarjetasEmpresas.Length; i++)
            {
                if (_tarjetasEmpresas[i] != null && _tarjetasEmpresas[i].root.activeSelf)
                {
                    _tarjetasEmpresas[i].canvasGroup.alpha = 1f;
                    _tarjetasEmpresas[i].rect.localScale = Vector3.one;
                }
            }

            if (_bloqueFinalCg != null) _bloqueFinalCg.alpha = 1f;
            _reveladoCompleto = true;
            if (_txtBtnConfirmar != null) _txtBtnConfirmar.text = "CONFIRMAR Y CONTINUAR";
        }

        public static Color ObtenerColorPorNota(int nota)
        {
            if (nota >= 90) return new Color32(0x10, 0xB9, 0x81, 255); // Esmeralda Obra Maestra
            if (nota >= 71) return new Color32(0x22, 0xC5, 0x5E, 255); // Verde Buen Juego
            if (nota >= 60) return new Color32(0xCA, 0x8A, 0x04, 255); // Ámbar Mediocre
            if (nota >= 40) return new Color32(0xEA, 0x58, 0x0C, 255); // Naranja Malo
            return new Color32(0xDC, 0x26, 0x26, 255);                 // Rojo Desastre
        }

        private static string FormatearEscala(EscalaProduccion e) => e switch
        {
            EscalaProduccion.TripleA => "AAA",
            EscalaProduccion.DobleA  => "AA",
            _                        => "INDIE"
        };

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL (ESTILO 60-30-10)
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida) return;
            if (canvasDestino == null) return;

            _modalRoot = new GameObject("PanelResenasLanzamientoModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaResenas", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            EstirarRect(pRt);
            _panelPrincipalImage = panel.GetComponent<Image>();

            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 5f);
            _franjaSuperiorImage = franja.GetComponent<Image>();
            _franjaSuperiorImage.raycastTarget = false;

            GameObject layoutObj = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutObj.transform.SetParent(panel.transform, false);
            EstirarRect(layoutObj.GetComponent<RectTransform>(), 28f, 20f, 28f, 20f);
            VerticalLayoutGroup vlg = layoutObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Encabezado
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            LayoutElement hLe = header.GetComponent<LayoutElement>();
            hLe.minHeight = 64f;
            hLe.preferredHeight = 64f;
            hLe.flexibleHeight = 0f;
            VerticalLayoutGroup hVlg = header.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 2f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;

            _migasPanText = CrearTexto(header.transform, "Migas", "LANZAMIENTO • RESEÑAS DE LA PRENSA Y COMUNIDAD", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Reseñas del Juego", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left);

            GameObject div = new GameObject("Divisoria", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(layoutObj.transform, false);
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 2f;
            divLe.preferredHeight = 2f;
            divLe.flexibleHeight = 0f;
            _lineaDivisoriaHeader = div.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // Lista de 5 Tarjetas de Empresas
            GameObject lista = new GameObject("ListaCincoResenas", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            lista.transform.SetParent(layoutObj.transform, false);
            lista.GetComponent<LayoutElement>().flexibleHeight = 1f;
            VerticalLayoutGroup lVlg = lista.GetComponent<VerticalLayoutGroup>();
            lVlg.spacing = 8f;
            lVlg.childControlWidth = true;
            lVlg.childControlHeight = true;
            lVlg.childForceExpandWidth = true;
            lVlg.childForceExpandHeight = false;

            for (int i = 0; i < 5; i++)
            {
                _tarjetasEmpresas[i] = CrearTarjetaEmpresa(lista.transform, i);
            }

            // Franja de avisos especiales (Fatiga / Sobrecarga / Último título)
            _panelAvisosObj = new GameObject("PanelAvisosEspeciales", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            _panelAvisosObj.transform.SetParent(layoutObj.transform, false);
            LayoutElement avLe = _panelAvisosObj.GetComponent<LayoutElement>();
            avLe.minHeight = 32f;
            avLe.preferredHeight = 32f;
            avLe.flexibleHeight = 0f;
            _panelAvisosBg = _panelAvisosObj.GetComponent<Image>();
            _textoAvisosEspeciales = CrearTexto(_panelAvisosObj.transform, "TextoAvisos", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _textoAvisosEspeciales.overflowMode = TextOverflowModes.Ellipsis;
            EstirarRect(_textoAvisosEspeciales.rectTransform, 14f, 4f, 14f, 4f);

            // Bloque Nota Final + Botón Confirmar
            _bloqueFinalObj = new GameObject("BloqueNotaFinal", typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _bloqueFinalObj.transform.SetParent(layoutObj.transform, false);
            LayoutElement bfLe = _bloqueFinalObj.GetComponent<LayoutElement>();
            bfLe.minHeight = 76f;
            bfLe.preferredHeight = 76f;
            bfLe.flexibleHeight = 0f;
            _fondoBloqueFinal = _bloqueFinalObj.GetComponent<Image>();
            _bloqueFinalCg = _bloqueFinalObj.GetComponent<CanvasGroup>();

            HorizontalLayoutGroup bHlg = _bloqueFinalObj.GetComponent<HorizontalLayoutGroup>();
            bHlg.padding = new RectOffset(16, 16, 10, 10);
            bHlg.spacing = 16f;
            bHlg.childAlignment = TextAnchor.MiddleCenter;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = false;
            bHlg.childForceExpandHeight = true;

            GameObject badgeFinal = new GameObject("BadgeNotaFinal", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeFinal.transform.SetParent(_bloqueFinalObj.transform, false);
            badgeFinal.GetComponent<LayoutElement>().preferredWidth = 74f;
            _badgeNotaFinalBg = badgeFinal.GetComponent<Image>();
            _notaFinalNumeroText = CrearTexto(badgeFinal.transform, "NotaFinalNum", "0", 28f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_notaFinalNumeroText.rectTransform);

            GameObject centroFinal = new GameObject("CentroFinal", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            centroFinal.transform.SetParent(_bloqueFinalObj.transform, false);
            centroFinal.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup cfVlg = centroFinal.GetComponent<VerticalLayoutGroup>();
            cfVlg.spacing = 3f;
            cfVlg.childAlignment = TextAnchor.MiddleLeft;
            cfVlg.childControlWidth = true;
            cfVlg.childControlHeight = true;

            _notaFinalCategoriaText = CrearTexto(centroFinal.transform, "CategoriaFinal", "NOTA FINAL", 15f, FontStyles.Bold, TextAlignmentOptions.Left);
            _resumenVentasText = CrearTexto(centroFinal.transform, "ResumenVentas", "", 12f, FontStyles.Normal, TextAlignmentOptions.Left);

            CrearBoton(_bloqueFinalObj.transform, "BtnConfirmarResenas", "CONFIRMAR Y CONTINUAR", 13.5f, FontStyles.Bold,
                out _btnConfirmar, out _bgBtnConfirmar, out _txtBtnConfirmar);
            _btnConfirmar.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;
            _btnConfirmar.onClick.AddListener(ConfirmarYCerrar);

            _modalRoot.SetActive(false);
            _uiConstruida = true;
        }

        private TarjetaEmpresaUI CrearTarjetaEmpresa(Transform parent, int idx)
        {
            GameObject card = new GameObject($"ResenaCard_{idx + 1}", typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.preferredHeight = 84f;
            le.minHeight = 84f;

            HorizontalLayoutGroup hlg = card.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 14, 0, 0);
            hlg.spacing = 12f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            GameObject franja = new GameObject("FranjaIzq", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            franja.transform.SetParent(card.transform, false);
            franja.GetComponent<LayoutElement>().preferredWidth = 6f;
            Image franjaImg = franja.GetComponent<Image>();

            GameObject textos = new GameObject("Textos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            textos.transform.SetParent(card.transform, false);
            textos.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tVlg = textos.GetComponent<VerticalLayoutGroup>();
            tVlg.padding = new RectOffset(4, 0, 7, 7);
            tVlg.spacing = 2f;
            tVlg.childAlignment = TextAnchor.MiddleLeft;
            tVlg.childControlWidth = true;
            tVlg.childControlHeight = true;

            GameObject filaTop = new GameObject("FilaTop", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            filaTop.transform.SetParent(textos.transform, false);
            filaTop.GetComponent<LayoutElement>().preferredHeight = 22f;
            HorizontalLayoutGroup topHlg = filaTop.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 10f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;

            TextMeshProUGUI nomTxt = CrearTexto(filaTop.transform, "NombreEmpresa", "Empresa", 15f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            nomTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 160f;

            TextMeshProUGUI enfTxt = CrearTexto(filaTop.transform, "Enfoque", "Enfoque", 11.5f, FontStyles.Italic, TextAlignmentOptions.MidlineLeft);
            enfTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI comTxt = CrearTexto(textos.transform, "Comentario", "", 12f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            comTxt.textWrappingMode = TextWrappingModes.Normal;
            comTxt.overflowMode = TextOverflowModes.Overflow;
            comTxt.enableAutoSizing = true;
            comTxt.fontSizeMin = 10f;
            comTxt.fontSizeMax = 12.5f;
            LayoutElement comLe = comTxt.gameObject.AddComponent<LayoutElement>();
            comLe.preferredHeight = 38f;
            comLe.minHeight = 34f;
            comLe.flexibleHeight = 1f;

            GameObject badgeNota = new GameObject("BadgeNota", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeNota.transform.SetParent(card.transform, false);
            LayoutElement bLe = badgeNota.GetComponent<LayoutElement>();
            bLe.preferredWidth = 62f;
            bLe.preferredHeight = 46f;
            Image badgeImg = badgeNota.GetComponent<Image>();

            TextMeshProUGUI numTxt = CrearTexto(badgeNota.transform, "Nota", "0", 22f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(numTxt.rectTransform);

            return new TarjetaEmpresaUI
            {
                root = card,
                canvasGroup = card.GetComponent<CanvasGroup>(),
                rect = card.GetComponent<RectTransform>(),
                fondo = card.GetComponent<Image>(),
                franjaIzquierda = franjaImg,
                nombreEmpresaText = nomTxt,
                enfoqueText = enfTxt,
                comentarioText = comTxt,
                badgeNotaBg = badgeImg,
                notaNumeroText = numTxt
            };
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = new Color(p.modalPanelBackground.r, p.modalPanelBackground.g, p.modalPanelBackground.b, 1f);
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;

            for (int i = 0; i < _tarjetasEmpresas.Length; i++)
            {
                TarjetaEmpresaUI ui = _tarjetasEmpresas[i];
                if (ui == null) continue;
                ui.fondo.color = p.cardUnlockedBg;
                ui.nombreEmpresaText.color = p.cardUnlockedTitleText;
                ui.enfoqueText.color = p.topAccentStripColor;
                ui.comentarioText.color = p.cardUnlockedDescText;
            }

            _panelAvisosBg.color = p.cardLockedBg;
            _textoAvisosEspeciales.color = p.topAccentStripColor;

            _fondoBloqueFinal.color = p.cardUnlockedBg;
            _notaFinalCategoriaText.color = p.cardUnlockedTitleText;
            _resumenVentasText.color = p.cardUnlockedDescText;

            if (_bgBtnConfirmar != null) _bgBtnConfirmar.color = Color.white;
            if (_btnConfirmar != null)
            {
                ColorBlock cb = _btnConfirmar.colors;
                cb.normalColor = p.footerNextBtnBg;
                cb.highlightedColor = p.footerNextBtnHover;
                cb.pressedColor = p.footerNextBtnPressed;
                cb.selectedColor = p.footerNextBtnBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                _btnConfirmar.colors = cb;
            }
            if (_txtBtnConfirmar != null) _txtBtnConfirmar.color = p.footerNextBtnText;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string texto, float size, FontStyles style, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = texto;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void CrearBoton(Transform parent, string nombre, string texto, float size, FontStyles style, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            bg = go.GetComponent<Image>();
            btn = go.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(go.transform, "Label", texto, size, style, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 10f, 4f, 10f, 4f);
        }

        private static void EstirarRect(RectTransform rt, float l = 0f, float t = 0f, float r = 0f, float b = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
        }
    }
}
