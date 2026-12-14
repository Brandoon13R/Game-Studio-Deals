using System;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoEventoCiberseguridad
    {
        RoboDinero = 0,
        AmenazaFiltracion = 1
    }

    [Serializable]
    public class DatosEventoCiberseguridadActivo
    {
        public TipoEventoCiberseguridad tipo;
        public FechaCalendario fecha;
        public string titulo = "";
        public string descripcion = "";

        // Datos para Robo de Dinero
        public long montoBaseObjetivoUSD = 0L;
        public long montoMitigadoPorSeguridadUSD = 0L;
        public long montoFinalPerdidoUSD = 0L;

        // Datos para Amenaza de Filtración (Booleano: Se filtra o NO se filtra)
        public string nombreJuegoObjetivo = "";
        public long rescateExigidoUSD = 0L;
        public float probabilidadBloquearSinPagar01 = 0.15f;
        public long posiblePerdidaDineroFiltracionUSD = 0L;
        public long posiblePerdidaFansFiltracion = 0L;

        // Resultado final resuelto
        public bool resuelto = false;
        public bool pagoRescate = false;
        public bool filtracionOcurrida = false;
        public string resumenResultado = "";
        public int cantidadIngenierosSeguridad = 0;
    }

    [Serializable]
    public class DatosPersistenciaCiberseguridad
    {
        public int ultimoMesEvaluadoCalendario = 0;
        public int ultimoMesEventoDisparado = 0;
        public int totalAtaquesRecibidos = 0;
        public int totalAtaquesBloqueados = 0;
        public long totalDineroRobadoUSD = 0L;
        public long totalDineroRescatePagadoUSD = 0L;
    }

    /// <summary>
    /// Controla los mini-eventos de Ciberseguridad conectados a los Ingenieros en Seguridad (Defensa y Respuesta):
    /// 1. Robo de Dinero: probabilidad anual balanceada (~50% base, reducida por Defensa de cada ingeniero);
    ///    cuando ocurre, la estadística de Respuesta reduce drásticamente el monto robado (ej. $20M -> $6M con 9 ingenieros).
    /// 2. Filtración con Rescate (Booleano: se filtra o no se filtra): amenaza exigiendo rescate (<= $50M según capital);
    ///    el jugador decide si paga o confía en su equipo de Ciberseguridad (Respuesta) para bloquearla.
    /// </summary>
    public class EventosCiberseguridad : MonoBehaviour
    {
        public const long MaxRescateFiltracionUSD = 50_000_000L;
        public const int MesesCooldownEntreEventos = 5;

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private Anuncios anunciosManager;

        [Header("Estadísticas y Cooldown")]
        [SerializeField] private DatosPersistenciaCiberseguridad estado = new DatosPersistenciaCiberseguridad();

        private DatosEventoCiberseguridadActivo _eventoPendiente;

        public DatosEventoCiberseguridadActivo EventoPendiente => _eventoPendiente;
        public DatosPersistenciaCiberseguridad Estado => estado ?? (estado = new DatosPersistenciaCiberseguridad());

        public event Action<DatosEventoCiberseguridadActivo> OnEventoCiberseguridadIniciado;
        public event Action<DatosEventoCiberseguridadActivo> OnEventoCiberseguridadResuelto;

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
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (anunciosManager == null) anunciosManager = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy) return;
            if (_eventoPendiente != null && !_eventoPendiente.resuelto) return;

            // Evaluar una vez al mes (el día 18 para no coincidir con nómina día 4 ni GOTY día 10 dic)
            if (day != 18) return;

            int indiceMes = year * 12 + month;
            if (Estado.ultimoMesEvaluadoCalendario >= indiceMes) return;
            Estado.ultimoMesEvaluadoCalendario = indiceMes;

            // Protección inicial en los primeros 6 meses de la partida
            if (year == 2000 && month <= 6) return;

            // Cooldown entre eventos para que nunca sea molesto ni spam
            if (Estado.ultimoMesEventoDisparado > 0 && (indiceMes - Estado.ultimoMesEventoDisparado) < MesesCooldownEntreEventos)
            {
                return;
            }

            EvaluarPosibleEventoMensual(new FechaCalendario(day, month, year), indiceMes);
        }

        private void EvaluarPosibleEventoMensual(FechaCalendario fecha, int indiceMes)
        {
            ResolverReferencias();
            long dineroActual = studioHudController != null ? studioHudController.CurrentMoneyMxn : 0L;
            if (dineroActual < 8_000_000L) return;

            int cantIng = empleadosManager != null ? empleadosManager.ContarEmpleadosPorRol(RolEmpleado.IngenieroSeguridad) : 0;
            float factorDefensa01 = empleadosManager != null ? empleadosManager.ObtenerFactorDefensaCiberseguridad01() : 0f;

            // Probabilidad base anual ~50% (Robo) + ~35% (Filtración si hay juego en desarrollo o capital alto)
            // Convertida a probabilidad mensual: ~5.6% base mensual de que ocurra un evento;
            // cada ingeniero de ciberseguridad + su Defensa reduce significativamente esta probabilidad (hasta -72% con 9 élite).
            float probBaseMensual = 0.056f;
            float probEfectiva = probBaseMensual * (1f - (factorDefensa01 * 0.72f));
            probEfectiva = Mathf.Clamp(probEfectiva, 0.012f, 0.065f);

            if (UnityEngine.Random.value > probEfectiva)
            {
                return;
            }

            Estado.ultimoMesEventoDisparado = indiceMes;
            Estado.totalAtaquesRecibidos++;

            bool hayJuegoEnDesarrollo = desarrolloManager != null && desarrolloManager.EnDesarrollo && desarrolloManager.ProyectoActual != null;
            bool esFiltracion = hayJuegoEnDesarrollo
                ? UnityEngine.Random.value < 0.55f
                : (dineroActual >= 25_000_000L && UnityEngine.Random.value < 0.35f);

            if (esFiltracion)
            {
                DispararEventoAmenazaFiltracion(fecha, dineroActual, cantIng);
            }
            else
            {
                DispararEventoRoboDinero(fecha, dineroActual, cantIng);
            }
        }

        private void DispararEventoRoboDinero(FechaCalendario fecha, long dineroActual, int cantIng)
        {
            float factorRespuesta01 = empleadosManager != null ? empleadosManager.ObtenerFactorRespuestaCiberseguridad01() : 0f;

            // Monto objetivo balanceado: entre 8% y 16% del dinero disponible (mín. $2M, máx. $25M)
            float porcentajeBase = UnityEngine.Random.Range(0.08f, 0.16f);
            long objetivoBruto = (long)Math.Round((dineroActual * porcentajeBase) / 100_000d) * 100_000L;
            objetivoBruto = Math.Max(2_000_000L, Math.Min(25_000_000L, objetivoBruto));
            objetivoBruto = Math.Min(objetivoBruto, Math.Max(1_000_000L, dineroActual / 2L));

            // Respuesta de los ingenieros reduce el monto robado hasta un 72% (ej. $20M -> $5.6M con 9 ingenieros top)
            float porcentajeMitigacion = Mathf.Clamp(factorRespuesta01 * 0.72f, 0f, 0.72f);
            long mitigado = (long)Math.Round((objetivoBruto * porcentajeMitigacion) / 50_000d) * 50_000L;
            long perdidaFinal = Math.Max(500_000L, objetivoBruto - mitigado);

            // Descontar inmediatamente del saldo del estudio
            long descontadoReal = studioHudController != null
                ? studioHudController.DescontarDineroObligatorio(perdidaFinal)
                : perdidaFinal;

            Estado.totalDineroRobadoUSD += descontadoReal;

            string detalleSeguridad = cantIng > 0
                ? $"Tus {cantIng} ingeniero(s) en Ciberseguridad reaccionaron a tiempo y lograron frenar ${mitigado:N0} USD ({porcentajeMitigacion * 100f:0}% del ataque)."
                : "No cuentas con ingenieros en Ciberseguridad para contener el robo. Abre la oficina de Ciberseguridad en Plantas.";

            _eventoPendiente = new DatosEventoCiberseguridadActivo
            {
                tipo = TipoEventoCiberseguridad.RoboDinero,
                fecha = fecha,
                titulo = "ALERTA DE CIBERSEGURIDAD: ROBO DE FONDOS",
                descripcion = $"Un grupo de atacantes vulneró las cuentas operativas del estudio intentando desviar ${objetivoBruto:N0} USD.\n\n{detalleSeguridad}",
                montoBaseObjetivoUSD = objetivoBruto,
                montoMitigadoPorSeguridadUSD = mitigado,
                montoFinalPerdidoUSD = descontadoReal,
                cantidadIngenierosSeguridad = cantIng,
                resuelto = true,
                resumenResultado = $"Pérdida neta tras respuesta de seguridad: -${descontadoReal:N0} USD."
            };

            EmitirNoticiaCiberseguridad(
                $"cyber_robo_{fecha.ano}_{fecha.mes}_{Estado.totalAtaquesRecibidos}",
                "CIBERSEGURIDAD",
                "Intento de intrusión financiera en tu estudio",
                $"Un ciberataque financiero logró sustraer ${descontadoReal:N0} USD de tu estudio" +
                (mitigado > 0L ? $" (tus ingenieros salvaron ${mitigado:N0} USD)." : "."),
                fecha);

            OnEventoCiberseguridadIniciado?.Invoke(_eventoPendiente);
        }

        private void DispararEventoAmenazaFiltracion(FechaCalendario fecha, long dineroActual, int cantIng)
        {
            float factorRespuesta01 = empleadosManager != null ? empleadosManager.ObtenerFactorRespuestaCiberseguridad01() : 0f;

            string nombreObjetivo = (desarrolloManager != null && desarrolloManager.EnDesarrollo && desarrolloManager.ProyectoActual != null)
                ? desarrolloManager.ProyectoActual.nombreVideojuego
                : "tu próximo proyecto secreto";

            // Rescate siempre <= $50M y adaptado al capital real del jugador (entre 14% y 26% del dinero, mín. $2M)
            float pctRescate = UnityEngine.Random.Range(0.14f, 0.26f);
            long rescate = (long)Math.Round((dineroActual * pctRescate) / 250_000d) * 250_000L;
            rescate = Math.Max(2_000_000L, Math.Min(MaxRescateFiltracionUSD, rescate));
            rescate = Math.Min(rescate, Math.Max(2_000_000L, (long)(dineroActual * 0.45d)));

            // Si no se paga, la probabilidad de BLOQUEAR la filtración depende de Respuesta (15% sin equipo -> hasta 88% con 9 ingenieros élite)
            float probBloquear = Mathf.Clamp(0.15f + (factorRespuesta01 * 0.73f), 0.15f, 0.88f);

            long perdidaSiFiltraUSD = Math.Max(1_500_000L, (long)(rescate * 0.65d));
            long fansActuales = studioHudController != null ? studioHudController.FansTotalesEstudio : 0L;
            long perdidaSiFiltraFans = fansActuales > 0L
                ? Math.Max(2_000L, (long)Math.Round(fansActuales * UnityEngine.Random.Range(0.08f, 0.14f)))
                : 0L;

            _eventoPendiente = new DatosEventoCiberseguridadActivo
            {
                tipo = TipoEventoCiberseguridad.AmenazaFiltracion,
                fecha = fecha,
                titulo = "AMENAZA DE FILTRACIÓN Y EXTORSIÓN",
                descripcion = $"Un grupo de hackers afirma tener archivos internos de '{nombreObjetivo}' y amenaza con filtrarlo públicamente en internet.\n\nExigen un rescate de ${rescate:N0} USD para destruir los datos. Si te niegas a pagar, tus {cantIng} ingeniero(s) en Ciberseguridad intentarán rastrear y frenar la filtración.",
                nombreJuegoObjetivo = nombreObjetivo,
                rescateExigidoUSD = rescate,
                probabilidadBloquearSinPagar01 = probBloquear,
                posiblePerdidaDineroFiltracionUSD = perdidaSiFiltraUSD,
                posiblePerdidaFansFiltracion = perdidaSiFiltraFans,
                cantidadIngenierosSeguridad = cantIng,
                resuelto = false
            };

            OnEventoCiberseguridadIniciado?.Invoke(_eventoPendiente);
        }

        /// <summary>
        /// Opción 1 del evento de Filtración: pagar el rescate para evitar el 100% de la filtración.
        /// </summary>
        public bool ResolverFiltracionPagandoRescate(out string mensajeResultado)
        {
            if (_eventoPendiente == null || _eventoPendiente.tipo != TipoEventoCiberseguridad.AmenazaFiltracion || _eventoPendiente.resuelto)
            {
                mensajeResultado = "No hay amenaza de filtración pendiente.";
                return false;
            }

            long monto = _eventoPendiente.rescateExigidoUSD;
            if (studioHudController != null && !studioHudController.TrySpendMoney(monto))
            {
                mensajeResultado = $"No tienes suficientes fondos para pagar ${monto:N0} USD. Deberás confiar en tu equipo de seguridad.";
                return false;
            }

            Estado.totalDineroRescatePagadoUSD += monto;
            _eventoPendiente.resuelto = true;
            _eventoPendiente.pagoRescate = true;
            _eventoPendiente.filtracionOcurrida = false;
            _eventoPendiente.montoFinalPerdidoUSD = monto;
            _eventoPendiente.resumenResultado = $"Pagaste ${monto:N0} USD de rescate. Los hackers eliminaron la copia y '{_eventoPendiente.nombreJuegoObjetivo}' NO fue filtrado.";
            mensajeResultado = _eventoPendiente.resumenResultado;

            OnEventoCiberseguridadResuelto?.Invoke(_eventoPendiente);
            return true;
        }

        /// <summary>
        /// Opción 2 del evento de Filtración: NO pagar y confiar en el equipo de Ciberseguridad (booleano: se filtra o se bloquea).
        /// </summary>
        public bool ResolverFiltracionSinPagar(out string mensajeResultado)
        {
            if (_eventoPendiente == null || _eventoPendiente.tipo != TipoEventoCiberseguridad.AmenazaFiltracion || _eventoPendiente.resuelto)
            {
                mensajeResultado = "No hay amenaza de filtración pendiente.";
                return false;
            }

            bool bloqueada = UnityEngine.Random.value <= _eventoPendiente.probabilidadBloquearSinPagar01;
            _eventoPendiente.resuelto = true;
            _eventoPendiente.pagoRescate = false;
            _eventoPendiente.filtracionOcurrida = !bloqueada;

            if (bloqueada)
            {
                Estado.totalAtaquesBloqueados++;
                _eventoPendiente.montoFinalPerdidoUSD = 0L;
                _eventoPendiente.resumenResultado =
                    $"¡FILTRACIÓN BLOQUEADA! Tu equipo de Ciberseguridad ({_eventoPendiente.cantidadIngenierosSeguridad} ingenieros) neutralizó la amenaza. No se filtró '{_eventoPendiente.nombreJuegoObjetivo}', perdiste $0 USD y 0 fans.";

                EmitirNoticiaCiberseguridad(
                    $"cyber_bloqueo_{_eventoPendiente.fecha.ano}_{_eventoPendiente.fecha.mes}_{Estado.totalAtaquesRecibidos}",
                    "CIBERSEGURIDAD",
                    "Intento de filtración neutralizado",
                    $"El equipo de Ciberseguridad de tu estudio frenó una extorsión que amenazaba con filtrar '{_eventoPendiente.nombreJuegoObjetivo}'.",
                    _eventoPendiente.fecha);
            }
            else
            {
                long dineroPerdido = studioHudController != null
                    ? studioHudController.DescontarDineroObligatorio(_eventoPendiente.posiblePerdidaDineroFiltracionUSD)
                    : _eventoPendiente.posiblePerdidaDineroFiltracionUSD;

                if (studioHudController != null && _eventoPendiente.posiblePerdidaFansFiltracion > 0L)
                {
                    studioHudController.SumarFansEstudio(-_eventoPendiente.posiblePerdidaFansFiltracion);
                }

                // Si hay un juego en desarrollo, reducir ligeramente su Hype por el spoiler masivo
                if (desarrolloManager != null && desarrolloManager.EnDesarrollo && desarrolloManager.ProyectoActual != null)
                {
                    desarrolloManager.ProyectoActual.porcentajeHypeProyecto = Mathf.Max(5f, desarrolloManager.ProyectoActual.porcentajeHypeProyecto - 14f);
                }

                Estado.totalDineroRobadoUSD += dineroPerdido;
                _eventoPendiente.montoFinalPerdidoUSD = dineroPerdido;
                _eventoPendiente.resumenResultado =
                    $"¡FILTRACIÓN CONFIRMADA! Los atacantes publicaron material de '{_eventoPendiente.nombreJuegoObjetivo}'.\nImpacto: -${dineroPerdido:N0} USD en daños y contención" +
                    (_eventoPendiente.posiblePerdidaFansFiltracion > 0L ? $" • -{SistemaHype.FormatearFansCorto(_eventoPendiente.posiblePerdidaFansFiltracion)} fans del estudio." : ".");

                EmitirNoticiaCiberseguridad(
                    $"cyber_leak_{_eventoPendiente.fecha.ano}_{_eventoPendiente.fecha.mes}_{Estado.totalAtaquesRecibidos}",
                    "FILTRACIÓN MASIVA",
                    $"Se filtra material de {_eventoPendiente.nombreJuegoObjetivo}",
                    $"Una brecha de seguridad provocó la filtración pública de '{_eventoPendiente.nombreJuegoObjetivo}', causando pérdidas de ${dineroPerdido:N0} USD y golpeando la confianza de los fans.",
                    _eventoPendiente.fecha);
            }

            mensajeResultado = _eventoPendiente.resumenResultado;
            OnEventoCiberseguridadResuelto?.Invoke(_eventoPendiente);
            return true;
        }

        public void LimpiarEventoPendienteSiResuelto()
        {
            if (_eventoPendiente != null && _eventoPendiente.resuelto)
            {
                _eventoPendiente = null;
            }
        }

        private void EmitirNoticiaCiberseguridad(string id, string categoria, string titular, string mensaje, FechaCalendario fecha)
        {
            if (anunciosManager == null) return;
            string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName : "Tu Estudio";
            anunciosManager.EmitirAnuncioPersonalizado(id, categoria, titular, mensaje, emp, titular, fecha);
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO
        // =====================================================================

        public DatosPersistenciaCiberseguridad ExportarDatos()
        {
            return new DatosPersistenciaCiberseguridad
            {
                ultimoMesEvaluadoCalendario = Estado.ultimoMesEvaluadoCalendario,
                ultimoMesEventoDisparado = Estado.ultimoMesEventoDisparado,
                totalAtaquesRecibidos = Estado.totalAtaquesRecibidos,
                totalAtaquesBloqueados = Estado.totalAtaquesBloqueados,
                totalDineroRobadoUSD = Estado.totalDineroRobadoUSD,
                totalDineroRescatePagadoUSD = Estado.totalDineroRescatePagadoUSD
            };
        }

        public void ImportarDatos(DatosPersistenciaCiberseguridad datos)
        {
            _eventoPendiente = null;
            estado = datos != null
                ? new DatosPersistenciaCiberseguridad
                {
                    ultimoMesEvaluadoCalendario = datos.ultimoMesEvaluadoCalendario,
                    ultimoMesEventoDisparado = datos.ultimoMesEventoDisparado,
                    totalAtaquesRecibidos = datos.totalAtaquesRecibidos,
                    totalAtaquesBloqueados = datos.totalAtaquesBloqueados,
                    totalDineroRobadoUSD = datos.totalDineroRobadoUSD,
                    totalDineroRescatePagadoUSD = datos.totalDineroRescatePagadoUSD
                }
                : new DatosPersistenciaCiberseguridad();
        }

        public void ReiniciarParaNuevaPartida()
        {
            _eventoPendiente = null;
            estado = new DatosPersistenciaCiberseguridad();
        }
    }
}
