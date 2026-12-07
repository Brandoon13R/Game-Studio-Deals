using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum IdiomaDoblaje
    {
        Ingles = 0,
        Espanol = 1,
        Japones = 2,
        ChinoMandarin = 3,
        Frances = 4,
        Aleman = 5,
        Portugues = 6
    }

    [Serializable]
    public class DatosEmpresaDoblaje
    {
        public string nombre;
        [Range(0, 100)] public int calidadVoces;
        [Range(0, 100)] public int variedadVoces;
        public float costoBaseUSD;

        public DatosEmpresaDoblaje(string nombre, int calidadVoces, int variedadVoces, float costoBaseUSD)
        {
            this.nombre = nombre;
            this.calidadVoces = Mathf.Clamp(calidadVoces, 0, 100);
            this.variedadVoces = Mathf.Clamp(variedadVoces, 0, 100);
            this.costoBaseUSD = costoBaseUSD;
        }
    }

    [Serializable]
    public class DatosIdiomasDoblajeProyecto
    {
        [Header("Sub-pestaña 1: Estudio de Doblaje")]
        public bool activarDoblaje = false;
        [Range(0, 9)] public int indiceEmpresaDoblaje = 0;

        [Header("Sub-pestaña 2: Idiomas de Doblaje")]
        public bool ingles = true;
        public bool espanol = false;
        public bool japones = false;
        public bool chinoMandarin = false;
        public bool frances = false;
        public bool aleman = false;
        public bool portugues = false;

        public int ContarIdiomasActivos()
        {
            int count = 0;
            if (ingles) count++;
            if (espanol) count++;
            if (japones) count++;
            if (chinoMandarin) count++;
            if (frances) count++;
            if (aleman) count++;
            if (portugues) count++;
            return count;
        }
    }

    /// <summary>
    /// Lógica principal de Idiomas y Doblaje: catálogo de 10 empresas de doblaje,
    /// restricciones de idiomas mínimos y cálculo de costos en USD y semanas extra.
    /// </summary>
    public static class IdiomaDoblajeJuegos
    {
        public const float PorcentajeExtraPorIdioma = 0.35f;
        public const int CostoDesbloqueoEstudioPTS = 10;
        public const long CostoDesbloqueoEstudioUSD = 0L;
        public const int CostoDesbloqueoIdiomaPTS = 5;
        public const long CostoDesbloqueoIdiomaUSD = 0L;
        public const string PrefijoIdEstudio = "doblaje_estudio_";
        public const string PrefijoIdIdioma = "doblaje_idioma_";

        private static readonly HashSet<string> EstudiosDesbloqueados =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> IdiomasDesbloqueados =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static readonly DatosEmpresaDoblaje[] EmpresasDoblaje =
        {
            new DatosEmpresaDoblaje("GarageMic Audio", 20, 15, 15_000f),
            new DatosEmpresaDoblaje("Voces Express Indie", 32, 28, 45_000f),
            new DatosEmpresaDoblaje("Eco Urbano Studios", 44, 40, 110_000f),
            new DatosEmpresaDoblaje("Tono Claro Producciones", 55, 52, 240_000f),
            new DatosEmpresaDoblaje("Cabina Central Dubbing", 65, 62, 450_000f),
            new DatosEmpresaDoblaje("VozViva Entertainment", 74, 72, 800_000f),
            new DatosEmpresaDoblaje("Sonora Global Voices", 82, 80, 1_350_000f),
            new DatosEmpresaDoblaje("Apex Voiceworks", 88, 87, 2_100_000f),
            new DatosEmpresaDoblaje("Aurelia Dubbing Group", 94, 93, 3_200_000f),
            new DatosEmpresaDoblaje("Titan Starlight Casting", 99, 98, 4_800_000f)
        };

        public static DatosEmpresaDoblaje ObtenerEmpresaDoblaje(int indice)
        {
            int clamped = Mathf.Clamp(indice, 0, EmpresasDoblaje.Length - 1);
            return EmpresasDoblaje[clamped];
        }

        public static string ObtenerIdEstudio(int indice)
        {
            int clamped = Mathf.Clamp(indice, 0, EmpresasDoblaje.Length - 1);
            return $"{PrefijoIdEstudio}{clamped}";
        }

        public static bool EstaEstudioDesbloqueado(int indice)
        {
            int clamped = Mathf.Clamp(indice, 0, EmpresasDoblaje.Length - 1);
            if (clamped == 0) return true; // GarageMic Audio desbloqueado gratis desde el inicio
            return EstudiosDesbloqueados.Contains(ObtenerIdEstudio(clamped));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoEstudio(int indice)
        {
            return EstaEstudioDesbloqueado(indice)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarEstudioDesbloqueado(int indice)
        {
            int clamped = Mathf.Clamp(indice, 0, EmpresasDoblaje.Length - 1);
            if (clamped <= 0) return;
            EstudiosDesbloqueados.Add(ObtenerIdEstudio(clamped));
        }

        public static string ObtenerIdIdioma(IdiomaDoblaje idioma)
        {
            return $"{PrefijoIdIdioma}{idioma.ToString().ToLowerInvariant()}";
        }

        public static string FormatearNombreIdioma(IdiomaDoblaje idioma) => idioma switch
        {
            IdiomaDoblaje.Espanol => "Español",
            IdiomaDoblaje.Japones => "Japonés",
            IdiomaDoblaje.ChinoMandarin => "Chino Mandarín",
            IdiomaDoblaje.Frances => "Francés",
            IdiomaDoblaje.Aleman => "Alemán",
            IdiomaDoblaje.Portugues => "Portugués",
            _ => "Inglés"
        };

        public static bool EstaIdiomaDesbloqueado(IdiomaDoblaje idioma)
        {
            if (idioma == IdiomaDoblaje.Ingles) return true; // Inglés gratis y predefinido
            return IdiomasDesbloqueados.Contains(ObtenerIdIdioma(idioma));
        }

        public static EstadoDesbloqueoOpcion EvaluarEstadoIdioma(IdiomaDoblaje idioma)
        {
            return EstaIdiomaDesbloqueado(idioma)
                ? EstadoDesbloqueoOpcion.Desbloqueado
                : EstadoDesbloqueoOpcion.ListoParaInvestigar;
        }

        public static void MarcarIdiomaDesbloqueado(IdiomaDoblaje idioma)
        {
            if (idioma == IdiomaDoblaje.Ingles) return;
            IdiomasDesbloqueados.Add(ObtenerIdIdioma(idioma));
        }

        public static bool EstaIdiomaActivo(DatosIdiomasDoblajeProyecto doblaje, IdiomaDoblaje idioma)
        {
            if (doblaje == null) return false;
            return idioma switch
            {
                IdiomaDoblaje.Espanol => doblaje.espanol,
                IdiomaDoblaje.Japones => doblaje.japones,
                IdiomaDoblaje.ChinoMandarin => doblaje.chinoMandarin,
                IdiomaDoblaje.Frances => doblaje.frances,
                IdiomaDoblaje.Aleman => doblaje.aleman,
                IdiomaDoblaje.Portugues => doblaje.portugues,
                _ => doblaje.ingles
            };
        }

        public static void EstablecerIdiomaActivo(DatosIdiomasDoblajeProyecto doblaje, IdiomaDoblaje idioma, bool activo)
        {
            if (doblaje == null) return;
            if (activo && !EstaIdiomaDesbloqueado(idioma)) return;

            switch (idioma)
            {
                case IdiomaDoblaje.Espanol: doblaje.espanol = activo; break;
                case IdiomaDoblaje.Japones: doblaje.japones = activo; break;
                case IdiomaDoblaje.ChinoMandarin: doblaje.chinoMandarin = activo; break;
                case IdiomaDoblaje.Frances: doblaje.frances = activo; break;
                case IdiomaDoblaje.Aleman: doblaje.aleman = activo; break;
                case IdiomaDoblaje.Portugues: doblaje.portugues = activo; break;
                default: doblaje.ingles = activo; break;
            }
        }

        public static List<string> ObtenerIdsEstudiosDesbloqueados()
        {
            List<string> todos = new List<string>(EstudiosDesbloqueados);
            todos.AddRange(IdiomasDesbloqueados);
            return todos;
        }

        public static void CargarEstudiosDesbloqueados(IEnumerable<string> ids)
        {
            EstudiosDesbloqueados.Clear();
            IdiomasDesbloqueados.Clear();
            if (ids == null) return;
            foreach (string id in ids)
            {
                if (string.IsNullOrWhiteSpace(id)) continue;
                string limpio = id.Trim();
                if (limpio.StartsWith(PrefijoIdEstudio, StringComparison.OrdinalIgnoreCase))
                {
                    EstudiosDesbloqueados.Add(limpio);
                }
                else if (limpio.StartsWith(PrefijoIdIdioma, StringComparison.OrdinalIgnoreCase))
                {
                    IdiomasDesbloqueados.Add(limpio);
                }
            }
        }

        public static void AplicarRestricciones(DatosIdiomasDoblajeProyecto doblaje)
        {
            if (doblaje == null) return;

            doblaje.indiceEmpresaDoblaje = Mathf.Clamp(doblaje.indiceEmpresaDoblaje, 0, EmpresasDoblaje.Length - 1);

            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.Espanol)) doblaje.espanol = false;
            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.Japones)) doblaje.japones = false;
            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.ChinoMandarin)) doblaje.chinoMandarin = false;
            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.Frances)) doblaje.frances = false;
            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.Aleman)) doblaje.aleman = false;
            if (!EstaIdiomaDesbloqueado(IdiomaDoblaje.Portugues)) doblaje.portugues = false;

            if (doblaje.activarDoblaje && doblaje.ContarIdiomasActivos() == 0)
            {
                doblaje.ingles = true;
            }
        }

        public static float CalcularCostoDoblajeUSD(DatosIdiomasDoblajeProyecto doblaje)
        {
            if (doblaje == null || !doblaje.activarDoblaje) return 0f;
            if (!EstaEstudioDesbloqueado(doblaje.indiceEmpresaDoblaje)) return 0f;

            DatosEmpresaDoblaje empresa = ObtenerEmpresaDoblaje(doblaje.indiceEmpresaDoblaje);
            int idiomasActivos = Mathf.Max(1, doblaje.ContarIdiomasActivos());
            int idiomasAdicionales = idiomasActivos - 1;
            float costoTotal = empresa.costoBaseUSD + (idiomasAdicionales * empresa.costoBaseUSD * PorcentajeExtraPorIdioma);
            return Mathf.Round(costoTotal);
        }

        public static int CalcularSemanasDoblaje(DatosIdiomasDoblajeProyecto doblaje)
        {
            if (doblaje == null || !doblaje.activarDoblaje) return 0;
            if (!EstaEstudioDesbloqueado(doblaje.indiceEmpresaDoblaje)) return 0;

            int idx = Mathf.Clamp(doblaje.indiceEmpresaDoblaje, 0, EmpresasDoblaje.Length - 1);
            int semanasEmpresa = Mathf.RoundToInt(Mathf.Lerp(2f, 8f, idx / 9f));
            int idiomasAdicionales = Mathf.Max(0, Mathf.Max(1, doblaje.ContarIdiomasActivos()) - 1);
            return semanasEmpresa + idiomasAdicionales;
        }

        public static string FormatearCostoCorto(float costoUSD)
        {
            if (costoUSD >= 1_000_000f)
            {
                float millones = costoUSD / 1_000_000f;
                return Mathf.Approximately(millones, Mathf.Round(millones))
                    ? $"${millones:0}M"
                    : $"${millones:0.##}M";
            }

            return $"${costoUSD / 1_000f:0}K";
        }

        public static string FormatearEmpresaConCosto(DatosEmpresaDoblaje empresa)
        {
            if (empresa == null) return "Sin Estudio";
            return $"{empresa.nombre} (+{FormatearCostoCorto(empresa.costoBaseUSD)})";
        }
    }
}
