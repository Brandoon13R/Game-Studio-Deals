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
    // MODELOS POO DE CANDIDATOS, PODIO, REGISTRO DE PARTIDA Y TROFEOS
    // =========================================================================

    public enum MedallaGoty
    {
        Ninguna = 0,
        Oro = 1,
        Plata = 2,
        Bronce = 3
    }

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
        /// <summary>Posición real obtenida en el Top 5 (1 = Oro/GOTY, 2 = Plata, 3 = Bronce, 4 y 5 = Finalistas; 0 = sin clasificar).</summary>
        [Range(0, 5)] public int posicionFinal = 0;

        [NonSerialized] public VideoJuegos.DatosProyectoVideojuego proyectoJugador;

        public MedallaGoty Medalla => GotyJuego.ObtenerMedallaPorPosicion(posicionFinal);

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
    /// Registro persistente de clasificación en los Game Awards (Top 5) para cualquier juego del estudio del jugador.
    /// Almacena la posicionObtenida (1 a 5) y la medalla alcanzada (Oro, Plata, Bronce o Ninguna).
    /// </summary>
    [Serializable]
    public class RegistroGoty
    {
        public int ano = 2000;
        public string nombreJuego = "";
        [Range(1, 5)] public int posicionObtenida = 5;
        public MedallaGoty medalla = MedallaGoty.Ninguna;
        public int notaGeneral = 0;
        public long copiasVendidas = 0L;
        public string plataformaPrincipal = "";
        public string fechaObtencion = "";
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
        public List<RegistroGoty> registrosGoty = new List<RegistroGoty>();
    }

    /// <summary>
    /// Sección lógica independiente de Trofeos y Registros de Podio GOTY del estudio (persistible por ranura de partida).
    /// </summary>
    [Serializable]
    public class HistorialTrofeosGoty
    {
        [SerializeField] private int totalNominacionesJugador = 0;
        [SerializeField] private List<int> anosCelebrados = new List<int>();
        [SerializeField] private List<TrofeoGotyEstudio> trofeosGoty = new List<TrofeoGotyEstudio>();
        [SerializeField] private List<RegistroGoty> registrosGoty = new List<RegistroGoty>();

        public int TotalNominacionesJugador => totalNominacionesJugador;
        public int TotalTrofeosGoty => trofeosGoty != null ? trofeosGoty.Count : 0;
        public IReadOnlyList<TrofeoGotyEstudio> TrofeosGoty => trofeosGoty;
        public IReadOnlyList<RegistroGoty> RegistrosGoty => registrosGoty;
        public IReadOnlyList<int> AnosCelebrados => anosCelebrados;

        public int TotalPodiosOro => ContarPorPosicion(1);
        public int TotalPodiosPlata => ContarPorPosicion(2);
        public int TotalPodiosBronce => ContarPorPosicion(3);

        private int ContarPorPosicion(int pos)
        {
            if (registrosGoty == null) return 0;
            int total = 0;
            for (int i = 0; i < registrosGoty.Count; i++)
            {
                if (registrosGoty[i] != null && registrosGoty[i].posicionObtenida == pos) total++;
            }
            return total;
        }

        public void ReiniciarParaNuevaPartida()
        {
            totalNominacionesJugador = 0;
            if (anosCelebrados == null) anosCelebrados = new List<int>();
            else anosCelebrados.Clear();
            if (trofeosGoty == null) trofeosGoty = new List<TrofeoGotyEstudio>();
            else trofeosGoty.Clear();
            if (registrosGoty == null) registrosGoty = new List<RegistroGoty>();
            else registrosGoty.Clear();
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

        /// <summary>
        /// Guarda en el registro de partida la posición obtenida (1 a 5) por un juego del jugador que clasificó al Top 5.
        /// </summary>
        public RegistroGoty RegistrarClasificacionJugador(CandidatoGoty candidato, int posicionObtenida, FechaCalendario fecha)
        {
            if (candidato == null) return null;
            if (registrosGoty == null) registrosGoty = new List<RegistroGoty>();

            int posSegura = Mathf.Clamp(posicionObtenida, 1, GotyJuego.CantidadNominados);
            MedallaGoty medalla = GotyJuego.ObtenerMedallaPorPosicion(posSegura);

            // Evitar duplicar el mismo juego en el mismo año
            for (int i = 0; i < registrosGoty.Count; i++)
            {
                RegistroGoty existente = registrosGoty[i];
                if (existente != null &&
                    existente.ano == candidato.anoLanzamiento &&
                    string.Equals(existente.nombreJuego, candidato.nombreJuego, StringComparison.OrdinalIgnoreCase))
                {
                    existente.posicionObtenida = posSegura;
                    existente.medalla = medalla;
                    existente.notaGeneral = candidato.notaGeneral;
                    existente.copiasVendidas = candidato.copiasVendidas;
                    return existente;
                }
            }

            RegistroGoty registro = new RegistroGoty
            {
                ano = candidato.anoLanzamiento,
                nombreJuego = candidato.nombreJuego,
                posicionObtenida = posSegura,
                medalla = medalla,
                notaGeneral = candidato.notaGeneral,
                copiasVendidas = candidato.copiasVendidas,
                plataformaPrincipal = candidato.plataformaPrincipal,
                fechaObtencion = fecha.FormatearDDMMYYYY()
            };
            registrosGoty.Add(registro);
            return registro;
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
                trofeosGoty = trofeosGoty != null ? new List<TrofeoGotyEstudio>(trofeosGoty) : new List<TrofeoGotyEstudio>(),
                registrosGoty = registrosGoty != null ? new List<RegistroGoty>(registrosGoty) : new List<RegistroGoty>()
            };
        }

        public void ImportarDatos(DatosPersistenciaGoty datos)
        {
            ReiniciarParaNuevaPartida();
            if (datos == null) return;

            totalNominacionesJugador = Mathf.Max(0, datos.totalNominacionesJugador);
            if (datos.anosCelebrados != null) anosCelebrados.AddRange(datos.anosCelebrados);
            if (datos.trofeosGoty != null) trofeosGoty.AddRange(datos.trofeosGoty);
            if (datos.registrosGoty != null) registrosGoty.AddRange(datos.registrosGoty);
        }
    }

    [Serializable]
    public struct ResultadoRecompensasGoty
    {
        public bool jugadorFueNominado;
        public bool jugadorGanoGoty;
        public int mejorPosicionJugador; // 0 si no clasificó; 1..5 si entró al Top 5
        public MedallaGoty medallaObtenida;
        public string etiquetaPosicionTexto;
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
        public CandidatoGoty primerLugar;
        public CandidatoGoty segundoLugar;
        public CandidatoGoty tercerLugar;
        public bool huboEmpateResueltoPorVentas;
        public ResultadoRecompensasGoty recompensasJugador;
        public TrofeoGotyEstudio trofeoOtorgado;
        public List<RegistroGoty> registrosJugadorGala = new List<RegistroGoty>();
    }

    // =========================================================================
    // GESTOR PRINCIPAL DE LOS GAME AWARDS (GOTY)
    // =========================================================================

    /// <summary>
    /// Administra los Game Awards anuales (Juego del Año - GOTY) con Podio (1.º Oro, 2.º Plata, 3.º Bronce y Top 5):
    /// - Se celebra automáticamente cada 10 de diciembre (Mes 12, Día 10).
    /// - Reúne los juegos históricos de ese año + los juegos lanzados por el estudio del jugador ese mismo año,
    ///   ordena por Nota General (0–100) con desempate por copias vendidas / impacto comercial y selecciona el Top 5.
    /// - Asigna posiciones reales (1.º Oro/GOTY, 2.º Plata, 3.º Bronce, 4.º y 5.º) y persiste cada clasificación del
    ///   jugador en RegistroGoty.
    /// - Recompensas escalonadas (aplicadas al cerrar la gala según la mejor posición del jugador):
    ///   * 1.º Lugar (Oro / GOTY): +15% Fans del estudio (mín. +25,000) + impulso alto de ventas ("Edición GOTY").
    ///   * 2.º Lugar (Plata):      +10% Fans del estudio (mín. +15,000) + impulso moderado de ventas.
    ///   * 3.º Lugar (Bronce):     +7%  Fans del estudio (mín. +10,000) + impulso leve de ventas.
    ///   * 4.º / 5.º Lugar:        +4%  Fans del estudio (mín. +5,000).
    /// - Emite un DatosAnuncioJuego (puente para el futuro sistema de anuncios) y abre InterfazGalaGoty.
    /// </summary>
    public class GotyJuego : MonoBehaviour
    {
        public const int MesGalaAnual = 12;
        public const int DiaGalaAnual = 10;
        public const int CantidadNominados = 5;

        // Recompensas Escalonadas de Fans del Estudio
        public const float PorcentajeFansOro = 0.15f;
        public const long MinimoFansOro = 25_000L;
        public const float PorcentajeFansPlata = 0.10f;
        public const long MinimoFansPlata = 15_000L;
        public const float PorcentajeFansBronce = 0.07f;
        public const long MinimoFansBronce = 10_000L;
        public const float PorcentajeFansTop5 = 0.04f;
        public const long MinimoFansTop5 = 5_000L;

        // Alias de compatibilidad
        public const float PorcentajeFansGanador = PorcentajeFansOro;
        public const long MinimoFansGanador = MinimoFansOro;
        public const float PorcentajeFansNominado = PorcentajeFansTop5;
        public const long MinimoFansNominado = MinimoFansTop5;

        // Impulso Escalonado de Ventas (Oro: alto / "Edición GOTY", Plata: moderado, Bronce: leve, 4.º/5.º: ninguno)
        public const float FactorImpulsoVentasOro = 0.40f;
        public const long MinimoCopiasVentasOro = 150_000L;
        public const float FactorImpulsoVentasPlata = 0.22f;
        public const long MinimoCopiasVentasPlata = 75_000L;
        public const float FactorImpulsoVentasBronce = 0.12f;
        public const long MinimoCopiasVentasBronce = 35_000L;

        public const float FactorImpulsoEdicionGoty = FactorImpulsoVentasOro;
        public const long MinimoCopiasEdicionGoty = MinimoCopiasVentasOro;

        public static MedallaGoty ObtenerMedallaPorPosicion(int posicion) => posicion switch
        {
            1 => MedallaGoty.Oro,
            2 => MedallaGoty.Plata,
            3 => MedallaGoty.Bronce,
            _ => MedallaGoty.Ninguna
        };

        public static string FormatearEtiquetaPosicion(int posicion) => posicion switch
        {
            1 => "1.º LUGAR — GOTY",
            2 => "2.º LUGAR",
            3 => "3.º LUGAR",
            4 => "4.º LUGAR",
            5 => "5.º LUGAR",
            _ => "NOMINADO"
        };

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

            // 3. Tomar Top 5 Clasificados / Nominados y asignar posiciones reales (1.º a 5.º)
            int limite = Mathf.Min(CantidadNominados, todos.Count);
            List<CandidatoGoty> top5 = new List<CandidatoGoty>(limite);
            for (int i = 0; i < limite; i++)
            {
                CandidatoGoty c = todos[i];
                if (c != null)
                {
                    c.posicionFinal = i + 1;
                }
                top5.Add(c);
            }

            CandidatoGoty primerLugar = top5.Count > 0 ? top5[0] : null;
            CandidatoGoty segundoLugar = top5.Count > 1 ? top5[1] : null;
            CandidatoGoty tercerLugar = top5.Count > 2 ? top5[2] : null;
            CandidatoGoty ganador = primerLugar;
            bool empateCima = top5.Count >= 2 && top5[0].notaGeneral == top5[1].notaGeneral;

            // 4. Evaluar clasificaciones del jugador, guardar RegistroGoty (posicionObtenida 1–5) y calcular recompensas escalonadas
            long fansActuales = studioHudController != null ? studioHudController.FansTotalesEstudio : 0L;
            ResultadoRecompensasGoty recompensas = CalcularRecompensasJugador(top5, ganador, fansActuales);

            HistorialTrofeos.MarcarAnoCelebrado(ano);
            List<RegistroGoty> registrosGala = new List<RegistroGoty>();
            for (int i = 0; i < top5.Count; i++)
            {
                CandidatoGoty c = top5[i];
                if (c != null && c.esDelJugador)
                {
                    RegistroGoty reg = HistorialTrofeos.RegistrarClasificacionJugador(c, c.posicionFinal, fechaGala);
                    if (reg != null) registrosGala.Add(reg);
                }
            }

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
                primerLugar = primerLugar,
                segundoLugar = segundoLugar,
                tercerLugar = tercerLugar,
                huboEmpateResueltoPorVentas = empateCima,
                recompensasJugador = recompensas,
                trofeoOtorgado = trofeo,
                registrosJugadorGala = registrosGala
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
            int mejorPosicion = 0;
            int countJugador = 0;
            for (int i = 0; i < top5.Count; i++)
            {
                CandidatoGoty c = top5[i];
                if (c != null && c.esDelJugador)
                {
                    countJugador++;
                    if (mejorJugador == null)
                    {
                        mejorJugador = c;
                        mejorPosicion = c.posicionFinal > 0 ? c.posicionFinal : (i + 1);
                    }
                }
            }

            if (countJugador == 0 || mejorJugador == null)
            {
                r.mejorPosicionJugador = 0;
                r.medallaObtenida = MedallaGoty.Ninguna;
                r.etiquetaPosicionTexto = "";
                r.resumenTexto = "Tu estudio no obtuvo nominaciones en el Top 5 este año.";
                return r;
            }

            r.jugadorFueNominado = true;
            r.mejorPosicionJugador = Mathf.Clamp(mejorPosicion, 1, CantidadNominados);
            r.medallaObtenida = ObtenerMedallaPorPosicion(r.mejorPosicionJugador);
            r.etiquetaPosicionTexto = FormatearEtiquetaPosicion(r.mejorPosicionJugador);
            r.cantidadNominacionesJugador = countJugador;
            r.nombreJuegoJugadorDestacado = mejorJugador.nombreJuego;
            r.jugadorGanoGoty = r.mejorPosicionJugador == 1;

            long fansSeguros = Math.Max(0L, fansActualesEstudio);
            float precioMedio = mejorJugador.proyectoJugador?.lanzamiento != null &&
                                mejorJugador.proyectoJugador.lanzamiento.modeloPrecio == ModeloPrecioJuego.PagoPremium
                ? Mathf.Max(15f, mejorJugador.proyectoJugador.lanzamiento.precioVentaUSD - 5f)
                : 25f;

            string sufijoMulti = countJugador > 1 ? $" ({countJugador} clasificados)" : "";

            switch (r.mejorPosicionJugador)
            {
                case 1:
                    // 1.º Lugar (Oro / GOTY): +15% Fans (mín. +25,000) + impulso alto de ventas ("Edición GOTY")
                    r.bonoFansEstudio = Math.Max(MinimoFansOro, (long)Math.Round(fansSeguros * (double)PorcentajeFansOro));
                    r.copiasRepunteVentas = Math.Max(MinimoCopiasVentasOro, (long)Math.Round(mejorJugador.copiasVendidas * (double)FactorImpulsoVentasOro));
                    r.ingresosRepunteUSD = r.copiasRepunteVentas * precioMedio;
                    r.edicionGotyActivada = true;
                    r.resumenTexto = $"1.º LUGAR (ORO — GOTY) con '{mejorJugador.nombreJuego}'{sufijoMulti}: +{r.bonoFansEstudio:N0} Fans  •  Edición GOTY (+{r.copiasRepunteVentas:N0} copias, +${r.ingresosRepunteUSD:N0} USD).";
                    break;

                case 2:
                    // 2.º Lugar (Plata): +10% Fans (mín. +15,000) + impulso moderado de ventas
                    r.bonoFansEstudio = Math.Max(MinimoFansPlata, (long)Math.Round(fansSeguros * (double)PorcentajeFansPlata));
                    r.copiasRepunteVentas = Math.Max(MinimoCopiasVentasPlata, (long)Math.Round(mejorJugador.copiasVendidas * (double)FactorImpulsoVentasPlata));
                    r.ingresosRepunteUSD = r.copiasRepunteVentas * precioMedio;
                    r.edicionGotyActivada = false;
                    r.resumenTexto = $"2.º LUGAR (PLATA) con '{mejorJugador.nombreJuego}'{sufijoMulti}: +{r.bonoFansEstudio:N0} Fans  •  Impulso moderado de ventas (+{r.copiasRepunteVentas:N0} copias, +${r.ingresosRepunteUSD:N0} USD).";
                    break;

                case 3:
                    // 3.º Lugar (Bronce): +7% Fans (mín. +10,000) + impulso leve de ventas
                    r.bonoFansEstudio = Math.Max(MinimoFansBronce, (long)Math.Round(fansSeguros * (double)PorcentajeFansBronce));
                    r.copiasRepunteVentas = Math.Max(MinimoCopiasVentasBronce, (long)Math.Round(mejorJugador.copiasVendidas * (double)FactorImpulsoVentasBronce));
                    r.ingresosRepunteUSD = r.copiasRepunteVentas * precioMedio;
                    r.edicionGotyActivada = false;
                    r.resumenTexto = $"3.º LUGAR (BRONCE) con '{mejorJugador.nombreJuego}'{sufijoMulti}: +{r.bonoFansEstudio:N0} Fans  •  Impulso leve de ventas (+{r.copiasRepunteVentas:N0} copias, +${r.ingresosRepunteUSD:N0} USD).";
                    break;

                default:
                    // 4.º / 5.º Lugar: +4% Fans (mín. +5,000)
                    r.bonoFansEstudio = Math.Max(MinimoFansTop5, (long)Math.Round(fansSeguros * (double)PorcentajeFansTop5));
                    r.copiasRepunteVentas = 0L;
                    r.ingresosRepunteUSD = 0f;
                    r.edicionGotyActivada = false;
                    r.resumenTexto = $"{r.mejorPosicionJugador}.º LUGAR con '{mejorJugador.nombreJuego}'{sufijoMulti}: +{r.bonoFansEstudio:N0} Fans del estudio.";
                    break;
            }

            return r;
        }

        /// <summary>
        /// Aplica las recompensas reales en la partida (Fans del Estudio, impulso de ventas escalonado / Edición GOTY y notificación de trofeo).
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

            if (studioHudController != null && resultado.recompensasJugador.bonoFansEstudio > 0L)
            {
                studioHudController.SumarFansEstudio(resultado.recompensasJugador.bonoFansEstudio);
            }

            // Buscar el proyecto mejor posicionado del jugador en el Top 5
            CandidatoGoty mejorJugador = null;
            if (resultado.nominadosTop5 != null)
            {
                for (int i = 0; i < resultado.nominadosTop5.Count; i++)
                {
                    CandidatoGoty c = resultado.nominadosTop5[i];
                    if (c != null && c.esDelJugador)
                    {
                        mejorJugador = c;
                        break;
                    }
                }
            }

            // Hook de impulso GOTY: si el juego sigue en su ciclo activo de 6 meses, aplica impulso directo a la curva
            bool impulsoAplicadoEnCicloActivo = false;
            if (mejorJugador != null && resultado.recompensasJugador.mejorPosicionJugador >= 1 && resultado.recompensasJugador.mejorPosicionJugador <= 3)
            {
                VentasMensualesJuego gestorVentas = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
                if (gestorVentas != null)
                {
                    string claveJuego = mejorJugador.proyectoJugador != null && !string.IsNullOrWhiteSpace(mejorJugador.proyectoJugador.idProyecto)
                        ? mejorJugador.proyectoJugador.idProyecto
                        : mejorJugador.nombreJuego;

                    float multImpulsoGoty = resultado.recompensasJugador.mejorPosicionJugador switch
                    {
                        1 => 0.50f, // 1.º GOTY: fuerte impulso "Edición GOTY"
                        2 => 0.28f, // 2.º Plata: impulso moderado
                        3 => 0.15f, // 3.º Bronce: impulso leve
                        _ => 0f
                    };

                    if (multImpulsoGoty > 0f)
                    {
                        impulsoAplicadoEnCicloActivo = gestorVentas.AplicarImpulsoVentas(claveJuego, multImpulsoGoty);
                    }
                }
            }

            // Si el ciclo de 6 meses ya terminó, aplicar el repunte directo (descontando 30% comisión)
            if (!impulsoAplicadoEnCicloActivo &&
                (resultado.recompensasJugador.copiasRepunteVentas > 0L || resultado.recompensasJugador.ingresosRepunteUSD > 0f))
            {
                long netoGoty = (long)Math.Round(resultado.recompensasJugador.ingresosRepunteUSD * VentasMensualesJuego.FactorIngresoNeto);
                if (studioHudController != null && netoGoty > 0L)
                {
                    studioHudController.SumarDinero(netoGoty);
                }

                if (mejorJugador != null && mejorJugador.proyectoJugador != null)
                {
                    mejorJugador.proyectoJugador.unidadesVendidas += resultado.recompensasJugador.copiasRepunteVentas;
                    mejorJugador.proyectoJugador.ingresosAcumuladosUSD += netoGoty;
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
                    if (p == null || !p.finalizado || p.esPortConsola) continue;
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
