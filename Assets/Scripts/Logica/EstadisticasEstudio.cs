using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum CriterioOrdenRanking
    {
        Dinero = 0,
        Fans = 1,
        PremiosGoty = 2,
        Juegos = 3,
        NotaPromedio = 4
    }

    /// <summary>
    /// Resumen consolidado de estadísticas propias del estudio del jugador (Pestañas 1 y 2).
    /// </summary>
    public class ResumenEstadisticasJugador
    {
        public string nombreEmpresa = "Mi Estudio";
        public string nombrePropietario = "CEO";
        public FechaCalendario fechaFundacion = new FechaCalendario(1, 1, 2000);
        public FechaCalendario fechaActual = new FechaCalendario(1, 1, 2000);

        public long dineroActualUSD;
        public long variacionDineroDesdeInicioUSD;
        public long fansTotales;
        public int puntosInvestigacion;

        public int juegosLanzados;
        public long copiasTotalesVendidas;
        public long ingresosTotalesUSD;
        public float notaPromedio;
        public int mejorNota;
        public string nombreMejorJuego = "Sin lanzamientos";

        public int totalPremiosOro;
        public int totalPremiosPlata;
        public int totalPremiosBronce;
        public int totalNominacionesTop5;

        public int contratosCumplidos;
        public int contratosActivos;

        public List<PuntoHistorialFinanciero> curvaFinanciera = new List<PuntoHistorialFinanciero>();
        public List<VideoJuegos.DatosProyectoVideojuego> juegosLanzadosLista = new List<VideoJuegos.DatosProyectoVideojuego>();
        public List<RegistroGoty> premiosOrdenados = new List<RegistroGoty>();
    }

    /// <summary>
    /// Fila del ranking global de desarrolladoras de la industria (Pestaña 3).
    /// </summary>
    public class EntradaRankingDesarrolladora
    {
        public int posicion;
        public string idEmpresa = "";
        public string nombreEmpresa = "";
        public string pais = "";
        public int anoFundacion = 2000;
        public bool esJugador;
        public long dineroEstimadoUSD;
        public long fansEstimados;
        public int juegosLanzados;
        public int premiosGotyOro;
        public int podiosTop3;
        public float notaPromedio;
        public long copiasTotalesEstimadas;
    }

    /// <summary>
    /// Motor lógico POO desacoplado de la UI que calcula:
    /// 1. Métricas propias del estudio del jugador + historial financiero + vitrina de premios GOTY.
    /// 2. Ranking comparativo de la industria combinando al estudio del jugador con las desarrolladoras
    ///    históricas de EmpresasJuegos.cs y sus lanzamientos en JuegosEmpresas.cs hasta la fecha actual.
    /// </summary>
    public static class EstadisticasEstudio
    {
        public static ResumenEstadisticasJugador ConstruirResumenJugador(
            EmpresaJugador empresaJugador,
            GotyJuego gotyManager = null,
            VentasMensualesJuego ventasManager = null)
        {
            ResumenEstadisticasJugador res = new ResumenEstadisticasJugador();
            if (empresaJugador == null) return res;

            empresaJugador.SincronizarDesdeEstadoActual();
            DatosEmpresaJugador d = empresaJugador.Datos;
            if (d == null) return res;

            res.nombreEmpresa = string.IsNullOrWhiteSpace(d.nombreEmpresa) ? "Mi Estudio" : d.nombreEmpresa;
            res.nombrePropietario = string.IsNullOrWhiteSpace(d.nombrePropietario) ? "CEO" : d.nombrePropietario;
            res.fechaFundacion = d.fechaFundacion.EsValida ? d.fechaFundacion : new FechaCalendario(1, 1, 2000);
            res.fechaActual = d.fechaActualPartida.EsValida ? d.fechaActualPartida : new FechaCalendario(1, 1, 2000);

            res.dineroActualUSD = d.dineroActualUSD;
            res.fansTotales = Math.Max(0L, d.fansTotalesEstudio);
            res.puntosInvestigacion = Math.Max(0, d.puntosInvestigacionActuales);

            // Historial financiero + punto en vivo actual
            if (d.historialFinanciero != null)
            {
                for (int i = 0; i < d.historialFinanciero.Count; i++)
                {
                    var pt = d.historialFinanciero[i];
                    if (pt != null)
                    {
                        res.curvaFinanciera.Add(new PuntoHistorialFinanciero(pt.mes, pt.ano, pt.dineroUSD, pt.fans));
                    }
                }
            }
            if (res.curvaFinanciera.Count == 0)
            {
                res.curvaFinanciera.Add(new PuntoHistorialFinanciero(res.fechaFundacion.mes, res.fechaFundacion.ano, res.dineroActualUSD, res.fansTotales));
            }
            else
            {
                var ultimo = res.curvaFinanciera[res.curvaFinanciera.Count - 1];
                if (ultimo.mes == res.fechaActual.mes && ultimo.ano == res.fechaActual.ano)
                {
                    ultimo.dineroUSD = res.dineroActualUSD;
                    ultimo.fans = res.fansTotales;
                }
                else
                {
                    res.curvaFinanciera.Add(new PuntoHistorialFinanciero(res.fechaActual.mes, res.fechaActual.ano, res.dineroActualUSD, res.fansTotales));
                }
            }
            long dineroInicialRef = res.curvaFinanciera.Count > 0 ? res.curvaFinanciera[0].dineroUSD : GameHUDController.StartingMoneyMxn;
            res.variacionDineroDesdeInicioUSD = res.dineroActualUSD - dineroInicialRef;

            // Juegos lanzados del estudio (combinando copias/ingresos de ciclos activos si aún está en curso)
            Dictionary<string, CicloVentasActivo> ciclosPorNombre = new Dictionary<string, CicloVentasActivo>(StringComparer.OrdinalIgnoreCase);
            if (ventasManager != null && ventasManager.CiclosActivos != null)
            {
                for (int i = 0; i < ventasManager.CiclosActivos.Count; i++)
                {
                    var c = ventasManager.CiclosActivos[i];
                    if (c != null && !string.IsNullOrWhiteSpace(c.nombreJuego))
                    {
                        ciclosPorNombre[c.nombreJuego.Trim()] = c;
                    }
                }
            }

            float sumaNotas = 0f;
            int conteoConNota = 0;
            if (d.juegosDesarrollados != null)
            {
                for (int i = 0; i < d.juegosDesarrollados.Count; i++)
                {
                    var j = d.juegosDesarrollados[i];
                    if (j == null || !j.finalizado) continue;

                    res.juegosLanzadosLista.Add(j);
                    long copiasJuego = Math.Max(0L, j.unidadesVendidas);
                    long ingresosJuego = (long)Math.Max(0d, Math.Round(j.ingresosAcumuladosUSD));

                    if (!string.IsNullOrWhiteSpace(j.nombreVideojuego) &&
                        ciclosPorNombre.TryGetValue(j.nombreVideojuego.Trim(), out CicloVentasActivo ciclo))
                    {
                        copiasJuego = Math.Max(copiasJuego, ciclo.ventasAcumuladas);
                        ingresosJuego = Math.Max(ingresosJuego, ciclo.ingresosNetosAcumulados);
                    }

                    res.copiasTotalesVendidas += copiasJuego;
                    res.ingresosTotalesUSD += ingresosJuego;

                    int nota = Mathf.RoundToInt(j.calificacionFinal);
                    if (nota > 0)
                    {
                        sumaNotas += nota;
                        conteoConNota++;
                        if (nota > res.mejorNota)
                        {
                            res.mejorNota = nota;
                            res.nombreMejorJuego = string.IsNullOrWhiteSpace(j.nombreVideojuego) ? "Juego sin título" : j.nombreVideojuego;
                        }
                    }
                }
            }
            res.juegosLanzados = res.juegosLanzadosLista.Count;
            res.notaPromedio = conteoConNota > 0 ? (sumaNotas / conteoConNota) : 0f;

            // Ordenar juegos lanzados de más reciente a más antiguo (y luego por nota)
            res.juegosLanzadosLista.Sort((a, b) =>
            {
                int cmpAno = b.anoLanzamiento.CompareTo(a.anoLanzamiento);
                if (cmpAno != 0) return cmpAno;
                return b.calificacionFinal.CompareTo(a.calificacionFinal);
            });

            // Exclusividades (contando activas y cumplidas dentro de contratosFirmados)
            if (d.contratosExclusividad != null && d.contratosExclusividad.contratosFirmados != null)
            {
                for (int i = 0; i < d.contratosExclusividad.contratosFirmados.Count; i++)
                {
                    var c = d.contratosExclusividad.contratosFirmados[i];
                    if (c == null) continue;
                    if (c.estado == EstadoContratoExclusividad.Cumplido)
                    {
                        res.contratosCumplidos++;
                    }
                    else if (c.estado == EstadoContratoExclusividad.AceptadoEnCartera)
                    {
                        res.contratosActivos++;
                    }
                }
            }

            // Premios y Trofeos GOTY (consolidando RegistrosGoty y TrofeosGoty sin duplicados)
            DatosPersistenciaGoty gotyData = gotyManager != null
                ? gotyManager.HistorialTrofeos.ExportarDatos()
                : d.historialPremiosGoty;

            HashSet<string> clavesPremios = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (gotyData != null)
            {
                if (gotyData.registrosGoty != null)
                {
                    for (int i = 0; i < gotyData.registrosGoty.Count; i++)
                    {
                        var r = gotyData.registrosGoty[i];
                        if (r == null) continue;
                        string clave = $"{r.ano}|{r.nombreJuego}|{r.posicionObtenida}";
                        if (!clavesPremios.Add(clave)) continue;

                        res.premiosOrdenados.Add(r);
                        if (r.posicionObtenida == 1) res.totalPremiosOro++;
                        else if (r.posicionObtenida == 2) res.totalPremiosPlata++;
                        else if (r.posicionObtenida == 3) res.totalPremiosBronce++;
                    }
                }

                if (gotyData.trofeosGoty != null)
                {
                    for (int i = 0; i < gotyData.trofeosGoty.Count; i++)
                    {
                        var t = gotyData.trofeosGoty[i];
                        if (t == null) continue;
                        string clave = $"{t.ano}|{t.nombreJuego}|1";
                        if (!clavesPremios.Add(clave)) continue;

                        res.premiosOrdenados.Add(new RegistroGoty
                        {
                            ano = t.ano,
                            nombreJuego = t.nombreJuego,
                            posicionObtenida = 1,
                            medalla = MedallaGoty.Oro,
                            notaGeneral = t.notaGeneral,
                            copiasVendidas = t.copiasVendidasAlGanar,
                            plataformaPrincipal = t.plataformaPrincipal,
                            fechaObtencion = t.fechaObtencion
                        });
                        res.totalPremiosOro++;
                    }
                }

                res.totalNominacionesTop5 = Math.Max(gotyData.totalNominacionesJugador, res.premiosOrdenados.Count);
            }

            // Ordenar premios: más recientes primero; en empate de año, mejor posición (1.º antes que 2.º)
            res.premiosOrdenados.Sort((a, b) =>
            {
                int cmpAno = b.ano.CompareTo(a.ano);
                if (cmpAno != 0) return cmpAno;
                return a.posicionObtenida.CompareTo(b.posicionObtenida);
            });

            return res;
        }

        /// <summary>
        /// Construye el ranking comparativo de desarrolladoras de la industria (incluyendo al estudio del jugador)
        /// calculando dinero, fans, juegos y premios GOTY históricos hasta la fecha actual de la partida.
        /// </summary>
        public static List<EntradaRankingDesarrolladora> ConstruirRankingIndustria(
            ResumenEstadisticasJugador resumenJugador,
            FechaCalendario fechaActual,
            CriterioOrdenRanking criterio = CriterioOrdenRanking.Dinero)
        {
            FechaMercado fechaLimite = fechaActual.EsValida
                ? FechaMercado.DesdeFechaCalendario(fechaActual)
                : new FechaMercado(1, 1, 2000);

            int anoActual = Math.Max(2000, fechaLimite.ano);
            int ultimoAnoGotyCelebrado = (fechaLimite.mes > GotyJuego.MesGalaAnual ||
                (fechaLimite.mes == GotyJuego.MesGalaAnual && fechaLimite.dia >= GotyJuego.DiaGalaAnual))
                ? anoActual
                : (anoActual - 1);

            IReadOnlyList<DatosJuegoEmpresa> catalogoJuegos = JuegosEmpresas.ObtenerCatalogoCompleto();
            IReadOnlyList<DatosEmpresaJuego> catalogoEmpresas = EmpresasJuegos.Catalogo;

            // 1. Precalcular premios GOTY históricos por año (Top 3 por notaGeneral + desempate ventasAno)
            Dictionary<string, int> orosPorNombreEmpresa = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> podiosPorNombreEmpresa = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int y = 2000; y <= ultimoAnoGotyCelebrado; y++)
            {
                List<DatosJuegoEmpresa> delAno = new List<DatosJuegoEmpresa>();
                for (int i = 0; i < catalogoJuegos.Count; i++)
                {
                    if (catalogoJuegos[i].fechaSalida.ano == y)
                    {
                        delAno.Add(catalogoJuegos[i]);
                    }
                }
                delAno.Sort((a, b) =>
                {
                    int cmpNota = b.notaGeneral.CompareTo(a.notaGeneral);
                    if (cmpNota != 0) return cmpNota;
                    return b.ventasAno.CompareTo(a.ventasAno);
                });

                int top = Math.Min(3, delAno.Count);
                for (int k = 0; k < top; k++)
                {
                    string nomEmp = delAno[k].NombreEmpresa;
                    podiosPorNombreEmpresa[nomEmp] = podiosPorNombreEmpresa.TryGetValue(nomEmp, out int p) ? p + 1 : 1;
                    if (k == 0)
                    {
                        orosPorNombreEmpresa[nomEmp] = orosPorNombreEmpresa.TryGetValue(nomEmp, out int o) ? o + 1 : 1;
                    }
                }
            }

            // 2. Agrupar empresas únicas por nombre (evitando duplicados como firaxis / firaxis_games)
            Dictionary<string, DatosEmpresaJuego> empresasUnicas = new Dictionary<string, DatosEmpresaJuego>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < catalogoEmpresas.Count; i++)
            {
                DatosEmpresaJuego emp = catalogoEmpresas[i];
                if (emp == null || string.IsNullOrWhiteSpace(emp.nombre)) continue;
                if (emp.anoFundacion > anoActual) continue; // Solo mostrar desarrolladoras que ya existen en este año

                if (!empresasUnicas.ContainsKey(emp.nombre))
                {
                    empresasUnicas[emp.nombre] = emp;
                }
            }

            // 3. Acumular lanzamientos históricos hasta fechaLimite por nombre de empresa
            Dictionary<string, List<DatosJuegoEmpresa>> juegosPorEmpresa = new Dictionary<string, List<DatosJuegoEmpresa>>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < catalogoJuegos.Count; i++)
            {
                DatosJuegoEmpresa j = catalogoJuegos[i];
                if (j == null || !j.fechaSalida.EsValida || j.fechaSalida > fechaLimite) continue;

                string nomEmp = j.NombreEmpresa;
                if (!juegosPorEmpresa.TryGetValue(nomEmp, out List<DatosJuegoEmpresa> lista))
                {
                    lista = new List<DatosJuegoEmpresa>();
                    juegosPorEmpresa[nomEmp] = lista;
                }
                lista.Add(j);
            }

            // 4. Calcular métricas financieras y de fans coherentes con la época para cada desarrolladora
            List<EntradaRankingDesarrolladora> ranking = new List<EntradaRankingDesarrolladora>(empresasUnicas.Count + 1);
            foreach (var kv in empresasUnicas)
            {
                DatosEmpresaJuego emp = kv.Value;
                juegosPorEmpresa.TryGetValue(emp.nombre, out List<DatosJuegoEmpresa> lanzados);
                int cantJuegos = lanzados != null ? lanzados.Count : 0;

                // Capital base según trayectoria histórica previa al 2000 (estudios veteranos arrancan más fuertes)
                int anosPrevios = Mathf.Clamp(2000 - emp.anoFundacion, 0, 25);
                int anosActivosDesde2000 = Mathf.Clamp(anoActual - Math.Max(2000, emp.anoFundacion), 0, 30);
                double capitalBase = 25_000_000d + (anosPrevios * 14_500_000d) + (anosActivosDesde2000 * 5_500_000d);

                // Base inicial de fans para estudios veteranos
                double fansEstimados = 40_000d + (anosPrevios * 55_000d) + (anosActivosDesde2000 * 18_000d);

                long copiasTotales = 0L;
                float sumaNotas = 0f;

                if (lanzados != null)
                {
                    for (int i = 0; i < lanzados.Count; i++)
                    {
                        DatosJuegoEmpresa j = lanzados[i];
                        copiasTotales += Math.Max(0L, j.ventasAno);
                        sumaNotas += j.notaGeneral;

                        // Ingreso neto estimado por título (precio promedio de la época * 55% margen neto tras tiendas y desarrollo)
                        double precioEpoca = j.fechaSalida.ano < 2011 ? 35d : (j.fechaSalida.ano < 2021 ? 52d : 65d);
                        capitalBase += j.ventasAno * precioEpoca * 0.55d;

                        // Conversión realista de copias y nota a base de fans fieles
                        double factorCalidad = j.notaGeneral >= 90 ? 0.16d : (j.notaGeneral >= 80 ? 0.11d : 0.06d);
                        fansEstimados += j.ventasAno * factorCalidad;
                    }
                }

                // Ajuste por perfiles de gigantes globales históricos (Nintendo, Rockstar, Blizzard, Valve, Capcom, Ubisoft)
                string idNorm = (emp.id ?? "").ToLowerInvariant();
                if (idNorm == "nintendo_epd") { capitalBase += 420_000_000d; fansEstimados += 2_200_000d; }
                else if (idNorm == "blizzard" || idNorm == "valve" || idNorm == "capcom" || idNorm == "square_enix" || idNorm == "ubisoft" || idNorm == "konami")
                {
                    capitalBase += 160_000_000d;
                    fansEstimados += 850_000d;
                }
                else if (idNorm == "rockstar_games" || idNorm == "bethesda" || idNorm == "epic_games" || idNorm == "riot_games")
                {
                    capitalBase += 110_000_000d;
                    fansEstimados += 520_000d;
                }

                orosPorNombreEmpresa.TryGetValue(emp.nombre, out int oros);
                podiosPorNombreEmpresa.TryGetValue(emp.nombre, out int podios);

                // Bono de prestigio y fans por premios GOTY ganados
                fansEstimados += (oros * 180_000d) + ((podios - oros) * 65_000d);

                ranking.Add(new EntradaRankingDesarrolladora
                {
                    idEmpresa = emp.id,
                    nombreEmpresa = emp.nombre,
                    pais = emp.pais,
                    anoFundacion = emp.anoFundacion,
                    esJugador = false,
                    dineroEstimadoUSD = (long)Math.Round(capitalBase),
                    fansEstimados = (long)Math.Round(fansEstimados),
                    juegosLanzados = cantJuegos,
                    premiosGotyOro = oros,
                    podiosTop3 = podios,
                    notaPromedio = cantJuegos > 0 ? (sumaNotas / cantJuegos) : 0f,
                    copiasTotalesEstimadas = copiasTotales
                });
            }

            // 5. Insertar la empresa del jugador con sus datos reales en vivo
            if (resumenJugador != null)
            {
                ranking.Add(new EntradaRankingDesarrolladora
                {
                    idEmpresa = "__jugador__",
                    nombreEmpresa = resumenJugador.nombreEmpresa,
                    pais = $"CEO: {resumenJugador.nombrePropietario}",
                    anoFundacion = resumenJugador.fechaFundacion.ano,
                    esJugador = true,
                    dineroEstimadoUSD = resumenJugador.dineroActualUSD,
                    fansEstimados = resumenJugador.fansTotales,
                    juegosLanzados = resumenJugador.juegosLanzados,
                    premiosGotyOro = resumenJugador.totalPremiosOro,
                    podiosTop3 = resumenJugador.totalPremiosOro + resumenJugador.totalPremiosPlata + resumenJugador.totalPremiosBronce,
                    notaPromedio = resumenJugador.notaPromedio,
                    copiasTotalesEstimadas = resumenJugador.copiasTotalesVendidas
                });
            }

            // 6. Ordenar según criterio seleccionado
            ranking.Sort((a, b) =>
            {
                int cmp = criterio switch
                {
                    CriterioOrdenRanking.Fans => b.fansEstimados.CompareTo(a.fansEstimados),
                    CriterioOrdenRanking.PremiosGoty => CompararPremios(a, b),
                    CriterioOrdenRanking.Juegos => b.juegosLanzados.CompareTo(a.juegosLanzados),
                    CriterioOrdenRanking.NotaPromedio => b.notaPromedio.CompareTo(a.notaPromedio),
                    _ => b.dineroEstimadoUSD.CompareTo(a.dineroEstimadoUSD)
                };

                if (cmp != 0) return cmp;
                int cmpDin = b.dineroEstimadoUSD.CompareTo(a.dineroEstimadoUSD);
                if (cmpDin != 0) return cmpDin;
                return b.fansEstimados.CompareTo(a.fansEstimados);
            });

            for (int i = 0; i < ranking.Count; i++)
            {
                ranking[i].posicion = i + 1;
            }

            return ranking;
        }

        private static int CompararPremios(EntradaRankingDesarrolladora a, EntradaRankingDesarrolladora b)
        {
            int cmpOro = b.premiosGotyOro.CompareTo(a.premiosGotyOro);
            if (cmpOro != 0) return cmpOro;
            return b.podiosTop3.CompareTo(a.podiosTop3);
        }

        public static string FormatearDineroCorto(long usd)
        {
            string signo = usd < 0 ? "-" : "";
            double abs = Math.Abs((double)usd);
            if (abs >= 1_000_000_000d) return $"{signo}${abs / 1_000_000_000d:0.00}B";
            if (abs >= 1_000_000d) return $"{signo}${abs / 1_000_000d:0.00}M";
            if (abs >= 1_000d) return $"{signo}${abs / 1_000d:0.0}K";
            return $"{signo}${abs:0}";
        }
    }
}
