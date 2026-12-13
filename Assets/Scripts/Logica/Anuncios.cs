using System;
using System.Collections.Generic;
using System.Globalization;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    // =========================================================================
    // MODELOS POO Y PERSISTENCIA DEL SISTEMA DE ANUNCIOS
    // =========================================================================

    public enum TipoAnuncioSistema
    {
        DesarrolloJuego = 0,
        PreReservasJuego = 1,
        LanzamientoJuego = 2,
        PreLanzamientoConsola = 3,
        LanzamientoConsola = 4,
        NuevaEmpresaJugador = 5
    }

    /// <summary>
    /// Registro inmutable de un anuncio emitido durante la partida (industria o estudio del jugador).
    /// Listo para ser consumido por cualquier panel de noticias, ticker o feed de notificaciones.
    /// </summary>
    [Serializable]
    public class RegistroAnuncio
    {
        public string idAnuncio = "";
        public TipoAnuncioSistema tipo;
        public string categoriaTexto = "";
        public string titular = "";
        public string mensaje = "";
        public string nombreEmpresa = "";
        public string nombreObjetivo = "";
        public FechaCalendario fecha;
        public long cantidadPreReservas = 0L;
    }

    /// <summary>
    /// Contenedor serializable por JsonUtility para persistir los IDs ya disparados (control anti-spam)
    /// y el historial reciente de anuncios en SaveSlotData.datosAnunciosJson.
    /// </summary>
    [Serializable]
    public class DatosPersistenciaAnuncios
    {
        public List<string> idsAnunciosDisparados = new List<string>();
        public List<RegistroAnuncio> historialAnuncios = new List<RegistroAnuncio>();
    }

    /// <summary>
    /// Generador modular de textos y plantillas aleatorias para cada categoría de anuncio.
    /// Reemplaza los placeholders con datos reales sin duplicar los catálogos de juegos ni consolas.
    /// </summary>
    public static class GeneradorTextosAnuncios
    {
        private static readonly string[] PlantillasDesarrolloJuego =
        {
            "[Empresa] ha empezado el desarrollo del juego [NombreJuego]. Los desarrolladores dicen que estará listo para [FechaLanzamiento].",
            "Un nuevo videojuego está en desarrollo: [NombreJuego] es un ambicioso proyecto por parte de [Empresa].",
            "[NombreJuego] está en desarrollo; [Empresa] estima que su salida será en [FechaLanzamiento]. Los desarrolladores trabajan duro en el videojuego.",
            "[Empresa] acaba de confirmar oficialmente [NombreJuego]. El estudio apunta a lanzarlo el [FechaLanzamiento].",
            "Se confirmó oficialmente: [Empresa] trabaja a toda máquina en [NombreJuego], con estreno previsto para el [FechaLanzamiento].",
            "La comunidad celebra el anuncio de [NombreJuego]; [Empresa] promete grandes avances antes de su llegada el [FechaLanzamiento]."
        };

        private static readonly string[] PlantillasPreReservasJuego =
        {
            "[NombreJuego] ha alcanzado las [CantidadPreReservas] reservas y amenaza a los competidores.",
            "[CantidadPreReservas] son las reservas que ha alcanzado [NombreJuego].",
            "[Empresa] está feliz con la cantidad de [CantidadPreReservas] reservas que ha alcanzado su próximo título, [NombreJuego].",
            "[Empresa] celebra las [CantidadPreReservas] reservas que ha logrado su juego [NombreJuego].",
            "A menos de un mes de su estreno, [NombreJuego] ya suma [CantidadPreReservas] reservas en todo el mercado.",
            "El entusiasmo está por las nubes: [NombreJuego] de [Empresa] alcanza las [CantidadPreReservas] pre-reservas antes de su salida.",
            "Las tiendas reportan cifras sobresalientes para [NombreJuego], que acumula [CantidadPreReservas] reservas rumbo a su lanzamiento."
        };

        private static readonly string[] PlantillasLanzamientoJuego =
        {
            "La espera ha terminado. [NombreJuego] por fin ha salido y los jugadores ya lo aclaman.",
            "[NombreJuego] ha salido y está siendo una verdadera obra maestra. [Empresa] no falló en apostar por este juego.",
            "[NombreJuego] ya está disponible en [Plataformas]. [Empresa] celebra un estreno lleno de entusiasmo entre los jugadores.",
            "Hoy llega oficialmente [NombreJuego] de la mano de [Empresa], captando la atención de toda la industria.",
            "¡Día de lanzamiento! [NombreJuego] aterriza en el mercado y [Empresa] busca conquistar las listas de ventas.",
            "Tras meses de expectativa, [Empresa] estrena [NombreJuego] y la comunidad ya disfruta de sus primeras horas."
        };

        private static readonly string[] PlantillasPreLanzamientoConsola =
        {
            "[Empresa] afirmó que llevan tiempo desarrollando una nueva consola y estiman que su lanzamiento será el [FechaLanzamientoConsola].",
            "[Empresa] ha mostrado avances de su próxima consola. Los fans están atentos a cualquier anuncio.",
            "[Empresa] ha anunciado su próxima consola y se llamará [NombreConsola]. Los fans esperan con ansias esta nueva consola.",
            "Se acerca una nueva generación: [Empresa] prepara el desembarco de [NombreConsola] para el [FechaLanzamientoConsola].",
            "Los analistas debaten sobre [NombreConsola]: [Empresa] promete dar un salto técnico el próximo [FechaLanzamientoConsola].",
            "[Empresa] intensifica la promoción de [NombreConsola] a menos de un año de su lanzamiento previsto para el [FechaLanzamientoConsola]."
        };

        private static readonly string[] PlantillasLanzamientoConsola =
        {
            "[Empresa] ha lanzado su próxima generación de consolas: [NombreConsola].",
            "[NombreConsola] ¿será una gran apuesta para la generación actual o un rotundo fracaso?",
            "La espera de la nueva consola de [Empresa] ha terminado. [NombreConsola] ya está entre nosotros y esperamos que sea un éxito rotundo.",
            "Largas filas en tiendas hoy: [Empresa] estrena oficialmente [NombreConsola] en el mercado mundial.",
            "Comienza una nueva era para [Empresa] con el lanzamiento de [NombreConsola]. Los estudios ya preparan sus próximos títulos.",
            "[NombreConsola] debuta hoy de la mano de [Empresa], agitando la competencia por el dominio del hardware."
        };

        private static readonly string[] PlantillasNuevaEmpresaJugador =
        {
            "Una nueva desarrolladora ha surgido para alcanzar el podio de los videojuegos. [NombreEmpresaJugador], dirigida por el CEO [NombreCEO], promete juegos divertidos y entretenidos.",
            "[NombreEmpresaJugador], a manos de [NombreCEO], busca alcanzar la cima de los videojuegos apostando por exclusividades y juegos revolucionarios.",
            "Nace [NombreEmpresaJugador] bajo el liderazgo de [NombreCEO]: un nuevo estudio independiente listo para hacerse un nombre en la industria.",
            "La prensa especializada pone el ojo en [NombreEmpresaJugador]; su CEO [NombreCEO] asegura que vienen grandes proyectos en camino.",
            "Arranca una nueva historia en la industria: [NombreCEO] inaugura [NombreEmpresaJugador] con la ambición de crear clásicos inolvidables."
        };

        public static string FormatearCantidadReservas(long cantidad)
        {
            return Math.Max(0L, cantidad).ToString("N0", CultureInfo.InvariantCulture);
        }

        public static string GenerarDesarrolloJuego(DatosJuegoEmpresa juego, System.Random rng = null)
        {
            if (juego == null) return "";
            string plantilla = SeleccionarAleatoria(PlantillasDesarrolloJuego, rng);
            return plantilla
                .Replace("[Empresa]", juego.NombreEmpresa)
                .Replace("[NombreJuego]", juego.nombre)
                .Replace("[FechaLanzamiento]", juego.fechaSalida.FormatearDDMMYYYY());
        }

        public static string GenerarPreReservasJuego(DatosJuegoEmpresa juego, System.Random rng = null)
        {
            if (juego == null) return "";
            string plantilla = SeleccionarAleatoria(PlantillasPreReservasJuego, rng);
            return plantilla
                .Replace("[Empresa]", juego.NombreEmpresa)
                .Replace("[NombreJuego]", juego.nombre)
                .Replace("[CantidadPreReservas]", FormatearCantidadReservas(juego.picoReservas));
        }

        public static string GenerarLanzamientoJuego(DatosJuegoEmpresa juego, System.Random rng = null)
        {
            if (juego == null) return "";
            string plantilla = SeleccionarAleatoria(PlantillasLanzamientoJuego, rng);
            string plats = string.IsNullOrWhiteSpace(juego.plataformas) ? "Multiplataforma" : juego.plataformas;
            return plantilla
                .Replace("[Empresa]", juego.NombreEmpresa)
                .Replace("[NombreJuego]", juego.nombre)
                .Replace("[Plataformas]", plats);
        }

        public static string GenerarPreLanzamientoConsola(DatosConsola consola, System.Random rng = null)
        {
            if (consola == null) return "";
            string plantilla = SeleccionarAleatoria(PlantillasPreLanzamientoConsola, rng);
            string empresa = !string.IsNullOrWhiteSpace(consola.nombreEmpresa)
                ? consola.nombreEmpresa
                : DatosConsola.ObtenerNombreEmpresaFabricante(consola.fabricante);
            return plantilla
                .Replace("[Empresa]", empresa)
                .Replace("[NombreConsola]", consola.nombreConsola)
                .Replace("[FechaLanzamientoConsola]", consola.fechaLanzamiento.FormatearDDMMYYYY());
        }

        public static string GenerarLanzamientoConsola(DatosConsola consola, System.Random rng = null)
        {
            if (consola == null) return "";
            string plantilla = SeleccionarAleatoria(PlantillasLanzamientoConsola, rng);
            string empresa = !string.IsNullOrWhiteSpace(consola.nombreEmpresa)
                ? consola.nombreEmpresa
                : DatosConsola.ObtenerNombreEmpresaFabricante(consola.fabricante);
            return plantilla
                .Replace("[Empresa]", empresa)
                .Replace("[NombreConsola]", consola.nombreConsola);
        }

        public static string GenerarNuevaEmpresaJugador(string nombreEmpresaJugador, string nombreCeo, System.Random rng = null)
        {
            string emp = string.IsNullOrWhiteSpace(nombreEmpresaJugador) ? "NovaByte Studios" : nombreEmpresaJugador.Trim();
            string ceo = string.IsNullOrWhiteSpace(nombreCeo) ? "Alex Mercer" : nombreCeo.Trim();
            string plantilla = SeleccionarAleatoria(PlantillasNuevaEmpresaJugador, rng);
            return plantilla
                .Replace("[NombreEmpresaJugador]", emp)
                .Replace("[NombreCEO]", ceo);
        }

        private static string SeleccionarAleatoria(string[] pool, System.Random rng)
        {
            if (pool == null || pool.Length == 0) return "";
            int idx = rng != null ? rng.Next(pool.Length) : UnityEngine.Random.Range(0, pool.Length);
            return pool[Mathf.Clamp(idx, 0, pool.Length - 1)];
        }
    }

    // =========================================================================
    // GESTOR CENTRAL DEL SISTEMA DE ANUNCIOS DE LA INDUSTRIA Y DEL ESTUDIO
    // =========================================================================

    /// <summary>
    /// Orquesta los anuncios de la industria (juegos de terceros y consolas) y del propio estudio del jugador:
    /// - Reutiliza directamente JuegosEmpresas.ObtenerCatalogoCompleto() (incluyendo picoReservas), ConsolasJuego y EmpresasConsolas
    ///   sin duplicar catálogos ni sobrescribir clases existentes.
    /// - Control anti-spam persistente mediante HashSet<string> de IDs únicos:
    ///   dev_{idJuego}, pre_{idJuego}, launch_{idJuego}, precon_{idConsola}, con_{idConsola}, inicio_estudio.
    /// - Se conecta automáticamente a TimeControlManager para evaluar anuncios día a día.
    /// </summary>
    public class Anuncios : MonoBehaviour
    {
        public const int MesesVentanaPreReservasJuego = 1;
        public const int MesesVentanaPreLanzamientoConsola = 12;
        public const string IdAnuncioInicioEstudio = "inicio_estudio";
        public const int MaximoHistorialPersistido = 250;

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private EmpresasConsolas empresasConsolas;

        private readonly HashSet<string> _idsAnunciosDisparados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<RegistroAnuncio> _historialAnuncios = new List<RegistroAnuncio>();
        private FechaCalendario _ultimaFechaProcesada;
        private bool _sincronizadoInicial;

        /// <summary>Se dispara cada vez que ocurre un nuevo anuncio único (para UI de noticias/notificaciones).</summary>
        public event Action<RegistroAnuncio> OnNuevoAnuncio;

        /// <summary>Puente unificado hacia cualquier consumidor de DatosAnuncioJuego (compartido con GotyJuego).</summary>
        public event Action<DatosAnuncioJuego> OnAnuncioGlobalEmitido;

        public IReadOnlyList<RegistroAnuncio> HistorialAnuncios => _historialAnuncios;
        public IReadOnlyCollection<string> IdsAnunciosDisparados => _idsAnunciosDisparados;
        public int CantidadAnunciosDisparados => _idsAnunciosDisparados.Count;

        // =====================================================================
        // GENERADORES DE CLAVES ANTI-SPAM (ESTÁNDAR ÚNICO)
        // =====================================================================

        public static string ClaveDesarrolloJuego(string idJuego) => $"dev_{idJuego}";
        public static string ClavePreReservasJuego(string idJuego) => $"pre_{idJuego}";
        public static string ClaveLanzamientoJuego(string idJuego) => $"launch_{idJuego}";
        public static string ClavePreLanzamientoConsola(string idConsola) => $"precon_{idConsola}";
        public static string ClaveLanzamientoConsola(string idConsola) => $"con_{idConsola}";

        public bool FueAnuncioDisparado(string idAnuncio)
        {
            return !string.IsNullOrWhiteSpace(idAnuncio) && _idsAnunciosDisparados.Contains(idAnuncio.Trim());
        }

        // =====================================================================
        // CICLO DE VIDA UNITY
        // =====================================================================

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
            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = GetComponent<EmpresasConsolas>() ?? FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            }
        }

        // =====================================================================
        // INICIO DE PARTIDA NUEVA, CARGA Y PERSISTENCIA ANTI-SPAM
        // =====================================================================

        /// <summary>
        /// Reinicia el control anti-spam para una partida nueva, pre-marca eventos históricos previos al 01/01/2000
        /// y dispara automáticamente el Anuncio de Nueva Empresa del jugador en el Día 1 (01/01/2000).
        /// </summary>
        public RegistroAnuncio IniciarNuevaPartida(string nombreEmpresaJugador, string nombreCeo, FechaCalendario? fechaInicialOpcional = null)
        {
            ResolverReferencias();
            _idsAnunciosDisparados.Clear();
            _historialAnuncios.Clear();

            FechaCalendario fechaInicio = fechaInicialOpcional.HasValue && fechaInicialOpcional.Value.EsValida
                ? fechaInicialOpcional.Value
                : new FechaCalendario(1, 1, 2000);

            PreMarcarEventosAnterioresA(fechaInicio);
            _ultimaFechaProcesada = fechaInicio;
            _sincronizadoInicial = true;

            // Disparar automáticamente el Anuncio de Nueva Empresa en el Día 1 de cada partida nueva
            return EmitirAnuncioNuevaEmpresa(nombreEmpresaJugador, nombreCeo, fechaInicio);
        }

        /// <summary>
        /// Restaura el estado anti-spam e historial al cargar una partida guardada.
        /// Si es un guardado antiguo sin datosAnunciosJson, sincroniza la fecha actual sin disparar spam retroactivo.
        /// </summary>
        public void CargarDesdePartida(string datosAnunciosJson, FechaCalendario fechaCargada)
        {
            ResolverReferencias();
            _idsAnunciosDisparados.Clear();
            _historialAnuncios.Clear();

            FechaCalendario fechaSegura = fechaCargada.EsValida ? fechaCargada : new FechaCalendario(1, 1, 2000);
            bool importoAlgo = false;

            if (!string.IsNullOrWhiteSpace(datosAnunciosJson))
            {
                try
                {
                    DatosPersistenciaAnuncios datos = JsonUtility.FromJson<DatosPersistenciaAnuncios>(datosAnunciosJson);
                    if (datos != null)
                    {
                        ImportarDatos(datos, fechaSegura);
                        importoAlgo = true;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[Anuncios] No se pudo restaurar datosAnunciosJson: {ex.Message}");
                }
            }

            if (!importoAlgo)
            {
                PreMarcarEventosAnterioresA(fechaSegura);
                _idsAnunciosDisparados.Add(IdAnuncioInicioEstudio);
                _ultimaFechaProcesada = fechaSegura;
                _sincronizadoInicial = true;
            }
        }

        public DatosPersistenciaAnuncios ExportarDatos()
        {
            List<string> ids = new List<string>(_idsAnunciosDisparados);
            ids.Sort(StringComparer.OrdinalIgnoreCase);

            List<RegistroAnuncio> hist;
            if (_historialAnuncios.Count > MaximoHistorialPersistido)
            {
                int inicio = _historialAnuncios.Count - MaximoHistorialPersistido;
                hist = _historialAnuncios.GetRange(inicio, MaximoHistorialPersistido);
            }
            else
            {
                hist = new List<RegistroAnuncio>(_historialAnuncios);
            }

            return new DatosPersistenciaAnuncios
            {
                idsAnunciosDisparados = ids,
                historialAnuncios = hist
            };
        }

        public void ImportarDatos(DatosPersistenciaAnuncios datos, FechaCalendario? fechaActualOpcional = null)
        {
            _idsAnunciosDisparados.Clear();
            _historialAnuncios.Clear();

            if (datos != null)
            {
                if (datos.idsAnunciosDisparados != null)
                {
                    for (int i = 0; i < datos.idsAnunciosDisparados.Count; i++)
                    {
                        string id = datos.idsAnunciosDisparados[i];
                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            _idsAnunciosDisparados.Add(id.Trim());
                        }
                    }
                }

                if (datos.historialAnuncios != null)
                {
                    for (int i = 0; i < datos.historialAnuncios.Count; i++)
                    {
                        RegistroAnuncio reg = datos.historialAnuncios[i];
                        if (reg != null)
                        {
                            _historialAnuncios.Add(reg);
                            if (!string.IsNullOrWhiteSpace(reg.idAnuncio))
                            {
                                _idsAnunciosDisparados.Add(reg.idAnuncio.Trim());
                            }
                        }
                    }
                }
            }

            // En una partida cargada el anuncio de inauguración del estudio no debe repetirse
            _idsAnunciosDisparados.Add(IdAnuncioInicioEstudio);

            if (fechaActualOpcional.HasValue && fechaActualOpcional.Value.EsValida)
            {
                PreMarcarEventosAnterioresA(fechaActualOpcional.Value);
                _ultimaFechaProcesada = fechaActualOpcional.Value;
                _sincronizadoInicial = true;
            }
        }

        /// <summary>
        /// Pre-marca en el HashSet todos los hitos que ocurrieron estrictamente antes de fechaReferencia
        /// (por ejemplo, juegos anunciados en 1998–1999 o consolas lanzadas en 1995–1999) para evitar spam retroactivo.
        /// </summary>
        private void PreMarcarEventosAnterioresA(FechaCalendario fechaReferencia)
        {
            FechaMercado refMercado = FechaMercado.DesdeFechaCalendario(fechaReferencia);

            IReadOnlyList<DatosJuegoEmpresa> juegos = JuegosEmpresas.ObtenerCatalogoCompleto();
            if (juegos != null)
            {
                for (int i = 0; i < juegos.Count; i++)
                {
                    DatosJuegoEmpresa j = juegos[i];
                    if (j == null) continue;

                    if (j.fechaAnuncio.EsValida && j.fechaAnuncio < refMercado)
                    {
                        _idsAnunciosDisparados.Add(ClaveDesarrolloJuego(j.id));
                    }
                    if (j.fechaSalida.EsValida && j.fechaSalida <= refMercado)
                    {
                        _idsAnunciosDisparados.Add(ClavePreReservasJuego(j.id));
                        if (j.fechaSalida < refMercado)
                        {
                            _idsAnunciosDisparados.Add(ClaveLanzamientoJuego(j.id));
                        }
                    }
                }
            }

            IReadOnlyList<DatosConsola> consolas = ObtenerCatalogoConsolas();
            if (consolas != null)
            {
                for (int i = 0; i < consolas.Count; i++)
                {
                    DatosConsola c = consolas[i];
                    if (c == null || !c.fechaLanzamiento.EsValida) continue;

                    if (c.fechaLanzamiento <= fechaReferencia)
                    {
                        _idsAnunciosDisparados.Add(ClavePreLanzamientoConsola(c.idConsola));
                        if (c.fechaLanzamiento < fechaReferencia)
                        {
                            _idsAnunciosDisparados.Add(ClaveLanzamientoConsola(c.idConsola));
                        }
                    }
                }
            }
        }

        // =====================================================================
        // EVALUACIÓN DIARIA DE ANUNCIOS (JUEGOS, CONSOLAS Y ESTUDIO)
        // =====================================================================

        private void HandleDateChanged(int day, int month, int year)
        {
            FechaCalendario fechaNueva = new FechaCalendario(day, month, year);
            if (!_sincronizadoInicial || fechaNueva < _ultimaFechaProcesada)
            {
                PreMarcarEventosAnterioresA(fechaNueva);
                _ultimaFechaProcesada = fechaNueva;
                _sincronizadoInicial = true;
                return;
            }

            if (fechaNueva == _ultimaFechaProcesada) return;

            bool gameplayActivo = studioHudController == null || studioHudController.gameObject.activeInHierarchy;
            if (!gameplayActivo)
            {
                _ultimaFechaProcesada = fechaNueva;
                return;
            }

            EvaluarAnunciosParaFecha(fechaNueva, _ultimaFechaProcesada);
            _ultimaFechaProcesada = fechaNueva;
        }

        /// <summary>
        /// Evalúa todas las categorías de anuncios contra la fecha actual (o el rango desde fechaAnterior
        /// si se avanzaron varios días de golpe) respetando el control anti-spam persistente.
        /// </summary>
        public List<RegistroAnuncio> EvaluarAnunciosParaFecha(
            FechaCalendario fechaActual,
            FechaCalendario? fechaAnteriorOpcional = null,
            System.Random rngOpcional = null)
        {
            ResolverReferencias();
            List<RegistroAnuncio> emitidos = new List<RegistroAnuncio>();
            if (!fechaActual.EsValida) return emitidos;

            FechaCalendario desde = fechaAnteriorOpcional.HasValue && fechaAnteriorOpcional.Value.EsValida
                ? fechaAnteriorOpcional.Value
                : fechaActual;

            // 1. Anuncio propio del estudio (Día 1: 01/01/2000 si aún no fue disparado)
            if (fechaActual.dia == 1 && fechaActual.mes == 1 && fechaActual.ano == 2000 &&
                !FueAnuncioDisparado(IdAnuncioInicioEstudio))
            {
                string emp = studioHudController != null ? studioHudController.CompanyName : "NovaByte Studios";
                string ceo = studioHudController != null ? studioHudController.OwnerName : "Alex Mercer";
                RegistroAnuncio regInicio = EmitirAnuncioNuevaEmpresa(emp, ceo, fechaActual, rngOpcional);
                if (regInicio != null) emitidos.Add(regInicio);
            }

            // 2. Anuncios de la Industria — Juegos (Desarrollo, Pre-Reservas <= 1 mes, Lanzamiento)
            EvaluarAnunciosJuegos(fechaActual, desde, emitidos, rngOpcional);

            // 3. Anuncios de la Industria — Consolas (Pre-Lanzamiento <= 12 meses, Lanzamiento)
            EvaluarAnunciosConsolas(fechaActual, desde, emitidos, rngOpcional);

            return emitidos;
        }

        /// <summary>
        /// Emite una sola vez el Anuncio de Nueva Empresa del jugador (ID: "inicio_estudio").
        /// </summary>
        public RegistroAnuncio EmitirAnuncioNuevaEmpresa(
            string nombreEmpresaJugador,
            string nombreCeo,
            FechaCalendario fecha,
            System.Random rngOpcional = null)
        {
            if (!_idsAnunciosDisparados.Add(IdAnuncioInicioEstudio))
            {
                return null;
            }

            string emp = string.IsNullOrWhiteSpace(nombreEmpresaJugador) ? "NovaByte Studios" : nombreEmpresaJugador.Trim();
            string mensaje = GeneradorTextosAnuncios.GenerarNuevaEmpresaJugador(emp, nombreCeo, rngOpcional);

            RegistroAnuncio reg = new RegistroAnuncio
            {
                idAnuncio = IdAnuncioInicioEstudio,
                tipo = TipoAnuncioSistema.NuevaEmpresaJugador,
                categoriaTexto = "NUEVA DESARROLLADORA",
                titular = $"Nace {emp}",
                mensaje = mensaje,
                nombreEmpresa = emp,
                nombreObjetivo = emp,
                fecha = fecha
            };

            RegistrarYNotificar(reg, TipoAnuncioEvento.AnuncioNuevoJuego);
            return reg;
        }

        /// <summary>
        /// Emite un anuncio personalizado único (con control anti-spam por idAnuncio),
        /// utilizado por subsistemas modulares como MotoresGraficos (creación y licenciamiento de motor propio).
        /// </summary>
        public RegistroAnuncio EmitirAnuncioPersonalizado(
            string idAnuncio,
            string categoriaTexto,
            string titular,
            string mensaje,
            string nombreEmpresa,
            string nombreObjetivo,
            FechaCalendario fecha)
        {
            if (string.IsNullOrWhiteSpace(idAnuncio) || !_idsAnunciosDisparados.Add(idAnuncio))
            {
                return null;
            }

            RegistroAnuncio reg = new RegistroAnuncio
            {
                idAnuncio = idAnuncio,
                tipo = TipoAnuncioSistema.DesarrolloJuego,
                categoriaTexto = string.IsNullOrWhiteSpace(categoriaTexto) ? "INDUSTRIA" : categoriaTexto,
                titular = string.IsNullOrWhiteSpace(titular) ? "Noticia de la Industria" : titular,
                mensaje = mensaje ?? "",
                nombreEmpresa = nombreEmpresa ?? "",
                nombreObjetivo = nombreObjetivo ?? "",
                fecha = fecha
            };

            RegistrarYNotificar(reg, TipoAnuncioEvento.AnuncioNuevoJuego);
            return reg;
        }

        private void EvaluarAnunciosJuegos(
            FechaCalendario fechaActual,
            FechaCalendario desde,
            List<RegistroAnuncio> emitidos,
            System.Random rng)
        {
            IReadOnlyList<DatosJuegoEmpresa> juegos = JuegosEmpresas.ObtenerCatalogoCompleto();
            if (juegos == null) return;

            FechaMercado actualM = FechaMercado.DesdeFechaCalendario(fechaActual);
            FechaMercado desdeM = FechaMercado.DesdeFechaCalendario(desde);

            for (int i = 0; i < juegos.Count; i++)
            {
                DatosJuegoEmpresa j = juegos[i];
                if (j == null || string.IsNullOrWhiteSpace(j.id)) continue;

                // 2.1 Anuncio de Desarrollo (al llegar a fechaAnuncio)
                if (j.fechaAnuncio.EsValida && CoincideEnFechaORango(j.fechaAnuncio, desdeM, actualM))
                {
                    string claveDev = ClaveDesarrolloJuego(j.id);
                    if (_idsAnunciosDisparados.Add(claveDev))
                    {
                        string msg = GeneradorTextosAnuncios.GenerarDesarrolloJuego(j, rng);
                        RegistroAnuncio reg = new RegistroAnuncio
                        {
                            idAnuncio = claveDev,
                            tipo = TipoAnuncioSistema.DesarrolloJuego,
                            categoriaTexto = "ANUNCIO DE DESARROLLO",
                            titular = $"{j.NombreEmpresa} anuncia {j.nombre}",
                            mensaje = msg,
                            nombreEmpresa = j.NombreEmpresa,
                            nombreObjetivo = j.nombre,
                            fecha = fechaActual
                        };
                        RegistrarYNotificar(reg, TipoAnuncioEvento.AnuncioNuevoJuego);
                        emitidos.Add(reg);
                    }
                }

                // 2.2 Anuncio de Pre-Reservas (comparador fechaSalida vs fechaActual: <= 1 mes antes del lanzamiento oficial)
                if (j.fechaSalida.EsValida && j.picoReservas > 0L &&
                    EstaDentroDeVentanaPreReservas(actualM, j.fechaSalida))
                {
                    string clavePre = ClavePreReservasJuego(j.id);
                    if (_idsAnunciosDisparados.Add(clavePre))
                    {
                        string msg = GeneradorTextosAnuncios.GenerarPreReservasJuego(j, rng);
                        RegistroAnuncio reg = new RegistroAnuncio
                        {
                            idAnuncio = clavePre,
                            tipo = TipoAnuncioSistema.PreReservasJuego,
                            categoriaTexto = "PRE-RESERVAS",
                            titular = $"Pre-reservas de {j.nombre}",
                            mensaje = msg,
                            nombreEmpresa = j.NombreEmpresa,
                            nombreObjetivo = j.nombre,
                            fecha = fechaActual,
                            cantidadPreReservas = j.picoReservas
                        };
                        RegistrarYNotificar(reg, TipoAnuncioEvento.HitoReservasJuego);
                        emitidos.Add(reg);
                    }
                }

                // 2.3 Anuncio de Lanzamiento de Juego (al llegar a fechaSalida)
                if (j.fechaSalida.EsValida && CoincideEnFechaORango(j.fechaSalida, desdeM, actualM))
                {
                    string claveLaunch = ClaveLanzamientoJuego(j.id);
                    if (_idsAnunciosDisparados.Add(claveLaunch))
                    {
                        string msg = GeneradorTextosAnuncios.GenerarLanzamientoJuego(j, rng);
                        RegistroAnuncio reg = new RegistroAnuncio
                        {
                            idAnuncio = claveLaunch,
                            tipo = TipoAnuncioSistema.LanzamientoJuego,
                            categoriaTexto = "LANZAMIENTO DE JUEGO",
                            titular = $"Estreno: {j.nombre}",
                            mensaje = msg,
                            nombreEmpresa = j.NombreEmpresa,
                            nombreObjetivo = j.nombre,
                            fecha = fechaActual
                        };
                        RegistrarYNotificar(reg, TipoAnuncioEvento.LanzamientoJuego);
                        emitidos.Add(reg);
                    }
                }
            }
        }

        private void EvaluarAnunciosConsolas(
            FechaCalendario fechaActual,
            FechaCalendario desde,
            List<RegistroAnuncio> emitidos,
            System.Random rng)
        {
            IReadOnlyList<DatosConsola> consolas = ObtenerCatalogoConsolas();
            if (consolas == null) return;

            for (int i = 0; i < consolas.Count; i++)
            {
                DatosConsola c = consolas[i];
                if (c == null || string.IsNullOrWhiteSpace(c.idConsola) || !c.fechaLanzamiento.EsValida) continue;
                if (!ConsolaPerteneceAEmpresaActiva(c)) continue;

                string empresa = !string.IsNullOrWhiteSpace(c.nombreEmpresa)
                    ? c.nombreEmpresa
                    : DatosConsola.ObtenerNombreEmpresaFabricante(c.fabricante);

                // 3.1 Anuncio Pre-Lanzamiento de Consola (comparador fechaSalida vs fechaActual: <= 12 meses antes de su estreno)
                if (c.EstaProximaALanzarseEnFecha(fechaActual, MesesVentanaPreLanzamientoConsola))
                {
                    string clavePreCon = ClavePreLanzamientoConsola(c.idConsola);
                    if (_idsAnunciosDisparados.Add(clavePreCon))
                    {
                        string msg = GeneradorTextosAnuncios.GenerarPreLanzamientoConsola(c, rng);
                        RegistroAnuncio reg = new RegistroAnuncio
                        {
                            idAnuncio = clavePreCon,
                            tipo = TipoAnuncioSistema.PreLanzamientoConsola,
                            categoriaTexto = "PRÓXIMA CONSOLA",
                            titular = $"{empresa} prepara {c.nombreConsola}",
                            mensaje = msg,
                            nombreEmpresa = empresa,
                            nombreObjetivo = c.nombreConsola,
                            fecha = fechaActual
                        };
                        RegistrarYNotificar(reg, TipoAnuncioEvento.AnuncioNuevoJuego);
                        emitidos.Add(reg);
                    }
                }

                // 3.2 Anuncio de Lanzamiento de Consola (en la fecha exacta de salida)
                if (CoincideEnFechaORango(c.fechaLanzamiento, desde, fechaActual))
                {
                    string claveCon = ClaveLanzamientoConsola(c.idConsola);
                    if (_idsAnunciosDisparados.Add(claveCon))
                    {
                        string msg = GeneradorTextosAnuncios.GenerarLanzamientoConsola(c, rng);
                        RegistroAnuncio reg = new RegistroAnuncio
                        {
                            idAnuncio = claveCon,
                            tipo = TipoAnuncioSistema.LanzamientoConsola,
                            categoriaTexto = "LANZAMIENTO DE CONSOLA",
                            titular = $"¡Llegó {c.nombreConsola}!",
                            mensaje = msg,
                            nombreEmpresa = empresa,
                            nombreObjetivo = c.nombreConsola,
                            fecha = fechaActual
                        };
                        RegistrarYNotificar(reg, TipoAnuncioEvento.LanzamientoJuego);
                        emitidos.Add(reg);
                    }
                }
            }
        }

        // =====================================================================
        // COMPARADORES DE FECHAS Y UTILIDADES
        // =====================================================================

        /// <summary>
        /// Comparador de pre-reservas: devuelve true si falta <= 1 mes para fechaSalida
        /// (y el juego todavía no se ha lanzado oficialmente).
        /// </summary>
        public static bool EstaDentroDeVentanaPreReservas(FechaMercado fechaActual, FechaMercado fechaSalida)
        {
            if (!fechaActual.EsValida || !fechaSalida.EsValida) return false;
            if (fechaActual >= fechaSalida) return false;

            FechaMercado inicioVentana = fechaSalida.ObtenerFechaUnMesAntes();
            return inicioVentana.EsValida && fechaActual >= inicioVentana;
        }

        private static bool CoincideEnFechaORango(FechaMercado fechaHito, FechaMercado desde, FechaMercado hasta)
        {
            return (desde == hasta)
                ? fechaHito == hasta
                : (fechaHito > desde && fechaHito <= hasta);
        }

        private static bool CoincideEnFechaORango(FechaCalendario fechaHito, FechaCalendario desde, FechaCalendario hasta)
        {
            return (desde == hasta)
                ? fechaHito == hasta
                : (fechaHito > desde && fechaHito <= hasta);
        }

        private IReadOnlyList<DatosConsola> ObtenerCatalogoConsolas()
        {
            if (consolasJuego != null)
            {
                return consolasJuego.CatalogoConsolas;
            }
            return ConsolasJuego.CrearCatalogoHistoricoPorDefecto();
        }

        private bool ConsolaPerteneceAEmpresaActiva(DatosConsola consola)
        {
            if (consola == null) return false;
            if (empresasConsolas == null) return consola.tipoEmpresa == TipoEmpresaConsola.Primordial;
            return empresasConsolas.EstaEmpresaEnPartida(consola.idEmpresa) ||
                   empresasConsolas.EstaEmpresaEnPartida(consola.nombreEmpresa);
        }

        private void RegistrarYNotificar(RegistroAnuncio registro, TipoAnuncioEvento tipoGlobal)
        {
            if (registro == null) return;

            _historialAnuncios.Add(registro);

            DatosAnuncioJuego anuncioGlobal = new DatosAnuncioJuego
            {
                tipo = tipoGlobal,
                titulo = registro.titular,
                subtitulo = registro.mensaje,
                fecha = registro.fecha,
                ano = registro.fecha.ano,
                requierePausaTiempo = false
            };

            Debug.Log($"[Anuncios] [{registro.fecha.FormatearDDMMYYYY()}] [{registro.categoriaTexto}] {registro.mensaje}");
            OnNuevoAnuncio?.Invoke(registro);
            OnAnuncioGlobalEmitido?.Invoke(anuncioGlobal);
        }
    }
}
