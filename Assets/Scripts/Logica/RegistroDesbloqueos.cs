using System;
using System.Collections.Generic;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Clase OOP reutilizable para almacenar, validar y persistir desbloqueos permanentes por prefijo
    /// (evita duplicar HashSet, bucles de carga y filtros en cada módulo de producción).
    /// </summary>
    public sealed class RegistroDesbloqueos
    {
        private readonly HashSet<string> _ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly string[] _prefijosAceptados;

        public RegistroDesbloqueos(params string[] prefijosAceptados)
        {
            _prefijosAceptados = prefijosAceptados ?? Array.Empty<string>();
        }

        public bool EstaDesbloqueado(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && _ids.Contains(id.Trim());
        }

        public void Desbloquear(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            _ids.Add(id.Trim());
        }

        public List<string> ObtenerIds()
        {
            return new List<string>(_ids);
        }

        public void Limpiar()
        {
            _ids.Clear();
        }

        public void CargarDesde(IEnumerable<string> ids)
        {
            _ids.Clear();
            if (ids == null) return;

            foreach (string raw in ids)
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                string limpio = raw.Trim();
                if (CoincideConPrefijo(limpio))
                {
                    _ids.Add(limpio);
                }
            }
        }

        private bool CoincideConPrefijo(string id)
        {
            if (_prefijosAceptados.Length == 0) return true;
            for (int i = 0; i < _prefijosAceptados.Length; i++)
            {
                if (!string.IsNullOrEmpty(_prefijosAceptados[i]) &&
                    id.StartsWith(_prefijosAceptados[i], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
