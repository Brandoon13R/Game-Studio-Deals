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
    /// Fases secuenciales de la ceremonia animada de los Game Awards (GOTY).
    /// </summary>
    public enum FaseGalaGoty
    {
        Cerrada = 0,
        PresentacionNominados = 1,
        SuspensoEstatico = 2,
        RevelacionPodio = 3,
        ResumenYCierre = 4
    }

    /// <summary>
    /// Pantalla modal animada de la Gala anual de los Game Awards (GOTY):
    /// - Pausa automáticamente el TimeControlManager al abrirse y reanuda su velocidad previa al cerrarse.
    /// - Usa estrictamente tiempo no escalado (WaitForSecondsRealtime / Time.unscaledDeltaTime) para todas las fases.
    /// - Secuencia en 4 fases:
    ///   1. Presentación uno por uno de los 5 nominados en orden barajado (sin spoilear al ganador).
    ///   2. Pausa estática de suspenso (~1.5s) con las 5 tarjetas visibles.
    ///   3. Revelación progresiva del Podio: 3.º Lugar (Bronce) → 2.º Lugar (Plata) → 1.º Lugar (Oro / GOTY con mayor brillo y escala),
    ///      seguido por las etiquetas discretas de 4.º y 5.º Lugar.
    ///   4. Resumen inferior de recompensas escalonadas y botón "CONTINUAR" (con botón opcional "SALTAR ANIMACIÓN" en fases 1–3).
    /// - Compatible con ambos temas 60-30-10 de MenuThemeController.cs.
    /// </summary>
    public class InterfazGalaGoty : MonoBehaviour
    {
        private class TarjetaNominadoUI
        {
            public GameObject columnaRoot;

            // Zona superior de Trofeo / Etiqueta de posición (arriba de la tarjeta)
            public GameObject coronaObj;
            public CanvasGroup coronaCanvasGroup;
            public RectTransform coronaRect;
            public UnityEngine.UI.Image brilloTrofeoImage;
            public UnityEngine.UI.Image iconoTrofeoImage;
            public UnityEngine.UI.Image etiquetaPosBg;
            public TextMeshProUGUI etiquetaPosText;

            // Tarjeta principal del nominado
            public RectTransform tarjetaRect;
            public CanvasGroup tarjetaCanvasGroup;
            public UnityEngine.UI.Image brilloTarjetaImage;
            public UnityEngine.UI.Image fondo;
            public UnityEngine.UI.Outline borde;
            public UnityEngine.UI.Image franjaSuperior;
            public UnityEngine.UI.Image badgeJugadorBg;
            public TextMeshProUGUI badgeJugadorText;
            public UnityEngine.UI.Image badgeNotaBg;
            public TextMeshProUGUI notaText;
            public TextMeshProUGUI notaSobreCienText;
            public TextMeshProUGUI nombreJuegoText;
            public UnityEngine.UI.Image separadorInterno;
            public TextMeshProUGUI estudioText;
            public TextMeshProUGUI plataformaText;
            public TextMeshProUGUI copiasText;

            // Estado lógico vinculado al candidato asignado en este slot barajado
            public CandidatoGoty candidato;
            public int posicionReal; // 1..5
            public bool esDelJugador;
            public bool posicionRevelada;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private MenuThemeController themeController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private Canvas canvasDestino;

        [Header("Tiempos de Animación (Tiempo Real / No Escalado)")]
        [SerializeField] private float duracionEntradaTarjeta = 0.28f;
        [SerializeField] private float pausaEntreNominados = 0.36f;
        [SerializeField] private float pausaSuspensoEstatico = 1.50f;
        [SerializeField] private float duracionRevelacionMedalla = 0.34f;
        [SerializeField] private float pausaTrasBronce = 0.95f;
        [SerializeField] private float pausaDramaticaAntesOro = 1.35f;
        [SerializeField] private float pausaTrasOro = 0.55f;
        [SerializeField] private float escalaGanadorOro = 1.06f;

        private GameObject _modalRoot;
        private CanvasGroup _modalCanvasGroup;
        private UnityEngine.UI.Image _veloFondoImage;
        private UnityEngine.UI.Image _panelPrincipalImage;
        private UnityEngine.UI.Image _franjaSuperiorImage;
        private UnityEngine.UI.Image _lineaDivisoriaHeader;

        private TextMeshProUGUI _migasPanText;
        private TextMeshProUGUI _tituloHeaderText;
        private TextMeshProUGUI _subtituloHeaderText;

        private readonly TarjetaNominadoUI[] _tarjetasNominados = new TarjetaNominadoUI[5];

        // Panel inferior: Ganador + Recompensas + Botones (Saltar Animación / Continuar)
        private GameObject _panelInferiorObj;
        private UnityEngine.UI.Image _panelInferiorBg;
        private UnityEngine.UI.Image _franjaInferiorIzq;
        private CanvasGroup _resumenTextosCg;
        private TextMeshProUGUI _etiquetaResumenText;
        private TextMeshProUGUI _nombreGanadorText;
        private TextMeshProUGUI _recompensasText;

        private LayoutElement _botonesBoxLayout;
        private UnityEngine.UI.Button _btnSaltarAnimacion;
        private UnityEngine.UI.Image _bgBtnSaltar;
        private TextMeshProUGUI _txtBtnSaltar;

        private UnityEngine.UI.Button _btnWorldPremiere;
        private UnityEngine.UI.Image _bgBtnWorldPremiere;
        private TextMeshProUGUI _txtBtnWorldPremiere;

        private UnityEngine.UI.Button _btnContinuar;
        private UnityEngine.UI.Image _bgBtnContinuar;
        private TextMeshProUGUI _txtBtnContinuar;

        private TMP_FontAsset _fuenteUI;
        private bool _uiConstruida;
        private bool _estaAbierto;
        private FaseGalaGoty _faseActual = FaseGalaGoty.Cerrada;

        private ResultadoGalaGoty _resultadoActual;
        private Action<ResultadoGalaGoty> _onFinalizado;
        private Coroutine _corrutinaGala;
        private TimeControlManager.TimeSpeedState _velocidadPrevia = TimeControlManager.TimeSpeedState.Speed1x;
        private bool _pausoReloj;

        // Sprites procedurales cacheados (trofeo metálico y brillo radial suave)
        private static Sprite _spriteTrofeo;
        private static Sprite _spriteBrilloRadial;

        // Paleta metálica de Podio + acento de estudio del jugador
        private static readonly Color ColorOro = new Color32(0xF5, 0xB8, 0x2E, 255);
        private static readonly Color ColorOroBrillo = new Color32(0xFB, 0xBF, 0x24, 115);
        private static readonly Color ColorOroTextoOscuro = new Color32(0x11, 0x18, 0x27, 255);

        private static readonly Color ColorPlata = new Color32(0xCB, 0xD5, 0xE1, 255);
        private static readonly Color ColorPlataBrillo = new Color32(0xE2, 0xE8, 0xF0, 88);
        private static readonly Color ColorPlataTextoOscuro = new Color32(0x0F, 0x17, 0x2A, 255);

        private static readonly Color ColorBronce = new Color32(0xD9, 0x77, 0x36, 255);
        private static readonly Color ColorBronceBrillo = new Color32(0xD9, 0x77, 0x36, 82);
        private static readonly Color ColorBronceTexto = new Color32(0xFF, 0xFF, 0xFF, 255);

        private static readonly Color ColorOroTextoClaroTema = new Color32(0xB4, 0x53, 0x09, 255);
        private static readonly Color ColorPlataTextoClaroTema = new Color32(0x47, 0x55, 0x69, 255);
        private static readonly Color ColorBronceTextoClaroTema = new Color32(0x9A, 0x34, 0x12, 255);

        private static readonly Color ColorJugadorBadgeBg = new Color32(0x02, 0x84, 0xC7, 255);
        private static readonly Color ColorJugadorBorde = new Color32(0x38, 0xBD, 0xF8, 255);

        public bool EstaAbierto => _estaAbierto;
        public FaseGalaGoty FaseActual => _faseActual;
        public bool GanadorRevelado => _faseActual == FaseGalaGoty.ResumenYCierre;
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
            DetenerCorrutinaGala();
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
                if (_faseActual != FaseGalaGoty.ResumenYCierre)
                {
                    SaltarAnimacion();
                }
                else
                {
                    CerrarYReanudar();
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

        // =====================================================================
        // API PÚBLICA DEL MODAL
        // =====================================================================

        /// <summary>
        /// Abre la Pantalla Modal de la Gala GOTY, pausa el reloj del juego e inicia la secuencia animada de 4 fases.
        /// </summary>
        public void MostrarGalaGoty(ResultadoGalaGoty resultado, Action<ResultadoGalaGoty> onFinalizado)
        {
            if (resultado == null) return;

            ResolverReferencias();
            AsegurarSpritesProcedurales();
            AsegurarUIConstruida();
            if (!_uiConstruida) return;

            DetenerCorrutinaGala();

            _resultadoActual = resultado;
            _onFinalizado = onFinalizado;
            _estaAbierto = true;
            _faseActual = FaseGalaGoty.PresentacionNominados;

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

            PrepararTarjetasBarajadas(resultado);

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            _modalCanvasGroup.alpha = 1f;
            _modalCanvasGroup.interactable = true;
            _modalCanvasGroup.blocksRaycasts = true;

            AplicarTemaVisual();

            // Cambiar música de fondo a la pista festiva de la Gala GOTY con crossfade suave
            MusicaFondoManager.ObtenerOCrear()?.ReproducirGalaGoty();

            if (isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                _corrutinaGala = StartCoroutine(CorrutinaSecuenciaGala());
            }
            else
            {
                SaltarAnimacion();
            }
        }

        /// <summary>
        /// Salta inmediatamente las fases 1–3 y presenta el podio completo, las etiquetas 4.º/5.º y el resumen de recompensas.
        /// </summary>
        public void SaltarAnimacion()
        {
            if (!_estaAbierto || _resultadoActual == null) return;

            DetenerCorrutinaGala();

            // Mostrar todas las tarjetas activas y aplicar sus estilos finales de podio / 4.º / 5.º
            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui == null || !ui.columnaRoot.activeSelf) continue;

                ui.tarjetaCanvasGroup.alpha = 1f;
                Vector3 escalaFinal = ui.posicionReal == 1
                    ? new Vector3(escalaGanadorOro, escalaGanadorOro, 1f)
                    : Vector3.one;
                ui.tarjetaRect.localScale = escalaFinal;
                ui.brilloTarjetaImage.rectTransform.localScale = escalaFinal;

                ConfigurarCoronaYResaltado(ui, instantaneo: true);
            }

            ActivarFaseResumenYCierre(instantaneo: true);
        }

        /// <summary>
        /// Compatibilidad con llamadas previas: salta la animación si está en curso, o cierra si ya está en Fase 4.
        /// </summary>
        public void RevelarGanador()
        {
            SaltarAnimacion();
        }

        public void CerrarYReanudar()
        {
            if (!_estaAbierto) return;
            if (_faseActual != FaseGalaGoty.ResumenYCierre)
            {
                SaltarAnimacion();
                return;
            }

            DetenerCorrutinaGala();
            MusicaFondoManager.Instancia?.RestaurarMusicaPreviaAGala();

            _estaAbierto = false;
            _faseActual = FaseGalaGoty.Cerrada;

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

        private void OnClickWorldPremiereGoty()
        {
            ResultadoGalaGoty res = _resultadoActual;
            if (res == null)
            {
                CerrarYReanudar();
                return;
            }

            int anoGala = res.ano;
            bool nominado = res.recompensasJugador.jugadorFueNominado;
            bool gano = res.recompensasJugador.jugadorGanoGoty;

            CerrarYReanudar();

            SistemaMarketingYFerias sisMkt = FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            if (sisMkt != null)
            {
                sisMkt.AbrirInvitacionEvento(TipoEventoEscenario.WorldPremiereGoty, anoGala, nominado, gano);
            }
        }

        public void CerrarSinRecompensas()
        {
            DetenerCorrutinaGala();
            MusicaFondoManager.Instancia?.RestaurarMusicaPreviaAGala();
            _estaAbierto = false;
            _faseActual = FaseGalaGoty.Cerrada;
            _onFinalizado = null;

            if (_modalRoot != null) _modalRoot.SetActive(false);
            if (_pausoReloj && timeControlManager != null)
            {
                timeControlManager.SetSpeedState(_velocidadPrevia);
                _pausoReloj = false;
            }
        }

        private void DetenerCorrutinaGala()
        {
            StopAllCoroutines();
            _corrutinaGala = null;
        }

        // =====================================================================
        // PREPARACIÓN BARAJADA Y SECUENCIA ANIMADA POR 4 FASES (REALTIME)
        // =====================================================================

        private void PrepararTarjetasBarajadas(ResultadoGalaGoty res)
        {
            _tituloHeaderText.text = $"GAME AWARDS {res.ano} — JUEGO DEL AÑO (GOTY)";
            _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  Presentando a los 5 clasificados del año...";

            List<CandidatoGoty> nominados = res.nominadosTop5 != null
                ? new List<CandidatoGoty>(res.nominadosTop5)
                : new List<CandidatoGoty>();

            // Garantizar que cada candidato conserve su posición real (1..5) antes de barajar
            for (int i = 0; i < nominados.Count; i++)
            {
                if (nominados[i] != null && nominados[i].posicionFinal <= 0)
                {
                    nominados[i].posicionFinal = i + 1;
                }
            }

            // Barajar visualmente (Fisher-Yates) para no spoilear al ganador por posición en pantalla
            System.Random rng = new System.Random(unchecked(Environment.TickCount ^ (res.ano * 397)));
            for (int i = nominados.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                CandidatoGoty tmp = nominados[i];
                nominados[i] = nominados[j];
                nominados[j] = tmp;
            }

            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (i < nominados.Count && nominados[i] != null)
                {
                    CandidatoGoty c = nominados[i];
                    ui.columnaRoot.SetActive(true);
                    ui.candidato = c;
                    ui.posicionReal = Mathf.Clamp(c.posicionFinal, 1, 5);
                    ui.esDelJugador = c.esDelJugador;
                    ui.posicionRevelada = false;

                    // Ocultar corona y tarjeta inicialmente para la Fase 1
                    ui.coronaObj.SetActive(false);
                    ui.coronaCanvasGroup.alpha = 0f;
                    ui.coronaRect.localScale = new Vector3(0.65f, 0.65f, 1f);

                    ui.tarjetaCanvasGroup.alpha = 0f;
                    ui.tarjetaRect.localScale = new Vector3(0.86f, 0.86f, 1f);

                    ui.brilloTarjetaImage.enabled = false;
                    ui.brilloTarjetaImage.color = Color.clear;
                    ui.brilloTarjetaImage.rectTransform.localScale = Vector3.one;

                    ui.badgeJugadorText.text = c.esDelJugador ? "TU ESTUDIO" : "NOMINADO";
                    ui.nombreJuegoText.text = c.nombreJuego;
                    ui.estudioText.text = c.nombreEstudio;
                    ui.plataformaText.text = c.plataformaPrincipal;
                    ui.copiasText.text = $"{SistemaHype.FormatearFansCorto(c.copiasVendidas)} copias";
                    ui.notaText.text = c.notaGeneral.ToString();

                    Color colNota = InterfazResenasLanzamiento.ObtenerColorPorNota(c.notaGeneral);
                    ui.badgeNotaBg.color = colNota;
                    ui.notaText.color = Color.white;
                    ui.notaSobreCienText.color = new Color(1f, 1f, 1f, 0.82f);

                    ui.franjaSuperior.color = c.esDelJugador ? ColorJugadorBorde : colNota;
                    ui.borde.enabled = c.esDelJugador;
                    ui.borde.effectColor = ColorJugadorBorde;
                    ui.borde.effectDistance = new Vector2(2f, -2f);
                }
                else
                {
                    ui.columnaRoot.SetActive(false);
                    ui.candidato = null;
                    ui.posicionReal = 0;
                    ui.esDelJugador = false;
                    ui.posicionRevelada = false;
                }
            }

            // Panel inferior en modo presentación (Continuar deshabilitado, Saltar habilitado)
            _etiquetaResumenText.text = $"CEREMONIA DE PREMIACIÓN {res.ano}  •  FASE 1 DE 4";
            _nombreGanadorText.text = "Anunciando a los 5 nominados al Juego del Año...";
            _recompensasText.text = res.recompensasJugador.jugadorFueNominado
                ? $"Tu estudio compite esta noche con {res.recompensasJugador.cantidadNominacionesJugador} título(s) entre los 5 mejores."
                : "Los 5 títulos mejor valorados de la industria se disputan el podio anual.";

            _resumenTextosCg.alpha = 1f;
            if (_btnWorldPremiere != null) _btnWorldPremiere.gameObject.SetActive(false);
            if (_botonesBoxLayout != null) _botonesBoxLayout.preferredWidth = 340f;
            _btnSaltarAnimacion.gameObject.SetActive(true);
            _btnSaltarAnimacion.interactable = true;
            _btnContinuar.interactable = false;
            _txtBtnContinuar.text = "CONTINUAR";
        }

        private IEnumerator CorrutinaSecuenciaGala()
        {
            ResultadoGalaGoty res = _resultadoActual;
            if (res == null) yield break;

            // =================================================================
            // FASE 1 — PRESENTACIÓN UNO POR UNO (ORDEN BARAJADO)
            // =================================================================
            _faseActual = FaseGalaGoty.PresentacionNominados;
            int totalActivos = ContarTarjetasActivas();
            int mostrados = 0;

            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui == null || !ui.columnaRoot.activeSelf) continue;

                mostrados++;
                _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  Nominado {mostrados} de {totalActivos}: {ui.candidato.nombreJuego}";

                yield return StartCoroutine(AnimarEntradaTarjeta(ui));

                if (mostrados < totalActivos)
                {
                    yield return new WaitForSecondsRealtime(Mathf.Max(0.08f, pausaEntreNominados));
                }
            }

            // =================================================================
            // FASE 2 — PAUSA ESTÁTICA DE SUSPENSO (~1.5 SEGUNDOS)
            // =================================================================
            _faseActual = FaseGalaGoty.SuspensoEstatico;
            _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  Los 5 clasificados están en escena... ¿Quién se llevará el GOTY?";
            _etiquetaResumenText.text = $"VEREDICTO DEL JURADO {res.ano}  •  SUSPENSO";
            _nombreGanadorText.text = "Contando votos y desempates comerciales...";

            yield return new WaitForSecondsRealtime(Mathf.Max(0.3f, pausaSuspensoEstatico));

            // =================================================================
            // FASE 3 — REVELACIÓN DEL PODIO: 3.º (BRONCE) → 2.º (PLATA) → 1.º (ORO) + 4.º / 5.º
            // =================================================================
            _faseActual = FaseGalaGoty.RevelacionPodio;

            // 3.º Lugar (Bronce)
            TarjetaNominadoUI tarjetaBronce = BuscarTarjetaPorPosicion(3);
            if (tarjetaBronce != null)
            {
                _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  3.º Lugar (Bronce): {tarjetaBronce.candidato.nombreJuego}";
                _etiquetaResumenText.text = "PODIO DE LOS GAME AWARDS  •  BRONCE";
                _nombreGanadorText.text = $"3.º Lugar: {tarjetaBronce.candidato.nombreJuego} ({tarjetaBronce.candidato.nombreEstudio})";
                yield return StartCoroutine(AnimarRevelacionPosicion(tarjetaBronce));
                yield return new WaitForSecondsRealtime(Mathf.Max(0.2f, pausaTrasBronce));
            }

            // 2.º Lugar (Plata)
            TarjetaNominadoUI tarjetaPlata = BuscarTarjetaPorPosicion(2);
            if (tarjetaPlata != null)
            {
                _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  2.º Lugar (Plata): {tarjetaPlata.candidato.nombreJuego}";
                _etiquetaResumenText.text = "PODIO DE LOS GAME AWARDS  •  PLATA";
                _nombreGanadorText.text = $"2.º Lugar: {tarjetaPlata.candidato.nombreJuego} ({tarjetaPlata.candidato.nombreEstudio})";
                yield return StartCoroutine(AnimarRevelacionPosicion(tarjetaPlata));
                yield return new WaitForSecondsRealtime(Mathf.Max(0.3f, pausaDramaticaAntesOro));
            }

            // 1.º Lugar (Oro — GOTY)
            TarjetaNominadoUI tarjetaOro = BuscarTarjetaPorPosicion(1);
            if (tarjetaOro != null)
            {
                _subtituloHeaderText.text = $"{res.fechaGala.FormatearDDMMYYYY()}  •  JUEGO DEL AÑO {res.ano}: {tarjetaOro.candidato.nombreJuego}";
                _etiquetaResumenText.text = $"JUEGO DEL AÑO {res.ano}  •  ORO (GOTY)";
                _nombreGanadorText.text = $"1.º Lugar — GOTY: {tarjetaOro.candidato.nombreJuego} ({tarjetaOro.candidato.nombreEstudio})";
                yield return StartCoroutine(AnimarRevelacionPosicion(tarjetaOro));
                yield return new WaitForSecondsRealtime(Mathf.Max(0.15f, pausaTrasOro));
            }

            // 4.º y 5.º Lugar (etiquetas discretas en paralelo)
            TarjetaNominadoUI tarjetaCuarto = BuscarTarjetaPorPosicion(4);
            TarjetaNominadoUI tarjetaQuinto = BuscarTarjetaPorPosicion(5);
            if (tarjetaCuarto != null || tarjetaQuinto != null)
            {
                yield return StartCoroutine(AnimarRevelacionRestantes(tarjetaCuarto, tarjetaQuinto));
                yield return new WaitForSecondsRealtime(0.25f);
            }

            // =================================================================
            // FASE 4 — RESUMEN DE RECOMPENSAS Y HABILITACIÓN DE CONTINUAR
            // =================================================================
            ActivarFaseResumenYCierre(instantaneo: false);
            _corrutinaGala = null;
        }

        private IEnumerator AnimarEntradaTarjeta(TarjetaNominadoUI ui)
        {
            float elapsed = 0f;
            float dur = Mathf.Max(0.06f, duracionEntradaTarjeta);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                ui.tarjetaCanvasGroup.alpha = ease;
                float sc = Mathf.Lerp(0.86f, 1.0f, ease);
                ui.tarjetaRect.localScale = new Vector3(sc, sc, 1f);
                yield return null;
            }
            ui.tarjetaCanvasGroup.alpha = 1f;
            ui.tarjetaRect.localScale = Vector3.one;
        }

        private IEnumerator AnimarRevelacionPosicion(TarjetaNominadoUI ui)
        {
            ConfigurarCoronaYResaltado(ui, instantaneo: false);

            bool esOro = ui.posicionReal == 1;
            float escalaFinalTarjeta = esOro ? escalaGanadorOro : 1.02f;
            float escalaReposoTarjeta = esOro ? escalaGanadorOro : 1.0f;
            Color brilloObjetivo = ObtenerColorBrilloPorPosicion(ui.posicionReal);

            float elapsed = 0f;
            float dur = Mathf.Max(0.10f, duracionRevelacionMedalla);
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                // Curva ease-out con ligero rebote en el trofeo
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                float bounce = 1f + Mathf.Sin(t * Mathf.PI) * (esOro ? 0.14f : 0.08f);

                ui.coronaCanvasGroup.alpha = ease;
                float coronaSc = Mathf.Lerp(0.55f, 1.0f, ease) * bounce;
                ui.coronaRect.localScale = new Vector3(coronaSc, coronaSc, 1f);

                float cardSc = Mathf.Lerp(1.0f, escalaFinalTarjeta, ease);
                Vector3 scVec = new Vector3(cardSc, cardSc, 1f);
                ui.tarjetaRect.localScale = scVec;
                ui.brilloTarjetaImage.rectTransform.localScale = scVec;

                if (ui.brilloTarjetaImage.enabled)
                {
                    Color c = brilloObjetivo;
                    c.a = Mathf.Lerp(0f, brilloObjetivo.a, ease);
                    ui.brilloTarjetaImage.color = c;
                }

                yield return null;
            }

            ui.coronaCanvasGroup.alpha = 1f;
            ui.coronaRect.localScale = Vector3.one;
            Vector3 reposoVec = new Vector3(escalaReposoTarjeta, escalaReposoTarjeta, 1f);
            ui.tarjetaRect.localScale = reposoVec;
            ui.brilloTarjetaImage.rectTransform.localScale = reposoVec;
            if (ui.brilloTarjetaImage.enabled)
            {
                ui.brilloTarjetaImage.color = brilloObjetivo;
            }
        }

        private IEnumerator AnimarRevelacionRestantes(TarjetaNominadoUI cuarto, TarjetaNominadoUI quinto)
        {
            if (cuarto != null) ConfigurarCoronaYResaltado(cuarto, instantaneo: false);
            if (quinto != null) ConfigurarCoronaYResaltado(quinto, instantaneo: false);

            float elapsed = 0f;
            const float dur = 0.24f;
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(elapsed / dur), 2f);
                float sc = Mathf.Lerp(0.85f, 1.0f, ease);

                if (cuarto != null)
                {
                    cuarto.coronaCanvasGroup.alpha = ease;
                    cuarto.coronaRect.localScale = new Vector3(sc, sc, 1f);
                }
                if (quinto != null)
                {
                    quinto.coronaCanvasGroup.alpha = ease;
                    quinto.coronaRect.localScale = new Vector3(sc, sc, 1f);
                }
                yield return null;
            }

            if (cuarto != null)
            {
                cuarto.coronaCanvasGroup.alpha = 1f;
                cuarto.coronaRect.localScale = Vector3.one;
            }
            if (quinto != null)
            {
                quinto.coronaCanvasGroup.alpha = 1f;
                quinto.coronaRect.localScale = Vector3.one;
            }
        }

        private void ConfigurarCoronaYResaltado(TarjetaNominadoUI ui, bool instantaneo)
        {
            if (ui == null) return;

            ui.posicionRevelada = true;
            ui.coronaObj.SetActive(true);

            MenuColorTheme theme = themeController != null ? themeController.ActiveTheme : null;
            GameCreationModalPalette pal = MenuThemeController.BuildCreationModalPalette(theme);

            switch (ui.posicionReal)
            {
                case 1:
                    // 1.º LUGAR — GOTY (ORO)
                    ui.iconoTrofeoImage.gameObject.SetActive(true);
                    ui.iconoTrofeoImage.color = ColorOro;
                    ui.iconoTrofeoImage.rectTransform.sizeDelta = new Vector2(54f, 54f);
                    ui.brilloTrofeoImage.gameObject.SetActive(true);
                    ui.brilloTrofeoImage.color = new Color(ColorOro.r, ColorOro.g, ColorOro.b, 0.55f);
                    ui.brilloTrofeoImage.rectTransform.sizeDelta = new Vector2(82f, 82f);

                    ui.etiquetaPosBg.color = ColorOro;
                    ui.etiquetaPosText.text = "1.º LUGAR — GOTY";
                    ui.etiquetaPosText.color = ColorOroTextoOscuro;
                    ui.etiquetaPosText.fontSize = 11.5f;

                    ui.franjaSuperior.color = ColorOro;
                    ui.borde.enabled = true;
                    ui.borde.effectColor = ColorOro;
                    ui.borde.effectDistance = new Vector2(3.5f, -3.5f);
                    ui.brilloTarjetaImage.enabled = true;
                    ui.brilloTarjetaImage.color = instantaneo ? ColorOroBrillo : new Color(ColorOroBrillo.r, ColorOroBrillo.g, ColorOroBrillo.b, 0f);
                    break;

                case 2:
                    // 2.º LUGAR (PLATA)
                    ui.iconoTrofeoImage.gameObject.SetActive(true);
                    ui.iconoTrofeoImage.color = ColorPlata;
                    ui.iconoTrofeoImage.rectTransform.sizeDelta = new Vector2(46f, 46f);
                    ui.brilloTrofeoImage.gameObject.SetActive(true);
                    ui.brilloTrofeoImage.color = new Color(ColorPlata.r, ColorPlata.g, ColorPlata.b, 0.42f);
                    ui.brilloTrofeoImage.rectTransform.sizeDelta = new Vector2(70f, 70f);

                    ui.etiquetaPosBg.color = ColorPlata;
                    ui.etiquetaPosText.text = "2.º LUGAR";
                    ui.etiquetaPosText.color = ColorPlataTextoOscuro;
                    ui.etiquetaPosText.fontSize = 11.5f;

                    ui.franjaSuperior.color = ColorPlata;
                    ui.borde.enabled = true;
                    ui.borde.effectColor = ColorPlata;
                    ui.borde.effectDistance = new Vector2(2.6f, -2.6f);
                    ui.brilloTarjetaImage.enabled = true;
                    ui.brilloTarjetaImage.color = instantaneo ? ColorPlataBrillo : new Color(ColorPlataBrillo.r, ColorPlataBrillo.g, ColorPlataBrillo.b, 0f);
                    break;

                case 3:
                    // 3.º LUGAR (BRONCE)
                    ui.iconoTrofeoImage.gameObject.SetActive(true);
                    ui.iconoTrofeoImage.color = ColorBronce;
                    ui.iconoTrofeoImage.rectTransform.sizeDelta = new Vector2(44f, 44f);
                    ui.brilloTrofeoImage.gameObject.SetActive(true);
                    ui.brilloTrofeoImage.color = new Color(ColorBronce.r, ColorBronce.g, ColorBronce.b, 0.40f);
                    ui.brilloTrofeoImage.rectTransform.sizeDelta = new Vector2(66f, 66f);

                    ui.etiquetaPosBg.color = ColorBronce;
                    ui.etiquetaPosText.text = "3.º LUGAR";
                    ui.etiquetaPosText.color = ColorBronceTexto;
                    ui.etiquetaPosText.fontSize = 11.5f;

                    ui.franjaSuperior.color = ColorBronce;
                    ui.borde.enabled = true;
                    ui.borde.effectColor = ColorBronce;
                    ui.borde.effectDistance = new Vector2(2.4f, -2.4f);
                    ui.brilloTarjetaImage.enabled = true;
                    ui.brilloTarjetaImage.color = instantaneo ? ColorBronceBrillo : new Color(ColorBronceBrillo.r, ColorBronceBrillo.g, ColorBronceBrillo.b, 0f);
                    break;

                default:
                    // 4.º / 5.º LUGAR (etiqueta discreta sin trofeo)
                    ui.iconoTrofeoImage.gameObject.SetActive(false);
                    ui.brilloTrofeoImage.gameObject.SetActive(false);

                    ui.etiquetaPosBg.color = pal.footerBackBtnBg;
                    ui.etiquetaPosText.text = ui.posicionReal == 4 ? "4.º LUGAR" : "5.º LUGAR";
                    ui.etiquetaPosText.color = pal.cardUnlockedDescText;
                    ui.etiquetaPosText.fontSize = 11f;

                    ui.brilloTarjetaImage.enabled = false;
                    if (ui.esDelJugador)
                    {
                        ui.borde.enabled = true;
                        ui.borde.effectColor = ColorJugadorBorde;
                        ui.borde.effectDistance = new Vector2(2f, -2f);
                    }
                    else
                    {
                        ui.borde.enabled = false;
                    }
                    break;
            }

            if (instantaneo)
            {
                ui.coronaCanvasGroup.alpha = 1f;
                ui.coronaRect.localScale = Vector3.one;
            }
            else
            {
                ui.coronaCanvasGroup.alpha = 0f;
                ui.coronaRect.localScale = new Vector3(0.55f, 0.55f, 1f);
            }
        }

        private void ActivarFaseResumenYCierre(bool instantaneo)
        {
            _faseActual = FaseGalaGoty.ResumenYCierre;
            ResultadoGalaGoty res = _resultadoActual;
            if (res == null) return;

            CandidatoGoty ganador = res.ganador;
            string sufijoEmpate = res.huboEmpateResueltoPorVentas
                ? "  •  Desempate por mayores ventas"
                : "";

            _subtituloHeaderText.text = ganador != null
                ? $"{res.fechaGala.FormatearDDMMYYYY()}  •  Ganador GOTY {res.ano}: {ganador.nombreJuego} ({ganador.nombreEstudio}){sufijoEmpate}"
                : $"{res.fechaGala.FormatearDDMMYYYY()}  •  Ceremonia {res.ano} finalizada";

            if (res.recompensasJugador.jugadorFueNominado)
            {
                _etiquetaResumenText.text = $"RECOMPENSA DE TU ESTUDIO  •  {res.recompensasJugador.etiquetaPosicionTexto}";
            }
            else
            {
                _etiquetaResumenText.text = $"GANADOR DEL JUEGO DEL AÑO {res.ano}{sufijoEmpate}";
            }

            if (ganador != null)
            {
                _nombreGanadorText.text = $"GOTY {res.ano}: {ganador.nombreJuego}  —  {ganador.nombreEstudio} (Nota {ganador.notaGeneral}/100)";
            }
            else
            {
                _nombreGanadorText.text = $"Game Awards {res.ano} completados";
            }

            _recompensasText.text = !string.IsNullOrWhiteSpace(res.recompensasJugador.resumenTexto)
                ? res.recompensasJugador.resumenTexto
                : "Tu estudio no obtuvo nominaciones en el Top 5 este año.";

            _btnSaltarAnimacion.gameObject.SetActive(false);
            bool puedeWorldPremiere = false;
            SistemaMarketingYFerias sisMkt = FindAnyObjectByType<SistemaMarketingYFerias>(FindObjectsInactive.Include);
            if (sisMkt != null && sisMkt.PuedePresentarWorldPremiereGoty(res.ano, out VideoJuegos.DatosProyectoVideojuego proyWp))
            {
                puedeWorldPremiere = true;
                if (_txtBtnWorldPremiere != null)
                {
                    if (res.recompensasJugador.jugadorGanoGoty)
                        _txtBtnWorldPremiere.text = "WORLD PREMIERE (GRATIS)";
                    else if (res.recompensasJugador.jugadorFueNominado)
                        _txtBtnWorldPremiere.text = "WORLD PREMIERE (-50%)";
                    else
                        _txtBtnWorldPremiere.text = "WORLD PREMIERE";
                }
            }

            if (_btnWorldPremiere != null) _btnWorldPremiere.gameObject.SetActive(puedeWorldPremiere);
            if (_botonesBoxLayout != null) _botonesBoxLayout.preferredWidth = puedeWorldPremiere ? 416f : 176f;
            _btnContinuar.interactable = true;
            _txtBtnContinuar.text = "CONTINUAR";

            AplicarTemaVisual();

            if (!instantaneo && isActiveAndEnabled && gameObject.activeInHierarchy)
            {
                StartCoroutine(AnimarFadeResumenFinal());
            }
            else
            {
                _resumenTextosCg.alpha = 1f;
            }
        }

        private IEnumerator AnimarFadeResumenFinal()
        {
            _resumenTextosCg.alpha = 0f;
            float elapsed = 0f;
            const float dur = 0.26f;
            while (elapsed < dur)
            {
                elapsed += Time.unscaledDeltaTime;
                _resumenTextosCg.alpha = Mathf.Clamp01(elapsed / dur);
                yield return null;
            }
            _resumenTextosCg.alpha = 1f;
        }

        private TarjetaNominadoUI BuscarTarjetaPorPosicion(int posicion)
        {
            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui != null && ui.columnaRoot.activeSelf && ui.posicionReal == posicion)
                {
                    return ui;
                }
            }
            return null;
        }

        private int ContarTarjetasActivas()
        {
            int c = 0;
            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                if (_tarjetasNominados[i] != null && _tarjetasNominados[i].columnaRoot.activeSelf) c++;
            }
            return c;
        }

        private static Color ObtenerColorBrilloPorPosicion(int pos) => pos switch
        {
            1 => ColorOroBrillo,
            2 => ColorPlataBrillo,
            3 => ColorBronceBrillo,
            _ => Color.clear
        };

        // =====================================================================
        // CONSTRUCCIÓN PROCEDURAL DEL MODAL (5 TARJETAS EN ESCENARIO + PODIO)
        // =====================================================================

        private void AsegurarUIConstruida()
        {
            if (_uiConstruida || canvasDestino == null) return;

            _modalRoot = new GameObject("PanelGalaGotyModal", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image));
            _modalRoot.transform.SetParent(canvasDestino.transform, false);
            EstirarRect(_modalRoot.GetComponent<RectTransform>());
            _modalCanvasGroup = _modalRoot.GetComponent<CanvasGroup>();
            _veloFondoImage = _modalRoot.GetComponent<UnityEngine.UI.Image>();
            _veloFondoImage.raycastTarget = true;

            GameObject panel = new GameObject("VentanaGalaGoty", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            panel.transform.SetParent(_modalRoot.transform, false);
            RectTransform pRt = panel.GetComponent<RectTransform>();
            EstirarRect(pRt);
            _panelPrincipalImage = panel.GetComponent<UnityEngine.UI.Image>();

            GameObject franja = new GameObject("FranjaSuperior", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            franja.transform.SetParent(panel.transform, false);
            RectTransform fRt = franja.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 1f);
            fRt.anchorMax = new Vector2(1f, 1f);
            fRt.pivot = new Vector2(0.5f, 1f);
            fRt.sizeDelta = new Vector2(0f, 5f);
            _franjaSuperiorImage = franja.GetComponent<UnityEngine.UI.Image>();
            _franjaSuperiorImage.raycastTarget = false;

            GameObject layoutObj = new GameObject("LayoutPrincipal", typeof(RectTransform), typeof(VerticalLayoutGroup));
            layoutObj.transform.SetParent(panel.transform, false);
            EstirarRect(layoutObj.GetComponent<RectTransform>(), 28f, 20f, 28f, 20f);
            VerticalLayoutGroup vlg = layoutObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 12f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // 1. Encabezado
            GameObject header = new GameObject("Encabezado", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            header.transform.SetParent(layoutObj.transform, false);
            LayoutElement headerLe = header.GetComponent<LayoutElement>();
            headerLe.minHeight = 68f;
            headerLe.preferredHeight = 68f;
            headerLe.flexibleHeight = 0f;
            VerticalLayoutGroup hVlg = header.GetComponent<VerticalLayoutGroup>();
            hVlg.spacing = 2f;
            hVlg.childControlWidth = true;
            hVlg.childControlHeight = true;
            hVlg.childForceExpandHeight = false;

            _migasPanText = CrearTexto(header.transform, "Migas", "CEREMONIA ANUAL  •  PREMIACIÓN DE LA INDUSTRIA", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _migasPanText.gameObject.AddComponent<LayoutElement>().preferredHeight = 16f;
            _tituloHeaderText = CrearTexto(header.transform, "Titulo", "GAME AWARDS 2000 — JUEGO DEL AÑO (GOTY)", 22f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
            _subtituloHeaderText = CrearTexto(header.transform, "Subtitulo", "", 12.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _subtituloHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            GameObject div = new GameObject("Divisoria", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            div.transform.SetParent(layoutObj.transform, false);
            LayoutElement divLe = div.GetComponent<LayoutElement>();
            divLe.minHeight = 2f;
            divLe.preferredHeight = 2f;
            divLe.flexibleHeight = 0f;
            _lineaDivisoriaHeader = div.GetComponent<UnityEngine.UI.Image>();
            _lineaDivisoriaHeader.raycastTarget = false;

            // 2. Escenario horizontal de 5 Tarjetas de Nominados (con zona superior de trofeo en cada columna)
            GameObject escenario = new GameObject("EscenarioCincoNominados", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            escenario.transform.SetParent(layoutObj.transform, false);
            LayoutElement escLe = escenario.GetComponent<LayoutElement>();
            escLe.minHeight = 360f;
            escLe.preferredHeight = 400f;
            escLe.flexibleHeight = 1f;
            HorizontalLayoutGroup eHlg = escenario.GetComponent<HorizontalLayoutGroup>();
            eHlg.padding = new RectOffset(4, 4, 4, 8);
            eHlg.spacing = 14f;
            eHlg.childAlignment = TextAnchor.MiddleCenter;
            eHlg.childControlWidth = true;
            eHlg.childControlHeight = true;
            eHlg.childForceExpandWidth = true;
            eHlg.childForceExpandHeight = true;

            for (int i = 0; i < 5; i++)
            {
                _tarjetasNominados[i] = CrearColumnaNominado(escenario.transform, i);
            }

            // 3. Panel inferior: Ganador + Recompensas + Botones (Saltar Animación / Continuar)
            _panelInferiorObj = new GameObject("PanelResumenYAcciones", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            _panelInferiorObj.transform.SetParent(layoutObj.transform, false);
            LayoutElement infLe = _panelInferiorObj.GetComponent<LayoutElement>();
            infLe.minHeight = 104f;
            infLe.preferredHeight = 104f;
            infLe.flexibleHeight = 0f;
            _panelInferiorBg = _panelInferiorObj.GetComponent<UnityEngine.UI.Image>();

            HorizontalLayoutGroup gHlg = _panelInferiorObj.GetComponent<HorizontalLayoutGroup>();
            gHlg.padding = new RectOffset(0, 16, 0, 0);
            gHlg.spacing = 12f;
            gHlg.childAlignment = TextAnchor.MiddleCenter;
            gHlg.childControlWidth = true;
            gHlg.childControlHeight = true;
            gHlg.childForceExpandWidth = false;
            gHlg.childForceExpandHeight = true;

            GameObject franjaG = new GameObject("FranjaResumen", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            franjaG.transform.SetParent(_panelInferiorObj.transform, false);
            franjaG.GetComponent<LayoutElement>().preferredWidth = 7f;
            _franjaInferiorIzq = franjaG.GetComponent<UnityEngine.UI.Image>();
            _franjaInferiorIzq.raycastTarget = false;

            GameObject infoResumen = new GameObject("InfoResumen", typeof(RectTransform), typeof(CanvasGroup), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            infoResumen.transform.SetParent(_panelInferiorObj.transform, false);
            infoResumen.GetComponent<LayoutElement>().flexibleWidth = 1f;
            _resumenTextosCg = infoResumen.GetComponent<CanvasGroup>();
            VerticalLayoutGroup igVlg = infoResumen.GetComponent<VerticalLayoutGroup>();
            igVlg.padding = new RectOffset(4, 4, 8, 8);
            igVlg.spacing = 3f;
            igVlg.childAlignment = TextAnchor.MiddleLeft;
            igVlg.childControlWidth = true;
            igVlg.childControlHeight = true;

            _etiquetaResumenText = CrearTexto(infoResumen.transform, "EtiquetaResumen", "", 11f, FontStyles.Bold, TextAlignmentOptions.Left);
            _nombreGanadorText = CrearTexto(infoResumen.transform, "NombreGanador", "", 16f, FontStyles.Bold, TextAlignmentOptions.Left);
            _recompensasText = CrearTexto(infoResumen.transform, "ResumenRecompensas", "", 11.5f, FontStyles.Normal, TextAlignmentOptions.Left);
            _recompensasText.textWrappingMode = TextWrappingModes.Normal;

            // Contenedor de botones a la derecha
            GameObject botonesBox = new GameObject("BotonesAccion", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            botonesBox.transform.SetParent(_panelInferiorObj.transform, false);
            _botonesBoxLayout = botonesBox.GetComponent<LayoutElement>();
            _botonesBoxLayout.preferredWidth = 340f;
            HorizontalLayoutGroup bHlg = botonesBox.GetComponent<HorizontalLayoutGroup>();
            bHlg.spacing = 10f;
            bHlg.childAlignment = TextAnchor.MiddleRight;
            bHlg.childControlWidth = true;
            bHlg.childControlHeight = false;
            bHlg.childForceExpandWidth = false;
            bHlg.childForceExpandHeight = false;

            CrearBoton(botonesBox.transform, "BtnSaltarAnimacion", "SALTAR ANIMACIÓN", 11.5f, FontStyles.Bold,
                out _btnSaltarAnimacion, out _bgBtnSaltar, out _txtBtnSaltar);
            LayoutElement skipLe = _btnSaltarAnimacion.gameObject.AddComponent<LayoutElement>();
            skipLe.preferredWidth = 160f;
            skipLe.preferredHeight = 44f;
            _btnSaltarAnimacion.onClick.AddListener(SaltarAnimacion);

            CrearBoton(botonesBox.transform, "BtnWorldPremiereGoty", "WORLD PREMIERE", 11.5f, FontStyles.Bold,
                out _btnWorldPremiere, out _bgBtnWorldPremiere, out _txtBtnWorldPremiere);
            LayoutElement wpLe = _btnWorldPremiere.gameObject.AddComponent<LayoutElement>();
            wpLe.preferredWidth = 230f;
            wpLe.preferredHeight = 46f;
            _btnWorldPremiere.onClick.AddListener(OnClickWorldPremiereGoty);
            _btnWorldPremiere.gameObject.SetActive(false);

            CrearBoton(botonesBox.transform, "BtnContinuarGoty", "CONTINUAR", 13.5f, FontStyles.Bold,
                out _btnContinuar, out _bgBtnContinuar, out _txtBtnContinuar);
            LayoutElement contLe = _btnContinuar.gameObject.AddComponent<LayoutElement>();
            contLe.preferredWidth = 168f;
            contLe.preferredHeight = 46f;
            _btnContinuar.onClick.AddListener(CerrarYReanudar);

            _modalRoot.SetActive(false);
            _uiConstruida = true;
        }

        private TarjetaNominadoUI CrearColumnaNominado(Transform parent, int idx)
        {
            GameObject col = new GameObject($"ColumnaNominado_{idx + 1}", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            VerticalLayoutGroup cVlg = col.GetComponent<VerticalLayoutGroup>();
            cVlg.spacing = 10f;
            cVlg.childAlignment = TextAnchor.UpperCenter;
            cVlg.childControlWidth = true;
            cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true;
            cVlg.childForceExpandHeight = false;

            // --- A) ZONA SUPERIOR: TROFEO / MEDALLA + ETIQUETA DE POSICIÓN ---
            GameObject zonaCorona = new GameObject("ZonaCoronaPodio", typeof(RectTransform), typeof(LayoutElement));
            zonaCorona.transform.SetParent(col.transform, false);
            LayoutElement zcLe = zonaCorona.GetComponent<LayoutElement>();
            zcLe.preferredHeight = 96f;
            zcLe.minHeight = 96f;
            zcLe.flexibleHeight = 0f;

            GameObject corona = new GameObject("CoronaContenido", typeof(RectTransform), typeof(CanvasGroup));
            corona.transform.SetParent(zonaCorona.transform, false);
            RectTransform coronaRt = corona.GetComponent<RectTransform>();
            EstirarRect(coronaRt);
            CanvasGroup coronaCg = corona.GetComponent<CanvasGroup>();

            // Brillo radial detrás del trofeo
            GameObject brilloTrofeoObj = new GameObject("BrilloTrofeo", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            brilloTrofeoObj.transform.SetParent(corona.transform, false);
            RectTransform btRt = brilloTrofeoObj.GetComponent<RectTransform>();
            btRt.anchorMin = new Vector2(0.5f, 0.64f);
            btRt.anchorMax = new Vector2(0.5f, 0.64f);
            btRt.pivot = new Vector2(0.5f, 0.5f);
            btRt.sizeDelta = new Vector2(72f, 72f);
            UnityEngine.UI.Image brilloTrofeoImg = brilloTrofeoObj.GetComponent<UnityEngine.UI.Image>();
            brilloTrofeoImg.sprite = _spriteBrilloRadial;
            brilloTrofeoImg.raycastTarget = false;

            // Icono procedural de trofeo (Oro / Plata / Bronce)
            GameObject iconoTrofeoObj = new GameObject("IconoTrofeo", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            iconoTrofeoObj.transform.SetParent(corona.transform, false);
            RectTransform itRt = iconoTrofeoObj.GetComponent<RectTransform>();
            itRt.anchorMin = new Vector2(0.5f, 0.64f);
            itRt.anchorMax = new Vector2(0.5f, 0.64f);
            itRt.pivot = new Vector2(0.5f, 0.5f);
            itRt.sizeDelta = new Vector2(48f, 48f);
            UnityEngine.UI.Image iconoTrofeoImg = iconoTrofeoObj.GetComponent<UnityEngine.UI.Image>();
            iconoTrofeoImg.sprite = _spriteTrofeo;
            iconoTrofeoImg.preserveAspect = true;
            iconoTrofeoImg.raycastTarget = false;

            // Etiqueta de posición debajo del trofeo ("1.º LUGAR — GOTY", "2.º LUGAR", "3.º LUGAR", "4.º LUGAR", "5.º LUGAR")
            GameObject etqPill = new GameObject("EtiquetaPosicionPill", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            etqPill.transform.SetParent(corona.transform, false);
            RectTransform epRt = etqPill.GetComponent<RectTransform>();
            epRt.anchorMin = new Vector2(0.05f, 0f);
            epRt.anchorMax = new Vector2(0.95f, 0f);
            epRt.pivot = new Vector2(0.5f, 0f);
            epRt.anchoredPosition = new Vector2(0f, 2f);
            epRt.sizeDelta = new Vector2(0f, 24f);
            UnityEngine.UI.Image etqBg = etqPill.GetComponent<UnityEngine.UI.Image>();
            etqBg.raycastTarget = false;

            TextMeshProUGUI etqTxt = CrearTexto(etqPill.transform, "EtiquetaPosicionText", "3.º LUGAR", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(etqTxt.rectTransform, 4f, 0f, 4f, 0f);

            // --- B) CONTENEDOR DE TARJETA (PERMITIENDO ESCALA SIN ROMPER LAYOUT) ---
            GameObject cardSlot = new GameObject("ContenedorTarjeta", typeof(RectTransform), typeof(LayoutElement));
            cardSlot.transform.SetParent(col.transform, false);
            LayoutElement csLe = cardSlot.GetComponent<LayoutElement>();
            csLe.minHeight = 260f;
            csLe.preferredHeight = 290f;
            csLe.flexibleHeight = 1f;

            // Halo exterior detrás de la tarjeta (para brillo de Bronce / Plata / Oro)
            GameObject cardGlow = new GameObject("BrilloTarjeta", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            cardGlow.transform.SetParent(cardSlot.transform, false);
            RectTransform cgRt = cardGlow.GetComponent<RectTransform>();
            EstirarRect(cgRt, -10f, -10f, -10f, -10f);
            UnityEngine.UI.Image cardGlowImg = cardGlow.GetComponent<UnityEngine.UI.Image>();
            cardGlowImg.sprite = _spriteBrilloRadial;
            cardGlowImg.raycastTarget = false;
            cardGlowImg.enabled = false;

            // Tarjeta principal
            GameObject card = new GameObject($"TarjetaNominado_{idx + 1}", typeof(RectTransform), typeof(CanvasGroup), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Outline));
            card.transform.SetParent(cardSlot.transform, false);
            RectTransform cardRt = card.GetComponent<RectTransform>();
            EstirarRect(cardRt);
            CanvasGroup cardCg = card.GetComponent<CanvasGroup>();
            UnityEngine.UI.Image cardBg = card.GetComponent<UnityEngine.UI.Image>();
            UnityEngine.UI.Outline outline = card.GetComponent<UnityEngine.UI.Outline>();
            outline.effectDistance = new Vector2(2f, -2f);
            outline.enabled = false;

            // Franja superior de acento en la tarjeta
            GameObject franjaTop = new GameObject("FranjaTarjeta", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            franjaTop.transform.SetParent(card.transform, false);
            RectTransform ftRt = franjaTop.GetComponent<RectTransform>();
            ftRt.anchorMin = new Vector2(0f, 1f);
            ftRt.anchorMax = new Vector2(1f, 1f);
            ftRt.pivot = new Vector2(0.5f, 1f);
            ftRt.sizeDelta = new Vector2(0f, 5f);
            UnityEngine.UI.Image franjaImg = franjaTop.GetComponent<UnityEngine.UI.Image>();
            franjaImg.raycastTarget = false;

            // Contenido vertical de la tarjeta
            GameObject inner = new GameObject("ContenidoTarjeta", typeof(RectTransform), typeof(VerticalLayoutGroup));
            inner.transform.SetParent(card.transform, false);
            EstirarRect(inner.GetComponent<RectTransform>(), 12f, 14f, 12f, 12f);
            VerticalLayoutGroup inVlg = inner.GetComponent<VerticalLayoutGroup>();
            inVlg.spacing = 8f;
            inVlg.childAlignment = TextAnchor.UpperCenter;
            inVlg.childControlWidth = true;
            inVlg.childControlHeight = true;
            inVlg.childForceExpandWidth = true;
            inVlg.childForceExpandHeight = false;

            // Badge superior (NOMINADO / TU ESTUDIO)
            GameObject badgeEstObj = new GameObject("BadgeJugador", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            badgeEstObj.transform.SetParent(inner.transform, false);
            badgeEstObj.GetComponent<LayoutElement>().preferredHeight = 22f;
            UnityEngine.UI.Image badgeJugBg = badgeEstObj.GetComponent<UnityEngine.UI.Image>();
            badgeJugBg.raycastTarget = false;
            TextMeshProUGUI badgeJugTxt = CrearTexto(badgeEstObj.transform, "Texto", "NOMINADO", 10.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(badgeJugTxt.rectTransform, 4f, 0f, 4f, 0f);

            // Caja centrada de Nota General (0–100)
            GameObject notaRow = new GameObject("FilaNota", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            notaRow.transform.SetParent(inner.transform, false);
            notaRow.GetComponent<LayoutElement>().preferredHeight = 62f;
            HorizontalLayoutGroup nrHlg = notaRow.GetComponent<HorizontalLayoutGroup>();
            nrHlg.childAlignment = TextAnchor.MiddleCenter;
            nrHlg.childControlWidth = false;
            nrHlg.childControlHeight = false;

            GameObject badgeNota = new GameObject("BadgeNota", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            badgeNota.transform.SetParent(notaRow.transform, false);
            badgeNota.GetComponent<RectTransform>().sizeDelta = new Vector2(72f, 58f);
            UnityEngine.UI.Image badgeNotaBg = badgeNota.GetComponent<UnityEngine.UI.Image>();
            badgeNotaBg.raycastTarget = false;

            TextMeshProUGUI notaTxt = CrearTexto(badgeNota.transform, "Nota", "95", 26f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform ntRt = notaTxt.rectTransform;
            ntRt.anchorMin = new Vector2(0f, 0.24f);
            ntRt.anchorMax = new Vector2(1f, 1f);
            ntRt.offsetMin = Vector2.zero;
            ntRt.offsetMax = Vector2.zero;

            TextMeshProUGUI notaSubTxt = CrearTexto(badgeNota.transform, "SobreCien", "/ 100", 10f, FontStyles.Bold, TextAlignmentOptions.Center);
            RectTransform nsRt = notaSubTxt.rectTransform;
            nsRt.anchorMin = new Vector2(0f, 0f);
            nsRt.anchorMax = new Vector2(1f, 0.30f);
            nsRt.offsetMin = Vector2.zero;
            nsRt.offsetMax = Vector2.zero;

            // Nombre del Juego (con ajuste automático hasta 3 líneas)
            TextMeshProUGUI nomTxt = CrearTexto(inner.transform, "NombreJuego", "Título del Juego", 15f, FontStyles.Bold, TextAlignmentOptions.Center);
            nomTxt.textWrappingMode = TextWrappingModes.Normal;
            nomTxt.overflowMode = TextOverflowModes.Ellipsis;
            nomTxt.enableAutoSizing = true;
            nomTxt.fontSizeMin = 11f;
            nomTxt.fontSizeMax = 15f;
            LayoutElement nomLe = nomTxt.gameObject.AddComponent<LayoutElement>();
            nomLe.minHeight = 46f;
            nomLe.preferredHeight = 56f;
            nomLe.flexibleHeight = 1f;

            // Separador sutil
            GameObject sep = new GameObject("Separador", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(LayoutElement));
            sep.transform.SetParent(inner.transform, false);
            sep.GetComponent<LayoutElement>().preferredHeight = 1.5f;
            UnityEngine.UI.Image sepImg = sep.GetComponent<UnityEngine.UI.Image>();
            sepImg.raycastTarget = false;

            // Estudio / Desarrolladora
            TextMeshProUGUI estTxt = CrearTexto(inner.transform, "Estudio", "Desarrolladora", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            estTxt.textWrappingMode = TextWrappingModes.Normal;
            estTxt.overflowMode = TextOverflowModes.Ellipsis;
            estTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            // Plataforma principal
            TextMeshProUGUI platTxt = CrearTexto(inner.transform, "Plataforma", "Plataforma", 11f, FontStyles.Normal, TextAlignmentOptions.Center);
            platTxt.textWrappingMode = TextWrappingModes.Normal;
            platTxt.overflowMode = TextOverflowModes.Ellipsis;
            platTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

            // Impacto comercial (copias vendidas)
            TextMeshProUGUI copTxt = CrearTexto(inner.transform, "Copias", "0 copias", 10.5f, FontStyles.Normal, TextAlignmentOptions.Center);
            copTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            return new TarjetaNominadoUI
            {
                columnaRoot = col,
                coronaObj = corona,
                coronaCanvasGroup = coronaCg,
                coronaRect = coronaRt,
                brilloTrofeoImage = brilloTrofeoImg,
                iconoTrofeoImage = iconoTrofeoImg,
                etiquetaPosBg = etqBg,
                etiquetaPosText = etqTxt,
                tarjetaRect = cardRt,
                tarjetaCanvasGroup = cardCg,
                brilloTarjetaImage = cardGlowImg,
                fondo = cardBg,
                borde = outline,
                franjaSuperior = franjaImg,
                badgeJugadorBg = badgeJugBg,
                badgeJugadorText = badgeJugTxt,
                badgeNotaBg = badgeNotaBg,
                notaText = notaTxt,
                notaSobreCienText = notaSubTxt,
                nombreJuegoText = nomTxt,
                separadorInterno = sepImg,
                estudioText = estTxt,
                plataformaText = platTxt,
                copiasText = copTxt
            };
        }

        // =====================================================================
        // GENERACIÓN PROCEDURAL DE ICONO DE TROFEO Y BRILLO RADIAL
        // =====================================================================

        private static void AsegurarSpritesProcedurales()
        {
            if (_spriteTrofeo == null)
            {
                _spriteTrofeo = CrearSpriteTrofeoProcedural();
            }
            if (_spriteBrilloRadial == null)
            {
                _spriteBrilloRadial = CrearSpriteBrilloRadialProcedural();
            }
        }

        private static Sprite CrearSpriteTrofeoProcedural()
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                // ny en [0..1], 0 abajo, 1 arriba
                float ny = (y + 0.5f) / size;
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size;
                    float dx = nx - 0.5f;
                    float adx = Mathf.Abs(dx);

                    bool dentro = false;

                    // 1. Borde superior de la copa (labio)
                    if (ny >= 0.84f && ny <= 0.91f && adx <= 0.28f)
                    {
                        dentro = true;
                    }
                    // 2. Cuerpo de la copa (curva suave hacia el tallo)
                    else if (ny >= 0.44f && ny < 0.84f)
                    {
                        float t = (ny - 0.44f) / 0.40f; // 0 en fondo de copa, 1 en borde
                        float radio = Mathf.Lerp(0.09f, 0.25f, Mathf.Pow(t, 0.65f));
                        if (adx <= radio) dentro = true;
                    }
                    // 3. Asas laterales (izquierda y derecha)
                    if (!dentro && ny >= 0.55f && ny <= 0.83f && adx >= 0.21f && adx <= 0.41f)
                    {
                        float cy = 0.70f;
                        float cx = 0.26f;
                        float rx = (adx - cx) / 0.14f;
                        float ry = (ny - cy) / 0.13f;
                        float dist = Mathf.Sqrt(rx * rx + ry * ry);
                        if (dist >= 0.62f && dist <= 1.02f) dentro = true;
                    }
                    // 4. Anillo bajo la copa y tallo vertical
                    if (!dentro && ny >= 0.37f && ny < 0.44f && adx <= 0.11f)
                    {
                        dentro = true;
                    }
                    else if (!dentro && ny >= 0.21f && ny < 0.37f && adx <= 0.06f)
                    {
                        dentro = true;
                    }
                    // 5. Base escalonada (pedestal)
                    else if (!dentro && ny >= 0.14f && ny < 0.21f && adx <= 0.17f)
                    {
                        dentro = true;
                    }
                    else if (!dentro && ny >= 0.07f && ny < 0.14f && adx <= 0.26f)
                    {
                        dentro = true;
                    }

                    if (dentro)
                    {
                        // Sombreado metálico direccional (brillo en zona izquierda-central)
                        float spec = Mathf.Clamp01(1f - Mathf.Abs(dx + 0.08f) * 3.2f);
                        float shade = Mathf.Lerp(0.70f, 1.0f, spec * 0.75f + ny * 0.25f);
                        pixels[y * size + x] = new Color(shade, shade, shade, 1f);
                    }
                    else
                    {
                        pixels[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CrearSpriteBrilloRadialProcedural()
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                float dy = ((y + 0.5f) / size - 0.5f) * 2f;
                for (int x = 0; x < size; x++)
                {
                    float dx = ((x + 0.5f) / size - 0.5f) * 2f;
                    float r = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    float a = Mathf.Pow(1f - r, 2.2f);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        // =====================================================================
        // APLICACIÓN DE TEMA VISUAL (COMPATIBLE CON AMBOS TEMAS 60-30-10)
        // =====================================================================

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

            for (int i = 0; i < _tarjetasNominados.Length; i++)
            {
                TarjetaNominadoUI ui = _tarjetasNominados[i];
                if (ui == null) continue;

                ui.fondo.color = ui.esDelJugador ? p.cardUnlockedHoverBg : p.cardUnlockedBg;
                ui.nombreJuegoText.color = p.cardUnlockedTitleText;
                ui.separadorInterno.color = p.headerDividerColor;
                ui.estudioText.color = p.cardUnlockedTitleText;
                ui.plataformaText.color = p.cardUnlockedDescText;
                ui.copiasText.color = p.cardUnlockedDescText;

                if (ui.esDelJugador)
                {
                    ui.badgeJugadorBg.color = ColorJugadorBadgeBg;
                    ui.badgeJugadorText.color = Color.white;
                }
                else
                {
                    ui.badgeJugadorBg.color = p.footerBackBtnBg;
                    ui.badgeJugadorText.color = p.cardUnlockedDescText;
                }

                // Refrescar etiqueta discreta de 4.º / 5.º lugar si ya fue revelada
                if (ui.posicionRevelada && ui.posicionReal >= 4)
                {
                    ui.etiquetaPosBg.color = p.footerBackBtnBg;
                    ui.etiquetaPosText.color = p.cardUnlockedDescText;
                }
            }

            _panelInferiorBg.color = p.cardUnlockedBg;
            bool esResumen = _faseActual == FaseGalaGoty.ResumenYCierre;
            bool fondoClaro = (p.cardUnlockedBg.r * 0.299f + p.cardUnlockedBg.g * 0.587f + p.cardUnlockedBg.b * 0.114f) > 0.55f;
            Color acentoFranja = p.topAccentStripColor;
            Color acentoTexto = p.topAccentStripColor;
            if (esResumen && _resultadoActual != null)
            {
                acentoFranja = _resultadoActual.recompensasJugador.medallaObtenida switch
                {
                    MedallaGoty.Oro    => ColorOro,
                    MedallaGoty.Plata  => ColorPlata,
                    MedallaGoty.Bronce => ColorBronce,
                    _                  => ColorOro
                };
                acentoTexto = _resultadoActual.recompensasJugador.medallaObtenida switch
                {
                    MedallaGoty.Oro    => fondoClaro ? ColorOroTextoClaroTema : ColorOro,
                    MedallaGoty.Plata  => fondoClaro ? ColorPlataTextoClaroTema : ColorPlata,
                    MedallaGoty.Bronce => fondoClaro ? ColorBronceTextoClaroTema : ColorBronce,
                    _                  => fondoClaro ? ColorOroTextoClaroTema : ColorOro
                };
            }
            _franjaInferiorIzq.color = acentoFranja;
            _etiquetaResumenText.color = esResumen ? acentoTexto : p.topAccentStripColor;
            _nombreGanadorText.color = p.cardUnlockedTitleText;
            _recompensasText.color = p.cardUnlockedDescText;

            // Botón Saltar Animación (estilo secundario)
            AplicarEstiloBoton(_btnSaltarAnimacion, _bgBtnSaltar, _txtBtnSaltar,
                p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

            // Botón World Premiere (dorado destacado)
            if (_btnWorldPremiere != null)
            {
                AplicarEstiloBoton(_btnWorldPremiere, _bgBtnWorldPremiere, _txtBtnWorldPremiere,
                    ColorOro, Color.Lerp(ColorOro, Color.white, 0.18f), Color.Lerp(ColorOro, Color.black, 0.15f), ColorOroTextoOscuro);
            }

            // Botón Continuar (estilo principal)
            AplicarEstiloBoton(_btnContinuar, _bgBtnContinuar, _txtBtnContinuar,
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
                cb.disabledColor = new Color(normal.r, normal.g, normal.b, 0.35f);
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
