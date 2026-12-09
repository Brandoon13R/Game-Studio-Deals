using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum NivelTestingQA
    {
        SinQA = 0,
        PruebasInternas = 1,
        BetaCerrada = 2,
        BetaAbierta = 3,
        AgenciaQAExterna = 4,
        QAAAAYCertificacion = 5
    }

    public enum NivelAntiCheat
    {
        Basico = 0,
        Servidor = 1,
        Kernel = 2
    }

    public enum NivelProteccionDRM
    {
        SinDRM = 0,
        DRMEstandar = 1,
        DRMAvanzadoDenuvo = 2
    }

    public enum ResolucionObjetivo
    {
        SD480p = 0,
        HD720p = 1,
        FullHD1080p = 2,
        QHD1440p = 3,
        UHD4K = 4
    }

    public enum RendimientoFPS
    {
        FPS30 = 0,
        FPS60 = 1,
        FPS120 = 2,
        FPSDesbloqueados240Hz = 3
    }

    public enum NivelOptimizacionHardware
    {
        Estandar = 0,
        OptimizadoGamaMediaBaja = 1,
        UltraOptimizadoSSD = 2
    }

    public enum TipoSwitchTecnico
    {
        TelemetriaCrashes = 0,
        ReescaladoDLSSFSR = 1,
        AccesibilidadVisualAuditiva = 2,
        AccesibilidadJugabilidad = 3
    }

    [Serializable]
    public struct ResumenCalidadTecnica
    {
        public float reduccionBugsPorcentaje;
        public float bonoNotaCritica;
        public float bonoReputacion;
        public float bonoFansPorcentaje;
        public bool evitaCaidaServidores;
        public bool compensaGraficosUltra;
    }

    [Serializable]
    public class DatosCalidadTecnicaProyecto
    {
        [Header("Sub-pestaña 1: Testing QA, Estabilidad y Seguridad")]
        public NivelTestingQA nivelTestingQA = NivelTestingQA.SinQA;
        public bool activarParcheDia1 = false;
        public bool activarAntiCheat = false;
        public NivelAntiCheat nivelAntiCheat = NivelAntiCheat.Basico;
        public bool activarPruebasEstres = false;
        public NivelProteccionDRM proteccionDRM = NivelProteccionDRM.SinDRM;
        public bool activarTelemetriaCrashes = false;

        [Header("Sub-pestaña 2: Optimización y Accesibilidad")]
        public ResolucionObjetivo resolucionObjetivo = ResolucionObjetivo.SD480p;
        public RendimientoFPS rendimientoFPS = RendimientoFPS.FPS30;
        public NivelOptimizacionHardware optimizacionHardware = NivelOptimizacionHardware.Estandar;
        public bool activarReescaladoInteligente = false;
        public bool activarAccesibilidadVisualAuditiva = false;
        public bool activarAccesibilidadJugabilidad = false;

        public DatosCalidadTecnicaProyecto Clonar()
        {
            return new DatosCalidadTecnicaProyecto
            {
                nivelTestingQA = nivelTestingQA,
                activarParcheDia1 = activarParcheDia1,
                activarAntiCheat = activarAntiCheat,
                nivelAntiCheat = nivelAntiCheat,
                activarPruebasEstres = activarPruebasEstres,
                proteccionDRM = proteccionDRM,
                activarTelemetriaCrashes = activarTelemetriaCrashes,
                resolucionObjetivo = resolucionObjetivo,
                rendimientoFPS = rendimientoFPS,
                optimizacionHardware = optimizacionHardware,
                activarReescaladoInteligente = activarReescaladoInteligente,
                activarAccesibilidadVisualAuditiva = activarAccesibilidadVisualAuditiva,
                activarAccesibilidadJugabilidad = activarAccesibilidadJugabilidad
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Pestaña 6: Calidad Técnica.
    /// Gestiona desbloqueos históricos por año, investigaciones permanentes en PTS,
    /// dependencias con la Pestaña 5 (PvP/BR, Co-op, Juego como Servicio),
    /// costos en USD, semanas extra e impacto técnico (bugs, reputación y crítica).
    /// </summary>
    public static class CalidadTecnicaJuegos
    {
        public const string PrefijoIdTecnico = "tecnica_";

        // Años históricos Sub-pestaña 1
        public const int AnoBetaAbierta = 2005;
        public const int AnoParcheDia1 = 2006;
        public const int AnoAntiCheatKernel = 2015;
        public const int AnoDRMAvanzado = 2014;
        public const int AnoTelemetria = 2008;

        // Años históricos Sub-pestaña 2
        public const int AnoResolucion480p = 2000;
        public const int AnoResolucion720p = 2005;
        public const int AnoResolucion1080p = 2007;
        public const int AnoResolucion1440p = 2013;
        public const int AnoResolucion4K = 2016;

        public const int AnoFPS30 = 2000;
        public const int AnoFPS60 = 2000;
        public const int AnoFPS120 = 2012;
        public const int AnoFPSDesbloqueados = 2017;

        public const int AnoOptimizacionUltraSSD = 2018;
        public const int AnoReescaladoDLSSFSR = 2019;
        public const int AnoAccesibilidadVisual = 2005;
        public const int AnoAccesibilidadJugabilidad = 2000;

        // Costos en PTS (desbloqueos permanentes)
        public const int CostoPTSTelemetria = 5;
        public const int CostoPTSResolucion720p = 8;
        public const int CostoPTSResolucion1080p = 10;
        public const int CostoPTSResolucion1440p = 12;
        public const int CostoPTSResolucion4K = 15;
        public const int CostoPTSFPS60 = 8;
        public const int CostoPTSFPS120 = 12;
        public const int CostoPTSFPSDesbloqueados = 15;
        public const int CostoPTSReescaladoDLSSFSR = 15;
        public const int CostoPTSAccesibilidadVisual = 5;
        public const int CostoPTSAccesibilidadJugabilidad = 5;

        private static readonly RegistroDesbloqueos RegistroTecnico = new RegistroDesbloqueos(PrefijoIdTecnico);

        // =====================================================================
        // PERSISTENCIA Y DESBLOQUEOS PERMANENTES
        // =====================================================================

        public static string ObtenerIdResolucion(ResolucionObjetivo res) => $"{PrefijoIdTecnico}res_{(int)res}";
        public static string ObtenerIdFPS(RendimientoFPS fps) => $"{PrefijoIdTecnico}fps_{(int)fps}";
        public static string ObtenerIdSwitch(TipoSwitchTecnico sw) => $"{PrefijoIdTecnico}sw_{(int)sw}";

        public static List<string> ObtenerIdsTecnicosDesbloqueados() => RegistroTecnico.ObtenerIds();

        public static void CargarTecnicosDesbloqueados(IEnumerable<string> ids) => RegistroTecnico.CargarDesde(ids);

        // =====================================================================
        // DEPENDENCIAS CON PESTAÑA 5 (PVP/BR, CO-OP Y LIVE SERVICE)
        // =====================================================================

        public static bool PermiteAntiCheat(DatosMecanicasSistemasProyecto mec)
        {
            return mec != null && mec.multijugadorCompetitivo;
        }

        public static bool PermitePruebasEstres(DatosMecanicasSistemasProyecto mec, DatosJuegoComoServicioProyecto srv)
        {
            bool coop = mec != null && mec.multijugadorCooperativo;
            bool pvp = mec != null && mec.multijugadorCompetitivo;
            bool liveService = srv != null && srv.activarJuegoComoServicio;
            return coop || pvp || liveService;
        }

        // =====================================================================
        // EVALUACIÓN DE AÑOS Y ESTADOS (SUB-PESTAÑA 1)
        // =====================================================================

        public static int ObtenerAnoTestingQA(NivelTestingQA qa) =>
            qa == NivelTestingQA.BetaAbierta ? AnoBetaAbierta : 2000;

        public static EstadoDesbloqueoOpcion EvaluarEstadoTestingQA(NivelTestingQA qa, int anoActual) =>
            anoActual < ObtenerAnoTestingQA(qa)
                ? EstadoDesbloqueoOpcion.BloqueadoPorAno
                : EstadoDesbloqueoOpcion.Desbloqueado;

        public static int ObtenerAnoAntiCheat(NivelAntiCheat ac) =>
            ac == NivelAntiCheat.Kernel ? AnoAntiCheatKernel : 2000;

        public static EstadoDesbloqueoOpcion EvaluarEstadoAntiCheat(NivelAntiCheat ac, int anoActual) =>
            anoActual < ObtenerAnoAntiCheat(ac)
                ? EstadoDesbloqueoOpcion.BloqueadoPorAno
                : EstadoDesbloqueoOpcion.Desbloqueado;

        public static int ObtenerAnoDRM(NivelProteccionDRM drm) =>
            drm == NivelProteccionDRM.DRMAvanzadoDenuvo ? AnoDRMAvanzado : 2000;

        public static EstadoDesbloqueoOpcion EvaluarEstadoDRM(NivelProteccionDRM drm, int anoActual) =>
            anoActual < ObtenerAnoDRM(drm)
                ? EstadoDesbloqueoOpcion.BloqueadoPorAno
                : EstadoDesbloqueoOpcion.Desbloqueado;

        public static bool EstaDisponibleParcheDia1(int anoActual) => anoActual >= AnoParcheDia1;

        // =====================================================================
        // EVALUACIÓN DE 3 ESTADOS (RESOLUCIÓN, FPS, HARDWARE Y SWITCHES CON PTS)
        // =====================================================================

        public static int ObtenerAnoResolucion(ResolucionObjetivo res) => res switch
        {
            ResolucionObjetivo.HD720p => AnoResolucion720p,
            ResolucionObjetivo.FullHD1080p => AnoResolucion1080p,
            ResolucionObjetivo.QHD1440p => AnoResolucion1440p,
            ResolucionObjetivo.UHD4K => AnoResolucion4K,
            _ => AnoResolucion480p
        };

        public static int ObtenerCostoPTSResolucion(ResolucionObjetivo res) => res switch
        {
            ResolucionObjetivo.HD720p => CostoPTSResolucion720p,
            ResolucionObjetivo.FullHD1080p => CostoPTSResolucion1080p,
            ResolucionObjetivo.QHD1440p => CostoPTSResolucion1440p,
            ResolucionObjetivo.UHD4K => CostoPTSResolucion4K,
            _ => 0
        };

        public static bool EstaResolucionDesbloqueada(ResolucionObjetivo res)
        {
            if (res == ResolucionObjetivo.SD480p) return true;
            return RegistroTecnico.EstaDesbloqueado(ObtenerIdResolucion(res));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoResolucion(ResolucionObjetivo res, int anoActual)
        {
            if (res == ResolucionObjetivo.SD480p) return EstadoDesbloqueoOpcion.Desbloqueado;
            if (anoActual < ObtenerAnoResolucion(res)) return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            return EstaResolucionDesbloqueada(res)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarResolucionDesbloqueada(ResolucionObjetivo res)
        {
            if (res == ResolucionObjetivo.SD480p) return;
            RegistroTecnico.Desbloquear(ObtenerIdResolucion(res));
        }

        public static int ObtenerAnoFPS(RendimientoFPS fps) => fps switch
        {
            RendimientoFPS.FPS60 => AnoFPS60,
            RendimientoFPS.FPS120 => AnoFPS120,
            RendimientoFPS.FPSDesbloqueados240Hz => AnoFPSDesbloqueados,
            _ => AnoFPS30
        };

        public static int ObtenerCostoPTSFPS(RendimientoFPS fps) => fps switch
        {
            RendimientoFPS.FPS60 => CostoPTSFPS60,
            RendimientoFPS.FPS120 => CostoPTSFPS120,
            RendimientoFPS.FPSDesbloqueados240Hz => CostoPTSFPSDesbloqueados,
            _ => 0
        };

        public static bool EstaFPSDesbloqueado(RendimientoFPS fps)
        {
            if (fps == RendimientoFPS.FPS30) return true;
            return RegistroTecnico.EstaDesbloqueado(ObtenerIdFPS(fps));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoFPS(RendimientoFPS fps, int anoActual)
        {
            if (fps == RendimientoFPS.FPS30) return EstadoDesbloqueoOpcion.Desbloqueado;
            if (anoActual < ObtenerAnoFPS(fps)) return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            return EstaFPSDesbloqueado(fps)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarFPSDesbloqueado(RendimientoFPS fps)
        {
            if (fps == RendimientoFPS.FPS30) return;
            RegistroTecnico.Desbloquear(ObtenerIdFPS(fps));
        }

        public static int ObtenerAnoOptimizacionHardware(NivelOptimizacionHardware opt) =>
            opt == NivelOptimizacionHardware.UltraOptimizadoSSD ? AnoOptimizacionUltraSSD : 2000;

        public static EstadoDesbloqueoOpcion EvaluarEstadoOptimizacionHardware(NivelOptimizacionHardware opt, int anoActual) =>
            anoActual < ObtenerAnoOptimizacionHardware(opt)
                ? EstadoDesbloqueoOpcion.BloqueadoPorAno
                : EstadoDesbloqueoOpcion.Desbloqueado;

        public static int ObtenerAnoSwitch(TipoSwitchTecnico sw) => sw switch
        {
            TipoSwitchTecnico.TelemetriaCrashes => AnoTelemetria,
            TipoSwitchTecnico.ReescaladoDLSSFSR => AnoReescaladoDLSSFSR,
            TipoSwitchTecnico.AccesibilidadVisualAuditiva => AnoAccesibilidadVisual,
            TipoSwitchTecnico.AccesibilidadJugabilidad => AnoAccesibilidadJugabilidad,
            _ => 2000
        };

        public static int ObtenerCostoPTSSwitch(TipoSwitchTecnico sw) => sw switch
        {
            TipoSwitchTecnico.TelemetriaCrashes => CostoPTSTelemetria,
            TipoSwitchTecnico.ReescaladoDLSSFSR => CostoPTSReescaladoDLSSFSR,
            TipoSwitchTecnico.AccesibilidadVisualAuditiva => CostoPTSAccesibilidadVisual,
            TipoSwitchTecnico.AccesibilidadJugabilidad => CostoPTSAccesibilidadJugabilidad,
            _ => 0
        };

        public static bool EstaSwitchDesbloqueado(TipoSwitchTecnico sw)
        {
            return RegistroTecnico.EstaDesbloqueado(ObtenerIdSwitch(sw));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoSwitch(TipoSwitchTecnico sw, int anoActual)
        {
            if (anoActual < ObtenerAnoSwitch(sw)) return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            return EstaSwitchDesbloqueado(sw)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarSwitchDesbloqueado(TipoSwitchTecnico sw)
        {
            RegistroTecnico.Desbloquear(ObtenerIdSwitch(sw));
        }

        public static void EstablecerSwitchActivo(DatosCalidadTecnicaProyecto datos, TipoSwitchTecnico sw, bool activo)
        {
            if (datos == null) return;
            switch (sw)
            {
                case TipoSwitchTecnico.TelemetriaCrashes: datos.activarTelemetriaCrashes = activo; break;
                case TipoSwitchTecnico.ReescaladoDLSSFSR: datos.activarReescaladoInteligente = activo; break;
                case TipoSwitchTecnico.AccesibilidadVisualAuditiva: datos.activarAccesibilidadVisualAuditiva = activo; break;
                case TipoSwitchTecnico.AccesibilidadJugabilidad: datos.activarAccesibilidadJugabilidad = activo; break;
            }
        }

        public static bool EstaSwitchActivo(DatosCalidadTecnicaProyecto datos, TipoSwitchTecnico sw)
        {
            if (datos == null) return false;
            return sw switch
            {
                TipoSwitchTecnico.TelemetriaCrashes => datos.activarTelemetriaCrashes,
                TipoSwitchTecnico.ReescaladoDLSSFSR => datos.activarReescaladoInteligente,
                TipoSwitchTecnico.AccesibilidadVisualAuditiva => datos.activarAccesibilidadVisualAuditiva,
                TipoSwitchTecnico.AccesibilidadJugabilidad => datos.activarAccesibilidadJugabilidad,
                _ => false
            };
        }

        // =====================================================================
        // RESTRICCIONES Y VALIDACIÓN PREVIA AL DESARROLLO
        // =====================================================================

        public static void AplicarRestricciones(
            DatosCalidadTecnicaProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            DatosJuegoComoServicioProyecto srv,
            int anoActual)
        {
            if (datos == null) return;

            if (!EstaDisponibleParcheDia1(anoActual)) datos.activarParcheDia1 = false;
            if (!PermiteAntiCheat(mec)) datos.activarAntiCheat = false;
            if (!PermitePruebasEstres(mec, srv)) datos.activarPruebasEstres = false;

            if (EvaluarEstadoSwitch(TipoSwitchTecnico.TelemetriaCrashes, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarTelemetriaCrashes = false;
            if (EvaluarEstadoSwitch(TipoSwitchTecnico.ReescaladoDLSSFSR, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarReescaladoInteligente = false;
            if (EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadVisualAuditiva, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarAccesibilidadVisualAuditiva = false;
            if (EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadJugabilidad, anoActual) != EstadoDesbloqueoOpcion.Desbloqueado)
                datos.activarAccesibilidadJugabilidad = false;
        }

        public static List<string> ObtenerOpcionesTecnicasPendientes(
            DatosCalidadTecnicaProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            int anoActual)
        {
            List<string> pendientes = new List<string>();
            if (datos == null) return pendientes;

            if (EvaluarEstadoTestingQA(datos.nivelTestingQA, anoActual) == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"{FormatearTestingQA(datos.nivelTestingQA)} (Disponible en {ObtenerAnoTestingQA(datos.nivelTestingQA)})");

            if (datos.activarAntiCheat && PermiteAntiCheat(mec) &&
                EvaluarEstadoAntiCheat(datos.nivelAntiCheat, anoActual) == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"Anti-Cheat {FormatearAntiCheat(datos.nivelAntiCheat)} (Disponible en {ObtenerAnoAntiCheat(datos.nivelAntiCheat)})");

            if (EvaluarEstadoDRM(datos.proteccionDRM, anoActual) == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"{FormatearDRM(datos.proteccionDRM)} (Disponible en {ObtenerAnoDRM(datos.proteccionDRM)})");

            EstadoDesbloqueoOpcion estRes = EvaluarEstadoResolucion(datos.resolucionObjetivo, anoActual);
            if (estRes == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"Resolución {FormatearResolucion(datos.resolucionObjetivo)} (Disponible en {ObtenerAnoResolucion(datos.resolucionObjetivo)})");
            else if (estRes == EstadoDesbloqueoOpcion.ListoParaInvestigar)
                pendientes.Add($"Resolución {FormatearResolucion(datos.resolucionObjetivo)} (Falta desbloquear: {ObtenerCostoPTSResolucion(datos.resolucionObjetivo)} PTS)");

            EstadoDesbloqueoOpcion estFps = EvaluarEstadoFPS(datos.rendimientoFPS, anoActual);
            if (estFps == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"Rendimiento {FormatearFPS(datos.rendimientoFPS)} (Disponible en {ObtenerAnoFPS(datos.rendimientoFPS)})");
            else if (estFps == EstadoDesbloqueoOpcion.ListoParaInvestigar)
                pendientes.Add($"Rendimiento {FormatearFPS(datos.rendimientoFPS)} (Falta desbloquear: {ObtenerCostoPTSFPS(datos.rendimientoFPS)} PTS)");

            if (EvaluarEstadoOptimizacionHardware(datos.optimizacionHardware, anoActual) == EstadoDesbloqueoOpcion.BloqueadoPorAno)
                pendientes.Add($"{FormatearOptimizacionHardware(datos.optimizacionHardware)} (Disponible en {ObtenerAnoOptimizacionHardware(datos.optimizacionHardware)})");

            return pendientes;
        }

        // =====================================================================
        // COSTOS EN USD, SEMANAS E IMPACTO TÉCNICO
        // =====================================================================

        public static float CalcularCostoCalidadTecnicaUSD(
            DatosCalidadTecnicaProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            DatosJuegoComoServicioProyecto srv,
            int anoActual = -1)
        {
            if (datos == null) return 0f;
            bool validar = anoActual >= 2000;
            float total = 0f;

            // Sub 1
            if (!validar || EvaluarEstadoTestingQA(datos.nivelTestingQA, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.nivelTestingQA switch
                {
                    NivelTestingQA.PruebasInternas => 70_000f,
                    NivelTestingQA.BetaCerrada => 145_000f,
                    NivelTestingQA.BetaAbierta => 225_000f,
                    NivelTestingQA.AgenciaQAExterna => 480_000f,
                    NivelTestingQA.QAAAAYCertificacion => 1_150_000f,
                    _ => 0f
                };
            }

            if (datos.activarParcheDia1 && (!validar || EstaDisponibleParcheDia1(anoActual)))
                total += 180_000f;

            if (datos.activarAntiCheat && PermiteAntiCheat(mec) &&
                (!validar || EvaluarEstadoAntiCheat(datos.nivelAntiCheat, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
            {
                total += datos.nivelAntiCheat switch
                {
                    NivelAntiCheat.Servidor => 330_000f,
                    NivelAntiCheat.Kernel => 720_000f,
                    _ => 120_000f
                };
            }

            if (datos.activarPruebasEstres && PermitePruebasEstres(mec, srv))
                total += 240_000f;

            if (!validar || EvaluarEstadoDRM(datos.proteccionDRM, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.proteccionDRM switch
                {
                    NivelProteccionDRM.DRMEstandar => 90_000f,
                    NivelProteccionDRM.DRMAvanzadoDenuvo => 525_000f,
                    _ => 0f
                };
            }

            if (datos.activarTelemetriaCrashes && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.TelemetriaCrashes, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 130_000f;

            // Sub 2
            if (!validar || EvaluarEstadoResolucion(datos.resolucionObjetivo, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.resolucionObjetivo switch
                {
                    ResolucionObjetivo.HD720p => 135_000f,
                    ResolucionObjetivo.FullHD1080p => 315_000f,
                    ResolucionObjetivo.QHD1440p => 630_000f,
                    ResolucionObjetivo.UHD4K => 1_200_000f,
                    _ => 0f
                };
            }

            if (!validar || EvaluarEstadoFPS(datos.rendimientoFPS, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.rendimientoFPS switch
                {
                    RendimientoFPS.FPS60 => 210_000f,
                    RendimientoFPS.FPS120 => 510_000f,
                    RendimientoFPS.FPSDesbloqueados240Hz => 870_000f,
                    _ => 0f
                };
            }

            if (!validar || EvaluarEstadoOptimizacionHardware(datos.optimizacionHardware, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                total += datos.optimizacionHardware switch
                {
                    NivelOptimizacionHardware.OptimizadoGamaMediaBaja => 270_000f,
                    NivelOptimizacionHardware.UltraOptimizadoSSD => 780_000f,
                    _ => 0f
                };
            }

            if (datos.activarReescaladoInteligente && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.ReescaladoDLSSFSR, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 360_000f;

            if (datos.activarAccesibilidadVisualAuditiva && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadVisualAuditiva, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 115_000f;

            if (datos.activarAccesibilidadJugabilidad && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadJugabilidad, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
                total += 105_000f;

            return Mathf.Round(total);
        }

        public static int CalcularSemanasCalidadTecnica(
            DatosCalidadTecnicaProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            DatosJuegoComoServicioProyecto srv,
            int anoActual = -1)
        {
            if (datos == null) return 0;
            bool validar = anoActual >= 2000;
            int semanas = 0;

            if (!validar || EvaluarEstadoTestingQA(datos.nivelTestingQA, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/1/2/2/3/5 -> ahora 0/1/1/1/2/3
                semanas += datos.nivelTestingQA switch
                {
                    NivelTestingQA.PruebasInternas => 1,
                    NivelTestingQA.BetaCerrada => 1,
                    NivelTestingQA.BetaAbierta => 1,
                    NivelTestingQA.AgenciaQAExterna => 2,
                    NivelTestingQA.QAAAAYCertificacion => 3,
                    _ => 0
                };
            }

            if (datos.activarParcheDia1 && (!validar || EstaDisponibleParcheDia1(anoActual))) semanas += 1; // Antes 2 -> ahora 1
            if (datos.activarAntiCheat && PermiteAntiCheat(mec) &&
                (!validar || EvaluarEstadoAntiCheat(datos.nivelAntiCheat, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado))
            {
                // Antes 1/2/3 -> ahora 1/1/2
                semanas += datos.nivelAntiCheat switch
                {
                    NivelAntiCheat.Servidor => 1,
                    NivelAntiCheat.Kernel => 2,
                    _ => 1
                };
            }

            if (datos.activarPruebasEstres && PermitePruebasEstres(mec, srv)) semanas += 1;

            if (!validar || EvaluarEstadoDRM(datos.proteccionDRM, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/1/2 -> ahora 0/1/1
                semanas += datos.proteccionDRM switch
                {
                    NivelProteccionDRM.DRMEstandar => 1,
                    NivelProteccionDRM.DRMAvanzadoDenuvo => 1,
                    _ => 0
                };
            }

            if (datos.activarTelemetriaCrashes && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.TelemetriaCrashes, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;

            if (!validar || EvaluarEstadoResolucion(datos.resolucionObjetivo, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/1/2/3/4 -> ahora 0/1/1/2/2
                semanas += datos.resolucionObjetivo switch
                {
                    ResolucionObjetivo.HD720p => 1,
                    ResolucionObjetivo.FullHD1080p => 1,
                    ResolucionObjetivo.QHD1440p => 2,
                    ResolucionObjetivo.UHD4K => 2,
                    _ => 0
                };
            }

            if (!validar || EvaluarEstadoFPS(datos.rendimientoFPS, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/1/2/3 -> ahora 0/1/1/2
                semanas += datos.rendimientoFPS switch
                {
                    RendimientoFPS.FPS60 => 1,
                    RendimientoFPS.FPS120 => 1,
                    RendimientoFPS.FPSDesbloqueados240Hz => 2,
                    _ => 0
                };
            }

            if (!validar || EvaluarEstadoOptimizacionHardware(datos.optimizacionHardware, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                // Antes 0/2/4 -> ahora 0/1/2
                semanas += datos.optimizacionHardware switch
                {
                    NivelOptimizacionHardware.OptimizadoGamaMediaBaja => 1,
                    NivelOptimizacionHardware.UltraOptimizadoSSD => 2,
                    _ => 0
                };
            }

            if (datos.activarReescaladoInteligente && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.ReescaladoDLSSFSR, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1; // Antes 2 -> ahora 1
            if (datos.activarAccesibilidadVisualAuditiva && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadVisualAuditiva, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;
            if (datos.activarAccesibilidadJugabilidad && (!validar || EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadJugabilidad, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)) semanas += 1;

            return semanas;
        }

        public static ResumenCalidadTecnica EvaluarResumenTecnico(
            DatosCalidadTecnicaProyecto datos,
            DatosMecanicasSistemasProyecto mec,
            DatosJuegoComoServicioProyecto srv,
            int anoActual)
        {
            ResumenCalidadTecnica res = new ResumenCalidadTecnica();
            if (datos == null) return res;

            if (EvaluarEstadoTestingQA(datos.nivelTestingQA, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                res.reduccionBugsPorcentaje += datos.nivelTestingQA switch
                {
                    NivelTestingQA.PruebasInternas => 25f,
                    NivelTestingQA.BetaCerrada => 45f,
                    NivelTestingQA.BetaAbierta => 60f,
                    NivelTestingQA.AgenciaQAExterna => 80f,
                    NivelTestingQA.QAAAAYCertificacion => 95f,
                    _ => 0f
                };
                res.bonoNotaCritica += (int)datos.nivelTestingQA * 2f;
            }

            if (datos.activarParcheDia1 && EstaDisponibleParcheDia1(anoActual))
            {
                res.reduccionBugsPorcentaje = Mathf.Min(99f, res.reduccionBugsPorcentaje + 15f);
                res.bonoNotaCritica += 2f;
            }

            if (datos.activarPruebasEstres && PermitePruebasEstres(mec, srv))
                res.evitaCaidaServidores = true;

            if (datos.activarReescaladoInteligente && EvaluarEstadoSwitch(TipoSwitchTecnico.ReescaladoDLSSFSR, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
                res.compensaGraficosUltra = true;

            if (datos.activarAccesibilidadVisualAuditiva && EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadVisualAuditiva, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                res.bonoReputacion += 6f;
                res.bonoFansPorcentaje += 8f;
            }

            if (datos.activarAccesibilidadJugabilidad && EvaluarEstadoSwitch(TipoSwitchTecnico.AccesibilidadJugabilidad, anoActual) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                res.bonoNotaCritica += 3f;
                res.bonoFansPorcentaje += 5f;
            }

            return res;
        }

        // =====================================================================
        // FORMATEO DE ETIQUETAS
        // =====================================================================

        public static string FormatearTestingQA(NivelTestingQA qa) => qa switch
        {
            NivelTestingQA.PruebasInternas => "Pruebas Internas (Propio)",
            NivelTestingQA.BetaCerrada => "Beta Cerrada (Invitados)",
            NivelTestingQA.BetaAbierta => "Beta Abierta (Público)",
            NivelTestingQA.AgenciaQAExterna => "Agencia QA Externa (Pro)",
            NivelTestingQA.QAAAAYCertificacion => "QA AAA + Certificación Total",
            _ => "Sin QA (Lanzamiento crudo)"
        };

        public static string FormatearAntiCheat(NivelAntiCheat ac) => ac switch
        {
            NivelAntiCheat.Servidor => "Nivel Servidor (+$330K)",
            NivelAntiCheat.Kernel => "Nivel Kernel (+$720K)",
            _ => "Básico (+$120K)"
        };

        public static string FormatearDRM(NivelProteccionDRM drm) => drm switch
        {
            NivelProteccionDRM.DRMEstandar => "DRM Estándar (Online)",
            NivelProteccionDRM.DRMAvanzadoDenuvo => "DRM Avanzado (Tipo Denuvo)",
            _ => "Sin DRM (Gratis)"
        };

        public static string FormatearResolucion(ResolucionObjetivo res) => res switch
        {
            ResolucionObjetivo.HD720p => "720p (HD)",
            ResolucionObjetivo.FullHD1080p => "1080p (Full HD)",
            ResolucionObjetivo.QHD1440p => "1440p (QHD)",
            ResolucionObjetivo.UHD4K => "4K (UHD)",
            _ => "480p (SD)"
        };

        public static string FormatearFPS(RendimientoFPS fps) => fps switch
        {
            RendimientoFPS.FPS60 => "60 FPS",
            RendimientoFPS.FPS120 => "120 FPS",
            RendimientoFPS.FPSDesbloqueados240Hz => "FPS Desbloqueados (240 Hz)",
            _ => "30 FPS"
        };

        public static string FormatearOptimizacionHardware(NivelOptimizacionHardware opt) => opt switch
        {
            NivelOptimizacionHardware.OptimizadoGamaMediaBaja => "Optimizado (Gama Media-Baja)",
            NivelOptimizacionHardware.UltraOptimizadoSSD => "Ultra Optimizado (Carga SSD)",
            _ => "Estándar (Gratis)"
        };

        public static string FormatearNombreSwitch(TipoSwitchTecnico sw) => sw switch
        {
            TipoSwitchTecnico.TelemetriaCrashes => "Telemetría y Reporte de Crashes",
            TipoSwitchTecnico.ReescaladoDLSSFSR => "Reescalado Inteligente (DLSS / FSR)",
            TipoSwitchTecnico.AccesibilidadVisualAuditiva => "Accesibilidad Visual y Auditiva",
            TipoSwitchTecnico.AccesibilidadJugabilidad => "Accesibilidad de Jugabilidad",
            _ => "Opción Técnica"
        };
    }
}
