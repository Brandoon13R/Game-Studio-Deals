using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum BloqueMecanica
    {
        CombateYAccion = 0,
        MundoVehiculosYCrimen = 1,
        ProgresionYGestion = 2,
        ModosExtraYComunidad = 3
    }

    public enum EtiquetaRecomendacionMecanica
    {
        Ninguna = 0,
        Sinergia = 1,
        Esencial = 2
    }

    [Serializable]
    public struct ResumenEvaluacionMecanicas
    {
        public int esencialesTotales;
        public int esencialesActivas;
        public int esencialesFaltantes;
        public int sinergiasActivas;
        public float bonoCalidadResena;
        public float penalizacionResenaFaltantes;
        public float bonoHypePorcentaje;
        public float bonoVentasPorcentaje;
    }

    public enum TipoMecanicaSistema
    {
        // Bloque 1: Combate y Acción (11)
        CombateCuerpoACuerpo = 0,
        SistemaEsquive = 1,
        SistemaParry = 2,
        SistemaCobertura = 3,
        DisparosYBalistica = 4,
        SigiloYDistraccion = 5,
        SistemaMagia = 6,
        PoderesSobrenaturales = 7,
        SistemaCuracion = 8,

        // Bloque 2: Mundo, Vehículos y Crimen (5)
        ConduccionYRoboVehiculos = 9,
        ModificacionVehiculosTuning = 10,
        AtracosYRobos = 11,
        ExploracionMundoAbierto = 12,
        IAReactivaPoliciaNPC = 13,

        // Bloque 3: Progresión y Gestión (5)
        SistemaInventarioYLoot = 14,
        ArbolHabilidadesYNiveles = 15,
        CrafteoYFabricacion = 16,
        EconomiaYTiendasInternas = 17,
        ConstruccionBasesAsentamientos = 18,

        // Bloque 4: Modos Extra y Comunidad (3)
        MultijugadorCooperativo = 19,
        MultijugadorCompetitivo = 20,
        MinijuegosYActividades = 21,

        // Extensiones Bloque 1: Combate y Acción (valores al final para compatibilidad de guardado)
        AtaquesSilenciosos = 22,
        AgarreYNoqueo = 23
    }

    [Serializable]
    public class DefinicionMecanicaSistema
    {
        public TipoMecanicaSistema tipo;
        public BloqueMecanica bloque;
        public string nombre;
        public string descripcion;
        public float costoUSD;
        public int semanasExtra;
        public int bugsBase;

        public DefinicionMecanicaSistema(
            TipoMecanicaSistema tipo,
            BloqueMecanica bloque,
            string nombre,
            string descripcion,
            float costoUSD,
            int semanasExtra,
            int bugsBase = 2)
        {
            this.tipo = tipo;
            this.bloque = bloque;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.costoUSD = costoUSD;
            this.semanasExtra = semanasExtra;
            this.bugsBase = Mathf.Max(0, bugsBase);
        }
    }

    [Serializable]
    public class DatosMecanicasSistemasProyecto
    {
        [Header("Combate y Acción")]
        public bool combateCuerpoACuerpo = false;
        public bool sistemaEsquive = false;
        public bool sistemaParry = false;
        public bool sistemaCobertura = false;
        public bool disparosYBalistica = false;
        public bool sigiloYDistraccion = false;
        public bool ataquesSilenciosos = false;
        public bool agarreYNoqueo = false;
        public bool sistemaMagia = false;
        public bool poderesSobrenaturales = false;
        public bool sistemaCuracion = false;

        [Header("Mundo, Vehículos y Crimen")]
        public bool conduccionYRoboVehiculos = false;
        public bool modificacionVehiculosTuning = false;
        public bool atracosYRobos = false;
        public bool exploracionMundoAbierto = false;
        public bool iaReactivaPoliciaNPC = false;

        [Header("Progresión y Gestión")]
        public bool sistemaInventarioYLoot = false;
        public bool arbolHabilidadesYNiveles = false;
        public bool crafteoYFabricacion = false;
        public bool economiaYTiendasInternas = false;
        public bool construccionBasesAsentamientos = false;

        [Header("Modos Extra y Comunidad")]
        public bool multijugadorCooperativo = false;
        public bool multijugadorCompetitivo = false;
        public bool minijuegosYActividades = false;

        public bool EstaActiva(TipoMecanicaSistema tipo) => tipo switch
        {
            TipoMecanicaSistema.CombateCuerpoACuerpo => combateCuerpoACuerpo,
            TipoMecanicaSistema.SistemaEsquive => sistemaEsquive,
            TipoMecanicaSistema.SistemaParry => sistemaParry,
            TipoMecanicaSistema.SistemaCobertura => sistemaCobertura,
            TipoMecanicaSistema.DisparosYBalistica => disparosYBalistica,
            TipoMecanicaSistema.SigiloYDistraccion => sigiloYDistraccion,
            TipoMecanicaSistema.AtaquesSilenciosos => ataquesSilenciosos,
            TipoMecanicaSistema.AgarreYNoqueo => agarreYNoqueo,
            TipoMecanicaSistema.SistemaMagia => sistemaMagia,
            TipoMecanicaSistema.PoderesSobrenaturales => poderesSobrenaturales,
            TipoMecanicaSistema.SistemaCuracion => sistemaCuracion,
            TipoMecanicaSistema.ConduccionYRoboVehiculos => conduccionYRoboVehiculos,
            TipoMecanicaSistema.ModificacionVehiculosTuning => modificacionVehiculosTuning,
            TipoMecanicaSistema.AtracosYRobos => atracosYRobos,
            TipoMecanicaSistema.ExploracionMundoAbierto => exploracionMundoAbierto,
            TipoMecanicaSistema.IAReactivaPoliciaNPC => iaReactivaPoliciaNPC,
            TipoMecanicaSistema.SistemaInventarioYLoot => sistemaInventarioYLoot,
            TipoMecanicaSistema.ArbolHabilidadesYNiveles => arbolHabilidadesYNiveles,
            TipoMecanicaSistema.CrafteoYFabricacion => crafteoYFabricacion,
            TipoMecanicaSistema.EconomiaYTiendasInternas => economiaYTiendasInternas,
            TipoMecanicaSistema.ConstruccionBasesAsentamientos => construccionBasesAsentamientos,
            TipoMecanicaSistema.MultijugadorCooperativo => multijugadorCooperativo,
            TipoMecanicaSistema.MultijugadorCompetitivo => multijugadorCompetitivo,
            TipoMecanicaSistema.MinijuegosYActividades => minijuegosYActividades,
            _ => false
        };

        public void EstablecerActiva(TipoMecanicaSistema tipo, bool activa)
        {
            switch (tipo)
            {
                case TipoMecanicaSistema.CombateCuerpoACuerpo: combateCuerpoACuerpo = activa; break;
                case TipoMecanicaSistema.SistemaEsquive: sistemaEsquive = activa; break;
                case TipoMecanicaSistema.SistemaParry: sistemaParry = activa; break;
                case TipoMecanicaSistema.SistemaCobertura: sistemaCobertura = activa; break;
                case TipoMecanicaSistema.DisparosYBalistica: disparosYBalistica = activa; break;
                case TipoMecanicaSistema.SigiloYDistraccion: sigiloYDistraccion = activa; break;
                case TipoMecanicaSistema.AtaquesSilenciosos: ataquesSilenciosos = activa; break;
                case TipoMecanicaSistema.AgarreYNoqueo: agarreYNoqueo = activa; break;
                case TipoMecanicaSistema.SistemaMagia: sistemaMagia = activa; break;
                case TipoMecanicaSistema.PoderesSobrenaturales: poderesSobrenaturales = activa; break;
                case TipoMecanicaSistema.SistemaCuracion: sistemaCuracion = activa; break;
                case TipoMecanicaSistema.ConduccionYRoboVehiculos: conduccionYRoboVehiculos = activa; break;
                case TipoMecanicaSistema.ModificacionVehiculosTuning: modificacionVehiculosTuning = activa; break;
                case TipoMecanicaSistema.AtracosYRobos: atracosYRobos = activa; break;
                case TipoMecanicaSistema.ExploracionMundoAbierto: exploracionMundoAbierto = activa; break;
                case TipoMecanicaSistema.IAReactivaPoliciaNPC: iaReactivaPoliciaNPC = activa; break;
                case TipoMecanicaSistema.SistemaInventarioYLoot: sistemaInventarioYLoot = activa; break;
                case TipoMecanicaSistema.ArbolHabilidadesYNiveles: arbolHabilidadesYNiveles = activa; break;
                case TipoMecanicaSistema.CrafteoYFabricacion: crafteoYFabricacion = activa; break;
                case TipoMecanicaSistema.EconomiaYTiendasInternas: economiaYTiendasInternas = activa; break;
                case TipoMecanicaSistema.ConstruccionBasesAsentamientos: construccionBasesAsentamientos = activa; break;
                case TipoMecanicaSistema.MultijugadorCooperativo: multijugadorCooperativo = activa; break;
                case TipoMecanicaSistema.MultijugadorCompetitivo: multijugadorCompetitivo = activa; break;
                case TipoMecanicaSistema.MinijuegosYActividades: minijuegosYActividades = activa; break;
            }
        }

        public bool Alternar(TipoMecanicaSistema tipo)
        {
            bool nuevoEstado = !EstaActiva(tipo);
            EstablecerActiva(tipo, nuevoEstado);
            return nuevoEstado;
        }

        public int ContarMecanicasActivas()
        {
            int total = 0;
            for (int i = 0; i < MecanicasSistemasJuegos.CatalogoMecanicas.Length; i++)
            {
                if (EstaActiva(MecanicasSistemasJuegos.CatalogoMecanicas[i].tipo))
                {
                    total++;
                }
            }
            return total;
        }

        public int ContarActivasEnBloque(BloqueMecanica bloque)
        {
            int total = 0;
            for (int i = 0; i < MecanicasSistemasJuegos.CatalogoMecanicas.Length; i++)
            {
                DefinicionMecanicaSistema def = MecanicasSistemasJuegos.CatalogoMecanicas[i];
                if (def.bloque == bloque && EstaActiva(def.tipo))
                {
                    total++;
                }
            }
            return total;
        }

        public DatosMecanicasSistemasProyecto Clonar()
        {
            return new DatosMecanicasSistemasProyecto
            {
                combateCuerpoACuerpo = combateCuerpoACuerpo,
                sistemaEsquive = sistemaEsquive,
                sistemaParry = sistemaParry,
                sistemaCobertura = sistemaCobertura,
                disparosYBalistica = disparosYBalistica,
                sigiloYDistraccion = sigiloYDistraccion,
                ataquesSilenciosos = ataquesSilenciosos,
                agarreYNoqueo = agarreYNoqueo,
                sistemaMagia = sistemaMagia,
                poderesSobrenaturales = poderesSobrenaturales,
                sistemaCuracion = sistemaCuracion,
                conduccionYRoboVehiculos = conduccionYRoboVehiculos,
                modificacionVehiculosTuning = modificacionVehiculosTuning,
                atracosYRobos = atracosYRobos,
                exploracionMundoAbierto = exploracionMundoAbierto,
                iaReactivaPoliciaNPC = iaReactivaPoliciaNPC,
                sistemaInventarioYLoot = sistemaInventarioYLoot,
                arbolHabilidadesYNiveles = arbolHabilidadesYNiveles,
                crafteoYFabricacion = crafteoYFabricacion,
                economiaYTiendasInternas = economiaYTiendasInternas,
                construccionBasesAsentamientos = construccionBasesAsentamientos,
                multijugadorCooperativo = multijugadorCooperativo,
                multijugadorCompetitivo = multijugadorCompetitivo,
                minijuegosYActividades = minijuegosYActividades
            };
        }
    }

    /// <summary>
    /// Lógica principal de la Pestaña 5: Mecánicas y Sistemas Generales.
    /// Define las mecánicas de jugabilidad agrupadas en 4 bloques lógicos y calcula
    /// su impacto en el presupuesto (USD) y semanas de desarrollo.
    /// </summary>
    public static class MecanicasSistemasJuegos
    {
        public static readonly DefinicionMecanicaSistema[] CatalogoMecanicas =
        {
            // 1. Combate y Acción
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.CombateCuerpoACuerpo,
                BloqueMecanica.CombateYAccion,
                "Combate Cuerpo a Cuerpo (Melee)",
                "Golpes, combos y armas blancas.",
                145_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaEsquive,
                BloqueMecanica.CombateYAccion,
                "Sistema de Esquive",
                "Rodar, dash o evasión rápida.",
                95_000f, 1, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaParry,
                BloqueMecanica.CombateYAccion,
                "Sistema de Parry",
                "Bloqueo perfecto y contraataque con ventana de tiempo.",
                130_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaCobertura,
                BloqueMecanica.CombateYAccion,
                "Sistema de Cobertura",
                "Cubrirse en paredes, autos y objetos.",
                165_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.DisparosYBalistica,
                BloqueMecanica.CombateYAccion,
                "Disparos y Balística",
                "Armas de fuego, apuntado y retroceso.",
                210_000f, 1, 4),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SigiloYDistraccion,
                BloqueMecanica.CombateYAccion,
                "Sigilo y Distracción",
                "Ocultarse en sombras, evadir detección y distraer enemigos con ruido u objetos.",
                165_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.AtaquesSilenciosos,
                BloqueMecanica.CombateYAccion,
                "Ataques Silenciosos (Sigilo)",
                "Ejecuciones y bajas letales silenciosas desde las sombras o por la espalda.",
                155_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.AgarreYNoqueo,
                BloqueMecanica.CombateYAccion,
                "Agarre y Noqueo",
                "Agarrar, inmovilizar o noquear enemigos de forma táctica y no letal.",
                140_000f, 1, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaMagia,
                BloqueMecanica.CombateYAccion,
                "Sistema de Magia",
                "Hechizos, maná y encantamientos (ideal para Fantasía / RPG).",
                240_000f, 1, 4),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.PoderesSobrenaturales,
                BloqueMecanica.CombateYAccion,
                "Poderes Sobrenaturales / Habilidades Especiales",
                "Superpoderes, implantes o habilidades definitivas (Sci-Fi, Cyberpunk o Acción).",
                270_000f, 1, 5),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaCuracion,
                BloqueMecanica.CombateYAccion,
                "Sistema de Curación",
                "Botiquines, pociones, fogatas o regeneración.",
                85_000f, 1, 1),

            // 2. Mundo, Vehículos y Crimen
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ConduccionYRoboVehiculos,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Conducción y Robo de Vehículos",
                "Manejar autos, motos, barcos o aeronaves.",
                390_000f, 1, 5),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ModificacionVehiculosTuning,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Modificación de Vehículos (Tuning)",
                "Personalizar motores, pintura, blindaje o estética.",
                270_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.AtracosYRobos,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Atracos y Robos",
                "Planear y ejecutar robos a bancos, tiendas o convoyes.",
                360_000f, 1, 4),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ExploracionMundoAbierto,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Exploración de Mundo Abierto",
                "Mapa libre con puntos de interés y viaje rápido.",
                630_000f, 2, 7),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.IAReactivaPoliciaNPC,
                BloqueMecanica.MundoVehiculosYCrimen,
                "IA Reactiva (Policía / Rutinas NPC)",
                "Sistema de búsqueda policial y ciudadanos con vida propia.",
                480_000f, 2, 6),

            // 3. Progresión y Gestión
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaInventarioYLoot,
                BloqueMecanica.ProgresionYGestion,
                "Sistema de Inventario y Loot",
                "Mochila, equipamiento, peso y recolección de objetos.",
                220_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ArbolHabilidadesYNiveles,
                BloqueMecanica.ProgresionYGestion,
                "Árbol de Habilidades y Niveles",
                "Ganar experiencia y desbloquear mejoras para el personaje.",
                255_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.CrafteoYFabricacion,
                BloqueMecanica.ProgresionYGestion,
                "Crafteo y Fabricación",
                "Recolectar materiales para crear armas, armaduras o consumibles.",
                250_000f, 1, 3),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.EconomiaYTiendasInternas,
                BloqueMecanica.ProgresionYGestion,
                "Economía y Tiendas Internas",
                "Comprar propiedades, equipo o comerciar con NPCs.",
                200_000f, 1, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ConstruccionBasesAsentamientos,
                BloqueMecanica.ProgresionYGestion,
                "Construcción de Bases / Asentamientos",
                "Edificar refugios o gestionar tu propio territorio.",
                435_000f, 2, 6),

            // 4. Modos Extra y Comunidad
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MultijugadorCooperativo,
                BloqueMecanica.ModosExtraYComunidad,
                "Multijugador Cooperativo (Co-op)",
                "Jugar la campaña o misiones con amigos.",
                680_000f, 2, 8),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MultijugadorCompetitivo,
                BloqueMecanica.ModosExtraYComunidad,
                "Multijugador Competitivo (PvP / Battle Royale)",
                "Partidas contra otros jugadores.",
                870_000f, 3, 11),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MinijuegosYActividades,
                BloqueMecanica.ModosExtraYComunidad,
                "Minijuegos y Actividades",
                "Póker, pesca, carreras callejeras o arcades dentro del juego.",
                285_000f, 1, 3)
        };

        /// <summary>
        /// Suma la carga base de bugs aportada por todas las mecánicas activas del proyecto.
        /// </summary>
        public static int CalcularBugsBaseMecanicas(DatosMecanicasSistemasProyecto datos)
        {
            if (datos == null) return 0;
            int total = 0;
            for (int i = 0; i < CatalogoMecanicas.Length; i++)
            {
                DefinicionMecanicaSistema def = CatalogoMecanicas[i];
                if (datos.EstaActiva(def.tipo))
                {
                    total += def.bugsBase;
                }
            }
            return total;
        }

        public static string ObtenerNombreBloque(BloqueMecanica bloque) => bloque switch
        {
            BloqueMecanica.MundoVehiculosYCrimen => "MUNDO, VEHÍCULOS Y CRIMEN",
            BloqueMecanica.ProgresionYGestion => "PROGRESIÓN Y GESTIÓN",
            BloqueMecanica.ModosExtraYComunidad => "MODOS EXTRA Y COMUNIDAD",
            _ => "COMBATE Y ACCIÓN"
        };

        public static int ContarMecanicasEnBloque(BloqueMecanica bloque)
        {
            int count = 0;
            for (int i = 0; i < CatalogoMecanicas.Length; i++)
            {
                if (CatalogoMecanicas[i].bloque == bloque) count++;
            }
            return count;
        }

        public static float CalcularCostoMecanicasUSD(DatosMecanicasSistemasProyecto datos)
        {
            if (datos == null) return 0f;
            float total = 0f;
            for (int i = 0; i < CatalogoMecanicas.Length; i++)
            {
                DefinicionMecanicaSistema def = CatalogoMecanicas[i];
                if (datos.EstaActiva(def.tipo))
                {
                    total += def.costoUSD;
                }
            }
            return Mathf.Round(total);
        }

        public static int CalcularSemanasMecanicas(DatosMecanicasSistemasProyecto datos)
        {
            if (datos == null) return 0;
            int semanas = 0;
            for (int i = 0; i < CatalogoMecanicas.Length; i++)
            {
                DefinicionMecanicaSistema def = CatalogoMecanicas[i];
                if (datos.EstaActiva(def.tipo))
                {
                    semanas += def.semanasExtra;
                }
            }
            return semanas;
        }

        // =====================================================================
        // SISTEMA DE ETIQUETAS AUTOMÁTICAS (ESENCIAL / + SINERGIA / LIBRE)
        // =====================================================================

        public static EtiquetaRecomendacionMecanica EvaluarRecomendacionMecanica(
            TipoMecanicaSistema tipo,
            string idGenero,
            string idTematica)
        {
            string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
            string tem = (idTematica ?? string.Empty).Trim().ToLowerInvariant();

            bool esUrbanoCrimen = tem.Contains("pandillas") || tem.Contains("mafia") ||
                                  tem.Contains("carreras_callejeras") || tem.Contains("espionaje") ||
                                  tem.Contains("accion_cyber") || tem.Contains("guerra_moderna");
            bool esFantasiaMagia = tem.Contains("fantasia") || tem.Contains("magia");
            bool esSciFiSuper = tem.Contains("cyber") || tem.Contains("espacial") ||
                                tem.Contains("mechas") || tem.Contains("superheroes");
            bool esSigiloTem = tem.Contains("espionaje") || tem.Contains("ninjas");
            bool esCarrerasTem = tem.Contains("carreras") || tem.Contains("automovilismo");

            EtiquetaRecomendacionMecanica resultado = EtiquetaRecomendacionMecanica.Ninguna;

            void Marcar(EtiquetaRecomendacionMecanica nivel)
            {
                if ((int)nivel > (int)resultado) resultado = nivel;
            }

            // 1. Soulslike (ej. Soulslike + Fantasía Oscura)
            if (gen.Contains("soulslike"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.CombateCuerpoACuerpo:
                    case TipoMecanicaSistema.SistemaEsquive:
                    case TipoMecanicaSistema.SistemaParry:
                    case TipoMecanicaSistema.SistemaCuracion:
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaMagia:
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                    case TipoMecanicaSistema.CrafteoYFabricacion:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 2. Mundo Abierto / Sandbox (estilo GTA si es urbano/crimen)
            if (gen.Contains("mundo_abierto"))
            {
                if (tipo == TipoMecanicaSistema.ExploracionMundoAbierto)
                    Marcar(EtiquetaRecomendacionMecanica.Esencial);

                if (esUrbanoCrimen)
                {
                    switch (tipo)
                    {
                        case TipoMecanicaSistema.ConduccionYRoboVehiculos:
                        case TipoMecanicaSistema.DisparosYBalistica:
                            Marcar(EtiquetaRecomendacionMecanica.Esencial);
                            break;
                        case TipoMecanicaSistema.SistemaCobertura:
                        case TipoMecanicaSistema.AtracosYRobos:
                        case TipoMecanicaSistema.IAReactivaPoliciaNPC:
                        case TipoMecanicaSistema.ModificacionVehiculosTuning:
                        case TipoMecanicaSistema.EconomiaYTiendasInternas:
                        case TipoMecanicaSistema.MinijuegosYActividades:
                        case TipoMecanicaSistema.MultijugadorCooperativo:
                            Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                            break;
                    }
                }
                else
                {
                    switch (tipo)
                    {
                        case TipoMecanicaSistema.SistemaInventarioYLoot:
                        case TipoMecanicaSistema.EconomiaYTiendasInternas:
                        case TipoMecanicaSistema.MinijuegosYActividades:
                        case TipoMecanicaSistema.IAReactivaPoliciaNPC:
                        case TipoMecanicaSistema.ConduccionYRoboVehiculos:
                        case TipoMecanicaSistema.SistemaCuracion:
                            Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                            break;
                    }
                }
            }

            // 3. Battle Royale
            if (gen.Contains("battle_royale"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.DisparosYBalistica:
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaCobertura:
                    case TipoMecanicaSistema.ConduccionYRoboVehiculos:
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 4. Shooters (FPS, TPS, Extraction Shooter)
            if (gen == "fps" || gen == "tps" || gen.Contains("extraction_shooter"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.DisparosYBalistica:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                        Marcar(gen.Contains("extraction_shooter")
                            ? EtiquetaRecomendacionMecanica.Esencial
                            : EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                    case TipoMecanicaSistema.SistemaCobertura:
                    case TipoMecanicaSistema.ConduccionYRoboVehiculos:
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                    case TipoMecanicaSistema.SigiloYDistraccion:
                    case TipoMecanicaSistema.AtaquesSilenciosos:
                    case TipoMecanicaSistema.AgarreYNoqueo:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 5. Carreras / Conducción
            if (gen.Contains("carreras") || esCarrerasTem)
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.ConduccionYRoboVehiculos:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.ModificacionVehiculosTuning:
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.MinijuegosYActividades:
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 6. RPG (ARPG / Por Turnos)
            if (gen == "arpg" || gen.Contains("rpg_turnos"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.CombateCuerpoACuerpo:
                        Marcar(gen == "arpg" ? EtiquetaRecomendacionMecanica.Esencial : EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                    case TipoMecanicaSistema.SistemaMagia:
                    case TipoMecanicaSistema.CrafteoYFabricacion:
                    case TipoMecanicaSistema.EconomiaYTiendasInternas:
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                    case TipoMecanicaSistema.SistemaEsquive:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 7. MMORPG
            if (gen.Contains("mmorpg"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                    case TipoMecanicaSistema.EconomiaYTiendasInternas:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaMagia:
                    case TipoMecanicaSistema.CrafteoYFabricacion:
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 8. MOBA
            if (gen.Contains("moba"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.PoderesSobrenaturales:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                    case TipoMecanicaSistema.SistemaCuracion:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 9. Sigilo / Infiltración
            if (gen.Contains("sigilo"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.SigiloYDistraccion:
                    case TipoMecanicaSistema.SistemaCobertura:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.AtaquesSilenciosos:
                    case TipoMecanicaSistema.AgarreYNoqueo:
                    case TipoMecanicaSistema.SistemaCuracion:
                    case TipoMecanicaSistema.IAReactivaPoliciaNPC:
                    case TipoMecanicaSistema.AtracosYRobos:
                    case TipoMecanicaSistema.DisparosYBalistica:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 10. Hack and Slash
            if (gen.Contains("hack_and_slash"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.CombateCuerpoACuerpo:
                    case TipoMecanicaSistema.SistemaEsquive:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaParry:
                    case TipoMecanicaSistema.PoderesSobrenaturales:
                    case TipoMecanicaSistema.SistemaMagia:
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 11. Acción y Aventura
            if (gen.Contains("accion_aventura"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.CombateCuerpoACuerpo:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SistemaEsquive:
                    case TipoMecanicaSistema.SigiloYDistraccion:
                    case TipoMecanicaSistema.AtaquesSilenciosos:
                    case TipoMecanicaSistema.AgarreYNoqueo:
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.SistemaParry:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 12. Survival Horror & Survival Crafting
            if (gen.Contains("survival_horror"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.SistemaCuracion:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.SigiloYDistraccion:
                    case TipoMecanicaSistema.AtaquesSilenciosos:
                    case TipoMecanicaSistema.AgarreYNoqueo:
                    case TipoMecanicaSistema.DisparosYBalistica:
                    case TipoMecanicaSistema.CrafteoYFabricacion:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }
            if (gen.Contains("survival_crafting"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.CrafteoYFabricacion:
                    case TipoMecanicaSistema.SistemaInventarioYLoot:
                    case TipoMecanicaSistema.ConstruccionBasesAsentamientos:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.ExploracionMundoAbierto:
                    case TipoMecanicaSistema.SistemaCuracion:
                    case TipoMecanicaSistema.MultijugadorCooperativo:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 13. Lucha 1v1
            if (gen.Contains("lucha"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.CombateCuerpoACuerpo:
                    case TipoMecanicaSistema.SistemaParry:
                    case TipoMecanicaSistema.SistemaEsquive:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.AgarreYNoqueo:
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.PoderesSobrenaturales:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }

            // 14. Estrategia, Gestión y Simulación
            if (gen == "rts" || gen.Contains("estrategia"))
            {
                switch (tipo)
                {
                    case TipoMecanicaSistema.ConstruccionBasesAsentamientos:
                    case TipoMecanicaSistema.EconomiaYTiendasInternas:
                        Marcar(EtiquetaRecomendacionMecanica.Esencial);
                        break;
                    case TipoMecanicaSistema.MultijugadorCompetitivo:
                    case TipoMecanicaSistema.ArbolHabilidadesYNiveles:
                        Marcar(EtiquetaRecomendacionMecanica.Sinergia);
                        break;
                }
            }
            if (gen.Contains("tycoon") || gen.Contains("simulador_vida"))
            {
                if (tipo == TipoMecanicaSistema.EconomiaYTiendasInternas)
                    Marcar(EtiquetaRecomendacionMecanica.Esencial);
                if (gen.Contains("tycoon") && tipo == TipoMecanicaSistema.ConstruccionBasesAsentamientos)
                    Marcar(EtiquetaRecomendacionMecanica.Esencial);
                if (tipo == TipoMecanicaSistema.MinijuegosYActividades || tipo == TipoMecanicaSistema.IAReactivaPoliciaNPC)
                    Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            }

            // 15. Deportes y Plataformas
            if (gen.Contains("deport"))
            {
                if (tipo == TipoMecanicaSistema.MultijugadorCompetitivo) Marcar(EtiquetaRecomendacionMecanica.Esencial);
                if (tipo == TipoMecanicaSistema.MultijugadorCooperativo || tipo == TipoMecanicaSistema.MinijuegosYActividades || tipo == TipoMecanicaSistema.EconomiaYTiendasInternas)
                    Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            }
            if (gen.Contains("plataforma"))
            {
                if (tipo == TipoMecanicaSistema.SistemaEsquive) Marcar(EtiquetaRecomendacionMecanica.Esencial);
                if (tipo == TipoMecanicaSistema.CombateCuerpoACuerpo || tipo == TipoMecanicaSistema.MinijuegosYActividades || tipo == TipoMecanicaSistema.PoderesSobrenaturales)
                    Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            }

            // Sinergias transversales por Temática
            if (esFantasiaMagia && tipo == TipoMecanicaSistema.SistemaMagia)
                Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            if (esSciFiSuper && tipo == TipoMecanicaSistema.PoderesSobrenaturales)
                Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            if ((tem.Contains("pandillas") || tem.Contains("mafia")) &&
                (tipo == TipoMecanicaSistema.AtracosYRobos || tipo == TipoMecanicaSistema.IAReactivaPoliciaNPC))
                Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            if (esSigiloTem &&
                (tipo == TipoMecanicaSistema.SigiloYDistraccion ||
                 tipo == TipoMecanicaSistema.AtaquesSilenciosos ||
                 tipo == TipoMecanicaSistema.AgarreYNoqueo))
                Marcar(EtiquetaRecomendacionMecanica.Sinergia);
            if (tem.Contains("construccion_ciudades") && tipo == TipoMecanicaSistema.ConstruccionBasesAsentamientos)
                Marcar(EtiquetaRecomendacionMecanica.Esencial);

            return resultado;
        }

        public static ResumenEvaluacionMecanicas EvaluarProyectoMecanicas(
            DatosMecanicasSistemasProyecto datos,
            string idGenero,
            string idTematica)
        {
            ResumenEvaluacionMecanicas res = new ResumenEvaluacionMecanicas();
            DatosMecanicasSistemasProyecto actual = datos ?? new DatosMecanicasSistemasProyecto();

            for (int i = 0; i < CatalogoMecanicas.Length; i++)
            {
                TipoMecanicaSistema tipo = CatalogoMecanicas[i].tipo;
                EtiquetaRecomendacionMecanica etiqueta = EvaluarRecomendacionMecanica(tipo, idGenero, idTematica);
                bool activa = actual.EstaActiva(tipo);

                if (etiqueta == EtiquetaRecomendacionMecanica.Esencial)
                {
                    res.esencialesTotales++;
                    if (activa)
                    {
                        res.esencialesActivas++;
                        res.bonoCalidadResena += 3f;
                        res.bonoVentasPorcentaje += 4f;
                    }
                    else
                    {
                        res.esencialesFaltantes++;
                        res.penalizacionResenaFaltantes += 7f;
                    }
                }
                else if (etiqueta == EtiquetaRecomendacionMecanica.Sinergia && activa)
                {
                    res.sinergiasActivas++;
                    res.bonoCalidadResena += 1.5f;
                    res.bonoHypePorcentaje += 3f;
                }
            }

            return res;
        }
    }
}
