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
        VortexSystems = 4
    }

    public enum EstadoCicloConsola
    {
        NoLanzada = 0,
        Activa = 1,
        Retirada = 2
    }

    [Serializable]
    public class DatosConsola
    {
        [Header("Identidad")]
        public string idConsola;
        public string nombreConsola;
        public string equivalenteReal;
        public FabricanteConsola fabricante;
        public string nombreEmpresa;

        [Header("Ciclo Histórico")]
        public int anoLanzamiento;
        [Tooltip("0 significa que la consola permanece activa sin fecha de retiro.")]
        public int anoRetiro;
        public EstadoCicloConsola estadoActual = EstadoCicloConsola.NoLanzada;

        [Header("Parámetros de Mercado y Desarrollo")]
        public float costoLicenciaUSD = 150_000f;
        public int semanasPorteo = 2;
        public float cuotaMercadoBase = 1.0f;

        public bool TieneRetiroProgramado => anoRetiro > 0;

        public DatosConsola()
        {
        }

        public DatosConsola(
            string idConsola,
            string nombreConsola,
            string equivalenteReal,
            FabricanteConsola fabricante,
            int anoLanzamiento,
            int anoRetiro,
            float costoLicenciaUSD,
            int semanasPorteo,
            float cuotaMercadoBase)
        {
            this.idConsola = idConsola;
            this.nombreConsola = nombreConsola;
            this.equivalenteReal = equivalenteReal;
            this.fabricante = fabricante;
            this.nombreEmpresa = ObtenerNombreEmpresaFabricante(fabricante);
            this.anoLanzamiento = anoLanzamiento;
            this.anoRetiro = anoRetiro;
            this.costoLicenciaUSD = costoLicenciaUSD;
            this.semanasPorteo = semanasPorteo;
            this.cuotaMercadoBase = cuotaMercadoBase;
            this.estadoActual = EstadoCicloConsola.NoLanzada;
        }

        /// <summary>
        /// Evalúa si la consola está activa en el mercado durante un año específico.
        /// Una consola se considera retirada a partir de su año de retiro (inclusive).
        /// </summary>
        public bool EstaActivaEnAno(int ano)
        {
            return EvaluarEstadoEnAno(ano) == EstadoCicloConsola.Activa;
        }

        /// <summary>
        /// Devuelve el estado histórico de la consola para el año indicado.
        /// </summary>
        public EstadoCicloConsola EvaluarEstadoEnAno(int ano)
        {
            if (ano < anoLanzamiento)
            {
                return EstadoCicloConsola.NoLanzada;
            }

            if (TieneRetiroProgramado && ano >= anoRetiro)
            {
                return EstadoCicloConsola.Retirada;
            }

            return EstadoCicloConsola.Activa;
        }

        /// <summary>
        /// Devuelve un factor de vigencia en el mercado (0 si no existe o ya fue retirada;
        /// arranque gradual en su año de lanzamiento, pico en su vida media y declive previo al retiro).
        /// </summary>
        public float CalcularFactorMercadoEnAno(int ano)
        {
            if (!EstaActivaEnAno(ano))
            {
                return 0f;
            }

            if (ano == anoLanzamiento)
            {
                return 0.80f;
            }

            if (TieneRetiroProgramado)
            {
                int anosRestantes = anoRetiro - ano;
                if (anosRestantes <= 1) return 0.55f;
                if (anosRestantes == 2) return 0.78f;
            }

            return 1.0f;
        }

        public string ObtenerTextoRetiro()
        {
            return TieneRetiroProgramado ? anoRetiro.ToString() : "Activa";
        }

        public static string ObtenerNombreEmpresaFabricante(FabricanteConsola fabricante)
        {
            return fabricante == FabricanteConsola.VortexSystems
                ? "Vortex Systems"
                : fabricante.ToString();
        }
    }

    /// <summary>
    /// Administra el ciclo de vida histórico (lanzamiento y retiro) de todas las consolas
    /// de Sonymax, Microbox, Ninvento y Segaia, sincronizándose automáticamente con el calendario del estudio.
    /// </summary>
    public class ConsolasJuego : MonoBehaviour
    {
        [Header("Catálogo Histórico de Consolas")]
        [SerializeField] private List<DatosConsola> catalogoConsolas = new List<DatosConsola>();

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;

        [Header("Estado de Simulación")]
        [SerializeField] private int anoActual = 2000;

        private int _ultimoAnoProcesado = -1;

        public IReadOnlyList<DatosConsola> CatalogoConsolas
        {
            get
            {
                AsegurarCatalogoInicializado();
                return catalogoConsolas;
            }
        }

        public int AnoActual => anoActual;

        /// <summary>Se dispara cuando una consola entra al mercado al llegar a su año de lanzamiento.</summary>
        public event Action<DatosConsola, int> OnConsolaLanzada;

        /// <summary>Se dispara cuando una consola sale del mercado al llegar a su año de retiro.</summary>
        public event Action<DatosConsola, int> OnConsolaRetirada;

        /// <summary>Se dispara cuando el mercado de consolas se actualiza para un año.</summary>
        public event Action<int> OnMercadoConsolasActualizado;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarCatalogoInicializado();
            int anoInicial = timeControlManager != null ? timeControlManager.CurrentYear : anoActual;
            SincronizarEstadoInicial(anoInicial);
        }

        private void OnEnable()
        {
            ResolverReferencias();
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged += HandleDateChanged;
                SincronizarSiCambioDeAno(timeControlManager.CurrentYear);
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
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            SincronizarSiCambioDeAno(year);
        }

        private void SincronizarSiCambioDeAno(int year)
        {
            if (_ultimoAnoProcesado < 0)
            {
                SincronizarEstadoInicial(year);
                return;
            }

            if (year == _ultimoAnoProcesado)
            {
                return;
            }

            // Si el tiempo avanza varios años (ej. al cargar partida o saltar), procesa año por año
            if (year > _ultimoAnoProcesado)
            {
                for (int y = _ultimoAnoProcesado + 1; y <= year; y++)
                {
                    ActualizarMercadoParaAno(y, dispararEventos: true);
                }
            }
            else
            {
                // Si se reinició o cargó una partida en un año anterior, resincroniza sin falsos eventos
                SincronizarEstadoInicial(year);
            }
        }

        private void AsegurarCatalogoInicializado()
        {
            if (catalogoConsolas != null && catalogoConsolas.Count > 0)
            {
                return;
            }

            catalogoConsolas = CrearCatalogoHistoricoPorDefecto();
        }

        /// <summary>
        /// Crea el catálogo histórico oficial de las 15 consolas de Sonymax, Microbox, Ninvento y Segaia.
        /// </summary>
        public static List<DatosConsola> CrearCatalogoHistoricoPorDefecto()
        {
            return new List<DatosConsola>
            {
                // 1. Sonymax (PlayStation)
                new DatosConsola("playmax_1", "PlayMax 1", "PlayStation 1", FabricanteConsola.Sonymax, 1994, 2003, 120_000f, 1, 1.05f),
                new DatosConsola("playmax_2", "PlayMax 2", "PlayStation 2", FabricanteConsola.Sonymax, 2000, 2011, 160_000f, 2, 1.35f),
                new DatosConsola("playmax_3", "PlayMax 3", "PlayStation 3", FabricanteConsola.Sonymax, 2006, 2015, 200_000f, 2, 1.25f),
                new DatosConsola("playmax_4", "PlayMax 4", "PlayStation 4", FabricanteConsola.Sonymax, 2013, 2022, 220_000f, 2, 1.40f),
                new DatosConsola("playmax_5", "PlayMax 5", "PlayStation 5", FabricanteConsola.Sonymax, 2020, 0,    260_000f, 2, 1.45f),

                // 2. Microbox (Xbox)
                new DatosConsola("microbox_clasica", "Microbox Clásica", "Xbox",            FabricanteConsola.Microbox, 2001, 2006, 150_000f, 2, 0.95f),
                new DatosConsola("microbox_360",     "Microbox 360",     "Xbox 360",        FabricanteConsola.Microbox, 2005, 2015, 180_000f, 2, 1.25f),
                new DatosConsola("microbox_one",     "Microbox One",     "Xbox One",        FabricanteConsola.Microbox, 2013, 2021, 200_000f, 2, 1.15f),
                new DatosConsola("microbox_series",  "Microbox Series",  "Xbox Series X/S", FabricanteConsola.Microbox, 2020, 0,    240_000f, 2, 1.25f),

                // 3. Ninvento (Nintendo)
                new DatosConsola("ninvento_64",     "Ninvento 64",        "Nintendo 64",     FabricanteConsola.Ninvento, 1996, 2002, 110_000f, 1, 0.95f),
                new DatosConsola("ninvento_cube",   "Ninvento Cube",      "GameCube",        FabricanteConsola.Ninvento, 2001, 2007, 140_000f, 2, 1.00f),
                new DatosConsola("ninvento_wii",    "Ninvento Wii / Vii", "Wii",             FabricanteConsola.Ninvento, 2006, 2013, 150_000f, 2, 1.30f),
                new DatosConsola("ninvento_vii_u",  "Ninvento Vii U",     "Wii U",           FabricanteConsola.Ninvento, 2012, 2017, 160_000f, 2, 0.80f),
                new DatosConsola("ninvento_switch", "Ninvento Switch",    "Nintendo Switch", FabricanteConsola.Ninvento, 2017, 0,    190_000f, 2, 1.45f),

                // 4. Segaia (Sega)
                new DatosConsola("segaia_dream", "Segaia Dream", "Dreamcast", FabricanteConsola.Segaia, 1999, 2002, 100_000f, 1, 0.80f),

                // 5. Vortex Systems (Gigante Tecnológico / Híbrido)
                new DatosConsola("vortex_one", "Vortex One", "Consola Híbrida / Tech Gen 1", FabricanteConsola.VortexSystems, 2010, 2017, 210_000f, 2, 1.20f),
                new DatosConsola("vortex_x",   "Vortex X",   "Consola Híbrida / Tech Gen 2", FabricanteConsola.VortexSystems, 2018, 0,    250_000f, 2, 1.35f)
            };
        }

        /// <summary>
        /// Establece el estado inicial de todas las consolas para el año de arranque/carga
        /// sin disparar notificaciones de lanzamiento o retiro retrospectivas.
        /// </summary>
        public void SincronizarEstadoInicial(int anoInicial)
        {
            AsegurarCatalogoInicializado();
            anoActual = anoInicial;
            _ultimoAnoProcesado = anoInicial;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola == null) continue;
                consola.estadoActual = consola.EvaluarEstadoEnAno(anoInicial);
            }

            OnMercadoConsolasActualizado?.Invoke(anoActual);
        }

        /// <summary>
        /// Actualiza el estado de lanzamiento y retiro de todas las consolas para el año indicado
        /// y dispara los eventos OnConsolaLanzada / OnConsolaRetirada en cada transición.
        /// </summary>
        public void ActualizarMercadoParaAno(int nuevoAno, bool dispararEventos = true)
        {
            AsegurarCatalogoInicializado();

            anoActual = nuevoAno;
            _ultimoAnoProcesado = nuevoAno;

            List<DatosConsola> lanzadasEsteAno = null;
            List<DatosConsola> retiradasEsteAno = null;

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola == null) continue;

                EstadoCicloConsola estadoPrevio = consola.estadoActual;
                EstadoCicloConsola estadoNuevo = consola.EvaluarEstadoEnAno(nuevoAno);
                consola.estadoActual = estadoNuevo;

                if (!dispararEventos || estadoPrevio == estadoNuevo)
                {
                    continue;
                }

                if (estadoPrevio == EstadoCicloConsola.NoLanzada && estadoNuevo == EstadoCicloConsola.Activa)
                {
                    if (lanzadasEsteAno == null) lanzadasEsteAno = new List<DatosConsola>();
                    lanzadasEsteAno.Add(consola);
                }
                else if (estadoPrevio != EstadoCicloConsola.Retirada && estadoNuevo == EstadoCicloConsola.Retirada)
                {
                    if (retiradasEsteAno == null) retiradasEsteAno = new List<DatosConsola>();
                    retiradasEsteAno.Add(consola);
                }
            }

            if (lanzadasEsteAno != null)
            {
                for (int i = 0; i < lanzadasEsteAno.Count; i++)
                {
                    DatosConsola c = lanzadasEsteAno[i];
                    Debug.Log($"[ConsolasJuego] ¡LANZAMIENTO EN {nuevoAno}! {c.nombreConsola} ({c.nombreEmpresa}) llega al mercado.");
                    OnConsolaLanzada?.Invoke(c, nuevoAno);
                }
            }

            if (retiradasEsteAno != null)
            {
                for (int i = 0; i < retiradasEsteAno.Count; i++)
                {
                    DatosConsola c = retiradasEsteAno[i];
                    Debug.Log($"[ConsolasJuego] RETIRO EN {nuevoAno}: {c.nombreConsola} ({c.nombreEmpresa}) deja de fabricarse y sale del mercado.");
                    OnConsolaRetirada?.Invoke(c, nuevoAno);
                }
            }

            OnMercadoConsolasActualizado?.Invoke(nuevoAno);
        }

        // =====================================================================
        // CONSULTAS DE CONSOLAS POR AÑO, FABRICANTE Y ESTADO
        // =====================================================================

        public List<DatosConsola> ObtenerConsolasActivas(int? ano = null)
        {
            return ObtenerConsolasPorEstado(EstadoCicloConsola.Activa, ano);
        }

        public List<DatosConsola> ObtenerConsolasRetiradas(int? ano = null)
        {
            return ObtenerConsolasPorEstado(EstadoCicloConsola.Retirada, ano);
        }

        public List<DatosConsola> ObtenerProximosLanzamientos(int? ano = null)
        {
            return ObtenerConsolasPorEstado(EstadoCicloConsola.NoLanzada, ano);
        }

        public List<DatosConsola> ObtenerConsolasPorEstado(EstadoCicloConsola estado, int? ano = null)
        {
            AsegurarCatalogoInicializado();
            int anoConsulta = ano ?? anoActual;
            List<DatosConsola> resultado = new List<DatosConsola>();

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null && consola.EvaluarEstadoEnAno(anoConsulta) == estado)
                {
                    resultado.Add(consola);
                }
            }

            return resultado;
        }

        public List<DatosConsola> ObtenerConsolasActivasPorFabricante(FabricanteConsola fabricante, int? ano = null)
        {
            AsegurarCatalogoInicializado();
            int anoConsulta = ano ?? anoActual;
            List<DatosConsola> resultado = new List<DatosConsola>();

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null &&
                    consola.fabricante == fabricante &&
                    consola.EstaActivaEnAno(anoConsulta))
                {
                    resultado.Add(consola);
                }
            }

            return resultado;
        }

        public List<DatosConsola> ObtenerConsolasActivasPorEmpresa(string nombreEmpresa, int? ano = null)
        {
            AsegurarCatalogoInicializado();
            int anoConsulta = ano ?? anoActual;
            List<DatosConsola> resultado = new List<DatosConsola>();

            if (string.IsNullOrWhiteSpace(nombreEmpresa))
            {
                return resultado;
            }

            string buscada = nombreEmpresa.Trim();
            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null &&
                    string.Equals(consola.nombreEmpresa?.Trim(), buscada, StringComparison.OrdinalIgnoreCase) &&
                    consola.EstaActivaEnAno(anoConsulta))
                {
                    resultado.Add(consola);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve todas las consolas cuyo año de lanzamiento coincide exactamente con el año consultado.
        /// </summary>
        public List<DatosConsola> ObtenerLanzamientosDelAno(int ano)
        {
            AsegurarCatalogoInicializado();
            List<DatosConsola> resultado = new List<DatosConsola>();

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null && consola.anoLanzamiento == ano)
                {
                    resultado.Add(consola);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve todas las consolas cuyo año de retiro coincide exactamente con el año consultado.
        /// </summary>
        public List<DatosConsola> ObtenerRetirosDelAno(int ano)
        {
            AsegurarCatalogoInicializado();
            List<DatosConsola> resultado = new List<DatosConsola>();

            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null && consola.TieneRetiroProgramado && consola.anoRetiro == ano)
                {
                    resultado.Add(consola);
                }
            }

            return resultado;
        }

        public DatosConsola ObtenerConsolaPorId(string idConsola)
        {
            AsegurarCatalogoInicializado();
            if (string.IsNullOrWhiteSpace(idConsola)) return null;

            string buscado = idConsola.Trim();
            for (int i = 0; i < catalogoConsolas.Count; i++)
            {
                DatosConsola consola = catalogoConsolas[i];
                if (consola != null &&
                    string.Equals(consola.idConsola?.Trim(), buscado, StringComparison.OrdinalIgnoreCase))
                {
                    return consola;
                }
            }

            return null;
        }

        /// <summary>
        /// Devuelve la consola activa más reciente de una empresa en el año consultado
        /// (o null si la compañía ya retiró todo su hardware, como Segaia a partir de 2002).
        /// </summary>
        public DatosConsola ObtenerConsolaPrincipalDeEmpresa(string nombreEmpresa, int? ano = null)
        {
            List<DatosConsola> activas = ObtenerConsolasActivasPorEmpresa(nombreEmpresa, ano);
            if (activas.Count == 0)
            {
                return null;
            }

            DatosConsola masReciente = activas[0];
            for (int i = 1; i < activas.Count; i++)
            {
                if (activas[i].anoLanzamiento >= masReciente.anoLanzamiento)
                {
                    masReciente = activas[i];
                }
            }

            return masReciente;
        }

        public bool TieneConsolaActivaLaEmpresa(string nombreEmpresa, int? ano = null)
        {
            return ObtenerConsolasActivasPorEmpresa(nombreEmpresa, ano).Count > 0;
        }

        // =====================================================================
        // UTILIDADES DE PRUEBA EN EL INSPECTOR
        // =====================================================================

        [ContextMenu("Simular Año 2000 (Inicio)")]
        private void SimularAno2000() => SincronizarEstadoInicial(2000);

        [ContextMenu("Simular Año 2002 (Retiro Segaia Dream y Ninvento 64)")]
        private void SimularAno2002() => ActualizarMercadoParaAno(2002, true);

        [ContextMenu("Simular Año 2006 (Lanzamiento PlayMax 3 y Wii / Retiro Microbox Clásica)")]
        private void SimularAno2006() => ActualizarMercadoParaAno(2006, true);

        [ContextMenu("Simular Año 2010 (Entrada Vortex Systems - Vortex One)")]
        private void SimularAno2010() => ActualizarMercadoParaAno(2010, true);

        [ContextMenu("Simular Año 2018 (Lanzamiento Vortex X)")]
        private void SimularAno2018() => ActualizarMercadoParaAno(2018, true);

        [ContextMenu("Simular Año 2020 (PlayMax 5 y Microbox Series)")]
        private void SimularAno2020() => ActualizarMercadoParaAno(2020, true);
    }
}
