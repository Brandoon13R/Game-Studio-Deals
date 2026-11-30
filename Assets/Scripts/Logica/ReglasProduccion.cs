using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    // =========================================================================
    // ENUMS DE HISTORIA
    // =========================================================================

    public enum EpocaHistoria
    {
        Atemporal = 0,
        Prehistoria = 1,
        Antigua = 2,
        Medieval = 3,
        Moderna = 4,
        Contemporanea = 5,
        Futurista = 6
    }

    public enum NivelPersonajes
    {
        SinPersonajes = 0,
        Basicos = 1,
        Desarrollados = 2,
        Complejos = 3,
        ElencoAAA = 4
    }

    public enum DuracionCampana
    {
        SinCampana = 0,
        Corta_2a5h = 1,
        Media_6a15h = 2,
        Larga_16a40h = 3,
        Epica_MasDe40h = 4
    }

    public enum NivelCinematicas
    {
        Ninguna = 0,
        DialogosTexto = 1,
        Ilustradas2D = 2,
        EnTiempoReal = 3,
        PreRenderizadasAAA = 4
    }

    // =========================================================================
    // ENUMS DE CALIDAD GRÁFICA
    // =========================================================================

    public enum NivelCalidadGrafica
    {
        Desactivado = 0,
        Basico = 1,
        Medio = 2,
        Alto = 3,
        Ultra = 4
    }

    // =========================================================================
    // ESTRUCTURAS DE DATOS SERIALIZABLES
    // =========================================================================

    [Serializable]
    public class DatosHistoriaProyecto
    {
        [TextArea(2, 4)]
        public string sinopsis = "";
        public EpocaHistoria epoca = EpocaHistoria.Contemporanea;
        public NivelPersonajes personajes = NivelPersonajes.Basicos;
        public DuracionCampana duracion = DuracionCampana.Corta_2a5h;
        public NivelCinematicas cinematicas = NivelCinematicas.DialogosTexto;
    }

    [Serializable]
    public class DatosCalidadGraficaProyecto
    {
        public NivelCalidadGrafica texturas = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica sombras = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica fisica = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica destruccion = NivelCalidadGrafica.Desactivado;
        public NivelCalidadGrafica agua = NivelCalidadGrafica.Desactivado;
        public NivelCalidadGrafica reflejos = NivelCalidadGrafica.Desactivado;
        public NivelCalidadGrafica clima = NivelCalidadGrafica.Desactivado;
    }

    /// <summary>
    /// Resultado de las reglas automáticas que indica qué opciones están permitidas o bloqueadas
    /// en la interfaz según Género, Dimensión y Temática.
    /// </summary>
    [Serializable]
    public class PerfilReglasProduccion
    {
        public bool es2D;
        public bool historiaEsOpcional;
        public string avisoHistoria = "";
        public string avisoGraficos = "";

        // Límites máximos permitidos en Historia
        public NivelPersonajes maxPersonajes = NivelPersonajes.ElencoAAA;
        public DuracionCampana maxDuracion = DuracionCampana.Epica_MasDe40h;
        public NivelCinematicas maxCinematicas = NivelCinematicas.PreRenderizadasAAA;

        // Límites máximos permitidos en Calidad Gráfica
        public NivelCalidadGrafica maxTexturas = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxSombras = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxFisica = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxDestruccion = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxAgua = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxReflejos = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxClima = NivelCalidadGrafica.Ultra;
    }

    /// <summary>
    /// Evalúa las restricciones de producción (bloqueos automáticos) y calcula costos en USD
    /// y semanas de desarrollo adicionales para Historia y Calidad Gráfica.
    /// </summary>
    public static class ReglasProduccion
    {
        /// <summary>
        /// Genera el perfil de bloqueos según la combinación elegida por el jugador.
        /// </summary>
        public static PerfilReglasProduccion EvaluarPerfil(string idGenero, TipoDimension dimension, string idTematica)
        {
            string gen = (idGenero ?? string.Empty).ToLowerInvariant();
            bool es2D = dimension == TipoDimension.Dimension2D;

            PerfilReglasProduccion perfil = new PerfilReglasProduccion
            {
                es2D = es2D
            };

            // 1. Reglas por Dimensión (2D limita tecnología puramente 3D)
            if (es2D)
            {
                perfil.maxSombras = NivelCalidadGrafica.Medio;
                perfil.maxFisica = NivelCalidadGrafica.Alto;
                perfil.maxDestruccion = NivelCalidadGrafica.Medio;
                perfil.maxAgua = NivelCalidadGrafica.Basico;
                perfil.maxReflejos = NivelCalidadGrafica.Desactivado;
                perfil.maxClima = NivelCalidadGrafica.Medio;
                perfil.maxCinematicas = NivelCinematicas.Ilustradas2D;
                perfil.avisoGraficos = "Modo 2D activo: los reflejos 3D y cinemáticas en tiempo real están bloqueados.";
            }

            // 2. Reglas por Género (Arcade, Deportes, Puzzle, Carreras no requieren narrativa épica)
            bool esGeneroSinNarrativaPesada =
                gen.Contains("arcade") ||
                gen.Contains("puzzle") ||
                gen.Contains("deport") ||
                gen.Contains("sport") ||
                gen.Contains("carrera") ||
                gen.Contains("racing") ||
                gen.Contains("simula");

            if (esGeneroSinNarrativaPesada)
            {
                perfil.historiaEsOpcional = true;
                perfil.maxPersonajes = NivelPersonajes.Desarrollados;
                perfil.maxDuracion = DuracionCampana.Media_6a15h;
                perfil.avisoHistoria = "Este género prioriza la jugabilidad; la campaña narrativa es opcional y tiene límite medio.";
            }

            return perfil;
        }

        /// <summary>
        /// Ajusta automáticamente los datos elegidos para que nunca excedan los límites del perfil actual.
        /// </summary>
        public static void AplicarRestricciones(
            PerfilReglasProduccion perfil,
            DatosHistoriaProyecto historia,
            DatosCalidadGraficaProyecto graficos)
        {
            if (perfil == null) return;

            if (historia != null)
            {
                if (historia.personajes > perfil.maxPersonajes) historia.personajes = perfil.maxPersonajes;
                if (historia.duracion > perfil.maxDuracion) historia.duracion = perfil.maxDuracion;
                if (historia.cinematicas > perfil.maxCinematicas) historia.cinematicas = perfil.maxCinematicas;
            }

            if (graficos != null)
            {
                if (graficos.texturas > perfil.maxTexturas) graficos.texturas = perfil.maxTexturas;
                if (graficos.sombras > perfil.maxSombras) graficos.sombras = perfil.maxSombras;
                if (graficos.fisica > perfil.maxFisica) graficos.fisica = perfil.maxFisica;
                if (graficos.destruccion > perfil.maxDestruccion) graficos.destruccion = perfil.maxDestruccion;
                if (graficos.agua > perfil.maxAgua) graficos.agua = perfil.maxAgua;
                if (graficos.reflejos > perfil.maxReflejos) graficos.reflejos = perfil.maxReflejos;
                if (graficos.clima > perfil.maxClima) graficos.clima = perfil.maxClima;
            }
        }

        // =====================================================================
        // COSTOS EN USD (Alineados a Indie < $5M | AA $5M-$49.9M | AAA >= $50M)
        // =====================================================================

        public static float CalcularCostoHistoriaUSD(DatosHistoriaProyecto historia)
        {
            if (historia == null) return 0f;

            float total = 0f;

            total += historia.personajes switch
            {
                NivelPersonajes.Basicos => 120_000f,
                NivelPersonajes.Desarrollados => 650_000f,
                NivelPersonajes.Complejos => 2_400_000f,
                NivelPersonajes.ElencoAAA => 8_500_000f,
                _ => 0f
            };

            total += historia.duracion switch
            {
                DuracionCampana.Corta_2a5h => 180_000f,
                DuracionCampana.Media_6a15h => 950_000f,
                DuracionCampana.Larga_16a40h => 3_800_000f,
                DuracionCampana.Epica_MasDe40h => 11_000_000f,
                _ => 0f
            };

            total += historia.cinematicas switch
            {
                NivelCinematicas.DialogosTexto => 50_000f,
                NivelCinematicas.Ilustradas2D => 350_000f,
                NivelCinematicas.EnTiempoReal => 2_800_000f,
                NivelCinematicas.PreRenderizadasAAA => 9_500_000f,
                _ => 0f
            };

            return total;
        }

        public static int CalcularSemanasHistoria(DatosHistoriaProyecto historia)
        {
            if (historia == null) return 0;

            int semanas = 0;
            semanas += (int)historia.personajes * 2;
            semanas += (int)historia.duracion * 4;
            semanas += (int)historia.cinematicas * 3;
            return semanas;
        }

        public static float CalcularCostoGraficosUSD(DatosCalidadGraficaProyecto graficos)
        {
            if (graficos == null) return 0f;

            float total = 0f;
            total += CostoNivelGrafico(graficos.texturas, 1.2f);
            total += CostoNivelGrafico(graficos.sombras, 0.9f);
            total += CostoNivelGrafico(graficos.fisica, 1.3f);
            total += CostoNivelGrafico(graficos.destruccion, 1.5f);
            total += CostoNivelGrafico(graficos.agua, 1.0f);
            total += CostoNivelGrafico(graficos.reflejos, 1.4f);
            total += CostoNivelGrafico(graficos.clima, 0.8f);
            return Mathf.Round(total);
        }

        public static int CalcularSemanasGraficos(DatosCalidadGraficaProyecto graficos)
        {
            if (graficos == null) return 0;

            int sumaNiveles =
                (int)graficos.texturas +
                (int)graficos.sombras +
                (int)graficos.fisica +
                (int)graficos.destruccion +
                (int)graficos.agua +
                (int)graficos.reflejos +
                (int)graficos.clima;

            return Mathf.RoundToInt(sumaNiveles * 1.5f);
        }

        private static float CostoNivelGrafico(NivelCalidadGrafica nivel, float multiplicador)
        {
            float baseUSD = nivel switch
            {
                NivelCalidadGrafica.Basico => 100_000f,
                NivelCalidadGrafica.Medio => 550_000f,
                NivelCalidadGrafica.Alto => 2_200_000f,
                NivelCalidadGrafica.Ultra => 6_000_000f,
                _ => 0f
            };

            return baseUSD * multiplicador;
        }
    }
}