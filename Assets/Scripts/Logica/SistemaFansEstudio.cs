using System;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum CategoriaRecepcionJuego
    {
        Desastre = 0,
        Malo = 1,
        Mediocre = 2,
        BuenJuego = 3,
        ObraMaestra = 4
    }

    [Serializable]
    public struct ResultadoConversionFans
    {
        public CategoriaRecepcionJuego categoria;
        public float notaFinal;
        public long copiasVendidasEvaluadas;
        public long fansAnteriores;
        public float porcentajeAplicado;
        public long deltaFans;
        public long fansResultantes;
        public bool castigoExtraSecuelaAplicado;
        public string resumen;
    }

    /// <summary>
    /// Sistema dedicado y desacoplado para la evolución permanente de los Fans del Estudio (fansTotalesEstudio).
    /// Invocable al finalizar el periodo de ventas de un juego: convierte copias vendidas en nuevos fans
    /// o resta fans actuales según la Nota Final (0–100) y el tipo de proyecto (castigo extra si una secuela es un desastre).
    /// </summary>
    public static class SistemaFansEstudio
    {
        // Ganancia sobre copias vendidas
        public const float TasaObraMaestraMin = 0.08f; // Nota 90
        public const float TasaObraMaestraMax = 0.15f; // Nota 100
        public const float TasaBuenJuegoMin   = 0.04f; // Nota 71
        public const float TasaBuenJuegoMax   = 0.07f; // Nota 89
        public const float TasaMediocreMin    = 0.01f; // Nota 60
        public const float TasaMediocreMax    = 0.02f; // Nota 70

        // Pérdida sobre fans actuales del estudio
        public const float PerdidaMaloMin      = 0.05f; // Nota 59
        public const float PerdidaMaloMax      = 0.10f; // Nota 40
        public const float PerdidaDesastreMin  = 0.15f; // Nota 39
        public const float PerdidaDesastreMax  = 0.25f; // Nota 0
        public const float MultiplicadorCastigoSecuelaDesastre = 1.35f;

        /// <summary>
        /// Clasifica la recepción crítica de un título según su Nota Final (0–100).
        /// </summary>
        public static CategoriaRecepcionJuego ClasificarNota(float notaFinal0a100)
        {
            float nota = Mathf.Clamp(notaFinal0a100, 0f, 100f);
            if (nota >= 90f) return CategoriaRecepcionJuego.ObraMaestra;
            if (nota >= 71f) return CategoriaRecepcionJuego.BuenJuego;
            if (nota >= 60f) return CategoriaRecepcionJuego.Mediocre;
            if (nota >= 40f) return CategoriaRecepcionJuego.Malo;
            return CategoriaRecepcionJuego.Desastre;
        }

        /// <summary>
        /// Evalúa al finalizar el periodo de ventas cuántos fans permanentes gana o pierde el estudio:
        /// - 90–100 (Obra Maestra): +8% a +15% de copias vendidas.
        /// - 71–89 (Buen Juego):    +4% a +7% de copias vendidas.
        /// - 60–70 (Mediocre):      +1% a +2% de copias vendidas.
        /// - 40–59 (Malo):          0% nuevos; pierde 5% a 10% de fans actuales.
        /// - < 40 (Desastre):       0% nuevos; pierde 15% a 25% de fans actuales (castigo mayor si es secuela).
        /// </summary>
        public static ResultadoConversionFans EvaluarConversionFinVentas(
            long fansActualesEstudio,
            long copiasVendidas,
            float notaFinal0a100,
            TipoProyectoHype tipoProyecto = TipoProyectoHype.NuevaIP)
        {
            long fansPrevios = Math.Max(0L, fansActualesEstudio);
            long copiasSeguras = Math.Max(0L, copiasVendidas);
            float nota = Mathf.Clamp(notaFinal0a100, 0f, 100f);
            CategoriaRecepcionJuego categoria = ClasificarNota(nota);

            float porcentaje = 0f;
            long delta = 0L;
            bool castigoSecuela = false;

            switch (categoria)
            {
                case CategoriaRecepcionJuego.ObraMaestra:
                {
                    float t = Mathf.Clamp01((nota - 90f) / 10f);
                    porcentaje = Mathf.Lerp(TasaObraMaestraMin, TasaObraMaestraMax, t);
                    delta = (long)Math.Round(copiasSeguras * (double)porcentaje);
                    break;
                }

                case CategoriaRecepcionJuego.BuenJuego:
                {
                    float t = Mathf.Clamp01((nota - 71f) / 18f);
                    porcentaje = Mathf.Lerp(TasaBuenJuegoMin, TasaBuenJuegoMax, t);
                    delta = (long)Math.Round(copiasSeguras * (double)porcentaje);
                    break;
                }

                case CategoriaRecepcionJuego.Mediocre:
                {
                    float t = Mathf.Clamp01((nota - 60f) / 10f);
                    porcentaje = Mathf.Lerp(TasaMediocreMin, TasaMediocreMax, t);
                    delta = (long)Math.Round(copiasSeguras * (double)porcentaje);
                    break;
                }

                case CategoriaRecepcionJuego.Malo:
                {
                    // Cuanto más cerca de 40, mayor pérdida (59 -> 5%, 40 -> 10%)
                    float t = Mathf.Clamp01((59f - nota) / 19f);
                    float tasaPerdida = Mathf.Lerp(PerdidaMaloMin, PerdidaMaloMax, t);
                    porcentaje = -tasaPerdida;
                    delta = -(long)Math.Round(fansPrevios * (double)tasaPerdida);
                    break;
                }

                case CategoriaRecepcionJuego.Desastre:
                default:
                {
                    // Cuanto más cerca de 0, mayor pérdida (39 -> 15%, 0 -> 25%)
                    float t = Mathf.Clamp01((39f - nota) / 39f);
                    float tasaPerdida = Mathf.Lerp(PerdidaDesastreMin, PerdidaDesastreMax, t);

                    if (tipoProyecto == TipoProyectoHype.Secuela)
                    {
                        tasaPerdida = Mathf.Clamp(tasaPerdida * MultiplicadorCastigoSecuelaDesastre, PerdidaDesastreMin + 0.05f, 0.45f);
                        castigoSecuela = true;
                    }

                    porcentaje = -tasaPerdida;
                    delta = -(long)Math.Round(fansPrevios * (double)tasaPerdida);
                    break;
                }
            }

            long fansFinales = Math.Max(0L, fansPrevios + delta);
            long deltaReal = fansFinales - fansPrevios;

            string etiquetaCat = FormatearCategoria(categoria);
            string resumen = deltaReal >= 0L
                ? $"{etiquetaCat} (Nota {nota:0.#}): +{deltaReal:N0} fans ({porcentaje * 100f:0.#}% de {copiasSeguras:N0} copias)."
                : $"{etiquetaCat} (Nota {nota:0.#}): {deltaReal:N0} fans ({porcentaje * 100f:0.#}% de fans actuales{(castigoSecuela ? ", castigo agravado por secuela" : "")}).";

            return new ResultadoConversionFans
            {
                categoria = categoria,
                notaFinal = nota,
                copiasVendidasEvaluadas = copiasSeguras,
                fansAnteriores = fansPrevios,
                porcentajeAplicado = porcentaje,
                deltaFans = deltaReal,
                fansResultantes = fansFinales,
                castigoExtraSecuelaAplicado = castigoSecuela,
                resumen = resumen
            };
        }

        /// <summary>
        /// Evalúa la conversión de fans al finalizar el periodo de ventas y la aplica directamente
        /// al StudioHUDController (y actualiza GuardarPartida en memoria).
        /// </summary>
        public static ResultadoConversionFans AplicarAlFinalizarVentas(
            StudioHUDController studioHud,
            long copiasVendidas,
            float notaFinal0a100,
            TipoProyectoHype tipoProyecto = TipoProyectoHype.NuevaIP)
        {
            long actuales = studioHud != null ? studioHud.FansTotalesEstudio : 0L;
            ResultadoConversionFans res = EvaluarConversionFinVentas(actuales, copiasVendidas, notaFinal0a100, tipoProyecto);

            if (studioHud != null)
            {
                studioHud.EstablecerFansEstudio(res.fansResultantes);
            }

            Debug.Log($"[SistemaFansEstudio] {res.resumen} Total estudio: {res.fansResultantes:N0}.");
            return res;
        }

        public static string FormatearCategoria(CategoriaRecepcionJuego cat) => cat switch
        {
            CategoriaRecepcionJuego.ObraMaestra => "Obra Maestra",
            CategoriaRecepcionJuego.BuenJuego   => "Buen Juego",
            CategoriaRecepcionJuego.Mediocre    => "Mediocre",
            CategoriaRecepcionJuego.Malo        => "Malo",
            _                                   => "Desastre"
        };
    }
}
