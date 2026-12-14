using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoOficinaPlanta
    {
        Desarrollo = 0,
        Tester = 1,
        Diseno = 2,
        Ciberseguridad = 3,
        Investigacion = 4
    }

    public enum RolEmpleado
    {
        Programador = 0,
        TesterQA = 1,
        Disenador = 2,
        IngenieroSeguridad = 3,
        Investigador = 4
    }

    [Serializable]
    public class EstadoOficinaPlanta
    {
        public TipoOficinaPlanta tipo;
        public int nivelActual = 0; // 0 = bloqueada, 1 = 3 plazas, 2 = 6 plazas, 3 = 9 plazas

        public EstadoOficinaPlanta() { }

        public EstadoOficinaPlanta(TipoOficinaPlanta tipo, int nivelActual = 0)
        {
            this.tipo = tipo;
            this.nivelActual = Mathf.Clamp(nivelActual, 0, 3);
        }

        public int CapacidadMaxima => PlantasOficinas.ObtenerCapacidadPorNivel(nivelActual);
        public bool EstaDesbloqueada => nivelActual >= 1;
    }

    [Serializable]
    public class DatosPersistenciaPlantas
    {
        public int nivelDesarrollo = 0;
        public int nivelTester = 0;
        public int nivelDiseno = 0;
        public int nivelCiberseguridad = 0;
        public int nivelInvestigacion = 0;
    }

    /// <summary>
    /// Gestiona las 5 oficinas/plantas del estudio (Desarrollo, Tester, Diseño, Ciberseguridad e Investigación I+D),
    /// cada una con 3 niveles progresivos (costo en USD, sin dependencia de puntos de investigación):
    /// - Nivel 1: 3 escritorios ($10M USD)
    /// - Nivel 2: 6 escritorios ($15M USD)
    /// - Nivel 3: 9 escritorios ($20M USD)
    /// </summary>
    public class PlantasOficinas : MonoBehaviour
    {
        public const int NivelMaximoOficina = 3;
        public const int TotalDepartamentos = 5;

        public const long CostoNivel1USD = 10_000_000L;
        public const int CostoNivel1PTS = 0;
        public const int CapacidadNivel1 = 3;

        public const long CostoNivel2USD = 15_000_000L;
        public const int CostoNivel2PTS = 0;
        public const int CapacidadNivel2 = 6;

        public const long CostoNivel3USD = 20_000_000L;
        public const int CostoNivel3PTS = 0;
        public const int CapacidadNivel3 = 9;

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private Anuncios anunciosManager;
        [SerializeField] private TimeControlManager timeControlManager;

        [Header("Estado de las 5 Oficinas")]
        [SerializeField] private int nivelDesarrollo = 0;
        [SerializeField] private int nivelTester = 0;
        [SerializeField] private int nivelDiseno = 0;
        [SerializeField] private int nivelCiberseguridad = 0;
        [SerializeField] private int nivelInvestigacion = 0;

        public event Action<TipoOficinaPlanta, int> OnOficinaMejorada;
        public event Action OnPlantasActualizadas;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null) studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            if (anunciosManager == null) anunciosManager = GetComponent<Anuncios>() ?? FindAnyObjectByType<Anuncios>(FindObjectsInactive.Include);
            if (timeControlManager == null) timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
        }

        public bool TieneAlgunaOficinaDesbloqueada =>
            nivelDesarrollo > 0 || nivelTester > 0 || nivelDiseno > 0 || nivelCiberseguridad > 0 || nivelInvestigacion > 0;

        public int CapacidadTotalEstudio =>
            ObtenerCapacidadOficina(TipoOficinaPlanta.Desarrollo) +
            ObtenerCapacidadOficina(TipoOficinaPlanta.Tester) +
            ObtenerCapacidadOficina(TipoOficinaPlanta.Diseno) +
            ObtenerCapacidadOficina(TipoOficinaPlanta.Ciberseguridad) +
            ObtenerCapacidadOficina(TipoOficinaPlanta.Investigacion);

        public int ObtenerNivelOficina(TipoOficinaPlanta tipo) => tipo switch
        {
            TipoOficinaPlanta.Desarrollo => Mathf.Clamp(nivelDesarrollo, 0, NivelMaximoOficina),
            TipoOficinaPlanta.Tester => Mathf.Clamp(nivelTester, 0, NivelMaximoOficina),
            TipoOficinaPlanta.Diseno => Mathf.Clamp(nivelDiseno, 0, NivelMaximoOficina),
            TipoOficinaPlanta.Ciberseguridad => Mathf.Clamp(nivelCiberseguridad, 0, NivelMaximoOficina),
            TipoOficinaPlanta.Investigacion => Mathf.Clamp(nivelInvestigacion, 0, NivelMaximoOficina),
            _ => 0
        };

        public int ObtenerCapacidadOficina(TipoOficinaPlanta tipo) => ObtenerCapacidadPorNivel(ObtenerNivelOficina(tipo));

        public int ObtenerCapacidadParaRol(RolEmpleado rol) => ObtenerCapacidadOficina(ObtenerOficinaPorRol(rol));

        public bool EstaDesbloqueadaOficinaParaRol(RolEmpleado rol) => ObtenerNivelOficina(ObtenerOficinaPorRol(rol)) >= 1;

        public static int ObtenerCapacidadPorNivel(int nivel) => Mathf.Clamp(nivel, 0, NivelMaximoOficina) switch
        {
            1 => CapacidadNivel1,
            2 => CapacidadNivel2,
            3 => CapacidadNivel3,
            _ => 0
        };

        public static void ObtenerCostoNivel(int nivelObjetivo, out long costoUSD, out int costoPTS)
        {
            switch (Mathf.Clamp(nivelObjetivo, 1, NivelMaximoOficina))
            {
                case 1:
                    costoUSD = CostoNivel1USD;
                    costoPTS = CostoNivel1PTS;
                    break;
                case 2:
                    costoUSD = CostoNivel2USD;
                    costoPTS = CostoNivel2PTS;
                    break;
                default:
                    costoUSD = CostoNivel3USD;
                    costoPTS = CostoNivel3PTS;
                    break;
            }
        }

        public static TipoOficinaPlanta ObtenerOficinaPorRol(RolEmpleado rol) => rol switch
        {
            RolEmpleado.Programador => TipoOficinaPlanta.Desarrollo,
            RolEmpleado.TesterQA => TipoOficinaPlanta.Tester,
            RolEmpleado.Disenador => TipoOficinaPlanta.Diseno,
            RolEmpleado.IngenieroSeguridad => TipoOficinaPlanta.Ciberseguridad,
            RolEmpleado.Investigador => TipoOficinaPlanta.Investigacion,
            _ => TipoOficinaPlanta.Desarrollo
        };

        public static RolEmpleado ObtenerRolPorOficina(TipoOficinaPlanta oficina) => oficina switch
        {
            TipoOficinaPlanta.Desarrollo => RolEmpleado.Programador,
            TipoOficinaPlanta.Tester => RolEmpleado.TesterQA,
            TipoOficinaPlanta.Diseno => RolEmpleado.Disenador,
            TipoOficinaPlanta.Ciberseguridad => RolEmpleado.IngenieroSeguridad,
            TipoOficinaPlanta.Investigacion => RolEmpleado.Investigador,
            _ => RolEmpleado.Programador
        };

        public static string ObtenerNombreOficina(TipoOficinaPlanta tipo) => tipo switch
        {
            TipoOficinaPlanta.Desarrollo => "Desarrollo",
            TipoOficinaPlanta.Tester => "Tester",
            TipoOficinaPlanta.Diseno => "Diseño",
            TipoOficinaPlanta.Ciberseguridad => "Ciberseguridad",
            TipoOficinaPlanta.Investigacion => "Investigación (I+D)",
            _ => "Oficina"
        };

        public static string ObtenerNombreRol(RolEmpleado rol) => rol switch
        {
            RolEmpleado.Programador => "Programador",
            RolEmpleado.TesterQA => "Tester (QA)",
            RolEmpleado.Disenador => "Diseñador",
            RolEmpleado.IngenieroSeguridad => "Ingeniero en Seguridad",
            RolEmpleado.Investigador => "Investigador (I+D)",
            _ => "Empleado"
        };

        public static string ObtenerNombreRolPlural(RolEmpleado rol) => rol switch
        {
            RolEmpleado.Programador => "Programadores",
            RolEmpleado.TesterQA => "Testers (QA)",
            RolEmpleado.Disenador => "Diseñadores",
            RolEmpleado.IngenieroSeguridad => "Ingenieros en Seguridad",
            RolEmpleado.Investigador => "Investigadores",
            _ => "Empleados"
        };

        public static string ObtenerDescripcionOficina(TipoOficinaPlanta tipo) => tipo switch
        {
            TipoOficinaPlanta.Desarrollo => "Aloja a tus Programadores (Código + Velocidad). Incrementan los puntos de Tecnología y acortan el calendario de producción.",
            TipoOficinaPlanta.Tester => "Aloja a tus Testers QA (Detección + Velocidad). Reducen drásticamente los bugs generados, aceleran el pulido y elevan la nota técnica.",
            TipoOficinaPlanta.Diseno => "Aloja a tus Diseñadores (Diseño + Velocidad). Generan más puntos de Diseño, mejoran la calidad creativa y aceleran el desarrollo.",
            TipoOficinaPlanta.Ciberseguridad => "Aloja a tus Ingenieros en Seguridad (Defensa + Respuesta). Reducen la probabilidad de hackeos, frenan robos de capital y bloquean filtraciones.",
            TipoOficinaPlanta.Investigacion => "Laboratorio I+D para tus Investigadores (Investigación + Velocidad). Aceleran el desbloqueo de géneros, temáticas, doblaje, capacidades y tecnologías mientras desarrollas juegos.",
            _ => ""
        };

        public static string ObtenerNombreDisenoNivel(TipoOficinaPlanta tipo, int nivel)
        {
            string dept = ObtenerNombreOficina(tipo);
            return Mathf.Clamp(nivel, 1, 3) switch
            {
                1 => $"Ala Inicial de {dept} (3 escritorios)",
                2 => $"Planta Profesional de {dept} (6 escritorios)",
                _ => $"Centro Corporativo de {dept} (9 escritorios)"
            };
        }

        public bool PuedeDesbloquearOMejorarNivel(TipoOficinaPlanta tipo, int nivelObjetivo, out string motivoBloqueo)
        {
            ResolverReferencias();
            motivoBloqueo = "";
            int actual = ObtenerNivelOficina(tipo);

            if (nivelObjetivo <= actual)
            {
                motivoBloqueo = "Nivel ya desbloqueado.";
                return false;
            }
            if (nivelObjetivo > actual + 1)
            {
                motivoBloqueo = $"Desbloquea primero el Nivel {actual + 1}.";
                return false;
            }

            ObtenerCostoNivel(nivelObjetivo, out long usd, out int pts);
            if (studioHudController != null)
            {
                if (pts > 0 && studioHudController.CurrentResearchPoints < pts)
                {
                    motivoBloqueo = $"Faltan PTS ({studioHudController.CurrentResearchPoints}/{pts}).";
                    return false;
                }
                if (studioHudController.CurrentMoneyMxn < usd)
                {
                    motivoBloqueo = $"Fondos insuficientes (${usd:N0} USD).";
                    return false;
                }
            }
            return true;
        }

        public bool DesbloquearOMejorarOficina(TipoOficinaPlanta tipo, int nivelObjetivo, out string mensaje)
        {
            if (!PuedeDesbloquearOMejorarNivel(tipo, nivelObjetivo, out string motivo))
            {
                mensaje = motivo;
                return false;
            }

            ObtenerCostoNivel(nivelObjetivo, out long usd, out int pts);
            if (studioHudController != null)
            {
                if (pts > 0 && !studioHudController.TrySpendResearchPoints(pts))
                {
                    mensaje = $"Necesitas {pts} PTS.";
                    return false;
                }
                if (!studioHudController.TrySpendMoney(usd))
                {
                    if (pts > 0) studioHudController.SumarPuntosInvestigacion(pts);
                    mensaje = $"Necesitas ${usd:N0} USD.";
                    return false;
                }
            }

            EstablecerNivelInterno(tipo, nivelObjetivo);

            string nombreOf = ObtenerNombreOficina(tipo);
            int plazas = ObtenerCapacidadPorNivel(nivelObjetivo);
            mensaje = $"¡Oficina de {nombreOf} Nivel {nivelObjetivo} desbloqueada! Ahora cuentas con {plazas} escritorios para {ObtenerNombreRolPlural(ObtenerRolPorOficina(tipo))}.";

            if (anunciosManager != null)
            {
                FechaCalendario fecha = timeControlManager != null
                    ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                    : new FechaCalendario(1, 1, 2000);
                string emp = studioHudController != null && !string.IsNullOrWhiteSpace(studioHudController.CompanyName)
                    ? studioHudController.CompanyName : "Tu Estudio";
                anunciosManager.EmitirAnuncioPersonalizado(
                    $"oficina_{tipo}_nv{nivelObjetivo}_{fecha.ano}_{fecha.mes}",
                    "EXPANSIÓN DE ESTUDIO",
                    $"{emp} inaugura {nombreOf} Nv. {nivelObjetivo}",
                    $"{emp} ha expandido sus instalaciones con la nueva oficina de {nombreOf} Nivel {nivelObjetivo} ({plazas} puestos de trabajo).",
                    emp,
                    nombreOf,
                    fecha);
            }

            OnOficinaMejorada?.Invoke(tipo, nivelObjetivo);
            OnPlantasActualizadas?.Invoke();
            return true;
        }

        private void EstablecerNivelInterno(TipoOficinaPlanta tipo, int nivel)
        {
            int n = Mathf.Clamp(nivel, 0, NivelMaximoOficina);
            switch (tipo)
            {
                case TipoOficinaPlanta.Desarrollo: nivelDesarrollo = n; break;
                case TipoOficinaPlanta.Tester: nivelTester = n; break;
                case TipoOficinaPlanta.Diseno: nivelDiseno = n; break;
                case TipoOficinaPlanta.Ciberseguridad: nivelCiberseguridad = n; break;
                case TipoOficinaPlanta.Investigacion: nivelInvestigacion = n; break;
            }
        }

        // =====================================================================
        // PERSISTENCIA Y REINICIO
        // =====================================================================

        public DatosPersistenciaPlantas ExportarDatos()
        {
            return new DatosPersistenciaPlantas
            {
                nivelDesarrollo = Mathf.Clamp(nivelDesarrollo, 0, NivelMaximoOficina),
                nivelTester = Mathf.Clamp(nivelTester, 0, NivelMaximoOficina),
                nivelDiseno = Mathf.Clamp(nivelDiseno, 0, NivelMaximoOficina),
                nivelCiberseguridad = Mathf.Clamp(nivelCiberseguridad, 0, NivelMaximoOficina),
                nivelInvestigacion = Mathf.Clamp(nivelInvestigacion, 0, NivelMaximoOficina)
            };
        }

        public void ImportarDatos(DatosPersistenciaPlantas datos)
        {
            if (datos == null)
            {
                ReiniciarParaNuevaPartida();
                return;
            }
            nivelDesarrollo = Mathf.Clamp(datos.nivelDesarrollo, 0, NivelMaximoOficina);
            nivelTester = Mathf.Clamp(datos.nivelTester, 0, NivelMaximoOficina);
            nivelDiseno = Mathf.Clamp(datos.nivelDiseno, 0, NivelMaximoOficina);
            nivelCiberseguridad = Mathf.Clamp(datos.nivelCiberseguridad, 0, NivelMaximoOficina);
            nivelInvestigacion = Mathf.Clamp(datos.nivelInvestigacion, 0, NivelMaximoOficina);
            OnPlantasActualizadas?.Invoke();
        }

        public void ReiniciarParaNuevaPartida()
        {
            nivelDesarrollo = 0;
            nivelTester = 0;
            nivelDiseno = 0;
            nivelCiberseguridad = 0;
            nivelInvestigacion = 0;
            OnPlantasActualizadas?.Invoke();
        }
    }
}
