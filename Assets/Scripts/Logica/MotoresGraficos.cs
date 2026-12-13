using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum ModeloLicenciaMotor
    {
        Gratis = 0,
        TarifaFija = 1,
        RegaliaVentas = 2,
        Hibrido = 3
    }

    public enum ModuloMotorPropio
    {
        PotenciaGrafica = 0,
        OptimizacionEstabilidad = 1,
        TecnologiasSistemas = 2,
        SoporteConsolas = 3,
        ProductividadHerramientas = 4
    }

    public enum ModalidadCobroMotorPropio
    {
        TarifaFijaPorProyecto = 0,
        RegaliaPorCopia = 1
    }

    [Serializable]
    public class RegistroAdopcionMotor
    {
        public string nombreEstudio = "";
        public string nombreJuego = "";
        public string consolaObjetivo = "";
        public long ingresoUSD = 0L;
        public string detalleCobro = "";
        public FechaCalendario fecha;
    }

    /// <summary>
    /// Representa un motor gráfico utilizable para desarrollar un proyecto (de terceros o el motor propio del estudio).
    /// Comparte los mismos 5 ejes modulares (Nivel 1 a 5) para facilitar comparaciones y compatibilidad de consolas.
    /// </summary>
    [Serializable]
    public class DatosMotorGrafico
    {
        public string idMotor = "";
        public string nombre = "";
        public string creador = "";
        public string versionTexto = "v1.0";
        public string descripcion = "";
        public bool esMotorPropio = false;

        public int anoLanzamiento = 1998;
        [Tooltip("0 significa que el motor continúa vigente más allá de 2026.")]
        public int anoObsolescencia = 0;

        // 5 módulos unificados (1..5)
        [Range(1, 5)] public int nivelPotenciaGrafica = 1;
        [Range(1, 5)] public int nivelOptimizacion = 2;
        [Range(1, 5)] public int nivelTecnologias = 1;
        [Range(1, 5)] public int nivelSoporteConsolas = 1;
        [Range(1, 5)] public int nivelProductividad = 1;

        // Modelo económico de uso
        public ModeloLicenciaMotor modeloLicencia = ModeloLicenciaMotor.Gratis;
        public long costoLicenciaFijaUSD = 0L;
        public float porcentajeRegaliaVentas = 0f; // 0..30%

        // Propiedades derivadas
        public int PotenciaGraficaMaxima => MotoresGraficos.ObtenerTopePotenciaGrafica(nivelPotenciaGrafica);
        public int PotenciaMinimaHardwareRequerida => MotoresGraficos.ObtenerPotenciaMinimaHardwarePorMotor(nivelPotenciaGrafica);
        public float MultiplicadorBugsDesarrollo => MotoresGraficos.ObtenerMultiplicadorBugs(nivelOptimizacion);
        public float ReduccionCargaHardwarePorcentaje => MotoresGraficos.ObtenerReduccionCargaHardware(nivelOptimizacion);
        public float BonoTecnologiaPorcentaje => MotoresGraficos.ObtenerBonoTecnologiaPorcentaje(nivelTecnologias);
        public int MaxNivelAudioSoportado => MotoresGraficos.ObtenerMaxNivelAudioSoportado(nivelTecnologias);
        public int MaxNivelGraficoSoportado => MotoresGraficos.ObtenerMaxNivelGraficoSoportado(nivelPotenciaGrafica);
        public float ReduccionSemanasPorcentaje => MotoresGraficos.ObtenerReduccionSemanasPorcentaje(nivelProductividad);
        public float ReduccionPorteoPorcentaje => nivelSoporteConsolas >= 5 ? 40f : (nivelSoporteConsolas >= 4 ? 15f : 0f);

        public bool EstaDisponibleEnAno(int anoActual) => anoActual >= anoLanzamiento;

        public bool EstaObsoletoEnAno(int anoActual) => anoObsolescencia > 0 && anoActual >= anoObsolescencia;

        public string ObtenerTextoLicencia()
        {
            if (esMotorPropio) return "Motor Propio (0% regalías • $0 licencia)";
            return modeloLicencia switch
            {
                ModeloLicenciaMotor.Gratis => "Gratis (Open Source / $0)",
                ModeloLicenciaMotor.TarifaFija => $"Licencia fija: ${costoLicenciaFijaUSD:N0} USD",
                ModeloLicenciaMotor.RegaliaVentas => $"Regalía: {porcentajeRegaliaVentas:0.#}% por venta",
                ModeloLicenciaMotor.Hibrido => $"${costoLicenciaFijaUSD:N0} USD + {porcentajeRegaliaVentas:0.#}% regalía",
                _ => "Sin costo"
            };
        }

        public string ObtenerTextoLicenciaCorto()
        {
            if (esMotorPropio) return "PROPIO (0%)";
            return modeloLicencia switch
            {
                ModeloLicenciaMotor.Gratis => "GRATIS",
                ModeloLicenciaMotor.TarifaFija => $"{IdiomaDoblajeJuegos.FormatearCostoCorto(costoLicenciaFijaUSD)} fijo",
                ModeloLicenciaMotor.RegaliaVentas => $"{porcentajeRegaliaVentas:0.#}% ventas",
                ModeloLicenciaMotor.Hibrido => $"{IdiomaDoblajeJuegos.FormatearCostoCorto(costoLicenciaFijaUSD)} + {porcentajeRegaliaVentas:0.#}%",
                _ => "GRATIS"
            };
        }

        public string ObtenerEtiquetaGeneraciones()
        {
            return MotoresGraficos.ObtenerEtiquetaSoporteConsolas(nivelSoporteConsolas, nivelPotenciaGrafica);
        }
    }

    /// <summary>
    /// Estado serializable del Motor Gráfico Propio del jugador (persistido dentro de EmpresaJugador).
    /// </summary>
    [Serializable]
    public class DatosMotorPropio
    {
        public bool creado = false;
        public string nombreMotor = "NovaEngine";
        public int versionMayor = 1;
        public int versionMenor = 0;
        public int anoCreacion = 2000;
        public int anoUltimaActualizacion = 2000;

        // 5 módulos mejorables (Nivel 1..5)
        public int nivelPotenciaGrafica = 1;
        public int nivelOptimizacion = 1;
        public int nivelTecnologias = 1;
        public int nivelSoporteConsolas = 1;
        public int nivelProductividad = 1;

        // Licenciamiento a estudios externos / socios de consolas
        public bool licenciamientoHabilitado = false;
        public ModalidadCobroMotorPropio modalidadCobro = ModalidadCobroMotorPropio.RegaliaPorCopia;
        public long tarifaFijaProyectoUSD = 350_000L;
        public float porcentajeRegaliaTerceros = 10f; // 5% .. 30%

        public int juegosTercerosCreados = 0;
        public int estudiosLicenciatariosActivos = 0;
        public long ingresosTotalesLicenciasUSD = 0L;
        public long ingresosUltimoMesLicenciasUSD = 0L;
        public int ultimoMesSimuladoCalendario = 0;
        public List<RegistroAdopcionMotor> historialAdopciones = new List<RegistroAdopcionMotor>();

        public string VersionFormateada => $"v{Mathf.Max(1, versionMayor)}.{Mathf.Max(0, versionMenor)}";

        public int ObtenerNivelModulo(ModuloMotorPropio modulo) => modulo switch
        {
            ModuloMotorPropio.PotenciaGrafica => Mathf.Clamp(nivelPotenciaGrafica, 1, 5),
            ModuloMotorPropio.OptimizacionEstabilidad => Mathf.Clamp(nivelOptimizacion, 1, 5),
            ModuloMotorPropio.TecnologiasSistemas => Mathf.Clamp(nivelTecnologias, 1, 5),
            ModuloMotorPropio.SoporteConsolas => Mathf.Clamp(nivelSoporteConsolas, 1, 5),
            ModuloMotorPropio.ProductividadHerramientas => Mathf.Clamp(nivelProductividad, 1, 5),
            _ => 1
        };

        public void EstablecerNivelModulo(ModuloMotorPropio modulo, int nivel)
        {
            int n = Mathf.Clamp(nivel, 1, 5);
            switch (modulo)
            {
                case ModuloMotorPropio.PotenciaGrafica: nivelPotenciaGrafica = n; break;
                case ModuloMotorPropio.OptimizacionEstabilidad: nivelOptimizacion = n; break;
                case ModuloMotorPropio.TecnologiasSistemas: nivelTecnologias = n; break;
                case ModuloMotorPropio.SoporteConsolas: nivelSoporteConsolas = n; break;
                case ModuloMotorPropio.ProductividadHerramientas: nivelProductividad = n; break;
            }
        }

        public float PromedioNiveles =>
            (ObtenerNivelModulo(ModuloMotorPropio.PotenciaGrafica) +
             ObtenerNivelModulo(ModuloMotorPropio.OptimizacionEstabilidad) +
             ObtenerNivelModulo(ModuloMotorPropio.TecnologiasSistemas) +
             ObtenerNivelModulo(ModuloMotorPropio.SoporteConsolas) +
             ObtenerNivelModulo(ModuloMotorPropio.ProductividadHerramientas)) / 5f;

        public DatosMotorPropio Clonar()
        {
            var copia = new DatosMotorPropio
            {
                creado = creado,
                nombreMotor = nombreMotor,
                versionMayor = versionMayor,
                versionMenor = versionMenor,
                anoCreacion = anoCreacion,
                anoUltimaActualizacion = anoUltimaActualizacion,
                nivelPotenciaGrafica = nivelPotenciaGrafica,
                nivelOptimizacion = nivelOptimizacion,
                nivelTecnologias = nivelTecnologias,
                nivelSoporteConsolas = nivelSoporteConsolas,
                nivelProductividad = nivelProductividad,
                licenciamientoHabilitado = licenciamientoHabilitado,
                modalidadCobro = modalidadCobro,
                tarifaFijaProyectoUSD = tarifaFijaProyectoUSD,
                porcentajeRegaliaTerceros = porcentajeRegaliaTerceros,
                juegosTercerosCreados = juegosTercerosCreados,
                estudiosLicenciatariosActivos = estudiosLicenciatariosActivos,
                ingresosTotalesLicenciasUSD = ingresosTotalesLicenciasUSD,
                ingresosUltimoMesLicenciasUSD = ingresosUltimoMesLicenciasUSD,
                ultimoMesSimuladoCalendario = ultimoMesSimuladoCalendario,
                historialAdopciones = new List<RegistroAdopcionMotor>()
            };

            if (historialAdopciones != null)
            {
                for (int i = 0; i < historialAdopciones.Count; i++)
                {
                    RegistroAdopcionMotor r = historialAdopciones[i];
                    if (r == null) continue;
                    copia.historialAdopciones.Add(new RegistroAdopcionMotor
                    {
                        nombreEstudio = r.nombreEstudio,
                        nombreJuego = r.nombreJuego,
                        consolaObjetivo = r.consolaObjetivo,
                        ingresoUSD = r.ingresoUSD,
                        detalleCobro = r.detalleCobro,
                        fecha = r.fecha
                    });
                }
            }

            return copia;
        }
    }

    /// <summary>
    /// Resumen del atractivo del motor propio para ser licenciado por estudios externos y fabricantes de consolas.
    /// </summary>
    public struct ResumenAtractivoMotorPropio
    {
        public float puntajeTotal0100;
        public string estadoVigencia;
        public bool estaObsoleto;
        public bool estaDesactualizado;
        public int anosSinActualizar;
        public string etiquetaDemanda;
        public string detalleFactores;
    }

    /// <summary>
    /// Gestor POO del Sistema de Motores Gráficos (1998–2026):
    /// - Catálogo histórico/parodiado de motores de terceros (vigentes primero, obsoletos al final).
    /// - Creación y actualización modular (5 módulos Nivel 1→5) del Motor Gráfico Propio del estudio.
    /// - Validación real de compatibilidad por consola y potencia mínima (efecto Unreal Engine vs. consolas antiguas).
    /// - Simulación mensual de licenciamiento del motor propio a estudios externos y socios de consolas.
    /// </summary>
    public class MotoresGraficos : MonoBehaviour
    {
        public const string IdMotorPropio = "motor_propio_estudio";
        public const int CostoCrearMotorPropioPTS = 100;
        public const long CostoCrearMotorPropioUSD = 2_500_000L;
        public const int AnosVigenciaMotorPropio = 3;
        public const int AnosObsolescenciaMotorPropio = 6;

        public static readonly long[] TarifasFijasPermitidasUSD =
        {
            150_000L, 350_000L, 750_000L, 1_500_000L, 3_000_000L
        };

        private static readonly string[] EstudiosExternosFicticios =
        {
            "RedComet Interactive", "IronWolf Softworks", "BluePixel Forge", "Valkyrie Games",
            "Orion Works", "CyberLotus Studio", "SilverPeak Entertainment", "TitanByte Games",
            "SolarFlare Dev", "Cobalt Fox Studios", "NebulaCraft Games", "Obsidian Harbor",
            "Kitsune Digital", "Quantum Arcade", "Northstar Interactive", "ApexVortex Studio"
        };

        private static readonly string[] PrefijosTitulosExternos =
        {
            "Chronicles of", "Project", "Starfall", "Neon", "Shadow", "Hyper",
            "Legends of", "Vanguard", "Aether", "Crimson", "Eclipse", "Zero"
        };

        private static readonly string[] SufijosTitulosExternos =
        {
            "Horizon", "Protocol", "Odyssey", "Drift", "Reborn", "Vengeance",
            "Frontier", "Legacy", "Pulse", "Ascension", "Rift", "Strike"
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private Anuncios anunciosManager;

        [Header("Estado del Motor Propio del Jugador")]
        [SerializeField] private DatosMotorPropio motorPropio = new DatosMotorPropio();

        private static List<DatosMotorGrafico> _catalogoTerceros;

        public DatosMotorPropio MotorPropio => motorPropio ?? (motorPropio = new DatosMotorPropio());
        public bool TieneMotorPropioCreado => MotorPropio.creado;

        public event Action<DatosMotorPropio> OnMotorPropioActualizado;
        public event Action<RegistroAdopcionMotor> OnLicenciaTerceroCobrada;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarCatalogo();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirCalendario();
        }

        private void OnDisable()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (consolasJuego == null) consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            if (anunciosManager == null) anunciosManager = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
        }

        private void SuscribirCalendario()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }
        }

        public int AnoActualJuego => timeControlManager != null ? timeControlManager.CurrentYear : 2000;

        public FechaCalendario FechaActualJuego => timeControlManager != null
            ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
            : new FechaCalendario(1, 1, 2000);

        // =====================================================================
        // TABLAS DE BALANCE (NIVEL 1 → 5) Y GENERACIONES DE CONSOLAS
        // =====================================================================

        public static int ObtenerTopePotenciaGrafica(int nivelPotencia) => Mathf.Clamp(nivelPotencia, 1, 5) switch
        {
            1 => 42,
            2 => 58,
            3 => 74,
            4 => 89,
            _ => 100
        };

        /// <summary>
        /// Efecto "Unreal Engine": los motores con arquitectura gráfica Nv. 4 y Nv. 5 exigen un piso mínimo
        /// de potencia de hardware y dejan incompatibles consolas muy antiguas (ej. PlayMax 1/2, N64, Dreamcast).
        /// </summary>
        public static int ObtenerPotenciaMinimaHardwarePorMotor(int nivelPotencia) => Mathf.Clamp(nivelPotencia, 1, 5) switch
        {
            4 => 38, // Incompatibles: PlayMax 1 (20), Ninvento 64 (22), Segaia Dream (28), PlayMax 2 (36)
            5 => 54, // Incompatibles también: Ninvento Vii (38), Cube (40), Microbox Clásica (42), Vii U (52)
            _ => 0
        };

        public static float ObtenerMultiplicadorBugs(int nivelOptimizacion) => Mathf.Clamp(nivelOptimizacion, 1, 5) switch
        {
            1 => 1.35f, // v1.0 inmaduro: +35% bugs
            2 => 1.00f, // Estable
            3 => 0.85f, // -15% bugs
            4 => 0.70f, // -30% bugs
            _ => 0.55f  // -45% bugs
        };

        public static float ObtenerReduccionCargaHardware(int nivelOptimizacion) => Mathf.Clamp(nivelOptimizacion, 1, 5) switch
        {
            3 => 5f,
            4 => 10f,
            5 => 15f,
            _ => 0f
        };

        public static float ObtenerBonoTecnologiaPorcentaje(int nivelTecnologias) => Mathf.Clamp(nivelTecnologias, 1, 5) switch
        {
            1 => 0f,
            2 => 8f,
            3 => 16f,
            4 => 26f,
            _ => 38f
        };

        /// <summary>
        /// 0 = Estéreo / Básico, 1 = Surround 5.1, 2 = Audio Espacial 3D / Atmos.
        /// </summary>
        public static int ObtenerMaxNivelAudioSoportado(int nivelTecnologias) => Mathf.Clamp(nivelTecnologias, 1, 5) switch
        {
            1 => 0,
            2 => 1,
            _ => 2
        };

        /// <summary>
        /// 1 = Básico, 2 = Medio, 3 = Alto, 4 = Ultra / Next-Gen.
        /// </summary>
        public static int ObtenerMaxNivelGraficoSoportado(int nivelPotencia) => Mathf.Clamp(nivelPotencia, 1, 5) switch
        {
            1 => 1,
            2 => 2,
            3 => 3,
            _ => 4
        };

        public static float ObtenerReduccionSemanasPorcentaje(int nivelProductividad) => Mathf.Clamp(nivelProductividad, 1, 5) switch
        {
            1 => 0f,
            2 => 5f,
            3 => 11f,
            4 => 18f,
            _ => 25f
        };

        public static int ObtenerGeneracionConsola(DatosConsola consola)
        {
            if (consola == null) return 6;
            string id = (consola.idConsola ?? "").Trim().ToLowerInvariant();
            switch (id)
            {
                case "playmax_1":
                case "ninvento_64":
                    return 5;
                case "segaia_dream":
                case "playmax_2":
                case "ninvento_cube":
                case "microbox_clasica":
                    return 6;
                case "microbox_360":
                case "playmax_3":
                case "ninvento_vii":
                    return 7;
                case "ninvento_vii_u":
                case "playmax_4":
                case "microbox_one":
                case "ninvento_switch":
                    return 8;
                case "playmax_5":
                case "microbox_series":
                case "ninvento_switch_2":
                    return 9;
            }

            int ano = consola.anoLanzamiento > 0 ? consola.anoLanzamiento : 2000;
            if (ano <= 1998) return 5;
            if (ano <= 2004) return 6;
            if (ano <= 2011) return 7;
            if (ano <= 2019) return 8;
            if (ano <= 2026) return 9;
            return 10;
        }

        public static int ObtenerGeneracionMaximaSoportada(int nivelSoporteConsolas) => Mathf.Clamp(nivelSoporteConsolas, 1, 5) switch
        {
            1 => 6,
            2 => 7,
            3 => 8,
            4 => 9,
            _ => 10
        };

        public static int ObtenerAnoMinimoDesbloqueoModulo(ModuloMotorPropio modulo, int nivelObjetivo)
        {
            if (modulo == ModuloMotorPropio.SoporteConsolas)
            {
                return nivelObjetivo switch
                {
                    2 => 2005, // Gen 7 (360 / PM3 / Vii)
                    3 => 2012, // Gen 8 (PM4 / MB One / Switch / Móviles)
                    4 => 2019, // Gen 9 (PM5 / MB Series / Switch 2)
                    5 => 2023, // Cross-Gen Pro / Post-2026
                    _ => 2000
                };
            }

            if (modulo == ModuloMotorPropio.PotenciaGrafica)
            {
                return nivelObjetivo switch
                {
                    3 => 2004,
                    4 => 2011,
                    5 => 2019,
                    _ => 2000
                };
            }

            if (modulo == ModuloMotorPropio.TecnologiasSistemas)
            {
                return nivelObjetivo switch
                {
                    3 => 2005,
                    4 => 2012,
                    5 => 2018,
                    _ => 2000
                };
            }

            return 2000;
        }

        public static void ObtenerCostoMejoraModulo(ModuloMotorPropio modulo, int nivelActual, out int costoPTS, out long costoUSD)
        {
            int siguiente = Mathf.Clamp(nivelActual + 1, 2, 5);
            float multModulo = modulo switch
            {
                ModuloMotorPropio.PotenciaGrafica => 1.15f,
                ModuloMotorPropio.SoporteConsolas => 1.10f,
                ModuloMotorPropio.TecnologiasSistemas => 1.05f,
                _ => 1.00f
            };

            int basePts = siguiente switch
            {
                2 => 25,
                3 => 45,
                4 => 75,
                _ => 110
            };

            long baseUsd = siguiente switch
            {
                2 => 600_000L,
                3 => 1_500_000L,
                4 => 3_500_000L,
                _ => 7_500_000L
            };

            costoPTS = Mathf.RoundToInt(basePts * multModulo);
            costoUSD = (long)(Math.Round((baseUsd * multModulo) / 50_000d) * 50_000d);
        }

        public static string ObtenerNombreModulo(ModuloMotorPropio modulo) => modulo switch
        {
            ModuloMotorPropio.PotenciaGrafica => "1. Potencia Gráfica",
            ModuloMotorPropio.OptimizacionEstabilidad => "2. Optimización y Estabilidad",
            ModuloMotorPropio.TecnologiasSistemas => "3. Tecnologías (Audio, Física e IA)",
            ModuloMotorPropio.SoporteConsolas => "4. Soporte de Consolas (SDK)",
            ModuloMotorPropio.ProductividadHerramientas => "5. Productividad y Herramientas",
            _ => "Módulo"
        };

        public static string ObtenerDescripcionNivelModulo(ModuloMotorPropio modulo, int nivel)
        {
            int n = Mathf.Clamp(nivel, 1, 5);
            return modulo switch
            {
                ModuloMotorPropio.PotenciaGrafica => n switch
                {
                    1 => "Tope gráfico 42/100 • Shaders básicos (2D / 3D inicial).",
                    2 => "Tope gráfico 58/100 • Iluminación dinámica y texturas medias.",
                    3 => "Tope gráfico 74/100 • Sombras HD y efectos complejos.",
                    4 => "Tope gráfico 89/100 • Render moderno (excluye consolas Gen 5–6 débiles).",
                    _ => "Tope gráfico 100/100 • Ray Tracing y geometría Next-Gen (solo hardware ≥54)."
                },
                ModuloMotorPropio.OptimizacionEstabilidad => n switch
                {
                    1 => "Motor v1.0 inmaduro: +35% bugs en desarrollo.",
                    2 => "Arquitectura estable: generación normal de bugs (0%).",
                    3 => "Perfilador integrado: -15% bugs y -5% carga en hardware.",
                    4 => "Compilación avanzada: -30% bugs y -10% carga en hardware.",
                    _ => "Ingeniería élite: -45% bugs y -15% carga en hardware."
                },
                ModuloMotorPropio.TecnologiasSistemas => n switch
                {
                    1 => "Audio Estéreo y física simple (+0% bono Tecnología).",
                    2 => "Soporta Surround 5.1 y física media (+8% bono Tecnología).",
                    3 => "Soporta Audio 3D y sistemas modernos (+16% bono Tecnología).",
                    4 => "Física avanzada, IA reactiva y acústica dinámica (+26% Tecnología).",
                    _ => "Suite completa 2020–2026: Audio Atmos, IA y física élite (+38% Tecnología)."
                },
                ModuloMotorPropio.SoporteConsolas => n switch
                {
                    1 => "Gen 5–6: PC + PlayMax 1/2, N64, Cube, Microbox Clásica, Dream.",
                    2 => "Hasta Gen 7: + PlayMax 3, Microbox 360, Ninvento Vii.",
                    3 => "Hasta Gen 8 + Móviles: + PlayMax 4, MB One, Switch, Vii U, iOS/Android.",
                    4 => "Hasta Gen 9: + PlayMax 5, Microbox Series, Switch 2 (-15% porteo).",
                    _ => "Cross-Gen Pro: Todas las consolas Next-Gen/futuras (-40% semanas de porteo)."
                },
                ModuloMotorPropio.ProductividadHerramientas => n switch
                {
                    1 => "Herramientas básicas (0% ahorro de tiempo).",
                    2 => "Editores visuales (-5% semanas totales y +atractivo externo).",
                    3 => "Pipeline modular (-11% semanas totales y mayor adopción).",
                    4 => "Automatización y assets (-18% semanas totales, muy codiciado).",
                    _ => "Suite AAA ultrarrápida (-25% semanas totales, máximo atractivo)."
                },
                _ => ""
            };
        }

        public static string ObtenerEtiquetaSoporteConsolas(int nivelConsolas, int nivelPotencia)
        {
            string gen = Mathf.Clamp(nivelConsolas, 1, 5) switch
            {
                1 => "PC + Gen 5–6",
                2 => "PC + Hasta Gen 7",
                3 => "PC + Móvil + Hasta Gen 8",
                4 => "PC + Móvil + Hasta Gen 9",
                _ => "Cross-Gen Pro (Gen 9+)"
            };
            int minHw = ObtenerPotenciaMinimaHardwarePorMotor(nivelPotencia);
            return minHw > 0 ? $"{gen} (req. HW ≥{minHw})" : gen;
        }

        // =====================================================================
        // VALIDACIÓN DE COMPATIBILIDAD MOTOR <-> CONSOLA / MÓVIL
        // =====================================================================

        public static bool EsConsolaCompatibleConMotor(
            int nivelSoporteConsolas,
            int nivelPotenciaGrafica,
            DatosConsola consola,
            out string motivoIncompatibilidad)
        {
            motivoIncompatibilidad = "";
            if (consola == null) return true;

            int genConsola = ObtenerGeneracionConsola(consola);
            int genMaxMotor = ObtenerGeneracionMaximaSoportada(nivelSoporteConsolas);
            if (genConsola > genMaxMotor)
            {
                motivoIncompatibilidad = $"Incompatible por motor: requiere SDK Gen {genConsola} (motor soporta hasta Gen {genMaxMotor}).";
                return false;
            }

            int minPotenciaReq = ObtenerPotenciaMinimaHardwarePorMotor(nivelPotenciaGrafica);
            int potConsola = consola.PotenciaGraficaEfectiva;
            if (minPotenciaReq > 0 && potConsola < minPotenciaReq)
            {
                motivoIncompatibilidad = $"Incompatible por potencia del motor: {consola.nombreConsola} ({potConsola}) no soporta motor Nv.{nivelPotenciaGrafica} (mín. {minPotenciaReq}).";
                return false;
            }

            return true;
        }

        public static bool EsMovilCompatibleConMotor(int nivelSoporteConsolas, out string motivoIncompatibilidad)
        {
            motivoIncompatibilidad = "";
            if (Mathf.Clamp(nivelSoporteConsolas, 1, 5) < 3)
            {
                motivoIncompatibilidad = "El motor seleccionado no incluye SDK para móviles (requiere Soporte Consolas Nv. 3+).";
                return false;
            }
            return true;
        }

        public static bool EvaluarCompatibilidadConsolaConProyecto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            DatosConsola consola,
            out string motivoIncompatibilidad)
        {
            motivoIncompatibilidad = "";
            if (proyecto == null || consola == null || string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                return true;
            }

            int nivCons = Mathf.Clamp(proyecto.nivelConsolasMotor > 0 ? proyecto.nivelConsolasMotor : 1, 1, 5);
            int nivPot = Mathf.Clamp(proyecto.nivelPotenciaMotor > 0 ? proyecto.nivelPotenciaMotor : 1, 1, 5);
            return EsConsolaCompatibleConMotor(nivCons, nivPot, consola, out motivoIncompatibilidad);
        }

        public static bool EvaluarCompatibilidadMovilConProyecto(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            out string motivoIncompatibilidad)
        {
            motivoIncompatibilidad = "";
            if (proyecto == null || string.IsNullOrWhiteSpace(proyecto.idMotorGrafico))
            {
                return true;
            }
            int nivCons = Mathf.Clamp(proyecto.nivelConsolasMotor > 0 ? proyecto.nivelConsolasMotor : 1, 1, 5);
            return EsMovilCompatibleConMotor(nivCons, out motivoIncompatibilidad);
        }

        // =====================================================================
        // CATÁLOGO HISTÓRICO DE MOTORES DE TERCEROS (1998–2026)
        // =====================================================================

        private static void AsegurarCatalogo()
        {
            if (_catalogoTerceros != null && _catalogoTerceros.Count > 0) return;

            _catalogoTerceros = new List<DatosMotorGrafico>
            {
                // --- CLÁSICOS ACTIVOS EN EL AÑO 2000 (SALIDOS EN 1998–1999) ---
                CrearMotorTercero("renderforge_98", "RenderForge 2.0", "CriterionForge", "v2.0",
                    "Motor multiplataforma ligero de fines de los 90. Muy popular para proyectos Indie y AA iniciales.",
                    1998, 2006, 1, 2, 1, 1, 2, ModeloLicenciaMotor.TarifaFija, 60_000L, 0f),

                CrearMotorTercero("pixelcraft_2d", "PixelCraft 2D", "OpenSprite Collective", "v1.4",
                    "Motor abierto ideal para juegos 2D estilizados y pixel art. Muy estable y sin costos de licencia.",
                    1999, 2013, 1, 4, 1, 2, 3, ModeloLicenciaMotor.Gratis, 0L, 0f),

                CrearMotorTercero("unrealist_1", "Unrealist 1.5", "EpicForge Tech", "v1.5",
                    "Pionero 3D de finales de los 90 con gran iluminación para su era y pago accesible por regalías.",
                    1998, 2004, 2, 2, 2, 1, 2, ModeloLicenciaMotor.RegaliaVentas, 0L, 6f),

                CrearMotorTercero("quakecore_3", "QuakeCore III", "IdTech Lab", "v3.0",
                    "Referente técnico en FPS y acción rápida de los 2000. Excelente rendimiento en PC y Gen 6.",
                    1999, 2007, 2, 3, 2, 1, 2, ModeloLicenciaMotor.TarifaFija, 180_000L, 0f),

                // --- ERA 2002–2010 (SALTO A GEN 7 Y FÍSICA MODERNA) ---
                CrearMotorTercero("unrealist_2", "Unrealist 2", "EpicForge Tech", "v2.5",
                    "Evolución sólida para Gen 6 y transición a Gen 7, con editor flexible y buena comunidad.",
                    2002, 2009, 2, 3, 2, 2, 3, ModeloLicenciaMotor.Hibrido, 120_000L, 5f),

                CrearMotorTercero("sourceline_1", "SourceLine", "ValveCore", "v1.0",
                    "Célebre por su física reactiva, animaciones faciales y gran optimización en PC y Gen 7.",
                    2004, 2015, 3, 4, 3, 2, 3, ModeloLicenciaMotor.TarifaFija, 450_000L, 0f),

                CrearMotorTercero("unityx_1", "Unityx Indie", "Unityx Corp", "v2.0",
                    "Motor multiplataforma ágil que democratizó el desarrollo Indie, consolas y primeros móviles.",
                    2005, 2014, 2, 3, 2, 3, 4, ModeloLicenciaMotor.RegaliaVentas, 0L, 4f),

                CrearMotorTercero("unrealist_3", "Unrealist 3", "EpicForge Tech", "v3.0",
                    "El estándar dominante de la generación HD (Gen 7). Potente, productivo y versátil.",
                    2006, 2016, 3, 3, 3, 2, 4, ModeloLicenciaMotor.Hibrido, 350_000L, 5f),

                CrearMotorTercero("crytech_2", "CryTech 2", "CryNova Labs", "v2.0",
                    "Bestia gráfica adelantada a su época. Exige hardware potente y deja atrás consolas antiguas.",
                    2007, 2015, 4, 2, 4, 2, 2, ModeloLicenciaMotor.TarifaFija, 1_200_000L, 0f),

                // --- ERA 2011–2019 (GEN 8, PBR Y MUNDOS ABIERTOS) ---
                CrearMotorTercero("frostcore_2", "FrostCore 2", "NordicEngine", "v2.0",
                    "Motor AAA especializado en destrucción de escenarios, audio bélico y mundos grandes.",
                    2011, 2019, 4, 3, 4, 3, 3, ModeloLicenciaMotor.TarifaFija, 1_800_000L, 0f),

                CrearMotorTercero("unrealist_4", "Unrealist 4", "EpicForge Tech", "v4.27",
                    "Revolucionó la industria con PBR, blueprints y regalías accesibles para estudios de todo tamaño.",
                    2014, 2024, 4, 4, 4, 3, 4, ModeloLicenciaMotor.RegaliaVentas, 0L, 5f),

                CrearMotorTercero("unityx_pro", "Unityx Pro", "Unityx Corp", "v2022",
                    "Suite multiplataforma líder en productividad: PC, móviles y consolas hasta Gen 9.",
                    2014, 0, 3, 4, 4, 4, 5, ModeloLicenciaMotor.RegaliaVentas, 0L, 4f),

                CrearMotorTercero("godot_open", "GodotOpen", "Godot Foundation", "v4.3",
                    "Motor 100% gratuito y código abierto. Ligero, rápido de iterar y sin regalías.",
                    2015, 0, 3, 4, 3, 3, 4, ModeloLicenciaMotor.Gratis, 0L, 0f),

                CrearMotorTercero("prism_engine", "PrismEngine", "DecimaWorks", "v2.0",
                    "Ingeniería AAA de altísima optimización para mundos abiertos detallados en Gen 8 y Gen 9.",
                    2016, 0, 4, 5, 4, 4, 3, ModeloLicenciaMotor.TarifaFija, 3_200_000L, 0f),

                CrearMotorTercero("neoreach_engine", "NeoReach Engine", "CapCore Tech", "v3.0",
                    "Fotorrealismo fluido con excelente estabilidad y herramientas rápidas de audio y render.",
                    2017, 0, 4, 5, 5, 4, 4, ModeloLicenciaMotor.TarifaFija, 2_600_000L, 0f),

                // --- ERA 2020–2026 (GEN 9, RAY TRACING Y GEOMETRÍA VIRTUALIZADA) ---
                CrearMotorTercero("frostcore_next", "FrostCore Next", "NordicEngine", "v4.0",
                    "Arquitectura puramente Next-Gen con físicas y destrucción extrema. Incompatible con hardware viejo.",
                    2020, 0, 5, 3, 5, 4, 3, ModeloLicenciaMotor.TarifaFija, 4_500_000L, 0f),

                CrearMotorTercero("unrealist_5", "Unrealist 5", "EpicForge Tech", "v5.4",
                    "Iluminación global dinámica y geometría virtualizada. Solo consolas modernas y PC potente.",
                    2022, 0, 5, 4, 5, 5, 5, ModeloLicenciaMotor.RegaliaVentas, 0L, 5f),

                CrearMotorTercero("aetherx_engine", "AetherX Engine", "AetherTech Labs", "v1.2",
                    "Motor de vanguardia 2024+ con optimización élite, Ray Tracing completo y soporte Cross-Gen Pro.",
                    2024, 0, 5, 5, 5, 5, 5, ModeloLicenciaMotor.Hibrido, 1_500_000L, 4f)
            };
        }

        private static DatosMotorGrafico CrearMotorTercero(
            string id, string nombre, string creador, string version, string desc,
            int anoLanzamiento, int anoObsolescencia,
            int pot, int opt, int tech, int cons, int prod,
            ModeloLicenciaMotor licencia, long costoFijo, float regalia)
        {
            return new DatosMotorGrafico
            {
                idMotor = id,
                nombre = nombre,
                creador = creador,
                versionTexto = version,
                descripcion = desc,
                esMotorPropio = false,
                anoLanzamiento = anoLanzamiento,
                anoObsolescencia = anoObsolescencia,
                nivelPotenciaGrafica = pot,
                nivelOptimizacion = opt,
                nivelTecnologias = tech,
                nivelSoporteConsolas = cons,
                nivelProductividad = prod,
                modeloLicencia = licencia,
                costoLicenciaFijaUSD = costoFijo,
                porcentajeRegaliaVentas = regalia
            };
        }

        /// <summary>
        /// Devuelve todos los motores de terceros ya lanzados en `anoActual`,
        /// ordenados estrictamente: VIGENTES primero (más modernos/potentes arriba) y OBSOLETOS al final.
        /// </summary>
        public static List<DatosMotorGrafico> ObtenerMotoresTercerosOrdenados(int anoActual)
        {
            AsegurarCatalogo();
            var vigentes = new List<DatosMotorGrafico>();
            var obsoletos = new List<DatosMotorGrafico>();

            for (int i = 0; i < _catalogoTerceros.Count; i++)
            {
                DatosMotorGrafico m = _catalogoTerceros[i];
                if (m == null || !m.EstaDisponibleEnAno(anoActual)) continue;
                if (m.EstaObsoletoEnAno(anoActual)) obsoletos.Add(m);
                else vigentes.Add(m);
            }

            // Vigentes: los más nuevos y capaces arriba
            vigentes.Sort((a, b) =>
            {
                int cmpAno = b.anoLanzamiento.CompareTo(a.anoLanzamiento);
                if (cmpAno != 0) return cmpAno;
                return b.nivelPotenciaGrafica.CompareTo(a.nivelPotenciaGrafica);
            });

            // Obsoletos: los que recién caducaron arriba de los más antiguos
            obsoletos.Sort((a, b) => b.anoObsolescencia.CompareTo(a.anoObsolescencia));

            var resultado = new List<DatosMotorGrafico>(vigentes.Count + obsoletos.Count);
            resultado.AddRange(vigentes);
            resultado.AddRange(obsoletos);
            return resultado;
        }

        public static DatosMotorGrafico ObtenerMotorTerceroPorId(string idMotor)
        {
            AsegurarCatalogo();
            if (string.IsNullOrWhiteSpace(idMotor)) return null;
            for (int i = 0; i < _catalogoTerceros.Count; i++)
            {
                if (string.Equals(_catalogoTerceros[i].idMotor, idMotor, StringComparison.OrdinalIgnoreCase))
                {
                    return _catalogoTerceros[i];
                }
            }
            return null;
        }

        public static DatosMotorGrafico ObtenerMotorPorDefectoEnAno(int anoActual)
        {
            List<DatosMotorGrafico> ordenados = ObtenerMotoresTercerosOrdenados(anoActual);
            if (ordenados.Count > 0) return ordenados[0];
            AsegurarCatalogo();
            return _catalogoTerceros[0];
        }

        /// <summary>
        /// Convierte el Motor Propio actual en un DatosMotorGrafico listo para usarse en un proyecto.
        /// </summary>
        public DatosMotorGrafico ConstruirDatosMotorPropioActual()
        {
            DatosMotorPropio mp = MotorPropio;
            string nombreEstudio = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName
                : "Tu Estudio";

            int anoObs = mp.anoUltimaActualizacion + AnosObsolescenciaMotorPropio;
            return new DatosMotorGrafico
            {
                idMotor = IdMotorPropio,
                nombre = string.IsNullOrWhiteSpace(mp.nombreMotor) ? $"{nombreEstudio} Engine" : mp.nombreMotor.Trim(),
                creador = nombreEstudio,
                versionTexto = mp.VersionFormateada,
                descripcion = $"Motor propietario de {nombreEstudio} ({mp.VersionFormateada}). Sin regalías y 100% personalizable.",
                esMotorPropio = true,
                anoLanzamiento = mp.anoCreacion,
                anoObsolescencia = anoObs,
                nivelPotenciaGrafica = Mathf.Clamp(mp.nivelPotenciaGrafica, 1, 5),
                nivelOptimizacion = Mathf.Clamp(mp.nivelOptimizacion, 1, 5),
                nivelTecnologias = Mathf.Clamp(mp.nivelTecnologias, 1, 5),
                nivelSoporteConsolas = Mathf.Clamp(mp.nivelSoporteConsolas, 1, 5),
                nivelProductividad = Mathf.Clamp(mp.nivelProductividad, 1, 5),
                modeloLicencia = ModeloLicenciaMotor.Gratis,
                costoLicenciaFijaUSD = 0L,
                porcentajeRegaliaVentas = 0f
            };
        }

        // =====================================================================
        // CREACIÓN, ACTUALIZACIÓN MODULAR Y LICENCIAMIENTO DEL MOTOR PROPIO
        // =====================================================================

        public bool PuedeCrearMotorPropio(out string motivoBloqueo)
        {
            ResolverReferencias();
            motivoBloqueo = "";
            if (MotorPropio.creado)
            {
                motivoBloqueo = "Ya cuentas con tu propio motor gráfico.";
                return false;
            }
            if (studioHudController != null)
            {
                if (studioHudController.CurrentResearchPoints < CostoCrearMotorPropioPTS)
                {
                    motivoBloqueo = $"Necesitas {CostoCrearMotorPropioPTS} PTS (tienes {studioHudController.CurrentResearchPoints} PTS).";
                    return false;
                }
                if (studioHudController.CurrentMoneyMxn < CostoCrearMotorPropioUSD)
                {
                    motivoBloqueo = $"Necesitas ${CostoCrearMotorPropioUSD:N0} USD (tienes ${studioHudController.CurrentMoneyMxn:N0} USD).";
                    return false;
                }
            }
            return true;
        }

        public bool CrearMotorPropio(string nombrePersonalizado, out string mensaje)
        {
            ResolverReferencias();
            if (!PuedeCrearMotorPropio(out string motivo))
            {
                mensaje = motivo;
                return false;
            }

            if (studioHudController != null)
            {
                if (!studioHudController.TrySpendResearchPoints(CostoCrearMotorPropioPTS))
                {
                    mensaje = $"No hay suficientes puntos de investigación ({CostoCrearMotorPropioPTS} PTS).";
                    return false;
                }
                if (!studioHudController.TrySpendMoney(CostoCrearMotorPropioUSD))
                {
                    studioHudController.SumarPuntosInvestigacion(CostoCrearMotorPropioPTS);
                    mensaje = $"Fondos insuficientes (${CostoCrearMotorPropioUSD:N0} USD).";
                    return false;
                }
            }

            string nombreEstudio = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                ? studioHudController.CompanyName
                : "NovaByte";
            string nombreFinal = string.IsNullOrWhiteSpace(nombrePersonalizado)
                ? $"{nombreEstudio} Engine"
                : nombrePersonalizado.Trim();
            if (nombreFinal.Length > 28) nombreFinal = nombreFinal.Substring(0, 28).Trim();

            int ano = AnoActualJuego;
            FechaCalendario fecha = FechaActualJuego;

            motorPropio = new DatosMotorPropio
            {
                creado = true,
                nombreMotor = nombreFinal,
                versionMayor = 1,
                versionMenor = 0,
                anoCreacion = ano,
                anoUltimaActualizacion = ano,
                nivelPotenciaGrafica = 1,
                nivelOptimizacion = 1,
                nivelTecnologias = 1,
                nivelSoporteConsolas = 1,
                nivelProductividad = 1,
                licenciamientoHabilitado = false,
                modalidadCobro = ModalidadCobroMotorPropio.RegaliaPorCopia,
                tarifaFijaProyectoUSD = 350_000L,
                porcentajeRegaliaTerceros = 10f,
                ultimoMesSimuladoCalendario = ano * 12 + fecha.mes
            };

            if (anunciosManager != null)
            {
                anunciosManager.EmitirAnuncioPersonalizado(
                    $"motor_propio_creado_{ano}_{fecha.mes}",
                    "MOTOR GRÁFICO PROPIO",
                    $"{nombreEstudio} estrena su motor {nombreFinal}",
                    $"{nombreEstudio} ha presentado oficialmente su propio motor gráfico: {nombreFinal} v1.0. La industria sigue de cerca su evolución técnica.",
                    nombreEstudio,
                    nombreFinal,
                    fecha);
            }

            mensaje = $"¡Motor '{nombreFinal} v1.0' creado con éxito! Ahora puedes mejorarlo por módulos o iniciar un juego con él.";
            OnMotorPropioActualizado?.Invoke(motorPropio);
            return true;
        }

        public bool PuedeMejorarModulo(ModuloMotorPropio modulo, out string motivoBloqueo, out int costoPTS, out long costoUSD)
        {
            ResolverReferencias();
            motivoBloqueo = "";
            costoPTS = 0;
            costoUSD = 0L;

            if (!MotorPropio.creado)
            {
                motivoBloqueo = "Primero debes crear tu propio motor gráfico.";
                return false;
            }

            int nivelActual = MotorPropio.ObtenerNivelModulo(modulo);
            if (nivelActual >= 5)
            {
                motivoBloqueo = "Módulo al nivel máximo (Nv. 5).";
                return false;
            }

            int nivelSiguiente = nivelActual + 1;
            int anoMin = ObtenerAnoMinimoDesbloqueoModulo(modulo, nivelSiguiente);
            int anoActual = AnoActualJuego;
            if (anoActual < anoMin)
            {
                motivoBloqueo = $"Disponible a partir del año {anoMin}.";
                return false;
            }

            ObtenerCostoMejoraModulo(modulo, nivelActual, out costoPTS, out costoUSD);

            if (studioHudController != null)
            {
                if (studioHudController.CurrentResearchPoints < costoPTS)
                {
                    motivoBloqueo = $"Faltan PTS ({studioHudController.CurrentResearchPoints}/{costoPTS}).";
                    return false;
                }
                if (studioHudController.CurrentMoneyMxn < costoUSD)
                {
                    motivoBloqueo = $"Faltan USD (${costoUSD:N0}).";
                    return false;
                }
            }

            return true;
        }

        public bool MejorarModuloMotorPropio(ModuloMotorPropio modulo, out string mensaje)
        {
            if (!PuedeMejorarModulo(modulo, out string motivo, out int costoPTS, out long costoUSD))
            {
                mensaje = motivo;
                return false;
            }

            if (studioHudController != null)
            {
                if (!studioHudController.TrySpendResearchPoints(costoPTS))
                {
                    mensaje = $"No tienes {costoPTS} PTS disponibles.";
                    return false;
                }
                if (!studioHudController.TrySpendMoney(costoUSD))
                {
                    studioHudController.SumarPuntosInvestigacion(costoPTS);
                    mensaje = $"No tienes ${costoUSD:N0} USD disponibles.";
                    return false;
                }
            }

            int nuevoNivel = MotorPropio.ObtenerNivelModulo(modulo) + 1;
            MotorPropio.EstablecerNivelModulo(modulo, nuevoNivel);

            // Subir versión y reiniciar contador de vigencia
            if (modulo == ModuloMotorPropio.PotenciaGrafica || modulo == ModuloMotorPropio.SoporteConsolas)
            {
                MotorPropio.versionMayor++;
                MotorPropio.versionMenor = 0;
            }
            else
            {
                MotorPropio.versionMenor++;
                if (MotorPropio.versionMenor >= 5)
                {
                    MotorPropio.versionMayor++;
                    MotorPropio.versionMenor = 0;
                }
            }

            MotorPropio.anoUltimaActualizacion = AnoActualJuego;
            mensaje = $"{ObtenerNombreModulo(modulo)} subió a Nivel {nuevoNivel} ({MotorPropio.VersionFormateada}). ¡Vigencia renovada!";
            OnMotorPropioActualizado?.Invoke(MotorPropio);
            return true;
        }

        public void ConfigurarLicenciamientoTerceros(bool habilitado, ModalidadCobroMotorPropio modalidad, long tarifaFijaUSD, float regaliaPorcentaje)
        {
            if (!MotorPropio.creado) return;
            MotorPropio.licenciamientoHabilitado = habilitado;
            MotorPropio.modalidadCobro = modalidad;
            MotorPropio.tarifaFijaProyectoUSD = Math.Max(50_000L, tarifaFijaUSD);
            MotorPropio.porcentajeRegaliaTerceros = Mathf.Clamp(regaliaPorcentaje, 5f, 30f);
            OnMotorPropioActualizado?.Invoke(MotorPropio);
        }

        /// <summary>
        /// Calcula la barra de Atractivo / Adopción (0–100) del motor propio para licenciar a otros estudios.
        /// </summary>
        public ResumenAtractivoMotorPropio EvaluarAtractivoMotorPropio(int anoActual)
        {
            var res = new ResumenAtractivoMotorPropio();
            if (!MotorPropio.creado)
            {
                res.puntajeTotal0100 = 0f;
                res.estadoVigencia = "SIN MOTOR";
                res.etiquetaDemanda = "No creado";
                res.detalleFactores = "Crea tu motor propio para empezar a licenciarlo.";
                return res;
            }

            int anosSinAct = Mathf.Max(0, anoActual - MotorPropio.anoUltimaActualizacion);
            res.anosSinActualizar = anosSinAct;
            res.estaObsoleto = anosSinAct >= AnosObsolescenciaMotorPropio;
            res.estaDesactualizado = !res.estaObsoleto && anosSinAct >= AnosVigenciaMotorPropio;
            res.estadoVigencia = res.estaObsoleto
                ? $"OBSOLETO ({anosSinAct} años sin actualizar)"
                : (res.estaDesactualizado ? $"DESACTUALIZADO ({anosSinAct} años)" : "VIGENTE");

            // 1. Nivel técnico esperado para el año (0..45 pts)
            float nivelEsperadoAno = Mathf.Lerp(1.4f, 4.6f, Mathf.InverseLerp(2000f, 2026f, anoActual));
            float ratioTech = MotorPropio.PromedioNiveles / Mathf.Max(1f, nivelEsperadoAno);
            float ptsTech = Mathf.Clamp(ratioTech * 34f, 6f, 45f);

            // 2. Vigencia (0..22 pts)
            float ptsVigencia = res.estaObsoleto ? 2f : (res.estaDesactualizado ? 11f : 22f);

            // 3. Competitividad de precio / regalía (0..23 pts)
            float ptsPrecio;
            if (MotorPropio.modalidadCobro == ModalidadCobroMotorPropio.RegaliaPorCopia)
            {
                // 5% = 23 pts, 10% = 19 pts, 15% = 15 pts, 20% = 11 pts, 25% = 7 pts, 30% = 4 pts
                ptsPrecio = Mathf.Lerp(23f, 4f, Mathf.InverseLerp(5f, 30f, MotorPropio.porcentajeRegaliaTerceros));
            }
            else
            {
                // Tarifa fija más alta reduce atractivo pero da pagos fuertes
                ptsPrecio = Mathf.Lerp(22f, 5f, Mathf.InverseLerp(150_000f, 3_000_000f, MotorPropio.tarifaFijaProyectoUSD));
            }

            // 4. Reputación / Fans del estudio (0..10 pts)
            long fans = studioHudController != null ? studioHudController.FansTotalesEstudio : 0L;
            float ptsFans = Mathf.Clamp((float)Math.Log10(Math.Max(100L, fans)) * 1.45f, 1f, 10f);

            float total = Mathf.Clamp(ptsTech + ptsVigencia + ptsPrecio + ptsFans, 0f, 100f);
            if (res.estaObsoleto) total = Mathf.Min(total, 18f);

            res.puntajeTotal0100 = total;
            res.etiquetaDemanda = total >= 78f ? "Muy Alta"
                : (total >= 58f ? "Alta"
                : (total >= 38f ? "Moderada"
                : (total >= 20f ? "Baja" : "Nula / Obsoleto")));

            res.detalleFactores = $"Tecnología {ptsTech:0}/45 • Vigencia {ptsVigencia:0}/22 • Precio {ptsPrecio:0}/23 • Reputación {ptsFans:0}/10";
            return res;
        }

        // =====================================================================
        // SIMULACIÓN MENSUAL DE ESTUDIOS EXTERNOS USANDO TU MOTOR PROPIO
        // =====================================================================

        private void HandleDateChanged(int day, int month, int year)
        {
            if (!MotorPropio.creado || !MotorPropio.licenciamientoHabilitado) return;
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy) return;

            int indiceMes = year * 12 + month;
            if (MotorPropio.ultimoMesSimuladoCalendario <= 0)
            {
                MotorPropio.ultimoMesSimuladoCalendario = indiceMes;
                return;
            }

            if (indiceMes <= MotorPropio.ultimoMesSimuladoCalendario) return;

            MotorPropio.ultimoMesSimuladoCalendario = indiceMes;
            SimularMesLicenciamientoTerceros(new FechaCalendario(day, month, year));
        }

        private void SimularMesLicenciamientoTerceros(FechaCalendario fecha)
        {
            ResumenAtractivoMotorPropio atractivo = EvaluarAtractivoMotorPropio(fecha.ano);
            if (atractivo.estaObsoleto || atractivo.puntajeTotal0100 < 15f)
            {
                MotorPropio.ingresosUltimoMesLicenciasUSD = 0L;
                MotorPropio.estudiosLicenciatariosActivos = Mathf.Max(0, MotorPropio.estudiosLicenciatariosActivos - 1);
                OnMotorPropioActualizado?.Invoke(MotorPropio);
                return;
            }

            // Estimar cuántos estudios activos adoptan el motor este mes
            int objetivoEstudios = Mathf.Clamp(Mathf.RoundToInt((atractivo.puntajeTotal0100 / 100f) * 14f), 1, 16);
            if (MotorPropio.estudiosLicenciatariosActivos < objetivoEstudios) MotorPropio.estudiosLicenciatariosActivos++;
            else if (MotorPropio.estudiosLicenciatariosActivos > objetivoEstudios) MotorPropio.estudiosLicenciatariosActivos--;

            // Probabilidad de que un estudio cierre licencia / estrene juego este mes (28%..88%)
            float probEvento = Mathf.Lerp(0.28f, 0.88f, atractivo.puntajeTotal0100 / 100f);
            if (UnityEngine.Random.value > probEvento)
            {
                MotorPropio.ingresosUltimoMesLicenciasUSD = 0L;
                OnMotorPropioActualizado?.Invoke(MotorPropio);
                return;
            }

            int cantidadEventos = atractivo.puntajeTotal0100 >= 75f && UnityEngine.Random.value < 0.35f ? 2 : 1;
            long totalMesUSD = 0L;

            for (int e = 0; e < cantidadEventos; e++)
            {
                string estudio = EstudiosExternosFicticios[UnityEngine.Random.Range(0, EstudiosExternosFicticios.Length)];
                string titulo = $"{PrefijosTitulosExternos[UnityEngine.Random.Range(0, PrefijosTitulosExternos.Length)]} {SufijosTitulosExternos[UnityEngine.Random.Range(0, SufijosTitulosExternos.Length)]}";
                string consola = ElegirConsolaCompatibleAleatoria(fecha);

                long ingresoEvento;
                string detalle;

                if (MotorPropio.modalidadCobro == ModalidadCobroMotorPropio.TarifaFijaPorProyecto)
                {
                    ingresoEvento = MotorPropio.tarifaFijaProyectoUSD;
                    detalle = $"Licencia fija ({MotorPropio.VersionFormateada})";
                }
                else
                {
                    // Copias vendidas estimadas según era y calidad del motor
                    float factorEra = Mathf.Lerp(1.0f, 3.6f, Mathf.InverseLerp(2000f, 2026f, fecha.ano));
                    long copias = (long)Math.Round(UnityEngine.Random.Range(120_000f, 520_000f) * factorEra * (0.75f + (MotorPropio.PromedioNiveles * 0.14f)));
                    float precioJuego = Mathf.Lerp(35f, 70f, Mathf.InverseLerp(2000f, 2026f, fecha.ano));
                    double bruto = copias * (double)precioJuego;
                    ingresoEvento = (long)Math.Round(bruto * (MotorPropio.porcentajeRegaliaTerceros / 100.0));
                    detalle = $"{MotorPropio.porcentajeRegaliaTerceros:0.#}% regalías ({SistemaHype.FormatearFansCorto(copias)} copias)";
                }

                totalMesUSD += ingresoEvento;
                MotorPropio.juegosTercerosCreados++;
                MotorPropio.ingresosTotalesLicenciasUSD += ingresoEvento;

                RegistroAdopcionMotor reg = new RegistroAdopcionMotor
                {
                    nombreEstudio = estudio,
                    nombreJuego = titulo,
                    consolaObjetivo = consola,
                    ingresoUSD = ingresoEvento,
                    detalleCobro = detalle,
                    fecha = fecha
                };

                if (MotorPropio.historialAdopciones == null) MotorPropio.historialAdopciones = new List<RegistroAdopcionMotor>();
                MotorPropio.historialAdopciones.Insert(0, reg);
                if (MotorPropio.historialAdopciones.Count > 12)
                {
                    MotorPropio.historialAdopciones.RemoveRange(12, MotorPropio.historialAdopciones.Count - 12);
                }

                // Emitir noticia ocasional para que el mundo se sienta vivo (sin saturar)
                if (anunciosManager != null && (MotorPropio.juegosTercerosCreados == 1 || MotorPropio.juegosTercerosCreados % 4 == 0))
                {
                    string idAnuncio = $"motor_adopcion_{MotorPropio.juegosTercerosCreados}_{fecha.ano}_{fecha.mes}";
                    anunciosManager.EmitirAnuncioPersonalizado(
                        idAnuncio,
                        "LICENCIA DE MOTOR GRÁFICO",
                        $"{estudio} adopta {MotorPropio.nombreMotor}",
                        $"{estudio} desarrolló '{titulo}' para {consola} usando tu motor {MotorPropio.nombreMotor} ({MotorPropio.VersionFormateada}), generando ${ingresoEvento:N0} USD en licencias.",
                        estudio,
                        titulo,
                        fecha);
                }

                OnLicenciaTerceroCobrada?.Invoke(reg);
            }

            MotorPropio.ingresosUltimoMesLicenciasUSD = totalMesUSD;
            if (studioHudController != null && totalMesUSD > 0L)
            {
                studioHudController.SumarDinero(totalMesUSD);
            }

            OnMotorPropioActualizado?.Invoke(MotorPropio);
        }

        private string ElegirConsolaCompatibleAleatoria(FechaCalendario fecha)
        {
            if (consolasJuego != null)
            {
                List<DatosConsola> activas = consolasJuego.ObtenerConsolasDisponiblesParaLanzamiento(fecha);
                var compatibles = new List<string>();
                if (activas != null)
                {
                    for (int i = 0; i < activas.Count; i++)
                    {
                        if (EsConsolaCompatibleConMotor(MotorPropio.nivelSoporteConsolas, MotorPropio.nivelPotenciaGrafica, activas[i], out _))
                        {
                            compatibles.Add(activas[i].nombreConsola);
                        }
                    }
                }
                if (compatibles.Count > 0)
                {
                    return compatibles[UnityEngine.Random.Range(0, compatibles.Count)];
                }
            }
            return "PC";
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO DE PARTIDA
        // =====================================================================

        public DatosMotorPropio ExportarDatos()
        {
            return MotorPropio.Clonar();
        }

        public void ImportarDatos(DatosMotorPropio datos)
        {
            motorPropio = datos != null ? datos.Clonar() : new DatosMotorPropio();
            OnMotorPropioActualizado?.Invoke(motorPropio);
        }

        public void ReiniciarParaNuevaPartida()
        {
            motorPropio = new DatosMotorPropio();
            OnMotorPropioActualizado?.Invoke(motorPropio);
        }
    }
}
