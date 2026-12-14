using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public struct ResumenPortConfigurado
    {
        public int anosDiferencia;
        public float factorAntiguedad;
        public string etiquetaAntiguedad;
        public long costoTotalUSD;
        public int semanasEstimadas;
        public long copiasProyectadasAprox;
        public long baseInstaladaDestino;
        public string resumenPlataformasDestino;
    }

    /// <summary>
    /// Lógica POO modular para el Sistema de Ports a otras Consolas/Plataformas:
    /// - Permite tomar cualquier juego ya lanzado por el estudio y portearlo a consolas/plataformas
    ///   donde todavía NO haya salido.
    /// - Respeta contratos de exclusividad vigentes y compatibilidad de Motor Gráfico / Hardware.
    /// - Aplica una curva realista de decaimiento por antigüedad:
    ///   * 0–1 año: 90%–100% de impacto (casi como estreno nuevo en esa consola)
    ///   * 2 años: 76% | 3 años: 60% | 4 años: 45% | 5 años: 33% | 6 años: 24% | 7+ años: 14%–20%.
    /// - Calcula costos y semanas reducidas (4–12 semanas) y evalúa el lanzamiento del Port para
    ///   alimentar la gráfica dinámica de ventas mensuales durante toda la vida útil de las consolas destino.
    /// </summary>
    public static class SistemaPortsJuego
    {
        /// <summary>
        /// Devuelve el multiplicador de impacto comercial (0.14 – 1.00) según los años transcurridos
        /// entre el lanzamiento original y el año actual del port.
        /// </summary>
        public static float CalcularFactorAntiguedadPort(int anosDiferencia)
        {
            int anos = Mathf.Max(0, anosDiferencia);
            return anos switch
            {
                0 => 1.00f,
                1 => 0.90f,
                2 => 0.76f,
                3 => 0.60f,
                4 => 0.45f,
                5 => 0.33f,
                6 => 0.24f,
                _ => Mathf.Max(0.14f, 0.24f - ((anos - 6) * 0.025f))
            };
        }

        public static string ObtenerEtiquetaAntiguedadPort(int anosDiferencia)
        {
            int anos = Mathf.Max(0, anosDiferencia);
            int pct = Mathf.RoundToInt(CalcularFactorAntiguedadPort(anos) * 100f);
            if (anos <= 1) return $"Port reciente ({anos} año{(anos == 1 ? "" : "s")}) • Impacto {pct}% (Alto)";
            if (anos <= 2) return $"Port oportuno ({anos} años) • Impacto {pct}% (Bueno)";
            if (anos <= 4) return $"Port tardío ({anos} años) • Impacto {pct}% (Moderado)";
            return $"Relanzamiento clásico ({anos} años) • Impacto {pct}% (Reducido)";
        }

        /// <summary>
        /// Devuelve todos los juegos originales ya lanzados por el estudio (excluyendo ports previos
        /// para que el catálogo siempre parta del juego base).
        /// </summary>
        public static List<VideoJuegos.DatosProyectoVideojuego> ObtenerJuegosLanzadosElegibles(VideoJuegos logicaVideoJuegos)
        {
            var lista = new List<VideoJuegos.DatosProyectoVideojuego>();
            if (logicaVideoJuegos == null || logicaVideoJuegos.HistorialVideojuegosCreados == null) return lista;

            var hist = logicaVideoJuegos.HistorialVideojuegosCreados;
            for (int i = hist.Count - 1; i >= 0; i--)
            {
                var j = hist[i];
                if (j == null || !j.finalizado || j.esPortConsola) continue;
                lista.Add(j);
            }
            return lista;
        }

        /// <summary>
        /// Verifica si un juego lanzado sigue bloqueado por un contrato de exclusividad vigente.
        /// </summary>
        public static bool EstaBloqueadoPorExclusividad(
            VideoJuegos.DatosProyectoVideojuego juegoOriginal,
            FechaCalendario fechaActual,
            Exclusividad exclusividadManager,
            out string motivo)
        {
            motivo = "";
            if (juegoOriginal == null || exclusividadManager == null) return false;

            // Verificar contratos firmados vinculados a este juego (respetando permanencia o plazo en años)
            var firmadas = exclusividadManager.ExclusividadFirmadas;
            if (firmadas != null)
            {
                for (int i = 0; i < firmadas.Count; i++)
                {
                    Empresas c = firmadas[i];
                    if (c == null) continue;
                    if (!string.Equals(c.nombreJuegoVinculado, juegoOriginal.nombreVideojuego, StringComparison.OrdinalIgnoreCase)) continue;

                    if (c.EsPermanente)
                    {
                        motivo = $"Exclusividad permanente con {c.nombreEmpresa}: no se puede portear a otras plataformas.";
                        return true;
                    }

                    int anosExcl = Mathf.Max(1, c.duracionAnos);
                    int anoFin = (juegoOriginal.anoLanzamiento >= 2000 ? juegoOriginal.anoLanzamiento : 2000) + anosExcl;
                    if (fechaActual.ano < anoFin)
                    {
                        motivo = $"Exclusividad vigente con {c.nombreEmpresa} hasta {anoFin} ({anosExcl} año(s) de plazo).";
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool JuegoYaSalioEnConsola(VideoJuegos.DatosProyectoVideojuego juego, string idConsola)
        {
            if (juego == null || juego.lanzamiento == null || string.IsNullOrWhiteSpace(idConsola)) return false;
            return juego.lanzamiento.EstaConsolaSeleccionada(idConsola);
        }

        public static bool JuegoYaSalioEnPlataformaAbierta(VideoJuegos.DatosProyectoVideojuego juego, PlataformaLanzamiento plat)
        {
            if (juego == null || juego.lanzamiento == null) return false;
            return juego.lanzamiento.EstaPlataformaActiva(plat);
        }

        /// <summary>
        /// Calcula presupuesto, semanas, base instalada destino y proyección aproximada del Port
        /// para las consolas/plataformas seleccionadas.
        /// </summary>
        public static ResumenPortConfigurado EvaluarConfiguracionPort(
            VideoJuegos.DatosProyectoVideojuego juegoOriginal,
            List<string> idsConsolasDestino,
            bool incluirPC,
            bool incluirIOS,
            bool incluirAndroid,
            FechaCalendario fechaActual,
            ConsolasJuego consolasJuego,
            Empleados empleadosManager)
        {
            var res = new ResumenPortConfigurado();
            if (juegoOriginal == null) return res;

            int anoOrig = juegoOriginal.anoLanzamiento >= 2000 ? juegoOriginal.anoLanzamiento : fechaActual.ano;
            int anosDif = Mathf.Max(0, fechaActual.ano - anoOrig);
            float factorAnt = CalcularFactorAntiguedadPort(anosDif);

            long costoLicencias = 0L;
            int semanasPorteo = 0;
            long baseDestino = 0L;
            int cantPlataformas = 0;
            var nombresPlat = new List<string>();

            if (idsConsolasDestino != null && consolasJuego != null)
            {
                for (int i = 0; i < idsConsolasDestino.Count; i++)
                {
                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(idsConsolasDestino[i], consolasJuego);
                    if (c == null) continue;
                    costoLicencias += Math.Max(0L, (long)Mathf.Round(c.costoLicenciaUSD));
                    semanasPorteo += Mathf.Max(1, c.semanasPorteo);
                    baseDestino += c.CalcularBaseInstaladaActiva(fechaActual, incluirProyeccionDevKit: false);
                    nombresPlat.Add(c.nombreConsola);
                    cantPlataformas++;
                }
            }

            if (incluirPC)
            {
                semanasPorteo += 2;
                baseDestino += Math.Max(4_000_000L, (long)(4_000_000L + (fechaActual.ano - 2000) * 650_000L));
                nombresPlat.Add("PC");
                cantPlataformas++;
            }
            if (incluirIOS)
            {
                DefinicionPlataforma def = LanzamientosJuegos.ObtenerDefinicionPlataforma(PlataformaLanzamiento.IOSAppStore);
                costoLicencias += (long)Mathf.Round(def.costoLicenciaYPorteoUSD);
                semanasPorteo += Math.Max(1, def.semanasExtraPorteo);
                baseDestino += 6_500_000L;
                nombresPlat.Add("iOS");
                cantPlataformas++;
            }
            if (incluirAndroid)
            {
                DefinicionPlataforma def = LanzamientosJuegos.ObtenerDefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay);
                costoLicencias += (long)Mathf.Round(def.costoLicenciaYPorteoUSD);
                semanasPorteo += Math.Max(1, def.semanasExtraPorteo);
                baseDestino += 8_000_000L;
                nombresPlat.Add("Android");
                cantPlataformas++;
            }

            long costoIngenieriaPorPlat = juegoOriginal.escalaProduccion switch
            {
                EscalaProduccion.TripleA => 550_000L,
                EscalaProduccion.DobleA => 220_000L,
                _ => 80_000L
            };

            long costoTotal = costoLicencias + (cantPlataformas * costoIngenieriaPorPlat);

            // Semanas: 3 base + semanas de porteo (reducidas por Motor Cross-Gen y Velocidad del equipo)
            int semanasBrutas = cantPlataformas > 0 ? (3 + semanasPorteo) : 0;
            if (semanasBrutas > 0)
            {
                if (juegoOriginal.nivelConsolasMotor >= 5) semanasBrutas = Mathf.Max(3, Mathf.RoundToInt(semanasBrutas * 0.60f));
                else if (juegoOriginal.nivelConsolasMotor >= 4) semanasBrutas = Mathf.Max(3, Mathf.RoundToInt(semanasBrutas * 0.85f));

                if (empleadosManager != null && empleadosManager.TotalContratados > 0)
                {
                    float redVel = empleadosManager.ObtenerReduccionSemanasPorVelocidadPorcentaje() / 100f;
                    semanasBrutas = Mathf.Max(3, Mathf.RoundToInt(semanasBrutas * (1f - redVel)));
                }
            }

            // Estimación aproximada de copias en las nuevas plataformas
            float notaRef = Mathf.Clamp(juegoOriginal.calificacionFinal > 0f ? juegoOriginal.calificacionFinal : 72f, 20f, 100f);
            float factorNota = Mathf.Pow(notaRef / 80f, 1.45f);
            float ratioAdopcion = juegoOriginal.escalaProduccion switch
            {
                EscalaProduccion.TripleA => 0.048f,
                EscalaProduccion.DobleA => 0.030f,
                _ => 0.017f
            };
            long copiasAprox = cantPlataformas > 0
                ? Math.Max(5_000L, (long)Math.Round(baseDestino * (double)ratioAdopcion * factorNota * factorAnt))
                : 0L;

            res.anosDiferencia = anosDif;
            res.factorAntiguedad = factorAnt;
            res.etiquetaAntiguedad = ObtenerEtiquetaAntiguedadPort(anosDif);
            res.costoTotalUSD = costoTotal;
            res.semanasEstimadas = semanasBrutas;
            res.copiasProyectadasAprox = copiasAprox;
            res.baseInstaladaDestino = baseDestino;
            res.resumenPlataformasDestino = nombresPlat.Count > 0 ? string.Join(", ", nombresPlat) : "Ninguna";
            return res;
        }

        /// <summary>
        /// Construye el proyecto ejecutable de Port listo para entrar en DesarrolloJuegoManager.IniciarDesarrollo().
        /// </summary>
        public static VideoJuegos.DatosProyectoVideojuego ConstruirProyectoPort(
            VideoJuegos.DatosProyectoVideojuego juegoOriginal,
            List<string> idsConsolasDestino,
            bool incluirPC,
            bool incluirIOS,
            bool incluirAndroid,
            FechaCalendario fechaActual,
            ConsolasJuego consolasJuego,
            Empleados empleadosManager)
        {
            if (juegoOriginal == null) return null;

            ResumenPortConfigurado resumen = EvaluarConfiguracionPort(
                juegoOriginal, idsConsolasDestino, incluirPC, incluirIOS, incluirAndroid,
                fechaActual, consolasJuego, empleadosManager);

            var lanzamientoPort = new DatosLanzamientoProyecto
            {
                modeloPrecio = juegoOriginal.lanzamiento != null ? juegoOriginal.lanzamiento.modeloPrecio : ModeloPrecioJuego.PagoPremium,
                precioVentaUSD = juegoOriginal.lanzamiento != null ? juegoOriginal.lanzamiento.precioVentaUSD : 40,
                platPC = incluirPC,
                platIOS = incluirIOS,
                platAndroid = incluirAndroid,
                idsConsolasSeleccionadas = idsConsolasDestino != null ? new List<string>(idsConsolasDestino) : new List<string>()
            };

            string etiquetaPlat = resumen.resumenPlataformasDestino;
            if (etiquetaPlat.Length > 22) etiquetaPlat = $"{(idsConsolasDestino?.Count ?? 0) + (incluirPC ? 1 : 0) + (incluirIOS ? 1 : 0) + (incluirAndroid ? 1 : 0)} plat.";

            int anoOrig = juegoOriginal.anoLanzamiento >= 2000 ? juegoOriginal.anoLanzamiento : fechaActual.ano;

            var port = new VideoJuegos.DatosProyectoVideojuego
            {
                idProyecto = $"port_{juegoOriginal.idProyecto}_{DateTime.UtcNow.Ticks}",
                nombreVideojuego = $"{juegoOriginal.nombreVideojuego} (Port: {etiquetaPlat})",
                tipoProyecto = juegoOriginal.tipoProyecto,
                idMotorGrafico = juegoOriginal.idMotorGrafico,
                nombreMotorGrafico = juegoOriginal.nombreMotorGrafico,
                versionMotorGrafico = juegoOriginal.versionMotorGrafico,
                esMotorPropio = juegoOriginal.esMotorPropio,
                costoLicenciaMotorUSD = 0f,
                porcentajeRegaliaMotor = juegoOriginal.porcentajeRegaliaMotor,
                nivelPotenciaMotor = juegoOriginal.nivelPotenciaMotor,
                nivelOptimizacionMotor = juegoOriginal.nivelOptimizacionMotor,
                nivelTecnologiasMotor = juegoOriginal.nivelTecnologiasMotor,
                nivelConsolasMotor = juegoOriginal.nivelConsolasMotor,
                nivelProductividadMotor = juegoOriginal.nivelProductividadMotor,
                idTematica = juegoOriginal.idTematica,
                nombreTematica = juegoOriginal.nombreTematica,
                idGenero = juegoOriginal.idGenero,
                nombreGenero = juegoOriginal.nombreGenero,
                sinergiaTematicaGenero = juegoOriginal.sinergiaTematicaGenero,
                dimension = juegoOriginal.dimension,
                idDimension = juegoOriginal.idDimension,
                nombreDimension = juegoOriginal.nombreDimension,
                idEstiloVisual = juegoOriginal.idEstiloVisual,
                nombreEstiloVisual = juegoOriginal.nombreEstiloVisual,
                clasificacionEdad = juegoOriginal.clasificacionEdad,
                etiquetaClasificacionUI = juegoOriginal.etiquetaClasificacionUI,
                escalaProduccion = juegoOriginal.escalaProduccion,
                siglaEscalaProduccion = juegoOriginal.siglaEscalaProduccion,
                nombreEscalaProduccion = juegoOriginal.nombreEscalaProduccion,
                calidadGrafica = juegoOriginal.calidadGrafica,
                calidadTecnica = juegoOriginal.calidadTecnica != null ? juegoOriginal.calidadTecnica.Clonar() : new DatosCalidadTecnicaProyecto(),
                mecanicasSistemas = juegoOriginal.mecanicasSistemas != null ? juegoOriginal.mecanicasSistemas.Clonar() : new DatosMecanicasSistemasProyecto(),
                mundoProgresion = juegoOriginal.mundoProgresion != null ? juegoOriginal.mundoProgresion.Clonar() : new DatosMundoProgresionProyecto(),
                lanzamiento = lanzamientoPort,
                costoTotalEstimadoUSD = resumen.costoTotalUSD,
                semanasTotalesEstimadas = Mathf.Max(3, resumen.semanasEstimadas),
                anoInicioDesarrollo = fechaActual.ano,
                anoLanzamiento = fechaActual.ano,
                porcentajeHypeProyecto = Mathf.Clamp(juegoOriginal.porcentajeHypeProyecto * resumen.factorAntiguedad, 15f, 95f),
                consolasConservadasAlIniciar = idsConsolasDestino != null ? new List<string>(idsConsolasDestino) : new List<string>(),
                // Metadatos del Port
                esPortConsola = true,
                idJuegoOriginalPort = juegoOriginal.idProyecto,
                nombreJuegoOriginalPort = juegoOriginal.nombreVideojuego,
                anoLanzamientoOriginalPort = anoOrig,
                anosDiferenciaPort = resumen.anosDiferencia,
                factorAntiguedadPort = resumen.factorAntiguedad,
                notaOriginalPort = juegoOriginal.calificacionFinal > 0f ? juegoOriginal.calificacionFinal : 72f
            };

            return port;
        }

        /// <summary>
        /// Evalúa un Port recién terminado al presionar LANZAR JUEGO:
        /// - Toma como ancla la nota del juego original, ajustada por bugs del port y rendimiento en el hardware destino.
        /// - Calcula las copias proyectadas SOLO para el nuevo mercado destino multiplicado por el factor de antigüedad.
        /// </summary>
        public static InformeResenasLanzamiento EvaluarLanzamientoPort(
            VideoJuegos.DatosProyectoVideojuego port,
            int bugsFinales,
            FechaCalendario fechaLanzamiento,
            ConsolasJuego consolasJuego)
        {
            int anoOrig = port.anoLanzamientoOriginalPort >= 2000 ? port.anoLanzamientoOriginalPort : fechaLanzamiento.ano;
            int anosDif = Mathf.Max(0, fechaLanzamiento.ano - anoOrig);
            float factorAnt = CalcularFactorAntiguedadPort(anosDif);
            port.anosDiferenciaPort = anosDif;
            port.factorAntiguedadPort = factorAnt;

            var resHw = PotenciaGraficaHardware.EvaluarProyectoCompleto(port, fechaLanzamiento.ano, consolasJuego);
            float penHw = (resHw.penalizacionNotaTechForge + resHw.penalizacionNotaPlayerVoice) * 0.5f;
            float penBugs = Mathf.Min(18f, bugsFinales * 1.4f);

            // Pequeña erosión visual si han pasado 5+ años respecto a los estándares actuales
            float penEdad = anosDif >= 5 ? Mathf.Min(8f, (anosDif - 4) * 1.5f) : 0f;

            float notaBasePort = Mathf.Clamp(port.notaOriginalPort - penBugs - penHw - penEdad, 25f, 99f);

            string[] nombresEmp = { "PixelCritics", "ArcadePulse", "LoreMaster", "TechForge", "PlayerVoice" };
            string[] enfoques = { "Adaptación General", "Jugabilidad en Consola", "Fidelidad Audiovisual", "Rendimiento del Port", "Valor para la Comunidad" };

            var informe = new InformeResenasLanzamiento
            {
                nombreVideojuego = port.nombreVideojuego,
                escala = port.escalaProduccion,
                anoLanzamiento = fechaLanzamiento.ano,
                bugsRestantes = bugsFinales,
                metaPuntosEsperada = 100,
                puntosDiseno = 50,
                puntosTecnologia = 50
            };

            int suma = 0;
            for (int i = 0; i < 5; i++)
            {
                float ajusteEmp = i == 3 ? -penBugs * 0.4f - penHw * 0.5f : UnityEngine.Random.Range(-3f, 3f);
                int nota = Mathf.Clamp(Mathf.RoundToInt(notaBasePort + ajusteEmp), 20, 100);
                suma += nota;

                string com = nota >= 85
                    ? $"Excelente port de {port.nombreJuegoOriginalPort}: aprovecha muy bien el nuevo hardware y mantiene toda su calidad."
                    : (nota >= 70
                        ? $"Adaptación sólida de {port.nombreJuegoOriginalPort} a nuevas plataformas, ideal para quienes no lo jugaron en {anoOrig}."
                        : $"El port de {port.nombreJuegoOriginalPort} acusa problemas técnicos o el paso de los años ({anosDif} años desde su estreno).");

                informe.resenas.Add(new ResenaIndividual
                {
                    empresa = (EmpresaResena)i,
                    nombreEmpresa = nombresEmp[i],
                    enfoqueCorto = enfoques[i],
                    calificacionFinal = nota,
                    comentario = com
                });
            }

            informe.notaFinal = Mathf.Clamp(Mathf.RoundToInt(suma / 5f), 0, 100);
            informe.categoriaRecepcion = SistemaFansEstudio.ClasificarNota(informe.notaFinal);

            // Etiqueta clara de antigüedad del Port
            informe.etiquetasAvisoEspeciales.Add($"PORT ({ObtenerEtiquetaAntiguedadPort(anosDif)})");

            // Calcular ventas reales en el nuevo mercado destino
            ResumenPortConfigurado resMercado = EvaluarConfiguracionPort(
                port,
                port.lanzamiento?.idsConsolasSeleccionadas,
                port.lanzamiento != null && port.lanzamiento.platPC,
                port.lanzamiento != null && port.lanzamiento.platIOS,
                port.lanzamiento != null && port.lanzamiento.platAndroid,
                fechaLanzamiento,
                consolasJuego,
                null);

            float multCicloConsolas = 1.0f;
            if (port.resultadosConsolasAlLanzar != null && port.resultadosConsolasAlLanzar.Count > 0)
            {
                float sumaCiclo = 0f;
                for (int i = 0; i < port.resultadosConsolasAlLanzar.Count; i++)
                {
                    sumaCiclo += Mathf.Clamp(port.resultadosConsolasAlLanzar[i].multiplicadorVentasPorCiclo, 0.25f, 1.0f);
                }
                multCicloConsolas = sumaCiclo / port.resultadosConsolasAlLanzar.Count;
            }
            float multNota = Mathf.Pow(Mathf.Max(20f, informe.notaFinal) / 80f, 1.45f);
            float factorEscala = port.escalaProduccion switch
            {
                EscalaProduccion.TripleA => 0.050f,
                EscalaProduccion.DobleA => 0.032f,
                _ => 0.018f
            };

            long copiasEstimadas = Math.Max(4_000L, (long)Math.Round(
                resMercado.baseInstaladaDestino * (double)factorEscala * multNota * factorAnt * multCicloConsolas * resHw.multiplicadorVentasPromedioHardware));

            informe.copiasVendidasEstimadas = copiasEstimadas;
            float precio = port.lanzamiento != null && port.lanzamiento.precioVentaUSD > 0 ? port.lanzamiento.precioVentaUSD : 35f;
            informe.ingresosEstimadosUSD = (float)Math.Round(copiasEstimadas * (double)precio * 0.70d);
            return informe;
        }

        /// <summary>
        /// Marca las nuevas consolas/plataformas del Port dentro del juego original para que no se pueda
        /// volver a portear dos veces a la misma consola.
        /// </summary>
        public static void RegistrarPlataformasPorteadasEnOriginal(
            VideoJuegos logicaVideoJuegos,
            VideoJuegos.DatosProyectoVideojuego portLanzado)
        {
            if (logicaVideoJuegos == null || portLanzado == null || !portLanzado.esPortConsola) return;
            var hist = logicaVideoJuegos.HistorialVideojuegosCreados;
            if (hist == null) return;

            for (int i = 0; i < hist.Count; i++)
            {
                var orig = hist[i];
                if (orig == null || orig.esPortConsola) continue;
                bool coincide = (!string.IsNullOrWhiteSpace(portLanzado.idJuegoOriginalPort) &&
                                 string.Equals(orig.idProyecto, portLanzado.idJuegoOriginalPort, StringComparison.Ordinal))
                                || string.Equals(orig.nombreVideojuego, portLanzado.nombreJuegoOriginalPort, StringComparison.OrdinalIgnoreCase);
                if (!coincide) continue;

                if (orig.lanzamiento == null) orig.lanzamiento = new DatosLanzamientoProyecto();
                if (portLanzado.lanzamiento != null)
                {
                    if (portLanzado.lanzamiento.platPC) orig.lanzamiento.platPC = true;
                    if (portLanzado.lanzamiento.platIOS) orig.lanzamiento.platIOS = true;
                    if (portLanzado.lanzamiento.platAndroid) orig.lanzamiento.platAndroid = true;
                    if (portLanzado.lanzamiento.idsConsolasSeleccionadas != null)
                    {
                        for (int c = 0; c < portLanzado.lanzamiento.idsConsolasSeleccionadas.Count; c++)
                        {
                            orig.lanzamiento.EstablecerConsolaSeleccionada(portLanzado.lanzamiento.idsConsolasSeleccionadas[c], true);
                        }
                    }
                }
                break;
            }
        }
    }
}
