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
        private int _diasTotales = 1;
        private int _diasTranscurridos = 0;
        private int _contadorDiasBurbuja = 0;

        public VideoJuegos.DatosProyectoVideojuego ProyectoActual => _proyectoActual;
        public bool EnDesarrollo => enDesarrollo;
        public bool ListoParaLanzar => listoParaLanzar;
        public FaseDesarrolloJuego FaseActual => faseActual;
        public int PuntosDiseno => puntosDiseno;
        public int PuntosTecnologia => puntosTecnologia;
        public int BugsActuales => bugsActuales;
        public float ProgresoPorcentaje => progresoPorcentaje;
        public int SemanasTotales => semanasTotales;
        public int SemanasRestantes => (!enDesarrollo && !listoParaLanzar)
            ? 0
            : Mathf.CeilToInt(Mathf.Max(0f, (1f - (progresoPorcentaje / 100f)) * semanasTotales));
        public float PorcentajeHypeProyecto => _proyectoActual != null ? _proyectoActual.porcentajeHypeProyecto : 0f;
        public long FansEsperandoProyecto => _proyectoActual != null ? _proyectoActual.fansEsperandoProyecto : 0L;

        public string NombreFaseActual => faseActual switch
        {
            FaseDesarrolloJuego.Fase1PreProduccion => "Fase 1: Pre-producción",
            FaseDesarrolloJuego.Fase2Produccion    => "Fase 2: Producción",
            FaseDesarrolloJuego.Fase3PulidoYQA     => "Fase 3: Pulido y QA",
            FaseDesarrolloJuego.ListoParaLanzar    => "¡Listo para Lanzar!",
            _                                      => "Sin proyecto"
        };

        public event Action<VideoJuegos.DatosProyectoVideojuego> OnDesarrolloIniciado;
        public event Action<TipoBurbuja, int> OnBurbujaGenerada;
        public event Action<float, FaseDesarrolloJuego> OnProgresoActualizado;
        public event Action<VideoJuegos.DatosProyectoVideojuego> OnDesarrolloListoParaLanzar;
        public event Action<VideoJuegos.DatosProyectoVideojuego, int, int, int> OnJuegoLanzado;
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
            bugsActuales = 0;
            progresoPorcentaje = 0f;

            semanasTotales = Mathf.Max(1, proyecto.semanasTotalesEstimadas);
            _diasTotales = Mathf.Max(7, semanasTotales * 7);
            _diasTranscurridos = 0;
            _contadorDiasBurbuja = 0;

            enDesarrollo = true;
            listoParaLanzar = false;
            faseActual = FaseDesarrolloJuego.Fase1PreProduccion;

            _proyectoActual.enDesarrollo = true;
            _proyectoActual.finalizado = false;
            _proyectoActual.progresoDesarrollo01 = 0f;

            if (studioHudController != null)
            {
                studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, 0f);
            }

            mensajeError = "";
            Debug.Log($"[DesarrolloJuegoManager] Desarrollo iniciado: '{_proyectoActual.nombreVideojuego}' ({semanasTotales} sem., costo ${costoInicialUSD:N0} USD, Hype {_proyectoActual.porcentajeHypeProyecto:0}%).");
            OnDesarrolloIniciado?.Invoke(_proyectoActual);
            OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
            return true;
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

        /// <summary>
        /// Avanza un día de calendario del desarrollo activo (también útil para pruebas o simulaciones rápidas).
        /// </summary>
        public void AvanzarUnDiaDeDesarrollo()
        {
            if (!enDesarrollo || listoParaLanzar || _proyectoActual == null)
            {
                return;
            }

            _diasTranscurridos++;
            progresoPorcentaje = Mathf.Clamp((_diasTranscurridos / (float)_diasTotales) * 100f, 0f, 100f);
            _proyectoActual.progresoDesarrollo01 = progresoPorcentaje / 100f;

            if (progresoPorcentaje >= 100f)
            {
                progresoPorcentaje = 100f;
                listoParaLanzar = true;
                faseActual = FaseDesarrolloJuego.ListoParaLanzar;

                if (studioHudController != null)
                {
                    studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, 1f);
                }

                Debug.Log($"[DesarrolloJuegoManager] '{_proyectoActual.nombreVideojuego}' llegó al 100%. ¡Listo para lanzar! (Diseño: {puntosDiseno}, Tecnología: {puntosTecnologia}, Bugs: {bugsActuales}).");
                OnProgresoActualizado?.Invoke(progresoPorcentaje, faseActual);
                OnDesarrolloListoParaLanzar?.Invoke(_proyectoActual);
                return;
            }

            // Actualizar fase según tramo de progreso
            if (progresoPorcentaje < 35f)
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

            if (studioHudController != null)
            {
                studioHudController.SetActiveProject(_proyectoActual.nombreVideojuego, _proyectoActual.progresoDesarrollo01);
            }

            // Emitir burbujas según ritmo configurado
            _contadorDiasBurbuja++;
            int intervalo = Mathf.Max(1, diasPorBurbuja);
            if (_contadorDiasBurbuja >= intervalo)
            {
                _contadorDiasBurbuja = 0;
                TipoBurbuja tipo = SeleccionarBurbujaPorFase(faseActual);
                EmitirBurbuja(tipo, 1);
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
                    if (r < 0.65f) return TipoBurbuja.Diseno;
                    if (r < 0.85f) return TipoBurbuja.Tecnologia;
                    return TipoBurbuja.Investigacion;

                case FaseDesarrolloJuego.Fase2Produccion:
                    // Fase 2 (35–75%): Diseño, Tecnología y algunos Bugs (mitigados por QA)
                    float probBug = CalcularProbabilidadBugFase2();
                    if (r < probBug) return TipoBurbuja.Bug;
                    float rem = (r - probBug) / Mathf.Max(0.01f, 1f - probBug);
                    if (rem < 0.42f) return TipoBurbuja.Diseno;
                    if (rem < 0.88f) return TipoBurbuja.Tecnologia;
                    return TipoBurbuja.Investigacion;

                case FaseDesarrolloJuego.Fase3PulidoYQA:
                    // Fase 3 (75–100%): Tecnología, PTS y burbujas de corrección que restan Bugs
                    if (bugsActuales > 0 && r < 0.38f) return TipoBurbuja.BugCorregido;
                    if (r < 0.68f) return TipoBurbuja.Tecnologia;
                    if (r < 0.90f) return TipoBurbuja.Investigacion;
                    return TipoBurbuja.Diseno;

                default:
                    return TipoBurbuja.Diseno;
            }
        }

        private float CalcularProbabilidadBugFase2()
        {
            // Base 20% en Fase 2; se reduce según la reducción de bugs de Calidad Técnica (QA)
            float reduccion = _proyectoActual != null
                ? Mathf.Clamp01(_proyectoActual.resumenCalidadTecnica.reduccionBugsPorcentaje / 100f)
                : 0f;
            return Mathf.Clamp(0.20f * (1f - (reduccion * 0.65f)), 0.05f, 0.22f);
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
                    puntosDiseno += cant;
                    break;

                case TipoBurbuja.Tecnologia:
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
        /// Regla flexible: multiplicador de ventas por ciclo de consola (0.330f si ya está retirada; 1.0f si sigue activa).
        /// </summary>
        public static float ObtenerMultiplicadorVentasPorCiclo(EstadoCicloConsola estado)
        {
            return VideoJuegos.ObtenerMultiplicadorVentasPorCiclo(estado);
        }

        public static float ObtenerMultiplicadorVentasPorCiclo(DatosConsola consola, FechaCalendario fechaActual)
        {
            return VideoJuegos.ObtenerMultiplicadorVentasPorCiclo(consola, fechaActual);
        }

        /// <summary>
        /// Finaliza el desarrollo cuando el proyecto llegó al 100%, evalúa cada consola conservada
        /// contra la fecha actual (aplicando "Último título de la consola" y 0.330f solo a las retiradas),
        /// limpia el estado activo y dispara OnJuegoLanzado.
        /// </summary>
        public bool LanzarJuegoActual()
        {
            if (_proyectoActual == null || !listoParaLanzar)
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

            lanzado.enDesarrollo = false;
            lanzado.finalizado = true;
            lanzado.progresoDesarrollo01 = 1f;
            lanzado.anoLanzamiento = fechaActual.ano;

            // Evaluar cada consola seleccionada contra la fecha actual del juego sin bloquear el lanzamiento
            System.Collections.Generic.List<VideoJuegos.ResultadoLanzamientoConsola> evalConsolas =
                VideoJuegos.EvaluarConsolasAlLanzar(lanzado, fechaActual, consolasJuego);

            enDesarrollo = false;
            listoParaLanzar = false;
            faseActual = FaseDesarrolloJuego.Inactivo;
            _proyectoActual = null;

            if (studioHudController != null)
            {
                studioHudController.SetNoActiveProject();
            }

            string detalleRetiradas = "";
            if (lanzado.ultimoTituloConsola && evalConsolas != null)
            {
                System.Collections.Generic.List<string> partes = new System.Collections.Generic.List<string>();
                for (int i = 0; i < evalConsolas.Count; i++)
                {
                    var r = evalConsolas[i];
                    if (r.ultimoTituloConsola)
                    {
                        partes.Add($"{r.nombreConsola} [{r.etiquetaEstado}, x{r.multiplicadorVentasPorCiclo:0.000}]");
                    }
                }
                if (partes.Count > 0)
                {
                    detalleRetiradas = " | Retiradas durante desarrollo: " + string.Join(", ", partes);
                }
            }

            Debug.Log($"[DesarrolloJuegoManager] ¡JUEGO LANZADO ({fechaActual})! '{lanzado.nombreVideojuego}' — Diseño: {disenoFinal} | Tecnología: {techFinal} | Bugs: {bugsFinal} | Hype: {lanzado.porcentajeHypeProyecto:0}%.{detalleRetiradas}");
            OnProgresoActualizado?.Invoke(0f, faseActual);
            OnJuegoLanzado?.Invoke(lanzado, disenoFinal, techFinal, bugsFinal);
            return true;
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
            progresoPorcentaje = 0f;
            semanasTotales = 0;
            _diasTotales = 1;
            _diasTranscurridos = 0;
            _contadorDiasBurbuja = 0;

            BurbujasProgresoUI burbujas = FindAnyObjectByType<BurbujasProgresoUI>(FindObjectsInactive.Include);
            if (burbujas != null)
            {
                burbujas.DetenerYLimpiarBurbujas();
            }

            if (limpiarTopHud && studioHudController != null)
            {
                studioHudController.SetNoActiveProject();
            }

            OnProgresoActualizado?.Invoke(0f, faseActual);
            OnDesarrolloCancelado?.Invoke();
        }
    }
}
