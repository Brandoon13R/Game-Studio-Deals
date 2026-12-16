using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum RangoEmpleado
    {
        Junior = 0,
        Senior = 1,
        Leyenda = 2
    }

    public enum NivelCursoEntrenamiento
    {
        CursoRapido = 0,
        SeminarioIntensivo = 1,
        MasterclassElite = 2
    }

    [Serializable]
    public class DatosPersistenciaEmpleados
    {
        public List<Trabajadores> personalContratado = new List<Trabajadores>();
        public int ultimoMesNominaPagada = 0; // ano * 12 + mes
        public long ultimaNominaPagadaUSD = 0L;
        public long totalNominaPagadaHistoricaUSD = 0L;
        public bool modoCrunchActivo = false;
        public int ultimoMesChequeoRetencion = 0;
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
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private Anuncios gestorAnuncios;

        [Header("Personal del Estudio")]
        [SerializeField] private List<Trabajadores> candidatosDisponibles = new List<Trabajadores>();
        [SerializeField] private List<Trabajadores> personalContratado = new List<Trabajadores>();

        [Header("Nómina Mensual (Cobro Día 4) y Moral / Crunch")]
        [SerializeField] private int ultimoMesNominaPagada = 0;
        [SerializeField] private long ultimaNominaPagadaUSD = 0L;
        [SerializeField] private long totalNominaPagadaHistoricaUSD = 0L;
        [SerializeField] private bool modoCrunchActivo = false;
        [SerializeField] private int ultimoMesChequeoRetencion = 0;

        public IReadOnlyList<Trabajadores> CandidatosDisponibles => candidatosDisponibles;
        public IReadOnlyList<Trabajadores> PersonalContratado => personalContratado;
        public int TotalContratados => personalContratado != null ? personalContratado.Count : 0;
        public long UltimaNominaPagadaUSD => ultimaNominaPagadaUSD;
        public long TotalNominaPagadaHistoricaUSD => totalNominaPagadaHistoricaUSD;
        public bool ModoCrunchActivo => modoCrunchActivo;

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
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (gestorAnuncios == null) gestorAnuncios = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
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

            int indiceMes = year * 12 + month;

            // 1. Evolución diaria de Moral y Cansancio según Modo Crunch / Desarrollo activo
            ActualizarMoralYCansancioDiario(day, month, year, indiceMes);

            // 2. Nómina mensual el día 4
            if (day != DiaPagoNominaMensual) return;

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

        // =====================================================================
        // ENTRENAMIENTO, ASCENSOS (JUNIOR -> SENIOR -> LEYENDA), MORAL Y CRUNCH
        // =====================================================================

        public void EstablecerModoCrunch(bool activo)
        {
            if (modoCrunchActivo == activo) return;
            modoCrunchActivo = activo;
            OnPersonalActualizado?.Invoke();
        }

        public float ObtenerMoralPromedioEquipo()
        {
            if (personalContratado == null || personalContratado.Count == 0) return 100f;
            float suma = 0f;
            int cnt = 0;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] == null) continue;
                suma += Mathf.Clamp(personalContratado[i].moral, 0f, 100f);
                cnt++;
            }
            return cnt > 0 ? suma / cnt : 100f;
        }

        public float ObtenerCansancioPromedioEquipo()
        {
            if (personalContratado == null || personalContratado.Count == 0) return 0f;
            float suma = 0f;
            int cnt = 0;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] == null) continue;
                suma += Mathf.Clamp(personalContratado[i].cansancio, 0f, 100f);
                cnt++;
            }
            return cnt > 0 ? suma / cnt : 0f;
        }

        public int ContarEmpleadosEnRiesgo()
        {
            if (personalContratado == null) return 0;
            int cnt = 0;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] != null && personalContratado[i].EnRiesgoDeRenuncia) cnt++;
            }
            return cnt;
        }

        public static void ObtenerDatosCurso(
            NivelCursoEntrenamiento curso,
            out string nombre,
            out long costoUSD,
            out int gananciaHab1,
            out int gananciaHab2,
            out float cansancioExtra)
        {
            switch (curso)
            {
                case NivelCursoEntrenamiento.MasterclassElite:
                    nombre = "Masterclass de Élite";
                    costoUSD = 420_000L;
                    gananciaHab1 = 14;
                    gananciaHab2 = 10;
                    cansancioExtra = 18f;
                    break;
                case NivelCursoEntrenamiento.SeminarioIntensivo:
                    nombre = "Seminario Intensivo";
                    costoUSD = 180_000L;
                    gananciaHab1 = 8;
                    gananciaHab2 = 5;
                    cansancioExtra = 12f;
                    break;
                default:
                    nombre = "Curso Práctico";
                    costoUSD = 65_000L;
                    gananciaHab1 = 4;
                    gananciaHab2 = 2;
                    cansancioExtra = 6f;
                    break;
            }
        }

        public int ObtenerIndiceMesActual()
        {
            return timeControlManager != null
                ? (timeControlManager.CurrentYear * 12) + timeControlManager.CurrentMonth
                : 2000 * 12 + 1;
        }

        public bool PuedeEntrenarEmpleado(Trabajadores emp, out string motivo)
        {
            motivo = "";
            if (emp == null) { motivo = "Empleado inválido."; return false; }
            if (emp.ValorHabilidad1 >= 100 && emp.ValorHabilidad2 >= 100)
            {
                motivo = "Ya alcanzó el máximo (100/100).";
                return false;
            }
            if (emp.cansancio >= 88f)
            {
                motivo = "Demasiado agotado para entrenar (dale descanso primero).";
                return false;
            }
            int mesActual = ObtenerIndiceMesActual();
            int restante = 2 - (mesActual - emp.ultimoMesEntrenamiento);
            if (restante > 0)
            {
                motivo = $"Próximo curso en {restante} mes(es).";
                return false;
            }
            return true;
        }

        public bool EntrenarEmpleado(Trabajadores emp, NivelCursoEntrenamiento curso, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            if (!PuedeEntrenarEmpleado(emp, out string motivo))
            {
                mensaje = motivo;
                return false;
            }

            ObtenerDatosCurso(curso, out string nombreCurso, out long costoUSD, out int g1, out int g2, out float cansExtra);
            if (studioHudController != null && !studioHudController.TrySpendMoney(costoUSD))
            {
                mensaje = $"Fondos insuficientes: necesitas ${costoUSD:N0} USD para {nombreCurso}.";
                return false;
            }

            RangoEmpleado rangoPrev = emp.RangoActual;
            emp.AplicarMejoraHabilidades(g1, g2);
            emp.cansancio = Mathf.Clamp(emp.cansancio + cansExtra, 0f, 100f);
            emp.moral = Mathf.Clamp(emp.moral + 6f, 0f, 100f);
            emp.cursosCompletados++;
            emp.ultimoMesEntrenamiento = ObtenerIndiceMesActual();

            RangoEmpleado rangoNuevo = emp.RangoActual;
            if (rangoNuevo > rangoPrev)
            {
                // Ligero ajuste salarial natural al ascender de rango
                emp.sueldoMensual = Mathf.Round((emp.sueldoMensual * 1.12f) / 500f) * 500f;
                mensaje = $"¡ASCENSO A {emp.EtiquetaRango}! {emp.nombreCompleto} completó {nombreCurso} (+{g1} {emp.NombreHabilidad1}, +{g2} {emp.NombreHabilidad2}).";
            }
            else
            {
                mensaje = $"{emp.nombreCompleto} completó {nombreCurso}: +{g1} {emp.NombreHabilidad1}, +{g2} {emp.NombreHabilidad2} (Rango: {emp.EtiquetaRango}).";
            }

            OnPersonalActualizado?.Invoke();
            return true;
        }

        public long ObtenerCostoBonoEmpleado(Trabajadores emp)
        {
            if (emp == null) return 15_000L;
            return Math.Max(15_000L, (long)(Math.Round((emp.sueldoMensual * 1.25f) / 1000f) * 1000L));
        }

        public long ObtenerCostoDescansoEmpleado(Trabajadores emp)
        {
            if (emp == null) return 10_000L;
            return Math.Max(10_000L, (long)(Math.Round((emp.sueldoMensual * 0.65f) / 1000f) * 1000L));
        }

        public bool DarBonoEmpleado(Trabajadores emp, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            if (emp == null) { mensaje = "Empleado no válido."; return false; }

            long costo = ObtenerCostoBonoEmpleado(emp);
            if (studioHudController != null && !studioHudController.TrySpendMoney(costo))
            {
                mensaje = $"Necesitas ${costo:N0} USD para entregar este bono.";
                return false;
            }

            emp.moral = Mathf.Clamp(emp.moral + 30f, 0f, 100f);
            emp.cansancio = Mathf.Clamp(emp.cansancio - 12f, 0f, 100f);
            emp.ultimoMesBonoODescanso = ObtenerIndiceMesActual();
            mensaje = $"Bono entregado a {emp.nombreCompleto} (-${costo:N0} USD): Moral {emp.moral:0}% • Cansancio {emp.cansancio:0}%.";
            OnPersonalActualizado?.Invoke();
            return true;
        }

        public bool DarDescansoEmpleado(Trabajadores emp, out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            if (emp == null) { mensaje = "Empleado no válido."; return false; }

            long costo = ObtenerCostoDescansoEmpleado(emp);
            if (studioHudController != null && !studioHudController.TrySpendMoney(costo))
            {
                mensaje = $"Necesitas ${costo:N0} USD para costear vacaciones/descanso.";
                return false;
            }

            emp.cansancio = Mathf.Clamp(emp.cansancio - 44f, 0f, 100f);
            emp.moral = Mathf.Clamp(emp.moral + 18f, 0f, 100f);
            emp.ultimoMesBonoODescanso = ObtenerIndiceMesActual();
            mensaje = $"{emp.nombreCompleto} tomó descanso pagado (-${costo:N0} USD): Cansancio {emp.cansancio:0}% • Moral {emp.moral:0}%.";
            OnPersonalActualizado?.Invoke();
            return true;
        }

        public bool DarBonoYDescansoATodoElEquipo(out string mensaje)
        {
            ResolverReferencias();
            mensaje = "";
            if (personalContratado == null || personalContratado.Count == 0)
            {
                mensaje = "No tienes personal contratado.";
                return false;
            }

            long costoTotal = 0L;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                if (personalContratado[i] != null) costoTotal += ObtenerCostoDescansoEmpleado(personalContratado[i]);
            }

            if (studioHudController != null && !studioHudController.TrySpendMoney(costoTotal))
            {
                mensaje = $"Necesitas ${costoTotal:N0} USD para dar descanso y bono a todo el equipo.";
                return false;
            }

            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null) continue;
                t.cansancio = Mathf.Clamp(t.cansancio - 38f, 0f, 100f);
                t.moral = Mathf.Clamp(t.moral + 24f, 0f, 100f);
            }

            mensaje = $"¡Jornada de descanso y bonos aplicada a {personalContratado.Count} empleados (-${costoTotal:N0} USD)!";
            OnPersonalActualizado?.Invoke();
            return true;
        }

        private void ActualizarMoralYCansancioDiario(int day, int month, int year, int indiceMes)
        {
            if (personalContratado == null || personalContratado.Count == 0) return;

            bool enDesarrolloActivo = desarrolloManager != null && desarrolloManager.EnDesarrollo && !desarrolloManager.ListoParaLanzar;
            for (int i = 0; i < personalContratado.Count; i++)
            {
                Trabajadores t = personalContratado[i];
                if (t == null) continue;

                if (modoCrunchActivo && enDesarrolloActivo)
                {
                    t.cansancio = Mathf.Clamp(t.cansancio + 1.55f, 0f, 100f);
                    t.moral = Mathf.Clamp(t.moral - 1.05f, 0f, 100f);
                }
                else if (enDesarrolloActivo)
                {
                    t.cansancio = Mathf.Clamp(t.cansancio + 0.14f, 0f, 100f);
                    if (t.cansancio > 70f)
                    {
                        t.moral = Mathf.Clamp(t.moral - 0.25f, 0f, 100f);
                    }
                    else
                    {
                        t.moral = Mathf.MoveTowards(t.moral, 80f, 0.12f);
                    }
                }
                else
                {
                    // Entre proyectos: el equipo descansa y recupera energía
                    t.cansancio = Mathf.Clamp(t.cansancio - 1.15f, 0f, 100f);
                    t.moral = Mathf.Clamp(t.moral + 0.40f, 0f, 100f);
                }
            }

            // Chequeo mensual de retención / riesgo de renuncia o fuga a la competencia (día 18)
            if (day == 18 && ultimoMesChequeoRetencion < indiceMes)
            {
                ultimoMesChequeoRetencion = indiceMes;
                EvaluarRiesgoRenunciasMensual(new FechaCalendario(day, month, year));
            }
        }

        private void EvaluarRiesgoRenunciasMensual(FechaCalendario fecha)
        {
            bool huboBaja = false;
            for (int i = personalContratado.Count - 1; i >= 0; i--)
            {
                Trabajadores t = personalContratado[i];
                if (t == null || !t.EnRiesgoDeRenuncia) continue;

                float probFuga = 0.16f;
                if (t.moral < 15f || t.cansancio >= 95f) probFuga = 0.42f;
                else if (t.moral < 22f || t.cansancio >= 90f) probFuga = 0.28f;

                if (UnityEngine.Random.value < probFuga)
                {
                    personalContratado.RemoveAt(i);
                    huboBaja = true;

                    if (gestorAnuncios != null)
                    {
                        string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                            ? studioHudController.CompanyName : "Tu Estudio";
                        string motivoTxt = t.cansancio >= 85f
                            ? $"agotamiento extremo ({t.cansancio:0}% cansancio)"
                            : $"baja moral ({t.moral:0}%) y una contraoferta de la competencia";
                        gestorAnuncios.EmitirAnuncioPersonalizado(
                            $"renuncia_{t.nombreCompleto}_{fecha.ano}_{fecha.mes}_{fecha.dia}",
                            "RECURSOS HUMANOS",
                            $"{t.nombreCompleto} abandona el estudio",
                            $"Tu {t.NombreRol} ({t.EtiquetaRango}) {t.nombreCompleto} renunció a {emp} por {motivoTxt}. Recuerda desactivar el Crunch o dar descansos y bonos a tiempo.",
                            emp,
                            t.nombreCompleto,
                            fecha);
                    }
                    break; // Máximo 1 renuncia por mes para no arruinar la partida de golpe
                }
            }

            if (huboBaja)
            {
                OnPersonalActualizado?.Invoke();
            }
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
                suma += (0.18f + (vel * 0.24f) + (cod * 0.12f)) * t.MultiplicadorRendimientoActual;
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
                suma += (0.18f + (vel * 0.24f) + (dis * 0.12f)) * t.MultiplicadorRendimientoActual;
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
                modoCrunchActivo = modoCrunchActivo,
                ultimoMesChequeoRetencion = ultimoMesChequeoRetencion,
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
                modoCrunchActivo = datos.modoCrunchActivo;
                ultimoMesChequeoRetencion = datos.ultimoMesChequeoRetencion;
                if (datos.personalContratado != null)
                {
                    for (int i = 0; i < datos.personalContratado.Count; i++)
                    {
                        if (datos.personalContratado[i] != null)
                        {
                            Trabajadores clon = datos.personalContratado[i].Clonar();
                            // Compatibilidad retroactiva para partidas guardadas antes de moral/cansancio
                            if (clon.moral <= 0f && clon.cansancio <= 0f) clon.moral = 85f;
                            personalContratado.Add(clon);
                        }
                    }
                }
            }
            else
            {
                ultimoMesNominaPagada = 0;
                ultimaNominaPagadaUSD = 0L;
                totalNominaPagadaHistoricaUSD = 0L;
                modoCrunchActivo = false;
                ultimoMesChequeoRetencion = 0;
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
            modoCrunchActivo = false;
            ultimoMesChequeoRetencion = 0;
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

        // Moral, Cansancio y Progresión de Capacitación (Junior -> Senior -> Leyenda)
        public float moral = 85f;
        public float cansancio = 10f;
        public int cursosCompletados = 0;
        public int ultimoMesEntrenamiento = -10;
        public int ultimoMesBonoODescanso = -10;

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

        public float PromedioHabilidades => (ValorHabilidad1 + ValorHabilidad2) * 0.5f;

        public RangoEmpleado RangoActual => PromedioHabilidades >= 85f
            ? RangoEmpleado.Leyenda
            : (PromedioHabilidades >= 70f ? RangoEmpleado.Senior : RangoEmpleado.Junior);

        public string EtiquetaRango => RangoActual switch
        {
            RangoEmpleado.Leyenda => "LEYENDA",
            RangoEmpleado.Senior  => "SENIOR",
            _                     => "JUNIOR"
        };

        public bool EnRiesgoDeRenuncia => moral < 30f || cansancio >= 85f;

        public float MultiplicadorRendimientoActual
        {
            get
            {
                float multRango = RangoActual switch
                {
                    RangoEmpleado.Leyenda => 1.22f,
                    RangoEmpleado.Senior  => 1.10f,
                    _                     => 1.00f
                };
                float factorMoral = Mathf.Lerp(0.74f, 1.06f, Mathf.Clamp01(moral / 100f));
                float factorFatiga = cansancio >= 75f
                    ? Mathf.Lerp(0.95f, 0.72f, Mathf.Clamp01((cansancio - 75f) / 25f))
                    : 1.00f;
                return Mathf.Clamp(multRango * factorMoral * factorFatiga, 0.65f, 1.32f);
            }
        }

        public void AplicarMejoraHabilidades(int deltaHab1, int deltaHab2)
        {
            switch (rol)
            {
                case RolEmpleado.Programador:
                    codigo = Mathf.Clamp(codigo + deltaHab1, 10, 100);
                    velocidad = Mathf.Clamp(velocidad + deltaHab2, 10, 100);
                    break;
                case RolEmpleado.Disenador:
                    diseno = Mathf.Clamp(diseno + deltaHab1, 10, 100);
                    velocidad = Mathf.Clamp(velocidad + deltaHab2, 10, 100);
                    break;
                case RolEmpleado.IngenieroSeguridad:
                    defensa = Mathf.Clamp(defensa + deltaHab1, 10, 100);
                    respuesta = Mathf.Clamp(respuesta + deltaHab2, 10, 100);
                    break;
                case RolEmpleado.TesterQA:
                    deteccion = Mathf.Clamp(deteccion + deltaHab1, 10, 100);
                    velocidad = Mathf.Clamp(velocidad + deltaHab2, 10, 100);
                    break;
                case RolEmpleado.Investigador:
                    investigacion = Mathf.Clamp(investigacion + deltaHab1, 10, 100);
                    velocidad = Mathf.Clamp(velocidad + deltaHab2, 10, 100);
                    break;
            }
        }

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
                sueldoMensual = sueldoMensual,
                moral = moral,
                cansancio = cansancio,
                cursosCompletados = cursosCompletados,
                ultimoMesEntrenamiento = ultimoMesEntrenamiento,
                ultimoMesBonoODescanso = ultimoMesBonoODescanso
            };
        }
    }
}
