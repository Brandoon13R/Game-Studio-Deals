using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum RangoNotaResena
    {
        MaloDesastre = 0,
        Mediocre = 1,
        BuenJuego = 2,
        ObraMaestra = 3
    }

    /// <summary>Datos del proyecto usados para rellenar {Juego}, {Genero}, {Tematica} y {Consola}.</summary>
    [Serializable]
    public struct ContextoProyectoComentario
    {
        public string nombreJuego;
        public string genero;
        public string tematica;
        public string nombreConsolaPrincipal;
    }

    /// <summary>Banderas situacionales detectadas por el evaluador (SistemaResenasJuego).</summary>
    [Serializable]
    public struct BanderasSituacionalesResena
    {
        public bool tieneFatiga;
        public bool tieneSobrecargaZonaRoja;
        public bool muchosBugs;
        public bool sinergiaAlta;
        public bool hypeAltoNotaBaja;
        public bool esUltimoTituloConsola;
    }

    /// <summary>
    /// Generador modular de comentarios de reseña:
    /// 1) clasifica la nota en 4 rangos, 2) elige una plantilla base aleatoria de [Empresa][Rango],
    /// 3) sustituye {Juego}, {Genero}, {Tematica}, {Consola}, 4) anexa como máximo 1 remate situacional
    /// con prioridad: Fatiga > Bugs > Sobrecarga Roja > Hype alto + nota baja > Último título > Sinergia alta.
    /// </summary>
    public static class GeneradorComentariosResena
    {
        private static readonly string[][][] Plantillas =
        {
            // PixelCritics
            new[]
            {
                new[] { // Malo/Desastre
                    "Una oportunidad desperdiciada. {Juego} no logra cuajar ni como {Genero} ni en su propuesta.",
                    "Difícil de recomendar: {Juego} falla en sus bases más elementales." },
                new[] { // Mediocre
                    "{Juego} tiene buenas ideas de {Tematica}, pero se queda a medio camino en su ejecución.",
                    "Un {Genero} correcto para pasar el rato, aunque difícilmente será recordado." },
                new[] { // Buen Juego
                    "Una propuesta sólida de {Tematica} que cumple con creces lo que promete.",
                    "{Juego} brilla como {Genero}, con solo pequeños tropiezos que no opacan la experiencia." },
                new[] { // Obra Maestra
                    "{Juego} redefine lo que significa un {Genero} de {Tematica}. Un imprescindible absoluto.",
                    "Equilibrio perfecto en cada apartado. {Juego} marca un antes y un después en el género." }
            },
            // ArcadePulse
            new[]
            {
                new[] {
                    "Controles torpes y progresión aburrida. Jugar a {Juego} se siente más como un trámite.",
                    "Un diseño de mecánicas confuso que arruina cualquier intento de diversión." },
                new[] {
                    "Las mecánicas cumplen, pero el mundo de {Juego} se siente repetitivo tras unas horas.",
                    "Le falta chispa jugable para destacar entre otros {Genero} actuales." },
                new[] {
                    "Divertido, ágil y con mecánicas bien pulidas que encajan genial con su toque de {Tematica}.",
                    "Su bucle jugable engancha desde la primera hora, aunque el ritmo decae un poco al final." },
                new[] {
                    "A los mandos es pura magia: las mecánicas de {Juego} son adictivas de principio a fin.",
                    "Un diseño de mundo y progresión magistral para un {Genero}. No querrás soltar el control." }
            },
            // LoreMaster
            new[]
            {
                new[] {
                    "Una historia sin alma y una dirección artística olvidable. No logra transmitir nada.",
                    "El apartado narrativo y sonoro de {Juego} está muy por debajo del estándar actual." },
                new[] {
                    "Su ambientación de {Tematica} cumple, pero la historia no termina de despegar.",
                    "Bonito a ratos, aunque el guion y el audio se sienten algo genéricos." },
                new[] {
                    "Gran ambientación de {Tematica} respaldada por un apartado artístico y sonoro muy cuidado.",
                    "Una historia atrapante que te mantiene interesado hasta los créditos." },
                new[] {
                    "La narrativa y la banda sonora de {Juego} te atrapan el alma. Cine interactivo de {Tematica}.",
                    "Cada personaje y cada nota musical elevan este {Genero} a nivel de obra de arte." }
            },
            // TechForge
            new[]
            {
                new[] {
                    "Un desastre técnico. {Juego} salió al mercado sin terminar y plagado de fallos.",
                    "Inaceptable en su estado actual: necesita parches urgentes para ser jugable." },
                new[] {
                    "Cumple técnicamente, pero se nota que le faltaron un par de semanas extra de pulido.",
                    "Apartado técnico discreto y algunos tirones que rompen la inmersión." },
                new[] {
                    "Rendimiento sólido y buen acabado técnico, con detalles menores que no arruinan la partida.",
                    "Bien optimizado y visualmente a la altura de lo que exige el mercado hoy." },
                new[] {
                    "Un portento técnico para su época: fluido, impecable y prácticamente libre de errores.",
                    "Ingeniería de primer nivel. {Juego} exprime al máximo el hardware actual sin despeinarse." }
            },
            // PlayerVoice
            new[]
            {
                new[] {
                    "La comunidad está furiosa. {Juego} se siente como una decepción total para quienes confiaron.",
                    "Imposible justificar su precio en este estado. Los jugadores ya piden reembolsos." },
                new[] {
                    "Opiniones divididas en la comunidad: quizás conviene esperarlo en oferta.",
                    "No es malo, pero muchos jugadores esperaban algo más ambicioso por este precio." },
                new[] {
                    "Muy buena relación calidad-precio. La comunidad lo está recibiendo con los brazos abiertos.",
                    "Cumple con las expectativas y deja a los fans con ganas de ver qué sigue." },
                new[] {
                    "¡Valió cada centavo! {Juego} superó todo el hype de la comunidad y ya es favorito del año.",
                    "Los jugadores están encantados: justo el {Genero} de {Tematica} que todos esperábamos." }
            }
        };

        public const string RemateFatiga = "Eso sí, empieza a sentirse como más de lo mismo; la fórmula pide un descanso.";
        public const string RemateBugs = "Lamentablemente, la cantidad de bugs empaña el resultado final.";
        public const string RemateSobrecarga = "Intenta abarcar demasiadas mecánicas a la vez y termina perdiendo el foco.";
        public const string RemateHypeNotaBaja = "La enorme campaña de hype jugó en su contra al no cumplir lo prometido.";
        public const string RemateUltimoTitulo = "Una despedida nostálgica como uno de los últimos títulos para {Consola}.";
        public const string RemateSinergia = "La química entre su {Genero} y su {Tematica} es simplemente perfecta.";

        public static RangoNotaResena ClasificarNota(int nota)
        {
            if (nota >= 90) return RangoNotaResena.ObraMaestra;
            if (nota >= 71) return RangoNotaResena.BuenJuego;
            if (nota >= 60) return RangoNotaResena.Mediocre;
            return RangoNotaResena.MaloDesastre;
        }

        /// <summary>Devuelve la frase de remate de mayor prioridad activa, o "" si no hay ninguna.</summary>
        public static string SeleccionarRemate(BanderasSituacionalesResena f)
        {
            if (f.tieneFatiga) return RemateFatiga;
            if (f.muchosBugs) return RemateBugs;
            if (f.tieneSobrecargaZonaRoja) return RemateSobrecarga;
            if (f.hypeAltoNotaBaja) return RemateHypeNotaBaja;
            if (f.esUltimoTituloConsola) return RemateUltimoTitulo;
            if (f.sinergiaAlta) return RemateSinergia;
            return "";
        }

        /// <summary>
        /// Selecciona aleatoriamente 1 o 2 índices de empresas (de 0 a totalEmpresas - 1) que anexarán
        /// el remate situacional, evitando que las 5 reseñas repitan exactamente la misma frase final.
        /// </summary>
        public static HashSet<int> SeleccionarEmpresasConRemate(int totalEmpresas = 5, System.Random rng = null)
        {
            HashSet<int> elegidas = new HashSet<int>();
            if (totalEmpresas <= 0) return elegidas;

            int maxCantidad = Mathf.Min(2, totalEmpresas);
            int cantidad = rng != null ? rng.Next(1, maxCantidad + 1) : UnityEngine.Random.Range(1, maxCantidad + 1);

            List<int> bolsa = new List<int>(totalEmpresas);
            for (int i = 0; i < totalEmpresas; i++) bolsa.Add(i);

            for (int k = 0; k < cantidad && bolsa.Count > 0; k++)
            {
                int pick = rng != null ? rng.Next(0, bolsa.Count) : UnityEngine.Random.Range(0, bolsa.Count);
                elegidas.Add(bolsa[pick]);
                bolsa.RemoveAt(pick);
            }

            return elegidas;
        }

        public static string Generar(
            EmpresaResena empresa,
            int calificacion,
            ContextoProyectoComentario contexto,
            BanderasSituacionalesResena banderas,
            System.Random rng = null,
            bool permitirRemateSituacional = true)
        {
            int idxEmpresa = Mathf.Clamp((int)empresa, 0, Plantillas.Length - 1);
            int idxRango = (int)ClasificarNota(Mathf.Clamp(calificacion, 0, 100));
            string[] pool = Plantillas[idxEmpresa][idxRango];

            int idx = rng != null ? rng.Next(0, pool.Length) : UnityEngine.Random.Range(0, pool.Length);
            string texto = pool[idx];

            if (permitirRemateSituacional)
            {
                string remate = SeleccionarRemate(banderas);
                if (!string.IsNullOrEmpty(remate))
                {
                    texto = texto + " " + remate;
                }
            }

            return Sustituir(texto, contexto);
        }

        private static string Sustituir(string texto, ContextoProyectoComentario c)
        {
            string juego = string.IsNullOrWhiteSpace(c.nombreJuego) ? "El juego" : c.nombreJuego.Trim();
            string genero = string.IsNullOrWhiteSpace(c.genero) ? "juego" : c.genero.Trim();
            string tematica = string.IsNullOrWhiteSpace(c.tematica) ? "su temática" : c.tematica.Trim();
            string consola = string.IsNullOrWhiteSpace(c.nombreConsolaPrincipal) ? "su consola" : c.nombreConsolaPrincipal.Trim();

            return texto
                .Replace("{Juego}", juego)
                .Replace("{Genero}", genero)
                .Replace("{Tematica}", tematica)
                .Replace("{Consola}", consola);
        }
    }
}
