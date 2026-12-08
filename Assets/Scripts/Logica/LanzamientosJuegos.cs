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

    public enum PlataformaLanzamiento
    {
        PC = 0,
        SonymaxPlayStation = 1,
        NinventoNintendo = 2,
        MicroboxXbox = 3,
        Segaia = 4,
        IOSAppStore = 5,
        AndroidGooglePlay = 6,
        VortexSystems = 7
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
        public string nombreEmpresaExclusividad;
        public int anoDesbloqueo;
        public float costoLicenciaYPorteoUSD;
        public int semanasExtraPorteo;
        public float multiplicadorMercado;

        public DefinicionPlataforma(
            PlataformaLanzamiento plataforma,
            string nombreBase,
            string nombreEmpresaExclusividad,
            int anoDesbloqueo,
            float costoLicenciaYPorteoUSD,
            int semanasExtraPorteo,
            float multiplicadorMercado)
        {
            this.plataforma = plataforma;
            this.nombreBase = nombreBase;
            this.nombreEmpresaExclusividad = nombreEmpresaExclusividad;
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
        public int precioMaximoAnoUSD;
        public float costoFabricacionPorCopiaUSD;
        public float bonoMargenDigitalPorcentaje;
        public float bonoGananciasFansPrimerMesPorcentaje;
        public float bonoHypeMarketingPorcentaje;
        public float bonoConfianzaVentas;
        public float multiplicadorMercadoTotal;
        public int plataformasActivas;
        public string empresaExclusivaActiva;
    }

    [Serializable]
    public class DatosLanzamientoProyecto
    {
        [Header("Pestaña 1: Modelo de Venta y Formato")]
        public ModeloPrecioJuego modeloPrecio = ModeloPrecioJuego.PagoPremium;
        [Range(15, 70)] public int precioVentaUSD = 40;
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

        [Header("Pestaña 3: Plataformas de Lanzamiento")]
        public bool platPC = true;
        public bool platSonymax = false;
        public bool platNinvento = false;
        public bool platMicrobox = false;
        public bool platSegaia = false;
        public bool platIOS = false;
        public bool platAndroid = false;
        public bool platVortexSystems = false;
        [Tooltip("IDs de consolas individuales seleccionadas (ej. playmax_1, playmax_2, kitsune_pocket).")]
        public List<string> idsConsolasSeleccionadas = new List<string>();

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

        public int ContarConsolasSeleccionadas()
        {
            return idsConsolasSeleccionadas != null ? idsConsolasSeleccionadas.Count : 0;
        }

        public int ContarPlataformasTotalesActivas(bool modoConsolasIndividuales)
        {
            if (!modoConsolasIndividuales) return ContarPlataformasActivas();
            int count = ContarConsolasSeleccionadas();
            if (platPC) count++;
            if (platIOS) count++;
            if (platAndroid) count++;
            return count;
        }

        public bool EstaCampanaActiva(TipoCampanaMarketing tipo) => tipo switch
        {
            TipoCampanaMarketing.RevistaPrensaEspecializada => mktRevistaPrensa,
            TipoCampanaMarketing.DemoJugableGratuita => mktDemoJugable,
            TipoCampanaMarketing.TrailerGameplay => mktTrailerGameplay,
            TipoCampanaMarketing.TrailerCGICinematico => mktTrailerCGI,
            TipoCampanaMarketing.PresentacionFerias => mktPresentacionFerias,
            TipoCampanaMarketing.CampanaRedesSociales => mktRedesSociales,
            TipoCampanaMarketing.CampanaStreamersCreadores => mktStreamersCreadores,
            _ => false
        };

        public void EstablecerCampanaActiva(TipoCampanaMarketing tipo, bool activa)
        {
            switch (tipo)
            {
                case TipoCampanaMarketing.RevistaPrensaEspecializada: mktRevistaPrensa = activa; break;
                case TipoCampanaMarketing.DemoJugableGratuita: mktDemoJugable = activa; break;
                case TipoCampanaMarketing.TrailerGameplay: mktTrailerGameplay = activa; break;
                case TipoCampanaMarketing.TrailerCGICinematico: mktTrailerCGI = activa; break;
                case TipoCampanaMarketing.PresentacionFerias: mktPresentacionFerias = activa; break;
                case TipoCampanaMarketing.CampanaRedesSociales: mktRedesSociales = activa; break;
                case TipoCampanaMarketing.CampanaStreamersCreadores: mktStreamersCreadores = activa; break;
            }
        }

        public bool EstaPlataformaActiva(PlataformaLanzamiento plat) => plat switch
        {
            PlataformaLanzamiento.PC => platPC,
            PlataformaLanzamiento.SonymaxPlayStation => platSonymax,
            PlataformaLanzamiento.NinventoNintendo => platNinvento,
            PlataformaLanzamiento.MicroboxXbox => platMicrobox,
            PlataformaLanzamiento.Segaia => platSegaia,
            PlataformaLanzamiento.IOSAppStore => platIOS,
            PlataformaLanzamiento.AndroidGooglePlay => platAndroid,
            PlataformaLanzamiento.VortexSystems => platVortexSystems,
            _ => false
        };

        public void EstablecerPlataformaActiva(PlataformaLanzamiento plat, bool activa)
        {
            switch (plat)
            {
                case PlataformaLanzamiento.PC: platPC = activa; break;
                case PlataformaLanzamiento.SonymaxPlayStation: platSonymax = activa; break;
                case PlataformaLanzamiento.NinventoNintendo: platNinvento = activa; break;
                case PlataformaLanzamiento.MicroboxXbox: platMicrobox = activa; break;
                case PlataformaLanzamiento.Segaia: platSegaia = activa; break;
                case PlataformaLanzamiento.IOSAppStore: platIOS = activa; break;
                case PlataformaLanzamiento.AndroidGooglePlay: platAndroid = activa; break;
                case PlataformaLanzamiento.VortexSystems: platVortexSystems = activa; break;
            }
        }

        public int ContarPlataformasActivas()
        {
            int count = 0;
            if (platPC) count++;
            if (platSonymax) count++;
            if (platNinvento) count++;
            if (platMicrobox) count++;
            if (platSegaia) count++;
            if (platIOS) count++;
            if (platAndroid) count++;
            if (platVortexSystems) count++;
            return count;
        }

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
                platSonymax = platSonymax,
                platNinvento = platNinvento,
                platMicrobox = platMicrobox,
                platSegaia = platSegaia,
                platIOS = platIOS,
                platAndroid = platAndroid,
                platVortexSystems = platVortexSystems,
                idsConsolasSeleccionadas = idsConsolasSeleccionadas != null ? new List<string>(idsConsolasSeleccionadas) : new List<string>()
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Etapa de Lanzamiento (Paso 6):
    /// 1. Modelo de Venta y Formato (topes de precio históricos 50/60/70, F2P con Live Service, Físico/Digital 2005+, Coleccionista)
    /// 2. Marketing Inicial (7 campañas con años históricos y sinergias de era/género)
    /// 3. Plataforma de Lanzamiento (7 ecosistemas con evolución generacional e integración con Exclusividad.cs)
    /// </summary>
    public static class LanzamientosJuegos
    {
        public const int PrecioMinimoUSD = 15;
        public const int PasoPrecioUSD = 5;
        public const int AnoFormatoDigital = 2005;
        public const int MesesAvisoSalidaProxima = 12;
        public const string MensajeSalidaProxima = "Saldrá del mercado próximamente";

        public const float CostoBaseEdicionColeccionistaUSD = 150_000f;
        public const float CostoExtraArtbookUSD = 45_000f;
        public const float CostoExtraBandaSonoraCDUSD = 35_000f;
        public const float CostoExtraSteelbookUSD = 60_000f;
        public const float CostoExtraFiguraColeccionUSD = 140_000f;

        public static readonly DefinicionCampanaMarketing[] CatalogoMarketing =
        {
            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.RevistaPrensaEspecializada,
                "Revista y Prensa Especializada",
                "Bajo",
                "Buen Hype inicial, especialmente efectivo en la era dorada de revistas (2000–2008).",
                anoDesbloqueo: 2000, costoUSD: 40_000f, semanasExtra: 0, bonoHypeBase: 8f, bonoConfianza: 4f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.DemoJugableGratuita,
                "Demo Jugable Gratuita",
                "Medio",
                "Sube mucho la confianza y previene malas ventas si el juego tiene buena calidad.",
                anoDesbloqueo: 2000, costoUSD: 140_000f, semanasExtra: 1, bonoHypeBase: 10f, bonoConfianza: 18f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.TrailerGameplay,
                "Tráiler de Gameplay",
                "Medio",
                "Muestra jugabilidad real; genera Hype sólido y realista antes del estreno.",
                anoDesbloqueo: 2000, costoUSD: 160_000f, semanasExtra: 0, bonoHypeBase: 14f, bonoConfianza: 10f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.TrailerCGICinematico,
                "Tráiler CGI Cinemático",
                "Alto",
                "Dispara el Hype al máximo antes del estreno con producción audiovisual de alto impacto.",
                anoDesbloqueo: 2000, costoUSD: 450_000f, semanasExtra: 1, bonoHypeBase: 26f, bonoConfianza: 2f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.PresentacionFerias,
                "Presentación en Ferias (E3 / Gamescom)",
                "Muy Alto",
                "Exposición masiva ante prensa mundial y jugadores; ideal para títulos AA y AAA.",
                anoDesbloqueo: 2000, costoUSD: 950_000f, semanasExtra: 1, bonoHypeBase: 34f, bonoConfianza: 10f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.CampanaRedesSociales,
                "Campaña en Redes Sociales",
                "Bajo-Medio",
                "Era YouTube, Facebook y Twitter; gran alcance viral con presupuesto moderado.",
                anoDesbloqueo: 2006, costoUSD: 95_000f, semanasExtra: 0, bonoHypeBase: 15f, bonoConfianza: 6f),

            new DefinicionCampanaMarketing(
                TipoCampanaMarketing.CampanaStreamersCreadores,
                "Campaña con Streamers y Creadores",
                "Medio-Alto",
                "Auge de Twitch y YouTube Gaming; ideal para Battle Royale, Soulslike e indies virales.",
                anoDesbloqueo: 2012, costoUSD: 320_000f, semanasExtra: 0, bonoHypeBase: 24f, bonoConfianza: 12f)
        };

        public static readonly DefinicionPlataforma[] CatalogoPlataformas =
        {
            new DefinicionPlataforma(PlataformaLanzamiento.PC, "PC", "", 2000, 60_000f, 1, 1.00f),
            new DefinicionPlataforma(PlataformaLanzamiento.SonymaxPlayStation, "Sonymax", "Sonymax", 2000, 180_000f, 2, 1.25f),
            new DefinicionPlataforma(PlataformaLanzamiento.NinventoNintendo, "Ninvento", "Ninvento", 2000, 150_000f, 2, 1.15f),
            new DefinicionPlataforma(PlataformaLanzamiento.MicroboxXbox, "Microbox", "Microbox", 2001, 170_000f, 2, 1.10f),
            new DefinicionPlataforma(PlataformaLanzamiento.Segaia, "Segaia", "Segaia", 2000, 120_000f, 1, 0.75f),
            new DefinicionPlataforma(PlataformaLanzamiento.IOSAppStore, "iOS (App Store)", "", 2008, 90_000f, 1, 1.15f),
            new DefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay, "Android (Google Play)", "", 2008, 85_000f, 1, 1.20f),
            new DefinicionPlataforma(PlataformaLanzamiento.VortexSystems, "Vortex Systems", "Vortex Systems", 2010, 210_000f, 2, 1.25f)
        };

        // =====================================================================
        // REGLAS HISTÓRICAS Y DEPENDENCIAS
        // =====================================================================

        public static int ObtenerPrecioMaximoPorAno(int anoActual)
        {
            if (anoActual >= 2020) return 70;
            if (anoActual >= 2005) return 60;
            return 50;
        }

        public static bool PermiteFreeToPlay(DatosJuegoComoServicioProyecto srv)
        {
            return srv != null && srv.activarJuegoComoServicio;
        }

        public static bool EstaDisponibleFormato(FormatoDistribucionJuego formato, int anoActual)
        {
            if (formato == FormatoDistribucionJuego.FisicoEstandar) return true;
            return anoActual >= AnoFormatoDigital;
        }

        public static bool EstaDisponibleCampana(TipoCampanaMarketing tipo, int anoActual)
        {
            return anoActual >= ObtenerDefinicionMarketing(tipo).anoDesbloqueo;
        }

        public static bool EstaDisponiblePlataforma(PlataformaLanzamiento plat, int anoActual)
        {
            return anoActual >= ObtenerDefinicionPlataforma(plat).anoDesbloqueo;
        }

        /// <summary>
        /// Compara la fechaSalidaMercado (FechaCalendario de EmpresasConsolas.cs) con la fechaActual.
        /// Devuelve true si la consola aún está activa pero le quedan 12 meses o menos antes de salir del mercado.
        /// </summary>
        public static bool EstaProximaASalirDelMercado(
            FechaCalendario fechaSalidaMercado,
            FechaCalendario fechaActual,
            int mesesLimite = MesesAvisoSalidaProxima)
        {
            if (!fechaSalidaMercado.EsValida || !fechaActual.EsValida) return false;
            if (fechaActual >= fechaSalidaMercado) return false;

            DateTime dtActual = ConvertirADateTimeSeguro(fechaActual);
            DateTime dtSalida = ConvertirADateTimeSeguro(fechaSalidaMercado);
            return dtActual.AddMonths(Mathf.Max(1, mesesLimite)) >= dtSalida;
        }

        public static bool EstaProximaASalirDelMercado(
            DatosConsola consola,
            FechaCalendario fechaActual,
            int mesesLimite = MesesAvisoSalidaProxima)
        {
            if (consola == null || !consola.TieneRetiroProgramado) return false;
            if (!consola.EstaActivaEnFecha(fechaActual)) return false;
            return EstaProximaASalirDelMercado(consola.fechaSalidaMercado, fechaActual, mesesLimite);
        }

        /// <summary>
        /// Devuelve el mensaje oficial de aviso si faltan <= 12 meses para la salida del mercado; en caso contrario "".
        /// </summary>
        public static string ObtenerMensajeSalidaProxima(DatosConsola consola, FechaCalendario fechaActual)
        {
            return EstaProximaASalirDelMercado(consola, fechaActual) ? MensajeSalidaProxima : "";
        }

        /// <summary>
        /// Devuelve la lista de consolas activas en la partida actual que saldrán del mercado en <= 12 meses.
        /// </summary>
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
                if (EstaProximaASalirDelMercado(activas[i], fechaActual, mesesLimite))
                {
                    proximas.Add(activas[i]);
                }
            }
            return proximas;
        }

        private static DateTime ConvertirADateTimeSeguro(FechaCalendario f)
        {
            int ano = Mathf.Clamp(f.ano, 1, 9999);
            int mes = Mathf.Clamp(f.mes, 1, 12);
            int dia = Mathf.Clamp(f.dia, 1, DateTime.DaysInMonth(ano, mes));
            return new DateTime(ano, mes, dia);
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

        /// <summary>
        /// Devuelve el nombre de la consola/ecosistema con su generación histórica vigente.
        /// </summary>
        public static string ObtenerNombreGeneracionalPlataforma(PlataformaLanzamiento plat, int anoActual)
        {
            switch (plat)
            {
                case PlataformaLanzamiento.PC:
                    return "PC (Sin licencia de consola)";

                case PlataformaLanzamiento.SonymaxPlayStation:
                    if (anoActual >= 2020) return "Sonymax • PlayStation 5";
                    if (anoActual >= 2013) return "Sonymax • PlayStation 4";
                    if (anoActual >= 2006) return "Sonymax • PlayStation 3";
                    return "Sonymax • PlayStation 2";

                case PlataformaLanzamiento.NinventoNintendo:
                    if (anoActual >= 2017) return "Ninvento • Switch";
                    if (anoActual >= 2012) return "Ninvento • Wii U";
                    if (anoActual >= 2006) return "Ninvento • Wii";
                    if (anoActual >= 2001) return "Ninvento • GameCube";
                    return "Ninvento • Nintendo 64";

                case PlataformaLanzamiento.MicroboxXbox:
                    if (anoActual >= 2020) return "Microbox • Xbox Series X|S";
                    if (anoActual >= 2013) return "Microbox • Xbox One";
                    if (anoActual >= 2005) return "Microbox • Xbox 360";
                    return "Microbox • Xbox (2001)";

                case PlataformaLanzamiento.Segaia:
                    return anoActual >= 2003 ? "Segaia • Consola Next-Gen" : "Segaia • Dreamcast";

                case PlataformaLanzamiento.IOSAppStore:
                    return "iOS • App Store";

                case PlataformaLanzamiento.AndroidGooglePlay:
                    return "Android • Google Play";

                case PlataformaLanzamiento.VortexSystems:
                    return anoActual >= 2018 ? "Vortex Systems • Vortex X" : "Vortex Systems • Vortex One";

                default:
                    return "PC";
            }
        }

        /// <summary>
        /// Devuelve el nombre de la compañía con contrato de exclusividad activo (primordial o aleatoria).
        /// </summary>
        public static bool ObtenerEmpresaExclusivaActiva(Exclusividad exclusividad, out string nombreEmpresa)
        {
            nombreEmpresa = "";
            if (exclusividad == null || exclusividad.ExclusividadFirmadas == null || exclusividad.ExclusividadFirmadas.Count == 0)
            {
                return false;
            }

            for (int i = exclusividad.ExclusividadFirmadas.Count - 1; i >= 0; i--)
            {
                Empresas candidato = exclusividad.ExclusividadFirmadas[i];
                if (candidato == null || string.IsNullOrWhiteSpace(candidato.nombreEmpresa)) continue;
                if (candidato.estado == EstadoContratoExclusividad.Cumplido ||
                    candidato.estado == EstadoContratoExclusividad.Fallido) continue;
                nombreEmpresa = candidato.nombreEmpresa.Trim();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Detecta si el estudio tiene un contrato activo en Exclusividad.cs y devuelve la plataforma exclusiva asociada.
        /// </summary>
        public static bool ObtenerPlataformaExclusivaActiva(Exclusividad exclusividad, out PlataformaLanzamiento platExclusiva, out string nombreEmpresa)
        {
            platExclusiva = PlataformaLanzamiento.PC;
            nombreEmpresa = "";

            if (exclusividad == null || exclusividad.ExclusividadFirmadas == null || exclusividad.ExclusividadFirmadas.Count == 0)
            {
                return false;
            }

            // Tomar el contrato activo en cartera más reciente (ignorando los ya cumplidos o fallidos)
            Empresas contrato = null;
            for (int i = exclusividad.ExclusividadFirmadas.Count - 1; i >= 0; i--)
            {
                Empresas candidato = exclusividad.ExclusividadFirmadas[i];
                if (candidato == null || string.IsNullOrWhiteSpace(candidato.nombreEmpresa)) continue;
                if (candidato.estado == EstadoContratoExclusividad.Cumplido ||
                    candidato.estado == EstadoContratoExclusividad.Fallido) continue;
                contrato = candidato;
                break;
            }
            if (contrato == null) return false;

            string emp = contrato.nombreEmpresa.Trim();
            for (int i = 0; i < CatalogoPlataformas.Length; i++)
            {
                if (!string.IsNullOrEmpty(CatalogoPlataformas[i].nombreEmpresaExclusividad) &&
                    string.Equals(CatalogoPlataformas[i].nombreEmpresaExclusividad, emp, StringComparison.OrdinalIgnoreCase))
                {
                    platExclusiva = CatalogoPlataformas[i].plataforma;
                    nombreEmpresa = emp;
                    return true;
                }
            }

            return false;
        }

        public static void AplicarRestricciones(
            DatosLanzamientoProyecto datos,
            DatosJuegoComoServicioProyecto srv,
            Exclusividad exclusividad,
            int anoActual,
            ConsolasJuego consolasJuego = null,
            FechaCalendario? fechaActual = null)
        {
            if (datos == null) return;

            // 1. Modelo de precio y tope histórico ($50 -> $60 -> $70)
            if (datos.modeloPrecio == ModeloPrecioJuego.FreeToPlay && !PermiteFreeToPlay(srv))
            {
                datos.modeloPrecio = ModeloPrecioJuego.PagoPremium;
            }

            int maxPrecio = ObtenerPrecioMaximoPorAno(anoActual);
            datos.precioVentaUSD = Mathf.Clamp(datos.precioVentaUSD, PrecioMinimoUSD, maxPrecio);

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

            // 4. Modo Consolas Individuales (cierre automático por fechaSalidaMercado y exclusión de no lanzadas)
            if (consolasJuego != null)
            {
                FechaCalendario fecha = fechaActual ?? consolasJuego.FechaActual;
                if (datos.idsConsolasSeleccionadas == null) datos.idsConsolasSeleccionadas = new List<string>();

                // Desactivar móviles antes de 2008
                if (anoActual < 2008)
                {
                    datos.platIOS = false;
                    datos.platAndroid = false;
                }

                // Purgar automáticamente cualquier consola cerrada por fechaSalidaMercado, no lanzada o de empresa ausente
                for (int i = datos.idsConsolasSeleccionadas.Count - 1; i >= 0; i--)
                {
                    if (!consolasJuego.EstaConsolaAbiertaParaLanzamiento(datos.idsConsolasSeleccionadas[i], fecha))
                    {
                        datos.idsConsolasSeleccionadas.RemoveAt(i);
                    }
                }

                // Si existe contrato de exclusividad activo, restringir a las consolas abiertas de esa empresa
                if (ObtenerEmpresaExclusivaActiva(exclusividad, out string empresaExcl))
                {
                    List<DatosConsola> consolasExcl = consolasJuego.ObtenerConsolasActivasPorEmpresa(empresaExcl, fecha);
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

                if (datos.ContarPlataformasTotalesActivas(true) == 0)
                {
                    datos.platPC = true;
                }
                return;
            }

            // 4b. Respaldo legacy sin ConsolasJuego
            if (ObtenerPlataformaExclusivaActiva(exclusividad, out PlataformaLanzamiento platExcl, out _))
            {
                for (int i = 0; i < CatalogoPlataformas.Length; i++)
                {
                    PlataformaLanzamiento p = CatalogoPlataformas[i].plataforma;
                    datos.EstablecerPlataformaActiva(p, p == platExcl);
                }
            }
            else
            {
                for (int i = 0; i < CatalogoPlataformas.Length; i++)
                {
                    DefinicionPlataforma def = CatalogoPlataformas[i];
                    if (anoActual < def.anoDesbloqueo && datos.EstaPlataformaActiva(def.plataforma))
                    {
                        datos.EstablecerPlataformaActiva(def.plataforma, false);
                    }
                }

                if (datos.ContarPlataformasActivas() == 0)
                {
                    datos.platPC = true;
                }
            }
        }

        // =====================================================================
        // COSTOS EN USD, SEMANAS Y RESUMEN DE LANZAMIENTO
        // =====================================================================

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

            // 1. Edición Coleccionista y sus extras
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

            // 3. Plataformas y Consolas individuales activas
            if (consolasJuego != null)
            {
                FechaCalendario fecha = fechaActual ?? consolasJuego.FechaActual;
                bool tieneExclEmp = ObtenerEmpresaExclusivaActiva(exclusividad, out string empExcl);
                string normExcl = EmpresasConsolas.NormalizarClave(empExcl);
                int totalActivas = datos.ContarPlataformasTotalesActivas(true);

                if (datos.platPC && totalActivas > 1) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.PC).costoLicenciaYPorteoUSD;
                if (datos.platIOS && (!validar || anoActual >= 2008)) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.IOSAppStore).costoLicenciaYPorteoUSD;
                if (datos.platAndroid && (!validar || anoActual >= 2008)) total += ObtenerDefinicionPlataforma(PlataformaLanzamiento.AndroidGooglePlay).costoLicenciaYPorteoUSD;

                if (datos.idsConsolasSeleccionadas != null)
                {
                    for (int i = 0; i < datos.idsConsolasSeleccionadas.Count; i++)
                    {
                        DatosConsola c = consolasJuego.ObtenerConsolaPorId(datos.idsConsolasSeleccionadas[i]);
                        if (c == null || !consolasJuego.EstaConsolaAbiertaParaLanzamiento(c.idConsola, fecha)) continue;
                        if (tieneExclEmp && (EmpresasConsolas.NormalizarClave(c.nombreEmpresa) == normExcl ||
                                             EmpresasConsolas.NormalizarClave(c.idEmpresa) == normExcl)) continue;
                        total += c.costoLicenciaUSD;
                    }
                }

                return Mathf.Round(total);
            }

            // 3b. Respaldo legacy sin ConsolasJuego
            bool tieneExcl = ObtenerPlataformaExclusivaActiva(exclusividad, out PlataformaLanzamiento platExcl, out _);
            int totalActivasLegacy = datos.ContarPlataformasActivas();

            for (int i = 0; i < CatalogoPlataformas.Length; i++)
            {
                DefinicionPlataforma def = CatalogoPlataformas[i];
                if (!datos.EstaPlataformaActiva(def.plataforma)) continue;
                if (validar && anoActual < def.anoDesbloqueo && (!tieneExcl || def.plataforma != platExcl)) continue;

                if (def.plataforma == PlataformaLanzamiento.PC)
                {
                    if (totalActivasLegacy > 1) total += def.costoLicenciaYPorteoUSD;
                    continue;
                }

                if (tieneExcl && def.plataforma == platExcl) continue;

                total += def.costoLicenciaYPorteoUSD;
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

            if (consolasJuego != null)
            {
                FechaCalendario fecha = fechaActual ?? consolasJuego.FechaActual;
                int contadas = 0;

                if (datos.platPC)
                {
                    contadas++;
                    if (contadas > 1) semanas += 1;
                }

                if (datos.idsConsolasSeleccionadas != null)
                {
                    for (int i = 0; i < datos.idsConsolasSeleccionadas.Count; i++)
                    {
                        DatosConsola c = consolasJuego.ObtenerConsolaPorId(datos.idsConsolasSeleccionadas[i]);
                        if (c == null || !consolasJuego.EstaConsolaAbiertaParaLanzamiento(c.idConsola, fecha)) continue;
                        contadas++;
                        if (contadas > 1) semanas += c.semanasPorteo;
                    }
                }

                if (datos.platIOS && (!validar || anoActual >= 2008))
                {
                    contadas++;
                    if (contadas > 1) semanas += 1;
                }
                if (datos.platAndroid && (!validar || anoActual >= 2008))
                {
                    contadas++;
                    if (contadas > 1) semanas += 1;
                }

                return semanas;
            }

            // Respaldo legacy sin ConsolasJuego
            bool tieneExcl = ObtenerPlataformaExclusivaActiva(exclusividad, out PlataformaLanzamiento platExcl, out _);
            int contadasLegacy = 0;
            for (int i = 0; i < CatalogoPlataformas.Length; i++)
            {
                DefinicionPlataforma def = CatalogoPlataformas[i];
                if (!datos.EstaPlataformaActiva(def.plataforma)) continue;
                if (validar && anoActual < def.anoDesbloqueo && (!tieneExcl || def.plataforma != platExcl)) continue;

                contadasLegacy++;
                if (contadasLegacy > 1)
                {
                    semanas += def.semanasExtraPorteo;
                }
            }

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
                precioMaximoAnoUSD = ObtenerPrecioMaximoPorAno(anoActual)
            };
            if (datos == null) return res;

            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            res.precioEfectivoUSD = datos.modeloPrecio == ModeloPrecioJuego.FreeToPlay ? 0 : datos.precioVentaUSD;

            // Formato y margen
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

            // Edición coleccionista
            if (datos.activarEdicionColeccionista)
            {
                float bono = 12f;
                if (datos.extraArtbook) bono += 6f;
                if (datos.extraBandaSonoraCD) bono += 5f;
                if (datos.extraSteelbook) bono += 8f;
                if (datos.extraFiguraColeccion) bono += 15f;
                res.bonoGananciasFansPrimerMesPorcentaje = bono;
            }

            // Marketing
            for (int i = 0; i < CatalogoMarketing.Length; i++)
            {
                DefinicionCampanaMarketing def = CatalogoMarketing[i];
                if (!datos.EstaCampanaActiva(def.tipo) || anoActual < def.anoDesbloqueo) continue;

                float hype = def.bonoHypeBase;
                if (def.tipo == TipoCampanaMarketing.RevistaPrensaEspecializada && anoActual <= 2008)
                {
                    hype += 6f;
                }
                if (def.tipo == TipoCampanaMarketing.CampanaStreamersCreadores &&
                    (gen.Contains("battle_royale") || gen.Contains("soulslike") || gen.Contains("survival")))
                {
                    hype += 10f;
                }

                res.bonoHypeMarketingPorcentaje += hype;
                res.bonoConfianzaVentas += def.bonoConfianza;
            }

            // Plataformas y consolas individuales activas
            if (consolasJuego != null)
            {
                FechaCalendario fecha = fechaActual ?? consolasJuego.FechaActual;
                if (ObtenerEmpresaExclusivaActiva(exclusividad, out string empExcl))
                {
                    res.empresaExclusivaActiva = empExcl;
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
                        DatosConsola c = consolasJuego.ObtenerConsolaPorId(datos.idsConsolasSeleccionadas[i]);
                        if (c == null || !consolasJuego.EstaConsolaAbiertaParaLanzamiento(c.idConsola, fecha)) continue;
                        activas++;
                        mult += c.cuotaMercadoBase * Mathf.Max(0.5f, c.CalcularFactorMercadoEnFecha(fecha));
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

            // Respaldo legacy sin ConsolasJuego
            if (ObtenerPlataformaExclusivaActiva(exclusividad, out PlataformaLanzamiento platExcl, out string emp))
            {
                res.empresaExclusivaActiva = emp;
                res.plataformasActivas = 1;
                res.multiplicadorMercadoTotal = ObtenerDefinicionPlataforma(platExcl).multiplicadorMercado;
            }
            else
            {
                float mult = 0f;
                int activas = 0;
                for (int i = 0; i < CatalogoPlataformas.Length; i++)
                {
                    DefinicionPlataforma def = CatalogoPlataformas[i];
                    if (datos.EstaPlataformaActiva(def.plataforma) && anoActual >= def.anoDesbloqueo)
                    {
                        activas++;
                        mult += def.multiplicadorMercado;
                    }
                }
                res.plataformasActivas = Mathf.Max(1, activas);
                res.multiplicadorMercadoTotal = Mathf.Max(1f, mult);
            }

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
