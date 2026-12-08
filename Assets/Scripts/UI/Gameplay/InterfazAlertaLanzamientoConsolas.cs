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
    /// Modal tipo alerta que aparece al presionar "LANZAR JUEGO" únicamente cuando el proyecto incluye
    /// una o más consolas en Fin de Ciclo Próximo (-30% ventas) o Retiradas (Último título, x0.330 ventas).
    /// - Lista claramente todas las consolas afectadas y sus penalizaciones con desplazamiento vertical (sin cortes "...").
    /// - Botones: "CONFIRMAR Y LANZAR" (abre el modal de reseñas) y "VOLVER" (regresa sin lanzar).
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.
    /// </summary>
    public class InterfazAlertaLanzamientoConsolas : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private Canvas canvasDestino;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private UnityEngine.UI.Image _veloFondoImage;
        private UnityEngine.UI.Image _panelPrincipalImage;
        private UnityEngine.UI.Outline _panelOutline;
        private UnityEngine.UI.Image _franjaSuperiorImage;

        private UnityEngine.UI.Image _badgeAlertaBg;
        private TextMeshProUGUI _badgeAlertaText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;
        private UnityEngine.UI.Image _lineaDivisoriaHeader;

        private UnityEngine.UI.Image _fondoListaScroll;
        private RectTransform _contenidoListaRect;
        private readonly List<GameObject> _filasCreadas = new List<GameObject>();

        private TextMeshProUGUI _notaPlataformasVigentesText;

        private UnityEngine.UI.Button _btnVolver;
        private UnityEngine.UI.Image _bgBtnVolver;
        private TextMeshProUGUI _txtBtnVolver;

        private UnityEngine.UI.Button _btnConfirmarLanzar;
        private UnityEngine.UI.Image _bgBtnConfirmarLanzar;
        private TextMeshProUGUI _txtBtnConfirmarLanzar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;

        private Action _onConfirmarLanzamiento;
        private Action _onVolver;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private bool _pausoReloj;

        private static readonly Color ColorAlertaAmbar = new Color32(0xF5, 0x9E, 0x0B, 255);
        private static readonly Color ColorRetiradaRojo = new Color32(0xDC, 0x26, 0x26, 255);
        private static readonly Color ColorFinCicloNaranja = new Color32(0xD9, 0x77, 0x06, 255);

        public bool EstaAbierto => _estaAbierto;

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
                OnVolverClicked();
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
        /// Muestra la alerta pre-lanzamiento listando todas las consolas afectadas y sus penalizaciones.
        /// </summary>
        public void MostrarAlerta(
            string nombreJuego,
            FechaCalendario fechaActual,
            IList<VideoJuegos.ResultadoLanzamientoConsola> consolasAfectadas,
            Action onConfirmarLanzamiento,
            Action onVolver = null)
        {
            if (consolasAfectadas == null || consolasAfectadas.Count == 0)
            {
                onConfirmarLanzamiento?.Invoke();
                return;
            }

            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida)
            {
                onConfirmarLanzamiento?.Invoke();
                return;
            }

            _onConfirmarLanzamiento = onConfirmarLanzamiento;
            _onVolver = onVolver;
            _estaAbierto = true;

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

            string juegoTxt = string.IsNullOrWhiteSpace(nombreJuego) ? "Tu proyecto" : nombreJuego;
            int total = consolasAfectadas.Count;
            _tituloHeaderText.text = $"Aviso antes de lanzar \"{juegoTxt}\"";
            _subtituloHeaderText.text =
                $"{fechaActual.FormatearDDMMYYYY()}  •  Se detect{(total == 1 ? "ó 1 consola" : $"aron {total} consolas")} con penalización de ventas por ciclo de mercado:";

            PoblarFilasConsolas(consolasAfectadas);

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            AplicarTemaVisual();
        }

        public void CerrarSinAccion()
        {
            _estaAbierto = false;
            _onConfirmarLanzamiento = null;
            _onVolver = null;
            if (_modalCanvasGroup != null)
            {
                _modalCanvasGroup.alpha = 0f;
                _modalCanvasGroup.interactable = false;
                _modalCanvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null) _modalRoot.SetActive(false);

            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }
        }

        private void OnVolverClicked()
        {
            if (!_estaAbierto) return;
            Action cb = _onVolver;
            CerrarSinAccion();
            cb?.Invoke();
        }

        private void OnConfirmarLanzarClicked()
        {
            if (!_estaAbierto) return;

            _estaAbierto = false;
            Action cb = _onConfirmarLanzamiento;
            _onConfirmarLanzamiento = null;
            _onVolver = null;

            if (_modalCanvasGroup != null)
            {
                _modalCanvasGroup.alpha = 0f;
                _modalCanvasGroup.interactable = false;
                _modalCanvasGroup.blocksRaycasts = false;
            }
            if (_modalRoot != null) _modalRoot.SetActive(false);

            // Reanudar estado de reloj previo justo antes de lanzar para que InterfazResenasLanzamiento
            // capture correctamente la velocidad previa del jugador al abrirse
            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }

            cb?.Invoke();
        }

        // =====================================================================
        // CONSTRUCCIÓN DE FILAS Y MODAL PROCEDURAL
        // =====================================================================

        private void PoblarFilasConsolas(IList<VideoJuegos.ResultadoLanzamientoConsola> consolas)
        {
            for (int i = 0; i < _filasCreadas.Count; i++)
            {
                if (_filasCreadas[i] != null) Destroy(_filasCreadas[i]);
            }
            _filasCreadas.Clear();

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            for (int i = 0; i < consolas.Count; i++)
            {
                var rc = consolas[i];
                bool esRetirada = rc.ultimoTituloConsola;
                Color colorEstado = esRetirada ? ColorRetiradaRojo : ColorFinCicloNaranja;

                GameObject row = new GameObject($"ConsolaAlerta_{i + 1}", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                row.transform.SetParent(_contenidoListaRect, false);
                LayoutElement rLe = row.GetComponent<LayoutElement>();
                rLe.minHeight = 62f;
                rLe.preferredHeight = 62f;

                UnityEngine.UI.Image rowBg = row.GetComponent<UnityEngine.UI.Image>();
                rowBg.color = p.cardUnlockedBg;
                rowBg.raycastTarget = false;

                HorizontalLayoutGroup rHlg = row.GetComponent<HorizontalLayoutGroup>();
                rHlg.padding = new RectOffset(0, 14, 0, 0);
                rHlg.spacing = 12f;
                rHlg.childAlignment = TextAnchor.MiddleLeft;
                rHlg.childControlWidth = true;
                rHlg.childControlHeight = true;
                rHlg.childForceExpandWidth = false;
                rHlg.childForceExpandHeight = true;

                // Franja lateral izquierda según gravedad
                GameObject franja = new GameObject("Franja", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
                franja.transform.SetParent(row.transform, false);
                franja.GetComponent<LayoutElement>().preferredWidth = 6f;
                UnityEngine.UI.Image fImg = franja.GetComponent<UnityEngine.UI.Image>();
                fImg.color = colorEstado;
                fImg.raycastTarget = false;

                // Textos centrales: Nombre consola + detalle de penalización
                GameObject colTextos = new GameObject("Textos", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
                colTextos.transform.SetParent(row.transform, false);
                colTextos.GetComponent<LayoutElement>().flexibleWidth = 1f;
                VerticalLayoutGroup ctVlg = colTextos.GetComponent<VerticalLayoutGroup>();
                ctVlg.padding = new RectOffset(2, 4, 8, 8);
                ctVlg.spacing = 2f;
                ctVlg.childAlignment = TextAnchor.MiddleLeft;
                ctVlg.childControlWidth = true;
                ctVlg.childControlHeight = true;

                string fabricante = string.IsNullOrWhiteSpace(rc.nombreEmpresa) ? "" : $"  —  {rc.nombreEmpresa}";
                TextMeshProUGUI nomTxt = CrearTexto(colTextos.transform, "NombreConsola", $"{rc.nombreConsola}{fabricante}", 14.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
                nomTxt.color = p.cardUnlockedTitleText;

                string descPen = esRetirada
                    ? $"Último título de la consola: ventas reducidas a x{rc.multiplicadorVentasPorCiclo:0.000} (-67%) en esta plataforma."
                    : $"Fin de ciclo próximo (nueva generación lanzada): penalización de -30% en ventas (x{rc.multiplicadorVentasPorCiclo:0.00}) en esta plataforma.";
                TextMeshProUGUI descTxt = CrearTexto(colTextos.transform, "Penalizacion", descPen, 11.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
                descTxt.textWrappingMode = TextWrappingModes.Normal;
                descTxt.color = p.cardUnlockedDescText;

                // Badge derecho de estado
                GameObject badgeObj = new GameObject("BadgeEstado", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
                badgeObj.transform.SetParent(row.transform, false);
                LayoutElement bLe = badgeObj.GetComponent<LayoutElement>();
                bLe.preferredWidth = 144f;
                bLe.preferredHeight = 32f;
                UnityEngine.UI.Image bBg = badgeObj.GetComponent<UnityEngine.UI.Image>();
                bBg.color = colorEstado;
                bBg.raycastTarget = false;

                string textoBadge = esRetirada ? "RETIRADA (x0.330)" : "FIN DE CICLO (-30%)";
                TextMeshProUGUI bTxt = CrearTexto(badgeObj.transform, "TextoBadge", textoBadge, 10.5f, FontStyles.Bold, TextAlignmentOptions.Center);
                EstirarRect(bTxt.rectTransform, 6f, 0f, 6f, 0f);
                bTxt.color = Color.white;

                _filasCreadas.Add(row);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(_contenidoListaRect);
        }

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida || canvasDestino == null) return;

            _modalRoot = new GameObject("PanelAlertaLanzamientoConsolas", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            _modalRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<UnityEngine.UI.Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaAlertaConsolas", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0.5f, 0.5f);
            pRt.anchorMax = new Vector2(0.5f, 0.5f);
            pRt.pivot = new Vector2(0.5f, 0.5f);
            pRt.sizeDelta = new Vector2(720f, 470f);
            pRt.anchoredPosition = Vector2.zero;
            _panelPrincipalImage = panel.GetComponent<UnityEngine.UI.Image>();
            _panelOutline = panel.GetComponent<UnityEngine.UI.Outline>();
            _panelOutline.effectDistance = new Vector2(2f, -2f);

            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 5f);
            _franjaSuperiorImage = franja.GetComponent<UnityEngine.UI.Image>();
            _franjaSuperiorImage.raycastTarget = false;

            GameObject layoutObj = new GameObject("LayoutAlerta", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutObj.transform.SetParent(panel.transform, false);
            EstirarRect(layoutObj.GetComponent<RectTransform>(), 26f, 20f, 26f, 20f);
            VerticalLayoutGroup vlg = layoutObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. Encabezado de alerta
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            header.GetComponent<LayoutElement>().preferredHeight = 82f;
            VerticalLayoutGroup hVlg = header.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 4f;
            hVlg.childAlignment = TextAnchor.UpperLeft;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandWidth = false;
            hVlg.childForceExpandHeight = false;

            GameObject badgeObj = new GameObject("BadgeAlerta", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            badgeObj.transform.SetParent(header.transform, false);
            LayoutElement baLe = badgeObj.GetComponent<LayoutElement>();
            baLe.preferredWidth = 240f;
            baLe.preferredHeight = 22f;
            _badgeAlertaBg = badgeObj.GetComponent<UnityEngine.UI.Image>();
            _badgeAlertaBg.raycastTarget = false;
            _badgeAlertaText = CrearTexto(badgeObj.transform, "Texto", "ALERTA DE CICLO DE CONSOLAS", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_badgeAlertaText.rectTransform, 8f, 0f, 8f, 0f);

            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "Aviso antes de lanzar", 19.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _subtituloHeaderText.textWrappingMode = TextWrappingModes.Normal;
            _subtituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            GameObject div = new GameObject("Divisoria", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            div.transform.SetParent(layoutObj.transform, false);
            div.GetComponent<LayoutElement>().preferredHeight = 1.5f;
            _lineaDivisoriaHeader = div.GetComponent<UnityEngine.UI.Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 2. ScrollView con la lista completa de consolas afectadas (nunca se corta con "...")
            GameObject scrollObj = new GameObject("ScrollListaConsolas", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(ScrollRect), typeof(LayoutElement));
            scrollObj.transform.SetParent(layoutObj.transform, false);
            scrollObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            _fondoListaScroll = scrollObj.GetComponent<UnityEngine.UI.Image>();
            ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 28f;

            GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollObj.transform, false);
            RectTransform vpRt = viewport.GetComponent<RectTransform>();
            EstirarRect(vpRt, 8f, 8f, 8f, 8f);
            sr.viewport = vpRt;

            GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            _contenidoListaRect = content.GetComponent<RectTransform>();
            _contenidoListaRect.anchorMin = new Vector2(0f, 1f);
            _contenidoListaRect.anchorMax = new Vector2(1f, 1f);
            _contenidoListaRect.pivot = new Vector2(0.5f, 1f);
            _contenidoListaRect.sizeDelta = new Vector2(0f, 0f);
            VerticalLayoutGroup cVlg = content.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 8f;
            cVlg.childControlWidth = true;
            cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true;
            cVlg.childForceExpandHeight = false;
            ContentSizeFitter csf = content.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = _contenidoListaRect;

            // 3. Nota informativa breve
            _notaPlataformasVigentesText = CrearTexto(layoutObj.transform, "NotaVigentes",
                "Las demás plataformas vigentes del proyecto (como PC o consolas actuales) conservan el 100% de su potencial de ventas.",
                11.5f, FontStyles.Italic, TextAlignmentOptions.Left);
            _notaPlataformasVigentesText.textWrappingMode = TextWrappingModes.Normal;
            _notaPlataformasVigentesText.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;

            // 4. Botones de acción: Volver | Confirmar y Lanzar
            GameObject footer = new GameObject("BotonesFooter", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            footer.transform.SetParent(layoutObj.transform, false);
            footer.GetComponent<LayoutElement>().preferredHeight = 46f;
            HorizontalLayoutGroup fHlg = footer.GetComponent<HorizontalLayoutGroup>();
            fHlg.spacing = 12f;
            fHlg.childAlignment = TextAnchor.MiddleRight;
            fHlg.childControlWidth = true;
            fHlg.childControlHeight = true;
            fHlg.childForceExpandWidth = false;
            fHlg.childForceExpandHeight = true;

            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(footer.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(footer.transform, "BtnVolverAlerta", "VOLVER", 13f, FontStyles.Bold,
                out _btnVolver, out _bgBtnVolver, out _txtBtnVolver);
            _btnVolver.gameObject.AddComponent<LayoutElement>().preferredWidth = 150f;
            _btnVolver.onClick.AddListener(OnVolverClicked);

            CrearBoton(footer.transform, "BtnConfirmarLanzar", "CONFIRMAR Y LANZAR  >", 13.5f, FontStyles.Bold,
                out _btnConfirmarLanzar, out _bgBtnConfirmarLanzar, out _txtBtnConfirmarLanzar);
            _btnConfirmarLanzar.gameObject.AddComponent<LayoutElement>().preferredWidth = 235f;
            _btnConfirmarLanzar.onClick.AddListener(OnConfirmarLanzarClicked);

            _modalRoot.SetActive(false);
            _uiConstruida = true;
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            _veloFondoImage.color = p.backdropVeilColor;
            _panelPrincipalImage.color = p.modalPanelBackground;
            _franjaSuperiorImage.color = ColorAlertaAmbar;
            _panelOutline.effectColor = new Color(ColorAlertaAmbar.r, ColorAlertaAmbar.g, ColorAlertaAmbar.b, 0.55f);

            _badgeAlertaBg.color = ColorAlertaAmbar;
            _badgeAlertaText.color = new Color32(0x11, 0x18, 0x27, 255);

            _tituloHeaderText.color = p.headerTitleColor;
            _subtituloHeaderText.color = p.headerSubtitleColor;
            _lineaDivisoriaHeader.color = p.headerDividerColor;

            Color scrollBg = p.cardLockedBg;
            scrollBg.a = 0.55f;
            _fondoListaScroll.color = scrollBg;

            _notaPlataformasVigentesText.color = p.cardUnlockedDescText;

            AplicarEstiloBoton(_btnVolver, _bgBtnVolver, _txtBtnVolver,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            AplicarEstiloBoton(_btnConfirmarLanzar, _bgBtnConfirmarLanzar, _txtBtnConfirmarLanzar,
                p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        private static void AplicarEstiloBoton(
            UnityEngine.UI.Button btn,
            UnityEngine.UI.Image bg,
            TextMeshProUGUI txt,
            Color normal,
            Color hover,
            Color pressed,
            Color textColor)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = normal;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (txt != null) txt.color = textColor;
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

        private void CrearBoton(
            Transform parent,
            string nombre,
            string texto,
            float size,
            FontStyles style,
            out UnityEngine.UI.Button btn,
            out UnityEngine.UI.Image bg,
            out TextMeshProUGUI lbl)
        {
            GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            go.transform.SetParent(parent, false);
            bg = go.GetComponent<UnityEngine.UI.Image>();
            btn = go.GetComponent<UnityEngine.UI.Button>();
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
