using System;
using System.Collections.Generic;
using GameStudioDeals.UI.MainMenu;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public class Exclusividad : MonoBehaviour
    {
        // Arreglo con las empresas de consolas
        private readonly string[] nombresEmpresas = { "Sonymax", "Microbox", "Ninvento", "Segaia" };

        [Header("Exclusividades")]
        [SerializeField] private List<Empresas> exclusividadDisponibles = new List<Empresas>();
        [SerializeField] private List<Empresas> exclusividadFirmadas = new List<Empresas>();

        [Header("Reputación y Conflictos")]
        [SerializeField] private int conflictosAcumulados = 0;

        [Header("Referencias del Sistema")]
        [SerializeField] private StudioHUDController studioHudController;

        private float _ultimoPorcentajeHype = 0f;

        public IReadOnlyList<Empresas> ExclusividadDisponibles => exclusividadDisponibles;
        public IReadOnlyList<Empresas> ExclusividadFirmadas => exclusividadFirmadas;
        public int ConflictosAcumulados => conflictosAcumulados;
        public float UltimoPorcentajeHype => _ultimoPorcentajeHype;

        /// <summary>
        /// Factor de confianza comercial de las empresas (1.0 = sin conflictos; baja 15% por cada cancelación hasta un mínimo de 0.40).
        /// </summary>
        public float FactorConfianza => Mathf.Max(0.40f, 1f - (conflictosAcumulados * 0.15f));

        public const long HypeMaximoFans = 10_000_000L;

        public event Action OnExclusividadesActualizadas;

        private void Awake()
        {
            ResolverReferencias();
        }

        private void ResolverReferencias()
        {
            if (studioHudController == null)
            {
                studioHudController = GetComponent<StudioHUDController>() ?? FindAnyObjectByType<StudioHUDController>();
            }
        }

        public float AyudaHype(long fansEsperando)
        {
            return Mathf.Clamp((fansEsperando / (float)HypeMaximoFans) * 100f, 0f, 100f);
        }

        public void GenerarOfertasPorHype(long fansEsperando)
        {
            float porcentajeHype = AyudaHype(fansEsperando);
            _ultimoPorcentajeHype = porcentajeHype;

            exclusividadDisponibles.Clear();

            int minPuntos;
            int maxPuntos;

            float minDinero;
            float maxDinero;

            int minAnos;
            int maxAnos;

            int minOfertas;
            int maxOfertas;

            if (porcentajeHype < 50f)
            {
                Debug.Log("[Exclusividad] No hay suficiente Hype para firmar una exclusividad (mínimo 50%).");
                OnExclusividadesActualizadas?.Invoke();
                return;
            }
            else if (porcentajeHype <= 59f)
            {
                minPuntos = 20;
                maxPuntos = 30;

                minDinero = 500_000f;
                maxDinero = 1_000_000f;

                minAnos = 1;
                maxAnos = 2;

                minOfertas = 1;
                maxOfertas = 2;
            }
            else if (porcentajeHype <= 69f)
            {
                minPuntos = 30;
                maxPuntos = 40;

                minDinero = 1_000_000f;
                maxDinero = 5_000_000f;

                minAnos = 2;
                maxAnos = 3;

                minOfertas = 2;
                maxOfertas = 3;
            }
            else if (porcentajeHype <= 79f)
            {
                minPuntos = 50;
                maxPuntos = 70;

                minDinero = 10_000_000f;
                maxDinero = 50_000_000f;

                minAnos = 3;
                maxAnos = 4;

                minOfertas = 2;
                maxOfertas = 3;
            }
            else
            {
                minPuntos = 71;
                maxPuntos = 100;

                minDinero = 51_000_000f;
                maxDinero = 100_000_000f;

                minAnos = 0; // 0 = Exclusividad Permanente
                maxAnos = 0;

                minOfertas = 3;
                maxOfertas = nombresEmpresas.Length;
            }

            // Mezclar empresas disponibles para evitar ofertas duplicadas de la misma compañía
            List<string> empresasDisponibles = new List<string>(nombresEmpresas);
            for (int i = empresasDisponibles.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                string temp = empresasDisponibles[i];
                empresasDisponibles[i] = empresasDisponibles[j];
                empresasDisponibles[j] = temp;
            }

            int cantidadOfertas = Mathf.Clamp(UnityEngine.Random.Range(minOfertas, maxOfertas + 1), 1, empresasDisponibles.Count);
            float factorConfianza = FactorConfianza;

            for (int i = 0; i < cantidadOfertas; i++)
            {
                string nombreEmpresa = empresasDisponibles[i];

                int puntosBase = UnityEngine.Random.Range(minPuntos, maxPuntos + 1);
                int puntosFinales = Mathf.Max(5, Mathf.RoundToInt(puntosBase * factorConfianza));

                float dineroBase = UnityEngine.Random.Range(minDinero, maxDinero);
                // Redondear a múltiplos de $10,000 USD para cifras limpias en UI
                float dineroFinal = Mathf.Round((dineroBase * factorConfianza) / 10_000f) * 10_000f;

                int duracion = (minAnos == 0 && maxAnos == 0)
                    ? 0
                    : UnityEngine.Random.Range(minAnos, maxAnos + 1);

                Empresas nuevaOferta = new Empresas(nombreEmpresa, puntosFinales, dineroFinal, duracion);
                exclusividadDisponibles.Add(nuevaOferta);
            }

            Debug.Log($"[Exclusividad] Generadas {exclusividadDisponibles.Count} oferta(s) con Hype {porcentajeHype:0.#}% (Confianza: {Mathf.RoundToInt(factorConfianza * 100f)}%).");
            OnExclusividadesActualizadas?.Invoke();
        }

        /// <summary>
        /// Acepta una oferta de exclusividad disponible, la mueve a exclusividadFirmadas
        /// y suma los puntos de investigación y el dinero en USD al estudio.
        /// </summary>
        public bool AceptarExclusividad(int indiceOferta)
        {
            if (indiceOferta < 0 || indiceOferta >= exclusividadDisponibles.Count)
            {
                return false;
            }

            ResolverReferencias();

            Empresas elegida = exclusividadDisponibles[indiceOferta];
            exclusividadDisponibles.RemoveAt(indiceOferta);
            exclusividadFirmadas.Add(elegida);

            if (studioHudController != null)
            {
                studioHudController.SumarDinero((long)Mathf.Round(elegida.pagoExclusividadUSD));
                studioHudController.SumarPuntosInvestigacion(elegida.pntInvestigacion);
            }

            Debug.Log($"[Exclusividad] Contrato firmado con {elegida.nombreEmpresa} ({elegida.ObtenerTextoDuracion()}): +${elegida.pagoExclusividadUSD:N0} USD y +{elegida.pntInvestigacion} PTS.");
            OnExclusividadesActualizadas?.Invoke();
            return true;
        }

        /// <summary>
        /// Cancela una exclusividad ya firmada. Incrementa los conflictos acumulados,
        /// reduciendo el pago y los puntos de investigación que ofrecerán las empresas en el futuro.
        /// </summary>
        public bool CancelarExclusividad(int indiceFirmada)
        {
            if (indiceFirmada < 0 || indiceFirmada >= exclusividadFirmadas.Count)
            {
                return false;
            }

            Empresas cancelada = exclusividadFirmadas[indiceFirmada];
            exclusividadFirmadas.RemoveAt(indiceFirmada);
            conflictosAcumulados++;

            Debug.Log($"[Exclusividad] Exclusividad con {cancelada.nombreEmpresa} cancelada. Conflictos acumulados: {conflictosAcumulados} (Confianza comercial: {Mathf.RoundToInt(FactorConfianza * 100f)}%).");
            OnExclusividadesActualizadas?.Invoke();
            return true;
        }

        // Botones de prueba rápida en el Inspector (clic derecho en el componente)
        [ContextMenu("Probar Hype 55% (5.5M fans)")]
        private void ProbarHype55() => GenerarOfertasPorHype(5_500_000L);

        [ContextMenu("Probar Hype 75% (7.5M fans)")]
        private void ProbarHype75() => GenerarOfertasPorHype(7_500_000L);

        [ContextMenu("Probar Hype 95% (9.5M fans)")]
        private void ProbarHype95() => GenerarOfertasPorHype(9_500_000L);
    }

    // Plataformas en el que saldra
    [Serializable]
    public class Empresas
    {
        public string nombreEmpresa;
        public int pntInvestigacion;
        public float pagoExclusividadUSD;
        public int duracionAnos;

        public bool EsPermanente => duracionAnos <= 0;

        public Empresas(string nombreEmpresa, int pntInvestigacion, float pagoExclusividadUSD, int duracionAnos)
        {
            this.nombreEmpresa = nombreEmpresa;
            this.pntInvestigacion = pntInvestigacion;
            this.pagoExclusividadUSD = pagoExclusividadUSD;
            this.duracionAnos = duracionAnos;
        }

        public string ObtenerTextoDuracion()
        {
            if (duracionAnos <= 0)
            {
                return "Permanente";
            }
            return duracionAnos == 1 ? "1 año" : $"{duracionAnos} años";
        }
    }
}
