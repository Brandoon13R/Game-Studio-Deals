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
    /// Pantalla modal de la Gala anual de los Game Awards (GOTY):
    /// - Pausa automáticamente el TimeControlManager al abrirse y reanuda su velocidad previa al cerrarse.
    /// - Muestra el título "GAME AWARDS [AÑO] — JUEGO DEL AÑO (GOTY)".
    /// - Lista las 5 tarjetas de nominados (nombre, estudio/plataforma y Nota General 0–100),
    ///   destacando visualmente los títulos que pertenecen al estudio del jugador.
    /// - Botón "REVELAR GANADOR" para destacar al ganador del GOTY y mostrar las recompensas reales
    ///   obtenidas (Fans, repunte de ventas / Edición GOTY y trofeo), y luego "CONTINUAR" para reanudar.
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.cs.
    /// </summary>
    public class InterfazGalaGoty : MonoBehaviour
    {
        private class TarjetaNominadoUI
        {
            public GameObject root;
            public Image fondo;
            public Outline borde;
            public Image franjaIzquierda;
            public TextMeshProUGUI posicionText;
            public TextMeshProUGUI nombreJuegoText;
            public TextMeshProUGUI estudioPlataformaText;
            public TextMeshProUGUI badgeEspecialText;
            public Image badgeNotaBg;
            public TextMeshProUGUI notaText;
            public bool esDelJugador;
            public bool esGanador;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private Canvas canvasDestino;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private Image _veloFondoImage;
        private Image _panelPrincipalImage;
        private Image _franjaSuperiorImage;
        private Image _lineaDivisoriaHeader;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        private readonly TarjetaNominadoUI[] _tarjetasNominados = new TarjetaNominadoUI[5];

        // Panel inferior: Ganador + Recompensas + Botón Acción
        private GameObject _panelGanadorObj;
        private Image _panelGanadorBg;
        private Image _franjaGanadorIzq;
        private TextMeshProUGUI _etiquetaGanadorText;
        private TextMeshProUGUI _nombreGanadorText;
        private TextMeshProUGUI _recompensasText;

        private Button _btnAccionPrincipal;
        private Image _bgBtnAccion;
        private TextMeshProUGUI _txtBtnAccion;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private bool _ganadorRevelado;

        private ResultadoGalaGoty _resultadoActual;
        private Action<ResultadoGalaGoty> _onFinalizado;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private bool _pausoReloj;

        private static readonly Color ColorOroGoty = new Color32(0xF5, 0x9E, 0x0B, 255);
        private static readonly Color ColorJugadorDestacado = new Color32(0x38, 0xBD, 0xF8, 255);

        public bool EstaAbierto => _estaAbierto;
        public bool GanadorRevelado => _ganadorRevelado;
        public ResultadoGalaGoty ResultadoActual => _resultadoActual;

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
                OnBotonAccionClicked();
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
        /// Abre la Pantalla Modal de la Gala GOTY, pausa el reloj del juego y prepara la revelación del ganador.
        /// </summary>
        public void MostrarGalaGoty(ResultadoGalaGoty resultado, Action<ResultadoGalaGoty> onFinalizado)
        {
            if (resultado == null) return;

            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            _resultadoActual = resultado;
            _onFinalizado = onFinalizado;
            _ganadorRevelado = false;
            _estaAbierto = true;

            // Pausar automáticamente el tiempo del juego al abrirse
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

            PoblarNominadosPrevioARevelar(resultado);

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            AplicarTemaVisual();
        }

        public void OnBotonAccionClicked()
        {
            if (!_estaAbierto) return;

            if (!_ganadorRevelado)
            {
                RevelarGanador();
            }
            else
            {
                CerrarYReanudar();
            }
        }

        public void RevelarGanador()
        {
            if (!_estaAbierto || _resultadoActual == null || _ganadorRevelado) return;

            _ganadorRevelado = true;
            CandidatoGoty ganador = _resultadoActual.ganador;

            // Destacar al ganador en la lista de nominados
            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui == null || !ui.root.activeSelf) continue;

                if (ui.esGanador)
                {
                    ui.badgeEspecialText.text = ui.esDelJugador
                        ? "★ GANADOR GOTY • TU ESTUDIO ★"
                        : "★ GANADOR GOTY ★";
                    ui.franjaIzquierda.color = ColorOroGoty;
                    ui.borde.effectColor = ColorOroGoty;
                    ui.borde.enabled = true;
                }
            }

            // Mostrar ganador destacado + resumen de recompensas
            _franjaGanadorIzq.color = ColorOroGoty;
            if (ganador != null)
            {
                string sufijoEmpate = _resultadoActual.huboEmpateResueltoPorVentas
                    ? "  •  Desempate por mayores ventas"
                    : "";
                _etiquetaGanadorText.text = $"GANADOR DEL JUEGO DEL AÑO {_resultadoActual.ano}{sufijoEmpate}";
                _nombreGanadorText.text = $"{ganador.nombreJuego}  —  {ganador.nombreEstudio} (Nota {ganador.notaGeneral}/100)";
            }
            else
            {
                _etiquetaGanadorText.text = $"GAME AWARDS {_resultadoActual.ano}";
                _nombreGanadorText.text = "Sin ganador registrado";
            }

            _recompensasText.text = !string.IsNullOrWhiteSpace(_resultadoActual.recompensasJugador.resumenTexto)
                ? _resultadoActual.recompensasJugador.resumenTexto
                : "Tu estudio no obtuvo nominaciones este año.";

            _txtBtnAccion.text = "CONTINUAR";
            AplicarTemaVisual();
        }

        public void CerrarYReanudar()
        {
            if (!_estaAbierto) return;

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

            // Reanudar el reloj del juego a su velocidad previa
            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }

            Action<ResultadoGalaGoty> cb = _onFinalizado;
            ResultadoGalaGoty res = _resultadoActual;
            _onFinalizado = null;
            cb?.Invoke(res);
        }

        public void CerrarSinRecompensas()
        {
            _estaAbierto = false;
            _ganadorRevelado = false;
            _onFinalizado = null;
            if (_modalRoot != null) _modalRoot.SetActive(false);
            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }
        }

        private void PoblarNominadosPrevioARevelar(ResultadoGalaGoty res)
        {
            _tituloHeaderText.text = $"GAME AWARDS {res.ano} — JUEGO DEL AÑO (GOTY)";
            string subJugador = res.recompensasJugador.jugadorFueNominado
                ? $"¡Tu estudio tiene {res.recompensasJugador.cantidadNominacionesJugador} nominación(es) entre los 5 mejores del año!"
                : "Los 5 títulos mejor valorados de la industria compiten esta noche por el máximo galardón.";
            _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  {subJugador}";

            List<CandidatoGoty> nominados = res.nominadosTop5 ?? new List<CandidatoGoty>();

            // Orden de presentación visual: mostramos los 5 nominados ordenados alfabéticamente antes de revelar
            // para mantener el suspenso hasta presionar "REVELAR GANADOR"
            List<CandidatoGoty> ordenVisual = new List<CandidatoGoty>(nominados);
            ordenVisual.Sort((a, b) => string.Compare(a?.nombreJuego, b?.nombreJuego, StringComparison.OrdinalIgnoreCase));

            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (i < ordenVisual.Count && ordenVisual[i] != null)
                {
                    CandidatoGoty c = ordenVisual[i];
                    ui.root.SetActive(true);
                    ui.esDelJugador = c.esDelJugador;
                    ui.esGanador = res.ganador != null && ReferenceEquals(c, res.ganador);
                    ui.posicionText.text = $"#{i + 1}";
                    ui.nombreJuegoText.text = c.nombreJuego;
                    ui.estudioPlataformaText.text = $"{c.nombreEstudio}  •  {c.plataformaPrincipal}  •  {SistemaHype.FormatearFansCorto(c.copiasVendidas)} copias";
                    ui.badgeEspecialText.text = c.esDelJugador ? "★ TU ESTUDIO • NOMINADO" : "NOMINADO";
                    ui.notaText.text = c.notaGeneral.ToString();

                    Color colNota = InterfazResenasLanzamiento.ObtenerColorPorNota(c.notaGeneral);
                    ui.badgeNotaBg.color = colNota;
                    ui.notaText.color = Color.white;
                    ui.franjaIzquierda.color = c.esDelJugador ? ColorJugadorDestacado : colNota;
                    ui.borde.enabled = c.esDelJugador;
                    ui.borde.effectColor = ColorJugadorDestacado;
                }
                else
                {
                    ui.root.SetActive(false);
                }
            }

            // Estado inicial en suspenso
            _etiquetaGanadorText.text = $"CEREMONIA DE PREMIACIÓN • {res.ano}";
            _nombreGanadorText.text = $"¿Quién se llevará el Juego del Año {res.ano}?";
            _recompensasText.text = "Pulsa 'REVELAR GANADOR' para anunciar al ganador del GOTY y cobrar tus recompensas.";
            _txtBtnAccion.text = "REVELAR GANADOR";
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL (ESTILO 60-30-10)
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida || canvasDestino == null) return;

            _modalRoot = new GameObject("PanelGalaGotyModal", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            _modalRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaGalaGoty", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0.5f);
            pRt.anchorMax = new Vector2(0.5f, 0.5f);
            pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.sizeDelta = new Vector2(1000f, 670f);
            pRt.anchoredPosition = Vector2.zero;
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
            header.GetComponent<LayoutElement>().preferredHeight = 68f;
            VerticalLayoutGroup hVlg = header.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 2f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;

            _migasPanText = CrearTexto(header.transform, "Migas", "CEREMONIA ANUAL • PREMIACIÓN DE LA INDUSTRIA", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "GAME AWARDS 2000 — JUEGO DEL AÑO (GOTY)", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.Left);

            GameObject div = new GameObject("Divisoria", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            div.transform.SetParent(layoutObj.transform, false);
            div.GetComponent<LayoutElement>().preferredHeight = 2f;
            _lineaDivisoriaHeader = div.GetComponent<Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // Lista de 5 Tarjetas de Nominados
            GameObject lista = new GameObject("ListaCincoNominados", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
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
                _tarjetasNominados[i] = CrearTarjetaNominado(lista.transform, i);
            }

            // Panel inferior: Ganador + Recompensas + Botón Acción
            _panelGanadorObj = new GameObject("PanelGanadorYRecompensas", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _panelGanadorObj.transform.SetParent(layoutObj.transform, false);
            _panelGanadorObj.GetComponent<LayoutElement>().preferredHeight = 96f;
            _panelGanadorBg = _panelGanadorObj.GetComponent<Image>();

            HorizontalLayoutGroup gHlg = _panelGanadorObj.GetComponent<HorizontalLayoutGroup>();
            gHlg.padding = new RectOffset(0, 16, 0, 0);
            gHlg.spacing = 14f;
            gHlg.childAlignment = TextAnchor.MiddleCenter;
            gHlg.childControlWidth = true;
            gHlg.childControlHeight = true;
            gHlg.childForceExpandWidth = false;
            gHlg.childForceExpandHeight = true;

            GameObject franjaG = new GameObject("FranjaGanador", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            franjaG.transform.SetParent(_panelGanadorObj.transform, false);
            franjaG.GetComponent<LayoutElement>().preferredWidth = 7f;
            _franjaGanadorIzq = franjaG.GetComponent<Image>();

            GameObject infoGanador = new GameObject("InfoGanador", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            infoGanador.transform.SetParent(_panelGanadorObj.transform, false);
            infoGanador.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup igVlg = infoGanador.GetComponent<VerticalLayoutGroup>();
            igVlg.padding = new RectOffset(4, 4, 8, 8);
            igVlg.spacing = 3f;
            igVlg.childAlignment = TextAnchor.MiddleLeft;
            igVlg.childControlWidth = true;
            igVlg.childControlHeight = true;

            _etiquetaGanadorText = CrearTexto(infoGanador.transform, "EtiquetaGanador", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _nombreGanadorText = CrearTexto(infoGanador.transform, "NombreGanador", "", 17f, FontStyles.Bold, TextAlignmentOptions.Left);
            _recompensasText = CrearTexto(infoGanador.transform, "ResumenRecompensas", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _recompensasText.textWrappingMode = TextWrappingModes.Normal;

            CrearBoton(_panelGanadorObj.transform, "BtnAccionGoty", "REVELAR GANADOR", 13.5f, FontStyles.Bold,
                out _btnAccionPrincipal, out _bgBtnAccion, out _txtBtnAccion);
            LayoutElement btnLe = _btnAccionPrincipal.gameObject.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 220f;
            btnLe.preferredHeight = 46f;
            _btnAccionPrincipal.onClick.AddListener(OnBotonAccionClicked);

            _modalRoot.SetActive(false);
            _uiConstruida = true;
        }

        private TarjetaNominadoUI CrearTarjetaNominado(Transform parent, int idx)
        {
            GameObject card = new GameObject($"NominadoCard_{idx + 1}", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.preferredHeight = 72f;
            le.minHeight = 72f;

            Outline outline = card.GetComponent<Outline>();
            outline.effectDistance = new Vector2(2f, -2f);
            outline.enabled = false;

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

            TextMeshProUGUI posTxt = CrearTexto(card.transform, "Posicion", $"#{idx + 1}", 14f, FontStyles.Bold, TextAlignmentOptions.Center);
            posTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 34f;

            GameObject textos = new GameObject("Textos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            textos.transform.SetParent(card.transform, false);
            textos.GetComponent<LayoutElement>().flexibleWidth = 1f;
            VerticalLayoutGroup tVlg = textos.GetComponent<VerticalLayoutGroup>();
            tVlg.padding = new RectOffset(2, 0, 8, 8);
            tVlg.spacing = 2f;
            tVlg.childAlignment = TextAnchor.MiddleLeft;
            tVlg.childControlWidth = true;
            tVlg.childControlHeight = true;

            GameObject topRow = new GameObject("TopRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(textos.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 24f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 10f;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;

            TextMeshProUGUI nomTxt = CrearTexto(topRow.transform, "NombreJuego", "Juego", 16f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            nomTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI badgeEsp = CrearTexto(topRow.transform, "BadgeEspecial", "NOMINADO", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            badgeEsp.gameObject.AddComponent<LayoutElement>().preferredWidth = 230f;

            TextMeshProUGUI estPlatTxt = CrearTexto(textos.transform, "EstudioPlataforma", "Estudio • Plataforma", 12f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            estPlatTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

            GameObject badgeNota = new GameObject("BadgeNota", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeNota.transform.SetParent(card.transform, false);
            LayoutElement bnLe = badgeNota.GetComponent<LayoutElement>();
            bnLe.preferredWidth = 60f;
            bnLe.preferredHeight = 46f;
            Image badgeBg = badgeNota.GetComponent<Image>();

            TextMeshProUGUI notaTxt = CrearTexto(badgeNota.transform, "Nota", "90", 22f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(notaTxt.rectTransform);

            return new TarjetaNominadoUI
            {
                root = card,
                fondo = card.GetComponent<Image>(),
                borde = outline,
                franjaIzquierda = franjaImg,
                posicionText = posTxt,
                nombreJuegoText = nomTxt,
                estudioPlataformaText = estPlatTxt,
                badgeEspecialText = badgeEsp,
                badgeNotaBg = badgeBg,
                notaText = notaTxt
            };
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = p.modalPanelBackground;
            _franjaSuperiorImage.color = p.topAccentStripColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            _migasPanText.color = p.breadcrumbStepColor;
            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;

            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui == null) continue;
                ui.fondo.color = ui.esDelJugador ? p.cardUnlockedHoverBg : p.cardUnlockedBg;
                ui.posicionText.color = p.cardUnlockedDescText;
                ui.nombreJuegoText.color = p.cardUnlockedTitleText;
                ui.estudioPlataformaText.color = p.cardUnlockedDescText;
                ui.badgeEspecialText.color = (_ganadorRevelado && ui.esGanador)
                    ? ColorOroGoty
                    : (ui.esDelJugador ? ColorJugadorDestacado : p.topAccentStripColor);
            }

            _panelGanadorBg.color = p.cardUnlockedBg;
            _franjaGanadorIzq.color = _ganadorRevelado ? ColorOroGoty : p.topAccentStripColor;
            _etiquetaGanadorText.color = _ganadorRevelado ? ColorOroGoty : p.topAccentStripColor;
            _nombreGanadorText.color = p.cardUnlockedTitleText;
            _recompensasText.color = p.cardUnlockedDescText;

            if (_bgBtnAccion != null) _bgBtnAccion.color = Color.white;
            if (_btnAccionPrincipal != null)
            {
                ColorBlock cb = _btnAccionPrincipal.colors;
                cb.normalColor = p.footerNextBtnBg;
                cb.highlightedColor = p.footerNextBtnHover;
                cb.pressedColor = p.footerNextBtnPressed;
                cb.selectedColor = p.footerNextBtnBg;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                _btnAccionPrincipal.colors = cb;
            }
            if (_txtBtnAccion != null) _txtBtnAccion.color = p.footerNextBtnText;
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
