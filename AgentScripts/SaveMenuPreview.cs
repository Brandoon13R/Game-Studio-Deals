using System.IO;
using System.Linq;
using GameStudioDeals.UI.Gameplay;
using GameStudioDeals.UI.MainMenu;
using UnityEditor;
using UnityEngine;

public static class SaveMenuPreview
{
    public static string Step(int step)
    {
        var c = GameObject.Find("MainMenuCanvas");
        var main = c.GetComponent<MainMenuController>();
        var studio = c.GetComponent<StudioHUDController>();
        var guardar = c.GetComponent<GuardarPartida>();
        var theme = c.GetComponent<MenuThemeController>();

        if (step == 1)
        {
            main.ApplyPanelStateImmediate(MainMenuController.MenuPanelState.StudioGameplayHUD);
            studio.InitializeNewCompany("Test", "TestStudio");
            theme.ApplyTheme(0, false);
            guardar.EstablecerMenuDesplegableAbierto(true);
            Canvas.ForceUpdateCanvases();
            EditorApplication.QueuePlayerLoopUpdate();
            return "dropdown open";
        }
        if (step == 2)
        {
            guardar.EstablecerMenuDesplegableAbierto(false);
            guardar.OnBotonGuardarPartidaClicked();
            Canvas.ForceUpdateCanvases();
            EditorApplication.QueuePlayerLoopUpdate();
            return "panel open, dropdown=" + guardar.MenuDesplegableAbierto + " panel=" + guardar.PanelGuardarAbierto;
        }
        if (step == 3)
        {
            theme.ApplyTheme(1, false);
            guardar.AbrirPanelGuardarPartida();
            Canvas.ForceUpdateCanvases();
            EditorApplication.QueuePlayerLoopUpdate();
            return "panel theme2";
        }
        if (step == 4)
        {
            // Functional test: save into first FREE slot, then overwrite it, then clean up
            string dir = SaveSystemManager.GetSaveDirectory();
            int before = SaveSystemManager.LoadAllSaveSlots().Count;
            guardar.AbrirPanelGuardarPartida();
            guardar.GuardarOSobrescribirEnRanura(before); // new space
            var afterNew = SaveSystemManager.LoadAllSaveSlots();
            string report = $"before={before} afterNew={afterNew.Count}";
            if (afterNew.Count == before + 1)
            {
                // newest is index 0 (sorted by write time desc) -> overwrite it
                string id = afterNew[0].slotId;
                studio.TrySpendResearchPoints(7);
                guardar.GuardarOSobrescribirEnRanura(0);
                var afterOver = SaveSystemManager.LoadAllSaveSlots();
                report += $" afterOverwrite={afterOver.Count} sameId={afterOver[0].slotId == id} rp={afterOver[0].researchPoints} (expected 93) studio={afterOver[0].studioName}";
                foreach (var f in Directory.GetFiles(dir, "*" + id + ".json")) File.Delete(f);
                report += $" cleaned={SaveSystemManager.LoadAllSaveSlots().Count}";
            }
            return report;
        }
        if (step == 0)
        {
            guardar.CerrarPanelGuardarPartida();
            guardar.EstablecerMenuDesplegableAbierto(false);
            theme.ApplyTheme(0, true);
            return "reset";
        }
        return "?";
    }
}
