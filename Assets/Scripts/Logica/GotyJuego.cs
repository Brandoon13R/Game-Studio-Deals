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
        LanzamientoJuego = 2,
        AnuncioNuevoJuego = 3,
        HitoReservasJuego = 4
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
        // FUENTE ÚNICA DE CANDIDATOS HISTÓRICOS (DELEGADA A JuegosEmpresas.cs)
        // =====================================================================

        /// <summary>
        /// Obtiene los juegos históricos lanzados en el año consultado directamente desde JuegosEmpresas.cs
        /// (usando notaGeneral y ventasAno como copiasVendidas para el desempate comercial de los GOTY).
        /// Si el año aún está en expansión (ej. 2027 con Fable o 2028+), completa hasta 5 candidatos sin duplicar.
        /// </summary>
        public static List<CandidatoGoty> ObtenerJuegosHistoricosDelAno(int ano)
        {
            List<CandidatoGoty> lista = JuegosEmpresas.ObtenerCandidatosGotyDelAno(ano);
            if (lista.Count >= CantidadNominados)
            {
                return lista;
            }

            List<CandidatoGoty> relleno = GenerarHistoricosFuturosDeterministas(ano);
            for (int i = 0; i < relleno.Count && lista.Count < CantidadNominados; i++)
            {
                bool duplicado = false;
                for (int j = 0; j < lista.Count; j++)
                {
                    if (string.Equals(lista[j].nombreJuego, relleno[i].nombreJuego, StringComparison.OrdinalIgnoreCase))
                    {
                        duplicado = true;
                        break;
                    }
                }
                if (!duplicado)
                {
                    lista.Add(relleno[i]);
                }
            }
            return lista;
        }

        private static List<CandidatoGoty> GenerarHistoricosFuturosDeterministas(int ano)
        {
            System.Random rng = new System.Random(ano * 7919);
            string[] prefijos = { "Chronicles of", "Cyber", "Legends of", "Starlight", "Eclipse:", "Vanguard" };
            string[] sufijos = { "Eternity", "Horizon", "Odyssey", "Zero", "Ascension", "Protocol" };
            string[] estudios = { "Nintendo EPD", "FromSoftware", "Rockstar Games", "Larian Studios", "Santa Monica Studio", "CD Projekt Red" };
            string[] plats = { "PlayMax 5", "Ninvento Switch 2", "Microbox Series", "PC / Multiplataforma", "Multiplataforma" };

            List<CandidatoGoty> res = new List<CandidatoGoty>(5);
            for (int i = 0; i < 5; i++)
            {
                string titulo = $"{prefijos[(ano + i) % prefijos.Length]} {sufijos[(ano * 3 + i) % sufijos.Length]} {ano % 100}";
                int nota = rng.Next(84, 94);
                long copias = rng.Next(3, 18) * 1_000_000L;
                res.Add(new CandidatoGoty(titulo, estudios[i % estudios.Length], plats[i % plats.Length], ano, nota, copias, false));
            }
            return res;
        }
    }
}
