using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum EstructuraMapa
    {
        LinealPorNiveles = 0,
        SemiAbierto = 1,
        MundoAbiertoEstandar = 2,
        MundoAbiertoMasivo = 3
    }

    public enum VariedadBiomas
    {
        EntornoCerradoUnico = 0,
        UnoADosEntornos = 1,
        VariadoTresACinco = 2,
        EcosistemaCompleto = 3
    }

    public enum InterioresExplorables
    {
        SoloFachadas = 0,
        EdificiosClave = 1,
        AltaDensidadInteriores = 2
    }

    public enum DisenoNiveles
    {
        DirectoPasillo = 0,
        RutasAlternasAtajos = 1,
        VerticalidadPuzlesAmbientales = 2
    }

    public enum SecretosColeccionables
    {
        SinColeccionables = 0,
        BasicosTrofeosObjetos = 1,
        SecretosConLoreRecompensas = 2
    }

    public enum EsquemaDificultad
    {
        EstandarUnica = 0,
        ClasicaFacilNormalDificil = 1,
        DesafianteSoulslike = 2,
        PersonalizableSliders = 3
    }

    public enum TipoSwitchMundo
    {
        NuevaPartidaPlus = 0,
        SistemaLogrosTrofeos = 1,
        ModoFoto = 2,
        ContenidoPostGame = 3,
        SoporteMods = 4
    }

    [Serializable]
    public struct ResumenMundoProgresion
    {
        public bool tieneSinergiaMundoAbierto;
        public bool tieneSinergiaDificultad;
        public bool tieneSinergiaViajeRapido;
        public float bonoNotaCritica;
        public float bonoRejugabilidad;
        public float bonoHypeOrganicoPorcentaje;
        public float bonoReputacion;
    }

    [Serializable]
    public class DatosMundoProgresionProyecto
    {
        [Header("Sub-pestaña 1: Estructura y Diseño del Mundo")]
        public EstructuraMapa estructuraMapa = EstructuraMapa.LinealPorNiveles;
        public VariedadBiomas variedadBiomas = VariedadBiomas.EntornoCerradoUnico;
        public InterioresExplorables interioresExplorables = InterioresExplorables.SoloFachadas;
        public DisenoNiveles disenoNiveles = DisenoNiveles.DirectoPasillo;
        public SecretosColeccionables secretosColeccionables = SecretosColeccionables.SinColeccionables;
        public bool activarViajeRapido = false;

        [Header("Sub-pestaña 2: Dificultad y Rejugabilidad")]
        public EsquemaDificultad esquemaDificultad = EsquemaDificultad.EstandarUnica;
        public bool activarNuevaPartidaPlus = false;
        public bool activarLogrosTrofeos = false;
        public bool activarModoFoto = false;
        public bool activarContenidoPostGame = false;
        public bool activarSoporteMods = false;

        public DatosMundoProgresionProyecto Clonar()
        {
            return new DatosMundoProgresionProyecto
            {
                estructuraMapa = estructuraMapa,
                variedadBiomas = variedadBiomas,
                interioresExplorables = interioresExplorables,
                disenoNiveles = disenoNiveles,
                secretosColeccionables = secretosColeccionables,
                activarViajeRapido = activarViajeRapido,
                esquemaDificultad = esquemaDificultad,
                activarNuevaPartidaPlus = activarNuevaPartidaPlus,
                activarLogrosTrofeos = activarLogrosTrofeos,
                activarModoFoto = activarModoFoto,
                activarContenidoPostGame = activarContenidoPostGame,
                activarSoporteMods = activarSoporteMods
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Pestaña 7: Mundo y Progresión.
    /// Gestiona la estructura del mundo, variedad de biomas, interiores, diseño de niveles,
    /// coleccionables, viaje rápido, dificultad y opciones de rejugabilidad con desbloqueos
    /// históricos y permanentes en PTS.
    /// </summary>
    public static class MundoProgresion
    {
        public const string PrefijoIdMundo = "mundo_";
        public const string IdMapaMasivo = "mundo_mapa_masivo";

        // Años históricos
        public const int AnoMapaMasivo = 2008;
        public const int AnoNuevaPartidaPlus = 2000;
        public const int AnoLogrosTrofeos = 2005;
        public const int AnoModoFoto = 2014;
        public const int AnoContenidoPostGame = 2000;
        public const int AnoSoporteMods = 2004;

        // Costos en PTS (desbloqueo permanente)
        public const int CostoPTSMapaMasivo = 15;
        public const int CostoPTSNuevaPartidaPlus = 5;
        public const int CostoPTSLogrosTrofeos = 5;
        public const int CostoPTSModoFoto = 5;
        public const int CostoPTSContenidoPostGame = 8;
        public const int CostoPTSSoporteMods = 10;

        private static readonly RegistroDesbloqueos RegistroMundo = new RegistroDesbloqueos(PrefijoIdMundo);

        // =====================================================================
        // PERSISTENCIA Y DESBLOQUEOS PERMANENTES
        // =====================================================================

        public static string ObtenerIdSwitch(TipoSwitchMundo sw) => $"{PrefijoIdMundo}sw_{(int)sw}";

        public static List<string> ObtenerIdsMundoDesbloqueados() => RegistroMundo.ObtenerIds();

        public static void CargarMundoDesbloqueado(IEnumerable<string> ids) => RegistroMundo.CargarDesde(ids);

        // =====================================================================
        // EVALUACIÓN DE ESTADOS (3 ESTADOS HISTÓRICOS + PTS)
        // =====================================================================

        public static int ObtenerAnoEstructuraMapa(EstructuraMapa mapa) =>
            mapa == EstructuraMapa.MundoAbiertoMasivo ? AnoMapaMasivo : 2000;

        public static int ObtenerCostoPTSEstructuraMapa(EstructuraMapa mapa) =>
            mapa == EstructuraMapa.MundoAbiertoMasivo ? CostoPTSMapaMasivo : 0;

        public static bool EstaEstructuraMapaDesbloqueada(EstructuraMapa mapa)
        {
            if (mapa != EstructuraMapa.MundoAbiertoMasivo) return true;
            return RegistroMundo.EstaDesbloqueado(IdMapaMasivo);
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoEstructuraMapa(EstructuraMapa mapa, int anoActual)
        {
            if (mapa != EstructuraMapa.MundoAbiertoMasivo) return EstadoDesbloqueoOpcion.Desbloqueado;
            if (anoActual < AnoMapaMasivo) return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            return EstaEstructuraMapaDesbloqueada(mapa)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarEstructuraMapaDesbloqueada(EstructuraMapa mapa)
        {
            if (mapa == EstructuraMapa.MundoAbiertoMasivo)
            {
                RegistroMundo.Desbloquear(IdMapaMasivo);
            }
        }

        public static int ObtenerAnoSwitch(TipoSwitchMundo sw) => sw switch
        {
            TipoSwitchMundo.SistemaLogrosTrofeos => AnoLogrosTrofeos,
            TipoSwitchMundo.ModoFoto => AnoModoFoto,
            TipoSwitchMundo.SoporteMods => AnoSoporteMods,
            TipoSwitchMundo.ContenidoPostGame => AnoContenidoPostGame,
            _ => AnoNuevaPartidaPlus
        };

        public static int ObtenerCostoPTSSwitch(TipoSwitchMundo sw) => sw switch
        {
            TipoSwitchMundo.SistemaLogrosTrofeos => CostoPTSLogrosTrofeos,
            TipoSwitchMundo.ModoFoto => CostoPTSModoFoto,
            TipoSwitchMundo.ContenidoPostGame => CostoPTSContenidoPostGame,
            TipoSwitchMundo.SoporteMods => CostoPTSSoporteMods,
            _ => CostoPTSNuevaPartidaPlus
        };

        public static bool EstaSwitchDesbloqueado(TipoSwitchMundo sw) =>
            RegistroMundo.EstaDesbloqueado(ObtenerIdSwitch(sw));

        public static EstadoDesbloqueoOpcion EvaluarEstadoSwitch(TipoSwitchMundo sw, int anoActual)
        {
            if (anoActual < ObtenerAnoSwitch(sw)) return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            return EstaSwitchDesbloqueado(sw)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarSwitchDesbloqueado(TipoSwitchMundo sw)
        {
            RegistroMundo.Desbloquear(ObtenerIdSwitch(sw));
        }

        public static bool EstaSwitchActivo(DatosMundoProgresionProyecto datos, TipoSwitchMundo sw)
        {
            if (datos == null) return false;
            return sw switch
            {
                TipoSwitchMundo.SistemaLogrosTrofeos => datos.activarLogrosTrofeos,
                TipoSwitchMundo.ModoFoto => datos.activarModoFoto,
                TipoSwitchMundo.ContenidoPostGame => datos.activarContenidoPostGame,
                TipoSwitchMundo.SoporteMods => datos.activarSoporteMods,
                _ => datos.activarNuevaPartidaPlus
            };
        }

        public static void EstablecerSwitchActivo(DatosMundoProgresionProyecto datos, TipoSwitchMundo sw, bool activo)
        {
            if (datos == null) return;
            switch (sw)
            {
                case TipoSwitchMundo.NuevaPartidaPlus: datos.activarNuevaPartidaPlus = activo; break;
                case TipoSwitchMundo.SistemaLogrosTrofeos: datos.activarLogrosTrofeos = activo; break;
                case TipoSwitchMundo.ModoFoto: datos.activarModoFoto = activo; break;
                case TipoSwitchMundo.ContenidoPostGame: datos.activarContenidoPostGame = activo; break;
                case TipoSwitchMundo.SoporteMods: datos.activarSoporteMods = activo; break;
            }
        }

        // =====================================================================
        // RESTRICCIONES Y VALIDACIÓN PREVIA AL DESARROLLO
        // =====================================================================

        public static void AplicarRestricciones(DatosMundoProgresionProyecto datos, int anoActual)
        {
            if (datos == null) return;

            if (EvaluarEstadoSwitch(TipoSwitchMundo.NuevaPartidaPlus, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarNuevaPartidaPlus = false;
            if (EvaluarEstadoSwitch(TipoSwitchMundo.SistemaLogrosTrofeos, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarLogrosTrofeos = false;
            if (EvaluarEstadoSwitch(TipoSwitchMundo.ModoFoto, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarModoFoto = false;
            if (EvaluarEstadoSwitch(TipoSwitchMundo.ContenidoPostGame, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarContenidoPostGame = false;
            if (EvaluarEstadoSwitch(TipoSwitchMundo.SoporteMods, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarSoporteMods = false;
        }

        public static List<string> ObtenerOpcionesMundoPendientes(DatosMundoProgresionProyecto datos, int anoActual)
        {
            List<string> pendientes = new List<string>();
            if (datos == null) return pendientes;

            EstadoDesbloqueoOpcion estMapa = EvaluarEstadoEstructuraMapa(datos.estructuraMapa, anoActual);
            if (estMapa == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"{FormatearEstructuraMapa(datos.estructuraMapa)} (Disponible en {AnoMapaMasivo})");
            else if (estMapa == EstadoDesbloqueoOpcion.ListoParaInvestigar)
                pendientes.Add($"{FormatearEstructuraMapa(datos.estructuraMapa)} (Falta desbloquear: {CostoPTSMapaMasivo} PTS)");

            return pendientes;
        }

        // =====================================================================
        // COSTOS EN USD, SEMANAS Y SINERGIAS
        // =====================================================================

        public static float CalcularCostoMundoUSD(DatosMundoProgresionProyecto datos, int anoActual = -1)
        {
            if (datos == null) return 0f;
            bool validar = anoActual >= 2000;
            float total = 0f;

            if (!validar || EvaluarEstadoEstructuraMapa(datos.estructuraMapa, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.estructuraMapa switch
                {
                    EstructuraMapa.SemiAbierto => 180_000f,
                    EstructuraMapa.MundoAbiertoEstandar => 525_000f,
                    EstructuraMapa.MundoAbiertoMasivo => 1_300_000f,
                    _ => 0f
                };
            }

            total += datos.variedadBiomas switch
            {
                VariedadBiomas.EntornoCerradoUnico => 0f,
                VariedadBiomas.UnoADosEntornos => 0f,
                VariedadBiomas.VariadoTresACinco => 210_000f,
                VariedadBiomas.EcosistemaCompleto => 570_000f,
                _ => 0f
            };

            total += datos.interioresExplorables switch
            {
                InterioresExplorables.EdificiosClave => 165_000f,
                InterioresExplorables.AltaDensidadInteriores => 480_000f,
                _ => 0f
            };

            total += datos.disenoNiveles switch
            {
                DisenoNiveles.RutasAlternasAtajos => 180_000f,
                DisenoNiveles.VerticalidadPuzlesAmbientales => 390_000f,
                _ => 0f
            };

            total += datos.secretosColeccionables switch
            {
                SecretosColeccionables.BasicosTrofeosObjetos => 95_000f,
                SecretosColeccionables.SecretosConLoreRecompensas => 260_000f,
                _ => 0f
            };

            // Viaje rápido es gratis ($0)

            total += datos.esquemaDificultad switch
            {
                EsquemaDificultad.ClasicaFacilNormalDificil => 60_000f,
                EsquemaDificultad.DesafianteSoulslike => 135_000f,
                EsquemaDificultad.PersonalizableSliders => 180_000f,
                _ => 0f
            };

            if (datos.activarNuevaPartidaPlus && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.NuevaPartidaPlus, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 105_000f;
            if (datos.activarLogrosTrofeos && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.SistemaLogrosTrofeos, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 85_000f;
            if (datos.activarModoFoto && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.ModoFoto, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 95_000f;
            if (datos.activarContenidoPostGame && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.ContenidoPostGame, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 315_000f;
            if (datos.activarSoporteMods && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.SoporteMods, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 270_000f;

            return Mathf.Round(total);
        }

        public static int CalcularSemanasMundo(DatosMundoProgresionProyecto datos, int anoActual = -1)
        {
            if (datos == null) return 0;
            bool validar = anoActual >= 2000;
            int semanas = 0;

            if (!validar || EvaluarEstadoEstructuraMapa(datos.estructuraMapa, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/2/4/7 -> ahora 0/1/2/4
                semanas += datos.estructuraMapa switch
                {
                    EstructuraMapa.SemiAbierto => 1,
                    EstructuraMapa.MundoAbiertoEstandar => 2,
                    EstructuraMapa.MundoAbiertoMasivo => 4,
                    _ => 0
                };
            }

            // Antes 0/2/4 -> ahora 0/0/1/2 (incluyendo Entorno Cerrado Único gratuito)
            semanas += datos.variedadBiomas switch
            {
                VariedadBiomas.EntornoCerradoUnico => 0,
                VariedadBiomas.UnoADosEntornos => 0,
                VariedadBiomas.VariadoTresACinco => 1,
                VariedadBiomas.EcosistemaCompleto => 2,
                _ => 0
            };

            // Antes 0/1/3 -> ahora 0/1/2
            semanas += datos.interioresExplorables switch
            {
                InterioresExplorables.EdificiosClave => 1,
                InterioresExplorables.AltaDensidadInteriores => 2,
                _ => 0
            };

            // Antes 0/2/3 -> ahora 0/1/2
            semanas += datos.disenoNiveles switch
            {
                DisenoNiveles.RutasAlternasAtajos => 1,
                DisenoNiveles.VerticalidadPuzlesAmbientales => 2,
                _ => 0
            };

            // Antes 0/1/2 -> ahora 0/1/1
            semanas += datos.secretosColeccionables switch
            {
                SecretosColeccionables.BasicosTrofeosObjetos => 1,
                SecretosColeccionables.SecretosConLoreRecompensas => 1,
                _ => 0
            };

            // Antes 0/1/1/2 -> ahora 0/1/1/1
            semanas += datos.esquemaDificultad switch
            {
                EsquemaDificultad.ClasicaFacilNormalDificil => 1,
                EsquemaDificultad.DesafianteSoulslike => 1,
                EsquemaDificultad.PersonalizableSliders => 1,
                _ => 0
            };

            if (datos.activarNuevaPartidaPlus && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.NuevaPartidaPlus, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;
            if (datos.activarLogrosTrofeos && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.SistemaLogrosTrofeos, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;
            if (datos.activarModoFoto && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.ModoFoto, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;
            if (datos.activarContenidoPostGame && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.ContenidoPostGame, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 2; // Antes 3 -> ahora 2
            if (datos.activarSoporteMods && (!validar || EvaluarEstadoSwitch(TipoSwitchMundo.SoporteMods, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1; // Antes 2 -> ahora 1

            return semanas;
        }

        public static ResumenMundoProgresion EvaluarResumenMundo(
            DatosMundoProgresionProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            DatosCalidadGraficaProyecto graf,
            string idGenero,
            int anoActual)
        {
            ResumenMundoProgresion res = new ResumenMundoProgresion();
            if (datos == null) return res;

            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            bool mapaGrande = datos.estructuraMapa == EstructuraMapa.MundoAbiertoEstandar ||
                              (datos.estructuraMapa == EstructuraMapa.MundoAbiertoMasivo &&
                               EvaluarEstadoEstructuraMapa(datos.estructuraMapa, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado);

            // Sinergia con Exploración de Mundo Abierto (Pestaña 5)
            if (mec != null && mec.exploracionMundoAbierto && mapaGrande)
            {
                res.tieneSinergiaMundoAbierto = true;
                res.bonoNotaCritica += 5f;
            }

            // Viaje rápido en mapas Semi-abierto o Mundo Abierto
            if (datos.activarViajeRapido && datos.estructuraMapa != EstructuraMapa.LinealPorNiveles)
            {
                res.tieneSinergiaViajeRapido = true;
                res.bonoNotaCritica += 2.5f;
            }

            // Entorno Cerrado Único en géneros de tensión/atmósfera (ej. Alien: Isolation, Sigilo, Narrativa)
            if (datos.variedadBiomas == VariedadBiomas.EntornoCerradoUnico &&
                (gen.Contains("survival_horror") || gen.Contains("sigilo") || gen.Contains("aventura_narrativa") || gen.Contains("novela_visual")))
            {
                res.bonoNotaCritica += 3f;
            }

            // Dificultad Desafiante con Soulslike / Acción
            if (datos.esquemaDificultad == EsquemaDificultad.DesafianteSoulslike &&
                (gen.Contains("soulslike") || gen.Contains("accion") || gen.Contains("hack_and_slash")))
            {
                res.tieneSinergiaDificultad = true;
                res.bonoNotaCritica += 4f;
            }

            if (datos.activarNuevaPartidaPlus && EvaluarEstadoSwitch(TipoSwitchMundo.NuevaPartidaPlus, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
                res.bonoRejugabilidad += 5f;

            if (datos.activarLogrosTrofeos && EvaluarEstadoSwitch(TipoSwitchMundo.SistemaLogrosTrofeos, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
                res.bonoRejugabilidad += 4f;

            if (datos.activarModoFoto && EvaluarEstadoSwitch(TipoSwitchMundo.ModoFoto, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                bool buenosGraficos = graf != null && ((int)graf.texturas >= 2 || (int)graf.iluminacion >= 2);
                res.bonoHypeOrganicoPorcentaje += buenosGraficos ? 8f : 3f;
            }

            if (datos.activarContenidoPostGame && EvaluarEstadoSwitch(TipoSwitchMundo.ContenidoPostGame, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                res.bonoRejugabilidad += 8f;
                res.bonoNotaCritica += 4f;
            }

            if (datos.activarSoporteMods && EvaluarEstadoSwitch(TipoSwitchMundo.SoporteMods, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                res.bonoRejugabilidad += 10f;
                res.bonoReputacion += 10f;
            }

            return res;
        }

        // =====================================================================
        // FORMATEO DE ETIQUETAS
        // =====================================================================

        public static string FormatearEstructuraMapa(EstructuraMapa m) => m switch
        {
            EstructuraMapa.SemiAbierto => "Semi-abierto (Zonas conectadas)",
            EstructuraMapa.MundoAbiertoEstandar => "Mundo Abierto Estándar",
            EstructuraMapa.MundoAbiertoMasivo => "Mundo Abierto Masivo",
            _ => "Lineal por Niveles (Gratis)"
        };

        public static string FormatearVariedadBiomas(VariedadBiomas b) => b switch
        {
            VariedadBiomas.EntornoCerradoUnico => "Entorno Cerrado (1 lugar único • Gratis)",
            VariedadBiomas.UnoADosEntornos => "1–2 Entornos (Gratis)",
            VariedadBiomas.VariadoTresACinco => "Variado (3–5 Biomas)",
            VariedadBiomas.EcosistemaCompleto => "Ecosistema Completo (6+ Biomas)",
            _ => "Entorno Cerrado (1 lugar único • Gratis)"
        };

        public static string FormatearInteriores(InterioresExplorables i) => i switch
        {
            InterioresExplorables.EdificiosClave => "Edificios Clave",
            InterioresExplorables.AltaDensidadInteriores => "Alta Densidad de Interiores",
            _ => "Solo Fachadas (Gratis)"
        };

        public static string FormatearDisenoNiveles(DisenoNiveles d) => d switch
        {
            DisenoNiveles.RutasAlternasAtajos => "Rutas Alternas y Atajos",
            DisenoNiveles.VerticalidadPuzlesAmbientales => "Verticalidad y Puzles Ambientales",
            _ => "Directo / Pasillo (Gratis)"
        };

        public static string FormatearSecretos(SecretosColeccionables s) => s switch
        {
            SecretosColeccionables.BasicosTrofeosObjetos => "Básicos (Trofeos / Objetos)",
            SecretosColeccionables.SecretosConLoreRecompensas => "Secretos con Lore y Recompensas",
            _ => "Sin Coleccionables (Gratis)"
        };

        public static string FormatearDificultad(EsquemaDificultad d) => d switch
        {
            EsquemaDificultad.ClasicaFacilNormalDificil => "Clásica (Fácil / Normal / Difícil)",
            EsquemaDificultad.DesafianteSoulslike => "Desafiante (Estilo Soulslike)",
            EsquemaDificultad.PersonalizableSliders => "Personalizable (Sliders)",
            _ => "Estándar Única (Gratis)"
        };

        public static string FormatearNombreSwitch(TipoSwitchMundo sw) => sw switch
        {
            TipoSwitchMundo.SistemaLogrosTrofeos => "Sistema de Logros / Trofeos",
            TipoSwitchMundo.ModoFoto => "Modo Foto (Photo Mode)",
            TipoSwitchMundo.ContenidoPostGame => "Contenido Post-Game",
            TipoSwitchMundo.SoporteMods => "Soporte para Mods",
            _ => "Nueva Partida+ (New Game+)"
        };
    }
}
