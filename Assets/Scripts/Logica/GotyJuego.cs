using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    // =========================================================================
    // PUENTE DE ANUNCIOS GLOBALES (PREPARADO PARA EL FUTURO SISTEMA DE ANUNCIOS)
    // =========================================================================

    public enum TipoAnuncioEvento
    {
        GalaGoty = 0,
        PremiacionEspecial = 1,
        LanzamientoJuego = 2
    }

    /// <summary>
    /// Estructura genérica de anuncio/evento del calendario (GOTY, premiaciones, lanzamientos).
    /// Permite que un futuro gestor de anuncios central intercepte y muestre el evento marcando consumido = true.
    /// </summary>
    [Serializable]
    public class DatosAnuncioJuego
    {
        public TipoAnuncioEvento tipo;
        public string titulo = "";
        public string subtitulo = "";
        public FechaCalendario fecha;
        public int ano;
        public bool requierePausaTiempo = true;
        public ResultadoGalaGoty datosGoty;
        [NonSerialized] public bool consumidoPorGestorAnuncios;
    }

    // =========================================================================
    // MODELOS POO DE CANDIDATOS, GALA Y TROFEOS INDEPENDIENTES
    // =========================================================================

    [Serializable]
    public class CandidatoGoty
    {
        public string nombreJuego = "";
        public string nombreEstudio = "";
        public string plataformaPrincipal = "";
        public int anoLanzamiento = 2000;
        [Range(0, 100)] public int notaGeneral = 70;
        public long copiasVendidas = 0L;
        public bool esDelJugador = false;
        public string idGenero = "";
        public string idTematica = "";

        [NonSerialized] public VideoJuegos.DatosProyectoVideojuego proyectoJugador;

        public CandidatoGoty() { }

        public CandidatoGoty(
            string nombreJuego,
            string nombreEstudio,
            string plataformaPrincipal,
            int anoLanzamiento,
            int notaGeneral,
            long copiasVendidas,
            bool esDelJugador = false,
            string idGenero = "",
            string idTematica = "")
        {
            this.nombreJuego = nombreJuego;
            this.nombreEstudio = nombreEstudio;
            this.plataformaPrincipal = plataformaPrincipal;
            this.anoLanzamiento = anoLanzamiento;
            this.notaGeneral = Mathf.Clamp(notaGeneral, 0, 100);
            this.copiasVendidas = Math.Max(0L, copiasVendidas);
            this.esDelJugador = esDelJugador;
            this.idGenero = idGenero;
            this.idTematica = idTematica;
        }
    }

    /// <summary>
    /// Trofeo independiente obtenido por el estudio al ganar el Juego del Año (GOTY).
    /// Listo para conectarse a una futura sección dedicada de vitrina/trofeos del estudio.
    /// </summary>
    [Serializable]
    public class TrofeoGotyEstudio
    {
        public int ano = 2000;
        public string categoria = "Juego del Año (GOTY)";
        public string nombreJuego = "";
        public int notaGeneral = 0;
        public long copiasVendidasAlGanar = 0L;
        public string plataformaPrincipal = "";
        public string fechaObtencion = "";
    }

    [Serializable]
    public class DatosPersistenciaGoty
    {
        public int totalNominacionesJugador = 0;
        public List<int> anosCelebrados = new List<int>();
        public List<TrofeoGotyEstudio> trofeosGoty = new List<TrofeoGotyEstudio>();
    }

    /// <summary>
    /// Sección lógica independiente de Trofeos GOTY del estudio (persistible por ranura de partida).
    /// </summary>
    [Serializable]
    public class HistorialTrofeosGoty
    {
        [SerializeField] private int totalNominacionesJugador = 0;
        [SerializeField] private List<int> anosCelebrados = new List<int>();
        [SerializeField] private List<TrofeoGotyEstudio> trofeosGoty = new List<TrofeoGotyEstudio>();

        public int TotalNominacionesJugador => totalNominacionesJugador;
        public int TotalTrofeosGoty => trofeosGoty != null ? trofeosGoty.Count : 0;
        public IReadOnlyList<TrofeoGotyEstudio> TrofeosGoty => trofeosGoty;
        public IReadOnlyList<int> AnosCelebrados => anosCelebrados;

        public void ReiniciarParaNuevaPartida()
        {
            totalNominacionesJugador = 0;
            if (anosCelebrados == null) anosCelebrados = new List<int>();
            else anosCelebrados.Clear();
            if (trofeosGoty == null) trofeosGoty = new List<TrofeoGotyEstudio>();
            else trofeosGoty.Clear();
        }

        public bool YaSeCelebroAno(int ano)
        {
            return anosCelebrados != null && anosCelebrados.Contains(ano);
        }

        public void MarcarAnoCelebrado(int ano)
        {
            if (anosCelebrados == null) anosCelebrados = new List<int>();
            if (!anosCelebrados.Contains(ano)) anosCelebrados.Add(ano);
        }

        public void RegistrarNominaciones(int cantidad)
        {
            totalNominacionesJugador += Mathf.Max(0, cantidad);
        }

        public TrofeoGotyEstudio RegistrarTrofeo(CandidatoGoty ganador, FechaCalendario fecha)
        {
            if (ganador == null) return null;
            if (trofeosGoty == null) trofeosGoty = new List<TrofeoGotyEstudio>();

            // Evitar duplicar trofeo para el mismo año
            for (int i = 0; i < trofeosGoty.Count; i++)
            {
                if (trofeosGoty[i] != null && trofeosGoty[i].ano == ganador.anoLanzamiento)
                {
                    return trofeosGoty[i];
                }
            }

            TrofeoGotyEstudio trofeo = new TrofeoGotyEstudio
            {
                ano = ganador.anoLanzamiento,
                categoria = "Juego del Año (GOTY)",
                nombreJuego = ganador.nombreJuego,
                notaGeneral = ganador.notaGeneral,
                copiasVendidasAlGanar = ganador.copiasVendidas,
                plataformaPrincipal = ganador.plataformaPrincipal,
                fechaObtencion = fecha.FormatearDDMMYYYY()
            };
            trofeosGoty.Add(trofeo);
            return trofeo;
        }

        public DatosPersistenciaGoty ExportarDatos()
        {
            return new DatosPersistenciaGoty
            {
                totalNominacionesJugador = totalNominacionesJugador,
                anosCelebrados = anosCelebrados != null ? new List<int>(anosCelebrados) : new List<int>(),
                trofeosGoty = trofeosGoty != null ? new List<TrofeoGotyEstudio>(trofeosGoty) : new List<TrofeoGotyEstudio>()
            };
        }

        public void ImportarDatos(DatosPersistenciaGoty datos)
        {
            ReiniciarParaNuevaPartida();
            if (datos == null) return;

            totalNominacionesJugador = Mathf.Max(0, datos.totalNominacionesJugador);
            if (datos.anosCelebrados != null) anosCelebrados.AddRange(datos.anosCelebrados);
            if (datos.trofeosGoty != null) trofeosGoty.AddRange(datos.trofeosGoty);
        }
    }

    [Serializable]
    public struct ResultadoRecompensasGoty
    {
        public bool jugadorFueNominado;
        public bool jugadorGanoGoty;
        public int cantidadNominacionesJugador;
        public string nombreJuegoJugadorDestacado;
        public long bonoFansEstudio;
        public long copiasRepunteVentas;
        public float ingresosRepunteUSD;
        public bool edicionGotyActivada;
        public bool recompensasAplicadas;
        public string resumenTexto;
    }

    [Serializable]
    public class ResultadoGalaGoty
    {
        public int ano = 2000;
        public FechaCalendario fechaGala;
        public List<CandidatoGoty> nominadosTop5 = new List<CandidatoGoty>();
        public CandidatoGoty ganador;
        public bool huboEmpateResueltoPorVentas;
        public ResultadoRecompensasGoty recompensasJugador;
        public TrofeoGotyEstudio trofeoOtorgado;
    }

    // =========================================================================
    // GESTOR PRINCIPAL DE LOS GAME AWARDS (GOTY)
    // =========================================================================

    /// <summary>
    /// Administra los Game Awards anuales (Juego del Año - GOTY):
    /// - Se celebra automáticamente cada 10 de diciembre (Mes 12, Día 10).
    /// - Reúne los juegos históricos de ese año + los juegos lanzados por el estudio del jugador ese mismo año,
    ///   ordena por Nota General (0–100) con desempate por copias vendidas / impacto comercial y selecciona el Top 5.
    /// - Otorga recompensas reales en partida:
    ///   * Solo Nominado: +5% fans del estudio (mín. +5,000) y pequeño repunte de ventas (+15%).
    ///   * Ganador GOTY: Trofeo guardado en HistorialTrofeosGoty, +15% fans (mín. +25,000) e impulso "Edición GOTY" (+40% ventas).
    /// - Emite un DatosAnuncioJuego (puente para el futuro sistema de anuncios) y abre InterfazGalaGoty.
    /// </summary>
    public class GotyJuego : MonoBehaviour
    {
        public const int MesGalaAnual = 12;
        public const int DiaGalaAnual = 10;
        public const int CantidadNominados = 5;

        // Recompensas de Fans del Estudio
        public const float PorcentajeFansNominado = 0.05f;
        public const long MinimoFansNominado = 5_000L;
        public const float PorcentajeFansGanador = 0.15f;
        public const long MinimoFansGanador = 25_000L;

        // Repunte de ventas e "Edición GOTY"
        public const float FactorRepunteVentasNominado = 0.15f;
        public const long MinimoCopiasRepunteNominado = 30_000L;
        public const float FactorImpulsoEdicionGoty = 0.40f;
        public const long MinimoCopiasEdicionGoty = 150_000L;

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private InterfazGalaGoty interfazGalaGoty;

        [Header("Trofeos e Historial de Galas (Independiente por Partida)")]
        [SerializeField] private HistorialTrofeosGoty historialTrofeos = new HistorialTrofeosGoty();

        private ResultadoGalaGoty _ultimaGala;
        private static Dictionary<int, List<CandidatoGoty>> _catalogoHistoricoCache;

        public HistorialTrofeosGoty HistorialTrofeos => historialTrofeos ?? (historialTrofeos = new HistorialTrofeosGoty());
        public ResultadoGalaGoty UltimaGala => _ultimaGala;

        /// <summary>Hook preparado para el futuro sistema central de anuncios (GOTY, premiaciones, lanzamientos).</summary>
        public event Action<DatosAnuncioJuego> OnAnuncioGenerado;
        public event Action<ResultadoGalaGoty> OnGalaGotyCelebrada;
        public event Action<TrofeoGotyEstudio> OnTrofeoGotyObtenido;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }
        }

        private void OnDisable()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
        }

        private void ResolverReferencias()
        {
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            }
            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
            if (interfazGalaGoty == null)
            {
                interfazGalaGoty = GetComponent<InterfazGalaGoty>() ?? FindAnyObjectByType<InterfazGalaGoty>(FindObjectsInactive.Include);
            }
        }

        public void ReiniciarParaNuevaPartida()
        {
            HistorialTrofeos.ReiniciarParaNuevaPartida();
            _ultimaGala = null;
            if (interfazGalaGoty != null && interfazGalaGoty.EstaAbierto)
            {
                interfazGalaGoty.CerrarSinRecompensas();
            }
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (month != MesGalaAnual || day < DiaGalaAnual)
            {
                return;
            }

            if (HistorialTrofeos.YaSeCelebroAno(year))
            {
                return;
            }

            // Solo celebrar si el gameplay está activo (nunca en Menú Principal)
            bool gameplayActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            if (!gameplayActivo)
            {
                return;
            }

            CelebrarGalaAnual(year, new FechaCalendario(day, month, year), abrirModalAutomaticamente: true);
        }

        // =====================================================================
        // SELECCIÓN DE TOP 5 NOMINADOS, CRITERIO DE VICTORIA Y DESEMPATE
        // =====================================================================

        /// <summary>
        /// Evalúa los candidatos del año indicado (históricos + juegos lanzados por el jugador en ese año),
        /// selecciona el Top 5 ordenado por Nota General descendente (y desempate por copias vendidas),
        /// calcula recompensas y opcionalmente dispara el anuncio / modal de la gala.
        /// </summary>
        public ResultadoGalaGoty CelebrarGalaAnual(
            int ano,
            FechaCalendario? fechaOpcional = null,
            bool abrirModalAutomaticamente = true,
            IEnumerable<CandidatoGoty> juegosJugadorExtra = null)
        {
            ResolverReferencias();

            FechaCalendario fechaGala = fechaOpcional.HasValue && fechaOpcional.Value.EsValida
                ? fechaOpcional.Value
                : new FechaCalendario(DiaGalaAnual, MesGalaAnual, ano);

            // 1. Reunir juegos históricos del año + juegos lanzados por el estudio del jugador ese mismo año
            List<CandidatoGoty> todos = ObtenerJuegosHistoricosDelAno(ano);
            List<CandidatoGoty> delJugador = RecolectarJuegosJugadorDelAno(ano);
            if (juegosJugadorExtra != null)
            {
                foreach (CandidatoGoty extra in juegosJugadorExtra)
                {
                    if (extra != null && extra.anoLanzamiento == ano)
                    {
                        delJugador.Add(extra);
                    }
                }
            }
            todos.AddRange(delJugador);

            // 2. Ordenar por Nota General (0–100) descendente; empate exacto -> copias vendidas descendente
            todos.Sort(CompararCandidatosGoty);

            // 3. Tomar Top 5 Nominados
            int limite = Mathf.Min(CantidadNominados, todos.Count);
            List<CandidatoGoty> top5 = new List<CandidatoGoty>(limite);
            for (int i = 0; i < limite; i++)
            {
                top5.Add(todos[i]);
            }

            CandidatoGoty ganador = top5.Count > 0 ? top5[0] : null;
            bool empateCima = top5.Count >= 2 && top5[0].notaGeneral == top5[1].notaGeneral;

            // 4. Evaluar si el jugador fue nominado o ganó y calcular recompensas
            long fansActuales = studioHudController != null ? studioHudController.FansTotalesEstudio : 0L;
            ResultadoRecompensasGoty recompensas = CalcularRecompensasJugador(top5, ganador, fansActuales);

            HistorialTrofeos.MarcarAnoCelebrado(ano);
            if (recompensas.jugadorFueNominado)
            {
                HistorialTrofeos.RegistrarNominaciones(recompensas.cantidadNominacionesJugador);
            }

            TrofeoGotyEstudio trofeo = null;
            if (recompensas.jugadorGanoGoty && ganador != null)
            {
                trofeo = HistorialTrofeos.RegistrarTrofeo(ganador, fechaGala);
            }

            ResultadoGalaGoty resultado = new ResultadoGalaGoty
            {
                ano = ano,
                fechaGala = fechaGala,
                nominadosTop5 = top5,
                ganador = ganador,
                huboEmpateResueltoPorVentas = empateCima,
                recompensasJugador = recompensas,
                trofeoOtorgado = trofeo
            };

            _ultimaGala = resultado;

            // 5. Emitir anuncio estructurado para el futuro sistema de anuncios
            DatosAnuncioJuego anuncio = new DatosAnuncioJuego
            {
                tipo = TipoAnuncioEvento.GalaGoty,
                titulo = $"GAME AWARDS {ano} — JUEGO DEL AÑO (GOTY)",
                subtitulo = ganador != null
                    ? $"Ganador: {ganador.nombreJuego} ({ganador.nombreEstudio}) — Nota {ganador.notaGeneral}/100"
                    : $"Gala anual {ano}",
                fecha = fechaGala,
                ano = ano,
                requierePausaTiempo = true,
                datosGoty = resultado
            };

            OnAnuncioGenerado?.Invoke(anuncio);
            OnGalaGotyCelebrada?.Invoke(resultado);

            Debug.Log($"[GotyJuego] GAME AWARDS {ano}: Ganador '{ganador?.nombreJuego}' ({ganador?.nombreEstudio}, Nota {ganador?.notaGeneral}, {ganador?.copiasVendidas:N0} copias). {(empateCima ? "[Desempate por ventas] " : "")}{recompensas.resumenTexto}");

            // 6. Abrir modal de la Gala GOTY (si no lo consumió un gestor de anuncios externo)
            if (abrirModalAutomaticamente && !anuncio.consumidoPorGestorAnuncios && isActiveAndEnabled)
            {
                if (interfazGalaGoty == null)
                {
                    interfazGalaGoty = gameObject.AddComponent<InterfazGalaGoty>();
                }
                interfazGalaGoty.MostrarGalaGoty(resultado, r => AplicarRecompensasGalaEnPartida(r));
            }
            else if (!abrirModalAutomaticamente)
            {
                AplicarRecompensasGalaEnPartida(resultado);
            }

            return resultado;
        }

        /// <summary>
        /// Compara dos candidatos GOTY: mayor Nota General gana; ante empate exacto, mayor cantidad de copias vendidas gana.
        /// </summary>
        public static int CompararCandidatosGoty(CandidatoGoty a, CandidatoGoty b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;

            int cmpNota = b.notaGeneral.CompareTo(a.notaGeneral);
            if (cmpNota != 0) return cmpNota;

            int cmpCopias = b.copiasVendidas.CompareTo(a.copiasVendidas);
            if (cmpCopias != 0) return cmpCopias;

            // Si empatan absolutamente en nota y copias exactas, ligera prioridad al jugador
            if (a.esDelJugador != b.esDelJugador) return a.esDelJugador ? -1 : 1;
            return string.Compare(a.nombreJuego, b.nombreJuego, StringComparison.OrdinalIgnoreCase);
        }

        public static ResultadoRecompensasGoty CalcularRecompensasJugador(
            IList<CandidatoGoty> top5,
            CandidatoGoty ganador,
            long fansActualesEstudio)
        {
            ResultadoRecompensasGoty r = new ResultadoRecompensasGoty();
            if (top5 == null || top5.Count == 0) return r;

            CandidatoGoty mejorJugador = null;
            int countJugador = 0;
            for (int i = 0; i < top5.Count; i++)
            {
                if (top5[i] != null && top5[i].esDelJugador)
                {
                    countJugador++;
                    if (mejorJugador == null) mejorJugador = top5[i];
                }
            }

            if (countJugador == 0 || mejorJugador == null)
            {
                r.resumenTexto = "Tu estudio no obtuvo nominaciones este año.";
                return r;
            }

            r.jugadorFueNominado = true;
            r.cantidadNominacionesJugador = countJugador;
            r.nombreJuegoJugadorDestacado = mejorJugador.nombreJuego;
            r.jugadorGanoGoty = ganador != null && ganador.esDelJugador;

            long fansSeguros = Math.Max(0L, fansActualesEstudio);
            float precioMedio = mejorJugador.proyectoJugador?.lanzamiento != null &&
                                mejorJugador.proyectoJugador.lanzamiento.modeloPrecio == ModeloPrecioJuego.PagoPremium
                ? Mathf.Max(15f, mejorJugador.proyectoJugador.lanzamiento.precioVentaUSD - 5f)
                : 25f;

            if (r.jugadorGanoGoty)
            {
                // Ganar el GOTY: +15% fans o mínimo +25,000 + impulso "Edición GOTY" (+40% ventas)
                r.bonoFansEstudio = Math.Max(MinimoFansGanador, (long)Math.Round(fansSeguros * (double)PorcentajeFansGanador));
                r.copiasRepunteVentas = Math.Max(MinimoCopiasEdicionGoty, (long)Math.Round(mejorJugador.copiasVendidas * (double)FactorImpulsoEdicionGoty));
                r.ingresosRepunteUSD = r.copiasRepunteVentas * precioMedio;
                r.edicionGotyActivada = true;
                r.resumenTexto = $"¡GANASTE EL GOTY con '{mejorJugador.nombreJuego}'! Trofeo desbloqueado • +{r.bonoFansEstudio:N0} Fans • Edición GOTY (+{r.copiasRepunteVentas:N0} copias, +${r.ingresosRepunteUSD:N0} USD).";
            }
            else
            {
                // Solo Nominado: +5% fans o mínimo +5,000 + pequeño repunte de ventas (+15%)
                r.bonoFansEstudio = Math.Max(MinimoFansNominado, (long)Math.Round(fansSeguros * (double)PorcentajeFansNominado));
                r.copiasRepunteVentas = Math.Max(MinimoCopiasRepunteNominado, (long)Math.Round(mejorJugador.copiasVendidas * (double)FactorRepunteVentasNominado));
                r.ingresosRepunteUSD = r.copiasRepunteVentas * precioMedio;
                r.edicionGotyActivada = false;
                r.resumenTexto = $"¡Nominado al GOTY ({countJugador} título{(countJugador > 1 ? "s" : "")})! +{r.bonoFansEstudio:N0} Fans • Repunte en ventas (+{r.copiasRepunteVentas:N0} copias, +${r.ingresosRepunteUSD:N0} USD).";
            }

            return r;
        }

        /// <summary>
        /// Aplica las recompensas reales en la partida (Fans del Estudio, repunte/Edición GOTY en ventas e ingresos y notificación de trofeo).
        /// Idempotente: garantiza que no se apliquen dos veces para la misma gala.
        /// </summary>
        public void AplicarRecompensasGalaEnPartida(ResultadoGalaGoty resultado)
        {
            if (resultado == null || resultado.recompensasJugador.recompensasAplicadas) return;

            ResolverReferencias();
            resultado.recompensasJugador.recompensasAplicadas = true;

            if (!resultado.recompensasJugador.jugadorFueNominado)
            {
                return;
            }

            if (studioHudController != null)
            {
                if (resultado.recompensasJugador.bonoFansEstudio > 0L)
                {
                    studioHudController.SumarFansEstudio(resultado.recompensasJugador.bonoFansEstudio);
                }
                if (resultado.recompensasJugador.ingresosRepunteUSD > 0f)
                {
                    studioHudController.SumarDinero((long)Math.Round(resultado.recompensasJugador.ingresosRepunteUSD));
                }
            }

            // Actualizar ventas acumuladas del proyecto ganador/nominado del jugador
            if (resultado.nominadosTop5 != null)
            {
                for (int i = 0; i < resultado.nominadosTop5.Count; i++)
                {
                    CandidatoGoty c = resultado.nominadosTop5[i];
                    if (c != null && c.esDelJugador && c.proyectoJugador != null)
                    {
                        c.proyectoJugador.unidadesVendidas += resultado.recompensasJugador.copiasRepunteVentas;
                        c.proyectoJugador.ingresosAcumuladosUSD += resultado.recompensasJugador.ingresosRepunteUSD;
                        break;
                    }
                }
            }

            if (resultado.trofeoOtorgado != null)
            {
                OnTrofeoGotyObtenido?.Invoke(resultado.trofeoOtorgado);
            }
        }

        private List<CandidatoGoty> RecolectarJuegosJugadorDelAno(int ano)
        {
            List<CandidatoGoty> lista = new List<CandidatoGoty>();
            if (logicaVideoJuegos == null) return lista;

            string nombreEstudio = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName
                : "Tu Estudio";

            HashSet<string> nombresAgregados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var historial = logicaVideoJuegos.HistorialVideojuegosCreados;
            if (historial != null)
            {
                for (int i = 0; i < historial.Count; i++)
                {
                    var p = historial[i];
                    if (p == null || !p.finalizado) continue;
                    int anoJuego = p.anoLanzamiento >= 2000 ? p.anoLanzamiento : p.fechaLanzamientoExacta.ano;
                    if (anoJuego != ano) continue;

                    string plat = ObtenerPlataformaPrincipalTexto(p);
                    CandidatoGoty cand = new CandidatoGoty(
                        p.nombreVideojuego,
                        nombreEstudio,
                        plat,
                        ano,
                        Mathf.Clamp(Mathf.RoundToInt(p.calificacionFinal), 0, 100),
                        Math.Max(0L, p.unidadesVendidas),
                        esDelJugador: true,
                        idGenero: p.idGenero,
                        idTematica: p.idTematica)
                    {
                        proyectoJugador = p
                    };

                    lista.Add(cand);
                    nombresAgregados.Add(p.nombreVideojuego ?? "");
                }
            }

            // Respaldo desde HistorialResenas si algún título lanzado no quedó en HistorialVideojuegosCreados
            var histRes = logicaVideoJuegos.HistorialResenas?.HistorialLanzamientos;
            if (histRes != null)
            {
                for (int i = 0; i < histRes.Count; i++)
                {
                    var r = histRes[i];
                    if (r == null || r.anoLanzamiento != ano) continue;
                    if (nombresAgregados.Contains(r.nombreJuego ?? "")) continue;

                    lista.Add(new CandidatoGoty(
                        r.nombreJuego,
                        nombreEstudio,
                        "Multiplataforma",
                        ano,
                        r.notaFinal,
                        100_000L,
                        esDelJugador: true,
                        idGenero: r.idGenero,
                        idTematica: r.idTematica));
                }
            }

            return lista;
        }

        private string ObtenerPlataformaPrincipalTexto(VideoJuegos.DatosProyectoVideojuego p)
        {
            if (p == null || p.lanzamiento == null) return "PC";
            var ids = p.lanzamiento.idsConsolasSeleccionadas;
            if (ids != null && ids.Count > 0)
            {
                DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(ids[0], consolasJuego);
                string baseNom = c != null ? c.nombreConsola : ids[0];
                int total = p.lanzamiento.ContarPlataformasTotalesActivas();
                return total > 1 ? $"{baseNom} / Multi" : baseNom;
            }
            if (p.lanzamiento.platPC) return "PC";
            if (p.lanzamiento.platIOS) return "iOS";
            if (p.lanzamiento.platAndroid) return "Android";
            return "Multiplataforma";
        }

        // =====================================================================
        // CATÁLOGO HISTÓRICO ANUAL (2000 – 2030) PARA COMPETENCIA EN LOS GOTY
        // =====================================================================

        public static List<CandidatoGoty> ObtenerJuegosHistoricosDelAno(int ano)
        {
            AsegurarCatalogoHistorico();
            if (_catalogoHistoricoCache.TryGetValue(ano, out List<CandidatoGoty> encontrados))
            {
                // Devolver copia para no mutar la caché
                List<CandidatoGoty> copia = new List<CandidatoGoty>(encontrados.Count);
                for (int i = 0; i < encontrados.Count; i++)
                {
                    var h = encontrados[i];
                    copia.Add(new CandidatoGoty(h.nombreJuego, h.nombreEstudio, h.plataformaPrincipal, h.anoLanzamiento, h.notaGeneral, h.copiasVendidas, false, h.idGenero, h.idTematica));
                }
                return copia;
            }

            // Generación determinista para años futuros (> 2026) con nombres coherentes
            return GenerarHistoricosFuturosDeterministas(ano);
        }

        private static void AsegurarCatalogoHistorico()
        {
            if (_catalogoHistoricoCache != null) return;
            _catalogoHistoricoCache = new Dictionary<int, List<CandidatoGoty>>();

            void Add(int ano, string juego, string estudio, string plat, int nota, long copias)
            {
                if (!_catalogoHistoricoCache.TryGetValue(ano, out var list))
                {
                    list = new List<CandidatoGoty>();
                    _catalogoHistoricoCache[ano] = list;
                }
                list.Add(new CandidatoGoty(juego, estudio, plat, ano, nota, copias, false));
            }

            // 2000
            Add(2000, "Chrono Mask: Majora",         "Ninvento EAD",     "Ninvento 64",  95, 3_360_000L);
            Add(2000, "Final Odyssey IX",            "SquareNova",       "PlayMax 1",    94, 5_500_000L);
            Add(2000, "Deus Protocol",               "IonForge",         "PC",           91, 1_400_000L);
            Add(2000, "Jet Radio Future 2000",       "SmileBit",         "Segaia Dream", 90,   950_000L);
            Add(2000, "Diablo II: Dark Realms",      "BlizzNorth",       "PC",           92, 4_200_000L);

            // 2001
            Add(2001, "Grand Liberty III",           "Rockstaris",       "PlayMax 2",    96, 14_500_000L);
            Add(2001, "Halo: Combat Ring",           "BungieCore",       "Microbox Clásica", 95, 5_000_000L);
            Add(2001, "Metal Tactical 2",            "KojimaWorks",      "PlayMax 2",    94, 7_000_000L);
            Add(2001, "Silent Mist 2",               "Team Silence",     "PlayMax 2",    91, 1_600_000L);
            Add(2001, "Super Smash Arena",           "HAL Studios",      "Ninvento Cube", 92, 7_090_000L);

            // 2002
            Add(2002, "Metroid Prime Echo",          "RetroForge",       "Ninvento Cube", 96, 2_840_000L);
            Add(2002, "Vice Coast Stories",          "Rockstaris",       "PlayMax 2",    95, 17_500_000L);
            Add(2002, "Elder Scrolls: Morrow",       "BethesSoft",       "PC / Microbox", 91, 4_000_000L);
            Add(2002, "Warcraft III: Reign",         "BlizzCraft",       "PC",           93, 4_500_000L);
            Add(2002, "Kingdom Hearts Gate",         "SquareNova",       "PlayMax 2",    89, 5_900_000L);

            // 2003
            Add(2003, "Star Knights: Old Republic",  "BioForge",         "Microbox Clásica", 94, 3_200_000L);
            Add(2003, "Wind Waker Isles",            "Ninvento EAD",     "Ninvento Cube", 95, 4_430_000L);
            Add(2003, "Prince of Sands",             "UbiMont",          "PlayMax 2",    92, 2_400_000L);
            Add(2003, "Call of Frontline",           "InfinityWard",     "PC",           91, 4_500_000L);
            Add(2003, "Need for Underground",        "BlackBox",         "Multiplataforma", 88, 7_000_000L);

            // 2004
            Add(2004, "Half-Life: City 17",          "ValveTech",        "PC",           96, 12_000_000L);
            Add(2004, "San Andreas Horizon",         "Rockstaris",       "PlayMax 2",    95, 21_500_000L);
            Add(2004, "Halo 2: Covenant",            "BungieCore",       "Microbox Clásica", 94, 8_460_000L);
            Add(2004, "World of Azeroth",            "BlizzCraft",       "PC",           94, 10_500_000L);
            Add(2004, "Snake Eater Ops",             "KojimaWorks",      "PlayMax 2",    93, 4_000_000L);

            // 2005
            Add(2005, "Resident Outbreak 4",         "CapStorm",         "Ninvento Cube", 96, 7_500_000L);
            Add(2005, "Shadow of the Titans",        "Team IcoMax",      "PlayMax 2",    93, 2_700_000L);
            Add(2005, "God of Sparta",               "Santa Monica",     "PlayMax 2",    93, 4_600_000L);
            Add(2005, "Civilization IV",             "FiraxisLab",       "PC",           92, 3_000_000L);
            Add(2005, "Splinter Chaos",              "UbiMont",          "Microbox Clásica", 91, 2_500_000L);

            // 2006
            Add(2006, "Oblivion Gates",              "BethesSoft",       "Microbox 360", 94, 9_500_000L);
            Add(2006, "Twilight Kingdom",            "Ninvento EAD",     "Ninvento Vii", 95, 8_850_000L);
            Add(2006, "Gears of Delta",              "EpicForge",        "Microbox 360", 93, 5_880_000L);
            Add(2006, "Okami Brush",                 "CloverArts",       "PlayMax 2",    92, 1_400_000L);
            Add(2006, "Company of Fronts",           "RelicWorks",       "PC",           91, 2_200_000L);

            // 2007
            Add(2007, "Super Galaxy Odyssey",        "Ninvento Tokyo",   "Ninvento Vii", 96, 12_800_000L);
            Add(2007, "BioShock Rapture",            "IrrationalLab",    "Microbox 360", 95, 4_000_000L);
            Add(2007, "Modern Warfare Ops",          "InfinityWard",     "Multiplataforma", 94, 15_700_000L);
            Add(2007, "Portal & Orange",             "ValveTech",        "PC",           94, 6_000_000L);
            Add(2007, "Mass Galaxy 1",               "BioForge",         "Microbox 360", 91, 3_000_000L);

            // 2008
            Add(2008, "Grand Liberty IV",            "Rockstaris",       "PlayMax 3",    95, 25_000_000L);
            Add(2008, "Fallout Capital 3",           "BethesSoft",       "Multiplataforma", 93, 12_400_000L);
            Add(2008, "Metal Patriots 4",            "KojimaWorks",      "PlayMax 3",    93, 6_000_000L);
            Add(2008, "LittleBig Craft",             "MediaMolecule",    "PlayMax 3",    92, 4_500_000L);
            Add(2008, "Dead Orbit Space",            "VisceralLab",      "Multiplataforma", 89, 2_800_000L);

            // 2009
            Add(2009, "Uncharted: Among Thieves",    "NaughtyPeak",      "PlayMax 3",    96, 6_600_000L);
            Add(2009, "Arkham Asylum Night",         "Rocksteady",       "Multiplataforma", 92, 4_300_000L);
            Add(2009, "Assassin's Venezia II",       "UbiMont",          "Multiplataforma", 91, 9_000_000L);
            Add(2009, "Demon's Abyss",               "FromRealm",        "PlayMax 3",    90, 1_700_000L);
            Add(2009, "Dragon Origins",              "BioForge",         "PC / Multi",   91, 3_200_000L);

            // 2010
            Add(2010, "Red Frontier Redemption",     "Rockstaris",       "Multiplataforma", 95, 15_000_000L);
            Add(2010, "Mass Galaxy 2",               "BioForge",         "Microbox 360", 95, 4_500_000L);
            Add(2010, "Super Galaxy 2",              "Ninvento Tokyo",   "Ninvento Vii", 96, 7_410_000L);
            Add(2010, "StarCraft II: Wings",         "BlizzCraft",       "PC",           93, 6_000_000L);
            Add(2010, "God of Olympus III",          "Santa Monica",     "PlayMax 3",    92, 5_200_000L);

            // 2011
            Add(2011, "Skyrim: Dragonborn",          "BethesSoft",       "Multiplataforma", 95, 30_000_000L);
            Add(2011, "Portal 2: Aperture",          "ValveTech",        "PC / Multi",   95, 8_000_000L);
            Add(2011, "Arkham City Shadows",         "Rocksteady",       "Multiplataforma", 94, 12_500_000L);
            Add(2011, "Dark Abyss Souls",            "FromRealm",        "Multiplataforma", 91, 5_500_000L);
            Add(2011, "Uncharted: Desert",           "NaughtyPeak",      "PlayMax 3",    92, 6_600_000L);

            // 2012
            Add(2012, "Walking Season One",          "TelltaleArc",      "Multiplataforma", 93, 8_500_000L);
            Add(2012, "Journey of Dunes",            "ThatGameLab",      "PlayMax 3",    92, 3_200_000L);
            Add(2012, "Dishonored Dunwall",          "ArkaneWorks",      "Multiplataforma", 91, 4_200_000L);
            Add(2012, "Far Island 3",                "UbiMont",          "Multiplataforma", 90, 10_000_000L);
            Add(2012, "XCOM: Unknown",               "FiraxisLab",       "PC / Multi",   89, 3_500_000L);

            // 2013
            Add(2013, "The Last Survivors",          "NaughtyPeak",      "PlayMax 3",    96, 17_000_000L);
            Add(2013, "Grand Los Santos V",          "Rockstaris",       "Multiplataforma", 96, 45_000_000L);
            Add(2013, "BioShock Skyfall",            "IrrationalLab",    "Multiplataforma", 93, 11_000_000L);
            Add(2013, "Super 3D World",              "Ninvento Tokyo",   "Ninvento Vii U", 93, 5_880_000L);
            Add(2013, "Tomb Survivor",               "CrystalPeak",      "Multiplataforma", 88, 8_500_000L);

            // 2014
            Add(2014, "Dragon Inquisition",          "BioForge",         "Multiplataforma", 90, 6_000_000L);
            Add(2014, "Bayonetta Moon 2",            "PlatinumLab",      "Ninvento Vii U", 92, 1_200_000L);
            Add(2014, "Shadow of Mordor",            "MonolithForge",    "Multiplataforma", 89, 5_000_000L);
            Add(2014, "HearthCards Heroes",          "BlizzCraft",       "PC / Móvil",   89, 20_000_000L);
            Add(2014, "Dark Souls II",               "FromRealm",        "Multiplataforma", 90, 4_000_000L);

            // 2015
            Add(2015, "The Witcher: Wild Hunt",      "CD RedForge",      "Multiplataforma", 95, 28_000_000L);
            Add(2015, "Bloodborne Yarnham",          "FromRealm",        "PlayMax 4",    94, 7_400_000L);
            Add(2015, "Phantom Pain V",              "KojimaWorks",      "Multiplataforma", 93, 6_500_000L);
            Add(2015, "Fallout Commonwealth 4",      "BethesSoft",       "Multiplataforma", 89, 15_000_000L);
            Add(2015, "Super Maker World",           "Ninvento EAD",     "Ninvento Vii U", 89, 4_020_000L);

            // 2016
            Add(2016, "Uncharted 4: Finale",         "NaughtyPeak",      "PlayMax 4",    94, 16_000_000L);
            Add(2016, "Overwatch Arena",             "BlizzCraft",       "Multiplataforma", 92, 30_000_000L);
            Add(2016, "DOOM Eternal Mars",           "idForge",          "Multiplataforma", 89, 5_500_000L);
            Add(2016, "Titanfall 2",                 "RespawnLab",       "Multiplataforma", 90, 4_000_000L);
            Add(2016, "Inside Shadows",              "PlaydeadIndie",    "Multiplataforma", 92, 3_500_000L);

            // 2017
            Add(2017, "Breath of the Wilds",         "Ninvento EPD",     "Ninvento Switch", 97, 31_000_000L);
            Add(2017, "Super Odyssey Globe",         "Ninvento EPD",     "Ninvento Switch", 96, 27_000_000L);
            Add(2017, "Persona Royal 5",             "AtlusWorks",       "PlayMax 4",    94, 5_000_000L);
            Add(2017, "Horizon Zero Dawn",           "GuerrillaLab",     "PlayMax 4",    90, 10_000_000L);
            Add(2017, "Divinity Sin II",             "LarianForge",      "PC",           93, 7_500_000L);

            // 2018
            Add(2018, "God of Midgard",              "Santa Monica",     "PlayMax 4",    95, 23_000_000L);
            Add(2018, "Red Frontier II",             "Rockstaris",       "Multiplataforma", 96, 45_000_000L);
            Add(2018, "Spider-Hero New York",        "InsomniacLab",     "PlayMax 4",    90, 20_000_000L);
            Add(2018, "Celeste Peak",                "MaddyIndie",       "Multiplataforma", 92, 3_000_000L);
            Add(2018, "Monster Hunter World",        "CapStorm",         "Multiplataforma", 90, 19_000_000L);

            // 2019
            Add(2019, "Sekiro: Shadows Twice",       "FromRealm",        "Multiplataforma", 93, 10_000_000L);
            Add(2019, "Resident Outbreak 2 Remake",  "CapStorm",         "Multiplataforma", 92, 13_000_000L);
            Add(2019, "Disco Elysium Mind",          "ZA/UM Indie",      "PC",           94, 3_500_000L);
            Add(2019, "Control Oldest House",        "RemedyLab",        "Multiplataforma", 88, 4_000_000L);
            Add(2019, "Death Stranding Bridges",     "KojimaWorks",      "PlayMax 4",    87, 5_000_000L);

            // 2020
            Add(2020, "The Last Survivors II",       "NaughtyPeak",      "PlayMax 4",    94, 10_000_000L);
            Add(2020, "Hades Underworld",            "SupergiantIndie",  "Multiplataforma", 94, 7_500_000L);
            Add(2020, "Ghost of Tsushima",           "SuckerForge",      "PlayMax 4",    90, 9_700_000L);
            Add(2020, "Final Fantasy VII Reborn",    "SquareNova",       "PlayMax 4",    90, 7_000_000L);
            Add(2020, "Animal Horizons",             "Ninvento EPD",     "Ninvento Switch", 91, 44_000_000L);

            // 2021
            Add(2021, "It Takes Two Hearts",         "HazelightLab",     "Multiplataforma", 91, 16_000_000L);
            Add(2021, "Forza Horizon Mexico 5",      "PlaygroundLab",    "Microbox Series", 92, 14_000_000L);
            Add(2021, "Metroid Dread",               "MercurySteam",     "Ninvento Switch", 89, 3_100_000L);
            Add(2021, "Ratchet Rift Apart",          "InsomniacLab",     "PlayMax 5",    89, 4_000_000L);
            Add(2021, "Psychonauts Mind 2",          "DoubleFine",       "Multiplataforma", 90, 2_500_000L);

            // 2022
            Add(2022, "Elden Ring: Lands",           "FromRealm",        "Multiplataforma", 96, 25_000_000L);
            Add(2022, "God of Ragnarok",             "Santa Monica",     "PlayMax 5",    94, 15_000_000L);
            Add(2022, "Horizon Forbidden West",      "GuerrillaLab",     "PlayMax 5",    89, 8_400_000L);
            Add(2022, "Xenoblade Chronicles 3",      "MonolithSoft",     "Ninvento Switch", 90, 2_000_000L);
            Add(2022, "Stray Neon Cat",              "BlueTwelve",       "PlayMax 5 / PC", 86, 4_500_000L);

            // 2023
            Add(2023, "Baldur's Gate III",           "LarianForge",      "PC / PlayMax 5", 96, 15_000_000L);
            Add(2023, "Tears of the Sky",            "Ninvento EPD",     "Ninvento Switch", 96, 20_600_000L);
            Add(2023, "Alan Wake Shadows 2",         "RemedyLab",        "Multiplataforma", 91, 2_200_000L);
            Add(2023, "Resident Outbreak 4 Remake",  "CapStorm",         "Multiplataforma", 93, 7_000_000L);
            Add(2023, "Super Wonder Kingdom",        "Ninvento EPD",     "Ninvento Switch", 92, 13_400_000L);

            // 2024
            Add(2024, "Astro Bot Galaxy",            "Team Asobi",       "PlayMax 5",    94, 3_500_000L);
            Add(2024, "Metaphor: ReFantazio",        "AtlusWorks",       "Multiplataforma", 93, 2_500_000L);
            Add(2024, "Black Myth: Wukong",          "GameScience",      "PC / PlayMax 5", 89, 20_000_000L);
            Add(2024, "Final Fantasy VII Rebirth",   "SquareNova",       "PlayMax 5",    92, 4_000_000L);
            Add(2024, "Balatro Cards",               "LocalThunk",       "Multiplataforma", 91, 5_000_000L);

            // 2025
            Add(2025, "Grand Vice VI",               "Rockstaris",       "PlayMax 5 / Series", 96, 38_000_000L);
            Add(2025, "Monster Hunter Wilds",        "CapStorm",         "Multiplataforma", 91, 12_000_000L);
            Add(2025, "Kingdom Come Deliverance II", "WarhorseLab",      "Multiplataforma", 90, 5_000_000L);
            Add(2025, "Metroid Prime Beyond",        "RetroForge",       "Ninvento Switch 2", 92, 6_000_000L);
            Add(2025, "Death Stranding 2",           "KojimaWorks",      "PlayMax 5",    91, 6_500_000L);

            // 2026
            Add(2026, "The Witcher: Polaris",        "CD RedForge",      "Multiplataforma", 94, 14_000_000L);
            Add(2026, "Elder Scrolls: Hammerfell",   "BethesSoft",       "Microbox Series / PC", 92, 18_000_000L);
            Add(2026, "Ninvento Odyssey Next",       "Ninvento EPD",     "Ninvento Switch 2", 95, 16_000_000L);
            Add(2026, "Wolverine Claws",             "InsomniacLab",     "PlayMax 5",    90, 9_500_000L);
            Add(2026, "Hollow Silksong",             "Team Cherry",      "Multiplataforma", 93, 8_000_000L);
        }

        private static List<CandidatoGoty> GenerarHistoricosFuturosDeterministas(int ano)
        {
            System.Random rng = new System.Random(ano * 7919);
            string[] prefijos = { "Chronicles of", "Cyber", "Legends of", "Starlight", "Eclipse:", "Vanguard" };
            string[] sufijos = { "Eternity", "Horizon", "Odyssey", "Zero", "Ascension", "Protocol" };
            string[] estudios = { "Ninvento EPD", "FromRealm", "Rockstaris", "LarianForge", "Santa Monica", "CD RedForge" };
            string[] plats = { "PlayMax 5", "Ninvento Switch 2", "Microbox Series", "PC / Multi", "Multiplataforma" };

            List<CandidatoGoty> res = new List<CandidatoGoty>(5);
            for (int i = 0; i < 5; i++)
            {
                string titulo = $"{prefijos[(ano + i) % prefijos.Length]} {sufijos[(ano * 3 + i) % sufijos.Length]} {ano % 100}";
                int nota = rng.Next(86, 96);
                long copias = rng.Next(3, 22) * 1_000_000L;
                res.Add(new CandidatoGoty(titulo, estudios[i % estudios.Length], plats[i % plats.Length], ano, nota, copias, false));
            }
            return res;
        }
    }
}
