using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum EstadoContratoExclusividad
    {
        OfertaPendiente = 0,
        AceptadoEnCartera = 1,
        Cumplido = 2,
        Fallido = 3
    }

    [Serializable]
    public class PerfilEmpresaExclusividad
    {
        public string nombreEmpresa;
        public int anoEntrada = 2000;
        [Tooltip("Año en que la compañía sale del mercado de consolas (0 = sigue activa).")]
        public int anoSalidaMercado = 0;
        public int umbralMinimoNota = 70;
        public float umbralMinimoHype = 50f;
        public long fansMinimosEstudio = 25_000L;
        public List<string> generosPreferidos = new List<string>();
        public List<string> tematicasPreferidas = new List<string>();
        public bool exigeGraficosAltosO60FPS = false;
        [Range(0, 100)] public int relacionActual = 0;
        public int mesesCooldown = 0;

        public bool EstaActivaEnMercado(int ano)
        {
            if (ano < anoEntrada) return false;
            if (anoSalidaMercado > 0 && ano >= anoSalidaMercado) return false;
            return true;
        }

        public PerfilEmpresaExclusividad()
        {
        }

        public PerfilEmpresaExclusividad(
            string nombreEmpresa,
            int anoEntrada,
            int umbralMinimoNota,
            float umbralMinimoHype,
            IEnumerable<string> generosPreferidos,
            IEnumerable<string> tematicasPreferidas,
            bool exigeGraficosAltosO60FPS = false,
            int anoSalidaMercado = 0,
            long fansMinimosEstudio = 25_000L)
        {
            this.nombreEmpresa = nombreEmpresa;
            this.anoEntrada = anoEntrada;
            this.anoSalidaMercado = anoSalidaMercado;
            this.umbralMinimoNota = umbralMinimoNota;
            this.umbralMinimoHype = umbralMinimoHype;
            this.fansMinimosEstudio = Math.Max(0L, fansMinimosEstudio);
            this.generosPreferidos = generosPreferidos != null ? new List<string>(generosPreferidos) : new List<string>();
            this.tematicasPreferidas = tematicasPreferidas != null ? new List<string>(tematicasPreferidas) : new List<string>();
            this.exigeGraficosAltosO60FPS = exigeGraficosAltosO60FPS;
            this.relacionActual = 0;
            this.mesesCooldown = 0;
        }
    }

    public class Exclusividad : MonoBehaviour
    {
        [Header("Perfiles Históricos de Compañías")]
        [SerializeField] private List<PerfilEmpresaExclusividad> perfilesEmpresas = new List<PerfilEmpresaExclusividad>();

        [Header("Exclusividades")]
        [SerializeField] private List<Empresas> exclusividadDisponibles = new List<Empresas>();
        [SerializeField] private List<Empresas> exclusividadFirmadas = new List<Empresas>();

        [Header("Reputación y Conflictos")]
        [SerializeField] private int conflictosAcumulados = 0;

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private ConsolasJuego consolasJuego;
        [SerializeField] private EmpresasConsolas empresasConsolas;

        private float _ultimoPorcentajeHype = 0f;
        private FechaCalendario _ultimaFechaRevisada = FechaCalendario.SinFecha;

        public IReadOnlyList<PerfilEmpresaExclusividad> PerfilesEmpresas
        {
            get
            {
                AsegurarPerfilesInicializados();
                return perfilesEmpresas;
            }
        }

        public IReadOnlyList<Empresas> ExclusividadDisponibles => exclusividadDisponibles;
        public IReadOnlyList<Empresas> ExclusividadFirmadas => exclusividadFirmadas;
        public int ConflictosAcumulados => conflictosAcumulados;
        public float UltimoPorcentajeHype => _ultimoPorcentajeHype;

        /// <summary>
        /// Factor de confianza comercial de las empresas (1.0 = sin conflictos; baja 15% por cada cancelación hasta un mínimo de 0.40).
        /// </summary>
        public float FactorConfianza => Mathf.Max(0.40f, 1f - (conflictosAcumulados * 0.15f));

        public const long HypeMaximoFans = 10_000_000L;
        public const float ProbabilidadEncargoEspecifico = 0.60f;
        public const int MesesCastigoCooldown = 12;

        public event Action OnExclusividadesActualizadas;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarPerfilesInicializados();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            AsegurarPerfilesInicializados();
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
                timeControlManager.OnDateChanged += HandleDateChanged;
                LimpiarOfertasDeEmpresasInactivas(ObtenerFechaActualJuego());
            }
            if (empresasConsolas != null)
            {
                empresasConsolas.OnEmpresasPartidaActualizadas -= HandleEmpresasPartidaActualizadas;
                empresasConsolas.OnEmpresasPartidaActualizadas += HandleEmpresasPartidaActualizadas;
            }
        }

        private void OnDisable()
        {
            if (timeControlManager != null)
            {
                timeControlManager.OnDateChanged -= HandleDateChanged;
            }
            if (empresasConsolas != null)
            {
                empresasConsolas.OnEmpresasPartidaActualizadas -= HandleEmpresasPartidaActualizadas;
            }
        }

        private void HandleEmpresasPartidaActualizadas()
        {
            SincronizarPerfilesConEmpresasConsolas();
            LimpiarOfertasDeEmpresasInactivas(ObtenerFechaActualJuego());
        }

        private void HandleDateChanged(int day, int month, int year)
        {
            FechaCalendario f = new FechaCalendario(day, month, year);
            if (f != _ultimaFechaRevisada)
            {
                _ultimaFechaRevisada = f;
                LimpiarOfertasDeEmpresasInactivas(f);
            }
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>(FindObjectsInactive.Include);
            }
            if (timeControlManager == null)
            {
                timeControlManager = GetComponent<TimeControlManager>() ?? FindAnyObjectByType<TimeControlManager>(FindObjectsInactive.Include);
            }
            if (consolasJuego == null)
            {
                consolasJuego = GetComponent<ConsolasJuego>() ?? FindAnyObjectByType<ConsolasJuego>(FindObjectsInactive.Include);
            }
            if (empresasConsolas == null)
            {
                empresasConsolas = GetComponent<EmpresasConsolas>() ?? FindAnyObjectByType<EmpresasConsolas>(FindObjectsInactive.Include);
            }
        }

        public FechaCalendario ObtenerFechaActualJuego()
        {
            ResolverReferencias();
            return timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : new FechaCalendario(1, 1, 2000);
        }

        public int ObtenerAnoActualJuego()
        {
            return ObtenerFechaActualJuego().ano;
        }

        /// <summary>
        /// Verifica si una compañía está presente en esta partida y tiene al menos una consola activa
        /// O una próxima consola a <= 18 meses (elegible para contrato DevKit) en la fecha consultada.
        /// </summary>
        public bool EstaEmpresaActivaEnFecha(PerfilEmpresaExclusividad perfil, FechaCalendario fecha, bool incluirVentanaDevKit = false)
        {
            if (perfil == null) return false;

            if (empresasConsolas != null && !empresasConsolas.EstaEmpresaEnPartida(perfil.nombreEmpresa))
            {
                return false;
            }

            if (consolasJuego != null)
            {
                return incluirVentanaDevKit
                    ? consolasJuego.TieneConsolaActivaOProximaLaEmpresa(perfil.nombreEmpresa, fecha)
                    : consolasJuego.TieneConsolaActivaLaEmpresa(perfil.nombreEmpresa, fecha);
            }

            // Respaldo con fechas exactas del catálogo maestro si no hay instancia de ConsolasJuego
            ConsolasJuego.ObtenerVentanaHistoricaEmpresa(perfil.nombreEmpresa, out FechaCalendario inicio, out FechaCalendario fin);
            if (inicio.EsValida)
            {
                if (incluirVentanaDevKit && fecha < inicio)
                {
                    return DatosConsola.FechaEstaDentroDeMeses(fecha, inicio, DatosConsola.MesesVentanaDevKitProximaConsola);
                }
                if (fecha < inicio) return false;
                if (fin.EsValida && fecha >= fin) return false;
                return true;
            }

            return perfil.EstaActivaEnMercado(fecha.ano);
        }

        public bool EstaEmpresaActivaEnAno(PerfilEmpresaExclusividad perfil, int ano)
        {
            if (perfil == null) return false;

            if (empresasConsolas != null && !empresasConsolas.EstaEmpresaEnPartida(perfil.nombreEmpresa))
            {
                return false;
            }

            if (consolasJuego != null)
            {
                return consolasJuego.TieneConsolaActivaLaEmpresa(perfil.nombreEmpresa, ano);
            }

            return perfil.EstaActivaEnMercado(ano);
        }

        /// <summary>
        /// Elimina ofertas pendientes de compañías que ya salieron del mercado o no participan en esta partida.
        /// </summary>
        public void LimpiarOfertasDeEmpresasInactivas(FechaCalendario? fecha = null)
        {
            AsegurarPerfilesInicializados();
            if (exclusividadDisponibles == null || exclusividadDisponibles.Count == 0) return;

            FechaCalendario fechaEfectiva = fecha ?? ObtenerFechaActualJuego();
            bool huboCambios = false;

            for (int i = exclusividadDisponibles.Count - 1; i >= 0; i--)
            {
                Empresas oferta = exclusividadDisponibles[i];
                PerfilEmpresaExclusividad perfil = oferta != null ? ObtenerPerfilEmpresa(oferta.nombreEmpresa) : null;
                if (perfil == null || !EstaEmpresaActivaEnFecha(perfil, fechaEfectiva, incluirVentanaDevKit: oferta.esProximaConsolaDevKit))
                {
                    exclusividadDisponibles.RemoveAt(i);
                    huboCambios = true;
                }
            }

            if (huboCambios)
            {
                OnExclusividadesActualizadas?.Invoke();
            }
        }

        public void LimpiarOfertasDeEmpresasInactivas(int ano)
        {
            FechaCalendario f = ano >= 1990 ? new FechaCalendario(1, 7, ano) : ObtenerFechaActualJuego();
            LimpiarOfertasDeEmpresasInactivas(f);
        }

        /// <summary>
        /// Sincroniza la lista de perfiles runtime (relación 0-100 y cooldown) tomando como única
        /// fuente de verdad el catálogo maestro de EmpresasConsolas.cs y las ventanas históricas de ConsolasJuego.cs.
        /// </summary>
        private void AsegurarPerfilesInicializados()
        {
            if (perfilesEmpresas == null)
            {
                perfilesEmpresas = new List<PerfilEmpresaExclusividad>();
            }

            IReadOnlyList<DefinicionEmpresaConsola> catalogo = empresasConsolas != null
                ? empresasConsolas.CatalogoMaestro
                : EmpresasConsolas.CrearCatalogoMaestroEmpresas();

            for (int i = 0; i < catalogo.Count; i++)
            {
                DefinicionEmpresaConsola def = catalogo[i];
                if (def == null) continue;

                ConsolasJuego.ObtenerVentanaHistoricaEmpresa(def.nombreEmpresa, out FechaCalendario inicio, out FechaCalendario fin);
                int anoEntrada = inicio.EsValida ? inicio.ano : 2000;
                int anoSalida = fin.EsValida ? fin.ano : 0;

                PerfilEmpresaExclusividad existente = null;
                for (int j = 0; j < perfilesEmpresas.Count; j++)
                {
                    if (perfilesEmpresas[j] != null && def.CoincideCon(perfilesEmpresas[j].nombreEmpresa))
                    {
                        existente = perfilesEmpresas[j];
                        break;
                    }
                }

                if (existente != null)
                {
                    // Preservar relacionActual y mesesCooldown, actualizando metadatos desde la fuente única
                    existente.nombreEmpresa = def.nombreEmpresa;
                    existente.anoEntrada = anoEntrada;
                    existente.anoSalidaMercado = anoSalida;
                    existente.umbralMinimoNota = def.umbralMinimoNota;
                    existente.umbralMinimoHype = def.umbralMinimoHype;
                    existente.fansMinimosEstudio = def.fansMinimosEstudio;
                    existente.exigeGraficosAltosO60FPS = def.exigeGraficosAltosO60FPS;
                }
                else
                {
                    perfilesEmpresas.Add(new PerfilEmpresaExclusividad(
                        nombreEmpresa: def.nombreEmpresa,
                        anoEntrada: anoEntrada,
                        umbralMinimoNota: def.umbralMinimoNota,
                        umbralMinimoHype: def.umbralMinimoHype,
                        generosPreferidos: def.generosPreferidos,
                        tematicasPreferidas: def.tematicasPreferidas,
                        exigeGraficosAltosO60FPS: def.exigeGraficosAltosO60FPS,
                        anoSalidaMercado: anoSalida,
                        fansMinimosEstudio: def.fansMinimosEstudio));
                }
            }
        }

        private void SincronizarPerfilesConEmpresasConsolas()
        {
            AsegurarPerfilesInicializados();
        }

        /// <summary>
        /// Devuelve el perfil de relación e historial de una compañía por nombre (sin distinguir mayúsculas/minúsculas).
        /// </summary>
        public PerfilEmpresaExclusividad ObtenerPerfilEmpresa(string nombreEmpresa)
        {
            AsegurarPerfilesInicializados();

            if (string.IsNullOrWhiteSpace(nombreEmpresa))
            {
                return null;
            }

            string buscadoNorm = EmpresasConsolas.NormalizarClave(nombreEmpresa);
            for (int i = 0; i < perfilesEmpresas.Count; i++)
            {
                PerfilEmpresaExclusividad perfil = perfilesEmpresas[i];
                if (perfil != null && EmpresasConsolas.NormalizarClave(perfil.nombreEmpresa) == buscadoNorm)
                {
                    return perfil;
                }
            }

            return null;
        }

        /// <summary>
        /// Reinicia ofertas, contratos firmados, conflictos, relaciones y cooldowns al comenzar una partida nueva.
        /// </summary>
        public void ReiniciarParaNuevaPartida()
        {
            exclusividadDisponibles.Clear();
            exclusividadFirmadas.Clear();
            conflictosAcumulados = 0;
            _ultimoPorcentajeHype = 0f;

            AsegurarPerfilesInicializados();
            for (int i = 0; i < perfilesEmpresas.Count; i++)
            {
                if (perfilesEmpresas[i] == null) continue;
                perfilesEmpresas[i].relacionActual = 0;
                perfilesEmpresas[i].mesesCooldown = 0;
            }

            OnExclusividadesActualizadas?.Invoke();
        }

        /// <summary>
        /// Reduce en 1 mes el castigo de enfriamiento (cooldown) de todas las empresas penalizadas (mínimo 0).
        /// </summary>
        public void AvanzarMesCooldowns()
        {
            AsegurarPerfilesInicializados();

            bool huboCambio = false;
            for (int i = 0; i < perfilesEmpresas.Count; i++)
            {
                PerfilEmpresaExclusividad perfil = perfilesEmpresas[i];
                if (perfil != null && perfil.mesesCooldown > 0)
                {
                    perfil.mesesCooldown = Mathf.Max(0, perfil.mesesCooldown - 1);
                    huboCambio = true;
                }
            }

            if (huboCambio)
            {
                OnExclusividadesActualizadas?.Invoke();
            }
        }

        /// <summary>
        /// Calcula el porcentaje de Hype (0–100%) usando el techo de fans especificado
        /// (por defecto HypeMaximoFans para mantener compatibilidad con llamadas previas).
        /// </summary>
        public float AyudaHype(long fansEsperando, long techoFans = HypeMaximoFans)
        {
            if (techoFans <= 0L || fansEsperando <= 0L)
            {
                return 0f;
            }

            return Mathf.Clamp((fansEsperando / (float)techoFans) * 100f, 0f, 100f);
        }

        /// <summary>
        /// Calcula el porcentaje de Hype (0–100%) ajustado al techo de fans según la escala del proyecto:
        /// Indie = 500,000 | AA = 2,500,000 | AAA = 10,000,000.
        /// </summary>
        public float AyudaHype(long fansEsperando, EscalaProduccion escala)
        {
            return AyudaHype(fansEsperando, SistemaHype.ObtenerTechoFansPorEscala(escala));
        }

        /// <summary>
        /// Genera ofertas de exclusividad filtrando perfiles históricos por:
        /// - Presencia en la partida actual y consola activa o próxima a <= 18 meses (DevKit)
        /// - Fans mínimos permanentes del estudio (Segaia/Microbox 10K, Aleatorias 25K, Sonymax 50K, Ninvento 100K)
        /// - Cooldown activo y umbral de Hype (usuarios interesados vs. techo) o nota del último juego.
        /// Vincula cada oferta a una consola específica (idConsolaObjetivo), requisitos técnicos de época
        /// y un bono gratuito de exposición (+25% a +40%).
        /// </summary>
        public void GenerarOfertasPorHype(
            long usuariosInteresados,
            int notaUltimoJuego = 80,
            int anoActual = -1,
            EscalaProduccion escalaProyecto = EscalaProduccion.TripleA,
            long fansEstudioOverride = -1L)
        {
            ResolverReferencias();
            AsegurarPerfilesInicializados();
            SincronizarPerfilesConEmpresasConsolas();

            FechaCalendario fechaReloj = ObtenerFechaActualJuego();
            bool usaFechaExactaReloj = anoActual < 1990 || anoActual == fechaReloj.ano;
            FechaCalendario fechaEfectiva = usaFechaExactaReloj
                ? fechaReloj
                : new FechaCalendario(1, 12, anoActual);
            int anoEfectivo = fechaEfectiva.ano;
            _ultimaFechaRevisada = fechaEfectiva;

            long fansEstudioActuales = fansEstudioOverride >= 0L
                ? fansEstudioOverride
                : (studioHudController != null ? studioHudController.FansTotalesEstudio : 0L);

            float porcentajeHype = AyudaHype(usuariosInteresados, escalaProyecto);
            _ultimoPorcentajeHype = porcentajeHype;

            exclusividadDisponibles.Clear();

            // 1. Filtrar compañías elegibles según presencia en partida, consolas activas/próximas (<= 18m),
            //    fans mínimos del estudio, cooldown y hype/nota
            List<PerfilEmpresaExclusividad> perfilesElegibles = new List<PerfilEmpresaExclusividad>();
            for (int i = 0; i < perfilesEmpresas.Count; i++)
            {
                PerfilEmpresaExclusividad perfil = perfilesEmpresas[i];
                if (perfil == null) continue;
                bool activaOProxima = usaFechaExactaReloj
                    ? EstaEmpresaActivaEnFecha(perfil, fechaEfectiva, incluirVentanaDevKit: true)
                    : (EstaEmpresaActivaEnAno(perfil, anoEfectivo) ||
                       (consolasJuego != null && consolasJuego.ObtenerProximaConsolaDeEmpresa(perfil.nombreEmpresa, fechaEfectiva) != null));
                if (!activaOProxima) continue;
                if (perfil.mesesCooldown > 0) continue;

                // Requisito obligatorio de fans permanentes del estudio
                if (fansEstudioActuales < perfil.fansMinimosEstudio) continue;

                bool cumpleHypeONota = porcentajeHype >= perfil.umbralMinimoHype || notaUltimoJuego >= perfil.umbralMinimoNota;
                if (!cumpleHypeONota) continue;

                perfilesElegibles.Add(perfil);
            }

            if (perfilesElegibles.Count == 0)
            {
                Debug.Log($"[Exclusividad] Ninguna compañía elegible para ofertar (Fans Estudio: {fansEstudioActuales:N0}, Hype: {porcentajeHype:0.#}%, Nota: {notaUltimoJuego}, Fecha: {fechaEfectiva}).");
                OnExclusividadesActualizadas?.Invoke();
                return;
            }

            // 2. Determinar escala base según el tramo de Hype
            int minPuntos;
            int maxPuntos;
            float minDinero;
            float maxDinero;
            int minAnos;
            int maxAnos;
            int minOfertas;
            int maxOfertas;

            if (porcentajeHype < 50f)
            {
                // Elegibles por prestigio/nota del último juego aunque el Hype sea bajo
                minPuntos = 15;
                maxPuntos = 25;

                minDinero = 350_000f;
                maxDinero = 750_000f;

                minAnos = 1;
                maxAnos = 2;

                minOfertas = 1;
                maxOfertas = 2;
            }
            else if (porcentajeHype <= 59f)
            {
                minPuntos = 20;
                maxPuntos = 30;

                minDinero = 500_000f;
                maxDinero = 1_000_000f;

                minAnos = 1;
                maxAnos = 2;

                minOfertas = 1;
                maxOfertas = 2;
            }
            else if (porcentajeHype <= 69f)
            {
                minPuntos = 30;
                maxPuntos = 40;

                minDinero = 1_000_000f;
                maxDinero = 5_000_000f;

                minAnos = 2;
                maxAnos = 3;

                minOfertas = 2;
                maxOfertas = 3;
            }
            else if (porcentajeHype <= 79f)
            {
                minPuntos = 50;
                maxPuntos = 70;

                minDinero = 10_000_000f;
                maxDinero = 50_000_000f;

                minAnos = 3;
                maxAnos = 4;

                minOfertas = 2;
                maxOfertas = 3;
            }
            else
            {
                minPuntos = 71;
                maxPuntos = 100;

                minDinero = 51_000_000f;
                maxDinero = 100_000_000f;

                minAnos = 0; // 0 = Exclusividad Permanente
                maxAnos = 0;

                minOfertas = 3;
                maxOfertas = perfilesElegibles.Count;
            }

            // Mezclar perfiles elegibles para evitar ofertas duplicadas de la misma compañía
            for (int i = perfilesElegibles.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                PerfilEmpresaExclusividad temp = perfilesElegibles[i];
                perfilesElegibles[i] = perfilesElegibles[j];
                perfilesElegibles[j] = temp;
            }

            int limiteMin = Mathf.Min(minOfertas, perfilesElegibles.Count);
            int limiteMax = Mathf.Min(maxOfertas, perfilesElegibles.Count);
            int cantidadOfertas = Mathf.Clamp(UnityEngine.Random.Range(limiteMin, limiteMax + 1), 1, perfilesElegibles.Count);
            float factorConfianza = FactorConfianza;

            for (int i = 0; i < cantidadOfertas; i++)
            {
                PerfilEmpresaExclusividad perfil = perfilesElegibles[i];
                float multRelacion = 1f + (Mathf.Clamp(perfil.relacionActual, 0, 100) / 100f);

                int puntosBase = UnityEngine.Random.Range(minPuntos, maxPuntos + 1);
                int puntosFinales = Mathf.Max(5, Mathf.RoundToInt(puntosBase * factorConfianza * multRelacion));

                float dineroBase = UnityEngine.Random.Range(minDinero, maxDinero);
                // Redondear a múltiplos de $10,000 USD para cifras limpias en UI
                float dineroFinal = Mathf.Round((dineroBase * factorConfianza * multRelacion) / 10_000f) * 10_000f;

                int duracion = (minAnos == 0 && maxAnos == 0)
                    ? 0
                    : UnityEngine.Random.Range(minAnos, maxAnos + 1);

                // Seleccionar consola específica objetivo (vigente más reciente o próxima a <= 18 meses DevKit)
                bool esProximaDevKit = false;
                DatosConsola consolaObjetivo = consolasJuego != null
                    ? consolasJuego.SeleccionarConsolaObjetivoParaExclusividad(perfil.nombreEmpresa, fechaEfectiva, out esProximaDevKit)
                    : null;

                ConsolasJuego.ObtenerRequisitosTecnicosPorEpoca(
                    consolaObjetivo,
                    perfil.exigeGraficosAltosO60FPS,
                    out ResolucionObjetivo resMin,
                    out RendimientoFPS fpsMin);

                float bonoExposicionMkt = Mathf.Round(UnityEngine.Random.Range(
                    SistemaHype.BonoExposicionExclusividadMin,
                    SistemaHype.BonoExposicionExclusividadMax) * 100f) / 100f;

                Empresas nuevaOferta = new Empresas(perfil.nombreEmpresa, puntosFinales, dineroFinal, duracion)
                {
                    idConsolaObjetivo = consolaObjetivo != null ? consolaObjetivo.idConsola : "",
                    nombreConsolaObjetivo = consolaObjetivo != null ? consolaObjetivo.nombreConsola : perfil.nombreEmpresa,
                    esProximaConsolaDevKit = esProximaDevKit,
                    bonoExposicionMarketingPorcentaje = bonoExposicionMkt,
                    resolucionMinimaRequerida = resMin,
                    fpsMinimosRequeridos = fpsMin,
                    notaMetaBono = CalcularNotaMetaBono(perfil.umbralMinimoNota),
                    incluyeMarketingGratis = true,
                    exigeGraficosAltosO60FPS = perfil.exigeGraficosAltosO60FPS,
                    estado = EstadoContratoExclusividad.OfertaPendiente,
                    nombreJuegoVinculado = ""
                };

                // 60% de probabilidad de encargo específico (género + temática preferida de esa compañía)
                if (UnityEngine.Random.value < ProbabilidadEncargoEspecifico)
                {
                    if (perfil.generosPreferidos != null && perfil.generosPreferidos.Count > 0)
                    {
                        nuevaOferta.idGeneroRequerido = perfil.generosPreferidos[UnityEngine.Random.Range(0, perfil.generosPreferidos.Count)];
                    }

                    if (perfil.tematicasPreferidas != null && perfil.tematicasPreferidas.Count > 0)
                    {
                        nuevaOferta.idTematicaRequerida = perfil.tematicasPreferidas[UnityEngine.Random.Range(0, perfil.tematicasPreferidas.Count)];
                    }
                }

                // Bono de éxito (30%–50% del pago base redondeado a múltiplos de $10,000 USD y 10–30 PTS)
                float factorBono = UnityEngine.Random.Range(0.30f, 0.50f);
                nuevaOferta.bonoExitoUSD = Mathf.Max(10_000f, Mathf.Round((dineroFinal * factorBono) / 10_000f) * 10_000f);
                nuevaOferta.bonoExitoPTS = UnityEngine.Random.Range(10, 31);

                exclusividadDisponibles.Add(nuevaOferta);
            }

            Debug.Log($"[Exclusividad] Generadas {exclusividadDisponibles.Count} oferta(s) (Hype: {porcentajeHype:0.#}%, Nota: {notaUltimoJuego}, Año: {anoEfectivo}, Confianza: {Mathf.RoundToInt(factorConfianza * 100f)}%).");
            OnExclusividadesActualizadas?.Invoke();
        }

        private static int CalcularNotaMetaBono(int umbralMinimoNota)
        {
            if (umbralMinimoNota >= 90) return 90;
            if (umbralMinimoNota >= 85) return 85;
            if (umbralMinimoNota >= 75) return 80;
            return 75;
        }

        /// <summary>
        /// Acepta una oferta de exclusividad disponible, la marca como AceptadoEnCartera,
        /// la agrega a exclusividadFirmadas (permitiendo múltiples contratos en cartera)
        /// y suma los puntos de investigación y el dinero en USD al estudio.
        /// </summary>
        public bool AceptarExclusividad(int indiceOferta)
        {
            if (indiceOferta < 0 || indiceOferta >= exclusividadDisponibles.Count)
            {
                return false;
            }

            ResolverReferencias();
            AsegurarPerfilesInicializados();

            Empresas elegida = exclusividadDisponibles[indiceOferta];
            exclusividadDisponibles.RemoveAt(indiceOferta);

            elegida.estado = EstadoContratoExclusividad.AceptadoEnCartera;
            exclusividadFirmadas.Add(elegida);

            if (studioHudController != null)
            {
                studioHudController.SumarDinero((long)Mathf.Round(elegida.pagoExclusividadUSD));
                studioHudController.SumarPuntosInvestigacion(elegida.pntInvestigacion);
            }

            Debug.Log($"[Exclusividad] Contrato firmado con {elegida.nombreEmpresa} para {elegida.ObtenerEtiquetaObjetivo()} ({elegida.ObtenerTextoDuracion()}, Meta: {elegida.notaMetaBono}, Bono Expo: +{Mathf.RoundToInt(elegida.bonoExposicionMarketingPorcentaje * 100f)}%): +${elegida.pagoExclusividadUSD:N0} USD y +{elegida.pntInvestigacion} PTS.");
            OnExclusividadesActualizadas?.Invoke();
            return true;
        }

        /// <summary>
        /// Devuelve el contrato firmado más reciente que siga activo en cartera (AceptadoEnCartera), o null si no hay ninguno.
        /// </summary>
        public Empresas ObtenerContratoActivoEnCartera()
        {
            if (exclusividadFirmadas == null) return null;
            for (int i = exclusividadFirmadas.Count - 1; i >= 0; i--)
            {
                Empresas c = exclusividadFirmadas[i];
                if (c != null && c.estado == EstadoContratoExclusividad.AceptadoEnCartera)
                {
                    return c;
                }
            }
            return null;
        }

        /// <summary>
        /// Indica si el jugador posee un contrato activo con acceso anticipado DevKit para la consola indicada.
        /// </summary>
        public bool TieneDevKitActivoParaConsola(string idConsola, out Empresas contratoDevKit)
        {
            contratoDevKit = null;
            if (string.IsNullOrWhiteSpace(idConsola) || exclusividadFirmadas == null) return false;

            string norm = EmpresasConsolas.NormalizarClave(idConsola);
            for (int i = exclusividadFirmadas.Count - 1; i >= 0; i--)
            {
                Empresas c = exclusividadFirmadas[i];
                if (c == null || c.estado != EstadoContratoExclusividad.AceptadoEnCartera) continue;
                if (!c.esProximaConsolaDevKit || string.IsNullOrWhiteSpace(c.idConsolaObjetivo)) continue;

                if (EmpresasConsolas.NormalizarClave(c.idConsolaObjetivo) == norm)
                {
                    contratoDevKit = c;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Devuelve la lista de consolas futuras habilitadas anticipadamente por contratos DevKit firmados en cartera.
        /// </summary>
        public List<DatosConsola> ObtenerConsolasDevKitHabilitadas(ConsolasJuego gestorConsolas, FechaCalendario fecha)
        {
            List<DatosConsola> res = new List<DatosConsola>();
            if (exclusividadFirmadas == null) return res;

            HashSet<string> vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < exclusividadFirmadas.Count; i++)
            {
                Empresas contrato = exclusividadFirmadas[i];
                if (contrato == null || contrato.estado != EstadoContratoExclusividad.AceptadoEnCartera) continue;
                if (!contrato.esProximaConsolaDevKit || string.IsNullOrWhiteSpace(contrato.idConsolaObjetivo)) continue;

                DatosConsola consola = ConsolasJuego.ObtenerConsolaGlobalPorId(contrato.idConsolaObjetivo, gestorConsolas);
                if (consola == null) continue;
                // Solo incluirla como anticipada si todavía no ha salido al mercado
                if (consola.EvaluarEstadoEnFecha(fecha) == EstadoCicloConsola.NoLanzada && vistas.Add(consola.idConsola))
                {
                    res.Add(consola);
                }
            }
            return res;
        }

        /// <summary>
        /// Valida manualmente si un contrato en cartera puede vincularse al proyecto actual del jugador,
        /// verificando estado activo, coincidencia de plataforma con la compañía y (si es encargo específico)
        /// coincidencia de género y temática requeridos.
        /// </summary>
        public bool ValidarContratoParaProyecto(
            Empresas contrato,
            string idGenero,
            string idTematica,
            string plataformaElegida,
            out string motivoRechazo)
        {
            if (contrato == null)
            {
                motivoRechazo = "No se seleccionó ningún contrato de exclusividad.";
                return false;
            }

            if (contrato.estado != EstadoContratoExclusividad.AceptadoEnCartera)
            {
                motivoRechazo = $"El contrato con {contrato.nombreEmpresa} no está activo en cartera (estado actual: {contrato.estado}).";
                return false;
            }

            string empresaContrato = (contrato.nombreEmpresa ?? string.Empty).Trim();
            string plat = (plataformaElegida ?? string.Empty).Trim();
            bool coincidePlataforma = false;

            if (!string.IsNullOrWhiteSpace(contrato.idConsolaObjetivo))
            {
                string normPlat = EmpresasConsolas.NormalizarClave(plat);
                string normIdObj = EmpresasConsolas.NormalizarClave(contrato.idConsolaObjetivo);
                string normNomObj = EmpresasConsolas.NormalizarClave(contrato.nombreConsolaObjetivo);
                coincidePlataforma = !string.IsNullOrEmpty(normPlat) &&
                                     (normPlat == normIdObj ||
                                      (!string.IsNullOrEmpty(normNomObj) && normPlat == normNomObj));
            }

            if (!coincidePlataforma && string.IsNullOrWhiteSpace(contrato.idConsolaObjetivo))
            {
                coincidePlataforma = !string.IsNullOrEmpty(empresaContrato) &&
                                     !string.IsNullOrEmpty(plat) &&
                                     (string.Equals(plat, empresaContrato, StringComparison.OrdinalIgnoreCase) ||
                                      plat.StartsWith(empresaContrato + " ", StringComparison.OrdinalIgnoreCase) ||
                                      plat.StartsWith(empresaContrato + "•", StringComparison.OrdinalIgnoreCase) ||
                                      plat.StartsWith(empresaContrato, StringComparison.OrdinalIgnoreCase));
            }

            if (!coincidePlataforma)
            {
                string esperado = !string.IsNullOrWhiteSpace(contrato.nombreConsolaObjetivo)
                    ? $"{contrato.nombreConsolaObjetivo} ({contrato.nombreEmpresa})"
                    : contrato.nombreEmpresa;
                motivoRechazo = $"El contrato exige lanzar en {esperado} (elegida: {(string.IsNullOrEmpty(plat) ? "Ninguna" : plat)}).";
                return false;
            }

            if (!string.IsNullOrEmpty(contrato.idGeneroRequerido))
            {
                string gen = (idGenero ?? string.Empty).Trim();
                if (!string.Equals(gen, contrato.idGeneroRequerido.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    motivoRechazo = $"El encargo de {contrato.nombreEmpresa} exige el género '{contrato.idGeneroRequerido}' (actual: '{gen}').";
                    return false;
                }
            }

            if (!string.IsNullOrEmpty(contrato.idTematicaRequerida))
            {
                string tem = (idTematica ?? string.Empty).Trim();
                if (!string.Equals(tem, contrato.idTematicaRequerida.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    motivoRechazo = $"El encargo de {contrato.nombreEmpresa} exige la temática '{contrato.idTematicaRequerida}' (actual: '{tem}').";
                    return false;
                }
            }

            motivoRechazo = "";
            return true;
        }

        /// <summary>
        /// Sobrecarga de validación que además verifica el requisito técnico de compañías obsesionadas
        /// con la tecnología y el rendimiento (como Vortex Systems: gráficos altos o 60+ FPS).
        /// </summary>
        public bool ValidarContratoParaProyecto(
            Empresas contrato,
            string idGenero,
            string idTematica,
            string plataformaElegida,
            bool tieneGraficosAltos,
            bool tiene60FpsOMas,
            out string motivoRechazo)
        {
            if (!ValidarContratoParaProyecto(contrato, idGenero, idTematica, plataformaElegida, out motivoRechazo))
            {
                return false;
            }

            if (contrato.exigeGraficosAltosO60FPS && !tieneGraficosAltos && !tiene60FpsOMas)
            {
                motivoRechazo = $"El contrato con {contrato.nombreEmpresa} exige Gráficos Altos (o Ultra) o rendimiento de 60+ FPS.";
                return false;
            }

            motivoRechazo = "";
            return true;
        }

        /// <summary>
        /// Evalúa un contrato directamente contra un DatosProyectoVideojuego completo,
        /// incluyendo consola objetivo, requisitos técnicos de época (resolución/FPS) y
        /// exigencias técnicas adicionales (Gráficos Altos o 60+ FPS).
        /// </summary>
        public bool ValidarContratoParaProyecto(
            Empresas contrato,
            VideoJuegos.DatosProyectoVideojuego proyecto,
            string plataformaElegida,
            out string motivoRechazo)
        {
            if (proyecto == null)
            {
                motivoRechazo = "No hay un proyecto configurado para validar el contrato.";
                return false;
            }

            bool tieneGraficosAltos = TieneGraficosAltos(proyecto.calidadGrafica);
            bool tiene60FpsOMas = proyecto.calidadTecnica != null &&
                                  proyecto.calidadTecnica.rendimientoFPS >= RendimientoFPS.FPS60;

            if (!ValidarContratoParaProyecto(
                contrato,
                proyecto.idGenero,
                proyecto.idTematica,
                plataformaElegida,
                tieneGraficosAltos,
                tiene60FpsOMas,
                out motivoRechazo))
            {
                return false;
            }

            // Requisitos técnicos acordes a la época de la consola objetivo (resolución y FPS)
            if (proyecto.calidadTecnica != null)
            {
                if (proyecto.calidadTecnica.resolucionObjetivo < contrato.resolucionMinimaRequerida)
                {
                    motivoRechazo = $"El contrato para {contrato.ObtenerEtiquetaObjetivo()} exige resolución mínima {CalidadTecnicaJuegos.FormatearResolucion(contrato.resolucionMinimaRequerida)}.";
                    return false;
                }

                if (proyecto.calidadTecnica.rendimientoFPS < contrato.fpsMinimosRequeridos)
                {
                    motivoRechazo = $"El contrato para {contrato.ObtenerEtiquetaObjetivo()} exige rendimiento mínimo de {CalidadTecnicaJuegos.FormatearFPS(contrato.fpsMinimosRequeridos)}.";
                    return false;
                }
            }

            motivoRechazo = "";
            return true;
        }

        public static bool TieneGraficosAltos(DatosCalidadGraficaProyecto graficos)
        {
            if (graficos == null) return false;
            return graficos.texturas >= NivelCalidadGrafica.Alto ||
                   graficos.iluminacion >= NivelCalidadGrafica.Alto ||
                   graficos.efectosVisuales >= NivelCalidadGrafica.Alto;
        }

        /// <summary>
        /// Evalúa un contrato al lanzar el juego vinculado según su nota final:
        /// - >= notaMetaBono: Cumplido, +20 relación y pago de bonoExitoUSD + bonoExitoPTS.
        /// - >= notaMetaBono - 10: Cumplido sin bono, +8 relación.
        /// - < notaMetaBono - 10: Fallido, -20 relación y 12 meses de cooldown.
        /// </summary>
        public void EvaluarResultadoContrato(Empresas contrato, string nombreJuego, int notaFinalObtenida)
        {
            if (contrato == null)
            {
                return;
            }

            ResolverReferencias();
            AsegurarPerfilesInicializados();

            contrato.nombreJuegoVinculado = nombreJuego ?? string.Empty;
            PerfilEmpresaExclusividad perfil = ObtenerPerfilEmpresa(contrato.nombreEmpresa);

            if (notaFinalObtenida >= contrato.notaMetaBono)
            {
                contrato.estado = EstadoContratoExclusividad.Cumplido;
                if (perfil != null)
                {
                    perfil.relacionActual = Mathf.Clamp(perfil.relacionActual + 20, 0, 100);
                }

                if (studioHudController != null)
                {
                    if (contrato.bonoExitoUSD > 0f)
                    {
                        studioHudController.SumarDinero((long)Mathf.Round(contrato.bonoExitoUSD));
                    }
                    if (contrato.bonoExitoPTS > 0)
                    {
                        studioHudController.SumarPuntosInvestigacion(contrato.bonoExitoPTS);
                    }
                }

                Debug.Log($"[Exclusividad] ¡Contrato con {contrato.nombreEmpresa} CUMPLIDO CON BONO por '{contrato.nombreJuegoVinculado}' (Nota {notaFinalObtenida}/{contrato.notaMetaBono})! +${contrato.bonoExitoUSD:N0} USD, +{contrato.bonoExitoPTS} PTS y +20 relación.");
            }
            else if (notaFinalObtenida >= contrato.notaMetaBono - 10)
            {
                contrato.estado = EstadoContratoExclusividad.Cumplido;
                if (perfil != null)
                {
                    perfil.relacionActual = Mathf.Clamp(perfil.relacionActual + 8, 0, 100);
                }

                Debug.Log($"[Exclusividad] Contrato con {contrato.nombreEmpresa} CUMPLIDO (sin bono) por '{contrato.nombreJuegoVinculado}' (Nota {notaFinalObtenida}/{contrato.notaMetaBono}). +8 relación.");
            }
            else
            {
                contrato.estado = EstadoContratoExclusividad.Fallido;
                if (perfil != null)
                {
                    perfil.relacionActual = Mathf.Clamp(perfil.relacionActual - 20, 0, 100);
                    perfil.mesesCooldown = MesesCastigoCooldown;
                }

                Debug.Log($"[Exclusividad] Contrato con {contrato.nombreEmpresa} FALLIDO por '{contrato.nombreJuegoVinculado}' (Nota {notaFinalObtenida}, meta {contrato.notaMetaBono}). -20 relación y {MesesCastigoCooldown} meses de cooldown.");
            }

            OnExclusividadesActualizadas?.Invoke();
        }

        /// <summary>
        /// Cancela una exclusividad ya firmada. Incrementa los conflictos acumulados,
        /// reduce en -25 la relación con esa compañía y le aplica 12 meses de cooldown.
        /// </summary>
        public bool CancelarExclusividad(int indiceFirmada)
        {
            if (indiceFirmada < 0 || indiceFirmada >= exclusividadFirmadas.Count)
            {
                return false;
            }

            AsegurarPerfilesInicializados();

            Empresas cancelada = exclusividadFirmadas[indiceFirmada];
            exclusividadFirmadas.RemoveAt(indiceFirmada);
            conflictosAcumulados++;

            PerfilEmpresaExclusividad perfil = ObtenerPerfilEmpresa(cancelada.nombreEmpresa);
            if (perfil != null)
            {
                perfil.relacionActual = Mathf.Clamp(perfil.relacionActual - 25, 0, 100);
                perfil.mesesCooldown = MesesCastigoCooldown;
            }

            Debug.Log($"[Exclusividad] Exclusividad con {cancelada.nombreEmpresa} cancelada. Conflictos: {conflictosAcumulados} (Confianza: {Mathf.RoundToInt(FactorConfianza * 100f)}%, Relación: {(perfil != null ? perfil.relacionActual : 0)}, Cooldown: {MesesCastigoCooldown} meses).");
            OnExclusividadesActualizadas?.Invoke();
            return true;
        }

        // Botones de prueba rápida en el Inspector (clic derecho en el componente)
        [ContextMenu("Probar Hype 55% (5.5M fans)")]
        private void ProbarHype55() => GenerarOfertasPorHype(5_500_000L);

        [ContextMenu("Probar Hype 75% (7.5M fans)")]
        private void ProbarHype75() => GenerarOfertasPorHype(7_500_000L);

        [ContextMenu("Probar Hype 95% (9.5M fans)")]
        private void ProbarHype95() => GenerarOfertasPorHype(9_500_000L);
    }

    // Contratos / ofertas de exclusividad con plataformas
    [Serializable]
    public class Empresas
    {
        public string nombreEmpresa;
        public int pntInvestigacion;
        public float pagoExclusividadUSD;
        public int duracionAnos;

        [Header("Consola Específica, DevKit y Requisitos de Época")]
        public string idConsolaObjetivo = "";
        public string nombreConsolaObjetivo = "";
        public bool esProximaConsolaDevKit = false;
        [Range(0.25f, 0.40f)] public float bonoExposicionMarketingPorcentaje = 0.30f;
        public ResolucionObjetivo resolucionMinimaRequerida = ResolucionObjetivo.SD480p;
        public RendimientoFPS fpsMinimosRequeridos = RendimientoFPS.FPS30;

        [Header("Encargo y Metas de Contrato")]
        public string idGeneroRequerido = "";
        public string idTematicaRequerida = "";
        public int notaMetaBono = 75;
        public float bonoExitoUSD = 0f;
        public int bonoExitoPTS = 0;
        public bool incluyeMarketingGratis = true;
        public bool exigeGraficosAltosO60FPS = false;
        public EstadoContratoExclusividad estado = EstadoContratoExclusividad.OfertaPendiente;
        public string nombreJuegoVinculado = "";

        public bool EsPermanente => duracionAnos <= 0;
        public bool EsEncargoEspecifico => !string.IsNullOrEmpty(idGeneroRequerido) || !string.IsNullOrEmpty(idTematicaRequerida);

        public Empresas(string nombreEmpresa, int pntInvestigacion, float pagoExclusividadUSD, int duracionAnos)
        {
            this.nombreEmpresa = nombreEmpresa;
            this.pntInvestigacion = pntInvestigacion;
            this.pagoExclusividadUSD = pagoExclusividadUSD;
            this.duracionAnos = duracionAnos;
        }

        public string ObtenerTextoDuracion()
        {
            if (duracionAnos <= 0)
            {
                return "Permanente";
            }
            return duracionAnos == 1 ? "1 año" : $"{duracionAnos} años";
        }

        public string ObtenerEtiquetaObjetivo()
        {
            string nombre = !string.IsNullOrWhiteSpace(nombreConsolaObjetivo) ? nombreConsolaObjetivo : nombreEmpresa;
            return esProximaConsolaDevKit
                ? $"{nombre} ({DatosConsola.EtiquetaDevKitLanzamiento})"
                : nombre;
        }

        public string ObtenerResumenRequisitosTecnicos()
        {
            string res = CalidadTecnicaJuegos.FormatearResolucion(resolucionMinimaRequerida);
            string fps = CalidadTecnicaJuegos.FormatearFPS(fpsMinimosRequeridos);
            return $"{res} • {fps}";
        }
    }
}
