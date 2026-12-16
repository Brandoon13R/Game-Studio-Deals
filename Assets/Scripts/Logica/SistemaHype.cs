using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoProyectoHype
    {
        NuevaIP = 0,
        Secuela = 1,
        Remake = 2
    }

    [Serializable]
    public struct DesgloseHypeProyecto
    {
        public TipoProyectoHype tipoProyecto;
        public EscalaProduccion escalaEvaluada;

        // Referencia de entrada (permanente del estudio; NO es Hype)
        public long fansTotalesEstudio;

        // 4 Fuentes de Usuarios Interesados en Comprar (temporales del proyecto actual)
        public long usuariosBaseEstudio;
        public long usuariosPorProduccion;
        public long usuariosPorMarketing;
        public long usuariosPorPlataformasExtra;
        public float bonoExposicionExclusividadPorcentaje;
        public long usuariosPorExposicionExclusividad;
        public float bonoSinergiaMusica;
        public float bonoSinergiaMecanicas;

        // Resultado final de interés de compra y Techo Dinámico del 100%
        public long usuariosInteresadosFinal;
        public bool usaTechoPorBaseInstalada;
        public string nombreConsolaExclusivaTecho;
        public long baseInstaladaActivaEvaluada;
        public long techoUsuariosInteresados;
        public float porcentajeHypeOrganico;
        public float porcentajeHypeMarketingActivo;
        public float porcentajeHype;

        // Compatibilidad con referencias previas
        public long fansBaseEstudio => usuariosBaseEstudio;
        public long fansPorProduccion => usuariosPorProduccion;
        public long fansPorMarketing => usuariosPorMarketing + usuariosPorExposicionExclusividad;
        public long fansEsperandoFinal => usuariosInteresadosFinal;
        public long techoFansEscala => techoUsuariosInteresados;
    }

    /// <summary>
    /// Sistema central de Hype (Interés de Compra del Proyecto Actual):
    /// - Representa únicamente a los usuarios interesados en comprar el proyecto actual (se reinicia en cada proyecto nuevo).
    /// - Suma 4 fuentes:
    ///   1. Base del Estudio: 30% Nueva IP | 70% Secuela | 65% Remake de los fans permanentes actuales.
    ///   2. Atractivo de Producción: gráficos, mundo, doblaje/audio y mecánicas clave.
    ///   3. Marketing: campañas activas + bono gratuito de exposición (+25% a +40%) si tiene exclusividad.
    ///   4. Sinergias: multiplicadores porcentuales de música y mecánicas/temática.
    /// - Techo Dinámico del 100% de Hype:
    ///   * Sin consolas elegidas ni contrato vinculado: Indie 500K | AA 2.5M | AAA 10M.
    ///   * Con consolas seleccionadas o contrato vinculado: 15% de la suma de la base instalada activa de esa(s) consola(s).
    /// </summary>
    public static class SistemaHype
    {
        public const long TechoFansIndie = 500_000L;
        public const long TechoFansAA = 2_500_000L;
        public const long TechoFansAAA = 10_000_000L;

        public const float PorcentajeBaseNuevaIP = 0.14f;
        public const float PorcentajeBaseSecuela = 0.30f;
        public const float PorcentajeBaseRemake = 0.25f;

        /// <summary>Techo orgánico máximo de Hype antes de ejecutar Marketing activo, Hitos o Ferias.</summary>
        public const float TechoHypeOrganicoNuevaIP = 28f;
        public const float TechoHypeOrganicoSecuela = 36f;
        public const float TechoHypeOrganicoRemake = 33f;

        /// <summary>Porcentaje de la base instalada activa que define el 100% de Hype (15%).</summary>
        public const float FactorTechoBaseInstalada = 0.15f;

        public const float BonoExposicionExclusividadMin = 0.18f;
        public const float BonoExposicionExclusividadMax = 0.30f;

        // =====================================================================
        // TECHO DINÁMICO DEL 100% DE HYPE (ESCALA VS. 15% BASE INSTALADA ACTIVA)
        // =====================================================================

        public static long ObtenerTechoFansPorEscala(EscalaProduccion escala)
        {
            switch (escala)
            {
                case EscalaProduccion.Indie:   return TechoFansIndie;
                case EscalaProduccion.DobleA:  return TechoFansAA;
                case EscalaProduccion.TripleA: return TechoFansAAA;
                default:                       return TechoFansIndie;
            }
        }

        /// <summary>
        /// Calcula el techo de usuarios interesados para alcanzar el 100% de Hype:
        /// - Si hay un contrato de exclusividad activo con consola objetivo -> 15% de la base instalada activa (o proyectada DevKit) de esa consola.
        /// - Si es exclusivo de UNA sola consola (exactamente 1 consola seleccionada, SIN PC ni móviles) -> 15% de la base instalada activa de esa consola específica.
        /// - Si es solo PC, plataformas abiertas o multiplataforma (>= 2 plataformas, p.ej. PC + consolas o varias consolas) -> techo por escala del proyecto (Indie 500K, AA 2.5M, AAA 10M).
        /// </summary>
        public static long CalcularTechoDinamicoHype(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            FechaCalendario fechaActual,
            ConsolasJuego consolasJuego,
            Empresas contratoExclusividadActivo,
            out bool usaBaseInstalada,
            out long baseInstaladaActivaTotal,
            out string nombreConsolaExclusiva)
        {
            usaBaseInstalada = false;
            baseInstaladaActivaTotal = 0L;
            nombreConsolaExclusiva = "";

            EscalaProduccion escala = proyecto != null ? proyecto.escalaProduccion : EscalaProduccion.Indie;

            // 1. Contrato de exclusividad activo vinculado a una consola específica
            if (contratoExclusividadActivo != null &&
                contratoExclusividadActivo.estado == EstadoContratoExclusividad.AceptadoEnCartera &&
                !string.IsNullOrWhiteSpace(contratoExclusividadActivo.idConsolaObjetivo))
            {
                DatosConsola consolaObjetivo = ConsolasJuego.ObtenerConsolaGlobalPorId(contratoExclusividadActivo.idConsolaObjetivo, consolasJuego);
                if (consolaObjetivo != null)
                {
                    long baseObj = consolaObjetivo.CalcularBaseInstaladaActiva(fechaActual, incluirProyeccionDevKit: contratoExclusividadActivo.esProximaConsolaDevKit);
                    if (baseObj > 0L)
                    {
                        usaBaseInstalada = true;
                        baseInstaladaActivaTotal = baseObj;
                        nombreConsolaExclusiva = consolaObjetivo.nombreConsola;
                        return Math.Max(10_000L, (long)Math.Round(baseObj * 0.15d));
                    }
                }
            }

            // 2. Exclusivo voluntario: SOLO 1 consola seleccionada, sin PC ni iOS ni Android
            DatosLanzamientoProyecto lanz = proyecto?.lanzamiento;
            if (lanz != null && !lanz.platPC && !lanz.platIOS && !lanz.platAndroid &&
                lanz.idsConsolasSeleccionadas != null && lanz.idsConsolasSeleccionadas.Count > 0)
            {
                List<DatosConsola> consolasUnicas = new List<DatosConsola>();
                HashSet<string> vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < lanz.idsConsolasSeleccionadas.Count; i++)
                {
                    string id = lanz.idsConsolasSeleccionadas[i];
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string norm = EmpresasConsolas.NormalizarClave(id);
                    if (!vistas.Add(norm)) continue;

                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(id, consolasJuego);
                    if (c != null) consolasUnicas.Add(c);
                }

                if (consolasUnicas.Count == 1)
                {
                    DatosConsola unica = consolasUnicas[0];
                    bool esDevKitPermitida = contratoExclusividadActivo != null &&
                                             contratoExclusividadActivo.esProximaConsolaDevKit &&
                                             unica.CoincideId(contratoExclusividadActivo.idConsolaObjetivo);
                    long baseUnica = unica.CalcularBaseInstaladaActiva(fechaActual, incluirProyeccionDevKit: esDevKitPermitida);
                    if (baseUnica > 0L)
                    {
                        usaBaseInstalada = true;
                        baseInstaladaActivaTotal = baseUnica;
                        nombreConsolaExclusiva = unica.nombreConsola;
                        return Math.Max(10_000L, (long)Math.Round(baseUnica * 0.15d));
                    }
                }
            }

            // 3. Solo PC, plataformas abiertas o Multiplataforma: techo estándar por escala (Indie 500K | AA 2.5M | AAA 10M)
            return ObtenerTechoFansPorEscala(escala);
        }

        public static long CalcularTechoDinamicoHype(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            FechaCalendario fechaActual,
            ConsolasJuego consolasJuego,
            Empresas contratoExclusividadActivo,
            out bool usaBaseInstalada,
            out long baseInstaladaActivaTotal)
        {
            return CalcularTechoDinamicoHype(
                proyecto,
                fechaActual,
                consolasJuego,
                contratoExclusividadActivo,
                out usaBaseInstalada,
                out baseInstaladaActivaTotal,
                out _);
        }

        /// <summary>
        /// En lanzamientos multiplataforma (ej. PC + PlayMax 5, o varias consolas a la vez), calcula el aumento
        /// de usuarios interesados que aporta cada consola/plataforma adicional según su base instalada activa.
        /// </summary>
        public static long CalcularUsuariosPorPlataformasExtra(
            DatosLanzamientoProyecto lanzamiento,
            long interesBaseSinPlataformas,
            FechaCalendario fechaActual,
            ConsolasJuego consolasJuego,
            bool esExclusivoUnaConsola)
        {
            if (esExclusivoUnaConsola || lanzamiento == null) return 0L;

            long extraTotal = 0L;
            long baseInteres = Math.Max(0L, interesBaseSinPlataformas);

            // Consolas añadidas en multiplataforma (ej. PC + PlayMax 1, PC + PlayMax 5, etc.)
            if (lanzamiento.idsConsolasSeleccionadas != null && lanzamiento.idsConsolasSeleccionadas.Count > 0)
            {
                HashSet<string> vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < lanzamiento.idsConsolasSeleccionadas.Count; i++)
                {
                    string id = lanzamiento.idsConsolasSeleccionadas[i];
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string norm = EmpresasConsolas.NormalizarClave(id);
                    if (!vistas.Add(norm)) continue;

                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(id, consolasJuego);
                    if (c == null) continue;

                    long baseActiva = c.CalcularBaseInstaladaActiva(fechaActual);
                    if (baseActiva <= 0L) continue;

                    // Porcentaje proporcional al parque activo de esa consola (3% para consolas pequeñas hasta 22% para masivas)
                    float ratioPlataforma = Mathf.Clamp((float)(baseActiva / 450_000_000d), 0.03f, 0.22f);
                    long aporteProporcional = (long)Math.Round(baseInteres * (double)ratioPlataforma);
                    long aporteOrganico = (long)Math.Round(baseActiva * 0.0005d);
                    extraTotal += aporteProporcional + aporteOrganico;
                }
            }

            // Plataformas móviles añadidas junto a PC u otras plataformas (2008+)
            if (fechaActual.ano >= 2008 && lanzamiento.ContarPlataformasTotalesActivas() > 1)
            {
                if (lanzamiento.platIOS)
                {
                    long baseIos = LanzamientosJuegos.CalcularBaseInstaladaPlataformaAbierta(PlataformaLanzamiento.IOSAppStore, fechaActual.ano);
                    float ratio = Mathf.Clamp((float)(baseIos / 1_200_000_000d), 0.04f, 0.12f);
                    extraTotal += (long)Math.Round(baseInteres * (double)ratio) + (long)Math.Round(baseIos * 0.0002d);
                }
                if (lanzamiento.platAndroid)
                {
                    long baseAnd = LanzamientosJuegos.CalcularBaseInstaladaPlataformaAbierta(PlataformaLanzamiento.AndroidGooglePlay, fechaActual.ano);
                    float ratio = Mathf.Clamp((float)(baseAnd / 1_200_000_000d), 0.04f, 0.12f);
                    extraTotal += (long)Math.Round(baseInteres * (double)ratio) + (long)Math.Round(baseAnd * 0.0002d);
                }
            }

            return extraTotal;
        }

        public static float CalcularPorcentajeHype(long usuariosInteresados, long techoUsuarios)
        {
            if (techoUsuarios <= 0L || usuariosInteresados <= 0L)
            {
                return 0f;
            }

            return Mathf.Clamp((usuariosInteresados / (float)techoUsuarios) * 100f, 0f, 100f);
        }

        public static float CalcularPorcentajeHype(long usuariosInteresados, EscalaProduccion escala)
        {
            return CalcularPorcentajeHype(usuariosInteresados, ObtenerTechoFansPorEscala(escala));
        }

        public static string FormatearFansCorto(long cantidad)
        {
            if (cantidad >= 1_000_000L)
            {
                double m = cantidad / 1_000_000d;
                return m >= 10d ? $"{m:0.#}M" : $"{m:0.##}M";
            }

            if (cantidad >= 1_000L)
            {
                double k = cantidad / 1_000d;
                return k >= 100d ? $"{Math.Round(k):0}K" : $"{k:0.#}K";
            }

            return cantidad.ToString("N0");
        }

        // =====================================================================
        // CÁLCULO COMPLETO DE USUARIOS INTERESADOS EN COMPRAR (4 FUENTES)
        // =====================================================================

        public static DesgloseHypeProyecto CalcularHypeProyecto(
            long fansTotalesEstudio,
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int anoActual,
            long usuariosMarketingExtra = 0L,
            FechaCalendario? fechaExacta = null,
            ConsolasJuego consolasJuego = null,
            Empresas contratoExclusividadActivo = null)
        {
            FechaCalendario fecha = fechaExacta.HasValue && fechaExacta.Value.EsValida
                ? fechaExacta.Value
                : new FechaCalendario(1, 7, Mathf.Max(2000, anoActual));

            if (proyecto == null)
            {
                return new DesgloseHypeProyecto
                {
                    fansTotalesEstudio = Math.Max(0L, fansTotalesEstudio),
                    escalaEvaluada = EscalaProduccion.Indie,
                    techoUsuariosInteresados = TechoFansIndie
                };
            }

            long fansEstudioSeguro = Math.Max(0L, fansTotalesEstudio);

            // 1. Base del Estudio (orgánico moderado: 14% Nueva IP, 30% Secuela, 25% Remake)
            long usuariosBaseEstudio = CalcularUsuariosBaseEstudio(fansEstudioSeguro, proyecto.tipoProyecto);

            // 2. Atractivo de Producción (rebalanceado a ~32% del peso anterior para evitar 70% gratis al día 1)
            long usuariosPorProduccion = (long)Math.Round(CalcularUsuariosPorProduccion(proyecto, fecha.ano) * 0.32d);

            // 3. Marketing legacy (si existiera en partidas guardadas viejas o manual)
            long usuariosPorMarketing = CalcularUsuariosPorMarketing(
                proyecto.lanzamiento,
                fecha.ano,
                proyecto.idGenero,
                Math.Max(0L, proyecto.fansPorMarketingManual) + Math.Max(0L, usuariosMarketingExtra));

            // Determinar si es exclusivo de 1 sola consola (15% base instalada) o solo PC / multiplataforma (techo por escala)
            long techoFinal = CalcularTechoDinamicoHype(
                proyecto,
                fecha,
                consolasJuego,
                contratoExclusividadActivo,
                out bool usaBaseInstalada,
                out long baseInstaladaActiva,
                out string nombreConsolaExclusiva);

            // 3B. Aumento orgánico por plataformas/consolas adicionales (moderado al inicio)
            long interesOrganicoAntesExtras = usuariosBaseEstudio + usuariosPorProduccion;
            long usuariosPorPlataformasExtra = (long)Math.Round(CalcularUsuariosPorPlataformasExtra(
                proyecto.lanzamiento,
                interesOrganicoAntesExtras,
                fecha,
                consolasJuego,
                esExclusivoUnaConsola: usaBaseInstalada) * 0.45d);

            // 3C. Bono gratuito de exposición de marca únicamente cuando hay contrato de exclusividad
            float bonoExposicionExcl = 0f;
            long usuariosPorExposicionExcl = 0L;
            if (contratoExclusividadActivo != null &&
                contratoExclusividadActivo.incluyeMarketingGratis &&
                contratoExclusividadActivo.estado == EstadoContratoExclusividad.AceptadoEnCartera)
            {
                bonoExposicionExcl = Mathf.Clamp(
                    contratoExclusividadActivo.bonoExposicionMarketingPorcentaje,
                    BonoExposicionExclusividadMin,
                    BonoExposicionExclusividadMax);

                usuariosPorExposicionExcl = (long)Math.Round(interesOrganicoAntesExtras * (double)bonoExposicionExcl);
            }

            // 4. Sinergias (multiplicadores porcentuales de música y mecánicas/temática)
            float bonoSinergiaMusica = CalcularBonoSinergiaMusica(proyecto);
            float bonoSinergiaMecanicas = CalcularBonoSinergiaMecanicasYTematica(proyecto);

            long sumaOrganica = interesOrganicoAntesExtras + usuariosPorPlataformasExtra + usuariosPorExposicionExcl;
            long usuariosOrganicosFinal = (long)Math.Round(sumaOrganica * (1d + (bonoSinergiaMusica + bonoSinergiaMecanicas) * 0.65d));

            // 5. Bono orgánico de Hype por Tendencias del Mercado (suavizado para no reventar el tope inicial)
            ResultadoEvaluacionTendencia evalTendencia = TendenciasMercado.EvaluarProyectoGlobal(proyecto.idGenero, proyecto.idTematica);
            float bonoTendenciaOrganicoPct = evalTendencia.bonoHypePorcentaje > 0f
                ? Mathf.Min(8f, evalTendencia.bonoHypePorcentaje * 0.35f)
                : 0f;

            // Tope orgánico antes de hacer campañas activas (15%–35% aprox., permitiendo hasta ~40% si es Secuela + Exclusiva/Tendencia)
            float techoOrganicoPct = proyecto.tipoProyecto switch
            {
                TipoProyectoHype.Secuela => TechoHypeOrganicoSecuela,
                TipoProyectoHype.Remake  => TechoHypeOrganicoRemake,
                _                        => TechoHypeOrganicoNuevaIP
            };
            if (bonoExposicionExcl > 0f) techoOrganicoPct += 4f;
            if (bonoTendenciaOrganicoPct > 0f) techoOrganicoPct += 4f;

            float pctOrganicoBruto = CalcularPorcentajeHype(usuariosOrganicosFinal, techoFinal) + bonoTendenciaOrganicoPct;
            float pctOrganicoFinal = Mathf.Clamp(pctOrganicoBruto, 0f, techoOrganicoPct);

            // 6. Sumar Hype ganado en vivo mediante Marketing Activo, Hitos de Desarrollo, Feria de Junio y World Premiere
            float deltaMktVivoPct = proyecto.marketingActivo != null ? proyecto.marketingActivo.deltaHypeMarketingPorcentaje : 0f;
            float pctMktLegacy = CalcularPorcentajeHype(usuariosPorMarketing, techoFinal);
            float pctMarketingTotal = deltaMktVivoPct + pctMktLegacy;

            float porcentajeHype = Mathf.Clamp(pctOrganicoFinal + pctMarketingTotal, 0f, 100f);
            long usuariosInteresadosFinal = techoFinal > 0L
                ? Math.Max(0L, (long)Math.Round(techoFinal * (double)(porcentajeHype / 100f)))
                : Math.Max(0L, usuariosOrganicosFinal + usuariosPorMarketing);

            long usuariosMarketingTotal = Math.Max(0L, (long)Math.Round(techoFinal * (double)(Mathf.Max(0f, pctMarketingTotal) / 100f)));

            return new DesgloseHypeProyecto
            {
                tipoProyecto = proyecto.tipoProyecto,
                escalaEvaluada = proyecto.escalaProduccion,
                fansTotalesEstudio = fansEstudioSeguro,
                usuariosBaseEstudio = usuariosBaseEstudio,
                usuariosPorProduccion = usuariosPorProduccion,
                usuariosPorMarketing = usuariosMarketingTotal,
                usuariosPorPlataformasExtra = usuariosPorPlataformasExtra,
                bonoExposicionExclusividadPorcentaje = bonoExposicionExcl,
                usuariosPorExposicionExclusividad = usuariosPorExposicionExcl,
                bonoSinergiaMusica = bonoSinergiaMusica,
                bonoSinergiaMecanicas = bonoSinergiaMecanicas,
                usuariosInteresadosFinal = usuariosInteresadosFinal,
                usaTechoPorBaseInstalada = usaBaseInstalada,
                nombreConsolaExclusivaTecho = nombreConsolaExclusiva,
                baseInstaladaActivaEvaluada = baseInstaladaActiva,
                techoUsuariosInteresados = techoFinal,
                porcentajeHypeOrganico = pctOrganicoFinal,
                porcentajeHypeMarketingActivo = pctMarketingTotal,
                porcentajeHype = porcentajeHype
            };
        }

        // --- Fuente 1: Base del Estudio ---
        public static long CalcularUsuariosBaseEstudio(long fansTotalesEstudio, TipoProyectoHype tipoProyecto)
        {
            if (fansTotalesEstudio <= 0L) return 0L;

            float ratio = tipoProyecto switch
            {
                TipoProyectoHype.Secuela => PorcentajeBaseSecuela,
                TipoProyectoHype.Remake  => PorcentajeBaseRemake,
                _                        => PorcentajeBaseNuevaIP
            };

            return (long)Math.Round(fansTotalesEstudio * (double)ratio);
        }

        public static long CalcularFansBaseEstudio(long fansTotalesEstudio, TipoProyectoHype tipoProyecto) =>
            CalcularUsuariosBaseEstudio(fansTotalesEstudio, tipoProyecto);

        // --- Fuente 2: Atractivo de Producción ---
        public static long CalcularUsuariosPorProduccion(VideoJuegos.DatosProyectoVideojuego proyecto, int anoActual)
        {
            if (proyecto == null) return 0L;

            long total = 0L;

            // 2A. Calidad Gráfica (Medio / Alto / Ultra + bono de tecnología moderna para la época)
            if (proyecto.calidadGrafica != null)
            {
                var g = proyecto.calidadGrafica;
                long interesGraficos = 0L;
                int nivelesModernos = 0;

                interesGraficos += EvaluarInteresNivelGrafico(g.texturas, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.iluminacion, anoActual, ref nivelesModernos);
                if (g.activarSombras) interesGraficos += EvaluarInteresNivelGrafico(g.sombras, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.efectosVisuales, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.fisica, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.destruccion, anoActual, ref nivelesModernos);
                if (g.activarAgua) interesGraficos += EvaluarInteresNivelGrafico(g.agua, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.reflejos, anoActual, ref nivelesModernos);
                interesGraficos += EvaluarInteresNivelGrafico(g.clima, anoActual, ref nivelesModernos);

                if (g.animaciones == NivelAnimaciones.HechasAMano) interesGraficos += 20_000L;
                else if (g.animaciones == NivelAnimaciones.CapturaMovimiento)
                {
                    interesGraficos += 75_000L;
                    if (anoActual <= 2012) nivelesModernos++;
                }

                if (g.activarExpresionesFaciales)
                {
                    interesGraficos += g.expresionesFaciales == NivelExpresionesFaciales.CapturaFacial3D ? 60_000L : 20_000L;
                }

                if (nivelesModernos > 0)
                {
                    float multModerno = 1f + Mathf.Min(0.35f, nivelesModernos * 0.05f);
                    interesGraficos = (long)Math.Round(interesGraficos * (double)multModerno);
                }

                total += interesGraficos;
            }

            // 2B. Mundo y Escala (Estructura del mapa + Modo Foto con buena calidad gráfica)
            if (proyecto.mundoProgresion != null)
            {
                var m = proyecto.mundoProgresion;
                switch (m.estructuraMapa)
                {
                    case EstructuraMapa.SemiAbierto:          total += 45_000L; break;
                    case EstructuraMapa.MundoAbiertoEstandar: total += 150_000L; break;
                    case EstructuraMapa.MundoAbiertoMasivo:   total += 350_000L; break;
                }

                if (m.variedadBiomas == VariedadBiomas.VariadoTresACinco) total += 20_000L;
                else if (m.variedadBiomas == VariedadBiomas.EcosistemaCompleto) total += 55_000L;

                if (m.activarModoFoto && TieneBuenaCalidadGrafica(proyecto.calidadGrafica))
                {
                    bool graficosAltos = Exclusividad.TieneGraficosAltos(proyecto.calidadGrafica);
                    total += graficosAltos ? 110_000L : 55_000L;
                }
            }

            // 2C. Doblaje y Audio
            if (proyecto.idiomasDoblaje != null && proyecto.idiomasDoblaje.activarDoblaje)
            {
                DatosEmpresaDoblaje estudio = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(proyecto.idiomasDoblaje.indiceEmpresaDoblaje);
                if (estudio != null)
                {
                    float prestigio01 = Mathf.Clamp01((estudio.calidadVoces - 15f) / 85f);
                    long interesEstudio = (long)Math.Round(12_000d + (prestigio01 * prestigio01 * 248_000d));
                    total += interesEstudio;
                }

                int idiomasActivos = proyecto.idiomasDoblaje.ContarIdiomasActivos();
                total += idiomasActivos * 18_000L;
            }

            if (proyecto.musicaAudio != null)
            {
                if (proyecto.musicaAudio.composicionMusical == NivelComposicionMusical.OrquestaSinfonicaAAA) total += 65_000L;
                else if (proyecto.musicaAudio.composicionMusical == NivelComposicionMusical.MusicaLicenciada) total += 50_000L;
                else if (proyecto.musicaAudio.composicionMusical >= NivelComposicionMusical.BandaRockAlternativo) total += 20_000L;

                if (proyecto.musicaAudio.tecnologiaAudio == TecnologiaAudio.AudioEspacial3DAtmos) total += 45_000L;
                else if (proyecto.musicaAudio.tecnologiaAudio >= TecnologiaAudio.Envolvente51) total += 15_000L;

                if (proyecto.musicaAudio.efectosSonidoSFX == NivelEfectosSonidoSFX.DisenoSonoroAAA) total += 35_000L;
                else if (proyecto.musicaAudio.efectosSonidoSFX == NivelEfectosSonidoSFX.GrabacionFoleyPropia) total += 12_000L;
            }

            // 2D. Mecánicas clave / esenciales activadas para el género elegido
            if (proyecto.evaluacionMecanicas.esencialesActivas > 0)
            {
                total += proyecto.evaluacionMecanicas.esencialesActivas * 25_000L;
            }
            if (proyecto.evaluacionMecanicas.sinergiasActivas > 0)
            {
                total += proyecto.evaluacionMecanicas.sinergiasActivas * 12_000L;
            }

            return total;
        }

        public static long CalcularFansPorProduccion(VideoJuegos.DatosProyectoVideojuego proyecto, int anoActual) =>
            CalcularUsuariosPorProduccion(proyecto, anoActual);

        private static long EvaluarInteresNivelGrafico(NivelCalidadGrafica nivel, int anoActual, ref int nivelesModernos)
        {
            switch (nivel)
            {
                case NivelCalidadGrafica.Medio:
                    if (anoActual <= 2005) nivelesModernos++;
                    return 12_000L;

                case NivelCalidadGrafica.Alto:
                    if (anoActual <= 2012) nivelesModernos++;
                    return 45_000L;

                case NivelCalidadGrafica.Ultra:
                    nivelesModernos++;
                    return 115_000L;

                default:
                    return 0L;
            }
        }

        private static bool TieneBuenaCalidadGrafica(DatosCalidadGraficaProyecto g)
        {
            if (g == null) return false;
            return g.texturas >= NivelCalidadGrafica.Medio ||
                   g.iluminacion >= NivelCalidadGrafica.Medio ||
                   g.efectosVisuales >= NivelCalidadGrafica.Medio;
        }

        // --- Fuente 3: Campañas de Marketing ---
        public static long CalcularUsuariosPorMarketing(
            DatosLanzamientoProyecto lanzamiento,
            int anoActual,
            string idGenero = "",
            long usuariosMarketingExtra = 0L)
        {
            long total = Math.Max(0L, usuariosMarketingExtra);
            if (lanzamiento == null) return total;

            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();

            if (lanzamiento.mktRevistaPrensa && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.RevistaPrensaEspecializada, anoActual))
            {
                total += anoActual <= 2008 ? 70_000L : 45_000L;
            }

            if (lanzamiento.mktDemoJugable && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.DemoJugableGratuita, anoActual))
            {
                total += 90_000L;
            }

            if (lanzamiento.mktTrailerGameplay && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.TrailerGameplay, anoActual))
            {
                total += 130_000L;
            }

            if (lanzamiento.mktTrailerCGI && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.TrailerCGICinematico, anoActual))
            {
                total += 320_000L;
            }

            if (lanzamiento.mktPresentacionFerias && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.PresentacionFerias, anoActual))
            {
                total += 650_000L;
            }

            if (lanzamiento.mktRedesSociales && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.CampanaRedesSociales, anoActual))
            {
                total += 160_000L;
            }

            if (lanzamiento.mktStreamersCreadores && LanzamientosJuegos.EstaDisponibleCampana(TipoCampanaMarketing.CampanaStreamersCreadores, anoActual))
            {
                bool generoViral = gen.Contains("battle_royale") || gen.Contains("soulslike") || gen.Contains("survival");
                total += generoViral ? 520_000L : 380_000L;
            }

            return total;
        }

        public static long CalcularFansPorMarketing(
            DatosLanzamientoProyecto lanzamiento,
            int anoActual,
            string idGenero = "",
            long fansMarketingExtra = 0L) =>
            CalcularUsuariosPorMarketing(lanzamiento, anoActual, idGenero, fansMarketingExtra);

        // --- Fuente 4: Multiplicadores de Sinergia ---
        public static float CalcularBonoSinergiaMusica(VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            if (proyecto == null) return 0f;
            return Mathf.Max(0f, proyecto.bonusHypeAudioPorcentaje) / 100f;
        }

        public static float CalcularBonoSinergiaMecanicasYTematica(VideoJuegos.DatosProyectoVideojuego proyecto)
        {
            if (proyecto == null) return 0f;

            float bonoMecanicas = Mathf.Max(0f, proyecto.evaluacionMecanicas.bonoHypePorcentaje) / 100f;
            float bonoTematica = proyecto.sinergiaTematicaGenero.nivel == NivelSinergia.Excelente ? 0.10f : 0f;

            return bonoMecanicas + bonoTematica;
        }

        /// <summary>
        /// Compatibilidad heredada: delega el cálculo de conversión de fans a SistemaFansEstudio.cs
        /// usando las copias vendidas (o usuarios interesados como respaldo si aún no hay ventas cerradas).
        /// </summary>
        public static long CalcularNuevosFansEstudioAlLanzar(
            long copiasVendidasOInteresados,
            float calificacionFinal0a100,
            EscalaProduccion escala,
            long fansActualesEstudio = 0L,
            TipoProyectoHype tipoProyecto = TipoProyectoHype.NuevaIP)
        {
            ResultadoConversionFans res = SistemaFansEstudio.EvaluarConversionFinVentas(
                fansActualesEstudio,
                copiasVendidasOInteresados,
                calificacionFinal0a100,
                tipoProyecto);
            return res.deltaFans;
        }
    }
}
