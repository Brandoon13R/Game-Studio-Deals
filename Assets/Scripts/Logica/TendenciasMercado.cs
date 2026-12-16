using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum EstadoTendenciaItem
    {
        Normal = 0,
        EnTendencia = 1,
        Saturado = 2
    }

    /// <summary>
    /// Estado serializable del sistema de Tendencias y Modas del Mercado para guardar/cargar partida.
    /// </summary>
    [Serializable]
    public class DatosPersistenciaTendenciasMercado
    {
        public string idGeneroTendencia = "";
        public string nombreGeneroTendencia = "";
        public string idTematicaTendencia = "";
        public string nombreTematicaTendencia = "";

        public string idGeneroSaturado = "";
        public string nombreGeneroSaturado = "";
        public string idTematicaSaturada = "";
        public string nombreTematicaSaturada = "";

        public int mesesRestantesOla = 8;
        public int duracionTotalOla = 8;
        public int ultimoMesProcesadoCalendario = 0; // ano * 12 + mes
        public int numeroOlaActual = 0;
    }

    public struct ResultadoEvaluacionTendencia
    {
        public bool generoEnTendencia;
        public bool tematicaEnTendencia;
        public bool generoSaturado;
        public bool tematicaSaturada;
        public bool esComboPerfecto;
        public float multiplicadorVentas;
        public float bonoHypePorcentaje;
        public string etiquetaAvisoResena;
    }

    /// <summary>
    /// Motor POO modular de Tendencias y Modas Dinámicas del Mercado (2000–2027):
    /// - Rota automáticamente cada 6 a 10 meses con 1 Género + 1 Temática en Tendencia (Auge)
    ///   y 1 Género + 1 Temática en Saturación (Fatiga de mercado), nunca solapados.
    /// - Combina probabilidades históricas por época (65%) con aleatoriedad global (35%) para variedad.
    /// - Impacta únicamente en demanda comercial (Hype y ventas), sin castigar la nota crítica (0–100).
    /// - Publica boletines automáticos en Noticias de la Industria (Anuncios.cs) en cada cambio de ola.
    /// </summary>
    public class TendenciasMercado : MonoBehaviour
    {
        public const int MinMesesDuracionOla = 6;
        public const int MaxMesesDuracionOla = 10;

        public const float BonoVentasUnAcierto = 0.20f;      // +20%
        public const float BonoVentasComboAmbos = 0.45f;     // +45%
        public const float BonoHypeUnAciertoPct = 12f;       // +12% Hype
        public const float BonoHypeComboAmbosPct = 25f;      // +25% Hype
        public const float PenalizacionVentasUnSaturado = 0.18f;    // -18%
        public const float PenalizacionVentasAmbosSaturados = 0.32f; // -32%

        private static readonly (string id, string nombre)[] CatalogoGenerosRef =
        {
            ("fps", "Shooter en Primera Persona (FPS)"),
            ("tps", "Shooter en Tercera Persona (TPS)"),
            ("accion_aventura", "Acción y Aventura"),
            ("hack_and_slash", "Hack and Slash"),
            ("sigilo_infiltracion", "Sigilo / Infiltración"),
            ("battle_royale", "Battle Royale"),
            ("extraction_shooter", "Extraction Shooter"),
            ("arpg", "RPG de Acción (ARPG)"),
            ("rpg_turnos", "RPG por Turnos"),
            ("soulslike", "Soulslike"),
            ("mmorpg", "MMORPG"),
            ("novela_visual", "Novela Visual"),
            ("aventura_narrativa", "Aventura Narrativa"),
            ("survival_horror", "Survival Horror"),
            ("survival_crafting", "Supervivencia y Fabricación"),
            ("mundo_abierto_sandbox", "Mundo Abierto / Sandbox"),
            ("rts", "Estrategia en Tiempo Real (RTS)"),
            ("estrategia_turnos_tactica", "Estrategia por Turnos"),
            ("moba", "MOBA"),
            ("deportes_directo", "Deportes"),
            ("carreras_conduccion", "Carreras y Conducción"),
            ("simulacion_gestion_tycoon", "Simulación y Gestión"),
            ("simulador_vida", "Simulador de Vida"),
            ("lucha_combate_1v1", "Lucha / Combate 1v1"),
            ("plataformas_3d", "Plataformas 3D")
        };

        private static readonly (string id, string nombre)[] CatalogoTematicasRef =
        {
            ("accion_cyber", "Ciberpunk"),
            ("fantasia_medieval", "Fantasía Medieval"),
            ("terror_espacial", "Terror Espacial"),
            ("postapocaliptico", "Post-Apocalíptico"),
            ("mechas", "Mechas"),
            ("fantasia_oscura", "Fantasía Oscura"),
            ("steampunk", "Steampunk"),
            ("magia_moderna", "Magia Moderna"),
            ("pandillas", "Pandillas"),
            ("mafia", "Mafia"),
            ("espionaje", "Espionaje"),
            ("terror_psicologico", "Terror Psicológico"),
            ("artes_marciales", "Artes Marciales"),
            ("apocalipsis_zombi", "Apocalipsis Zombi"),
            ("horror_cosmico", "Horror Cósmico"),
            ("piratas", "Piratas"),
            ("futbol", "Fútbol"),
            ("beisbol", "Béisbol"),
            ("tenis", "Tenis"),
            ("baloncesto", "Baloncesto"),
            ("vida_escolar_academia", "Vida Escolar / Academia"),
            ("segunda_guerra_mundial", "Segunda Guerra Mundial"),
            ("carreras_callejeras", "Carreras Callejeras"),
            ("exploracion_espacial", "Exploración Espacial"),
            ("guerra_moderna", "Guerra Moderna"),
            ("construccion_ciudades", "Construcción de Ciudades"),
            ("romance", "Romance"),
            ("drama", "Drama"),
            ("automovilismo_profesional_circuitos", "Automovilismo Profesional"),
            ("dinosaurios", "Dinosaurios"),
            ("samurais", "Samuráis"),
            ("ninjas", "Ninjas"),
            ("superheroes", "Superhéroes")
        };

        [Header("Referencias del Sistema")]
        [SerializeField] private TimeControlManager timeControlManager;
        [SerializeField] private StudioHUDController studioHudController;
        [SerializeField] private Anuncios gestorAnuncios;

        [Header("Ola de Tendencias Activa")]
        [SerializeField] private DatosPersistenciaTendenciasMercado estadoActual = new DatosPersistenciaTendenciasMercado();

        public DatosPersistenciaTendenciasMercado EstadoActual => estadoActual ?? (estadoActual = new DatosPersistenciaTendenciasMercado());
        public bool TieneOlaActiva => estadoActual != null &&
                                      !string.IsNullOrWhiteSpace(estadoActual.idGeneroTendencia) &&
                                      !string.IsNullOrWhiteSpace(estadoActual.idTematicaTendencia);

        public event Action<DatosPersistenciaTendenciasMercado> OnTendenciasActualizadas;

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
            AsegurarOlaInicial(emitirNoticia: false);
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

            if (!TieneOlaActiva)
            {
                AsegurarOlaInicial(emitirNoticia: true);
                return;
            }

            int idxMes = (year * 12) + month;
            if (estadoActual.ultimoMesProcesadoCalendario <= 0)
            {
                estadoActual.ultimoMesProcesadoCalendario = idxMes;
                return;
            }

            if (idxMes <= estadoActual.ultimoMesProcesadoCalendario)
            {
                return;
            }

            int mesesTranscurridos = idxMes - estadoActual.ultimoMesProcesadoCalendario;
            estadoActual.ultimoMesProcesadoCalendario = idxMes;
            estadoActual.mesesRestantesOla -= mesesTranscurridos;

            if (estadoActual.mesesRestantesOla <= 0)
            {
                GenerarNuevaOlaTendencias(new FechaCalendario(day, month, year), emitirNoticia: true);
            }
            else
            {
                OnTendenciasActualizadas?.Invoke(estadoActual);
            }
        }

        public void AsegurarOlaInicial(bool emitirNoticia)
        {
            ResolverReferencias();
            if (TieneOlaActiva) return;

            FechaCalendario fecha = timeControlManager != null
                ? new FechaCalendario(timeControlManager.CurrentDay, timeControlManager.CurrentMonth, timeControlManager.CurrentYear)
                : new FechaCalendario(1, 1, 2000);

            GenerarNuevaOlaTendencias(fecha, emitirNoticia);
        }

        public void GenerarNuevaOlaTendencias(FechaCalendario fecha, bool emitirNoticia)
        {
            ResolverReferencias();
            if (estadoActual == null) estadoActual = new DatosPersistenciaTendenciasMercado();

            string prevGenTrend = estadoActual.idGeneroTendencia;
            string prevTemTrend = estadoActual.idTematicaTendencia;
            int ano = Mathf.Max(2000, fecha.ano);

            // 1. Elegir Género y Temática en Tendencia (65% pool de época histórica, 35% catálogo global)
            string[] genEpoca = ObtenerGenerosPorEpoca(ano);
            string[] temEpoca = ObtenerTematicasPorEpoca(ano);

            (string id, string nombre) genTrend = ElegirItemConSaborHistorico(CatalogoGenerosRef, genEpoca, prevGenTrend, null);
            (string id, string nombre) temTrend = ElegirItemConSaborHistorico(CatalogoTematicasRef, temEpoca, prevTemTrend, null);

            // 2. Elegir Género y Temática Saturados (nunca coinciden con los de Tendencia)
            (string id, string nombre) genSat = ElegirItemAleatorioDistinto(CatalogoGenerosRef, genTrend.id, estadoActual.idGeneroSaturado);
            (string id, string nombre) temSat = ElegirItemAleatorioDistinto(CatalogoTematicasRef, temTrend.id, estadoActual.idTematicaSaturada);

            int duracion = UnityEngine.Random.Range(MinMesesDuracionOla, MaxMesesDuracionOla + 1);

            estadoActual.idGeneroTendencia = genTrend.id;
            estadoActual.nombreGeneroTendencia = genTrend.nombre;
            estadoActual.idTematicaTendencia = temTrend.id;
            estadoActual.nombreTematicaTendencia = temTrend.nombre;

            estadoActual.idGeneroSaturado = genSat.id;
            estadoActual.nombreGeneroSaturado = genSat.nombre;
            estadoActual.idTematicaSaturada = temSat.id;
            estadoActual.nombreTematicaSaturada = temSat.nombre;

            estadoActual.duracionTotalOla = duracion;
            estadoActual.mesesRestantesOla = duracion;
            estadoActual.ultimoMesProcesadoCalendario = (ano * 12) + Mathf.Clamp(fecha.mes, 1, 12);
            estadoActual.numeroOlaActual++;

            if (emitirNoticia && gestorAnuncios != null)
            {
                string idAnuncio = $"tendencia_ola_{estadoActual.numeroOlaActual}_{ano}_{fecha.mes}";
                string titular = $"Moda del Mercado: Auge en {genTrend.nombre} y {temTrend.nombre}";
                string mensaje =
                    $"¡Nueva tendencia del público (~{duracion} meses)! Los jugadores buscan juegos de {genTrend.nombre} y temática {temTrend.nombre} (+20% ventas; +45% en combo). " +
                    $"Baja demanda por saturación en {genSat.nombre} y {temSat.nombre} (-18% ventas).";

                gestorAnuncios.EmitirAnuncioPersonalizado(
                    idAnuncio,
                    "TENDENCIA DE MERCADO",
                    titular,
                    mensaje,
                    "Mercado Global",
                    $"{genTrend.nombre} / {temTrend.nombre}",
                    fecha);
            }

            Debug.Log($"[TendenciasMercado] Ola #{estadoActual.numeroOlaActual} ({duracion}m): AUGE [{genTrend.nombre} + {temTrend.nombre}] | SATURADO [{genSat.nombre} + {temSat.nombre}].");
            OnTendenciasActualizadas?.Invoke(estadoActual);
        }

        // =====================================================================
        // CONSULTAS Y EVALUACIÓN PARA HYPE, VENTAS Y UI
        // =====================================================================

        public EstadoTendenciaItem ObtenerEstadoGenero(string idGenero)
        {
            if (!TieneOlaActiva || string.IsNullOrWhiteSpace(idGenero)) return EstadoTendenciaItem.Normal;
            if (string.Equals(estadoActual.idGeneroTendencia, idGenero, StringComparison.OrdinalIgnoreCase)) return EstadoTendenciaItem.EnTendencia;
            if (string.Equals(estadoActual.idGeneroSaturado, idGenero, StringComparison.OrdinalIgnoreCase)) return EstadoTendenciaItem.Saturado;
            return EstadoTendenciaItem.Normal;
        }

        public EstadoTendenciaItem ObtenerEstadoTematica(string idTematica)
        {
            if (!TieneOlaActiva || string.IsNullOrWhiteSpace(idTematica)) return EstadoTendenciaItem.Normal;
            if (string.Equals(estadoActual.idTematicaTendencia, idTematica, StringComparison.OrdinalIgnoreCase)) return EstadoTendenciaItem.EnTendencia;
            if (string.Equals(estadoActual.idTematicaSaturada, idTematica, StringComparison.OrdinalIgnoreCase)) return EstadoTendenciaItem.Saturado;
            return EstadoTendenciaItem.Normal;
        }

        public string ConstruirResumenCortoBarraTematicas()
        {
            if (!TieneOlaActiva) return "";
            return $"Mercado (~{Mathf.Max(1, estadoActual.mesesRestantesOla)}m):  Auge en {estadoActual.nombreTematicaTendencia} (+20%)  •  Saturado: {estadoActual.nombreTematicaSaturada} (-18%)";
        }

        public string ConstruirResumenCortoBarraGeneros()
        {
            if (!TieneOlaActiva) return "";
            return $"Mercado (~{Mathf.Max(1, estadoActual.mesesRestantesOla)}m):  Auge en {estadoActual.nombreGeneroTendencia} (+20%)  •  Saturado: {estadoActual.nombreGeneroSaturado} (-18%)";
        }

        public ResultadoEvaluacionTendencia EvaluarProyecto(string idGenero, string idTematica)
        {
            var res = new ResultadoEvaluacionTendencia
            {
                multiplicadorVentas = 1f,
                bonoHypePorcentaje = 0f,
                etiquetaAvisoResena = ""
            };

            if (!TieneOlaActiva) return res;

            res.generoEnTendencia = ObtenerEstadoGenero(idGenero) == EstadoTendenciaItem.EnTendencia;
            res.tematicaEnTendencia = ObtenerEstadoTematica(idTematica) == EstadoTendenciaItem.EnTendencia;
            res.generoSaturado = ObtenerEstadoGenero(idGenero) == EstadoTendenciaItem.Saturado;
            res.tematicaSaturada = ObtenerEstadoTematica(idTematica) == EstadoTendenciaItem.Saturado;
            res.esComboPerfecto = res.generoEnTendencia && res.tematicaEnTendencia;

            // Multiplicador de ventas
            float multAuge = 1f;
            if (res.esComboPerfecto)
            {
                multAuge = 1f + BonoVentasComboAmbos; // 1.45x
                res.bonoHypePorcentaje = BonoHypeComboAmbosPct; // +25%
            }
            else if (res.generoEnTendencia || res.tematicaEnTendencia)
            {
                multAuge = 1f + BonoVentasUnAcierto; // 1.20x
                res.bonoHypePorcentaje = BonoHypeUnAciertoPct; // +12%
            }

            float multSat = 1f;
            if (res.generoSaturado && res.tematicaSaturada)
            {
                multSat = 1f - PenalizacionVentasAmbosSaturados; // 0.68x
            }
            else if (res.generoSaturado || res.tematicaSaturada)
            {
                multSat = 1f - PenalizacionVentasUnSaturado; // 0.82x
            }

            res.multiplicadorVentas = Mathf.Clamp(multAuge * multSat, 0.60f, 1.50f);

            // Etiqueta clara para el modal de reseñas
            if (res.esComboPerfecto)
            {
                res.etiquetaAvisoResena = $"¡Éxito de Tendencia! Combo {estadoActual.nombreGeneroTendencia} + {estadoActual.nombreTematicaTendencia} (+45% ventas)";
            }
            else if (res.generoSaturado && res.tematicaSaturada)
            {
                res.etiquetaAvisoResena = $"Mercado muy saturado en {estadoActual.nombreGeneroSaturado} y {estadoActual.nombreTematicaSaturada} (-32% ventas)";
            }
            else if (res.generoEnTendencia && !res.tematicaSaturada)
            {
                res.etiquetaAvisoResena = $"Género en Tendencia: {estadoActual.nombreGeneroTendencia} (+20% ventas)";
            }
            else if (res.tematicaEnTendencia && !res.generoSaturado)
            {
                res.etiquetaAvisoResena = $"Temática en Tendencia: {estadoActual.nombreTematicaTendencia} (+20% ventas)";
            }
            else if (res.generoSaturado && !res.tematicaEnTendencia)
            {
                res.etiquetaAvisoResena = $"Mercado saturado en {estadoActual.nombreGeneroSaturado} (-18% ventas)";
            }
            else if (res.tematicaSaturada && !res.generoEnTendencia)
            {
                res.etiquetaAvisoResena = $"Mercado saturado en {estadoActual.nombreTematicaSaturada} (-18% ventas)";
            }
            else if ((res.generoEnTendencia && res.tematicaSaturada) || (res.tematicaEnTendencia && res.generoSaturado))
            {
                res.etiquetaAvisoResena = "Tendencia mixta (auge compensado por saturación del mercado)";
            }

            return res;
        }

        public static TendenciasMercado ObtenerInstanciaGlobal()
        {
            return UnityEngine.Object.FindAnyObjectByType<TendenciasMercado>(FindObjectsInactive.Include);
        }

        public static ResultadoEvaluacionTendencia EvaluarProyectoGlobal(string idGenero, string idTematica)
        {
            TendenciasMercado inst = ObtenerInstanciaGlobal();
            if (inst == null)
            {
                return new ResultadoEvaluacionTendencia { multiplicadorVentas = 1f };
            }
            if (!inst.TieneOlaActiva) inst.AsegurarOlaInicial(emitirNoticia: false);
            return inst.EvaluarProyecto(idGenero, idTematica);
        }

        // =====================================================================
        // PERSISTENCIA
        // =====================================================================

        public DatosPersistenciaTendenciasMercado ExportarDatos()
        {
            if (estadoActual == null) estadoActual = new DatosPersistenciaTendenciasMercado();
            return new DatosPersistenciaTendenciasMercado
            {
                idGeneroTendencia = estadoActual.idGeneroTendencia,
                nombreGeneroTendencia = estadoActual.nombreGeneroTendencia,
                idTematicaTendencia = estadoActual.idTematicaTendencia,
                nombreTematicaTendencia = estadoActual.nombreTematicaTendencia,
                idGeneroSaturado = estadoActual.idGeneroSaturado,
                nombreGeneroSaturado = estadoActual.nombreGeneroSaturado,
                idTematicaSaturada = estadoActual.idTematicaSaturada,
                nombreTematicaSaturada = estadoActual.nombreTematicaSaturada,
                mesesRestantesOla = estadoActual.mesesRestantesOla,
                duracionTotalOla = estadoActual.duracionTotalOla,
                ultimoMesProcesadoCalendario = estadoActual.ultimoMesProcesadoCalendario,
                numeroOlaActual = estadoActual.numeroOlaActual
            };
        }

        public void ImportarDatos(DatosPersistenciaTendenciasMercado datos)
        {
            if (datos != null && !string.IsNullOrWhiteSpace(datos.idGeneroTendencia) && !string.IsNullOrWhiteSpace(datos.idTematicaTendencia))
            {
                estadoActual = new DatosPersistenciaTendenciasMercado
                {
                    idGeneroTendencia = datos.idGeneroTendencia,
                    nombreGeneroTendencia = datos.nombreGeneroTendencia,
                    idTematicaTendencia = datos.idTematicaTendencia,
                    nombreTematicaTendencia = datos.nombreTematicaTendencia,
                    idGeneroSaturado = datos.idGeneroSaturado,
                    nombreGeneroSaturado = datos.nombreGeneroSaturado,
                    idTematicaSaturada = datos.idTematicaSaturada,
                    nombreTematicaSaturada = datos.nombreTematicaSaturada,
                    mesesRestantesOla = Mathf.Max(1, datos.mesesRestantesOla),
                    duracionTotalOla = Mathf.Max(MinMesesDuracionOla, datos.duracionTotalOla),
                    ultimoMesProcesadoCalendario = datos.ultimoMesProcesadoCalendario,
                    numeroOlaActual = Mathf.Max(1, datos.numeroOlaActual)
                };
                OnTendenciasActualizadas?.Invoke(estadoActual);
            }
            else
            {
                estadoActual = new DatosPersistenciaTendenciasMercado();
                AsegurarOlaInicial(emitirNoticia: false);
            }
        }

        public void ReiniciarParaNuevaPartida()
        {
            estadoActual = new DatosPersistenciaTendenciasMercado();
            AsegurarOlaInicial(emitirNoticia: false);
        }

        // =====================================================================
        // POOLS HISTÓRICOS POR ÉPOCA (2000–2027)
        // =====================================================================

        private static string[] ObtenerGenerosPorEpoca(int ano)
        {
            if (ano <= 2004)
                return new[] { "plataformas_3d", "rpg_turnos", "sigilo_infiltracion", "carreras_conduccion", "accion_aventura", "survival_horror", "rts" };
            if (ano <= 2011)
                return new[] { "fps", "tps", "mundo_abierto_sandbox", "mmorpg", "accion_aventura", "arpg", "deportes_directo" };
            if (ano <= 2016)
                return new[] { "survival_crafting", "arpg", "moba", "aventura_narrativa", "mundo_abierto_sandbox", "simulacion_gestion_tycoon", "estrategia_turnos_tactica" };
            if (ano <= 2021)
                return new[] { "battle_royale", "soulslike", "arpg", "survival_crafting", "simulador_vida", "fps", "novela_visual" };
            return new[] { "soulslike", "extraction_shooter", "arpg", "survival_crafting", "simulacion_gestion_tycoon", "mundo_abierto_sandbox", "rpg_turnos" };
        }

        private static string[] ObtenerTematicasPorEpoca(int ano)
        {
            if (ano <= 2004)
                return new[] { "fantasia_medieval", "espionaje", "segunda_guerra_mundial", "carreras_callejeras", "mafia", "artes_marciales" };
            if (ano <= 2011)
                return new[] { "apocalipsis_zombi", "guerra_moderna", "postapocaliptico", "fantasia_oscura", "superheroes", "terror_espacial" };
            if (ano <= 2016)
                return new[] { "postapocaliptico", "fantasia_oscura", "apocalipsis_zombi", "construccion_ciudades", "horror_cosmico", "steampunk" };
            if (ano <= 2021)
                return new[] { "accion_cyber", "superheroes", "samurais", "exploracion_espacial", "terror_psicologico", "vida_escolar_academia" };
            return new[] { "exploracion_espacial", "accion_cyber", "fantasia_oscura", "horror_cosmico", "samurais", "mechas" };
        }

        private static (string id, string nombre) ElegirItemConSaborHistorico(
            (string id, string nombre)[] catalogoCompleto,
            string[] idsEpoca,
            string excluir1,
            string excluir2)
        {
            if (UnityEngine.Random.value < 0.65f && idsEpoca != null && idsEpoca.Length > 0)
            {
                var candidatos = new List<(string id, string nombre)>();
                for (int i = 0; i < idsEpoca.Length; i++)
                {
                    string idEp = idsEpoca[i];
                    if (string.Equals(idEp, excluir1, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(idEp, excluir2, StringComparison.OrdinalIgnoreCase)) continue;

                    for (int j = 0; j < catalogoCompleto.Length; j++)
                    {
                        if (string.Equals(catalogoCompleto[j].id, idEp, StringComparison.OrdinalIgnoreCase))
                        {
                            candidatos.Add(catalogoCompleto[j]);
                            break;
                        }
                    }
                }
                if (candidatos.Count > 0)
                {
                    return candidatos[UnityEngine.Random.Range(0, candidatos.Count)];
                }
            }

            return ElegirItemAleatorioDistinto(catalogoCompleto, excluir1, excluir2);
        }

        private static (string id, string nombre) ElegirItemAleatorioDistinto(
            (string id, string nombre)[] catalogo,
            string excluir1,
            string excluir2)
        {
            var pool = new List<(string id, string nombre)>(catalogo.Length);
            for (int i = 0; i < catalogo.Length; i++)
            {
                if (string.Equals(catalogo[i].id, excluir1, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(catalogo[i].id, excluir2, StringComparison.OrdinalIgnoreCase)) continue;
                pool.Add(catalogo[i]);
            }
            if (pool.Count == 0) return catalogo[0];
            return pool[UnityEngine.Random.Range(0, pool.Count)];
        }
    }
}
