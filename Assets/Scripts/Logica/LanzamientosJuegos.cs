using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum ModeloPrecioJuego
    {
        PagoPremium = 0,
        FreeToPlay = 1
    }

    public enum FormatoDistribucionJuego
    {
        FisicoEstandar = 0,
        SoloDigital = 1,
        HibridoFisicoDigital = 2
    }

    public enum TipoCampanaMarketing
    {
        RevistaPrensaEspecializada = 0,
        DemoJugableGratuita = 1,
        TrailerGameplay = 2,
        TrailerCGICinematico = 3,
        PresentacionFerias = 4,
        CampanaRedesSociales = 5,
        CampanaStreamersCreadores = 6
    }

    /// <summary>
    /// Plataformas abiertas (no consolas). Las consolas de fabricantes se gestionan
    /// exclusivamente desde ConsolasJuego.cs y EmpresasConsolas.cs (fuente única de verdad).
    /// </summary>
    public enum PlataformaLanzamiento
    {
        PC = 0,
        IOSAppStore = 5,
        AndroidGooglePlay = 6
    }

    [Serializable]
    public class DefinicionCampanaMarketing
    {
        public TipoCampanaMarketing tipo;
        public string nombre;
        public string nivelCostoEtiqueta;
        public string descripcion;
        public int anoDesbloqueo;
        public float costoUSD;
        public int semanasExtra;
        public float bonoHypeBase;
        public float bonoConfianza;

        public DefinicionCampanaMarketing(
            TipoCampanaMarketing tipo,
            string nombre,
            string nivelCostoEtiqueta,
            string descripcion,
            int anoDesbloqueo,
            float costoUSD,
            int semanasExtra,
            float bonoHypeBase,
            float bonoConfianza)
        {
            this.tipo = tipo;
            this.nombre = nombre;
            this.nivelCostoEtiqueta = nivelCostoEtiqueta;
            this.descripcion = descripcion;
            this.anoDesbloqueo = anoDesbloqueo;
            this.costoUSD = costoUSD;
            this.semanasExtra = semanasExtra;
            this.bonoHypeBase = bonoHypeBase;
            this.bonoConfianza = bonoConfianza;
        }
    }

    [Serializable]
    public class DefinicionPlataforma
    {
        public PlataformaLanzamiento plataforma;
        public string nombreBase;
        public int anoDesbloqueo;
        public float costoLicenciaYPorteoUSD;
        public int semanasExtraPorteo;
        public float multiplicadorMercado;

        public DefinicionPlataforma(
            PlataformaLanzamiento plataforma,
            string nombreBase,
            int anoDesbloqueo,
            float costoLicenciaYPorteoUSD,
            int semanasExtraPorteo,
            float multiplicadorMercado)
        {
            this.plataforma = plataforma;
            this.nombreBase = nombreBase;
            this.anoDesbloqueo = anoDesbloqueo;
            this.costoLicenciaYPorteoUSD = costoLicenciaYPorteoUSD;
            this.semanasExtraPorteo = semanasExtraPorteo;
            this.multiplicadorMercado = multiplicadorMercado;
        }
    }

    [Serializable]
    public struct ResumenLanzamientoProyecto
    {
        public int precioEfectivoUSD;
        public int precioMinimoAnoUSD;
        public int precioMaximoAnoUSD;
        public float costoFabricacionPorCopiaUSD;
        public float bonoMargenDigitalPorcentaje;
        public float bonoGananciasFansPrimerMesPorcentaje;
        public float bonoHypeMarketingPorcentaje;
        public float bonoConfianzaVentas;
        public float multiplicadorMercadoTotal;
        public int plataformasActivas;
        public string empresaExclusivaActiva;
        public string consolaExclusivaObjetivo;
        public bool esExclusivaDevKit;
    }

    [Serializable]
    public class DatosLanzamientoProyecto
    {
        [Header("Pestaña 1: Modelo de Venta y Formato")]
        public ModeloPrecioJuego modeloPrecio = ModeloPrecioJuego.PagoPremium;
        [Range(20, 80)] public int precioVentaUSD = 30;
        public FormatoDistribucionJuego formatoDistribucion = FormatoDistribucionJuego.FisicoEstandar;
        public bool activarEdicionColeccionista = false;
        public bool extraArtbook = false;
        public bool extraBandaSonoraCD = false;
        public bool extraSteelbook = false;
        public bool extraFiguraColeccion = false;

        [Header("Pestaña 2: Marketing Inicial")]
        public bool mktRevistaPrensa = false;
        public bool mktDemoJugable = false;
        public bool mktTrailerGameplay = false;
        public bool mktTrailerCGI = false;
        public bool mktPresentacionFerias = false;
        public bool mktRedesSociales = false;
        public bool mktStreamersCreadores = false;

        [Header("Pestaña 3: Plataformas Abiertas y Consolas Seleccionadas")]
        public bool platPC = true;
        public bool platIOS = false;
        public bool platAndroid = false;
        [Tooltip("IDs de consolas individuales seleccionadas desde ConsolasJuego.cs (ej. playmax_1, playmax_2).")]
        public List<string> idsConsolasSeleccionadas = new List<string>();

        public bool EstaCampanaActiva(TipoCampanaMarketing tipo) => tipo switch
        {
            TipoCampanaMarketing.RevistaPrensaEspecializada => mktRevistaPrensa,
            TipoCampanaMarketing.DemoJugableGratuita        => mktDemoJugable,
            TipoCampanaMarketing.TrailerGameplay            => mktTrailerGameplay,
            TipoCampanaMarketing.TrailerCGICinematico       => mktTrailerCGI,
            TipoCampanaMarketing.PresentacionFerias         => mktPresentacionFerias,
            TipoCampanaMarketing.CampanaRedesSociales       => mktRedesSociales,
            TipoCampanaMarketing.CampanaStreamersCreadores  => mktStreamersCreadores,
            _ => false
        };

        public void EstablecerCampanaActiva(TipoCampanaMarketing tipo, bool activa)
        {
            switch (tipo)
            {
                case TipoCampanaMarketing.RevistaPrensaEspecializada: mktRevistaPrensa = activa; break;
                case TipoCampanaMarketing.DemoJugableGratuita:        mktDemoJugable = activa; break;
                case TipoCampanaMarketing.TrailerGameplay:            mktTrailerGameplay = activa; break;
                case TipoCampanaMarketing.TrailerCGICinematico:       mktTrailerCGI = activa; break;
                case TipoCampanaMarketing.PresentacionFerias:         mktPresentacionFerias = activa; break;
                case TipoCampanaMarketing.CampanaRedesSociales:       mktRedesSociales = activa; break;
                case TipoCampanaMarketing.CampanaStreamersCreadores:  mktStreamersCreadores = activa; break;
            }
        }

        public bool EstaPlataformaActiva(PlataformaLanzamiento plat) => plat switch
        {
            PlataformaLanzamiento.PC                => platPC,
            PlataformaLanzamiento.IOSAppStore       => platIOS,
            PlataformaLanzamiento.AndroidGooglePlay => platAndroid,
            _ => false
        };

        public void EstablecerPlataformaActiva(PlataformaLanzamiento plat, bool activa)
        {
            switch (plat)
            {
                case PlataformaLanzamiento.PC:                platPC = activa; break;
                case PlataformaLanzamiento.IOSAppStore:       platIOS = activa; break;
                case PlataformaLanzamiento.AndroidGooglePlay: platAndroid = activa; break;
            }
        }

        public bool EstaConsolaSeleccionada(string idConsola)
        {
            if (idsConsolasSeleccionadas == null || string.IsNullOrWhiteSpace(idConsola)) return false;
            string norm = EmpresasConsolas.NormalizarClave(idConsola);
            for (int i = 0; i < idsConsolasSeleccionadas.Count; i++)
            {
                if (EmpresasConsolas.NormalizarClave(idsConsolasSeleccionadas[i]) == norm) return true;
            }
            return false;
        }

        public void EstablecerConsolaSeleccionada(string idConsola, bool activa)
        {
            if (string.IsNullOrWhiteSpace(idConsola)) return;
            if (idsConsolasSeleccionadas == null) idsConsolasSeleccionadas = new List<string>();

            string norm = EmpresasConsolas.NormalizarClave(idConsola);
            int idx = -1;
            for (int i = 0; i < idsConsolasSeleccionadas.Count; i++)
            {
                if (EmpresasConsolas.NormalizarClave(idsConsolasSeleccionadas[i]) == norm)
                {
                    idx = i;
                    break;
                }
            }

            if (activa && idx < 0) idsConsolasSeleccionadas.Add(idConsola.Trim());
            else if (!activa && idx >= 0) idsConsolasSeleccionadas.RemoveAt(idx);
        }

        public int ContarConsolasSeleccionadas() => idsConsolasSeleccionadas != null ? idsConsolasSeleccionadas.Count : 0;

        public int ContarPlataformasTotalesActivas()
        {
            int count = ContarConsolasSeleccionadas();
            if (platPC) count++;
            if (platIOS) count++;
            if (platAndroid) count++;
            return count;
        }

        public int ContarPlataformasTotalesActivas(bool _) => ContarPlataformasTotalesActivas();

        public int ContarCampanasActivas()
        {
            int count = 0;
            if (mktRevistaPrensa) count++;
            if (mktDemoJugable) count++;
            if (mktTrailerGameplay) count++;
            if (mktTrailerCGI) count++;
            if (mktPresentacionFerias) count++;
            if (mktRedesSociales) count++;
            if (mktStreamersCreadores) count++;
            return count;
        }

        public DatosLanzamientoProyecto Clonar()
        {
            return new DatosLanzamientoProyecto
            {
                modeloPrecio = modeloPrecio,
                precioVentaUSD = precioVentaUSD,
                formatoDistribucion = formatoDistribucion,
                activarEdicionColeccionista = activarEdicionColeccionista,
                extraArtbook = extraArtbook,
                extraBandaSonoraCD = extraBandaSonoraCD,
                extraSteelbook = extraSteelbook,
                extraFiguraColeccion = extraFiguraColeccion,
                mktRevistaPrensa = mktRevistaPrensa,
                mktDemoJugable = mktDemoJugable,
                mktTrailerGameplay = mktTrailerGameplay,
                mktTrailerCGI = mktTrailerCGI,
                mktPresentacionFerias = mktPresentacionFerias,
                mktRedesSociales = mktRedesSociales,
                mktStreamersCreadores = mktStreamersCreadores,
                platPC = platPC,
                platIOS = platIOS,
                platAndroid = platAndroid,
                idsConsolasSeleccionadas = idsConsolasSeleccionadas != null
                    ? new List<string>(idsConsolasSeleccionadas)
                    : new List<string>()
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Etapa de Lanzamiento (Paso 6):
    /// 1. Modelo de Venta y Formato (topes históricos 50/60/70, F2P con Live Service, Digital 2005+, Coleccionista)
    /// 2. Marketing Inicial (7 campañas con años históricos y sinergias)
    /// 3. Plataformas abiertas (PC/iOS/Android) + delegación total de consolas a ConsolasJuego.cs y EmpresasConsolas.cs.
    /// </summary>
    public static class LanzamientosJuegos
    {
        public const int PrecioMinimoUSD = 20;
        public const int PasoPrecioUSD = 5;
        public const int AnoFormatoDigital = 2005;
        public const int MesesAvisoSalidaProxima = DatosConsola.MesesAvisoSalidaProxima;
        public const string MensajeSalidaProxima = DatosConsola.MensajeSalidaProxima;

        public const float CostoBaseEdicionColeccionistaUSD = 225_000f;
        public const float CostoExtraArtbookUSD = 68_000f;
        public const float CostoExtraBandaSonoraCDUSD = 52_000f;
        public const float CostoExtraSteelbookUSD = 90_000f;
        public const float CostoExtraFiguraColeccionUSD = 210_000f;

        public static readonly DefinicionCampanaMarketing[] CatalogoMarketing =
        {
            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.RevistaPrensaEspecializada,
                "Revista y Prensa Especializada",
                "Bajo",
                "Buen Hype inicial, especialmente efectivo en la era dorada de revistas (2000–2008).",
                anoDesbloqueo: 2000, costoUSD: 60_000f, semanasExtra: 0, bonoHypeBase: 8f, bonoConfianza: 4f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.DemoJugableGratuita,
                "Demo Jugable Gratuita",
                "Medio",
                "Sube mucho la confianza y previene malas ventas si el juego tiene buena calidad.",
                anoDesbloqueo: 2000, costoUSD: 210_000f, semanasExtra: 1, bonoHypeBase: 10f, bonoConfianza: 18f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.TrailerGameplay,
                "Tráiler de Gameplay",
                "Medio",
                "Muestra jugabilidad real; genera Hype sólido y realista antes del estreno.",
                anoDesbloqueo: 2000, costoUSD: 240_000f, semanasExtra: 0, bonoHypeBase: 14f, bonoConfianza: 10f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.TrailerCGICinematico,
                "Tráiler CGI Cinemático",
                "Alto",
                "Dispara el Hype al máximo antes del estreno con producción audiovisual de alto impacto.",
                anoDesbloqueo: 2000, costoUSD: 680_000f, semanasExtra: 1, bonoHypeBase: 26f, bonoConfianza: 2f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.PresentacionFerias,
                "Presentación en Ferias (E3 / Gamescom)",
                "Muy Alto",
                "Exposición masiva ante prensa mundial y jugadores; ideal para títulos AA y AAA.",
                anoDesbloqueo: 2000, costoUSD: 1_500_000f, semanasExtra: 1, bonoHypeBase: 34f, bonoConfianza: 10f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.CampanaRedesSociales,
                "Campaña en Redes Sociales",
                "Bajo-Medio",
                "Era YouTube, Facebook y Twitter; gran alcance viral con presupuesto moderado.",
                anoDesbloqueo: 2006, costoUSD: 145_000f, semanasExtra: 0, bonoHypeBase: 15f, bonoConfianza: 6f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.CampanaStreamersCreadores,
                "Campaña con Streamers y Creadores",
                "Medio-Alto",
                "Auge de Twitch y YouTube Gaming; ideal para Battle Royale, Soulslike e indies virales.",
                anoDesbloqueo: 2012, costoUSD: 480_000f, semanasExtra: 0, bonoHypeBase: 24f, bonoConfianza: 12f)
        };

        public static readonly DefinicionPlataforma[] CatalogoPlataformas =
        {
            new DefinicionPlataforma(PlataformaLanzamiento.PC, "PC (Sin licencia de consola)", 2000, 90_000f, 1, 1.00f),
            new DefinicionPlataforma(PlataformaLanzamiento.IOSAppStore, "iOS • App Store", 2008, 135_000f, 1, 1.15f),
            new DefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay, "Android • Google Play", 2008, 130_000f, 1, 1.20f)
        };

        // =====================================================================
        // REGLAS HISTÓRICAS Y CONSULTAS (DELEGANDO CONSOLAS A DatosConsola)
        // =====================================================================

        public static int ObtenerPrecioMinimoPorAno(int anoActual) =>
            PreciosPorEpoca.ObtenerPrecioMinimoPorAno(anoActual);

        public static int ObtenerPrecioMaximoPorAno(int anoActual) =>
            PreciosPorEpoca.ObtenerPrecioMaximoPorAno(anoActual);

        public static bool PermiteFreeToPlay(DatosJuegoComoServicioProyecto srv) =>
            srv != null && srv.activarJuegoComoServicio;

        public static bool EstaDisponibleFormato(FormatoDistribucionJuego formato, int anoActual) =>
            formato == FormatoDistribucionJuego.FisicoEstandar || anoActual >= AnoFormatoDigital;

        public static bool EstaDisponibleCampana(TipoCampanaMarketing tipo, int anoActual) =>
            anoActual >= ObtenerDefinicionMarketing(tipo).anoDesbloqueo;

        public static bool EstaDisponiblePlataforma(PlataformaLanzamiento plat, int anoActual) =>
            anoActual >= ObtenerDefinicionPlataforma(plat).anoDesbloqueo;

        public static bool EstaProximaASalirDelMercado(
            FechaCalendario fechaSalidaMercado,
            FechaCalendario fechaActual,
            int mesesLimite = MesesAvisoSalidaProxima)
        {
            return DatosConsola.FechaEstaDentroDeMeses(fechaActual, fechaSalidaMercado, mesesLimite);
        }

        public static bool EstaProximaASalirDelMercado(
            DatosConsola consola,
            FechaCalendario fechaActual,
            int mesesLimite = MesesAvisoSalidaProxima)
        {
            return consola != null && consola.EstaProximaASalirEnFecha(fechaActual, mesesLimite);
        }

        public static string ObtenerMensajeSalidaProxima(DatosConsola consola, FechaCalendario fechaActual) =>
            EstaProximaASalirDelMercado(consola, fechaActual) ? MensajeSalidaProxima : "";

        public static List<DatosConsola> ObtenerConsolasProximasASalir(
            ConsolasJuego consolasJuego,
            FechaCalendario fechaActual,
            int mesesLimite = MesesAvisoSalidaProxima)
        {
            List<DatosConsola> proximas = new List<DatosConsola>();
            if (consolasJuego == null) return proximas;

            List<DatosConsola> activas = consolasJuego.ObtenerConsolasDisponiblesParaLanzamiento(fechaActual);
            for (int i = 0; i < activas.Count; i++)
            {
                if (activas[i].EstaProximaASalirEnFecha(fechaActual, mesesLimite))
                {
                    proximas.Add(activas[i]);
                }
            }
            return proximas;
        }

        public static DefinicionCampanaMarketing ObtenerDefinicionMarketing(TipoCampanaMarketing tipo)
        {
            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                if (CatalogoMarketing[i].tipo == tipo) return CatalogoMarketing[i];
            }
            return CatalogoMarketing[0];
        }

        public static DefinicionPlataforma ObtenerDefinicionPlataforma(PlataformaLanzamiento plat)
        {
            for (int i = 0; i < CatalogoPlataformas.Length; i++)
            {
                if (CatalogoPlataformas[i].plataforma == plat) return CatalogoPlataformas[i];
            }
            return CatalogoPlataformas[0];
        }

        public static string ObtenerNombrePlataformaAbierta(PlataformaLanzamiento plat) =>
            ObtenerDefinicionPlataforma(plat).nombreBase;

        /// <summary>
        /// Base instalada activa creciente según el año actual para plataformas abiertas (PC, iOS, Android).
        /// </summary>
        public static long CalcularBaseInstaladaPlataformaAbierta(PlataformaLanzamiento plat, int anoActual)
        {
            int ano = Mathf.Max(2000, anoActual);
            switch (plat)
            {
                case PlataformaLanzamiento.PC:
                {
                    // Crecimiento sostenido del parque gamer de PC desde 2000 (45M) hasta 2030 (~310M)
                    float t = Mathf.Clamp01((ano - 2000) / 30f);
                    return (long)Math.Round(Mathf.Lerp(45_000_000f, 310_000_000f, t));
                }
                case PlataformaLanzamiento.IOSAppStore:
                {
                    if (ano < 2008) return 0L;
                    float t = Mathf.Clamp01((ano - 2008) / 22f);
                    return (long)Math.Round(Mathf.Lerp(15_000_000f, 220_000_000f, t));
                }
                case PlataformaLanzamiento.AndroidGooglePlay:
                {
                    if (ano < 2008) return 0L;
                    float t = Mathf.Clamp01((ano - 2008) / 22f);
                    return (long)Math.Round(Mathf.Lerp(10_000_000f, 280_000_000f, t));
                }
                default:
                    return 0L;
            }
        }

        public static bool ObtenerContratoExclusivoActivo(Exclusividad exclusividad, out Empresas contrato)
        {
            contrato = exclusividad != null ? exclusividad.ObtenerContratoActivoEnCartera() : null;
            return contrato != null && !string.IsNullOrWhiteSpace(contrato.nombreEmpresa);
        }

        public static bool ObtenerEmpresaExclusivaActiva(Exclusividad exclusividad, out string nombreEmpresa)
        {
            if (ObtenerContratoExclusivoActivo(exclusividad, out Empresas contrato))
            {
                nombreEmpresa = contrato.nombreEmpresa.Trim();
                return true;
            }
            nombreEmpresa = "";
            return false;
        }

        public static bool EstaConsolaAbiertaOConDevKit(
            string idConsola,
            ConsolasJuego consolasJuego,
            FechaCalendario fecha,
            Exclusividad exclusividad,
            out DatosConsola consola,
            out bool esDevKitAnticipado)
        {
            esDevKitAnticipado = false;
            consola = ConsolasJuego.ObtenerConsolaGlobalPorId(idConsola, consolasJuego);
            if (consola == null) return false;

            bool abiertaNormal = consolasJuego != null
                ? consolasJuego.EstaConsolaAbiertaParaLanzamiento(consola.idConsola, fecha)
                : consola.EstaActivaEnFecha(fecha);
            if (abiertaNormal) return true;

            if (exclusividad != null &&
                consola.EvaluarEstadoEnFecha(fecha) == EstadoCicloConsola.NoLanzada &&
                exclusividad.TieneDevKitActivoParaConsola(consola.idConsola, out _))
            {
                esDevKitAnticipado = true;
                return true;
            }

            return false;
        }

        // =====================================================================
        // RESTRICCIONES, COSTOS EN USD, SEMANAS Y RESUMEN
        // =====================================================================

        public static void AplicarRestricciones(
            DatosLanzamientoProyecto datos,
            DatosJuegoComoServicioProyecto srv,
            Exclusividad exclusividad,
            int anoActual,
            ConsolasJuego consolasJuego = null,
            FechaCalendario? fechaActual = null)
        {
            if (datos == null) return;

            // 1. Modelo de precio y rango histórico gestionado por PreciosPorEpoca
            if (datos.modeloPrecio == ModeloPrecioJuego.FreeToPlay && !PermiteFreeToPlay(srv))
            {
                datos.modeloPrecio = ModeloPrecioJuego.PagoPremium;
            }
            datos.precioVentaUSD = PreciosPorEpoca.LimitarPrecioPorAno(datos.precioVentaUSD, anoActual);

            // 2. Formato de distribución (Digital desde 2005)
            if (!EstaDisponibleFormato(datos.formatoDistribucion, anoActual))
            {
                datos.formatoDistribucion = FormatoDistribucionJuego.FisicoEstandar;
            }

            // 3. Campañas de marketing según año
            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                DefinicionCampanaMarketing def = CatalogoMarketing[i];
                if (anoActual < def.anoDesbloqueo && datos.EstaCampanaActiva(def.tipo))
                {
                    datos.EstablecerCampanaActiva(def.tipo, false);
                }
            }

            // 4. Plataformas abiertas y consolas individuales (desde ConsolasJuego)
            FechaCalendario fecha = fechaActual ?? (consolasJuego != null ? consolasJuego.FechaActual : new FechaCalendario(1, 1, anoActual));
            if (datos.idsConsolasSeleccionadas == null) datos.idsConsolasSeleccionadas = new List<string>();

            if (anoActual < 2008)
            {
                datos.platIOS = false;
                datos.platAndroid = false;
            }

            // Purgar consolas cerradas por fechaSalidaMercado, no lanzadas (salvo DevKit activo) o de empresas fuera de partida
            for (int i = datos.idsConsolasSeleccionadas.Count - 1; i >= 0; i--)
            {
                if (!EstaConsolaAbiertaOConDevKit(datos.idsConsolasSeleccionadas[i], consolasJuego, fecha, exclusividad, out _, out _))
                {
                    datos.idsConsolasSeleccionadas.RemoveAt(i);
                }
            }

            // Si hay exclusividad activa, restringir a la consola objetivo del contrato (o a las abiertas de esa empresa si no especifica)
            if (ObtenerContratoExclusivoActivo(exclusividad, out Empresas contratoActivo))
            {
                if (!string.IsNullOrWhiteSpace(contratoActivo.idConsolaObjetivo) &&
                    EstaConsolaAbiertaOConDevKit(contratoActivo.idConsolaObjetivo, consolasJuego, fecha, exclusividad, out DatosConsola consolaObj, out _))
                {
                    datos.platPC = false;
                    datos.platIOS = false;
                    datos.platAndroid = false;
                    datos.idsConsolasSeleccionadas.Clear();
                    datos.EstablecerConsolaSeleccionada(consolaObj.idConsola, true);
                    return;
                }

                if (consolasJuego != null)
                {
                    List<DatosConsola> consolasExcl = consolasJuego.ObtenerConsolasActivasPorEmpresa(contratoActivo.nombreEmpresa, fecha);
                    if (consolasExcl.Count > 0)
                    {
                        datos.platPC = false;
                        datos.platIOS = false;
                        datos.platAndroid = false;
                        datos.idsConsolasSeleccionadas.Clear();
                        for (int i = 0; i < consolasExcl.Count; i++)
                        {
                            datos.EstablecerConsolaSeleccionada(consolasExcl[i].idConsola, true);
                        }
                        return;
                    }
                }
            }

            if (datos.ContarPlataformasTotalesActivas() == 0)
            {
                datos.platPC = true;
            }
        }

        public static float CalcularCostoLanzamientoUSD(
            DatosLanzamientoProyecto datos,
            Exclusividad exclusividad,
            int anoActual = -1,
            ConsolasJuego consolasJuego = null,
            FechaCalendario? fechaActual = null)
        {
            if (datos == null) return 0f;
            bool validar = anoActual >= 2000;
            float total = 0f;

            // 1. Edición Coleccionista y extras
            if (datos.activarEdicionColeccionista)
            {
                total += CostoBaseEdicionColeccionistaUSD;
                if (datos.extraArtbook) total += CostoExtraArtbookUSD;
                if (datos.extraBandaSonoraCD) total += CostoExtraBandaSonoraCDUSD;
                if (datos.extraSteelbook) total += CostoExtraSteelbookUSD;
                if (datos.extraFiguraColeccion) total += CostoExtraFiguraColeccionUSD;
            }

            // 2. Campañas de Marketing Inicial
            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                DefinicionCampanaMarketing def = CatalogoMarketing[i];
                if (datos.EstaCampanaActiva(def.tipo) && (!validar || anoActual >= def.anoDesbloqueo))
                {
                    total += def.costoUSD;
                }
            }

            // 3. Plataformas abiertas + Consolas individuales
            FechaCalendario fecha = fechaActual ?? (consolasJuego != null ? consolasJuego.FechaActual : new FechaCalendario(1, 1, Mathf.Max(2000, anoActual)));
            bool tieneExclEmp = ObtenerEmpresaExclusivaActiva(exclusividad, out string empExcl);
            int totalActivas = datos.ContarPlataformasTotalesActivas();

            if (datos.platPC && totalActivas > 1) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.PC).costoLicenciaYPorteoUSD;
            if (datos.platIOS && (!validar || anoActual >= 2008)) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.IOSAppStore).costoLicenciaYPorteoUSD;
            if (datos.platAndroid && (!validar || anoActual >= 2008)) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay).costoLicenciaYPorteoUSD;

            if (datos.idsConsolasSeleccionadas != null)
            {
                for (int i = 0; i < datos.idsConsolasSeleccionadas.Count; i++)
                {
                    if (!EstaConsolaAbiertaOConDevKit(datos.idsConsolasSeleccionadas[i], consolasJuego, fecha, exclusividad, out DatosConsola c, out _)) continue;
                    if (tieneExclEmp && c.PerteneceAEmpresa(empExcl)) continue;
                    total += c.costoLicenciaUSD;
                }
            }

            return Mathf.Round(total);
        }

        public static int CalcularSemanasLanzamiento(
            DatosLanzamientoProyecto datos,
            Exclusividad exclusividad,
            int anoActual = -1,
            ConsolasJuego consolasJuego = null,
            FechaCalendario? fechaActual = null)
        {
            if (datos == null) return 0;
            bool validar = anoActual >= 2000;
            int semanas = 0;

            if (datos.activarEdicionColeccionista)
            {
                if (datos.extraArtbook) semanas += 1;
                if (datos.extraFiguraColeccion) semanas += 1;
            }

            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                DefinicionCampanaMarketing def = CatalogoMarketing[i];
                if (datos.EstaCampanaActiva(def.tipo) && (!validar || anoActual >= def.anoDesbloqueo))
                {
                    semanas += def.semanasExtra;
                }
            }

            FechaCalendario fecha = fechaActual ?? (consolasJuego != null ? consolasJuego.FechaActual : new FechaCalendario(1, 1, Mathf.Max(2000, anoActual)));
            int contadas = 0;

            if (datos.platPC && ++contadas > 1) semanas += 1;

            if (datos.idsConsolasSeleccionadas != null)
            {
                for (int i = 0; i < datos.idsConsolasSeleccionadas.Count; i++)
                {
                    if (!EstaConsolaAbiertaOConDevKit(datos.idsConsolasSeleccionadas[i], consolasJuego, fecha, exclusividad, out DatosConsola c, out _)) continue;
                    if (++contadas > 1) semanas += c.semanasPorteo;
                }
            }

            if (datos.platIOS && (!validar || anoActual >= 2008) && ++contadas > 1) semanas += 1;
            if (datos.platAndroid && (!validar || anoActual >= 2008) && ++contadas > 1) semanas += 1;

            return semanas;
        }

        public static ResumenLanzamientoProyecto EvaluarResumenLanzamiento(
            DatosLanzamientoProyecto datos,
            Exclusividad exclusividad,
            string idGenero,
            int anoActual,
            ConsolasJuego consolasJuego = null,
            FechaCalendario? fechaActual = null)
        {
            ResumenLanzamientoProyecto res = new ResumenLanzamientoProyecto
            {
                precioMinimoAnoUSD = ObtenerPrecioMinimoPorAno(anoActual),
                precioMaximoAnoUSD = ObtenerPrecioMaximoPorAno(anoActual)
            };
            if (datos == null) return res;

            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            res.precioEfectivoUSD = datos.modeloPrecio == ModeloPrecioJuego.FreeToPlay
                ? 0
                : PreciosPorEpoca.LimitarPrecioPorAno(datos.precioVentaUSD, anoActual);

            switch (datos.formatoDistribucion)
            {
                case FormatoDistribucionJuego.SoloDigital:
                    res.costoFabricacionPorCopiaUSD = 0f;
                    res.bonoMargenDigitalPorcentaje = 18f;
                    break;
                case FormatoDistribucionJuego.HibridoFisicoDigital:
                    res.costoFabricacionPorCopiaUSD = 4.5f;
                    res.bonoMargenDigitalPorcentaje = 10f;
                    break;
                default:
                    res.costoFabricacionPorCopiaUSD = 9f;
                    res.bonoMargenDigitalPorcentaje = 0f;
                    break;
            }

            if (datos.activarEdicionColeccionista)
            {
                float bono = 12f;
                if (datos.extraArtbook) bono += 6f;
                if (datos.extraBandaSonoraCD) bono += 5f;
                if (datos.extraSteelbook) bono += 8f;
                if (datos.extraFiguraColeccion) bono += 15f;
                res.bonoGananciasFansPrimerMesPorcentaje = bono;
            }

            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                DefinicionCampanaMarketing def = CatalogoMarketing[i];
                if (!datos.EstaCampanaActiva(def.tipo) || anoActual < def.anoDesbloqueo) continue;

                float hype = def.bonoHypeBase;
                if (def.tipo == TipoCampanaMarketing.RevistaPrensaEspecializada && anoActual <= 2008) hype += 6f;
                if (def.tipo == TipoCampanaMarketing.CampanaStreamersCreadores &&
                    (gen.Contains("battle_royale") || gen.Contains("soulslike") || gen.Contains("survival"))) hype += 10f;

                res.bonoHypeMarketingPorcentaje += hype;
                res.bonoConfianzaVentas += def.bonoConfianza;
            }

            FechaCalendario fecha = fechaActual ?? (consolasJuego != null ? consolasJuego.FechaActual : new FechaCalendario(1, 1, anoActual));
            if (ObtenerContratoExclusivoActivo(exclusividad, out Empresas contratoExcl))
            {
                res.empresaExclusivaActiva = contratoExcl.nombreEmpresa.Trim();
                res.consolaExclusivaObjetivo = contratoExcl.nombreConsolaObjetivo;
                res.esExclusivaDevKit = contratoExcl.esProximaConsolaDevKit;
            }

            float mult = 0f;
            int activas = 0;

            if (datos.platPC)
            {
                activas++;
                mult += ObtenerDefinicionPlataforma(PlataformaLanzamiento.PC).multiplicadorMercado;
            }

            if (datos.idsConsolasSeleccionadas != null)
            {
                for (int i = 0; i < datos.idsConsolasSeleccionadas.Count; i++)
                {
                    if (!EstaConsolaAbiertaOConDevKit(datos.idsConsolasSeleccionadas[i], consolasJuego, fecha, exclusividad, out DatosConsola c, out bool esDevKit)) continue;
                    activas++;
                    float factorMercado = esDevKit ? 0.85f : Mathf.Max(0.5f, c.CalcularFactorMercadoEnFecha(fecha));
                    mult += c.cuotaMercadoBase * factorMercado;
                }
            }

            if (datos.platIOS && anoActual >= 2008)
            {
                activas++;
                mult += ObtenerDefinicionPlataforma(PlataformaLanzamiento.IOSAppStore).multiplicadorMercado;
            }
            if (datos.platAndroid && anoActual >= 2008)
            {
                activas++;
                mult += ObtenerDefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay).multiplicadorMercado;
            }

            res.plataformasActivas = Mathf.Max(1, activas);
            res.multiplicadorMercadoTotal = Mathf.Max(1f, mult);
            return res;
        }

        public static string FormatearModeloPrecio(ModeloPrecioJuego m) =>
            m == ModeloPrecioJuego.FreeToPlay ? "Free-to-Play (Gratis)" : "Juego de Pago (Premium)";

        public static string FormatearFormatoDistribucion(FormatoDistribucionJuego f) => f switch
        {
            FormatoDistribucionJuego.SoloDigital => "Solo Digital (Sin fabricación)",
            FormatoDistribucionJuego.HibridoFisicoDigital => "Híbrido (Físico + Digital)",
            _ => "Físico Estándar (~$9/copia)"
        };
    }
}
