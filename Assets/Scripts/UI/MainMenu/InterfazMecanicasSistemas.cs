using System;
using System.Collections.Generic;
using GameStudioDeals.UI.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Diseño e interfaz de la Pestaña 5: Mecánicas y Sistemas Generales (Sub-pestaña 1).
    /// Muestra todas las mecánicas agrupadas en 4 bloques lógicos con switches ACTIVADO / DESACTIVADO
    /// en diseño de 2 columnas con scroll vertical y soporte para ambos temas visuales.
    /// </summary>
    public class InterfazMecanicasSistemas
    {
        private class TarjetaSwitchMecanicaUI
        {
            public TipoMecanicaSistema tipo;
            public Image fondoTarjeta;
            public TextMeshProUGUI textoTitulo;
            public TextMeshProUGUI textoCosto;
            public TextMeshProUGUI textoDescripcion;
            public Button botonSwitch;
            public Image fondoSwitch;
            public TextMeshProUGUI textoSwitch;
            public bool estadoActivo;
        }

        private class CabeceraBloqueUI
        {
            public BloqueMecanica bloque;
            public int totalEnBloque;
            public Image fondoBarra;
            public Image franjaIzq;
            public TextMeshProUGUI textoTitulo;
            public TextMeshProUGUI textoContador;
        }

        private GameObject _panelRoot;
        private ScrollRect _scrollRect;
        private RectTransform _contentRect;
        private Image _scrollbarTrackImg;
        private Image _scrollbarHandleImg;

        private readonly List<CabeceraBloqueUI> _cabecerasBloques = new List<CabeceraBloqueUI>();
        private readonly List<TarjetaSwitchMecanicaUI> _tarjetasMecanicas = new List<TarjetaSwitchMecanicaUI>();

        private TMP_FontAsset _fuenteUI;

        public GameObject PanelRoot => _panelRoot;

        public GameObject ConstruirPanelSubPestana1(
            Transform parent,
            TMP_FontAsset fuenteUI,
            Action<TipoMecanicaSistema> onToggleMecanica)
        {
            _fuenteUI = fuenteUI;
            _cabecerasBloques.Clear();
            _tarjetasMecanicas.Clear();

            _panelRoot = new GameObject("Mecanicas_Sub1_SistemasGenerales", typeof(RectTransform));
            _panelRoot.transform.SetParent(parent, false);
            EstirarRect(_panelRoot.GetComponent<RectTransform>());

            // ScrollRect con Viewport (RectMask2D) + Scrollbar vertical discreta
            GameObject scrollObj = new GameObject("ScrollMecanicas", typeof(RectTransform), typeof(ScrollRect));
            scrollObj.transform.SetParent(_panelRoot.transform, false);
            EstirarRect(scrollObj.GetComponent<RectTransform>(), 0f, 0f, 14f, 0f);
            _scrollRect = scrollObj.GetComponent<ScrollRect>();
            _scrollRect.horizontal = false;
            _scrollRect.vertical = true;
            _scrollRect.movementType = ScrollRect.MovementType.Clamped;
            _scrollRect.scrollSensitivity = 36f;

            GameObject viewportObj = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            viewportObj.transform.SetParent(scrollObj.transform, false);
            EstirarRect(viewportObj.GetComponent<RectTransform>());
            Image vpImg = viewportObj.GetComponent<Image>();
            vpImg.color = new Color(0f, 0f, 0f, 0.001f);
            vpImg.raycastTarget = true;
            _scrollRect.viewport = viewportObj.GetComponent<RectTransform>();

            GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(viewportObj.transform, false);
            _contentRect = contentObj.GetComponent<RectTransform>();
            _contentRect.anchorMin = new Vector2(0f, 1f);
            _contentRect.anchorMax = new Vector2(1f, 1f);
            _contentRect.pivot = new Vector2(0.5f, 1f);
            _contentRect.anchoredPosition = Vector2.zero;
            _contentRect.sizeDelta = new Vector2(0f, 0f);

            VerticalLayoutGroup contentVlg = contentObj.GetComponent<VerticalLayoutGroup>();
            contentVlg.padding = new RectOffset(0, 4, 2, 10);
            contentVlg.spacing = 10f;
            contentVlg.childAlignment = TextAnchor.UpperCenter;
            contentVlg.childControlWidth = true;
            contentVlg.childControlHeight = true;
            contentVlg.childForceExpandWidth = true;
            contentVlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentObj.GetComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _scrollRect.content = _contentRect;

            // Scrollbar vertical a la derecha
            GameObject sbObj = new GameObject("ScrollbarVertical", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            sbObj.transform.SetParent(_panelRoot.transform, false);
            RectTransform sbRt = sbObj.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.sizeDelta = new Vector2(8f, 0f);
            sbRt.anchoredPosition = Vector2.zero;
            _scrollbarTrackImg = sbObj.GetComponent<Image>();

            GameObject slidingArea = new GameObject("SlidingArea", typeof(RectTransform));
            slidingArea.transform.SetParent(sbObj.transform, false);
            EstirarRect(slidingArea.GetComponent<RectTransform>());

            GameObject handleObj = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleObj.transform.SetParent(slidingArea.transform, false);
            EstirarRect(handleObj.GetComponent<RectTransform>());
            _scrollbarHandleImg = handleObj.GetComponent<Image>();

            Scrollbar sb = sbObj.GetComponent<Scrollbar>();
            sb.handleRect = handleObj.GetComponent<RectTransform>();
            sb.targetGraphic = _scrollbarHandleImg;
            sb.direction = Scrollbar.Direction.BottomToTop;
            _scrollRect.verticalScrollbar = sb;
            _scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            // Construir los 4 bloques lógicos
            BloqueMecanica[] bloques =
            {
                BloqueMecanica.CombateYAccion,
                BloqueMecanica.MundoVehiculosYCrimen,
                BloqueMecanica.ProgresionYGestion,
                BloqueMecanica.ModosExtraYComunidad
            };

            for (int b = 0; b < bloques.Length; b++)
            {
                ConstruirBloque(_contentRect, bloques[b], onToggleMecanica);
            }

            return _panelRoot;
        }

        private void ConstruirBloque(Transform parent, BloqueMecanica bloque, Action<TipoMecanicaSistema> onToggleMecanica)
        {
            List<DefinicionMecanicaSistema> items = new List<DefinicionMecanicaSistema>();
            for (int i = 0; i < MecanicasSistemasJuegos.CatalogoMecanicas.Length; i++)
            {
                DefinicionMecanicaSistema def = MecanicasSistemasJuegos.CatalogoMecanicas[i];
                if (def.bloque == bloque) items.Add(def);
            }

            // Cabecera del bloque lógico
            GameObject headerObj = new GameObject($"Bloque_{bloque}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(parent, false);
            LayoutElement hLe = headerObj.GetComponent<LayoutElement>();
            hLe.preferredHeight = 28f;
            hLe.minHeight = 28f;
            Image headerBg = headerObj.GetComponent<Image>();
            headerBg.raycastTarget = false;

            HorizontalLayoutGroup hHlg = headerObj.GetComponent<HorizontalLayoutGroup>();
            hHlg.padding = new RectOffset(0, 12, 0, 0);
            hHlg.spacing = 10f;
            hHlg.childAlignment = TextAnchor.MiddleLeft;
            hHlg.childControlWidth = true;
            hHlg.childControlHeight = true;
            hHlg.childForceExpandWidth = false;
            hHlg.childForceExpandHeight = true;

            GameObject stripObj = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stripObj.transform.SetParent(headerObj.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 4f;
            Image franjaImg = stripObj.GetComponent<Image>();
            franjaImg.raycastTarget = false;

            TextMeshProUGUI lblBloque = CrearTexto(headerObj.transform, "TituloBloque",
                MecanicasSistemasJuegos.ObtenerNombreBloque(bloque), 12f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            lblBloque.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            TextMeshProUGUI lblContador = CrearTexto(headerObj.transform, "ContadorBloque",
                $"0 / {items.Count} activas", 11f, FontStyles.Bold, TextAlignmentOptions.MidlineRight);
            LayoutElement cntLe = lblContador.gameObject.AddComponent<LayoutElement>();
            cntLe.preferredWidth = 100f;

            _cabecerasBloques.Add(new CabeceraBloqueUI
            {
                bloque = bloque,
                totalEnBloque = items.Count,
                fondoBarra = headerBg,
                franjaIzq = franjaImg,
                textoTitulo = lblBloque,
                textoContador = lblContador
            });

            // Filas en 2 columnas
            for (int i = 0; i < items.Count; i += 2)
            {
                GameObject row = new GameObject($"Fila_{bloque}_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                row.transform.SetParent(parent, false);
                HorizontalLayoutGroup rowHlg = row.GetComponent<HorizontalLayoutGroup>();
                rowHlg.spacing = 12f;
                rowHlg.childAlignment = TextAnchor.UpperCenter;
                rowHlg.childControlWidth = true;
                rowHlg.childControlHeight = true;
                rowHlg.childForceExpandWidth = true;
                rowHlg.childForceExpandHeight = false;

                CrearTarjetaSwitchMecanica(row.transform, items[i], onToggleMecanica);

                if (i + 1 < items.Count)
                {
                    CrearTarjetaSwitchMecanica(row.transform, items[i + 1], onToggleMecanica);
                }
                else
                {
                    // Espaciador invisible para mantener alineación exacta 50/50 de 2 columnas cuando el bloque es impar
                    GameObject spacer = new GameObject("EspaciadorColDer", typeof(RectTransform), typeof(LayoutElement));
                    spacer.transform.SetParent(row.transform, false);
                    LayoutElement spLe = spacer.GetComponent<LayoutElement>();
                    spLe.minWidth = 0f;
                    spLe.preferredWidth = 0f;
                    spLe.flexibleWidth = 1f;
                    spLe.preferredHeight = 86f;
                }
            }
        }

        private void CrearTarjetaSwitchMecanica(
            Transform parent,
            DefinicionMecanicaSistema def,
            Action<TipoMecanicaSistema> onToggleMecanica)
        {
            GameObject card = new GameObject($"Mecanica_{def.tipo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cardLe = card.GetComponent<LayoutElement>();
            cardLe.minWidth = 0f;
            cardLe.preferredWidth = 0f;
            cardLe.flexibleWidth = 1f;
            cardLe.preferredHeight = 86f;
            cardLe.minHeight = 86f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 12, 7, 7);
            vlg.spacing = 3f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            // Fila 1: Nombre + Costo/Semanas
            GameObject topRow = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(card.transform, false);
            topRow.GetComponent<LayoutElement>().preferredHeight = 19f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 6f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTitulo = CrearTexto(topRow.transform, "Titulo", def.nombre, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.enableAutoSizing = true;
            lblTitulo.fontSizeMin = 10f;
            lblTitulo.fontSizeMax = 13f;
            lblTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string costoTxt = $"+{IdiomaDoblajeJuegos.FormatearCostoCorto(def.costoUSD)} • +{def.semanasExtra}s";
            TextMeshProUGUI lblCosto = CrearTexto(topRow.transform, "Costo", costoTxt, 10.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement costLe = lblCosto.gameObject.AddComponent<LayoutElement>();
            costLe.preferredWidth = 86f;
            costLe.minWidth = 76f;

            // Fila 2: Descripción breve
            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion", def.descripcion, 10.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = lblDesc.gameObject.AddComponent<LayoutElement>();
            descLe.preferredHeight = 22f;
            descLe.minHeight = 22f;

            // Fila 3: Botón Switch (ACTIVADO / DESACTIVADO)
            GameObject btnObj = new GameObject("BtnSwitch", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnObj.transform.SetParent(card.transform, false);
            LayoutElement btnLe = btnObj.GetComponent<LayoutElement>();
            btnLe.preferredHeight = 26f;
            btnLe.minHeight = 26f;

            Image btnBg = btnObj.GetComponent<Image>();
            Button btn = btnObj.GetComponent<Button>();
            btn.targetGraphic = btnBg;
            TextMeshProUGUI btnTxt = CrearTexto(btnObj.transform, "Texto", "DESACTIVADO", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(btnTxt.rectTransform, 8f, 2f, 8f, 2f);

            TipoMecanicaSistema tipoCap = def.tipo;
            btn.onClick.AddListener(() => onToggleMecanica?.Invoke(tipoCap));

            _tarjetasMecanicas.Add(new TarjetaSwitchMecanicaUI
            {
                tipo = def.tipo,
                fondoTarjeta = card.GetComponent<Image>(),
                textoTitulo = lblTitulo,
                textoCosto = lblCosto,
                textoDescripcion = lblDesc,
                botonSwitch = btn,
                fondoSwitch = btnBg,
                textoSwitch = btnTxt,
                estadoActivo = false
            });
        }

        public void Refrescar(DatosMecanicasSistemasProyecto datos)
        {
            DatosMecanicasSistemasProyecto actual = datos ?? new DatosMecanicasSistemasProyecto();

            for (int i = 0; i < _tarjetasMecanicas.Count; i++)
            {
                TarjetaSwitchMecanicaUI t = _tarjetasMecanicas[i];
                bool activa = actual.EstaActiva(t.tipo);
                t.estadoActivo = activa;
                if (t.textoSwitch != null)
                {
                    t.textoSwitch.text = activa ? "ACTIVADO" : "DESACTIVADO";
                }
            }

            for (int i = 0; i < _cabecerasBloques.Count; i++)
            {
                CabeceraBloqueUI cab = _cabecerasBloques[i];
                int activas = actual.ContarActivasEnBloque(cab.bloque);
                if (cab.textoContador != null)
                {
                    cab.textoContador.text = $"{activas} / {cab.totalEnBloque} activas";
                }
            }

            if (_contentRect != null && _panelRoot != null && _panelRoot.activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_contentRect);
            }
        }

        public void ReiniciarScrollArriba()
        {
            if (_scrollRect != null)
            {
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        public void AplicarTema(GameCreationModalPalette p)
        {
            if (_panelRoot == null) return;

            Color bloqueBg = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.06f, 0.12f, 0.65f);

            Color scrollTrack = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.03f, 0.06f, 0.12f, 0.45f);

            if (_scrollbarTrackImg != null) _scrollbarTrackImg.color = scrollTrack;
            if (_scrollbarHandleImg != null) _scrollbarHandleImg.color = p.topAccentStripColor;

            for (int i = 0; i < _cabecerasBloques.Count; i++)
            {
                CabeceraBloqueUI cab = _cabecerasBloques[i];
                if (cab.fondoBarra != null) cab.fondoBarra.color = bloqueBg;
                if (cab.franjaIzq != null) cab.franjaIzq.color = p.topAccentStripColor;
                if (cab.textoTitulo != null) cab.textoTitulo.color = p.cardUnlockedTitleText;
                if (cab.textoContador != null) cab.textoContador.color = p.topAccentStripColor;
            }

            for (int i = 0; i < _tarjetasMecanicas.Count; i++)
            {
                TarjetaSwitchMecanicaUI t = _tarjetasMecanicas[i];
                if (t.fondoTarjeta != null) t.fondoTarjeta.color = p.cardUnlockedBg;
                if (t.textoTitulo != null) t.textoTitulo.color = p.cardUnlockedTitleText;
                if (t.textoCosto != null) t.textoCosto.color = p.topAccentStripColor;
                if (t.textoDescripcion != null) t.textoDescripcion.color = p.cardUnlockedDescText;

                if (t.fondoSwitch != null) t.fondoSwitch.color = Color.white;
                if (t.botonSwitch != null)
                {
                    ColorBlock cb = t.botonSwitch.colors;
                    cb.normalColor = t.estadoActivo ? p.paginationActiveBg : p.cardLockedBg;
                    cb.highlightedColor = t.estadoActivo ? p.paginationActiveHover : p.cardUnlockedHoverBg;
                    cb.pressedColor = p.cardUnlockedPressedBg;
                    cb.selectedColor = cb.normalColor;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    t.botonSwitch.colors = cb;
                }
                if (t.textoSwitch != null)
                {
                    t.textoSwitch.color = t.estadoActivo ? p.paginationActiveText : p.cardUnlockedDescText;
                }
            }
        }

        private TextMeshProUGUI CrearTexto(
            Transform parent,
            string nombre,
            string contenido,
            float tamano,
            FontStyles estilo,
            TextAlignmentOptions alineacion)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(TextMeshProUGUI));
            obj.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) tmp.font = _fuenteUI;
            tmp.text = contenido;
            tmp.fontSize = tamano;
            tmp.fontStyle = estilo;
            tmp.alignment = alineacion;
            tmp.raycastTarget = false;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            return tmp;
        }

        private static void EstirarRect(RectTransform rt, float izq = 0f, float arr = 0f, float der = 0f, float abj = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(izq, abj);
            rt.offsetMax = new Vector2(-der, -arr);
        }
    }
}
