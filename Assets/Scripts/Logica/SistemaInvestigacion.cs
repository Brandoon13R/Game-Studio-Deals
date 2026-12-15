using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Especialidad elegida para el CEO al fundar la empresa en Nueva Partida.
    /// Otorga bonificaciones reales y permanentes en desarrollo, depuración QA, I+D o finanzas.
    /// </summary>
    public enum EspecialidadCEO
    {
        Ninguna = 0,
        Investigador = 1,
        Disenador = 2,
        Programador = 3,
        Tester = 4,
        Magnate = 5
    }

    public enum CategoriaInvestigacion
    {
        CapacidadesEstudio = 0,
        DoblajeYLocalizacion = 1,
        GenerosYTematicas = 2,
        TecnologiasProduccion = 3
    }

    public enum TipoObjetivoInvestigacion
    {
        CapacidadEstudio = 0,
        IdiomaDoblaje = 1,
        EstudioDoblaje = 2,
        Genero = 3,
        Tematica = 4,
        TecnologiaAudio = 5,
        ComposicionMusical = 6,
        SFXAudio = 7,
        TramoPistasOST = 8,
        TecnologiaGrafica = 9,
        ResolucionQA = 10,
        FPSQA = 11,
        SwitchTecnicoQA = 12,
        EstructuraMapaMundo = 13,
        SwitchMundo = 14
    }

    [Serializable]
    public class ProyectoInvestigacionCatalogo
    {
        public string idProyecto;
        public string titulo;
        public string subtitulo;
        public string descripcion;
        public CategoriaInvestigacion categoria;
        public TipoObjetivoInvestigacion tipoObjetivo;
        public string claveObjetivo;
        public int indiceObjetivo;
        public long costoBaseUSD;
        public int semanasBase;
        public int anoMinimo = 2000;
        public bool yaDesbloqueado;
        public bool bloqueadoPorAno;
        public bool enCursoActual;
    }

    [Serializable]
    public class InvestigacionEnCurso
    {
        public string idProyecto = "";
        public string titulo = "";
        public CategoriaInvestigacion categoria = CategoriaInvestigacion.CapacidadesEstudio;
        public TipoObjetivoInvestigacion tipoObjetivo = TipoObjetivoInvestigacion.CapacidadEstudio;
        public string claveObjetivo = "";
        public int indiceObjetivo = 0;
        public long costoPagadoUSD = 0L;
        public int semanasTotales = 2;
        public float diasRequeridos = 14f;
        public float diasAcumulados = 0f;

        public bool EstaActiva => !string.IsNullOrWhiteSpace(idProyecto) && diasRequeridos > 0f;
        public float Progreso01 => diasRequeridos > 0f ? Mathf.Clamp01(diasAcumulados / diasRequeridos) : 0f;
        public int PorcentajeEntero => Mathf.Clamp(Mathf.RoundToInt(Progreso01 * 100f), 0, 100);

        public InvestigacionEnCurso Clonar()
        {
            return new InvestigacionEnCurso
            {
                idProyecto = idProyecto,
                titulo = titulo,
                categoria = categoria,
                tipoObjetivo = tipoObjetivo,
                claveObjetivo = claveObjetivo,
                indiceObjetivo = indiceObjetivo,
                costoPagadoUSD = costoPagadoUSD,
                semanasTotales = semanasTotales,
                diasRequeridos = diasRequeridos,
                diasAcumulados = diasAcumulados
            };
        }
    }

    [Serializable]
    public class DatosPersistenciaInvestigacion
    {
        public EspecialidadCEO especialidadCEO = EspecialidadCEO.Ninguna;
        public InvestigacionEnCurso investigacionActiva = new InvestigacionEnCurso();
        public List<string> capacidadesDesbloqueadas = new List<string>();
        public List<string> historialCompletadas = new List<string>();
        public float becaAceleracionPendiente01 = 0f;
    }

    /// <summary>
    /// Motor POO del Sistema de Investigación (I+D) en Tiempo Real basado en USD + Tiempo + Equipo:
    /// - Reemplaza la dependencia de Puntos de Investigación (PTS).
    /// - El CEO puede investigar desde el Día 1 (01/01/2000) a velocidad base (1.0x libre, 0.55x si desarrolla un juego solo).
    /// - Contratar Investigadores en la 5.ª oficina (Laboratorio I+D) habilita trabajo paralelo total,
    ///   multiplica la velocidad de investigación y reduce el costo en USD hasta -35%.
    /// - Incluye hook EspecialidadCEO preparado para futuras mejoras del personaje CEO.
    /// - Permite investigar: Capacidades del Estudio (Ports, Motor Propio, Secuelas, Remakes, GaaS),
    ///   Doblaje (Idiomas y Estudios), Géneros, Temáticas y Tecnologías de Audio/Gráficos.
    /// </summary>
    public class SistemaInvestigacion : MonoBehaviour
    {
        public const string CapPorts = "cap_ports";
        public const string CapMotorPropio = "cap_motor_propio";
        public const string CapSecuelas = "cap_secuelas";
        public const string CapRemakes = "cap_remakes";
        public const string CapGaaS = "cap_gaas";

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private TematicasJuegos tematicasJuegos;
        [SerializeField] private GenerosJuegos generosJuegos;
        [SerializeField] private Anuncios anunciosManager;

        [Header("Estado de I+D")]
        [SerializeField] private EspecialidadCEO especialidadCEO = EspecialidadCEO.Ninguna;
        [SerializeField] private InvestigacionEnCurso investigacionActiva = new InvestigacionEnCurso();
        [SerializeField] private float becaAceleracionPendiente01 = 0f;

        private readonly HashSet<string> _capacidadesDesbloqueadas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> _historialCompletadas = new List<string>();
        private FechaCalendario _ultimaFechaProcesada = FechaCalendario.SinFecha;

        public EspecialidadCEO EspecialidadActualCEO => especialidadCEO;
        public InvestigacionEnCurso InvestigacionActual => investigacionActiva;
        public bool HayInvestigacionActiva => investigacionActiva != null && investigacionActiva.EstaActiva;
        public float BecaAceleracionPendiente01 => becaAceleracionPendiente01;
        public int TotalInvestigacionesCompletadas => _historialCompletadas.Count;

        public event Action OnInvestigacionActualizada;
        public event Action<InvestigacionEnCurso> OnInvestigacionCompletada;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
            SincronizarTextoHUD();
        }

        private void OnDisable()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
            if (empleadosManager != null)
            {
                empleadosManager.OnPersonalActualizado -= HandlePersonalActualizado;
            }
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (tematicasJuegos == null) tematicasJuegos = GetComponent<TematicasJuegos>() ?? FindAnyObjectByType<TematicasJuegos>(FindObjectsInactive.Include);
            if (generosJuegos == null) generosJuegos = GetComponent<GenerosJuegos>() ?? FindAnyObjectByType<GenerosJuegos>(FindObjectsInactive.Include);
            if (anunciosManager == null) anunciosManager = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
        }

        private void SuscribirEventos()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }
            if (empleadosManager != null)
            {
                empleadosManager.OnPersonalActualizado -= HandlePersonalActualizado;
                empleadosManager.OnPersonalActualizado += HandlePersonalActualizado;
            }
        }

        private void HandlePersonalActualizado()
        {
            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();
        }

        public int AnoActualJuego => timeControlManager != null ? timeControlManager.CurrentYear : 2000;

        public FechaCalendario FechaActualJuego => timeControlManager != null
            ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
            : new FechaCalendario(1, 1, 2000);

        // =====================================================================
        // CAPACIDADES Y HOOK DE ESPECIALIDAD DEL CEO
        // =====================================================================

        public void EstablecerEspecialidadCEO(EspecialidadCEO especialidad)
        {
            especialidadCEO = especialidad;
            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();
        }

        public bool EstaCapacidadInvestigada(string idCapacidad)
        {
            if (string.IsNullOrWhiteSpace(idCapacidad)) return false;
            return _capacidadesDesbloqueadas.Contains(idCapacidad.Trim());
        }

        public static bool EstaCapacidadInvestigadaGlobal(string idCapacidad, SistemaInvestigacion instancia = null)
        {
            SistemaInvestigacion sis = instancia ?? FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
            return sis != null && sis.EstaCapacidadInvestigada(idCapacidad);
        }

        public float ObtenerMultiplicadorVelocidadActual(out string descripcionEquipo)
        {
            ResolverReferencias();
            int numInvestigadores = empleadosManager != null ? empleadosManager.ContarEmpleadosPorRol(RolEmpleado.Investigador) : 0;
            bool desarrollandoJuego = desarrolloManager != null && desarrolloManager.EnDesarrollo;

            float baseCEO = especialidadCEO == EspecialidadCEO.Investigador ? 1.40f : 1.0f;
            float factorFocoCEO = (numInvestigadores == 0 && desarrollandoJuego)
                ? (especialidadCEO == EspecialidadCEO.Investigador ? 0.80f : 0.55f)
                : 1.0f;
            float aporteCEO = baseCEO * factorFocoCEO;

            float bonoInvestigadores = empleadosManager != null ? empleadosManager.ObtenerBonoVelocidadInvestigadores() : 0f;
            float velocidadTotal = Mathf.Max(0.45f, aporteCEO + bonoInvestigadores);

            if (numInvestigadores > 0)
            {
                descripcionEquipo = $"CEO + {numInvestigadores} Investigador{(numInvestigadores == 1 ? "" : "es")} (x{velocidadTotal:0.00})";
            }
            else if (desarrollandoJuego)
            {
                descripcionEquipo = $"CEO en paralelo al juego (x{velocidadTotal:0.00} • contrata Investigadores)";
            }
            else
            {
                string tagCeo = especialidadCEO == EspecialidadCEO.Investigador ? "CEO Investigador" : "CEO (Solo)";
                descripcionEquipo = $"{tagCeo} (x{velocidadTotal:0.00})";
            }

            return velocidadTotal;
        }

        public long CalcularCostoEfectivoUSD(long costoBaseUSD)
        {
            ResolverReferencias();
            float descuento = empleadosManager != null ? empleadosManager.ObtenerReduccionCostoInvestigacion01() : 0f;
            if (especialidadCEO == EspecialidadCEO.Investigador)
            {
                descuento = Mathf.Min(0.48f, descuento + 0.15f);
            }
            long final = (long)Math.Round(costoBaseUSD * (1f - descuento));
            return Math.Max(10_000L, final);
        }

        public int CalcularSemanasEstimadas(int semanasBase)
        {
            float vel = ObtenerMultiplicadorVelocidadActual(out _);
            float factorCeo = especialidadCEO == EspecialidadCEO.Investigador ? 0.85f : 1.0f;
            int sem = Mathf.CeilToInt((Mathf.Max(1, semanasBase) * factorCeo) / Mathf.Max(0.45f, vel));
            return Mathf.Max(1, sem);
        }

        // =====================================================================
        // PROGRESO DIARIO EN TIEMPO REAL
        // =====================================================================

        private void HandleDateChanged(int day, int month, int year)
        {
            FechaCalendario hoy = new FechaCalendario(day, month, year);
            if (hoy == _ultimaFechaProcesada) return;
            bool rebobinado = _ultimaFechaProcesada.EsValida && hoy < _ultimaFechaProcesada;
            _ultimaFechaProcesada = hoy;
            if (rebobinado) return;

            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy) return;
            if (!HayInvestigacionActiva)
            {
                SincronizarTextoHUD();
                return;
            }

            float vel = ObtenerMultiplicadorVelocidadActual(out _);
            investigacionActiva.diasAcumulados += vel;

            if (investigacionActiva.diasAcumulados >= investigacionActiva.diasRequeridos)
            {
                CompletarInvestigacionActual(hoy);
            }
            else
            {
                SincronizarTextoHUD();
                OnInvestigacionActualizada?.Invoke();
            }
        }

        /// <summary>
        /// Beca de I+D (ej. otorgada por contratos de exclusividad en lugar de PTS):
        /// si hay una investigación en curso la impulsa de inmediato; si está libre se guarda para la siguiente.
        /// </summary>
        public void AplicarBecaInvestigacion(float porcentajeAvance01, string origen = "Contrato")
        {
            float bono = Mathf.Clamp(porcentajeAvance01, 0.05f, 0.65f);
            if (HayInvestigacionActiva)
            {
                investigacionActiva.diasAcumulados += investigacionActiva.diasRequeridos * bono;
                if (investigacionActiva.diasAcumulados >= investigacionActiva.diasRequeridos)
                {
                    CompletarInvestigacionActual(FechaActualJuego);
                }
                else
                {
                    SincronizarTextoHUD();
                    OnInvestigacionActualizada?.Invoke();
                }
            }
            else
            {
                becaAceleracionPendiente01 = Mathf.Clamp(becaAceleracionPendiente01 + bono, 0f, 0.65f);
                OnInvestigacionActualizada?.Invoke();
            }
            Debug.Log($"[SistemaInvestigacion] Beca I+D (+{bono * 100f:0}%) aplicada desde {origen}.");
        }

        public bool IniciarInvestigacion(ProyectoInvestigacionCatalogo proyecto, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            if (proyecto == null)
            {
                mensaje = "Proyecto de investigación no válido.";
                return false;
            }
            if (proyecto.yaDesbloqueado)
            {
                mensaje = $"'{proyecto.titulo}' ya está investigado.";
                return false;
            }
            if (proyecto.bloqueadoPorAno)
            {
                mensaje = $"Disponible a partir del año {proyecto.anoMinimo}.";
                return false;
            }
            if (HayInvestigacionActiva)
            {
                mensaje = $"Ya estás investigando '{investigacionActiva.titulo}' ({investigacionActiva.PorcentajeEntero}%). Espera o cancélala primero.";
                return false;
            }

            long costoFinal = CalcularCostoEfectivoUSD(proyecto.costoBaseUSD);
            if (studioHudController != null && !studioHudController.TrySpendMoney(costoFinal))
            {
                mensaje = $"Fondos insuficientes. Necesitas ${costoFinal:N0} USD.";
                return false;
            }

            float factorCeo = especialidadCEO == EspecialidadCEO.Investigador ? 0.85f : 1.0f;
            float diasReq = Mathf.Max(5f, proyecto.semanasBase * 7f * factorCeo);

            investigacionActiva = new InvestigacionEnCurso
            {
                idProyecto = proyecto.idProyecto,
                titulo = proyecto.titulo,
                categoria = proyecto.categoria,
                tipoObjetivo = proyecto.tipoObjetivo,
                claveObjetivo = proyecto.claveObjetivo,
                indiceObjetivo = proyecto.indiceObjetivo,
                costoPagadoUSD = costoFinal,
                semanasTotales = Mathf.Max(1, proyecto.semanasBase),
                diasRequeridos = diasReq,
                diasAcumulados = 0f
            };

            if (becaAceleracionPendiente01 > 0.01f)
            {
                investigacionActiva.diasAcumulados = diasReq * becaAceleracionPendiente01;
                becaAceleracionPendiente01 = 0f;
            }

            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();

            mensaje = $"Investigación iniciada: '{proyecto.titulo}' (${costoFinal:N0} USD).";
            return true;
        }

        public bool CancelarInvestigacionActiva(out string mensaje)
        {
            ResolverReferencias();
            if (!HayInvestigacionActiva)
            {
                mensaje = "No hay ninguna investigación en curso.";
                return false;
            }

            string nombreCancelado = investigacionActiva.titulo;
            long reembolso = (long)Math.Round(investigacionActiva.costoPagadoUSD * 0.50);
            if (reembolso > 0L && studioHudController != null)
            {
                studioHudController.SumarDinero(reembolso);
            }

            investigacionActiva = new InvestigacionEnCurso();
            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();

            mensaje = $"Investigación '{nombreCancelado}' cancelada (reembolso 50%: ${reembolso:N0} USD).";
            return true;
        }

        private void CompletarInvestigacionActual(FechaCalendario fecha)
        {
            InvestigacionEnCurso terminada = investigacionActiva.Clonar();
            AplicarDesbloqueoDeProyecto(terminada);

            if (!_historialCompletadas.Contains(terminada.idProyecto))
            {
                _historialCompletadas.Add(terminada.idProyecto);
            }

            investigacionActiva = new InvestigacionEnCurso();
            SincronizarTextoHUD();

            if (anunciosManager != null)
            {
                string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                    ? studioHudController.CompanyName : "Tu Estudio";
                anunciosManager.EmitirAnuncioPersonalizado(
                    $"id_done_{terminada.idProyecto}_{fecha.ano}_{fecha.mes}_{fecha.dia}",
                    "INVESTIGACIÓN COMPLETADA",
                    $"I+D listo: {terminada.titulo}",
                    $"El equipo de investigación de {emp} ha finalizado '{terminada.titulo}'. Ya está disponible para tus próximos proyectos.",
                    emp,
                    terminada.titulo,
                    fecha);
            }

            Debug.Log($"[SistemaInvestigacion] Investigación completada: '{terminada.titulo}' ({terminada.idProyecto}).");
            OnInvestigacionCompletada?.Invoke(terminada);
            OnInvestigacionActualizada?.Invoke();
        }

        private void AplicarDesbloqueoDeProyecto(InvestigacionEnCurso inv)
        {
            ResolverReferencias();
            switch (inv.tipoObjetivo)
            {
                case TipoObjetivoInvestigacion.CapacidadEstudio:
                    if (!string.IsNullOrWhiteSpace(inv.claveObjetivo))
                        _capacidadesDesbloqueadas.Add(inv.claveObjetivo);
                    break;

                case TipoObjetivoInvestigacion.IdiomaDoblaje:
                    IdiomaDoblajeJuegos.MarcarIdiomaDesbloqueado((IdiomaDoblaje)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.EstudioDoblaje:
                    IdiomaDoblajeJuegos.MarcarEstudioDesbloqueado(inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.Genero:
                    if (generosJuegos != null) generosJuegos.DesbloquearGeneroPorId(inv.claveObjetivo);
                    break;

                case TipoObjetivoInvestigacion.Tematica:
                    if (tematicasJuegos != null) tematicasJuegos.DesbloquearTematicaPorId(inv.claveObjetivo);
                    break;

                case TipoObjetivoInvestigacion.TecnologiaAudio:
                    MusicaAudioJuego.MarcarTecnologiaAudioDesbloqueada((TecnologiaAudio)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.ComposicionMusical:
                    MusicaAudioJuego.MarcarComposicionDesbloqueada((NivelComposicionMusical)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.SFXAudio:
                    MusicaAudioJuego.MarcarSFXDesbloqueado((NivelEfectosSonidoSFX)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.TramoPistasOST:
                    MusicaAudioJuego.MarcarTramoPistasDesbloqueado(inv.claveObjetivo);
                    break;

                case TipoObjetivoInvestigacion.TecnologiaGrafica:
                    ReglasProduccion.MarcarTecnologiaGraficaDesbloqueada(inv.claveObjetivo);
                    break;

                case TipoObjetivoInvestigacion.ResolucionQA:
                    CalidadTecnicaJuegos.MarcarResolucionDesbloqueada((ResolucionObjetivo)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.FPSQA:
                    CalidadTecnicaJuegos.MarcarFPSDesbloqueado((RendimientoFPS)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.SwitchTecnicoQA:
                    CalidadTecnicaJuegos.MarcarSwitchDesbloqueado((TipoSwitchTecnico)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.EstructuraMapaMundo:
                    MundoProgresion.MarcarEstructuraMapaDesbloqueada((EstructuraMapa)inv.indiceObjetivo);
                    break;

                case TipoObjetivoInvestigacion.SwitchMundo:
                    MundoProgresion.MarcarSwitchDesbloqueado((TipoSwitchMundo)inv.indiceObjetivo);
                    break;
            }
        }

        public void SincronizarTextoHUD()
        {
            if (studioHudController == null) return;
            if (HayInvestigacionActiva)
            {
                string corto = investigacionActiva.titulo.Length > 15
                    ? investigacionActiva.titulo.Substring(0, 15).Trim() + "…"
                    : investigacionActiva.titulo;
                studioHudController.ActualizarEstadoInvestigacionHUD($"I+D: {corto} {investigacionActiva.PorcentajeEntero}%");
            }
            else
            {
                int invs = empleadosManager != null ? empleadosManager.ContarEmpleadosPorRol(RolEmpleado.Investigador) : 0;
                studioHudController.ActualizarEstadoInvestigacionHUD(invs > 0 ? $"I+D: Libre ({invs} Inv.)" : "I+D: Libre (CEO)");
            }
        }

        // =====================================================================
        // CONSTRUCCIÓN DINÁMICA DEL CATÁLOGO POR CATEGORÍA (4 PESTAÑAS)
        // =====================================================================

        public List<ProyectoInvestigacionCatalogo> ObtenerCatalogoPorCategoria(CategoriaInvestigacion categoria)
        {
            ResolverReferencias();
            int ano = AnoActualJuego;
            var lista = new List<ProyectoInvestigacionCatalogo>();

            switch (categoria)
            {
                case CategoriaInvestigacion.CapacidadesEstudio:
                    AgregarCapacidadesEstudio(lista, ano);
                    break;

                case CategoriaInvestigacion.DoblajeYLocalizacion:
                    AgregarDoblajeYLocalizacion(lista, ano);
                    break;

                case CategoriaInvestigacion.GenerosYTematicas:
                    AgregarGenerosYTematicas(lista, ano);
                    break;

                case CategoriaInvestigacion.TecnologiasProduccion:
                    AgregarTecnologiasProduccion(lista, ano);
                    break;
            }

            // Marcar el que está en curso y ordenar: En curso -> Disponibles -> Bloqueados por año -> Ya investigados
            string idActivo = HayInvestigacionActiva ? investigacionActiva.idProyecto : "";
            for (int i = 0; i < lista.Count; i++)
            {
                lista[i].enCursoActual = !string.IsNullOrEmpty(idActivo) &&
                    string.Equals(lista[i].idProyecto, idActivo, StringComparison.OrdinalIgnoreCase);
            }

            lista.Sort((a, b) =>
            {
                int prioA = a.enCursoActual ? 0 : (!a.yaDesbloqueado && !a.bloqueadoPorAno ? 1 : (a.bloqueadoPorAno ? 2 : 3));
                int prioB = b.enCursoActual ? 0 : (!b.yaDesbloqueado && !b.bloqueadoPorAno ? 1 : (b.bloqueadoPorAno ? 2 : 3));
                int cmp = prioA.CompareTo(prioB);
                if (cmp != 0) return cmp;
                if (a.anoMinimo != b.anoMinimo) return a.anoMinimo.CompareTo(b.anoMinimo);
                return a.costoBaseUSD.CompareTo(b.costoBaseUSD);
            });

            return lista;
        }

        private void AgregarCapacidadesEstudio(List<ProyectoInvestigacionCatalogo> lista, int ano)
        {
            lista.Add(CrearItemCapacidad(CapPorts, "Portear Juegos a Consolas", "Capacidad de Negocio",
                "Habilita la opción de portear tus juegos exitosos a otras consolas del mercado con tiempos reducidos.",
                450_000L, 4, 2000, ano));

            lista.Add(CrearItemCapacidad(CapMotorPropio, "Arquitectura de Motor Propio", "Ingeniería Core",
                "Desbloquea la creación y actualización modular de tu propio Motor Gráfico libre de regalías.",
                1_800_000L, 8, 2001, ano));

            lista.Add(CrearItemCapacidad(CapSecuelas, "Producción de Secuelas y Sagas", "Franquicias",
                "Prepara la metodología del estudio para continuar tus IPs exitosas conservando base de fans.",
                600_000L, 5, 2000, ano));

            lista.Add(CrearItemCapacidad(CapRemakes, "Pipeline de Remakes HD", "Restauración Técnica",
                "Reconstruye clásicos propios con gráficos y sonido modernos reutilizando historia y diseño.",
                1_200_000L, 6, 2004, ano));

            lista.Add(CrearItemCapacidad(CapGaaS, "Infraestructura Juegos como Servicio", "Operaciones en Vivo",
                "Servidores persistentes y temporadas para dar soporte extendido y eventos en vivo.",
                2_200_000L, 7, 2008, ano));
        }

        private ProyectoInvestigacionCatalogo CrearItemCapacidad(
            string id, string titulo, string sub, string desc, long costoUSD, int semanas, int anoMin, int anoActual)
        {
            return new ProyectoInvestigacionCatalogo
            {
                idProyecto = id,
                titulo = titulo,
                subtitulo = sub,
                descripcion = desc,
                categoria = CategoriaInvestigacion.CapacidadesEstudio,
                tipoObjetivo = TipoObjetivoInvestigacion.CapacidadEstudio,
                claveObjetivo = id,
                costoBaseUSD = costoUSD,
                semanasBase = semanas,
                anoMinimo = anoMin,
                yaDesbloqueado = EstaCapacidadInvestigada(id),
                bloqueadoPorAno = anoActual < anoMin
            };
        }

        private void AgregarDoblajeYLocalizacion(List<ProyectoInvestigacionCatalogo> lista, int ano)
        {
            // 1. Idiomas de doblaje (Inglés viene desbloqueado por defecto; los demás se investigan)
            (IdiomaDoblaje idioma, long costo, int sem, string desc)[] idiomas =
            {
                (IdiomaDoblaje.Espanol, 120_000L, 2, "Localización y doblaje profesional del inglés al español para Latinoamérica y España."),
                (IdiomaDoblaje.Portugues, 130_000L, 2, "Voces y guion localizado al portugués con gran impacto en mercados emergentes."),
                (IdiomaDoblaje.Frances, 150_000L, 3, "Doblaje completo al francés para reforzar ventas en Europa occidental."),
                (IdiomaDoblaje.Aleman, 150_000L, 3, "Doblaje completo al alemán, clave para títulos de RPG, simulación y estrategia."),
                (IdiomaDoblaje.Japones, 220_000L, 3, "Reparto de seiyuus japoneses: eleva el prestigio narrativo y la acogida en Asia."),
                (IdiomaDoblaje.ChinoMandarin, 260_000L, 4, "Localización de voces al chino mandarín para abrir el mercado asiático masivo.")
            };

            for (int i = 0; i < idiomas.Length; i++)
            {
                var it = idiomas[i];
                string nombreId = it.idioma switch
                {
                    IdiomaDoblaje.Espanol => "Español",
                    IdiomaDoblaje.Portugues => "Portugués",
                    IdiomaDoblaje.Frances => "Francés",
                    IdiomaDoblaje.Aleman => "Alemán",
                    IdiomaDoblaje.Japones => "Japonés",
                    IdiomaDoblaje.ChinoMandarin => "Chino Mandarín",
                    _ => it.idioma.ToString()
                };
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_idioma_{(int)it.idioma}",
                    titulo = $"Doblaje: {nombreId}",
                    subtitulo = "Idioma de Localización",
                    descripcion = it.desc,
                    categoria = CategoriaInvestigacion.DoblajeYLocalizacion,
                    tipoObjetivo = TipoObjetivoInvestigacion.IdiomaDoblaje,
                    claveObjetivo = IdiomaDoblajeJuegos.ObtenerIdIdioma(it.idioma),
                    indiceObjetivo = (int)it.idioma,
                    costoBaseUSD = it.costo,
                    semanasBase = it.sem,
                    anoMinimo = 2000,
                    yaDesbloqueado = IdiomaDoblajeJuegos.EstaIdiomaDesbloqueado(it.idioma),
                    bloqueadoPorAno = false
                });
            }

            // 2. Estudios de Doblaje (índice 0 es gratis inicial; 1..N-1 se investigan)
            DatosEmpresaDoblaje[] estudios = IdiomaDoblajeJuegos.EmpresasDoblaje;
            if (estudios != null)
            {
                for (int i = 1; i < estudios.Length; i++)
                {
                    DatosEmpresaDoblaje e = estudios[i];
                    if (e == null) continue;
                    long costo = Math.Max(150_000L, (long)(e.costoBaseUSD * 1.4f));
                    int sem = Mathf.Clamp(2 + i, 2, 6);
                    lista.Add(new ProyectoInvestigacionCatalogo
                    {
                        idProyecto = $"id_estudio_dob_{i}",
                        titulo = $"Estudio: {e.nombre}",
                        subtitulo = $"Calidad {e.calidadVoces}/100 • Variedad {e.variedadVoces}/100",
                        descripcion = $"Habilita convenios de grabación de voz con {e.nombre} (Calidad {e.calidadVoces}, Variedad {e.variedadVoces}).",
                        categoria = CategoriaInvestigacion.DoblajeYLocalizacion,
                        tipoObjetivo = TipoObjetivoInvestigacion.EstudioDoblaje,
                        claveObjetivo = IdiomaDoblajeJuegos.ObtenerIdEstudio(i),
                        indiceObjetivo = i,
                        costoBaseUSD = costo,
                        semanasBase = sem,
                        anoMinimo = 2000,
                        yaDesbloqueado = IdiomaDoblajeJuegos.EstaEstudioDesbloqueado(i),
                        bloqueadoPorAno = false
                    });
                }
            }
        }

        private void AgregarGenerosYTematicas(List<ProyectoInvestigacionCatalogo> lista, int ano)
        {
            if (generosJuegos != null && generosJuegos.CatalogoGeneros != null)
            {
                GenerosJuegos.DatosGenero[] gens = generosJuegos.CatalogoGeneros;
                for (int i = 0; i < gens.Length; i++)
                {
                    GenerosJuegos.DatosGenero g = gens[i];
                    if (g == null || string.IsNullOrWhiteSpace(g.idGenero)) continue;
                    long costo = Math.Max(160_000L, (long)Math.Round(g.costoBaseDesarrollo * 0.75f / 10_000f) * 10_000L);
                    int sem = Mathf.Clamp(Mathf.RoundToInt(g.semanasBase * 0.40f), 2, 6);

                    lista.Add(new ProyectoInvestigacionCatalogo
                    {
                        idProyecto = $"id_gen_{g.idGenero}",
                        titulo = $"Género: {g.nombreGenero}",
                        subtitulo = $"Auge histórico {g.anoAugeHistorico}",
                        descripcion = g.descripcion,
                        categoria = CategoriaInvestigacion.GenerosYTematicas,
                        tipoObjetivo = TipoObjetivoInvestigacion.Genero,
                        claveObjetivo = g.idGenero,
                        costoBaseUSD = costo,
                        semanasBase = sem,
                        anoMinimo = 2000,
                        yaDesbloqueado = g.desbloqueadoPorDefecto,
                        bloqueadoPorAno = false
                    });
                }
            }

            if (tematicasJuegos != null && tematicasJuegos.CatalogoTematicas != null)
            {
                TematicasJuegos.DatosTematica[] tems = tematicasJuegos.CatalogoTematicas;
                for (int i = 0; i < tems.Length; i++)
                {
                    TematicasJuegos.DatosTematica t = tems[i];
                    if (t == null || string.IsNullOrWhiteSpace(t.idTematica)) continue;

                    lista.Add(new ProyectoInvestigacionCatalogo
                    {
                        idProyecto = $"id_tem_{t.idTematica}",
                        titulo = $"Temática: {t.nombreTematica}",
                        subtitulo = "Concepto y Ambientación",
                        descripcion = t.descripcion,
                        categoria = CategoriaInvestigacion.GenerosYTematicas,
                        tipoObjetivo = TipoObjetivoInvestigacion.Tematica,
                        claveObjetivo = t.idTematica,
                        costoBaseUSD = 140_000L,
                        semanasBase = 3,
                        anoMinimo = 2000,
                        yaDesbloqueado = t.desbloqueadaPorDefecto,
                        bloqueadoPorAno = false
                    });
                }
            }
        }

        private void AgregarTecnologiasProduccion(List<ProyectoInvestigacionCatalogo> lista, int ano)
        {
            // 1. Tecnologías de Audio
            (TecnologiaAudio tech, string nom, long costo, int sem, string desc)[] audioTechs =
            {
                (TecnologiaAudio.Envolvente51, "Audio Envolvente 5.1", 150_000L, 3, "Mezcla multicanal 5.1 para cine en casa y consolas de 6.ª generación."),
                (TecnologiaAudio.Envolvente71Binaural, "Audio 7.1 Binaural", 380_000L, 4, "Posicionamiento sonoro binaural de alta fidelidad para audífonos y consolas HD."),
                (TecnologiaAudio.AudioEspacial3DAtmos, "Audio Espacial 3D Atmos", 950_000L, 5, "Audio basado en objetos 3D con inmersión total de última generación.")
            };
            for (int i = 0; i < audioTechs.Length; i++)
            {
                var a = audioTechs[i];
                int anoMin = MusicaAudioJuego.ObtenerAnoDesbloqueoTecnologia(a.tech);
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_audiotech_{(int)a.tech}",
                    titulo = a.nom,
                    subtitulo = "Tecnología de Audio",
                    descripcion = a.desc,
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.TecnologiaAudio,
                    claveObjetivo = MusicaAudioJuego.ObtenerIdTecnologia(a.tech),
                    indiceObjetivo = (int)a.tech,
                    costoBaseUSD = a.costo,
                    semanasBase = a.sem,
                    anoMinimo = anoMin,
                    yaDesbloqueado = MusicaAudioJuego.EstaTecnologiaAudioDesbloqueada(a.tech),
                    bloqueadoPorAno = ano < anoMin
                });
            }

            // 2. SFX de Audio
            lista.Add(new ProyectoInvestigacionCatalogo
            {
                idProyecto = "id_sfx_foley",
                titulo = "SFX: Grabación Foley Propia",
                subtitulo = "Producción Sonora",
                descripcion = "Laboratorio Foley interno para grabar efectos de sonido orgánicos y exclusivos.",
                categoria = CategoriaInvestigacion.TecnologiasProduccion,
                tipoObjetivo = TipoObjetivoInvestigacion.SFXAudio,
                claveObjetivo = MusicaAudioJuego.ObtenerIdSFX(NivelEfectosSonidoSFX.GrabacionFoleyPropia),
                indiceObjetivo = (int)NivelEfectosSonidoSFX.GrabacionFoleyPropia,
                costoBaseUSD = MusicaAudioJuego.CostoDesbloqueoFoleyUSD,
                semanasBase = 3,
                anoMinimo = 2000,
                yaDesbloqueado = MusicaAudioJuego.EstaSFXDesbloqueado(NivelEfectosSonidoSFX.GrabacionFoleyPropia),
                bloqueadoPorAno = false
            });
            lista.Add(new ProyectoInvestigacionCatalogo
            {
                idProyecto = "id_sfx_aaa",
                titulo = "SFX: Diseño Sonoro AAA",
                subtitulo = "Producción Sonora",
                descripcion = "Ingeniería de sonido cinematográfica de calibre AAA para grandes lanzamientos.",
                categoria = CategoriaInvestigacion.TecnologiasProduccion,
                tipoObjetivo = TipoObjetivoInvestigacion.SFXAudio,
                claveObjetivo = MusicaAudioJuego.ObtenerIdSFX(NivelEfectosSonidoSFX.DisenoSonoroAAA),
                indiceObjetivo = (int)NivelEfectosSonidoSFX.DisenoSonoroAAA,
                costoBaseUSD = MusicaAudioJuego.CostoDesbloqueoDisenoAAAUSD,
                semanasBase = 5,
                anoMinimo = 2000,
                yaDesbloqueado = MusicaAudioJuego.EstaSFXDesbloqueado(NivelEfectosSonidoSFX.DisenoSonoroAAA),
                bloqueadoPorAno = false
            });

            // 3. Estilos Musicales
            (NivelComposicionMusical comp, string nom, long costo, int sem)[] comps =
            {
                (NivelComposicionMusical.CompositorIndieDigital, "Música: Compositor Indie Digital", 90_000L, 2),
                (NivelComposicionMusical.BandaRockAlternativo, "Música: Banda Rock / Alternativo", 160_000L, 3),
                (NivelComposicionMusical.DJElectronicaSynth, "Música: DJ Electrónica / Synth", 160_000L, 3),
                (NivelComposicionMusical.CompositorProEstudio, "Música: Compositor Pro de Estudio", 280_000L, 4),
                (NivelComposicionMusical.MusicaLicenciada, "Música: Licencias Comerciales", 420_000L, 4),
                (NivelComposicionMusical.OrquestaSinfonicaAAA, "Música: Orquesta Sinfónica AAA", 680_000L, 5)
            };
            for (int i = 0; i < comps.Length; i++)
            {
                var c = comps[i];
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_comp_{(int)c.comp}",
                    titulo = c.nom,
                    subtitulo = "Producción Musical",
                    descripcion = "Desbloquea este estilo de banda sonora y sus sinergias de Hype con géneros afines.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.ComposicionMusical,
                    claveObjetivo = MusicaAudioJuego.ObtenerIdComposicion(c.comp),
                    indiceObjetivo = (int)c.comp,
                    costoBaseUSD = c.costo,
                    semanasBase = c.sem,
                    anoMinimo = 2000,
                    yaDesbloqueado = MusicaAudioJuego.EstaComposicionDesbloqueada(c.comp),
                    bloqueadoPorAno = false
                });
            }

            // 4. Ampliación de Pistas OST
            (string idTramo, int tope, long costo, int sem)[] tramos =
            {
                (MusicaAudioJuego.IdTramoPistas15, 15, 80_000L, 2),
                (MusicaAudioJuego.IdTramoPistas25, 25, 180_000L, 3),
                (MusicaAudioJuego.IdTramoPistas40, 40, 340_000L, 4)
            };
            for (int i = 0; i < tramos.Length; i++)
            {
                var tr = tramos[i];
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_{tr.idTramo}",
                    titulo = $"Banda Sonora: Hasta {tr.tope} Pistas OST",
                    subtitulo = "Capacidad Musical",
                    descripcion = $"Amplía el catálogo máximo de temas originales por juego hasta {tr.tope} pistas.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.TramoPistasOST,
                    claveObjetivo = tr.idTramo,
                    costoBaseUSD = tr.costo,
                    semanasBase = tr.sem,
                    anoMinimo = 2000,
                    yaDesbloqueado = MusicaAudioJuego.ObtenerMaxPistasDesbloqueadas() >= tr.tope,
                    bloqueadoPorAno = false
                });
            }

            // 5. Tecnologías Gráficas (ReglasProduccion)
            string[] clavesGraf =
            {
                "texturas", "iluminacion", "sombras", "efectosVisuales",
                "fisica", "destruccion", "agua", "reflejos", "clima"
            };
            for (int c = 0; c < clavesGraf.Length; c++)
            {
                for (int niv = (int)NivelCalidadGrafica.Medio; niv <= (int)NivelCalidadGrafica.Ultra; niv++)
                {
                    DatosDesbloqueoTecnologia info = ReglasProduccion.ObtenerDatosDesbloqueoGrafico(clavesGraf[c], niv);
                    if (info.EsGratisInicial || string.IsNullOrWhiteSpace(info.idTecnologia)) continue;

                    int sem = niv == (int)NivelCalidadGrafica.Medio ? 3 : (niv == (int)NivelCalidadGrafica.Alto ? 4 : 6);
                    lista.Add(new ProyectoInvestigacionCatalogo
                    {
                        idProyecto = $"id_{info.idTecnologia}",
                        titulo = info.nombreVisible,
                        subtitulo = $"Tecnología Gráfica • Año {info.anoDesbloqueo}+",
                        descripcion = $"Desbloquea permanentemente {info.nombreVisible} para todos tus futuros proyectos.",
                        categoria = CategoriaInvestigacion.TecnologiasProduccion,
                        tipoObjetivo = TipoObjetivoInvestigacion.TecnologiaGrafica,
                        claveObjetivo = info.idTecnologia,
                        costoBaseUSD = Math.Max(40_000L, info.costoUSD),
                        semanasBase = sem,
                        anoMinimo = info.anoDesbloqueo,
                        yaDesbloqueado = ReglasProduccion.EstaTecnologiaGraficaDesbloqueada(info.idTecnologia),
                        bloqueadoPorAno = ano < info.anoDesbloqueo
                    });
                }
            }

            // MoCap y Expresiones Faciales
            DatosDesbloqueoTecnologia[] extrasGraf =
            {
                ReglasProduccion.ObtenerDatosDesbloqueoGrafico("animaciones", (int)NivelAnimaciones.CapturaMovimiento),
                ReglasProduccion.ObtenerDatosDesbloqueoGrafico("expresionesFaciales", (int)NivelExpresionesFaciales.DetalladasAMano),
                ReglasProduccion.ObtenerDatosDesbloqueoGrafico("expresionesFaciales", (int)NivelExpresionesFaciales.CapturaFacial3D)
            };
            for (int i = 0; i < extrasGraf.Length; i++)
            {
                DatosDesbloqueoTecnologia info = extrasGraf[i];
                if (info.EsGratisInicial || string.IsNullOrWhiteSpace(info.idTecnologia)) continue;
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_{info.idTecnologia}",
                    titulo = info.nombreVisible,
                    subtitulo = $"Animación y Arte • Año {info.anoDesbloqueo}+",
                    descripcion = $"Integra {info.nombreVisible} en tu flujo de producción artística.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.TecnologiaGrafica,
                    claveObjetivo = info.idTecnologia,
                    costoBaseUSD = Math.Max(80_000L, info.costoUSD),
                    semanasBase = 5,
                    anoMinimo = info.anoDesbloqueo,
                    yaDesbloqueado = ReglasProduccion.EstaTecnologiaGraficaDesbloqueada(info.idTecnologia),
                    bloqueadoPorAno = ano < info.anoDesbloqueo
                });
            }

            // 6. Resoluciones, FPS y Sistemas Técnicos QA
            for (int r = 1; r <= 4; r++)
            {
                ResolucionObjetivo res = (ResolucionObjetivo)r;
                int anoMin = CalidadTecnicaJuegos.ObtenerAnoResolucion(res);
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_qa_res_{r}",
                    titulo = $"Resolución: {CalidadTecnicaJuegos.FormatearResolucion(res)}",
                    subtitulo = $"Calidad Técnica • Año {anoMin}+",
                    descripcion = "Habilita renderizado nativo en esta resolución objetivo para tus futuros juegos.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.ResolucionQA,
                    claveObjetivo = $"res_{r}",
                    indiceObjetivo = r,
                    costoBaseUSD = 120_000L * r,
                    semanasBase = 2 + r,
                    anoMinimo = anoMin,
                    yaDesbloqueado = CalidadTecnicaJuegos.EvaluarEstadoResolucion(res, Math.Max(ano, anoMin)) == EstadoDesbloqueoOpcion.Desbloqueado,
                    bloqueadoPorAno = ano < anoMin
                });
            }

            for (int f = 1; f <= 3; f++)
            {
                RendimientoFPS fps = (RendimientoFPS)f;
                int anoMin = CalidadTecnicaJuegos.ObtenerAnoFPS(fps);
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_qa_fps_{f}",
                    titulo = $"Rendimiento: {CalidadTecnicaJuegos.FormatearFPS(fps)}",
                    subtitulo = $"Optimización • Año {anoMin}+",
                    descripcion = "Optimiza el pipeline de frames para alcanzar esta tasa de imágenes por segundo.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.FPSQA,
                    claveObjetivo = $"fps_{f}",
                    indiceObjetivo = f,
                    costoBaseUSD = 150_000L * f,
                    semanasBase = 2 + f,
                    anoMinimo = anoMin,
                    yaDesbloqueado = CalidadTecnicaJuegos.EvaluarEstadoFPS(fps, Math.Max(ano, anoMin)) == EstadoDesbloqueoOpcion.Desbloqueado,
                    bloqueadoPorAno = ano < anoMin
                });
            }

            foreach (TipoSwitchTecnico swTec in Enum.GetValues(typeof(TipoSwitchTecnico)))
            {
                int anoMin = CalidadTecnicaJuegos.ObtenerAnoSwitch(swTec);
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_qa_sw_{(int)swTec}",
                    titulo = $"QA: {swTec}",
                    subtitulo = $"Calidad Técnica • Año {anoMin}+",
                    descripcion = "Desbloquea esta función técnica de QA, accesibilidad o reescalado.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.SwitchTecnicoQA,
                    claveObjetivo = $"qasw_{(int)swTec}",
                    indiceObjetivo = (int)swTec,
                    costoBaseUSD = 160_000L,
                    semanasBase = 3,
                    anoMinimo = anoMin,
                    yaDesbloqueado = CalidadTecnicaJuegos.EvaluarEstadoSwitch(swTec, Math.Max(ano, anoMin)) == EstadoDesbloqueoOpcion.Desbloqueado,
                    bloqueadoPorAno = ano < anoMin
                });
            }

            // 7. Estructura de Mundo Masivo y Sistemas de Mundo/Progresión
            int anoMasivo = MundoProgresion.ObtenerAnoEstructuraMapa(EstructuraMapa.MundoAbiertoMasivo);
            lista.Add(new ProyectoInvestigacionCatalogo
            {
                idProyecto = "id_mundo_masivo",
                titulo = $"Mundo: {MundoProgresion.FormatearEstructuraMapa(EstructuraMapa.MundoAbiertoMasivo)}",
                subtitulo = $"Arquitectura de Mundo • Año {anoMasivo}+",
                descripcion = "Streaming de terreno a gran escala para mundos abiertos masivos.",
                categoria = CategoriaInvestigacion.TecnologiasProduccion,
                tipoObjetivo = TipoObjetivoInvestigacion.EstructuraMapaMundo,
                claveObjetivo = "mapa_masivo",
                indiceObjetivo = (int)EstructuraMapa.MundoAbiertoMasivo,
                costoBaseUSD = 650_000L,
                semanasBase = 5,
                anoMinimo = anoMasivo,
                yaDesbloqueado = MundoProgresion.EvaluarEstadoEstructuraMapa(EstructuraMapa.MundoAbiertoMasivo, Math.Max(ano, anoMasivo)) == EstadoDesbloqueoOpcion.Desbloqueado,
                bloqueadoPorAno = ano < anoMasivo
            });

            foreach (TipoSwitchMundo swMun in Enum.GetValues(typeof(TipoSwitchMundo)))
            {
                int anoMin = MundoProgresion.ObtenerAnoSwitch(swMun);
                lista.Add(new ProyectoInvestigacionCatalogo
                {
                    idProyecto = $"id_mun_sw_{(int)swMun}",
                    titulo = $"Mundo: {swMun}",
                    subtitulo = $"Progresión • Año {anoMin}+",
                    descripcion = "Habilita este sistema de rejugabilidad y comunidad para tus juegos.",
                    categoria = CategoriaInvestigacion.TecnologiasProduccion,
                    tipoObjetivo = TipoObjetivoInvestigacion.SwitchMundo,
                    claveObjetivo = $"munsw_{(int)swMun}",
                    indiceObjetivo = (int)swMun,
                    costoBaseUSD = 180_000L,
                    semanasBase = 3,
                    anoMinimo = anoMin,
                    yaDesbloqueado = MundoProgresion.EvaluarEstadoSwitch(swMun, Math.Max(ano, anoMin)) == EstadoDesbloqueoOpcion.Desbloqueado,
                    bloqueadoPorAno = ano < anoMin
                });
            }
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO
        // =====================================================================

        public DatosPersistenciaInvestigacion ExportarDatos()
        {
            return new DatosPersistenciaInvestigacion
            {
                especialidadCEO = especialidadCEO,
                investigacionActiva = investigacionActiva != null ? investigacionActiva.Clonar() : new InvestigacionEnCurso(),
                capacidadesDesbloqueadas = new List<string>(_capacidadesDesbloqueadas),
                historialCompletadas = new List<string>(_historialCompletadas),
                becaAceleracionPendiente01 = becaAceleracionPendiente01
            };
        }

        public void ImportarDatos(DatosPersistenciaInvestigacion datos)
        {
            _capacidadesDesbloqueadas.Clear();
            _historialCompletadas.Clear();
            _ultimaFechaProcesada = FechaCalendario.SinFecha;

            if (datos != null)
            {
                especialidadCEO = datos.especialidadCEO;
                investigacionActiva = datos.investigacionActiva != null ? datos.investigacionActiva.Clonar() : new InvestigacionEnCurso();
                becaAceleracionPendiente01 = Mathf.Clamp(datos.becaAceleracionPendiente01, 0f, 0.65f);
                if (datos.capacidadesDesbloqueadas != null)
                {
                    for (int i = 0; i < datos.capacidadesDesbloqueadas.Count; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(datos.capacidadesDesbloqueadas[i]))
                            _capacidadesDesbloqueadas.Add(datos.capacidadesDesbloqueadas[i].Trim());
                    }
                }
                if (datos.historialCompletadas != null)
                {
                    _historialCompletadas.AddRange(datos.historialCompletadas);
                }
            }
            else
            {
                especialidadCEO = EspecialidadCEO.Ninguna;
                investigacionActiva = new InvestigacionEnCurso();
                becaAceleracionPendiente01 = 0f;
            }

            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();
        }

        public void ReiniciarParaNuevaPartida()
        {
            especialidadCEO = EspecialidadCEO.Ninguna;
            investigacionActiva = new InvestigacionEnCurso();
            _capacidadesDesbloqueadas.Clear();
            _historialCompletadas.Clear();
            becaAceleracionPendiente01 = 0f;
            _ultimaFechaProcesada = FechaCalendario.SinFecha;
            SincronizarTextoHUD();
            OnInvestigacionActualizada?.Invoke();
        }
    }
}
