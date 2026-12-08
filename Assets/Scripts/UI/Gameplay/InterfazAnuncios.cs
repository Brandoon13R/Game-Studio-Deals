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
    /// Mini-modal flotante centrado en pantalla para mostrar las noticias generadas por Anuncios.cs
    /// (inauguración del estudio, desarrollo de juegos, pre-reservas, lanzamientos de juegos y consolas).
    /// - Solo aparece cuando llega una noticia real y la partida está activa.
    /// - Encola noticias si ocurren varias el mismo día o si otro modal mayor (GOTY / Reseñas) está abierto.
    /// - Pausa el TimeControlManager mientras el jugador lee la noticia y reanuda su velocidad previa al cerrar.
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.
    /// </summary>
    public class InterfazAnuncios : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private Anuncios sistemaAnuncios;
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private Canvas canvasDestino;

        [Header("Animación (Tiempo No Escalado)")]
        [SerializeField] private float duracionAparicion = 0.20f;
        [SerializeField] private float retrasoTrasActivarGameplay = 0.25f;

        private readonly Queue<RegistroAnuncio> _colaAnuncios = new Queue<RegistroAnuncio>();
        private readonly HashSet<string> _idsEncoladosOMostrados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private UnityEngine.UI.Image _veloFondoImage;
        private UnityEngine.UI.Button _veloCerrarBtn;

        private RectTransform _tarjetaRect;
        private UnityEngine.UI.Image _tarjetaBgImage;
        private UnityEngine.UI.Outline _tarjetaOutline;
        private UnityEngine.UI.Image _franjaSuperiorImage;

        private UnityEngine.UI.Image _badgeCategoriaBg;
        private TextMeshProUGUI _badgeCategoriaText;
        private TextMeshProUGUI _fechaYColaText;

        private TextMeshProUGUI _titularText;
        private UnityEngine.UI.Image _lineaDivisoria;
        private TextMeshProUGUI _mensajeText;

        private GameObject _bloqueExtraReservasObj;
        private UnityEngine.UI.Image _bloqueExtraReservasBg;
        private TextMeshProUGUI _bloqueExtraReservasText;

        private UnityEngine.UI.Button _btnDescartarTodo;
        private UnityEngine.UI.Image _bgBtnDescartarTodo;
        private TextMeshProUGUI _txtBtnDescartarTodo;

        private UnityEngine.UI.Button _btnContinuar;
        private UnityEngine.UI.Image _bgBtnContinuar;
        private TextMeshProUGUI _txtBtnContinuar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private RegistroAnuncio _anuncioActual;
        private Coroutine _corrutinaAnimacion;
        private float _tiempoEsperandoGameplay;
        private bool _gameplayEstabaActivo;

        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private bool _pausoReloj;

        // Referencias cacheadas para no superponerse a modales principales
        private InterfazGalaGoty _interfazGalaGoty;
        private InterfazResenasLanzamiento _interfazResenas;
        private InterfazAlertaLanzamientoConsolas _interfazAlertaConsolas;

        // Paleta de categorías (alto contraste en ambos temas)
        private static readonly Color ColorCatNuevaEmpresa = new Color32(0xF5, 0x9E, 0x0B, 255); // Ámbar dorado
        private static readonly Color ColorCatDesarrollo = new Color32(0x02, 0x84, 0xC7, 255);   // Azul eléctrico
        private static readonly Color ColorCatPreReservas = new Color32(0x93, 0x33, 0xEA, 255);  // Púrpura vibrante
        private static readonly Color ColorCatLanzJuego = new Color32(0x05, 0x96, 0x69, 255);    // Verde esmeralda
        private static readonly Color ColorCatPreConsola = new Color32(0xD9, 0x77, 0x06, 255);   // Naranja cálido
        private static readonly Color ColorCatLanzConsola = new Color32(0x08, 0x91, 0xB2, 255);  // Cian intenso

        public bool EstaAbierto => _estaAbierto;
        public int AnunciosPendientesEnCola => _colaAnuncios.Count;
        public RegistroAnuncio AnuncioActual => _anuncioActual;

        private void Awake()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void OnDisable()
        {
            DesuscribirEventos();
            DetenerAnimacion();
        }

        private void OnDestroy()
        {
            DesuscribirEventos();
        }

        private void ResolverReferencias()
        {
            if (sistemaAnuncios == null)
            {
                sistemaAnuncios = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            }
            if (themeController == null)
            {
                themeController = FindAnyObjectByType<MenuThemeController>(FindObjectsInactive.Include);
            }
            if (timeControlManager == null)
            {
                timeControlManager = FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (studioHudController == null)
            {
                studioHudController = FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (_interfazGalaGoty == null)
            {
                _interfazGalaGoty = FindAnyObjectByType<InterfazGalaGoty>(FindObjectsInactive.Include);
            }
            if (_interfazResenas == null)
            {
                _interfazResenas = FindAnyObjectByType<InterfazResenasLanzamiento>(FindObjectsInactive.Include);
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

        private void SuscribirEventos()
        {
            if (sistemaAnuncios != null)
            {
                sistemaAnuncios.OnNuevoAnuncio -= HandleNuevoAnuncio;
                sistemaAnuncios.OnNuevoAnuncio += HandleNuevoAnuncio;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
                themeController.OnThemeApplied += HandleThemeApplied;
            }
        }

        private void DesuscribirEventos()
        {
            if (sistemaAnuncios != null)
            {
                sistemaAnuncios.OnNuevoAnuncio -= HandleNuevoAnuncio;
            }
            if (themeController != null)
            {
                themeController.OnThemeApplied -= HandleThemeApplied;
            }
        }

        private void HandleThemeApplied(MenuColorTheme theme, int index)
        {
            if (_uiConstruida) AplicarTemaVisual();
        }

        private void HandleNuevoAnuncio(RegistroAnuncio anuncio)
        {
            EncolarAnuncio(anuncio);
        }

        // =====================================================================
        // API PÚBLICA: ENCOLAR, LIMPIAR Y CONTROL DE COLA
        // =====================================================================

        /// <summary>
        /// Encola una noticia para mostrarse en el mini-modal flotante centrado (sin duplicar por idAnuncio).
        /// </summary>
        public void EncolarAnuncio(RegistroAnuncio anuncio)
        {
            if (anuncio == null) return;

            if (!string.IsNullOrWhiteSpace(anuncio.idAnuncio))
            {
                if (!_idsEncoladosOMostrados.Add(anuncio.idAnuncio.Trim()))
                {
                    return;
                }
            }

            _colaAnuncios.Enqueue(anuncio);

            if (_estaAbierto)
            {
                ActualizarTextoColaYBotones();
            }
        }

        /// <summary>
        /// Reinicia la cola de anuncios y cierra el modal (al iniciar nueva partida, cargar partida o volver al menú).
        /// </summary>
        public void ReiniciarYCerrar()
        {
            DetenerAnimacion();
            _colaAnuncios.Clear();
            _idsEncoladosOMostrados.Clear();
            _anuncioActual = null;
            _estaAbierto = false;
            _gameplayEstabaActivo = false;
            _tiempoEsperandoGameplay = 0f;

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
        }

        /// <summary>
        /// Cierra la noticia actual y muestra la siguiente en cola si existe; si no hay más, reanuda el reloj.
        /// </summary>
        public void CerrarNoticiaActualOAbrirSiguiente()
        {
            if (!_estaAbierto) return;

            if (_colaAnuncios.Count > 0)
            {
                RegistroAnuncio siguiente = _colaAnuncios.Dequeue();
                MostrarAnuncioEnModal(siguiente);
                return;
            }

            CerrarModalYReanudar();
        }

        /// <summary>
        /// Descarta todas las noticias pendientes en cola y reanuda el juego inmediatamente.
        /// </summary>
        public void DescartarTodasLasNoticias()
        {
            _colaAnuncios.Clear();
            CerrarModalYReanudar();
        }

        private void Update()
        {
            // Asegurar suscripción si Anuncios fue agregado después
            if (sistemaAnuncios == null)
            {
                ResolverReferencias();
                SuscribirEventos();
            }

            bool gameplayActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;

            if (!gameplayActivo)
            {
                _gameplayEstabaActivo = false;
                _tiempoEsperandoGameplay = 0f;
                if (_estaAbierto)
                {
                    CerrarModalYReanudar();
                }
                return;
            }

            if (!_gameplayEstabaActivo)
            {
                _gameplayEstabaActivo = true;
                _tiempoEsperandoGameplay = retrasoTrasActivarGameplay;
            }

            if (_tiempoEsperandoGameplay > 0f)
            {
                _tiempoEsperandoGameplay = Mathf.Max(0f, _tiempoEsperandoGameplay - Time.unscaledDeltaTime);
            }

            // Atajos de teclado cuando el modal de noticia está abierto (Enter / Space / Escape)
            if (_estaAbierto)
            {
                if (SePresionoTeclaCerrar())
                {
                    CerrarNoticiaActualOAbrirSiguiente();
                }
                return;
            }

            // Si hay noticias en cola, el gameplay ya es visible y no hay otro modal bloqueante encima, mostrarla
            if (_colaAnuncios.Count > 0 && _tiempoEsperandoGameplay <= 0f && !HayOtroModalPrioritarioAbierto())
            {
                RegistroAnuncio siguiente = _colaAnuncios.Dequeue();
                AbrirYMostrarAnuncio(siguiente);
            }
        }

        private bool HayOtroModalPrioritarioAbierto()
        {
            if (_interfazGalaGoty == null)
            {
                _interfazGalaGoty = FindAnyObjectByType<InterfazGalaGoty>(FindObjectsInactive.Include);
            }
            if (_interfazResenas == null)
            {
                _interfazResenas = FindAnyObjectByType<InterfazResenasLanzamiento>(FindObjectsInactive.Include);
            }

            if (_interfazAlertaConsolas == null)
            {
                _interfazAlertaConsolas = FindAnyObjectByType<InterfazAlertaLanzamientoConsolas>(FindObjectsInactive.Include);
            }

            if (_interfazGalaGoty != null && _interfazGalaGoty.EstaAbierto) return true;
            if (_interfazResenas != null && _interfazResenas.EstaAbierto) return true;
            if (_interfazAlertaConsolas != null && _interfazAlertaConsolas.EstaAbierto) return true;
            return false;
        }

        private void AbrirYMostrarAnuncio(RegistroAnuncio anuncio)
        {
            if (anuncio == null) return;

            ResolverReferencias();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            _estaAbierto = true;

            // Pausar reloj mientras el jugador lee la noticia (guardando velocidad previa)
            if (timeControlManager != null && timeControlManager.CurrentSpeedState != TimeControlManager.TimeSpeedState.Paused)
            {
                _velocidadPrevia = timeControlManager.CurrentSpeedState;
                timeControlManager.SetSpeedState(TimeControlManager.TimeSpeedState.Paused);
                _pausoReloj = true;
            }
            else if (!_pausoReloj)
            {
                _pausoReloj = false;
            }

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            MostrarAnuncioEnModal(anuncio);
        }

        private void MostrarAnuncioEnModal(RegistroAnuncio anuncio)
        {
            _anuncioActual = anuncio;

            _badgeCategoriaText.text = !string.IsNullOrWhiteSpace(anuncio.categoriaTexto)
                ? anuncio.categoriaTexto.ToUpperInvariant()
                : "NOTICIA DE LA INDUSTRIA";

            _titularText.text = !string.IsNullOrWhiteSpace(anuncio.titular)
                ? anuncio.titular
                : "Actualidad del mercado";

            _mensajeText.text = anuncio.mensaje ?? "";

            bool mostrarBloqueReservas = anuncio.tipo == TipoAnuncioSistema.PreReservasJuego && anuncio.cantidadPreReservas > 0L;
            _bloqueExtraReservasObj.SetActive(mostrarBloqueReservas);
            if (mostrarBloqueReservas)
            {
                _bloqueExtraReservasText.text = $"PRE-RESERVAS REGISTRADAS:  {GeneradorTextosAnuncios.FormatearCantidadReservas(anuncio.cantidadPreReservas)}";
            }

            ActualizarTextoColaYBotones();
            AplicarTemaVisual();

            DetenerAnimacion();
            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaAnimacion = StartCoroutine(AnimarEntradaModal());
            }
            else
            {
                _modalCanvasGroup.alpha = 1f;
                _tarjetaRect.localScale = Vector3.one;
            }
        }

        private void ActualizarTextoColaYBotones()
        {
            if (_anuncioActual == null) return;

            string fechaStr = _anuncioActual.fecha.EsValida ? _anuncioActual.fecha.FormatearDDMMYYYY() : "";
            int pendientes = _colaAnuncios.Count;

            _fechaYColaText.text = pendientes > 0
                ? $"{fechaStr}   •   +{pendientes} pendiente{(pendientes > 1 ? "s" : "")}"
                : fechaStr;

            _btnDescartarTodo.gameObject.SetActive(pendientes > 0);
            _txtBtnContinuar.text = pendientes > 0 ? "SIGUIENTE" : "ENTENDIDO";
        }

        private void CerrarModalYReanudar()
        {
            DetenerAnimacion();
            _estaAbierto = false;
            _anuncioActual = null;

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
        }

        private void DetenerAnimacion()
        {
            if (_corrutinaAnimacion != null)
            {
                StopCoroutine(_corrutinaAnimacion);
                _corrutinaAnimacion = null;
            }
        }

        private IEnumerator AnimarEntradaModal()
        {
            float elapsed = 0f;
            float dur = Mathf.Max(0.06f, duracionAparicion);
            _modalCanvasGroup.alpha = 0f;
            _tarjetaRect.localScale = new Vector3(0.88f, 0.88f, 1f);

            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                _modalCanvasGroup.alpha = ease;
                float sc = Mathf.Lerp(0.88f, 1.0f, ease);
                _tarjetaRect.localScale = new Vector3(sc, sc, 1f);
                yield return null;
            }

            _modalCanvasGroup.alpha = 1f;
            _tarjetaRect.localScale = Vector3.one;
            _corrutinaAnimacion = null;
        }

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MINI-MODAL FLOTANTE CENTRADO
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida || canvasDestino == null) return;

            // Velo translúcido sutil detrás de la tarjeta flotante (clic fuera avanza/cierra)
            _modalRoot = new GameObject("ModalFlotanteAnuncio", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            _modalRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<UnityEngine.UI.Image>();
            _veloFondoImage.raycastTarget = true;

            _veloCerrarBtn = _modalRoot.GetComponent<UnityEngine.UI.Button>();
            _veloCerrarBtn.transition = Selectable.Transition.None;
            _veloCerrarBtn.onClick.AddListener(CerrarNoticiaActualOAbrirSiguiente);

            // Mini-tarjeta flotante centrada en medio de la pantalla
            GameObject card = new GameObject("TarjetaNoticiaFlotante", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
            card.transform.SetParent(_modalRoot.transform, false);
            _tarjetaRect = card.GetComponent<RectTransform>();
            _tarjetaRect.anchorMin = new Vector2(0.5f, 0.5f);
            _tarjetaRect.anchorMax = new Vector2(0.5f, 0.5f);
            _tarjetaRect.pivot = new Vector2(0.5f, 0.5f);
            _tarjetaRect.sizeDelta = new Vector2(580f, 300f);
            _tarjetaRect.anchoredPosition = Vector2.zero;

            _tarjetaBgImage = card.GetComponent<UnityEngine.UI.Image>();
            _tarjetaBgImage.raycastTarget = true; // Absorbe clics dentro de la tarjeta para no cerrarla accidentalmente

            _tarjetaOutline = card.GetComponent<UnityEngine.UI.Outline>();
            _tarjetaOutline.effectDistance = new Vector2(2f, -2f);

            // Franja superior de color según categoría de la noticia
            GameObject franja = new GameObject("FranjaCategoria", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            franja.transform.SetParent(card.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 5f);
            _franjaSuperiorImage = franja.GetComponent<UnityEngine.UI.Image>();
            _franjaSuperiorImage.raycastTarget = false;

            // Layout interno ordenado
            GameObject inner = new GameObject("ContenidoNoticia", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 24f, 20f, 24f, 18f);
            VerticalLayoutGroup vlg = inner.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. Fila superior: Badge de categoría + Fecha / Contador de cola
            GameObject topRow = new GameObject("FilaMeta", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(inner.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 26f;
            HorizontalLayoutGroup tHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            tHlg.spacing = 10f;
            tHlg.childAlignment = TextAnchor.MiddleLeft;
            tHlg.childControlWidth = true;
            tHlg.childControlHeight = true;
            tHlg.childForceExpandWidth = false;
            tHlg.childForceExpandHeight = true;

            GameObject catPill = new GameObject("BadgeCategoria", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            catPill.transform.SetParent(topRow.transform, false);
            catPill.GetComponent<LayoutElement>().preferredWidth = 218f;
            _badgeCategoriaBg = catPill.GetComponent<UnityEngine.UI.Image>();
            _badgeCategoriaBg.raycastTarget = false;
            _badgeCategoriaText = CrearTexto(catPill.transform, "Texto", "NOTICIA", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_badgeCategoriaText.rectTransform, 8f, 0f, 8f, 0f);

            _fechaYColaText = CrearTexto(topRow.transform, "FechaYCola", "01/01/2000", 11.5f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            _fechaYColaText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // 2. Titular
            _titularText = CrearTexto(inner.transform, "TitularNoticia", "Titular", 18.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            _titularText.textWrappingMode = TextWrappingModes.Normal;
            _titularText.overflowMode = TextOverflowModes.Ellipsis;
            _titularText.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            // 3. Línea divisoria sutil
            GameObject div = new GameObject("Divisoria", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            div.transform.SetParent(inner.transform, false);
            div.GetComponent<LayoutElement>().preferredHeight = 1.5f;
            _lineaDivisoria = div.GetComponent<UnityEngine.UI.Image>();
            _lineaDivisoria.raycastTarget = false;

            // 4. Cuerpo del mensaje
            _mensajeText = CrearTexto(inner.transform, "MensajeNoticia", "", 14.5f, FontStyles.Normal, TextAlignmentOptions.TopLeft);
            _mensajeText.textWrappingMode = TextWrappingModes.Normal;
            _mensajeText.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement msgLe = _mensajeText.gameObject.AddComponent<LayoutElement>();
            msgLe.flexibleHeight = 1f;
            msgLe.minHeight = 68f;

            // 5. Píldora extra para noticias de Pre-Reservas (oculta en otras categorías)
            _bloqueExtraReservasObj = new GameObject("BloquePreReservas", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            _bloqueExtraReservasObj.transform.SetParent(inner.transform, false);
            _bloqueExtraReservasObj.GetComponent<LayoutElement>().preferredHeight = 28f;
            _bloqueExtraReservasBg = _bloqueExtraReservasObj.GetComponent<UnityEngine.UI.Image>();
            _bloqueExtraReservasBg.raycastTarget = false;
            _bloqueExtraReservasText = CrearTexto(_bloqueExtraReservasObj.transform, "TextoReservas", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_bloqueExtraReservasText.rectTransform, 10f, 0f, 10f, 0f);
            _bloqueExtraReservasObj.SetActive(false);

            // 6. Fila inferior de botones
            GameObject btnRow = new GameObject("FilaBotones", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            btnRow.transform.SetParent(inner.transform, false);
            btnRow.GetComponent<LayoutElement>().preferredHeight = 42f;
            HorizontalLayoutGroup bHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 10f;
            bHlg.childAlignment = TextAnchor.MiddleRight;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = true;
            bHlg.childForceExpandWidth = false;
            bHlg.childForceExpandHeight = true;

            // Espaciador a la izquierda para empujar botones hacia la derecha (o alinear limpio)
            GameObject spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            spacer.transform.SetParent(btnRow.transform, false);
            spacer.GetComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(btnRow.transform, "BtnDescartarTodo", "DESCARTAR TODO", 11f, FontStyles.Bold,
                out _btnDescartarTodo, out _bgBtnDescartarTodo, out _txtBtnDescartarTodo);
            _btnDescartarTodo.gameObject.AddComponent<LayoutElement>().preferredWidth = 152f;
            _btnDescartarTodo.onClick.AddListener(DescartarTodasLasNoticias);
            _btnDescartarTodo.gameObject.SetActive(false);

            CrearBoton(btnRow.transform, "BtnEntendido", "ENTENDIDO", 13f, FontStyles.Bold,
                out _btnContinuar, out _bgBtnContinuar, out _txtBtnContinuar);
            _btnContinuar.gameObject.AddComponent<LayoutElement>().preferredWidth = 156f;
            _btnContinuar.onClick.AddListener(CerrarNoticiaActualOAbrirSiguiente);

            _modalRoot.SetActive(false);
            _uiConstruida = true;
        }

        private void AplicarTemaVisual()
        {
            if (!_uiConstruida) return;

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette p = MenuThemeController.BuildCreationModalPalette(theme);

            // Velo más ligero para que se sienta como un mini-modal flotante ágil sobre la oficina
            Color velo = p.backdropVeilColor;
            velo.a = 0.36f;
            _veloFondoImage.color = velo;

            _tarjetaBgImage.color = p.modalPanelBackground;

            Color colorCat = ObtenerColorCategoria(_anuncioActual != null ? _anuncioActual.tipo : TipoAnuncioSistema.NuevaEmpresaJugador, p);
            _franjaSuperiorImage.color = colorCat;
            _tarjetaOutline.effectColor = new Color(colorCat.r, colorCat.g, colorCat.b, 0.55f);

            _badgeCategoriaBg.color = colorCat;
            bool catClara = (colorCat.r * 0.299f + colorCat.g * 0.587f + colorCat.b * 0.114f) > 0.62f;
            _badgeCategoriaText.color = catClara ? new Color32(0x0F, 0x17, 0x2A, 255) : Color.white;

            _fechaYColaText.color = p.cardUnlockedDescText;
            _titularText.color = p.headerTitleColor;
            _lineaDivisoria.color = p.headerDividerColor;
            _mensajeText.color = p.cardUnlockedTitleText;

            _bloqueExtraReservasBg.color = new Color(ColorCatPreReservas.r, ColorCatPreReservas.g, ColorCatPreReservas.b, 0.18f);
            bool fondoClaro = (p.modalPanelBackground.r * 0.299f + p.modalPanelBackground.g * 0.587f + p.modalPanelBackground.b * 0.114f) > 0.55f;
            _bloqueExtraReservasText.color = fondoClaro ? new Color32(0x6B, 0x21, 0xA8, 255) : new Color32(0xD8, 0xB4, 0xFE, 255);

            AplicarEstiloBoton(_btnDescartarTodo, _bgBtnDescartarTodo, _txtBtnDescartarTodo,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            AplicarEstiloBoton(_btnContinuar, _bgBtnContinuar, _txtBtnContinuar,
                p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
        }

        private static Color ObtenerColorCategoria(TipoAnuncioSistema tipo, GameCreationModalPalette p) => tipo switch
        {
            TipoAnuncioSistema.NuevaEmpresaJugador  => p.topAccentStripColor,
            TipoAnuncioSistema.DesarrolloJuego      => ColorCatDesarrollo,
            TipoAnuncioSistema.PreReservasJuego     => ColorCatPreReservas,
            TipoAnuncioSistema.LanzamientoJuego     => ColorCatLanzJuego,
            TipoAnuncioSistema.PreLanzamientoConsola => ColorCatPreConsola,
            TipoAnuncioSistema.LanzamientoConsola   => ColorCatLanzConsola,
            _                                       => ColorCatNuevaEmpresa
        };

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

        private static bool SePresionoTeclaCerrar()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current == null) return false;
            return Keyboard.current.escapeKey.wasPressedThisFrame ||
                   Keyboard.current.enterKey.wasPressedThisFrame ||
                   Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
                   Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape) ||
                   Input.GetKeyDown(KeyCode.Return) ||
                   Input.GetKeyDown(KeyCode.KeypadEnter) ||
                   Input.GetKeyDown(KeyCode.Space);
#endif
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
