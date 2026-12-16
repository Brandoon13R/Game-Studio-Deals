using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public enum ZonaSobrecargaMecanicas
    {
        Verde = 0,
        Amarilla = 1,
        Roja = 2
    }

    public enum EmpresaResena
    {
        PixelCritics = 0,
        ArcadePulse = 1,
        LoreMaster = 2,
        TechForge = 3,
        PlayerVoice = 4
    }

    [Serializable]
    public struct ResultadoSobrecargaMecanicas
    {
        public ZonaSobrecargaMecanicas zona;
        public int mecanicasActivas;
        public int esencialesGenero;
        public int sinergiasGenero;
        public int margenZonaVerde;
        public int excesoSobreVerde;
        public int penalizacionNota;
        public float multiplicadorBugsDesarrollo;
        public string etiquetaAviso;
    }

    [Serializable]
    public class ResenaIndividual
    {
        public EmpresaResena empresa;
        public string nombreEmpresa;
        public string enfoqueCorto;
        public float puntajeCalidadGeneral;
        public float puntajeEnfoque;
        public int variacionAleatoria;
        public int penalizacionFatigaAplicada;
        public int calificacionFinal;
        /// <summary>
        /// Comentario breve de la reseña (preparado para expandirse a comentarios dinámicos por mecánicas y biomas).
        /// </summary>
        public string comentario;
    }

    [Serializable]
    public class InformeResenasLanzamiento
    {
        public string nombreVideojuego = "";
        public int anoLanzamiento = 2000;
        public EscalaProduccion escala = EscalaProduccion.Indie;

        public int puntosDiseno;
        public int puntosTecnologia;
        public int bugsRestantes;
        public int metaPuntosEsperada;
        public int recordPrevioEscala;
        public bool superoRecordEstudio;

        public float calidadGeneralBase;
        public ResultadoSobrecargaMecanicas sobrecarga;
        public int penalizacionFatigaGlobal;
        public int repeticionesFatigaSeguidas;
        public string motivoFatiga = "";

        public List<ResenaIndividual> resenas = new List<ResenaIndividual>();
        public int notaFinal;
        public CategoriaRecepcionJuego categoriaRecepcion;

        public List<string> etiquetasAvisoEspeciales = new List<string>();
        public long copiasVendidasEstimadas;
        public float ingresosEstimadosUSD;
    }

    public class ParametrosEvaluacionResena
    {
        public VideoJuegos.DatosProyectoVideojuego proyecto;
        public int puntosDiseno;
        public int puntosTecnologia;
        public int bugsActuales;
        public int anoActual = 2000;
        public FechaCalendario fechaLanzamiento = new FechaCalendario(1, 1, 2000);

        // Hooks preparados para futuras expansiones de oficinas, empleados y testers QA
        public int cantidadEmpleados = 1;
        public int nivelQA = 0;

        public HistorialEstudioResenas historialEstudio;
        public Empresas contratoExclusividadActivo;
        public ConsolasJuego consolasJuego;

        /// <summary>Si se especifica, la variación aleatoria ±3 es determinista (útil para pruebas).</summary>
        public int? semillaAleatoriaOpcional;
    }

    /// <summary>
    /// Motor POO desacoplado de Reseñas y Evaluación de Calidad (0–100):
    /// Implementa las 5 reglas de balance calibradas:
    ///   1. Estándar Móvil (escala + inflación anual + récord del estudio por escala + hooks de equipo/QA)
    ///   2. Encaje por Género y Sinergias (tope de utilidad relativo al año actual, sin castigar opciones bloqueadas)
    ///   3. Curva de Rendimiento Decreciente desde 80 pts + penalización proporcional por Bugs
    ///   4. Sobrecarga / Scope Creep en 3 zonas (Verde / Amarilla / Roja)
    ///   5. Fatiga de Fórmula y Descanso de Sagas (-5 / -9 / -12 tope; 0 con >= 2 años de descanso)
    /// Evalúa 5 empresas (50% Calidad General + 50% Enfoque + ±3 aleatorio - Fatiga Global)
    /// y calcula la Nota Final como promedio exacto redondeado a entero (0–100).
    /// </summary>
    public static class SistemaResenasJuego
    {
        public const float InflacionAnualEstandar = 0.075f; // ~43.6% cada 5 años (95 hoy -> ~70 en 5 años)
        public const float PenalizacionPorBugGeneral = 1.25f;
        public const float PenalizacionPorBugTechForge = 2.50f; // Doble castigo por bugs en TechForge
        public const int MecanicasExtraLibresZonaVerde = 2;

        private struct PesosGeneroResena
        {
            public float historia;
            public float doblaje;
            public float graficos;
            public float audio;
            public float mecanicas;
            public float mundo;
        }

        // =====================================================================
        // REGLA 1: ESTÁNDAR MÓVIL (META DINÁMICA POR ESCALA, AÑO, EQUIPO Y RÉCORD)
        // =====================================================================

        public static int CalcularMetaPuntosEsperada(
            EscalaProduccion escala,
            int anoActual,
            int cantidadEmpleados = 1)
        {
            float baseEscala = escala switch
            {
                EscalaProduccion.TripleA => 1950f,
                EscalaProduccion.DobleA  => 640f,
                _                        => 210f
            };

            int anosTranscurridos = Mathf.Max(0, anoActual - 2000);
            double factorInflacion = Math.Pow(1d + InflacionAnualEstandar, anosTranscurridos);
            float factorEquipo = 1f + (Mathf.Max(0, cantidadEmpleados - 1) * 0.045f);

            return Mathf.Max(80, Mathf.RoundToInt((float)(baseEscala * factorInflacion * factorEquipo)));
        }

        // =====================================================================
        // REGLA 4: SOBRECARGA / SCOPE CREEP (SISTEMA DE 3 ZONAS)
        // =====================================================================

        /// <summary>
        /// Evalúa la sobrecarga de mecánicas/sistemas en 3 zonas:
        /// - Zona Verde (0 penalización): esenciales + sinergias del género + hasta 2 mecánicas extra libres (+ hook equipo).
        /// - Zona Amarilla (1–2 sobre Verde): sin penalización directa en nota; +25% generación de bugs en desarrollo.
        /// - Zona Roja (3+ sobre Verde): -4 a -10 puntos en nota y +60% generación de bugs en desarrollo.
        /// </summary>
        public static ResultadoSobrecargaMecanicas EvaluarSobrecargaMecanicas(
            DatosMecanicasSistemasProyecto mecanicas,
            string idGenero,
            string idTematica,
            EscalaProduccion escala,
            int cantidadEmpleados = 1)
        {
            int activas = 0;
            int esencialesGenero = 0;
            int sinergiasGenero = 0;

            var catalogo = MecanicasSistemasJuegos.CatalogoMecanicas;
            for (int i = 0; i < catalogo.Length; i++)
            {
                TipoMecanicaSistema tipo = catalogo[i].tipo;
                if (mecanicas != null && mecanicas.EstaActiva(tipo))
                {
                    activas++;
                }

                EtiquetaRecomendacionMecanica rec = MecanicasSistemasJuegos.EvaluarRecomendacionMecanica(tipo, idGenero, idTematica);
                if (rec == EtiquetaRecomendacionMecanica.Esencial) esencialesGenero++;
                else if (rec == EtiquetaRecomendacionMecanica.Sinergia) sinergiasGenero++;
            }

            // Margen Zona Verde: esenciales + sinergias del género + 2 extra libres + expansión futura de equipo
            int bonusEquipo = Mathf.Max(0, cantidadEmpleados - 1);
            int margenVerde = esencialesGenero + sinergiasGenero + MecanicasExtraLibresZonaVerde + bonusEquipo;
            int exceso = Mathf.Max(0, activas - margenVerde);

            ZonaSobrecargaMecanicas zona;
            int penalizacion = 0;
            float multBugs = 1.0f;
            string aviso = "";

            if (exceso <= 0)
            {
                zona = ZonaSobrecargaMecanicas.Verde;
            }
            else if (exceso <= 2)
            {
                zona = ZonaSobrecargaMecanicas.Amarilla;
                multBugs = 1.25f;
                aviso = "Alcance ajustado (Zona Amarilla: más riesgo de bugs)";
            }
            else
            {
                zona = ZonaSobrecargaMecanicas.Roja;
                penalizacion = Mathf.Clamp(4 + ((exceso - 3) * 2), 4, 10);
                multBugs = 1.60f;
                aviso = $"Sobrecarga de mecánicas (-{penalizacion} pts)";
            }

            return new ResultadoSobrecargaMecanicas
            {
                zona = zona,
                mecanicasActivas = activas,
                esencialesGenero = esencialesGenero,
                sinergiasGenero = sinergiasGenero,
                margenZonaVerde = margenVerde,
                excesoSobreVerde = exceso,
                penalizacionNota = penalizacion,
                multiplicadorBugsDesarrollo = multBugs,
                etiquetaAviso = aviso
            };
        }

        // =====================================================================
        // REGLA 3: CURVA DE RENDIMIENTO DECRECIENTE A PARTIR DE 80 PUNTOS
        // =====================================================================

        /// <summary>
        /// Hasta 80 puntos el avance es lineal; a partir de 80 aplica una curva asintótica suave
        /// para que pasar de 80 -> 90 -> 100 exija sinergias sólidas, superar la meta y casi 0 bugs.
        /// </summary>
        public static float AplicarCurvaRendimientoDecreciente(float puntajeBruto)
        {
            if (puntajeBruto <= 0f) return 0f;
            if (puntajeBruto <= 80f) return puntajeBruto;

            float exceso = puntajeBruto - 80f;
            float comprimido = 80f + (20f * (1f - Mathf.Exp(-exceso / 16f)));
            return Mathf.Clamp(comprimido, 0f, 100f);
        }

        // =====================================================================
        // EVALUACIÓN COMPLETA DE RESEÑAS (5 REGLAS + 5 EMPRESAS)
        // =====================================================================

        public static InformeResenasLanzamiento EvaluarProyectoTerminado(ParametrosEvaluacionResena p)
        {
            if (p == null) p = new ParametrosEvaluacionResena();
            VideoJuegos.DatosProyectoVideojuego proy = p.proyecto ?? new VideoJuegos.DatosProyectoVideojuego();

            int ano = p.anoActual >= 2000 ? p.anoActual : (p.fechaLanzamiento.EsValida ? p.fechaLanzamiento.ano : 2000);
            int empleados = Mathf.Max(1, p.cantidadEmpleados);
            int nivelQA = p.nivelQA > 0
                ? p.nivelQA
                : (proy.calidadTecnica != null ? (int)proy.calidadTecnica.nivelTestingQA : 0);

            int diseno = Mathf.Max(0, p.puntosDiseno);
            int tech = Mathf.Max(0, p.puntosTecnologia);
            int bugs = Mathf.Max(0, p.bugsActuales);
            int puntosTotales = diseno + tech;

            // --- Regla 1: Estándar Móvil ---
            int metaAnual = CalcularMetaPuntosEsperada(proy.escalaProduccion, ano, empleados);
            int recordPrevio = p.historialEstudio != null
                ? p.historialEstudio.ObtenerRecordPuntosPorEscala(proy.escalaProduccion)
                : 0;
            int metaParaSuperarListon = Mathf.Max(metaAnual, recordPrevio);
            bool superoRecord = recordPrevio > 0 && puntosTotales >= recordPrevio;

            // Puntaje de ejecución de desarrollo (relación contra la meta del año y el récord del estudio)
            float ratioAnual = puntosTotales / (float)Mathf.Max(1, metaAnual);
            float ratioRecord = puntosTotales / (float)Mathf.Max(1, metaParaSuperarListon);

            // Sin restar puntos: si supera la meta del año llega a ~85; para 95+ debe igualar/superar el récord previo
            float puntajeDesarrollo;
            if (ratioAnual <= 1f)
            {
                puntajeDesarrollo = Mathf.Lerp(28f, 80f, Mathf.Clamp01(ratioAnual));
            }
            else
            {
                // Por encima de la meta anual, el tramo de excelencia (80..112 bruto) se calibra con el récord del estudio
                float avanceSobreAnual = Mathf.Clamp((ratioAnual - 1f) * 26f, 0f, 22f);
                float bonoSuperarRecord = recordPrevio > 0
                    ? Mathf.Clamp((ratioRecord - 0.85f) * 24f, 0f, 16f)
                    : Mathf.Clamp((ratioAnual - 1f) * 14f, 0f, 14f);
                puntajeDesarrollo = 80f + (avanceSobreAnual * 0.55f) + (bonoSuperarRecord * 0.45f);
            }

            // --- Regla 2: Encaje por Género, Evaluación Relativa al Año y Sinergias ---
            PerfilReglasProduccion perfilReglas = ReglasProduccion.EvaluarPerfil(proy.idGenero, proy.dimension, proy.idTematica, ano);
            PesosGeneroResena pesos = ObtenerPesosPorGenero(proy.idGenero, perfilReglas);

            float notaHistoria = EvaluarAreaHistoria(proy.historia, perfilReglas);
            float notaDoblaje = EvaluarAreaDoblaje(proy.idiomasDoblaje, perfilReglas);
            float notaGraficos = EvaluarAreaGraficosRelativoAlAno(proy.calidadGrafica, perfilReglas, ano);
            float notaAudio = EvaluarAreaAudioRelativoAlAno(proy.musicaAudio, ano);
            float notaMecanicas = EvaluarAreaMecanicas(proy);
            float notaMundo = EvaluarAreaMundo(proy.mundoProgresion, proy.resumenMundoProgresion, proy.idGenero, proy.idTematica);

            float encajeContenido =
                (notaHistoria * pesos.historia) +
                (notaDoblaje * pesos.doblaje) +
                (notaGraficos * pesos.graficos) +
                (notaAudio * pesos.audio) +
                (notaMecanicas * pesos.mecanicas) +
                (notaMundo * pesos.mundo);

            float bonoSinergiasTotal = CalcularBonoSinergiasTotal(proy);
            float bonoTecnicaQA = proy.resumenCalidadTecnica.bonoNotaCritica + (nivelQA * 0.8f);

            // --- Regla 4: Sobrecarga / Scope Creep ---
            ResultadoSobrecargaMecanicas sobrecarga = EvaluarSobrecargaMecanicas(
                proy.mecanicasSistemas,
                proy.idGenero,
                proy.idTematica,
                proy.escalaProduccion,
                empleados);

            // --- Calidad General Bruta -> Curva Rendimiento Decreciente -> Bugs y Sobrecarga ---
            float calidadBruta = (puntajeDesarrollo * 0.52f) + (encajeContenido * 0.48f) + bonoSinergiasTotal + (bonoTecnicaQA * 0.45f);
            float calidadCurvada = AplicarCurvaRendimientoDecreciente(calidadBruta);
            float penalizacionBugsGeneral = bugs * PenalizacionPorBugGeneral;
            float calidadGeneral = Mathf.Clamp(calidadCurvada - penalizacionBugsGeneral - sobrecarga.penalizacionNota, 0f, 100f);

            // --- Regla 5: Fatiga de Fórmula y Descanso de Sagas (Modificador Global) ---
            int fatigaGlobal = 0;
            int repsFatiga = 0;
            string motivoFatiga = "";
            if (p.historialEstudio != null && !proy.EsRemake)
            {
                string nombreSagaEval = !string.IsNullOrWhiteSpace(proy.nombreSagaBase)
                    ? proy.nombreSagaBase
                    : proy.nombreVideojuego;
                p.historialEstudio.EvaluarFatigaDeFormula(
                    proy.idGenero,
                    proy.idTematica,
                    nombreSagaEval,
                    proy.tipoProyecto,
                    ano,
                    out fatigaGlobal,
                    out repsFatiga,
                    out motivoFatiga);
            }

            // Evaluación del salto gráfico en Remakes (bono si moderniza gráficos, castigo si no mejora el clásico)
            float ajusteRemakeCritica = 0f;
            string avisoRemakeGrafico = "";
            if (proy.EsRemake)
            {
                SistemaSagasYRemakes.EvaluarSaltoGraficoRemake(proy, out _, out _, out _, out ajusteRemakeCritica, out avisoRemakeGrafico);
                calidadGeneral = Mathf.Clamp(calidadGeneral + (ajusteRemakeCritica * 0.5f), 0f, 100f);
            }

            // --- Enfoques de las 5 Empresas ---
            float ratioDiseno = diseno / (float)Mathf.Max(1, metaAnual * 0.50f);
            float ratioTech = tech / (float)Mathf.Max(1, metaAnual * 0.50f);
            float notaDiseno = AplicarCurvaRendimientoDecreciente(Mathf.Lerp(30f, 98f, Mathf.Clamp01(ratioDiseno / 1.25f)) + (ratioDiseno > 1.25f ? 10f : 0f));
            float notaTech = AplicarCurvaRendimientoDecreciente(Mathf.Lerp(30f, 98f, Mathf.Clamp01(ratioTech / 1.25f)) + (ratioTech > 1.25f ? 10f : 0f));

            // 1. PixelCritics: equilibrio entre Diseño, Tecnología, Sinergias y las 7 pestañas
            float enfoquePixelCritics = AplicarCurvaRendimientoDecreciente(
                (notaDiseno * 0.30f) + (notaTech * 0.30f) + (encajeContenido * 0.40f) + (bonoSinergiasTotal * 0.8f))
                - (bugs * 1.0f) - sobrecarga.penalizacionNota;

            // 2. ArcadePulse: Mecánicas, Mundo/Progresión + Sinergias de género + Puntos de Diseño
            float bonoSinergiaGenero = (proy.sinergiaTematicaGenero.nivel == NivelSinergia.Excelente ? 8f :
                                        proy.sinergiaTematicaGenero.nivel == NivelSinergia.Neutral ? 2f : 0f)
                                       + Mathf.Clamp(proy.evaluacionMecanicas.bonoCalidadResena, 0f, 10f);
            float enfoqueArcadePulse = AplicarCurvaRendimientoDecreciente(
                (notaMecanicas * 0.38f) + (notaMundo * 0.27f) + (notaDiseno * 0.35f) + bonoSinergiaGenero)
                - (bugs * 0.9f) - sobrecarga.penalizacionNota;

            // 3. LoreMaster: Historia, Doblaje, Música/Audio + Sinergia musical (respetando tope por género)
            float bonoSinergiaMusica = proy.sinergiaMusica.tieneSinergia ? 9f : 0f;
            float enfoqueLoreMaster;
            if (perfilReglas.historiaEsOpcional)
            {
                // En géneros sin historia obligatoria (ej. Carreras/Deportes), LoreMaster evalúa Audio/Música y calidad sin castigar ausencia narrativa
                enfoqueLoreMaster = AplicarCurvaRendimientoDecreciente(
                    (notaAudio * 0.55f) + (encajeContenido * 0.45f) + bonoSinergiaMusica)
                    - (bugs * 0.8f);
            }
            else
            {
                enfoqueLoreMaster = AplicarCurvaRendimientoDecreciente(
                    (notaHistoria * 0.42f) + (notaDoblaje * 0.28f) + (notaAudio * 0.30f) + bonoSinergiaMusica)
                    - (bugs * 0.8f);
            }

            // Evaluación de Potencia Gráfica vs. Hardware elegido (Consolas / PC / Móviles)
            ResumenHardwareProyectoCompleto resHardware = PotenciaGraficaHardware.EvaluarProyectoCompleto(proy, ano, p.consolasJuego);

            // 4. TechForge: Pulido/QA (DOBLE castigo por bugs), Puntos de Tecnología, Gráficos/Audio relativos al año y rendimiento en hardware
            float enfoqueTechForge = AplicarCurvaRendimientoDecreciente(
                (notaTech * 0.42f) + (notaGraficos * 0.36f) + (notaAudio * 0.22f) + (bonoTecnicaQA * 0.8f))
                - (bugs * PenalizacionPorBugTechForge)
                - resHardware.penalizacionNotaTechForge
                + ajusteRemakeCritica;

            // 5. PlayerVoice: Hype vs. Calidad entregada, Escala, Modelo de Venta y rendimiento en hardware
            float enfoquePlayerVoice = EvaluarEnfoquePlayerVoice(proy, calidadGeneral, ano)
                - resHardware.penalizacionNotaPlayerVoice;

            // --- Contexto y banderas situacionales para el Generador de Comentarios ---
            ContextoProyectoComentario ctxComentario = new ContextoProyectoComentario
            {
                nombreJuego = proy.nombreVideojuego,
                genero = proy.nombreGenero,
                tematica = proy.nombreTematica,
                nombreConsolaPrincipal = ObtenerNombreConsolaPrincipal(proy, p.consolasJuego, out bool esUltimoTituloConsola)
            };
            BanderasSituacionalesResena banderasBase = new BanderasSituacionalesResena
            {
                tieneFatiga = fatigaGlobal > 0,
                tieneSobrecargaZonaRoja = sobrecarga.zona == ZonaSobrecargaMecanicas.Roja,
                muchosBugs = bugs >= 8,
                sinergiaAlta = proy.sinergiaTematicaGenero.nivel == NivelSinergia.Excelente,
                hypeAltoNotaBaja = false,
                esUltimoTituloConsola = esUltimoTituloConsola
            };
            float hypeProyecto = Mathf.Clamp(proy.porcentajeHypeProyecto, 0f, 100f);

            // --- Generación de las 5 calificaciones (50% General + 50% Enfoque + ±3 aleatorio - Fatiga Global) ---
            System.Random rng = p.semillaAleatoriaOpcional.HasValue
                ? new System.Random(p.semillaAleatoriaOpcional.Value)
                : null;

            // Seleccionar solo 1 o 2 empresas al azar para anexar el remate situacional (evitando repetición en las 5 reseñas)
            HashSet<int> empresasConRemate = GeneradorComentariosResena.SeleccionarEmpresasConRemate(5, rng);

            List<ResenaIndividual> resenas = new List<ResenaIndividual>(5)
            {
                ConstruirResena(EmpresaResena.PixelCritics, "PixelCritics", "Crítica General Equilibrada", calidadGeneral, enfoquePixelCritics, fatigaGlobal, rng, ctxComentario, banderasBase, hypeProyecto, empresasConRemate.Contains(0)),
                ConstruirResena(EmpresaResena.ArcadePulse,  "ArcadePulse",  "Mecánicas, Mundo y Diseño",   calidadGeneral, enfoqueArcadePulse,  fatigaGlobal, rng, ctxComentario, banderasBase, hypeProyecto, empresasConRemate.Contains(1)),
                ConstruirResena(EmpresaResena.LoreMaster,   "LoreMaster",   "Historia, Doblaje y Audio",   calidadGeneral, enfoqueLoreMaster,   fatigaGlobal, rng, ctxComentario, banderasBase, hypeProyecto, empresasConRemate.Contains(2)),
                ConstruirResena(EmpresaResena.TechForge,    "TechForge",    "Tecnología, Gráficos y QA",   calidadGeneral, enfoqueTechForge,    fatigaGlobal, rng, ctxComentario, banderasBase, hypeProyecto, empresasConRemate.Contains(3)),
                ConstruirResena(EmpresaResena.PlayerVoice,  "PlayerVoice",  "Comunidad, Hype y Valor",     calidadGeneral, enfoquePlayerVoice,  fatigaGlobal, rng, ctxComentario, banderasBase, hypeProyecto, empresasConRemate.Contains(4))
            };

            // Nota Final = Promedio exacto de las 5 calificaciones, redondeado a entero (0–100)
            int sumaNotas = 0;
            for (int i = 0; i < resenas.Count; i++) sumaNotas += resenas[i].calificacionFinal;
            int notaFinal = Mathf.Clamp(Mathf.RoundToInt(sumaNotas / 5f), 0, 100);

            // Etiquetas de aviso especial para el modal
            List<string> avisos = new List<string>();
            if (fatigaGlobal > 0 && !string.IsNullOrEmpty(motivoFatiga))
            {
                avisos.Add(motivoFatiga);
            }
            if (sobrecarga.zona == ZonaSobrecargaMecanicas.Roja && !string.IsNullOrEmpty(sobrecarga.etiquetaAviso))
            {
                avisos.Add(sobrecarga.etiquetaAviso);
            }
            else if (sobrecarga.zona == ZonaSobrecargaMecanicas.Amarilla)
            {
                avisos.Add("Zona Amarilla de mecánicas (mayor riesgo de bugs)");
            }
            if (bugs >= 8)
            {
                avisos.Add($"Lanzamiento con {bugs} bugs sin corregir");
            }
            if (resHardware.cantidadRojos > 0 && !string.IsNullOrEmpty(resHardware.resumenAvisoResenas))
            {
                avisos.Add(resHardware.resumenAvisoResenas);
            }
            if (superoRecord)
            {
                avisos.Add($"¡Nuevo récord del estudio en escala {proy.siglaEscalaProduccion}!");
            }
            if (!string.IsNullOrEmpty(avisoRemakeGrafico))
            {
                avisos.Add(avisoRemakeGrafico);
            }
            // Aviso si el precio elegido supera lo aceptado para la escala en esta época
            ModeloPrecioJuego modeloVenta = proy.lanzamiento != null ? proy.lanzamiento.modeloPrecio : ModeloPrecioJuego.PagoPremium;
            int precioElegido = proy.lanzamiento != null ? proy.lanzamiento.precioVentaUSD : PreciosPorEpoca.ObtenerPrecioRecomendado(ano, proy.escalaProduccion);
            ResultadoEvaluacionPrecio evalPrecio = PreciosPorEpoca.EvaluarPrecio(precioElegido, ano, proy.escalaProduccion, modeloVenta);
            if (evalPrecio.esPenalizado && !string.IsNullOrEmpty(evalPrecio.etiquetaImpacto))
            {
                avisos.Add($"Precio: {evalPrecio.etiquetaImpacto}");
            }
            // Aviso de Tendencias / Saturación del Mercado (afecta demanda comercial, no la nota crítica)
            ResultadoEvaluacionTendencia evalTendencia = TendenciasMercado.EvaluarProyectoGlobal(proy.idGenero, proy.idTematica);
            if (!string.IsNullOrEmpty(evalTendencia.etiquetaAvisoResena))
            {
                avisos.Add(evalTendencia.etiquetaAvisoResena);
            }
            // Nota: Los avisos de consolas en fin de ciclo próximo o retiradas se muestran previamente
            // en el modal de alerta pre-lanzamiento (InterfazAlertaLanzamientoConsolas) para evitar
            // duplicados y cortes en la franja de avisos de reseñas.

            long copiasEst = EstimarCopiasVendidasLanzamiento(proy, notaFinal, p.fechaLanzamiento, p.consolasJuego);
            int precioEfectivo = modeloVenta == ModeloPrecioJuego.FreeToPlay
                ? 8 // ARPU estimado inicial F2P
                : evalPrecio.precioUSD;
            float margenPorCopia = Mathf.Max(5f, precioEfectivo - proy.resumenLanzamiento.costoFabricacionPorCopiaUSD);
            float ingresosEst = copiasEst * margenPorCopia;

            return new InformeResenasLanzamiento
            {
                nombreVideojuego = string.IsNullOrWhiteSpace(proy.nombreVideojuego) ? "Proyecto Sin Nombre" : proy.nombreVideojuego,
                anoLanzamiento = ano,
                escala = proy.escalaProduccion,
                puntosDiseno = diseno,
                puntosTecnologia = tech,
                bugsRestantes = bugs,
                metaPuntosEsperada = metaAnual,
                recordPrevioEscala = recordPrevio,
                superoRecordEstudio = superoRecord,
                calidadGeneralBase = calidadGeneral,
                sobrecarga = sobrecarga,
                penalizacionFatigaGlobal = fatigaGlobal,
                repeticionesFatigaSeguidas = repsFatiga,
                motivoFatiga = motivoFatiga,
                resenas = resenas,
                notaFinal = notaFinal,
                categoriaRecepcion = SistemaFansEstudio.ClasificarNota(notaFinal),
                etiquetasAvisoEspeciales = avisos,
                copiasVendidasEstimadas = copiasEst,
                ingresosEstimadosUSD = ingresosEst
            };
        }

        /// <summary>
        /// Estima las copias vendidas del periodo de lanzamiento combinando usuarios interesados (Hype),
        /// Nota Final, escala y multiplicadores por ciclo de consolas (0.330 retiradas / 0.70 fin de ciclo / 1.0 activas).
        /// </summary>
        public static long EstimarCopiasVendidasLanzamiento(
            VideoJuegos.DatosProyectoVideojuego proyecto,
            int notaFinal,
            FechaCalendario fechaLanzamiento,
            ConsolasJuego consolasJuego)
        {
            if (proyecto == null) return 0L;

            long techoEscala = SistemaHype.ObtenerTechoFansPorEscala(proyecto.escalaProduccion);
            long interesados = Math.Max(proyecto.fansEsperandoProyecto, techoEscala / 20L);

            // Conversión de interesados a copias según calidad crítica (0–100)
            float factorNota;
            if (notaFinal >= 90) factorNota = Mathf.Lerp(1.15f, 1.65f, (notaFinal - 90f) / 10f);
            else if (notaFinal >= 71) factorNota = Mathf.Lerp(0.65f, 1.12f, (notaFinal - 71f) / 19f);
            else if (notaFinal >= 60) factorNota = Mathf.Lerp(0.35f, 0.62f, (notaFinal - 60f) / 10f);
            else if (notaFinal >= 40) factorNota = Mathf.Lerp(0.15f, 0.34f, (notaFinal - 40f) / 19f);
            else factorNota = Mathf.Lerp(0.05f, 0.14f, notaFinal / 39f);

            // Promedio de multiplicadores por ciclo de las plataformas elegidas (respetando 0.330 retiradas y 0.70 fin de ciclo)
            float sumaMult = 0f;
            int conteoPlat = 0;

            if (proyecto.lanzamiento != null)
            {
                if (proyecto.lanzamiento.platPC) { sumaMult += 1.0f; conteoPlat++; }
                if (proyecto.lanzamiento.platIOS) { sumaMult += 1.0f; conteoPlat++; }
                if (proyecto.lanzamiento.platAndroid) { sumaMult += 1.0f; conteoPlat++; }
            }

            if (proyecto.resultadosConsolasAlLanzar != null && proyecto.resultadosConsolasAlLanzar.Count > 0)
            {
                for (int i = 0; i < proyecto.resultadosConsolasAlLanzar.Count; i++)
                {
                    sumaMult += proyecto.resultadosConsolasAlLanzar[i].multiplicadorVentasPorCiclo;
                    conteoPlat++;
                }
            }

            float multCicloPromedio = conteoPlat > 0 ? (sumaMult / conteoPlat) : 1.0f;

            // Multiplicador de ventas por relación Precio / Escala / Época (PreciosPorEpoca.cs)
            int anoEval = fechaLanzamiento.EsValida ? fechaLanzamiento.ano : (proyecto.anoLanzamiento >= 2000 ? proyecto.anoLanzamiento : 2000);
            ModeloPrecioJuego modeloVenta = proyecto.lanzamiento != null ? proyecto.lanzamiento.modeloPrecio : ModeloPrecioJuego.PagoPremium;
            int precioEval = proyecto.lanzamiento != null ? proyecto.lanzamiento.precioVentaUSD : PreciosPorEpoca.ObtenerPrecioRecomendado(anoEval, proyecto.escalaProduccion);
            float multPrecioEpoca = PreciosPorEpoca.EvaluarPrecio(precioEval, anoEval, proyecto.escalaProduccion, modeloVenta).multiplicadorVentas;

            // Multiplicador de ventas por compatibilidad gráfica vs. potencia de hardware (Verde / Amarillo / Rojo)
            float multHardware = PotenciaGraficaHardware.EvaluarProyectoCompleto(proyecto, anoEval, consolasJuego).multiplicadorVentasPromedioHardware;

            // Multiplicador de ventas por Tendencias y Modas del Mercado (+20% / +45% auge, -18% / -32% saturado)
            float multTendencia = TendenciasMercado.EvaluarProyectoGlobal(proyecto.idGenero, proyecto.idTematica).multiplicadorVentas;

            return Math.Max(1_000L, (long)Math.Round(interesados * (double)factorNota * (double)multCicloPromedio * (double)multPrecioEpoca * (double)multHardware * (double)multTendencia));
        }

        // =====================================================================
        // HELPERS PRIVADOS DE EVALUACIÓN POR ÁREA Y EMPRESA
        // =====================================================================

        private static ResenaIndividual ConstruirResena(
            EmpresaResena empresa,
            string nombre,
            string enfoqueCorto,
            float calidadGeneral,
            float puntajeEnfoqueBruto,
            int fatigaGlobal,
            System.Random rng,
            ContextoProyectoComentario ctxComentario,
            BanderasSituacionalesResena banderas,
            float hypeProyecto,
            bool permitirRemateSituacional)
        {
            float enfoqueClamped = Mathf.Clamp(puntajeEnfoqueBruto, 0f, 100f);
            int variacion = rng != null ? rng.Next(-3, 4) : UnityEngine.Random.Range(-3, 4);

            // Fórmula oficial: 50% Calidad General + 50% Enfoque + variación (±3) - Fatiga Global
            float combinada = (calidadGeneral * 0.50f) + (enfoqueClamped * 0.50f) + variacion - fatigaGlobal;
            int nota = Mathf.Clamp(Mathf.RoundToInt(combinada), 0, 100);

            return new ResenaIndividual
            {
                empresa = empresa,
                nombreEmpresa = nombre,
                enfoqueCorto = enfoqueCorto,
                puntajeCalidadGeneral = calidadGeneral,
                puntajeEnfoque = enfoqueClamped,
                variacionAleatoria = variacion,
                penalizacionFatigaAplicada = fatigaGlobal,
                calificacionFinal = nota,
                comentario = GeneradorComentariosResena.Generar(
                    empresa,
                    nota,
                    ctxComentario,
                    ConAjusteHype(banderas, hypeProyecto, nota),
                    rng,
                    permitirRemateSituacional)
            };
        }

        private static BanderasSituacionalesResena ConAjusteHype(BanderasSituacionalesResena b, float hype, int nota)
        {
            b.hypeAltoNotaBaja = hype >= 70f && nota <= 70;
            return b;
        }

        private static string ObtenerNombreConsolaPrincipal(
            VideoJuegos.DatosProyectoVideojuego proy,
            ConsolasJuego consolasJuego,
            out bool esUltimoTitulo)
        {
            esUltimoTitulo = false;
            if (proy == null) return "";

            if (proy.resultadosConsolasAlLanzar != null)
            {
                for (int i = 0; i < proy.resultadosConsolasAlLanzar.Count; i++)
                {
                    if (proy.resultadosConsolasAlLanzar[i].ultimoTituloConsola)
                    {
                        esUltimoTitulo = true;
                        return proy.resultadosConsolasAlLanzar[i].nombreConsola;
                    }
                }
            }

            if (proy.lanzamiento != null && proy.lanzamiento.idsConsolasSeleccionadas != null)
            {
                for (int i = 0; i < proy.lanzamiento.idsConsolasSeleccionadas.Count; i++)
                {
                    DatosConsola c = ConsolasJuego.ObtenerConsolaGlobalPorId(proy.lanzamiento.idsConsolasSeleccionadas[i], consolasJuego);
                    if (c != null) return c.nombreConsola;
                }
            }

            return "";
        }

        private static PesosGeneroResena ObtenerPesosPorGenero(string idGenero, PerfilReglasProduccion perfil)
        {
            string g = (idGenero ?? string.Empty).Trim().ToLowerInvariant();

            if (perfil != null && perfil.historiaEsOpcional)
            {
                // Carreras, Deportes, Puzles, Simulación pura: priorizan Mecánicas, Gráficos y Audio
                return new PesosGeneroResena
                {
                    historia = 0.04f,
                    doblaje = 0.04f,
                    graficos = 0.28f,
                    audio = 0.18f,
                    mecanicas = 0.34f,
                    mundo = 0.12f
                };
            }

            if (g.Contains("rpg") || g.Contains("aventura") || g.Contains("narrat") || g.Contains("terror"))
            {
                return new PesosGeneroResena
                {
                    historia = 0.26f,
                    doblaje = 0.14f,
                    graficos = 0.16f,
                    audio = 0.14f,
                    mecanicas = 0.16f,
                    mundo = 0.14f
                };
            }

            if (g.Contains("fps") || g.Contains("shooter") || g.Contains("soulslike") || g.Contains("accion") || g.Contains("plataformas") || g.Contains("battle_royale"))
            {
                return new PesosGeneroResena
                {
                    historia = 0.12f,
                    doblaje = 0.08f,
                    graficos = 0.22f,
                    audio = 0.14f,
                    mecanicas = 0.30f,
                    mundo = 0.14f
                };
            }

            // Equilibrado por defecto
            return new PesosGeneroResena
            {
                historia = 0.18f,
                doblaje = 0.10f,
                graficos = 0.20f,
                audio = 0.14f,
                mecanicas = 0.24f,
                mundo = 0.14f
            };
        }

        private static float EvaluarAreaHistoria(DatosHistoriaProyecto h, PerfilReglasProduccion perfil)
        {
            if (perfil != null && perfil.historiaEsOpcional)
            {
                return 82f; // Tope de utilidad respetado: nunca castigar géneros sin historia
            }
            if (h == null) return 45f;

            int maxPers = perfil != null ? Mathf.Max(1, (int)perfil.maxPersonajes) : 4;
            int maxDur = perfil != null ? Mathf.Max(1, (int)perfil.maxDuracion) : 4;
            int maxCin = perfil != null ? Mathf.Max(1, (int)perfil.maxCinematicas) : 4;

            float rPers = Mathf.Clamp01((int)h.personajes / (float)maxPers);
            float rDur = Mathf.Clamp01((int)h.duracion / (float)maxDur);
            float rCin = Mathf.Clamp01((int)h.cinematicas / (float)maxCin);
            float rDial = Mathf.Clamp01((int)h.sistemaDialogos / 2f);
            float extras = (h.activarCompanerosNPC ? 0.08f : 0f)
                         + (h.activarMultiplesFinales ? 0.08f : 0f)
                         + (h.cantidadMisionesSecundarias >= 8 ? 0.06f : 0f);

            float ratio = Mathf.Clamp01((rPers * 0.28f) + (rDur * 0.26f) + (rCin * 0.24f) + (rDial * 0.22f) + extras);
            return Mathf.Lerp(42f, 98f, ratio);
        }

        private static float EvaluarAreaDoblaje(DatosIdiomasDoblajeProyecto d, PerfilReglasProduccion perfil)
        {
            if (perfil != null && perfil.historiaEsOpcional)
            {
                return 82f;
            }
            if (d == null || !d.activarDoblaje)
            {
                return 58f; // Sin doblaje no destruye la nota, pero limita el techo narrativo
            }

            DatosEmpresaDoblaje emp = IdiomaDoblajeJuegos.ObtenerEmpresaDoblaje(d.indiceEmpresaDoblaje);
            float calidadEstudio = emp != null ? Mathf.Clamp01(emp.calidadVoces / 100f) : 0.5f;
            float idiomasRatio = Mathf.Clamp01(d.ContarIdiomasActivos() / 4f);
            return Mathf.Lerp(58f, 98f, (calidadEstudio * 0.70f) + (idiomasRatio * 0.30f));
        }

        private static float EvaluarAreaGraficosRelativoAlAno(
            DatosCalidadGraficaProyecto g,
            PerfilReglasProduccion perfil,
            int anoActual)
        {
            if (g == null) return 50f;

            // Evaluar cada parámetro RELATIVO al máximo disponible en ese año (nunca castiga tech futura)
            float sum = 0f;
            int count = 0;

            void Acumular(int actual, int maxAno)
            {
                if (maxAno <= 0) return;
                sum += Mathf.Clamp01(actual / (float)maxAno);
                count++;
            }

            Acumular((int)g.texturas,        (int)ReglasProduccion.ObtenerMaxTexturasPorAno(anoActual));
            Acumular((int)g.iluminacion,     (int)ReglasProduccion.ObtenerMaxIluminacionPorAno(anoActual));
            Acumular(g.activarSombras ? (int)g.sombras : 0, (int)ReglasProduccion.ObtenerMaxSombrasPorAno(anoActual));
            Acumular((int)g.efectosVisuales, (int)ReglasProduccion.ObtenerMaxEfectosVisualesPorAno(anoActual));
            Acumular((int)g.fisica,          (int)ReglasProduccion.ObtenerMaxFisicaPorAno(anoActual));
            Acumular((int)g.animaciones,     (int)ReglasProduccion.ObtenerMaxAnimacionesPorAno(anoActual));

            if (anoActual >= 2011)
            {
                Acumular((int)g.reflejos, (int)ReglasProduccion.ObtenerMaxReflejosPorAno(anoActual));
            }
            if (anoActual >= 2004)
            {
                Acumular((int)g.clima, (int)ReglasProduccion.ObtenerMaxClimaPorAno(anoActual));
            }

            float ratio = count > 0 ? Mathf.Clamp01(sum / count) : 0.5f;
            return Mathf.Lerp(45f, 98f, ratio);
        }

        private static float EvaluarAreaAudioRelativoAlAno(DatosMusicaAudioProyecto a, int anoActual)
        {
            if (a == null) return 55f;

            int maxTechAudio = anoActual >= MusicaAudioJuego.AnoAudioEspacial3DAtmos ? 3
                             : anoActual >= MusicaAudioJuego.AnoEnvolvente71Binaural ? 2
                             : anoActual >= MusicaAudioJuego.AnoEnvolvente51 ? 1
                             : 0;

            float rTech = maxTechAudio > 0 ? Mathf.Clamp01((int)a.tecnologiaAudio / (float)maxTechAudio) : 1f;
            float rComp = Mathf.Clamp01((int)a.composicionMusical / 6f);
            float rSfx = Mathf.Clamp01((int)a.efectosSonidoSFX / 2f);
            float rPistas = Mathf.Clamp01((a.cantidadPistasOST - MusicaAudioJuego.MinPistasOST) / 25f);
            float extra = (a.activarMusicaDinamica ? 0.08f : 0f) + (a.activarAcusticaDinamica ? 0.08f : 0f);

            float ratio = Mathf.Clamp01((rComp * 0.34f) + (rTech * 0.26f) + (rSfx * 0.24f) + (rPistas * 0.16f) + extra);
            return Mathf.Lerp(48f, 98f, ratio);
        }

        private static float EvaluarAreaMecanicas(VideoJuegos.DatosProyectoVideojuego proy)
        {
            if (proy == null) return 50f;
            var ev = proy.evaluacionMecanicas;

            float coberturaEsenciales = ev.esencialesTotales > 0
                ? Mathf.Clamp01(ev.esencialesActivas / (float)ev.esencialesTotales)
                : 0.85f;
            float sinergiasFactor = Mathf.Clamp01(ev.sinergiasActivas / 3f);

            float baseNota = Mathf.Lerp(42f, 96f, (coberturaEsenciales * 0.72f) + (sinergiasFactor * 0.28f));
            return Mathf.Clamp(baseNota - ev.penalizacionResenaFaltantes, 20f, 100f);
        }

        private static float EvaluarAreaMundo(
            DatosMundoProgresionProyecto m,
            ResumenMundoProgresion res,
            string idGenero,
            string idTematica)
        {
            if (m == null) return 55f;

            float rMapa = Mathf.Clamp01((int)m.estructuraMapa / 3f);
            float rBiomas = Mathf.Clamp01((int)m.variedadBiomas / 3f);

            // Un entorno cerrado único (ej. nave espacial, mansión o estación) encaja perfecto en géneros/temáticas cerradas
            if (m.variedadBiomas == VariedadBiomas.EntornoCerradoUnico)
            {
                string gen = (idGenero ?? string.Empty).Trim().ToLowerInvariant();
                string tem = (idTematica ?? string.Empty).Trim().ToLowerInvariant();
                bool encajaLugarCerrado =
                    gen.Contains("survival_horror") || gen.Contains("sigilo") || gen.Contains("novela_visual") ||
                    gen.Contains("aventura_narrativa") || gen.Contains("lucha") || gen.Contains("deport") ||
                    gen.Contains("puzzle") || gen.Contains("simulador") ||
                    tem.Contains("terror") || tem.Contains("horror") || tem.Contains("espacial") ||
                    tem.Contains("misterio") || tem.Contains("detective") || tem.Contains("espionaje") ||
                    tem.Contains("zombi") || tem.Contains("escolar") || tem.Contains("hospital");

                rBiomas = encajaLugarCerrado ? 0.85f : 0.35f;
            }

            float rNiveles = Mathf.Clamp01((int)m.disenoNiveles / 2f);
            float rSecretos = Mathf.Clamp01((int)m.secretosColeccionables / 2f);
            float extras = (m.activarLogrosTrofeos ? 0.06f : 0f)
                         + (m.activarContenidoPostGame ? 0.08f : 0f)
                         + (m.activarNuevaPartidaPlus ? 0.06f : 0f);

            float ratio = Mathf.Clamp01((rMapa * 0.25f) + (rBiomas * 0.22f) + (rNiveles * 0.28f) + (rSecretos * 0.25f) + extras);
            return Mathf.Clamp(Mathf.Lerp(48f, 95f, ratio) + res.bonoNotaCritica, 30f, 100f);
        }

        private static float CalcularBonoSinergiasTotal(VideoJuegos.DatosProyectoVideojuego proy)
        {
            if (proy == null) return 0f;

            float bono = 0f;
            if (proy.sinergiaTematicaGenero.nivel == NivelSinergia.Excelente) bono += 6.5f;
            else if (proy.sinergiaTematicaGenero.nivel == NivelSinergia.Neutral) bono += 1.5f;

            if (proy.sinergiaMusica.tieneSinergia) bono += 4.5f;
            bono += Mathf.Clamp(proy.evaluacionMecanicas.bonoCalidadResena, 0f, 8f);
            bono += Mathf.Clamp(proy.resumenMundoProgresion.bonoNotaCritica, 0f, 6f);
            return bono;
        }

        /// <summary>
        /// Enfoque PlayerVoice: evalúa Hype vs. Calidad entregada, Escala y Modelo de Venta.
        /// Castiga decepciones de alto Hype (prometer demasiado y entregar poco) y monetización agresiva.
        /// </summary>
        private static float EvaluarEnfoquePlayerVoice(
            VideoJuegos.DatosProyectoVideojuego proy,
            float calidadGeneral,
            int anoActual)
        {
            float puntaje = calidadGeneral;
            if (proy == null) return puntaje;

            float hype = Mathf.Clamp(proy.porcentajeHypeProyecto, 0f, 100f);

            // 1. Expectativa (Hype) vs. Calidad entregada
            if (hype >= 70f && calidadGeneral < hype - 12f)
            {
                // Decepción por sobre-promesa (alto Hype, calidad inferior)
                float brecha = (hype - 12f) - calidadGeneral;
                puntaje -= Mathf.Clamp(brecha * 0.45f, 3f, 22f);
            }
            else if (calidadGeneral >= hype + 10f && calidadGeneral >= 72f)
            {
                // Sorpresa positiva de la comunidad (boca a boca)
                puntaje += Mathf.Clamp((calidadGeneral - hype) * 0.18f, 2f, 8f);
            }

            // 2. Modelo de Venta y Monetización agresiva
            bool esPremium = proy.lanzamiento == null || proy.lanzamiento.modeloPrecio == ModeloPrecioJuego.PagoPremium;
            int precioMax = LanzamientosJuegos.ObtenerPrecioMaximoPorAno(anoActual);
            int precio = proy.lanzamiento != null ? proy.lanzamiento.precioVentaUSD : 40;

            if (proy.juegoComoServicio != null && proy.juegoComoServicio.activarJuegoComoServicio)
            {
                int opcionesMonet = proy.juegoComoServicio.ContarOpcionesActivas();
                bool tieneGacha = proy.juegoComoServicio.sistemaGacha;

                if (esPremium)
                {
                    // Monetización agresiva dentro de un juego de pago completo: fuerte rechazo de jugadores
                    if (tieneGacha) puntaje -= 12f;
                    if (opcionesMonet >= 3) puntaje -= (opcionesMonet - 2) * 3.5f;
                    if (proy.juegoComoServicio.suscripcionMensual && precio >= precioMax) puntaje -= 6f;
                }
                else
                {
                    // Free-to-Play: tolera cosméticos, pero castiga Gacha abusivo si la calidad no acompaña
                    if (tieneGacha && calidadGeneral < 75f) puntaje -= 7f;
                }
            }

            // 3. Relación Precio / Escala / Época (evaluada de forma centralizada por PreciosPorEpoca)
            ModeloPrecioJuego modeloPrecio = proy.lanzamiento != null ? proy.lanzamiento.modeloPrecio : ModeloPrecioJuego.PagoPremium;
            ResultadoEvaluacionPrecio evalPrecio = PreciosPorEpoca.EvaluarPrecio(precio, anoActual, proy.escalaProduccion, modeloPrecio);
            if (esPremium)
            {
                if (evalPrecio.ajusteNotaComunidad < 0f || calidadGeneral >= 65f)
                {
                    puntaje += evalPrecio.ajusteNotaComunidad;
                }
            }

            return Mathf.Clamp(puntaje, 0f, 100f);
        }
    }
}
