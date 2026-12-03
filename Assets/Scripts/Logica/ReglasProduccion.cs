using System;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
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

    public enum TonoNarrativo
    {
        Comedia = 0,
        Aventura = 1,
        Dramatico = 2,
        Oscuro = 3
    }

    public enum SistemaDialogos
    {
        GuionLineal = 0,
        OpcionesSimples = 1,
        ArbolConsecuencias = 2
    }

    public enum TipoCompanerosNPC
    {
        AliadosBasicos = 0,
        CompanerosConDialogo = 1,
        EscuadronHistoriasPropias = 2,
        SistemaAfinidadRelaciones = 3
    }

    public enum NivelAnimaciones
    {
        Basicas = 0,
        HechasAMano = 1,
        CapturaMovimiento = 2
    }

    public enum NivelExpresionesFaciales
    {
        Basicas = 0,
        DetalladasAMano = 1,
        CapturaFacial3D = 2
    }

    public enum NivelCalidadGrafica
    {
        Desactivado = 0,
        Basico = 1,
        Medio = 2,
        Alto = 3,
        Ultra = 4
    }

    [Serializable]
    public class DatosHistoriaProyecto
    {
        [TextArea(2, 4)]
        public string sinopsis = "";
        public EpocaHistoria epoca = EpocaHistoria.Contemporanea;
        public TonoNarrativo tonoNarrativo = TonoNarrativo.Aventura;
        public NivelPersonajes personajes = NivelPersonajes.Basicos;
        [Range(1, 5)] public int cantidadProtagonistas = 1;
        [Range(0, 3)] public int cantidadVillanos = 1;
        public SistemaDialogos sistemaDialogos = SistemaDialogos.GuionLineal;
        public bool activarCompanerosNPC = false;
        public TipoCompanerosNPC tipoCompanerosNPC = TipoCompanerosNPC.AliadosBasicos;
        [Range(1, 4)] public int cantidadAliados = 1;
        public DuracionCampana duracion = DuracionCampana.Corta_2a5h;
        public NivelCinematicas cinematicas = NivelCinematicas.DialogosTexto;
        public bool activarMultiplesFinales = false;
        [Range(1, 4)] public int cantidadFinalesAlternos = 1;
        [Range(0, 30)] public int cantidadMisionesSecundarias = 0;
    }

    [Serializable]
    public class DatosCalidadGraficaProyecto
    {
        public NivelCalidadGrafica texturas = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica iluminacion = NivelCalidadGrafica.Basico;
        public bool activarSombras = true;
        public NivelCalidadGrafica sombras = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica efectosVisuales = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica fisica = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica destruccion = NivelCalidadGrafica.Desactivado;
        public NivelAnimaciones animaciones = NivelAnimaciones.Basicas;
        public bool activarExpresionesFaciales = false;
        public NivelExpresionesFaciales expresionesFaciales = NivelExpresionesFaciales.Basicas;
        public bool activarAgua = false;
        public NivelCalidadGrafica agua = NivelCalidadGrafica.Basico;
        public NivelCalidadGrafica reflejos = NivelCalidadGrafica.Desactivado;
        public NivelCalidadGrafica clima = NivelCalidadGrafica.Desactivado;
    }

    [Serializable]
    public class PerfilReglasProduccion
    {
        public bool es2D;
        public bool historiaEsOpcional;
        public string avisoHistoria = "";
        public string avisoGraficos = "";

        public NivelPersonajes maxPersonajes = NivelPersonajes.ElencoAAA;
        public DuracionCampana maxDuracion = DuracionCampana.Epica_MasDe40h;
        public NivelCinematicas maxCinematicas = NivelCinematicas.PreRenderizadasAAA;

        public NivelCalidadGrafica maxTexturas = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxIluminacion = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxSombras = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxEfectosVisuales = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxFisica = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxDestruccion = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxAgua = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxReflejos = NivelCalidadGrafica.Ultra;
        public NivelCalidadGrafica maxClima = NivelCalidadGrafica.Ultra;
    }

    public static class ReglasProduccion
    {
        public static PerfilReglasProduccion EvaluarPerfil(string idGenero, TipoDimension dimension, string idTematica)
        {
            string gen = (idGenero ?? string.Empty).ToLowerInvariant();
            bool es2D = dimension == TipoDimension.Dimension2D;

            PerfilReglasProduccion perfil = new PerfilReglasProduccion { es2D = es2D };

            if (es2D)
            {
                perfil.maxIluminacion = NivelCalidadGrafica.Alto;
                perfil.maxSombras = NivelCalidadGrafica.Medio;
                perfil.maxFisica = NivelCalidadGrafica.Alto;
                perfil.maxDestruccion = NivelCalidadGrafica.Medio;
                perfil.maxAgua = NivelCalidadGrafica.Medio;
                perfil.maxReflejos = NivelCalidadGrafica.Desactivado;
                perfil.maxClima = NivelCalidadGrafica.Medio;
                perfil.maxCinematicas = NivelCinematicas.Ilustradas2D;
                perfil.avisoGraficos = "Modo 2D activo: reflejos 3D, agua interactiva 3D y cinemáticas en tiempo real están limitados.";
            }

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

        public static void AplicarRestricciones(
            PerfilReglasProduccion perfil,
            DatosHistoriaProyecto historia,
            DatosCalidadGraficaProyecto graficos)
        {
            if (perfil == null) return;

            if (historia != null)
            {
                historia.cantidadProtagonistas = Mathf.Clamp(historia.cantidadProtagonistas, 1, 5);
                historia.cantidadVillanos = Mathf.Clamp(historia.cantidadVillanos, 0, 3);
                historia.cantidadAliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                historia.cantidadFinalesAlternos = Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4);
                historia.cantidadMisionesSecundarias = Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30);
                if (historia.personajes > perfil.maxPersonajes) historia.personajes = perfil.maxPersonajes;
                if (historia.duracion > perfil.maxDuracion) historia.duracion = perfil.maxDuracion;
                if (historia.cinematicas > perfil.maxCinematicas) historia.cinematicas = perfil.maxCinematicas;
            }

            if (graficos != null)
            {
                if (graficos.texturas > perfil.maxTexturas) graficos.texturas = perfil.maxTexturas;
                if (graficos.iluminacion > perfil.maxIluminacion) graficos.iluminacion = perfil.maxIluminacion;
                if (graficos.sombras > perfil.maxSombras) graficos.sombras = perfil.maxSombras;
                if (graficos.efectosVisuales < NivelCalidadGrafica.Basico) graficos.efectosVisuales = NivelCalidadGrafica.Basico;
                if (graficos.efectosVisuales > perfil.maxEfectosVisuales) graficos.efectosVisuales = perfil.maxEfectosVisuales;
                if (graficos.fisica > perfil.maxFisica) graficos.fisica = perfil.maxFisica;
                if (graficos.destruccion > perfil.maxDestruccion) graficos.destruccion = perfil.maxDestruccion;
                if (graficos.agua > perfil.maxAgua) graficos.agua = perfil.maxAgua;
                if (graficos.reflejos > perfil.maxReflejos) graficos.reflejos = perfil.maxReflejos;
                if (graficos.clima > perfil.maxClima) graficos.clima = perfil.maxClima;
            }
        }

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

            // Costo extra por protagonistas adicionales y villanos
            total += Mathf.Max(0, historia.cantidadProtagonistas - 1) * 180_000f;
            total += Mathf.Max(0, historia.cantidadVillanos) * 150_000f;

            // Sistema de diálogos
            total += historia.sistemaDialogos switch
            {
                SistemaDialogos.OpcionesSimples => 220_000f,
                SistemaDialogos.ArbolConsecuencias => 1_100_000f,
                _ => 0f
            };

            // Compañeros / NPCs (si está desactivado, solo protagonista = $0 extra)
            if (historia.activarCompanerosNPC)
            {
                int aliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                float costoPorAliado = historia.tipoCompanerosNPC switch
                {
                    TipoCompanerosNPC.CompanerosConDialogo => 280_000f,
                    TipoCompanerosNPC.EscuadronHistoriasPropias => 520_000f,
                    TipoCompanerosNPC.SistemaAfinidadRelaciones => 850_000f,
                    _ => 140_000f
                };
                total += aliados * costoPorAliado;
            }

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

            // Costo extra por múltiples finales y misiones secundarias
            if (historia.activarMultiplesFinales)
            {
                total += Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4) * 250_000f;
            }

            total += Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30) * 60_000f;

            return total;
        }

        public static int CalcularSemanasHistoria(DatosHistoriaProyecto historia)
        {
            if (historia == null) return 0;

            int semanas = 0;
            semanas += (int)historia.personajes * 2;
            semanas += Mathf.Max(0, historia.cantidadProtagonistas - 1);
            semanas += Mathf.Max(0, historia.cantidadVillanos);
            semanas += historia.sistemaDialogos switch
            {
                SistemaDialogos.OpcionesSimples => 2,
                SistemaDialogos.ArbolConsecuencias => 5,
                _ => 0
            };
            if (historia.activarCompanerosNPC)
            {
                int aliados = Mathf.Clamp(historia.cantidadAliados, 1, 4);
                semanas += historia.tipoCompanerosNPC switch
                {
                    TipoCompanerosNPC.CompanerosConDialogo => aliados + 1,
                    TipoCompanerosNPC.EscuadronHistoriasPropias => aliados * 2,
                    TipoCompanerosNPC.SistemaAfinidadRelaciones => aliados * 3,
                    _ => aliados
                };
            }
            semanas += (int)historia.duracion * 4;
            semanas += (int)historia.cinematicas * 3;
            if (historia.activarMultiplesFinales)
            {
                semanas += Mathf.Clamp(historia.cantidadFinalesAlternos, 1, 4) * 2;
            }

            int misionesSecundarias = Mathf.Clamp(historia.cantidadMisionesSecundarias, 0, 30);
            if (misionesSecundarias > 0)
            {
                semanas += Mathf.CeilToInt(misionesSecundarias * 0.5f);
            }

            return semanas;
        }

        public static float CalcularCostoGraficosUSD(DatosCalidadGraficaProyecto graficos)
        {
            if (graficos == null) return 0f;

            float total = 0f;
            total += CostoNivelGrafico(graficos.texturas, 1.2f);
            total += CostoNivelGrafico(graficos.iluminacion, 1.0f);
            if (graficos.activarSombras) total += CostoNivelGrafico(graficos.sombras, 0.9f);
            total += CostoNivelGrafico(graficos.efectosVisuales, 1.15f);
            total += CostoNivelGrafico(graficos.fisica, 1.3f);
            total += CostoNivelGrafico(graficos.destruccion, 1.5f);
            total += graficos.animaciones switch
            {
                NivelAnimaciones.HechasAMano => 850_000f,
                NivelAnimaciones.CapturaMovimiento => 4_200_000f,
                _ => 120_000f
            };
            if (graficos.activarExpresionesFaciales)
            {
                total += graficos.expresionesFaciales switch
                {
                    NivelExpresionesFaciales.DetalladasAMano => 1_100_000f,
                    NivelExpresionesFaciales.CapturaFacial3D => 4_800_000f,
                    _ => 180_000f
                };
            }
            if (graficos.activarAgua) total += CostoNivelGrafico(graficos.agua, 1.1f);
            total += CostoNivelGrafico(graficos.reflejos, 1.4f);
            total += CostoNivelGrafico(graficos.clima, 0.8f);
            return Mathf.Round(total);
        }

        public static int CalcularSemanasGraficos(DatosCalidadGraficaProyecto graficos)
        {
            if (graficos == null) return 0;

            int sumaNiveles =
                (int)graficos.texturas +
                (int)graficos.iluminacion +
                (graficos.activarSombras ? (int)graficos.sombras : 0) +
                (int)graficos.efectosVisuales +
                (int)graficos.fisica +
                (int)graficos.destruccion +
                (graficos.activarAgua ? (int)graficos.agua : 0) +
                (int)graficos.reflejos +
                (int)graficos.clima;

            int semanasBase = Mathf.RoundToInt(sumaNiveles * 1.4f);

            int semanasAnimaciones = graficos.animaciones switch
            {
                NivelAnimaciones.HechasAMano => 5,
                NivelAnimaciones.CapturaMovimiento => 9,
                _ => 2
            };

            int semanasFaciales = 0;
            if (graficos.activarExpresionesFaciales)
            {
                semanasFaciales = graficos.expresionesFaciales switch
                {
                    NivelExpresionesFaciales.DetalladasAMano => 5,
                    NivelExpresionesFaciales.CapturaFacial3D => 9,
                    _ => 2
                };
            }

            return semanasBase + semanasAnimaciones + semanasFaciales;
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