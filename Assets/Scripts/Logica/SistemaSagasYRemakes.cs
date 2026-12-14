using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum ModoSelectorSaga
    {
        Secuela = 0,
        Remake = 1
    }

    public struct InfoElegibilidadSecuela
    {
        public VideoJuegos.DatosProyectoVideojuego juegoReferencia;
        public string nombreSagaBase;
        public int numeroEntregaActual;
        public int siguienteNumeroEntrega;
        public string tituloSugerido;
        public int anosDesdeUltimaEntrega;
        public bool tieneDescansoOptimo;
        public string etiquetaDescanso;
    }

    public struct InfoElegibilidadRemake
    {
        public VideoJuegos.DatosProyectoVideojuego juegoOriginal;
        public string nombreSagaBase;
        public string tituloSugerido;
        public int anosEnMercado;
        public int anosFaltantes;
        public bool esElegible;
        public int exigenciaGraficaOriginal;
        public string etiquetaEstado;
    }

    /// <summary>
    /// Motor POO desacoplado para el Sistema de Sagas / Franquicias, Secuelas y Remakes:
    /// - Secuelas: calcula automáticamente el nombre base de la saga y la siguiente numeración romana
    ///   (II, III, IV, V...), prepara el borrador con Temática, Género y Dimensión/Estilo preseleccionados
    ///   (editables en el flujo normal) e historia reiniciada para la nueva entrega.
    /// - Remakes: exige mínimo 5 años en el mercado desde el lanzamiento original, hereda y bloquea la
    ///   historia/protagonistas/villanos del clásico, permite añadir Misiones Secundarias y Cinemáticas,
    ///   y exige/evalúa mejoras gráficas modernas con ahorro de semanas de pre-producción (-20%).
    /// </summary>
    public static class SistemaSagasYRemakes
    {
        public const int AnosMinimosRemake = 5;
        public const int AnosDescansoOptimoSecuela = HistorialEstudioResenas.AnosDescansoSaga;
        public const float DescuentoSemanasRemake = 0.20f;

        private static readonly Regex RegexSufijoRemake = new Regex(
            @"\s*(?:\bRemake\b|\bRemastered\b|\bDefinitive\s+Edition\b)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex RegexSufijoRomanoOArabigo = new Regex(
            @"\s+(M{0,3}(?:CM|CD|D?C{0,3})(?:XC|XL|L?X{0,3})(?:IX|IV|V?I{0,3})|\d+)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // =====================================================================
        // NUMERACIÓN ROMANA Y NORMALIZACIÓN DE SAGAS
        // =====================================================================

        public static string ConvertirARomano(int numero)
        {
            int n = Mathf.Clamp(numero, 1, 3999);
            int[] valores = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] simbolos = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < valores.Length; i++)
            {
                while (n >= valores[i])
                {
                    sb.Append(simbolos[i]);
                    n -= valores[i];
                }
            }
            return sb.ToString();
        }

        public static int IntentarParsearRomanoOEntero(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return 0;
            string t = token.Trim().ToUpperInvariant();
            if (int.TryParse(t, out int arabigo) && arabigo > 0) return arabigo;

            int total = 0;
            int prev = 0;
            for (int i = t.Length - 1; i >= 0; i--)
            {
                int val = t[i] switch
                {
                    'I' => 1,
                    'V' => 5,
                    'X' => 10,
                    'L' => 50,
                    'C' => 100,
                    'D' => 500,
                    'M' => 1000,
                    _ => -1
                };
                if (val < 0) return 0;
                if (val < prev) total -= val;
                else total += val;
                prev = val;
            }
            return total;
        }

        /// <summary>
        /// Extrae el nombre base limpio de una franquicia (sin sufijos "II", "III", "2", "Remake", ni subtítulo tras ':').
        /// </summary>
        public static string ObtenerNombreBaseSaga(VideoJuegos.DatosProyectoVideojuego juego)
        {
            if (juego == null) return "";
            if (!string.IsNullOrWhiteSpace(juego.nombreSagaBase))
            {
                return juego.nombreSagaBase.Trim();
            }
            return ExtraerNombreBaseDeTitulo(juego.nombreVideojuego);
        }

        public static string ExtraerNombreBaseDeTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return "Nueva Saga";
            string limpio = titulo.Trim();

            int idxDosPuntos = limpio.IndexOf(':');
            if (idxDosPuntos > 1)
            {
                limpio = limpio.Substring(0, idxDosPuntos).Trim();
            }

            limpio = RegexSufijoRemake.Replace(limpio, "").Trim();

            Match m = RegexSufijoRomanoOArabigo.Match(limpio);
            if (m.Success && !string.IsNullOrWhiteSpace(m.Groups[1].Value))
            {
                int parsed = IntentarParsearRomanoOEntero(m.Groups[1].Value);
                if (parsed >= 1 && parsed <= 50)
                {
                    string sinSufijo = limpio.Substring(0, m.Index).Trim();
                    if (sinSufijo.Length >= 2)
                    {
                        limpio = sinSufijo;
                    }
                }
            }

            return string.IsNullOrWhiteSpace(limpio) ? titulo.Trim() : limpio;
        }

        public static int ObtenerNumeroEntregaJuego(VideoJuegos.DatosProyectoVideojuego juego)
        {
            if (juego == null) return 1;
            if (juego.numeroEntregaSaga >= 1)
            {
                // Si el título ya contiene un número mayor (p.ej. partidas antiguas), respetarlo
                int delTitulo = ExtraerNumeroDesdeTitulo(juego.nombreVideojuego);
                return Mathf.Max(juego.numeroEntregaSaga, delTitulo);
            }
            return Mathf.Max(1, ExtraerNumeroDesdeTitulo(juego.nombreVideojuego));
        }

        private static int ExtraerNumeroDesdeTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return 1;
            string limpio = titulo.Trim();
            int idxDosPuntos = limpio.IndexOf(':');
            if (idxDosPuntos > 1) limpio = limpio.Substring(0, idxDosPuntos).Trim();
            limpio = RegexSufijoRemake.Replace(limpio, "").Trim();

            Match m = RegexSufijoRomanoOArabigo.Match(limpio);
            if (m.Success && !string.IsNullOrWhiteSpace(m.Groups[1].Value))
            {
                int parsed = IntentarParsearRomanoOEntero(m.Groups[1].Value);
                if (parsed >= 2 && parsed <= 50) return parsed;
            }
            return 1;
        }

        public static string ConstruirTituloSecuela(string nombreSagaBase, int siguienteNumeroEntrega)
        {
            string baseLimpia = string.IsNullOrWhiteSpace(nombreSagaBase) ? "Saga" : nombreSagaBase.Trim();
            int num = Mathf.Max(2, siguienteNumeroEntrega);
            return $"{baseLimpia} {ConvertirARomano(num)}";
        }

        public static string ConstruirTituloRemake(VideoJuegos.DatosProyectoVideojuego juegoOriginal)
        {
            if (juegoOriginal == null || string.IsNullOrWhiteSpace(juegoOriginal.nombreVideojuego))
            {
                return "Clásico Remake";
            }
            string limpio = RegexSufijoRemake.Replace(juegoOriginal.nombreVideojuego.Trim(), "").Trim();
            return $"{limpio} Remake";
        }

        // =====================================================================
        // CATÁLOGOS DE CANDIDATOS PARA SECUELAS Y REMAKES
        // =====================================================================

        /// <summary>
        /// Devuelve los juegos lanzados elegibles para crear una Secuela, agrupando por saga
        /// para mostrar siempre la última entrega más reciente de cada franquicia y su próxima numeración romana (II, III, IV...).
        /// </summary>
        public static List<InfoElegibilidadSecuela> ObtenerCandidatosSecuela(VideoJuegos logicaVideoJuegos, int anoActual)
        {
            var resultado = new List<InfoElegibilidadSecuela>();
            if (logicaVideoJuegos == null || logicaVideoJuegos.HistorialVideojuegosCreados == null) return resultado;

            var hist = logicaVideoJuegos.HistorialVideojuegosCreados;
            var ultimaPorSaga = new Dictionary<string, (VideoJuegos.DatosProyectoVideojuego juego, string nombreBase, int maxEntrega, int maxAno)>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < hist.Count; i++)
            {
                var j = hist[i];
                if (j == null || !j.finalizado || j.esPortConsola || j.tipoProyecto == TipoProyectoHype.Remake) continue;

                string baseSaga = ObtenerNombreBaseSaga(j);
                if (string.IsNullOrWhiteSpace(baseSaga)) continue;

                int entrega = ObtenerNumeroEntregaJuego(j);
                int anoLanz = j.anoLanzamiento >= 2000 ? j.anoLanzamiento : anoActual;

                if (!ultimaPorSaga.TryGetValue(baseSaga, out var actual))
                {
                    ultimaPorSaga[baseSaga] = (j, baseSaga, entrega, anoLanz);
                }
                else
                {
                    int nuevoMaxEntrega = Mathf.Max(actual.maxEntrega, entrega);
                    int nuevoMaxAno = Mathf.Max(actual.maxAno, anoLanz);
                    bool esMasReciente = entrega > actual.maxEntrega || (entrega == actual.maxEntrega && anoLanz >= actual.maxAno);
                    ultimaPorSaga[baseSaga] = (
                        esMasReciente ? j : actual.juego,
                        actual.nombreBase,
                        nuevoMaxEntrega,
                        nuevoMaxAno);
                }
            }

            foreach (var kv in ultimaPorSaga)
            {
                var data = kv.Value;
                int siguiente = data.maxEntrega + 1;
                int anosDif = Mathf.Max(0, anoActual - data.maxAno);
                bool descansoOk = anosDif >= AnosDescansoOptimoSecuela;

                resultado.Add(new InfoElegibilidadSecuela
                {
                    juegoReferencia = data.juego,
                    nombreSagaBase = data.nombreBase,
                    numeroEntregaActual = data.maxEntrega,
                    siguienteNumeroEntrega = siguiente,
                    tituloSugerido = ConstruirTituloSecuela(data.nombreBase, siguiente),
                    anosDesdeUltimaEntrega = anosDif,
                    tieneDescansoOptimo = descansoOk,
                    etiquetaDescanso = descansoOk
                        ? $"Descanso óptimo ({anosDif} años) • Sin fatiga de saga"
                        : $"Reciente ({anosDif} año{(anosDif == 1 ? "" : "s")}) • Riesgo de fatiga (-5 pts si sale < 2 años)"
                });
            }

            // Ordenar por entrega más reciente primero
            resultado.Sort((a, b) =>
            {
                int cmpAno = b.juegoReferencia.anoLanzamiento.CompareTo(a.juegoReferencia.anoLanzamiento);
                return cmpAno != 0 ? cmpAno : string.Compare(a.nombreSagaBase, b.nombreSagaBase, StringComparison.OrdinalIgnoreCase);
            });

            return resultado;
        }

        /// <summary>
        /// Devuelve todos los juegos lanzados originales evaluados bajo la regla estricta de 5 años mínimos
        /// en el mercado para poder realizar un Remake.
        /// </summary>
        public static List<InfoElegibilidadRemake> ObtenerCandidatosRemake(VideoJuegos logicaVideoJuegos, int anoActual)
        {
            var resultado = new List<InfoElegibilidadRemake>();
            if (logicaVideoJuegos == null || logicaVideoJuegos.HistorialVideojuegosCreados == null) return resultado;

            var hist = logicaVideoJuegos.HistorialVideojuegosCreados;
            for (int i = hist.Count - 1; i >= 0; i--)
            {
                var j = hist[i];
                if (j == null || !j.finalizado || j.esPortConsola || j.tipoProyecto == TipoProyectoHype.Remake) continue;

                int anoOrig = j.anoLanzamiento >= 2000 ? j.anoLanzamiento : anoActual;
                int anosEnMercado = Mathf.Max(0, anoActual - anoOrig);
                int faltantes = Mathf.Max(0, AnosMinimosRemake - anosEnMercado);
                bool elegible = anosEnMercado >= AnosMinimosRemake;
                int exOrig = PotenciaGraficaHardware.CalcularExigenciaProyecto(j).exigenciaTotal;

                resultado.Add(new InfoElegibilidadRemake
                {
                    juegoOriginal = j,
                    nombreSagaBase = ObtenerNombreBaseSaga(j),
                    tituloSugerido = ConstruirTituloRemake(j),
                    anosEnMercado = anosEnMercado,
                    anosFaltantes = faltantes,
                    esElegible = elegible,
                    exigenciaGraficaOriginal = exOrig,
                    etiquetaEstado = elegible
                        ? $"Elegible • {anosEnMercado} años en el mercado"
                        : $"Faltan {faltantes} año{(faltantes == 1 ? "" : "s")} (mín. {AnosMinimosRemake} años en el mercado)"
                });
            }

            // Elegibles primero, luego por antigüedad descendente
            resultado.Sort((a, b) =>
            {
                int cmpEleg = b.esElegible.CompareTo(a.esElegible);
                if (cmpEleg != 0) return cmpEleg;
                return b.anosEnMercado.CompareTo(a.anosEnMercado);
            });

            return resultado;
        }

        // =====================================================================
        // PREPARACIÓN DE BORRADORES (SECUELA Y REMAKE)
        // =====================================================================

        /// <summary>
        /// Prepara el borrador de proyecto activo como una Secuela:
        /// - Asigna automáticamente la numeración romana (II, III, IV...).
        /// - Preselecciona Temática, Género y Dimensión/Estilo Visual del juego anterior (SIN bloquearlos:
        ///   el jugador puede mantenerlos o cambiarlos libremente en el flujo normal).
        /// - Reinicia la historia y la etapa de lanzamiento para crear una entrega nueva.
        /// </summary>
        public static bool PrepararBorradorSecuela(
            VideoJuegos logicaVideoJuegos,
            TematicasJuegos tematicasJuegos,
            GenerosJuegos generosJuegos,
            DimensionEstiloVisual dimensionEstiloVisual,
            InfoElegibilidadSecuela info)
        {
            if (logicaVideoJuegos == null || info.juegoReferencia == null) return false;
            var prev = info.juegoReferencia;

            // Reinicia borrador limpio para Secuela
            logicaVideoJuegos.IniciarNuevoProyecto(TipoProyectoHype.Secuela);
            var borrador = logicaVideoJuegos.ProyectoActualEnConfiguracion;

            borrador.idProyecto = $"game_{DateTime.UtcNow.Ticks}";
            borrador.tipoProyecto = TipoProyectoHype.Secuela;
            borrador.nombreSagaBase = info.nombreSagaBase;
            borrador.numeroEntregaSaga = info.siguienteNumeroEntrega;
            borrador.idJuegoOrigenSaga = prev.idProyecto ?? "";
            borrador.nombreJuegoOrigenSaga = prev.nombreVideojuego ?? "";
            borrador.anoLanzamientoOrigen = prev.anoLanzamiento;
            borrador.exigenciaGraficaOriginalRemake = 0;
            borrador.misionesSecundariasOriginalesRemake = 0;

            // Historia y lanzamiento nuevos para la secuela
            borrador.historia = new DatosHistoriaProyecto();
            borrador.calidadGrafica = new DatosCalidadGraficaProyecto();
            borrador.musicaAudio = new DatosMusicaAudioProyecto();
            borrador.idiomasDoblaje = new DatosIdiomasDoblajeProyecto();
            borrador.mecanicasSistemas = ClonarJSON(prev.mecanicasSistemas) ?? new DatosMecanicasSistemasProyecto();
            borrador.juegoComoServicio = new DatosJuegoComoServicioProyecto();
            borrador.calidadTecnica = new DatosCalidadTecnicaProyecto();
            borrador.mundoProgresion = ClonarJSON(prev.mundoProgresion) ?? new DatosMundoProgresionProyecto();
            borrador.lanzamiento = new DatosLanzamientoProyecto();

            // Preseleccionar (sin bloquear) Temática, Género, Dimensión y Estilo Visual del juego anterior
            PreseleccionarIdentidadBase(tematicasJuegos, generosJuegos, dimensionEstiloVisual, prev);

            // Título sugerido con numeración romana automática (editable en Paso 4)
            logicaVideoJuegos.EstablecerNombreVideojuego(info.tituloSugerido);
            logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            return true;
        }

        /// <summary>
        /// Prepara el borrador de proyecto activo como un Remake:
        /// - Valida la regla de >= 5 años en el mercado.
        /// - Hereda y bloquea la historia, protagonistas, villanos, época, tono, diálogos, compañeros y finales.
        /// - Deja editables Misiones Secundarias, Cinemáticas, Dimensión/Estilo Visual y todas las mejoras
        ///   técnicas/gráficas/audio/doblaje/mecánicas/QA/mundo.
        /// - Registra la exigencia gráfica del juego original para medir y evaluar la mejora visual.
        /// </summary>
        public static bool PrepararBorradorRemake(
            VideoJuegos logicaVideoJuegos,
            TematicasJuegos tematicasJuegos,
            GenerosJuegos generosJuegos,
            DimensionEstiloVisual dimensionEstiloVisual,
            InfoElegibilidadRemake info)
        {
            if (logicaVideoJuegos == null || info.juegoOriginal == null || !info.esElegible) return false;
            var orig = info.juegoOriginal;

            logicaVideoJuegos.IniciarNuevoProyecto(TipoProyectoHype.Remake);
            var borrador = logicaVideoJuegos.ProyectoActualEnConfiguracion;

            borrador.idProyecto = $"game_{DateTime.UtcNow.Ticks}";
            borrador.tipoProyecto = TipoProyectoHype.Remake;
            borrador.nombreSagaBase = info.nombreSagaBase;
            borrador.numeroEntregaSaga = ObtenerNumeroEntregaJuego(orig);
            borrador.idJuegoOrigenSaga = orig.idProyecto ?? "";
            borrador.nombreJuegoOrigenSaga = orig.nombreVideojuego ?? "";
            borrador.anoLanzamientoOrigen = orig.anoLanzamiento;
            borrador.exigenciaGraficaOriginalRemake = info.exigenciaGraficaOriginal;

            // Clonar exactamente la historia del clásico (sinopsis, protagonistas, villanos, etc. quedarán bloqueados en UI)
            borrador.historia = ClonarJSON(orig.historia) ?? new DatosHistoriaProyecto();
            borrador.misionesSecundariasOriginalesRemake = borrador.historia.cantidadMisionesSecundarias;

            // Partir de la configuración original en gráficos/audio/mecánicas/mundo para que el jugador los mejore
            borrador.calidadGrafica = ClonarJSON(orig.calidadGrafica) ?? new DatosCalidadGraficaProyecto();
            borrador.musicaAudio = ClonarJSON(orig.musicaAudio) ?? new DatosMusicaAudioProyecto();
            borrador.idiomasDoblaje = ClonarJSON(orig.idiomasDoblaje) ?? new DatosIdiomasDoblajeProyecto();
            borrador.mecanicasSistemas = ClonarJSON(orig.mecanicasSistemas) ?? new DatosMecanicasSistemasProyecto();
            borrador.juegoComoServicio = new DatosJuegoComoServicioProyecto();
            borrador.calidadTecnica = ClonarJSON(orig.calidadTecnica) ?? new DatosCalidadTecnicaProyecto();
            borrador.mundoProgresion = ClonarJSON(orig.mundoProgresion) ?? new DatosMundoProgresionProyecto();
            borrador.lanzamiento = new DatosLanzamientoProyecto();

            // Preseleccionar Temática, Género y Dimensión/Estilo base del clásico
            PreseleccionarIdentidadBase(tematicasJuegos, generosJuegos, dimensionEstiloVisual, orig);

            // Título sugerido "[Juego] Remake" (editable en Paso 4)
            logicaVideoJuegos.EstablecerNombreVideojuego(info.tituloSugerido);
            logicaVideoJuegos.SincronizarDatosProyectoEnConfiguracion();
            return true;
        }

        private static void PreseleccionarIdentidadBase(
            TematicasJuegos tematicasJuegos,
            GenerosJuegos generosJuegos,
            DimensionEstiloVisual dimensionEstiloVisual,
            VideoJuegos.DatosProyectoVideojuego referencia)
        {
            if (referencia == null) return;

            if (tematicasJuegos != null && !string.IsNullOrWhiteSpace(referencia.idTematica))
            {
                tematicasJuegos.SeleccionarTematicaPorId(referencia.idTematica);
            }
            if (generosJuegos != null && !string.IsNullOrWhiteSpace(referencia.idGenero))
            {
                generosJuegos.SeleccionarGeneroPorId(referencia.idGenero);
            }
            if (dimensionEstiloVisual != null)
            {
                dimensionEstiloVisual.SeleccionarDimension(referencia.dimension);
                if (!string.IsNullOrWhiteSpace(referencia.idEstiloVisual))
                {
                    dimensionEstiloVisual.SeleccionarEstiloVisual(referencia.idEstiloVisual);
                }
            }
        }

        // =====================================================================
        // EVALUACIÓN DE MEJORA GRÁFICA PARA REMAKES
        // =====================================================================

        /// <summary>
        /// Evalúa cuánto mejoraron los gráficos de un Remake respecto al juego original.
        /// Retorna delta de exigencia gráfica y un bono/penalización para reseñas (-8 a +7 pts).
        /// </summary>
        public static void EvaluarSaltoGraficoRemake(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            out int exigenciaOriginal,
            out int exigenciaActual,
            out int deltaGrafico,
            out float ajusteNotaCritica,
            out string etiquetaAviso)
        {
            exigenciaOriginal = 0;
            exigenciaActual = 0;
            deltaGrafico = 0;
            ajusteNotaCritica = 0f;
            etiquetaAviso = "";

            if (proyecto == null || proyecto.tipoProyecto != TipoProyectoHype.Remake) return;

            exigenciaOriginal = Mathf.Max(1, proyecto.exigenciaGraficaOriginalRemake);
            exigenciaActual = PotenciaGraficaHardware.CalcularExigenciaProyecto(proyecto).exigenciaTotal;
            deltaGrafico = exigenciaActual - exigenciaOriginal;

            if (deltaGrafico >= 14)
            {
                ajusteNotaCritica = 7f;
                etiquetaAviso = $"Remake sobresaliente: salto gráfico espectacular (+{deltaGrafico} pts visuales)";
            }
            else if (deltaGrafico >= 6)
            {
                ajusteNotaCritica = 4f;
                etiquetaAviso = $"Remake sólido: mejora gráfica moderna (+{deltaGrafico} pts visuales)";
            }
            else if (deltaGrafico > 0)
            {
                ajusteNotaCritica = 1f;
                etiquetaAviso = $"Remake conservador: ligera mejora gráfica (+{deltaGrafico} pts)";
            }
            else
            {
                ajusteNotaCritica = -8f;
                etiquetaAviso = "Remake sin mejora gráfica notable respecto al clásico (-8 nota)";
            }
        }

        private static T ClonarJSON<T>(T origen) where T : class
        {
            if (origen == null) return null;
            string json = JsonUtility.ToJson(origen);
            return JsonUtility.FromJson<T>(json);
        }
    }
}
