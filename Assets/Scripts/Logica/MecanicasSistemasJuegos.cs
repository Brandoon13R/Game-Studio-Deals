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

    public enum TipoMecanicaSistema
    {
        // Bloque 1: Combate y Acción (9)
        CombateCuerpoACuerpo = 0,
        SistemaEsquive = 1,
        SistemaParry = 2,
        SistemaCobertura = 3,
        DisparosYBalistica = 4,
        SigiloYAsesinatos = 5,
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
        MinijuegosYActividades = 21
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

        public DefinicionMecanicaSistema(
            TipoMecanicaSistema tipo,
            BloqueMecanica bloque,
            string nombre,
            string descripcion,
            float costoUSD,
            int semanasExtra)
        {
            this.tipo = tipo;
            this.bloque = bloque;
            this.nombre = nombre;
            this.descripcion = descripcion;
            this.costoUSD = costoUSD;
            this.semanasExtra = semanasExtra;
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
        public bool sigiloYAsesinatos = false;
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
            TipoMecanicaSistema.SigiloYAsesinatos => sigiloYAsesinatos,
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
                case TipoMecanicaSistema.SigiloYAsesinatos: sigiloYAsesinatos = activa; break;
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
                sigiloYAsesinatos = sigiloYAsesinatos,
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
                95_000f, 1),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaEsquive,
                BloqueMecanica.CombateYAccion,
                "Sistema de Esquive",
                "Rodar, dash o evasión rápida.",
                65_000f, 1),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaParry,
                BloqueMecanica.CombateYAccion,
                "Sistema de Parry",
                "Bloqueo perfecto y contraataque con ventana de tiempo.",
                85_000f, 1),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaCobertura,
                BloqueMecanica.CombateYAccion,
                "Sistema de Cobertura",
                "Cubrirse en paredes, autos y objetos.",
                110_000f, 1),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.DisparosYBalistica,
                BloqueMecanica.CombateYAccion,
                "Disparos y Balística",
                "Armas de fuego, apuntado y retroceso.",
                140_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SigiloYAsesinatos,
                BloqueMecanica.CombateYAccion,
                "Sigilo y Asesinatos",
                "Ocultarse, distraer enemigos y ataques silenciosos.",
                150_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaMagia,
                BloqueMecanica.CombateYAccion,
                "Sistema de Magia",
                "Hechizos, maná y encantamientos (ideal para Fantasía / RPG).",
                160_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.PoderesSobrenaturales,
                BloqueMecanica.CombateYAccion,
                "Poderes Sobrenaturales / Habilidades Especiales",
                "Superpoderes, implantes o habilidades definitivas (Sci-Fi, Cyberpunk o Acción).",
                180_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaCuracion,
                BloqueMecanica.CombateYAccion,
                "Sistema de Curación",
                "Botiquines, pociones, fogatas o regeneración.",
                55_000f, 1),

            // 2. Mundo, Vehículos y Crimen
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ConduccionYRoboVehiculos,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Conducción y Robo de Vehículos",
                "Manejar autos, motos, barcos o aeronaves.",
                260_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ModificacionVehiculosTuning,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Modificación de Vehículos (Tuning)",
                "Personalizar motores, pintura, blindaje o estética.",
                180_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.AtracosYRobos,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Atracos y Robos",
                "Planear y ejecutar robos a bancos, tiendas o convoyes.",
                240_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ExploracionMundoAbierto,
                BloqueMecanica.MundoVehiculosYCrimen,
                "Exploración de Mundo Abierto",
                "Mapa libre con puntos de interés y viaje rápido.",
                420_000f, 4),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.IAReactivaPoliciaNPC,
                BloqueMecanica.MundoVehiculosYCrimen,
                "IA Reactiva (Policía / Rutinas NPC)",
                "Sistema de búsqueda policial y ciudadanos con vida propia.",
                320_000f, 3),

            // 3. Progresión y Gestión
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.SistemaInventarioYLoot,
                BloqueMecanica.ProgresionYGestion,
                "Sistema de Inventario y Loot",
                "Mochila, equipamiento, peso y recolección de objetos.",
                145_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ArbolHabilidadesYNiveles,
                BloqueMecanica.ProgresionYGestion,
                "Árbol de Habilidades y Niveles",
                "Ganar experiencia y desbloquear mejoras para el personaje.",
                170_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.CrafteoYFabricacion,
                BloqueMecanica.ProgresionYGestion,
                "Crafteo y Fabricación",
                "Recolectar materiales para crear armas, armaduras o consumibles.",
                165_000f, 2),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.EconomiaYTiendasInternas,
                BloqueMecanica.ProgresionYGestion,
                "Economía y Tiendas Internas",
                "Comprar propiedades, equipo o comerciar con NPCs.",
                135_000f, 1),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.ConstruccionBasesAsentamientos,
                BloqueMecanica.ProgresionYGestion,
                "Construcción de Bases / Asentamientos",
                "Edificar refugios o gestionar tu propio territorio.",
                290_000f, 3),

            // 4. Modos Extra y Comunidad
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MultijugadorCooperativo,
                BloqueMecanica.ModosExtraYComunidad,
                "Multijugador Cooperativo (Co-op)",
                "Jugar la campaña o misiones con amigos.",
                450_000f, 4),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MultijugadorCompetitivo,
                BloqueMecanica.ModosExtraYComunidad,
                "Multijugador Competitivo (PvP / Battle Royale)",
                "Partidas contra otros jugadores.",
                580_000f, 5),
            new DefinicionMecanicaSistema(
                TipoMecanicaSistema.MinijuegosYActividades,
                BloqueMecanica.ModosExtraYComunidad,
                "Minijuegos y Actividades",
                "Póker, pesca, carreras callejeras o arcades dentro del juego.",
                190_000f, 2)
        };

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
    }
}
