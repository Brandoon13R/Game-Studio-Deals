using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Nivel comercial en el que cae el precio elegido dentro de los estándares de la época actual.
    /// </summary>
    public enum NivelPrecioMercado
    {
        Bajo = 0,
        Estandar = 1,
        Excesivo = 2
    }

    /// <summary>
    /// Encapsula las reglas históricas de precios de una época concreta (ej. 2000–2010, 2011–2019, 2020–2024, 2025+).
    /// </summary>
    [Serializable]
    public class EpocaPreciosMercado
    {
        public string nombreEpoca;
        public int anoInicio;
        public int anoFin; // int.MaxValue si es la época vigente más reciente

        public int precioMinimoUSD;
        public int precioMaximoUSD;

        public int bajoMinUSD;
        public int bajoMaxUSD;
        public int estandarMinUSD;
        public int estandarMaxUSD;
        public int excesivoMinUSD;
        public int excesivoMaxUSD;

        public EpocaPreciosMercado(
            string nombreEpoca,
            int anoInicio,
            int anoFin,
            int bajoMinUSD,
            int bajoMaxUSD,
            int estandarMinUSD,
            int estandarMaxUSD,
            int excesivoMinUSD,
            int excesivoMaxUSD)
        {
            this.nombreEpoca = nombreEpoca;
            this.anoInicio = anoInicio;
            this.anoFin = anoFin;
            this.bajoMinUSD = bajoMinUSD;
            this.bajoMaxUSD = bajoMaxUSD;
            this.estandarMinUSD = estandarMinUSD;
            this.estandarMaxUSD = estandarMaxUSD;
            this.excesivoMinUSD = excesivoMinUSD;
            this.excesivoMaxUSD = excesivoMaxUSD;
            this.precioMinimoUSD = bajoMinUSD;
            this.precioMaximoUSD = excesivoMaxUSD;
        }

        public bool ContieneAno(int ano) => ano >= anoInicio && ano <= anoFin;

        public int LimitarPrecio(int precioUSD) => Mathf.Clamp(precioUSD, precioMinimoUSD, precioMaximoUSD);

        /// <summary>
        /// Clasifica un precio en Bajo, Estándar o Excesivo según los umbrales de esta época.
        /// </summary>
        public NivelPrecioMercado ClasificarNivel(int precioUSD)
        {
            int p = LimitarPrecio(precioUSD);
            if (p <= bajoMaxUSD) return NivelPrecioMercado.Bajo;
            if (p < excesivoMinUSD) return NivelPrecioMercado.Estandar;
            return NivelPrecioMercado.Excesivo;
        }

        /// <summary>
        /// Devuelve el precio recomendado por defecto para una escala dentro de esta época.
        /// </summary>
        public int ObtenerPrecioRecomendadoParaEscala(EscalaProduccion escala) => escala switch
        {
            EscalaProduccion.Indie   => bajoMaxUSD,
            EscalaProduccion.DobleA  => estandarMaxUSD,
            EscalaProduccion.TripleA => excesivoMaxUSD,
            _                        => estandarMinUSD
        };

        public string FormatearEtiquetaPeriodo()
        {
            return anoFin >= 2100 ? $"{anoInicio}+" : $"{anoInicio}–{anoFin}";
        }

        public string FormatearResumenBandas()
        {
            return $"Bajos (Indie): ${bajoMinUSD}–${bajoMaxUSD}  •  Estándar (AA): ${estandarMinUSD}–${estandarMaxUSD}  •  Altos (AAA): ${excesivoMinUSD}–${excesivoMaxUSD} USD";
        }
    }

    /// <summary>
    /// Resultado de evaluar un precio de lanzamiento frente a la época actual y la escala del proyecto.
    /// </summary>
    [Serializable]
    public struct ResultadoEvaluacionPrecio
    {
        public string nombreEpoca;
        public string periodoTexto;
        public int precioUSD;
        public int precioMinimoEpocaUSD;
        public int precioMaximoEpocaUSD;
        public NivelPrecioMercado nivelPrecio;
        public EscalaProduccion escala;
        public bool esFreeToPlay;
        public bool esIdeal;
        public bool esPenalizado;
        public float multiplicadorVentas;
        public float ajusteNotaComunidad;
        public string etiquetaNivel;
        public string etiquetaImpacto;
        public string descripcionCorta;
    }

    /// <summary>
    /// Motor POO de precios aceptados por época histórica:
    /// - 2000–2010: Base $20–$40 USD (Bajos $20–$25 Indie | Estándar $30–$35 AA | Excesivos $36–$40 AAA).
    /// - 2011–2019: Base $20–$60 USD (Bajos $20–$30 Indie | Estándar $35–$45 AA | Excesivos $50–$60 AAA).
    /// - 2020–2024: Base $25–$70 USD (Bajos $25–$35 Indie | Estándar $40–$55 AA | Excesivos $60–$70 AAA).
    /// - 2025+:     Base $25–$80 USD (Bajos $25–$40 Indie | Estándar $45–$60 AA | Excesivos $65–$80 AAA).
    /// </summary>
    public static class PreciosPorEpoca
    {
        private static readonly List<EpocaPreciosMercado> _catalogoEpocas = new List<EpocaPreciosMercado>
        {
            new EpocaPreciosMercado(
                nombreEpoca: "Era Clásica 3D",
                anoInicio: 2000, anoFin: 2010,
                bajoMinUSD: 20, bajoMaxUSD: 25,
                estandarMinUSD: 30, estandarMaxUSD: 35,
                excesivoMinUSD: 36, excesivoMaxUSD: 40),

            new EpocaPreciosMercado(
                nombreEpoca: "Era HD y Expansión Digital",
                anoInicio: 2011, anoFin: 2019,
                bajoMinUSD: 20, bajoMaxUSD: 30,
                estandarMinUSD: 35, estandarMaxUSD: 45,
                excesivoMinUSD: 50, excesivoMaxUSD: 60),

            new EpocaPreciosMercado(
                nombreEpoca: "Era Nueva Generación 4K",
                anoInicio: 2020, anoFin: 2024,
                bajoMinUSD: 25, bajoMaxUSD: 35,
                estandarMinUSD: 40, estandarMaxUSD: 55,
                excesivoMinUSD: 60, excesivoMaxUSD: 70),

            new EpocaPreciosMercado(
                nombreEpoca: "Era Moderna",
                anoInicio: 2025, anoFin: int.MaxValue,
                bajoMinUSD: 25, bajoMaxUSD: 40,
                estandarMinUSD: 45, estandarMaxUSD: 60,
                excesivoMinUSD: 65, excesivoMaxUSD: 80)
        };

        public static IReadOnlyList<EpocaPreciosMercado> CatalogoEpocas => _catalogoEpocas;

        public static EpocaPreciosMercado ObtenerEpocaPorAno(int anoActual)
        {
            for (int i = 0; i < _catalogoEpocas.Count; i++)
            {
                if (_catalogoEpocas[i].ContieneAno(anoActual))
                {
                    return _catalogoEpocas[i];
                }
            }

            return anoActual < _catalogoEpocas[0].anoInicio
                ? _catalogoEpocas[0]
                : _catalogoEpocas[_catalogoEpocas.Count - 1];
        }

        public static int ObtenerPrecioMinimoPorAno(int anoActual) =>
            ObtenerEpocaPorAno(anoActual).precioMinimoUSD;

        public static int ObtenerPrecioMaximoPorAno(int anoActual) =>
            ObtenerEpocaPorAno(anoActual).precioMaximoUSD;

        public static int LimitarPrecioPorAno(int precioUSD, int anoActual) =>
            ObtenerEpocaPorAno(anoActual).LimitarPrecio(precioUSD);

        public static int ObtenerPrecioRecomendado(int anoActual, EscalaProduccion escala) =>
            ObtenerEpocaPorAno(anoActual).ObtenerPrecioRecomendadoParaEscala(escala);

        public static string FormatearNombreNivel(NivelPrecioMercado nivel) => nivel switch
        {
            NivelPrecioMercado.Bajo     => "Precio Bajo",
            NivelPrecioMercado.Estandar => "Precio Estándar",
            NivelPrecioMercado.Excesivo => "Precio Excesivo (AAA)",
            _                           => "Precio Estándar"
        };

        /// <summary>
        /// Evalúa cómo reacciona el mercado (ventas finales y percepción de PlayerVoice)
        /// al precio seleccionado según el año actual y la escala del juego (Indie, AA, AAA).
        /// </summary>
        public static ResultadoEvaluacionPrecio EvaluarPrecio(
            int precioUSD,
            int anoActual,
            EscalaProduccion escala,
            ModeloPrecioJuego modeloPrecio = ModeloPrecioJuego.PagoPremium)
        {
            EpocaPreciosMercado epoca = ObtenerEpocaPorAno(anoActual);

            if (modeloPrecio == ModeloPrecioJuego.FreeToPlay)
            {
                return new ResultadoEvaluacionPrecio
                {
                    nombreEpoca = epoca.nombreEpoca,
                    periodoTexto = epoca.FormatearEtiquetaPeriodo(),
                    precioUSD = 0,
                    precioMinimoEpocaUSD = epoca.precioMinimoUSD,
                    precioMaximoEpocaUSD = epoca.precioMaximoUSD,
                    nivelPrecio = NivelPrecioMercado.Bajo,
                    escala = escala,
                    esFreeToPlay = true,
                    esIdeal = true,
                    esPenalizado = false,
                    multiplicadorVentas = 1.00f,
                    ajusteNotaComunidad = 0f,
                    etiquetaNivel = "Free-to-Play",
                    etiquetaImpacto = "Acceso gratuito (monetización por servicio)",
                    descripcionCorta = "Sin barrera de precio inicial."
                };
            }

            int precioLim = epoca.LimitarPrecio(precioUSD);
            NivelPrecioMercado nivel = epoca.ClasificarNivel(precioLim);
            string nomNivel = FormatearNombreNivel(nivel);

            ResultadoEvaluacionPrecio res = new ResultadoEvaluacionPrecio
            {
                nombreEpoca = epoca.nombreEpoca,
                periodoTexto = epoca.FormatearEtiquetaPeriodo(),
                precioUSD = precioLim,
                precioMinimoEpocaUSD = epoca.precioMinimoUSD,
                precioMaximoEpocaUSD = epoca.precioMaximoUSD,
                nivelPrecio = nivel,
                escala = escala,
                esFreeToPlay = false,
                etiquetaNivel = nomNivel
            };

            switch (escala)
            {
                case EscalaProduccion.Indie:
                    if (nivel == NivelPrecioMercado.Bajo)
                    {
                        res.esIdeal = true;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.05f;
                        res.ajusteNotaComunidad = 3f;
                        res.etiquetaImpacto = "Ideal para Indie (+5% ventas)";
                        res.descripcionCorta = "Precio muy bien recibido por el público para un juego Indie.";
                    }
                    else if (nivel == NivelPrecioMercado.Estandar)
                    {
                        res.esIdeal = false;
                        res.esPenalizado = true;
                        res.multiplicadorVentas = 0.78f;
                        res.ajusteNotaComunidad = -4f;
                        res.etiquetaImpacto = "Caro para Indie (-22% ventas)";
                        res.descripcionCorta = "Rango pensado para AA; reduce las ventas finales de un título Indie.";
                    }
                    else
                    {
                        res.esIdeal = false;
                        res.esPenalizado = true;
                        res.multiplicadorVentas = 0.52f;
                        res.ajusteNotaComunidad = -10f;
                        res.etiquetaImpacto = "Exagerado para Indie (-48% ventas)";
                        res.descripcionCorta = "Precio de bloque AAA; considerado excesivo para un Indie y recorta fuertemente las ventas.";
                    }
                    break;

                case EscalaProduccion.DobleA:
                    if (nivel == NivelPrecioMercado.Bajo)
                    {
                        res.esIdeal = false;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.12f;
                        res.ajusteNotaComunidad = 4f;
                        res.etiquetaImpacto = "Precio agresivo para AA (+12% copias)";
                        res.descripcionCorta = "Aumenta el volumen de ventas, aunque con menor ingreso por unidad.";
                    }
                    else if (nivel == NivelPrecioMercado.Estandar)
                    {
                        res.esIdeal = true;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.00f;
                        res.ajusteNotaComunidad = 2f;
                        res.etiquetaImpacto = "Ideal para Doble A";
                        res.descripcionCorta = "Equilibrio óptimo entre margen y volumen de ventas para un juego AA.";
                    }
                    else
                    {
                        res.esIdeal = false;
                        res.esPenalizado = true;
                        res.multiplicadorVentas = 0.72f;
                        res.ajusteNotaComunidad = -6f;
                        res.etiquetaImpacto = "Exagerado para AA (-28% ventas)";
                        res.descripcionCorta = "Rango reservado a AAA; se percibe caro para un AA y disminuye las ventas.";
                    }
                    break;

                case EscalaProduccion.TripleA:
                default:
                    if (nivel == NivelPrecioMercado.Bajo)
                    {
                        res.esIdeal = false;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.18f;
                        res.ajusteNotaComunidad = 5f;
                        res.etiquetaImpacto = "Ganga para AAA (+18% copias)";
                        res.descripcionCorta = "Gran volumen de copias, pero margen reducido frente a un presupuesto AAA.";
                    }
                    else if (nivel == NivelPrecioMercado.Estandar)
                    {
                        res.esIdeal = false;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.06f;
                        res.ajusteNotaComunidad = 3f;
                        res.etiquetaImpacto = "Competitivo para AAA (+6% copias)";
                        res.descripcionCorta = "Atractivo para la comunidad con ligero sacrificio de ingreso por unidad.";
                    }
                    else
                    {
                        res.esIdeal = true;
                        res.esPenalizado = false;
                        res.multiplicadorVentas = 1.00f;
                        res.ajusteNotaComunidad = 0f;
                        res.etiquetaImpacto = "Ideal para Triple A";
                        res.descripcionCorta = "Precio estándar de lanzamiento AAA en esta época; maximiza ingresos sin penalizar ventas.";
                    }
                    break;
            }

            return res;
        }
    }
}
