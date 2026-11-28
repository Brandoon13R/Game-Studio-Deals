using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Nivel de afinidad entre una temática (catalogoTematicas) y un género (catalogoGeneros).
    /// </summary>
    public enum NivelSinergia
    {
        Mala = 0,
        Neutral = 1,
        Excelente = 2
    }

    /// <summary>
    /// Resultado devuelto al evaluar la compatibilidad entre una temática y un género de videojuego.
    /// </summary>
    [Serializable]
    public struct ResultadoSinergia
    {
        public NivelSinergia nivel;
        public float multiplicador;
        public string mensajeFeedback;

        public ResultadoSinergia(NivelSinergia nivel, float multiplicador, string mensajeFeedback)
        {
            this.nivel = nivel;
            this.multiplicador = multiplicador;
            this.mensajeFeedback = mensajeFeedback;
        }
    }

    /// <summary>
    /// Sistema central de compatibilidad y sinergia entre las 33 temáticas de TematicasJuegos.cs
    /// y los 25 géneros de GenerosJuegos.cs.
    /// </summary>
    public class CompatibilidadJuegos : MonoBehaviour
    {
        public const float MultiplicadorExcelente = 1.25f;
        public const float MultiplicadorNeutral = 1.0f;
        public const float MultiplicadorMala = 0.75f;

        public const string FeedbackExcelente = "¡Combinación maestra! Esta temática potencia al máximo las mecánicas del género";
        public const string FeedbackNeutral = "Combinación estándar";
        public const string FeedbackMala = "El público no encuentra sentido a esta mezcla";

        /// <summary>
        /// Diccionario precargado con las combinaciones (tematicaId, generoId) en minúsculas
        /// clasificadas como Excelentes o Malas. Cualquier combinación no registrada se evalúa como Neutral.
        /// </summary>
        private static readonly Dictionary<(string tematicaId, string generoId), NivelSinergia> DiccionarioSinergias =
            new Dictionary<(string tematicaId, string generoId), NivelSinergia>
            {
                // =========================================================================
                // 1. SHOOTER EN PRIMERA PERSONA ("fps")
                // =========================================================================
                { ("guerra_moderna", "fps"), NivelSinergia.Excelente },
                { ("segunda_guerra_mundial", "fps"), NivelSinergia.Excelente },
                { ("accion_cyber", "fps"), NivelSinergia.Excelente },
                { ("terror_espacial", "fps"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "fps"), NivelSinergia.Excelente },
                { ("postapocaliptico", "fps"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "fps"), NivelSinergia.Excelente },
                { ("dinosaurios", "fps"), NivelSinergia.Excelente },
                { ("espionaje", "fps"), NivelSinergia.Excelente },

                { ("romance", "fps"), NivelSinergia.Mala },
                { ("drama", "fps"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "fps"), NivelSinergia.Mala },
                { ("construccion_ciudades", "fps"), NivelSinergia.Mala },
                { ("futbol", "fps"), NivelSinergia.Mala },
                { ("beisbol", "fps"), NivelSinergia.Mala },
                { ("tenis", "fps"), NivelSinergia.Mala },
                { ("baloncesto", "fps"), NivelSinergia.Mala },
                { ("carreras_callejeras", "fps"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "fps"), NivelSinergia.Mala },
                { ("artes_marciales", "fps"), NivelSinergia.Mala },

                // =========================================================================
                // 2. SHOOTER EN TERCERA PERSONA ("tps")
                // =========================================================================
                { ("guerra_moderna", "tps"), NivelSinergia.Excelente },
                { ("segunda_guerra_mundial", "tps"), NivelSinergia.Excelente },
                { ("accion_cyber", "tps"), NivelSinergia.Excelente },
                { ("postapocaliptico", "tps"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "tps"), NivelSinergia.Excelente },
                { ("mafia", "tps"), NivelSinergia.Excelente },
                { ("pandillas", "tps"), NivelSinergia.Excelente },
                { ("espionaje", "tps"), NivelSinergia.Excelente },
                { ("terror_espacial", "tps"), NivelSinergia.Excelente },
                { ("mechas", "tps"), NivelSinergia.Excelente },
                { ("dinosaurios", "tps"), NivelSinergia.Excelente },

                { ("romance", "tps"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "tps"), NivelSinergia.Mala },
                { ("construccion_ciudades", "tps"), NivelSinergia.Mala },
                { ("futbol", "tps"), NivelSinergia.Mala },
                { ("beisbol", "tps"), NivelSinergia.Mala },
                { ("tenis", "tps"), NivelSinergia.Mala },
                { ("baloncesto", "tps"), NivelSinergia.Mala },
                { ("carreras_callejeras", "tps"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "tps"), NivelSinergia.Mala },

                // =========================================================================
                // 3. ACCIÓN Y AVENTURA ("accion_aventura")
                // =========================================================================
                { ("piratas", "accion_aventura"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "accion_aventura"), NivelSinergia.Excelente },
                { ("samurais", "accion_aventura"), NivelSinergia.Excelente },
                { ("ninjas", "accion_aventura"), NivelSinergia.Excelente },
                { ("superheroes", "accion_aventura"), NivelSinergia.Excelente },
                { ("accion_cyber", "accion_aventura"), NivelSinergia.Excelente },
                { ("postapocaliptico", "accion_aventura"), NivelSinergia.Excelente },
                { ("steampunk", "accion_aventura"), NivelSinergia.Excelente },
                { ("magia_moderna", "accion_aventura"), NivelSinergia.Excelente },
                { ("mafia", "accion_aventura"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "accion_aventura"), NivelSinergia.Excelente },
                { ("dinosaurios", "accion_aventura"), NivelSinergia.Excelente },
                { ("artes_marciales", "accion_aventura"), NivelSinergia.Excelente },

                { ("futbol", "accion_aventura"), NivelSinergia.Mala },
                { ("beisbol", "accion_aventura"), NivelSinergia.Mala },
                { ("tenis", "accion_aventura"), NivelSinergia.Mala },
                { ("baloncesto", "accion_aventura"), NivelSinergia.Mala },
                { ("construccion_ciudades", "accion_aventura"), NivelSinergia.Mala },
                { ("carreras_callejeras", "accion_aventura"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "accion_aventura"), NivelSinergia.Mala },

                // =========================================================================
                // 4. HACK AND SLASH ("hack_and_slash")
                // Ideal para Samuráis, Fantasía Oscura, Mechas, Ninjas, Artes Marciales
                // =========================================================================
                { ("samurais", "hack_and_slash"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "hack_and_slash"), NivelSinergia.Excelente },
                { ("mechas", "hack_and_slash"), NivelSinergia.Excelente },
                { ("ninjas", "hack_and_slash"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "hack_and_slash"), NivelSinergia.Excelente },
                { ("artes_marciales", "hack_and_slash"), NivelSinergia.Excelente },
                { ("superheroes", "hack_and_slash"), NivelSinergia.Excelente },
                { ("accion_cyber", "hack_and_slash"), NivelSinergia.Excelente },
                { ("magia_moderna", "hack_and_slash"), NivelSinergia.Excelente },

                { ("romance", "hack_and_slash"), NivelSinergia.Mala },
                { ("drama", "hack_and_slash"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "hack_and_slash"), NivelSinergia.Mala },
                { ("construccion_ciudades", "hack_and_slash"), NivelSinergia.Mala },
                { ("futbol", "hack_and_slash"), NivelSinergia.Mala },
                { ("beisbol", "hack_and_slash"), NivelSinergia.Mala },
                { ("tenis", "hack_and_slash"), NivelSinergia.Mala },
                { ("baloncesto", "hack_and_slash"), NivelSinergia.Mala },
                { ("carreras_callejeras", "hack_and_slash"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "hack_and_slash"), NivelSinergia.Mala },
                { ("espionaje", "hack_and_slash"), NivelSinergia.Mala },

                // =========================================================================
                // 5. SIGILO / INFILTRACIÓN ("sigilo_infiltracion")
                // Ideal para Ninjas, Espionaje, Terror Espacial
                // =========================================================================
                { ("ninjas", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("espionaje", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("terror_espacial", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("accion_cyber", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("samurais", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("mafia", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("steampunk", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("guerra_moderna", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("segunda_guerra_mundial", "sigilo_infiltracion"), NivelSinergia.Excelente },
                { ("piratas", "sigilo_infiltracion"), NivelSinergia.Excelente },

                { ("futbol", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("beisbol", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("tenis", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("baloncesto", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("carreras_callejeras", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("construccion_ciudades", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("romance", "sigilo_infiltracion"), NivelSinergia.Mala },
                { ("mechas", "sigilo_infiltracion"), NivelSinergia.Mala },

                // =========================================================================
                // 6. BATTLE ROYALE ("battle_royale")
                // =========================================================================
                { ("guerra_moderna", "battle_royale"), NivelSinergia.Excelente },
                { ("accion_cyber", "battle_royale"), NivelSinergia.Excelente },
                { ("postapocaliptico", "battle_royale"), NivelSinergia.Excelente },
                { ("superheroes", "battle_royale"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "battle_royale"), NivelSinergia.Excelente },
                { ("magia_moderna", "battle_royale"), NivelSinergia.Excelente },
                { ("pandillas", "battle_royale"), NivelSinergia.Excelente },
                { ("mechas", "battle_royale"), NivelSinergia.Excelente },
                { ("dinosaurios", "battle_royale"), NivelSinergia.Excelente },

                { ("romance", "battle_royale"), NivelSinergia.Mala },
                { ("drama", "battle_royale"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "battle_royale"), NivelSinergia.Mala },
                { ("terror_psicologico", "battle_royale"), NivelSinergia.Mala },
                { ("construccion_ciudades", "battle_royale"), NivelSinergia.Mala },
                { ("futbol", "battle_royale"), NivelSinergia.Mala },
                { ("beisbol", "battle_royale"), NivelSinergia.Mala },
                { ("tenis", "battle_royale"), NivelSinergia.Mala },
                { ("baloncesto", "battle_royale"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "battle_royale"), NivelSinergia.Mala },

                // =========================================================================
                // 7. EXTRACTION SHOOTER ("extraction_shooter")
                // =========================================================================
                { ("guerra_moderna", "extraction_shooter"), NivelSinergia.Excelente },
                { ("postapocaliptico", "extraction_shooter"), NivelSinergia.Excelente },
                { ("accion_cyber", "extraction_shooter"), NivelSinergia.Excelente },
                { ("terror_espacial", "extraction_shooter"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "extraction_shooter"), NivelSinergia.Excelente },
                { ("dinosaurios", "extraction_shooter"), NivelSinergia.Excelente },
                { ("espionaje", "extraction_shooter"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "extraction_shooter"), NivelSinergia.Excelente },

                { ("romance", "extraction_shooter"), NivelSinergia.Mala },
                { ("drama", "extraction_shooter"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "extraction_shooter"), NivelSinergia.Mala },
                { ("construccion_ciudades", "extraction_shooter"), NivelSinergia.Mala },
                { ("futbol", "extraction_shooter"), NivelSinergia.Mala },
                { ("beisbol", "extraction_shooter"), NivelSinergia.Mala },
                { ("tenis", "extraction_shooter"), NivelSinergia.Mala },
                { ("baloncesto", "extraction_shooter"), NivelSinergia.Mala },
                { ("carreras_callejeras", "extraction_shooter"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "extraction_shooter"), NivelSinergia.Mala },
                { ("fantasia_medieval", "extraction_shooter"), NivelSinergia.Mala },

                // =========================================================================
                // 8. RPG DE ACCIÓN ("arpg")
                // =========================================================================
                { ("fantasia_medieval", "arpg"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "arpg"), NivelSinergia.Excelente },
                { ("accion_cyber", "arpg"), NivelSinergia.Excelente },
                { ("postapocaliptico", "arpg"), NivelSinergia.Excelente },
                { ("samurais", "arpg"), NivelSinergia.Excelente },
                { ("steampunk", "arpg"), NivelSinergia.Excelente },
                { ("magia_moderna", "arpg"), NivelSinergia.Excelente },
                { ("piratas", "arpg"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "arpg"), NivelSinergia.Excelente },
                { ("superheroes", "arpg"), NivelSinergia.Excelente },
                { ("artes_marciales", "arpg"), NivelSinergia.Excelente },

                { ("futbol", "arpg"), NivelSinergia.Mala },
                { ("beisbol", "arpg"), NivelSinergia.Mala },
                { ("tenis", "arpg"), NivelSinergia.Mala },
                { ("baloncesto", "arpg"), NivelSinergia.Mala },
                { ("carreras_callejeras", "arpg"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "arpg"), NivelSinergia.Mala },
                { ("construccion_ciudades", "arpg"), NivelSinergia.Mala },

                // =========================================================================
                // 9. RPG POR TURNOS ("rpg_turnos")
                // Ideal para Fantasía, Vida Escolar
                // =========================================================================
                { ("fantasia_medieval", "rpg_turnos"), NivelSinergia.Excelente },
                { ("vida_escolar_academia", "rpg_turnos"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "rpg_turnos"), NivelSinergia.Excelente },
                { ("magia_moderna", "rpg_turnos"), NivelSinergia.Excelente },
                { ("steampunk", "rpg_turnos"), NivelSinergia.Excelente },
                { ("accion_cyber", "rpg_turnos"), NivelSinergia.Excelente },
                { ("piratas", "rpg_turnos"), NivelSinergia.Excelente },
                { ("mechas", "rpg_turnos"), NivelSinergia.Excelente },
                { ("samurais", "rpg_turnos"), NivelSinergia.Excelente },
                { ("superheroes", "rpg_turnos"), NivelSinergia.Excelente },
                { ("horror_cosmico", "rpg_turnos"), NivelSinergia.Excelente },

                { ("futbol", "rpg_turnos"), NivelSinergia.Mala },
                { ("beisbol", "rpg_turnos"), NivelSinergia.Mala },
                { ("tenis", "rpg_turnos"), NivelSinergia.Mala },
                { ("baloncesto", "rpg_turnos"), NivelSinergia.Mala },
                { ("carreras_callejeras", "rpg_turnos"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "rpg_turnos"), NivelSinergia.Mala },
                { ("construccion_ciudades", "rpg_turnos"), NivelSinergia.Mala },

                // =========================================================================
                // 10. SOULSLIKE ("soulslike")
                // Ideal para Fantasía Oscura, Samuráis
                // =========================================================================
                { ("fantasia_oscura", "soulslike"), NivelSinergia.Excelente },
                { ("samurais", "soulslike"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "soulslike"), NivelSinergia.Excelente },
                { ("horror_cosmico", "soulslike"), NivelSinergia.Excelente },
                { ("ninjas", "soulslike"), NivelSinergia.Excelente },
                { ("steampunk", "soulslike"), NivelSinergia.Excelente },
                { ("mechas", "soulslike"), NivelSinergia.Excelente },
                { ("accion_cyber", "soulslike"), NivelSinergia.Excelente },
                { ("postapocaliptico", "soulslike"), NivelSinergia.Excelente },

                { ("romance", "soulslike"), NivelSinergia.Mala },
                { ("drama", "soulslike"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "soulslike"), NivelSinergia.Mala },
                { ("construccion_ciudades", "soulslike"), NivelSinergia.Mala },
                { ("futbol", "soulslike"), NivelSinergia.Mala },
                { ("beisbol", "soulslike"), NivelSinergia.Mala },
                { ("tenis", "soulslike"), NivelSinergia.Mala },
                { ("baloncesto", "soulslike"), NivelSinergia.Mala },
                { ("carreras_callejeras", "soulslike"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "soulslike"), NivelSinergia.Mala },

                // =========================================================================
                // 11. MMORPG ("mmorpg")
                // =========================================================================
                { ("fantasia_medieval", "mmorpg"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "mmorpg"), NivelSinergia.Excelente },
                { ("accion_cyber", "mmorpg"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "mmorpg"), NivelSinergia.Excelente },
                { ("magia_moderna", "mmorpg"), NivelSinergia.Excelente },
                { ("piratas", "mmorpg"), NivelSinergia.Excelente },
                { ("artes_marciales", "mmorpg"), NivelSinergia.Excelente },
                { ("steampunk", "mmorpg"), NivelSinergia.Excelente },
                { ("superheroes", "mmorpg"), NivelSinergia.Excelente },
                { ("postapocaliptico", "mmorpg"), NivelSinergia.Excelente },

                { ("romance", "mmorpg"), NivelSinergia.Mala },
                { ("drama", "mmorpg"), NivelSinergia.Mala },
                { ("terror_psicologico", "mmorpg"), NivelSinergia.Mala },
                { ("construccion_ciudades", "mmorpg"), NivelSinergia.Mala },
                { ("futbol", "mmorpg"), NivelSinergia.Mala },
                { ("beisbol", "mmorpg"), NivelSinergia.Mala },
                { ("tenis", "mmorpg"), NivelSinergia.Mala },
                { ("baloncesto", "mmorpg"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "mmorpg"), NivelSinergia.Mala },

                // =========================================================================
                // 12. NOVELA VISUAL ("novela_visual")
                // Ideal para Romance, Vida Escolar, Terror Psicológico, Drama
                // =========================================================================
                { ("romance", "novela_visual"), NivelSinergia.Excelente },
                { ("vida_escolar_academia", "novela_visual"), NivelSinergia.Excelente },
                { ("terror_psicologico", "novela_visual"), NivelSinergia.Excelente },
                { ("drama", "novela_visual"), NivelSinergia.Excelente },
                { ("horror_cosmico", "novela_visual"), NivelSinergia.Excelente },
                { ("magia_moderna", "novela_visual"), NivelSinergia.Excelente },
                { ("espionaje", "novela_visual"), NivelSinergia.Excelente },
                { ("accion_cyber", "novela_visual"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "novela_visual"), NivelSinergia.Excelente },

                { ("futbol", "novela_visual"), NivelSinergia.Mala },
                { ("beisbol", "novela_visual"), NivelSinergia.Mala },
                { ("tenis", "novela_visual"), NivelSinergia.Mala },
                { ("baloncesto", "novela_visual"), NivelSinergia.Mala },
                { ("carreras_callejeras", "novela_visual"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "novela_visual"), NivelSinergia.Mala },
                { ("construccion_ciudades", "novela_visual"), NivelSinergia.Mala },
                { ("guerra_moderna", "novela_visual"), NivelSinergia.Mala },
                { ("segunda_guerra_mundial", "novela_visual"), NivelSinergia.Mala },
                { ("dinosaurios", "novela_visual"), NivelSinergia.Mala },

                // =========================================================================
                // 13. AVENTURA NARRATIVA ("aventura_narrativa")
                // Ideal para Drama, Horror Cósmico
                // =========================================================================
                { ("drama", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("horror_cosmico", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("terror_psicologico", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("romance", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("espionaje", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("mafia", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("accion_cyber", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("vida_escolar_academia", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("magia_moderna", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("postapocaliptico", "aventura_narrativa"), NivelSinergia.Excelente },
                { ("superheroes", "aventura_narrativa"), NivelSinergia.Excelente },

                { ("futbol", "aventura_narrativa"), NivelSinergia.Mala },
                { ("beisbol", "aventura_narrativa"), NivelSinergia.Mala },
                { ("tenis", "aventura_narrativa"), NivelSinergia.Mala },
                { ("baloncesto", "aventura_narrativa"), NivelSinergia.Mala },
                { ("carreras_callejeras", "aventura_narrativa"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "aventura_narrativa"), NivelSinergia.Mala },
                { ("construccion_ciudades", "aventura_narrativa"), NivelSinergia.Mala },

                // =========================================================================
                // 14. SURVIVAL HORROR ("survival_horror")
                // Ideal para Terror Espacial, Apocalipsis Zombi
                // =========================================================================
                { ("terror_espacial", "survival_horror"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "survival_horror"), NivelSinergia.Excelente },
                { ("terror_psicologico", "survival_horror"), NivelSinergia.Excelente },
                { ("horror_cosmico", "survival_horror"), NivelSinergia.Excelente },
                { ("dinosaurios", "survival_horror"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "survival_horror"), NivelSinergia.Excelente },
                { ("postapocaliptico", "survival_horror"), NivelSinergia.Excelente },

                { ("futbol", "survival_horror"), NivelSinergia.Mala },
                { ("beisbol", "survival_horror"), NivelSinergia.Mala },
                { ("tenis", "survival_horror"), NivelSinergia.Mala },
                { ("baloncesto", "survival_horror"), NivelSinergia.Mala },
                { ("carreras_callejeras", "survival_horror"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "survival_horror"), NivelSinergia.Mala },
                { ("construccion_ciudades", "survival_horror"), NivelSinergia.Mala },
                { ("romance", "survival_horror"), NivelSinergia.Mala },
                { ("superheroes", "survival_horror"), NivelSinergia.Mala },
                { ("artes_marciales", "survival_horror"), NivelSinergia.Mala },

                // =========================================================================
                // 15. SUPERVIVENCIA Y FABRICACIÓN ("survival_crafting")
                // Ideal para Dinosaurios, Postapocalíptico, Zombis
                // =========================================================================
                { ("dinosaurios", "survival_crafting"), NivelSinergia.Excelente },
                { ("postapocaliptico", "survival_crafting"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "survival_crafting"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "survival_crafting"), NivelSinergia.Excelente },
                { ("piratas", "survival_crafting"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "survival_crafting"), NivelSinergia.Excelente },
                { ("terror_espacial", "survival_crafting"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "survival_crafting"), NivelSinergia.Excelente },

                { ("futbol", "survival_crafting"), NivelSinergia.Mala },
                { ("beisbol", "survival_crafting"), NivelSinergia.Mala },
                { ("tenis", "survival_crafting"), NivelSinergia.Mala },
                { ("baloncesto", "survival_crafting"), NivelSinergia.Mala },
                { ("carreras_callejeras", "survival_crafting"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "survival_crafting"), NivelSinergia.Mala },
                { ("romance", "survival_crafting"), NivelSinergia.Mala },
                { ("drama", "survival_crafting"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "survival_crafting"), NivelSinergia.Mala },
                { ("espionaje", "survival_crafting"), NivelSinergia.Mala },
                { ("mafia", "survival_crafting"), NivelSinergia.Mala },
                { ("pandillas", "survival_crafting"), NivelSinergia.Mala },
                { ("artes_marciales", "survival_crafting"), NivelSinergia.Mala },

                // =========================================================================
                // 16. MUNDO ABIERTO / SANDBOX ("mundo_abierto_sandbox")
                // Ideal para Pandillas, Mafia, Cyberpunk, Superhéroes
                // =========================================================================
                { ("pandillas", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("mafia", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("accion_cyber", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("superheroes", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("piratas", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("postapocaliptico", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("samurais", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("apocalipsis_zombi", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("dinosaurios", "mundo_abierto_sandbox"), NivelSinergia.Excelente },
                { ("carreras_callejeras", "mundo_abierto_sandbox"), NivelSinergia.Excelente },

                { ("futbol", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("beisbol", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("tenis", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("baloncesto", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("terror_psicologico", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("romance", "mundo_abierto_sandbox"), NivelSinergia.Mala },
                { ("construccion_ciudades", "mundo_abierto_sandbox"), NivelSinergia.Mala },

                // =========================================================================
                // 17. ESTRATEGIA EN TIEMPO REAL ("rts")
                // Ideal para Guerra Moderna, Segunda Guerra Mundial, Mechas
                // =========================================================================
                { ("guerra_moderna", "rts"), NivelSinergia.Excelente },
                { ("segunda_guerra_mundial", "rts"), NivelSinergia.Excelente },
                { ("mechas", "rts"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "rts"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "rts"), NivelSinergia.Excelente },
                { ("steampunk", "rts"), NivelSinergia.Excelente },
                { ("postapocaliptico", "rts"), NivelSinergia.Excelente },
                { ("dinosaurios", "rts"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "rts"), NivelSinergia.Excelente },

                { ("romance", "rts"), NivelSinergia.Mala },
                { ("drama", "rts"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "rts"), NivelSinergia.Mala },
                { ("terror_psicologico", "rts"), NivelSinergia.Mala },
                { ("carreras_callejeras", "rts"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "rts"), NivelSinergia.Mala },
                { ("futbol", "rts"), NivelSinergia.Mala },
                { ("beisbol", "rts"), NivelSinergia.Mala },
                { ("tenis", "rts"), NivelSinergia.Mala },
                { ("baloncesto", "rts"), NivelSinergia.Mala },
                { ("artes_marciales", "rts"), NivelSinergia.Mala },

                // =========================================================================
                // 18. ESTRATEGIA POR TURNOS / TÁCTICA ("estrategia_turnos_tactica")
                // Ideal para Guerra, Mechas, Fantasía
                // =========================================================================
                { ("guerra_moderna", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("segunda_guerra_mundial", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("mechas", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("samurais", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("espionaje", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("mafia", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("accion_cyber", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("steampunk", "estrategia_turnos_tactica"), NivelSinergia.Excelente },
                { ("superheroes", "estrategia_turnos_tactica"), NivelSinergia.Excelente },

                { ("romance", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("drama", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("terror_psicologico", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("carreras_callejeras", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("futbol", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("beisbol", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("tenis", "estrategia_turnos_tactica"), NivelSinergia.Mala },
                { ("baloncesto", "estrategia_turnos_tactica"), NivelSinergia.Mala },

                // =========================================================================
                // 19. MOBA ("moba")
                // =========================================================================
                { ("fantasia_medieval", "moba"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "moba"), NivelSinergia.Excelente },
                { ("magia_moderna", "moba"), NivelSinergia.Excelente },
                { ("superheroes", "moba"), NivelSinergia.Excelente },
                { ("accion_cyber", "moba"), NivelSinergia.Excelente },
                { ("mechas", "moba"), NivelSinergia.Excelente },
                { ("artes_marciales", "moba"), NivelSinergia.Excelente },
                { ("samurais", "moba"), NivelSinergia.Excelente },
                { ("ninjas", "moba"), NivelSinergia.Excelente },

                { ("romance", "moba"), NivelSinergia.Mala },
                { ("drama", "moba"), NivelSinergia.Mala },
                { ("terror_psicologico", "moba"), NivelSinergia.Mala },
                { ("construccion_ciudades", "moba"), NivelSinergia.Mala },
                { ("segunda_guerra_mundial", "moba"), NivelSinergia.Mala },
                { ("mafia", "moba"), NivelSinergia.Mala },
                { ("espionaje", "moba"), NivelSinergia.Mala },
                { ("futbol", "moba"), NivelSinergia.Mala },
                { ("beisbol", "moba"), NivelSinergia.Mala },
                { ("tenis", "moba"), NivelSinergia.Mala },
                { ("baloncesto", "moba"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "moba"), NivelSinergia.Mala },

                // =========================================================================
                // 20. DEPORTES (JUGABILIDAD DIRECTA) ("deportes_directo")
                // Ideal para Fútbol, Béisbol, Tenis, Baloncesto
                // =========================================================================
                { ("futbol", "deportes_directo"), NivelSinergia.Excelente },
                { ("beisbol", "deportes_directo"), NivelSinergia.Excelente },
                { ("tenis", "deportes_directo"), NivelSinergia.Excelente },
                { ("baloncesto", "deportes_directo"), NivelSinergia.Excelente },
                { ("artes_marciales", "deportes_directo"), NivelSinergia.Excelente },

                { ("terror_espacial", "deportes_directo"), NivelSinergia.Mala },
                { ("terror_psicologico", "deportes_directo"), NivelSinergia.Mala },
                { ("horror_cosmico", "deportes_directo"), NivelSinergia.Mala },
                { ("apocalipsis_zombi", "deportes_directo"), NivelSinergia.Mala },
                { ("postapocaliptico", "deportes_directo"), NivelSinergia.Mala },
                { ("segunda_guerra_mundial", "deportes_directo"), NivelSinergia.Mala },
                { ("guerra_moderna", "deportes_directo"), NivelSinergia.Mala },
                { ("mafia", "deportes_directo"), NivelSinergia.Mala },
                { ("espionaje", "deportes_directo"), NivelSinergia.Mala },
                { ("romance", "deportes_directo"), NivelSinergia.Mala },
                { ("drama", "deportes_directo"), NivelSinergia.Mala },
                { ("construccion_ciudades", "deportes_directo"), NivelSinergia.Mala },
                { ("fantasia_oscura", "deportes_directo"), NivelSinergia.Mala },
                { ("piratas", "deportes_directo"), NivelSinergia.Mala },
                { ("dinosaurios", "deportes_directo"), NivelSinergia.Mala },

                // =========================================================================
                // 21. CARRERAS / CONDUCCIÓN ("carreras_conduccion")
                // Ideal para Carreras Callejeras y Automovilismo Profesional / Circuitos
                // =========================================================================
                { ("carreras_callejeras", "carreras_conduccion"), NivelSinergia.Excelente },
                { ("automovilismo_profesional_circuitos", "carreras_conduccion"), NivelSinergia.Excelente },
                { ("accion_cyber", "carreras_conduccion"), NivelSinergia.Excelente },
                { ("postapocaliptico", "carreras_conduccion"), NivelSinergia.Excelente },

                { ("fantasia_medieval", "carreras_conduccion"), NivelSinergia.Mala },
                { ("fantasia_oscura", "carreras_conduccion"), NivelSinergia.Mala },
                { ("samurais", "carreras_conduccion"), NivelSinergia.Mala },
                { ("ninjas", "carreras_conduccion"), NivelSinergia.Mala },
                { ("artes_marciales", "carreras_conduccion"), NivelSinergia.Mala },
                { ("romance", "carreras_conduccion"), NivelSinergia.Mala },
                { ("drama", "carreras_conduccion"), NivelSinergia.Mala },
                { ("vida_escolar_academia", "carreras_conduccion"), NivelSinergia.Mala },
                { ("terror_psicologico", "carreras_conduccion"), NivelSinergia.Mala },
                { ("horror_cosmico", "carreras_conduccion"), NivelSinergia.Mala },
                { ("terror_espacial", "carreras_conduccion"), NivelSinergia.Mala },
                { ("futbol", "carreras_conduccion"), NivelSinergia.Mala },
                { ("beisbol", "carreras_conduccion"), NivelSinergia.Mala },
                { ("tenis", "carreras_conduccion"), NivelSinergia.Mala },
                { ("baloncesto", "carreras_conduccion"), NivelSinergia.Mala },
                { ("construccion_ciudades", "carreras_conduccion"), NivelSinergia.Mala },
                { ("piratas", "carreras_conduccion"), NivelSinergia.Mala },
                { ("segunda_guerra_mundial", "carreras_conduccion"), NivelSinergia.Mala },

                // =========================================================================
                // 22. SIMULACIÓN Y GESTIÓN (TYCOON / MANAGER) ("simulacion_gestion_tycoon")
                // Ideal para Construcción de Ciudades, Automovilismo, Deportes, Dinosaurios
                // =========================================================================
                { ("construccion_ciudades", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("automovilismo_profesional_circuitos", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("futbol", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("beisbol", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("baloncesto", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("tenis", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("dinosaurios", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("vida_escolar_academia", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("steampunk", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },
                { ("mafia", "simulacion_gestion_tycoon"), NivelSinergia.Excelente },

                { ("artes_marciales", "simulacion_gestion_tycoon"), NivelSinergia.Mala },
                { ("ninjas", "simulacion_gestion_tycoon"), NivelSinergia.Mala },
                { ("samurais", "simulacion_gestion_tycoon"), NivelSinergia.Mala },
                { ("terror_psicologico", "simulacion_gestion_tycoon"), NivelSinergia.Mala },
                { ("horror_cosmico", "simulacion_gestion_tycoon"), NivelSinergia.Mala },
                { ("superheroes", "simulacion_gestion_tycoon"), NivelSinergia.Mala },

                // =========================================================================
                // 23. SIMULADOR DE VIDA (LIFE SIM) ("simulador_vida")
                // Ideal para Vida Escolar, Romance
                // =========================================================================
                { ("vida_escolar_academia", "simulador_vida"), NivelSinergia.Excelente },
                { ("romance", "simulador_vida"), NivelSinergia.Excelente },
                { ("drama", "simulador_vida"), NivelSinergia.Excelente },
                { ("fantasia_medieval", "simulador_vida"), NivelSinergia.Excelente },
                { ("magia_moderna", "simulador_vida"), NivelSinergia.Excelente },
                { ("piratas", "simulador_vida"), NivelSinergia.Excelente },
                { ("accion_cyber", "simulador_vida"), NivelSinergia.Excelente },

                { ("segunda_guerra_mundial", "simulador_vida"), NivelSinergia.Mala },
                { ("guerra_moderna", "simulador_vida"), NivelSinergia.Mala },
                { ("terror_espacial", "simulador_vida"), NivelSinergia.Mala },
                { ("apocalipsis_zombi", "simulador_vida"), NivelSinergia.Mala },
                { ("horror_cosmico", "simulador_vida"), NivelSinergia.Mala },
                { ("terror_psicologico", "simulador_vida"), NivelSinergia.Mala },
                { ("mechas", "simulador_vida"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "simulador_vida"), NivelSinergia.Mala },

                // =========================================================================
                // 24. LUCHA / COMBATE 1V1 ("lucha_combate_1v1")
                // Ideal para Artes Marciales, Superhéroes, Ninjas
                // =========================================================================
                { ("artes_marciales", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("superheroes", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("ninjas", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("samurais", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("mechas", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("fantasia_oscura", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("accion_cyber", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("magia_moderna", "lucha_combate_1v1"), NivelSinergia.Excelente },
                { ("pandillas", "lucha_combate_1v1"), NivelSinergia.Excelente },

                { ("construccion_ciudades", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("romance", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("drama", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("terror_psicologico", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("horror_cosmico", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("exploracion_espacial", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("segunda_guerra_mundial", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("guerra_moderna", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("espionaje", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("carreras_callejeras", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("futbol", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("beisbol", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("tenis", "lucha_combate_1v1"), NivelSinergia.Mala },
                { ("baloncesto", "lucha_combate_1v1"), NivelSinergia.Mala },

                // =========================================================================
                // 25. PLATAFORMAS 3D ("plataformas_3d")
                // =========================================================================
                { ("fantasia_medieval", "plataformas_3d"), NivelSinergia.Excelente },
                { ("ninjas", "plataformas_3d"), NivelSinergia.Excelente },
                { ("superheroes", "plataformas_3d"), NivelSinergia.Excelente },
                { ("piratas", "plataformas_3d"), NivelSinergia.Excelente },
                { ("dinosaurios", "plataformas_3d"), NivelSinergia.Excelente },
                { ("steampunk", "plataformas_3d"), NivelSinergia.Excelente },
                { ("accion_cyber", "plataformas_3d"), NivelSinergia.Excelente },
                { ("exploracion_espacial", "plataformas_3d"), NivelSinergia.Excelente },
                { ("magia_moderna", "plataformas_3d"), NivelSinergia.Excelente },
                { ("mechas", "plataformas_3d"), NivelSinergia.Excelente },

                { ("segunda_guerra_mundial", "plataformas_3d"), NivelSinergia.Mala },
                { ("guerra_moderna", "plataformas_3d"), NivelSinergia.Mala },
                { ("mafia", "plataformas_3d"), NivelSinergia.Mala },
                { ("pandillas", "plataformas_3d"), NivelSinergia.Mala },
                { ("romance", "plataformas_3d"), NivelSinergia.Mala },
                { ("drama", "plataformas_3d"), NivelSinergia.Mala },
                { ("terror_psicologico", "plataformas_3d"), NivelSinergia.Mala },
                { ("construccion_ciudades", "plataformas_3d"), NivelSinergia.Mala },
                { ("futbol", "plataformas_3d"), NivelSinergia.Mala },
                { ("beisbol", "plataformas_3d"), NivelSinergia.Mala },
                { ("tenis", "plataformas_3d"), NivelSinergia.Mala },
                { ("baloncesto", "plataformas_3d"), NivelSinergia.Mala },
                { ("carreras_callejeras", "plataformas_3d"), NivelSinergia.Mala },
                { ("automovilismo_profesional_circuitos", "plataformas_3d"), NivelSinergia.Mala }
            };

        /// <summary>
        /// Evalúa la compatibilidad entre el ID de una temática y el ID de un género.
        /// Si la pareja (tematicaId, generoId) no está registrada en el diccionario,
        /// retorna automáticamente NivelSinergia.Neutral con multiplicador 1.0f.
        /// </summary>
        public static ResultadoSinergia EvaluarCompatibilidad(string tematicaId, string generoId)
        {
            if (string.IsNullOrWhiteSpace(tematicaId) || string.IsNullOrWhiteSpace(generoId))
            {
                return CrearResultado(NivelSinergia.Neutral);
            }

            string idTematicaNormalizado = tematicaId.Trim().ToLowerInvariant();
            string idGeneroNormalizado = generoId.Trim().ToLowerInvariant();

            if (DiccionarioSinergias.TryGetValue((idTematicaNormalizado, idGeneroNormalizado), out NivelSinergia nivel))
            {
                return CrearResultado(nivel);
            }

            return CrearResultado(NivelSinergia.Neutral);
        }

        /// <summary>
        /// Sobrecarga para evaluar directamente objetos DatosTematica y DatosGenero.
        /// </summary>
        public static ResultadoSinergia EvaluarCompatibilidad(
            TematicasJuegos.DatosTematica tematica,
            GenerosJuegos.DatosGenero genero)
        {
            if (tematica == null || genero == null)
            {
                return CrearResultado(NivelSinergia.Neutral);
            }

            return EvaluarCompatibilidad(tematica.idTematica, genero.idGenero);
        }

        /// <summary>
        /// Método de instancia que delega en EvaluarCompatibilidad para facilitar llamadas desde UnityEvents o referencias de inspector.
        /// </summary>
        public ResultadoSinergia Evaluar(string tematicaId, string generoId)
        {
            return EvaluarCompatibilidad(tematicaId, generoId);
        }

        /// <summary>
        /// Construye el ResultadoSinergia con su multiplicador (1.25f, 1.0f o 0.75f) y mensaje de feedback correspondiente.
        /// </summary>
        public static ResultadoSinergia CrearResultado(NivelSinergia nivel)
        {
            switch (nivel)
            {
                case NivelSinergia.Excelente:
                    return new ResultadoSinergia(
                        NivelSinergia.Excelente,
                        MultiplicadorExcelente,
                        FeedbackExcelente);

                case NivelSinergia.Mala:
                    return new ResultadoSinergia(
                        NivelSinergia.Mala,
                        MultiplicadorMala,
                        FeedbackMala);

                case NivelSinergia.Neutral:
                default:
                    return new ResultadoSinergia(
                        NivelSinergia.Neutral,
                        MultiplicadorNeutral,
                        FeedbackNeutral);
            }
        }
    }
}
