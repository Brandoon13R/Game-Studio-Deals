using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum FabricanteConsola
    {
        Sonymax = 0,
        Microbox = 1,
        Ninvento = 2,
        Segaia = 3,
        VortexSystems = 4,
        KronoPlay = 5,
        NebulaInteractive = 6,
        AetherTech = 7,
        HyperionCorp = 8,
        KitsuneWorks = 9,
        OnyxDynamics = 10,
        SolarisEnt = 11,
        ValhallaSystems = 12,
        TitanGrid = 13,
        PulseBox = 14,
        ZenithInteractive = 15
    }

    public enum EstadoCicloConsola
    {
        NoLanzada = 0,
        Activa = 1,
        FinDeCicloProximo = 2,
        Retirada = 3
    }

    [Serializable]
    public class DatosConsola
    {
        public const float MultiplicadorVentasFinDeCicloProximo = 0.70f;
        public const float MultiplicadorVentasRetirada = 0.330f;
        public const int MesesAvisoSalidaProxima = 12;
        public const int MesesVentanaDevKitProximaConsola = 18;
        public const string MensajeSalidaProxima = "Saldrá del mercado próximamente";
        public const string EtiquetaFinDeCicloProximo = "Fin de ciclo próximo";
        public const string EtiquetaUltimoTitulo = "Último título de la consola";
        public const string EtiquetaDevKitLanzamiento = "DevKit / Título de Lanzamiento";

        [Header("Identidad")]
        public string idConsola;
        public string nombreConsola;
        public string equivalenteReal;
        public FabricanteConsola fabricante;
        public string idEmpresa;
        public string nombreEmpresa;
        public TipoEmpresaConsola tipoEmpresa = TipoEmpresaConsola.Primordial;

        [Header("Ciclo Histórico Exacto (DD/MM/AAAA)")]
        public FechaCalendario fechaLanzamiento;
        [Tooltip("Si ano == 0, la consola permanece activa sin fecha de salida del mercado.")]
        public FechaCalendario fechaSalidaMercado;
        public int anoLanzamiento;
        public int anoRetiro;
        public string idConsolaSucesora = "";
        public FechaCalendario fechaLanzamientoSucesora = FechaCalendario.SinFecha;
        public EstadoCicloConsola estadoActual = EstadoCicloConsola.NoLanzada;

        [Header("Parámetros de Mercado y Desarrollo")]
        public float costoLicenciaUSD = 150_000f;
        public int semanasPorteo = 2;
        public float cuotaMercadoBase = 1.0f;

        [Header("Base Instalada (Unidades Vendidas Máximas en su Vida Útil)")]
        public long baseInstaladaMaxima = 0L;

        [Header("Potencia Gráfica de Hardware (15–100)")]
        public int potenciaGrafica = 0;

        public int PotenciaGraficaEfectiva => PotenciaGraficaHardware.ObtenerPotenciaConsola(this);

        public bool TieneRetiroProgramado => fechaSalidaMercado.EsValida;

        public DatosConsola()
        {
        }

        public DatosConsola(
            string idConsola,
            string nombreConsola,
            string equivalenteReal,
            FabricanteConsola fabricante,
            string idEmpresa,
            TipoEmpresaConsola tipoEmpresa,
            FechaCalendario fechaLanzamiento,
            FechaCalendario fechaSalidaMercado,
            float costoLicenciaUSD,
            int semanasPorteo,
            float cuotaMercadoBase,
            long baseInstaladaMaxima = 0L)
        {
            this.idConsola = idConsola;
            this.nombreConsola = nombreConsola;
            this.equivalenteReal = equivalenteReal;
            this.fabricante = fabricante;
            this.idEmpresa = idEmpresa;
            this.nombreEmpresa = ObtenerNombreEmpresaFabricante(fabricante);
            this.tipoEmpresa = tipoEmpresa;
            this.fechaLanzamiento = fechaLanzamiento;
            this.fechaSalidaMercado = fechaSalidaMercado;
            this.anoLanzamiento = fechaLanzamiento.ano;
            this.anoRetiro = fechaSalidaMercado.EsValida ? fechaSalidaMercado.ano : 0;
            this.costoLicenciaUSD = costoLicenciaUSD;
            this.semanasPorteo = semanasPorteo;
            this.cuotaMercadoBase = cuotaMercadoBase;
            this.baseInstaladaMaxima = Math.Max(0L, baseInstaladaMaxima);
            this.estadoActual = EstadoCicloConsola.NoLanzada;
            this.potenciaGrafica = PotenciaGraficaHardware.ObtenerPotenciaConsola(this);
        }

        /// <summary>
        /// Evalúa si la consola está abierta para nuevos lanzamientos en una fecha exacta (DD/MM/AAAA).
        /// Incluye tanto estado Activa como FinDeCicloProximo (sigue abierta, pero con -30% por transición generacional).
        /// En cuanto llega o pasa fechaSalidaMercado pasa a Retirada y se cierra para nuevos lanzamientos.
        /// </summary>
        public bool EstaActivaEnFecha(FechaCalendario fecha)
        {
            EstadoCicloConsola est = EvaluarEstadoEnFecha(fecha);
            return est == EstadoCicloConsola.Activa || est == EstadoCicloConsola.FinDeCicloProximo;
        }

        public bool EstaActivaEnFecha(int dia, int mes, int ano)
        {
            return EstaActivaEnFecha(new FechaCalendario(dia, mes, ano));
        }

        public EstadoCicloConsola EvaluarEstadoEnFecha(FechaCalendario fecha)
        {
            if (fecha < fechaLanzamiento)
            {
                return EstadoCicloConsola.NoLanzada;
            }

            if (TieneRetiroProgramado && fecha >= fechaSalidaMercado)
            {
                return EstadoCicloConsola.Retirada;
            }

            // Si ya salió una nueva generación de la MISMA marca, entra en FinDeCicloProximo (-30% => 0.70f)
            if (TieneNuevaGeneracionLanzadaEnFecha(fecha))
            {
                return EstadoCicloConsola.FinDeCicloProximo;
            }

            return EstadoCicloConsola.Activa;
        }

        /// <summary>
        /// Devuelve true únicamente si ya pasó o llegó la fecha de lanzamiento de una consola sucesora
        /// de la MISMA marca (ej. PlayMax 2 para PlayMax 1, Microbox 360 para Microbox Clásica).
        /// </summary>
        public bool TieneNuevaGeneracionLanzadaEnFecha(FechaCalendario fecha)
        {
            if (!fechaLanzamientoSucesora.EsValida)
            {
                ConsolasJuego.ResolverSucesoraParaConsola(this);
            }

            return fechaLanzamientoSucesora.EsValida && fecha >= fechaLanzamientoSucesora;
        }

        /// <summary>
        /// Compatibilidad por año (evalúa contra inicio/fin de año cuando no se provee día/mes).
        /// </summary>
        public bool EstaActivaEnAno(int ano)
        {
            EstadoCicloConsola est = EvaluarEstadoEnAno(ano);
            return est == EstadoCicloConsola.Activa || est == EstadoCicloConsola.FinDeCicloProximo;
        }

        public EstadoCicloConsola EvaluarEstadoEnAno(int ano)
        {
            if (ano < anoLanzamiento) return EstadoCicloConsola.NoLanzada;
            if (anoRetiro > 0 && ano >= anoRetiro) return EstadoCicloConsola.Retirada;
            if (!fechaLanzamientoSucesora.EsValida) ConsolasJuego.ResolverSucesoraParaConsola(this);
            if (fechaLanzamientoSucesora.EsValida && ano >= fechaLanzamientoSucesora.ano)
                return EstadoCicloConsola.FinDeCicloProximo;
            return EstadoCicloConsola.Activa;
        }

        /// <summary>
        /// Curva de vigencia en el mercado para la fecha actual (0 si aún no salió o ya se cerró).
        /// </summary>
        public float CalcularFactorMercadoEnFecha(FechaCalendario fecha)
        {
            if (!EstaActivaEnFecha(fecha)) return 0f;

            if (fecha.ano == fechaLanzamiento.ano) return 0.82f;

            if (TieneRetiroProgramado)
            {
                int anosRestantes = fechaSalidaMercado.ano - fecha.ano;
                if (anosRestantes <= 0) return 0.50f;
                if (anosRestantes == 1) return 0.65f;
                if (anosRestantes == 2) return 0.82f;
            }

            return 1.0f;
        }

        public float CalcularFactorMercadoEnAno(int ano)
        {
            return CalcularFactorMercadoEnFecha(new FechaCalendario(1, 7, ano));
        }

        public string ObtenerTextoLanzamiento() => fechaLanzamiento.FormatearDDMMYYYY();
        public string ObtenerTextoRetiro() => TieneRetiroProgramado ? fechaSalidaMercado.FormatearDDMMYYYY() : "Activa";

        public bool CoincideId(string id)
        {
            return !string.IsNullOrWhiteSpace(id) &&
                   EmpresasConsolas.NormalizarClave(idConsola) == EmpresasConsolas.NormalizarClave(id);
        }

        public bool PerteneceAEmpresa(string nombreOIdEmpresa)
        {
            if (string.IsNullOrWhiteSpace(nombreOIdEmpresa)) return false;
            string norm = EmpresasConsolas.NormalizarClave(nombreOIdEmpresa);
            return EmpresasConsolas.NormalizarClave(idEmpresa) == norm ||
                   EmpresasConsolas.NormalizarClave(nombreEmpresa) == norm;
        }

        /// <summary>
        /// Evalúa si faltan <= mesesLimite (12 meses por defecto) para la salida del mercado de esta consola.
        /// </summary>
        public bool EstaProximaASalirEnFecha(FechaCalendario fechaActual, int mesesLimite = MesesAvisoSalidaProxima)
        {
            if (!TieneRetiroProgramado || !EstaActivaEnFecha(fechaActual)) return false;
            return FechaEstaDentroDeMeses(fechaActual, fechaSalidaMercado, mesesLimite);
        }

        public static bool FechaEstaDentroDeMeses(FechaCalendario fechaActual, FechaCalendario fechaObjetivo, int mesesLimite = MesesAvisoSalidaProxima)
        {
            if (!fechaActual.EsValida || !fechaObjetivo.EsValida) return false;
            if (fechaActual >= fechaObjetivo) return false;

            DateTime dtActual = ConvertirADateTimeSeguro(fechaActual);
            DateTime dtObjetivo = ConvertirADateTimeSeguro(fechaObjetivo);
            return dtActual.AddMonths(Mathf.Max(1, mesesLimite)) >= dtObjetivo;
        }

        private static DateTime ConvertirADateTimeSeguro(FechaCalendario f)
        {
            int ano = Mathf.Clamp(f.ano, 1, 9999);
            int mes = Mathf.Clamp(f.mes, 1, 12);
            int dia = Mathf.Clamp(f.dia, 1, DateTime.DaysInMonth(ano, mes));
            return new DateTime(ano, mes, dia);
        }

        /// <summary>
        /// Evalúa si la consola todavía NO sale al mercado, pero está a <= mesesLimite (18 meses por defecto)
        /// de su fechaLanzamiento, siendo elegible para contratos anticipados DevKit / Título de Lanzamiento.
        /// </summary>
        public bool EstaProximaALanzarseEnFecha(FechaCalendario fechaActual, int mesesLimite = MesesVentanaDevKitProximaConsola)
        {
            if (!fechaActual.EsValida || !fechaLanzamiento.EsValida) return false;
            if (fechaActual >= fechaLanzamiento) return false;
            return FechaEstaDentroDeMeses(fechaActual, fechaLanzamiento, mesesLimite);
        }

        /// <summary>
        /// Calcula el factor de curva de base instalada activa (0.0 a 1.0) según la fecha actual del juego:
        /// - Año 1 (Arranque): 15% – 25% de baseInstaladaMaxima.
        /// - Años pico: 80% – 100% de baseInstaladaMaxima.
        /// - Fin de ciclo / Retirada: cae a 20% – 30% (conservando además la penalización de último título en ventas).
        /// </summary>
        public float CalcularFactorCurvaBaseInstalada(FechaCalendario fechaActual)
        {
            if (!fechaActual.EsValida || !fechaLanzamiento.EsValida) return 0f;

            EstadoCicloConsola estado = EvaluarEstadoEnFecha(fechaActual);
            if (estado == EstadoCicloConsola.NoLanzada)
            {
                return 0f;
            }

            if (estado == EstadoCicloConsola.Retirada)
            {
                return 0.20f;
            }

            if (estado == EstadoCicloConsola.FinDeCicloProximo)
            {
                if (TieneRetiroProgramado && fechaLanzamientoSucesora.EsValida)
                {
                    float totalTransicion = Mathf.Max(1f, CalcularMesesEntre(fechaLanzamientoSucesora, fechaSalidaMercado));
                    float transcurrido = Mathf.Clamp(CalcularMesesEntre(fechaLanzamientoSucesora, fechaActual), 0f, totalTransicion);
                    float t = transcurrido / totalTransicion;
                    return Mathf.Lerp(0.30f, 0.20f, t);
                }
                return 0.25f;
            }

            // Estado Activa
            float mesesDesdeLanzamiento = Mathf.Max(0f, CalcularMesesEntre(fechaLanzamiento, fechaActual));

            // Año 1 (Arranque): 15% – 25%
            if (mesesDesdeLanzamiento <= 12f)
            {
                return Mathf.Lerp(0.15f, 0.25f, mesesDesdeLanzamiento / 12f);
            }

            if (TieneRetiroProgramado)
            {
                float mesesRestantes = Mathf.Max(0f, CalcularMesesEntre(fechaActual, fechaSalidaMercado));

                // Último tramo previo al retiro (sin sucesora): cae a 20% – 30%
                if (mesesRestantes <= 12f)
                {
                    return Mathf.Lerp(0.20f, 0.30f, Mathf.Clamp01(mesesRestantes / 12f));
                }

                float duracionTotal = Mathf.Max(25f, CalcularMesesEntre(fechaLanzamiento, fechaSalidaMercado));
                float duracionIntermedia = Mathf.Max(1f, duracionTotal - 24f);
                float progreso = Mathf.Clamp01((mesesDesdeLanzamiento - 12f) / duracionIntermedia);

                if (progreso < 0.20f)
                {
                    // Rampa de adopción temprana hacia años pico (25% -> 80%)
                    return Mathf.Lerp(0.25f, 0.80f, progreso / 0.20f);
                }
                if (progreso <= 0.55f)
                {
                    // Años pico crecientes (80% -> 100%)
                    return Mathf.Lerp(0.80f, 1.00f, (progreso - 0.20f) / 0.35f);
                }
                if (progreso <= 0.85f)
                {
                    // Meseta pico madura (100% -> 80%)
                    return Mathf.Lerp(1.00f, 0.80f, (progreso - 0.55f) / 0.30f);
                }

                // Descenso hacia fin de ciclo (80% -> 30%)
                return Mathf.Lerp(0.80f, 0.30f, (progreso - 0.85f) / 0.15f);
            }
            else
            {
                // Consola sin retiro programado ("Activa")
                if (mesesDesdeLanzamiento <= 24f)
                {
                    return Mathf.Lerp(0.25f, 0.80f, (mesesDesdeLanzamiento - 12f) / 12f);
                }
                if (mesesDesdeLanzamiento <= 60f)
                {
                    return Mathf.Lerp(0.80f, 1.00f, (mesesDesdeLanzamiento - 24f) / 36f);
                }
                return 1.00f;
            }
        }

        /// <summary>
        /// Devuelve la base instalada activa estimada (en consolas vendidas activas) para la fecha dada.
        /// Si incluirProyeccionDevKit es true y la consola aún no sale, proyecta su arranque (20% de baseInstaladaMaxima)
        /// para contratos de Título de Lanzamiento / DevKit.
        /// </summary>
        public long CalcularBaseInstaladaActiva(FechaCalendario fechaActual, bool incluirProyeccionDevKit = false)
        {
            if (baseInstaladaMaxima <= 0L)
            {
                ConsolasJuego.SincronizarBaseInstaladaSiFalta(this);
            }
            if (baseInstaladaMaxima <= 0L) return 0L;

            float factor = CalcularFactorCurvaBaseInstalada(fechaActual);
            if (factor <= 0f && incluirProyeccionDevKit && EvaluarEstadoEnFecha(fechaActual) == EstadoCicloConsola.NoLanzada)
            {
                // Proyección de ventana de lanzamiento (Año 1: ~20% de base máxima) para DevKit
                factor = 0.20f;
            }

            return (long)Math.Round(baseInstaladaMaxima * (double)factor);
        }

        private static float CalcularMesesEntre(FechaCalendario inicio, FechaCalendario fin)
        {
            DateTime dtInicio = ConvertirADateTimeSeguro(inicio);
            DateTime dtFin = ConvertirADateTimeSeguro(fin);
            return (float)((dtFin - dtInicio).TotalDays / 30.4375d);
        }

        /// <summary>
        /// Regla de ciclo de vida al lanzar un juego:
        /// - Retirada: 0.330f ("Último título de la consola", penalización solo en esa consola).
        /// - FinDeCicloProximo: 0.70f (-30% por transición generacional al haber salido la sucesora de la misma marca).
        /// - Activa: 1.0f (multiplicador normal).
        /// </summary>
        public float ObtenerMultiplicadorVentasPorCiclo(FechaCalendario fechaLanzamientoJuego)
        {
            return ObtenerMultiplicadorVentasPorEstado(EvaluarEstadoEnFecha(fechaLanzamientoJuego));
        }

        public static float ObtenerMultiplicadorVentasPorEstado(EstadoCicloConsola estado) => estado switch
        {
            EstadoCicloConsola.Retirada          => MultiplicadorVentasRetirada,
            EstadoCicloConsola.FinDeCicloProximo => MultiplicadorVentasFinDeCicloProximo,
            _                                    => 1.0f
        };

        public static string ObtenerNombreEmpresaFabricante(FabricanteConsola fabricante) => fabricante switch
        {
            FabricanteConsola.Sonymax           => "Sonymax",
            FabricanteConsola.Microbox          => "Microbox",
            FabricanteConsola.Ninvento          => "Ninvento",
            FabricanteConsola.Segaia            => "Segaia",
            FabricanteConsola.VortexSystems     => "VortexSystems",
            FabricanteConsola.KronoPlay         => "KronoPlay",
            FabricanteConsola.NebulaInteractive => "Nebula Interactive",
            FabricanteConsola.AetherTech        => "AetherTech",
            FabricanteConsola.HyperionCorp      => "Hyperion Corp",
            FabricanteConsola.KitsuneWorks      => "Kitsune Works",
            FabricanteConsola.OnyxDynamics      => "Onyx Dynamics",
            FabricanteConsola.SolarisEnt        => "Solaris Ent.",
            FabricanteConsola.ValhallaSystems   => "Valhalla Systems",
            FabricanteConsola.TitanGrid         => "TitanGrid",
            FabricanteConsola.PulseBox          => "PulseBox",
            FabricanteConsola.ZenithInteractive => "Zenith Interactive",
            _                                   => fabricante.ToString()
        };
    }

    /// <summary>
    /// Administra el ciclo de vida exacto (DD/MM/AAAA) de lanzamiento y cierre automático de mercado
    /// de las 48 consolas (4 empresas primordiales + 12 empresas aleatorias), conectado a EmpresasConsolas.cs
    /// y TimeControlManager.cs.
    /// </summary>
    public class ConsolasJuego : MonoBehaviour
    {
        [Header("Catálogo Histórico Completo (48 Consolas)")]
        [SerializeField] private List<DatosConsola> catalogoConsolas = new List<DatosConsola>();

        [Header("Referencias del Sistema")]
        [SerializeField] private EmpresasConsolas empresasConsolas;
        [SerializeField] private TimeControlManager timeControlManager;

        [Header("Fecha Actual de Simulación")]
        [SerializeField] private FechaCalendario fechaActual = new FechaCalendario(1, 1, 2000);

        private bool _inicializado;
        private static List<DatosConsola> _catalogoMaestroCache;

        /// <summary>
        /// Busca una consola por ID usando la instancia en escena si existe, o el catálogo maestro en caché.
        /// </summary>
        public static DatosConsola ObtenerConsolaGlobalPorId(string idConsola, ConsolasJuego instanciaOpcional = null)
        {
            if (instanciaOpcional != null) return instanciaOpcional.ObtenerConsolaPorId(idConsola);
            if (string.IsNullOrWhiteSpace(idConsola)) return null;

            if (_catalogoMaestroCache == null || _catalogoMaestroCache.Count < 48)
            {
                _catalogoMaestroCache = CrearCatalogoHistoricoPorDefecto();
            }

            for (int i = 0; i < _catalogoMaestroCache.Count; i++)
            {
                if (_catalogoMaestroCache[i] != null && _catalogoMaestroCache[i].CoincideId(idConsola))
                {
                    return _catalogoMaestroCache[i];
                }
            }
            return null;
        }

        public IReadOnlyList<DatosConsola> CatalogoConsolas
        {
            get
            {
                AsegurarCatalogoInicializado();
                return catalogoConsolas;
            }
        }

        public FechaCalendario FechaActual => fechaActual;
        public int AnoActual => fechaActual.ano;

        /// <summary>Se dispara cuando una consola de una empresa activa en la partida entra al mercado.</summary>
        public event Action<DatosConsola, FechaCalendario> OnConsolaLanzada;

        /// <summary>Se dispara cuando una consola llega a su fechaSalidaMercado y se cierra para nuevos lanzamientos.</summary>
        public event Action<DatosConsola, FechaCalendario> OnConsolaRetirada;

        /// <summary>Se dispara cuando el catálogo de consolas activas se actualiza.</summary>
        public event Action<FechaCalendario> OnMercadoConsolasActualizado;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();
            SincronizarEstadoInicial(ObtenerFechaDesdeReloj());
        }

        private void OnEnable()
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
                ActualizarMercadoParaFecha(ObtenerFechaDesdeReloj(), dispararEventos: false);
            }
            if (empresasConsolas != null)
            {
                empresasConsolas.OnEmpresasPartidaActualizadas -= HandleEmpresasActualizadas;
                empresasConsolas.OnEmpresasPartidaActualizadas += HandleEmpresasActualizadas;
            }
        }

        private void OnDisable()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
            if (empresasConsolas != null)
            {
                empresasConsolas.OnEmpresasPartidaActualizadas -= HandleEmpresasActualizadas;
            }
        }

        private void ResolverReferencias()
        {
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = GetComponent<EmpresasConsolas>() ?? FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = gameObject.AddComponent<EmpresasConsolas>();
            }
        }

        private FechaCalendario ObtenerFechaDesdeReloj()
        {
            if (timeControlManager != null)
            {
                return new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear);
            }
            return fechaActual.EsValida ? fechaActual : new FechaCalendario(1, 1, 2000);
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            FechaCalendario nueva = new FechaCalendario(day, month, year);
            if (!_inicializado)
            {
                SincronizarEstadoInicial(nueva);
                return;
            }

            if (nueva < fechaActual)
            {
                // Se cargó o reinició una partida en una fecha anterior: resincronizar sin alertas falsas
                SincronizarEstadoInicial(nueva);
            }
            else if (nueva != fechaActual)
            {
                ActualizarMercadoParaFecha(nueva, dispararEventos: true);
            }
        }

        private void HandleEmpresasActualizadas()
        {
            SincronizarEstadoInicial(ObtenerFechaDesdeReloj());
        }

        private void AsegurarCatalogoInicializado()
        {
            if (catalogoConsolas == null || catalogoConsolas.Count < 48)
            {
                catalogoConsolas = CrearCatalogoHistoricoPorDefecto();
            }
            else
            {
                SincronizarBasesInstaladas(catalogoConsolas);
                VincularSucesorasGeneracionales(catalogoConsolas);
            }
        }

        public static void SincronizarBaseInstaladaSiFalta(DatosConsola consola)
        {
            if (consola == null || consola.baseInstaladaMaxima > 0L) return;
            if (_catalogoMaestroCache == null || _catalogoMaestroCache.Count < 48)
            {
                _catalogoMaestroCache = CrearCatalogoHistoricoPorDefecto();
            }

            for (int i = 0; i < _catalogoMaestroCache.Count; i++)
            {
                if (_catalogoMaestroCache[i] != null && _catalogoMaestroCache[i].CoincideId(consola.idConsola))
                {
                    consola.baseInstaladaMaxima = _catalogoMaestroCache[i].baseInstaladaMaxima;
                    break;
                }
            }
        }

        public static void SincronizarBasesInstaladas(IList<DatosConsola> lista)
        {
            if (lista == null) return;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] == null) continue;
                if (lista[i].baseInstaladaMaxima <= 0L)
                {
                    SincronizarBaseInstaladaSiFalta(lista[i]);
                }
                if (lista[i].potenciaGrafica <= 0)
                {
                    lista[i].potenciaGrafica = PotenciaGraficaHardware.ObtenerPotenciaConsola(lista[i]);
                }
            }
        }

        /// <summary>
        /// Enlaza automáticamente cada consola con la siguiente generación de su MISMA marca
        /// (ej. PlayMax 1 -> PlayMax 2, Microbox Clásica -> Microbox 360, Ninvento Switch -> Switch 2).
        /// </summary>
        public static void VincularSucesorasGeneracionales(IList<DatosConsola> lista)
        {
            if (lista == null) return;

            for (int i = 0; i < lista.Count; i++)
            {
                DatosConsola actual = lista[i];
                if (actual == null) continue;

                DatosConsola sucesora = null;
                for (int j = 0; j < lista.Count; j++)
                {
                    DatosConsola candidata = lista[j];
                    if (candidata == null || candidata == actual) continue;
                    if (!candidata.PerteneceAEmpresa(actual.idEmpresa)) continue;
                    if (candidata.fechaLanzamiento <= actual.fechaLanzamiento) continue;

                    if (sucesora == null || candidata.fechaLanzamiento < sucesora.fechaLanzamiento)
                    {
                        sucesora = candidata;
                    }
                }

                actual.idConsolaSucesora = sucesora != null ? sucesora.idConsola : "";
                actual.fechaLanzamientoSucesora = sucesora != null ? sucesora.fechaLanzamiento : FechaCalendario.SinFecha;
            }
        }

        public static void ResolverSucesoraParaConsola(DatosConsola consola)
        {
            if (consola == null) return;
            if (_catalogoMaestroCache == null || _catalogoMaestroCache.Count < 48)
            {
                _catalogoMaestroCache = CrearCatalogoHistoricoPorDefecto();
            }

            DatosConsola sucesora = null;
            for (int i = 0; i < _catalogoMaestroCache.Count; i++)
            {
                DatosConsola c = _catalogoMaestroCache[i];
                if (c == null || c.CoincideId(consola.idConsola)) continue;
                if (!c.PerteneceAEmpresa(consola.idEmpresa)) continue;
                if (c.fechaLanzamiento <= consola.fechaLanzamiento) continue;

                if (sucesora == null || c.fechaLanzamiento < sucesora.fechaLanzamiento)
                {
                    sucesora = c;
                }
            }

            consola.idConsolaSucesora = sucesora != null ? sucesora.idConsola : "";
            consola.fechaLanzamientoSucesora = sucesora != null ? sucesora.fechaLanzamiento : FechaCalendario.SinFecha;
        }

        /// <summary>
        /// Crea el catálogo oficial completo de las 48 consolas con sus fechas exactas (DD/MM/AAAA)
        /// de lanzamiento y salida del mercado (16 de empresas primordiales + 32 de empresas aleatorias).
        /// </summary>
        public static List<DatosConsola> CrearCatalogoHistoricoPorDefecto()
        {
            static FechaCalendario F(int d, int m, int a) => new FechaCalendario(d, m, a);
            FechaCalendario Activa = FechaCalendario.SinFecha;

            List<DatosConsola> lista = new List<DatosConsola>
            {
                // =============================================================
                // EMPRESAS PRIMORDIALES (16 CONSOLAS)
                // =============================================================

                // 1. Sonymax (5)
                new DatosConsola("playmax_1", "PlayMax 1", "PlayStation 1", FabricanteConsola.Sonymax, "sonymax", TipoEmpresaConsola.Primordial, F(9, 9, 1995),   F(1, 10, 2004),  120_000f, 1, 1.05f, 102_000_000L),
                new DatosConsola("playmax_2", "PlayMax 2", "PlayStation 2", FabricanteConsola.Sonymax, "sonymax", TipoEmpresaConsola.Primordial, F(26, 10, 2000), F(8, 11, 2013),  160_000f, 2, 1.35f, 155_000_000L),
                new DatosConsola("playmax_3", "PlayMax 3", "PlayStation 3", FabricanteConsola.Sonymax, "sonymax", TipoEmpresaConsola.Primordial, F(17, 11, 2006), F(29, 5, 2017),  200_000f, 2, 1.25f,  87_000_000L),
                new DatosConsola("playmax_4", "PlayMax 4", "PlayStation 4", FabricanteConsola.Sonymax, "sonymax", TipoEmpresaConsola.Primordial, F(15, 11, 2013), F(31, 12, 2025), 220_000f, 2, 1.40f, 117_000_000L),
                new DatosConsola("playmax_5", "PlayMax 5", "PlayStation 5", FabricanteConsola.Sonymax, "sonymax", TipoEmpresaConsola.Primordial, F(12, 11, 2020), Activa,          260_000f, 2, 1.45f,  75_000_000L),

                // 2. Microbox (4)
                new DatosConsola("microbox_clasica", "Microbox Clásica", "Xbox",            FabricanteConsola.Microbox, "microbox", TipoEmpresaConsola.Primordial, F(15, 11, 2001), F(12, 8, 2008),  150_000f, 2, 0.95f, 24_000_000L),
                new DatosConsola("microbox_360",     "Microbox 360",     "Xbox 360",        FabricanteConsola.Microbox, "microbox", TipoEmpresaConsola.Primordial, F(22, 11, 2005), F(20, 4, 2016),  180_000f, 2, 1.25f, 84_000_000L),
                new DatosConsola("microbox_one",     "Microbox One",     "Xbox One",        FabricanteConsola.Microbox, "microbox", TipoEmpresaConsola.Primordial, F(22, 11, 2013), F(31, 12, 2023), 200_000f, 2, 1.15f, 58_000_000L),
                new DatosConsola("microbox_series",  "Microbox Series",  "Xbox Series X/S", FabricanteConsola.Microbox, "microbox", TipoEmpresaConsola.Primordial, F(10, 11, 2020), Activa,          240_000f, 2, 1.25f, 35_000_000L),

                // 3. Ninvento (6)
                new DatosConsola("ninvento_64",       "Ninvento 64",       "Nintendo 64",       FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(29, 9, 1996),  F(20, 8, 2002),  110_000f, 1, 0.95f,  33_000_000L),
                new DatosConsola("ninvento_cube",     "Ninvento Cube",     "GameCube",          FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(18, 11, 2001), F(14, 8, 2007),  140_000f, 2, 1.00f,  22_000_000L),
                new DatosConsola("ninvento_vii",      "Ninvento Vii",      "Wii",               FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(19, 11, 2006), F(20, 10, 2013), 150_000f, 2, 1.30f, 101_000_000L),
                new DatosConsola("ninvento_vii_u",    "Ninvento Vii U",    "Wii U",             FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(18, 11, 2012), F(31, 1, 2017),  160_000f, 2, 0.80f,  13_500_000L),
                new DatosConsola("ninvento_switch",   "Ninvento Switch",   "Nintendo Switch",   FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(3, 3, 2017),   F(31, 12, 2027), 190_000f, 2, 1.45f, 146_000_000L),
                new DatosConsola("ninvento_switch_2", "Ninvento Switch 2", "Nintendo Switch 2", FabricanteConsola.Ninvento, "ninvento", TipoEmpresaConsola.Primordial, F(5, 6, 2025),   Activa,          230_000f, 2, 1.50f,  65_000_000L),

                // 4. Segaia (1)
                new DatosConsola("segaia_dream", "Segaia Dream", "Dreamcast", FabricanteConsola.Segaia, "segaia", TipoEmpresaConsola.Primordial, F(9, 9, 1999), F(14, 2, 2002), 100_000f, 1, 0.80f, 9_100_000L),

                // =============================================================
                // EMPRESAS ALEATORIAS (32 CONSOLAS)
                // =============================================================

                // 5. VortexSystems (2)
                new DatosConsola("vortex_one", "Vortex One", "Potencia / Tech Gen 1", FabricanteConsola.VortexSystems, "vortex_systems", TipoEmpresaConsola.Aleatoria, F(14, 10, 2010), F(15, 11, 2017), 210_000f, 2, 1.20f, 45_000_000L),
                new DatosConsola("vortex_x",   "Vortex X",   "Potencia / Tech Gen 2", FabricanteConsola.VortexSystems, "vortex_systems", TipoEmpresaConsola.Aleatoria, F(18, 10, 2018), Activa,          250_000f, 2, 1.35f, 68_000_000L),

                // 6. KronoPlay (2)
                new DatosConsola("krono_deck",   "Krono Deck",   "Híbrida Indie Gen 1", FabricanteConsola.KronoPlay, "kronoplay", TipoEmpresaConsola.Aleatoria, F(12, 6, 2014),  F(30, 9, 2021), 130_000f, 1, 1.10f, 28_000_000L),
                new DatosConsola("krono_deck_2", "Krono Deck 2", "Híbrida Indie Gen 2", FabricanteConsola.KronoPlay, "kronoplay", TipoEmpresaConsola.Aleatoria, F(15, 11, 2021), Activa,         170_000f, 1, 1.25f, 48_000_000L),

                // 7. Nebula Interactive (2)
                new DatosConsola("nebula_core",  "Nebula Core",  "Online / Live Service Gen 1", FabricanteConsola.NebulaInteractive, "nebula_interactive", TipoEmpresaConsola.Aleatoria, F(8, 11, 2011),  F(20, 12, 2019), 180_000f, 2, 1.15f, 38_000_000L),
                new DatosConsola("nebula_cloud", "Nebula Cloud", "Online / Live Service Gen 2", FabricanteConsola.NebulaInteractive, "nebula_interactive", TipoEmpresaConsola.Aleatoria, F(20, 11, 2020), Activa,          210_000f, 2, 1.25f, 55_000_000L),

                // 8. AetherTech (3)
                new DatosConsola("aether_pulse", "Aether Pulse", "Competidor Temprano Gen 1", FabricanteConsola.AetherTech, "aethertech", TipoEmpresaConsola.Aleatoria, F(5, 11, 2003),  F(10, 6, 2010), 150_000f, 2, 1.00f, 26_000_000L),
                new DatosConsola("aether_nova",  "Aether Nova",  "Competidor Temprano Gen 2", FabricanteConsola.AetherTech, "aethertech", TipoEmpresaConsola.Aleatoria, F(12, 11, 2010), F(15, 8, 2018), 190_000f, 2, 1.15f, 44_000_000L),
                new DatosConsola("aether_prism", "Aether Prism", "Competidor Temprano Gen 3", FabricanteConsola.AetherTech, "aethertech", TipoEmpresaConsola.Aleatoria, F(10, 11, 2018), Activa,         230_000f, 2, 1.25f, 62_000_000L),

                // 9. Hyperion Corp (3)
                new DatosConsola("hyperion_128",      "Hyperion 128",      "Gama Alta Gen 1", FabricanteConsola.HyperionCorp, "hyperion_corp", TipoEmpresaConsola.Aleatoria, F(22, 9, 2004),  F(30, 11, 2012), 185_000f, 2, 1.10f, 30_000_000L),
                new DatosConsola("hyperion_evo",      "Hyperion Evo",      "Gama Alta Gen 2", FabricanteConsola.HyperionCorp, "hyperion_corp", TipoEmpresaConsola.Aleatoria, F(19, 11, 2013), F(15, 10, 2021), 225_000f, 2, 1.25f, 52_000_000L),
                new DatosConsola("hyperion_infinity", "Hyperion Infinity", "Gama Alta Gen 3", FabricanteConsola.HyperionCorp, "hyperion_corp", TipoEmpresaConsola.Aleatoria, F(4, 11, 2021),  Activa,          270_000f, 2, 1.35f, 70_000_000L),

                // 10. Kitsune Works (4)
                new DatosConsola("kitsune_pocket",  "Kitsune Pocket",  "Portátil JRPG Gen 1", FabricanteConsola.KitsuneWorks, "kitsune_works", TipoEmpresaConsola.Aleatoria, F(21, 3, 2001),  F(10, 8, 2008),  125_000f, 1, 1.05f, 34_000_000L),
                new DatosConsola("kitsune_dual",    "Kitsune Dual",    "Portátil JRPG Gen 2", FabricanteConsola.KitsuneWorks, "kitsune_works", TipoEmpresaConsola.Aleatoria, F(15, 11, 2008), F(30, 6, 2016),  150_000f, 1, 1.20f, 58_000_000L),
                new DatosConsola("kitsune_mirage",  "Kitsune Mirage",  "Portátil JRPG Gen 3", FabricanteConsola.KitsuneWorks, "kitsune_works", TipoEmpresaConsola.Aleatoria, F(18, 5, 2016),  F(31, 12, 2023), 185_000f, 2, 1.25f, 64_000_000L),
                new DatosConsola("kitsune_horizon", "Kitsune Horizon", "Portátil JRPG Gen 4", FabricanteConsola.KitsuneWorks, "kitsune_works", TipoEmpresaConsola.Aleatoria, F(22, 11, 2023), Activa,          220_000f, 2, 1.35f, 72_000_000L),

                // 11. Onyx Dynamics (4)
                new DatosConsola("onyx_640",          "Onyx 640",          "Hardware Lujo Gen 1", FabricanteConsola.OnyxDynamics, "onyx_dynamics", TipoEmpresaConsola.Aleatoria, F(10, 11, 2002), F(15, 9, 2009),  190_000f, 2, 1.05f, 20_000_000L),
                new DatosConsola("onyx_cinema",       "Onyx Cinema",       "Hardware Lujo Gen 2", FabricanteConsola.OnyxDynamics, "onyx_dynamics", TipoEmpresaConsola.Aleatoria, F(12, 11, 2009), F(20, 11, 2016), 230_000f, 2, 1.20f, 36_000_000L),
                new DatosConsola("onyx_sovereign",    "Onyx Sovereign",    "Hardware Lujo Gen 3", FabricanteConsola.OnyxDynamics, "onyx_dynamics", TipoEmpresaConsola.Aleatoria, F(8, 11, 2016),  F(31, 12, 2024), 260_000f, 2, 1.30f, 48_000_000L),
                new DatosConsola("onyx_sovereign_ii", "Onyx Sovereign II", "Hardware Lujo Gen 4", FabricanteConsola.OnyxDynamics, "onyx_dynamics", TipoEmpresaConsola.Aleatoria, F(14, 11, 2024), Activa,          295_000f, 2, 1.40f, 55_000_000L),

                // 12. Solaris Ent. (3)
                new DatosConsola("solaris_move",      "Solaris Move",      "Movimiento / Familiar", FabricanteConsola.SolarisEnt, "solaris_ent", TipoEmpresaConsola.Aleatoria, F(16, 11, 2005), F(20, 5, 2012),  145_000f, 1, 1.15f, 42_000_000L),
                new DatosConsola("solaris_vision_vr", "Solaris Vision VR", "VR Gen 1",              FabricanteConsola.SolarisEnt, "solaris_ent", TipoEmpresaConsola.Aleatoria, F(28, 10, 2012), F(10, 10, 2019), 185_000f, 2, 1.10f, 24_000_000L),
                new DatosConsola("solaris_sphere",    "Solaris Sphere",    "VR / Familiar Gen 2",   FabricanteConsola.SolarisEnt, "solaris_ent", TipoEmpresaConsola.Aleatoria, F(15, 11, 2019), Activa,          220_000f, 2, 1.25f, 46_000_000L),

                // 13. Valhalla Systems (3)
                new DatosConsola("valhalla_core",   "Valhalla Core",   "RPG / Mundo Abierto Gen 1", FabricanteConsola.ValhallaSystems, "valhalla_systems", TipoEmpresaConsola.Aleatoria, F(24, 11, 2006), F(15, 11, 2014), 175_000f, 2, 1.15f, 35_000_000L),
                new DatosConsola("valhalla_odin",   "Valhalla Odin",   "RPG / Mundo Abierto Gen 2", FabricanteConsola.ValhallaSystems, "valhalla_systems", TipoEmpresaConsola.Aleatoria, F(12, 11, 2014), F(20, 11, 2022), 215_000f, 2, 1.25f, 54_000_000L),
                new DatosConsola("valhalla_asgard", "Valhalla Asgard", "RPG / Mundo Abierto Gen 3", FabricanteConsola.ValhallaSystems, "valhalla_systems", TipoEmpresaConsola.Aleatoria, F(17, 11, 2022), Activa,          255_000f, 2, 1.35f, 66_000_000L),

                // 14. TitanGrid (3)
                new DatosConsola("titan_arena", "Titan Arena", "Competitivo / Esports Gen 1", FabricanteConsola.TitanGrid, "titangrid", TipoEmpresaConsola.Aleatoria, F(4, 10, 2007),  F(12, 12, 2014), 175_000f, 2, 1.15f, 32_000_000L),
                new DatosConsola("titan_pro",   "Titan Pro",   "Competitivo / Esports Gen 2", FabricanteConsola.TitanGrid, "titangrid", TipoEmpresaConsola.Aleatoria, F(10, 11, 2014), F(15, 11, 2021), 215_000f, 2, 1.25f, 50_000_000L),
                new DatosConsola("titan_apex",  "Titan Apex",  "Competitivo / Esports Gen 3", FabricanteConsola.TitanGrid, "titangrid", TipoEmpresaConsola.Aleatoria, F(19, 11, 2021), Activa,          250_000f, 2, 1.35f, 64_000_000L),

                // 15. PulseBox (2 — quiebra el 18/01/2023)
                new DatosConsola("pulse_mini",   "Pulse Mini",   "Microconsola Gen 1", FabricanteConsola.PulseBox, "pulsebox", TipoEmpresaConsola.Aleatoria, F(14, 6, 2013),  F(30, 9, 2018),  95_000f,  1, 0.85f, 12_000_000L),
                new DatosConsola("pulse_stream", "Pulse Stream", "Nube / Microconsola", FabricanteConsola.PulseBox, "pulsebox", TipoEmpresaConsola.Aleatoria, F(19, 11, 2019), F(18, 1, 2023), 120_000f, 1, 0.90f, 16_000_000L),

                // 16. Zenith Interactive (1)
                new DatosConsola("zenith_one", "Zenith One", "Gigante Tech AAA", FabricanteConsola.ZenithInteractive, "zenith_interactive", TipoEmpresaConsola.Aleatoria, F(11, 11, 2021), Activa, 300_000f, 2, 1.50f, 78_000_000L)
            };

            VincularSucesorasGeneracionales(lista);
            return lista;
        }

        public void SincronizarEstadoInicial(int anoInicial)
        {
            SincronizarEstadoInicial(new FechaCalendario(1, 1, anoInicial));
        }

        public void SincronizarEstadoInicial(FechaCalendario fechaInicial)
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();

            fechaActual = fechaInicial.EsValida ? fechaInicial : new FechaCalendario(1, 1, 2000);
            _inicializado = true;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola == null) continue;
                consola.estadoActual = consola.EvaluarEstadoEnFecha(fechaActual);
            }

            OnMercadoConsolasActualizado?.Invoke(fechaActual);
        }

        public void ActualizarMercadoParaAno(int nuevoAno, bool dispararEventos = true)
        {
            ActualizarMercadoParaFecha(new FechaCalendario(31, 12, nuevoAno), dispararEventos);
        }

        /// <summary>
        /// Actualiza el estado de lanzamiento y cierre automático de todas las consolas para la fecha exacta.
        /// Dispara OnConsolaLanzada y OnConsolaRetirada solo para empresas activas en la partida actual.
        /// </summary>
        public void ActualizarMercadoParaFecha(FechaCalendario nuevaFecha, bool dispararEventos = true)
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();

            fechaActual = nuevaFecha.EsValida ? nuevaFecha : new FechaCalendario(1, 1, 2000);
            _inicializado = true;

            List<DatosConsola> lanzadas = null;
            List<DatosConsola> retiradas = null;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola == null) continue;

                EstadoCicloConsola estadoPrevio = consola.estadoActual;
                EstadoCicloConsola estadoNuevo = consola.EvaluarEstadoEnFecha(fechaActual);
                consola.estadoActual = estadoNuevo;

                if (!dispararEventos || estadoPrevio == estadoNuevo) continue;
                if (!PerteneceAEmpresaActivaEnPartida(consola)) continue;

                if (estadoPrevio == EstadoCicloConsola.NoLanzada &&
                    (estadoNuevo == EstadoCicloConsola.Activa || estadoNuevo == EstadoCicloConsola.FinDeCicloProximo))
                {
                    if (lanzadas == null) lanzadas = new List<DatosConsola>();
                    lanzadas.Add(consola);
                }
                else if (estadoPrevio != EstadoCicloConsola.Retirada && estadoNuevo == EstadoCicloConsola.Retirada)
                {
                    if (retiradas == null) retiradas = new List<DatosConsola>();
                    retiradas.Add(consola);
                }
            }

            if (lanzadas != null)
            {
                for (int i = 0; i < lanzadas.Count; i++)
                {
                    DatosConsola c = lanzadas[i];
                    Debug.Log($"[ConsolasJuego] ¡LANZAMIENTO ({fechaActual})! {c.nombreConsola} ({c.nombreEmpresa}) llega al mercado.");
                    OnConsolaLanzada?.Invoke(c, fechaActual);
                }
            }

            if (retiradas != null)
            {
                for (int i = 0; i < retiradas.Count; i++)
                {
                    DatosConsola c = retiradas[i];
                    Debug.Log($"[ConsolasJuego] CIERRE DE MERCADO ({fechaActual}): {c.nombreConsola} ({c.nombreEmpresa}) cerrada para nuevos lanzamientos.");
                    OnConsolaRetirada?.Invoke(c, fechaActual);
                }
            }

            OnMercadoConsolasActualizado?.Invoke(fechaActual);
        }

        private bool PerteneceAEmpresaActivaEnPartida(DatosConsola consola)
        {
            if (consola == null) return false;
            if (empresasConsolas == null) return consola.tipoEmpresa == TipoEmpresaConsola.Primordial;
            return empresasConsolas.EstaEmpresaEnPartida(consola.idEmpresa) ||
                   empresasConsolas.EstaEmpresaEnPartida(consola.nombreEmpresa);
        }

        // =====================================================================
        // CONSULTAS PARA SELECTOR DE LANZAMIENTOS Y EXCLUSIVIDADES
        // =====================================================================

        /// <summary>
        /// Devuelve ÚNICAMENTE las consolas abiertas para nuevos lanzamientos en la fecha consultada:
        /// - Pertenecen a empresas presentes en la partida actual (4 primordiales + aleatorias elegidas).
        /// - Ya se lanzaron (fecha >= fechaLanzamiento).
        /// - Aún no llegan a su fechaSalidaMercado (o siguen Activas).
        /// </summary>
        public List<DatosConsola> ObtenerConsolasDisponiblesParaLanzamiento(FechaCalendario? fecha = null)
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();

            FechaCalendario f = fecha ?? ObtenerFechaDesdeReloj();
            List<DatosConsola> resultado = new List<DatosConsola>();

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola c = catalogoConsolas[i];
                if (c == null) continue;
                if (!PerteneceAEmpresaActivaEnPartida(c)) continue;
                if (c.EstaActivaEnFecha(f))
                {
                    resultado.Add(c);
                }
            }

            return resultado;
        }

        public bool EstaConsolaAbiertaParaLanzamiento(string idConsola, FechaCalendario? fecha = null)
        {
            DatosConsola c = ObtenerConsolaPorId(idConsola);
            if (c == null) return false;
            if (!PerteneceAEmpresaActivaEnPartida(c)) return false;
            FechaCalendario f = fecha ?? ObtenerFechaDesdeReloj();
            return c.EstaActivaEnFecha(f);
        }

        public List<DatosConsola> ObtenerConsolasActivas(int? ano = null)
        {
            FechaCalendario f = ano.HasValue ? new FechaCalendario(31, 12, ano.Value) : ObtenerFechaDesdeReloj();
            return ObtenerConsolasDisponiblesParaLanzamiento(f);
        }

        public List<DatosConsola> ObtenerConsolasActivasPorEmpresa(string nombreOIdEmpresa, FechaCalendario? fecha = null)
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();

            FechaCalendario f = fecha ?? ObtenerFechaDesdeReloj();
            List<DatosConsola> resultado = new List<DatosConsola>();
            if (string.IsNullOrWhiteSpace(nombreOIdEmpresa)) return resultado;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola c = catalogoConsolas[i];
                if (c == null) continue;
                if (!PerteneceAEmpresaActivaEnPartida(c)) continue;
                if (c.PerteneceAEmpresa(nombreOIdEmpresa) && c.EstaActivaEnFecha(f))
                {
                    resultado.Add(c);
                }
            }

            return resultado;
        }

        public List<DatosConsola> ObtenerConsolasActivasPorEmpresa(string nombreOIdEmpresa, int ano)
        {
            // Para compatibilidad por año, verifica si la empresa tiene alguna consola activa en ese año
            ResolverReferencias();
            AsegurarCatalogoInicializado();

            List<DatosConsola> resultado = new List<DatosConsola>();
            if (string.IsNullOrWhiteSpace(nombreOIdEmpresa)) return resultado;

            FechaCalendario inicioAno = new FechaCalendario(1, 1, ano);
            FechaCalendario finAno = new FechaCalendario(31, 12, ano);

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola c = catalogoConsolas[i];
                if (c == null) continue;
                if (!PerteneceAEmpresaActivaEnPartida(c)) continue;
                if (!c.PerteneceAEmpresa(nombreOIdEmpresa)) continue;

                bool yaSalioEnAno = c.fechaLanzamiento <= finAno;
                bool sigueAbiertaEnAno = !c.TieneRetiroProgramado || c.fechaSalidaMercado > inicioAno;
                if (yaSalioEnAno && sigueAbiertaEnAno)
                {
                    resultado.Add(c);
                }
            }

            return resultado;
        }

        public bool TieneConsolaActivaLaEmpresa(string nombreOIdEmpresa, FechaCalendario fecha)
        {
            return ObtenerConsolasActivasPorEmpresa(nombreOIdEmpresa, fecha).Count > 0;
        }

        public bool TieneConsolaActivaLaEmpresa(string nombreOIdEmpresa, int? ano = null)
        {
            if (ano.HasValue)
            {
                return ObtenerConsolasActivasPorEmpresa(nombreOIdEmpresa, ano.Value).Count > 0;
            }
            return ObtenerConsolasActivasPorEmpresa(nombreOIdEmpresa, ObtenerFechaDesdeReloj()).Count > 0;
        }

        public DatosConsola ObtenerConsolaPorId(string idConsola)
        {
            AsegurarCatalogoInicializado();
            if (string.IsNullOrWhiteSpace(idConsola)) return null;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola c = catalogoConsolas[i];
                if (c != null && c.CoincideId(idConsola))
                {
                    return c;
                }
            }
            return null;
        }

        public DatosConsola ObtenerConsolaPrincipalDeEmpresa(string nombreOIdEmpresa, FechaCalendario? fecha = null)
        {
            List<DatosConsola> activas = ObtenerConsolasActivasPorEmpresa(nombreOIdEmpresa, fecha);
            if (activas.Count == 0) return null;

            DatosConsola masReciente = activas[0];
            for (int i = 1; i < activas.Count; i++)
            {
                if (activas[i].fechaLanzamiento >= masReciente.fechaLanzamiento)
                {
                    masReciente = activas[i];
                }
            }
            return masReciente;
        }

        /// <summary>
        /// Devuelve la próxima consola de una empresa (aún no lanzada) que esté a <= mesesLimite (18 meses por defecto)
        /// de su fechaLanzamiento, siempre que la empresa participe en la partida actual.
        /// </summary>
        public DatosConsola ObtenerProximaConsolaDeEmpresa(
            string nombreOIdEmpresa,
            FechaCalendario? fecha = null,
            int mesesLimite = DatosConsola.MesesVentanaDevKitProximaConsola)
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();
            if (string.IsNullOrWhiteSpace(nombreOIdEmpresa)) return null;

            FechaCalendario f = fecha ?? ObtenerFechaDesdeReloj();
            DatosConsola candidata = null;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola c = catalogoConsolas[i];
                if (c == null) continue;
                if (!PerteneceAEmpresaActivaEnPartida(c)) continue;
                if (!c.PerteneceAEmpresa(nombreOIdEmpresa)) continue;
                if (!c.EstaProximaALanzarseEnFecha(f, mesesLimite)) continue;

                if (candidata == null || c.fechaLanzamiento < candidata.fechaLanzamiento)
                {
                    candidata = c;
                }
            }

            return candidata;
        }

        /// <summary>
        /// Indica si la empresa puede ofertar exclusividades en esta fecha: tiene al menos una consola activa
        /// O una próxima consola a <= 18 meses de lanzamiento (DevKit).
        /// </summary>
        public bool TieneConsolaActivaOProximaLaEmpresa(
            string nombreOIdEmpresa,
            FechaCalendario fecha,
            int mesesLimiteProxima = DatosConsola.MesesVentanaDevKitProximaConsola)
        {
            return TieneConsolaActivaLaEmpresa(nombreOIdEmpresa, fecha) ||
                   ObtenerProximaConsolaDeEmpresa(nombreOIdEmpresa, fecha, mesesLimiteProxima) != null;
        }

        /// <summary>
        /// Selecciona una consola específica objetivo para un contrato de exclusividad de la empresa:
        /// - Puede ser su consola vigente más reciente O una próxima consola a <= 18 meses (DevKit).
        /// </summary>
        public DatosConsola SeleccionarConsolaObjetivoParaExclusividad(
            string nombreOIdEmpresa,
            FechaCalendario fecha,
            out bool esProximaConsolaDevKit,
            int mesesLimiteProxima = DatosConsola.MesesVentanaDevKitProximaConsola)
        {
            esProximaConsolaDevKit = false;
            DatosConsola vigente = ObtenerConsolaPrincipalDeEmpresa(nombreOIdEmpresa, fecha);
            DatosConsola proxima = ObtenerProximaConsolaDeEmpresa(nombreOIdEmpresa, fecha, mesesLimiteProxima);

            if (proxima != null && vigente != null)
            {
                // Si la consola vigente ya está en fin de ciclo o por azar (55%), priorizar la próxima consola DevKit
                bool elegirProxima = vigente.EvaluarEstadoEnFecha(fecha) == EstadoCicloConsola.FinDeCicloProximo ||
                                     UnityEngine.Random.value < 0.55f;
                if (elegirProxima)
                {
                    esProximaConsolaDevKit = true;
                    return proxima;
                }
                return vigente;
            }

            if (proxima != null)
            {
                esProximaConsolaDevKit = true;
                return proxima;
            }

            return vigente;
        }

        /// <summary>
        /// Calcula requisitos técnicos (resolución mínima y FPS mínimos) acordes a la época/generación
        /// de lanzamiento de la consola objetivo (y exigencia técnica del fabricante).
        /// </summary>
        public static void ObtenerRequisitosTecnicosPorEpoca(
            DatosConsola consola,
            bool exigeAltoRendimientoEmpresa,
            out ResolucionObjetivo resolucionMinima,
            out RendimientoFPS fpsMinimos)
        {
            int anoGen = consola != null && consola.fechaLanzamiento.EsValida ? consola.fechaLanzamiento.ano : 2000;

            if (anoGen >= 2020)
            {
                resolucionMinima = exigeAltoRendimientoEmpresa ? ResolucionObjetivo.UHD4K : ResolucionObjetivo.QHD1440p;
                fpsMinimos = RendimientoFPS.FPS60;
            }
            else if (anoGen >= 2013)
            {
                resolucionMinima = ResolucionObjetivo.FullHD1080p;
                fpsMinimos = exigeAltoRendimientoEmpresa ? RendimientoFPS.FPS60 : RendimientoFPS.FPS30;
            }
            else if (anoGen >= 2005)
            {
                resolucionMinima = ResolucionObjetivo.HD720p;
                fpsMinimos = exigeAltoRendimientoEmpresa ? RendimientoFPS.FPS60 : RendimientoFPS.FPS30;
            }
            else
            {
                resolucionMinima = ResolucionObjetivo.SD480p;
                fpsMinimos = exigeAltoRendimientoEmpresa ? RendimientoFPS.FPS60 : RendimientoFPS.FPS30;
            }
        }

        /// <summary>
        /// Devuelve la fecha más temprana de entrada y más tardía de salida de una empresa (SinFecha si tiene consola Activa).
        /// </summary>
        public static void ObtenerVentanaHistoricaEmpresa(
            string nombreOIdEmpresa,
            out FechaCalendario primeraSalida,
            out FechaCalendario cierreDefinitivo)
        {
            primeraSalida = FechaCalendario.SinFecha;
            cierreDefinitivo = FechaCalendario.SinFecha;

            if (_catalogoMaestroCache == null || _catalogoMaestroCache.Count < 48)
            {
                _catalogoMaestroCache = CrearCatalogoHistoricoPorDefecto();
            }

            bool algunaSinRetiro = false;
            for (int i = 0; i < _catalogoMaestroCache.Count; i++)
            {
                DatosConsola c = _catalogoMaestroCache[i];
                if (c == null || !c.PerteneceAEmpresa(nombreOIdEmpresa)) continue;

                if (!primeraSalida.EsValida || c.fechaLanzamiento < primeraSalida)
                {
                    primeraSalida = c.fechaLanzamiento;
                }

                if (!c.TieneRetiroProgramado)
                {
                    algunaSinRetiro = true;
                }
                else if (!cierreDefinitivo.EsValida || c.fechaSalidaMercado > cierreDefinitivo)
                {
                    cierreDefinitivo = c.fechaSalidaMercado;
                }
            }

            if (algunaSinRetiro)
            {
                cierreDefinitivo = FechaCalendario.SinFecha;
            }
        }
    }
}
