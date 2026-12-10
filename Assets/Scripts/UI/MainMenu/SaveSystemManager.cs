using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameStudioDeals.UI.MainMenu
{
    [Serializable]
    public class SaveSlotData
    {
        public string slotId = "slot_1";
        public string ownerName = "Alex Mercer";
        public string studioName = "NovaByte Interactive";
        public int currentYear = 2000;
        public int currentMonth = 1;
        public int currentDay = 1;
        public long money = 100_000_000L;
        public int researchPoints = 100;
        public long fans = 0;
        public long fansTotalesEstudio = 0;
        public string activeProjectName = "";
        public float activeProjectProgress = 0f;
        public string activeDeal = "Oficina Inicial Independiente";
        public string lastSavedTimestamp = "2026-11-26 12:55";
        public List<string> idsEmpresasConsolas = new List<string>();
        public List<string> idsDesbloqueados = new List<string>();
        public string datosResenasJson = "";
        public string datosGotyJson = "";
        public string datosAnunciosJson = "";
        public string datosEmpresaJugadorJson = "";
        public string datosVentasMensualesJson = "";

        [NonSerialized] public string sourceFilePath = "";
    }

    /// <summary>
    /// Static manager that checks, loads, and writes local JSON save files in Application.persistentDataPath.
    /// </summary>
    public static class SaveSystemManager
    {
        public const string SaveFilePrefix = "gsd_save_";
        public const string SaveFileExtension = ".json";

        public static string GetSaveDirectory()
        {
            return Application.persistentDataPath;
        }

        public static bool HasSavedGames()
        {
            return LoadAllSaveSlots().Count > 0;
        }

        public static List<SaveSlotData> LoadAllSaveSlots()
        {
            var results = new List<SaveSlotData>();
            string dir = GetSaveDirectory();

            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return results;
            }

            string[] jsonFiles = Directory.GetFiles(dir, "*" + SaveFileExtension, SearchOption.TopDirectoryOnly);
            Array.Sort(jsonFiles, (a, b) => File.GetLastWriteTimeUtc(b).CompareTo(File.GetLastWriteTimeUtc(a)));

            for (int i = 0; i < jsonFiles.Length; i++)
            {
                string filePath = jsonFiles[i];
                try
                {
                    string json = File.ReadAllText(filePath);
                    if (string.IsNullOrWhiteSpace(json))
                    {
                        continue;
                    }

                    SaveSlotData data = JsonUtility.FromJson<SaveSlotData>(json);
                    if (data != null && !string.IsNullOrWhiteSpace(data.studioName) && data.currentYear >= 2000)
                    {
                        if (string.IsNullOrWhiteSpace(data.slotId))
                        {
                            data.slotId = Path.GetFileNameWithoutExtension(filePath);
                        }
                        data.sourceFilePath = filePath;
                        results.Add(data);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveSystemManager] Ignored invalid JSON file '{filePath}': {ex.Message}");
                }
            }

            return results;
        }

        public static string WriteSaveSlot(SaveSlotData slotData)
        {
            if (slotData == null)
            {
                return null;
            }

            string dir = GetSaveDirectory();
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string safeId = string.IsNullOrWhiteSpace(slotData.slotId) ? "slot_1" : slotData.slotId;
            string fileName = safeId.StartsWith(SaveFilePrefix, StringComparison.OrdinalIgnoreCase)
                ? safeId + SaveFileExtension
                : SaveFilePrefix + safeId + SaveFileExtension;

            string fullPath = Path.Combine(dir, fileName);
            string json = JsonUtility.ToJson(slotData, true);
            File.WriteAllText(fullPath, json);
            slotData.sourceFilePath = fullPath;
            return fullPath;
        }

        /// <summary>
        /// Elimina permanentemente del disco una partida guardada individual y su archivo asociado de desbloqueos (.unlocks).
        /// </summary>
        public static bool DeleteSaveSlot(SaveSlotData slotData)
        {
            if (slotData == null)
            {
                return false;
            }

            return DeleteSaveSlotById(slotData.slotId, slotData.sourceFilePath);
        }

        /// <summary>
        /// Elimina permanentemente del disco los archivos asociados a una ranura de guardado específica.
        /// </summary>
        public static bool DeleteSaveSlotById(string slotId, string sourceFilePath = null)
        {
            string dir = GetSaveDirectory();
            bool eliminado = false;

            HashSet<string> rutasArchivoAEliminar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(sourceFilePath))
            {
                rutasArchivoAEliminar.Add(sourceFilePath);
            }

            if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir) && !string.IsNullOrWhiteSpace(slotId))
            {
                string safeId = slotId.Trim();
                string fileNameConPrefijo = safeId.StartsWith(SaveFilePrefix, StringComparison.OrdinalIgnoreCase)
                    ? safeId + SaveFileExtension
                    : SaveFilePrefix + safeId + SaveFileExtension;

                rutasArchivoAEliminar.Add(Path.Combine(dir, fileNameConPrefijo));
                rutasArchivoAEliminar.Add(Path.Combine(dir, safeId + SaveFileExtension));

                // Archivo dedicado de desbloqueos por ranura creado por GuardarPartida.cs
                rutasArchivoAEliminar.Add(Path.Combine(dir, $"gsd_unlocks_{safeId}.unlocks"));
                if (safeId.StartsWith(SaveFilePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    string sinPrefijo = safeId.Substring(SaveFilePrefix.Length);
                    if (!string.IsNullOrWhiteSpace(sinPrefijo))
                    {
                        rutasArchivoAEliminar.Add(Path.Combine(dir, $"gsd_unlocks_{sinPrefijo}.unlocks"));
                    }
                }
            }

            foreach (string ruta in rutasArchivoAEliminar)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(ruta) && File.Exists(ruta))
                    {
                        File.Delete(ruta);
                        eliminado = true;
                        Debug.Log($"[SaveSystemManager] Archivo eliminado permanentemente: '{ruta}'.");
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[SaveSystemManager] No se pudo eliminar '{ruta}': {ex.Message}");
                }
            }

            return eliminado;
        }

        public static int ClearAllDemoSaveSlots()
        {
            string dir = GetSaveDirectory();
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
            {
                return 0;
            }

            string[] files = Directory.GetFiles(dir, SaveFilePrefix + "*" + SaveFileExtension, SearchOption.TopDirectoryOnly);
            int removed = 0;
            for (int i = 0; i < files.Length; i++)
            {
                File.Delete(files[i]);
                removed++;
            }

            return removed;
        }
    }
}
