using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    public class Empleados : MonoBehaviour
    {
        private string[] nombres =
        {
            "Jackson", "Michael", "Steve", "Bill", "Matthew", "Mark",
            "Steven", "Sarah", "James", "Paul", "Isabella", "Emily",
            "Sophia", "Olivia", "Charlotte"
        };

        private string[] apellidos =
        {
            "Jones", "Taylor", "Williams", "Brown", "Davis", "Miller",
            "Wilson", "Moore", "Thomas", "Jackson", "White", "Harris",
            "Martin", "Thompson", "Garcia", "Martinez", "Robinson",
            "Clark", "Rodriguez", "Davies"
        };

        [Header("Personal del Estudio")]
        [SerializeField] private List<Trabajadores> candidatosDisponibles = new List<Trabajadores>();
        [SerializeField] private List<Trabajadores> personalContratado = new List<Trabajadores>();

        public IReadOnlyList<Trabajadores> CandidatosDisponibles => candidatosDisponibles;
        public IReadOnlyList<Trabajadores> PersonalContratado => personalContratado;

        /// <summary>
        /// Genera 3 candidatos aleatorios según el nivel del ojeador/contratista (1, 2 o 3).
        /// </summary>
        public void GenerarCandidatos(int nivel)
        {
            int minNivel;
            int maxNivel;

            if (nivel == 1)
            {
                minNivel = 50;
                maxNivel = 59;
            }
            else if (nivel == 2)
            {
                minNivel = 60;
                maxNivel = 69;
            }
            else
            {
                minNivel = 70;
                maxNivel = 80;
            }

            // Limpia los candidatos anteriores antes de traer 3 nuevos
            candidatosDisponibles.Clear();

            for (int i = 0; i < 3; i++)
            {
                string nombre = nombres[UnityEngine.Random.Range(0, nombres.Length)];
                string apellido = apellidos[UnityEngine.Random.Range(0, apellidos.Length)];
                string nombreCompleto = $"{nombre} {apellido}";

                int codigo = UnityEngine.Random.Range(minNivel, maxNivel + 1);
                int diseno = UnityEngine.Random.Range(minNivel, maxNivel + 1);
                int velocidad = UnityEngine.Random.Range(minNivel, maxNivel + 1);

                // Ajusta el * 100f si quieres sueldos más altos acordes a tu economía en USD
                float sueldoMensual = Mathf.RoundToInt(((codigo + diseno + velocidad) / 3f) * 100f);

                Trabajadores nuevoCandidato = new Trabajadores(nombreCompleto, codigo, diseno, velocidad, sueldoMensual);
                candidatosDisponibles.Add(nuevoCandidato);
            }
        }

        /// <summary>
        /// Conector para la futura UI: mueve un candidato a la lista de personal contratado.
        /// </summary>
        public bool ContratarCandidato(int indiceCandidato)
        {
            if (indiceCandidato < 0 || indiceCandidato >= candidatosDisponibles.Count)
            {
                return false;
            }

            Trabajadores elegido = candidatosDisponibles[indiceCandidato];
            candidatosDisponibles.RemoveAt(indiceCandidato);
            personalContratado.Add(elegido);
            return true;
        }

        // Botones de prueba rápida en el Inspector (clic derecho en el componente)
        [ContextMenu("Probar Ojeador Nivel 1")]
        private void ProbarNivel1() => GenerarCandidatos(1);

        [ContextMenu("Probar Ojeador Nivel 2")]
        private void ProbarNivel2() => GenerarCandidatos(2);

        [ContextMenu("Probar Ojeador Nivel 3")]
        private void ProbarNivel3() => GenerarCandidatos(3);
    }

    [Serializable]
    public class Trabajadores
    {
        public string nombreCompleto;
        public int codigo;
        public int diseno;
        public int velocidad;
        public float sueldoMensual;

        public Trabajadores(string nombreCompleto, int codigo, int diseno, int velocidad, float sueldoMensual)
        {
            this.nombreCompleto = nombreCompleto;
            this.codigo = codigo;
            this.diseno = diseno;
            this.velocidad = velocidad;
            this.sueldoMensual = sueldoMensual;
        }
    }
}