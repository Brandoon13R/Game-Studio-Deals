using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum EstadoDesbloqueoOpcion
    {
        BloqueadoPorAno = 0,
        ListoParaInvestigar = 1,
        Desbloqueado = 2
    }

    [Serializable]
    public struct DatosDesbloqueoTecnologia
    {
        public string idTecnologia;
        public string nombreVisible;
        public int anoDesbloqueo;
        public int costoPTS;
        public long costoUSD;

        public bool EsGratisInicial => costoPTS <= 0 && costoUSD <= 0;
    }
    public enum EpocaHistoria
    {
        Atemporal = 0,
        Prehistoria = 1,
        Antigua = 2,
        Medieval = 3,
        Moderna = 4,
        Contemporanea = 5,
        Futurista = 6
    }

    public enum NivelPersonajes
    {
        SinPersonajes = 0,
        Basicos = 1,
        Desarrollados = 2,
        Complejos = 3,
        ElencoAAA = 4
    }

    public enum DuracionCampana
    {
        SinCampana = 0,
        Corta_2a5h = 1,
        Media_6a15h = 2,
        Larga_16a40h = 3,
        Epica_MasDe40h = 4
    }

    public enum NivelCinematicas
    {
        Ninguna = 0,
        DialogosTexto = 1,
        Ilustradas2D = 2,
        EnTiempoReal = 3,
        PreRenderizadasAAA = 4
    }

    public enum TonoNarrativo
    {
        Comedia = 0,
        Aventura = 1,
        Dramatico = 2,
        Oscuro = 3
    }

    public enum SistemaDialogos
    {
        GuionLineal = 0,
        OpcionesSimples = 1,
        ArbolConsecuencias = 2
    }

    public enum TipoCompanerosNPC
    {
        AliadosBasicos = 0,
        CompanerosConDialogo = 1,
        EscuadronHistoriasPropias = 2,
        SistemaAfinidadRelaciones = 3
    }

    public enum NivelAnimaciones
    {
        Basicas = 0,
        HechasAMano = 1,
        CapturaMovimiento = 2
    }

    public enum NivelExpresionesFaciales
    {
        Basicas = 0,
        DetalladasAMano = 1,
        CapturaFacial3D = 2
    }

    public enum NivelCalidadGrafica
    {
        Desactivado = 0,
        Basico = 1,
        Medio = 2,
        Alto = 3,
        Ultra = 4
    }

    [Serializable]
    public class DatosHistoriaProyecto
    {
        [TextArea(2, 4)]
        public string sinopsis = "";
        public EpocaHistoria epoca = EpocaHistoria.Contemporanea;
        public TonoNarrativo tonoNarrativo = TonoNarrativo.Aventura;
        public NivelPersonajes personajes = NivelPersonajes.Basicos;
        [Range(1, 5)] public int cantidadProtagonistas = 1;
        [Range(0, 3)] public int cantidadVillanos = 1;
        public SistemaDialogos sistemaDialogos = SistemaDialogos.GuionLineal;
        public bool activarCompanerosNPC = false;
        public TipoCompanerosNPC tipoCompanerosNPC = TipoCompanerosNPC.AliadosBasicos;
        [Range(1, 4)] public int cantidadAliados = 1;
        public DuracionCampana duracion = DuracionCampana.Corta_2a5h;
        public NivelCinematicas cinematicas = NivelCinematicas.DialogosTexto;
        public bool activarMultiplesFinales = false;
        [Range(1, 4)] public int cantidadFinalesAlternos = 1;
        [Range(0, 30)] public int cantidadMisionesSecundarias = 0;
    }

    [Serializable]
    public class DatosCalidadGraficaProyecto
    {
        public NivelCalidadGrafica texturas = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica iluminacion = NivelCalidadGrafica.Basico;
        public bool activarSombras = true;
        public NivelCalidadGrafica sombras = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica efectosVisuales = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica fisica = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica destruccion = NivelCalidadGrafica.Desactivado;
        public NivelAnimaciones animaciones = NivelAnimaciones.Basicas;
        public bool activarExpresionesFaciales = false;
        public NivelExpresionesFaciales expresionesFaciales = NivelExpresionesFaciales.Basicas;
        public bool activarAgua = false;
        public NivelCalidadGrafica agua = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica reflejos = NivelCalidadGrafica.Desactivado;
        public NivelCalidadGrafica clima = NivelCalidadGrafica.Desactivado;
    }

    [Serializable]
    public class PerfilReglasProduccion
    {
        public int anoActual = 2000;
        public bool es2D;
        public bool historiaEsOpcional;
        public string avisoHistoria = "";
        public string avisoGraficos = "";

        public NivelPersonajes maxPersonajes = NivelPersonajes.ElencoAAA;
        public DuracionCampana maxDuracion = DuracionCampana.Epica_MasDe40h;
        public NivelCinematicas maxCinematicas = NivelCinematicas.PreRenderizadasAAA;

        public NivelCalidadGrafica maxTexturas = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxIluminacion = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxSombras = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxEfectosVisuales = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxFisica = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxDestruccion = NivelCalidadGrafica.Ultra;
        public NivelAnimaciones maxAnimaciones = NivelAnimaciones.CapturaMovimiento;
        public NivelExpresionesFaciales maxExpresionesFaciales = NivelExpresionesFaciales.CapturaFacial3D;
        public NivelCalidadGrafica maxAgua = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxReflejos = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxClima = NivelCalidadGrafica.Ultra;
    }

    public static class ReglasProduccion
    {
        public static DatosEmpresaDoblaje[] EmpresasDoblaje => IdiomaDoblajeJuegos.EmpresasDoblaje;

        public static DatosEmpresaDoblaje ObtenerEmpresaDoblaje(int indice)
            => IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(indice);

        public static void AplicarRestriccionesDoblaje(DatosIdiomasDoblajeProyecto doblaje)
            => IdiomaDoblajeJuegos.AplicarRestricciones(doblaje);

        public static float CalcularCostoDoblajeUSD(DatosIdiomasDoblajeProyecto doblaje)
            => IdiomaDoblajeJuegos.CalcularCostoDoblajeUSD(doblaje);

        public static int CalcularSemanasDoblaje(DatosIdiomasDoblajeProyecto doblaje)
            => IdiomaDoblajeJuegos.CalcularSemanasDoblaje(doblaje);

        // =====================================================================
        // REGISTRO DE TECNOLOGÍAS GRÁFICAS DESBLOQUEADAS PERMANENTEMENTE
        // =====================================================================

        private static readonly RegistroDesbloqueos RegistroGraficos = new RegistroDesbloqueos("graf_");

        public static bool EstaTecnologiaGraficaDesbloqueada(string idTecnologia)
        {
            if (string.IsNullOrWhiteSpace(idTecnologia)) return true;
            return RegistroGraficos.EstaDesbloqueado(idTecnologia);
        }

        public static void MarcarTecnologiaGraficaDesbloqueada(string idTecnologia) =>
            RegistroGraficos.Desbloquear(idTecnologia);

        public static List<string> ObtenerIdsTecnologiasGraficasDesbloqueadas() =>
            RegistroGraficos.ObtenerIds();

        public static void CargarTecnologiasGraficasDesbloqueadas(IEnumerable<string> ids) =>
            RegistroGraficos.CargarDesde(ids);

        /// <summary>
        /// Devuelve el año histórico y costo independiente de desbloqueo permanente (PTS + USD)
        /// para cualquier opción y nivel de la pestaña de Calidad Gráfica.
        /// </summary>
        public static DatosDesbloqueoTecnologia ObtenerDatosDesbloqueoGrafico(string claveOpcion, int nivel)
        {
            switch (claveOpcion)
            {
                case "texturas":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_texturas_medio", "Calidad de Texturas (Medio)", 2002, 10, 40_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_texturas_alto", "Calidad de Texturas (Alto)", 2006, 14, 180_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_texturas_ultra", "Calidad de Texturas (Ultra)", 2014, 18, 680_000L),
                        _ => CrearDatoTechGratis("Calidad de Texturas (Básico)")
                    };

                case "iluminacion":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_iluminacion_medio", "Sistema de Iluminación (Medio)", 2003, 10, 45_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_iluminacion_alto", "Sistema de Iluminación (Alto)", 2007, 15, 225_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_iluminacion_ultra", "Sistema de Iluminación (Ultra)", 2016, 20, 900_000L),
                        _ => CrearDatoTechGratis("Sistema de Iluminación (Básico)")
                    };

                case "sombras":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_sombras_medio", "Nivel de Sombras (Medio)", 2004, 10, 30_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_sombras_alto", "Nivel de Sombras (Alto)", 2008, 13, 135_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_sombras_ultra", "Nivel de Sombras (Ultra)", 2015, 17, 525_000L),
                        _ => CrearDatoTechGratis("Nivel de Sombras (Básico)")
                    };

                case "efectosVisuales":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_particulas_medio", "Efectos Visuales (Medio)", 2003, 10, 40_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_particulas_alto", "Efectos Visuales (Alto)", 2008, 14, 165_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_particulas_ultra", "Efectos Visuales (Ultra)", 2015, 18, 600_000L),
                        _ => CrearDatoTechGratis("Efectos Visuales (Básico)")
                    };

                case "fisica":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_fisica_medio", "Motor de Física (Medio)", 2002, 12, 75_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_fisica_alto", "Motor de Física (Alto)", 2007, 16, 330_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_fisica_ultra", "Motor de Física (Ultra)", 2015, 20, 1_150_000L),
                        _ => CrearDatoTechGratis("Motor de Física (Básico)")
                    };

                case "destruccion":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_destruccion_medio", "Destrucción de Escenarios (Medio)", 2001, 11, 60_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_destruccion_alto", "Destrucción de Escenarios (Alto)", 2008, 15, 270_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_destruccion_ultra", "Destrucción de Escenarios (Ultra)", 2016, 19, 975_000L),
                        _ => CrearDatoTechGratis("Destrucción de Escenarios (Básico)")
                    };

                case "agua":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_agua_medio", "Comportamiento del Agua (Medio)", 2002, 10, 45_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_agua_alto", "Comportamiento del Agua (Alto)", 2006, 13, 150_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_agua_ultra", "Comportamiento del Agua (Ultra)", 2014, 16, 570_000L),
                        _ => CrearDatoTechGratis("Comportamiento del Agua (Estática)")
                    };

                case "reflejos":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_reflejos_medio", "Reflejos (Medio SSR)", 2011, 12, 120_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_reflejos_alto", "Reflejos (Alto Híbrido)", 2015, 16, 375_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_reflejos_ultra", "Reflejos (Ray Tracing)", 2018, 20, 1_350_000L),
                        _ => CrearDatoTechGratis("Reflejos (Básico)")
                    };

                case "clima":
                    return nivel switch
                    {
                        (int)NivelCalidadGrafica.Medio => CrearDatoTech("graf_clima_medio", "Clima Dinámico (Medio)", 2004, 10, 40_000L),
                        (int)NivelCalidadGrafica.Alto => CrearDatoTech("graf_clima_alto", "Clima Dinámico (Alto)", 2013, 14, 180_000L),
                        (int)NivelCalidadGrafica.Ultra => CrearDatoTech("graf_clima_ultra", "Clima Dinámico (Ultra)", 2018, 17, 630_000L),
                        _ => CrearDatoTechGratis("Clima Dinámico (Básico)")
                    };

                case "animaciones":
                    return nivel switch
                    {
                        (int)NivelAnimaciones.CapturaMovimiento => CrearDatoTech("graf_animaciones_mocap", "Animaciones (MoCap)", 2005, 18, 750_000L),
                        _ => CrearDatoTechGratis("Animaciones (Básicas / Hechas a Mano)")
                    };

                case "expresionesFaciales":
                    return nivel switch
                    {
                        (int)NivelExpresionesFaciales.DetalladasAMano => CrearDatoTech("graf_faciales_detalladas", "Expresiones Faciales (Detalladas)", 2004, 12, 90_000L),
                        (int)NivelExpresionesFaciales.CapturaFacial3D => CrearDatoTech("graf_faciales_captura3d", "Expresiones Faciales (Captura AAA)", 2011, 20, 1_200_000L),
                        _ => CrearDatoTechGratis("Expresiones Faciales (Básicas)")
                    };

                default:
                    return CrearDatoTechGratis("Opción Gráfica");
            }
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoGrafico(
            string claveOpcion,
            int nivel,
            int anoActual,
            out DatosDesbloqueoTecnologia info)
        {
            info = ObtenerDatosDesbloqueoGrafico(claveOpcion, nivel);
            if (info.EsGratisInicial)
            {
                return EstadoDesbloqueoOpcion.Desbloqueado;
            }

            if (anoActual < info.anoDesbloqueo)
            {
                return EstadoDesbloqueoOpcion.BloqueadoPorAno;
            }

            if (EstaTecnologiaGraficaDesbloqueada(info.idTecnologia))
            {
                return EstadoDesbloqueoOpcion.Desbloqueado;
            }

            return EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static bool EstaOpcionGraficaDisponibleParaProducir(string claveOpcion, int nivel, int anoActual)
        {
            return EvaluarEstadoGrafico(claveOpcion, nivel, anoActual, out _) == EstadoDesbloqueoOpcion.Desbloqueado;
        }

        public static List<string> ObtenerOpcionesGraficasPendientes(DatosCalidadGraficaProyecto graficos, int anoActual)
        {
            List<string> pendientes = new List<string>();
            if (graficos == null) return pendientes;

            VerificarPendiente(pendientes, "texturas", (int)graficos.texturas, anoActual);
            VerificarPendiente(pendientes, "iluminacion", (int)graficos.iluminacion, anoActual);
            if (graficos.activarSombras) VerificarPendiente(pendientes, "sombras", (int)graficos.sombras, anoActual);
            VerificarPendiente(pendientes, "efectosVisuales", (int)graficos.efectosVisuales, anoActual);
            VerificarPendiente(pendientes, "fisica", (int)graficos.fisica, anoActual);
            VerificarPendiente(pendientes, "destruccion", (int)graficos.destruccion, anoActual);
            VerificarPendiente(pendientes, "animaciones", (int)graficos.animaciones, anoActual);
            if (graficos.activarExpresionesFaciales) VerificarPendiente(pendientes, "expresionesFaciales", (int)graficos.expresionesFaciales, anoActual);
            if (graficos.activarAgua) VerificarPendiente(pendientes, "agua", (int)graficos.agua, anoActual);
            VerificarPendiente(pendientes, "reflejos", (int)graficos.reflejos, anoActual);
            VerificarPendiente(pendientes, "clima", (int)graficos.clima, anoActual);

            return pendientes;
        }

        private static void VerificarPendiente(List<string> lista, string clave, int nivel, int anoActual)
        {
            EstadoDesbloqueoOpcion estado = EvaluarEstadoGrafico(clave, nivel, anoActual, out DatosDesbloqueoTecnologia info);
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                lista.Add($"{info.nombreVisible} (Disponible en {info.anoDesbloqueo})");
            }
            else if (estado == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                lista.Add($"{info.nombreVisible} (Falta desbloquear)");
            }
        }

        private static DatosDesbloqueoTecnologia CrearDatoTech(string id, string nombre, int ano, int pts, long usd)
        {
            return new DatosDesbloqueoTecnologia
            {
                idTecnologia = id,
                nombreVisible = nombre,
                anoDesbloqueo = ano,
                costoPTS = pts,
                costoUSD = usd
            };
        }

        private static DatosDesbloqueoTecnologia CrearDatoTechGratis(string nombre)
        {
            return new DatosDesbloqueoTecnologia
            {
                idTecnologia = "",
                nombreVisible = nombre,
                anoDesbloqueo = 2000,
                costoPTS = 0,
                costoUSD = 0L
            };
        }

        // =====================================================================
        // DESBLOQUEO HISTÓRICO POR AÑO (2000 - 2018+) EN CALIDAD GRÁFICA
        // =====================================================================

        // Sub-pestaña 1: Texturas, Iluminación, Sombras y Partículas
        public static NivelCalidadGrafica ObtenerMaxTexturasPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2002, 2006, 2014);

        public static NivelCalidadGrafica ObtenerMaxIluminacionPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2003, 2007, 2016);

        public static NivelCalidadGrafica ObtenerMaxSombrasPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2004, 2008, 2015);

        public static NivelCalidadGrafica ObtenerMaxEfectosVisualesPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2003, 2008, 2015);

        // Sub-pestaña 2: Física, Destrucción, Animaciones y Expresiones Faciales
        public static NivelCalidadGrafica ObtenerMaxFisicaPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2002, 2007, 2015);

        public static NivelCalidadGrafica ObtenerMaxDestruccionPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2001, 2008, 2016);

        public static NivelAnimaciones ObtenerMaxAnimacionesPorAno(int ano)
            => ano >= 2005 ? NivelAnimaciones.CapturaMovimiento : NivelAnimaciones.HechasAMano;

        public static NivelExpresionesFaciales ObtenerMaxExpresionesFacialesPorAno(int ano)
        {
            if (ano >= 2011) return NivelExpresionesFaciales.CapturaFacial3D;
            if (ano >= 2004) return NivelExpresionesFaciales.DetalladasAMano;
            return NivelExpresionesFaciales.Basicas;
        }

        // Sub-pestaña 3: Agua, Reflejos y Clima Dinámico
        public static NivelCalidadGrafica ObtenerMaxAguaPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2002, 2006, 2014);

        public static NivelCalidadGrafica ObtenerMaxReflejosPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2011, 2015, 2018);

        public static NivelCalidadGrafica ObtenerMaxClimaPorAno(int ano)
            => CalcularMaxNivelGraficoPorAnos(ano, 2000, 2004, 2013, 2018);

        public static int ObtenerAnoSiguienteNivelGrafico(NivelCalidadGrafica nivelActual, int anoBasico, int anoMedio, int anoAlto, int anoUltra)
        {
            return nivelActual switch
            {
                NivelCalidadGrafica.Desactivado => anoBasico,
                NivelCalidadGrafica.Basico => anoMedio,
                NivelCalidadGrafica.Medio => anoAlto,
                NivelCalidadGrafica.Alto => anoUltra,
                _ => 0
            };
        }

        public static int ObtenerAnoSiguienteAnimaciones(NivelAnimaciones nivelActual)
            => nivelActual < NivelAnimaciones.CapturaMovimiento ? 2005 : 0;

        public static int ObtenerAnoSiguienteExpresionesFaciales(NivelExpresionesFaciales nivelActual) => nivelActual switch
        {
            NivelExpresionesFaciales.Basicas => 2004,
            NivelExpresionesFaciales.DetalladasAMano => 2011,
            _ => 0
        };

        private static NivelCalidadGrafica CalcularMaxNivelGraficoPorAnos(int anoActual, int anoBasico, int anoMedio, int anoAlto, int anoUltra)
        {
            if (anoActual >= anoUltra) return NivelCalidadGrafica.Ultra;
            if (anoActual >= anoAlto) return NivelCalidadGrafica.Alto;
            if (anoActual >= anoMedio) return NivelCalidadGrafica.Medio;
            if (anoActual >= anoBasico) return NivelCalidadGrafica.Basico;
            return NivelCalidadGrafica.Desactivado;
        }

        private static NivelCalidadGrafica MinNivel(NivelCalidadGrafica a, NivelCalidadGrafica b)
            => (NivelCalidadGrafica)Mathf.Min((int)a, (int)b);

        public static PerfilReglasProduccion EvaluarPerfil(string idGenero, TipoDimension dimension, string idTematica, int anoActual = 2000)
        {
            string gen = (idGenero ?? string.Empty).ToLowerInvariant();
            bool es2D = dimension == TipoDimension.Dimension2D;
            int ano = Mathf.Max(2000, anoActual);

            // Techos técnicos de navegación libre (el año y la investigación se evalúan en 3 estados por tarjeta)
            PerfilReglasProduccion perfil = new PerfilReglasProduccion
            {
                anoActual = ano,
                es2D = es2D
            };

            if (es2D)
            {
                perfil.maxIluminacion = NivelCalidadGrafica.Alto;
                perfil.maxSombras = NivelCalidadGrafica.Medio;
                perfil.maxFisica = NivelCalidadGrafica.Alto;
                perfil.maxDestruccion = NivelCalidadGrafica.Medio;
                perfil.maxAgua = NivelCalidadGrafica.Medio;
                perfil.maxReflejos = NivelCalidadGrafica.Desactivado;
                perfil.maxClima = NivelCalidadGrafica.Medio;
                perfil.maxCinematicas = NivelCinematicas.Ilustradas2D;
                perfil.avisoGraficos = $"Año {ano} (Modo 2D): navega con < / > para ver fechas de desbloqueo o investigar tecnologías disponibles.";
            }
            else
            {
                perfil.avisoGraficos = $"Año {ano}: navega con < / > o haz clic en las barras para explorar tecnologías gráficas e investigalas en el Laboratorio I+D.";
            }

            bool esGeneroSinNarrativaPesada =
                gen.Contains("arcade") ||
                gen.Contains("puzzle") ||
                gen.Contains("deport") ||
                gen.Contains("sport") ||
                gen.Contains("carrera") ||
                gen.Contains("racing") ||
                gen.Contains("simula");

            if (esGeneroSinNarrativaPesada)
            {
                perfil.historiaEsOpcional = true;
                perfil.maxPersonajes = NivelPersonajes.Desarrollados;
                perfil.maxDuracion = DuracionCampana.Media_6a15h;
                perfil.avisoHistoria = "Este género prioriza la jugabilidad; la campaña narrativa es opcional y tiene límite medio.";
            }

            return perfil;
        }

        public static void AplicarRestricciones(
            PerfilReglasProduccion perfil,
            DatosHistoriaProyecto historia,
            DatosCalidadGraficaProyecto graficos)
        {
            if (perfil == null) return;

            if (historia != null)
            {
                historia.cantidadProtagonistas = Mathf.Clamp(historia.cantidadProtagonistas, 1, 5);
                historia.cantidadVillanos = Mathf.Clamp(historia.cantidadVillanos, 0, 3);
                historia.cantidadAliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                historia.cantidadFinalesAlternos = Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4);
                historia.cantidadMisionesSecundarias = Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30);
                if (historia.personajes > perfil.maxPersonajes) historia.personajes = perfil.maxPersonajes;
                if (historia.duracion > perfil.maxDuracion) historia.duracion = perfil.maxDuracion;
                if (historia.cinematicas > perfil.maxCinematicas) historia.cinematicas = perfil.maxCinematicas;
            }

            if (graficos != null)
            {
                if (graficos.texturas > perfil.maxTexturas) graficos.texturas = perfil.maxTexturas;
                if (graficos.iluminacion > perfil.maxIluminacion) graficos.iluminacion = perfil.maxIluminacion;
                if (graficos.sombras > perfil.maxSombras) graficos.sombras = perfil.maxSombras;
                if (graficos.efectosVisuales < NivelCalidadGrafica.Basico) graficos.efectosVisuales = NivelCalidadGrafica.Basico;
                if (graficos.efectosVisuales > perfil.maxEfectosVisuales) graficos.efectosVisuales = perfil.maxEfectosVisuales;
                if (graficos.fisica > perfil.maxFisica) graficos.fisica = perfil.maxFisica;
                if (graficos.destruccion > perfil.maxDestruccion) graficos.destruccion = perfil.maxDestruccion;
                if (graficos.animaciones > perfil.maxAnimaciones) graficos.animaciones = perfil.maxAnimaciones;
                if (graficos.expresionesFaciales > perfil.maxExpresionesFaciales) graficos.expresionesFaciales = perfil.maxExpresionesFaciales;
                if (graficos.agua > perfil.maxAgua) graficos.agua = perfil.maxAgua;
                if (graficos.reflejos > perfil.maxReflejos) graficos.reflejos = perfil.maxReflejos;
                if (graficos.clima > perfil.maxClima) graficos.clima = perfil.maxClima;
            }
        }

        public static float CalcularCostoHistoriaUSD(DatosHistoriaProyecto historia)
        {
            if (historia == null) return 0f;

            float total = 0f;

            total += historia.personajes switch
            {
                NivelPersonajes.Basicos => 180_000f,
                NivelPersonajes.Desarrollados => 950_000f,
                NivelPersonajes.Complejos => 3_600_000f,
                NivelPersonajes.ElencoAAA => 12_500_000f,
                _ => 0f
            };

            // Costo extra por protagonistas adicionales y villanos
            total += Mathf.Max(0, historia.cantidadProtagonistas - 1) * 270_000f;
            total += Mathf.Max(0, historia.cantidadVillanos) * 225_000f;

            // Sistema de diálogos
            total += historia.sistemaDialogos switch
            {
                SistemaDialogos.OpcionesSimples => 330_000f,
                SistemaDialogos.ArbolConsecuencias => 1_800_000f,
                _ => 0f
            };

            // Compañeros / NPCs (si está desactivado, solo protagonista = $0 extra)
            if (historia.activarCompanerosNPC)
            {
                int aliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                float costoPorAliado = historia.tipoCompanerosNPC switch
                {
                    TipoCompanerosNPC.CompanerosConDialogo => 420_000f,
                    TipoCompanerosNPC.EscuadronHistoriasPropias => 780_000f,
                    TipoCompanerosNPC.SistemaAfinidadRelaciones => 1_300_000f,
                    _ => 210_000f
                };
                total += aliados * costoPorAliado;
            }

            total += historia.duracion switch
            {
                DuracionCampana.Corta_2a5h => 270_000f,
                DuracionCampana.Media_6a15h => 1_450_000f,
                DuracionCampana.Larga_16a40h => 5_700_000f,
                DuracionCampana.Epica_MasDe40h => 16_000_000f,
                _ => 0f
            };

            total += historia.cinematicas switch
            {
                NivelCinematicas.DialogosTexto => 75_000f,
                NivelCinematicas.Ilustradas2D => 525_000f,
                NivelCinematicas.EnTiempoReal => 4_200_000f,
                NivelCinematicas.PreRenderizadasAAA => 14_000_000f,
                _ => 0f
            };

            // Costo extra por múltiples finales y misiones secundarias
            if (historia.activarMultiplesFinales)
            {
                total += Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4) * 375_000f;
            }

            total += Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30) * 90_000f;

            return total;
        }

        /// <summary>
        /// Tabla estricta de rebalanceo por tramos (preservando jerarquía para toda opción con costo > 0):
        /// 1–2 -> 1 | 3–4 -> 2 | 5–6 -> 3 | 7–9 -> 4 | 10–12 -> 5 | >=13 -> Max(6, Round(n / 3f)).
        /// </summary>
        public static int RebalancearSemanasPorTramo(int semanasActuales)
        {
            if (semanasActuales <= 0) return 0;
            if (semanasActuales <= 2) return 1;
            if (semanasActuales <= 4) return 2;
            if (semanasActuales <= 6) return 3;
            if (semanasActuales <= 9) return 4;
            if (semanasActuales <= 12) return 5;
            return Mathf.Max(6, Mathf.RoundToInt(semanasActuales / 3f));
        }

        public static int CalcularSemanasHistoria(DatosHistoriaProyecto historia)
        {
            if (historia == null) return 0;

            int semanas = 0;
            // Personajes (antes 2/4/6/8 -> ahora 1/2/3/4)
            semanas += historia.personajes switch
            {
                NivelPersonajes.Basicos => 1,
                NivelPersonajes.Desarrollados => 2,
                NivelPersonajes.Complejos => 3,
                NivelPersonajes.ElencoAAA => 4,
                _ => 0
            };
            // Protagonistas extra (antes 1..4 -> ahora 1/1/2/2) y Villanos (antes 1..3 -> ahora 1/1/2)
            semanas += RebalancearSemanasPorTramo(Mathf.Max(0, historia.cantidadProtagonistas - 1));
            semanas += RebalancearSemanasPorTramo(Mathf.Max(0, historia.cantidadVillanos));
            // Diálogos (antes 2 / 5 -> ahora 1 / 3)
            semanas += historia.sistemaDialogos switch
            {
                SistemaDialogos.OpcionesSimples => 1,
                SistemaDialogos.ArbolConsecuencias => 3,
                _ => 0
            };
            // Compañeros NPC (antes 1..12 -> tabla por tramos 1..5)
            if (historia.activarCompanerosNPC)
            {
                int aliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                int semanasAliadosPrevias = historia.tipoCompanerosNPC switch
                {
                    TipoCompanerosNPC.CompanerosConDialogo => aliados + 1,
                    TipoCompanerosNPC.EscuadronHistoriasPropias => aliados * 2,
                    TipoCompanerosNPC.SistemaAfinidadRelaciones => aliados * 3,
                    _ => aliados
                };
                semanas += RebalancearSemanasPorTramo(semanasAliadosPrevias);
            }
            // Duración de campaña (antes 4/8/12/16 -> ahora 2/4/5/6)
            semanas += historia.duracion switch
            {
                DuracionCampana.Corta_2a5h => 2,
                DuracionCampana.Media_6a15h => 4,
                DuracionCampana.Larga_16a40h => 5,
                DuracionCampana.Epica_MasDe40h => 6,
                _ => 0
            };
            // Cinemáticas (antes 3/6/9/12 -> ahora 2/3/4/5)
            semanas += historia.cinematicas switch
            {
                NivelCinematicas.DialogosTexto => 2,
                NivelCinematicas.Ilustradas2D => 3,
                NivelCinematicas.EnTiempoReal => 4,
                NivelCinematicas.PreRenderizadasAAA => 5,
                _ => 0
            };
            // Múltiples finales (antes 2/4/6/8 -> ahora 1/2/3/4)
            if (historia.activarMultiplesFinales)
            {
                semanas += RebalancearSemanasPorTramo(Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4) * 2);
            }
            // Misiones secundarias (antes 1..15 -> tabla por tramos 1..6)
            int misionesSecundarias = Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30);
            if (misionesSecundarias > 0)
            {
                semanas += RebalancearSemanasPorTramo(Mathf.CeilToInt(misionesSecundarias * 0.5f));
            }

            return semanas;
        }

        public static float CalcularCostoGraficosUSD(DatosCalidadGraficaProyecto graficos, int anoActual = -1)
        {
            if (graficos == null) return 0f;
            bool filtrarDesbloqueo = anoActual >= 2000;

            float total = 0f;
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("texturas", (int)graficos.texturas, anoActual))
                total += CostoNivelGrafico(graficos.texturas, 1.2f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("iluminacion", (int)graficos.iluminacion, anoActual))
                total += CostoNivelGrafico(graficos.iluminacion, 1.0f);
            if (graficos.activarSombras && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("sombras", (int)graficos.sombras, anoActual)))
                total += CostoNivelGrafico(graficos.sombras, 0.9f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("efectosVisuales", (int)graficos.efectosVisuales, anoActual))
                total += CostoNivelGrafico(graficos.efectosVisuales, 1.15f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("fisica", (int)graficos.fisica, anoActual))
                total += CostoNivelGrafico(graficos.fisica, 1.3f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("destruccion", (int)graficos.destruccion, anoActual))
                total += CostoNivelGrafico(graficos.destruccion, 1.5f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("animaciones", (int)graficos.animaciones, anoActual))
            {
                total += graficos.animaciones switch
                {
                    NivelAnimaciones.HechasAMano => 1_300_000f,
                    NivelAnimaciones.CapturaMovimiento => 6_300_000f,
                    _ => 180_000f
                };
            }
            if (graficos.activarExpresionesFaciales && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("expresionesFaciales", (int)graficos.expresionesFaciales, anoActual)))
            {
                total += graficos.expresionesFaciales switch
                {
                    NivelExpresionesFaciales.DetalladasAMano => 1_750_000f,
                    NivelExpresionesFaciales.CapturaFacial3D => 7_200_000f,
                    _ => 270_000f
                };
            }
            if (graficos.activarAgua && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("agua", (int)graficos.agua, anoActual)))
                total += CostoNivelGrafico(graficos.agua, 1.1f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("reflejos", (int)graficos.reflejos, anoActual))
                total += CostoNivelGrafico(graficos.reflejos, 1.4f);
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("clima", (int)graficos.clima, anoActual))
                total += CostoNivelGrafico(graficos.clima, 0.8f);
            return Mathf.Round(total);
        }

        public static int CalcularSemanasGraficos(DatosCalidadGraficaProyecto graficos, int anoActual = -1)
        {
            if (graficos == null) return 0;
            bool filtrarDesbloqueo = anoActual >= 2000;

            int sumaNiveles =
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("texturas", (int)graficos.texturas, anoActual)) ? (int)graficos.texturas : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("iluminacion", (int)graficos.iluminacion, anoActual)) ? (int)graficos.iluminacion : 0) +
                ((graficos.activarSombras && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("sombras", (int)graficos.sombras, anoActual))) ? (int)graficos.sombras : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("efectosVisuales", (int)graficos.efectosVisuales, anoActual)) ? (int)graficos.efectosVisuales : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("fisica", (int)graficos.fisica, anoActual)) ? (int)graficos.fisica : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("destruccion", (int)graficos.destruccion, anoActual)) ? (int)graficos.destruccion : 0) +
                ((graficos.activarAgua && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("agua", (int)graficos.agua, anoActual))) ? (int)graficos.agua : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("reflejos", (int)graficos.reflejos, anoActual)) ? (int)graficos.reflejos : 0) +
                ((!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("clima", (int)graficos.clima, anoActual)) ? (int)graficos.clima : 0);

            int semanasBase = RebalancearSemanasPorTramo(Mathf.RoundToInt(sumaNiveles * 1.4f));

            int semanasAnimaciones = 0;
            if (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("animaciones", (int)graficos.animaciones, anoActual))
            {
                // Antes 2 / 5 / 9 -> ahora 1 / 3 / 4
                semanasAnimaciones = graficos.animaciones switch
                {
                    NivelAnimaciones.HechasAMano => 3,
                    NivelAnimaciones.CapturaMovimiento => 4,
                    _ => 1
                };
            }

            int semanasFaciales = 0;
            if (graficos.activarExpresionesFaciales && (!filtrarDesbloqueo || EstaOpcionGraficaDisponibleParaProducir("expresionesFaciales", (int)graficos.expresionesFaciales, anoActual)))
            {
                // Antes 2 / 5 / 9 -> ahora 1 / 3 / 4
                semanasFaciales = graficos.expresionesFaciales switch
                {
                    NivelExpresionesFaciales.DetalladasAMano => 3,
                    NivelExpresionesFaciales.CapturaFacial3D => 4,
                    _ => 1
                };
            }

            return semanasBase + semanasAnimaciones + semanasFaciales;
        }

        private static float CostoNivelGrafico(NivelCalidadGrafica nivel, float multiplicador)
        {
            float baseUSD = nivel switch
            {
                NivelCalidadGrafica.Basico => 150_000f,
                NivelCalidadGrafica.Medio => 825_000f,
                NivelCalidadGrafica.Alto => 3_300_000f,
                NivelCalidadGrafica.Ultra => 9_000_000f,
                _ => 0f
            };

            return baseUSD * multiplicador;
        }
    }
}