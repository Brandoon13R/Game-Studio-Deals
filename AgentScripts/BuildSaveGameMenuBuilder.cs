using System.Collections.Generic;
using GameStudioDeals.UI.Gameplay;
using GameStudioDeals.UI.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class BuildSaveGameMenuBuilder
{
    private const string RoundedCardPath = "Assets/Sprites/UI/MainMenu/RoundedCard9Slice.png";
    private const string BoldFontPath = "Assets/Fonts/CenturyGothic-Bold SDF.asset";

    public static void Execute()
    {
        Sprite rounded = AssetDatabase.LoadAssetAtPath<Sprite>(RoundedCardPath);
        TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BoldFontPath);

        foreach (string scenePath in new[] { "Assets/Scenes/GameplayScene.unity", "Assets/Scenes/MainMenuScene.unity" })
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            BuildInScene(rounded, bold);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[BuildSaveGameMenuBuilder] Done in {scenePath}");
        }
        EditorSceneManager.OpenScene("Assets/Scenes/GameplayScene.unity", OpenSceneMode.Single);
    }

    private static void BuildInScene(Sprite rounded, TMP_FontAsset bold)
    {
        GameObject canvasGo = GameObject.Find("MainMenuCanvas");
        if (canvasGo == null) { Debug.LogError("Canvas not found"); return; }

        Transform hud = canvasGo.transform.Find("StudioGameplayHUDPanel");
        Transform menuBtnTr = hud.Find("HudReturnToMenuButton");
        Transform continuePanel = canvasGo.transform.Find("ContinueSavedGamesPanel");

        StudioHUDController studio = canvasGo.GetComponent<StudioHUDController>();
        GameHUDController gameHud = canvasGo.GetComponent<GameHUDController>();
        MenuThemeController themeCtrl = canvasGo.GetComponent<MenuThemeController>();

        GuardarPartida guardar = canvasGo.GetComponent<GuardarPartida>();
        if (guardar == null) guardar = canvasGo.AddComponent<GuardarPartida>();

        // Unwire the old direct "return to menu" behaviour of the circular button
        if (studio != null)
        {
            SerializedObject so = new SerializedObject(studio);
            so.FindProperty("returnToMainMenuButton").objectReferenceValue = null;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- 1. Three-bars icon on the circular button ----------
        Button menuBtn = menuBtnTr.GetComponent<Button>();
        Transform oldTitle = menuBtnTr.Find("MenuBtnTitle");
        if (oldTitle != null) oldTitle.gameObject.SetActive(false);

        Transform barsRoot = menuBtnTr.Find("HamburgerIcon");
        if (barsRoot != null) Object.DestroyImmediate(barsRoot.gameObject);
        GameObject barsGo = new GameObject("HamburgerIcon", typeof(RectTransform));
        barsGo.transform.SetParent(menuBtnTr, false);
        RectTransform barsRt = barsGo.GetComponent<RectTransform>();
        barsRt.anchorMin = barsRt.anchorMax = new Vector2(0.5f, 0.5f);
        barsRt.pivot = new Vector2(0.5f, 0.5f);
        barsRt.sizeDelta = new Vector2(20f, 16f);
        barsRt.anchoredPosition = Vector2.zero;
        for (int i = 0; i < 3; i++)
        {
            GameObject bar = new GameObject($"Bar_{i + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bar.transform.SetParent(barsGo.transform, false);
            RectTransform brt = bar.GetComponent<RectTransform>();
            brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.pivot = new Vector2(0.5f, 0.5f);
            brt.sizeDelta = new Vector2(20f, 3f);
            brt.anchoredPosition = new Vector2(0f, 6.5f - i * 6.5f);
            Image bi = bar.GetComponent<Image>();
            bi.color = new Color32(248, 250, 252, 255);
            bi.raycastTarget = false;
        }
        barsGo.transform.SetAsLastSibling();
        // keep tooltip above icon
        Transform tip = menuBtnTr.Find("FloatingTooltip_Pill");
        if (tip != null) tip.SetAsLastSibling();

        if (gameHud != null)
        {
            SerializedObject hso = new SerializedObject(gameHud);
            SerializedProperty arr = hso.FindProperty("circularHudButtons");
            for (int i = 0; i < arr.arraySize; i++)
            {
                SerializedProperty el = arr.GetArrayElementAtIndex(i);
                if (el.FindPropertyRelative("button").objectReferenceValue == menuBtn)
                {
                    el.FindPropertyRelative("symbolText").objectReferenceValue = null;
                }
            }
            hso.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- 2. Dropdown menu (2 buttons) ----------
        Transform old = hud.Find("MenuDesplegable_Panel");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        GameObject dd = new GameObject("MenuDesplegable_Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        dd.transform.SetParent(hud, false);
        RectTransform ddRt = dd.GetComponent<RectTransform>();
        ddRt.anchorMin = ddRt.anchorMax = new Vector2(0f, 0f);
        ddRt.pivot = new Vector2(0f, 0f);
        ddRt.anchoredPosition = new Vector2(20f, 118f);
        ddRt.sizeDelta = new Vector2(214f, 104f);
        Image ddImg = dd.GetComponent<Image>();
        ddImg.sprite = rounded; ddImg.type = Image.Type.Sliced;
        ddImg.color = new Color(0.09f, 0.14f, 0.22f, 0.94f);

        GameObject strip = new GameObject("TopAccentStrip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        strip.transform.SetParent(dd.transform, false);
        RectTransform sRt = strip.GetComponent<RectTransform>();
        sRt.anchorMin = new Vector2(0f, 1f); sRt.anchorMax = new Vector2(1f, 1f);
        sRt.pivot = new Vector2(0.5f, 1f);
        sRt.anchoredPosition = Vector2.zero; sRt.sizeDelta = new Vector2(-12f, 3f);
        Image stripImg = strip.GetComponent<Image>();
        stripImg.color = new Color32(245, 158, 11, 255);
        stripImg.raycastTarget = false;

        Button guardarBtn = CreateDropdownButton(dd.transform, "Opcion_GuardarPartida", "Guardar Partida", new Vector2(0f, -14f), rounded, bold, out Image gImg, out TextMeshProUGUI gTxt);
        Button volverBtn = CreateDropdownButton(dd.transform, "Opcion_VolverAlMenu", "Volver al Menú", new Vector2(0f, -56f), rounded, bold, out Image vImg, out TextMeshProUGUI vTxt);
        dd.SetActive(false);

        // ---------- 3. Save panel (clone of the Load panel design) ----------
        Transform oldSave = hud.Find("GuardarPartidaPanel");
        if (oldSave != null) Object.DestroyImmediate(oldSave.gameObject);

        GameObject root = new GameObject("GuardarPartidaPanel", typeof(RectTransform), typeof(CanvasGroup));
        root.transform.SetParent(hud, false);
        RectTransform rootRt = root.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero; rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero; rootRt.offsetMax = Vector2.zero;

        GameObject veil = new GameObject("ModalDimBackdropCatcher", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        veil.transform.SetParent(root.transform, false);
        RectTransform vRt = veil.GetComponent<RectTransform>();
        vRt.anchorMin = Vector2.zero; vRt.anchorMax = Vector2.one;
        vRt.offsetMin = Vector2.zero; vRt.offsetMax = Vector2.zero;
        Image veilImg = veil.GetComponent<Image>();
        veilImg.color = new Color(0.02f, 0.04f, 0.08f, 0.6f);
        veilImg.raycastTarget = true;

        GameObject card = Object.Instantiate(continuePanel.gameObject, root.transform, false);
        card.name = "GuardarPartidaCard_Panel";
        card.SetActive(true);
        CanvasGroup cardCg = card.GetComponent<CanvasGroup>();
        if (cardCg != null) Object.DestroyImmediate(cardCg);
        RectTransform cardRt = card.GetComponent<RectTransform>();
        cardRt.anchorMin = cardRt.anchorMax = new Vector2(0.5f, 0.5f);
        cardRt.pivot = new Vector2(0.5f, 0.5f);
        cardRt.anchoredPosition = new Vector2(0f, -6f);
        cardRt.sizeDelta = new Vector2(736f, 428f);

        Image cardImg = card.GetComponent<Image>();
        Transform stripTr = card.transform.Find("ContinuePanelTopTertiaryStrip");
        Image cardStrip = stripTr != null ? stripTr.GetComponent<Image>() : null;
        Transform header = card.transform.Find("ContinueHeader_Surface");
        Image headerImg = header != null ? header.GetComponent<Image>() : null;
        TextMeshProUGUI sub = header.Find("ContinueSectionOverline").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI title = header.Find("ContinueMainTitle").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI count = header.Find("SavedCountSectionOverline").GetComponent<TextMeshProUGUI>();

        Transform legend = card.transform.Find("ColumnsLegendRow");
        if (legend != null) legend.gameObject.SetActive(false);

        Transform listRoot = card.transform.Find("SavedGamesDescendingListRoot");
        RectTransform listRt = listRoot as RectTransform;
        listRt.anchoredPosition = new Vector2(0f, -88f);
        listRt.sizeDelta = new Vector2(-40f, 270f);
        listRoot.GetComponent<CanvasGroup>().alpha = 1f;
        VerticalLayoutGroup listVlg = listRoot.GetComponent<VerticalLayoutGroup>();
        if (listVlg != null)
        {
            listVlg.spacing = 5f;
            listVlg.padding = new RectOffset(0, 0, 0, 0);
            listVlg.childAlignment = TextAnchor.UpperCenter;
            listVlg.childControlWidth = true;
            listVlg.childControlHeight = true;
            listVlg.childForceExpandWidth = true;
            listVlg.childForceExpandHeight = false;
        }
        Transform empty = listRoot.Find("EmptySavesCard_Surface");
        if (empty != null) empty.gameObject.SetActive(false);

        SaveSlotEntryBinding[] bindings = new SaveSlotEntryBinding[5];
        for (int i = 0; i < 5; i++)
        {
            Transform row = listRoot.Find($"SavedGameRowCard_{i}");
            row.gameObject.SetActive(true);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            if (rowLe == null) rowLe = row.gameObject.AddComponent<LayoutElement>();
            rowLe.preferredHeight = 50f; rowLe.minHeight = 50f; rowLe.flexibleHeight = 0f;
            bindings[i] = new SaveSlotEntryBinding
            {
                rowRoot = row.gameObject,
                selectSlotButton = row.GetComponent<Button>(),
                studioNameText = row.Find("StudioNameText").GetComponent<TextMeshProUGUI>(),
                ownerNameText = row.Find("OwnerNameSubtitle").GetComponent<TextMeshProUGUI>(),
                moneyText = row.Find("MoneyText").GetComponent<TextMeshProUGUI>(),
                researchPointsText = row.Find("ResearchPointsTitle").GetComponent<TextMeshProUGUI>()
            };
            Outline ro = row.GetComponent<Outline>();
            if (ro != null) ro.enabled = false;
            LayoutRowText(bindings[i].studioNameText, new Vector2(0f, 1f), new Vector2(0.64f, 1f), new Vector2(0f, 1f), new Vector2(14f, -5f), 22f, 15f, TextAlignmentOptions.MidlineLeft);
            LayoutRowText(bindings[i].ownerNameText, new Vector2(0f, 0f), new Vector2(0.64f, 0f), new Vector2(0f, 0f), new Vector2(14f, 5f), 18f, 11.5f, TextAlignmentOptions.MidlineLeft);
            LayoutRowText(bindings[i].moneyText, new Vector2(0.45f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -5f), 22f, 15f, TextAlignmentOptions.MidlineRight);
            LayoutRowText(bindings[i].researchPointsText, new Vector2(0.45f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-14f, 5f), 18f, 11.5f, TextAlignmentOptions.MidlineRight);
            Transform rs = row.Find("SlotCardLeftTertiaryStrip");
            if (rs != null) rs.gameObject.SetActive(false);
        }

        Transform closeTr = card.transform.Find("BackFromContinueButton_Secondary30");
        Image closeImg = closeTr.GetComponent<Image>();
        TextMeshProUGUI closeTxt = closeTr.Find("BackBtnTitle").GetComponent<TextMeshProUGUI>();
        closeTxt.text = "VOLVER (ESC)";
        Transform closeArrow = closeTr.Find("BackBtnArrowTitle");
        if (closeArrow != null) closeArrow.gameObject.SetActive(false);
        Transform closeStrip = closeTr.Find("BackBtnLeftTertiaryStrip");
        if (closeStrip != null) closeStrip.gameObject.SetActive(false);
        Outline co = closeTr.GetComponent<Outline>();
        if (co != null) co.enabled = false;
        Button closeBtn = closeTr.GetComponent<Button>();
        closeBtn.transition = Selectable.Transition.ColorTint;
        Outline cardOut = card.GetComponent<Outline>();
        if (cardOut != null) cardOut.enabled = false;

        root.SetActive(false);
        root.GetComponent<CanvasGroup>().alpha = 0f;
        root.transform.SetAsLastSibling();

        // ---------- 4. Wire GuardarPartida ----------
        SerializedObject gso = new SerializedObject(guardar);
        gso.FindProperty("botonMenuTresRayas").objectReferenceValue = menuBtn;
        gso.FindProperty("menuDesplegableRoot").objectReferenceValue = dd;
        gso.FindProperty("menuDesplegableCanvasGroup").objectReferenceValue = dd.GetComponent<CanvasGroup>();
        gso.FindProperty("menuDesplegableFondoImage").objectReferenceValue = ddImg;
        gso.FindProperty("menuDesplegableBordeOutline").objectReferenceValue = null;
        gso.FindProperty("botonOpcionGuardarPartida").objectReferenceValue = guardarBtn;
        gso.FindProperty("botonOpcionGuardarFondoImage").objectReferenceValue = gImg;
        gso.FindProperty("botonOpcionGuardarTexto").objectReferenceValue = gTxt;
        gso.FindProperty("botonOpcionVolverAlMenu").objectReferenceValue = volverBtn;
        gso.FindProperty("botonOpcionVolverFondoImage").objectReferenceValue = vImg;
        gso.FindProperty("botonOpcionVolverTexto").objectReferenceValue = vTxt;
        gso.FindProperty("panelGuardarPartidaRoot").objectReferenceValue = root;
        gso.FindProperty("panelGuardarPartidaCanvasGroup").objectReferenceValue = root.GetComponent<CanvasGroup>();
        gso.FindProperty("panelGuardarVeloImage").objectReferenceValue = veilImg;
        gso.FindProperty("panelGuardarTarjetaImage").objectReferenceValue = cardImg;
        gso.FindProperty("panelGuardarFranjaSuperiorImage").objectReferenceValue = cardStrip;
        gso.FindProperty("panelGuardarCabeceraSurfaceImage").objectReferenceValue = headerImg;
        gso.FindProperty("cabeceraSubtituloSuperiorText").objectReferenceValue = sub;
        gso.FindProperty("cabeceraTituloPrincipalText").objectReferenceValue = title;
        gso.FindProperty("cabeceraEstadoContadorText").objectReferenceValue = count;
        gso.FindProperty("botonCerrarPanelGuardar").objectReferenceValue = closeBtn;
        gso.FindProperty("botonCerrarPanelGuardarImage").objectReferenceValue = closeImg;
        gso.FindProperty("botonCerrarPanelGuardarTexto").objectReferenceValue = closeTxt;
        gso.FindProperty("studioHudController").objectReferenceValue = studio;
        gso.FindProperty("timeControlManager").objectReferenceValue = canvasGo.GetComponent<TimeControlManager>();
        gso.FindProperty("saveSlotChecker").objectReferenceValue = canvasGo.GetComponent<SaveSlotChecker>();
        gso.FindProperty("themeController").objectReferenceValue = themeCtrl;
        gso.FindProperty("mainMenuController").objectReferenceValue = canvasGo.GetComponent<MainMenuController>();

        SerializedProperty slots = gso.FindProperty("ranurasGuardadoUI");
        slots.ClearArray();
        for (int i = 0; i < 5; i++)
        {
            slots.InsertArrayElementAtIndex(i);
            SerializedProperty e = slots.GetArrayElementAtIndex(i);
            e.FindPropertyRelative("rowRoot").objectReferenceValue = bindings[i].rowRoot;
            e.FindPropertyRelative("selectSlotButton").objectReferenceValue = bindings[i].selectSlotButton;
            e.FindPropertyRelative("studioNameText").objectReferenceValue = bindings[i].studioNameText;
            e.FindPropertyRelative("ownerNameText").objectReferenceValue = bindings[i].ownerNameText;
            e.FindPropertyRelative("moneyText").objectReferenceValue = bindings[i].moneyText;
            e.FindPropertyRelative("researchPointsText").objectReferenceValue = bindings[i].researchPointsText;
        }
        gso.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(guardar);

        // Make the dropdown accent strip theme-driven
        if (themeCtrl != null)
        {
            SerializedObject tso = new SerializedObject(themeCtrl);
            SerializedProperty acc = tso.FindProperty("tertiary10AccentImages");
            int idx = acc.arraySize;
            acc.InsertArrayElementAtIndex(idx);
            acc.GetArrayElementAtIndex(idx).objectReferenceValue = stripImg;
            tso.ApplyModifiedPropertiesWithoutUndo();
        }

        guardar.AplicarTemaVisual();
        if (gameHud != null) gameHud.ApplySavedThemeImmediate();
    }

    private static void LayoutRowText(TextMeshProUGUI t, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, float height, float size, TextAlignmentOptions align)
    {
        if (t == null) return;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(0f, height);
        t.fontSize = size;
        t.alignment = align;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Ellipsis;
    }

    private static Button CreateDropdownButton(Transform parent, string name, string label, Vector2 pos, Sprite rounded, TMP_FontAsset bold, out Image img, out TextMeshProUGUI txt)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f); rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(194f, 38f);
        img = go.GetComponent<Image>();
        img.sprite = rounded; img.type = Image.Type.Sliced;
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        GameObject t = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        t.transform.SetParent(go.transform, false);
        RectTransform trt = t.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(8f, 0f); trt.offsetMax = new Vector2(-8f, 0f);
        txt = t.GetComponent<TextMeshProUGUI>();
        if (bold != null) txt.font = bold;
        txt.text = label;
        txt.fontSize = 14.5f;
        txt.fontStyle = FontStyles.Bold;
        txt.alignment = TextAlignmentOptions.Center;
        txt.raycastTarget = false;
        txt.textWrappingMode = TextWrappingModes.NoWrap;
        return btn;
    }
}
