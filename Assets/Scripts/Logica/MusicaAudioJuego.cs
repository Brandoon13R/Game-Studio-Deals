using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum NivelComposicionMusical
    {
        MusicaLibreriaStock = 0,
        CompositorIndieDigital = 1,
        BandaDJProfesional = 2,
        MusicaLicenciada = 3,
        OrquestaSinfonicaAAA = 4
    }

    public enum TecnologiaAudio
    {
        Estereo20 = 0,
        Envolvente51 = 1,
        Envolvente71Binaural = 2,
        AudioEspacial3DAtmos = 3
    }

    public enum NivelEfectosSonidoSFX
    {
        LibreriaBasica = 0,
        GrabacionFoleyPropia = 1,
        DisenoSonoroAAA = 2
    }

    [Serializable]
    public class DatosMusicaAudioProyecto
    {
        [Header("Sub-pestaña 1: Producción Musical")]
        public NivelComposicionMusical composicionMusical = NivelComposicionMusical.MusicaLibreriaStock;
        public bool activarMusicaDinamica = false;
        [Range(MusicaAudioJuego.MinPistasOST, MusicaAudioJuego.MaxPistasOST)]
        public int cantidadPistasOST = 10;

        [Header("Sub-pestaña 2: Audio y Efectos de Sonido (SFX)")]
        public TecnologiaAudio tecnologiaAudio = TecnologiaAudio.Estereo20;
        public NivelEfectosSonidoSFX efectosSonidoSFX = NivelEfectosSonidoSFX.LibreriaBasica;
        public bool activarAcusticaDinamica = false;
    }

    /// <summary>
    /// Lógica pura de Producción Musical, Tecnología de Audio (con desbloqueo histórico 2000-2026)
    /// y Efectos de Sonido (SFX) para la creación de videojuegos.
    /// </summary>
    public static class MusicaAudioJuego
    {
        public const int MinPistasOST = 5;
        public const int MaxPistasOST = 40;

        public const int AnoEstereo20 = 2000;
        public const int AnoEnvolvente51 = 2001;
        public const int AnoEnvolvente71Binaural = 2010;
        public const int AnoAudioEspacial3DAtmos = 2017;

        public static int ObtenerAnoDesbloqueoTecnologia(TecnologiaAudio tecnologia) => tecnologia switch
        {
            TecnologiaAudio.Envolvente51 => AnoEnvolvente51,
            TecnologiaAudio.Envolvente71Binaural => AnoEnvolvente71Binaural,
            TecnologiaAudio.AudioEspacial3DAtmos => AnoAudioEspacial3DAtmos,
            _ => AnoEstereo20
        };

        public static bool EsTecnologiaDesbloqueada(TecnologiaAudio tecnologia, int anoActual)
        {
            return anoActual >= ObtenerAnoDesbloqueoTecnologia(tecnologia);
        }

        public static TecnologiaAudio ObtenerMaximaTecnologiaDisponible(int anoActual)
        {
            if (anoActual >= AnoAudioEspacial3DAtmos) return TecnologiaAudio.AudioEspacial3DAtmos;
            if (anoActual >= AnoEnvolvente71Binaural) return TecnologiaAudio.Envolvente71Binaural;
            if (anoActual >= AnoEnvolvente51) return TecnologiaAudio.Envolvente51;
            return TecnologiaAudio.Estereo20;
        }

        public static void AplicarRestricciones(DatosMusicaAudioProyecto datos, int anoActual)
        {
            if (datos == null) return;

            datos.cantidadPistasOST = Mathf.Clamp(datos.cantidadPistasOST, MinPistasOST, MaxPistasOST);

            TecnologiaAudio maxTech = ObtenerMaximaTecnologiaDisponible(anoActual);
            if (datos.tecnologiaAudio > maxTech)
            {
                datos.tecnologiaAudio = maxTech;
            }
        }

        public static float CalcularCostoMusicaAudioUSD(DatosMusicaAudioProyecto datos)
        {
            if (datos == null) return 0f;

            float total = 0f;
            int pistas = Mathf.Clamp(datos.cantidadPistasOST, MinPistasOST, MaxPistasOST);

            // 1. Composición musical (costo base + costo por cada pista de la OST)
            (float costoBase, float costoPorPista) = datos.composicionMusical switch
            {
                NivelComposicionMusical.CompositorIndieDigital => (80_000f, 6_000f),
                NivelComposicionMusical.BandaDJProfesional => (450_000f, 25_000f),
                NivelComposicionMusical.MusicaLicenciada => (1_800_000f, 140_000f),
                NivelComposicionMusical.OrquestaSinfonicaAAA => (4_500_000f, 180_000f),
                _ => (25_000f, 2_000f)
            };
            total += costoBase + (pistas * costoPorPista);

            // 2. Música dinámica en tiempo real
            if (datos.activarMusicaDinamica)
            {
                total += 350_000f;
            }

            // 3. Tecnología de audio
            total += datos.tecnologiaAudio switch
            {
                TecnologiaAudio.Envolvente51 => 220_000f,
                TecnologiaAudio.Envolvente71Binaural => 750_000f,
                TecnologiaAudio.AudioEspacial3DAtmos => 2_100_000f,
                _ => 0f
            };

            // 4. Efectos de sonido (SFX)
            total += datos.efectosSonidoSFX switch
            {
                NivelEfectosSonidoSFX.GrabacionFoleyPropia => 420_000f,
                NivelEfectosSonidoSFX.DisenoSonoroAAA => 2_400_000f,
                _ => 30_000f
            };

            // 5. Acústica dinámica (eco y reverberación por entorno)
            if (datos.activarAcusticaDinamica)
            {
                total += 550_000f;
            }

            return Mathf.Round(total);
        }

        public static int CalcularSemanasMusicaAudio(DatosMusicaAudioProyecto datos)
        {
            if (datos == null) return 0;

            int semanas = 0;
            int pistas = Mathf.Clamp(datos.cantidadPistasOST, MinPistasOST, MaxPistasOST);

            semanas += datos.composicionMusical switch
            {
                NivelComposicionMusical.CompositorIndieDigital => 2,
                NivelComposicionMusical.BandaDJProfesional => 4,
                NivelComposicionMusical.MusicaLicenciada => 3,
                NivelComposicionMusical.OrquestaSinfonicaAAA => 7,
                _ => 1
            };

            semanas += Mathf.Max(0, (pistas - MinPistasOST) / 8);

            if (datos.activarMusicaDinamica)
            {
                semanas += 2;
            }

            semanas += datos.tecnologiaAudio switch
            {
                TecnologiaAudio.Envolvente51 => 1,
                TecnologiaAudio.Envolvente71Binaural => 2,
                TecnologiaAudio.AudioEspacial3DAtmos => 4,
                _ => 0
            };

            semanas += datos.efectosSonidoSFX switch
            {
                NivelEfectosSonidoSFX.GrabacionFoleyPropia => 3,
                NivelEfectosSonidoSFX.DisenoSonoroAAA => 6,
                _ => 1
            };

            if (datos.activarAcusticaDinamica)
            {
                semanas += 2;
            }

            return semanas;
        }

        /// <summary>
        /// Bono porcentual de Hype aportado por la producción musical (la Música Licenciada aporta el mayor impulso).
        /// </summary>
        public static float CalcularBonusHypePorcentaje(DatosMusicaAudioProyecto datos)
        {
            if (datos == null) return 0f;

            return datos.composicionMusical switch
            {
                NivelComposicionMusical.CompositorIndieDigital => 1f,
                NivelComposicionMusical.BandaDJProfesional => 4f,
                NivelComposicionMusical.MusicaLicenciada => 15f,
                NivelComposicionMusical.OrquestaSinfonicaAAA => 8f,
                _ => 0f
            };
        }

        public static string FormatearComposicion(NivelComposicionMusical nivel) => nivel switch
        {
            NivelComposicionMusical.CompositorIndieDigital => "Compositor Indie / Digital",
            NivelComposicionMusical.BandaDJProfesional => "Banda / DJ / Compositor Pro",
            NivelComposicionMusical.MusicaLicenciada => "Música Licenciada (+Hype)",
            NivelComposicionMusical.OrquestaSinfonicaAAA => "Orquesta Sinfónica (AAA)",
            _ => "Música de Librería (Stock)"
        };

        public static string ObtenerDescripcionComposicion(NivelComposicionMusical nivel) => nivel switch
        {
            NivelComposicionMusical.CompositorIndieDigital =>
                "Música original creada en computadora (chiptune, electrónica básica, MIDI).",
            NivelComposicionMusical.BandaDJProfesional =>
                "Músicos reales o productores grabando en estudio independiente (rock, jazz, electrónica pro).",
            NivelComposicionMusical.MusicaLicenciada =>
                "Derechos de canciones reales famosas (estilo GTA o FC). Sube mucho el Hype (+15%), pero es cara.",
            NivelComposicionMusical.OrquestaSinfonicaAAA =>
                "Grabada en auditorio con orquesta real. Costo altísimo, máxima calidad artística (+8% Hype).",
            _ =>
                "Pistas genéricas compradas de librería. Muy barato e ideal para empezar."
        };

        public static string FormatearTecnologiaAudio(TecnologiaAudio tech) => tech switch
        {
            TecnologiaAudio.Envolvente51 => "Envolvente 5.1 (Dolby)",
            TecnologiaAudio.Envolvente71Binaural => "Envolvente 7.1 / Binaural",
            TecnologiaAudio.AudioEspacial3DAtmos => "Audio Espacial 3D / Atmos",
            _ => "Estéreo (2.0)"
        };

        public static string ObtenerDescripcionTecnologia(TecnologiaAudio tech) => tech switch
        {
            TecnologiaAudio.Envolvente51 => "Estándar de consolas de sobremesa con sonido envolvente (2001+).",
            TecnologiaAudio.Envolvente71Binaural => "Precisión direccional avanzada para audífonos (2010+).",
            TecnologiaAudio.AudioEspacial3DAtmos => "Estándar actual de Xbox Series, PS5 y PC con audio espacial 3D (2017+).",
            _ => "Estándar clásico en dos canales disponible desde el año 2000."
        };

        public static string FormatearSFX(NivelEfectosSonidoSFX sfx) => sfx switch
        {
            NivelEfectosSonidoSFX.GrabacionFoleyPropia => "Grabación Foley Propia (+$420K)",
            NivelEfectosSonidoSFX.DisenoSonoroAAA => "Diseño Sonoro AAA (+$2.4M)",
            _ => "Librería Básica (+$30K)"
        };

        public static string ObtenerDescripcionSFX(NivelEfectosSonidoSFX sfx) => sfx switch
        {
            NivelEfectosSonidoSFX.GrabacionFoleyPropia => "Grabación propia de pisadas, golpes y objetos reales en estudio.",
            NivelEfectosSonidoSFX.DisenoSonoroAAA => "Motores reales, armas en campo abierto y paisajes sonoros complejos.",
            _ => "Sonidos genéricos de librería listos para producción económica."
        };

        public static string ObtenerAvisoTecnologiaAudio(int anoActual)
        {
            TecnologiaAudio maxTech = ObtenerMaximaTecnologiaDisponible(anoActual);
            return maxTech switch
            {
                TecnologiaAudio.Estereo20 =>
                    $"Año {anoActual}: Estéreo (2.0) activo. Próximos desbloqueos: 5.1 en {AnoEnvolvente51}, 7.1 en {AnoEnvolvente71Binaural}, Atmos 3D en {AnoAudioEspacial3DAtmos}.",
                TecnologiaAudio.Envolvente51 =>
                    $"Año {anoActual}: Hasta Envolvente 5.1 desbloqueado. Próximos: 7.1 Binaural ({AnoEnvolvente71Binaural}) y Atmos 3D ({AnoAudioEspacial3DAtmos}).",
                TecnologiaAudio.Envolvente71Binaural =>
                    $"Año {anoActual}: Hasta Envolvente 7.1 / Binaural desbloqueado. Audio Espacial 3D / Dolby Atmos se desbloquea en {AnoAudioEspacial3DAtmos}.",
                _ =>
                    $"Año {anoActual}: Todas las tecnologías de audio están desbloqueadas, incluido Audio Espacial 3D / Dolby Atmos."
            };
        }
    }
}
