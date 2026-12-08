using System;
using System.Collections.Generic;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Representa una desarrolladora de videojuegos histórica del mercado (2000–2027+).
    /// Independiente de EmpresasConsolas (fabricantes de hardware).
    /// </summary>
    [Serializable]
    public class DatosEmpresaJuego
    {
        public string id = "";
        public string nombre = "";
        public string pais = "";
        public int anoFundacion = 1990;

        public DatosEmpresaJuego() { }

        public DatosEmpresaJuego(string id, string nombre, string pais, int anoFundacion)
        {
            this.id = id;
            this.nombre = nombre;
            this.pais = pais;
            this.anoFundacion = anoFundacion;
        }
    }

    /// <summary>
    /// Catálogo estático / repositorio único de las desarrolladoras reales de los juegos
    /// clave del periodo 2000–2027+. Consumido por JuegosEmpresas.cs y el sistema GOTY / Anuncios.
    /// </summary>
    public static class EmpresasJuegos
    {
        private static readonly List<DatosEmpresaJuego> _catalogo;
        private static readonly Dictionary<string, DatosEmpresaJuego> _porId;

        static EmpresasJuegos()
        {
            _catalogo = new List<DatosEmpresaJuego>
            {
                // Desarrolladoras solicitadas (2000–2027)
                new DatosEmpresaJuego("nintendo_epd",         "Nintendo EPD",         "Japón",          1983),
                new DatosEmpresaJuego("blizzard",             "Blizzard",             "Estados Unidos", 1991),
                new DatosEmpresaJuego("maxis",                "Maxis",                "Estados Unidos", 1987),
                new DatosEmpresaJuego("square_enix",          "Square Enix",          "Japón",          1986),
                new DatosEmpresaJuego("smilebit",             "Smilebit",             "Japón",          2000),
                new DatosEmpresaJuego("bungie",               "Bungie",               "Estados Unidos", 1991),
                new DatosEmpresaJuego("rockstar_games",       "Rockstar Games",       "Estados Unidos", 1998),
                new DatosEmpresaJuego("konami",               "Konami",               "Japón",          1969),
                new DatosEmpresaJuego("retro_studios",        "Retro Studios",        "Estados Unidos", 1998),
                new DatosEmpresaJuego("bethesda",             "Bethesda",             "Estados Unidos", 1986),
                new DatosEmpresaJuego("bioware",              "BioWare",              "Canadá",         1995),
                new DatosEmpresaJuego("ubisoft",              "Ubisoft",              "Francia",        1986),
                new DatosEmpresaJuego("infinity_ward",        "Infinity Ward",        "Estados Unidos", 2002),
                new DatosEmpresaJuego("ea_black_box",         "EA Black Box",         "Canadá",         1998),
                new DatosEmpresaJuego("valve",                "Valve",                "Estados Unidos", 1996),
                new DatosEmpresaJuego("capcom",               "Capcom",               "Japón",          1979),
                new DatosEmpresaJuego("team_ico",             "Team Ico",             "Japón",          1997),
                new DatosEmpresaJuego("santa_monica_studio",  "Santa Monica Studio",  "Estados Unidos", 1999),
                new DatosEmpresaJuego("harmonix",             "Harmonix",             "Estados Unidos", 1995),
                new DatosEmpresaJuego("epic_games",           "Epic Games",           "Estados Unidos", 1991),
                new DatosEmpresaJuego("irrational_games",     "Irrational Games",     "Estados Unidos", 1997),
                new DatosEmpresaJuego("naughty_dog",          "Naughty Dog",          "Estados Unidos", 1984),
                new DatosEmpresaJuego("rocksteady",           "Rocksteady",           "Reino Unido",    2004),
                new DatosEmpresaJuego("fromsoftware",         "FromSoftware",         "Japón",          1986),
                new DatosEmpresaJuego("riot_games",           "Riot Games",           "Estados Unidos", 2006),
                new DatosEmpresaJuego("mojang",               "Mojang",               "Suecia",         2009),
                new DatosEmpresaJuego("telltale_games",       "Telltale Games",       "Estados Unidos", 2004),
                new DatosEmpresaJuego("thatgamecompany",      "Thatgamecompany",      "Estados Unidos", 2006),
                new DatosEmpresaJuego("arkane",               "Arkane",               "Francia",        1999),
                new DatosEmpresaJuego("gearbox",              "Gearbox",              "Estados Unidos", 1999),
                new DatosEmpresaJuego("cd_projekt_red",       "CD Projekt Red",       "Polonia",        2002),
                new DatosEmpresaJuego("psyonix",              "Psyonix",              "Estados Unidos", 2000),
                new DatosEmpresaJuego("concernedape",         "ConcernedApe",         "Estados Unidos", 2011),
                new DatosEmpresaJuego("guerrilla_games",      "Guerrilla Games",      "Países Bajos",   2000),
                new DatosEmpresaJuego("platinumgames",        "PlatinumGames",        "Japón",          2006),
                new DatosEmpresaJuego("team_cherry",          "Team Cherry",          "Australia",      2014),
                new DatosEmpresaJuego("exok_games",           "EXOK Games",           "Canadá",         2019),
                new DatosEmpresaJuego("remedy",               "Remedy",               "Finlandia",      1995),
                new DatosEmpresaJuego("za_um",                "ZA/UM",                "Estonia",        2016),
                new DatosEmpresaJuego("supergiant_games",     "Supergiant Games",     "Estados Unidos", 2009),
                new DatosEmpresaJuego("sucker_punch",         "Sucker Punch",         "Estados Unidos", 1997),
                new DatosEmpresaJuego("hazelight",            "Hazelight",            "Suecia",         2014),
                new DatosEmpresaJuego("playground_games",     "Playground Games",     "Reino Unido",    2010),
                new DatosEmpresaJuego("mercurysteam",         "MercurySteam",         "España",         2002),
                new DatosEmpresaJuego("bluetwelve",           "BlueTwelve",           "Francia",        2016),
                new DatosEmpresaJuego("poncle",               "Poncle",               "Reino Unido",    2021),
                new DatosEmpresaJuego("monolith_soft",        "Monolith Soft",        "Japón",          1999),
                new DatosEmpresaJuego("larian_studios",       "Larian Studios",       "Bélgica",        1996),
                new DatosEmpresaJuego("team_asobi",           "Team Asobi",           "Japón",          2012),
                new DatosEmpresaJuego("game_science",         "Game Science",         "China",          2014),
                new DatosEmpresaJuego("atlus",                "Atlus",                "Japón",          1986),
                new DatosEmpresaJuego("localthunk",           "LocalThunk",           "Canadá",         2021),
                new DatosEmpresaJuego("sandfall_interactive", "Sandfall Interactive", "Francia",        2020),
                new DatosEmpresaJuego("warhorse_studios",     "Warhorse Studios",     "República Checa",2011),
                new DatosEmpresaJuego("kojima_productions",   "Kojima Productions",   "Japón",          2015),
                new DatosEmpresaJuego("insomniac_games",      "Insomniac Games",      "Estados Unidos", 1994),
                new DatosEmpresaJuego("housemarque",          "Housemarque",          "Finlandia",      1995),
                new DatosEmpresaJuego("pearl_abyss",          "Pearl Abyss",          "Corea del Sur",  2010),

                // Estudios adicionales para completar 8 juegos/año (2000–2027)
                new DatosEmpresaJuego("hal_laboratory",       "HAL Laboratory",          "Japón",          1980),
                new DatosEmpresaJuego("id_software",          "id Software",             "Estados Unidos", 1991),
                new DatosEmpresaJuego("firaxis_games",        "Firaxis Games",           "Estados Unidos", 1996),
                new DatosEmpresaJuego("firaxis",              "Firaxis Games",           "Estados Unidos", 1996),
                new DatosEmpresaJuego("respawn",              "Respawn Entertainment",   "Estados Unidos", 2010),
                new DatosEmpresaJuego("monolith_prod",        "Monolith Productions",    "Estados Unidos", 1994),
                new DatosEmpresaJuego("clover_studio",        "Clover Studio",           "Japón",          2004),
                new DatosEmpresaJuego("media_molecule",       "Media Molecule",          "Reino Unido",    2006),
                new DatosEmpresaJuego("playdead",             "Playdead",                "Dinamarca",      2006),
                new DatosEmpresaJuego("crystal_dynamics",     "Crystal Dynamics",        "Estados Unidos", 1992),
                new DatosEmpresaJuego("ion_storm",            "Ion Storm",               "Estados Unidos", 1996),
                new DatosEmpresaJuego("neversoft",            "Neversoft",               "Estados Unidos", 1994),
                new DatosEmpresaJuego("rare",                 "Rare",                    "Reino Unido",    1985),
                new DatosEmpresaJuego("criterion",            "Criterion Games",         "Reino Unido",    1996),
                new DatosEmpresaJuego("lionhead",             "Lionhead Studios",        "Reino Unido",    1996),
                new DatosEmpresaJuego("double_fine",          "Double Fine Productions", "Estados Unidos", 2000),
                new DatosEmpresaJuego("relic",                "Relic Entertainment",     "Canadá",         1997),
                new DatosEmpresaJuego("visceral_games",       "Visceral Games",          "Estados Unidos", 1998),
                new DatosEmpresaJuego("obsidian",             "Obsidian Entertainment",  "Estados Unidos", 2003),
                new DatosEmpresaJuego("treyarch",             "Treyarch",                "Estados Unidos", 1996),
                new DatosEmpresaJuego("dice",                 "DICE",                    "Suecia",         1992),
                new DatosEmpresaJuego("polyphony_digital",    "Polyphony Digital",       "Japón",          1998),
                new DatosEmpresaJuego("quantic_dream",        "Quantic Dream",           "Francia",        1997),
                new DatosEmpresaJuego("re_logic",             "Re-Logic",                "Estados Unidos", 2011),
                new DatosEmpresaJuego("io_interactive",       "IO Interactive",          "Dinamarca",      1998),
                new DatosEmpresaJuego("creative_assembly",    "Creative Assembly",       "Reino Unido",    1987),
                new DatosEmpresaJuego("machinegames",         "MachineGames",            "Suecia",         2009),
                new DatosEmpresaJuego("toby_fox",             "Toby Fox",                "Estados Unidos", 2015),
                new DatosEmpresaJuego("moon_studios",         "Moon Studios",            "Austria",        2010),
                new DatosEmpresaJuego("studio_mdhr",          "Studio MDHR",             "Canadá",         2013),
                new DatosEmpresaJuego("mobius_digital",       "Mobius Digital",          "Estados Unidos", 2013),
                new DatosEmpresaJuego("mega_crit",            "Mega Crit",               "Estados Unidos", 2017),
                new DatosEmpresaJuego("innersloth",           "Innersloth",              "Estados Unidos", 2015),
                new DatosEmpresaJuego("ryu_ga_gotoku",        "Ryu Ga Gotoku Studio",    "Japón",          2011),
                new DatosEmpresaJuego("mihoyo",               "HoYoverse",               "China",          2012),
                new DatosEmpresaJuego("avalanche_software",   "Avalanche Software",      "Estados Unidos", 1995),
                new DatosEmpresaJuego("tango_gameworks",      "Tango Gameworks",         "Japón",          2010),
                new DatosEmpresaJuego("neowiz",               "Round8 / Neowiz",         "Corea del Sur",  1997),
                new DatosEmpresaJuego("arrowhead",            "Arrowhead Game Studios",  "Suecia",         2008),
                new DatosEmpresaJuego("shift_up",             "Shift Up",                "Corea del Sur",  2013),
                new DatosEmpresaJuego("pocketpair",           "Pocketpair",              "Japón",          2015),
                new DatosEmpresaJuego("saber_interactive",    "Saber Interactive",       "Estados Unidos", 2001),
                new DatosEmpresaJuego("bloober_team",         "Bloober Team",            "Polonia",        2008),
                new DatosEmpresaJuego("ghost_story",          "Ghost Story Games",       "Estados Unidos", 2017),
                new DatosEmpresaJuego("the_coalition",        "The Coalition",           "Canadá",         2010),
                new DatosEmpresaJuego("monolith_soft_ext",    "Intelligent Systems",     "Japón",          1986),
                new DatosEmpresaJuego("activision_tfb",       "Toys for Bob",            "Estados Unidos", 1989),
                new DatosEmpresaJuego("asobo_studio",         "Asobo Studio",            "Francia",        2002)
            };

            _porId = new Dictionary<string, DatosEmpresaJuego>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _catalogo.Count; i++)
            {
                _porId[_catalogo[i].id] = _catalogo[i];
            }
        }

        public static IReadOnlyList<DatosEmpresaJuego> Catalogo => _catalogo;

        /// <summary>
        /// Consulta una desarrolladora por su id (sin distinguir mayúsculas/minúsculas).
        /// </summary>
        public static DatosEmpresaJuego ObtenerEmpresa(string idEmpresa)
        {
            if (string.IsNullOrWhiteSpace(idEmpresa)) return null;
            return _porId.TryGetValue(idEmpresa.Trim(), out DatosEmpresaJuego emp) ? emp : null;
        }

        /// <summary>
        /// Devuelve el nombre visible de la desarrolladora (o el id recibido como respaldo si no existe).
        /// </summary>
        public static string ObtenerNombreEmpresa(string idEmpresa)
        {
            DatosEmpresaJuego emp = ObtenerEmpresa(idEmpresa);
            return emp != null ? emp.nombre : (idEmpresa ?? "Estudio Independiente");
        }

        public static bool ExisteEmpresa(string idEmpresa) => ObtenerEmpresa(idEmpresa) != null;
    }
}