using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    [Serializable]
    public class DatosPersistenciaEmpleados
    {
        public List<Trabajadores> personalContratado = new List<Trabajadores>();
        public int ultimoMesNominaPagada = 0; // ano * 12 + mes
        public long ultimaNominaPagadaUSD = 0L;
        public long totalNominaPagadaHistoricaUSD = 0L;
    }

    /// <summary>
    /// Gestiona la búsqueda de candidatos mediante Ojeadores (niveles 1, 2 y 3) filtrados por Rol,
    /// el control de plazas por oficina (PlantasOficinas), los bonos de desarrollo/QA/ciberseguridad
    /// y el cobro automático de la nómina mensual el día 4 de cada mes.
    /// </summary>
    public class Empleados : MonoBehaviour
    {
        public const int DiaPagoNominaMensual = 4;

        private readonly string[] nombres =
        {
            "Jackson", "Michael", "Steve", "Bill", "Matthew", "Mark",
            "Steven", "Sarah", "James", "Paul", "Isabella", "Emily",
            "Sophia", "Olivia", "Charlotte", "Lucas", "Mateo", "Elena",
            "Daniel", "Sofia", "Liam", "Noah", "Ava", "Mia", "Ethan", "Chloe"
        };

        private readonly string[] apellidos =
        {
            "Jones", "Taylor", "Williams", "Brown", "Davis", "Miller",
            "Wilson", "Moore", "Thomas", "Jackson", "White", "Harris",
            "Martin", "Thompson", "Garcia", "Martinez", "Robinson",
            "Clark", "Rodriguez", "Davies", "Walker", "Hall", "Allen", "Young"
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private PlantasOficinas plantasOficinas;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;

        [Header("Personal del Estudio")]
        [SerializeField] private List<Trabajadores> candidatosDisponibles = new List<Trabajadores>();
        [SerializeField] private List<Trabajadores> personalContratado = new List<Trabajadores>();

        [Header("Nómina Mensual (Cobro Día 4)")]
        [SerializeField] private int ultimoMesNominaPagada = 0;
        [SerializeField] private long ultimaNominaPagadaUSD = 0L;
        [SerializeField] private long totalNominaPagadaHistoricaUSD = 0L;

        public IReadOnlyList<Trabajadores> CandidatosDisponibles => candidatosDisponibles;
        public IReadOnlyList<Trabajadores> PersonalContratado => personalContratado;
        public int TotalContratados => personalContratado != null ? personalContratado.Count : 0;
        public long UltimaNominaPagadaUSD => ultimaNominaPagadaUSD;
        public long TotalNominaPagadaHistoricaUSD => totalNominaPagadaHistoricaUSD;

        public event Action OnPersonalActualizado;
        public event Action<long, int, FechaCalendario> OnNominaMensualCobrada;

        private void Awake()
        {
            ResolverReferencias();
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
            if (plantasOficinas == null) plantasOficinas = GetComponent<PlantasOficinas>() ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
        }

        private void SuscribirCalendario()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
            }
        }

        // =====================================================================
        // NÓMINA AUTOMÁTICA EL DÍA 4 DE CADA MES
        // =====================================================================

        private void HandleDateChanged(int day, int month, int year)
        {
            if (studioHudController != null && !studioHudController.gameObject.activeInHierarchy) return;
            if (day != DiaPagoNominaMensual) return;

            int indiceMes = year * 12 + month;
            if (ultimoMesNominaPagada >= indiceMes) return;
            ultimoMesNominaPagada = indiceMes;

            long totalNomina = CalcularNominaMensualTotalUSD();
            if (totalNomina <= 0L || TotalContratados <= 0)
            {
                ultimaNominaPagadaUSD = 0L;
                return;
            }

            long pagado = studioHudController != null
                ? studioHudController.DescontarDineroObligatorio(totalNomina)
                : totalNomina;

            ultimaNominaPagadaUSD = pagado;
            totalNominaPagadaHistoricaUSD += pagado;

            Debug.Log($"[Empleados] Nómina del día {DiaPagoNominaMensual}/{month:00}/{year} cobrada: ${pagado:N0} USD ({TotalContratados} empleados).");
            OnNominaMensualCobrada?.Invoke(pagado, TotalContratados, new FechaCalendario(day, month, year));
            OnPersonalActualizado?.Invoke();
        }

        public long CalcularNominaMensualTotalUSD()
        {
            long total = 0L;
            if (personalContratado == null) return 0L;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] != null)
                {
                    total += Math.Max(0L, (long)Mathf.Round(personalContratado[i].sueldoMensual));
                }
            }
            return total;
        }

        public long CalcularNominaMensualPorRolUSD(RolEmpleado rol)
        {
            long total = 0L;
            if (personalContratado == null) return 0L;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == rol)
                {
                    total += Math.Max(0L, (long)Mathf.Round(t.sueldoMensual));
                }
            }
            return total;
        }

        // =====================================================================
        // BÚSQUEDA POR OJEADORES (NIVEL 1, 2 Y 3) + ROL ESPECÍFICO
        // =====================================================================

        /// <summary>
        /// Compatibilidad heredada: genera 3 candidatos Programadores.
        /// </summary>
        public void GenerarCandidatos(int nivel)
        {
            GenerarCandidatos(nivel, RolEmpleado.Programador);
        }

        /// <summary>
        /// Genera 3 candidatos aleatorios del rol solicitado según el nivel de ojeador (1: 50–59, 2: 60–69, 3: 70–80).
        /// </summary>
        public void GenerarCandidatos(int nivel, RolEmpleado rol)
        {
            int minNivel;
            int maxNivel;
            float factorSueldo;

            if (nivel == 1)
            {
                minNivel = 50;
                maxNivel = 59;
                factorSueldo = 180f; // ~$9,000 - $11,000 USD / mes
            }
            else if (nivel == 2)
            {
                minNivel = 60;
                maxNivel = 69;
                factorSueldo = 280f; // ~$17,000 - $19,500 USD / mes
            }
            else
            {
                minNivel = 70;
                maxNivel = 80;
                factorSueldo = 450f; // ~$31,500 - $36,000 USD / mes
            }

            candidatosDisponibles.Clear();

            for (int i = 0; i < 3; i++)
            {
                string nombre = nombres[UnityEngine.Random.Range(0, nombres.Length)];
                string apellido = apellidos[UnityEngine.Random.Range(0, apellidos.Length)];
                string nombreCompleto = $"{nombre} {apellido}";

                int hab1 = UnityEngine.Random.Range(minNivel, maxNivel + 1);
                int hab2 = UnityEngine.Random.Range(minNivel, maxNivel + 1);

                float promedio = (hab1 + hab2) * 0.5f;
                float sueldoRedondeado = Mathf.Round((promedio * factorSueldo) / 500f) * 500f;
                sueldoRedondeado = Mathf.Max(5_000f, sueldoRedondeado);

                Trabajadores nuevo = Trabajadores.CrearConRol(nombreCompleto, rol, hab1, hab2, sueldoRedondeado, nivel);
                candidatosDisponibles.Add(nuevo);
            }
        }

        public bool ContratarCandidato(int indiceCandidato)
        {
            return ContratarCandidato(indiceCandidato, out _);
        }

        public bool ContratarCandidato(int indiceCandidato, out string mensajeError)
        {
            ResolverReferencias();
            mensajeError = "";

            if (indiceCandidato < 0 || indiceCandidato >= candidatosDisponibles.Count)
            {
                mensajeError = "Candidato no válido.";
                return false;
            }

            Trabajadores elegido = candidatosDisponibles[indiceCandidato];
            if (plantasOficinas != null)
            {
                TipoOficinaPlanta oficina = PlantasOficinas.ObtenerOficinaPorRol(elegido.rol);
                int cap = plantasOficinas.ObtenerCapacidadOficina(oficina);
                int actuales = ContarEmpleadosPorRol(elegido.rol);
                if (cap <= 0)
                {
                    mensajeError = $"Debes desbloquear la oficina de {PlantasOficinas.ObtenerNombreOficina(oficina)} en Plantas antes de contratar.";
                    return false;
                }
                if (actuales >= cap)
                {
                    mensajeError = $"Sin escritorios libres en {PlantasOficinas.ObtenerNombreOficina(oficina)} ({actuales}/{cap}). Mejora la oficina en Plantas.";
                    return false;
                }
            }

            candidatosDisponibles.RemoveAt(indiceCandidato);
            personalContratado.Add(elegido);
            OnPersonalActualizado?.Invoke();
            return true;
        }

        public bool DespedirEmpleado(int indiceEmpleado)
        {
            if (indiceEmpleado < 0 || indiceEmpleado >= personalContratado.Count) return false;
            Trabajadores despedido = personalContratado[indiceEmpleado];
            personalContratado.RemoveAt(indiceEmpleado);
            Debug.Log($"[Empleados] {despedido.nombreCompleto} ({despedido.NombreRol}) ha sido despedido.");
            OnPersonalActualizado?.Invoke();
            return true;
        }

        public bool DespedirEmpleado(Trabajadores empleado)
        {
            if (empleado == null) return false;
            bool eliminado = personalContratado.Remove(empleado);
            if (eliminado)
            {
                Debug.Log($"[Empleados] {empleado.nombreCompleto} ({empleado.NombreRol}) ha sido despedido.");
                OnPersonalActualizado?.Invoke();
            }
            return eliminado;
        }

        // =====================================================================
        // CONSULTAS POR ROL Y CÁLCULO DE BONOS REALES DE GAMEPLAY
        // =====================================================================

        public int ContarEmpleadosPorRol(RolEmpleado rol)
        {
            int count = 0;
            if (personalContratado == null) return 0;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] != null && personalContratado[i].rol == rol) count++;
            }
            return count;
        }

        public List<Trabajadores> ObtenerEmpleadosPorRol(RolEmpleado rol)
        {
            var lista = new List<Trabajadores>();
            if (personalContratado == null) return lista;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] != null && personalContratado[i].rol == rol)
                {
                    lista.Add(personalContratado[i]);
                }
            }
            return lista;
        }

        /// <summary>
        /// Programadores (Código): aumenta la frecuencia y bono de puntos de Tecnología (0.0 a 0.65).
        /// </summary>
        public float ObtenerBonoTecnologiaProgramadores01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.Programador)
                {
                    suma += Mathf.Clamp(t.codigo, 10, 100);
                }
            }
            // 9 programadores con ~75 Código = 675 -> tope 0.65 (+65% chance de punto extra / mayor peso)
            return Mathf.Clamp01(suma / 720f) * 0.65f;
        }

        /// <summary>
        /// Diseñadores (Diseño): aumenta la frecuencia y bono de puntos de Diseño (0.0 a 0.65).
        /// </summary>
        public float ObtenerBonoDisenoDisenadores01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.Disenador)
                {
                    suma += Mathf.Clamp(t.diseno, 10, 100);
                }
            }
            return Mathf.Clamp01(suma / 720f) * 0.65f;
        }

        /// <summary>
        /// Testers QA (Detección): reduce la probabilidad de generar bugs en Fase 2 y aumenta correcciones en Fase 3 (0.0 a 0.62).
        /// </summary>
        public float ObtenerReduccionBugsTesters01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.TesterQA)
                {
                    suma += Mathf.Clamp(t.deteccion, 10, 100);
                }
            }
            return Mathf.Clamp01(suma / 720f) * 0.62f;
        }

        /// <summary>
        /// Calcula cuántos bugs por día corrigen todos los Testers QA contratados según sus estadísticas
        /// reales de Detección y Velocidad. Reutilizable tanto en desarrollo de juegos como en contratos de software.
        /// </summary>
        public float CalcularCapacidadDepuracionDiariaTesters(float multiplicadorFase = 1f)
        {
            if (personalContratado == null || personalContratado.Count == 0) return 0f;
            float sumaDiaria = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null || t.rol != RolEmpleado.TesterQA) continue;
                float aporteDet = (Mathf.Clamp(t.deteccion, 10, 100) / 100f) * 0.14f;
                float aporteVel = (Mathf.Clamp(t.velocidad, 10, 100) / 100f) * 0.08f;
                sumaDiaria += aporteDet + aporteVel;
            }
            return sumaDiaria * Mathf.Max(0f, multiplicadorFase);
        }

        /// <summary>
        /// Producción diaria de puntos de Tecnología aportada por todos los Programadores contratados
        /// para llenar la barra de Tecnología en juegos y contratos de software.
        /// </summary>
        public float CalcularProduccionDiariaProgramadores()
        {
            if (personalContratado == null || personalContratado.Count == 0) return 0f;
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null || t.rol != RolEmpleado.Programador) continue;
                float vel = Mathf.Clamp(t.velocidad, 10, 100) / 100f;
                float cod = Mathf.Clamp(t.codigo, 10, 100) / 100f;
                suma += 0.18f + (vel * 0.24f) + (cod * 0.12f);
            }
            return suma;
        }

        /// <summary>
        /// Producción diaria de puntos de Diseño aportada por todos los Diseñadores contratados
        /// para llenar la barra de Diseño en juegos y contratos de software.
        /// </summary>
        public float CalcularProduccionDiariaDisenadores()
        {
            if (personalContratado == null || personalContratado.Count == 0) return 0f;
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null || t.rol != RolEmpleado.Disenador) continue;
                float vel = Mathf.Clamp(t.velocidad, 10, 100) / 100f;
                float dis = Mathf.Clamp(t.diseno, 10, 100) / 100f;
                suma += 0.18f + (vel * 0.24f) + (dis * 0.12f);
            }
            return suma;
        }

        /// <summary>
        /// Devuelve un nivel equivalente de QA (0..5) para hooks del evaluador de reseñas.
        /// </summary>
        public int ObtenerNivelQATesters()
        {
            int count = ContarEmpleadosPorRol(RolEmpleado.TesterQA);
            if (count <= 0) return 0;
            if (count <= 2) return 1;
            if (count <= 4) return 2;
            if (count <= 6) return 3;
            if (count <= 8) return 4;
            return 5;
        }

        /// <summary>
        /// Velocidad combinada (Programadores + Diseñadores + Testers): acorta las semanas de desarrollo (0% a 24%).
        /// </summary>
        public float ObtenerReduccionSemanasPorVelocidadPorcentaje()
        {
            float sumaVel = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null) continue;
                if (t.rol == RolEmpleado.Programador || t.rol == RolEmpleado.Disenador || t.rol == RolEmpleado.TesterQA)
                {
                    sumaVel += Mathf.Clamp(t.velocidad, 10, 100);
                }
            }
            // 27 empleados productivos a 75 vel = ~2025; escalado suave con buen impacto desde los primeros 3-6 empleados
            return Mathf.Clamp(Mathf.Sqrt(sumaVel / 1800f) * 24f, 0f, 24f);
        }

        /// <summary>
        /// Velocidad combinada para acelerar la cadencia de acumulación de burbujas de puntos durante el desarrollo (1.0x a 1.75x).
        /// </summary>
        public float ObtenerFactorVelocidadAcumulacionPuntos()
        {
            float sumaVel = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null) continue;
                if (t.rol == RolEmpleado.Programador || t.rol == RolEmpleado.Disenador || t.rol == RolEmpleado.TesterQA)
                {
                    sumaVel += Mathf.Clamp(t.velocidad, 10, 100);
                }
            }
            return 1f + Mathf.Clamp((sumaVel / 1800f) * 0.75f, 0f, 0.75f);
        }

        /// <summary>
        /// Ingenieros en Ciberseguridad (Defensa): 0.0 (0 ingenieros) hasta 1.0 (9 ingenieros con alta Defensa).
        /// Reduce la probabilidad de sufrir hackeos/ataques.
        /// </summary>
        public float ObtenerFactorDefensaCiberseguridad01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.IngenieroSeguridad)
                {
                    suma += Mathf.Clamp(t.defensa, 10, 100);
                }
            }
            return Mathf.Clamp01(suma / 680f);
        }

        /// <summary>
        /// Ingenieros en Ciberseguridad (Respuesta): 0.0 (0 ingenieros) hasta 1.0 (9 ingenieros con alta Respuesta).
        /// Reduce el monto robado en ataques financieros y aumenta la probabilidad de bloquear filtraciones sin pagar rescate.
        /// </summary>
        public float ObtenerFactorRespuestaCiberseguridad01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.IngenieroSeguridad)
                {
                    suma += Mathf.Clamp(t.respuesta, 10, 100);
                }
            }
            return Mathf.Clamp01(suma / 680f);
        }

        /// <summary>
        /// Investigadores (Investigación): reduce el coste en USD de cualquier investigación (0% a 35%).
        /// </summary>
        public float ObtenerReduccionCostoInvestigacion01()
        {
            float suma = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.Investigador)
                {
                    suma += Mathf.Clamp(t.investigacion, 10, 100);
                }
            }
            // 9 investigadores con ~75 Investigación = 675 -> tope 35% de descuento USD
            return Mathf.Clamp01(suma / 700f) * 0.35f;
        }

        /// <summary>
        /// Investigadores (Velocidad + Investigación): multiplicador adicional de velocidad de I+D (0.0 sin investigadores hasta +4.5x con 9 investigadores de élite).
        /// </summary>
        public float ObtenerBonoVelocidadInvestigadores()
        {
            float aporte = 0f;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t != null && t.rol == RolEmpleado.Investigador)
                {
                    float prom = (Mathf.Clamp(t.investigacion, 10, 100) * 0.45f + Mathf.Clamp(t.velocidad, 10, 100) * 0.55f) / 100f;
                    aporte += 0.35f + (prom * 0.35f); // ~0.55x a ~0.65x por investigador
                }
            }
            return Mathf.Clamp(aporte, 0f, 5.0f);
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO
        // =====================================================================

        public DatosPersistenciaEmpleados ExportarDatos()
        {
            var datos = new DatosPersistenciaEmpleados
            {
                ultimoMesNominaPagada = ultimoMesNominaPagada,
                ultimaNominaPagadaUSD = ultimaNominaPagadaUSD,
                totalNominaPagadaHistoricaUSD = totalNominaPagadaHistoricaUSD,
                personalContratado = new List<Trabajadores>()
            };

            if (personalContratado != null)
            {
                for (int i = 0; i < personalContratado.Count; i++)
                {
                    if (personalContratado[i] != null)
                    {
                        datos.personalContratado.Add(personalContratado[i].Clonar());
                    }
                }
            }
            return datos;
        }

        public void ImportarDatos(DatosPersistenciaEmpleados datos)
        {
            candidatosDisponibles.Clear();
            personalContratado.Clear();

            if (datos != null)
            {
                ultimoMesNominaPagada = datos.ultimoMesNominaPagada;
                ultimaNominaPagadaUSD = datos.ultimaNominaPagadaUSD;
                totalNominaPagadaHistoricaUSD = datos.totalNominaPagadaHistoricaUSD;
                if (datos.personalContratado != null)
                {
                    for (int i = 0; i < datos.personalContratado.Count; i++)
                    {
                        if (datos.personalContratado[i] != null)
                        {
                            personalContratado.Add(datos.personalContratado[i].Clonar());
                        }
                    }
                }
            }
            else
            {
                ultimoMesNominaPagada = 0;
                ultimaNominaPagadaUSD = 0L;
                totalNominaPagadaHistoricaUSD = 0L;
            }

            OnPersonalActualizado?.Invoke();
        }

        public void ReiniciarParaNuevaPartida()
        {
            candidatosDisponibles.Clear();
            personalContratado.Clear();
            ultimoMesNominaPagada = 0;
            ultimaNominaPagadaUSD = 0L;
            totalNominaPagadaHistoricaUSD = 0L;
            OnPersonalActualizado?.Invoke();
        }

        [ContextMenu("Probar Ojeador Nivel 1")]
        private void ProbarNivel1() => GenerarCandidatos(1, RolEmpleado.Programador);

        [ContextMenu("Probar Ojeador Nivel 2")]
        private void ProbarNivel2() => GenerarCandidatos(2, RolEmpleado.Disenador);

        [ContextMenu("Probar Ojeador Nivel 3")]
        private void ProbarNivel3() => GenerarCandidatos(3, RolEmpleado.IngenieroSeguridad);
    }

    [Serializable]
    public class Trabajadores
    {
        public string nombreCompleto;
        public RolEmpleado rol = RolEmpleado.Programador;
        public int nivelOjeador = 1;

        // Habilidades por rol (cada rol usa sus 2 habilidades predeterminadas)
        public int codigo;
        public int diseno;
        public int defensa;
        public int respuesta;
        public int deteccion;
        public int investigacion;
        public int velocidad;
        public float sueldoMensual;

        public Trabajadores() { }

        // Constructor heredado (compatibilidad con partidas/código previo)
        public Trabajadores(string nombreCompleto, int codigo, int diseno, int velocidad, float sueldoMensual)
        {
            this.nombreCompleto = nombreCompleto;
            this.rol = RolEmpleado.Programador;
            this.codigo = codigo;
            this.diseno = diseno;
            this.velocidad = velocidad;
            this.sueldoMensual = sueldoMensual;
        }

        public static Trabajadores CrearConRol(string nombreCompleto, RolEmpleado rol, int hab1, int hab2, float sueldoMensual, int nivelOjeador)
        {
            var t = new Trabajadores
            {
                nombreCompleto = nombreCompleto,
                rol = rol,
                nivelOjeador = Mathf.Clamp(nivelOjeador, 1, 3),
                sueldoMensual = sueldoMensual
            };

            switch (rol)
            {
                case RolEmpleado.Programador:
                    t.codigo = hab1;
                    t.velocidad = hab2;
                    break;
                case RolEmpleado.Disenador:
                    t.diseno = hab1;
                    t.velocidad = hab2;
                    break;
                case RolEmpleado.IngenieroSeguridad:
                    t.defensa = hab1;
                    t.respuesta = hab2;
                    break;
                case RolEmpleado.TesterQA:
                    t.deteccion = hab1;
                    t.velocidad = hab2;
                    break;
                case RolEmpleado.Investigador:
                    t.investigacion = hab1;
                    t.velocidad = hab2;
                    break;
            }
            return t;
        }

        public string NombreRol => PlantasOficinas.ObtenerNombreRol(rol);
        public TipoOficinaPlanta OficinaAsignada => PlantasOficinas.ObtenerOficinaPorRol(rol);

        public string NombreHabilidad1 => rol switch
        {
            RolEmpleado.Programador => "Código",
            RolEmpleado.Disenador => "Diseño",
            RolEmpleado.IngenieroSeguridad => "Defensa",
            RolEmpleado.TesterQA => "Detección",
            RolEmpleado.Investigador => "Investigación",
            _ => "Habilidad 1"
        };

        public int ValorHabilidad1 => rol switch
        {
            RolEmpleado.Programador => codigo,
            RolEmpleado.Disenador => diseno,
            RolEmpleado.IngenieroSeguridad => defensa,
            RolEmpleado.TesterQA => deteccion,
            RolEmpleado.Investigador => investigacion,
            _ => 0
        };

        public string NombreHabilidad2 => rol switch
        {
            RolEmpleado.IngenieroSeguridad => "Respuesta",
            _ => "Velocidad"
        };

        public int ValorHabilidad2 => rol switch
        {
            RolEmpleado.IngenieroSeguridad => respuesta,
            _ => velocidad
        };

        public Trabajadores Clonar()
        {
            return new Trabajadores
            {
                nombreCompleto = nombreCompleto,
                rol = rol,
                nivelOjeador = nivelOjeador,
                codigo = codigo,
                diseno = diseno,
                defensa = defensa,
                respuesta = respuesta,
                deteccion = deteccion,
                investigacion = investigacion,
                velocidad = velocidad,
                sueldoMensual = sueldoMensual
            };
        }
    }
}
