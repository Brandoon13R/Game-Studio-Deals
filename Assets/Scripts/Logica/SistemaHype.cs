using System;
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
        public long fansTotalesEstudio;
        public long fansBaseEstudio;
        public long fansPorProduccion;
        public long fansPorMarketing;
        public float bonoSinergiaMusica;
        public float bonoSinergiaMecanicas;
        public long fansEsperandoFinal;
        public long techoFansEscala;
        public float porcentajeHype;
    }

    /// <summary>
    /// Sistema central de Hype y Fans Esperando:
    /// - Separa Fans Totales del Estudio (permanentes) vs. Fans Esperando el Proyecto (temporales).
    /// - Calcula fansEsperandoProyecto a partir de 4 fuentes:
    ///   1. Base del Estudio (30% Nueva IP, 70% Secuela, 65% Remake)
    ///   2. Atractivo de Producción (Gráficos con bono de era, Mundo/Escala + Modo Foto, Doblaje/Audio, Mecánicas clave)
    ///   3. Campañas de Marketing (7 campañas del Paso 6 + parámetro opcional de marketing manual)
    ///   4. Multiplicadores de Sinergia (Música + Mecánicas/Temática)
    /// - Aplica techo de 100% Hype según la escala del proyecto:
    ///   Indie = 500,000 | AA = 2,500,000 | AAA = 10,000,000.
    /// </summary>
    public static class SistemaHype
    {
        public const long TechoFansIndie = 500_000L;
        public const long TechoFansAA = 2_500_000L;
        public const long TechoFansAAA = 10_000_000L;

        public const float PorcentajeBaseNuevaIP = 0.30f;
        public const float PorcentajeBaseSecuela = 0.70f;
        public const float PorcentajeBaseRemake = 0.65f;

        // =====================================================================
        // 3. TECHO DE FANS POR ESCALA DEL PROYECTO (OPCIÓN 1)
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

        public static float CalcularPorcentajeHype(long fansEsperando, EscalaProduccion escala)
        {
            long techo = ObtenerTechoFansPorEscala(escala);
            if (techo <= 0L || fansEsperando <= 0L)
            {
                return 0f;
            }

            return Mathf.Clamp((fansEsperando / (float)techo) * 100f, 0f, 100f);
        }

        public static string FormatearFansCorto(long fans)
        {
            if (fans >= 1_000_000L)
            {
                double m = fans / 1_000_000d;
                return m >= 10d ? $"{m:0.#}M" : $"{m:0.##}M";
            }

            if (fans >= 1_000L)
            {
                double k = fans / 1_000d;
                return k >= 100d ? $"{Math.Round(k):0}K" : $"{k:0.#}K";
            }

            return fans.ToString("N0");
        }

        // =====================================================================
        // 2. CÁLCULO COMPLETO DE FANS ESPERANDO (4 FUENTES)
        // =====================================================================

        public static DesgloseHypeProyecto CalcularHypeProyecto(
            long fansTotalesEstudio,
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int anoActual,
            long fansPorMarketingExtra = 0L)
        {
            if (proyecto == null)
            {
                return new DesgloseHypeProyecto
                {
                    fansTotalesEstudio = Math.Max(0L, fansTotalesEstudio),
                    escalaEvaluada = EscalaProduccion.Indie,
                    techoFansEscala = TechoFansIndie
                };
            }

            long fansEstudioSeguro = Math.Max(0L, fansTotalesEstudio);
            long fansBaseEstudio = CalcularFansBaseEstudio(fansEstudioSeguro, proyecto.tipoProyecto);
            long fansPorProduccion = CalcularFansPorProduccion(proyecto, anoActual);
            long fansPorMarketing = CalcularFansPorMarketing(
                proyecto.lanzamiento,
                anoActual,
                proyecto.idGenero,
                Math.Max(0L, proyecto.fansPorMarketingManual) + Math.Max(0L, fansPorMarketingExtra));

            float bonoSinergiaMusica = CalcularBonoSinergiaMusica(proyecto);
            float bonoSinergiaMecanicas = CalcularBonoSinergiaMecanicasYTematica(proyecto);

            // Fórmula oficial
            long fansBase = fansBaseEstudio + fansPorProduccion + fansPorMarketing;
            long fansEsperandoFinal = (long)Mathf.Round(fansBase * (1f + bonoSinergiaMusica + bonoSinergiaMecanicas));
            if (fansEsperandoFinal < 0L) fansEsperandoFinal = 0L;

            long techoEscala = ObtenerTechoFansPorEscala(proyecto.escalaProduccion);
            float porcentajeHype = CalcularPorcentajeHype(fansEsperandoFinal, proyecto.escalaProduccion);

            return new DesgloseHypeProyecto
            {
                tipoProyecto = proyecto.tipoProyecto,
                escalaEvaluada = proyecto.escalaProduccion,
                fansTotalesEstudio = fansEstudioSeguro,
                fansBaseEstudio = fansBaseEstudio,
                fansPorProduccion = fansPorProduccion,
                fansPorMarketing = fansPorMarketing,
                bonoSinergiaMusica = bonoSinergiaMusica,
                bonoSinergiaMecanicas = bonoSinergiaMecanicas,
                fansEsperandoFinal = fansEsperandoFinal,
                techoFansEscala = techoEscala,
                porcentajeHype = porcentajeHype
            };
        }

        // --- Fuente 1: Base del Estudio ---
        public static long CalcularFansBaseEstudio(long fansTotalesEstudio, TipoProyectoHype tipoProyecto)
        {
            if (fansTotalesEstudio <= 0L) return 0L;

            float ratio = tipoProyecto switch
            {
                TipoProyectoHype.Secuela => PorcentajeBaseSecuela,
                TipoProyectoHype.Remake  => PorcentajeBaseRemake,
                _                        => PorcentajeBaseNuevaIP
            };

            return (long)Mathf.Round(fansTotalesEstudio * ratio);
        }

        // --- Fuente 2: Atractivo de Producción ---
        public static long CalcularFansPorProduccion(VideoJuegos.DatosProyectoVideojuego proyecto, int anoActual)
        {
            if (proyecto == null) return 0L;

            long total = 0L;

            // 2A. Calidad Gráfica (Medio / Alto / Ultra + bono de tecnología moderna para la época)
            if (proyecto.calidadGrafica != null)
            {
                var g = proyecto.calidadGrafica;
                long fansGraficos = 0L;
                int nivelesModernos = 0;

                fansGraficos += EvaluarFansNivelGrafico(g.texturas, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.iluminacion, anoActual, ref nivelesModernos);
                if (g.activarSombras) fansGraficos += EvaluarFansNivelGrafico(g.sombras, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.efectosVisuales, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.fisica, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.destruccion, anoActual, ref nivelesModernos);
                if (g.activarAgua) fansGraficos += EvaluarFansNivelGrafico(g.agua, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.reflejos, anoActual, ref nivelesModernos);
                fansGraficos += EvaluarFansNivelGrafico(g.clima, anoActual, ref nivelesModernos);

                if (g.animaciones == NivelAnimaciones.HechasAMano) fansGraficos += 20_000L;
                else if (g.animaciones == NivelAnimaciones.CapturaMovimiento)
                {
                    fansGraficos += 75_000L;
                    if (anoActual <= 2012) nivelesModernos++;
                }

                if (g.activarExpresionesFaciales)
                {
                    fansGraficos += g.expresionesFaciales == NivelExpresionesFaciales.CapturaFacial3D ? 60_000L : 20_000L;
                }

                // Bono extra si la tecnología gráfica es puntera para el año actual
                if (nivelesModernos > 0)
                {
                    float multModerno = 1f + Mathf.Min(0.35f, nivelesModernos * 0.05f);
                    fansGraficos = (long)Mathf.Round(fansGraficos * multModerno);
                }

                total += fansGraficos;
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

            // 2C. Doblaje y Audio (prestigio del estudio + cantidad de idiomas + audio)
            if (proyecto.idiomasDoblaje != null && proyecto.idiomasDoblaje.activarDoblaje)
            {
                DatosEmpresaDoblaje estudio = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(proyecto.idiomasDoblaje.indiceEmpresaDoblaje);
                if (estudio != null)
                {
                    // Escala de prestigio: calidadVoces 20..99 -> ~12K hasta ~260K fans
                    float prestigio01 = Mathf.Clamp01((estudio.calidadVoces - 15f) / 85f);
                    long fansEstudio = (long)Mathf.Round(12_000f + (prestigio01 * prestigio01 * 248_000f));
                    total += fansEstudio;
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

        private static long EvaluarFansNivelGrafico(NivelCalidadGrafica nivel, int anoActual, ref int nivelesModernos)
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
        public static long CalcularFansPorMarketing(
            DatosLanzamientoProyecto lanzamiento,
            int anoActual,
            string idGenero = "",
            long fansMarketingExtra = 0L)
        {
            long total = Math.Max(0L, fansMarketingExtra);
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

            // Bono adicional por compatibilidad Temática + Género
            float bonoTematica = proyecto.sinergiaTematicaGenero.nivel == NivelSinergia.Excelente
                ? 0.10f
                : 0f;

            return bonoMecanicas + bonoTematica;
        }

        // =====================================================================
        // CRECIMIENTO DE FANS PERMANENTES DEL ESTUDIO AL LANZAR UN JUEGO
        // =====================================================================

        /// <summary>
        /// Calcula cuántos fans permanentes gana el estudio (fansTotalesEstudio) al lanzar un juego,
        /// según los fans esperando el proyecto y su calificación final (0–100).
        /// </summary>
        public static long CalcularNuevosFansEstudioAlLanzar(
            long fansEsperandoProyecto,
            float calificacionFinal0a100,
            EscalaProduccion escala)
        {
            if (calificacionFinal0a100 < 50f)
            {
                return 0L;
            }

            float tasaConversion;
            if (calificacionFinal0a100 >= 95f) tasaConversion = 0.65f;
            else if (calificacionFinal0a100 >= 85f) tasaConversion = 0.45f;
            else if (calificacionFinal0a100 >= 70f) tasaConversion = 0.25f;
            else tasaConversion = 0.10f;

            long baseFans = Math.Max(fansEsperandoProyecto, ObtenerTechoFansPorEscala(escala) / 20L);
            return (long)Mathf.Round(baseFans * tasaConversion);
        }
    }
}
