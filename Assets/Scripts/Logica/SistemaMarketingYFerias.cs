using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    // =========================================================================
    // ENUMS Y MODELOS POO DE MARKETING ACTIVO, HITOS Y FERIAS / WORLD PREMIERE
    // =========================================================================

    public enum TipoCanalPublicidad
    {
        RevistasPrensa = 0,
        Television = 1,
        RedesSociales = 2,
        StreamersCreadores = 3,
        CompaniaEspecializadaGlobal = 4
    }

    public enum TipoHitoDesarrollo
    {
        TeaserOficial = 0,
        TrailerGameplay = 1,
        DemoJugable = 2
    }

    public enum TipoEventoEscenario
    {
        FeriaJunioGamescom = 0,
        WorldPremiereGoty = 1
    }

    public enum FormatoPresentacionEvento
    {
        TeaserCinematico = 0,
        TrailerGameplay = 1,
        DemoYStreamersEnVivo = 2
    }

    [Serializable]
    public class DefinicionCanalPublicidad
    {
        public TipoCanalPublicidad tipo;
        public string nombre;
        public string subtitulo;
        public string descripcion;
        public int anoDesbloqueo;
        public long costoBaseIndieUSD;
        public float bonoHypeMin;
        public float bonoHypeMax;
        public bool esCampanaContinuaMensual;
        public float bonoHypeMensualContinuo;
        public bool evaluaBugsEnVivo;

        public DefinicionCanalPublicidad(
            TipoCanalPublicidad tipo,
            string nombre,
            string subtitulo,
            string descripcion,
            int anoDesbloqueo,
            long costoBaseIndieUSD,
            float bonoHypeMin,
            float bonoHypeMax,
            bool esCampanaContinuaMensual = false,
            float bonoHypeMensualContinuo = 0f,
            bool evaluaBugsEnVivo = false)
        {
            this.tipo = tipo;
            this.nombre = nombre;
            this.subtitulo = subtitulo;
            this.descripcion = descripcion;
            this.anoDesbloqueo = anoDesbloqueo;
            this.costoBaseIndieUSD = costoBaseIndieUSD;
            this.bonoHypeMin = bonoHypeMin;
            this.bonoHypeMax = bonoHypeMax;
            this.esCampanaContinuaMensual = esCampanaContinuaMensual;
            this.bonoHypeMensualContinuo = bonoHypeMensualContinuo;
            this.evaluaBugsEnVivo = evaluaBugsEnVivo;
        }
    }

    [Serializable]
    public class DefinicionHitoDesarrollo
    {
        public TipoHitoDesarrollo tipo;
        public string nombre;
        public string rangoOptimoTexto;
        public string descripcion;
        public long costoBaseIndieUSD;
        public float progresoMinimoSeguro;
        public float progresoOptimoMin;
        public float progresoOptimoMax;
        public float bonoHypeBase;
        public bool evaluaBugsEnVivo;

        public DefinicionHitoDesarrollo(
            TipoHitoDesarrollo tipo,
            string nombre,
            string rangoOptimoTexto,
            string descripcion,
            long costoBaseIndieUSD,
            float progresoMinimoSeguro,
            float progresoOptimoMin,
            float progresoOptimoMax,
            float bonoHypeBase,
            bool evaluaBugsEnVivo)
        {
            this.tipo = tipo;
            this.nombre = nombre;
            this.rangoOptimoTexto = rangoOptimoTexto;
            this.descripcion = descripcion;
            this.costoBaseIndieUSD = costoBaseIndieUSD;
            this.progresoMinimoSeguro = progresoMinimoSeguro;
            this.progresoOptimoMin = progresoOptimoMin;
            this.progresoOptimoMax = progresoOptimoMax;
            this.bonoHypeBase = bonoHypeBase;
            this.evaluaBugsEnVivo = evaluaBugsEnVivo;
        }
    }

    /// <summary>
    /// Estado serializable del marketing activo aplicado a un videojuego durante su desarrollo.
    /// Se almacena dentro de VideoJuegos.DatosProyectoVideojuego para persistencia completa.
    /// </summary>
    [Serializable]
    public class EstadoMarketingProyecto
    {
        public float deltaHypeMarketingPorcentaje = 0f;
        public long inversionMarketingTotalUSD = 0L;

        public List<TipoCanalPublicidad> canalesEjecutados = new List<TipoCanalPublicidad>();
        public List<TipoHitoDesarrollo> hitosEjecutados = new List<TipoHitoDesarrollo>();

        public bool tieneCompaniaGlobalActiva = false;
        public int ultimoMesTickCompania = -1;
        public int ultimoAnoTickCompania = -1;

        public bool presentadoEnFeriaJunio = false;
        public bool presentadoEnWorldPremiereGoty = false;

        public List<string> historialAcciones = new List<string>();

        public bool FueCanalEjecutado(TipoCanalPublicidad canal) =>
            canalesEjecutados != null && canalesEjecutados.Contains(canal);

        public bool FueHitoEjecutado(TipoHitoDesarrollo hito) =>
            hitosEjecutados != null && hitosEjecutados.Contains(hito);

        public void RegistrarCanal(TipoCanalPublicidad canal)
        {
            if (canalesEjecutados == null) canalesEjecutados = new List<TipoCanalPublicidad>();
            if (!canalesEjecutados.Contains(canal)) canalesEjecutados.Add(canal);
        }

        public void RegistrarHito(TipoHitoDesarrollo hito)
        {
            if (hitosEjecutados == null) hitosEjecutados = new List<TipoHitoDesarrollo>();
            if (!hitosEjecutados.Contains(hito)) hitosEjecutados.Add(hito);
        }

        public void AgregarDeltaHype(float delta)
        {
            deltaHypeMarketingPorcentaje = Mathf.Clamp(deltaHypeMarketingPorcentaje + delta, -20f, 90f);
        }

        public void RegistrarHistorial(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return;
            if (historialAcciones == null) historialAcciones = new List<string>();
            historialAcciones.Insert(0, texto);
            if (historialAcciones.Count > 16)
            {
                historialAcciones.RemoveRange(16, historialAcciones.Count - 16);
            }
        }
    }

    [Serializable]
    public class ReaccionPrensaEvento
    {
        public string nombreMedio = "";
        public string tonoEtiqueta = "";
        public string cita = "";
        public bool esPositiva = true;
    }

    [Serializable]
    public class ResultadoPresentacionEvento
    {
        public TipoEventoEscenario tipoEvento;
        public FormatoPresentacionEvento formato;
        public int anoEvento;
        public FechaCalendario fechaEvento;
        public string nombreEvento;
        public string nombreEstudio;
        public string nombreJuego;
        public string genero;
        public string tematica;
        public bool enTendenciaMercado;
        public string plataformasTexto;
        public bool esExclusivo;
        public string consolaExclusiva;
        public string precioTexto;
        public int progresoPorcentaje;
        public int bugsActuales;
        public string nombreMotor;
        public List<string> rasgosDestacados = new List<string>();
        public List<ReaccionPrensaEvento> reaccionesPrensa = new List<ReaccionPrensaEvento>();
        public long costoPagadoUSD;
        public float hypeAntes;
        public float hypeDespues;
        public float deltaHype;
        public string resumenImpacto;
        public bool fueRecepcionPositiva;
    }

    [Serializable]
    public class DatosPersistenciaMarketingYFerias
    {
        public List<int> anosFeriaJunioInvitados = new List<int>();
        public List<int> anosWorldPremiereGotyUsados = new List<int>();
        public int totalPresentacionesRealizadas = 0;
    }

    /// <summary>
    /// Gestor central POO de Campañas de Publicidad en Vivo, Hitos de Desarrollo,
    /// Feria de Videojuegos de Junio (Gamescom) y World Premiere en los Game Awards (Diciembre).
    /// </summary>
    public class SistemaMarketingYFerias : MonoBehaviour
    {
        public const int MesFeriaJunio = 6;
        public const int DiaFeriaJunio = 12;

        public const long CostoBaseFeriaJunioIndie = 160_000L;
        public const long CostoBaseWorldPremiereIndie = 380_000L;

        public static readonly DefinicionCanalPublicidad[] CatalogoCanales =
        {
            new DefinicionCanalPublicidad(
                TipoCanalPublicidad.RevistasPrensa,
                "Revistas y Prensa Especializada",
                "Reportajes, portadas y entrevistas en medios de videojuegos.",
                "Ideal para dar a conocer tu proyecto desde el inicio con presupuesto accesible.",
                anoDesbloqueo: 2000,
                costoBaseIndieUSD: 85_000L,
                bonoHypeMin: 6f,
                bonoHypeMax: 9.5f),

            new DefinicionCanalPublicidad(
                TipoCanalPublicidad.Television,
                "Comerciales de Televisión",
                "Anuncios en horario estelar y canales de entretenimiento.",
                "Gran alcance hacia el público general; dispara el interés previo al estreno.",
                anoDesbloqueo: 2000,
                costoBaseIndieUSD: 360_000L,
                bonoHypeMin: 11f,
                bonoHypeMax: 15.5f),

            new DefinicionCanalPublicidad(
                TipoCanalPublicidad.RedesSociales,
                "Redes Sociales y YouTube",
                "Clips virales, pauta digital y comunidad en redes.",
                "Excelente relación costo-Hype; gana bono extra si tu juego está en Tendencia.",
                anoDesbloqueo: 2007,
                costoBaseIndieUSD: 175_000L,
                bonoHypeMin: 10f,
                bonoHypeMax: 14.5f),

            new DefinicionCanalPublicidad(
                TipoCanalPublicidad.StreamersCreadores,
                "Campaña con Streamers y Creadores",
                "Creadores de contenido prueban y reaccionan a tu juego en vivo.",
                "Impacto viral enorme si el juego va limpio; si tiene muchos bugs puede volverse en tu contra.",
                anoDesbloqueo: 2011,
                costoBaseIndieUSD: 310_000L,
                bonoHypeMin: 14f,
                bonoHypeMax: 21f,
                esCampanaContinuaMensual: false,
                bonoHypeMensualContinuo: 0f,
                evaluaBugsEnVivo: true),

            new DefinicionCanalPublicidad(
                TipoCanalPublicidad.CompaniaEspecializadaGlobal,
                "Compañía Especializada de Marketing",
                "Campaña mundial integral: prensa, carteles, digital y seguimiento mensual.",
                "Sube el Hype +4.5% cada mes mientras desarrollas y amplifica +25% tus Hitos y Ferias.",
                anoDesbloqueo: 2000,
                costoBaseIndieUSD: 920_000L,
                bonoHypeMin: 9f,
                bonoHypeMax: 12f,
                esCampanaContinuaMensual: true,
                bonoHypeMensualContinuo: 4.5f)
        };

        public static readonly DefinicionHitoDesarrollo[] CatalogoHitos =
        {
            new DefinicionHitoDesarrollo(
                TipoHitoDesarrollo.TeaserOficial,
                "Teaser / Anuncio Oficial",
                "Seguro desde 5%–45% de avance",
                "Primer vistazo conceptual y logotipo. No expone bugs y enciende el interés temprano.",
                costoBaseIndieUSD: 70_000L,
                progresoMinimoSeguro: 0f,
                progresoOptimoMin: 5f,
                progresoOptimoMax: 45f,
                bonoHypeBase: 8f,
                evaluaBugsEnVivo: false),

            new DefinicionHitoDesarrollo(
                TipoHitoDesarrollo.TrailerGameplay,
                "Tráiler de Gameplay",
                "Óptimo entre 40%–85% de avance",
                "Muestra jugabilidad real en movimiento. Si se lanza antes del 30%, la prensa lo ve 'muy verde'.",
                costoBaseIndieUSD: 195_000L,
                progresoMinimoSeguro: 30f,
                progresoOptimoMin: 40f,
                progresoOptimoMax: 85f,
                bonoHypeBase: 15f,
                evaluaBugsEnVivo: false),

            new DefinicionHitoDesarrollo(
                TipoHitoDesarrollo.DemoJugable,
                "Demo Jugable Pública",
                "Óptimo entre 65%–98% (evalúa Bugs)",
                "Los jugadores prueban tu build real. Si tienes pocos bugs dispara el Hype; con muchos bugs lo desploma.",
                costoBaseIndieUSD: 240_000L,
                progresoMinimoSeguro: 45f,
                progresoOptimoMin: 65f,
                progresoOptimoMax: 98f,
                bonoHypeBase: 21f,
                evaluaBugsEnVivo: true)
        };

        private static readonly string[] MediosPrensa =
        {
            "IGNova",
            "GameSpotter",
            "EuroPixel",
            "Vandalix",
            "MetaPlay"
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private Anuncios anunciosManager;
        [SerializeField] private InterfazPresentacionEvento interfazPresentacion;

        private readonly HashSet<int> _anosFeriaJunioInvitados = new HashSet<int>();
        private readonly HashSet<int> _anosWorldPremiereGotyUsados = new HashSet<int>();
        private int _totalPresentacionesRealizadas = 0;

        public int TotalPresentacionesRealizadas => _totalPresentacionesRealizadas;

        public event Action OnMarketingActualizado;
        public event Action<ResultadoPresentacionEvento> OnPresentacionEventoCompletada;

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
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (logicaVideoJuegos == null) logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            if (consolasJuego == null) consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            if (exclusividadManager == null) exclusividadManager = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            if (anunciosManager == null) anunciosManager = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            if (interfazPresentacion == null) interfazPresentacion = GetComponent<InterfazPresentacionEvento>() ?? FindAnyObjectByType<InterfazPresentacionEvento>(FindObjectsInactive.Include);
        }

        public void ReiniciarParaNuevaPartida()
        {
            _anosFeriaJunioInvitados.Clear();
            _anosWorldPremiereGotyUsados.Clear();
            _totalPresentacionesRealizadas = 0;
            OnMarketingActualizado?.Invoke();
        }

        public DatosPersistenciaMarketingYFerias ExportarDatos()
        {
            return new DatosPersistenciaMarketingYFerias
            {
                anosFeriaJunioInvitados = new List<int>(_anosFeriaJunioInvitados),
                anosWorldPremiereGotyUsados = new List<int>(_anosWorldPremiereGotyUsados),
                totalPresentacionesRealizadas = _totalPresentacionesRealizadas
            };
        }

        public void ImportarDatos(DatosPersistenciaMarketingYFerias datos)
        {
            ReiniciarParaNuevaPartida();
            if (datos == null) return;

            if (datos.anosFeriaJunioInvitados != null)
            {
                for (int i = 0; i < datos.anosFeriaJunioInvitados.Count; i++)
                    _anosFeriaJunioInvitados.Add(datos.anosFeriaJunioInvitados[i]);
            }
            if (datos.anosWorldPremiereGotyUsados != null)
            {
                for (int i = 0; i < datos.anosWorldPremiereGotyUsados.Count; i++)
                    _anosWorldPremiereGotyUsados.Add(datos.anosWorldPremiereGotyUsados[i]);
            }
            _totalPresentacionesRealizadas = Mathf.Max(0, datos.totalPresentacionesRealizadas);
            OnMarketingActualizado?.Invoke();
        }

        // =====================================================================
        // CONSULTAS DE PROYECTO ELEGIBLE Y COSTOS ESCALADOS
        // =====================================================================

        public bool HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proyecto, out string motivoSiNo)
        {
            ResolverReferencias();
            proyecto = null;
            motivoSiNo = "";

            if (desarrolloManager == null || (!desarrolloManager.EnDesarrollo && !desarrolloManager.ListoParaLanzar) || desarrolloManager.ProyectoActual == null)
            {
                motivoSiNo = "No tienes ningún videojuego propio en desarrollo en este momento.";
                return false;
            }

            VideoJuegos.DatosProyectoVideojuego p = desarrolloManager.ProyectoActual;
            if (p.esContratoExterno)
            {
                motivoSiNo = "Los contratos externos de software no requieren campañas de marketing ni ferias.";
                return false;
            }
            if (p.esActualizacionPostLanzamiento && p.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                motivoSiNo = "Los parches de depuración no requieren campañas de marketing (sí puedes promocionar juegos principales, DLCs y Temporadas).";
                return false;
            }

            if (p.marketingActivo == null) p.marketingActivo = new EstadoMarketingProyecto();
            proyecto = p;
            return true;
        }

        public static float ObtenerMultiplicadorEscala(EscalaProduccion escala)
        {
            return escala switch
            {
                EscalaProduccion.TripleA => 3.8f,
                EscalaProduccion.DobleA  => 2.0f,
                _                        => 1.0f
            };
        }

        public static long CalcularCostoCanalUSD(DefinicionCanalPublicidad def, EscalaProduccion escala)
        {
            if (def == null) return 0L;
            double val = def.costoBaseIndieUSD * (double)ObtenerMultiplicadorEscala(escala);
            return Math.Max(10_000L, (long)Math.Round(val / 5_000d) * 5_000L);
        }

        public static long CalcularCostoHitoUSD(DefinicionHitoDesarrollo def, EscalaProduccion escala)
        {
            if (def == null) return 0L;
            double val = def.costoBaseIndieUSD * (double)ObtenerMultiplicadorEscala(escala);
            return Math.Max(10_000L, (long)Math.Round(val / 5_000d) * 5_000L);
        }

        public static long CalcularCostoEventoEscenarioUSD(
            TipoEventoEscenario tipo,
            EscalaProduccion escala,
            bool jugadorNominadoGoty = false,
            bool jugadorGanoGoty = false)
        {
            long baseCosto = tipo == TipoEventoEscenario.WorldPremiereGoty
                ? CostoBaseWorldPremiereIndie
                : CostoBaseFeriaJunioIndie;

            double val = baseCosto * (double)ObtenerMultiplicadorEscala(escala);

            if (tipo == TipoEventoEscenario.WorldPremiereGoty)
            {
                if (jugadorGanoGoty) return 0L; // Invitación VIP gratuita al estudio ganador del GOTY
                if (jugadorNominadoGoty) val *= 0.50d; // 50% descuento por estar nominado
            }

            return Math.Max(25_000L, (long)Math.Round(val / 5_000d) * 5_000L);
        }

        public static DefinicionCanalPublicidad ObtenerDefinicionCanal(TipoCanalPublicidad tipo)
        {
            for (int i = 0; i < CatalogoCanales.Length; i++)
            {
                if (CatalogoCanales[i].tipo == tipo) return CatalogoCanales[i];
            }
            return CatalogoCanales[0];
        }

        public static DefinicionHitoDesarrollo ObtenerDefinicionHito(TipoHitoDesarrollo tipo)
        {
            for (int i = 0; i < CatalogoHitos.Length; i++)
            {
                if (CatalogoHitos[i].tipo == tipo) return CatalogoHitos[i];
            }
            return CatalogoHitos[0];
        }

        public bool PuedePresentarWorldPremiereGoty(int anoGala, out VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            proyecto = null;
            if (_anosWorldPremiereGotyUsados.Contains(anoGala)) return false;
            if (!HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego p, out _)) return false;
            if (p.marketingActivo != null && p.marketingActivo.presentadoEnWorldPremiereGoty) return false;
            proyecto = p;
            return true;
        }

        // =====================================================================
        // TICK DE CALENDARIO: CAMPAÑA MENSUAL + INVITACIÓN AUTOMÁTICA FERIA JUNIO
        // =====================================================================

        private void HandleDateChanged(int day, int month, int year)
        {
            ResolverReferencias();
            bool gameplayActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            if (!gameplayActivo) return;

            // 1. Tick mensual de la Compañía Especializada de Marketing Global
            if (HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proy, out _))
            {
                EstadoMarketingProyecto mk = proy.marketingActivo;
                if (mk != null && mk.tieneCompaniaGlobalActiva &&
                    (mk.ultimoMesTickCompania != month || mk.ultimoAnoTickCompania != year))
                {
                    mk.ultimoMesTickCompania = month;
                    mk.ultimoAnoTickCompania = year;

                    DefinicionCanalPublicidad defGlobal = ObtenerDefinicionCanal(TipoCanalPublicidad.CompaniaEspecializadaGlobal);
                    float subida = defGlobal.bonoHypeMensualContinuo;
                    mk.AgregarDeltaHype(subida);
                    mk.RegistrarHistorial($"Campaña Global ({month:00}/{year}): +{subida:0.#}% Hype sostenido.");
                    desarrolloManager.RecalcularHypeProyectoActivoEnVivo();
                    OnMarketingActualizado?.Invoke();
                }

                // 2. Invitación anual automática a la Feria de Videojuegos de Junio (Gamescom)
                if (month == MesFeriaJunio && day >= DiaFeriaJunio &&
                    !_anosFeriaJunioInvitados.Contains(year) &&
                    mk != null && !mk.presentadoEnFeriaJunio &&
                    !CamaraEstudio3D.HayAlgunModalAbierto())
                {
                    _anosFeriaJunioInvitados.Add(year);
                    AbrirInvitacionEvento(TipoEventoEscenario.FeriaJunioGamescom, year, false, false);
                }
            }
        }

        public void AbrirInvitacionEvento(
            TipoEventoEscenario tipoEvento,
            int anoEvento,
            bool jugadorNominadoGoty,
            bool jugadorGanoGoty,
            Action onTerminado = null)
        {
            ResolverReferencias();
            if (!HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proy, out _))
            {
                onTerminado?.Invoke();
                return;
            }

            if (interfazPresentacion == null)
            {
                interfazPresentacion = gameObject.AddComponent<InterfazPresentacionEvento>();
            }

            interfazPresentacion.AbrirInvitacion(
                this,
                tipoEvento,
                anoEvento,
                proy,
                desarrolloManager != null ? desarrolloManager.ProgresoPorcentaje : 0f,
                desarrolloManager != null ? desarrolloManager.BugsActuales : 0,
                desarrolloManager != null ? desarrolloManager.BugsTotalesProgramados : 0,
                jugadorNominadoGoty,
                jugadorGanoGoty,
                onTerminado);
        }

        // =====================================================================
        // EJECUTAR CANALES DE PUBLICIDAD EN VIVO
        // =====================================================================

        public bool EjecutarCanalPublicidad(TipoCanalPublicidad tipo, out string mensajeResultado, out float deltaHypeAplicado)
        {
            ResolverReferencias();
            deltaHypeAplicado = 0f;

            if (!HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proy, out string motivo))
            {
                mensajeResultado = motivo;
                return false;
            }

            DefinicionCanalPublicidad def = ObtenerDefinicionCanal(tipo);
            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            int mesActual = timeControlManager != null ? timeControlManager.CurrentMonth : 1;
            int diaActual = timeControlManager != null ? timeControlManager.CurrentDay : 1;

            if (anoActual < def.anoDesbloqueo)
            {
                mensajeResultado = $"{def.nombre} se desbloquea en el año {def.anoDesbloqueo}.";
                return false;
            }

            EstadoMarketingProyecto mk = proy.marketingActivo;
            if (mk.FueCanalEjecutado(tipo))
            {
                mensajeResultado = $"Ya ejecutaste '{def.nombre}' para este proyecto.";
                return false;
            }

            long costo = CalcularCostoCanalUSD(def, proy.escalaProduccion);
            if (studioHudController != null && costo > 0L && !studioHudController.TrySpendMoney(costo))
            {
                mensajeResultado = $"Fondos insuficientes: necesitas ${costo:N0} USD.";
                return false;
            }

            float hypeAntes = proy.porcentajeHypeProyecto;
            float delta = UnityEngine.Random.Range(def.bonoHypeMin, def.bonoHypeMax);

            // Sinergias por canal
            if (tipo == TipoCanalPublicidad.RedesSociales)
            {
                ResultadoEvaluacionTendencia tend = TendenciasMercado.EvaluarProyectoGlobal(proy.idGenero, proy.idTematica);
                if (tend.bonoHypePorcentaje > 0f) delta += 3.5f;
            }
            else if (tipo == TipoCanalPublicidad.StreamersCreadores)
            {
                float progreso = desarrolloManager != null ? desarrolloManager.ProgresoPorcentaje : 50f;
                int bugs = desarrolloManager != null ? desarrolloManager.BugsActuales : 0;
                int bugsProg = Mathf.Max(1, desarrolloManager != null ? desarrolloManager.BugsTotalesProgramados : 20);
                float ratioBugs = bugs / (float)bugsProg;

                if (progreso < 35f)
                {
                    delta = -3.5f;
                }
                else if (bugs >= 24 && ratioBugs > 0.45f)
                {
                    delta = -4.5f;
                }
                else if (bugs <= 8 || ratioBugs <= 0.15f)
                {
                    delta += 4f;
                }
            }

            // Amplificador si ya tiene Compañía Especializada Global activa (excepto al contratarla a sí misma)
            if (mk.tieneCompaniaGlobalActiva && tipo != TipoCanalPublicidad.CompaniaEspecializadaGlobal && delta > 0f)
            {
                delta *= 1.25f;
            }

            delta = Mathf.Round(delta * 10f) / 10f;
            mk.RegistrarCanal(tipo);
            mk.inversionMarketingTotalUSD += costo;
            mk.AgregarDeltaHype(delta);

            if (def.esCampanaContinuaMensual)
            {
                mk.tieneCompaniaGlobalActiva = true;
                mk.ultimoMesTickCompania = mesActual;
                mk.ultimoAnoTickCompania = anoActual;
            }

            desarrolloManager.RecalcularHypeProyectoActivoEnVivo();
            float hypeDespues = proy.porcentajeHypeProyecto;
            deltaHypeAplicado = delta;

            string signo = delta >= 0f ? "+" : "";
            string resumenAccion = $"{def.nombre}: {signo}{delta:0.#}% Hype ({hypeAntes:0}% → {hypeDespues:0}%)";
            mk.RegistrarHistorial(resumenAccion);

            if (tipo == TipoCanalPublicidad.StreamersCreadores && delta < 0f)
            {
                mensajeResultado = $"¡Cuidado! Los streamers encontraron demasiados bugs o una build muy verde en '{proy.nombreVideojuego}' ({delta:0.#}% Hype).";
            }
            else if (def.esCampanaContinuaMensual)
            {
                mensajeResultado = $"¡{def.nombre} contratada! +{delta:0.#}% Hype inicial, +4.5%/mes y +25% a tus hitos y ferias.";
            }
            else
            {
                mensajeResultado = $"¡Campaña '{def.nombre}' lanzada! Hype: {hypeAntes:0}% → {hypeDespues:0}% ({signo}{delta:0.#}%).";
            }

            EmitirNoticiaMarketing($"mkt_{proy.idProyecto}_{tipo}", "MARKETING DEL ESTUDIO",
                $"{ObtenerNombreEstudio()} promociona {proy.nombreVideojuego}",
                $"{ObtenerNombreEstudio()} lanzó '{def.nombre}' para {proy.nombreVideojuego}. El interés de la comunidad pasó del {hypeAntes:0}% al {hypeDespues:0}%.",
                proy.nombreVideojuego, new FechaCalendario(diaActual, mesActual, anoActual));

            OnMarketingActualizado?.Invoke();
            return true;
        }

        // =====================================================================
        // EJECUTAR HITOS DE DESARROLLO EN VIVO (TEASER, GAMEPLAY, DEMO)
        // =====================================================================

        public bool EjecutarHitoDesarrollo(TipoHitoDesarrollo tipo, out string mensajeResultado, out float deltaHypeAplicado)
        {
            ResolverReferencias();
            deltaHypeAplicado = 0f;

            if (!HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proy, out string motivo))
            {
                mensajeResultado = motivo;
                return false;
            }

            EstadoMarketingProyecto mk = proy.marketingActivo;
            DefinicionHitoDesarrollo def = ObtenerDefinicionHito(tipo);
            if (mk.FueHitoEjecutado(tipo))
            {
                mensajeResultado = $"Ya publicaste '{def.nombre}' para este proyecto.";
                return false;
            }

            long costo = CalcularCostoHitoUSD(def, proy.escalaProduccion);
            if (studioHudController != null && costo > 0L && !studioHudController.TrySpendMoney(costo))
            {
                mensajeResultado = $"Fondos insuficientes: necesitas ${costo:N0} USD.";
                return false;
            }

            float progreso = desarrolloManager != null ? desarrolloManager.ProgresoPorcentaje : 0f;
            int bugs = desarrolloManager != null ? desarrolloManager.BugsActuales : 0;
            int bugsProg = Mathf.Max(1, desarrolloManager != null ? desarrolloManager.BugsTotalesProgramados : 20);
            float ratioBugs = bugs / (float)bugsProg;

            float hypeAntes = proy.porcentajeHypeProyecto;
            float delta;
            string detalleRecepcion;

            if (tipo == TipoHitoDesarrollo.TeaserOficial)
            {
                delta = progreso <= 50f ? UnityEngine.Random.Range(7f, 10f) : UnityEngine.Random.Range(4.5f, 7f);
                detalleRecepcion = "El teaser generó conversación y expectativa entre los fans.";
            }
            else if (tipo == TipoHitoDesarrollo.TrailerGameplay)
            {
                if (progreso < 30f)
                {
                    delta = -4.5f;
                    detalleRecepcion = "Se mostró demasiado temprano (<30%): la prensa criticó animaciones y escenarios incompletos.";
                }
                else if (progreso < 60f)
                {
                    delta = UnityEngine.Random.Range(10f, 14f);
                    detalleRecepcion = "Buen vistazo jugable que convenció a la prensa del potencial del proyecto.";
                }
                else
                {
                    delta = UnityEngine.Random.Range(14f, 18.5f);
                    detalleRecepcion = "¡Tráiler espectacular! La calidad en esta etapa disparó la expectativa.";
                }
            }
            else // DemoJugable
            {
                if (progreso < 45f)
                {
                    delta = -7.5f;
                    detalleRecepcion = "¡Error estratégico! La demo salió muy incompleta (<45%) y decepcionó a los jugadores.";
                }
                else if (bugs >= 24 && ratioBugs > 0.45f)
                {
                    delta = -8.5f;
                    detalleRecepcion = $"¡Desastre técnico! Los jugadores encontraron {bugs} bugs en la demo y el Hype cayó.";
                }
                else if (bugs >= 12 && ratioBugs > 0.22f)
                {
                    delta = UnityEngine.Random.Range(7f, 11f);
                    detalleRecepcion = $"La demo gustó por su jugabilidad, aunque algunos jugadores reportaron errores ({bugs} bugs).";
                }
                else
                {
                    delta = UnityEngine.Random.Range(18f, 24f);
                    detalleRecepcion = "¡Demo impecable! Casi sin errores y jugabilidad adictiva; el boca a boca explotó.";
                }
            }

            if (mk.tieneCompaniaGlobalActiva && delta > 0f)
            {
                delta *= 1.25f;
            }

            delta = Mathf.Round(delta * 10f) / 10f;
            mk.RegistrarHito(tipo);
            mk.inversionMarketingTotalUSD += costo;
            mk.AgregarDeltaHype(delta);

            desarrolloManager.RecalcularHypeProyectoActivoEnVivo();
            float hypeDespues = proy.porcentajeHypeProyecto;
            deltaHypeAplicado = delta;

            string signo = delta >= 0f ? "+" : "";
            mk.RegistrarHistorial($"{def.nombre} ({progreso:0}%): {signo}{delta:0.#}% Hype ({hypeAntes:0}% → {hypeDespues:0}%)");
            mensajeResultado = $"{detalleRecepcion} ({signo}{delta:0.#}% Hype → {hypeDespues:0}%)";

            int dia = timeControlManager != null ? timeControlManager.CurrentDay : 1;
            int mes = timeControlManager != null ? timeControlManager.CurrentMonth : 1;
            int ano = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            EmitirNoticiaMarketing($"hito_{proy.idProyecto}_{tipo}", "HITO DE DESARROLLO",
                $"{proy.nombreVideojuego}: {def.nombre}",
                $"{ObtenerNombreEstudio()} publicó '{def.nombre}' de {proy.nombreVideojuego} ({progreso:0}% completado). {detalleRecepcion}",
                proy.nombreVideojuego, new FechaCalendario(dia, mes, ano));

            OnMarketingActualizado?.Invoke();
            return true;
        }

        // =====================================================================
        // EJECUTAR PRESENTACIÓN EN ESCENARIO (FERIA DE JUNIO / WORLD PREMIERE GOTY)
        // =====================================================================

        public bool EjecutarPresentacionEnEscenario(
            TipoEventoEscenario tipoEvento,
            int anoEvento,
            FormatoPresentacionEvento formato,
            bool jugadorNominadoGoty,
            bool jugadorGanoGoty,
            out ResultadoPresentacionEvento resultado,
            out string mensajeError)
        {
            ResolverReferencias();
            resultado = null;
            mensajeError = "";

            if (!HayProyectoElegibleParaMarketing(out VideoJuegos.DatosProyectoVideojuego proy, out string motivo))
            {
                mensajeError = motivo;
                return false;
            }

            long costo = CalcularCostoEventoEscenarioUSD(tipoEvento, proy.escalaProduccion, jugadorNominadoGoty, jugadorGanoGoty);
            if (studioHudController != null && costo > 0L && !studioHudController.TrySpendMoney(costo))
            {
                mensajeError = $"Fondos insuficientes: necesitas ${costo:N0} USD para reservar este espacio.";
                return false;
            }

            EstadoMarketingProyecto mk = proy.marketingActivo;
            float progreso = desarrolloManager != null ? desarrolloManager.ProgresoPorcentaje : 0f;
            int bugs = desarrolloManager != null ? desarrolloManager.BugsActuales : 0;
            int bugsProg = Mathf.Max(1, desarrolloManager != null ? desarrolloManager.BugsTotalesProgramados : 20);
            float ratioBugs = bugs / (float)bugsProg;

            float hypeAntes = proy.porcentajeHypeProyecto;
            float delta = CalcularDeltaHypeEscenario(tipoEvento, formato, progreso, bugs, ratioBugs, proy, mk.tieneCompaniaGlobalActiva, out bool recepcionPositiva, out string resumenImpacto);

            mk.inversionMarketingTotalUSD += costo;
            mk.AgregarDeltaHype(delta);

            if (tipoEvento == TipoEventoEscenario.FeriaJunioGamescom)
            {
                mk.presentadoEnFeriaJunio = true;
                _anosFeriaJunioInvitados.Add(anoEvento);
            }
            else
            {
                mk.presentadoEnWorldPremiereGoty = true;
                _anosWorldPremiereGotyUsados.Add(anoEvento);
            }

            _totalPresentacionesRealizadas++;
            desarrolloManager.RecalcularHypeProyectoActivoEnVivo();
            float hypeDespues = proy.porcentajeHypeProyecto;

            string nombreEvento = tipoEvento == TipoEventoEscenario.WorldPremiereGoty
                ? $"THE GAME AWARDS {anoEvento} — WORLD PREMIERE"
                : $"GAMESCOM {anoEvento} — FERIA DE VIDEOJUEGOS";

            int dia = timeControlManager != null ? timeControlManager.CurrentDay : (tipoEvento == TipoEventoEscenario.WorldPremiereGoty ? 10 : DiaFeriaJunio);
            int mes = timeControlManager != null ? timeControlManager.CurrentMonth : (tipoEvento == TipoEventoEscenario.WorldPremiereGoty ? 12 : MesFeriaJunio);
            FechaCalendario fecha = new FechaCalendario(dia, mes, anoEvento);

            string plataformasTxt = ConstruirTextoPlataformas(proy, out bool esExclusivo, out string consolaExcl);
            string precioTxt = ConstruirTextoPrecio(proy);
            ResultadoEvaluacionTendencia evalTend = TendenciasMercado.EvaluarProyectoGlobal(proy.idGenero, proy.idTematica);
            List<string> rasgos = ExtraerRasgosDestacados(proy);
            List<ReaccionPrensaEvento> reacciones = GenerarReaccionesPrensa(proy, formato, progreso, bugs, ratioBugs, evalTend.bonoHypePorcentaje > 0f, recepcionPositiva, esExclusivo, consolaExcl);

            resultado = new ResultadoPresentacionEvento
            {
                tipoEvento = tipoEvento,
                formato = formato,
                anoEvento = anoEvento,
                fechaEvento = fecha,
                nombreEvento = nombreEvento,
                nombreEstudio = ObtenerNombreEstudio(),
                nombreJuego = proy.nombreVideojuego,
                genero = string.IsNullOrWhiteSpace(proy.nombreGenero) ? "Videojuego" : proy.nombreGenero,
                tematica = string.IsNullOrWhiteSpace(proy.nombreTematica) ? "Original" : proy.nombreTematica,
                enTendenciaMercado = evalTend.bonoHypePorcentaje > 0f,
                plataformasTexto = plataformasTxt,
                esExclusivo = esExclusivo,
                consolaExclusiva = consolaExcl,
                precioTexto = precioTxt,
                progresoPorcentaje = Mathf.RoundToInt(progreso),
                bugsActuales = bugs,
                nombreMotor = string.IsNullOrWhiteSpace(proy.nombreMotorGrafico) ? "Motor Estándar" : $"{proy.nombreMotorGrafico} {proy.versionMotorGrafico}".Trim(),
                rasgosDestacados = rasgos,
                reaccionesPrensa = reacciones,
                costoPagadoUSD = costo,
                hypeAntes = hypeAntes,
                hypeDespues = hypeDespues,
                deltaHype = delta,
                resumenImpacto = resumenImpacto,
                fueRecepcionPositiva = recepcionPositiva
            };

            string signo = delta >= 0f ? "+" : "";
            string cortoEvt = tipoEvento == TipoEventoEscenario.WorldPremiereGoty ? "World Premiere GOTY" : "Gamescom";
            mk.RegistrarHistorial($"{cortoEvt} ({FormatearFormato(formato)}, {progreso:0}%): {signo}{delta:0.#}% Hype ({hypeAntes:0}% → {hypeDespues:0}%)");

            EmitirNoticiaMarketing(
                $"show_{proy.idProyecto}_{tipoEvento}_{anoEvento}",
                tipoEvento == TipoEventoEscenario.WorldPremiereGoty ? "WORLD PREMIERE GOTY" : "FERIA GAMESCOM",
                $"{resultado.nombreEstudio} presentó {resultado.nombreJuego} en {cortoEvt}",
                $"{resultado.nombreEstudio} subió al escenario con '{FormatearFormato(formato)}' de {resultado.nombreJuego} ({resultado.genero} • {resultado.tematica}) para {plataformasTxt}. {resumenImpacto} (Hype: {hypeAntes:0}% → {hypeDespues:0}%).",
                resultado.nombreJuego,
                fecha);

            OnMarketingActualizado?.Invoke();
            OnPresentacionEventoCompletada?.Invoke(resultado);
            return true;
        }

        private static float CalcularDeltaHypeEscenario(
            TipoEventoEscenario tipoEvento,
            FormatoPresentacionEvento formato,
            float progreso,
            int bugs,
            float ratioBugs,
            VideoJuegos.DatosProyectoVideojuego proy,
            bool tieneCompaniaGlobal,
            out bool recepcionPositiva,
            out string resumenImpacto)
        {
            float delta;
            recepcionPositiva = true;

            if (formato == FormatoPresentacionEvento.TeaserCinematico)
            {
                if (progreso < 30f) delta = UnityEngine.Random.Range(4.5f, 7f);
                else if (progreso < 60f) delta = UnityEngine.Random.Range(7.5f, 10.5f);
                else delta = UnityEngine.Random.Range(9.5f, 13f);
                resumenImpacto = "El teaser en el escenario despertó intriga y puso al estudio en boca de todos.";
            }
            else if (formato == FormatoPresentacionEvento.TrailerGameplay)
            {
                if (progreso < 30f)
                {
                    delta = -4.5f;
                    recepcionPositiva = false;
                    resumenImpacto = "Mostrar gameplay por debajo del 30% jugó en contra: la prensa vio un proyecto todavía muy verde.";
                }
                else if (progreso < 60f)
                {
                    delta = UnityEngine.Random.Range(10f, 14f);
                    resumenImpacto = "El avance jugable gustó mucho; se nota que el proyecto ya toma forma sólida.";
                }
                else if (progreso < 85f)
                {
                    delta = UnityEngine.Random.Range(15f, 20f);
                    resumenImpacto = "¡Ovación del público! El tráiler de gameplay se robó los titulares del evento.";
                }
                else
                {
                    if (bugs >= 28 && ratioBugs > 0.50f)
                    {
                        delta = 6f;
                        resumenImpacto = "El gameplay luce espectacular en recta final, aunque se notaron tirones y errores técnicos.";
                    }
                    else
                    {
                        delta = UnityEngine.Random.Range(19f, 24f);
                        resumenImpacto = "¡Tráiler de lanzamiento arrollador! La comunidad cuenta los días para jugarlo.";
                    }
                }
            }
            else // DemoYStreamersEnVivo
            {
                if (progreso < 45f)
                {
                    delta = -6.5f;
                    recepcionPositiva = false;
                    resumenImpacto = "Llevar una demo jugable con menos del 45% de avance provocó críticas por contenido incompleto.";
                }
                else if (bugs >= 24 && ratioBugs > 0.45f)
                {
                    delta = -7.5f;
                    recepcionPositiva = false;
                    resumenImpacto = $"Los streamers y asistentes sufrieron fallos en vivo ({bugs} bugs activos); las redes se llenaron de clips negativos.";
                }
                else if (bugs >= 12 && ratioBugs > 0.22f)
                {
                    delta = UnityEngine.Random.Range(11f, 15f);
                    resumenImpacto = "Los streamers se divirtieron con la build, aunque señalaron que necesita algo más de pulido QA.";
                }
                else
                {
                    delta = progreso >= 75f ? UnityEngine.Random.Range(21f, 28f) : UnityEngine.Random.Range(16f, 21f);
                    resumenImpacto = "¡Sensación absoluta del evento! Los streamers y asistentes aclamaron una demo pulida y adictiva.";
                }
            }

            if (delta > 0f)
            {
                // World Premiere en los GOTY tiene mayor audiencia mundial (+25%)
                if (tipoEvento == TipoEventoEscenario.WorldPremiereGoty) delta *= 1.25f;

                // Tendencia del mercado suma entusiasmo en la sala
                ResultadoEvaluacionTendencia tend = TendenciasMercado.EvaluarProyectoGlobal(proy.idGenero, proy.idTematica);
                if (tend.bonoHypePorcentaje > 0f) delta += 3f;

                // Compañía Especializada Global amplifica la cobertura post-evento
                if (tieneCompaniaGlobal) delta *= 1.25f;
            }

            return Mathf.Round(delta * 10f) / 10f;
        }

        private string ConstruirTextoPlataformas(VideoJuegos.DatosProyectoVideojuego proy, out bool esExclusivo, out string consolaExcl)
        {
            esExclusivo = false;
            consolaExcl = "";
            if (proy?.lanzamiento == null) return "PC";

            DatosLanzamientoProyecto l = proy.lanzamiento;
            List<string> lista = new List<string>();
            if (l.platPC) lista.Add("PC");

            if (l.idsConsolasSeleccionadas != null)
            {
                for (int i = 0; i < l.idsConsolasSeleccionadas.Count; i++)
                {
                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(l.idsConsolasSeleccionadas[i], consolasJuego);
                    string nom = c != null ? c.nombreConsola : l.idsConsolasSeleccionadas[i];
                    if (!string.IsNullOrWhiteSpace(nom) && !lista.Contains(nom)) lista.Add(nom);
                }
            }
            if (l.platIOS) lista.Add("iOS");
            if (l.platAndroid) lista.Add("Android");

            if (lista.Count == 0) return "PC";
            if (lista.Count == 1 && !l.platPC && !l.platIOS && !l.platAndroid)
            {
                esExclusivo = true;
                consolaExcl = lista[0];
                return $"EXCLUSIVO DE {consolaExcl.ToUpperInvariant()}";
            }
            return string.Join(" · ", lista);
        }

        private static string ConstruirTextoPrecio(VideoJuegos.DatosProyectoVideojuego proy)
        {
            if (proy?.lanzamiento == null) return "$30 USD";
            if (proy.lanzamiento.modeloPrecio == ModeloPrecioJuego.FreeToPlay) return "FREE-TO-PLAY";
            return $"${Mathf.Max(1, proy.lanzamiento.precioVentaUSD)} USD";
        }

        private static List<string> ExtraerRasgosDestacados(VideoJuegos.DatosProyectoVideojuego proy)
        {
            List<string> rasgos = new List<string>();
            if (proy == null) return rasgos;

            if (proy.EsSecuela) rasgos.Add($"Entrega #{proy.numeroEntregaSaga} de la saga");
            else if (proy.EsRemake) rasgos.Add("Remake Reconstruido");
            else if (proy.esPortConsola) rasgos.Add("Edición Port Optimizada");

            if (proy.mundoProgresion != null)
            {
                if (proy.mundoProgresion.estructuraMapa == EstructuraMapa.MundoAbiertoMasivo) rasgos.Add("Mundo Abierto Masivo");
                else if (proy.mundoProgresion.estructuraMapa == EstructuraMapa.MundoAbiertoEstandar) rasgos.Add("Mundo Abierto");
                else if (proy.mundoProgresion.estructuraMapa == EstructuraMapa.SemiAbierto) rasgos.Add("Escenarios Semi-Abiertos");
            }

            if (proy.mecanicasSistemas != null)
            {
                if (proy.mecanicasSistemas.sigiloYDistraccion || proy.mecanicasSistemas.ataquesSilenciosos) rasgos.Add("Mecánicas de Sigilo");
                if (proy.mecanicasSistemas.combateCuerpoACuerpo || proy.mecanicasSistemas.disparosYBalistica) rasgos.Add("Combate Dinámico");
                if (proy.mecanicasSistemas.multijugadorCooperativo || proy.mecanicasSistemas.multijugadorCompetitivo) rasgos.Add("Multijugador Online");
                if (proy.mecanicasSistemas.arbolHabilidadesYNiveles || proy.mecanicasSistemas.crafteoYFabricacion) rasgos.Add("Progresión Profunda");
            }

            if (proy.esMotorPropio) rasgos.Add($"Motor Propio ({proy.nombreMotorGrafico})");
            if (proy.idiomasDoblaje != null && proy.idiomasDoblaje.activarDoblaje) rasgos.Add("Doblaje Profesional");
            if (proy.EsJuegoComoServicio) rasgos.Add("Soporte en Vivo (GaaS)");

            if (rasgos.Count == 0)
            {
                rasgos.Add($"{proy.nombreDimension} · {proy.nombreEstiloVisual}");
                rasgos.Add($"Producción {proy.siglaEscalaProduccion}");
            }

            if (rasgos.Count > 3) rasgos.RemoveRange(3, rasgos.Count - 3);
            return rasgos;
        }

        private static List<ReaccionPrensaEvento> GenerarReaccionesPrensa(
            VideoJuegos.DatosProyectoVideojuego proy,
            FormatoPresentacionEvento formato,
            float progreso,
            int bugs,
            float ratioBugs,
            bool enTendencia,
            bool recepcionPositiva,
            bool esExclusivo,
            string consolaExcl)
        {
            List<ReaccionPrensaEvento> lista = new List<ReaccionPrensaEvento>(3);
            int offset = UnityEngine.Random.Range(0, MediosPrensa.Length);

            string m1 = MediosPrensa[offset % MediosPrensa.Length];
            string m2 = MediosPrensa[(offset + 1) % MediosPrensa.Length];
            string m3 = MediosPrensa[(offset + 2) % MediosPrensa.Length];

            if (!recepcionPositiva)
            {
                lista.Add(new ReaccionPrensaEvento
                {
                    nombreMedio = m1,
                    tonoEtiqueta = "ESCÉPTICO",
                    esPositiva = false,
                    cita = progreso < 45f
                        ? $"\"{proy.nombreVideojuego} promete, pero se mostró demasiado pronto ({progreso:0}%). Habría sido mejor esperar.\""
                        : $"\"La idea engancha, pero vimos demasiados errores técnicos ({bugs} bugs) en plena presentación.\""
                });
                lista.Add(new ReaccionPrensaEvento
                {
                    nombreMedio = m2,
                    tonoEtiqueta = "CAUTELOSO",
                    esPositiva = false,
                    cita = $"\"Ojalá el equipo dedique los próximos meses a pulir {proy.nombreVideojuego} antes del lanzamiento.\""
                });
                lista.Add(new ReaccionPrensaEvento
                {
                    nombreMedio = m3,
                    tonoEtiqueta = "EXPECTANTE",
                    esPositiva = true,
                    cita = $"\"Aun con tropiezos, su mezcla de {proy.nombreGenero} y {proy.nombreTematica} tiene chispa.\""
                });
                return lista;
            }

            lista.Add(new ReaccionPrensaEvento
            {
                nombreMedio = m1,
                tonoEtiqueta = "IMPRESIONADO",
                esPositiva = true,
                cita = formato == FormatoPresentacionEvento.DemoYStreamersEnVivo
                    ? $"\"Pudimos jugar {proy.nombreVideojuego} y se siente increíblemente pulido. Candidato serio del año.\""
                    : (formato == FormatoPresentacionEvento.TrailerGameplay
                        ? $"\"El gameplay de {proy.nombreVideojuego} superó todas nuestras expectativas en el escenario.\""
                        : $"\"Corto pero efectivo: el teaser de {proy.nombreVideojuego} nos dejó con ganas de ver mucho más.\"")
            });

            lista.Add(new ReaccionPrensaEvento
            {
                nombreMedio = m2,
                tonoEtiqueta = enTendencia ? "EN TENDENCIA" : "ENTUSIASTA",
                esPositiva = true,
                cita = enTendencia
                    ? $"\"¡Timing perfecto! {proy.nombreTematica} y {proy.nombreGenero} están arrasando ahora mismo en el mercado.\""
                    : (esExclusivo
                        ? $"\"Una exclusiva de peso para {consolaExcl}; puede mover consolas por sí sola.\""
                        : $"\"Gran apuesta visual en {proy.nombreDimension} con {proy.nombreEstiloVisual}. Lo seguiremos muy de cerca.\"")
            });

            lista.Add(new ReaccionPrensaEvento
            {
                nombreMedio = m3,
                tonoEtiqueta = bugs <= 10 ? "MUY SÓLIDO" : "PROMETEDOR",
                esPositiva = true,
                cita = progreso >= 70f
                    ? $"\"Al {progreso:0}% de desarrollo luce casi listo para romper listas de ventas.\""
                    : $"\"Aunque aún le queda camino ({progreso:0}%), se perfila como uno de los títulos más esperados.\""
            });

            return lista;
        }

        public static string FormatearFormato(FormatoPresentacionEvento fmt)
        {
            return fmt switch
            {
                FormatoPresentacionEvento.TeaserCinematico     => "Teaser Cinematográfico",
                FormatoPresentacionEvento.TrailerGameplay      => "Tráiler de Gameplay",
                FormatoPresentacionEvento.DemoYStreamersEnVivo => "Demo Jugable y Streamers",
                _                                              => "Presentación"
            };
        }

        private string ObtenerNombreEstudio()
        {
            if (studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName))
            {
                return studioHudController.CompanyName.Trim();
            }
            return "Tu Estudio";
        }

        private void EmitirNoticiaMarketing(string id, string categoria, string titular, string mensaje, string objetivo, FechaCalendario fecha)
        {
            if (anunciosManager == null) return;
            anunciosManager.EmitirAnuncioPersonalizado(id, categoria, titular, mensaje, ObtenerNombreEstudio(), objetivo, fecha);
        }
    }
}
