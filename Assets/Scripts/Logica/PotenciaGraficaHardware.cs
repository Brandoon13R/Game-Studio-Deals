using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Estado de compatibilidad gráfica de un proyecto frente al hardware objetivo (consola, PC o móvil).
    /// </summary>
    public enum SemaforoHardware
    {
        Verde = 0,
        Amarillo = 1,
        Rojo = 2
    }

    /// <summary>
    /// Desglose de la exigencia gráfica calculada para un proyecto en configuración o desarrollo.
    /// </summary>
    [Serializable]
    public struct ResumenExigenciaGraficaProyecto
    {
        public int exigenciaTotal;
        public int exigenciaGraficosBase;
        public int exigenciaTecnicaExtra;
        public float multiplicadorEstiloVisual;
        public float reduccionOptimizacionPorcentaje;
        public string etiquetaEstiloFactor;
        public string etiquetaCategoriaCarga;
    }

    /// <summary>
    /// Resultado de comparar la exigencia gráfica del proyecto contra una plataforma específica.
    /// </summary>
    [Serializable]
    public struct EvaluacionHardwarePlataforma
    {
        public string idPlataforma;
        public string nombrePlataforma;
        public bool esPC;
        public bool esMovil;
        public int potenciaHardware;
        public int exigenciaJuego;
        public float ratioCarga;
        public SemaforoHardware semaforo;
        public float multiplicadorVentasHardware;
        public float penalizacionTechForge;
        public float penalizacionPlayerVoice;
        public float multiplicadorBugsDesarrollo;
        public string etiquetaSemaforo;
        public string etiquetaCorta;
        public string descripcionEstado;
    }

    /// <summary>
    /// Resumen consolidado de rendimiento gráfico sobre todas las plataformas elegidas en un proyecto.
    /// </summary>
    [Serializable]
    public class ResumenHardwareProyectoCompleto
    {
        public ResumenExigenciaGraficaProyecto exigencia;
        public List<EvaluacionHardwarePlataforma> evaluaciones = new List<EvaluacionHardwarePlataforma>();
        public int cantidadVerdes;
        public int cantidadAmarillos;
        public int cantidadRojos;
        public SemaforoHardware peorSemaforo = SemaforoHardware.Verde;
        public float multiplicadorVentasPromedioHardware = 1.0f;
        public float penalizacionNotaTechForge;
        public float penalizacionNotaPlayerVoice;
        public float multiplicadorBugsDesarrollo = 1.0f;
        public string resumenAvisoResenas = "";
    }

    /// <summary>
    /// Sistema POO modular encargado de:
    /// 1. Definir nombres tecnológicos generacionales para las barras gráficas (en lugar de Bajo/Medio/Alto).
    /// 2. Calcular la Exigencia Gráfica (0–100) del proyecto aplicando multiplicador por Dimensión/Estilo Visual (2D vs 3D)
    ///    y mitigación por Optimización/Reescalado.
    /// 3. Determinar la Potencia Gráfica de cada consola (2000–2027), PC por época y móviles.
    /// 4. Evaluar el semáforo visual (Verde / Amarillo / Rojo) y sus efectos en bugs, reseñas y ventas.
    /// </summary>
    public static class PotenciaGraficaHardware
    {
        public static readonly Color ColorVerde = new Color(0.18f, 0.78f, 0.45f, 1f);
        public static readonly Color ColorAmarillo = new Color(0.95f, 0.73f, 0.14f, 1f);
        public static readonly Color ColorRojo = new Color(0.90f, 0.28f, 0.26f, 1f);

        private static readonly Dictionary<string, int> PotenciaConsolasConocidas =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                // 1. Sonymax (PlayStation)
                { "playmax_1", 20 },
                { "playmax_2", 36 },
                { "playmax_3", 58 },
                { "playmax_4", 74 },
                { "playmax_5", 92 },

                // 2. Microbox (Xbox)
                { "microbox_clasica", 42 },
                { "microbox_360", 56 },
                { "microbox_one", 70 },
                { "microbox_series", 94 },

                // 3. Ninvento (Nintendo)
                { "ninvento_64", 22 },
                { "ninvento_cube", 40 },
                { "ninvento_vii", 38 },
                { "ninvento_vii_u", 52 },
                { "ninvento_switch", 54 },
                { "ninvento_switch_2", 78 },

                // 4. Segaia (Dreamcast)
                { "segaia_dream", 28 }
            };

        public static Color ObtenerColorSemaforo(SemaforoHardware semaforo) => semaforo switch
        {
            SemaforoHardware.Amarillo => ColorAmarillo,
            SemaforoHardware.Rojo => ColorRojo,
            _ => ColorVerde
        };

        public static string ObtenerTextoSemaforo(SemaforoHardware semaforo) => semaforo switch
        {
            SemaforoHardware.Amarillo => "AL LÍMITE",
            SemaforoHardware.Rojo => "MUY PESADO",
            _ => "ÓPTIMO"
        };

        // =====================================================================
        // 1. ETIQUETAS TECNOLÓGICAS GENERACIONALES PARA BARRAS GRÁFICAS
        // =====================================================================

        public static string ObtenerEtiquetaTecnologicaGrafica(string claveOpcion, int nivel)
        {
            switch (claveOpcion)
            {
                case "texturas":
                    return nivel switch
                    {
                        0 => "Sin Texturas",
                        1 => "Baja Res (256px)",
                        2 => "HD (1024px)",
                        3 => "PBR 2K",
                        4 => "Fotogrametría 4K",
                        _ => "Baja Res (256px)"
                    };

                case "iluminacion":
                    return nivel switch
                    {
                        0 => "Sin Iluminación",
                        1 => "Estática (Lightmaps)",
                        2 => "Dinámica + HDR",
                        3 => "Iluminación Global",
                        4 => "Trazado Rayos (RTGI)",
                        _ => "Estática"
                    };

                case "sombras":
                    return nivel switch
                    {
                        0 => "Desactivadas",
                        1 => "Sombras Planas",
                        2 => "Shadow Maps",
                        3 => "Suaves (PCSS)",
                        4 => "Ray-Traced AAA",
                        _ => "Sombras Planas"
                    };

                case "efectosVisuales":
                    return nivel switch
                    {
                        0 => "Desactivados",
                        1 => "Sprites 2D",
                        2 => "Partículas GPU",
                        3 => "Volumétricos / Humo",
                        4 => "Simulación Cinemática",
                        _ => "Sprites 2D"
                    };

                case "fisica":
                    return nivel switch
                    {
                        0 => "Desactivada",
                        1 => "Colisiones Simples",
                        2 => "Física Ragdoll",
                        3 => "Cuerpos Rígidos",
                        4 => "Simulación Realista",
                        _ => "Colisiones Simples"
                    };

                case "destruccion":
                    return nivel switch
                    {
                        0 => "Sin Destrucción",
                        1 => "Objetos Prefab",
                        2 => "Coberturas Parciales",
                        3 => "Estructuras Dinámicas",
                        4 => "Destrucción Total",
                        _ => "Sin Destrucción"
                    };

                case "agua":
                    return nivel switch
                    {
                        0 => "Sin Agua",
                        1 => "Superficie Plana",
                        2 => "Shaders + Oleaje",
                        3 => "Oleaje Dinámico",
                        4 => "Fluidos Interactivos",
                        _ => "Superficie Plana"
                    };

                case "reflejos":
                    return nivel switch
                    {
                        0 => "Sin Reflejos",
                        1 => "Cubemaps Estáticos",
                        2 => "Screen-Space (SSR)",
                        3 => "Reflejos Híbridos",
                        4 => "Ray Tracing Total",
                        _ => "Sin Reflejos"
                    };

                case "clima":
                    return nivel switch
                    {
                        0 => "Estático",
                        1 => "Lluvia / Niebla Fija",
                        2 => "Ciclo Día-Noche",
                        3 => "Clima Dinámico",
                        4 => "Tormentas Volumétricas",
                        _ => "Estático"
                    };

                case "animaciones":
                    return nivel switch
                    {
                        0 => "Ciclos Básicos",
                        1 => "Hechas a Mano",
                        2 => "Motion Capture (MoCap)",
                        _ => "Ciclos Básicos"
                    };

                case "expresionesFaciales":
                    return nivel switch
                    {
                        0 => "Básicas",
                        1 => "Animación Manual",
                        2 => "Captura Facial 3D",
                        _ => "Básicas"
                    };

                default:
                    return $"Nivel {nivel}";
            }
        }

        // =====================================================================
        // 2. POTENCIA GRÁFICA DE HARDWARE (CONSOLAS, PC Y MÓVILES)
        // =====================================================================

        /// <summary>
        /// Devuelve la potencia gráfica (15–100) de una consola según su hardware histórico o generación/perfil.
        /// </summary>
        public static int ObtenerPotenciaConsola(DatosConsola consola)
        {
            if (consola == null) return 35;
            if (consola.potenciaGrafica > 0) return Mathf.Clamp(consola.potenciaGrafica, 15, 100);

            if (!string.IsNullOrWhiteSpace(consola.idConsola) &&
                PotenciaConsolasConocidas.TryGetValue(consola.idConsola.Trim(), out int potenciaExacta))
            {
                return potenciaExacta;
            }

            // Cálculo generacional automático para las 32 consolas de empresas aleatorias
            int ano = consola.anoLanzamiento > 0
                ? consola.anoLanzamiento
                : (consola.fechaLanzamiento.EsValida ? consola.fechaLanzamiento.ano : 2000);

            int baseGen;
            if (ano <= 1998) baseGen = 21;
            else if (ano <= 2000) baseGen = 32;
            else if (ano <= 2004) baseGen = 40;
            else if (ano <= 2008) baseGen = 54;
            else if (ano <= 2012) baseGen = 62;
            else if (ano <= 2015) baseGen = 72;
            else if (ano <= 2019) baseGen = 82;
            else if (ano <= 2023) baseGen = 91;
            else baseGen = 96;

            string perfil = ((consola.equivalenteReal ?? "") + " " + (consola.nombreConsola ?? "")).ToLowerInvariant();
            if (perfil.Contains("portátil") || perfil.Contains("portatil") || perfil.Contains("pocket") ||
                perfil.Contains("microconsola") || perfil.Contains("mini") || perfil.Contains("híbrida") ||
                perfil.Contains("hibrida") || perfil.Contains("deck") || perfil.Contains("familiar") || perfil.Contains("movimiento"))
            {
                baseGen -= 12;
            }
            else if (perfil.Contains("gama alta") || perfil.Contains("lujo") || perfil.Contains("gigante tech") ||
                     perfil.Contains("potencia") || perfil.Contains("sovereign") || perfil.Contains("zenith"))
            {
                baseGen += 6;
            }

            return Mathf.Clamp(baseGen, 16, 98);
        }

        /// <summary>
        /// Potencia gráfica del PC promedio del mercado para el año actual (2000–2027+).
        /// </summary>
        public static int ObtenerPotenciaPCEnAno(int anoActual)
        {
            int ano = Mathf.Clamp(anoActual, 2000, 2030);
            // Crecimiento continuo realista: 2000=28 -> 2005=43 -> 2010=58 -> 2015=73 -> 2020=88 -> 2026=98
            float t = (ano - 2000) / 26f;
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(28f, 98f, t)), 26, 100);
        }

        /// <summary>
        /// Potencia gráfica de smartphones/tablets (iOS / Android) desde 2008.
        /// </summary>
        public static int ObtenerPotenciaMovilEnAno(int anoActual)
        {
            int ano = Mathf.Clamp(anoActual, 2008, 2030);
            float t = (ano - 2008) / 18f;
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(24f, 76f, t)), 22, 82);
        }

        // =====================================================================
        // 3. CÁLCULO DE EXIGENCIA GRÁFICA DEL PROYECTO (0–100)
        // =====================================================================

        /// <summary>
        /// Devuelve el multiplicador de exigencia gráfica según la Dimensión (2D / 2.5D / 3D) y el Estilo Visual.
        /// Los juegos 2D / Pixel Art / Estilizados son mucho más ligeros que los 3D Fotorrealistas.
        /// </summary>
        public static float ObtenerMultiplicadorEstiloVisual(
            TipoDimension dimension,
            string idEstiloVisual,
            string nombreEstiloVisual,
            out string etiquetaFactor)
        {
            string id = (idEstiloVisual ?? string.Empty).Trim().ToLowerInvariant();
            string nom = !string.IsNullOrWhiteSpace(nombreEstiloVisual) ? nombreEstiloVisual : dimension.ToString();

            float mult;
            if (dimension == TipoDimension.Dimension2D)
            {
                if (id.Contains("pixel")) mult = 0.42f;
                else if (id.Contains("vector") || id.Contains("minimal")) mult = 0.46f;
                else mult = 0.52f; // Arte ilustrado / dibujado a mano
            }
            else if (dimension == TipoDimension.Dimension2_5D)
            {
                if (id.Contains("hd_2d") || id.Contains("hd2d")) mult = 0.72f;
                else if (id.Contains("isometr")) mult = 0.78f;
                else mult = 0.75f;
            }
            else
            {
                // 3D
                if (id.Contains("low_poly") || id.Contains("lowpoly") || id.Contains("retro")) mult = 0.76f;
                else if (id.Contains("cel") || id.Contains("anime") || id.Contains("cartoon") || id.Contains("estiliz")) mult = 0.88f;
                else if (id.Contains("fotorreal") || id.Contains("hiperreal")) mult = 1.18f;
                else if (id.Contains("realista")) mult = 1.08f;
                else mult = 1.00f;
            }

            etiquetaFactor = $"{nom} (x{mult:0.00})";
            return mult;
        }

        public static ResumenExigenciaGraficaProyecto CalcularExigenciaProyecto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int anoActual = -1)
        {
            if (proyecto == null)
            {
                return new ResumenExigenciaGraficaProyecto
                {
                    exigenciaTotal = 15,
                    exigenciaGraficosBase = 15,
                    exigenciaTecnicaExtra = 0,
                    multiplicadorEstiloVisual = 1f,
                    reduccionOptimizacionPorcentaje = 0f,
                    etiquetaEstiloFactor = "Estándar (x1.00)",
                    etiquetaCategoriaCarga = "Muy Ligero"
                };
            }

            DatosCalidadGraficaProyecto g = proyecto.calidadGrafica ?? new DatosCalidadGraficaProyecto();
            DatosCalidadTecnicaProyecto t = proyecto.calidadTecnica ?? new DatosCalidadTecnicaProyecto();
            int ano = anoActual >= 2000 ? anoActual : (proyecto.anoLanzamiento >= 2000 ? proyecto.anoLanzamiento : 2000);

            // Solo contar niveles efectivos (si un nivel aún no está desbloqueado en config, se evalúa el seleccionado
            // para que el jugador vea de inmediato cuánto exigiría ese salto gráfico en las barras)
            float ptsGraficos = 6f; // Base mínima de renderizado del motor
            ptsGraficos += PesoNivel((int)g.texturas, 3.0f, 7.0f, 12.5f, 18.0f);
            ptsGraficos += PesoNivel((int)g.iluminacion, 2.5f, 6.5f, 12.0f, 18.5f);
            if (g.activarSombras) ptsGraficos += PesoNivel((int)g.sombras, 1.5f, 4.0f, 7.5f, 12.0f);
            ptsGraficos += PesoNivel((int)g.efectosVisuales, 1.5f, 4.0f, 7.0f, 11.0f);
            ptsGraficos += PesoNivel((int)g.fisica, 1.0f, 3.5f, 6.5f, 10.0f);
            ptsGraficos += PesoNivel((int)g.destruccion, 1.0f, 3.0f, 6.0f, 9.5f);
            if (g.activarAgua) ptsGraficos += PesoNivel((int)g.agua, 1.0f, 2.5f, 5.0f, 8.0f);
            ptsGraficos += PesoNivel((int)g.reflejos, 1.0f, 3.5f, 7.0f, 13.5f);
            ptsGraficos += PesoNivel((int)g.clima, 0.5f, 2.0f, 4.0f, 6.5f);
            ptsGraficos += g.animaciones switch
            {
                NivelAnimaciones.HechasAMano => 2.0f,
                NivelAnimaciones.CapturaMovimiento => 4.5f,
                _ => 0.5f
            };
            if (g.activarExpresionesFaciales)
            {
                ptsGraficos += g.expresionesFaciales switch
                {
                    NivelExpresionesFaciales.DetalladasAMano => 2.0f,
                    NivelExpresionesFaciales.CapturaFacial3D => 5.0f,
                    _ => 0.5f
                };
            }

            // Aporte adicional por escala del mapa / biomas (un mundo abierto masivo con 6+ biomas exige más GPU/CPU)
            if (proyecto.mundoProgresion != null)
            {
                ptsGraficos += proyecto.mundoProgresion.estructuraMapa switch
                {
                    EstructuraMapa.SemiAbierto => 2.5f,
                    EstructuraMapa.MundoAbiertoEstandar => 6.0f,
                    EstructuraMapa.MundoAbiertoMasivo => 10.0f,
                    _ => 0f
                };
                ptsGraficos += proyecto.mundoProgresion.variedadBiomas switch
                {
                    VariedadBiomas.VariadoTresACinco => 1.5f,
                    VariedadBiomas.EcosistemaCompleto => 3.5f,
                    _ => 0f
                };
            }

            // Normalización al rango base 0..86 antes de multiplicador de estilo y técnica
            float graficosEscalado = Mathf.Clamp(ptsGraficos * 0.72f, 8f, 86f);

            // Multiplicador por Dimensión / Estilo Visual (2D mucho más ligero que 3D Fotorrealista)
            float multEstilo = ObtenerMultiplicadorEstiloVisual(
                proyecto.dimension,
                proyecto.idEstiloVisual,
                proyecto.nombreEstiloVisual,
                out string etiquetaEstilo);

            // Aporte técnico por Resolución objetivo + FPS objetivo
            float extraTecnico = 0f;
            if (CalidadTecnicaJuegos.EvaluarEstadoResolucion(t.resolucionObjetivo, ano) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                extraTecnico += t.resolucionObjetivo switch
                {
                    ResolucionObjetivo.HD720p => 3.0f,
                    ResolucionObjetivo.FullHD1080p => 6.0f,
                    ResolucionObjetivo.QHD1440p => 9.5f,
                    ResolucionObjetivo.UHD4K => 13.5f,
                    _ => 0f
                };
            }
            if (CalidadTecnicaJuegos.EvaluarEstadoFPS(t.rendimientoFPS, ano) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                extraTecnico += t.rendimientoFPS switch
                {
                    RendimientoFPS.FPS60 => 3.5f,
                    RendimientoFPS.FPS120 => 7.0f,
                    RendimientoFPS.FPSDesbloqueados240Hz => 9.5f,
                    _ => 0f
                };
            }

            // En 2D, la carga de resolución/FPS también escala menos que en 3D
            if (proyecto.dimension == TipoDimension.Dimension2D)
            {
                extraTecnico *= 0.50f;
            }
            else if (proyecto.dimension == TipoDimension.Dimension2_5D)
            {
                extraTecnico *= 0.78f;
            }

            // Mitigación por Optimización de Hardware y DLSS/FSR
            float reduccionOpt = t.optimizacionHardware switch
            {
                NivelOptimizacionHardware.OptimizadoGamaMediaBaja => 0.10f,
                NivelOptimizacionHardware.UltraOptimizadoSSD => 0.16f,
                _ => 0f
            };
            if (t.activarReescaladoInteligente &&
                CalidadTecnicaJuegos.EvaluarEstadoSwitch(TipoSwitchTecnico.ReescaladoDLSSFSR, ano) == EstadoDesbloqueoOpcion.Desbloqueado)
            {
                reduccionOpt += 0.08f;
            }
            if (!string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                reduccionOpt += MotoresGraficos.ObtenerReduccionCargaHardware(proyecto.nivelOptimizacionMotor) / 100f;
            }
            reduccionOpt = Mathf.Clamp(reduccionOpt, 0f, 0.35f);

            float bruta = (graficosEscalado * multEstilo) + extraTecnico;
            int total = Mathf.Clamp(Mathf.RoundToInt(bruta * (1f - reduccionOpt)), 6, 100);

            return new ResumenExigenciaGraficaProyecto
            {
                exigenciaTotal = total,
                exigenciaGraficosBase = Mathf.RoundToInt(graficosEscalado * multEstilo),
                exigenciaTecnicaExtra = Mathf.RoundToInt(extraTecnico),
                multiplicadorEstiloVisual = multEstilo,
                reduccionOptimizacionPorcentaje = reduccionOpt * 100f,
                etiquetaEstiloFactor = etiquetaEstilo,
                etiquetaCategoriaCarga = ClasificarExigenciaTexto(total)
            };
        }

        private static float PesoNivel(int nivel, float n1, float n2, float n3, float n4) => nivel switch
        {
            1 => n1,
            2 => n2,
            3 => n3,
            >= 4 => n4,
            _ => 0f
        };

        public static string ClasificarExigenciaTexto(int exigencia)
        {
            if (exigencia <= 18) return "Muy Ligero (Retro / Indie 2D)";
            if (exigencia <= 34) return "Ligero (Era 32/128-bit)";
            if (exigencia <= 54) return "Moderado (Era HD)";
            if (exigencia <= 74) return "Alto (Generación Full HD)";
            if (exigencia <= 88) return "Muy Alto (Generación 4K)";
            return "Extremo (Next-Gen / Ray Tracing)";
        }

        // =====================================================================
        // 4. EVALUACIÓN DEL SEMÁFORO POR PLATAFORMA Y RESUMEN DEL PROYECTO
        // =====================================================================

        public static EvaluacionHardwarePlataforma EvaluarConsola(
            DatosConsola consola,
            int exigenciaJuego,
            bool tieneBuenaOptimizacion = false)
        {
            string nombre = consola != null ? consola.nombreConsola : "Consola";
            string id = consola != null ? consola.idConsola : "";
            int potencia = ObtenerPotenciaConsola(consola);
            return ConstruirEvaluacion(id, nombre, false, false, potencia, exigenciaJuego, tieneBuenaOptimizacion);
        }

        public static EvaluacionHardwarePlataforma EvaluarPC(
            int anoActual,
            int exigenciaJuego,
            bool tieneBuenaOptimizacion = false)
        {
            int potenciaPC = ObtenerPotenciaPCEnAno(anoActual);
            return ConstruirEvaluacion("pc", $"PC ({anoActual})", true, false, potenciaPC, exigenciaJuego, tieneBuenaOptimizacion);
        }

        public static EvaluacionHardwarePlataforma EvaluarMovil(
            PlataformaLanzamiento plataformaMovil,
            int anoActual,
            int exigenciaJuego,
            bool tieneBuenaOptimizacion = false)
        {
            int potenciaMovil = ObtenerPotenciaMovilEnAno(anoActual);
            string nombre = plataformaMovil == PlataformaLanzamiento.IOSAppStore ? "iOS" : "Android";
            return ConstruirEvaluacion(plataformaMovil.ToString().ToLowerInvariant(), nombre, false, true, potenciaMovil, exigenciaJuego, tieneBuenaOptimizacion);
        }

        private static EvaluacionHardwarePlataforma ConstruirEvaluacion(
            string id,
            string nombre,
            bool esPC,
            bool esMovil,
            int potencia,
            int exigencia,
            bool tieneBuenaOptimizacion)
        {
            int pot = Mathf.Max(10, potencia);
            float ratio = exigencia / (float)pot;

            // Umbrales del semáforo:
            // Verde: <= 0.88 (óptimo) | Amarillo: 0.89..1.12 (al límite) | Rojo: > 1.12 (sobrecarga)
            // En PC el margen hacia Rojo es algo mayor (1.22) porque existen PCs gama entusiasta, aunque reduce audiencia.
            float umbralAmarillo = esPC ? 0.92f : 0.88f;
            float umbralRojo = esPC ? 1.22f : 1.12f;

            SemaforoHardware sem;
            float multVentas;
            float penTech;
            float penPlayer;
            float multBugs;
            string desc;

            if (ratio <= umbralAmarillo)
            {
                sem = SemaforoHardware.Verde;
                multVentas = 1.00f;
                penTech = 0f;
                penPlayer = 0f;
                multBugs = 1.00f;
                desc = esPC
                    ? $"Corre fluido en la mayoría de PCs de esta época (Carga {exigencia} / Ref. {pot})."
                    : $"Rendimiento óptimo en {nombre} (Carga {exigencia} / Pot. {pot}).";
            }
            else if (ratio <= umbralRojo)
            {
                sem = SemaforoHardware.Amarillo;
                multVentas = esPC ? 0.94f : (tieneBuenaOptimizacion ? 0.98f : 0.92f);
                penTech = tieneBuenaOptimizacion ? 0f : 2.5f;
                penPlayer = tieneBuenaOptimizacion ? 0f : 1.5f;
                multBugs = tieneBuenaOptimizacion ? 1.06f : 1.16f;
                desc = esPC
                    ? $"Exigente: requiere PC de gama media-alta (Carga {exigencia} / Ref. {pot})."
                    : $"Al límite en {nombre}: requiere buena optimización (Carga {exigencia} / Pot. {pot}).";
            }
            else
            {
                sem = SemaforoHardware.Rojo;
                float exceso = Mathf.Clamp(ratio - umbralRojo, 0.05f, 1.2f);
                if (esPC)
                {
                    // En PC corre, pero reduce el público que tiene hardware suficiente y exige optimización
                    multVentas = Mathf.Clamp(0.84f - (exceso * 0.24f), 0.58f, 0.84f);
                    penTech = tieneBuenaOptimizacion ? 3f : Mathf.Clamp(4f + (exceso * 8f), 4f, 10f);
                    penPlayer = Mathf.Clamp(3f + (exceso * 6f), 3f, 8f);
                    multBugs = tieneBuenaOptimizacion ? 1.12f : 1.22f;
                    desc = $"Requiere PC de gama entusiasta: reduce audiencia (Carga {exigencia} / Ref. {pot}).";
                }
                else
                {
                    // En consolas fijas: port sobrecargado -> fuertes problemas de FPS/bugs y mala crítica
                    multVentas = Mathf.Clamp(0.76f - (exceso * 0.32f), 0.42f, 0.76f);
                    penTech = Mathf.Clamp(6f + (exceso * 12f), 6f, 16f);
                    penPlayer = Mathf.Clamp(5f + (exceso * 10f), 5f, 13f);
                    multBugs = tieneBuenaOptimizacion ? 1.20f : 1.34f;
                    desc = $"Demasiado pesado para {nombre}: mal rendimiento y penalizaciones (Carga {exigencia} / Pot. {pot}).";
                }
            }

            string etiqSem = ObtenerTextoSemaforo(sem);
            return new EvaluacionHardwarePlataforma
            {
                idPlataforma = id,
                nombrePlataforma = nombre,
                esPC = esPC,
                esMovil = esMovil,
                potenciaHardware = pot,
                exigenciaJuego = exigencia,
                ratioCarga = ratio,
                semaforo = sem,
                multiplicadorVentasHardware = multVentas,
                penalizacionTechForge = penTech,
                penalizacionPlayerVoice = penPlayer,
                multiplicadorBugsDesarrollo = multBugs,
                etiquetaSemaforo = etiqSem,
                etiquetaCorta = $"{etiqSem} • {exigencia}/{pot}",
                descripcionEstado = desc
            };
        }

        /// <summary>
        /// Evalúa todas las plataformas seleccionadas de un proyecto (PC, Móviles y Consolas) frente a su exigencia gráfica.
        /// </summary>
        public static ResumenHardwareProyectoCompleto EvaluarProyectoCompleto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int anoActual,
            ConsolasJuego consolasJuego = null)
        {
            ResumenHardwareProyectoCompleto res = new ResumenHardwareProyectoCompleto();
            if (proyecto == null) return res;

            res.exigencia = CalcularExigenciaProyecto(proyecto, anoActual);
            int exig = res.exigencia.exigenciaTotal;
            bool buenaOpt = proyecto.calidadTecnica != null &&
                            proyecto.calidadTecnica.optimizacionHardware != NivelOptimizacionHardware.Estandar;

            DatosLanzamientoProyecto lanz = proyecto.lanzamiento;
            if (lanz != null)
            {
                if (lanz.platPC)
                {
                    res.evaluaciones.Add(EvaluarPC(anoActual, exig, buenaOpt));
                }
                if (lanz.platIOS)
                {
                    res.evaluaciones.Add(EvaluarMovil(PlataformaLanzamiento.IOSAppStore, anoActual, exig, buenaOpt));
                }
                if (lanz.platAndroid)
                {
                    res.evaluaciones.Add(EvaluarMovil(PlataformaLanzamiento.AndroidGooglePlay, anoActual, exig, buenaOpt));
                }
                if (lanz.idsConsolasSeleccionadas != null)
                {
                    for (int i = 0; i < lanz.idsConsolasSeleccionadas.Count; i++)
                    {
                        DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(lanz.idsConsolasSeleccionadas[i], consolasJuego);
                        if (c != null)
                        {
                            res.evaluaciones.Add(EvaluarConsola(c, exig, buenaOpt));
                        }
                    }
                }
            }

            if (res.evaluaciones.Count == 0)
            {
                res.evaluaciones.Add(EvaluarPC(anoActual, exig, buenaOpt));
            }

            float sumaMultVentas = 0f;
            float maxPenTech = 0f;
            float maxPenPlayer = 0f;
            float maxMultBugs = 1.0f;
            List<string> nombresRojo = new List<string>();

            for (int i = 0; i < res.evaluaciones.Count; i++)
            {
                EvaluacionHardwarePlataforma ev = res.evaluaciones[i];
                sumaMultVentas += ev.multiplicadorVentasHardware;
                if (ev.semaforo == SemaforoHardware.Verde) res.cantidadVerdes++;
                else if (ev.semaforo == SemaforoHardware.Amarillo) res.cantidadAmarillos++;
                else
                {
                    res.cantidadRojos++;
                    nombresRojo.Add(ev.nombrePlataforma);
                }

                if ((int)ev.semaforo > (int)res.peorSemaforo) res.peorSemaforo = ev.semaforo;
                if (ev.penalizacionTechForge > maxPenTech) maxPenTech = ev.penalizacionTechForge;
                if (ev.penalizacionPlayerVoice > maxPenPlayer) maxPenPlayer = ev.penalizacionPlayerVoice;
                if (ev.multiplicadorBugsDesarrollo > maxMultBugs) maxMultBugs = ev.multiplicadorBugsDesarrollo;
            }

            res.multiplicadorVentasPromedioHardware = Mathf.Clamp(sumaMultVentas / res.evaluaciones.Count, 0.45f, 1.0f);
            // Si hay varias plataformas y solo una está en rojo, pondera parcialmente para no destruir todo el port multiplataforma
            float pesoRojo = res.evaluaciones.Count > 1
                ? Mathf.Lerp(0.65f, 1.0f, res.cantidadRojos / (float)res.evaluaciones.Count)
                : 1.0f;
            res.penalizacionNotaTechForge = maxPenTech * pesoRojo;
            res.penalizacionNotaPlayerVoice = maxPenPlayer * pesoRojo;
            res.multiplicadorBugsDesarrollo = maxMultBugs;

            if (nombresRojo.Count > 0)
            {
                string listado = nombresRojo.Count <= 2
                    ? string.Join(", ", nombresRojo)
                    : $"{nombresRojo[0]}, {nombresRojo[1]} (+{nombresRojo.Count - 2})";
                res.resumenAvisoResenas = $"Sobrecarga gráfica en {listado}";
            }

            return res;
        }
    }
}
