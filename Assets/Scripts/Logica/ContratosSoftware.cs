using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum NivelContratoSoftware
    {
        Pequeno = 0,
        Mediano = 1,
        Corporativo = 2
    }

    /// <summary>
    /// Oferta individual de encargo de software externo con empresa cliente,
    /// metas de Diseño/Tecnología/Bugs, pago pactado, plazo de entrega y fecha de caducidad.
    /// </summary>
    [Serializable]
    public class DatosContratoSoftware
    {
        public string idContrato = "";
        public string nombreEmpresaCliente = "";
        public string tituloEncargo = "";
        public string descripcion = "";
        public NivelContratoSoftware nivel = NivelContratoSoftware.Pequeno;

        public int metaDiseno = 25;
        public int metaTecnologia = 35;
        public int bugsObjetivo = 6;
        public int diasPlazoEntrega = 50;
        public long pagoTotalUSD = 180_000L;

        public int diasParaCaducarOferta = 50;
        public FechaCalendario fechaPublicacion;

        public string EtiquetaNivel => nivel switch
        {
            NivelContratoSoftware.Corporativo => "CORPORATIVO",
            NivelContratoSoftware.Mediano     => "MEDIANO",
            _                                 => "PEQUEÑO"
        };

        public int SemanasPlazoAprox => Mathf.Max(1, Mathf.RoundToInt(diasPlazoEntrega / 7f));
    }

    /// <summary>
    /// Contenedor serializable para persistir la bolsa de encargos y estadísticas en la partida guardada.
    /// </summary>
    [Serializable]
    public class DatosPersistenciaContratosSoftware
    {
        public List<DatosContratoSoftware> ofertasDisponibles = new List<DatosContratoSoftware>();
        public int diasHastaProximaOleada = 35;
        public int contratosCompletados = 0;
        public int contratosFallidos = 0;
        public long ingresosTotalesContratosUSD = 0L;
        public long multasTotalesContratosUSD = 0L;
    }

    public struct ResultadoEntregaContrato
    {
        public string nombreEmpresaCliente;
        public string tituloEncargo;
        public int disenoLogrado;
        public int metaDiseno;
        public int techLograda;
        public int metaTecnologia;
        public int bugsRestantes;
        public int bugsIniciales;
        public int diasUsados;
        public int diasPlazo;
        public bool entregadoPorVencimiento;
        public int porcentajeCumplimiento;
        public long pagoPactadoUSD;
        public long montoFinalUSD; // Positivo = cobrado; negativo = multa aplicada
        public bool esIncumplimientoGrave;
        public string resumen;
    }

    /// <summary>
    /// Gestor POO modular de Contratos Externos / Encargos de Software:
    /// - Genera oleadas periódicas de contratos varias veces al año con fecha de caducidad real.
    /// - Al aceptar un contrato, se desarrolla directo en DesarrolloJuegoManager con barras de Diseño, Tecnología y Bugs.
    /// - Al entregar (por completar al 100% + 0 bugs, entrega manual o vencimiento del plazo),
    ///   paga proporcionalmente al % logrado (>=50%) o aplica multa del 20% por incumplimiento grave (<50%).
    /// </summary>
    public class ContratosSoftware : MonoBehaviour
    {
        public const int MaxOfertasSimultaneas = 6;
        public const float PorcentajeMultaIncumplimiento = 0.20f;

        private static readonly string[] EmpresasClientes =
        {
            "Nebula Cloud Systems",
            "Hyperion Audio Labs",
            "Vortex Graphics Corp.",
            "Aether Mobile Inc.",
            "Kestrel FinTech",
            "Orion Digital Retail",
            "Solstice Interactive Tools",
            "Titan Logistics Tech",
            "Pulse Streaming Co.",
            "Helios Robotics",
            "Apex Cyber Solutions",
            "Lumina Media Group"
        };

        private static readonly (string titulo, string desc, float pesoDis, float pesoTech)[] PlantillasPequenas =
        {
            ("Prototipo de Interfaz Móvil", "Diseño responsivo y menús rápidos para una aplicación de consumo.", 1.25f, 0.85f),
            ("Módulo de Compresión de Audio", "Librería ligera para reducir el peso de efectos de sonido y voces.", 0.70f, 1.30f),
            ("Herramienta de Conversión 2D", "Script de empaquetado de sprites y atlas de texturas sin pérdida.", 0.85f, 1.15f),
            ("Auditoría de Estabilidad QA", "Detección y depuración de fallos críticos en una app de escritorio.", 0.75f, 1.25f),
            ("Panel de Telemetría Ligero", "Dashboard visual para consultar métricas diarias de usuarios.", 1.15f, 0.95f)
        };

        private static readonly (string titulo, string desc, float pesoDis, float pesoTech)[] PlantillasMedianas =
        {
            ("Sistema de Chat y Lobby Online", "Infraestructura de salas, lista de amigos y emparejamiento rápido.", 0.90f, 1.20f),
            ("Optimización de Motor de Físicas", "Refactorización de colisiones y partículas para hardware limitado.", 0.65f, 1.35f),
            ("SDK de Controladores Multiplataforma", "Capa unificada de mandos, vibración y remapeo de botones.", 0.85f, 1.20f),
            ("Rediseño UX de Tienda Digital", "Catálogo interactivo, carrito y flujo de compras multi-región.", 1.30f, 0.85f),
            ("Suite de Herramientas de Animación", "Editor de esqueletos y transiciones para equipos de arte.", 1.15f, 1.00f)
        };

        private static readonly (string titulo, string desc, float pesoDis, float pesoTech)[] PlantillasCorporativas =
        {
            ("Arquitectura Anti-Fraude en Vivo", "Monitoreo en tiempo real de transacciones y protección de cuentas.", 0.75f, 1.35f),
            ("Plataforma de Streaming Interactivo", "Baja latencia, overlays personalizados y soporte masivo concurrente.", 1.05f, 1.20f),
            ("Motor de Renderizado en la Nube", "Pipeline distribuido para previsualización 3D de alta precisión.", 0.80f, 1.35f),
            ("Ecosistema de Tienda y Nube Global", "Sincronización de perfiles, logros, pagos y catálogo internacional.", 1.15f, 1.15f)
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private Anuncios gestorAnuncios;

        [Header("Estado de Contratos Externos")]
        [SerializeField] private List<DatosContratoSoftware> ofertasDisponibles = new List<DatosContratoSoftware>();
        [SerializeField] private int diasHastaProximaOleada = 35;
        [SerializeField] private int contratosCompletados = 0;
        [SerializeField] private int contratosFallidos = 0;
        [SerializeField] private long ingresosTotalesContratosUSD = 0L;
        [SerializeField] private long multasTotalesContratosUSD = 0L;

        public IReadOnlyList<DatosContratoSoftware> OfertasDisponibles => ofertasDisponibles;
        public int ContratosCompletados => contratosCompletados;
        public int ContratosFallidos => contratosFallidos;
        public long IngresosTotalesContratosUSD => ingresosTotalesContratosUSD;
        public long MultasTotalesContratosUSD => multasTotalesContratosUSD;

        public event Action OnContratosActualizados;

        private void Awake() => ResolverReferencias();

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirCalendario();
        }

        private void Start()
        {
            ResolverReferencias();
            SuscribirCalendario();
            AsegurarOfertasInicialesSiVacio();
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
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (gestorAnuncios == null) gestorAnuncios = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
        }

        private void SuscribirCalendario()
        {
            if (timeControlManager == null) return;
            timeControlManager.OnDateChanged -= HandleDateChanged;
            timeControlManager.OnDateChanged += HandleDateChanged;
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy)
            {
                return;
            }

            if (ofertasDisponibles == null) ofertasDisponibles = new List<DatosContratoSoftware>();

            bool huboCambio = false;

            // 1. Decrementar caducidad de ofertas no aceptadas y retirar las vencidas
            for (int i = ofertasDisponibles.Count - 1; i >= 0; i--)
            {
                DatosContratoSoftware c = ofertasDisponibles[i];
                if (c == null)
                {
                    ofertasDisponibles.RemoveAt(i);
                    huboCambio = true;
                    continue;
                }
                c.diasParaCaducarOferta--;
                if (c.diasParaCaducarOferta <= 0)
                {
                    ofertasDisponibles.RemoveAt(i);
                    huboCambio = true;
                }
            }

            // 2. Generar nueva oleada de contratos periódicamente (varias veces al año)
            diasHastaProximaOleada--;
            if (diasHastaProximaOleada <= 0 || ofertasDisponibles.Count == 0)
            {
                FechaCalendario fecha = new FechaCalendario(day, month, year);
                GenerarOleadaContratos(fecha, ofertasDisponibles.Count == 0 ? 3 : UnityEngine.Random.Range(1, 3));
                diasHastaProximaOleada = UnityEngine.Random.Range(32, 54);
                huboCambio = true;
            }

            if (huboCambio)
            {
                OnContratosActualizados?.Invoke();
            }
        }

        public void AsegurarOfertasInicialesSiVacio()
        {
            ResolverReferencias();
            if (ofertasDisponibles == null) ofertasDisponibles = new List<DatosContratoSoftware>();
            if (ofertasDisponibles.Count > 0) return;

            FechaCalendario fecha = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : new FechaCalendario(1, 1, 2000);

            // Al arrancar partida: 2 contratos Pequeños (ideales solo CEO) + 1 Mediano + 1 Corporativo
            ofertasDisponibles.Add(GenerarContratoAleatorio(NivelContratoSoftware.Pequeno, fecha));
            ofertasDisponibles.Add(GenerarContratoAleatorio(NivelContratoSoftware.Pequeno, fecha));
            ofertasDisponibles.Add(GenerarContratoAleatorio(NivelContratoSoftware.Mediano, fecha));
            ofertasDisponibles.Add(GenerarContratoAleatorio(NivelContratoSoftware.Corporativo, fecha));
            diasHastaProximaOleada = 42;
            OnContratosActualizados?.Invoke();
        }

        private void GenerarOleadaContratos(FechaCalendario fecha, int cantidad)
        {
            int totalEmp = empleadosManager != null ? empleadosManager.TotalContratados : 0;

            for (int i = 0; i < cantidad && ofertasDisponibles.Count < MaxOfertasSimultaneas; i++)
            {
                float r = UnityEngine.Random.value;
                NivelContratoSoftware nivel;
                if (totalEmp <= 1)
                {
                    nivel = r < 0.62f ? NivelContratoSoftware.Pequeno
                        : (r < 0.90f ? NivelContratoSoftware.Mediano : NivelContratoSoftware.Corporativo);
                }
                else if (totalEmp <= 6)
                {
                    nivel = r < 0.35f ? NivelContratoSoftware.Pequeno
                        : (r < 0.78f ? NivelContratoSoftware.Mediano : NivelContratoSoftware.Corporativo);
                }
                else
                {
                    nivel = r < 0.20f ? NivelContratoSoftware.Pequeno
                        : (r < 0.58f ? NivelContratoSoftware.Mediano : NivelContratoSoftware.Corporativo);
                }

                ofertasDisponibles.Add(GenerarContratoAleatorio(nivel, fecha));
            }
        }

        private DatosContratoSoftware GenerarContratoAleatorio(NivelContratoSoftware nivel, FechaCalendario fecha)
        {
            int ano = Mathf.Max(2000, fecha.ano);
            // Inflación histórica moderada de presupuestos (2000 -> 2026: x1.0 a x2.1)
            float multAno = 1f + Mathf.Clamp01((ano - 2000f) / 26f) * 1.10f;

            string empresa = EmpresasClientes[UnityEngine.Random.Range(0, EmpresasClientes.Length)];
            (string titulo, string desc, float pesoDis, float pesoTech) plantilla;

            int baseDis, baseTech, bugs, diasPlazo;
            long pagoBase;

            switch (nivel)
            {
                case NivelContratoSoftware.Corporativo:
                    plantilla = PlantillasCorporativas[UnityEngine.Random.Range(0, PlantillasCorporativas.Length)];
                    baseDis = UnityEngine.Random.Range(115, 175);
                    baseTech = UnityEngine.Random.Range(135, 205);
                    bugs = UnityEngine.Random.Range(24, 42);
                    diasPlazo = UnityEngine.Random.Range(85, 125);
                    pagoBase = UnityEngine.Random.Range(18, 42) * 100_000L; // $1.8M - $4.2M
                    break;

                case NivelContratoSoftware.Mediano:
                    plantilla = PlantillasMedianas[UnityEngine.Random.Range(0, PlantillasMedianas.Length)];
                    baseDis = UnityEngine.Random.Range(52, 88);
                    baseTech = UnityEngine.Random.Range(62, 102);
                    bugs = UnityEngine.Random.Range(12, 22);
                    diasPlazo = UnityEngine.Random.Range(62, 92);
                    pagoBase = UnityEngine.Random.Range(11, 27) * 50_000L; // $550K - $1.35M
                    break;

                default:
                    plantilla = PlantillasPequenas[UnityEngine.Random.Range(0, PlantillasPequenas.Length)];
                    baseDis = UnityEngine.Random.Range(16, 30);
                    baseTech = UnityEngine.Random.Range(20, 36);
                    bugs = UnityEngine.Random.Range(5, 10);
                    diasPlazo = UnityEngine.Random.Range(48, 72);
                    pagoBase = UnityEngine.Random.Range(12, 32) * 10_000L; // $120K - $320K
                    break;
            }

            long pagoFinal = (long)(Math.Round((pagoBase * multAno) / 10_000d) * 10_000L);

            return new DatosContratoSoftware
            {
                idContrato = $"ctr_{Guid.NewGuid():N}",
                nombreEmpresaCliente = empresa,
                tituloEncargo = plantilla.titulo,
                descripcion = plantilla.desc,
                nivel = nivel,
                metaDiseno = Mathf.Max(12, Mathf.RoundToInt(baseDis * plantilla.pesoDis)),
                metaTecnologia = Mathf.Max(16, Mathf.RoundToInt(baseTech * plantilla.pesoTech)),
                bugsObjetivo = bugs,
                diasPlazoEntrega = diasPlazo,
                pagoTotalUSD = Math.Max(80_000L, pagoFinal),
                diasParaCaducarOferta = UnityEngine.Random.Range(45, 72),
                fechaPublicacion = fecha
            };
        }

        // =====================================================================
        // ACEPTACIÓN Y EVALUACIÓN DE ENTREGA
        // =====================================================================

        public bool AceptarContrato(string idContrato, out string mensajeError)
        {
            ResolverReferencias();
            mensajeError = "";

            if (desarrolloManager == null)
            {
                mensajeError = "No se encontró el gestor de desarrollo activo.";
                return false;
            }

            if (desarrolloManager.EnDesarrollo || desarrolloManager.ListoParaLanzar)
            {
                mensajeError = $"Ya tienes un proyecto en curso ('{desarrolloManager.ProyectoActual?.nombreVideojuego}'). Termínalo antes de aceptar un contrato.";
                return false;
            }

            int idx = ofertasDisponibles.FindIndex(c => c != null && string.Equals(c.idContrato, idContrato, StringComparison.OrdinalIgnoreCase));
            if (idx < 0)
            {
                mensajeError = "Esta oferta de contrato ya caducó o no está disponible.";
                return false;
            }

            DatosContratoSoftware contrato = ofertasDisponibles[idx];
            int anoActual = timeControlManager != null ? timeControlManager.CurrentYear : 2000;

            var proyectoContrato = new VideoJuegos.DatosProyectoVideojuego
            {
                idProyecto = contrato.idContrato,
                nombreVideojuego = $"{contrato.tituloEncargo} ({contrato.nombreEmpresaCliente})",
                escalaProduccion = contrato.nivel == NivelContratoSoftware.Corporativo
                    ? EscalaProduccion.TripleA
                    : (contrato.nivel == NivelContratoSoftware.Mediano ? EscalaProduccion.DobleA : EscalaProduccion.Indie),
                siglaEscalaProduccion = contrato.EtiquetaNivel,
                costoTotalEstimadoUSD = 0f, // Los encargos externos no cobran inversión inicial
                semanasTotalesEstimadas = contrato.SemanasPlazoAprox,
                anoInicioDesarrollo = anoActual,

                esContratoExterno = true,
                idContratoExterno = contrato.idContrato,
                nombreEmpresaContrato = contrato.nombreEmpresaCliente,
                metaDisenoContrato = contrato.metaDiseno,
                metaTecnologiaContrato = contrato.metaTecnologia,
                bugsInicialesContrato = contrato.bugsObjetivo,
                diasPlazoContrato = contrato.diasPlazoEntrega,
                pagoTotalContratoUSD = contrato.pagoTotalUSD
            };

            if (!desarrolloManager.IniciarDesarrollo(proyectoContrato, out mensajeError))
            {
                return false;
            }

            ofertasDisponibles.RemoveAt(idx);
            OnContratosActualizados?.Invoke();
            return true;
        }

        /// <summary>
        /// Evalúa la entrega de un contrato externo (al completarlo al 100% + 0 bugs, al entregar manualmente
        /// o al vencer la fecha límite):
        /// - 100% Diseño + 100% Tecnología + 0 Bugs -> 100% del pago pactado.
        /// - Cumplimiento entre 50% y 99% -> cobra exactamente ese porcentaje (ej. 90% de $1M = $900K).
        /// - Cumplimiento < 50% -> incumplimiento grave: cobra $0 y paga multa del 20%.
        /// </summary>
        public ResultadoEntregaContrato EvaluarYAplicarEntregaContrato(
            VideoJuegos.DatosProyectoVideojuego proyectoContrato,
            int disenoLogrado,
            int techLograda,
            int bugsRestantes,
            int diasUsados,
            bool entregadoPorVencimiento)
        {
            ResolverReferencias();

            int metaDis = Mathf.Max(1, proyectoContrato.metaDisenoContrato);
            int metaTech = Mathf.Max(1, proyectoContrato.metaTecnologiaContrato);
            int bugsIni = Mathf.Max(0, proyectoContrato.bugsInicialesContrato);
            int disClamped = Mathf.Clamp(disenoLogrado, 0, metaDis);
            int techClamped = Mathf.Clamp(techLograda, 0, metaTech);
            int bugsFin = Mathf.Max(0, bugsRestantes);

            float ratioDis = Mathf.Clamp01(disClamped / (float)metaDis);
            float ratioTech = Mathf.Clamp01(techClamped / (float)metaTech);

            int porcentaje;
            if (ratioDis >= 0.999f && ratioTech >= 0.999f && bugsFin <= 0)
            {
                porcentaje = 100;
            }
            else
            {
                float ratioBugs = bugsIni > 0 ? Mathf.Clamp01(1f - (bugsFin / (float)bugsIni)) : 1f;
                float pctBruto = ((ratioDis * 0.45f) + (ratioTech * 0.45f) + (ratioBugs * 0.10f)) * 100f;
                // Penalización adicional por cada bug sin corregir (garantiza que con bugs > 0 nunca sea 100%)
                float penBugs = bugsFin * 1.6f;
                porcentaje = Mathf.Clamp(Mathf.FloorToInt(pctBruto - penBugs), 0, bugsFin > 0 ? 99 : 100);
            }

            long pagoPactado = Math.Max(0L, proyectoContrato.pagoTotalContratoUSD);
            bool incumplimientoGrave = porcentaje < 50;
            long montoFinal;

            if (incumplimientoGrave)
            {
                long multa = (long)Math.Round(pagoPactado * (double)PorcentajeMultaIncumplimiento);
                montoFinal = -multa;
                contratosFallidos++;
                multasTotalesContratosUSD += multa;

                if (studioHudController != null && multa > 0L)
                {
                    studioHudController.SumarDinero(-multa);
                }
            }
            else
            {
                long cobro = (long)Math.Round(pagoPactado * (porcentaje / 100d));
                montoFinal = cobro;
                contratosCompletados++;
                ingresosTotalesContratosUSD += cobro;

                if (studioHudController != null && cobro > 0L)
                {
                    studioHudController.SumarDinero(cobro);
                }
            }

            string motivoEntrega = entregadoPorVencimiento ? "Plazo límite alcanzado." : "Entrega confirmada.";
            string resumen;
            if (porcentaje == 100)
            {
                resumen = $"{motivoEntrega} ¡Entrega impecable para {proyectoContrato.nombreEmpresaContrato}! Recibiste el 100% del pago pactado (+${montoFinal:N0} USD).";
            }
            else if (!incumplimientoGrave)
            {
                long perdido = pagoPactado - montoFinal;
                resumen = $"{motivoEntrega} Cumplimiento del {porcentaje}% para {proyectoContrato.nombreEmpresaContrato}. Recibiste +${montoFinal:N0} USD (-${perdido:N0} USD por objetivos o bugs pendientes).";
            }
            else
            {
                resumen = $"{motivoEntrega} Incumplimiento grave ({porcentaje}% < 50%). {proyectoContrato.nombreEmpresaContrato} canceló el pago y aplicó una multa de -${Math.Abs(montoFinal):N0} USD.";
            }

            OnContratosActualizados?.Invoke();

            return new ResultadoEntregaContrato
            {
                nombreEmpresaCliente = proyectoContrato.nombreEmpresaContrato,
                tituloEncargo = proyectoContrato.nombreVideojuego,
                disenoLogrado = disClamped,
                metaDiseno = metaDis,
                techLograda = techClamped,
                metaTecnologia = metaTech,
                bugsRestantes = bugsFin,
                bugsIniciales = bugsIni,
                diasUsados = Math.Max(1, diasUsados),
                diasPlazo = Math.Max(1, proyectoContrato.diasPlazoContrato),
                entregadoPorVencimiento = entregadoPorVencimiento,
                porcentajeCumplimiento = porcentaje,
                pagoPactadoUSD = pagoPactado,
                montoFinalUSD = montoFinal,
                esIncumplimientoGrave = incumplimientoGrave,
                resumen = resumen
            };
        }

        // =====================================================================
        // PERSISTENCIA (GUARDAR / CARGAR PARTIDA)
        // =====================================================================

        public DatosPersistenciaContratosSoftware ExportarEstado()
        {
            var copia = new List<DatosContratoSoftware>();
            if (ofertasDisponibles != null)
            {
                for (int i = 0; i < ofertasDisponibles.Count; i++)
                {
                    var o = ofertasDisponibles[i];
                    if (o == null) continue;
                    copia.Add(new DatosContratoSoftware
                    {
                        idContrato = o.idContrato,
                        nombreEmpresaCliente = o.nombreEmpresaCliente,
                        tituloEncargo = o.tituloEncargo,
                        descripcion = o.descripcion,
                        nivel = o.nivel,
                        metaDiseno = o.metaDiseno,
                        metaTecnologia = o.metaTecnologia,
                        bugsObjetivo = o.bugsObjetivo,
                        diasPlazoEntrega = o.diasPlazoEntrega,
                        pagoTotalUSD = o.pagoTotalUSD,
                        diasParaCaducarOferta = o.diasParaCaducarOferta,
                        fechaPublicacion = o.fechaPublicacion
                    });
                }
            }

            return new DatosPersistenciaContratosSoftware
            {
                ofertasDisponibles = copia,
                diasHastaProximaOleada = diasHastaProximaOleada,
                contratosCompletados = contratosCompletados,
                contratosFallidos = contratosFallidos,
                ingresosTotalesContratosUSD = ingresosTotalesContratosUSD,
                multasTotalesContratosUSD = multasTotalesContratosUSD
            };
        }

        public void ImportarEstado(DatosPersistenciaContratosSoftware datos)
        {
            ofertasDisponibles = new List<DatosContratoSoftware>();
            if (datos != null)
            {
                if (datos.ofertasDisponibles != null)
                {
                    ofertasDisponibles.AddRange(datos.ofertasDisponibles);
                }
                diasHastaProximaOleada = Mathf.Max(5, datos.diasHastaProximaOleada);
                contratosCompletados = Mathf.Max(0, datos.contratosCompletados);
                contratosFallidos = Mathf.Max(0, datos.contratosFallidos);
                ingresosTotalesContratosUSD = Math.Max(0L, datos.ingresosTotalesContratosUSD);
                multasTotalesContratosUSD = Math.Max(0L, datos.multasTotalesContratosUSD);
            }
            else
            {
                diasHastaProximaOleada = 35;
                contratosCompletados = 0;
                contratosFallidos = 0;
                ingresosTotalesContratosUSD = 0L;
                multasTotalesContratosUSD = 0L;
            }

            if (ofertasDisponibles.Count == 0)
            {
                AsegurarOfertasInicialesSiVacio();
            }
            else
            {
                OnContratosActualizados?.Invoke();
            }
        }

        public void ReiniciarParaNuevaPartida()
        {
            ofertasDisponibles.Clear();
            diasHastaProximaOleada = 35;
            contratosCompletados = 0;
            contratosFallidos = 0;
            ingresosTotalesContratosUSD = 0L;
            multasTotalesContratosUSD = 0L;
            AsegurarOfertasInicialesSiVacio();
        }
    }
}
