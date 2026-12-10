using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Fecha de calendario exacta (día, mes, año) usada por JuegosEmpresas para anuncios,
    /// hitos de reservas (1 mes antes) y salidas al mercado.
    /// </summary>
    [Serializable]
    public struct FechaMercado : IComparable<FechaMercado>, IEquatable<FechaMercado>
    {
        public int dia;
        public int mes;
        public int ano;

        public bool EsValida => ano > 0 && mes >= 1 && mes <= 12 && dia >= 1 && dia <= 31;

        public FechaMercado(int dia, int mes, int ano)
        {
            this.dia = dia;
            this.mes = mes;
            this.ano = ano;
        }

        public static FechaMercado DesdeFechaCalendario(FechaCalendario f) => new FechaMercado(f.dia, f.mes, f.ano);
        public FechaCalendario AFechaCalendario() => new FechaCalendario(dia, mes, ano);

        /// <summary>
        /// Devuelve la fecha exacta 1 mes antes de esta fecha (ej. 15/11/2001 -> 15/10/2001).
        /// </summary>
        public FechaMercado ObtenerFechaUnMesAntes()
        {
            if (!EsValida) return default;
            int y = Mathf.Clamp(ano, 1, 9999);
            int m = Mathf.Clamp(mes, 1, 12);
            int d = Mathf.Clamp(dia, 1, DateTime.DaysInMonth(y, m));
            DateTime dt = new DateTime(y, m, d).AddMonths(-1);
            return new FechaMercado(dt.Day, dt.Month, dt.Year);
        }

        public int CompareTo(FechaMercado other)
        {
            if (ano != other.ano) return ano.CompareTo(other.ano);
            if (mes != other.mes) return mes.CompareTo(other.mes);
            return dia.CompareTo(other.dia);
        }

        public bool Equals(FechaMercado other) => dia == other.dia && mes == other.mes && ano == other.ano;
        public override bool Equals(object obj) => obj is FechaMercado other && Equals(other);
        public override int GetHashCode() => (ano * 10000) + (mes * 100) + dia;

        public static bool operator <(FechaMercado a, FechaMercado b) => a.CompareTo(b) < 0;
        public static bool operator >(FechaMercado a, FechaMercado b) => a.CompareTo(b) > 0;
        public static bool operator <=(FechaMercado a, FechaMercado b) => a.CompareTo(b) <= 0;
        public static bool operator >=(FechaMercado a, FechaMercado b) => a.CompareTo(b) >= 0;
        public static bool operator ==(FechaMercado a, FechaMercado b) => a.Equals(b);
        public static bool operator !=(FechaMercado a, FechaMercado b) => !a.Equals(b);

        public string FormatearDDMMYYYY() => EsValida ? $"{dia:00}/{mes:00}/{ano:0000}" : "Sin fecha";
        public override string ToString() => FormatearDDMMYYYY();
    }

    public enum TipoAnuncioJuegoEmpresa
    {
        AnuncioOficial = 0,
        PicoReservasUnMesAntes = 1,
        LanzamientoDisponible = 2
    }

    [Serializable]
    public class EventoAnuncioJuegoEmpresa
    {
        public TipoAnuncioJuegoEmpresa tipo;
        public FechaMercado fechaEvento;
        public string mensaje = "";
        public DatosJuegoEmpresa juego;
    }

    [Serializable]
    public class DatosJuegoEmpresa
    {
        public string id = "";
        public string nombre = "";
        public string idEmpresa = "";
        public string genero = "";
        public string plataformas = "";
        [Range(0, 100)] public int notaGeneral = 80;
        public FechaMercado fechaAnuncio;
        public FechaMercado fechaSalida;
        public long picoReservas = 0L;
        public long ventasAno = 0L;

        public string NombreEmpresa => EmpresasJuegos.ObtenerNombreEmpresa(idEmpresa);
        public int AnoLanzamiento => fechaSalida.ano;
        public FechaMercado FechaHitoReservas => fechaSalida.ObtenerFechaUnMesAntes();

        public DatosJuegoEmpresa() { }

        public DatosJuegoEmpresa(
            string id,
            string nombre,
            string idEmpresa,
            string genero,
            string plataformas,
            int notaGeneral,
            FechaMercado fechaAnuncio,
            FechaMercado fechaSalida,
            long picoReservas,
            long ventasAno)
        {
            this.id = id;
            this.nombre = nombre;
            this.idEmpresa = idEmpresa;
            this.genero = genero;
            this.plataformas = plataformas;
            this.notaGeneral = Mathf.Clamp(notaGeneral, 0, 100);
            this.fechaAnuncio = fechaAnuncio;
            this.fechaSalida = fechaSalida;
            this.picoReservas = Math.Max(0L, picoReservas);
            this.ventasAno = Math.Max(0L, ventasAno);
        }

        /// <summary>1. Mensaje en fechaAnuncio.</summary>
        public string GenerarMensajeAnuncioOficial() =>
            $"{NombreEmpresa} anuncia oficialmente su nuevo juego: {nombre}.";

        /// <summary>2. Mensaje exactamente 1 mes antes de fechaSalida.</summary>
        public string GenerarMensajePicoReservas() =>
            $"{nombre} ({NombreEmpresa}) ya supera las {picoReservas:N0} reservas a un mes de su estreno.";

        /// <summary>3. Mensaje en fechaSalida.</summary>
        public string GenerarMensajeLanzamiento() =>
            $"{nombre} de {NombreEmpresa} ya está disponible en {plataformas}.";

        /// <summary>
        /// Convierte este título histórico en CandidatoGoty usando notaGeneral y ventasAno (desempate comercial).
        /// </summary>
        public CandidatoGoty ACandidatoGoty()
        {
            return new CandidatoGoty(
                nombreJuego: nombre,
                nombreEstudio: NombreEmpresa,
                plataformaPrincipal: plataformas,
                anoLanzamiento: fechaSalida.ano,
                notaGeneral: notaGeneral,
                copiasVendidas: ventasAno,
                esDelJugador: false,
                idGenero: genero);
        }
    }

    /// <summary>
    /// Catálogo histórico de lanzamientos de la industria (2000–2027+, 5 juegos clave por año 2000–2026 + 2027 extensible)
    /// conectado a TimeControlManager para disparar automáticamente los 3 hitos de anuncios
    /// (Anuncio Oficial, Pico de Reservas 1 mes antes y Lanzamiento Disponible) y alimentar los Game Awards (GOTY).
    /// </summary>
    public class JuegosEmpresas : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;

        private static List<DatosJuegoEmpresa> _catalogoMaestro;
        private readonly HashSet<string> _hitosYaAnunciados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<EventoAnuncioJuegoEmpresa> _historialAnunciosPartida = new List<EventoAnuncioJuegoEmpresa>();
        private FechaMercado _ultimaFechaProcesada;
        private bool _sincronizadoInicial;

        /// <summary>Evento específico para el futuro sistema de anuncios/noticias de juegos de terceros.</summary>
        public event Action<EventoAnuncioJuegoEmpresa> OnAnuncioJuegoEmpresa;

        /// <summary>Puente unificado hacia el futuro gestor central de anuncios (DatosAnuncioJuego).</summary>
        public event Action<DatosAnuncioJuego> OnAnuncioGlobalPreparado;

        public IReadOnlyList<EventoAnuncioJuegoEmpresa> HistorialAnunciosPartida => _historialAnunciosPartida;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarCatalogoMaestro();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            AsegurarCatalogoMaestro();
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
                SincronizarFechaInicial(new FechaMercado(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear));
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
        }

        public void ReiniciarParaNuevaPartida()
        {
            _hitosYaAnunciados.Clear();
            _historialAnunciosPartida.Clear();
            _sincronizadoInicial = false;
            _ultimaFechaProcesada = default;
        }

        /// <summary>
        /// Marca como ya pasados los hitos anteriores a la fecha inicial/cargada (sin disparar spam retroactivo).
        /// </summary>
        public void SincronizarFechaInicial(FechaMercado fechaInicial)
        {
            AsegurarCatalogoMaestro();
            _ultimaFechaProcesada = fechaInicial;
            _sincronizadoInicial = true;

            for (int i = 0; i < _catalogoMaestro.Count; i++)
            {
                DatosJuegoEmpresa j = _catalogoMaestro[i];
                if (j == null) continue;
                if (j.fechaAnuncio < fechaInicial) _hitosYaAnunciados.Add(ClaveHito(j.id, TipoAnuncioJuegoEmpresa.AnuncioOficial));
                if (j.FechaHitoReservas < fechaInicial) _hitosYaAnunciados.Add(ClaveHito(j.id, TipoAnuncioJuegoEmpresa.PicoReservasUnMesAntes));
                if (j.fechaSalida < fechaInicial) _hitosYaAnunciados.Add(ClaveHito(j.id, TipoAnuncioJuegoEmpresa.LanzamientoDisponible));
            }
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            FechaMercado fechaNueva = new FechaMercado(day, month, year);
            if (!_sincronizadoInicial || fechaNueva < _ultimaFechaProcesada)
            {
                SincronizarFechaInicial(fechaNueva);
                return;
            }

            if (fechaNueva == _ultimaFechaProcesada) return;

            bool gameplayActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            if (!gameplayActivo)
            {
                _ultimaFechaProcesada = fechaNueva;
                return;
            }

            ProcesarAnunciosParaFecha(fechaNueva, _ultimaFechaProcesada);
            _ultimaFechaProcesada = fechaNueva;
        }

        /// <summary>
        /// Evalúa todos los juegos del catálogo contra la fecha actual (o rango desde fechaAnterior si se avanzaron varios días)
        /// y dispara los anuncios correspondientes en sus 3 momentos exactos:
        /// 1) fechaAnuncio | 2) 1 mes antes de fechaSalida | 3) fechaSalida.
        /// </summary>
        public List<EventoAnuncioJuegoEmpresa> ProcesarAnunciosParaFecha(FechaMercado fechaActual, FechaMercado? fechaAnteriorOpcional = null)
        {
            AsegurarCatalogoMaestro();
            List<EventoAnuncioJuegoEmpresa> disparados = new List<EventoAnuncioJuegoEmpresa>();
            FechaMercado desde = fechaAnteriorOpcional ?? fechaActual;

            for (int i = 0; i < _catalogoMaestro.Count; i++)
            {
                DatosJuegoEmpresa j = _catalogoMaestro[i];
                if (j == null) continue;

                IntentarDispararHito(j, TipoAnuncioJuegoEmpresa.AnuncioOficial, j.fechaAnuncio, desde, fechaActual, disparados);
                IntentarDispararHito(j, TipoAnuncioJuegoEmpresa.PicoReservasUnMesAntes, j.FechaHitoReservas, desde, fechaActual, disparados);
                IntentarDispararHito(j, TipoAnuncioJuegoEmpresa.LanzamientoDisponible, j.fechaSalida, desde, fechaActual, disparados);
            }

            return disparados;
        }

        private void IntentarDispararHito(
            DatosJuegoEmpresa juego,
            TipoAnuncioJuegoEmpresa tipo,
            FechaMercado fechaHito,
            FechaMercado desde,
            FechaMercado hasta,
            List<EventoAnuncioJuegoEmpresa> disparados)
        {
            if (!fechaHito.EsValida) return;

            bool coincide = (desde == hasta)
                ? fechaHito == hasta
                : (fechaHito > desde && fechaHito <= hasta);

            if (!coincide) return;

            string clave = ClaveHito(juego.id, tipo);
            if (!_hitosYaAnunciados.Add(clave)) return;

            string mensaje = tipo switch
            {
                TipoAnuncioJuegoEmpresa.AnuncioOficial         => juego.GenerarMensajeAnuncioOficial(),
                TipoAnuncioJuegoEmpresa.PicoReservasUnMesAntes => juego.GenerarMensajePicoReservas(),
                _                                              => juego.GenerarMensajeLanzamiento()
            };

            EventoAnuncioJuegoEmpresa ev = new EventoAnuncioJuegoEmpresa
            {
                tipo = tipo,
                fechaEvento = fechaHito,
                mensaje = mensaje,
                juego = juego
            };

            _historialAnunciosPartida.Add(ev);
            disparados.Add(ev);

            // Puente preparado hacia el futuro sistema de anuncios global
            TipoAnuncioEvento tipoGlobal = tipo switch
            {
                TipoAnuncioJuegoEmpresa.AnuncioOficial         => TipoAnuncioEvento.AnuncioNuevoJuego,
                TipoAnuncioJuegoEmpresa.PicoReservasUnMesAntes => TipoAnuncioEvento.HitoReservasJuego,
                _                                              => TipoAnuncioEvento.LanzamientoJuego
            };

            DatosAnuncioJuego anuncioGlobal = new DatosAnuncioJuego
            {
                tipo = tipoGlobal,
                titulo = $"{juego.NombreEmpresa} — {juego.nombre}",
                subtitulo = mensaje,
                fecha = fechaHito.AFechaCalendario(),
                ano = fechaHito.ano,
                requierePausaTiempo = false
            };

            Debug.Log($"[JuegosEmpresas] ({fechaHito}) {mensaje}");
            OnAnuncioJuegoEmpresa?.Invoke(ev);
            OnAnuncioGlobalPreparado?.Invoke(anuncioGlobal);
        }

        private static string ClaveHito(string idJuego, TipoAnuncioJuegoEmpresa tipo) => $"{idJuego}_{(int)tipo}";

        // =====================================================================
        // API ESTÁTICA DE CONSULTA Y EXPANSIÓN (USADA POR GOTY Y ANUNCIOS)
        // =====================================================================

        public static IReadOnlyList<DatosJuegoEmpresa> ObtenerCatalogoCompleto()
        {
            AsegurarCatalogoMaestro();
            return _catalogoMaestro;
        }

        public static DatosJuegoEmpresa ObtenerJuegoPorId(string idJuego)
        {
            AsegurarCatalogoMaestro();
            if (string.IsNullOrWhiteSpace(idJuego)) return null;
            for (int i = 0; i < _catalogoMaestro.Count; i++)
            {
                if (string.Equals(_catalogoMaestro[i].id, idJuego.Trim(), StringComparison.OrdinalIgnoreCase))
                    return _catalogoMaestro[i];
            }
            return null;
        }

        public static List<DatosJuegoEmpresa> ObtenerJuegosDelAno(int ano)
        {
            AsegurarCatalogoMaestro();
            List<DatosJuegoEmpresa> lista = new List<DatosJuegoEmpresa>();
            for (int i = 0; i < _catalogoMaestro.Count; i++)
            {
                if (_catalogoMaestro[i].fechaSalida.ano == ano)
                {
                    lista.Add(_catalogoMaestro[i]);
                }
            }
            return lista;
        }

        /// <summary>
        /// Devuelve los candidatos históricos de un año convertidos a CandidatoGoty
        /// (usando notaGeneral y ventasAno para el desempate en los Game Awards).
        /// </summary>
        public static List<CandidatoGoty> ObtenerCandidatosGotyDelAno(int ano)
        {
            List<DatosJuegoEmpresa> juegos = ObtenerJuegosDelAno(ano);
            List<CandidatoGoty> candidatos = new List<CandidatoGoty>(juegos.Count);
            for (int i = 0; i < juegos.Count; i++)
            {
                candidatos.Add(juegos[i].ACandidatoGoty());
            }
            return candidatos;
        }

        /// <summary>
        /// Permite añadir títulos adicionales en tiempo de ejecución (útil para seguir expandiendo 2027+).
        /// </summary>
        public static void RegistrarJuegoAdicional(DatosJuegoEmpresa nuevoJuego)
        {
            AsegurarCatalogoMaestro();
            if (nuevoJuego == null || string.IsNullOrWhiteSpace(nuevoJuego.id)) return;
            if (ObtenerJuegoPorId(nuevoJuego.id) != null) return;
            _catalogoMaestro.Add(nuevoJuego);
        }

        // =====================================================================
        // CATÁLOGO HISTÓRICO COMPLETO: 5 JUEGOS/AÑO (2000–2026) + 2027 (FABLE)
        // =====================================================================

        private static void AsegurarCatalogoMaestro()
        {
            if (_catalogoMaestro != null) return;

            static FechaMercado F(int d, int m, int a) => new FechaMercado(d, m, a);

            _catalogoMaestro = new List<DatosJuegoEmpresa>
            {
                // ================= 2000 (5) =================
                new DatosJuegoEmpresa("zelda_mm_2000",     "The Legend of Zelda: Majora's Mask", "nintendo_epd", "Aventura",   "Ninvento 64",  95, F(18, 5, 1999), F(27, 4, 2000),   450_000L,  3_360_000L),
                new DatosJuegoEmpresa("diablo_2_2000",     "Diablo II",                          "blizzard",     "ARPG",       "PC",           88, F(28, 8, 1997), F(29, 6, 2000),   520_000L,  2_750_000L),
                new DatosJuegoEmpresa("the_sims_2000",     "The Sims",                           "maxis",        "Simulación", "PC",           92, F(15, 5, 1999), F(4, 2, 2000),    260_000L,  3_000_000L),
                new DatosJuegoEmpresa("ff9_2000",          "Final Fantasy IX",                   "square_enix",  "RPG",        "PlayMax 1",    94, F(29, 1, 2000), F(7, 7, 2000),    780_000L,  4_800_000L),
                new DatosJuegoEmpresa("jet_set_2000",      "Jet Set R|adio",                      "smilebit",     "Acción",     "Segaia Dream", 94, F(17, 9, 1999), F(29, 6, 2000),   140_000L,    950_000L),

                // ================= 2001 (5) =================
                new DatosJuegoEmpresa("halo_ce_2001",      "Halo: Combat Evolved",               "bungie",         "FPS",        "Microbox Clásica", 97, F(21, 7, 1999), F(15, 11, 2001),  350_000L,  1_500_000L),
                new DatosJuegoEmpresa("gta3_2001",         "Grand Theft Auto III",               "rockstar_games", "Acción",     "PlayMax 2",        97, F(17, 5, 2001), F(22, 10, 2001),  620_000L,  4_500_000L),
                new DatosJuegoEmpresa("mgs2_2001",         "Metal Gear Solid 2",                 "konami",         "Sigilo",     "PlayMax 2",        96, F(11, 5, 2000), F(13, 11, 2001),  850_000L,  3_800_000L),
                new DatosJuegoEmpresa("sh2_2001",          "Silent Hill 2",                      "konami",         "Terror",     "PlayMax 2",        89, F(22, 9, 2000), F(24, 9, 2001),   280_000L,  1_100_000L),
                new DatosJuegoEmpresa("ssbm_2001",         "Super Smash Bros. Melee",            "hal_laboratory", "Lucha",      "Ninvento Cube",    92, F(17, 5, 2001), F(21, 11, 2001),  420_000L,  2_200_000L),

                // ================= 2002 (5) =================
                new DatosJuegoEmpresa("metroid_prime_2002","Metroid Prime",                      "retro_studios",  "Aventura",   "Ninvento Cube",       97, F(24, 8, 2000), F(17, 11, 2002),  390_000L,  1_600_000L),
                new DatosJuegoEmpresa("gta_vc_2002",       "GTA: Vice City",                     "rockstar_games", "Acción",     "PlayMax 2",           95, F(22, 5, 2002), F(29, 10, 2002), 1_400_000L,  8_500_000L),
                new DatosJuegoEmpresa("morrowind_2002",    "The Elder Scrolls III: Morrowind",   "bethesda",       "RPG",        "PC / Microbox Clásica",89, F(12, 5, 2000), F(1, 5, 2002),    320_000L,  1_800_000L),
                new DatosJuegoEmpresa("warcraft3_2002",    "Warcraft III: Reign of Chaos",       "blizzard",       "Estrategia", "PC",                  92, F(3, 9, 1999),  F(3, 7, 2002),    650_000L,  3_000_000L),
                new DatosJuegoEmpresa("kh1_2002",          "Kingdom Hearts",                     "square_enix",    "ARPG",       "PlayMax 2",           85, F(16, 5, 2001), F(28, 3, 2002),   510_000L,  3_200_000L),

                // ================= 2003 (5) =================
                new DatosJuegoEmpresa("kotor_2003",        "Star Wars: KOTOR",                   "bioware",        "RPG",        "Microbox Clásica / PC", 94, F(25, 7, 2000), F(15, 7, 2003),  410_000L,  2_100_000L),
                new DatosJuegoEmpresa("zelda_ww_2003",     "The Legend of Zelda: Wind Waker",    "nintendo_epd",   "Aventura",   "Ninvento Cube",         96, F(22, 8, 2001), F(24, 3, 2003),  600_000L,  3_100_000L),
                new DatosJuegoEmpresa("pop_sot_2003",      "Prince of Persia: Sands of Time",    "ubisoft",        "Aventura",   "Multiplataforma",       92, F(3, 3, 2003),  F(6, 11, 2003),  290_000L,  1_800_000L),
                new DatosJuegoEmpresa("cod1_2003",         "Call of Duty",                       "infinity_ward",  "FPS",        "PC",                    91, F(8, 4, 2003),  F(29, 10, 2003), 380_000L,  2_500_000L),
                new DatosJuegoEmpresa("nfs_ug_2003",       "Need for Speed: Underground",        "ea_black_box",   "Carreras",   "Multiplataforma",       85, F(22, 4, 2003), F(17, 11, 2003), 470_000L,  4_200_000L),

                // ================= 2004 (5) =================
                new DatosJuegoEmpresa("hl2_2004",          "Half-Life 2",                        "valve",          "FPS",        "PC",                    96, F(14, 5, 2003), F(16, 11, 2004), 1_200_000L,  4_000_000L),
                new DatosJuegoEmpresa("gta_sa_2004",       "GTA: San Andreas",                   "rockstar_games", "Acción",     "PlayMax 2",             95, F(1, 3, 2004),  F(26, 10, 2004), 2_000_000L, 12_000_000L),
                new DatosJuegoEmpresa("halo2_2004",        "Halo 2",                             "bungie",         "FPS",        "Microbox Clásica",      95, F(8, 8, 2002),  F(9, 11, 2004),  1_500_000L,  6_300_000L),
                new DatosJuegoEmpresa("wow_2004",          "World of Warcraft",                  "blizzard",       "MMORPG",     "PC",                    93, F(2, 9, 2001),  F(23, 11, 2004),   900_000L,  1_800_000L),
                new DatosJuegoEmpresa("mgs3_2004",         "Metal Gear Solid 3: Snake Eater",    "konami",         "Sigilo",     "PlayMax 2",             91, F(14, 5, 2003), F(17, 11, 2004),   680_000L,  2_600_000L),

                // ================= 2005 (5) =================
                new DatosJuegoEmpresa("re4_2005",          "Resident Evil 4",                    "capcom",              "Terror",   "Ninvento Cube / PlayMax 2", 96, F(13, 11, 2002), F(11, 1, 2005),  720_000L,  3_600_000L),
                new DatosJuegoEmpresa("sotc_2005",         "Shadow of the Colossus",             "team_ico",            "Aventura", "PlayMax 2",                 91, F(24, 9, 2004),  F(18, 10, 2005), 280_000L,  1_200_000L),
                new DatosJuegoEmpresa("gow1_2005",         "God of War",                         "santa_monica_studio", "Acción",   "PlayMax 2",                 94, F(12, 5, 2004),  F(22, 3, 2005),  440_000L,  2_800_000L),
                new DatosJuegoEmpresa("gh1_2005",          "Guitar Hero",                        "harmonix",            "Ritmo",    "PlayMax 2",                 91, F(18, 5, 2005),  F(8, 11, 2005),  260_000L,  1_500_000L),
                new DatosJuegoEmpresa("nfs_mw_2005",       "Need for Speed: Most Wanted",        "ea_black_box",        "Carreras", "Multiplataforma",           83, F(11, 4, 2005),  F(15, 11, 2005), 650_000L,  6_000_000L),

                // ================= 2006 (5) =================
                new DatosJuegoEmpresa("oblivion_2006",     "The Elder Scrolls IV: Oblivion",     "bethesda",       "RPG",        "Microbox 360 / PC",     94, F(10, 9, 2004),  F(20, 3, 2006),  880_000L,  3_500_000L),
                new DatosJuegoEmpresa("zelda_tp_2006",     "The Legend of Zelda: Twilight Princess","nintendo_epd","Aventura",   "Ninvento Vii / Cube",   95, F(11, 5, 2004),  F(19, 11, 2006), 1_100_000L, 4_500_000L),
                new DatosJuegoEmpresa("gears1_2006",       "Gears of War",                       "epic_games",     "Acción",     "Microbox 360",          94, F(16, 5, 2005),  F(7, 11, 2006),  920_000L,  3_200_000L),
                new DatosJuegoEmpresa("wii_sports_2006",   "Wii Sports",                         "nintendo_epd",   "Deportes",   "Ninvento Vii",          76, F(9, 5, 2006),   F(19, 11, 2006), 1_300_000L, 3_200_000L),
                new DatosJuegoEmpresa("okami_2006",        "Okami",                              "clover_studio",  "Aventura",   "PlayMax 2",             93, F(21, 4, 2004),  F(20, 4, 2006),  150_000L,    600_000L),

                // ================= 2007 (5) =================
                new DatosJuegoEmpresa("smg_2007",          "Super Mario Galaxy",                 "nintendo_epd",     "Plataformas", "Ninvento Vii",       97, F(9, 5, 2006),   F(1, 11, 2007),  1_250_000L,  5_500_000L),
                new DatosJuegoEmpresa("bioshock_2007",     "BioShock",                           "irrational_games", "FPS",         "Microbox 360 / PC",  96, F(11, 10, 2004), F(21, 8, 2007),    680_000L,  2_400_000L),
                new DatosJuegoEmpresa("cod4_2007",         "Call of Duty 4: Modern Warfare",     "infinity_ward",    "FPS",         "Multiplataforma",    94, F(28, 4, 2007),  F(5, 11, 2007),  1_800_000L,  7_200_000L),
                new DatosJuegoEmpresa("portal_2007",       "Portal (The Orange Box)",            "valve",            "Puzle",       "PC / Multiplataforma",96, F(18, 7, 2006), F(10, 10, 2007),   750_000L,  3_000_000L),
                new DatosJuegoEmpresa("mass_effect_2007",  "Mass Effect",                        "bioware",          "RPG",         "Microbox 360",       91, F(4, 10, 2005),  F(20, 11, 2007),   540_000L,  1_700_000L),

                // ================= 2008 (5) =================
                new DatosJuegoEmpresa("gta4_2008",         "Grand Theft Auto IV",                "rockstar_games", "Acción",      "PlayMax 3 / Microbox 360", 98, F(9, 5, 2006),  F(29, 4, 2008), 3_600_000L, 13_000_000L),
                new DatosJuegoEmpresa("fallout3_2008",     "Fallout 3",                          "bethesda",       "RPG",         "Multiplataforma",          93, F(12, 7, 2004), F(28, 10, 2008),1_250_000L,  4_700_000L),
                new DatosJuegoEmpresa("mgs4_2008",         "Metal Gear Solid 4",                 "konami",         "Sigilo",      "PlayMax 3",                94, F(16, 5, 2005), F(12, 6, 2008), 1_300_000L,  4_500_000L),
                new DatosJuegoEmpresa("lbp_2008",          "LittleBigPlanet",                    "media_molecule", "Plataformas", "PlayMax 3",                95, F(7, 3, 2007),  F(27, 10, 2008),  600_000L,  2_200_000L),
                new DatosJuegoEmpresa("l4d_2008",          "Left 4 Dead",                        "valve",          "FPS",         "PC / Microbox 360",        89, F(20, 11, 2006),F(17, 11, 2008),  520_000L,  2_500_000L),

                // ================= 2009 (5) =================
                new DatosJuegoEmpresa("uncharted2_2009",   "Uncharted 2: Among Thieves",         "naughty_dog",    "Aventura",    "PlayMax 3",           96, F(1, 12, 2008),  F(13, 10, 2009), 1_100_000L,  3_800_000L),
                new DatosJuegoEmpresa("arkham_asylum_2009","Batman: Arkham Asylum",              "rocksteady",     "Acción",      "Multiplataforma",     92, F(12, 8, 2008),  F(25, 8, 2009),    780_000L,  3_200_000L),
                new DatosJuegoEmpresa("ac2_2009",          "Assassin's Creed II",                "ubisoft",        "Aventura",    "Multiplataforma",     91, F(16, 4, 2009),  F(17, 11, 2009), 1_650_000L,  6_000_000L),
                new DatosJuegoEmpresa("demons_souls_2009", "Demon's Souls",                      "fromsoftware",   "Soulslike",   "PlayMax 3",           89, F(2, 10, 2008),  F(5, 2, 2009),     180_000L,  1_000_000L),
                new DatosJuegoEmpresa("lol_2009",          "League of Legends",                  "riot_games",     "MOBA",        "PC",                  78, F(7, 10, 2008),  F(27, 10, 2009),   300_000L,  2_000_000L),

                // ================= 2010 (5) =================
                new DatosJuegoEmpresa("rdr1_2010",         "Red Dead Redemption",                "rockstar_games",      "Aventura",    "PlayMax 3 / Microbox 360", 95, F(4, 2, 2009),  F(18, 5, 2010), 1_900_000L,  8_000_000L),
                new DatosJuegoEmpresa("me2_2010",          "Mass Effect 2",                      "bioware",             "RPG",         "Microbox 360 / PC",        96, F(17, 3, 2009), F(26, 1, 2010), 1_100_000L,  3_000_000L),
                new DatosJuegoEmpresa("smg2_2010",         "Super Mario Galaxy 2",               "nintendo_epd",        "Plataformas", "Ninvento Vii",             97, F(2, 6, 2009),  F(23, 5, 2010), 1_300_000L,  5_600_000L),
                new DatosJuegoEmpresa("sc2_2010",          "StarCraft II: Wings of Liberty",     "blizzard",            "Estrategia",  "PC",                       93, F(19, 5, 2007), F(27, 7, 2010), 1_500_000L,  4_500_000L),
                new DatosJuegoEmpresa("gow3_2010",         "God of War III",                     "santa_monica_studio", "Acción",      "PlayMax 3",                92, F(15, 7, 2008), F(16, 3, 2010), 1_150_000L,  3_500_000L),

                // ================= 2011 (5) =================
                new DatosJuegoEmpresa("skyrim_2011",       "The Elder Scrolls V: Skyrim",        "bethesda",       "RPG",        "Multiplataforma", 96, F(11, 12, 2010), F(11, 11, 2011), 3_500_000L, 10_000_000L),
                new DatosJuegoEmpresa("portal2_2011",      "Portal 2",                           "valve",          "Puzle",      "Multiplataforma", 95, F(5, 3, 2010),   F(19, 4, 2011),  1_350_000L,  4_000_000L),
                new DatosJuegoEmpresa("arkham_city_2011",  "Batman: Arkham City",                "rocksteady",     "Acción",     "Multiplataforma", 96, F(12, 12, 2009), F(18, 10, 2011), 1_900_000L,  6_000_000L),
                new DatosJuegoEmpresa("dark_souls_2011",   "Dark Souls",                         "fromsoftware",   "Soulslike",  "Multiplataforma", 89, F(16, 9, 2010),  F(22, 9, 2011),    580_000L,  2_300_000L),
                new DatosJuegoEmpresa("minecraft_2011",    "Minecraft (1.0)",                    "mojang",         "Sandbox",    "PC / Multiplataforma", 93, F(17, 5, 2009), F(18, 11, 2011), 1_400_000L, 4_200_000L),

                // ================= 2012 (5) =================
                new DatosJuegoEmpresa("twd_2012",          "The Walking Dead: Season One",       "telltale_games",  "Aventura",  "Multiplataforma", 92, F(18, 2, 2011),  F(24, 4, 2012),    450_000L,  4_800_000L),
                new DatosJuegoEmpresa("journey_2012",      "Journey",                            "thatgamecompany", "Aventura",  "PlayMax 3",       92, F(15, 6, 2010),  F(13, 3, 2012),    320_000L,  1_800_000L),
                new DatosJuegoEmpresa("dishonored_2012",   "Dishonored",                         "arkane",          "Sigilo",    "Multiplataforma", 91, F(7, 7, 2011),   F(9, 10, 2012),    780_000L,  3_000_000L),
                new DatosJuegoEmpresa("borderlands2_2012", "Borderlands 2",                      "gearbox",         "FPS",       "Multiplataforma", 90, F(3, 8, 2011),   F(18, 9, 2012),  1_600_000L,  5_500_000L),
                new DatosJuegoEmpresa("farcry3_2012",      "Far Cry 3",                          "ubisoft",         "FPS",       "Multiplataforma", 91, F(6, 6, 2011),   F(29, 11, 2012), 1_400_000L,  4_500_000L),

                // ================= 2013 (5) =================
                new DatosJuegoEmpresa("tlou_2013",         "The Last of Us",                     "naughty_dog",      "Aventura",    "PlayMax 3",       95, F(10, 12, 2011), F(14, 6, 2013),  1_800_000L,  6_000_000L),
                new DatosJuegoEmpresa("gta5_2013",         "Grand Theft Auto V",                 "rockstar_games",   "Acción",      "PlayMax 3 / Microbox 360", 97, F(25, 10, 2011), F(17, 9, 2013), 7_500_000L, 32_500_000L),
                new DatosJuegoEmpresa("bioshock_inf_2013", "BioShock Infinite",                  "irrational_games", "FPS",         "Multiplataforma", 94, F(12, 8, 2010),  F(26, 3, 2013),  1_450_000L,  4_500_000L),
                new DatosJuegoEmpresa("sm3dw_2013",        "Super Mario 3D World",               "nintendo_epd",     "Plataformas", "Ninvento Vii U",  93, F(11, 6, 2013),  F(21, 11, 2013),   650_000L,  2_200_000L),
                new DatosJuegoEmpresa("tr_2013",           "Tomb Raider",                        "crystal_dynamics", "Aventura",    "Multiplataforma", 87, F(6, 12, 2010),  F(5, 3, 2013),   1_200_000L,  4_800_000L),

                // ================= 2014 (5) =================
                new DatosJuegoEmpresa("dai_2014",          "Dragon Age: Inquisition",            "bioware",       "RPG",        "Multiplataforma", 89, F(17, 9, 2012),  F(18, 11, 2014), 1_300_000L,  4_200_000L),
                new DatosJuegoEmpresa("bayonetta2_2014",   "Bayonetta 2",                        "platinumgames", "Acción",     "Ninvento Vii U",  91, F(13, 9, 2012),  F(20, 9, 2014),    240_000L,    850_000L),
                new DatosJuegoEmpresa("som_2014",          "Middle-earth: Shadow of Mordor",     "monolith_prod", "Acción",     "Multiplataforma", 87, F(12, 11, 2013), F(30, 9, 2014),    950_000L,  3_600_000L),
                new DatosJuegoEmpresa("hearthstone_2014",  "Hearthstone",                        "blizzard",      "Cartas",     "PC / Móvil",      88, F(22, 3, 2013),  F(11, 3, 2014),  1_100_000L,  8_000_000L),
                new DatosJuegoEmpresa("ds2_2014",          "Dark Souls II",                      "fromsoftware",  "Soulslike",  "Multiplataforma", 91, F(7, 12, 2012),  F(11, 3, 2014),    920_000L,  2_500_000L),

                // ================= 2015 (5) =================
                new DatosJuegoEmpresa("witcher3_2015",     "The Witcher 3: Wild Hunt",           "cd_projekt_red", "RPG",       "Multiplataforma", 93, F(4, 2, 2013),   F(19, 5, 2015),  1_500_000L,  9_500_000L),
                new DatosJuegoEmpresa("bloodborne_2015",   "Bloodborne",                         "fromsoftware",   "Soulslike", "PlayMax 4",       92, F(9, 6, 2014),   F(24, 3, 2015),    950_000L,  2_600_000L),
                new DatosJuegoEmpresa("mgsv_2015",         "Metal Gear Solid V: Phantom Pain",   "konami",         "Sigilo",    "Multiplataforma", 93, F(27, 3, 2013),  F(1, 9, 2015),   1_800_000L,  6_000_000L),
                new DatosJuegoEmpresa("fallout4_2015",     "Fallout 4",                          "bethesda",       "RPG",       "Multiplataforma", 88, F(3, 6, 2015),   F(10, 11, 2015), 3_800_000L, 12_500_000L),
                new DatosJuegoEmpresa("rocket_league_2015","Rocket League",                      "psyonix",        "Deportes",  "PlayMax 4 / PC",  87, F(19, 2, 2014),  F(7, 7, 2015),     350_000L,  4_000_000L),

                // ================= 2016 (5) =================
                new DatosJuegoEmpresa("uncharted4_2016",   "Uncharted 4: A Thief's End",         "naughty_dog",    "Aventura",  "PlayMax 4",       93, F(14, 11, 2013), F(10, 5, 2016),  2_200_000L,  8_700_000L),
                new DatosJuegoEmpresa("overwatch_2016",    "Overwatch",                          "blizzard",       "FPS",       "Multiplataforma", 91, F(7, 11, 2014),  F(24, 5, 2016),  2_600_000L, 15_000_000L),
                new DatosJuegoEmpresa("stardew_2016",      "Stardew Valley",                     "concernedape",   "Simulación","PC / Multiplataforma", 89, F(1, 9, 2012), F(26, 2, 2016),  180_000L,  2_500_000L),
                new DatosJuegoEmpresa("doom_2016",         "DOOM",                               "id_software",    "FPS",       "Multiplataforma", 87, F(10, 6, 2014),  F(13, 5, 2016),  1_100_000L,  3_600_000L),
                new DatosJuegoEmpresa("inside_2016",       "Inside",                             "playdead",       "Plataformas","Multiplataforma",93, F(9, 6, 2014),   F(29, 6, 2016),    220_000L,  1_400_000L),

                // ================= 2017 (5) =================
                new DatosJuegoEmpresa("botw_2017",         "The Legend of Zelda: Breath of the Wild","nintendo_epd","Aventura",   "Ninvento Switch / Vii U", 97, F(10, 6, 2014), F(3, 3, 2017),   2_100_000L,  8_200_000L),
                new DatosJuegoEmpresa("smo_2017",          "Super Mario Odyssey",                "nintendo_epd",    "Plataformas","Ninvento Switch",         97, F(13, 1, 2017), F(27, 10, 2017), 2_400_000L,  9_100_000L),
                new DatosJuegoEmpresa("hzd_2017",          "Horizon Zero Dawn",                  "guerrilla_games", "ARPG",       "PlayMax 4",               89, F(15, 6, 2015), F(28, 2, 2017),  1_600_000L,  7_600_000L),
                new DatosJuegoEmpresa("nier_auto_2017",    "NieR: Automata",                     "platinumgames",   "ARPG",       "PlayMax 4 / PC",          90, F(16, 6, 2015), F(23, 2, 2017),    620_000L,  2_500_000L),
                new DatosJuegoEmpresa("hollow_knight_2017","Hollow Knight",                      "team_cherry",     "Metroidvania","PC / Multiplataforma",   90, F(19, 11, 2014),F(24, 2, 2017),    160_000L,  1_800_000L),

                // ================= 2018 (5) =================
                new DatosJuegoEmpresa("gow_2018",          "God of War",                         "santa_monica_studio", "Acción",     "PlayMax 4",       94, F(13, 6, 2016),  F(20, 4, 2018),  2_800_000L, 10_500_000L),
                new DatosJuegoEmpresa("rdr2_2018",         "Red Dead Redemption 2",              "rockstar_games",      "Aventura",   "PlayMax 4 / Microbox One", 97, F(18, 10, 2016), F(26, 10, 2018), 6_200_000L, 23_000_000L),
                new DatosJuegoEmpresa("celeste_2018",      "Celeste",                            "exok_games",          "Plataformas","Multiplataforma", 94, F(28, 2, 2017),  F(25, 1, 2018),    140_000L,  1_200_000L),
                new DatosJuegoEmpresa("mhw_2018",          "Monster Hunter: World",              "capcom",              "ARPG",       "Multiplataforma", 90, F(12, 6, 2017),  F(26, 1, 2018),  2_400_000L, 11_000_000L),
                new DatosJuegoEmpresa("spiderman_2018",    "Marvel's Spider-Man",                "insomniac_games",     "Acción",     "PlayMax 4",       87, F(13, 6, 2016),  F(7, 9, 2018),   2_900_000L,  9_000_000L),

                // ================= 2019 (5) =================
                new DatosJuegoEmpresa("sekiro_2019",       "Sekiro: Shadows Die Twice",          "fromsoftware",       "Soulslike", "Multiplataforma", 91, F(10, 6, 2018),  F(22, 3, 2019),  1_600_000L,  5_000_000L),
                new DatosJuegoEmpresa("re2_remake_2019",   "Resident Evil 2 Remake",             "capcom",             "Terror",    "Multiplataforma", 93, F(11, 6, 2018),  F(25, 1, 2019),  1_900_000L,  5_800_000L),
                new DatosJuegoEmpresa("control_2019",      "Control",                            "remedy",             "Acción",    "Multiplataforma", 85, F(11, 6, 2018),  F(27, 8, 2019),    520_000L,  2_000_000L),
                new DatosJuegoEmpresa("disco_elysium_2019","Disco Elysium",                      "za_um",              "RPG",       "PC",              91, F(15, 3, 2018),  F(15, 10, 2019),   190_000L,  1_100_000L),
                new DatosJuegoEmpresa("death_stranding_2019","Death Stranding",                  "kojima_productions", "Aventura",  "PlayMax 4",       86, F(13, 6, 2016),  F(8, 11, 2019),  1_700_000L,  3_600_000L),

                // ================= 2020 (5) =================
                new DatosJuegoEmpresa("tlou2_2020",        "The Last of Us Part II",             "naughty_dog",      "Aventura",   "PlayMax 4",       93, F(3, 12, 2016),  F(19, 6, 2020),  3_200_000L,  7_500_000L),
                new DatosJuegoEmpresa("hades_2020",        "Hades",                              "supergiant_games", "Roguelike",  "PC / Ninvento Switch", 93, F(6, 12, 2018), F(17, 9, 2020), 650_000L,  3_200_000L),
                new DatosJuegoEmpresa("ghost_tsu_2020",    "Ghost of Tsushima",                  "sucker_punch",     "Acción",     "PlayMax 4",       88, F(30, 10, 2017), F(17, 7, 2020),  1_900_000L,  6_500_000L),
                new DatosJuegoEmpresa("ff7r_2020",         "Final Fantasy VII Remake",           "square_enix",      "RPG",        "PlayMax 4",       88, F(15, 6, 2015),  F(10, 4, 2020),  2_500_000L,  5_000_000L),
                new DatosJuegoEmpresa("acnh_2020",         "Animal Crossing: New Horizons",      "nintendo_epd",     "Simulación", "Ninvento Switch", 90, F(13, 9, 2018),  F(20, 3, 2020),  4_200_000L, 31_180_000L),

                // ================= 2021 (5) =================
                new DatosJuegoEmpresa("ittakestwo_2021",   "It Takes Two",                       "hazelight",        "Aventura",     "Multiplataforma",     89, F(18, 6, 2020),  F(26, 3, 2021),    680_000L,  5_000_000L),
                new DatosJuegoEmpresa("fh5_2021",          "Forza Horizon 5",                    "playground_games", "Carreras",     "Microbox Series / PC",92, F(13, 6, 2021),  F(9, 11, 2021),  1_800_000L,  9_000_000L),
                new DatosJuegoEmpresa("metroid_dread_2021","Metroid Dread",                      "mercurysteam",     "Metroidvania", "Ninvento Switch",     88, F(15, 6, 2021),  F(8, 10, 2021),    950_000L,  2_900_000L),
                new DatosJuegoEmpresa("ratchet_ra_2021",   "Ratchet & Clank: Rift Apart",        "insomniac_games",  "Plataformas",  "PlayMax 5",           88, F(11, 6, 2020),  F(11, 6, 2021),    850_000L,  2_200_000L),
                new DatosJuegoEmpresa("returnal_2021",     "Returnal",                           "housemarque",      "Roguelike",    "PlayMax 5",           86, F(11, 6, 2020),  F(30, 4, 2021),    460_000L,  1_100_000L),

                // ================= 2022 (5) =================
                new DatosJuegoEmpresa("elden_ring_2022",   "Elden Ring",                         "fromsoftware",        "Soulslike", "Multiplataforma", 96, F(9, 6, 2019),   F(25, 2, 2022),  3_500_000L, 17_500_000L),
                new DatosJuegoEmpresa("gow_rag_2022",      "God of War Ragnarök",                "santa_monica_studio", "Acción",    "PlayMax 5 / PlayMax 4", 94, F(16, 9, 2020), F(9, 11, 2022), 3_800_000L, 11_000_000L),
                new DatosJuegoEmpresa("stray_2022",        "Stray",                              "bluetwelve",          "Aventura",  "PlayMax 5 / PC",  84, F(11, 6, 2020),  F(19, 7, 2022),    650_000L,  3_400_000L),
                new DatosJuegoEmpresa("vampire_surv_2022", "Vampire Survivors",                  "poncle",              "Roguelike", "PC / Multiplataforma", 88, F(17, 12, 2021), F(20, 10, 2022), 300_000L, 4_200_000L),
                new DatosJuegoEmpresa("xc3_2022",          "Xenoblade Chronicles 3",             "monolith_soft",       "RPG",       "Ninvento Switch", 89, F(9, 2, 2022),   F(29, 7, 2022),    740_000L,  1_860_000L),

                // ================= 2023 (5) =================
                new DatosJuegoEmpresa("bg3_2023",          "Baldur's Gate 3",                    "larian_studios", "RPG",        "PC / PlayMax 5",  96, F(6, 6, 2019),   F(3, 8, 2023),   2_500_000L, 10_500_000L),
                new DatosJuegoEmpresa("totk_2023",         "The Legend of Zelda: Tears of the Kingdom", "nintendo_epd", "Aventura", "Ninvento Switch", 96, F(11, 6, 2019), F(12, 5, 2023), 4_800_000L, 20_280_000L),
                new DatosJuegoEmpresa("alan_wake2_2023",   "Alan Wake 2",                        "remedy",         "Terror",     "Multiplataforma", 89, F(9, 12, 2021),  F(27, 10, 2023),   620_000L,  1_800_000L),
                new DatosJuegoEmpresa("re4_remake_2023",   "Resident Evil 4 Remake",             "capcom",         "Terror",     "Multiplataforma", 93, F(2, 6, 2022),   F(24, 3, 2023),  2_200_000L,  6_500_000L),
                new DatosJuegoEmpresa("spiderman2_2023",   "Marvel's Spider-Man 2",              "insomniac_games","Acción",     "PlayMax 5",       90, F(9, 9, 2021),   F(20, 10, 2023), 3_100_000L, 10_000_000L),

                // ================= 2024 (5) =================
                new DatosJuegoEmpresa("astro_bot_2024",    "Astro Bot",                          "team_asobi",   "Plataformas", "PlayMax 5",       94, F(30, 5, 2024),  F(6, 9, 2024),     850_000L,  2_300_000L),
                new DatosJuegoEmpresa("wukong_2024",       "Black Myth: Wukong",                 "game_science", "ARPG",        "PC / PlayMax 5",  84, F(20, 8, 2020),  F(20, 8, 2024),  4_500_000L, 20_000_000L),
                new DatosJuegoEmpresa("metaphor_2024",     "Metaphor: ReFantazio",               "atlus",        "RPG",         "Multiplataforma", 94, F(11, 6, 2023),  F(11, 10, 2024),   920_000L,  2_200_000L),
                new DatosJuegoEmpresa("ff7_rebirth_2024",  "Final Fantasy VII Rebirth",          "square_enix",  "RPG",         "PlayMax 5",       92, F(16, 6, 2022),  F(29, 2, 2024),  1_850_000L,  3_600_000L),
                new DatosJuegoEmpresa("balatro_2024",      "Balatro",                            "localthunk",   "Roguelike",   "Multiplataforma", 90, F(22, 6, 2023),  F(20, 2, 2024),    180_000L,  5_000_000L),

                // ================= 2025 (5) =================
                new DatosJuegoEmpresa("expedition33_2025", "Clair Obscur: Expedition 33",        "sandfall_interactive", "RPG",        "Multiplataforma",  93, F(9, 6, 2024),   F(24, 4, 2025),    950_000L,  4_500_000L),
                new DatosJuegoEmpresa("kcd2_2025",         "Kingdom Come: Deliverance II",       "warhorse_studios",     "RPG",        "Multiplataforma",  89, F(18, 4, 2024),  F(4, 2, 2025),   1_300_000L,  4_800_000L),
                new DatosJuegoEmpresa("mhwilds_2025",      "Monster Hunter Wilds",               "capcom",               "ARPG",       "Multiplataforma",  90, F(7, 12, 2023),  F(28, 2, 2025),  3_900_000L, 12_000_000L),
                new DatosJuegoEmpresa("ds2_2025",          "Death Stranding 2: On the Beach",    "kojima_productions",   "Aventura",   "PlayMax 5",        91, F(8, 12, 2022),  F(26, 6, 2025),  1_900_000L,  5_200_000L),
                new DatosJuegoEmpresa("mp4_beyond_2025",   "Metroid Prime 4: Beyond",            "retro_studios",        "Aventura",   "Ninvento Switch 2",91, F(13, 6, 2017),  F(14, 11, 2025), 1_650_000L,  4_600_000L),

                // ================= 2026 (5 — Crimson Desert de Pearl Abyss en lugar de Fable) =================
                new DatosJuegoEmpresa("gta6_2026",         "GTA VI",                             "rockstar_games",  "Acción",    "PlayMax 5 / Microbox Series", 97, F(4, 12, 2023),  F(19, 11, 2026), 15_000_000L, 35_000_000L),
                new DatosJuegoEmpresa("crimson_desert_2026","Crimson Desert",                    "pearl_abyss",     "ARPG",      "Multiplataforma",             89, F(14, 11, 2019), F(19, 3, 2026),   2_200_000L,  6_800_000L),
                new DatosJuegoEmpresa("wolverine_2026",    "Marvel's Wolverine",                 "insomniac_games", "Acción",    "PlayMax 5",                   91, F(9, 9, 2021),   F(25, 9, 2026),   3_100_000L,  9_200_000L),
                new DatosJuegoEmpresa("saros_2026",        "Saros",                              "housemarque",     "Roguelike", "PlayMax 5",                   89, F(12, 2, 2025),  F(24, 4, 2026),     820_000L,  2_600_000L),
                new DatosJuegoEmpresa("silksong_2026",     "Hollow Knight: Silksong",            "team_cherry",     "Metroidvania","Multiplataforma",            94, F(14, 2, 2019),  F(12, 6, 2026),   2_400_000L,  7_500_000L),

                // ================= 2027 (8 — comienza con Fable) =================
                new DatosJuegoEmpresa("fable_2027",        "Fable",                              "playground_games","RPG",       "Microbox Series / PC",        86, F(23, 7, 2020),  F(18, 11, 2027),  1_850_000L,  5_600_000L),

                // ================= EXTRAS 2000 (+3 → 8 total) =================
                new DatosJuegoEmpresa("deus_ex_2000",      "Deus Ex",                            "ion_storm",      "RPG",         "PC",                   90, F(15, 5, 1998),  F(23, 6, 2000),   180_000L,  1_000_000L),
                new DatosJuegoEmpresa("thps2_2000",        "Tony Hawk's Pro Skater 2",           "neversoft",      "Deportes",    "PlayMax 1 / PC",       98, F(12, 1, 2000),  F(20, 9, 2000),   540_000L,  4_200_000L),
                new DatosJuegoEmpresa("perfect_dark_2000", "Perfect Dark",                       "rare",           "FPS",         "Ninvento 64",          97, F(28, 5, 1998),  F(22, 5, 2000),   410_000L,  2_500_000L),

                // ================= EXTRAS 2001 (+3 → 8 total) =================
                new DatosJuegoEmpresa("dmc1_2001",         "Devil May Cry",                      "capcom",         "Acción",      "PlayMax 2",            94, F(22, 9, 2000),  F(23, 8, 2001),   380_000L,  2_160_000L),
                new DatosJuegoEmpresa("max_payne_2001",    "Max Payne",                          "remedy",         "Acción",      "PC / PlayMax 2",       89, F(28, 5, 1998),  F(23, 7, 2001),   310_000L,  2_400_000L),
                new DatosJuegoEmpresa("ff10_2001",         "Final Fantasy X",                    "square_enix",    "RPG",         "PlayMax 2",            92, F(29, 1, 2000),  F(19, 7, 2001), 1_100_000L,  5_000_000L),

                // ================= EXTRAS 2002 (+3 → 8 total) =================
                new DatosJuegoEmpresa("splinter_cell_2002","Tom Clancy's Splinter Cell",         "ubisoft",        "Sigilo",      "Microbox Clásica / PC",93, F(22, 5, 2002),  F(17, 11, 2002),  480_000L,  3_000_000L),
                new DatosJuegoEmpresa("sms_2002",          "Super Mario Sunshine",               "nintendo_epd",   "Plataformas", "Ninvento Cube",        92, F(22, 8, 2001),  F(19, 7, 2002),   720_000L,  3_500_000L),
                new DatosJuegoEmpresa("ratchet1_2002",     "Ratchet & Clank",                    "insomniac_games","Plataformas", "PlayMax 2",            88, F(22, 5, 2002),  F(4, 11, 2002),   320_000L,  2_100_000L),

                // ================= EXTRAS 2003 (+3 → 8 total) =================
                new DatosJuegoEmpresa("bge_2003",          "Beyond Good & Evil",                 "ubisoft",        "Aventura",    "Multiplataforma",      86, F(22, 5, 2002),  F(11, 11, 2003),  120_000L,    650_000L),
                new DatosJuegoEmpresa("mkdd_2003",         "Mario Kart: Double Dash!!",          "nintendo_epd",   "Carreras",    "Ninvento Cube",        87, F(14, 5, 2003),  F(7, 11, 2003),   680_000L,  3_800_000L),
                new DatosJuegoEmpresa("max_payne2_2003",   "Max Payne 2",                        "remedy",         "Acción",      "PC / Multiplataforma", 86, F(22, 5, 2002),  F(14, 10, 2003),  390_000L,  1_800_000L),

                // ================= EXTRAS 2004 (+3 → 8 total) =================
                new DatosJuegoEmpresa("burnout3_2004",     "Burnout 3: Takedown",                "criterion",      "Carreras",    "PlayMax 2 / Microbox Clásica", 94, F(12, 5, 2004), F(7, 9, 2004), 450_000L, 2_800_000L),
                new DatosJuegoEmpresa("fable1_2004",       "Fable",                              "lionhead",       "RPG",         "Microbox Clásica",     85, F(22, 5, 2002),  F(14, 9, 2004),   600_000L,  2_000_000L),
                new DatosJuegoEmpresa("doom3_2004",        "DOOM 3",                             "id_software",    "FPS",         "PC / Microbox Clásica",87, F(1, 6, 2000),   F(3, 8, 2004),    850_000L,  3_100_000L),

                // ================= EXTRAS 2005 (+3 → 8 total) =================
                new DatosJuegoEmpresa("dmc3_2005",         "Devil May Cry 3",                    "capcom",         "Acción",      "PlayMax 2",            87, F(12, 5, 2004),  F(17, 2, 2005),   360_000L,  1_800_000L),
                new DatosJuegoEmpresa("psychonauts_2005",  "Psychonauts",                        "double_fine",    "Plataformas", "Multiplataforma",      88, F(22, 5, 2002),  F(19, 4, 2005),   110_000L,    450_000L),
                new DatosJuegoEmpresa("civ4_2005",         "Civilization IV",                    "firaxis",        "Estrategia",  "PC",                   94, F(15, 12, 2004), F(25, 10, 2005),  420_000L,  2_200_000L),

                // ================= EXTRAS 2006 (+3 → 8 total) =================
                new DatosJuegoEmpresa("bully_2006",        "Bully",                              "rockstar_games", "Aventura",    "PlayMax 2",            87, F(16, 5, 2005),  F(17, 10, 2006),  480_000L,  1_900_000L),
                new DatosJuegoEmpresa("company_heroes_2006","Company of Heroes",                 "relic",          "Estrategia",  "PC",                   93, F(25, 4, 2005),  F(12, 9, 2006),   340_000L,  1_600_000L),
                new DatosJuegoEmpresa("ff12_2006",         "Final Fantasy XII",                  "square_enix",    "RPG",         "PlayMax 2",            92, F(19, 11, 2003), F(16, 3, 2006), 1_350_000L,  4_900_000L),

                // ================= EXTRAS 2007 (+3 → 8 total) =================
                new DatosJuegoEmpresa("halo3_2007",        "Halo 3",                             "bungie",         "FPS",         "Microbox 360",         94, F(9, 5, 2006),   F(25, 9, 2007), 1_700_000L,  8_100_000L),
                new DatosJuegoEmpresa("uncharted1_2007",   "Uncharted: Drake's Fortune",         "naughty_dog",    "Aventura",    "PlayMax 3",            88, F(8, 5, 2006),   F(19, 11, 2007),  520_000L,  2_100_000L),
                new DatosJuegoEmpresa("ac1_2007",          "Assassin's Creed",                   "ubisoft",        "Aventura",    "Multiplataforma",      81, F(9, 5, 2006),   F(13, 11, 2007),1_100_000L,  5_500_000L),

                // ================= EXTRAS 2008 (+3 → 8 total) =================
                new DatosJuegoEmpresa("dead_space_2008",   "Dead Space",                         "visceral_games", "Terror",      "Multiplataforma",      89, F(24, 9, 2007),  F(14, 10, 2008),  460_000L,  1_800_000L),
                new DatosJuegoEmpresa("gears2_2008",       "Gears of War 2",                     "epic_games",     "Acción",      "Microbox 360",         93, F(20, 2, 2008),  F(7, 11, 2008), 1_600_000L,  4_500_000L),
                new DatosJuegoEmpresa("persona4_2008",     "Persona 4",                          "atlus",          "RPG",         "PlayMax 2",            90, F(20, 3, 2008),  F(10, 7, 2008),   260_000L,    950_000L),

                // ================= EXTRAS 2009 (+3 → 8 total) =================
                new DatosJuegoEmpresa("mw2_2009",          "Call of Duty: Modern Warfare 2",     "infinity_ward",  "FPS",         "Multiplataforma",      94, F(25, 3, 2009),  F(10, 11, 2009), 3_200_000L, 14_000_000L),
                new DatosJuegoEmpresa("dao_2009",          "Dragon Age: Origins",                "bioware",        "RPG",         "PC / Multiplataforma", 91, F(12, 5, 2004),  F(3, 11, 2009),    820_000L,  3_200_000L),
                new DatosJuegoEmpresa("l4d2_2009",         "Left 4 Dead 2",                      "valve",          "FPS",         "PC / Microbox 360",    89, F(1, 6, 2009),   F(17, 11, 2009),   950_000L,  3_600_000L),

                // ================= EXTRAS 2010 (+3 → 8 total) =================
                new DatosJuegoEmpresa("fnv_2010",          "Fallout: New Vegas",                 "obsidian",       "RPG",         "Multiplataforma",      84, F(20, 4, 2009),  F(19, 10, 2010), 1_200_000L,  5_000_000L),
                new DatosJuegoEmpresa("halo_reach_2010",   "Halo: Reach",                        "bungie",         "FPS",         "Microbox 360",         91, F(1, 6, 2009),   F(14, 9, 2010),  2_200_000L,  6_800_000L),
                new DatosJuegoEmpresa("heavy_rain_2010",   "Heavy Rain",                         "quantic_dream",  "Aventura",    "PlayMax 3",            87, F(10, 5, 2006),  F(23, 2, 2010),    620_000L,  1_900_000L),

                // ================= EXTRAS 2011 (+3 → 8 total) =================
                new DatosJuegoEmpresa("uncharted3_2011",   "Uncharted 3: Drake's Deception",     "naughty_dog",    "Aventura",    "PlayMax 3",            92, F(9, 12, 2010),  F(1, 11, 2011),  1_800_000L,  5_200_000L),
                new DatosJuegoEmpresa("bf3_2011",          "Battlefield 3",                      "dice",           "FPS",         "Multiplataforma",      89, F(4, 2, 2011),   F(25, 10, 2011), 3_000_000L, 10_000_000L),
                new DatosJuegoEmpresa("terraria_2011",     "Terraria",                           "re_logic",       "Sandbox",     "PC",                   83, F(25, 4, 2011),  F(16, 5, 2011),    150_000L,  1_800_000L),

                // ================= EXTRAS 2012 (+3 → 8 total) =================
                new DatosJuegoEmpresa("xcom_eu_2012",      "XCOM: Enemy Unknown",                "firaxis",        "Estrategia",  "PC / Multiplataforma", 90, F(5, 1, 2012),   F(9, 10, 2012),    480_000L,  2_200_000L),
                new DatosJuegoEmpresa("bo2_2012",          "Call of Duty: Black Ops II",         "treyarch",       "FPS",         "Multiplataforma",      83, F(1, 5, 2012),   F(13, 11, 2012), 4_500_000L, 18_500_000L),
                new DatosJuegoEmpresa("me3_2012",          "Mass Effect 3",                      "bioware",        "RPG",         "Multiplataforma",      93, F(11, 12, 2010), F(6, 3, 2012),   1_900_000L,  5_200_000L),

                // ================= EXTRAS 2013 (+3 → 8 total) =================
                new DatosJuegoEmpresa("ac4_bf_2013",       "Assassin's Creed IV: Black Flag",    "ubisoft",        "Aventura",    "Multiplataforma",      88, F(4, 3, 2013),   F(29, 10, 2013), 2_400_000L, 10_000_000L),
                new DatosJuegoEmpresa("dota2_2013",        "Dota 2",                             "valve",          "MOBA",        "PC",                   90, F(13, 10, 2010), F(9, 7, 2013),     900_000L,  6_500_000L),
                new DatosJuegoEmpresa("fe_awakening_2013", "Fire Emblem: Awakening",             "monolith_soft_ext","Estrategia","Ninvento Vii U / Portátil", 92, F(13, 9, 2011), F(4, 2, 2013), 380_000L, 1_900_000L),

                // ================= EXTRAS 2014 (+3 → 8 total) =================
                new DatosJuegoEmpresa("alien_iso_2014",    "Alien: Isolation",                   "creative_assembly","Terror",    "Multiplataforma",      81, F(7, 1, 2014),   F(7, 10, 2014),    520_000L,  2_100_000L),
                new DatosJuegoEmpresa("wolf_tno_2014",     "Wolfenstein: The New Order",         "machinegames",   "FPS",         "Multiplataforma",      81, F(7, 5, 2013),   F(20, 5, 2014),    640_000L,  2_900_000L),
                new DatosJuegoEmpresa("mk8_2014",          "Mario Kart 8",                       "nintendo_epd",   "Carreras",    "Ninvento Vii U",       88, F(11, 6, 2013),  F(29, 5, 2014),  1_100_000L,  4_770_000L),

                // ================= EXTRAS 2015 (+3 → 8 total) =================
                new DatosJuegoEmpresa("undertale_2015",    "Undertale",                          "toby_fox",       "RPG",         "PC",                   92, F(25, 6, 2013),  F(15, 9, 2015),    140_000L,  2_200_000L),
                new DatosJuegoEmpresa("ori_bf_2015",       "Ori and the Blind Forest",           "moon_studios",   "Metroidvania","Microbox One / PC",    88, F(9, 6, 2014),   F(11, 3, 2015),    320_000L,  1_800_000L),
                new DatosJuegoEmpresa("splatoon_2015",     "Splatoon",                           "nintendo_epd",   "Acción",      "Ninvento Vii U",       81, F(10, 6, 2014),  F(28, 5, 2015),    650_000L,  4_060_000L),

                // ================= EXTRAS 2016 (+3 → 8 total) =================
                new DatosJuegoEmpresa("titanfall2_2016",   "Titanfall 2",                        "respawn",        "FPS",         "Multiplataforma",      89, F(12, 6, 2016),  F(28, 10, 2016),   820_000L,  4_000_000L),
                new DatosJuegoEmpresa("ds3_2016",          "Dark Souls III",                     "fromsoftware",   "Soulslike",   "Multiplataforma",      89, F(15, 6, 2015),  F(12, 4, 2016),  1_350_000L,  4_800_000L),
                new DatosJuegoEmpresa("dishonored2_2016",  "Dishonored 2",                       "arkane",         "Sigilo",      "Multiplataforma",      88, F(14, 6, 2015),  F(11, 11, 2016),   780_000L,  2_500_000L),

                // ================= EXTRAS 2017 (+3 → 8 total) =================
                new DatosJuegoEmpresa("persona5_2017",     "Persona 5",                          "atlus",          "RPG",         "PlayMax 4 / PlayMax 3",93, F(24, 11, 2013), F(4, 4, 2017),     850_000L,  2_700_000L),
                new DatosJuegoEmpresa("dos2_2017",         "Divinity: Original Sin 2",           "larian_studios", "RPG",         "PC / Multiplataforma", 93, F(26, 8, 2015),  F(14, 9, 2017),    520_000L,  2_400_000L),
                new DatosJuegoEmpresa("cuphead_2017",      "Cuphead",                            "studio_mdhr",    "Acción",      "Microbox One / PC",    88, F(9, 6, 2014),   F(29, 9, 2017),    460_000L,  2_600_000L),

                // ================= EXTRAS 2018 (+3 → 8 total) =================
                new DatosJuegoEmpresa("ssbu_2018",         "Super Smash Bros. Ultimate",         "nintendo_epd",   "Lucha",       "Ninvento Switch",      93, F(8, 3, 2018),   F(7, 12, 2018),  3_600_000L, 12_080_000L),
                new DatosJuegoEmpresa("fh4_2018",          "Forza Horizon 4",                    "playground_games","Carreras",   "Microbox One / PC",    92, F(10, 6, 2018),  F(2, 10, 2018),  1_300_000L,  6_000_000L),
                new DatosJuegoEmpresa("ac_odyssey_2018",   "Assassin's Creed Odyssey",           "ubisoft",        "ARPG",        "Multiplataforma",      86, F(11, 6, 2018),  F(5, 10, 2018),  2_200_000L,  7_500_000L),

                // ================= EXTRAS 2019 (+3 → 8 total) =================
                new DatosJuegoEmpresa("outer_wilds_2019",  "Outer Wilds",                        "mobius_digital", "Aventura",    "Multiplataforma",      85, F(28, 3, 2015),  F(28, 5, 2019),    180_000L,  1_500_000L),
                new DatosJuegoEmpresa("dmc5_2019",         "Devil May Cry 5",                    "capcom",         "Acción",      "Multiplataforma",      89, F(10, 6, 2018),  F(8, 3, 2019),   1_200_000L,  3_500_000L),
                new DatosJuegoEmpresa("slay_spire_2019",   "Slay the Spire",                     "mega_crit",      "Roguelike",   "PC / Multiplataforma", 89, F(14, 11, 2017), F(23, 1, 2019),    340_000L,  2_800_000L),

                // ================= EXTRAS 2020 (+3 → 8 total) =================
                new DatosJuegoEmpresa("doom_eternal_2020", "DOOM Eternal",                       "id_software",    "FPS",         "Multiplataforma",      88, F(10, 6, 2018),  F(20, 3, 2020),  1_900_000L,  5_500_000L),
                new DatosJuegoEmpresa("hl_alyx_2020",      "Half-Life: Alyx",                    "valve",          "FPS",         "PC",                   93, F(18, 11, 2019), F(23, 3, 2020),    780_000L,  2_400_000L),
                new DatosJuegoEmpresa("genshin_2020",      "Genshin Impact",                     "mihoyo",         "ARPG",        "Multiplataforma",      84, F(8, 6, 2019),   F(28, 9, 2020),  5_200_000L, 18_000_000L),

                // ================= EXTRAS 2021 (+3 → 8 total) =================
                new DatosJuegoEmpresa("re_village_2021",   "Resident Evil Village",              "capcom",         "Terror",      "Multiplataforma",      84, F(11, 6, 2020),  F(7, 5, 2021),   2_100_000L,  5_700_000L),
                new DatosJuegoEmpresa("psychonauts2_2021", "Psychonauts 2",                      "double_fine",    "Plataformas", "Multiplataforma",      89, F(3, 12, 2015),  F(25, 8, 2021),    540_000L,  2_100_000L),
                new DatosJuegoEmpresa("hitman3_2021",      "HITMAN 3",                           "io_interactive", "Sigilo",      "Multiplataforma",      87, F(11, 6, 2020),  F(20, 1, 2021),    850_000L,  3_400_000L),

                // ================= EXTRAS 2022 (+3 → 8 total) =================
                new DatosJuegoEmpresa("hfw_2022",          "Horizon Forbidden West",             "guerrilla_games","ARPG",        "PlayMax 5 / PlayMax 4",88, F(11, 6, 2020),  F(18, 2, 2022),  2_800_000L,  8_400_000L),
                new DatosJuegoEmpresa("gt7_2022",          "Gran Turismo 7",                     "polyphony_digital","Carreras",  "PlayMax 5 / PlayMax 4",87, F(11, 6, 2020),  F(4, 3, 2022),   1_900_000L,  6_200_000L),
                new DatosJuegoEmpresa("plague_req_2022",   "A Plague Tale: Requiem",             "asobo_studio",   "Aventura",    "Multiplataforma",      85, F(13, 6, 2021),  F(18, 10, 2022),   680_000L,  2_600_000L),

                // ================= EXTRAS 2023 (+3 → 8 total) =================
                new DatosJuegoEmpresa("smbw_2023",         "Super Mario Bros. Wonder",           "nintendo_epd",   "Plataformas", "Ninvento Switch",      92, F(21, 6, 2023),  F(20, 10, 2023), 3_400_000L, 11_960_000L),
                new DatosJuegoEmpresa("hogwarts_2023",     "Hogwarts Legacy",                    "avalanche_software","ARPG",     "Multiplataforma",      84, F(16, 9, 2020),  F(10, 2, 2023),  5_500_000L, 22_000_000L),
                new DatosJuegoEmpresa("hifi_rush_2023",    "Hi-Fi RUSH",                         "tango_gameworks","Ritmo",       "Microbox Series / PC", 89, F(25, 1, 2023),  F(25, 1, 2023),    250_000L,  3_000_000L),

                // ================= EXTRAS 2024 (+3 → 8 total) =================
                new DatosJuegoEmpresa("helldivers2_2024",  "Helldivers 2",                       "arrowhead",      "Acción",      "PlayMax 5 / PC",       82, F(24, 5, 2023),  F(8, 2, 2024),   1_200_000L, 12_500_000L),
                new DatosJuegoEmpresa("sh2_remake_2024",   "Silent Hill 2 Remake",               "bloober_team",   "Terror",      "PlayMax 5 / PC",       87, F(19, 10, 2022), F(8, 10, 2024),  1_100_000L,  2_500_000L),
                new DatosJuegoEmpresa("iw_yakuza_2024",    "Like a Dragon: Infinite Wealth",     "ryu_ga_gotoku",  "RPG",         "Multiplataforma",      89, F(14, 9, 2022),  F(26, 1, 2024),    880_000L,  2_200_000L),

                // ================= EXTRAS 2025 (+3 → 8 total) =================
                new DatosJuegoEmpresa("split_fiction_2025","Split Fiction",                      "hazelight",      "Aventura",    "Multiplataforma",      91, F(12, 12, 2024), F(6, 3, 2025),   1_100_000L,  6_000_000L),
                new DatosJuegoEmpresa("ghost_yotei_2025",  "Ghost of Yōtei",                     "sucker_punch",   "Acción",      "PlayMax 5",            90, F(24, 9, 2024),  F(2, 10, 2025),  2_600_000L,  7_800_000L),
                new DatosJuegoEmpresa("doom_tda_2025",     "DOOM: The Dark Ages",                "id_software",    "FPS",         "Multiplataforma",      88, F(9, 6, 2024),   F(15, 5, 2025),  1_800_000L,  5_100_000L),

                // ================= EXTRAS 2026 (+3 → 8 total) =================
                new DatosJuegoEmpresa("re9_2026",          "Resident Evil Requiem",              "capcom",         "Terror",      "Multiplataforma",      91, F(6, 6, 2025),   F(27, 2, 2026),  2_900_000L,  8_400_000L),
                new DatosJuegoEmpresa("gears_eday_2026",   "Gears of War: E-Day",                "the_coalition",  "Acción",      "Microbox Series / PC", 89, F(9, 6, 2024),   F(10, 11, 2026), 2_100_000L,  6_200_000L),
                new DatosJuegoEmpresa("judas_2026",        "Judas",                              "ghost_story",    "FPS",         "Multiplataforma",      88, F(8, 12, 2022),  F(15, 5, 2026),  1_250_000L,  3_900_000L),

                // ================= EXTRAS 2027 (+7 → 8 total junto a Fable) =================
                new DatosJuegoEmpresa("witcher4_2027",     "The Witcher IV",                     "cd_projekt_red", "RPG",         "Multiplataforma",      95, F(12, 12, 2024), F(19, 11, 2027), 5_800_000L, 16_500_000L),
                new DatosJuegoEmpresa("intergalactic_2027","Intergalactic: The Heretic Prophet", "naughty_dog",    "Aventura",    "PlayMax 5",            93, F(12, 12, 2024), F(14, 5, 2027),  3_400_000L,  9_800_000L),
                new DatosJuegoEmpresa("tes6_2027",         "The Elder Scrolls VI",               "bethesda",       "RPG",         "Microbox Series / PC", 91, F(10, 6, 2018),  F(11, 11, 2027), 6_200_000L, 18_000_000L),
                new DatosJuegoEmpresa("mario_next_2027",   "Super Mario Universe",               "nintendo_epd",   "Plataformas", "Ninvento Switch 2",    95, F(12, 6, 2026),  F(22, 10, 2027), 4_100_000L, 14_200_000L),
                new DatosJuegoEmpresa("control2_2027",     "Control 2",                          "remedy",         "Acción",      "Multiplataforma",      89, F(11, 11, 2022), F(24, 9, 2027),  1_100_000L,  3_600_000L),
                new DatosJuegoEmpresa("blade_2027",        "Marvel's Blade",                     "arkane",         "Acción",      "Microbox Series / PC", 87, F(7, 12, 2023),  F(17, 9, 2027),  1_500_000L,  4_400_000L),
                new DatosJuegoEmpresa("okami_seq_2027",    "Ōkami Sequel",                       "capcom",         "Aventura",    "Multiplataforma",      91, F(12, 12, 2024), F(20, 8, 2027),  1_200_000L,  3_800_000L)
            };
        }
    }
}
