using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoActualizacionPostLanzamiento
    {
        Ninguna = 0,
        ParcheCorreccion = 1,
        DLCExpansion = 2,
        TemporadaGaaS = 3
    }

    public enum AlcanceActualizacionPost
    {
        Ligero = 0,
        Estandar = 1,
        Mayor = 2
    }

    public struct EspecificacionActualizacionPost
    {
        public TipoActualizacionPostLanzamiento tipo;
        public AlcanceActualizacionPost alcance;
        public string nombreAlcance;
        public string descripcionCorta;
        public long costoDesarrolloUSD;
        public int metaDiseno;
        public int metaTecnologia;
        public int bugsHeredados;
        public int bugsNuevosEstimados;
        public int precioSugeridoUSD;
        public int precioMinimoUSD;
        public int precioMaximoUSD;
        public int semanasEstimadas;
    }

    public struct ResultadoLanzamientoPost
    {
        public TipoActualizacionPostLanzamiento tipo;
        public string nombreActualizacion;
        public string nombreJuegoBase;
        public string versionResultante;
        public int bugsAntes;
        public int bugsNuevosAgregados;
        public int bugsFinales;
        public int bugsReducidosNetos;
        public long copiasODescargas;
        public long ingresoBrutoUSD;
        public long comisionPlataformaUSD;
        public long ingresoNetoUSD;
        public long fansGanados;
        public float mejoraNotaAplicada;
        public float impulsoVentasAplicado;
        public string resumenNarrativo;
    }

    /// <summary>
    /// Motor POO modular de soporte Post-Lanzamiento:
    /// - Parches de Corrección: NO agregan bugs; heredan los bugs actuales en vivo del juego y los reducen
    ///   con CEO + Programadores + Testers QA, recuperando reputación y frenando la caída de ventas.
    /// - DLCs / Expansiones: heredan los bugs actuales del juego + suman nuevos bugs durante desarrollo;
    ///   los que queden al lanzar se persisten como nuevos bugs vivos del juego base, generando ingresos propios
    ///   y un repunte fuerte en el ciclo de ventas del título base.
    /// - Temporadas (Juego como Servicio): exclusivas para juegos lanzados como servicio; heredan bugs +
    ///   suman nuevos bugs por el contenido de temporada, generan ingresos recurrentes de Pase de Batalla/Tienda
    ///   y mantienen viva la gráfica del juego.
    /// </summary>
    public static class SistemaPostLanzamiento
    {
        public static List<VideoJuegos.DatosProyectoVideojuego> ObtenerJuegosElegibles(
            VideoJuegos logicaVideoJuegos,
            VentasMensualesJuego ventasMensuales,
            TipoActualizacionPostLanzamiento tipo)
        {
            var resultado = new List<VideoJuegos.DatosProyectoVideojuego>();
            if (logicaVideoJuegos == null || logicaVideoJuegos.HistorialVideojuegosCreados == null)
            {
                return resultado;
            }

            var historial = logicaVideoJuegos.HistorialVideojuegosCreados;
            for (int i = historial.Count - 1; i >= 0; i--)
            {
                var p = historial[i];
                if (p == null || !p.finalizado || p.esActualizacionPostLanzamiento || p.esPortConsola)
                {
                    continue;
                }

                // Sincronizar bugs vivos si proviene de un guardado anterior al campo bugsActualesEnVivo
                SincronizarBugsConCicloActivo(p, ventasMensuales);

                if (tipo == TipoActualizacionPostLanzamiento.TemporadaGaaS && !p.EsJuegoComoServicio)
                {
                    continue;
                }

                resultado.Add(p);
            }

            return resultado;
        }

        public static void SincronizarBugsConCicloActivo(
            VideoJuegos.DatosProyectoVideojuego juego,
            VentasMensualesJuego ventasMensuales)
        {
            if (juego == null || ventasMensuales == null) return;
            CicloVentasActivo ciclo = ventasMensuales.BuscarCicloActivoPorIdONombre(juego.idProyecto, juego.nombreVideojuego);
            if (ciclo == null) return;

            if (juego.bugsActualesEnVivo <= 0 && ciclo.bugsRestantes > 0 && juego.parchesPublicados == 0 && juego.dlcsPublicados == 0 && juego.temporadasPublicadas == 0)
            {
                juego.bugsActualesEnVivo = ciclo.bugsRestantes;
            }
            else if (ciclo.bugsRestantes != juego.bugsActualesEnVivo)
            {
                ciclo.bugsRestantes = Mathf.Max(0, juego.bugsActualesEnVivo);
            }
        }

        public static EspecificacionActualizacionPost CalcularEspecificacion(
            VideoJuegos.DatosProyectoVideojuego juegoBase,
            TipoActualizacionPostLanzamiento tipo,
            AlcanceActualizacionPost alcance,
            Empleados empleadosManager)
        {
            var spec = new EspecificacionActualizacionPost
            {
                tipo = tipo,
                alcance = alcance,
                bugsHeredados = juegoBase != null ? Mathf.Max(0, juegoBase.bugsActualesEnVivo) : 0
            };

            EscalaProduccion escala = juegoBase != null ? juegoBase.escalaProduccion : EscalaProduccion.Indie;
            float multEscalaCosto = escala switch
            {
                EscalaProduccion.TripleA => 3.4f,
                EscalaProduccion.DobleA  => 1.85f,
                _                        => 1.0f
            };
            float multEscalaPts = escala switch
            {
                EscalaProduccion.TripleA => 2.15f,
                EscalaProduccion.DobleA  => 1.45f,
                _                        => 1.0f
            };

            if (tipo == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                spec.bugsNuevosEstimados = 0; // Los parches NUNCA introducen bugs nuevos: solo reducen los existentes
                spec.precioSugeridoUSD = 0;
                spec.precioMinimoUSD = 0;
                spec.precioMaximoUSD = 0;

                switch (alcance)
                {
                    case AlcanceActualizacionPost.Ligero:
                        spec.nombreAlcance = "Parche Rápido (Hotfix)";
                        spec.descripcionCorta = "Corrección urgente de fallos críticos. Corto y económico; limpia una fracción inicial de los bugs actuales.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(75_000f * multEscalaCosto);
                        spec.metaDiseno = 8;
                        spec.metaTecnologia = Mathf.RoundToInt(22f * multEscalaPts);
                        break;
                    case AlcanceActualizacionPost.Mayor:
                        spec.nombreAlcance = "Mega Parche de Estabilidad";
                        spec.descripcionCorta = "Revisión profunda de código y QA completo. Toma más semanas pero elimina la mayor parte de los bugs acumulados.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(290_000f * multEscalaCosto);
                        spec.metaDiseno = 16;
                        spec.metaTecnologia = Mathf.RoundToInt(68f * multEscalaPts);
                        break;
                    default:
                        spec.nombreAlcance = "Parche Estándar";
                        spec.descripcionCorta = "Equilibrio entre velocidad y profundidad para bajar los bugs vivos y recuperar la confianza de la comunidad.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(160_000f * multEscalaCosto);
                        spec.metaDiseno = 12;
                        spec.metaTecnologia = Mathf.RoundToInt(42f * multEscalaPts);
                        break;
                }
            }
            else if (tipo == TipoActualizacionPostLanzamiento.DLCExpansion)
            {
                switch (alcance)
                {
                    case AlcanceActualizacionPost.Ligero:
                        spec.nombreAlcance = "Pack de Contenido / Mapas";
                        spec.descripcionCorta = "Nuevos mapas, misiones o equipamiento. Desarrollo ágil con pocos bugs nuevos y precio accesible.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(180_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(28f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(24f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(10f * multEscalaPts);
                        spec.precioMinimoUSD = 5;
                        spec.precioSugeridoUSD = 8;
                        spec.precioMaximoUSD = 15;
                        break;
                    case AlcanceActualizacionPost.Mayor:
                        spec.nombreAlcance = "Expansión Mayor";
                        spec.descripcionCorta = "Gran campaña adicional, zonas y mecánicas nuevas. Alto impacto en ingresos y ventas del juego base, pero suma bastantes bugs.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(820_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(74f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(68f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(32f * multEscalaPts);
                        spec.precioMinimoUSD = 15;
                        spec.precioSugeridoUSD = 25;
                        spec.precioMaximoUSD = 40;
                        break;
                    default:
                        spec.nombreAlcance = "Expansión de Historia";
                        spec.descripcionCorta = "Capítulo narrativo nuevo con contenido sólido. Gran balance entre ingresos por DLC, repunte comercial y bugs manejables.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(420_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(48f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(42f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(20f * multEscalaPts);
                        spec.precioMinimoUSD = 10;
                        spec.precioSugeridoUSD = 15;
                        spec.precioMaximoUSD = 25;
                        break;
                }
            }
            else // TemporadaGaaS
            {
                spec.precioSugeridoUSD = 0; // Monetización por Pase de Batalla y tienda en vivo
                spec.precioMinimoUSD = 0;
                spec.precioMaximoUSD = 0;

                switch (alcance)
                {
                    case AlcanceActualizacionPost.Ligero:
                        spec.nombreAlcance = "Evento de Temporada";
                        spec.descripcionCorta = "Evento temático rápido con recompensas limitadas. Mantiene activos a los jugadores con baja carga de bugs.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(195_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(26f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(28f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(12f * multEscalaPts);
                        break;
                    case AlcanceActualizacionPost.Mayor:
                        spec.nombreAlcance = "Capítulo / Mega Temporada";
                        spec.descripcionCorta = "Renovación masiva del mapa, Pase de Batalla premium y modos nuevos. Dispara ingresos en vivo, pero inyecta muchos bugs.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(880_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(68f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(72f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(36f * multEscalaPts);
                        break;
                    default:
                        spec.nombreAlcance = "Temporada Completa";
                        spec.descripcionCorta = "Nueva temporada oficial con Pase de Batalla, balanceo y contenido recurrente para monetizar tu base de jugadores.";
                        spec.costoDesarrolloUSD = (long)Mathf.Round(440_000f * multEscalaCosto);
                        spec.metaDiseno = Mathf.RoundToInt(44f * multEscalaPts);
                        spec.metaTecnologia = Mathf.RoundToInt(48f * multEscalaPts);
                        spec.bugsNuevosEstimados = Mathf.RoundToInt(22f * multEscalaPts);
                        break;
                }
            }

            // Estimar semanas reales usando la velocidad del equipo actual
            EspecialidadCEO esp = SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();
            SistemaBarrasDesarrollo.CalcularProduccionDiariaEquipo(null, empleadosManager, esp, out float prodDis, out float prodTech, out _, out _);
            float diasDis = spec.metaDiseno / Mathf.Max(0.25f, prodDis);
            float diasTech = spec.metaTecnologia / Mathf.Max(0.25f, prodTech);
            int diasEst = Mathf.Max(7, Mathf.CeilToInt(Mathf.Max(diasDis, diasTech) * 0.92f));
            spec.semanasEstimadas = Mathf.Max(1, Mathf.CeilToInt(diasEst / 7f));
            return spec;
        }

        public static VideoJuegos.DatosProyectoVideojuego ConstruirProyectoActualizacion(
            VideoJuegos.DatosProyectoVideojuego juegoBase,
            TipoActualizacionPostLanzamiento tipo,
            AlcanceActualizacionPost alcance,
            string nombrePersonalizado,
            int precioDLCUSD,
            int anoActual,
            Empleados empleadosManager)
        {
            EspecificacionActualizacionPost spec = CalcularEspecificacion(juegoBase, tipo, alcance, empleadosManager);

            string nombreDefecto;
            if (tipo == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                nombreDefecto = $"{juegoBase.nombreVideojuego} — Parche v1.{juegoBase.parchesPublicados + 1}";
            }
            else if (tipo == TipoActualizacionPostLanzamiento.TemporadaGaaS)
            {
                nombreDefecto = $"{juegoBase.nombreVideojuego}: Temporada {juegoBase.temporadasPublicadas + 1}";
            }
            else
            {
                nombreDefecto = $"{juegoBase.nombreVideojuego} — DLC #{juegoBase.dlcsPublicados + 1}";
            }

            string nombreFinal = !string.IsNullOrWhiteSpace(nombrePersonalizado)
                ? nombrePersonalizado.Trim()
                : nombreDefecto;

            int precioFinal = tipo == TipoActualizacionPostLanzamiento.DLCExpansion
                ? Mathf.Clamp(precioDLCUSD > 0 ? precioDLCUSD : spec.precioSugeridoUSD, spec.precioMinimoUSD, spec.precioMaximoUSD)
                : 0;

            return new VideoJuegos.DatosProyectoVideojuego
            {
                idProyecto = $"post_{tipo}_{Guid.NewGuid():N}",
                nombreVideojuego = nombreFinal,
                tipoProyecto = juegoBase.tipoProyecto,
                idTematica = juegoBase.idTematica,
                nombreTematica = juegoBase.nombreTematica,
                idGenero = juegoBase.idGenero,
                nombreGenero = juegoBase.nombreGenero,
                dimension = juegoBase.dimension,
                nombreDimension = juegoBase.nombreDimension,
                escalaProduccion = juegoBase.escalaProduccion,
                siglaEscalaProduccion = juegoBase.siglaEscalaProduccion,
                nombreEscalaProduccion = juegoBase.nombreEscalaProduccion,
                idMotorGrafico = juegoBase.idMotorGrafico,
                nombreMotorGrafico = juegoBase.nombreMotorGrafico,
                nivelOptimizacionMotor = juegoBase.nivelOptimizacionMotor,
                nivelProductividadMotor = juegoBase.nivelProductividadMotor,
                costoTotalEstimadoUSD = spec.costoDesarrolloUSD,
                semanasTotalesEstimadas = spec.semanasEstimadas,
                anoInicioDesarrollo = anoActual,
                porcentajeHypeProyecto = Mathf.Clamp(juegoBase.calificacionFinal, 35f, 95f),

                esActualizacionPostLanzamiento = true,
                tipoActualizacionPost = tipo,
                alcanceActualizacionPost = alcance,
                idJuegoBaseActualizacion = juegoBase.idProyecto,
                nombreJuegoBaseActualizacion = juegoBase.nombreVideojuego,
                bugsHeredadosAlIniciar = Mathf.Max(0, juegoBase.bugsActualesEnVivo),
                bugsNuevosEstimadosActualizacion = spec.bugsNuevosEstimados,
                precioVentaDLCUSD = precioFinal
            };
        }

        /// <summary>
        /// Calcula cuántos bugs por día puede corregir el equipo durante un Parche dedicado.
        /// A diferencia de un juego completo, el CEO, los Testers QA y los Programadores trabajan juntos
        /// en estabilización desde el día 1 para reducir los bugs acumulados del juego vivo.
        /// </summary>
        public static void CalcularDepuracionDiariaParche(
            Empleados empleadosManager,
            EspecialidadCEO espCeo,
            out float capCEO,
            out float capEquipo)
        {
            // El CEO se enfoca de lleno en corregir bugs (con especialidad Tester corrige 2.4x)
            capCEO = SistemaBugsYDepuracion.ObtenerCapacidadDepuracionDiariaCEO(
                FaseDesarrolloJuego.Fase3PulidoYQA, false, espCeo) * 2.20f;

            float capTesters = empleadosManager != null
                ? empleadosManager.CalcularCapacidadDepuracionDiariaTesters(2.00f)
                : 0f;
            float capProgs = empleadosManager != null
                ? empleadosManager.CalcularProduccionDiariaProgramadores() * 0.42f
                : 0f;
            capEquipo = capTesters + capProgs;
        }

        /// <summary>
        /// Finaliza y aplica los efectos reales de un Parche, DLC o Temporada GaaS sobre el juego base,
        /// actualizando sus bugs vivos persistentes, su ciclo de ventas, dinero del estudio, fans y noticias.
        /// </summary>
        public static ResultadoLanzamientoPost FinalizarYLanzarActualizacion(
            VideoJuegos.DatosProyectoVideojuego proyectoPost,
            int bugsFinales,
            int bugsNuevosGenerados,
            FechaCalendario fechaActual,
            VideoJuegos logicaVideoJuegos,
            VentasMensualesJuego ventasMensuales,
            StudioHUDController studioHudController,
            Anuncios gestorAnuncios)
        {
            var res = new ResultadoLanzamientoPost
            {
                tipo = proyectoPost.tipoActualizacionPost,
                nombreActualizacion = proyectoPost.nombreVideojuego,
                nombreJuegoBase = proyectoPost.nombreJuegoBaseActualizacion,
                bugsAntes = proyectoPost.bugsHeredadosAlIniciar,
                bugsNuevosAgregados = bugsNuevosGenerados,
                bugsFinales = Mathf.Max(0, bugsFinales),
                bugsReducidosNetos = proyectoPost.bugsHeredadosAlIniciar - Mathf.Max(0, bugsFinales)
            };

            VideoJuegos.DatosProyectoVideojuego juegoBase = BuscarJuegoBase(logicaVideoJuegos, proyectoPost.idJuegoBaseActualizacion, proyectoPost.nombreJuegoBaseActualizacion);
            CicloVentasActivo cicloActivo = ventasMensuales != null
                ? ventasMensuales.BuscarCicloActivoPorIdONombre(proyectoPost.idJuegoBaseActualizacion, proyectoPost.nombreJuegoBaseActualizacion)
                : null;

            long baseCompradores = 10_000L;
            float notaBase = 72f;
            if (juegoBase != null)
            {
                baseCompradores = Math.Max(baseCompradores, juegoBase.unidadesVendidas);
                notaBase = Mathf.Clamp(juegoBase.calificacionFinal, 25f, 100f);
                // Persistir siempre los bugs finales reales en el juego vivo (para futuros parches, DLCs o temporadas)
                juegoBase.bugsActualesEnVivo = res.bugsFinales;
            }
            if (cicloActivo != null)
            {
                baseCompradores = Math.Max(baseCompradores, cicloActivo.ventasAcumuladas);
                cicloActivo.bugsRestantes = res.bugsFinales;
            }

            if (proyectoPost.tipoActualizacionPost == TipoActualizacionPostLanzamiento.ParcheCorreccion)
            {
                if (juegoBase != null) juegoBase.parchesPublicados++;
                res.versionResultante = juegoBase != null ? juegoBase.VersionActualTexto : "v1.1";

                int corregidos = Mathf.Max(0, res.bugsAntes - res.bugsFinales);

                // Recupera hasta +4 puntos de valoración comunitaria si limpia bugs reales
                if (juegoBase != null && corregidos > 0 && juegoBase.calificacionFinal < 98f)
                {
                    float mejora = Mathf.Clamp(corregidos * 0.12f, 0.5f, 3.5f);
                    juegoBase.calificacionFinal = Mathf.Min(98f, juegoBase.calificacionFinal + mejora);
                    res.mejoraNotaAplicada = mejora;
                }

                float boostVentas = 0.18f + Mathf.Clamp(corregidos * 0.012f, 0f, 0.30f);
                if (cicloActivo != null && ventasMensuales != null)
                {
                    cicloActivo.parchesAplicados++;
                    cicloActivo.ultimoMesParche = cicloActivo.mesActual;
                    ventasMensuales.AplicarImpulsoVentas(cicloActivo.idJuego, boostVentas);
                    res.impulsoVentasAplicado = boostVentas;
                }

                long fans = Math.Max(400L, (long)Math.Round(baseCompradores * 0.006d) + (corregidos * 450L));
                res.fansGanados = fans;
                if (studioHudController != null) studioHudController.SumarFansEstudio(fans);

                res.resumenNarrativo = corregidos > 0
                    ? $"Parche {res.versionResultante} publicado para {res.nombreJuegoBase}: los bugs bajaron de {res.bugsAntes} a {res.bugsFinales} (-{corregidos})."
                    : $"Parche {res.versionResultante} de mantenimiento publicado para {res.nombreJuegoBase} ({res.bugsFinales} bugs activos).";
            }
            else if (proyectoPost.tipoActualizacionPost == TipoActualizacionPostLanzamiento.DLCExpansion)
            {
                int numDlc = 1;
                if (juegoBase != null)
                {
                    juegoBase.dlcsPublicados++;
                    numDlc = juegoBase.dlcsPublicados;
                }
                res.versionResultante = $"DLC #{numDlc}";

                // Tasa de conversión de compradores del juego base al DLC
                float tasaBase = proyectoPost.alcanceActualizacionPost switch
                {
                    AlcanceActualizacionPost.Mayor  => 0.34f,
                    AlcanceActualizacionPost.Ligero => 0.19f,
                    _                               => 0.26f
                };
                float multNota = Mathf.Lerp(0.45f, 1.35f, Mathf.Clamp01((notaBase - 35f) / 60f));
                // Penalización si el juego carga demasiados bugs vivos
                float multBugs = Mathf.Clamp(1f - (res.bugsFinales * 0.0065f), 0.42f, 1.0f);
                // Fatiga natural a partir del 4.º DLC en un mismo juego
                float multFatigaDlc = numDlc <= 3 ? 1f : Mathf.Max(0.45f, 1f - ((numDlc - 3) * 0.18f));
                // Elasticidad suave por precio elegido
                float refPrecio = proyectoPost.alcanceActualizacionPost == AlcanceActualizacionPost.Mayor ? 25f
                    : (proyectoPost.alcanceActualizacionPost == AlcanceActualizacionPost.Ligero ? 8f : 15f);
                float multPrecio = Mathf.Clamp(refPrecio / Mathf.Max(4f, proyectoPost.precioVentaDLCUSD), 0.65f, 1.25f);

                long copiasDLC = Math.Max(800L, (long)Math.Round(baseCompradores * (double)(tasaBase * multNota * multBugs * multFatigaDlc * multPrecio)));
                long bruto = copiasDLC * Math.Max(5, proyectoPost.precioVentaDLCUSD);
                long comision = (long)Math.Round(bruto * VentasMensualesJuego.PorcentajeComisionPlataforma);
                long neto = Math.Max(0L, bruto - comision);

                res.copiasODescargas = copiasDLC;
                res.ingresoBrutoUSD = bruto;
                res.comisionPlataformaUSD = comision;
                res.ingresoNetoUSD = neto;

                if (studioHudController != null && neto > 0L) studioHudController.SumarDinero(neto);
                if (juegoBase != null)
                {
                    juegoBase.ingresosExtraPostLanzamientoUSD += neto;
                    juegoBase.ingresosAcumuladosUSD += neto;
                }

                float boostBase = proyectoPost.alcanceActualizacionPost == AlcanceActualizacionPost.Mayor ? 0.65f
                    : (proyectoPost.alcanceActualizacionPost == AlcanceActualizacionPost.Ligero ? 0.28f : 0.45f);
                if (cicloActivo != null && ventasMensuales != null)
                {
                    ventasMensuales.AplicarImpulsoVentas(cicloActivo.idJuego, boostBase);
                    res.impulsoVentasAplicado = boostBase;
                }

                long fans = Math.Max(600L, (long)Math.Round(copiasDLC * 0.035d * multBugs));
                res.fansGanados = fans;
                if (studioHudController != null) studioHudController.SumarFansEstudio(fans);

                res.resumenNarrativo = $"¡{res.nombreActualizacion} vendió {copiasDLC:N0} copias (${neto:N0} USD netos tras -30% comisión)! Bugs vivos actuales de {res.nombreJuegoBase}: {res.bugsFinales}.";
            }
            else // TemporadaGaaS
            {
                int numTemp = 1;
                if (juegoBase != null)
                {
                    juegoBase.temporadasPublicadas++;
                    numTemp = juegoBase.temporadasPublicadas;
                }
                res.versionResultante = $"Temporada {numTemp}";

                float multAlcance = proyectoPost.alcanceActualizacionPost switch
                {
                    AlcanceActualizacionPost.Mayor  => 1.55f,
                    AlcanceActualizacionPost.Ligero => 0.72f,
                    _                               => 1.10f
                };
                float multNota = Mathf.Lerp(0.50f, 1.40f, Mathf.Clamp01((notaBase - 35f) / 60f));
                // Los jugadores de GaaS son sensibles a bugs acumulados sin parchear
                float multBugs = Mathf.Clamp(1f - (res.bugsFinales * 0.0075f), 0.35f, 1.0f);

                long jugadoresActivos = Math.Max(1_500L, (long)Math.Round(baseCompradores * 0.28d * multNota * multBugs));
                // Ingreso medio por jugador activo (Pase de Batalla + cosméticos de temporada)
                float arpuTemporada = 6.5f * multAlcance;
                long bruto = (long)Math.Round(jugadoresActivos * (double)arpuTemporada);
                long comision = (long)Math.Round(bruto * VentasMensualesJuego.PorcentajeComisionPlataforma);
                long neto = Math.Max(0L, bruto - comision);

                res.copiasODescargas = jugadoresActivos;
                res.ingresoBrutoUSD = bruto;
                res.comisionPlataformaUSD = comision;
                res.ingresoNetoUSD = neto;

                if (studioHudController != null && neto > 0L) studioHudController.SumarDinero(neto);
                if (juegoBase != null)
                {
                    juegoBase.ingresosExtraPostLanzamientoUSD += neto;
                    juegoBase.ingresosAcumuladosUSD += neto;
                }

                float boostBase = 0.50f * multAlcance;
                if (cicloActivo != null && ventasMensuales != null)
                {
                    ventasMensuales.AplicarImpulsoVentas(cicloActivo.idJuego, boostBase);
                    res.impulsoVentasAplicado = boostBase;
                }

                long fans = Math.Max(750L, (long)Math.Round(jugadoresActivos * 0.04d * multBugs));
                res.fansGanados = fans;
                if (studioHudController != null) studioHudController.SumarFansEstudio(fans);

                res.resumenNarrativo = $"¡{res.nombreActualizacion} atrajo a {jugadoresActivos:N0} jugadores activos (${neto:N0} USD netos en Pase/Tienda)! Bugs vivos actuales: {res.bugsFinales}.";
            }

            if (gestorAnuncios != null)
            {
                string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                    ? studioHudController.CompanyName : "Tu Estudio";
                string cat = proyectoPost.tipoActualizacionPost switch
                {
                    TipoActualizacionPostLanzamiento.ParcheCorreccion => "PARCHE OFICIAL",
                    TipoActualizacionPostLanzamiento.TemporadaGaaS    => "NUEVA TEMPORADA",
                    _                                                 => "LANZAMIENTO DLC"
                };
                gestorAnuncios.EmitirAnuncioPersonalizado(
                    $"post_{proyectoPost.idProyecto}",
                    cat,
                    $"{res.nombreActualizacion} disponible",
                    res.resumenNarrativo,
                    emp,
                    res.nombreJuegoBase,
                    fechaActual);
            }

            return res;
        }

        private static VideoJuegos.DatosProyectoVideojuego BuscarJuegoBase(VideoJuegos logica, string idJuego, string nombreJuego)
        {
            if (logica == null || logica.HistorialVideojuegosCreados == null) return null;
            var hist = logica.HistorialVideojuegosCreados;
            for (int i = hist.Count - 1; i >= 0; i--)
            {
                var p = hist[i];
                if (p == null || p.esActualizacionPostLanzamiento) continue;
                if (!string.IsNullOrWhiteSpace(idJuego) && string.Equals(p.idProyecto, idJuego, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }
            for (int i = hist.Count - 1; i >= 0; i--)
            {
                var p = hist[i];
                if (p == null || p.esActualizacionPostLanzamiento) continue;
                if (!string.IsNullOrWhiteSpace(nombreJuego) && string.Equals(p.nombreVideojuego, nombreJuego, StringComparison.OrdinalIgnoreCase))
                {
                    return p;
                }
            }
            return null;
        }
    }
}
