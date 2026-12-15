using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Modelo serializable que representa el ciclo vivo de ventas mensuales de un videojuego
    /// durante toda la vida útil de sus consolas/plataformas (Estreno M1–M6 + Cola Larga),
    /// con progreso diario dinámico para la gráfica animada, parches y ofertas.
    /// </summary>
    [Serializable]
    public class CicloVentasActivo
    {
        public string idJuego = "";
        public string nombreJuego = "";
        public int mesActual = 0; // 1..N (Estreno 1..6, luego Cola Larga hasta retiro de plataformas)
        public int notaFinal = 70;
        public EscalaProduccion escalaProduccion = EscalaProduccion.Indie;
        public int bugsRestantes = 0;

        public long ventasTotalesProyectadas = 0L;
        public long preReservasBase = 0L;
        public long ventasMes1Base = 1L;

        public long ventasUltimoMes = 0L;
        public long ingresosNetosUltimoMes = 0L;
        public long ventasAcumuladas = 0L;
        public long ingresosNetosAcumulados = 0L;
        public long comisionPlataformaAcumulada = 0L;
        public float porcentajeRegaliaMotor = 0f;
        public long regaliasMotorAcumuladas = 0L;

        public float precioVenta = 30f;
        public float multiplicadorImpulsoPendiente = 0f;
        public int ultimoMesLiquidadoCalendario = 0; // ano * 12 + mes
        public bool finalizado = false;

        // Plataformas vinculadas para controlar la vida útil real de las ventas
        public List<string> idsConsolas = new List<string>();
        public bool tienePC = false;
        public bool tieneIOS = false;
        public bool tieneAndroid = false;
        public int consolasActivasUltimoCheck = 0;
        public string etiquetaEstadoCiclo = "Estreno";

        // Progreso dinámico día a día dentro del mes en curso (para gráfica animada)
        public long objetivoCopiasMesActual = 0L;
        public long copiasEntregadasMesActual = 0L;
        public long netoEntregadoMesActual = 0L;
        public int diasMetaMesActual = 30;
        public int diaInicioMesActual = 1;
        public int ultimoDiaProcesado = 0;
        public float progresoMes01 = 0f;

        // Parches post-lanzamiento y Ofertas temporales
        public int parchesAplicados = 0;
        public int ultimoMesParche = -10;
        public int porcentajeOfertaActiva = 0; // 0 = precio normal, ej. 35 = -35% este mes
        public int ultimoMesOferta = -10;

        /// <summary>
        /// Índice relativo de ventas por mes para la gráfica (Mes 1 completo = 100; puede superar 100 con impulsos).
        /// </summary>
        public List<float> historialCurva = new List<float>();
        public List<long> historialCopiasMensuales = new List<long>();
        public List<long> historialIngresosNetosMensuales = new List<long>();
    }

    /// <summary>
    /// Contenedor serializable para persistir los ciclos activos de ventas mensuales en el guardado de partida.
    /// </summary>
    [Serializable]
    public class DatosPersistenciaVentasMensuales
    {
        public List<CicloVentasActivo> ciclosActivos = new List<CicloVentasActivo>();
    }

    /// <summary>
    /// Gestor POO de Ventas Mensuales Dinámicas durante toda la vida útil de las consolas:
    /// - Estreno (Meses 1–6): curva principal (45%, 25%, 15%, 8%, 4%, 3% + pre-reservas), −30% comisión.
    /// - Cola Larga (Mes 7+): sigue generando ventas mensuales mientras al menos una consola del juego siga viva
    ///   (o PC/Móvil dentro de su ciclo de catálogo), cerrando cuando todas sus consolas se retiran del mercado.
    /// - Progreso diario vivo: cada día del calendario hace crecer progresivamente la barra del mes actual
    ///   desde 0 hasta su cuota mensual asignada (y entrega el ingreso neto día a día).
    /// - Acciones post-lanzamiento: Parches (limpian bugs, impulsan ventas y recuperan fans) y Ofertas temporales.
    /// </summary>
    public class VentasMensualesJuego : MonoBehaviour
    {
        public const int DuracionCicloMeses = 6; // Fase de estreno principal (y tamaño de ventana visible en la gráfica)
        public const int MaxMesesCatalogoAbiertoSinConsolas = 60; // 5 años de catálogo para juegos solo PC / Móvil
        public const int MaxParchesPorJuego = 3;
        public const int CooldownMesesParche = 2;
        public const int CooldownMesesOferta = 3;
        public const int PorcentajeDescuentoOfertaEstandar = 35;

        public const float PorcentajeComisionPlataforma = 0.30f;
        public const float FactorIngresoNeto = 0.70f;

        private static readonly float[] PesosMensualesBase =
        {
            0.45f, // Mes 1
            0.25f, // Mes 2
            0.15f, // Mes 3
            0.08f, // Mes 4
            0.04f, // Mes 5
            0.03f  // Mes 6
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private ConsolasJuego consolasJuego;

        [Header("Ciclos Activos (Estreno y Cola Larga)")]
        [SerializeField] private List<CicloVentasActivo> ciclosActivos = new List<CicloVentasActivo>();

        public IReadOnlyList<CicloVentasActivo> CiclosActivos => ciclosActivos;
        public bool TieneCiclosActivos => ciclosActivos != null && ciclosActivos.Count > 0;

        public event Action<CicloVentasActivo> OnCicloVentasIniciado;
        public event Action<CicloVentasActivo, int, long, long> OnMesLiquidado; // ciclo, mes, copiasMes, netoMes
        public event Action<CicloVentasActivo> OnProgresoDiarioActualizado;
        public event Action<CicloVentasActivo> OnCicloVentasFinalizado;
        public event Action OnListaCiclosActualizada;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirCalendario();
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
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>()
                    ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>()
                    ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }

            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>()
                    ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            }

            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>()
                    ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
        }

        private void SuscribirCalendario()
        {
            if (timeControlManager == null) return;
            timeControlManager.OnDateChanged -= HandleDateChanged;
            timeControlManager.OnDateChanged += HandleDateChanged;
        }

        private void AsegurarInterfazGrafica()
        {
            InterfazGraficaVentas interfaz = FindAnyObjectByType<InterfazGraficaVentas>(FindObjectsInactive.Include);
            if (interfaz == null)
            {
                gameObject.AddComponent<InterfazGraficaVentas>();
            }
        }

        /// <summary>
        /// Registra un juego recién lanzado e inicia su Mes 1 creciendo dinámicamente día a día
        /// (con un arranque inicial de pre-reservas / día 1 para dar feedback inmediato).
        /// </summary>
        public CicloVentasActivo RegistrarJuegoLanzado(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            InformeResenasLanzamiento informe,
            FechaCalendario fechaLanzamiento,
            long preReservas = 0L)
        {
            ResolverReferencias();
            SuscribirCalendario();
            AsegurarInterfazGrafica();

            if (proyecto == null || informe == null)
            {
                return null;
            }

            if (ciclosActivos == null)
            {
                ciclosActivos = new List<CicloVentasActivo>();
            }

            float precioEfectivo = ObtenerPrecioVentaEfectivo(proyecto, fechaLanzamiento.ano);
            long proyeccionTotal = Math.Max(1_000L, informe.copiasVendidasEstimadas);
            long preReservasValidas = Math.Max(0L, preReservas);

            string id = !string.IsNullOrWhiteSpace(proyecto.idProyecto)
                ? proyecto.idProyecto
                : (!string.IsNullOrWhiteSpace(proyecto.nombreVideojuego) ? proyecto.nombreVideojuego : Guid.NewGuid().ToString("N"));

            string nombre = !string.IsNullOrWhiteSpace(proyecto.nombreVideojuego)
                ? proyecto.nombreVideojuego
                : (!string.IsNullOrWhiteSpace(informe.nombreVideojuego) ? informe.nombreVideojuego : "Proyecto Sin Nombre");

            int indiceCalendario = ConvertirFechaAIndiceMes(fechaLanzamiento.ano, fechaLanzamiento.mes);

            List<string> idsCons = new List<string>();
            bool pc = false, ios = false, android = false;
            if (proyecto.lanzamiento != null)
            {
                pc = proyecto.lanzamiento.platPC;
                ios = proyecto.lanzamiento.platIOS;
                android = proyecto.lanzamiento.platAndroid;
                if (proyecto.lanzamiento.idsConsolasSeleccionadas != null)
                {
                    idsCons.AddRange(proyecto.lanzamiento.idsConsolasSeleccionadas);
                }
            }
            if (!pc && !ios && !android && idsCons.Count == 0)
            {
                pc = true;
            }

            CicloVentasActivo ciclo = new CicloVentasActivo
            {
                idJuego = id,
                nombreJuego = nombre,
                mesActual = 0,
                notaFinal = Mathf.Clamp(informe.notaFinal, 0, 100),
                escalaProduccion = proyecto.escalaProduccion,
                bugsRestantes = Mathf.Max(0, informe.bugsRestantes),
                ventasTotalesProyectadas = proyeccionTotal,
                preReservasBase = preReservasValidas,
                ventasMes1Base = 1L,
                precioVenta = precioEfectivo,
                porcentajeRegaliaMotor = Mathf.Clamp(proyecto.porcentajeRegaliaMotor, 0f, 30f),
                multiplicadorImpulsoPendiente = 0f,
                ultimoMesLiquidadoCalendario = indiceCalendario,
                finalizado = false,
                idsConsolas = idsCons,
                tienePC = pc,
                tieneIOS = ios,
                tieneAndroid = android
            };

            ciclosActivos.Add(ciclo);

            // Iniciar Mes 1 en modo dinámico: arranca con un primer impulso de estreno y crece día a día hasta 100
            IniciarNuevoMesDinamico(ciclo, fechaLanzamiento, proyecto);
            AvanzarProgresoDiarioMes(ciclo, fechaLanzamiento, proyecto, fraccionMinimaArranque: 0.14f);

            OnCicloVentasIniciado?.Invoke(ciclo);
            OnListaCiclosActualizada?.Invoke();
            return ciclo;
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (ciclosActivos == null || ciclosActivos.Count == 0)
            {
                return;
            }

            // No liquidar ventas si estamos en el Menú Principal (HUD inactivo)
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy)
            {
                return;
            }

            FechaCalendario fechaActual = new FechaCalendario(day, month, year);
            int indiceCalendarioActual = ConvertirFechaAIndiceMes(year, month);
            bool huboCambioEstructural = false;
            bool huboProgresoDiario = false;

            for (int i = ciclosActivos.Count - 1; i >= 0; i--)
            {
                CicloVentasActivo ciclo = ciclosActivos[i];
                if (ciclo == null)
                {
                    ciclosActivos.RemoveAt(i);
                    huboCambioEstructural = true;
                    continue;
                }

                if (ciclo.finalizado)
                {
                    FinalizarYRetirarCicloEnIndice(i);
                    huboCambioEstructural = true;
                    continue;
                }

                VideoJuegos.DatosProyectoVideojuego proyectoVinculado = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
                SincronizarPlataformasSiFaltan(ciclo, proyectoVinculado);

                if (indiceCalendarioActual > ciclo.ultimoMesLiquidadoCalendario)
                {
                    // 1. Cerrar cualquier remanente del mes que acaba de terminar
                    CompletarMesEnCurso(ciclo, proyectoVinculado);

                    // 2. Comprobar si el juego sigue vivo en el mercado (consolas activas o catálogo PC/Móvil)
                    if (!DebeSeguirVendiendoEnFecha(ciclo, fechaActual, out _, out _))
                    {
                        FinalizarYRetirarCicloEnIndice(i);
                        huboCambioEstructural = true;
                        continue;
                    }

                    // 3. Abrir el nuevo mes empezando desde 0 para que crezca dinámicamente día a día
                    IniciarNuevoMesDinamico(ciclo, fechaActual, proyectoVinculado);
                    AvanzarProgresoDiarioMes(ciclo, fechaActual, proyectoVinculado, fraccionMinimaArranque: 0.05f);
                    huboCambioEstructural = true;
                }
                else if (day != ciclo.ultimoDiaProcesado)
                {
                    // Avanzar progresivamente la barra y entregas del mes actual día a día
                    if (AvanzarProgresoDiarioMes(ciclo, fechaActual, proyectoVinculado, fraccionMinimaArranque: 0f))
                    {
                        huboProgresoDiario = true;
                    }
                }
            }

            if (huboCambioEstructural)
            {
                OnListaCiclosActualizada?.Invoke();
            }
            else if (huboProgresoDiario)
            {
                OnProgresoDiarioActualizado?.Invoke(ciclosActivos.Count > 0 ? ciclosActivos[ciclosActivos.Count - 1] : null);
            }
        }

        // =====================================================================
        // MOTOR DE CICLO DE VIDA (ESTRENO M1–M6 + COLA LARGA POR CONSOLAS VIVAS)
        // =====================================================================

        private void IniciarNuevoMesDinamico(
            CicloVentasActivo ciclo,
            FechaCalendario fecha,
            VideoJuegos.DatosProyectoVideojuego proyectoVinculado)
        {
            int siguienteMes = Mathf.Max(1, ciclo.mesActual + 1);
            ciclo.mesActual = siguienteMes;
            ciclo.ultimoMesLiquidadoCalendario = ConvertirFechaAIndiceMes(fecha.ano, fecha.mes);
            ciclo.porcentajeOfertaActiva = 0; // Las ofertas duran 1 mes calendario

            float factorPlataformasVivas = CalcularFactorPlataformasVivas(ciclo, fecha, out int consolasVivas, out string etiquetaEstado);
            ciclo.consolasActivasUltimoCheck = consolasVivas;
            ciclo.etiquetaEstadoCiclo = siguienteMes <= DuracionCicloMeses ? "Estreno" : etiquetaEstado;

            float pesoMes = ObtenerPesoMensualExtendido(siguienteMes, ciclo.notaFinal, factorPlataformasVivas);
            float factorImpulso = 1f + Mathf.Max(0f, ciclo.multiplicadorImpulsoPendiente);
            ciclo.multiplicadorImpulsoPendiente = 0f;

            long copiasObjetivoBase;
            if (siguienteMes == 1)
            {
                long base45 = Math.Max(1L, (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)pesoMes));
                copiasObjetivoBase = base45 + Math.Max(0L, ciclo.preReservasBase);
                ciclo.ventasMes1Base = Math.Max(1L, copiasObjetivoBase);
            }
            else
            {
                copiasObjetivoBase = Math.Max(1L, (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)pesoMes));
            }

            long copiasObjetivo = Math.Max(1L, (long)Math.Round(copiasObjetivoBase * (double)factorImpulso));

            int diasEnMes = DateTime.DaysInMonth(Mathf.Clamp(fecha.ano, 2000, 2100), Mathf.Clamp(fecha.mes, 1, 12));
            ciclo.diaInicioMesActual = Mathf.Clamp(fecha.dia, 1, diasEnMes);
            ciclo.diasMetaMesActual = Math.Max(1, (diasEnMes - ciclo.diaInicioMesActual) + 1);
            ciclo.ultimoDiaProcesado = ciclo.diaInicioMesActual - 1;
            ciclo.objetivoCopiasMesActual = copiasObjetivo;
            ciclo.copiasEntregadasMesActual = 0L;
            ciclo.netoEntregadoMesActual = 0L;
            ciclo.progresoMes01 = 0f;
            ciclo.ventasUltimoMes = 0L;
            ciclo.ingresosNetosUltimoMes = 0L;

            if (ciclo.historialCurva == null) ciclo.historialCurva = new List<float>();
            if (ciclo.historialCopiasMensuales == null) ciclo.historialCopiasMensuales = new List<long>();
            if (ciclo.historialIngresosNetosMensuales == null) ciclo.historialIngresosNetosMensuales = new List<long>();

            // Nuevo punto en el historial comenzando en 0 para que crezca dinámicamente en la gráfica
            ciclo.historialCurva.Add(0f);
            ciclo.historialCopiasMensuales.Add(0L);
            ciclo.historialIngresosNetosMensuales.Add(0L);

            SincronizarTotalesEnProyecto(ciclo, proyectoVinculado);
        }

        private bool AvanzarProgresoDiarioMes(
            CicloVentasActivo ciclo,
            FechaCalendario fecha,
            VideoJuegos.DatosProyectoVideojuego proyectoVinculado,
            float fraccionMinimaArranque)
        {
            if (ciclo == null || ciclo.finalizado || ciclo.objetivoCopiasMesActual <= 0L) return false;

            int diasEnMes = DateTime.DaysInMonth(Mathf.Clamp(fecha.ano, 2000, 2100), Mathf.Clamp(fecha.mes, 1, 12));
            int diaActual = Mathf.Clamp(fecha.dia, 1, diasEnMes);
            ciclo.ultimoDiaProcesado = diaActual;

            int diasTranscurridos = Math.Max(1, (diaActual - ciclo.diaInicioMesActual) + 1);
            float tLineal = Mathf.Clamp01(diasTranscurridos / (float)Math.Max(1, ciclo.diasMetaMesActual));

            // Curva orgánica Ease-Out: repunta con fuerza en la primera quincena y se estabiliza hacia fin de mes
            float tCurva = 1f - Mathf.Pow(1f - tLineal, 1.55f);
            float tEfectivo = Mathf.Max(ciclo.progresoMes01, Mathf.Max(fraccionMinimaArranque, tCurva));
            if (diaActual >= diasEnMes) tEfectivo = 1f;

            ciclo.progresoMes01 = Mathf.Clamp01(tEfectivo);
            long copiasDeseadasAcum = Math.Max(ciclo.copiasEntregadasMesActual, (long)Math.Round(ciclo.objetivoCopiasMesActual * (double)ciclo.progresoMes01));
            long deltaCopias = Math.Max(0L, copiasDeseadasAcum - ciclo.copiasEntregadasMesActual);

            if (deltaCopias <= 0L) return false;

            EntregarCopiasAlMesActual(ciclo, deltaCopias, proyectoVinculado);
            return true;
        }

        private void CompletarMesEnCurso(CicloVentasActivo ciclo, VideoJuegos.DatosProyectoVideojuego proyectoVinculado)
        {
            if (ciclo == null || ciclo.finalizado) return;
            long faltantes = Math.Max(0L, ciclo.objetivoCopiasMesActual - ciclo.copiasEntregadasMesActual);
            if (faltantes > 0L)
            {
                ciclo.progresoMes01 = 1f;
                EntregarCopiasAlMesActual(ciclo, faltantes, proyectoVinculado);
            }

            OnMesLiquidado?.Invoke(ciclo, ciclo.mesActual, ciclo.ventasUltimoMes, ciclo.ingresosNetosUltimoMes);
        }

        private void EntregarCopiasAlMesActual(
            CicloVentasActivo ciclo,
            long deltaCopias,
            VideoJuegos.DatosProyectoVideojuego proyectoVinculado)
        {
            if (deltaCopias <= 0L) return;

            float precioEfectivo = ObtenerPrecioConOferta(ciclo);
            double bruto = deltaCopias * (double)Mathf.Max(1f, precioEfectivo);
            float factorRegaliaMotor = Mathf.Clamp(ciclo.porcentajeRegaliaMotor, 0f, 30f) / 100f;
            float factorNetoReal = Mathf.Clamp(FactorIngresoNeto - factorRegaliaMotor, 0.35f, FactorIngresoNeto);
            long neto = Math.Max(0L, (long)Math.Round(bruto * factorNetoReal));
            long regaliaMotor = factorRegaliaMotor > 0f ? Math.Max(0L, (long)Math.Round(bruto * factorRegaliaMotor)) : 0L;
            long comision = Math.Max(0L, (long)Math.Round(bruto) - neto - regaliaMotor);

            ciclo.copiasEntregadasMesActual += deltaCopias;
            ciclo.netoEntregadoMesActual += neto;
            ciclo.ventasUltimoMes = ciclo.copiasEntregadasMesActual;
            ciclo.ingresosNetosUltimoMes = ciclo.netoEntregadoMesActual;
            ciclo.ventasAcumuladas += deltaCopias;
            ciclo.ingresosNetosAcumulados += neto;
            ciclo.comisionPlataformaAcumulada += comision;
            ciclo.regaliasMotorAcumuladas += regaliaMotor;

            int idx = ciclo.historialCopiasMensuales.Count - 1;
            if (idx >= 0)
            {
                ciclo.historialCopiasMensuales[idx] = ciclo.copiasEntregadasMesActual;
                ciclo.historialIngresosNetosMensuales[idx] = ciclo.netoEntregadoMesActual;
                ciclo.historialCurva[idx] = (ciclo.copiasEntregadasMesActual / (float)Math.Max(1L, ciclo.ventasMes1Base)) * 100f;
            }

            if (studioHudController != null && neto > 0L)
            {
                studioHudController.SumarDinero(neto);
            }

            SincronizarTotalesEnProyecto(ciclo, proyectoVinculado);
        }

        public bool DebeSeguirVendiendoEnFecha(
            CicloVentasActivo ciclo,
            FechaCalendario fecha,
            out int consolasActivas,
            out string motivoCierre)
        {
            consolasActivas = 0;
            motivoCierre = "";
            if (ciclo == null || ciclo.finalizado)
            {
                motivoCierre = "Ciclo finalizado";
                return false;
            }

            // Los primeros 6 meses siempre se completan (Estreno)
            if (ciclo.mesActual < DuracionCicloMeses)
            {
                CalcularFactorPlataformasVivas(ciclo, fecha, out consolasActivas, out _);
                return true;
            }

            float factorPlataformas = CalcularFactorPlataformasVivas(ciclo, fecha, out consolasActivas, out _);
            bool tieneConsolasDefinidas = ciclo.idsConsolas != null && ciclo.idsConsolas.Count > 0;
            bool tienePlataformaAbierta = ciclo.tienePC || ciclo.tieneIOS || ciclo.tieneAndroid;

            // Si tiene consolas y TODAS se retiraron del mercado y no tiene PC/Móvil -> termina el ciclo
            if (tieneConsolasDefinidas && consolasActivas <= 0 && !tienePlataformaAbierta)
            {
                motivoCierre = "Todas las consolas del juego fueron retiradas del mercado";
                return false;
            }

            // Si ya no quedan consolas vivas y solo queda PC/Móvil, aplica límite de catálogo (5 años)
            if (consolasActivas <= 0 && ciclo.mesActual >= MaxMesesCatalogoAbiertoSinConsolas)
            {
                motivoCierre = "Fin de ciclo de catálogo digital";
                return false;
            }

            // Tope de seguridad si el goteo mensual baja demasiado (< 200 copias) y ya pasaron 18+ meses sin consolas activas
            float pesoSiguiente = ObtenerPesoMensualExtendido(ciclo.mesActual + 1, ciclo.notaFinal, factorPlataformas);
            long proySiguiente = (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)pesoSiguiente);
            if (consolasActivas <= 0 && ciclo.mesActual >= 18 && proySiguiente < 200L)
            {
                motivoCierre = "Demanda de catálogo agotada";
                return false;
            }

            return factorPlataformas > 0.01f;
        }

        private float CalcularFactorPlataformasVivas(
            CicloVentasActivo ciclo,
            FechaCalendario fecha,
            out int consolasVivas,
            out string etiquetaEstado)
        {
            consolasVivas = 0;
            etiquetaEstado = "En Venta";
            if (ciclo == null) return 0f;

            int totalPlat = 0;
            float sumaViva = 0f;
            int consolasEnFinDeCiclo = 0;

            if (ciclo.idsConsolas != null)
            {
                for (int i = 0; i < ciclo.idsConsolas.Count; i++)
                {
                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(ciclo.idsConsolas[i], consolasJuego);
                    if (c == null) continue;
                    totalPlat++;

                    EstadoCicloConsola est = c.EvaluarEstadoEnFecha(fecha);
                    if (est == EstadoCicloConsola.Activa)
                    {
                        consolasVivas++;
                        sumaViva += 1.0f;
                    }
                    else if (est == EstadoCicloConsola.FinDeCicloProximo)
                    {
                        consolasVivas++;
                        consolasEnFinDeCiclo++;
                        sumaViva += 0.60f;
                    }
                }
            }

            if (ciclo.tienePC)
            {
                totalPlat++;
                float factorPc = ciclo.mesActual <= 24 ? 1.0f : Mathf.Lerp(0.85f, 0.25f, Mathf.Clamp01((ciclo.mesActual - 24f) / 36f));
                sumaViva += factorPc;
            }
            if (ciclo.tieneIOS)
            {
                totalPlat++;
                sumaViva += ciclo.mesActual <= 30 ? 0.80f : 0.30f;
            }
            if (ciclo.tieneAndroid)
            {
                totalPlat++;
                sumaViva += ciclo.mesActual <= 30 ? 0.80f : 0.30f;
            }

            if (totalPlat <= 0) return 0f;

            if (consolasVivas > 0)
            {
                etiquetaEstado = consolasEnFinDeCiclo == consolasVivas
                    ? $"Cola Larga ({consolasVivas} fin ciclo)"
                    : (consolasVivas == 1 ? "Cola Larga (1 consola)" : $"Cola Larga ({consolasVivas} consolas)");
            }
            else if (ciclo.tienePC || ciclo.tieneIOS || ciclo.tieneAndroid)
            {
                etiquetaEstado = "Catálogo PC/Móvil";
            }
            else
            {
                etiquetaEstado = "Consolas Retiradas";
            }

            return Mathf.Clamp01(sumaViva / totalPlat);
        }

        private void SincronizarPlataformasSiFaltan(CicloVentasActivo ciclo, VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            if (ciclo == null) return;
            bool sinInfo = (ciclo.idsConsolas == null || ciclo.idsConsolas.Count == 0) &&
                           !ciclo.tienePC && !ciclo.tieneIOS && !ciclo.tieneAndroid;
            if (!sinInfo) return;

            if (proyecto != null && proyecto.lanzamiento != null)
            {
                ciclo.tienePC = proyecto.lanzamiento.platPC;
                ciclo.tieneIOS = proyecto.lanzamiento.platIOS;
                ciclo.tieneAndroid = proyecto.lanzamiento.platAndroid;
                ciclo.idsConsolas = proyecto.lanzamiento.idsConsolasSeleccionadas != null
                    ? new List<string>(proyecto.lanzamiento.idsConsolasSeleccionadas)
                    : new List<string>();
                ciclo.escalaProduccion = proyecto.escalaProduccion;
            }
            else
            {
                ciclo.tienePC = true;
            }
        }

        private void FinalizarYRetirarCicloEnIndice(int index)
        {
            if (index < 0 || index >= ciclosActivos.Count) return;

            CicloVentasActivo ciclo = ciclosActivos[index];
            ciclo.finalizado = true;

            VideoJuegos.DatosProyectoVideojuego proyecto = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
            SincronizarTotalesEnProyecto(ciclo, proyecto);

            ciclosActivos.RemoveAt(index);

            Debug.Log($"[VentasMensualesJuego] Ciclo comercial finalizado para '{ciclo.nombreJuego}' tras {ciclo.mesActual} meses. Total: {ciclo.ventasAcumuladas:N0} copias | Ingresos netos: ${ciclo.ingresosNetosAcumulados:N0} USD.");
            OnCicloVentasFinalizado?.Invoke(ciclo);
        }

        // =====================================================================
        // ACCIONES INTERACTIVAS POST-LANZAMIENTO: PARCHES Y OFERTAS
        // =====================================================================

        public long ObtenerCostoParcheUSD(CicloVentasActivo ciclo)
        {
            if (ciclo == null) return 150_000L;
            return ciclo.escalaProduccion switch
            {
                EscalaProduccion.TripleA => 1_200_000L,
                EscalaProduccion.DobleA => 450_000L,
                _ => 120_000L
            };
        }

        public bool PuedeAplicarParche(CicloVentasActivo ciclo, out string motivoBloqueo)
        {
            motivoBloqueo = "";
            if (ciclo == null || ciclo.finalizado)
            {
                motivoBloqueo = "Juego fuera de venta.";
                return false;
            }
            if (ciclo.parchesAplicados >= MaxParchesPorJuego)
            {
                motivoBloqueo = $"Máximo de {MaxParchesPorJuego} parches alcanzado.";
                return false;
            }
            int restantes = CooldownMesesParche - (ciclo.mesActual - ciclo.ultimoMesParche);
            if (restantes > 0)
            {
                motivoBloqueo = $"Disponible en {restantes} mes(es).";
                return false;
            }
            long costo = ObtenerCostoParcheUSD(ciclo);
            if (studioHudController != null && studioHudController.CurrentMoneyMxn < costo)
            {
                motivoBloqueo = $"Requiere ${costo:N0} USD.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lanza un parche post-lanzamiento: cobra el costo, corrige bugs restantes, suma fans
        /// e impulsa el objetivo de copias del mes actual (+24% a +38%) con repunte visible en la gráfica.
        /// </summary>
        public bool AplicarParchePostLanzamiento(string idJuego, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            CicloVentasActivo ciclo = BuscarCicloActivo(idJuego);
            if (!PuedeAplicarParche(ciclo, out string motivo))
            {
                mensaje = motivo;
                return false;
            }

            long costo = ObtenerCostoParcheUSD(ciclo);
            if (studioHudController != null && !studioHudController.TrySpendMoney(costo))
            {
                mensaje = "Fondos insuficientes para el parche.";
                return false;
            }

            ciclo.parchesAplicados++;
            ciclo.ultimoMesParche = ciclo.mesActual;

            int bugsCorregidos = Math.Min(ciclo.bugsRestantes, 6);
            ciclo.bugsRestantes = Math.Max(0, ciclo.bugsRestantes - bugsCorregidos);

            // Impulso más fuerte si corrigió bugs o si el juego tiene buena nota
            float boost = 0.24f + (bugsCorregidos * 0.025f) + (ciclo.notaFinal >= 80 ? 0.06f : 0f);
            AplicarImpulsoObjetivoMesActual(ciclo, boost, fraccionArrastreSiguienteMes: 0.35f);

            // Recuperar / sumar fans por buen soporte post-lanzamiento
            long fansGanados = Math.Max(500L, (long)Math.Round(ciclo.ventasAcumuladas * 0.008d) + (bugsCorregidos * 1_200L));
            if (studioHudController != null)
            {
                studioHudController.SumarFansEstudio(fansGanados);
            }

            string version = $"v1.{ciclo.parchesAplicados}";
            string txtBugs = bugsCorregidos > 0 ? $" (-{bugsCorregidos} bugs)" : "";
            mensaje = $"Parche {version} lanzado{txtBugs}: +{Mathf.RoundToInt(boost * 100f)}% demanda y +{SistemaHype.FormatearFansCorto(fansGanados)} fans.";
            OnListaCiclosActualizada?.Invoke();
            return true;
        }

        public bool PuedeActivarOferta(CicloVentasActivo ciclo, out string motivoBloqueo)
        {
            motivoBloqueo = "";
            if (ciclo == null || ciclo.finalizado)
            {
                motivoBloqueo = "Juego fuera de venta.";
                return false;
            }
            if (ciclo.porcentajeOfertaActiva > 0)
            {
                motivoBloqueo = $"Oferta -{ciclo.porcentajeOfertaActiva}% ya activa.";
                return false;
            }
            if (ciclo.precioVenta <= 9f)
            {
                motivoBloqueo = "No aplica en títulos Free-to-Play.";
                return false;
            }
            int restantes = CooldownMesesOferta - (ciclo.mesActual - ciclo.ultimoMesOferta);
            if (restantes > 0)
            {
                motivoBloqueo = $"Próxima oferta en {restantes} mes(es).";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Activa una rebaja temporal (-20%, -35%, -50% o -75%) durante el mes actual:
        /// reduce el precio unitario temporalmente pero dispara el volumen de copias (+55% a +210%)
        /// generando un pico inmediato en la gráfica y atrayendo nuevos fans.
        /// </summary>
        public bool ActivarOfertaTemporal(string idJuego, int porcentajeDescuento, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            CicloVentasActivo ciclo = BuscarCicloActivo(idJuego);
            if (!PuedeActivarOferta(ciclo, out string motivo))
            {
                mensaje = motivo;
                return false;
            }

            int desc = Mathf.Clamp(porcentajeDescuento, 15, 75);
            ciclo.porcentajeOfertaActiva = desc;
            ciclo.ultimoMesOferta = ciclo.mesActual;

            // Elasticidad realista por nivel de descuento (-20% -> +55%, -35% -> +95%, -50% -> +145%, -75% -> +210%)
            float multVolumenExtra = desc >= 70 ? 2.10f
                : (desc >= 45 ? 1.45f
                : (desc >= 30 ? 0.95f : 0.55f));
            if (ciclo.mesActual > DuracionCicloMeses) multVolumenExtra += 0.35f;

            AplicarImpulsoObjetivoMesActual(ciclo, multVolumenExtra, fraccionArrastreSiguienteMes: 0.15f);

            long fansOferta = Math.Max(400L, (long)Math.Round(ciclo.objetivoCopiasMesActual * 0.015d));
            if (studioHudController != null)
            {
                studioHudController.SumarFansEstudio(fansOferta);
            }

            mensaje = $"¡Oferta -{desc}% activa este mes en {ciclo.nombreJuego}! +{Mathf.RoundToInt(multVolumenExtra * 100f)}% demanda esperada.";
            OnListaCiclosActualizada?.Invoke();
            return true;
        }

        public static int CalcularRepunteEstimadoOfertaPorcentaje(CicloVentasActivo ciclo, int porcentajeDescuento)
        {
            int desc = Mathf.Clamp(porcentajeDescuento, 15, 75);
            float mult = desc >= 70 ? 2.10f : (desc >= 45 ? 1.45f : (desc >= 30 ? 0.95f : 0.55f));
            if (ciclo != null && ciclo.mesActual > DuracionCicloMeses) mult += 0.35f;
            return Mathf.RoundToInt(mult * 100f);
        }

        /// <summary>
        /// Hook público para Marketing, GOTY o eventos futuros.
        /// Incrementa el rendimiento del mes actual y deja un ligero arrastre para el mes siguiente.
        /// </summary>
        public bool AplicarImpulsoVentas(string idJuego, float multiplicadorExtra)
        {
            ResolverReferencias();
            if (string.IsNullOrWhiteSpace(idJuego) || multiplicadorExtra <= 0f || ciclosActivos == null)
            {
                return false;
            }

            CicloVentasActivo ciclo = BuscarCicloActivo(idJuego);
            if (ciclo == null || ciclo.finalizado)
            {
                return false;
            }

            float efectividad = ciclo.mesActual <= 1 ? 1.00f
                : (ciclo.mesActual == 2 ? 0.82f
                : (ciclo.mesActual == 3 ? 0.68f
                : (ciclo.mesActual <= 6 ? 0.52f : 0.45f)));

            float impulsoEfectivo = multiplicadorExtra * efectividad;
            AplicarImpulsoObjetivoMesActual(ciclo, impulsoEfectivo, fraccionArrastreSiguienteMes: 0.25f);
            OnListaCiclosActualizada?.Invoke();
            return true;
        }

        private void AplicarImpulsoObjetivoMesActual(CicloVentasActivo ciclo, float multiplicadorExtra, float fraccionArrastreSiguienteMes)
        {
            if (ciclo == null || multiplicadorExtra <= 0f) return;

            long baseMes = Math.Max(100L, ciclo.objetivoCopiasMesActual);
            long extraObjetivo = Math.Max(50L, (long)Math.Round(baseMes * (double)multiplicadorExtra));
            ciclo.objetivoCopiasMesActual += extraObjetivo;
            ciclo.multiplicadorImpulsoPendiente += multiplicadorExtra * fraccionArrastreSiguienteMes;

            // Entregar de inmediato un 30% del repunte para que la barra suba al instante al hacer clic
            long entregaInmediata = Math.Max(1L, (long)Math.Round(extraObjetivo * 0.30d));
            VideoJuegos.DatosProyectoVideojuego proyecto = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
            EntregarCopiasAlMesActual(ciclo, entregaInmediata, proyecto);
        }

        // =====================================================================
        // CONSULTAS Y FÓRMULAS DE PESO
        // =====================================================================

        public static float ObtenerPrecioConOferta(CicloVentasActivo ciclo)
        {
            if (ciclo == null) return 30f;
            float basePrecio = Mathf.Max(1f, ciclo.precioVenta);
            if (ciclo.porcentajeOfertaActiva <= 0) return basePrecio;
            return Mathf.Max(1f, basePrecio * (1f - (ciclo.porcentajeOfertaActiva / 100f)));
        }

        public CicloVentasActivo BuscarCicloActivoPorIdONombre(string idJuego, string nombreJuego)
        {
            if (!string.IsNullOrWhiteSpace(idJuego))
            {
                CicloVentasActivo porId = BuscarCicloActivo(idJuego);
                if (porId != null) return porId;
            }
            if (!string.IsNullOrWhiteSpace(nombreJuego))
            {
                return BuscarCicloActivo(nombreJuego);
            }
            return null;
        }

        public CicloVentasActivo BuscarCicloActivo(string idONombreJuego)
        {
            if (string.IsNullOrWhiteSpace(idONombreJuego) || ciclosActivos == null) return null;

            for (int i = 0; i < ciclosActivos.Count; i++)
            {
                CicloVentasActivo c = ciclosActivos[i];
                if (c == null || c.finalizado) continue;
                if (string.Equals(c.idJuego, idONombreJuego, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c.nombreJuego, idONombreJuego, StringComparison.OrdinalIgnoreCase))
                {
                    return c;
                }
            }
            return null;
        }

        public static float ObtenerPesoMensual(int mes1A6, int notaFinal)
        {
            int idx = Mathf.Clamp(mes1A6 - 1, 0, PesosMensualesBase.Length - 1);
            float peso = PesosMensualesBase[idx];

            // Mes 2: ligero ajuste positivo por boca a boca si la nota fue 85+
            if (mes1A6 == 2 && notaFinal >= 85)
            {
                peso += Mathf.Lerp(0.02f, 0.05f, Mathf.Clamp01((notaFinal - 85f) / 15f));
            }

            return peso;
        }

        /// <summary>
        /// Calcula el peso de ventas para cualquier mes (1–6 Estreno, 7+ Cola Larga escalada por plataformas vivas y nota).
        /// </summary>
        public static float ObtenerPesoMensualExtendido(int mes, int notaFinal, float factorPlataformasVivas)
        {
            if (mes <= DuracionCicloMeses)
            {
                return ObtenerPesoMensual(mes, notaFinal);
            }

            // Cola Larga (Mes 7+): goteo continuo real mientras las consolas siguen en el mercado
            int mesesCola = mes - DuracionCicloMeses;
            float calidadCola = notaFinal >= 88 ? 1.35f : (notaFinal >= 75 ? 1.0f : 0.65f);
            float decaimiento = 0.022f * Mathf.Pow(0.92f, mesesCola - 1);
            float pisoMinimo = notaFinal >= 85 ? 0.0025f : 0.0012f;
            float pesoCola = Mathf.Max(pisoMinimo, decaimiento) * calidadCola * Mathf.Clamp01(factorPlataformasVivas);
            return pesoCola;
        }

        public static float ObtenerPrecioVentaEfectivo(VideoJuegos.DatosProyectoVideojuego proyecto, int anoReferencia)
        {
            if (proyecto == null) return 30f;

            if (proyecto.lanzamiento != null)
            {
                if (proyecto.lanzamiento.modeloPrecio == ModeloPrecioJuego.FreeToPlay)
                {
                    return 8f;
                }

                if (proyecto.lanzamiento.precioVentaUSD > 0)
                {
                    return proyecto.lanzamiento.precioVentaUSD;
                }
            }

            int ano = anoReferencia >= 2000 ? anoReferencia : (proyecto.anoLanzamiento >= 2000 ? proyecto.anoLanzamiento : 2000);
            return PreciosPorEpoca.ObtenerPrecioRecomendado(ano, proyecto.escalaProduccion);
        }

        private VideoJuegos.DatosProyectoVideojuego BuscarProyectoEnHistorial(string idJuego, string nombreJuego)
        {
            if (logicaVideoJuegos == null || logicaVideoJuegos.HistorialVideojuegosCreados == null)
            {
                return null;
            }

            var historial = logicaVideoJuegos.HistorialVideojuegosCreados;
            for (int i = historial.Count - 1; i >= 0; i--)
            {
                var p = historial[i];
                if (p == null) continue;
                if (!string.IsNullOrWhiteSpace(idJuego) && string.Equals(p.idProyecto, idJuego, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
                if (!string.IsNullOrWhiteSpace(nombreJuego) && string.Equals(p.nombreVideojuego, nombreJuego, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }

            return null;
        }

        private static void SincronizarTotalesEnProyecto(CicloVentasActivo ciclo, VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            if (ciclo == null || proyecto == null) return;
            proyecto.unidadesVendidas = ciclo.ventasAcumuladas;
            proyecto.ingresosAcumuladosUSD = ciclo.ingresosNetosAcumulados;
        }

        private static int ConvertirFechaAIndiceMes(int ano, int mes)
        {
            int a = Math.Max(2000, ano);
            int m = Mathf.Clamp(mes, 1, 12);
            return (a * 12) + m;
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO DE PARTIDA
        // =====================================================================

        public void ReiniciarParaNuevaPartida()
        {
            ResolverReferencias();
            SuscribirCalendario();

            if (ciclosActivos == null)
            {
                ciclosActivos = new List<CicloVentasActivo>();
            }
            else
            {
                ciclosActivos.Clear();
            }

            OnListaCiclosActualizada?.Invoke();
        }

        public DatosPersistenciaVentasMensuales ExportarDatos()
        {
            var datos = new DatosPersistenciaVentasMensuales
            {
                ciclosActivos = new List<CicloVentasActivo>()
            };

            if (ciclosActivos != null)
            {
                for (int i = 0; i < ciclosActivos.Count; i++)
                {
                    CicloVentasActivo c = ciclosActivos[i];
                    if (c != null && !c.finalizado)
                    {
                        datos.ciclosActivos.Add(c);
                    }
                }
            }

            return datos;
        }

        public void ImportarDatos(DatosPersistenciaVentasMensuales datos)
        {
            ResolverReferencias();
            SuscribirCalendario();

            if (ciclosActivos == null)
            {
                ciclosActivos = new List<CicloVentasActivo>();
            }
            else
            {
                ciclosActivos.Clear();
            }

            if (datos != null && datos.ciclosActivos != null)
            {
                for (int i = 0; i < datos.ciclosActivos.Count; i++)
                {
                    CicloVentasActivo c = datos.ciclosActivos[i];
                    if (c == null || c.finalizado) continue;
                    if (c.historialCurva == null) c.historialCurva = new List<float>();
                    if (c.historialCopiasMensuales == null) c.historialCopiasMensuales = new List<long>();
                    if (c.historialIngresosNetosMensuales == null) c.historialIngresosNetosMensuales = new List<long>();
                    if (c.idsConsolas == null) c.idsConsolas = new List<string>();
                    if (c.ventasMes1Base <= 0L) c.ventasMes1Base = 1L;
                    // Retrocompatibilidad para partidas guardadas antes del progreso diario
                    if (c.objetivoCopiasMesActual <= 0L && c.ventasUltimoMes > 0L)
                    {
                        c.objetivoCopiasMesActual = c.ventasUltimoMes;
                        c.copiasEntregadasMesActual = c.ventasUltimoMes;
                        c.netoEntregadoMesActual = c.ingresosNetosUltimoMes;
                        c.progresoMes01 = 1f;
                    }
                    ciclosActivos.Add(c);
                }
            }

            if (ciclosActivos.Count > 0)
            {
                AsegurarInterfazGrafica();
            }

            OnListaCiclosActualizada?.Invoke();
        }
    }
}
