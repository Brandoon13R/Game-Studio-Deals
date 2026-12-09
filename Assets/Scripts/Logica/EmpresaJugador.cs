using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Fotografía serializable del proyecto en desarrollo activo (estado completo de DesarrolloJuegoManager).
    /// Permite guardar y reanudar exactamente en el mismo día, fase, progreso, puntos y bugs.
    /// </summary>
    [Serializable]
    public class DatosDesarrolloGuardado
    {
        public bool tieneProyectoActivo;
        public VideoJuegos.DatosProyectoVideojuego proyecto;
        public bool enDesarrollo;
        public bool listoParaLanzar;
        public FaseDesarrolloJuego faseActual = FaseDesarrolloJuego.Inactivo;
        public int puntosDiseno;
        public int puntosTecnologia;
        public int bugsActuales;
        public float progresoPorcentaje;
        public int semanasTotales;
        public int diasTotales = 1;
        public int diasTranscurridos;
        public int contadorDiasBurbuja;
    }

    /// <summary>
    /// Modelo POO serializable de la empresa del jugador.
    /// Centraliza identidad, fecha de fundación, economía, puntos, fans,
    /// historial de juegos desarrollados y el juego actualmente en desarrollo.
    /// </summary>
    [Serializable]
    public class DatosEmpresaJugador
    {
        public string nombreEmpresa = "NovaByte Studios";
        public string nombrePropietario = "Alex Mercer";
        public FechaCalendario fechaFundacion = new FechaCalendario(1, 1, 2000);
        public FechaCalendario fechaActualPartida = new FechaCalendario(1, 1, 2000);
        public long dineroActualUSD = StudioHUDController.StartingMoneyMxn;
        public int puntosInvestigacionActuales = StudioHUDController.StartingResearchPoints;
        public long fansTotalesEstudio = 0L;
        public List<VideoJuegos.DatosProyectoVideojuego> juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
        public DatosDesarrolloGuardado juegoEnDesarrollo = new DatosDesarrolloGuardado();
    }

    /// <summary>
    /// Componente POO que administra el estado persistente de la empresa del jugador
    /// (nombre, propietario, fecha de fundación, capital, puntos de investigación, fans,
    /// catálogo de juegos desarrollados y proyecto actualmente en desarrollo).
    /// </summary>
    public class EmpresaJugador : MonoBehaviour
    {
        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private VideoJuegos logicaVideoJuegos;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;

        [Header("Estado de la Empresa del Jugador")]
        [SerializeField] private DatosEmpresaJugador datosEmpresa = new DatosEmpresaJugador();

        public DatosEmpresaJugador Datos => datosEmpresa ?? (datosEmpresa = new DatosEmpresaJugador());
        public string NombreEmpresa => Datos.nombreEmpresa;
        public string NombrePropietario => Datos.nombrePropietario;
        public FechaCalendario FechaFundacion => Datos.fechaFundacion;
        public FechaCalendario FechaActualPartida => Datos.fechaActualPartida;
        public long DineroActualUSD => Datos.dineroActualUSD;
        public int PuntosInvestigacionActuales => Datos.puntosInvestigacionActuales;
        public long FansTotalesEstudio => Datos.fansTotalesEstudio;
        public IReadOnlyList<VideoJuegos.DatosProyectoVideojuego> JuegosDesarrollados =>
            Datos.juegosDesarrollados ?? (Datos.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>());
        public DatosDesarrolloGuardado JuegoEnDesarrollo =>
            Datos.juegoEnDesarrollo ?? (Datos.juegoEnDesarrollo = new DatosDesarrolloGuardado());
        public bool TieneJuegoEnDesarrollo => JuegoEnDesarrollo != null && JuegoEnDesarrollo.tieneProyectoActivo;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>()
                    ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }

            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>()
                    ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }

            if (logicaVideoJuegos == null)
            {
                logicaVideoJuegos = GetComponent<VideoJuegos>()
                    ?? FindAnyObjectByType<VideoJuegos>(FindObjectsInactive.Include);
            }

            if (desarrolloManager == null)
            {
                desarrolloManager = GetComponent<DesarrolloJuegoManager>()
                    ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            }
        }

        private DesarrolloJuegoManager AsegurarDesarrolloManager()
        {
            ResolverReferencias();
            if (desarrolloManager != null)
            {
                return desarrolloManager;
            }

            GameObject host = logicaVideoJuegos != null ? logicaVideoJuegos.gameObject : gameObject;
            desarrolloManager = host.GetComponent<DesarrolloJuegoManager>()
                ?? host.AddComponent<DesarrolloJuegoManager>();
            return desarrolloManager;
        }

        /// <summary>
        /// Inicializa los datos de la empresa al fundar una nueva partida.
        /// </summary>
        public void IniciarNuevaEmpresa(
            string nombrePropietario,
            string nombreEmpresa,
            FechaCalendario fechaFundacion,
            long dineroInicialUSD,
            int puntosIniciales,
            long fansIniciales = 0L)
        {
            ResolverReferencias();

            FechaCalendario fundacionValida = fechaFundacion.ano >= 2000
                ? fechaFundacion
                : new FechaCalendario(1, 1, 2000);

            datosEmpresa = new DatosEmpresaJugador
            {
                nombrePropietario = string.IsNullOrWhiteSpace(nombrePropietario) ? "Alex Mercer" : nombrePropietario.Trim(),
                nombreEmpresa = string.IsNullOrWhiteSpace(nombreEmpresa) ? "NovaByte Studios" : nombreEmpresa.Trim(),
                fechaFundacion = fundacionValida,
                fechaActualPartida = fundacionValida,
                dineroActualUSD = dineroInicialUSD,
                puntosInvestigacionActuales = Math.Max(0, puntosIniciales),
                fansTotalesEstudio = Math.Max(0L, fansIniciales),
                juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>(),
                juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false }
            };
        }

        /// <summary>
        /// Sincroniza la foto actual de la empresa desde StudioHUDController, TimeControlManager,
        /// VideoJuegos (juegos terminados) y DesarrolloJuegoManager (juego en curso).
        /// </summary>
        public void SincronizarDesdeEstadoActual()
        {
            ResolverReferencias();

            if (datosEmpresa == null)
            {
                datosEmpresa = new DatosEmpresaJugador();
            }

            if (datosEmpresa.fechaFundacion.ano < 2000)
            {
                datosEmpresa.fechaFundacion = new FechaCalendario(1, 1, 2000);
            }

            if (studioHudController != null)
            {
                if (!string.IsNullOrWhiteSpace(studioHudController.CompanyName))
                {
                    datosEmpresa.nombreEmpresa = studioHudController.CompanyName.Trim();
                }
                if (!string.IsNullOrWhiteSpace(studioHudController.OwnerName))
                {
                    datosEmpresa.nombrePropietario = studioHudController.OwnerName.Trim();
                }

                datosEmpresa.dineroActualUSD = studioHudController.CurrentMoneyMxn;
                datosEmpresa.puntosInvestigacionActuales = Math.Max(0, studioHudController.CurrentResearchPoints);
                datosEmpresa.fansTotalesEstudio = Math.Max(0L, studioHudController.FansTotalesEstudio);
            }

            if (timeControlManager != null)
            {
                int dia = Mathf.Clamp(timeControlManager.CurrentDay, 1, 31);
                int mes = Mathf.Clamp(timeControlManager.CurrentMonth, 1, 12);
                int ano = timeControlManager.CurrentYear >= 2000 ? timeControlManager.CurrentYear : 2000;
                datosEmpresa.fechaActualPartida = new FechaCalendario(dia, mes, ano);
            }

            // Exportar juegos finalizados del estudio
            if (logicaVideoJuegos != null)
            {
                datosEmpresa.juegosDesarrollados = logicaVideoJuegos.ExportarJuegosDesarrollados();
            }
            else if (datosEmpresa.juegosDesarrollados == null)
            {
                datosEmpresa.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
            }

            // Exportar el proyecto actualmente en desarrollo (si existe)
            datosEmpresa.juegoEnDesarrollo = desarrolloManager != null
                ? desarrolloManager.ExportarEstadoDesarrollo()
                : new DatosDesarrolloGuardado { tieneProyectoActivo = false };
        }

        /// <summary>
        /// Sincroniza y devuelve los datos listos para serializar a JSON en el archivo de guardado.
        /// </summary>
        public DatosEmpresaJugador ExportarDatos()
        {
            SincronizarDesdeEstadoActual();
            return datosEmpresa;
        }

        /// <summary>
        /// Restaura el estado completo de la empresa del jugador desde un archivo guardado:
        /// identidad, fecha de fundación, catálogo de juegos desarrollados y desarrollo en curso.
        /// Compatible con partidas antiguas que aún no contaban con datosEmpresaJugadorJson.
        /// </summary>
        public void ImportarYRestaurarDatos(DatosEmpresaJugador datosGuardados, SaveSlotData respaldoSlot)
        {
            ResolverReferencias();

            int diaRespaldo = respaldoSlot != null && respaldoSlot.currentDay >= 1 ? Mathf.Clamp(respaldoSlot.currentDay, 1, 31) : 1;
            int mesRespaldo = respaldoSlot != null ? Mathf.Clamp(respaldoSlot.currentMonth, 1, 12) : 1;
            int anoRespaldo = respaldoSlot != null && respaldoSlot.currentYear >= 2000 ? respaldoSlot.currentYear : 2000;
            FechaCalendario fechaRespaldo = new FechaCalendario(diaRespaldo, mesRespaldo, anoRespaldo);

            if (datosGuardados != null)
            {
                datosEmpresa = datosGuardados;
                if (datosEmpresa.fechaFundacion.ano < 2000)
                {
                    datosEmpresa.fechaFundacion = new FechaCalendario(1, 1, 2000);
                }
                if (datosEmpresa.fechaActualPartida.ano < 2000)
                {
                    datosEmpresa.fechaActualPartida = fechaRespaldo;
                }
                if (datosEmpresa.juegosDesarrollados == null)
                {
                    datosEmpresa.juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>();
                }
                if (datosEmpresa.juegoEnDesarrollo == null)
                {
                    datosEmpresa.juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false };
                }
            }
            else
            {
                // Respaldo compatible para partidas guardadas antes de implementar EmpresaJugador
                long fansRespaldo = respaldoSlot != null
                    ? (respaldoSlot.fansTotalesEstudio > 0L ? respaldoSlot.fansTotalesEstudio : respaldoSlot.fans)
                    : 0L;

                datosEmpresa = new DatosEmpresaJugador
                {
                    nombreEmpresa = respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.studioName)
                        ? respaldoSlot.studioName.Trim()
                        : "NovaByte Studios",
                    nombrePropietario = respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.ownerName)
                        ? respaldoSlot.ownerName.Trim()
                        : "Alex Mercer",
                    fechaFundacion = new FechaCalendario(1, 1, 2000),
                    fechaActualPartida = fechaRespaldo,
                    dineroActualUSD = respaldoSlot != null ? respaldoSlot.money : StudioHUDController.StartingMoneyMxn,
                    puntosInvestigacionActuales = respaldoSlot != null ? Math.Max(0, respaldoSlot.researchPoints) : StudioHUDController.StartingResearchPoints,
                    fansTotalesEstudio = Math.Max(0L, fansRespaldo),
                    juegosDesarrollados = new List<VideoJuegos.DatosProyectoVideojuego>(),
                    juegoEnDesarrollo = new DatosDesarrolloGuardado { tieneProyectoActivo = false }
                };
            }

            bool tieneDesarrolloValido =
                datosEmpresa.juegoEnDesarrollo != null &&
                datosEmpresa.juegoEnDesarrollo.tieneProyectoActivo &&
                datosEmpresa.juegoEnDesarrollo.proyecto != null &&
                !string.IsNullOrWhiteSpace(datosEmpresa.juegoEnDesarrollo.proyecto.nombreVideojuego);

            VideoJuegos.DatosProyectoVideojuego proyectoActivo = tieneDesarrolloValido
                ? datosEmpresa.juegoEnDesarrollo.proyecto
                : null;

            // Restaurar historial de juegos desarrollados + referencia compartida al proyecto activo
            if (logicaVideoJuegos != null)
            {
                logicaVideoJuegos.RestaurarHistorialYProyectoActivo(datosEmpresa.juegosDesarrollados, proyectoActivo);
            }

            // Restaurar el ciclo vivo de desarrollo (barra, fase, Diseño/Tecnología/Bugs, burbujas y PanelDesarrolloHUD)
            if (tieneDesarrolloValido)
            {
                DesarrolloJuegoManager gestorDesarrollo = AsegurarDesarrolloManager();
                if (gestorDesarrollo != null)
                {
                    bool restaurado = gestorDesarrollo.RestaurarDesarrolloDesdeGuardado(datosEmpresa.juegoEnDesarrollo);
                    if (!restaurado && studioHudController != null)
                    {
                        studioHudController.SetNoActiveProject();
                    }
                }
            }
            else
            {
                if (studioHudController != null)
                {
                    studioHudController.SetNoActiveProject();
                }

                if (respaldoSlot != null && !string.IsNullOrWhiteSpace(respaldoSlot.activeProjectName))
                {
                    Debug.LogWarning($"[EmpresaJugador] La partida antigua '{respaldoSlot.slotId}' tenía '{respaldoSlot.activeProjectName}' sin datos de desarrollo serializados; se limpió a 'Sin proyecto' para evitar bloqueo.");
                }
            }
        }
    }
}
