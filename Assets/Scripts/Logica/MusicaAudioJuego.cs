using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum NivelComposicionMusical
    {
        MusicaLibreriaStock = 0,
        CompositorIndieDigital = 1,
        BandaRockAlternativo = 2,
        DJElectronicaSynth = 3,
        CompositorProEstudio = 4,
        MusicaLicenciada = 5,
        OrquestaSinfonicaAAA = 6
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
    public struct ResultadoSinergiaMusica
    {
        public NivelComposicionMusical nivel;
        public bool tieneSinergia;
        public float bonoHypePorcentaje;
        public string etiquetaEstado;
        public string mejoresSinergias;
    }

    [Serializable]
    public class DatosMusicaAudioProyecto
    {
        [Header("Sub-pestaña 1: Producción Musical")]
        public NivelComposicionMusical composicionMusical = NivelComposicionMusical.MusicaLibreriaStock;
        public bool activarMusicaDinamica = false;
        [Range(MusicaAudioJuego.MinPistasOST, MusicaAudioJuego.MaxPistasOST)]
        public int cantidadPistasOST = MusicaAudioJuego.MinPistasOST;

        [Header("Sub-pestaña 2: Audio y Efectos de Sonido (SFX)")]
        public TecnologiaAudio tecnologiaAudio = TecnologiaAudio.Estereo20;
        public NivelEfectosSonidoSFX efectosSonidoSFX = NivelEfectosSonidoSFX.LibreriaBasica;
        public bool activarAcusticaDinamica = false;
    }

    /// <summary>
    /// Lógica principal de Producción Musical (7 estilos con desbloqueo y sinergias de Hype),
    /// Tecnología de Audio (3 estados con años históricos 2000-2017 y desbloqueo de 10 PTS),
    /// Cantidad de Pistas OST por tramos (5 gratis -> 15 -> 25 -> 40 a 5 PTS c/u) y SFX.
    /// </summary>
    public static class MusicaAudioJuego
    {
        public const int MinPistasOST = 5;
        public const int MaxPistasOST = 40;
        public const int TopePistasTramo1 = 15;
        public const int TopePistasTramo2 = 25;
        public const int TopePistasTramo3 = 40;

        public const int CostoDesbloqueoComposicionPTS = 10;
        public const int CostoDesbloqueoTecnologiaPTS = 10;
        public const int CostoDesbloqueoTramoPistasPTS = 5;
        public const int CostoDesbloqueoFoleyPTS = 10;
        public const long CostoDesbloqueoFoleyUSD = 40_000L;
        public const int CostoDesbloqueoDisenoAAAPTS = 15;
        public const long CostoDesbloqueoDisenoAAAUSD = 180_000L;

        public const int AnoEstereo20 = 2000;
        public const int AnoEnvolvente51 = 2001;
        public const int AnoEnvolvente71Binaural = 2007;
        public const int AnoAudioEspacial3DAtmos = 2017;

        public const string PrefijoIdAudio = "audio_";
        public const string IdTramoPistas15 = "audio_ost_15";
        public const string IdTramoPistas25 = "audio_ost_25";
        public const string IdTramoPistas40 = "audio_ost_40";

        private static readonly HashSet<string> DesbloqueosAudio =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // =====================================================================
        // REGISTRO DE DESBLOQUEOS PERMANENTES DE MÚSICA Y AUDIO
        // =====================================================================

        public static string ObtenerIdComposicion(NivelComposicionMusical nivel)
            => $"audio_comp_{(int)nivel}";

        public static string ObtenerIdTecnologia(TecnologiaAudio tech)
            => $"audio_tech_{(int)tech}";

        public static string ObtenerIdSFX(NivelEfectosSonidoSFX sfx)
            => $"audio_sfx_{(int)sfx}";

        public static void ObtenerCostoDesbloqueoSFX(NivelEfectosSonidoSFX sfx, out int costoPTS, out long costoUSD)
        {
            switch (sfx)
            {
                case NivelEfectosSonidoSFX.GrabacionFoleyPropia:
                    costoPTS = CostoDesbloqueoFoleyPTS;
                    costoUSD = CostoDesbloqueoFoleyUSD;
                    break;
                case NivelEfectosSonidoSFX.DisenoSonoroAAA:
                    costoPTS = CostoDesbloqueoDisenoAAAPTS;
                    costoUSD = CostoDesbloqueoDisenoAAAUSD;
                    break;
                default:
                    costoPTS = 0;
                    costoUSD = 0L;
                    break;
            }
        }

        public static bool EstaSFXDesbloqueado(NivelEfectosSonidoSFX sfx)
        {
            if (sfx == NivelEfectosSonidoSFX.LibreriaBasica) return true;
            return DesbloqueosAudio.Contains(ObtenerIdSFX(sfx));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoSFX(NivelEfectosSonidoSFX sfx)
        {
            // Sin bloqueo por año: disponible desde el año 2000 tras investigar
            return EstaSFXDesbloqueado(sfx)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarSFXDesbloqueado(NivelEfectosSonidoSFX sfx)
        {
            if (sfx == NivelEfectosSonidoSFX.LibreriaBasica) return;
            DesbloqueosAudio.Add(ObtenerIdSFX(sfx));
        }

        public static bool EstaComposicionDesbloqueada(NivelComposicionMusical nivel)
        {
            if (nivel == NivelComposicionMusical.MusicaLibreriaStock) return true;
            return DesbloqueosAudio.Contains(ObtenerIdComposicion(nivel));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoComposicion(NivelComposicionMusical nivel)
        {
            return EstaComposicionDesbloqueada(nivel)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarComposicionDesbloqueada(NivelComposicionMusical nivel)
        {
            if (nivel == NivelComposicionMusical.MusicaLibreriaStock) return;
            DesbloqueosAudio.Add(ObtenerIdComposicion(nivel));
        }

        public static int ObtenerAnoDesbloqueoTecnologia(TecnologiaAudio tecnologia) => tecnologia switch
        {
            TecnologiaAudio.Envolvente51 => AnoEnvolvente51,
            TecnologiaAudio.Envolvente71Binaural => AnoEnvolvente71Binaural,
            TecnologiaAudio.AudioEspacial3DAtmos => AnoAudioEspacial3DAtmos,
            _ => AnoEstereo20
        };

        public static bool EstaTecnologiaAudioDesbloqueada(TecnologiaAudio tecnologia)
        {
            if (tecnologia == TecnologiaAudio.Estereo20) return true;
            return DesbloqueosAudio.Contains(ObtenerIdTecnologia(tecnologia));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoTecnologiaAudio(TecnologiaAudio tecnologia, int anoActual)
        {
            if (tecnologia == TecnologiaAudio.Estereo20)
            {
                return EstadoDesbloqueoOpcion.Desbloqueado;
            }

            if (anoActual < ObtenerAnoDesbloqueoTecnologia(tecnologia))
            {
                return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            }

            return EstaTecnologiaAudioDesbloqueada(tecnologia)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarTecnologiaAudioDesbloqueada(TecnologiaAudio tecnologia)
        {
            if (tecnologia == TecnologiaAudio.Estereo20) return;
            DesbloqueosAudio.Add(ObtenerIdTecnologia(tecnologia));
        }

        public static int ObtenerMaxPistasDesbloqueadas()
        {
            if (DesbloqueosAudio.Contains(IdTramoPistas40)) return TopePistasTramo3;
            if (DesbloqueosAudio.Contains(IdTramoPistas25)) return TopePistasTramo2;
            if (DesbloqueosAudio.Contains(IdTramoPistas15)) return TopePistasTramo1;
            return MinPistasOST;
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoCantidadPistas(int cantidadSolicitada)
        {
            return cantidadSolicitada <= ObtenerMaxPistasDesbloqueadas()
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static bool ObtenerSiguienteTramoPistas(out string idTramo, out int nuevoTope, out int pistasExtra, out int costoPTS)
        {
            int maxActual = ObtenerMaxPistasDesbloqueadas();
            if (maxActual < TopePistasTramo1)
            {
                idTramo = IdTramoPistas15;
                nuevoTope = TopePistasTramo1;
                pistasExtra = TopePistasTramo1 - MinPistasOST; // +10 -> 15
                costoPTS = CostoDesbloqueoTramoPistasPTS;
                return true;
            }
            if (maxActual < TopePistasTramo2)
            {
                idTramo = IdTramoPistas25;
                nuevoTope = TopePistasTramo2;
                pistasExtra = TopePistasTramo2 - TopePistasTramo1; // +10 -> 25
                costoPTS = CostoDesbloqueoTramoPistasPTS;
                return true;
            }
            if (maxActual < TopePistasTramo3)
            {
                idTramo = IdTramoPistas40;
                nuevoTope = TopePistasTramo3;
                pistasExtra = TopePistasTramo3 - TopePistasTramo2; // +15 -> 40
                costoPTS = CostoDesbloqueoTramoPistasPTS;
                return true;
            }

            idTramo = "";
            nuevoTope = TopePistasTramo3;
            pistasExtra = 0;
            costoPTS = 0;
            return false;
        }

        public static void MarcarTramoPistasDesbloqueado(string idTramo)
        {
            if (string.IsNullOrWhiteSpace(idTramo)) return;
            DesbloqueosAudio.Add(idTramo.Trim());
        }

        public static List<string> ObtenerIdsAudioDesbloqueados()
        {
            return new List<string>(DesbloqueosAudio);
        }

        public static void CargarAudioDesbloqueado(IEnumerable<string> ids)
        {
            DesbloqueosAudio.Clear();
            if (ids == null) return;
            foreach (string id in ids)
            {
                if (!string.IsNullOrWhiteSpace(id) && id.StartsWith(PrefijoIdAudio, StringComparison.OrdinalIgnoreCase))
                {
                    DesbloqueosAudio.Add(id.Trim());
                }
            }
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
        }

        public static List<string> ObtenerOpcionesAudioPendientes(DatosMusicaAudioProyecto datos, int anoActual)
        {
            List<string> pendientes = new List<string>();
            if (datos == null) return pendientes;

            if (!EstaComposicionDesbloqueada(datos.composicionMusical))
            {
                pendientes.Add($"{FormatearComposicion(datos.composicionMusical)} (Falta desbloquear: {CostoDesbloqueoComposicionPTS} PTS)");
            }

            int maxPistas = ObtenerMaxPistasDesbloqueadas();
            if (datos.cantidadPistasOST > maxPistas)
            {
                pendientes.Add($"Cantidad de Pistas OST ({datos.cantidadPistasOST} pistas • Máx. desbloqueado: {maxPistas})");
            }

            EstadoDesbloqueoOpcion estadoTech = EvaluarEstadoTecnologiaAudio(datos.tecnologiaAudio, anoActual);
            if (estadoTech == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                pendientes.Add($"{FormatearTecnologiaAudio(datos.tecnologiaAudio)} (Disponible en {ObtenerAnoDesbloqueoTecnologia(datos.tecnologiaAudio)})");
            }
            else if (estadoTech == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                pendientes.Add($"{FormatearTecnologiaAudio(datos.tecnologiaAudio)} (Falta desbloquear: {CostoDesbloqueoTecnologiaPTS} PTS)");
            }

            if (!EstaSFXDesbloqueado(datos.efectosSonidoSFX))
            {
                ObtenerCostoDesbloqueoSFX(datos.efectosSonidoSFX, out int sfxPts, out long sfxUsd);
                pendientes.Add($"{FormatearSFX(datos.efectosSonidoSFX)} (Falta desbloquear: {sfxPts} PTS • {IdiomaDoblajeJuegos.FormatearCostoCorto(sfxUsd)})");
            }

            return pendientes;
        }

        // =====================================================================
        // SINERGIA MUSICAL Y BONO DE HYPE (TEMÁTICA / GÉNERO / DIMENSIÓN / ÉPOCA)
        // =====================================================================

        public static ResultadoSinergiaMusica EvaluarSinergiaMusica(
            NivelComposicionMusical nivel,
            string idTematica,
            string idGenero,
            TipoDimension dimension,
            EpocaHistoria epoca)
        {
            string tem = (idTematica ?? string.Empty).Trim().ToLowerInvariant();
            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            bool es2D = dimension == TipoDimension.Dimension2D;

            bool coincide = false;
            float bonoSiCoincide = 0f;
            string sinergiasTxt = ObtenerMejoresSinergiasTexto(nivel);

            switch (nivel)
            {
                case NivelComposicionMusical.MusicaLibreriaStock:
                    return new ResultadoSinergiaMusica
                    {
                        nivel = nivel,
                        tieneSinergia = false,
                        bonoHypePorcentaje = 0f,
                        etiquetaEstado = "Genérica (+0% Hype)",
                        mejoresSinergias = sinergiasTxt
                    };

                case NivelComposicionMusical.CompositorIndieDigital:
                    bonoSiCoincide = 5f;
                    coincide = es2D ||
                        gen.Contains("plataforma") || gen.Contains("puzzle") || gen.Contains("arcade") ||
                        tem.Contains("retro") || tem.Contains("vida_escolar");
                    break;

                case NivelComposicionMusical.BandaRockAlternativo:
                    bonoSiCoincide = 8f;
                    coincide =
                        gen.Contains("accion") || gen.Contains("fps") || gen.Contains("tps") ||
                        gen.Contains("hack_and_slash") || gen.Contains("deport") || gen.Contains("lucha") ||
                        gen.Contains("mundo_abierto") || gen.Contains("battle_royale") ||
                        tem.Contains("postapocaliptico") || tem.Contains("pandillas") || tem.Contains("mafia") ||
                        tem.Contains("futbol") || tem.Contains("beisbol") || tem.Contains("tenis") || tem.Contains("baloncesto") ||
                        tem.Contains("superheroes") || tem.Contains("artes_marciales");
                    break;

                case NivelComposicionMusical.DJElectronicaSynth:
                    bonoSiCoincide = 8f;
                    coincide =
                        tem.Contains("cyber") || tem.Contains("espacial") || tem.Contains("mechas") ||
                        tem.Contains("carreras") || tem.Contains("automovilismo") ||
                        gen.Contains("carreras") || gen.Contains("ritmo") ||
                        epoca == EpocaHistoria.Futurista;
                    break;

                case NivelComposicionMusical.CompositorProEstudio:
                    bonoSiCoincide = 6f;
                    coincide =
                        tem.Contains("terror") || tem.Contains("horror") || tem.Contains("espionaje") ||
                        tem.Contains("drama") || tem.Contains("apocalipsis_zombi") ||
                        gen.Contains("horror") || gen.Contains("sigilo") || gen.Contains("aventura") ||
                        gen.Contains("novela_visual");
                    break;

                case NivelComposicionMusical.MusicaLicenciada:
                    bonoSiCoincide = 12f;
                    coincide =
                        gen.Contains("deport") || gen.Contains("carreras") || gen.Contains("mundo_abierto") ||
                        tem.Contains("futbol") || tem.Contains("beisbol") || tem.Contains("tenis") || tem.Contains("baloncesto") ||
                        tem.Contains("carreras") || tem.Contains("automovilismo") ||
                        tem.Contains("pandillas") || tem.Contains("mafia");
                    break;

                case NivelComposicionMusical.OrquestaSinfonicaAAA:
                    bonoSiCoincide = 15f;
                    coincide =
                        tem.Contains("fantasia") || tem.Contains("guerra") || tem.Contains("samurais") ||
                        tem.Contains("piratas") || tem.Contains("steampunk") || tem.Contains("magia") ||
                        gen.Contains("soulslike") || gen.Contains("rpg") || gen.Contains("mmorpg") ||
                        gen.Contains("estrategia") || gen.Contains("rts") ||
                        epoca == EpocaHistoria.Medieval || epoca == EpocaHistoria.Antigua;
                    break;
            }

            float bonoFinal = coincide ? bonoSiCoincide : 0f;
            string etiqueta;
            if (coincide)
            {
                etiqueta = $"Sinergia Activa (+{bonoFinal:0}% Hype)";
            }
            else if (nivel == NivelComposicionMusical.CompositorProEstudio)
            {
                etiqueta = "Equilibrado • Sin penalización (+0% Hype)";
            }
            else
            {
                etiqueta = $"Sin sinergia directa (+0% Hype • Máx. +{bonoSiCoincide:0}%)";
            }

            return new ResultadoSinergiaMusica
            {
                nivel = nivel,
                tieneSinergia = coincide,
                bonoHypePorcentaje = bonoFinal,
                etiquetaEstado = etiqueta,
                mejoresSinergias = sinergiasTxt
            };
        }

        // =====================================================================
        // COSTOS EN USD Y SEMANAS DE PRODUCCIÓN
        // =====================================================================

        public static float CalcularCostoMusicaAudioUSD(DatosMusicaAudioProyecto datos, int anoActual = -1)
        {
            if (datos == null) return 0f;
            bool filtrarDesbloqueo = anoActual >= 2000;

            float total = 0f;
            int pistas = Mathf.Clamp(datos.cantidadPistasOST, MinPistasOST, MaxPistasOST);
            if (filtrarDesbloqueo)
            {
                pistas = Mathf.Min(pistas, ObtenerMaxPistasDesbloqueadas());
            }

            // 1. Composición musical (solo suma costo de producción si el estilo está desbloqueado)
            if (!filtrarDesbloqueo || EstaComposicionDesbloqueada(datos.composicionMusical))
            {
                (float costoBase, float costoPorPista) = datos.composicionMusical switch
                {
                    NivelComposicionMusical.CompositorIndieDigital => (80_000f, 6_000f),
                    NivelComposicionMusical.BandaRockAlternativo => (380_000f, 22_000f),
                    NivelComposicionMusical.DJElectronicaSynth => (360_000f, 20_000f),
                    NivelComposicionMusical.CompositorProEstudio => (520_000f, 28_000f),
                    NivelComposicionMusical.MusicaLicenciada => (1_800_000f, 140_000f),
                    NivelComposicionMusical.OrquestaSinfonicaAAA => (4_500_000f, 180_000f),
                    _ => (25_000f, 2_000f)
                };
                total += costoBase + (pistas * costoPorPista);
            }

            // 2. Música dinámica en tiempo real
            if (datos.activarMusicaDinamica)
            {
                total += 350_000f;
            }

            // 3. Tecnología de audio (solo si está desbloqueada)
            if (!filtrarDesbloqueo || EvaluarEstadoTecnologiaAudio(datos.tecnologiaAudio, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.tecnologiaAudio switch
                {
                    TecnologiaAudio.Envolvente51 => 220_000f,
                    TecnologiaAudio.Envolvente71Binaural => 750_000f,
                    TecnologiaAudio.AudioEspacial3DAtmos => 2_100_000f,
                    _ => 0f
                };
            }

            // 4. Efectos de sonido (SFX) — solo suma costo de producción si está desbloqueado
            if (!filtrarDesbloqueo || EstaSFXDesbloqueado(datos.efectosSonidoSFX))
            {
                total += datos.efectosSonidoSFX switch
                {
                    NivelEfectosSonidoSFX.GrabacionFoleyPropia => 420_000f,
                    NivelEfectosSonidoSFX.DisenoSonoroAAA => 2_400_000f,
                    _ => 30_000f
                };
            }

            // 5. Acústica dinámica (eco y reverberación por entorno)
            if (datos.activarAcusticaDinamica)
            {
                total += 550_000f;
            }

            return Mathf.Round(total);
        }

        public static int CalcularSemanasMusicaAudio(DatosMusicaAudioProyecto datos, int anoActual = -1)
        {
            if (datos == null) return 0;
            bool filtrarDesbloqueo = anoActual >= 2000;

            int semanas = 0;
            int pistas = Mathf.Clamp(datos.cantidadPistasOST, MinPistasOST, MaxPistasOST);
            if (filtrarDesbloqueo)
            {
                pistas = Mathf.Min(pistas, ObtenerMaxPistasDesbloqueadas());
            }

            if (!filtrarDesbloqueo || EstaComposicionDesbloqueada(datos.composicionMusical))
            {
                semanas += datos.composicionMusical switch
                {
                    NivelComposicionMusical.CompositorIndieDigital => 2,
                    NivelComposicionMusical.BandaRockAlternativo => 3,
                    NivelComposicionMusical.DJElectronicaSynth => 3,
                    NivelComposicionMusical.CompositorProEstudio => 4,
                    NivelComposicionMusical.MusicaLicenciada => 3,
                    NivelComposicionMusical.OrquestaSinfonicaAAA => 7,
                    _ => 1
                };
                semanas += Mathf.Max(0, (pistas - MinPistasOST) / 8);
            }

            if (datos.activarMusicaDinamica)
            {
                semanas += 2;
            }

            if (!filtrarDesbloqueo || EvaluarEstadoTecnologiaAudio(datos.tecnologiaAudio, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                semanas += datos.tecnologiaAudio switch
                {
                    TecnologiaAudio.Envolvente51 => 1,
                    TecnologiaAudio.Envolvente71Binaural => 2,
                    TecnologiaAudio.AudioEspacial3DAtmos => 4,
                    _ => 0
                };
            }

            if (!filtrarDesbloqueo || EstaSFXDesbloqueado(datos.efectosSonidoSFX))
            {
                semanas += datos.efectosSonidoSFX switch
                {
                    NivelEfectosSonidoSFX.GrabacionFoleyPropia => 3,
                    NivelEfectosSonidoSFX.DisenoSonoroAAA => 6,
                    _ => 1
                };
            }

            if (datos.activarAcusticaDinamica)
            {
                semanas += 2;
            }

            return semanas;
        }

        public static float CalcularBonusHypePorcentaje(
            DatosMusicaAudioProyecto datos,
            string idTematica = "",
            string idGenero = "",
            TipoDimension dimension = TipoDimension.Dimension2D,
            EpocaHistoria epoca = EpocaHistoria.Contemporanea)
        {
            if (datos == null || !EstaComposicionDesbloqueada(datos.composicionMusical)) return 0f;
            return EvaluarSinergiaMusica(datos.composicionMusical, idTematica, idGenero, dimension, epoca).bonoHypePorcentaje;
        }

        // =====================================================================
        // FORMATEO Y DESCRIPCIONES
        // =====================================================================

        public static string FormatearComposicion(NivelComposicionMusical nivel) => nivel switch
        {
            NivelComposicionMusical.CompositorIndieDigital => "Compositor Indie (Digital)",
            NivelComposicionMusical.BandaRockAlternativo => "Banda (Rock / Alternativo)",
            NivelComposicionMusical.DJElectronicaSynth => "DJ (Electrónica / Synth)",
            NivelComposicionMusical.CompositorProEstudio => "Compositor Pro (Estudio)",
            NivelComposicionMusical.MusicaLicenciada => "Música Licenciada",
            NivelComposicionMusical.OrquestaSinfonicaAAA => "Orquesta Sinfónica AAA",
            _ => "Música de Librería (Stock)"
        };

        public static string ObtenerMejoresSinergiasTexto(NivelComposicionMusical nivel) => nivel switch
        {
            NivelComposicionMusical.CompositorIndieDigital => "Juegos 2D, Plataformas, Retro, Puzzle (+5% Hype).",
            NivelComposicionMusical.BandaRockAlternativo => "Acción, Deportes, Lucha, Mundo Abierto Urbano, Post-Apocalíptico (+8% Hype).",
            NivelComposicionMusical.DJElectronicaSynth => "Cyberpunk, Ciencia Ficción, Carreras, Futurista, Ritmo (+8% Hype).",
            NivelComposicionMusical.CompositorProEstudio => "Terror, Misterio, Sigilo, Aventura, Thriller (+6% Hype; no penaliza en ninguno).",
            NivelComposicionMusical.MusicaLicenciada => "Deportes, Carreras, Mundo Abierto Urbano (+12% Hype).",
            NivelComposicionMusical.OrquestaSinfonicaAAA => "Fantasía, Fantasía Oscura (Soulslike), RPG, Medieval, Guerra (+15% Hype).",
            _ => "Ninguna (pistas genéricas económicas, +0% Hype)."
        };

        public static string FormatearTecnologiaAudio(TecnologiaAudio tech) => tech switch
        {
            TecnologiaAudio.Envolvente51 => "Envolvente 5.1 (Dolby Digital)",
            TecnologiaAudio.Envolvente71Binaural => "Envolvente 7.1 (Dolby / Binaural)",
            TecnologiaAudio.AudioEspacial3DAtmos => "Audio Espacial 3D / Dolby Atmos",
            _ => "Estéreo (2.0)"
        };

        public static string ObtenerDescripcionTecnologia(TecnologiaAudio tech) => tech switch
        {
            TecnologiaAudio.Envolvente51 => "Popularizado en consolas con la primera Xbox y PS2 (2001 • 10 PTS).",
            TecnologiaAudio.Envolvente71Binaural => "Estándar de la generación PS3 / Xbox 360 y audífonos 7.1 (2007 • 10 PTS).",
            TecnologiaAudio.AudioEspacial3DAtmos => "Llegó a Xbox One y PC en 2017; estándar actual en Series X/S y PS5 (2017 • 10 PTS).",
            _ => "Estándar clásico en dos canales disponible gratis desde el año 2000."
        };

        public static string FormatearSFX(NivelEfectosSonidoSFX sfx) => sfx switch
        {
            NivelEfectosSonidoSFX.GrabacionFoleyPropia => "Grabación Foley Propia (+$420K)",
            NivelEfectosSonidoSFX.DisenoSonoroAAA => "Diseño Sonoro AAA (+$2.4M)",
            _ => "Librería Básica (+$30K)"
        };

        public static string ObtenerDescripcionSFX(NivelEfectosSonidoSFX sfx) => sfx switch
        {
            NivelEfectosSonidoSFX.GrabacionFoleyPropia => "Grabación propia de pisadas, golpes y objetos reales en estudio (Desbloqueo: 10 PTS • $40K).",
            NivelEfectosSonidoSFX.DisenoSonoroAAA => "Motores reales, armas en campo abierto y paisajes sonoros complejos (Desbloqueo: 15 PTS • $180K).",
            _ => "Sonidos genéricos de librería incluidos gratis desde el inicio."
        };

        public static string ObtenerAvisoTecnologiaAudio(int anoActual)
        {
            int maxPistas = ObtenerMaxPistasDesbloqueadas();
            return $"Año {anoActual}: navega con < / > para desbloquear estilos musicales (10 PTS), tecnologías de audio (10 PTS) y tramos de pistas OST (máx. actual: {maxPistas} pistas).";
        }
    }
}
