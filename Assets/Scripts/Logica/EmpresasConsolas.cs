using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoEmpresaConsola
    {
        Primordial = 0,
        Aleatoria = 1
    }

    /// <summary>
    /// Fecha de calendario exacta (DD/MM/AAAA) serializable para lanzamientos y salidas del mercado.
    /// Si ano <= 0, representa "Sin fecha / Activa indefinidamente".
    /// </summary>
    [Serializable]
    public struct FechaCalendario : IComparable<FechaCalendario>, IEquatable<FechaCalendario>
    {
        public int dia;
        public int mes;
        public int ano;

        public bool EsValida => ano > 0 && mes >= 1 && mes <= 12 && dia >= 1 && dia <= 31;

        public static FechaCalendario SinFecha => new FechaCalendario(0, 0, 0);

        public FechaCalendario(int dia, int mes, int ano)
        {
            this.dia = dia;
            this.mes = mes;
            this.ano = ano;
        }

        public int CompareTo(FechaCalendario other)
        {
            if (ano != other.ano) return ano.CompareTo(other.ano);
            if (mes != other.mes) return mes.CompareTo(other.mes);
            return dia.CompareTo(other.dia);
        }

        public bool Equals(FechaCalendario other)
        {
            return dia == other.dia && mes == other.mes && ano == other.ano;
        }

        public override bool Equals(object obj) => obj is FechaCalendario other && Equals(other);

        public override int GetHashCode() => (ano * 10000) + (mes * 100) + dia;

        public static bool operator <(FechaCalendario a, FechaCalendario b) => a.CompareTo(b) < 0;
        public static bool operator >(FechaCalendario a, FechaCalendario b) => a.CompareTo(b) > 0;
        public static bool operator <=(FechaCalendario a, FechaCalendario b) => a.CompareTo(b) <= 0;
        public static bool operator >=(FechaCalendario a, FechaCalendario b) => a.CompareTo(b) >= 0;
        public static bool operator ==(FechaCalendario a, FechaCalendario b) => a.Equals(b);
        public static bool operator !=(FechaCalendario a, FechaCalendario b) => !a.Equals(b);

        public string FormatearDDMMYYYY()
        {
            if (!EsValida) return "Activa";
            return $"{dia:00}/{mes:00}/{ano:0000}";
        }

        public override string ToString() => FormatearDDMMYYYY();
    }

    [Serializable]
    public class DefinicionEmpresaConsola
    {
        public string idEmpresa;
        public string nombreEmpresa;
        public TipoEmpresaConsola tipoEmpresa = TipoEmpresaConsola.Primordial;
        public string nichoPersonalidad;
        public int umbralMinimoNota = 75;
        public float umbralMinimoHype = 55f;
        public long fansMinimosEstudio = 25_000L;
        public List<string> generosPreferidos = new List<string>();
        public List<string> tematicasPreferidas = new List<string>();
        public bool exigeGraficosAltosO60FPS = false;
        public bool activaEnPartidaActual = false;

        public bool CoincideCon(string nombreOId)
        {
            if (string.IsNullOrWhiteSpace(nombreOId)) return false;
            string norm = EmpresasConsolas.NormalizarClave(nombreOId);
            return EmpresasConsolas.NormalizarClave(idEmpresa) == norm ||
                   EmpresasConsolas.NormalizarClave(nombreEmpresa) == norm;
        }

        public DefinicionEmpresaConsola()
        {
        }

        public DefinicionEmpresaConsola(
            string idEmpresa,
            string nombreEmpresa,
            TipoEmpresaConsola tipoEmpresa,
            string nichoPersonalidad,
            int umbralMinimoNota,
            float umbralMinimoHype,
            IEnumerable<string> generosPreferidos,
            IEnumerable<string> tematicasPreferidas,
            bool exigeGraficosAltosO60FPS = false,
            long fansMinimosEstudio = 25_000L)
        {
            this.idEmpresa = idEmpresa;
            this.nombreEmpresa = nombreEmpresa;
            this.tipoEmpresa = tipoEmpresa;
            this.nichoPersonalidad = nichoPersonalidad;
            this.umbralMinimoNota = umbralMinimoNota;
            this.umbralMinimoHype = umbralMinimoHype;
            this.fansMinimosEstudio = Math.Max(0L, fansMinimosEstudio);
            this.generosPreferidos = generosPreferidos != null ? new List<string>(generosPreferidos) : new List<string>();
            this.tematicasPreferidas = tematicasPreferidas != null ? new List<string>(tematicasPreferidas) : new List<string>();
            this.exigeGraficosAltosO60FPS = exigeGraficosAltosO60FPS;
            this.activaEnPartidaActual = tipoEmpresa == TipoEmpresaConsola.Primordial;
        }
    }

    /// <summary>
    /// Gestiona las compañías fabricantes de consolas de cada partida:
    /// - 4 Empresas Primordiales (siempre presentes en cualquier partida nueva):
    ///   Sonymax, Microbox, Ninvento y Segaia.
    /// - 12 Empresas Aleatorias (rotan aleatoriamente entre partidas nuevas para que cada partida sea diferente):
    ///   VortexSystems, KronoPlay, Nebula Interactive, AetherTech, Hyperion Corp, Kitsune Works,
    ///   Onyx Dynamics, Solaris Ent., Valhalla Systems, TitanGrid, PulseBox y Zenith Interactive.
    /// </summary>
    public class EmpresasConsolas : MonoBehaviour
    {
        [Header("Configuración de Rotación entre Partidas")]
        [Tooltip("Cuántas empresas aleatorias acompañan a las 4 primordiales en cada partida nueva.")]
        [SerializeField, Range(1, 12)] private int cantidadEmpresasAleatoriasPorPartida = 3;

        [Header("Estado de la Partida Actual")]
        [SerializeField] private List<DefinicionEmpresaConsola> catalogoMaestro = new List<DefinicionEmpresaConsola>();
        [SerializeField] private List<string> idsEmpresasActivasEnPartida = new List<string>();

        private readonly List<string> _ultimoLoteAleatorio = new List<string>();

        public int CantidadEmpresasAleatoriasPorPartida
        {
            get => cantidadEmpresasAleatoriasPorPartida;
            set => cantidadEmpresasAleatoriasPorPartida = Mathf.Clamp(value, 1, 12);
        }

        public IReadOnlyList<DefinicionEmpresaConsola> CatalogoMaestro
        {
            get
            {
                AsegurarCatalogoYPartidaInicializados();
                return catalogoMaestro;
            }
        }

        public IReadOnlyList<string> IdsEmpresasActivasEnPartida
        {
            get
            {
                AsegurarCatalogoYPartidaInicializados();
                return idsEmpresasActivasEnPartida;
            }
        }

        public event Action OnEmpresasPartidaActualizadas;

        private void Awake()
        {
            AsegurarCatalogoYPartidaInicializados();
        }

        public void AsegurarCatalogoYPartidaInicializados()
        {
            if (catalogoMaestro == null || catalogoMaestro.Count < 16)
            {
                catalogoMaestro = CrearCatalogoMaestroEmpresas();
            }
            else
            {
                // Sincronizar fansMinimosEstudio por si la escena serializó el catálogo previo
                List<DefinicionEmpresaConsola> referencia = CrearCatalogoMaestroEmpresas();
                for (int i = 0; i < catalogoMaestro.Count; i++)
                {
                    DefinicionEmpresaConsola emp = catalogoMaestro[i];
                    if (emp == null) continue;
                    for (int j = 0; j < referencia.Count; j++)
                    {
                        if (referencia[j].CoincideCon(emp.idEmpresa))
                        {
                            emp.fansMinimosEstudio = referencia[j].fansMinimosEstudio;
                            break;
                        }
                    }
                }
            }

            if (idsEmpresasActivasEnPartida == null || idsEmpresasActivasEnPartida.Count == 0)
            {
                GenerarEmpresasParaNuevaPartida();
            }
            else
            {
                SincronizarFlagsActivas();
            }
        }

        /// <summary>
        /// Crea el catálogo maestro de las 4 empresas primordiales y las 12 empresas aleatorias.
        /// </summary>
        public static List<DefinicionEmpresaConsola> CrearCatalogoMaestroEmpresas()
        {
            return new List<DefinicionEmpresaConsola>
            {
                // =============================================================
                // 4 EMPRESAS PRIMORDIALES (siempre presentes)
                // Fans mínimos: Segaia/Microbox = 10K | Sonymax = 50K | Ninvento = 100K
                // =============================================================
                new DefinicionEmpresaConsola(
                    "sonymax", "Sonymax", TipoEmpresaConsola.Primordial,
                    "Gigante global enfocado en grandes producciones y narrativa.",
                    85, 65f,
                    new[] { "aventura", "rpg", "soulslike", "accion" },
                    new[] { "fantasia_oscura", "postapocaliptico", "misterio" },
                    exigeGraficosAltosO60FPS: false,
                    fansMinimosEstudio: 50_000L),

                new DefinicionEmpresaConsola(
                    "microbox", "Microbox", TipoEmpresaConsola.Primordial,
                    "Potencia multimedia, shooters y multijugador en línea.",
                    75, 55f,
                    new[] { "fps", "accion", "carreras" },
                    new[] { "scifi", "guerra", "cyberpunk" },
                    exigeGraficosAltosO60FPS: false,
                    fansMinimosEstudio: 10_000L),

                new DefinicionEmpresaConsola(
                    "ninvento", "Ninvento", TipoEmpresaConsola.Primordial,
                    "Innovación en jugabilidad, calidad impecable y público familiar.",
                    90, 75f,
                    new[] { "plataformas", "aventura", "rpg" },
                    new[] { "fantasia", "familiar", "medieval" },
                    exigeGraficosAltosO60FPS: false,
                    fansMinimosEstudio: 100_000L),

                new DefinicionEmpresaConsola(
                    "segaia", "Segaia", TipoEmpresaConsola.Primordial,
                    "Pionera arcade audaz que abandona el hardware en febrero de 2002.",
                    70, 50f,
                    new[] { "accion", "carreras", "plataformas" },
                    new[] { "scifi", "urbano", "aventura" },
                    exigeGraficosAltosO60FPS: false,
                    fansMinimosEstudio: 10_000L),

                // =============================================================
                // 12 EMPRESAS ALEATORIAS (rotan entre partidas nuevas)
                // =============================================================
                new DefinicionEmpresaConsola(
                    "vortex_systems", "VortexSystems", TipoEmpresaConsola.Aleatoria,
                    "Enfoque técnico y potencia extrema (exige gráficos altos o 60+ FPS).",
                    78, 60f,
                    new[] { "carreras", "accion", "fps" },
                    new[] { "scifi", "cyberpunk" },
                    exigeGraficosAltosO60FPS: true),

                new DefinicionEmpresaConsola(
                    "kronoplay", "KronoPlay", TipoEmpresaConsola.Aleatoria,
                    "Híbrida y amigable con estudios indies.",
                    72, 50f,
                    new[] { "plataformas", "aventura", "rpg" },
                    new[] { "fantasia", "aventura", "familiar" }),

                new DefinicionEmpresaConsola(
                    "nebula_interactive", "Nebula Interactive", TipoEmpresaConsola.Aleatoria,
                    "Enfoque online y juegos como servicio (Live Service).",
                    74, 55f,
                    new[] { "fps", "battle_royale", "accion" },
                    new[] { "scifi", "cyberpunk", "urbano" }),

                new DefinicionEmpresaConsola(
                    "aethertech", "AetherTech", TipoEmpresaConsola.Aleatoria,
                    "Competidor temprano que entra tras la salida de Segaia.",
                    74, 52f,
                    new[] { "accion", "carreras", "aventura" },
                    new[] { "scifi", "urbano", "misterio" }),

                new DefinicionEmpresaConsola(
                    "hyperion_corp", "Hyperion Corp", TipoEmpresaConsola.Aleatoria,
                    "Consolas de gama alta orientadas a fidelidad técnica.",
                    82, 62f,
                    new[] { "accion", "fps", "carreras" },
                    new[] { "scifi", "guerra", "cyberpunk" },
                    exigeGraficosAltosO60FPS: true),

                new DefinicionEmpresaConsola(
                    "kitsune_works", "Kitsune Works", TipoEmpresaConsola.Aleatoria,
                    "Japonesa; fuerte en JRPG, anime y portátiles.",
                    80, 58f,
                    new[] { "rpg", "aventura", "plataformas" },
                    new[] { "fantasia", "medieval", "misterio" }),

                new DefinicionEmpresaConsola(
                    "onyx_dynamics", "Onyx Dynamics", TipoEmpresaConsola.Aleatoria,
                    "Hardware de lujo; prioriza narrativa y gráficos.",
                    84, 64f,
                    new[] { "aventura", "rpg", "soulslike" },
                    new[] { "fantasia_oscura", "misterio", "postapocaliptico" },
                    exigeGraficosAltosO60FPS: true),

                new DefinicionEmpresaConsola(
                    "solaris_ent", "Solaris Ent.", TipoEmpresaConsola.Aleatoria,
                    "Familiar, sensores de movimiento y realidad virtual (VR).",
                    73, 52f,
                    new[] { "plataformas", "carreras", "aventura" },
                    new[] { "familiar", "fantasia", "scifi" }),

                new DefinicionEmpresaConsola(
                    "valhalla_systems", "Valhalla Systems", TipoEmpresaConsola.Aleatoria,
                    "Europea; enfocada en RPG, estrategia y mundo abierto.",
                    82, 60f,
                    new[] { "rpg", "estrategia", "aventura" },
                    new[] { "medieval", "fantasia_oscura", "guerra" }),

                new DefinicionEmpresaConsola(
                    "titangrid", "TitanGrid", TipoEmpresaConsola.Aleatoria,
                    "Competitivo, esports y altos FPS.",
                    78, 58f,
                    new[] { "fps", "battle_royale", "carreras" },
                    new[] { "cyberpunk", "guerra", "urbano" },
                    exigeGraficosAltosO60FPS: true),

                new DefinicionEmpresaConsola(
                    "pulsebox", "PulseBox", TipoEmpresaConsola.Aleatoria,
                    "Microconsolas y juego en la nube; quiebra en enero de 2023.",
                    68, 48f,
                    new[] { "plataformas", "accion", "carreras" },
                    new[] { "urbano", "scifi", "familiar" }),

                new DefinicionEmpresaConsola(
                    "zenith_interactive", "Zenith Interactive", TipoEmpresaConsola.Aleatoria,
                    "Gigante tech tardío con presupuestos AAA enormes.",
                    86, 70f,
                    new[] { "accion", "rpg", "fps" },
                    new[] { "scifi", "cyberpunk", "postapocaliptico" },
                    exigeGraficosAltosO60FPS: true)
            };
        }

        /// <summary>
        /// Selecciona las 4 empresas primordiales + un subconjunto aleatorio rotativo de las 12 inventadas
        /// para que cada nueva partida tenga un mercado de consolas distinto.
        /// </summary>
        public void GenerarEmpresasParaNuevaPartida(int? semillaOpcional = null)
        {
            if (catalogoMaestro == null || catalogoMaestro.Count < 16)
            {
                catalogoMaestro = CrearCatalogoMaestroEmpresas();
            }

            idsEmpresasActivasEnPartida = new List<string>();
            List<DefinicionEmpresaConsola> poolAleatorias = new List<DefinicionEmpresaConsola>();

            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                DefinicionEmpresaConsola emp = catalogoMaestro[i];
                if (emp == null) continue;
                if (emp.tipoEmpresa == TipoEmpresaConsola.Primordial)
                {
                    idsEmpresasActivasEnPartida.Add(emp.idEmpresa);
                }
                else
                {
                    poolAleatorias.Add(emp);
                }
            }

            System.Random rng = semillaOpcional.HasValue
                ? new System.Random(semillaOpcional.Value)
                : new System.Random(unchecked(Environment.TickCount ^ Guid.NewGuid().GetHashCode()));

            // Evitar repetir el lote anterior si es posible para maximizar variedad entre partidas
            List<DefinicionEmpresaConsola> preferidas = new List<DefinicionEmpresaConsola>();
            List<DefinicionEmpresaConsola> repetidas = new List<DefinicionEmpresaConsola>();
            for (int i = 0; i < poolAleatorias.Count; i++)
            {
                if (_ultimoLoteAleatorio.Contains(poolAleatorias[i].idEmpresa))
                {
                    repetidas.Add(poolAleatorias[i]);
                }
                else
                {
                    preferidas.Add(poolAleatorias[i]);
                }
            }

            MezclarLista(preferidas, rng);
            MezclarLista(repetidas, rng);

            int cantidad = Mathf.Clamp(cantidadEmpresasAleatoriasPorPartida, 1, poolAleatorias.Count);
            _ultimoLoteAleatorio.Clear();

            for (int i = 0; i < preferidas.Count && _ultimoLoteAleatorio.Count < cantidad; i++)
            {
                idsEmpresasActivasEnPartida.Add(preferidas[i].idEmpresa);
                _ultimoLoteAleatorio.Add(preferidas[i].idEmpresa);
            }
            for (int i = 0; i < repetidas.Count && _ultimoLoteAleatorio.Count < cantidad; i++)
            {
                idsEmpresasActivasEnPartida.Add(repetidas[i].idEmpresa);
                _ultimoLoteAleatorio.Add(repetidas[i].idEmpresa);
            }

            SincronizarFlagsActivas();
            Debug.Log($"[EmpresasConsolas] Empresas de partida generadas ({idsEmpresasActivasEnPartida.Count}): {string.Join(", ", ObtenerNombresEmpresasActivas())}");
            OnEmpresasPartidaActualizadas?.Invoke();
        }

        /// <summary>
        /// Restaura la lista exacta de empresas activas de una partida guardada (siempre asegurando las 4 primordiales).
        /// </summary>
        public void RestaurarEmpresasDePartida(IEnumerable<string> idsGuardados)
        {
            if (catalogoMaestro == null || catalogoMaestro.Count < 16)
            {
                catalogoMaestro = CrearCatalogoMaestroEmpresas();
            }

            HashSet<string> conjunto = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Siempre incluir las 4 primordiales
            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                if (catalogoMaestro[i].tipoEmpresa == TipoEmpresaConsola.Primordial)
                {
                    conjunto.Add(catalogoMaestro[i].idEmpresa);
                }
            }

            bool tieneAleatoriaGuardada = false;
            if (idsGuardados != null)
            {
                foreach (string id in idsGuardados)
                {
                    DefinicionEmpresaConsola def = ObtenerDefinicionEmpresa(id);
                    if (def != null)
                    {
                        conjunto.Add(def.idEmpresa);
                        if (def.tipoEmpresa == TipoEmpresaConsola.Aleatoria) tieneAleatoriaGuardada = true;
                    }
                }
            }

            if (!tieneAleatoriaGuardada)
            {
                GenerarEmpresasParaNuevaPartida();
                return;
            }

            idsEmpresasActivasEnPartida = new List<string>(conjunto);
            SincronizarFlagsActivas();
            OnEmpresasPartidaActualizadas?.Invoke();
        }

        private void SincronizarFlagsActivas()
        {
            HashSet<string> activas = new HashSet<string>(idsEmpresasActivasEnPartida, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                DefinicionEmpresaConsola emp = catalogoMaestro[i];
                if (emp == null) continue;
                bool esPrimordial = emp.tipoEmpresa == TipoEmpresaConsola.Primordial;
                emp.activaEnPartidaActual = esPrimordial || activas.Contains(emp.idEmpresa);
                if (esPrimordial && !activas.Contains(emp.idEmpresa))
                {
                    idsEmpresasActivasEnPartida.Add(emp.idEmpresa);
                    activas.Add(emp.idEmpresa);
                }
            }
        }

        public bool EstaEmpresaEnPartida(string nombreOIdEmpresa)
        {
            AsegurarCatalogoYPartidaInicializados();
            DefinicionEmpresaConsola def = ObtenerDefinicionEmpresa(nombreOIdEmpresa);
            return def != null && def.activaEnPartidaActual;
        }

        public DefinicionEmpresaConsola ObtenerDefinicionEmpresa(string nombreOIdEmpresa)
        {
            if (catalogoMaestro == null || catalogoMaestro.Count < 16)
            {
                catalogoMaestro = CrearCatalogoMaestroEmpresas();
            }
            if (string.IsNullOrWhiteSpace(nombreOIdEmpresa)) return null;

            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                DefinicionEmpresaConsola emp = catalogoMaestro[i];
                if (emp != null && emp.CoincideCon(nombreOIdEmpresa))
                {
                    return emp;
                }
            }
            return null;
        }

        public List<DefinicionEmpresaConsola> ObtenerEmpresasActivasEnPartida()
        {
            AsegurarCatalogoYPartidaInicializados();
            List<DefinicionEmpresaConsola> res = new List<DefinicionEmpresaConsola>();
            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                if (catalogoMaestro[i] != null && catalogoMaestro[i].activaEnPartidaActual)
                {
                    res.Add(catalogoMaestro[i]);
                }
            }
            return res;
        }

        public List<DefinicionEmpresaConsola> ObtenerEmpresasPrimordiales()
        {
            AsegurarCatalogoYPartidaInicializados();
            List<DefinicionEmpresaConsola> res = new List<DefinicionEmpresaConsola>();
            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                if (catalogoMaestro[i] != null && catalogoMaestro[i].tipoEmpresa == TipoEmpresaConsola.Primordial)
                {
                    res.Add(catalogoMaestro[i]);
                }
            }
            return res;
        }

        public List<DefinicionEmpresaConsola> ObtenerEmpresasAleatoriasSeleccionadas()
        {
            AsegurarCatalogoYPartidaInicializados();
            List<DefinicionEmpresaConsola> res = new List<DefinicionEmpresaConsola>();
            for (int i = 0; i < catalogoMaestro.Count; i++)
            {
                if (catalogoMaestro[i] != null &&
                    catalogoMaestro[i].tipoEmpresa == TipoEmpresaConsola.Aleatoria &&
                    catalogoMaestro[i].activaEnPartidaActual)
                {
                    res.Add(catalogoMaestro[i]);
                }
            }
            return res;
        }

        public List<string> ObtenerNombresEmpresasActivas()
        {
            List<DefinicionEmpresaConsola> activas = ObtenerEmpresasActivasEnPartida();
            List<string> nombres = new List<string>(activas.Count);
            for (int i = 0; i < activas.Count; i++) nombres.Add(activas[i].nombreEmpresa);
            return nombres;
        }

        public static string NormalizarClave(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";
            return texto.Trim().ToLowerInvariant().Replace(" ", "").Replace("_", "").Replace(".", "");
        }

        private static void MezclarLista<T>(List<T> lista, System.Random rng)
        {
            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                T tmp = lista[i];
                lista[i] = lista[j];
                lista[j] = tmp;
            }
        }
    }
}
