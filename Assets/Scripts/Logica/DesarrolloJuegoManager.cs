using System;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoBurbuja
    {
        Diseno = 0,
        Tecnologia = 1,
        Investigacion = 2,
        Bug = 3,
        BugCorregido = 4
    }

    public enum FaseDesarrolloJuego
    {
        Inactivo = 0,
        Fase1PreProduccion = 1,
        Fase2Produccion = 2,
        Fase3PulidoYQA = 3,
        ListoParaLanzar = 4
    }

    /// <summary>
    /// Administra el ciclo de desarrollo en vivo de un videojuego al presionar INICIAR DESARROLLO:
    /// - Descuenta el costo inicial mediante StudioHUDController y reinicia contadores.
    /// - Avanza el progreso 0%–100% sincronizado con TimeControlManager en 3 fases automáticas:
    ///   Fase 1 (0–35% Pre-producción), Fase 2 (35–75% Producción), Fase 3 (75–100% Pulido y QA).
    /// - Emite burbujas (Diseño, Tecnología, Investigación +1 PTS, Bug y BugCorregido).
    /// - Al alcanzar 100% pausa la generación y habilita el estado Listo para Lanzar.
    /// </summary>
    public class DesarrolloJuegoManager : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private Exclusividad exclusividadManager;
        [SerializeField] private InterfazResenasLanzamiento interfazResenas;
        [SerializeField] private Empleados empleadosManager;

        [Header("Configuración de Ritmo de Burbujas")]
        [Tooltip("Cada cuántos días del calendario se genera una burbuja de progreso.")]
        [SerializeField, Range(1, 7)] private int diasPorBurbuja = 2;

        [Header("Estado en Vivo del Proyecto")]
        [SerializeField] private bool enDesarrollo;
        [SerializeField] private bool listoParaLanzar;
        [SerializeField] private FaseDesarrolloJuego faseActual = FaseDesarrolloJuego.Inactivo;
        [SerializeField] private int puntosDiseno;
        [SerializeField] private int puntosTecnologia;
        [SerializeField] private int bugsActuales;
        [SerializeField, Range(0f, 100f)] private float progresoPorcentaje;
        [SerializeField] private int semanasTotales;

        private VideoJuegos.DatosProyectoVideojuego _proyectoActual;
        private InformeResenasLanzamiento _ultimoInformeResenas;
        private EstadoDepuracionBugs _estadoBugs = new EstadoDepuracionBugs();
        private EstadoBarrasDesarrollo _estadoBarras = new EstadoBarrasDesarrollo();
        private int _diasTotales = 1;
        private int _diasTranscurridos = 0;
        private int _contadorDiasBurbuja = 0;
        private int _diasRestantesPlazoContrato = 0;

        public VideoJuegos.DatosProyectoVideojuego ProyectoActual => _proyectoActual;
        public InformeResenasLanzamiento UltimoInformeResenas => _ultimoInformeResenas;
        public EstadoDepuracionBugs EstadoBugsActual => _estadoBugs;
        public EstadoBarrasDesarrollo EstadoBarrasActual => _estadoBarras;
        public bool EsContratoExternoActivo => _proyectoActual != null && _proyectoActual.esContratoExterno;
        public int DiasRestantesPlazoContrato => Mathf.Max(0, _diasRestantesPlazoContrato);
        public bool PuedeEntregarContratoManualmente =>
            EsContratoExternoActivo && (listoParaLanzar || (_estadoBarras != null && _estadoBarras.AmbasBarrasCompletas));
        public int MetaDiseno => _estadoBarras != null ? _estadoBarras.metaDiseno : 100;
        public int MetaTecnologia => _estadoBarras != null ? _estadoBarras.metaTecnologia : 100;
        public float ProgresoDiseno01 => _estadoBarras != null ? _estadoBarras.RatioDiseno01 : 0f;
        public float ProgresoTecnologia01 => _estadoBarras != null ? _estadoBarras.RatioTecnologia01 : 0f;
        public int ProgresoDisenoEntero => _estadoBarras != null ? Mathf.RoundToInt(_estadoBarras.progresoDisenoAcum) : 0;
        public int ProgresoTecnologiaEntero => _estadoBarras != null ? Mathf.RoundToInt(_estadoBarras.progresoTecnologiaAcum) : 0;
        public int BugsTotalesProgramados => _estadoBugs != null ? _estadoBugs.bugsTotalesProgramados : 0;
        public int BugsCorregidosEnDesarrollo => _estadoBugs != null ? _estadoBugs.TotalBugsCorregidos : 0;
        public bool EnDesarrollo => enDesarrollo;
        public bool ListoParaLanzar => listoParaLanzar;
        public FaseDesarrolloJuego FaseActual => faseActual;
        public int PuntosDiseno => puntosDiseno;
        public int PuntosTecnologia => puntosTecnologia;
        public int BugsActuales => bugsActuales;
        public float ProgresoPorcentaje => progresoPorcentaje;
        public int SemanasTotales => semanasTotales;
        public int SemanasRestantes => CalcularSemanasRestantesEstimadasEnVivo();
        public float PorcentajeHypeProyecto => _proyectoActual != null ? _proyectoActual.porcentajeHypeProyecto : 0f;
        public long FansEsperandoProyecto => _proyectoActual != null ? _proyectoActual.fansEsperandoProyecto : 0L;

        public string NombreFaseActual
        {
            get
            {
                if (_proyectoActual != null && _proyectoActual.esContratoExterno)
                {
                    if (listoParaLanzar) return "¡Contrato 100% — Listo para Entregar!";
                    if (_estadoBarras != null && _estadoBarras.AmbasBarrasCompletas && bugsActuales > 0)
                        return $"Contrato: Limpiando {bugsActuales} Bugs";
                    return "Contrato Externo en Curso";
                }

                if (_proyectoActual != null && _proyectoActual.esActualizacionPostLanzamiento)
                {
                    if (faseActual == FaseDesarrolloJuego.ListoParaLanzar)
                    {
                        return _proyectoActual.tipoActualizacionPost switch
                        {
                            TipoActualizacionPostLanzamiento.ParcheCorreccion => "¡Parche Listo!",
                            TipoActualizacionPostLanzamiento.TemporadaGaaS    => "¡Temporada Lista!",
                            _                                                 => "¡DLC Listo para Lanzar!"
                        };
                    }
                    if (_proyectoActual.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion)
                    {
                        return "Parche: Depuración QA";
                    }
                }

                return faseActual switch
                {
                    FaseDesarrolloJuego.Fase1PreProduccion => "Fase 1: Pre-producción",
                    FaseDesarrolloJuego.Fase2Produccion    => "Fase 2: Producción",
                    FaseDesarrolloJuego.Fase3PulidoYQA     => "Fase 3: Pulido y QA",
                    FaseDesarrolloJuego.ListoParaLanzar    => "¡Listo para Lanzar!",
                    _                                      => "Sin proyecto"
                };
            }
        }

        public event Action<VideoJuegos.DatosProyectoVideojuego> OnDesarrolloIniciado;
        public event Action<TipoBurbuja, int> OnBurbujaGenerada;
        public event Action<float, FaseDesarrolloJuego> OnProgresoActualizado;
        public event Action<VideoJuegos.DatosProyectoVideojuego> OnDesarrolloListoParaLanzar;
        public event Action<VideoJuegos.DatosProyectoVideojuego, int, int, int> OnJuegoLanzado;
        public event Action<VideoJuegos.DatosProyectoVideojuego, InformeResenasLanzamiento> OnResenasGeneradas;
        public event Action<VideoJuegos.DatosProyectoVideojuego, InformeResenasLanzamiento> OnPostLanzamientoCompletado;
        public event Action<ResultadoLanzamientoPost> OnActualizacionPostLanzada;
        public event Action<ResultadoEntregaContrato> OnContratoEntregado;
        public event Action OnHypeProyectoActivoActualizado;
        public event Action OnDesarrolloCancelado;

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
            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>() ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            }
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
            if (exclusividadManager == null)
            {
                exclusividadManager = GetComponent<Exclusividad>() ?? FindAnyObjectByType<Exclusividad>(FindObjectsInactive.Include);
            }
            if (interfazResenas == null)
            {
                interfazResenas = GetComponent<InterfazResenasLanzamiento>() ?? FindAnyObjectByType<InterfazResenasLanzamiento>(FindObjectsInactive.Include);
            }
            if (empleadosManager == null)
            {
                empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            }
        }

        private void AsegurarComponentesVisualesDesarrollo()
        {
            BurbujasProgresoUI burbujas = FindAnyObjectByType<BurbujasProgresoUI>(FindObjectsInactive.Include);
            if (burbujas == null)
            {
                gameObject.AddComponent<BurbujasProgresoUI>();
            }

            PanelDesarrolloHUD panelHud = FindAnyObjectByType<PanelDesarrolloHUD>(FindObjectsInactive.Include);
            if (panelHud == null)
            {
                gameObject.AddComponent<PanelDesarrolloHUD>();
            }
        }

        /// <summary>
        /// Inicia el desarrollo en vivo del proyecto indicado, descontando su costo inicial
        /// y reiniciando todos los contadores de Diseño, Tecnología, Bugs y Progreso.
        /// </summary>
        public bool IniciarDesarrollo(VideoJuegos.DatosProyectoVideojuego proyecto, out string mensajeError)
        {
            ResolverReferencias();

            if (proyecto == null)
            {
                mensajeError = "No hay un proyecto válido para iniciar el desarrollo.";
                return false;
            }

            if (enDesarrollo || listoParaLanzar)
            {
                mensajeError = $"Ya tienes un proyecto activo ('{_proyectoActual?.nombreVideojuego}'). Lánzalo antes de iniciar otro.";
                return false;
            }

            long costoInicialUSD = (long)Mathf.Round(Mathf.Max(0f, proyecto.costoTotalEstimadoUSD));
            if (studioHudController != null && costoInicialUSD > 0L)
            {
                if (!studioHudController.TrySpendMoney(costoInicialUSD))
                {
                    mensajeError = $"Fondos insuficientes: necesitas ${costoInicialUSD:N0} USD (disponibles: ${studioHudController.CurrentMoneyMxn:N0} USD).";
                    return false;
                }
            }

            AsegurarComponentesVisualesDesarrollo();

            // Reasegurar suscripción al reloj si apareció dinámicamente
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }

            _proyectoActual = proyecto;

            // Conservar las consolas que estaban vigentes al iniciar el desarrollo (nunca bloquear ni cancelar si se retiran luego)
            if (_proyectoActual.consolasConservadasAlIniciar == null || _proyectoActual.consolasConservadasAlIniciar.Count == 0)
            {
                _proyectoActual.consolasConservadasAlIniciar = _proyectoActual.lanzamiento?.idsConsolasSeleccionadas != null
                    ? new System.Collections.Generic.List<string>(_proyectoActual.lanzamiento.idsConsolasSeleccionadas)
                    : new System.Collections.Generic.List<string>();
            }
            _proyectoActual.ultimoTituloConsola = false;
            _proyectoActual.etiquetaUltimoTitulo = "";
            if (_proyectoActual.resultadosConsolasAlLanzar != null)
            {
                _proyectoActual.resultadosConsolasAlLanzar.Clear();
            }

            puntosDiseno = 0;
            puntosTecnologia = 0;
            progresoPorcentaje = 0f;

            // Calcular carga real de bugs según tipo de proyecto:
            // - Parche: hereda los bugs vivos del juego base y genera 0 bugs nuevos (depuración desde el día 1).
            // - DLC / Temporada: hereda los bugs vivos del juego base + suma nuevos bugs durante desarrollo.
            // - Juego normal / Port: arranca en 0 bugs visibles y genera sus bugs según complejidad.
            int anoInicio = timeControlManager != null
                ? timeControlManager.CurrentYear
                : (_proyectoActual.anoInicioDesarrollo >= 2000 ? _proyectoActual.anoInicioDesarrollo : 2000);
            if (_estadoBugs == null) _estadoBugs = new EstadoDepuracionBugs();

            int bugsProgramadosNuevos;
            _diasRestantesPlazoContrato = 0;
            if (_proyectoActual.esContratoExterno)
            {
                bugsActuales = 0;
                bugsProgramadosNuevos = Mathf.Max(0, _proyectoActual.bugsInicialesContrato);
                _estadoBugs.Reiniciar(bugsProgramadosNuevos);
                _diasRestantesPlazoContrato = Mathf.Max(7, _proyectoActual.diasPlazoContrato);
            }
            else if (_proyectoActual.esActualizacionPostLanzamiento)
            {
                bugsActuales = Mathf.Max(0, _proyectoActual.bugsHeredadosAlIniciar);
                bugsProgramadosNuevos = _proyectoActual.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion
                    ? 0
                    : Mathf.Max(0, _proyectoActual.bugsNuevosEstimadosActualizacion);
                _estadoBugs.Reiniciar(bugsProgramadosNuevos);
            }
            else
            {
                bugsActuales = 0;
                ResumenCargaBugsProyecto cargaBugs = SistemaBugsYDepuracion.CalcularCargaBugsProyecto(
                    _proyectoActual, anoInicio, consolasJuego, empleadosManager);
                bugsProgramadosNuevos = cargaBugs.bugsTotalesEstimados;
                _estadoBugs.Reiniciar(bugsProgramadosNuevos);
            }

            // Calcular metas de las barras de Diseño y Tecnología según complejidad y equipo actual
            EspecialidadCEO espCeo = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
            MetasDesarrolloProyecto metasBarras = SistemaBarrasDesarrollo.CalcularMetasProyecto(
                _proyectoActual, empleadosManager, espCeo);
            if (_estadoBarras == null) _estadoBarras = new EstadoBarrasDesarrollo();
            _estadoBarras.Reiniciar(metasBarras.metaDiseno, metasBarras.metaTecnologia);

            semanasTotales = Mathf.Max(1, metasBarras.semanasEstimadasConEquipoActual);
            _diasTotales = Mathf.Max(7, metasBarras.diasEstimadosConEquipoActual);
            _diasTranscurridos = 0;
            _contadorDiasBurbuja = 0;
            _diasRestantesPlazoContrato = 0;

            enDesarrollo = true;
            listoParaLanzar = false;
            faseActual = (_proyectoActual.esActualizacionPostLanzamiento &&
                          _proyectoActual.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion)
                ? FaseDesarrolloJuego.Fase3PulidoYQA
                : FaseDesarrolloJuego.Fase1PreProduccion;

            _proyectoActual.enDesarrollo = true;
            _proyectoActual.finalizado = false;
            _proyectoActual.progresoDesarrollo01 = 0f;

            if (studioHudController != null)
            {
                studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, 0f);
            }

            mensajeError = "";
            Debug.Log($"[DesarrolloJuegoManager] Desarrollo iniciado: '{_proyectoActual.nombreVideojuego}' (Meta Dis: {metasBarras.metaDiseno}, Meta Tech: {metasBarras.metaTecnologia}, Bugs heredados: {bugsActuales}, Bugs nuevos: {bugsProgramadosNuevos}, Ritmo est.: {metasBarras.etiquetaRitmoEstimado}).");
            OnDesarrolloIniciado?.Invoke(_proyectoActual);
            OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
            return true;
        }

        public void RecalcularHypeProyectoActivoEnVivo()
        {
            if (_proyectoActual == null) return;
            ResolverReferencias();

            long fansEstudio = studioHudController != null ? studioHudController.FansTotalesEstudio : 0L;
            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
            FechaCalendario fechaActual = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : new FechaCalendario(1, 1, anoActual);
            Empresas contratoActivo = exclusividadManager != null ? exclusividadManager.ObtenerContratoActivoEnCartera() : null;

            DesgloseHypeProyecto desglose = SistemaHype.CalcularHypeProyecto(
                fansEstudio,
                _proyectoActual,
                anoActual,
                0L,
                fechaExacta: fechaActual,
                consolasJuego: consolasJuego,
                contratoExclusividadActivo: contratoActivo);

            float bonoDisenador = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual() == EspecialidadCEO.Disenador ? 5f : 0f;
            float pctFinal = Mathf.Clamp(desglose.porcentajeHype + bonoDisenador, 0f, 100f);
            desglose.porcentajeHype = pctFinal;
            if (desglose.techoUsuariosInteresados > 0L)
            {
                desglose.usuariosInteresadosFinal = Math.Max(0L, (long)Math.Round(desglose.techoUsuariosInteresados * (double)(pctFinal / 100f)));
            }

            _proyectoActual.porcentajeHypeProyecto = pctFinal;
            _proyectoActual.fansEsperandoProyecto = desglose.usuariosInteresadosFinal;
            _proyectoActual.desgloseHype = desglose;

            OnHypeProyectoActivoActualizado?.Invoke();
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (!enDesarrollo || listoParaLanzar || _proyectoActual == null)
            {
                return;
            }

            // Nunca generar puntos ni avanzar si el HUD de gameplay está inactivo (ej. Menú Principal)
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy)
            {
                return;
            }

            AvanzarUnDiaDeDesarrollo();
        }

        private int CalcularSemanasRestantesEstimadasEnVivo()
        {
            if (!enDesarrollo || listoParaLanzar || _proyectoActual == null || _estadoBarras == null) return 0;

            EspecialidadCEO esp = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
            SistemaBarrasDesarrollo.CalcularProduccionDiariaEquipo(
                _proyectoActual, empleadosManager, esp,
                out float prodDis, out float prodTech, out _, out _);

            float remDis = Mathf.Max(0f, _estadoBarras.metaDiseno - _estadoBarras.progresoDisenoAcum);
            float remTech = Mathf.Max(0f, _estadoBarras.metaTecnologia - _estadoBarras.progresoTecnologiaAcum);
            float diasDis = remDis / Mathf.Max(0.15f, prodDis);
            float diasTech = remTech / Mathf.Max(0.15f, prodTech);
            float diasRest = Mathf.Max(diasDis, diasTech) * (remDis > 0f && remTech > 0f ? 0.92f : 1f);
            return Mathf.Max(1, Mathf.CeilToInt(diasRest / 7f));
        }

        /// <summary>
        /// Avanza un día de calendario del desarrollo activo llenando en vivo las barras de Diseño y Tecnología
        /// según el CEO + equipo contratado, y depurando los bugs de las mecánicas con CEO + Testers QA.
        /// El proyecto llega al 100% cuando ambas barras completan su meta.
        /// </summary>
        public void AvanzarUnDiaDeDesarrollo()
        {
            if (!enDesarrollo || listoParaLanzar || _proyectoActual == null)
            {
                return;
            }

            _diasTranscurridos++;

            EspecialidadCEO espCeo = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
            if (_estadoBarras == null || _estadoBarras.metaDiseno <= 0)
            {
                var metasFallback = SistemaBarrasDesarrollo.CalcularMetasProyecto(_proyectoActual, empleadosManager, espCeo);
                _estadoBarras = new EstadoBarrasDesarrollo();
                _estadoBarras.Reiniciar(metasFallback.metaDiseno, metasFallback.metaTecnologia);
            }

            // 1. Llenar barras de Diseño y Tecnología según producción real diaria del CEO + equipo
            SistemaBarrasDesarrollo.CalcularProduccionDiariaEquipo(
                _proyectoActual,
                empleadosManager,
                espCeo,
                out float prodDisDia,
                out float prodTechDia,
                out float multCalDis,
                out float multCalTech);

            _estadoBarras.AvanzarUnDia(
                prodDisDia,
                prodTechDia,
                multCalDis,
                multCalTech,
                out int ptsDisHoy,
                out int ptsTechHoy);

            if (ptsDisHoy > 0)
            {
                puntosDiseno += ptsDisHoy;
            }
            if (ptsTechHoy > 0)
            {
                puntosTecnologia += ptsTechHoy;
            }

            progresoPorcentaje = Mathf.Clamp(_estadoBarras.ProgresoGlobal01 * 100f, 0f, 100f);
            _proyectoActual.progresoDesarrollo01 = progresoPorcentaje / 100f;

            // Actualizar fase según tramo de progreso (los Parches se mantienen en Depuración QA de principio a fin)
            bool esContratoActivo = _proyectoActual.esContratoExterno;
            bool esParcheActivo = _proyectoActual.esActualizacionPostLanzamiento &&
                                  _proyectoActual.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion;
            if (esContratoActivo)
            {
                _diasRestantesPlazoContrato = Mathf.Max(0, _diasRestantesPlazoContrato - 1);
            }

            if (esParcheActivo || (esContratoActivo && (_estadoBarras.AmbasBarrasCompletas || progresoPorcentaje >= 65f)))
            {
                faseActual = FaseDesarrolloJuego.Fase3PulidoYQA;
            }
            else if (progresoPorcentaje < 35f)
            {
                faseActual = FaseDesarrolloJuego.Fase1PreProduccion;
            }
            else if (progresoPorcentaje < 70f)
            {
                faseActual = FaseDesarrolloJuego.Fase2Produccion;
            }
            else
            {
                faseActual = FaseDesarrolloJuego.Fase3PulidoYQA;
            }

            // 2. Generación progresiva de bugs + depuración diaria activa por CEO y equipo QA
            if (_estadoBugs != null)
            {
                float capCEO;
                float capEquipo;
                if (esParcheActivo || (esContratoActivo && _estadoBarras.AmbasBarrasCompletas))
                {
                    // Cuando las barras del contrato ya terminaron (o es un parche), todo el equipo caza los bugs restantes
                    SistemaPostLanzamiento.CalcularDepuracionDiariaParche(empleadosManager, espCeo, out capCEO, out capEquipo);
                }
                else if (esContratoActivo)
                {
                    capCEO = SistemaBugsYDepuracion.ObtenerCapacidadDepuracionDiariaCEO(faseActual, true, espCeo);
                    float multFaseTesters = SistemaBugsYDepuracion.ObtenerMultiplicadorFaseTesters(faseActual, true);
                    capEquipo = empleadosManager != null
                        ? empleadosManager.CalcularCapacidadDepuracionDiariaTesters(multFaseTesters)
                        : 0f;
                }
                else
                {
                    capCEO = SistemaBugsYDepuracion.ObtenerCapacidadDepuracionDiariaCEO(faseActual, false, espCeo);
                    float multFaseTesters = SistemaBugsYDepuracion.ObtenerMultiplicadorFaseTesters(faseActual);
                    capEquipo = empleadosManager != null
                        ? empleadosManager.CalcularCapacidadDepuracionDiariaTesters(multFaseTesters)
                        : 0f;
                }

                _estadoBugs.AvanzarUnDia(
                    progresoPorcentaje / 100f,
                    ref bugsActuales,
                    capCEO,
                    capEquipo,
                    out int bugsNuevosHoy,
                    out int bugsCorregidosHoy);

                if (bugsNuevosHoy > 0)
                {
                    OnBurbujaGenerada?.Invoke(TipoBurbuja.Bug, bugsNuevosHoy);
                }
                // Si el Modo Crunch está activo en desarrollo normal/DLC, el agotamiento introduce bugs extra en vivo
                if (!esParcheActivo && empleadosManager != null && empleadosManager.ModoCrunchActivo && progresoPorcentaje < 88f)
                {
                    if (UnityEngine.Random.value < 0.14f)
                    {
                        bugsActuales++;
                        OnBurbujaGenerada?.Invoke(TipoBurbuja.Bug, 1);
                    }
                }
                if (bugsCorregidosHoy > 0)
                {
                    OnBurbujaGenerada?.Invoke(TipoBurbuja.BugCorregido, bugsCorregidosHoy);
                }
            }

            // 3. Emitir burbujas visuales de Diseño / Tecnología a ritmo agradable sin saturar la pantalla
            _contadorDiasBurbuja++;
            int intervalo = Mathf.Max(1, diasPorBurbuja);
            if (_contadorDiasBurbuja >= intervalo && (ptsDisHoy > 0 || ptsTechHoy > 0))
            {
                _contadorDiasBurbuja = 0;
                if (ptsDisHoy > 0)
                {
                    OnBurbujaGenerada?.Invoke(TipoBurbuja.Diseno, Mathf.Clamp(ptsDisHoy, 1, 9));
                }
                if (ptsTechHoy > 0)
                {
                    OnBurbujaGenerada?.Invoke(TipoBurbuja.Tecnologia, Mathf.Clamp(ptsTechHoy, 1, 9));
                }
            }

            // 4. Control especial de contratos externos (fecha límite automática y 0 bugs para 100%)
            if (esContratoActivo)
            {
                bool barrasListas = _estadoBarras.AmbasBarrasCompletas || progresoPorcentaje >= 100f;
                if (barrasListas && bugsActuales <= 0)
                {
                    progresoPorcentaje = 100f;
                    _proyectoActual.progresoDesarrollo01 = 1f;
                    listoParaLanzar = true;
                    faseActual = FaseDesarrolloJuego.ListoParaLanzar;
                    if (studioHudController != null) studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, 1f);
                    OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
                    OnDesarrolloListoParaLanzar?.Invoke(_proyectoActual);
                    return;
                }

                if (_diasRestantesPlazoContrato <= 0)
                {
                    // Fecha límite alcanzada: entrega automática con el porcentaje alcanzado
                    EntregarContratoActual(entregadoPorVencimiento: true);
                    return;
                }

                if (studioHudController != null)
                {
                    studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, _proyectoActual.progresoDesarrollo01);
                }
                OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
                return;
            }

            // 4b. Finalizar exactamente al llenar ambas barras (Diseño 100% y Tecnología 100%)
            if (_estadoBarras.AmbasBarrasCompletas || progresoPorcentaje >= 100f)
            {
                progresoPorcentaje = 100f;
                _proyectoActual.progresoDesarrollo01 = 1f;
                listoParaLanzar = true;
                faseActual = FaseDesarrolloJuego.ListoParaLanzar;

                if (studioHudController != null)
                {
                    studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, 1f);
                }

                Debug.Log($"[DesarrolloJuegoManager] '{_proyectoActual.nombreVideojuego}' completó sus barras en {_diasTranscurridos} días (~{_diasTranscurridos / 30f:0.#} meses). ¡Listo para lanzar! (Diseño: {puntosDiseno}/{_estadoBarras.metaDiseno}, Tecnología: {puntosTecnologia}/{_estadoBarras.metaTecnologia}, Bugs: {bugsActuales}).");
                OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
                OnDesarrolloListoParaLanzar?.Invoke(_proyectoActual);
                return;
            }

            if (studioHudController != null)
            {
                studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, _proyectoActual.progresoDesarrollo01);
            }

            OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
        }

        private TipoBurbuja SeleccionarBurbujaPorFase(FaseDesarrolloJuego fase)
        {
            float r = UnityEngine.Random.value;

            switch (fase)
            {
                case FaseDesarrolloJuego.Fase1PreProduccion:
                    // Fase 1 (0–35%): genera más Diseño
                    if (r < 0.72f) return TipoBurbuja.Diseno;
                    return TipoBurbuja.Tecnologia;

                case FaseDesarrolloJuego.Fase2Produccion:
                    // Fase 2 (35–75%): Diseño y Tecnología (los Bugs se generan por mecánicas en SistemaBugsYDepuracion)
                    if (r < 0.48f) return TipoBurbuja.Diseno;
                    return TipoBurbuja.Tecnologia;

                case FaseDesarrolloJuego.Fase3PulidoYQA:
                    // Fase 3 (75–100%): Pulido técnico y de diseño (el CEO y Testers depuran bugs diariamente en paralelo)
                    if (r < 0.70f) return TipoBurbuja.Tecnologia;
                    return TipoBurbuja.Diseno;

                default:
                    return TipoBurbuja.Diseno;
            }
        }

        private float CalcularProbabilidadBugFase2()
        {
            // Base 20% en Fase 2; mitigado por Calidad Técnica (QA) y escalado por Sobrecarga de Mecánicas (Zona Amarilla / Roja)
            float reduccion = _proyectoActual != null
                ? Mathf.Clamp01(_proyectoActual.resumenCalidadTecnica.reduccionBugsPorcentaje / 100f)
                : 0f;

            float multSobrecarga = 1.0f;
            if (_proyectoActual != null)
            {
                var sc = SistemaResenasJuego.EvaluarSobrecargaMecanicas(
                    _proyectoActual.mecanicasSistemas,
                    _proyectoActual.idGenero,
                    _proyectoActual.idTematica,
                    _proyectoActual.escalaProduccion);
                multSobrecarga = sc.multiplicadorBugsDesarrollo;

                // Sobrecarga gráfica frente al hardware elegido (Amarillo / Rojo) incrementa el riesgo de bugs
                int anoBug = timeControlManager != null
                    ? timeControlManager.CurrentYear
                    : (_proyectoActual.anoLanzamiento >= 2000 ? _proyectoActual.anoLanzamiento : 2000);
                var resHw = PotenciaGraficaHardware.EvaluarProyectoCompleto(_proyectoActual, anoBug, consolasJuego);
                multSobrecarga *= resHw.multiplicadorBugsDesarrollo;

                // Madurez y optimización del Motor Gráfico seleccionado (v1.0: +35% bugs; Nv. 5: -45% bugs)
                if (!string.IsNullOrWhiteSpace(_proyectoActual.idMotorGrafico))
                {
                    multSobrecarga *= MotoresGraficos.ObtenerMultiplicadorBugs(_proyectoActual.nivelOptimizacionMotor);
                }
            }

            // Testers QA (Detección) reducen activamente la probabilidad de bugs en Fase 2
            float redTesters = empleadosManager != null ? empleadosManager.ObtenerReduccionBugsTesters01() : 0f;
            float probFinal = 0.20f * (1f - (reduccion * 0.65f)) * (1f - redTesters) * multSobrecarga;
            return Mathf.Clamp(probFinal, 0.025f, 0.52f);
        }

        /// <summary>
        /// Aplica el efecto del punto generado y dispara OnBurbujaGenerada para que BurbujasProgresoUI lo muestre.
        /// </summary>
        public void EmitirBurbuja(TipoBurbuja tipo, int cantidad = 1)
        {
            int cant = Mathf.Max(1, cantidad);

            switch (tipo)
            {
                case TipoBurbuja.Diseno:
                    if (empleadosManager != null)
                    {
                        float bonoDis = empleadosManager.ObtenerBonoDisenoDisenadores01();
                        if (bonoDis > 0f && UnityEngine.Random.value < bonoDis)
                        {
                            cant += 1;
                        }
                    }
                    puntosDiseno += cant;
                    break;

                case TipoBurbuja.Tecnologia:
                    if (_proyectoActual != null && !string.IsNullOrWhiteSpace(_proyectoActual.idMotorGrafico))
                    {
                        float bonoTech = MotoresGraficos.ObtenerBonoTecnologiaPorcentaje(_proyectoActual.nivelTecnologiasMotor) / 100f;
                        if (bonoTech > 0f && UnityEngine.Random.value < bonoTech)
                        {
                            cant += 1;
                        }
                    }
                    if (empleadosManager != null)
                    {
                        float bonoProg = empleadosManager.ObtenerBonoTecnologiaProgramadores01();
                        if (bonoProg > 0f && UnityEngine.Random.value < bonoProg)
                        {
                            cant += 1;
                        }
                    }
                    puntosTecnologia += cant;
                    break;

                case TipoBurbuja.Investigacion:
                    if (studioHudController != null)
                    {
                        studioHudController.SumarPuntosInvestigacion(cant);
                    }
                    break;

                case TipoBurbuja.Bug:
                    bugsActuales += cant;
                    break;

                case TipoBurbuja.BugCorregido:
                    bugsActuales = Mathf.Max(0, bugsActuales - cant);
                    break;
            }

            OnBurbujaGenerada?.Invoke(tipo, cant);
        }

        /// <summary>
        /// Regla flexible: delega el multiplicador por ciclo de consola a DatosConsola (fuente única).
        /// </summary>
        public static float ObtenerMultiplicadorVentasPorCiclo(EstadoCicloConsola estado) =>
            DatosConsola.ObtenerMultiplicadorVentasPorEstado(estado);

        public static float ObtenerMultiplicadorVentasPorCiclo(DatosConsola consola, FechaCalendario fechaActual) =>
            consola != null ? consola.ObtenerMultiplicadorVentasPorCiclo(fechaActual) : 1.0f;

        /// <summary>
        /// Evalúa en modo solo lectura qué consolas del proyecto actual están en Fin de Ciclo Próximo (-30%)
        /// o Retiradas (Último título, x0.330) en la fecha actual, para mostrar el modal de alerta pre-lanzamiento
        /// sin mutar todavía el estado del proyecto.
        /// </summary>
        public System.Collections.Generic.List<VideoJuegos.ResultadoLanzamientoConsola> ObtenerConsolasConPenalizacionAlLanzar(
            out string nombreJuego,
            out FechaCalendario fechaActual)
        {
            ResolverReferencias();
            var afectadas = new System.Collections.Generic.List<VideoJuegos.ResultadoLanzamientoConsola>();
            nombreJuego = _proyectoActual != null ? _proyectoActual.nombreVideojuego : "";
            fechaActual = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : (logicaVideoJuegos != null ? logicaVideoJuegos.FechaActualJuego : new FechaCalendario(1, 1, 2000));

            if (_proyectoActual == null || !listoParaLanzar)
            {
                return afectadas;
            }

            System.Collections.Generic.List<string> idsConsolas =
                (_proyectoActual.consolasConservadasAlIniciar != null && _proyectoActual.consolasConservadasAlIniciar.Count > 0)
                    ? _proyectoActual.consolasConservadasAlIniciar
                    : _proyectoActual.lanzamiento?.idsConsolasSeleccionadas;

            if (idsConsolas == null) return afectadas;

            for (int i = 0; i < idsConsolas.Count; i++)
            {
                DatosConsola consola = ConsolasJuego.ObtenerConsolaGlobalPorId(idsConsolas[i], consolasJuego);
                if (consola == null) continue;

                EstadoCicloConsola estado = consola.EvaluarEstadoEnFecha(fechaActual);
                bool esRetirada = estado == EstadoCicloConsola.Retirada;
                bool esFinDeCiclo = estado == EstadoCicloConsola.FinDeCicloProximo;
                if (!esRetirada && !esFinDeCiclo) continue;

                afectadas.Add(new VideoJuegos.ResultadoLanzamientoConsola
                {
                    idConsola = consola.idConsola,
                    nombreConsola = consola.nombreConsola,
                    nombreEmpresa = consola.nombreEmpresa,
                    estadoAlLanzar = estado,
                    finDeCicloProximo = esFinDeCiclo,
                    ultimoTituloConsola = esRetirada,
                    etiquetaEstado = esRetirada ? VideoJuegos.EtiquetaUltimoTituloConsola : VideoJuegos.EtiquetaFinDeCicloProximo,
                    multiplicadorVentasPorCiclo = consola.ObtenerMultiplicadorVentasPorCiclo(fechaActual)
                });
            }

            return afectadas;
        }

        /// <summary>
        /// Finaliza el desarrollo cuando el proyecto llegó al 100%, evalúa cada consola conservada
        /// contra la fecha actual (aplicando "Último título de la consola" y 0.330f solo a las retiradas),
        /// limpia el estado activo y dispara OnJuegoLanzado.
        /// </summary>
        public bool EntregarContratoActual(bool entregadoPorVencimiento)
        {
            if (_proyectoActual == null || !_proyectoActual.esContratoExterno) return false;
            ResolverReferencias();

            VideoJuegos.DatosProyectoVideojuego contratoProy = _proyectoActual;
            int disLogrado = _estadoBarras != null ? Mathf.RoundToInt(_estadoBarras.progresoDisenoAcum) : puntosDiseno;
            int techLograda = _estadoBarras != null ? Mathf.RoundToInt(_estadoBarras.progresoTecnologiaAcum) : puntosTecnologia;
            int bugsFin = bugsActuales;
            int diasUsados = _diasTranscurridos;

            enDesarrollo = false;
            listoParaLanzar = false;
            faseActual = FaseDesarrolloJuego.Inactivo;
            _proyectoActual = null;
            _diasRestantesPlazoContrato = 0;

            if (studioHudController != null)
            {
                studioHudController.SetNoActiveProject();
            }

            ContratosSoftware gestorContratos = FindAnyObjectByType<ContratosSoftware>(FindObjectsInactive.Include);
            if (gestorContratos == null) gestorContratos = gameObject.AddComponent<ContratosSoftware>();

            ResultadoEntregaContrato resultado = gestorContratos.EvaluarYAplicarEntregaContrato(
                contratoProy, disLogrado, techLograda, bugsFin, diasUsados, entregadoPorVencimiento);

            Debug.Log($"[DesarrolloJuegoManager] Contrato entregado ({resultado.porcentajeCumplimiento}%): {resultado.resumen}");
            OnProgresoActualizado?.Invoke(0f, faseActual);
            OnContratoEntregado?.Invoke(resultado);

            InterfazExclusividades uiContratos = FindAnyObjectByType<InterfazExclusividades>(FindObjectsInactive.Include);
            if (uiContratos == null) uiContratos = gameObject.AddComponent<InterfazExclusividades>();
            uiContratos.MostrarResultadoEntregaContrato(resultado);
            return true;
        }

        public bool LanzarJuegoActual()
        {
            if (_proyectoActual == null)
            {
                return false;
            }

            if (_proyectoActual.esContratoExterno)
            {
                if (!PuedeEntregarContratoManualmente) return false;
                return EntregarContratoActual(entregadoPorVencimiento: false);
            }

            if (!listoParaLanzar)
            {
                return false;
            }

            ResolverReferencias();

            VideoJuegos.DatosProyectoVideojuego lanzado = _proyectoActual;
            int disenoFinal = puntosDiseno;
            int techFinal = puntosTecnologia;
            int bugsFinal = bugsActuales;

            FechaCalendario fechaActual = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : (logicaVideoJuegos != null ? logicaVideoJuegos.FechaActualJuego : new FechaCalendario(1, 1, 2000));

            // Flujo dedicado para Actualizaciones Post-Lanzamiento (Parches, DLCs y Temporadas GaaS)
            if (lanzado.esActualizacionPostLanzamiento)
            {
                int bugsNuevosGenerados = _estadoBugs != null ? _estadoBugs.bugsYaGenerados : 0;

                lanzado.enDesarrollo = false;
                lanzado.finalizado = true;
                lanzado.progresoDesarrollo01 = 1f;
                lanzado.anoLanzamiento = fechaActual.ano;
                lanzado.bugsActualesEnVivo = bugsFinal;

                enDesarrollo = false;
                listoParaLanzar = false;
                faseActual = FaseDesarrolloJuego.Inactivo;
                _proyectoActual = null;

                if (studioHudController != null)
                {
                    studioHudController.SetNoActiveProject();
                }

                VentasMensualesJuego ventasPost = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
                Anuncios anunciosPost = FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
                ResultadoLanzamientoPost resPost = SistemaPostLanzamiento.FinalizarYLanzarActualizacion(
                    lanzado,
                    bugsFinal,
                    bugsNuevosGenerados,
                    fechaActual,
                    logicaVideoJuegos,
                    ventasPost,
                    studioHudController,
                    anunciosPost);

                Debug.Log($"[DesarrolloJuegoManager] ¡POST-LANZAMIENTO ({fechaActual})! {resPost.resumenNarrativo}");
                OnProgresoActualizado?.Invoke(0f, faseActual);
                OnJuegoLanzado?.Invoke(lanzado, disenoFinal, techFinal, bugsFinal);
                OnActualizacionPostLanzada?.Invoke(resPost);

                // Mostrar modal compacto de resultados post-lanzamiento
                InterfazActualizarJuegos uiPost = FindAnyObjectByType<InterfazActualizarJuegos>(FindObjectsInactive.Include);
                if (uiPost == null) uiPost = gameObject.AddComponent<InterfazActualizarJuegos>();
                uiPost.MostrarModalResultadoPostLanzamiento(resPost);
                return true;
            }

            lanzado.enDesarrollo = false;
            lanzado.finalizado = true;
            lanzado.progresoDesarrollo01 = 1f;
            lanzado.anoLanzamiento = fechaActual.ano;
            lanzado.bugsActualesEnVivo = bugsFinal;

            // Evaluar cada consola seleccionada contra la fecha actual del juego sin bloquear el lanzamiento
            System.Collections.Generic.List<VideoJuegos.ResultadoLanzamientoConsola> evalConsolas =
                VideoJuegos.EvaluarConsolasAlLanzar(lanzado, fechaActual, consolasJuego);

            // Evaluar Reseñas y Calidad (5 reglas de balance + 5 empresas de reseñas)
            Empresas contratoActivo = exclusividadManager != null
                ? exclusividadManager.ObtenerContratoActivoEnCartera()
                : null;
            HistorialEstudioResenas historial = logicaVideoJuegos != null
                ? logicaVideoJuegos.HistorialResenas
                : null;

            InformeResenasLanzamiento informe;
            if (lanzado.esPortConsola)
            {
                informe = SistemaPortsJuego.EvaluarLanzamientoPort(lanzado, bugsFinal, fechaActual, consolasJuego);
            }
            else
            {
                informe = SistemaResenasJuego.EvaluarProyectoTerminado(new ParametrosEvaluacionResena
                {
                    proyecto = lanzado,
                    puntosDiseno = disenoFinal,
                    puntosTecnologia = techFinal,
                    bugsActuales = bugsFinal,
                    anoActual = fechaActual.ano,
                    fechaLanzamiento = fechaActual,
                    cantidadEmpleados = 1 + (empleadosManager != null ? empleadosManager.TotalContratados : 0),
                    nivelQA = Mathf.Max(
                        lanzado.calidadTecnica != null ? (int)lanzado.calidadTecnica.nivelTestingQA : 0,
                        empleadosManager != null ? empleadosManager.ObtenerNivelQATesters() : 0),
                    historialEstudio = historial,
                    contratoExclusividadActivo = contratoActivo,
                    consolasJuego = consolasJuego
                });
            }

            _ultimoInformeResenas = informe;
            lanzado.calificacionFinal = informe.notaFinal;

            // Registrar lanzamiento en historial (solo juegos originales, para no contaminar Fatiga de Fórmula con Ports)
            if (historial != null && !lanzado.esPortConsola)
            {
                historial.RegistrarLanzamiento(
                    lanzado.nombreVideojuego,
                    lanzado.idGenero,
                    lanzado.idTematica,
                    fechaActual.ano,
                    lanzado.escalaProduccion,
                    informe.notaFinal,
                    disenoFinal + techFinal);
            }

            enDesarrollo = false;
            listoParaLanzar = false;
            faseActual = FaseDesarrolloJuego.Inactivo;
            _proyectoActual = null;

            if (studioHudController != null)
            {
                studioHudController.SetNoActiveProject();
            }

            string detalleCiclo = "";
            if (evalConsolas != null)
            {
                System.Collections.Generic.List<string> partes = new System.Collections.Generic.List<string>();
                for (int i = 0; i < evalConsolas.Count; i++)
                {
                    var r = evalConsolas[i];
                    if (r.ultimoTituloConsola || r.finDeCicloProximo)
                    {
                        partes.Add($"{r.nombreConsola} [{r.etiquetaEstado}, x{r.multiplicadorVentasPorCiclo:0.000}]");
                    }
                }
                if (partes.Count > 0)
                {
                    detalleCiclo = " | Ciclo consolas: " + string.Join(", ", partes);
                }
            }

            Debug.Log($"[DesarrolloJuegoManager] ¡JUEGO LANZADO ({fechaActual})! '{lanzado.nombreVideojuego}' — Nota Final: {informe.notaFinal}/100 ({SistemaFansEstudio.FormatearCategoria(informe.categoriaRecepcion)}) | Diseño: {disenoFinal} | Tecnología: {techFinal} | Bugs: {bugsFinal}.{detalleCiclo}");
            OnProgresoActualizado?.Invoke(0f, faseActual);
            OnResenasGeneradas?.Invoke(lanzado, informe);
            OnJuegoLanzado?.Invoke(lanzado, disenoFinal, techFinal, bugsFinal);

            // Abrir modal de reseñas; al confirmar/cerrar se ejecuta el flujo post-lanzamiento (ventas, fans, exclusividad)
            if (interfazResenas == null)
            {
                interfazResenas = gameObject.AddComponent<InterfazResenasLanzamiento>();
            }
            if (interfazResenas != null && isActiveAndEnabled)
            {
                interfazResenas.MostrarInformeResenas(informe, infConfirmado =>
                {
                    AplicarPostLanzamientoDeInforme(lanzado, infConfirmado);
                });
            }
            else
            {
                AplicarPostLanzamientoDeInforme(lanzado, informe);
            }

            return true;
        }

        /// <summary>
        /// Ejecuta el cierre post-lanzamiento al confirmar/cerrar el modal de reseñas:
        /// 1. Registra copias vendidas e ingresos estimados en el proyecto y en el capital del estudio.
        /// 2. Convierte copias vendidas en fans (o descuenta fans) mediante SistemaFansEstudio.
        /// 3. Evalúa el contrato de exclusividad activo en cartera contra la Nota Final.
        /// </summary>
        public void AplicarPostLanzamientoDeInforme(
            VideoJuegos.DatosProyectoVideojuego proyectoLanzado,
            InformeResenasLanzamiento informe)
        {
            if (proyectoLanzado == null || informe == null) return;
            ResolverReferencias();

            proyectoLanzado.calificacionFinal = informe.notaFinal;

            FechaCalendario fechaActual = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : (logicaVideoJuegos != null ? logicaVideoJuegos.FechaActualJuego : new FechaCalendario(1, 1, 2000));

            // 1. Registrar el juego en el ciclo de Ventas Mensuales (6 meses, -30% comisión).
            //    NO deposita todo el dinero de golpe: liquida el Mes 1 ahora y los Meses 2..6 al avanzar el calendario.
            VentasMensualesJuego ventasMensuales = FindAnyObjectByType<VentasMensualesJuego>(FindObjectsInactive.Include);
            if (ventasMensuales == null)
            {
                ventasMensuales = gameObject.AddComponent<VentasMensualesJuego>();
            }
            ventasMensuales.RegistrarJuegoLanzado(proyectoLanzado, informe, fechaActual);

            // 2. Conversión de ventas proyectadas a Fans Permanentes del Estudio
            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.RegistrarResultadoVentasEnFansEstudio(
                    proyectoLanzado,
                    informe.copiasVendidasEstimadas,
                    informe.notaFinal);
            }
            else if (studioHudController != null)
            {
                SistemaFansEstudio.AplicarAlFinalizarVentas(
                    studioHudController,
                    informe.copiasVendidasEstimadas,
                    informe.notaFinal,
                    proyectoLanzado.tipoProyecto);
            }

            // 3. Validación del contrato de exclusividad activo (solo para juegos nuevos) o registro de Port
            if (proyectoLanzado.esPortConsola)
            {
                SistemaPortsJuego.RegistrarPlataformasPorteadasEnOriginal(logicaVideoJuegos, proyectoLanzado);
                Anuncios gestorAnuncios = FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
                if (gestorAnuncios != null)
                {
                    string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                        ? studioHudController.CompanyName : "Tu Estudio";
                    gestorAnuncios.EmitirAnuncioPersonalizado(
                        $"port_lanzado_{proyectoLanzado.idProyecto}",
                        "LANZAMIENTO DE PORT",
                        $"{proyectoLanzado.nombreVideojuego} llega a nuevas plataformas",
                        $"{emp} lanzó oficialmente {proyectoLanzado.nombreVideojuego} ({proyectoLanzado.anosDiferenciaPort} año(s) tras su estreno original), logrando una nota media de {informe.notaFinal}/100.",
                        emp,
                        proyectoLanzado.nombreVideojuego,
                        fechaActual);
                }
            }
            else if (exclusividadManager != null)
            {
                Empresas contratoActivo = exclusividadManager.ObtenerContratoActivoEnCartera();
                if (contratoActivo != null)
                {
                    exclusividadManager.EvaluarResultadoContrato(
                        contratoActivo,
                        proyectoLanzado.nombreVideojuego,
                        informe.notaFinal);
                }
            }

            OnPostLanzamientoCompletado?.Invoke(proyectoLanzado, informe);
        }

        /// <summary>
        /// Detiene y descarta completamente el desarrollo en curso (ej. al volver al Menú Principal sin guardar),
        /// reiniciando todos los contadores, limpiando burbujas activas y ocultando la tarjeta del HUD.
        /// </summary>
        public void CancelarYReiniciarDesarrollo(bool limpiarTopHud = true)
        {
            ResolverReferencias();

            if (_proyectoActual != null)
            {
                _proyectoActual.enDesarrollo = false;
                _proyectoActual.progresoDesarrollo01 = 0f;
            }

            _proyectoActual = null;
            enDesarrollo = false;
            listoParaLanzar = false;
            faseActual = FaseDesarrolloJuego.Inactivo;
            puntosDiseno = 0;
            puntosTecnologia = 0;
            bugsActuales = 0;
            _estadoBugs?.Reiniciar(0);
            _estadoBarras?.Reiniciar(100, 100);
            progresoPorcentaje = 0f;
            semanasTotales = 0;
            _diasTotales = 1;
            _diasTranscurridos = 0;
            _contadorDiasBurbuja = 0;
            _diasRestantesPlazoContrato = 0;

            BurbujasProgresoUI burbujas = FindAnyObjectByType<BurbujasProgresoUI>(FindObjectsInactive.Include);
            if (burbujas != null)
            {
                burbujas.DetenerYLimpiarBurbujas();
            }

            if (interfazResenas != null)
            {
                interfazResenas.CerrarSinConfirmar();
            }

            if (limpiarTopHud && studioHudController != null)
            {
                studioHudController.SetNoActiveProject();
            }

            OnProgresoActualizado?.Invoke(0f, faseActual);
            OnDesarrolloCancelado?.Invoke();
        }

        /// <summary>
        /// Exporta una fotografía serializable del proyecto en desarrollo activo (o vacío si no hay ninguno).
        /// </summary>
        public DatosDesarrolloGuardado ExportarEstadoDesarrollo()
        {
            if ((!enDesarrollo && !listoParaLanzar) || _proyectoActual == null)
            {
                return new DatosDesarrolloGuardado
                {
                    tieneProyectoActivo = false
                };
            }

            _proyectoActual.enDesarrollo = true;
            _proyectoActual.finalizado = false;
            _proyectoActual.progresoDesarrollo01 = Mathf.Clamp01(progresoPorcentaje / 100f);

            return new DatosDesarrolloGuardado
            {
                tieneProyectoActivo = true,
                proyecto = _proyectoActual,
                enDesarrollo = enDesarrollo,
                listoParaLanzar = listoParaLanzar,
                faseActual = faseActual,
                puntosDiseno = puntosDiseno,
                puntosTecnologia = puntosTecnologia,
                bugsActuales = bugsActuales,
                progresoPorcentaje = progresoPorcentaje,
                semanasTotales = semanasTotales,
                diasTotales = _diasTotales,
                diasTranscurridos = _diasTranscurridos,
                contadorDiasBurbuja = _contadorDiasBurbuja,
                diasRestantesPlazoContrato = _diasRestantesPlazoContrato,
                estadoBugs = _estadoBugs != null ? _estadoBugs.Clonar() : new EstadoDepuracionBugs(),
                estadoBarras = _estadoBarras != null ? _estadoBarras.Clonar() : new EstadoBarrasDesarrollo()
            };
        }

        /// <summary>
        /// Restaura un proyecto en desarrollo previamente guardado, reconectando el calendario,
        /// las burbujas, el HUD superior y la tarjeta lateral PanelDesarrolloHUD sin cobrar de nuevo.
        /// </summary>
        public bool RestaurarDesarrolloDesdeGuardado(DatosDesarrolloGuardado datos)
        {
            ResolverReferencias();

            if (datos == null || !datos.tieneProyectoActivo || datos.proyecto == null)
            {
                return false;
            }

            AsegurarComponentesVisualesDesarrollo();

            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }

            _proyectoActual = datos.proyecto;

            if (_proyectoActual.consolasConservadasAlIniciar == null || _proyectoActual.consolasConservadasAlIniciar.Count == 0)
            {
                _proyectoActual.consolasConservadasAlIniciar = _proyectoActual.lanzamiento?.idsConsolasSeleccionadas != null
                    ? new System.Collections.Generic.List<string>(_proyectoActual.lanzamiento.idsConsolasSeleccionadas)
                    : new System.Collections.Generic.List<string>();
            }

            semanasTotales = Mathf.Max(1, datos.semanasTotales > 0 ? datos.semanasTotales : _proyectoActual.semanasTotalesEstimadas);
            _diasTotales = Mathf.Max(7, datos.diasTotales > 0 ? datos.diasTotales : semanasTotales * 7);
            _diasTranscurridos = Mathf.Clamp(datos.diasTranscurridos, 0, _diasTotales);
            _contadorDiasBurbuja = Mathf.Max(0, datos.contadorDiasBurbuja);
            _diasRestantesPlazoContrato = _proyectoActual.esContratoExterno
                ? Mathf.Max(1, datos.diasRestantesPlazoContrato > 0 ? datos.diasRestantesPlazoContrato : _proyectoActual.diasPlazoContrato)
                : 0;

            puntosDiseno = Mathf.Max(0, datos.puntosDiseno);
            puntosTecnologia = Mathf.Max(0, datos.puntosTecnologia);
            bugsActuales = Mathf.Max(0, datos.bugsActuales);
            progresoPorcentaje = Mathf.Clamp(datos.progresoPorcentaje, 0f, 100f);

            if (datos.estadoBugs != null && datos.estadoBugs.bugsTotalesProgramados > 0)
            {
                _estadoBugs = datos.estadoBugs.Clonar();
            }
            else
            {
                int anoRest = timeControlManager != null ? timeControlManager.CurrentYear : 2000;
                var cargaRest = SistemaBugsYDepuracion.CalcularCargaBugsProyecto(_proyectoActual, anoRest, consolasJuego, empleadosManager);
                _estadoBugs = new EstadoDepuracionBugs();
                _estadoBugs.Reiniciar(cargaRest.bugsTotalesEstimados);
                _estadoBugs.bugsYaGenerados = Mathf.Min(_estadoBugs.bugsTotalesProgramados, Mathf.RoundToInt(_estadoBugs.bugsTotalesProgramados * Mathf.Clamp01(progresoPorcentaje / 100f)));
            }

            if (datos.estadoBarras != null && datos.estadoBarras.metaDiseno > 0 && datos.estadoBarras.metaTecnologia > 0)
            {
                _estadoBarras = datos.estadoBarras.Clonar();
            }
            else
            {
                EspecialidadCEO espRest = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
                var metasRest = SistemaBarrasDesarrollo.CalcularMetasProyecto(_proyectoActual, empleadosManager, espRest);
                _estadoBarras = new EstadoBarrasDesarrollo();
                _estadoBarras.Reiniciar(metasRest.metaDiseno, metasRest.metaTecnologia);
                float r01 = Mathf.Clamp01(progresoPorcentaje / 100f);
                _estadoBarras.progresoDisenoAcum = metasRest.metaDiseno * r01;
                _estadoBarras.progresoTecnologiaAcum = metasRest.metaTecnologia * r01;
                _estadoBarras.acumuladorCalidadDiseno = puntosDiseno;
                _estadoBarras.acumuladorCalidadTecnologia = puntosTecnologia;
            }

            listoParaLanzar = datos.listoParaLanzar || progresoPorcentaje >= 100f;
            enDesarrollo = datos.enDesarrollo || listoParaLanzar;

            if (listoParaLanzar)
            {
                progresoPorcentaje = 100f;
                faseActual = FaseDesarrolloJuego.ListoParaLanzar;
            }
            else if (datos.faseActual != FaseDesarrolloJuego.Inactivo)
            {
                faseActual = datos.faseActual;
            }
            else if (progresoPorcentaje < 35f)
            {
                faseActual = FaseDesarrolloJuego.Fase1PreProduccion;
            }
            else if (progresoPorcentaje < 75f)
            {
                faseActual = FaseDesarrolloJuego.Fase2Produccion;
            }
            else
            {
                faseActual = FaseDesarrolloJuego.Fase3PulidoYQA;
            }

            _proyectoActual.enDesarrollo = true;
            _proyectoActual.finalizado = false;
            _proyectoActual.progresoDesarrollo01 = Mathf.Clamp01(progresoPorcentaje / 100f);

            if (studioHudController != null)
            {
                studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, _proyectoActual.progresoDesarrollo01);
            }

            Debug.Log($"[DesarrolloJuegoManager] Desarrollo restaurado desde guardado: '{_proyectoActual.nombreVideojuego}' ({progresoPorcentaje:0.#}%, {NombreFaseActual}, Diseño: {puntosDiseno}, Tecnología: {puntosTecnologia}, Bugs: {bugsActuales}).");

            OnDesarrolloIniciado?.Invoke(_proyectoActual);
            OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
            if (listoParaLanzar)
            {
                OnDesarrolloListoParaLanzar?.Invoke(_proyectoActual);
            }

            PanelDesarrolloHUD panelHud = FindAnyObjectByType<PanelDesarrolloHUD>(FindObjectsInactive.Include);
            if (panelHud != null)
            {
                panelHud.ActualizarVisibilidadYDatos();
            }

            return true;
        }
    }
}
