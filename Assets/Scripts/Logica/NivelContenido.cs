using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Estado de adecuación cuando se compara la clasificación de edad elegida manualmente por el jugador
    /// frente a la clasificación recomendada automáticamente por NivelContenido.
    /// </summary>
    public enum EstadoAdecuacionClasificacion
    {
        Optima = 0,
        MenorALaRecomendada_PenalizacionCensura = 1,
        MayorALaRecomendada_RestriccionAudiencia = 2
    }

    /// <summary>
    /// Resultado de comparar la clasificación elegida por el jugador con la clasificación recomendada
    /// para la pareja (idTematica, idGenero).
    /// </summary>
    [Serializable]
    public struct ResultadoEvaluacionContenido
    {
        public ClasificacionEdad clasificacionRecomendada;
        public ClasificacionEdad clasificacionElegida;
        public EstadoAdecuacionClasificacion estadoAdecuacion;
        public bool fueExcepcionExacta;
        public float multiplicadorCritica;
        public float multiplicadorAudiencia;
        public string mensajeFeedback;

        public bool EsOptima => estadoAdecuacion == EstadoAdecuacionClasificacion.Optima;
        public bool EsMenorALaRecomendada => estadoAdecuacion == EstadoAdecuacionClasificacion.MenorALaRecomendada_PenalizacionCensura;
        public bool EsMayorALaRecomendada => estadoAdecuacion == EstadoAdecuacionClasificacion.MayorALaRecomendada_RestriccionAudiencia;
    }

    /// <summary>
    /// Resultado de la influencia y sinergia entre el Tono Narrativo elegido y la Clasificación por Edad.
    /// </summary>
    [Serializable]
    public struct ResultadoSinergiaTono
    {
        public TonoNarrativo tono;
        public ClasificacionEdad clasificacionBase;
        public ClasificacionEdad clasificacionAjustada;
        public string etiquetaSinergia;
        public float multiplicadorCriticaTono;
        public string mensajeSinergia;
    }

    /// <summary>
    /// Lógica pura (sin UI) para evaluar automáticamente la clasificación de edad sugerida
    /// (TP, +10, +13, +16, +18) a partir de un idTematica (TematicasJuegos.cs) y un idGenero (GenerosJuegos.cs)
    /// mediante una arquitectura de 3 capas:
    /// 1) Capa de Excepciones Exactas (15 parejas con prioridad máxima).
    /// 2) Capa Base por Temática (33 IDs) + Piso Mínimo por Género (25 IDs), tomando siempre el mayor.
    /// 3) Fallback seguro a TP_Todos.
    /// </summary>
    public class NivelContenido : MonoBehaviour
    {
        public const float MultiplicadorCriticaOptima = 1.00f;
        public const float MultiplicadorCriticaCensura = 0.82f;
        public const float MultiplicadorCriticaSobreclasificado = 0.96f;

        public const float MultiplicadorAudienciaOptima = 1.00f;
        public const float MultiplicadorAudienciaCensura = 0.90f;
        public const float MultiplicadorAudienciaRestringida = 0.78f;

        public const string FeedbackOptimo =
            "Clasificación óptima: Acorde al tono de la temática y las mecánicas del género, sin penalizaciones.";

        public const string FeedbackMenorCensura =
            "Advertencia: Clasificación menor a la recomendada. La crítica puede penalizar el juego por contenido suavizado o censurado.";

        public const string FeedbackMayorRestriccion =
            "Advertencia: Clasificación mayor a la recomendada. Estás restringiendo innecesariamente tu audiencia potencial.";

        // =====================================================================
        // A) CLASIFICACIÓN BASE POR TEMÁTICA (33 IDs)
        // =====================================================================
        private static readonly Dictionary<string, ClasificacionEdad> ClasificacionBasePorTematica =
            new Dictionary<string, ClasificacionEdad>(33)
            {
                // TP (6 temáticas)
                { "futbol", ClasificacionEdad.TP_Todos },
                { "beisbol", ClasificacionEdad.TP_Todos },
                { "tenis", ClasificacionEdad.TP_Todos },
                { "baloncesto", ClasificacionEdad.TP_Todos },
                { "construccion_ciudades", ClasificacionEdad.TP_Todos },
                { "automovilismo_profesional_circuitos", ClasificacionEdad.TP_Todos },

                // +10 (5 temáticas)
                { "vida_escolar_academia", ClasificacionEdad.Mas10_InfantilFantasia },
                { "carreras_callejeras", ClasificacionEdad.Mas10_InfantilFantasia },
                { "exploracion_espacial", ClasificacionEdad.Mas10_InfantilFantasia },
                { "dinosaurios", ClasificacionEdad.Mas10_InfantilFantasia },
                { "superheroes", ClasificacionEdad.Mas10_InfantilFantasia },

                // +13 (9 temáticas)
                { "fantasia_medieval", ClasificacionEdad.Mas13_Adolescentes },
                { "mechas", ClasificacionEdad.Mas13_Adolescentes },
                { "steampunk", ClasificacionEdad.Mas13_Adolescentes },
                { "magia_moderna", ClasificacionEdad.Mas13_Adolescentes },
                { "artes_marciales", ClasificacionEdad.Mas13_Adolescentes },
                { "piratas", ClasificacionEdad.Mas13_Adolescentes },
                { "romance", ClasificacionEdad.Mas13_Adolescentes },
                { "drama", ClasificacionEdad.Mas13_Adolescentes },
                { "ninjas", ClasificacionEdad.Mas13_Adolescentes },

                // +16 (7 temáticas)
                { "postapocaliptico", ClasificacionEdad.Mas16_JovenesAccion },
                { "espionaje", ClasificacionEdad.Mas16_JovenesAccion },
                { "segunda_guerra_mundial", ClasificacionEdad.Mas16_JovenesAccion },
                { "guerra_moderna", ClasificacionEdad.Mas16_JovenesAccion },
                { "samurais", ClasificacionEdad.Mas16_JovenesAccion },
                { "fantasia_oscura", ClasificacionEdad.Mas16_JovenesAccion },
                { "horror_cosmico", ClasificacionEdad.Mas16_JovenesAccion },

                // +18 (6 temáticas)
                { "accion_cyber", ClasificacionEdad.Mas18_SoloAdultos },
                { "terror_espacial", ClasificacionEdad.Mas18_SoloAdultos },
                { "pandillas", ClasificacionEdad.Mas18_SoloAdultos },
                { "mafia", ClasificacionEdad.Mas18_SoloAdultos },
                { "terror_psicologico", ClasificacionEdad.Mas18_SoloAdultos },
                { "apocalipsis_zombi", ClasificacionEdad.Mas18_SoloAdultos }
            };

        // =====================================================================
        // B) PISO MÍNIMO POR GÉNERO (25 IDs)
        // =====================================================================
        private static readonly Dictionary<string, ClasificacionEdad> PisoMinimoPorGenero =
            new Dictionary<string, ClasificacionEdad>(25)
            {
                // TP - Sin piso mínimo (8 géneros)
                { "deportes_directo", ClasificacionEdad.TP_Todos },
                { "carreras_conduccion", ClasificacionEdad.TP_Todos },
                { "simulacion_gestion_tycoon", ClasificacionEdad.TP_Todos },
                { "simulador_vida", ClasificacionEdad.TP_Todos },
                { "plataformas_3d", ClasificacionEdad.TP_Todos },
                { "novela_visual", ClasificacionEdad.TP_Todos },
                { "aventura_narrativa", ClasificacionEdad.TP_Todos },
                { "mundo_abierto_sandbox", ClasificacionEdad.TP_Todos },

                // +10 (8 géneros)
                { "accion_aventura", ClasificacionEdad.Mas10_InfantilFantasia },
                { "arpg", ClasificacionEdad.Mas10_InfantilFantasia },
                { "rpg_turnos", ClasificacionEdad.Mas10_InfantilFantasia },
                { "mmorpg", ClasificacionEdad.Mas10_InfantilFantasia },
                { "survival_crafting", ClasificacionEdad.Mas10_InfantilFantasia },
                { "rts", ClasificacionEdad.Mas10_InfantilFantasia },
                { "estrategia_turnos_tactica", ClasificacionEdad.Mas10_InfantilFantasia },
                { "moba", ClasificacionEdad.Mas10_InfantilFantasia },

                // +13 (6 géneros)
                { "fps", ClasificacionEdad.Mas13_Adolescentes },
                { "tps", ClasificacionEdad.Mas13_Adolescentes },
                { "hack_and_slash", ClasificacionEdad.Mas13_Adolescentes },
                { "sigilo_infiltracion", ClasificacionEdad.Mas13_Adolescentes },
                { "battle_royale", ClasificacionEdad.Mas13_Adolescentes },
                { "lucha_combate_1v1", ClasificacionEdad.Mas13_Adolescentes },

                // +16 (3 géneros)
                { "survival_horror", ClasificacionEdad.Mas16_JovenesAccion },
                { "soulslike", ClasificacionEdad.Mas16_JovenesAccion },
                { "extraction_shooter", ClasificacionEdad.Mas16_JovenesAccion }
            };

        // =====================================================================
        // C) EXCEPCIONES EXACTAS / OVERRIDES (15 PAREJAS)
        // =====================================================================
        private static readonly Dictionary<(string idTematica, string idGenero), ClasificacionEdad> ExcepcionesExactas =
            new Dictionary<(string idTematica, string idGenero), ClasificacionEdad>(15)
            {
                // Forzar a +18 (6 parejas)
                { ("guerra_moderna", "fps"), ClasificacionEdad.Mas18_SoloAdultos },
                { ("segunda_guerra_mundial", "fps"), ClasificacionEdad.Mas18_SoloAdultos },
                { ("samurais", "soulslike"), ClasificacionEdad.Mas18_SoloAdultos },
                { ("samurais", "hack_and_slash"), ClasificacionEdad.Mas18_SoloAdultos },
                { ("fantasia_oscura", "soulslike"), ClasificacionEdad.Mas18_SoloAdultos },
                { ("ninjas", "hack_and_slash"), ClasificacionEdad.Mas18_SoloAdultos },

                // Forzar a +16 (3 parejas)
                { ("vida_escolar_academia", "rpg_turnos"), ClasificacionEdad.Mas16_JovenesAccion },
                { ("accion_cyber", "battle_royale"), ClasificacionEdad.Mas16_JovenesAccion },
                { ("mafia", "simulacion_gestion_tycoon"), ClasificacionEdad.Mas16_JovenesAccion },

                // Forzar a +13 (4 parejas)
                { ("superheroes", "accion_aventura"), ClasificacionEdad.Mas13_Adolescentes },
                { ("superheroes", "mundo_abierto_sandbox"), ClasificacionEdad.Mas13_Adolescentes },
                { ("vida_escolar_academia", "novela_visual"), ClasificacionEdad.Mas13_Adolescentes },
                { ("apocalipsis_zombi", "simulacion_gestion_tycoon"), ClasificacionEdad.Mas13_Adolescentes },

                // Forzar a +10 (2 parejas)
                { ("apocalipsis_zombi", "plataformas_3d"), ClasificacionEdad.Mas10_InfantilFantasia },
                { ("dinosaurios", "simulacion_gestion_tycoon"), ClasificacionEdad.Mas10_InfantilFantasia }
            };

        /// <summary>
        /// Evalúa la clasificación de edad sugerida (TP, +10, +13, +16, +18) en 3 capas:
        /// 1. Capa de Excepciones Exactas (prioridad máxima).
        /// 2. Capa Base por Temática + Piso Mínimo por Género (devuelve el valor más alto entre ambos).
        /// 3. Fallback seguro a ClasificacionEdad.TP_Todos si algún ID no existe o es nulo.
        /// </summary>
        public static ClasificacionEdad EvaluarClasificacion(string idTematica, string idGenero)
        {
            return EvaluarClasificacionDetallada(idTematica, idGenero, out _);
        }

        /// <summary>
        /// Evalúa la clasificación de edad sugerida e informa mediante 'fueExcepcionExacta'
        /// si el resultado provino de la Capa 1 (Excepciones Exactas).
        /// </summary>
        public static ClasificacionEdad EvaluarClasificacionDetallada(
            string idTematica,
            string idGenero,
            out bool fueExcepcionExacta)
        {
            fueExcepcionExacta = false;

            string tematicaNorm = NormalizarId(idTematica);
            string generoNorm = NormalizarId(idGenero);

            if (string.IsNullOrEmpty(tematicaNorm) && string.IsNullOrEmpty(generoNorm))
            {
                return ClasificacionEdad.TP_Todos;
            }

            // 1. Capa de Excepciones Exactas (Prioridad máxima)
            if (!string.IsNullOrEmpty(tematicaNorm) &&
                !string.IsNullOrEmpty(generoNorm) &&
                ExcepcionesExactas.TryGetValue((tematicaNorm, generoNorm), out ClasificacionEdad clasificacionExcepcion))
            {
                fueExcepcionExacta = true;
                return clasificacionExcepcion;
            }

            // 2. Capa Base por Temática + Piso Mínimo por Género (Fallback seguro a TP_Todos si un ID no existe)
            ClasificacionEdad baseTematica = ClasificacionEdad.TP_Todos;
            if (!string.IsNullOrEmpty(tematicaNorm) &&
                ClasificacionBasePorTematica.TryGetValue(tematicaNorm, out ClasificacionEdad encontradaTematica))
            {
                baseTematica = encontradaTematica;
            }

            ClasificacionEdad pisoGenero = ClasificacionEdad.TP_Todos;
            if (!string.IsNullOrEmpty(generoNorm) &&
                PisoMinimoPorGenero.TryGetValue(generoNorm, out ClasificacionEdad encontradoGenero))
            {
                pisoGenero = encontradoGenero;
            }

            // Devuelve siempre el valor más alto entre la base de la temática y el piso del género
            return (int)baseTematica >= (int)pisoGenero ? baseTematica : pisoGenero;
        }

        /// <summary>
        /// Evalúa la clasificación por edad integrando la influencia del Tono Narrativo
        /// (Comedia, Aventura, Dramático, Oscuro) y calcula la sinergia resultante con la clasificación.
        /// </summary>
        public static ClasificacionEdad EvaluarClasificacionConTono(
            string idTematica,
            string idGenero,
            TonoNarrativo tono,
            out bool fueExcepcionExacta,
            out ResultadoSinergiaTono sinergiaTono)
        {
            ClasificacionEdad clasifBase = EvaluarClasificacionDetallada(idTematica, idGenero, out fueExcepcionExacta);
            int nivelBase = (int)clasifBase;
            int nivelAjustado = nivelBase;

            switch (tono)
            {
                case TonoNarrativo.Comedia:
                    if (nivelBase >= (int)ClasificacionEdad.Mas13_Adolescentes)
                    {
                        nivelAjustado = nivelBase - 1;
                    }
                    break;

                case TonoNarrativo.Aventura:
                    if (nivelBase >= (int)ClasificacionEdad.Mas18_SoloAdultos)
                    {
                        nivelAjustado = (int)ClasificacionEdad.Mas16_JovenesAccion;
                    }
                    break;

                case TonoNarrativo.Dramatico:
                    if (nivelBase < (int)ClasificacionEdad.Mas16_JovenesAccion)
                    {
                        nivelAjustado = nivelBase + 1;
                    }
                    break;

                case TonoNarrativo.Oscuro:
                    nivelAjustado = Mathf.Max((int)ClasificacionEdad.Mas16_JovenesAccion, Mathf.Min((int)ClasificacionEdad.Mas18_SoloAdultos, nivelBase + 1));
                    break;
            }

            ClasificacionEdad clasifAjustada = (ClasificacionEdad)Mathf.Clamp(nivelAjustado, 0, 4);
            sinergiaTono = EvaluarSinergiaTonoYEdad(idTematica, idGenero, tono, clasifBase, clasifAjustada);
            return clasifAjustada;
        }

        public static ResultadoSinergiaTono EvaluarSinergiaTonoYEdad(
            string idTematica,
            string idGenero,
            TonoNarrativo tono,
            ClasificacionEdad clasifBase,
            ClasificacionEdad clasifAjustada)
        {
            string temNorm = NormalizarId(idTematica);
            string genNorm = NormalizarId(idGenero);

            bool esBaseOscura =
                clasifBase >= ClasificacionEdad.Mas16_JovenesAccion ||
                temNorm == "fantasia_oscura" || temNorm == "horror_cosmico" ||
                temNorm == "terror_psicologico" || temNorm == "terror_espacial" ||
                temNorm == "apocalipsis_zombi" || temNorm == "postapocaliptico" ||
                genNorm == "soulslike" || genNorm == "survival_horror";

            string etiqueta;
            float mult;
            string detalle;

            switch (tono)
            {
                case TonoNarrativo.Comedia:
                    if (clasifBase <= ClasificacionEdad.Mas10_InfantilFantasia)
                    {
                        etiqueta = "Sinergia Excelente (+10%)";
                        mult = 1.10f;
                        detalle = "El humor ligero potencia la accesibilidad para todo público.";
                    }
                    else if (clasifBase == ClasificacionEdad.Mas13_Adolescentes)
                    {
                        etiqueta = "Sinergia Buena (+4%)";
                        mult = 1.04f;
                        detalle = "El tono cómico suaviza la clasificación y amplía la audiencia.";
                    }
                    else if (clasifBase == ClasificacionEdad.Mas16_JovenesAccion)
                    {
                        etiqueta = "Sinergia Neutra (0%)";
                        mult = 1.00f;
                        detalle = "Humor ácido en una temática madura: suaviza la clasificación.";
                    }
                    else
                    {
                        etiqueta = "Contraste de Tono (-6%)";
                        mult = 0.94f;
                        detalle = "La comedia reduce el impacto de una temática originalmente +18.";
                    }
                    break;

                case TonoNarrativo.Aventura:
                    if (clasifBase == ClasificacionEdad.Mas10_InfantilFantasia || clasifBase == ClasificacionEdad.Mas13_Adolescentes)
                    {
                        etiqueta = "Sinergia Excelente (+10%)";
                        mult = 1.10f;
                        detalle = "El espíritu de aventura encaja a la perfección con esta clasificación.";
                    }
                    else if (clasifBase == ClasificacionEdad.TP_Todos || clasifBase == ClasificacionEdad.Mas16_JovenesAccion)
                    {
                        etiqueta = "Sinergia Buena (+4%)";
                        mult = 1.04f;
                        detalle = "Un enfoque aventurero equilibra acción y accesibilidad.";
                    }
                    else
                    {
                        etiqueta = "Sinergia Neutra (0%)";
                        mult = 1.00f;
                        detalle = "Suaviza ligeramente el enfoque +18 hacia una aventura +16.";
                    }
                    break;

                case TonoNarrativo.Dramatico:
                    if (clasifBase == ClasificacionEdad.Mas13_Adolescentes || clasifBase == ClasificacionEdad.Mas16_JovenesAccion)
                    {
                        etiqueta = "Sinergia Excelente (+10%)";
                        mult = 1.10f;
                        detalle = "El peso dramático eleva la profundidad narrativa y crítica.";
                    }
                    else if (clasifBase == ClasificacionEdad.Mas18_SoloAdultos)
                    {
                        etiqueta = "Sinergia Buena (+5%)";
                        mult = 1.05f;
                        detalle = "Aporta madurez emocional a una propuesta adulta.";
                    }
                    else if (clasifBase == ClasificacionEdad.Mas10_InfantilFantasia)
                    {
                        etiqueta = "Sinergia Neutra (0%)";
                        mult = 1.00f;
                        detalle = "El tono dramático eleva la clasificación hacia público juvenil.";
                    }
                    else
                    {
                        etiqueta = "Contraste de Tono (-5%)";
                        mult = 0.95f;
                        detalle = "Un tono dramático resulta denso para una temática base TP.";
                    }
                    break;

                case TonoNarrativo.Oscuro:
                    if (esBaseOscura)
                    {
                        etiqueta = "Sinergia Máxima (+12%)";
                        mult = 1.12f;
                        detalle = "Tono oscuro en sintonía total con temática/género maduro (+18).";
                    }
                    else if (clasifBase == ClasificacionEdad.Mas13_Adolescentes)
                    {
                        etiqueta = "Sinergia Buena (+5%)";
                        mult = 1.05f;
                        detalle = "Aporta un giro más crudo y eleva la clasificación a +16.";
                    }
                    else
                    {
                        etiqueta = "Contraste de Tono (-6%)";
                        mult = 0.94f;
                        detalle = "Un tono oscuro endurece la clasificación a +16 en una base ligera.";
                    }
                    break;

                default:
                    etiqueta = "Sinergia Neutra (0%)";
                    mult = 1.00f;
                    detalle = "Tono narrativo estándar.";
                    break;
            }

            return new ResultadoSinergiaTono
            {
                tono = tono,
                clasificacionBase = clasifBase,
                clasificacionAjustada = clasifAjustada,
                etiquetaSinergia = etiqueta,
                multiplicadorCriticaTono = mult,
                mensajeSinergia = detalle
            };
        }

        /// <summary>
        /// Sobrecarga para recibir directamente los objetos DatosTematica y DatosGenero.
        /// </summary>
        public static ClasificacionEdad EvaluarClasificacion(
            TematicasJuegos.DatosTematica tematica,
            GenerosJuegos.DatosGenero genero)
        {
            string idTematica = tematica != null ? tematica.idTematica : string.Empty;
            string idGenero = genero != null ? genero.idGenero : string.Empty;
            return EvaluarClasificacion(idTematica, idGenero);
        }

        /// <summary>
        /// Compara la clasificación elegida por el jugador frente a la clasificación recomendada
        /// para determinar si es Óptima, Menor (penalización por contenido suavizado/censurado)
        /// o Mayor (advertencia de restricción innecesaria de audiencia).
        /// </summary>
        public static ResultadoEvaluacionContenido EvaluarAdecuacionSeleccion(
            string idTematica,
            string idGenero,
            ClasificacionEdad clasificacionElegida)
        {
            ClasificacionEdad recomendada = EvaluarClasificacionDetallada(idTematica, idGenero, out bool fueExcepcion);
            return CompararConRecomendada(clasificacionElegida, recomendada, fueExcepcion);
        }

        /// <summary>
        /// Compara directamente una clasificación elegida contra una clasificación recomendada ya calculada.
        /// </summary>
        public static ResultadoEvaluacionContenido CompararConRecomendada(
            ClasificacionEdad clasificacionElegida,
            ClasificacionEdad clasificacionRecomendada,
            bool fueExcepcionExacta = false)
        {
            if ((int)clasificacionElegida < (int)clasificacionRecomendada)
            {
                return new ResultadoEvaluacionContenido
                {
                    clasificacionRecomendada = clasificacionRecomendada,
                    clasificacionElegida = clasificacionElegida,
                    estadoAdecuacion = EstadoAdecuacionClasificacion.MenorALaRecomendada_PenalizacionCensura,
                    fueExcepcionExacta = fueExcepcionExacta,
                    multiplicadorCritica = MultiplicadorCriticaCensura,
                    multiplicadorAudiencia = MultiplicadorAudienciaCensura,
                    mensajeFeedback = FeedbackMenorCensura
                };
            }

            if ((int)clasificacionElegida > (int)clasificacionRecomendada)
            {
                return new ResultadoEvaluacionContenido
                {
                    clasificacionRecomendada = clasificacionRecomendada,
                    clasificacionElegida = clasificacionElegida,
                    estadoAdecuacion = EstadoAdecuacionClasificacion.MayorALaRecomendada_RestriccionAudiencia,
                    fueExcepcionExacta = fueExcepcionExacta,
                    multiplicadorCritica = MultiplicadorCriticaSobreclasificado,
                    multiplicadorAudiencia = MultiplicadorAudienciaRestringida,
                    mensajeFeedback = FeedbackMayorRestriccion
                };
            }

            return new ResultadoEvaluacionContenido
            {
                clasificacionRecomendada = clasificacionRecomendada,
                clasificacionElegida = clasificacionElegida,
                estadoAdecuacion = EstadoAdecuacionClasificacion.Optima,
                fueExcepcionExacta = fueExcepcionExacta,
                multiplicadorCritica = MultiplicadorCriticaOptima,
                multiplicadorAudiencia = MultiplicadorAudienciaOptima,
                mensajeFeedback = FeedbackOptimo
            };
        }

        /// <summary>
        /// Devuelve la clasificación base individual de una temática (fallback seguro a TP_Todos).
        /// </summary>
        public static ClasificacionEdad ObtenerClasificacionBaseTematica(string idTematica)
        {
            string norm = NormalizarId(idTematica);
            if (!string.IsNullOrEmpty(norm) && ClasificacionBasePorTematica.TryGetValue(norm, out ClasificacionEdad clasif))
            {
                return clasif;
            }

            return ClasificacionEdad.TP_Todos;
        }

        /// <summary>
        /// Devuelve el piso mínimo individual de un género (fallback seguro a TP_Todos).
        /// </summary>
        public static ClasificacionEdad ObtenerPisoMinimoGenero(string idGenero)
        {
            string norm = NormalizarId(idGenero);
            if (!string.IsNullOrEmpty(norm) && PisoMinimoPorGenero.TryGetValue(norm, out ClasificacionEdad clasif))
            {
                return clasif;
            }

            return ClasificacionEdad.TP_Todos;
        }

        private static string NormalizarId(string rawId)
        {
            return string.IsNullOrWhiteSpace(rawId) ? string.Empty : rawId.Trim().ToLowerInvariant();
        }
    }
}
