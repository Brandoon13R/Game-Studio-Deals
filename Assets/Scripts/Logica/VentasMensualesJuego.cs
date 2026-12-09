using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Modelo serializable que representa el ciclo activo de ventas mensuales (6 meses)
    /// de un videojuego recién lanzado, incluyendo su historial para la gráfica en vivo.
    /// </summary>
    [Serializable]
    public class CicloVentasActivo
    {
        public string idJuego = "";
        public string nombreJuego = "";
        public int mesActual = 0; // 1 a 6
        public int notaFinal = 70;
        public long ventasTotalesProyectadas = 0L;
        public long preReservasBase = 0L;
        public long ventasMes1Base = 1L;

        public long ventasUltimoMes = 0L;
        public long ingresosNetosUltimoMes = 0L;
        public long ventasAcumuladas = 0L;
        public long ingresosNetosAcumulados = 0L;
        public long comisionPlataformaAcumulada = 0L;

        public float precioVenta = 30f;
        public float multiplicadorImpulsoPendiente = 0f;
        public int ultimoMesLiquidadoCalendario = 0; // ano * 12 + mes
        public bool finalizado = false;

        /// <summary>
        /// Índice relativo de ventas por mes para la gráfica (Mes 1 base = 100; puede superar 100 con impulsos).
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
    /// Gestor POO de Ventas Mensuales (6 meses) y Comisión de Plataforma (30%).
    /// - Reemplaza el depósito instantáneo al lanzar por liquidaciones mensuales progresivas:
    ///   Mes 1: 45% (+100% pre-reservas si aplica) -> índice base 100
    ///   Mes 2: 25% (con ligero impulso boca-a-boca si nota >= 85)
    ///   Mes 3: 15%
    ///   Mes 4: 8%
    ///   Mes 5: 4%
    ///   Mes 6: 3%
    /// - Descuenta automáticamente 30% de comisión de tienda/consola (70% neto al estudio).
    /// - Expone AplicarImpulsoVentas(idJuego, multiplicadorExtra) como hook para Marketing y GOTY.
    /// - Al cerrar el Mes 6 actualiza los totales finales en VideoJuegos (usados en desempate GOTY).
    /// </summary>
    public class VentasMensualesJuego : MonoBehaviour
    {
        public const int DuracionCicloMeses = 6;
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

        private static readonly float[] EfectividadImpulsoPorMes =
        {
            1.00f, // Mes 1 (máxima efectividad, permite superar índice 100 en la gráfica)
            0.80f, // Mes 2
            0.62f, // Mes 3
            0.45f, // Mes 4
            0.30f, // Mes 5
            0.20f  // Mes 6
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;

        [Header("Ciclos Activos (6 Meses)")]
        [SerializeField] private List<CicloVentasActivo> ciclosActivos = new List<CicloVentasActivo>();

        public IReadOnlyList<CicloVentasActivo> CiclosActivos => ciclosActivos;
        public bool TieneCiclosActivos => ciclosActivos != null && ciclosActivos.Count > 0;

        public event Action<CicloVentasActivo> OnCicloVentasIniciado;
        public event Action<CicloVentasActivo, int, long, long> OnMesLiquidado; // ciclo, mes(1..6), copiasMes, netoMes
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
        /// Registra un juego recién lanzado en el ciclo de 6 meses y liquida inmediatamente el Mes 1
        /// (45% de las ventas proyectadas + 100% pre-reservas si aplica, descontando 30% de comisión).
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

            CicloVentasActivo ciclo = new CicloVentasActivo
            {
                idJuego = id,
                nombreJuego = nombre,
                mesActual = 0,
                notaFinal = Mathf.Clamp(informe.notaFinal, 0, 100),
                ventasTotalesProyectadas = proyeccionTotal,
                preReservasBase = preReservasValidas,
                ventasMes1Base = 1L,
                precioVenta = precioEfectivo,
                multiplicadorImpulsoPendiente = 0f,
                ultimoMesLiquidadoCalendario = indiceCalendario,
                finalizado = false
            };

            ciclosActivos.Add(ciclo);

            // Liquidar Mes 1 de inmediato al lanzar (45% + 100% pre-reservas, -30% comisión)
            LiquidarSiguienteMes(ciclo, indiceCalendario, proyecto);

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

            int indiceCalendarioActual = ConvertirFechaAIndiceMes(year, month);
            bool huboCambios = false;

            // Recorrer de atrás hacia adelante para retirar limpiamente los que terminen el Mes 6
            for (int i = ciclosActivos.Count - 1; i >= 0; i--)
            {
                CicloVentasActivo ciclo = ciclosActivos[i];
                if (ciclo == null)
                {
                    ciclosActivos.RemoveAt(i);
                    huboCambios = true;
                    continue;
                }

                if (ciclo.finalizado || ciclo.mesActual >= DuracionCicloMeses)
                {
                    FinalizarYRetirarCicloEnIndice(i);
                    huboCambios = true;
                    continue;
                }

                // Liquidar al cambiar de mes en el calendario
                if (indiceCalendarioActual > ciclo.ultimoMesLiquidadoCalendario)
                {
                    VideoJuegos.DatosProyectoVideojuego proyectoVinculado = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
                    LiquidarSiguienteMes(ciclo, indiceCalendarioActual, proyectoVinculado);
                    huboCambios = true;

                    if (ciclo.mesActual >= DuracionCicloMeses)
                    {
                        FinalizarYRetirarCicloEnIndice(i);
                    }
                }
            }

            if (huboCambios)
            {
                OnListaCiclosActualizada?.Invoke();
            }
        }

        private void LiquidarSiguienteMes(
            CicloVentasActivo ciclo,
            int indiceCalendario,
            VideoJuegos.DatosProyectoVideojuego proyectoVinculado)
        {
            int siguienteMes = Mathf.Clamp(ciclo.mesActual + 1, 1, DuracionCicloMeses);
            ciclo.mesActual = siguienteMes;
            ciclo.ultimoMesLiquidadoCalendario = indiceCalendario;

            float pesoMes = ObtenerPesoMensual(siguienteMes, ciclo.notaFinal);
            float factorImpulso = 1f + Mathf.Max(0f, ciclo.multiplicadorImpulsoPendiente);
            ciclo.multiplicadorImpulsoPendiente = 0f;

            long copiasMesBase;
            if (siguienteMes == 1)
            {
                long base45 = Math.Max(1L, (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)pesoMes));
                copiasMesBase = base45 + Math.Max(0L, ciclo.preReservasBase);
                ciclo.ventasMes1Base = Math.Max(1L, copiasMesBase);
            }
            else
            {
                copiasMesBase = Math.Max(1L, (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)pesoMes));
            }

            long copiasMes = Math.Max(1L, (long)Math.Round(copiasMesBase * (double)factorImpulso));
            double ingresoBruto = copiasMes * (double)Mathf.Max(1f, ciclo.precioVenta);
            long ingresoNeto = Math.Max(0L, (long)Math.Round(ingresoBruto * FactorIngresoNeto));
            long comision = Math.Max(0L, (long)Math.Round(ingresoBruto) - ingresoNeto);

            ciclo.ventasUltimoMes = copiasMes;
            ciclo.ingresosNetosUltimoMes = ingresoNeto;
            ciclo.ventasAcumuladas += copiasMes;
            ciclo.ingresosNetosAcumulados += ingresoNeto;
            ciclo.comisionPlataformaAcumulada += comision;

            float indiceGrafica = siguienteMes == 1 && factorImpulso <= 1.0001f
                ? 100f
                : (copiasMes / (float)Math.Max(1L, ciclo.ventasMes1Base)) * 100f;

            if (ciclo.historialCurva == null) ciclo.historialCurva = new List<float>();
            if (ciclo.historialCopiasMensuales == null) ciclo.historialCopiasMensuales = new List<long>();
            if (ciclo.historialIngresosNetosMensuales == null) ciclo.historialIngresosNetosMensuales = new List<long>();

            ciclo.historialCurva.Add(indiceGrafica);
            ciclo.historialCopiasMensuales.Add(copiasMes);
            ciclo.historialIngresosNetosMensuales.Add(ingresoNeto);

            // Depositar únicamente el ingreso neto (-30% comisión) en el capital del estudio
            if (studioHudController != null && ingresoNeto > 0L)
            {
                studioHudController.SumarDinero(ingresoNeto);
            }

            SincronizarTotalesEnProyecto(ciclo, proyectoVinculado);

            Debug.Log($"[VentasMensualesJuego] '{ciclo.nombreJuego}' — Mes {siguienteMes}/{DuracionCicloMeses}: {copiasMes:N0} copias (Índice {indiceGrafica:0.#}) | Neto (-30%): +${ingresoNeto:N0} USD | Acum: {ciclo.ventasAcumuladas:N0} copias.");
            OnMesLiquidado?.Invoke(ciclo, siguienteMes, copiasMes, ingresoNeto);
        }

        private void FinalizarYRetirarCicloEnIndice(int index)
        {
            if (index < 0 || index >= ciclosActivos.Count) return;

            CicloVentasActivo ciclo = ciclosActivos[index];
            ciclo.finalizado = true;

            VideoJuegos.DatosProyectoVideojuego proyecto = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
            SincronizarTotalesEnProyecto(ciclo, proyecto);

            ciclosActivos.RemoveAt(index);

            Debug.Log($"[VentasMensualesJuego] Ciclo de 6 meses finalizado para '{ciclo.nombreJuego}'. Total final: {ciclo.ventasAcumuladas:N0} copias | Ingresos netos: ${ciclo.ingresosNetosAcumulados:N0} USD (Comisión total: ${ciclo.comisionPlataformaAcumulada:N0} USD).");
            OnCicloVentasFinalizado?.Invoke(ciclo);
        }

        /// <summary>
        /// Hook público para Marketing, GOTY o eventos futuros.
        /// Incrementa el rendimiento del mes actual del juego con efectividad decreciente según mesActual
        /// (100% en Mes 1 -> permite superar el tope visual de 100 en la gráfica, bajando hasta 20% en Mes 6),
        /// liquida el repunte neto (-30% comisión) y deja un ligero arrastre para el mes siguiente.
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

            int mesIdx = Mathf.Clamp(ciclo.mesActual - 1, 0, DuracionCicloMeses - 1);
            float efectividad = EfectividadImpulsoPorMes[mesIdx];
            float impulsoEfectivo = multiplicadorExtra * efectividad;

            // Calcular copias adicionales para el mes en curso
            long baseMesActual = (ciclo.historialCopiasMensuales != null && mesIdx < ciclo.historialCopiasMensuales.Count && ciclo.historialCopiasMensuales[mesIdx] > 0L)
                ? ciclo.historialCopiasMensuales[mesIdx]
                : Math.Max(1L, (long)Math.Round(ciclo.ventasTotalesProyectadas * (double)ObtenerPesoMensual(Mathf.Max(1, ciclo.mesActual), ciclo.notaFinal)));

            long copiasExtra = Math.Max(1L, (long)Math.Round(baseMesActual * (double)impulsoEfectivo));
            double brutoExtra = copiasExtra * (double)Mathf.Max(1f, ciclo.precioVenta);
            long netoExtra = Math.Max(0L, (long)Math.Round(brutoExtra * FactorIngresoNeto));
            long comisionExtra = Math.Max(0L, (long)Math.Round(brutoExtra) - netoExtra);

            ciclo.ventasUltimoMes += copiasExtra;
            ciclo.ingresosNetosUltimoMes += netoExtra;
            ciclo.ventasAcumuladas += copiasExtra;
            ciclo.ingresosNetosAcumulados += netoExtra;
            ciclo.comisionPlataformaAcumulada += comisionExtra;

            if (ciclo.historialCopiasMensuales != null && mesIdx < ciclo.historialCopiasMensuales.Count)
            {
                ciclo.historialCopiasMensuales[mesIdx] += copiasExtra;
                if (ciclo.historialCurva != null && mesIdx < ciclo.historialCurva.Count)
                {
                    ciclo.historialCurva[mesIdx] = (ciclo.historialCopiasMensuales[mesIdx] / (float)Math.Max(1L, ciclo.ventasMes1Base)) * 100f;
                }
            }
            if (ciclo.historialIngresosNetosMensuales != null && mesIdx < ciclo.historialIngresosNetosMensuales.Count)
            {
                ciclo.historialIngresosNetosMensuales[mesIdx] += netoExtra;
            }

            // Dejar un 25% de inercia del impulso para el mes siguiente si aún quedan meses
            if (ciclo.mesActual < DuracionCicloMeses)
            {
                ciclo.multiplicadorImpulsoPendiente += impulsoEfectivo * 0.25f;
            }

            if (studioHudController != null && netoExtra > 0L)
            {
                studioHudController.SumarDinero(netoExtra);
            }

            VideoJuegos.DatosProyectoVideojuego proyecto = BuscarProyectoEnHistorial(ciclo.idJuego, ciclo.nombreJuego);
            SincronizarTotalesEnProyecto(ciclo, proyecto);

            Debug.Log($"[VentasMensualesJuego] Impulso aplicado a '{ciclo.nombreJuego}' (Mes {ciclo.mesActual}, efect. {efectividad * 100f:0}%): +{copiasExtra:N0} copias, +${netoExtra:N0} USD netos.");
            OnListaCiclosActualizada?.Invoke();
            return true;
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

        public static float ObtenerPrecioVentaEfectivo(VideoJuegos.DatosProyectoVideojuego proyecto, int anoReferencia)
        {
            if (proyecto == null) return 30f;

            if (proyecto.lanzamiento != null)
            {
                if (proyecto.lanzamiento.modeloPrecio == ModeloPrecioJuego.FreeToPlay)
                {
                    return 8f; // ARPU base F2P consistente con SistemaResenasJuego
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
                    if (c != null && !c.finalizado && c.mesActual <= DuracionCicloMeses)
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
                    if (c == null || c.finalizado || c.mesActual > DuracionCicloMeses) continue;
                    if (c.historialCurva == null) c.historialCurva = new List<float>();
                    if (c.historialCopiasMensuales == null) c.historialCopiasMensuales = new List<long>();
                    if (c.historialIngresosNetosMensuales == null) c.historialIngresosNetosMensuales = new List<long>();
                    if (c.ventasMes1Base <= 0L) c.ventasMes1Base = 1L;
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
