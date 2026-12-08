using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    [Serializable]
    public class RegistroLanzamientoEstudio
    {
        public string nombreJuego = "";
        public string claveSaga = "";
        public string idGenero = "";
        public string idTematica = "";
        public int anoLanzamiento = 2000;
        public EscalaProduccion escala = EscalaProduccion.Indie;
        public int notaFinal = 0;
        public int puntosTotalesDesarrollo = 0;
    }

    [Serializable]
    public class DatosPersistenciaResenas
    {
        public int recordPuntosIndie = 0;
        public int recordPuntosDobleA = 0;
        public int recordPuntosTripleA = 0;
        public List<RegistroLanzamientoEstudio> historialLanzamientos = new List<RegistroLanzamientoEstudio>();
    }

    /// <summary>
    /// Gestiona por partida el historial reciente de lanzamientos (para Fatiga de Fórmula y descanso de sagas)
    /// y los récords de puntos de desarrollo del estudio por escala (para el Estándar Móvil).
    /// Se guarda y carga por ranura de partida (aislado entre partidas).
    /// </summary>
    [Serializable]
    public class HistorialEstudioResenas
    {
        public const int AnosDescansoSaga = 2;
        public const int PenalizacionFatigaNivel1 = 5;
        public const int PenalizacionFatigaNivel2 = 9;
        public const int PenalizacionFatigaMaxima = 12;

        [SerializeField] private int recordPuntosIndie = 0;
        [SerializeField] private int recordPuntosDobleA = 0;
        [SerializeField] private int recordPuntosTripleA = 0;
        [SerializeField] private List<RegistroLanzamientoEstudio> historialLanzamientos = new List<RegistroLanzamientoEstudio>();

        public int RecordPuntosIndie => recordPuntosIndie;
        public int RecordPuntosDobleA => recordPuntosDobleA;
        public int RecordPuntosTripleA => recordPuntosTripleA;
        public IReadOnlyList<RegistroLanzamientoEstudio> HistorialLanzamientos => historialLanzamientos;

        public void ReiniciarParaNuevaPartida()
        {
            recordPuntosIndie = 0;
            recordPuntosDobleA = 0;
            recordPuntosTripleA = 0;
            if (historialLanzamientos == null) historialLanzamientos = new List<RegistroLanzamientoEstudio>();
            else historialLanzamientos.Clear();
        }

        public int ObtenerRecordPuntosPorEscala(EscalaProduccion escala) => escala switch
        {
            EscalaProduccion.TripleA => recordPuntosTripleA,
            EscalaProduccion.DobleA  => recordPuntosDobleA,
            _                        => recordPuntosIndie
        };

        public bool ActualizarRecordSiSupera(EscalaProduccion escala, int puntosTotales)
        {
            int pts = Mathf.Max(0, puntosTotales);
            int actual = ObtenerRecordPuntosPorEscala(escala);
            if (pts <= actual) return false;

            switch (escala)
            {
                case EscalaProduccion.TripleA: recordPuntosTripleA = pts; break;
                case EscalaProduccion.DobleA:  recordPuntosDobleA = pts; break;
                default:                       recordPuntosIndie = pts; break;
            }
            return true;
        }

        /// <summary>
        /// Evalúa la regla de Fatiga de Fórmula y Descanso de Sagas:
        /// - Repetición consecutiva de la misma combinación (Género + Temática) sin 2+ años de descanso,
        ///   o lanzamiento de secuela/saga con < 2 años de diferencia:
        ///   1.ª repetición seguida (o secuela < 2 años): -5 pts
        ///   2.ª repetición seguida:                      -9 pts
        ///   3.ª o más seguidas:                          -12 pts (tope máximo)
        /// - Con >= 2 años de descanso, la penalización es 0.
        /// </summary>
        public void EvaluarFatigaDeFormula(
            string idGenero,
            string idTematica,
            string nombreJuego,
            TipoProyectoHype tipoProyecto,
            int anoActual,
            out int penalizacionGlobal,
            out int repeticionesSeguidas,
            out string motivoFatiga)
        {
            penalizacionGlobal = 0;
            repeticionesSeguidas = 0;
            motivoFatiga = "";

            if (historialLanzamientos == null || historialLanzamientos.Count == 0)
            {
                return;
            }

            string genNorm = Normalizar(idGenero);
            string temNorm = Normalizar(idTematica);
            string sagaNorm = ExtraerClaveSaga(nombreJuego);

            // 1. Contar repeticiones consecutivas recientes de (Género + Temática) sin descanso >= 2 años
            int rachaFormula = 0;
            int anoReferencia = anoActual;
            for (int i = historialLanzamientos.Count - 1; i >= 0; i--)
            {
                RegistroLanzamientoEstudio reg = historialLanzamientos[i];
                if (reg == null) continue;

                bool mismaFormula = !string.IsNullOrEmpty(genNorm) &&
                                    !string.IsNullOrEmpty(temNorm) &&
                                    Normalizar(reg.idGenero) == genNorm &&
                                    Normalizar(reg.idTematica) == temNorm;

                if (!mismaFormula)
                {
                    break;
                }

                int diferenciaAnos = anoReferencia - reg.anoLanzamiento;
                if (diferenciaAnos >= AnosDescansoSaga)
                {
                    // Con 2 o más años de descanso, se rompe la fatiga
                    break;
                }

                rachaFormula++;
                anoReferencia = reg.anoLanzamiento;
            }

            // 2. Verificar descanso de saga/secuela (< 2 años desde entrega anterior de la misma saga)
            int rachaSagaRapida = 0;
            bool esSecuelaOSaga = tipoProyecto == TipoProyectoHype.Secuela || tipoProyecto == TipoProyectoHype.Remake;
            if (!string.IsNullOrEmpty(sagaNorm))
            {
                int anoRefSaga = anoActual;
                for (int i = historialLanzamientos.Count - 1; i >= 0; i--)
                {
                    RegistroLanzamientoEstudio reg = historialLanzamientos[i];
                    if (reg == null) continue;

                    string regSaga = !string.IsNullOrEmpty(reg.claveSaga) ? reg.claveSaga : ExtraerClaveSaga(reg.nombreJuego);
                    if (regSaga != sagaNorm) continue;

                    int diff = anoRefSaga - reg.anoLanzamiento;
                    if (diff < AnosDescansoSaga)
                    {
                        rachaSagaRapida++;
                        anoRefSaga = reg.anoLanzamiento;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            // Si está marcada explícitamente como Secuela y comparte fórmula reciente < 2 años aunque cambie el título,
            // también se contempla por la racha de fórmula.
            if (esSecuelaOSaga && rachaSagaRapida == 0 && rachaFormula > 0)
            {
                rachaSagaRapida = rachaFormula;
            }

            repeticionesSeguidas = Mathf.Max(rachaFormula, rachaSagaRapida);
            if (repeticionesSeguidas <= 0)
            {
                return;
            }

            if (repeticionesSeguidas == 1) penalizacionGlobal = PenalizacionFatigaNivel1;
            else if (repeticionesSeguidas == 2) penalizacionGlobal = PenalizacionFatigaNivel2;
            else penalizacionGlobal = PenalizacionFatigaMaxima;

            if (rachaSagaRapida >= rachaFormula && rachaSagaRapida > 0 && !string.IsNullOrEmpty(sagaNorm))
            {
                motivoFatiga = $"Fatiga de saga sin descanso (-{penalizacionGlobal})";
            }
            else
            {
                motivoFatiga = $"Fatiga de fórmula (-{penalizacionGlobal})";
            }
        }

        public void RegistrarLanzamiento(
            string nombreJuego,
            string idGenero,
            string idTematica,
            int anoLanzamiento,
            EscalaProduccion escala,
            int notaFinal,
            int puntosTotalesDesarrollo)
        {
            if (historialLanzamientos == null) historialLanzamientos = new List<RegistroLanzamientoEstudio>();

            historialLanzamientos.Add(new RegistroLanzamientoEstudio
            {
                nombreJuego = nombreJuego ?? "",
                claveSaga = ExtraerClaveSaga(nombreJuego),
                idGenero = idGenero ?? "",
                idTematica = idTematica ?? "",
                anoLanzamiento = anoLanzamiento,
                escala = escala,
                notaFinal = Mathf.Clamp(notaFinal, 0, 100),
                puntosTotalesDesarrollo = Mathf.Max(0, puntosTotalesDesarrollo)
            });

            // Conservar un historial acotado y liviano en guardado (últimos 40 lanzamientos)
            if (historialLanzamientos.Count > 40)
            {
                historialLanzamientos.RemoveRange(0, historialLanzamientos.Count - 40);
            }

            ActualizarRecordSiSupera(escala, puntosTotalesDesarrollo);
        }

        public DatosPersistenciaResenas ExportarDatos()
        {
            DatosPersistenciaResenas datos = new DatosPersistenciaResenas
            {
                recordPuntosIndie = recordPuntosIndie,
                recordPuntosDobleA = recordPuntosDobleA,
                recordPuntosTripleA = recordPuntosTripleA,
                historialLanzamientos = new List<RegistroLanzamientoEstudio>()
            };

            if (historialLanzamientos != null)
            {
                for (int i = 0; i < historialLanzamientos.Count; i++)
                {
                    var r = historialLanzamientos[i];
                    if (r == null) continue;
                    datos.historialLanzamientos.Add(new RegistroLanzamientoEstudio
                    {
                        nombreJuego = r.nombreJuego,
                        claveSaga = r.claveSaga,
                        idGenero = r.idGenero,
                        idTematica = r.idTematica,
                        anoLanzamiento = r.anoLanzamiento,
                        escala = r.escala,
                        notaFinal = r.notaFinal,
                        puntosTotalesDesarrollo = r.puntosTotalesDesarrollo
                    });
                }
            }

            return datos;
        }

        public void ImportarDatos(DatosPersistenciaResenas datos)
        {
            ReiniciarParaNuevaPartida();
            if (datos == null) return;

            recordPuntosIndie = Mathf.Max(0, datos.recordPuntosIndie);
            recordPuntosDobleA = Mathf.Max(0, datos.recordPuntosDobleA);
            recordPuntosTripleA = Mathf.Max(0, datos.recordPuntosTripleA);

            if (datos.historialLanzamientos != null)
            {
                for (int i = 0; i < datos.historialLanzamientos.Count; i++)
                {
                    if (datos.historialLanzamientos[i] != null)
                    {
                        historialLanzamientos.Add(datos.historialLanzamientos[i]);
                    }
                }
            }
        }

        /// <summary>
        /// Normaliza el nombre de un juego para detectar entregas de la misma saga/IP
        /// (ej. "Dark Princess", "Dark Princess 2", "Dark Princess III", "Dark Princess Remake" -> "darkprincess").
        /// </summary>
        public static string ExtraerClaveSaga(string nombreJuego)
        {
            if (string.IsNullOrWhiteSpace(nombreJuego)) return "";

            string limpio = nombreJuego.Trim().ToLowerInvariant();
            // Cortar subtítulos después de ':' o '-'
            int idxDosPuntos = limpio.IndexOf(':');
            if (idxDosPuntos > 2) limpio = limpio.Substring(0, idxDosPuntos);

            // Quitar palabras clave de edición/secuela y números romanos/arábigos al final
            limpio = Regex.Replace(limpio, @"\b(remake|remastered|remaster|definitive|edition|reloaded|reborn|returns|part|parte|chapter|episodio|episode)\b", " ");
            limpio = Regex.Replace(limpio, @"(\s+([ivxlcdm]+|\d+))+$", "");
            limpio = Regex.Replace(limpio, @"[^a-z0-9]", "");
            return limpio;
        }

        private static string Normalizar(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? "" : s.Trim().ToLowerInvariant();
        }
    }
}
