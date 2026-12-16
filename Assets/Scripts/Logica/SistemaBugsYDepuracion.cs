using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public struct ResumenCargaBugsProyecto
    {
        public int bugsBaseMecanicas;
        public int bugsBaseProyecto;
        public float multiplicadorFactores;
        public int bugsTotalesEstimados;
        public float capacidadDepuracionDiariaCEO;
        public float capacidadDepuracionDiariaTesters;
        public int cantidadTesters;
    }

    /// <summary>
    /// Estado serializable y reutilizable de generación y depuración de Bugs.
    /// Sirve tanto para el desarrollo de videojuegos (0%–100%) como para futuros contratos de software/encargos.
    /// </summary>
    [Serializable]
    public class EstadoDepuracionBugs
    {
        public int bugsTotalesProgramados = 0;
        public int bugsYaGenerados = 0;
        public int bugsCorregidosPorCEO = 0;
        public int bugsCorregidosPorTesters = 0;
        public float acumuladorDepuracionCEO = 0f;
        public float acumuladorDepuracionTesters = 0f;

        public int BugsPendientesDeGenerar => Mathf.Max(0, bugsTotalesProgramados - bugsYaGenerados);
        public int TotalBugsCorregidos => bugsCorregidosPorCEO + bugsCorregidosPorTesters;

        public void Reiniciar(int totalBugsProgramados)
        {
            bugsTotalesProgramados = Mathf.Max(0, totalBugsProgramados);
            bugsYaGenerados = 0;
            bugsCorregidosPorCEO = 0;
            bugsCorregidosPorTesters = 0;
            acumuladorDepuracionCEO = 0f;
            acumuladorDepuracionTesters = 0f;
        }

        public EstadoDepuracionBugs Clonar()
        {
            return new EstadoDepuracionBugs
            {
                bugsTotalesProgramados = bugsTotalesProgramados,
                bugsYaGenerados = bugsYaGenerados,
                bugsCorregidosPorCEO = bugsCorregidosPorCEO,
                bugsCorregidosPorTesters = bugsCorregidosPorTesters,
                acumuladorDepuracionCEO = acumuladorDepuracionCEO,
                acumuladorDepuracionTesters = acumuladorDepuracionTesters
            };
        }

        /// <summary>
        /// Avanza un día de generación de bugs y depuración en 2 actos limpios (sin oscilaciones):
        /// - Acto 1 (5% a 70% — Fases 1 y 2): los bugs van apareciendo y acumulándose progresivamente
        ///   conforme se construyen las mecánicas y sistemas (el CEO está programando/diseñando y no depura aún;
        ///   los Testers QA solo mitigan de forma ligera en Fase 2).
        /// - Acto 2 (70% a 100% — Fase 3: Pulido y QA): cierre de código (0 bugs nuevos);
        ///   CEO + Testers QA depuran de forma continua y visible hasta el lanzamiento.
        /// </summary>
        public void AvanzarUnDia(
            float progreso01,
            ref int bugsActivosActuales,
            float capacidadDiariaCEO,
            float capacidadDiariaTesters,
            out int bugsNuevosHoy,
            out int bugsCorregidosHoy)
        {
            bugsNuevosHoy = 0;
            bugsCorregidosHoy = 0;

            // 1. Acto 1: Generar bugs de forma progresiva entre el 5% y el 70% del desarrollo
            if (bugsTotalesProgramados > 0 && bugsYaGenerados < bugsTotalesProgramados && progreso01 >= 0.05f)
            {
                float avanceVentana = Mathf.Clamp01((progreso01 - 0.05f) / 0.65f);
                // Curva ligeramente acelerada hacia Producción (Fase 2 acumula el grueso de errores)
                float curva = Mathf.Pow(avanceVentana, 1.15f);
                int metaGeneradosHoy = avanceVentana >= 0.999f
                    ? bugsTotalesProgramados
                    : Mathf.RoundToInt(bugsTotalesProgramados * curva);

                if (metaGeneradosHoy > bugsYaGenerados)
                {
                    bugsNuevosHoy = metaGeneradosHoy - bugsYaGenerados;
                    bugsYaGenerados += bugsNuevosHoy;
                    bugsActivosActuales += bugsNuevosHoy;
                }
            }

            // 2. Depuración activa del CEO y los Testers QA (intensiva en Fase 3: Pulido y QA >= 70%)
            if (bugsActivosActuales > 0)
            {
                if (capacidadDiariaCEO > 0f)
                {
                    acumuladorDepuracionCEO += capacidadDiariaCEO;
                    while (acumuladorDepuracionCEO >= 1f && bugsActivosActuales > 0)
                    {
                        acumuladorDepuracionCEO -= 1f;
                        bugsActivosActuales--;
                        bugsCorregidosPorCEO++;
                        bugsCorregidosHoy++;
                    }
                }

                if (capacidadDiariaTesters > 0f && bugsActivosActuales > 0)
                {
                    acumuladorDepuracionTesters += capacidadDiariaTesters;
                    while (acumuladorDepuracionTesters >= 1f && bugsActivosActuales > 0)
                    {
                        acumuladorDepuracionTesters -= 1f;
                        bugsActivosActuales--;
                        bugsCorregidosPorTesters++;
                        bugsCorregidosHoy++;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Motor POO modular de Bugs por Mecánica y Depuración Activa (CEO + Testers QA).
    /// Diseñado de forma desacoplada para reutilizarse tanto en videojuegos como en futuros contratos de software.
    /// </summary>
    public static class SistemaBugsYDepuracion
    {
        public const int BugsBaseMinimosJuego = 5;

        // En Fases 1 y 2 el CEO construye el juego (no depura); en Fase 3 (70%-100%) se dedica a pulir y cazar bugs.
        // Con solo CEO un Indie ligero queda en ~3-6 bugs; un Indie cargado, AA o AAA exige Testers QA o CEO Tester.
        public const float CapDepuracionDiariaCEO_Fase1 = 0.00f;
        public const float CapDepuracionDiariaCEO_Fase2 = 0.00f;
        public const float CapDepuracionDiariaCEO_Fase3 = 0.145f;

        /// <summary>
        /// Calcula la carga total de bugs que generará un proyecto a partir de su escala,
        /// dimensión, plataformas, mecánicas activas, sobrecarga (Zona Amarilla/Roja),
        /// exigencia gráfica vs hardware, optimización del motor y nivel de QA.
        /// </summary>
        public static ResumenCargaBugsProyecto CalcularCargaBugsProyecto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int anoActual,
            ConsolasJuego consolasJuego,
            Empleados empleadosManager)
        {
            var res = new ResumenCargaBugsProyecto
            {
                bugsBaseProyecto = BugsBaseMinimosJuego,
                multiplicadorFactores = 1f,
                capacidadDepuracionDiariaCEO = CapDepuracionDiariaCEO_Fase3,
                capacidadDepuracionDiariaTesters = empleadosManager != null
                    ? empleadosManager.CalcularCapacidadDepuracionDiariaTesters(1f)
                    : 0f,
                cantidadTesters = empleadosManager != null
                    ? empleadosManager.ContarEmpleadosPorRol(RolEmpleado.TesterQA)
                    : 0
            };

            if (proyecto == null)
            {
                res.bugsTotalesEstimados = BugsBaseMinimosJuego;
                return res;
            }

            // Los ports tienen una carga proporcional a la cantidad de consolas destino
            if (proyecto.esPortConsola)
            {
                int cantPlats = proyecto.lanzamiento != null ? proyecto.lanzamiento.ContarPlataformasTotalesActivas(true) : 1;
                res.bugsBaseProyecto = 4;
                res.bugsBaseMecanicas = Mathf.Clamp(cantPlats * 3, 3, 14);
                res.bugsTotalesEstimados = res.bugsBaseProyecto + res.bugsBaseMecanicas;
                return res;
            }

            // Base realista según escala del proyecto + dimensión + multiplataforma
            int baseEscala = proyecto.escalaProduccion switch
            {
                EscalaProduccion.TripleA => 28,
                EscalaProduccion.DobleA  => 14,
                _                        => 5
            };
            int extraDimension = proyecto.dimension == TipoDimension.Dimension3D ? 3 : (proyecto.dimension == TipoDimension.Dimension2_5D ? 1 : 0);
            int cantPlataformas = proyecto.lanzamiento != null ? proyecto.lanzamiento.ContarPlataformasTotalesActivas(true) : 1;
            int extraMultiplat = Mathf.Max(0, cantPlataformas - 1) * 2;
            res.bugsBaseProyecto = baseEscala + extraDimension + extraMultiplat;

            int bugsMec = MecanicasSistemasJuegos.CalcularBugsBaseMecanicas(proyecto.mecanicasSistemas);
            res.bugsBaseMecanicas = bugsMec;

            float mult = 1f;

            // 1. Sobrecarga de mecánicas (Zona Amarilla +25% / Zona Roja +60%)
            var sobrecarga = SistemaResenasJuego.EvaluarSobrecargaMecanicas(
                proyecto.mecanicasSistemas,
                proyecto.idGenero,
                proyecto.idTematica,
                proyecto.escalaProduccion);
            mult *= sobrecarga.multiplicadorBugsDesarrollo;

            // 2. Exigencia gráfica vs hardware elegido (Amarillo / Rojo)
            var resHw = PotenciaGraficaHardware.EvaluarProyectoCompleto(proyecto, anoActual, consolasJuego);
            mult *= resHw.multiplicadorBugsDesarrollo;

            // 3. Madurez y optimización del Motor Gráfico (v1.0: +35% bugs; Nv.5: -45% bugs)
            if (!string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                mult *= MotoresGraficos.ObtenerMultiplicadorBugs(proyecto.nivelOptimizacionMotor);
            }

            // 4. Mitigación por Nivel de Testing QA contratado en Pestaña 6 (reduce hasta -45% la generación base)
            float redQA = Mathf.Clamp01(proyecto.resumenCalidadTecnica.reduccionBugsPorcentaje / 100f);
            mult *= (1f - (redQA * 0.45f));

            // 5. Especialidad CEO Tester QA: reduce un 20% los bugs que nacen en cada proyecto
            if (SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual() == EspecialidadCEO.Tester)
            {
                mult *= 0.80f;
            }

            // 6. Modo Crunch activo: acelera las barras pero inyecta +40% más bugs por agotamiento
            if (empleadosManager != null && empleadosManager.ModoCrunchActivo)
            {
                mult *= 1.40f;
            }

            res.multiplicadorFactores = Mathf.Clamp(mult, 0.30f, 2.40f);
            int bruto = res.bugsBaseProyecto + bugsMec;
            res.bugsTotalesEstimados = Mathf.Max(3, Mathf.RoundToInt(bruto * res.multiplicadorFactores));
            return res;
        }

        /// <summary>
        /// Devuelve la capacidad diaria de depuración del CEO según la fase actual de desarrollo
        /// (o velocidad estándar 0.11 bugs/día para contratos externos).
        /// Con EspecialidadCEO.Tester el CEO elimina 2.4x más bugs que el estándar.
        /// </summary>
        public static float ObtenerCapacidadDepuracionDiariaCEO(
            FaseDesarrolloJuego fase,
            bool esContratoExterno = false,
            EspecialidadCEO especialidadCEO = EspecialidadCEO.Ninguna)
        {
            float baseCap;
            if (esContratoExterno)
            {
                baseCap = 0.11f;
            }
            else
            {
                baseCap = fase switch
                {
                    FaseDesarrolloJuego.Fase1PreProduccion => CapDepuracionDiariaCEO_Fase1,
                    FaseDesarrolloJuego.Fase2Produccion    => CapDepuracionDiariaCEO_Fase2,
                    FaseDesarrolloJuego.Fase3PulidoYQA     => CapDepuracionDiariaCEO_Fase3,
                    _                                      => 0f
                };
            }

            EspecialidadCEO esp = especialidadCEO != EspecialidadCEO.Ninguna
                ? especialidadCEO
                : SistemaBarrasDesarrollo.ObtenerEspecialidadCEOActual();

            // CEO con habilidad Tester QA elimina ~2.4x más bugs (2-3 bugs por cada 1 de un Tester normal)
            if (esp == EspecialidadCEO.Tester)
            {
                baseCap *= 2.40f;
            }
            return baseCap;
        }

        /// <summary>
        /// Multiplicador de enfoque de los Testers QA según la fase del proyecto.
        /// En Fase 1 aún no hay build jugable (0x); en Fase 2 mitigan suavemente (0.28x);
        /// en Fase 3: Pulido y QA trabajan a máxima capacidad (1.65x).
        /// </summary>
        public static float ObtenerMultiplicadorFaseTesters(FaseDesarrolloJuego fase, bool esContratoExterno = false)
        {
            if (esContratoExterno) return 1.15f;
            return fase switch
            {
                FaseDesarrolloJuego.Fase1PreProduccion => 0.00f,
                FaseDesarrolloJuego.Fase2Produccion    => 0.28f,
                FaseDesarrolloJuego.Fase3PulidoYQA     => 1.65f,
                _                                      => 0f
            };
        }
    }
}
