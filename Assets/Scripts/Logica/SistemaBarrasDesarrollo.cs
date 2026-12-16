using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Metadatos descriptivos de cada especialidad del CEO para UI y balance.
    /// </summary>
    public struct InfoEspecialidadCEO
    {
        public EspecialidadCEO especialidad;
        public string nombreCorto;
        public string tituloRol;
        public string resumenBono;
        public string descripcionLarga;
    }

    /// <summary>
    /// Metas calculadas para el desarrollo basado en Barras (Diseño + Tecnología)
    /// y proyección realista en semanas/meses según el equipo actual del estudio.
    /// Reutilizable tanto para videojuegos como para futuros contratos de software.
    /// </summary>
    public struct MetasDesarrolloProyecto
    {
        public int metaDiseno;
        public int metaTecnologia;
        public float produccionDiariaDiseno;
        public float produccionDiariaTecnologia;
        public int diasEstimadosConEquipoActual;
        public int semanasEstimadasConEquipoActual;
        public bool equipoInsuficienteParaEscala;
        public string etiquetaRitmoEstimado;
    }

    /// <summary>
    /// Estado serializable y reutilizable del avance por barras de Diseño y Tecnología.
    /// Un proyecto (juego o contrato) llega al 100% cuando ambas barras alcanzan su meta.
    /// </summary>
    [Serializable]
    public class EstadoBarrasDesarrollo
    {
        public int metaDiseno = 110;
        public int metaTecnologia = 105;
        public float progresoDisenoAcum = 0f;
        public float progresoTecnologiaAcum = 0f;
        public float acumuladorCalidadDiseno = 0f;
        public float acumuladorCalidadTecnologia = 0f;

        public float RatioDiseno01 => metaDiseno > 0 ? Mathf.Clamp01(progresoDisenoAcum / metaDiseno) : 1f;
        public float RatioTecnologia01 => metaTecnologia > 0 ? Mathf.Clamp01(progresoTecnologiaAcum / metaTecnologia) : 1f;
        public float ProgresoGlobal01 => Mathf.Clamp01((RatioDiseno01 + RatioTecnologia01) * 0.5f);
        public bool AmbasBarrasCompletas => progresoDisenoAcum >= metaDiseno && progresoTecnologiaAcum >= metaTecnologia;

        public void Reiniciar(int nuevaMetaDiseno, int nuevaMetaTecnologia)
        {
            metaDiseno = Mathf.Max(10, nuevaMetaDiseno);
            metaTecnologia = Mathf.Max(10, nuevaMetaTecnologia);
            progresoDisenoAcum = 0f;
            progresoTecnologiaAcum = 0f;
            acumuladorCalidadDiseno = 0f;
            acumuladorCalidadTecnologia = 0f;
        }

        public EstadoBarrasDesarrollo Clonar()
        {
            return new EstadoBarrasDesarrollo
            {
                metaDiseno = metaDiseno,
                metaTecnologia = metaTecnologia,
                progresoDisenoAcum = progresoDisenoAcum,
                progresoTecnologiaAcum = progresoTecnologiaAcum,
                acumuladorCalidadDiseno = acumuladorCalidadDiseno,
                acumuladorCalidadTecnologia = acumuladorCalidadTecnologia
            };
        }

        /// <summary>
        /// Avanza un día real de producción llenando las barras de Diseño y Tecnología
        /// según la capacidad diaria del CEO + equipo contratado.
        /// Cuando una barra ya llegó a su 100%, el CEO redirige un 45% de apoyo a la barra pendiente
        /// para evitar cuellos de botella artificiales.
        /// </summary>
        public void AvanzarUnDia(
            float prodDisenoDia,
            float prodTechDia,
            float multCalidadDiseno,
            float multCalidadTech,
            out int puntosDisenoNuevosHoy,
            out int puntosTechNuevosHoy)
        {
            puntosDisenoNuevosHoy = 0;
            puntosTechNuevosHoy = 0;

            bool disCompleta = progresoDisenoAcum >= metaDiseno;
            bool techCompleta = progresoTecnologiaAcum >= metaTecnologia;
            if (disCompleta && techCompleta) return;

            float effDis = disCompleta ? 0f : prodDisenoDia + (techCompleta ? prodTechDia * 0.45f : 0f);
            float effTech = techCompleta ? 0f : prodTechDia + (disCompleta ? prodDisenoDia * 0.45f : 0f);

            if (effDis > 0f)
            {
                float prevFloor = Mathf.Floor(acumuladorCalidadDiseno);
                progresoDisenoAcum = Mathf.Min(metaDiseno, progresoDisenoAcum + effDis);
                acumuladorCalidadDiseno += effDis * Mathf.Clamp(multCalidadDiseno, 0.75f, 1.55f);
                float newFloor = Mathf.Floor(acumuladorCalidadDiseno);
                puntosDisenoNuevosHoy = Mathf.Max(0, Mathf.RoundToInt(newFloor - prevFloor));
            }

            if (effTech > 0f)
            {
                float prevFloor = Mathf.Floor(acumuladorCalidadTecnologia);
                progresoTecnologiaAcum = Mathf.Min(metaTecnologia, progresoTecnologiaAcum + effTech);
                acumuladorCalidadTecnologia += effTech * Mathf.Clamp(multCalidadTech, 0.75f, 1.55f);
                float newFloor = Mathf.Floor(acumuladorCalidadTecnologia);
                puntosTechNuevosHoy = Mathf.Max(0, Mathf.RoundToInt(newFloor - prevFloor));
            }
        }
    }

    /// <summary>
    /// Motor POO del Desarrollo por Barras (Diseño + Tecnología) y Especialidades del CEO.
    /// Calibración de ritmo objetivo:
    /// - Indie en solitario (solo CEO): ~6 a 8 meses (~180–240 días).
    /// - Indie con equipo pequeño/medio: ~3 a 4 meses (~90–120 días).
    /// - AA con equipo equilibrado (3–6 empleados/rol): ~5 a 8 meses.
    /// - AAA con equipo grande (6–9 empleados/rol): ~10 a 12 meses (~1 año).
    /// </summary>
    public static class SistemaBarrasDesarrollo
    {
        public const float ProdBaseDiariaCEO_Diseno = 0.55f;
        public const float ProdBaseDiariaCEO_Tecnologia = 0.55f;

        private static readonly InfoEspecialidadCEO[] CatalogoEspecialidades =
        {
            new InfoEspecialidadCEO
            {
                especialidad = EspecialidadCEO.Programador,
                nombreCorto = "Desarrollador",
                tituloRol = "CEO Desarrollador",
                resumenBono = "+35% Tecnología • +15% velocidad",
                descripcionLarga = "Acelera la barra de Tecnología y reduce el tiempo total de desarrollo de tus juegos y software."
            },
            new InfoEspecialidadCEO
            {
                especialidad = EspecialidadCEO.Disenador,
                nombreCorto = "Diseñador",
                tituloRol = "CEO Diseñador",
                resumenBono = "+35% Diseño • +5% Hype base",
                descripcionLarga = "Llena mucho más rápido la barra de Diseño y mejora el atractivo inicial de cada franquicia."
            },
            new InfoEspecialidadCEO
            {
                especialidad = EspecialidadCEO.Tester,
                nombreCorto = "Tester QA",
                tituloRol = "CEO Tester QA",
                resumenBono = "2.4x depuración • -20% bugs",
                descripcionLarga = "Elimina más del doble de bugs que un Tester normal y reduce los errores que nacen en cada proyecto."
            },
            new InfoEspecialidadCEO
            {
                especialidad = EspecialidadCEO.Investigador,
                nombreCorto = "Investigador",
                tituloRol = "CEO Investigador",
                resumenBono = "+40% vel. I+D • -15% costo I+D",
                descripcionLarga = "Acelera todas tus investigaciones tecnológicas y mantiene 80% de ritmo I+D incluso desarrollando."
            },
            new InfoEspecialidadCEO
            {
                especialidad = EspecialidadCEO.Magnate,
                nombreCorto = "Magnate",
                tituloRol = "CEO Magnate",
                resumenBono = "Dinero inicial x2 • -10% licencias/mkt",
                descripcionLarga = "Duplica el capital inicial al fundar el estudio y reduce un 10% los costos de marketing y licencias."
            }
        };

        public static InfoEspecialidadCEO[] ObtenerTodasEspecialidades() => CatalogoEspecialidades;

        public static InfoEspecialidadCEO ObtenerInfoEspecialidad(EspecialidadCEO esp)
        {
            for (int i = 0; i < CatalogoEspecialidades.Length; i++)
            {
                if (CatalogoEspecialidades[i].especialidad == esp) return CatalogoEspecialidades[i];
            }
            return CatalogoEspecialidades[0];
        }

        public static EspecialidadCEO ObtenerEspecialidadCEOActual()
        {
            SistemaInvestigacion inv = UnityEngine.Object.FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
            if (inv != null && inv.EspecialidadActualCEO != EspecialidadCEO.Ninguna)
            {
                return inv.EspecialidadActualCEO;
            }
            return EspecialidadCEO.Programador;
        }

        public static long CalcularCapitalInicialConEspecialidad(long capitalBaseUSD, EspecialidadCEO esp)
        {
            return esp == EspecialidadCEO.Magnate ? capitalBaseUSD * 2L : capitalBaseUSD;
        }

        // =====================================================================
        // CÁLCULO DE METAS (DISEÑO Y TECNOLOGÍA) PARA JUEGOS Y CONTRATOS
        // =====================================================================

        /// <summary>
        /// Calcula los puntos objetivo de Diseño y Tecnología a partir de las opciones configuradas
        /// (Escala, Género, Dimensión, Historia, Gráficos, Audio, Doblaje, Mecánicas, Mundo, QA, Plataformas).
        /// </summary>
        public static MetasDesarrolloProyecto CalcularMetasProyecto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            Empleados empleadosManager,
            EspecialidadCEO especialidadCEO)
        {
            var res = new MetasDesarrolloProyecto();

            int metaDis;
            int metaTech;

            if (proyecto == null)
            {
                metaDis = 110;
                metaTech = 105;
            }
            else if (proyecto.esContratoExterno)
            {
                metaDis = Mathf.Max(10, proyecto.metaDisenoContrato);
                metaTech = Mathf.Max(10, proyecto.metaTecnologiaContrato);
            }
            else if (proyecto.esActualizacionPostLanzamiento)
            {
                EspecificacionActualizacionPost specPost = SistemaPostLanzamiento.CalcularEspecificacion(
                    proyecto, proyecto.tipoActualizacionPost, proyecto.alcanceActualizacionPost, empleadosManager);
                metaDis = Mathf.Max(8, specPost.metaDiseno);
                metaTech = Mathf.Max(14, specPost.metaTecnologia);
            }
            else if (proyecto.esPortConsola)
            {
                int cantPlat = proyecto.lanzamiento != null ? proyecto.lanzamiento.ContarPlataformasTotalesActivas(true) : 1;
                metaDis = Mathf.Clamp(18 + cantPlat * 8, 20, 55);
                metaTech = Mathf.Clamp(32 + cantPlat * 14, 35, 110);
            }
            else
            {
                // Base por escala (calibrada para 6-8 meses Indie solo CEO; ~1 año AAA con equipo)
                float baseDis = proyecto.escalaProduccion switch
                {
                    EscalaProduccion.TripleA => 720f,
                    EscalaProduccion.DobleA  => 240f,
                    _                        => 82f
                };
                float baseTech = proyecto.escalaProduccion switch
                {
                    EscalaProduccion.TripleA => 700f,
                    EscalaProduccion.DobleA  => 225f,
                    _                        => 76f
                };

                // Peso aditivo real según la complejidad de cada apartado configurado
                int semHist = ReglasProduccion.CalcularSemanasHistoria(proyecto.historia);
                int semGraf = ReglasProduccion.CalcularSemanasGraficos(proyecto.calidadGrafica, Math.Max(2000, proyecto.anoInicioDesarrollo));
                int semAudio = MusicaAudioJuego.CalcularSemanasMusicaAudio(proyecto.musicaAudio, Math.Max(2000, proyecto.anoInicioDesarrollo));
                int semDob = IdiomaDoblajeJuegos.CalcularSemanasDoblaje(proyecto.idiomasDoblaje);
                int semMec = MecanicasSistemasJuegos.CalcularSemanasMecanicas(proyecto.mecanicasSistemas);
                int semSrv = JuegosDeServicio.CalcularSemanasServicio(proyecto.juegoComoServicio, Math.Max(2000, proyecto.anoInicioDesarrollo));
                int semQA = CalidadTecnicaJuegos.CalcularSemanasCalidadTecnica(proyecto.calidadTecnica, proyecto.mecanicasSistemas, proyecto.juegoComoServicio, Math.Max(2000, proyecto.anoInicioDesarrollo));
                int semMun = MundoProgresion.CalcularSemanasMundo(proyecto.mundoProgresion, Math.Max(2000, proyecto.anoInicioDesarrollo));
                int cantPlat = proyecto.lanzamiento != null ? proyecto.lanzamiento.ContarPlataformasTotalesActivas(true) : 1;

                // Dimensión 3D añade exigencia técnica adicional frente a 2D
                float extraDimTech = proyecto.dimension == TipoDimension.Dimension3D ? 18f : (proyecto.dimension == TipoDimension.Dimension2_5D ? 8f : 0f);
                float multEscalaAdd = proyecto.escalaProduccion switch
                {
                    EscalaProduccion.TripleA => 18f,
                    EscalaProduccion.DobleA  => 9.5f,
                    _                        => 4.2f
                };

                float extraDis = (semHist * 1.25f + semMec * 1.15f + semMun * 1.30f + semAudio * 0.55f + semDob * 0.65f) * multEscalaAdd;
                float extraTech = (semGraf * 1.35f + semMec * 0.90f + semQA * 1.10f + semSrv * 1.25f + (Mathf.Max(0, cantPlat - 1) * 1.2f)) * multEscalaAdd + extraDimTech;

                // Remakes ahorran un 20% de meta de Diseño porque la historia y personajes ya existen
                float multRemakeDis = proyecto.EsRemake ? (1f - SistemaSagasYRemakes.DescuentoSemanasRemake) : 1f;

                // Topes equilibrados por escala para mantener ritmos entretenidos
                int maxDis = proyecto.escalaProduccion switch
                {
                    EscalaProduccion.TripleA => 1550,
                    EscalaProduccion.DobleA  => 520,
                    _                        => 185
                };
                int maxTech = proyecto.escalaProduccion switch
                {
                    EscalaProduccion.TripleA => 1500,
                    EscalaProduccion.DobleA  => 500,
                    _                        => 175
                };

                metaDis = Mathf.Clamp(Mathf.RoundToInt((baseDis + extraDis) * multRemakeDis), 60, maxDis);
                metaTech = Mathf.Clamp(Mathf.RoundToInt(baseTech + extraTech), 55, maxTech);
            }

            CalcularProduccionDiariaEquipo(
                proyecto,
                empleadosManager,
                especialidadCEO,
                out float prodDisDia,
                out float prodTechDia,
                out _,
                out _);

            // Días estimados considerando que la barra que acaba antes apoya en un 45% a la pendiente
            float diasDis = metaDis / Mathf.Max(0.15f, prodDisDia);
            float diasTech = metaTech / Mathf.Max(0.15f, prodTechDia);
            int diasEst = Mathf.Max(14, Mathf.RoundToInt(Mathf.Max(diasDis, diasTech) * 0.92f));
            int semEst = Mathf.Max(2, Mathf.CeilToInt(diasEst / 7f));
            float mesesEst = diasEst / 30f;

            bool pocoEquipo = proyecto != null && !proyecto.esPortConsola &&
                ((proyecto.escalaProduccion == EscalaProduccion.TripleA && semEst > 62) ||
                 (proyecto.escalaProduccion == EscalaProduccion.DobleA && semEst > 44));

            res.metaDiseno = metaDis;
            res.metaTecnologia = metaTech;
            res.produccionDiariaDiseno = prodDisDia;
            res.produccionDiariaTecnologia = prodTechDia;
            res.diasEstimadosConEquipoActual = diasEst;
            res.semanasEstimadasConEquipoActual = semEst;
            res.equipoInsuficienteParaEscala = pocoEquipo;
            res.etiquetaRitmoEstimado = mesesEst >= 1.5f
                ? $"~{mesesEst:0.#} meses ({semEst} sem.)"
                : $"~{semEst} sem.";
            return res;
        }

        /// <summary>
        /// Calcula la producción diaria de Diseño y Tecnología del CEO + empleados contratados,
        /// más los multiplicadores de calidad para el puntaje final de reseñas.
        /// Reutilizable para videojuegos y futuros contratos de software.
        /// </summary>
        public static void CalcularProduccionDiariaEquipo(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            Empleados empleadosManager,
            EspecialidadCEO especialidadCEO,
            out float prodDisenoDia,
            out float prodTechDia,
            out float multCalidadDiseno,
            out float multCalidadTech)
        {
            float ceoDis = ProdBaseDiariaCEO_Diseno;
            float ceoTech = ProdBaseDiariaCEO_Tecnologia;

            switch (especialidadCEO)
            {
                case EspecialidadCEO.Programador:
                    ceoTech *= 1.35f;
                    ceoDis *= 1.15f;
                    break;
                case EspecialidadCEO.Disenador:
                    ceoDis *= 1.35f;
                    ceoTech *= 1.10f;
                    break;
            }

            float empDis = empleadosManager != null ? empleadosManager.CalcularProduccionDiariaDisenadores() : 0f;
            float empTech = empleadosManager != null ? empleadosManager.CalcularProduccionDiariaProgramadores() : 0f;

            // Productividad del motor gráfico seleccionado acelera ambas barras (+5% a +25%)
            float multMotor = 1f;
            if (proyecto != null && !string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                float redProd = MotoresGraficos.ObtenerReduccionSemanasPorcentaje(proyecto.nivelProductividadMotor) / 100f;
                multMotor = 1f + Mathf.Clamp(redProd, 0f, 0.30f);
            }

            // Modo Crunch: acelera las barras un +35% en la recta final a costa de agotamiento y más bugs
            float multCrunch = (empleadosManager != null && empleadosManager.ModoCrunchActivo) ? 1.35f : 1.00f;

            prodDisenoDia = (ceoDis + empDis) * multMotor * multCrunch;
            prodTechDia = (ceoTech + empTech) * multMotor * multCrunch;

            // Calidad de ejecución: empleados con alto Diseño/Código producen puntos de mayor peso para las reseñas
            float bonoCalDis = empleadosManager != null ? empleadosManager.ObtenerBonoDisenoDisenadores01() * 0.45f : 0f;
            float bonoCalTech = empleadosManager != null ? empleadosManager.ObtenerBonoTecnologiaProgramadores01() * 0.45f : 0f;
            if (especialidadCEO == EspecialidadCEO.Disenador) bonoCalDis += 0.12f;
            if (especialidadCEO == EspecialidadCEO.Programador) bonoCalTech += 0.12f;
            if (proyecto != null && !string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                bonoCalTech += (MotoresGraficos.ObtenerBonoTecnologiaPorcentaje(proyecto.nivelTecnologiasMotor) / 100f) * 0.35f;
            }

            multCalidadDiseno = 1f + bonoCalDis;
            multCalidadTech = 1f + bonoCalTech;
        }
    }
}
