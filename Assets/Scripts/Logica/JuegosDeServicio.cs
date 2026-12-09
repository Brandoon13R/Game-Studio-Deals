using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum TipoOpcionServicio
    {
        SuscripcionMensual = 0,
        TiendaSkinsPersonajes = 1,
        TiendaSkinsArmasVehiculos = 2,
        SistemaGacha = 3,
        PaseBatallaTemporadas = 4,
        EventosTemporalesModosLimitados = 5
    }

    [Serializable]
    public class DefinicionOpcionServicio
    {
        public TipoOpcionServicio tipo;
        public string nombre;
        public string descripcion;
        public int anoDesbloqueo;
        public float costoImplementacionUSD;
        public int semanasExtra;
        public float costoMantenimientoMensualUSD;

        public DefinicionOpcionServicio(
            TipoOpcionServicio tipo,
            string nombre,
            string descripcion,
            int anoDesbloqueo,
            float costoImplementacionUSD,
            int semanasExtra,
            float costoMantenimientoMensualUSD)
        {
            this.tipo = tipo;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.anoDesbloqueo = anoDesbloqueo;
            this.costoImplementacionUSD = costoImplementacionUSD;
            this.semanasExtra = semanasExtra;
            this.costoMantenimientoMensualUSD = costoMantenimientoMensualUSD;
        }
    }

    [Serializable]
    public class DatosJuegoComoServicioProyecto
    {
        [Header("Activación Principal (Live Service)")]
        public bool activarJuegoComoServicio = false;

        [Header("Opciones Acumulables de Monetización y Retención")]
        public bool suscripcionMensual = false;
        public bool tiendaSkinsPersonajes = false;
        public bool tiendaSkinsArmasVehiculos = false;
        public bool sistemaGacha = false;
        public bool paseBatallaTemporadas = false;
        public bool eventosTemporalesModosLimitados = false;

        public bool EstaActiva(TipoOpcionServicio tipo) => tipo switch
        {
            TipoOpcionServicio.SuscripcionMensual => suscripcionMensual,
            TipoOpcionServicio.TiendaSkinsPersonajes => tiendaSkinsPersonajes,
            TipoOpcionServicio.TiendaSkinsArmasVehiculos => tiendaSkinsArmasVehiculos,
            TipoOpcionServicio.SistemaGacha => sistemaGacha,
            TipoOpcionServicio.PaseBatallaTemporadas => paseBatallaTemporadas,
            TipoOpcionServicio.EventosTemporalesModosLimitados => eventosTemporalesModosLimitados,
            _ => false
        };

        public void EstablecerActiva(TipoOpcionServicio tipo, bool activa)
        {
            switch (tipo)
            {
                case TipoOpcionServicio.SuscripcionMensual: suscripcionMensual = activa; break;
                case TipoOpcionServicio.TiendaSkinsPersonajes: tiendaSkinsPersonajes = activa; break;
                case TipoOpcionServicio.TiendaSkinsArmasVehiculos: tiendaSkinsArmasVehiculos = activa; break;
                case TipoOpcionServicio.SistemaGacha: sistemaGacha = activa; break;
                case TipoOpcionServicio.PaseBatallaTemporadas: paseBatallaTemporadas = activa; break;
                case TipoOpcionServicio.EventosTemporalesModosLimitados: eventosTemporalesModosLimitados = activa; break;
            }
        }

        public bool Alternar(TipoOpcionServicio tipo)
        {
            bool nuevoEstado = !EstaActiva(tipo);
            EstablecerActiva(tipo, nuevoEstado);
            return nuevoEstado;
        }

        public int ContarOpcionesActivas()
        {
            if (!activarJuegoComoServicio) return 0;
            int total = 0;
            for (int i = 0; i < JuegosDeServicio.CatalogoOpciones.Length; i++)
            {
                if (EstaActiva(JuegosDeServicio.CatalogoOpciones[i].tipo))
                {
                    total++;
                }
            }
            return total;
        }

        public DatosJuegoComoServicioProyecto Clonar()
        {
            return new DatosJuegoComoServicioProyecto
            {
                activarJuegoComoServicio = activarJuegoComoServicio,
                suscripcionMensual = suscripcionMensual,
                tiendaSkinsPersonajes = tiendaSkinsPersonajes,
                tiendaSkinsArmasVehiculos = tiendaSkinsArmasVehiculos,
                sistemaGacha = sistemaGacha,
                paseBatallaTemporadas = paseBatallaTemporadas,
                eventosTemporalesModosLimitados = eventosTemporalesModosLimitados
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Sub-pestaña 2: Juego como Servicio (Live Service).
    /// Controla la activación del modelo Live Service, las 6 opciones acumulables con sus años
    /// históricos de disponibilidad (2000–2017) y su impacto en costos, mantenimiento y semanas.
    /// </summary>
    public static class JuegosDeServicio
    {
        public const float CostoBaseInfraestructuraServicioUSD = 375_000f;
        public const int SemanasBaseInfraestructuraServicio = 1; // Antes 2 -> ahora 1
        public const float MantenimientoBaseMensualUSD = 52_000f;

        public const string DescripcionPrincipalLiveService =
            "Genera ingresos mensuales recurrentes, pero exigirá lanzar actualizaciones periódicas desde el Paso 0 para evitar que caiga la base de jugadores.";

        public static readonly DefinicionOpcionServicio[] CatalogoOpciones =
        {
            new DefinicionOpcionServicio(
                TipoOpcionServicio.SuscripcionMensual,
                "Suscripción Mensual",
                "Ingreso mensual muy estable y predecible. Con contenido constante mantiene buena aceptación.",
                anoDesbloqueo: 2000,
                costoImplementacionUSD: 270_000f,
                semanasExtra: 1,
                costoMantenimientoMensualUSD: 38_000f),

            new DefinicionOpcionServicio(
                TipoOpcionServicio.TiendaSkinsPersonajes,
                "Tienda de Skins de Personajes",
                "Ingreso mensual medio puramente cosmético. No afecta la reputación y tiene alta aceptación.",
                anoDesbloqueo: 2006,
                costoImplementacionUSD: 240_000f,
                semanasExtra: 1,
                costoMantenimientoMensualUSD: 30_000f),

            new DefinicionOpcionServicio(
                TipoOpcionServicio.TiendaSkinsArmasVehiculos,
                "Tienda de Skins de Armas y Vehículos",
                "Muy rentable en Shooters, Battle Royale y Carreras. Alta aceptación y gran complemento del Pase.",
                anoDesbloqueo: 2008,
                costoImplementacionUSD: 285_000f,
                semanasExtra: 1,
                costoMantenimientoMensualUSD: 33_000f),

            new DefinicionOpcionServicio(
                TipoOpcionServicio.SistemaGacha,
                "Sistema Gacha de Personajes y Armas",
                "Ingreso mensual masivo si triunfa. Exige nuevos personajes cada parche; riesgo de reputación si se abusa.",
                anoDesbloqueo: 2012,
                costoImplementacionUSD: 480_000f,
                semanasExtra: 2,
                costoMantenimientoMensualUSD: 68_000f),

            new DefinicionOpcionServicio(
                TipoOpcionServicio.PaseBatallaTemporadas,
                "Pase de Batalla por Temporadas",
                "Ingreso alto que mantiene activos a los jugadores más tiempo. Requiere nueva temporada cada 2-3 meses.",
                anoDesbloqueo: 2017,
                costoImplementacionUSD: 390_000f,
                semanasExtra: 1,
                costoMantenimientoMensualUSD: 52_000f),

            new DefinicionOpcionServicio(
                TipoOpcionServicio.EventosTemporalesModosLimitados,
                "Eventos Temporales y Modos Limitados",
                "No cobra directo, pero frena la caída de jugadores y sube el Hype. Aumenta un poco el mantenimiento mensual.",
                anoDesbloqueo: 2004,
                costoImplementacionUSD: 210_000f,
                semanasExtra: 1,
                costoMantenimientoMensualUSD: 45_000f)
        };

        public static DefinicionOpcionServicio ObtenerDefinicion(TipoOpcionServicio tipo)
        {
            for (int i = 0; i < CatalogoOpciones.Length; i++)
            {
                if (CatalogoOpciones[i].tipo == tipo) return CatalogoOpciones[i];
            }
            return CatalogoOpciones[0];
        }

        public static int ObtenerAnoDesbloqueo(TipoOpcionServicio tipo)
        {
            return ObtenerDefinicion(tipo).anoDesbloqueo;
        }

        public static bool EstaDisponibleEnAno(TipoOpcionServicio tipo, int anoActual)
        {
            return anoActual >= ObtenerAnoDesbloqueo(tipo);
        }

        public static void AplicarRestricciones(DatosJuegoComoServicioProyecto datos, int anoActual)
        {
            if (datos == null) return;

            for (int i = 0; i < CatalogoOpciones.Length; i++)
            {
                DefinicionOpcionServicio def = CatalogoOpciones[i];
                if (anoActual < def.anoDesbloqueo && datos.EstaActiva(def.tipo))
                {
                    datos.EstablecerActiva(def.tipo, false);
                }
            }
        }

        public static float CalcularCostoServicioUSD(DatosJuegoComoServicioProyecto datos, int anoActual = -1)
        {
            if (datos == null || !datos.activarJuegoComoServicio) return 0f;
            bool validarAno = anoActual >= 2000;

            float total = CostoBaseInfraestructuraServicioUSD;
            for (int i = 0; i < CatalogoOpciones.Length; i++)
            {
                DefinicionOpcionServicio def = CatalogoOpciones[i];
                if (datos.EstaActiva(def.tipo) && (!validarAno || anoActual >= def.anoDesbloqueo))
                {
                    total += def.costoImplementacionUSD;
                }
            }
            return Mathf.Round(total);
        }

        public static int CalcularSemanasServicio(DatosJuegoComoServicioProyecto datos, int anoActual = -1)
        {
            if (datos == null || !datos.activarJuegoComoServicio) return 0;
            bool validarAno = anoActual >= 2000;

            int semanas = SemanasBaseInfraestructuraServicio;
            for (int i = 0; i < CatalogoOpciones.Length; i++)
            {
                DefinicionOpcionServicio def = CatalogoOpciones[i];
                if (datos.EstaActiva(def.tipo) && (!validarAno || anoActual >= def.anoDesbloqueo))
                {
                    semanas += def.semanasExtra;
                }
            }
            return semanas;
        }

        public static float CalcularMantenimientoMensualUSD(DatosJuegoComoServicioProyecto datos, int anoActual = -1)
        {
            if (datos == null || !datos.activarJuegoComoServicio) return 0f;
            bool validarAno = anoActual >= 2000;

            float mensual = MantenimientoBaseMensualUSD;
            for (int i = 0; i < CatalogoOpciones.Length; i++)
            {
                DefinicionOpcionServicio def = CatalogoOpciones[i];
                if (datos.EstaActiva(def.tipo) && (!validarAno || anoActual >= def.anoDesbloqueo))
                {
                    mensual += def.costoMantenimientoMensualUSD;
                }
            }
            return Mathf.Round(mensual);
        }

        /// <summary>
        /// Evalúa si una opción de Juego como Servicio (Sub-pestaña 2) tiene etiqueta de
        /// recomendación (+ SINERGIA / ESENCIAL) según el género y temática del proyecto.
        /// </summary>
        public static EtiquetaRecomendacionMecanica EvaluarRecomendacionServicio(
            TipoOpcionServicio tipo,
            string idGenero,
            string idTematica)
        {
            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            string tem = (idTematica ?? string.Empty).Trim().ToLowerInvariant();

            // Battle Royale y Shooters: Pase de Batalla, Skins de Personajes/Armas y Eventos
            if (gen.Contains("battle_royale") || gen == "fps" || gen == "tps" || gen.Contains("extraction_shooter"))
            {
                if (tipo == TipoOpcionServicio.PaseBatallaTemporadas ||
                    tipo == TipoOpcionServicio.TiendaSkinsPersonajes ||
                    tipo == TipoOpcionServicio.TiendaSkinsArmasVehiculos ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            // MMORPG: Suscripción Mensual, Skins de Personajes y Eventos
            if (gen.Contains("mmorpg"))
            {
                if (tipo == TipoOpcionServicio.SuscripcionMensual ||
                    tipo == TipoOpcionServicio.TiendaSkinsPersonajes ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados ||
                    tipo == TipoOpcionServicio.PaseBatallaTemporadas)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            // MOBA: Skins de Personajes, Pase de Batalla y Eventos
            if (gen.Contains("moba"))
            {
                if (tipo == TipoOpcionServicio.TiendaSkinsPersonajes ||
                    tipo == TipoOpcionServicio.PaseBatallaTemporadas ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            // Carreras: Skins de Armas/Vehículos, Pase de Batalla y Eventos
            if (gen.Contains("carreras") || tem.Contains("carreras") || tem.Contains("automovilismo"))
            {
                if (tipo == TipoOpcionServicio.TiendaSkinsArmasVehiculos ||
                    tipo == TipoOpcionServicio.PaseBatallaTemporadas ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            // Deportes / ARPG / RPG con Gacha o Pase
            if (gen.Contains("deport"))
            {
                if (tipo == TipoOpcionServicio.SistemaGacha ||
                    tipo == TipoOpcionServicio.PaseBatallaTemporadas ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            if ((gen == "arpg" || gen.Contains("rpg_turnos")) &&
                (tipo == TipoOpcionServicio.SistemaGacha || tipo == TipoOpcionServicio.TiendaSkinsPersonajes || tipo == TipoOpcionServicio.EventosTemporalesModosLimitados))
            {
                return EtiquetaRecomendacionMecanica.Sinergia;
            }

            // Mundo Abierto Urbano (estilo GTA Online)
            if (gen.Contains("mundo_abierto") && (tem.Contains("pandillas") || tem.Contains("mafia") || tem.Contains("accion_cyber")))
            {
                if (tipo == TipoOpcionServicio.TiendaSkinsArmasVehiculos ||
                    tipo == TipoOpcionServicio.TiendaSkinsPersonajes ||
                    tipo == TipoOpcionServicio.EventosTemporalesModosLimitados)
                {
                    return EtiquetaRecomendacionMecanica.Sinergia;
                }
            }

            return EtiquetaRecomendacionMecanica.Ninguna;
        }
    }
}
