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
            public GameObject badgeObj;
            public LayoutElement badgeLayout;
            public Image fondoBadge;
            public TextMeshProUGUI textoBadge;
            public EtiquetaRecomendacionMecanica etiquetaActual;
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

        private class TarjetaOpcionServicioUI
        {
            public TipoOpcionServicio tipo;
            public int anoDesbloqueo;
            public Image fondoTarjeta;
            public TextMeshProUGUI textoTitulo;
            public TextMeshProUGUI textoMeta;
            public GameObject badgeObj;
            public LayoutElement badgeLayout;
            public Image fondoBadge;
            public TextMeshProUGUI textoBadge;
            public EtiquetaRecomendacionMecanica etiquetaActual;
            public TextMeshProUGUI textoDescripcion;
            public Button botonSwitch;
            public Image fondoSwitch;
            public TextMeshProUGUI textoSwitch;
            public bool bloqueadoPorAno;
            public bool estadoActivo;
        }

        private GameObject _panelRoot;
        private ScrollRect _scrollRect;
        private RectTransform _contentRect;
        private Image _scrollbarTrackImg;
        private Image _scrollbarHandleImg;

        private readonly List<CabeceraBloqueUI> _cabecerasBloques = new List<CabeceraBloqueUI>();
        private readonly List<TarjetaSwitchMecanicaUI> _tarjetasMecanicas = new List<TarjetaSwitchMecanicaUI>();

        // Sub-pestaña 2: Juego como Servicio (Live Service)
        private GameObject _panelSub2Root;
        private Image _bgSwitchPrincipalServicio;
        private TextMeshProUGUI _tituloSwitchPrincipalServicio;
        private TextMeshProUGUI _descSwitchPrincipalServicio;
        private Button _btnSwitchPrincipalServicio;
        private Image _bgBtnSwitchPrincipalServicio;
        private TextMeshProUGUI _txtBtnSwitchPrincipalServicio;
        private bool _servicioActivo;
        private GameObject _mensajeServicioDesactivadoObj;
        private Image _bgMensajeServicioDesactivado;
        private TextMeshProUGUI _txtMensajeServicioDesactivado;
        private GameObject _contenedorOpcionesServicioObj;
        private readonly List<TarjetaOpcionServicioUI> _tarjetasServicio = new List<TarjetaOpcionServicioUI>();

        private TMP_FontAsset _fuenteUI;

        public GameObject PanelRoot => _panelRoot;
        public GameObject PanelSub2Root => _panelSub2Root;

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

        public GameObject ConstruirPanelSubPestana2(
            Transform parent,
            TMP_FontAsset fuenteUI,
            Action onToggleActivarServicio,
            Action<TipoOpcionServicio> onToggleOpcionServicio)
        {
            if (fuenteUI != null) _fuenteUI = fuenteUI;
            _tarjetasServicio.Clear();

            _panelSub2Root = new GameObject("Mecanicas_Sub2_JuegoComoServicio", typeof(RectTransform), typeof(VerticalLayoutGroup));
            _panelSub2Root.transform.SetParent(parent, false);
            EstirarRect(_panelSub2Root.GetComponent<RectTransform>());
            VerticalLayoutGroup rootVlg = _panelSub2Root.GetComponent<VerticalLayoutGroup>();
            rootVlg.spacing = 6f;
            rootVlg.childAlignment = TextAnchor.UpperCenter;
            rootVlg.childControlWidth = true;
            rootVlg.childControlHeight = true;
            rootVlg.childForceExpandWidth = true;
            rootVlg.childForceExpandHeight = false;

            // Tarjeta superior: Switch principal "Activar Juego como Servicio" + descripción
            GameObject masterCard = new GameObject("Switch_ActivarJuegoComoServicio", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            masterCard.transform.SetParent(_panelSub2Root.transform, false);
            LayoutElement mLe = masterCard.GetComponent<LayoutElement>();
            mLe.preferredHeight = 64f;
            mLe.minHeight = 64f;
            mLe.flexibleHeight = 0f;
            _bgSwitchPrincipalServicio = masterCard.GetComponent<Image>();

            VerticalLayoutGroup mVlg = masterCard.GetComponent<VerticalLayoutGroup>();
            mVlg.padding = new RectOffset(14, 14, 5, 5);
            mVlg.spacing = 3f;
            mVlg.childAlignment = TextAnchor.UpperLeft;
            mVlg.childControlWidth = true;
            mVlg.childControlHeight = true;
            mVlg.childForceExpandWidth = true;
            mVlg.childForceExpandHeight = false;

            GameObject mTop = new GameObject("FilaSuperior", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            mTop.transform.SetParent(masterCard.transform, false);
            LayoutElement mTopLe = mTop.GetComponent<LayoutElement>();
            mTopLe.minHeight = 24f;
            mTopLe.preferredHeight = 24f;
            mTopLe.flexibleHeight = 0f;
            HorizontalLayoutGroup mTopHlg = mTop.GetComponent<HorizontalLayoutGroup>();
            mTopHlg.spacing = 12f;
            mTopHlg.childAlignment = TextAnchor.MiddleLeft;
            mTopHlg.childControlWidth = true;
            mTopHlg.childControlHeight = true;
            mTopHlg.childForceExpandWidth = false;
            mTopHlg.childForceExpandHeight = true;

            _tituloSwitchPrincipalServicio = CrearTexto(mTop.transform, "Titulo", "Activar Juego como Servicio (Live Service)", 14.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            _tituloSwitchPrincipalServicio.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            GameObject mBtnObj = new GameObject("BtnSwitchPrincipal", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            mBtnObj.transform.SetParent(mTop.transform, false);
            LayoutElement mBtnLe = mBtnObj.GetComponent<LayoutElement>();
            mBtnLe.preferredWidth = 220f;
            mBtnLe.minWidth = 200f;
            _bgBtnSwitchPrincipalServicio = mBtnObj.GetComponent<Image>();
            _btnSwitchPrincipalServicio = mBtnObj.GetComponent<Button>();
            _btnSwitchPrincipalServicio.targetGraphic = _bgBtnSwitchPrincipalServicio;
            _txtBtnSwitchPrincipalServicio = CrearTexto(mBtnObj.transform, "Texto", "DESACTIVADO", 12.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(_txtBtnSwitchPrincipalServicio.rectTransform, 8f, 2f, 8f, 2f);
            _btnSwitchPrincipalServicio.onClick.AddListener(() => onToggleActivarServicio?.Invoke());

            _descSwitchPrincipalServicio = CrearTexto(masterCard.transform, "Descripcion",
                JuegosDeServicio.DescripcionPrincipalLiveService, 10.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            _descSwitchPrincipalServicio.textWrappingMode = TextWrappingModes.Normal;
            _descSwitchPrincipalServicio.overflowMode = TextOverflowModes.Ellipsis;
            _descSwitchPrincipalServicio.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

            // Mensaje cuando Live Service está desactivado
            _mensajeServicioDesactivadoObj = new GameObject("MensajeServicioDesactivado", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            _mensajeServicioDesactivadoObj.transform.SetParent(_panelSub2Root.transform, false);
            LayoutElement msgLe = _mensajeServicioDesactivadoObj.GetComponent<LayoutElement>();
            msgLe.preferredHeight = 96f;
            msgLe.minHeight = 96f;
            msgLe.flexibleHeight = 0f;
            _bgMensajeServicioDesactivado = _mensajeServicioDesactivadoObj.GetComponent<Image>();
            _bgMensajeServicioDesactivado.raycastTarget = false;

            _txtMensajeServicioDesactivado = CrearTexto(_mensajeServicioDesactivadoObj.transform, "TextoAviso",
                "Activa 'Juego como Servicio' arriba para habilitar suscripciones, tiendas de skins, sistema Gacha, pases de batalla y eventos temporales.",
                13f, FontStyles.Bold, TextAlignmentOptions.Center);
            _txtMensajeServicioDesactivado.textWrappingMode = TextWrappingModes.Normal;
            EstirarRect(_txtMensajeServicioDesactivado.rectTransform, 24f, 12f, 24f, 12f);

            // Contenedor de las 6 opciones acumulables (3 filas x 2 columnas)
            _contenedorOpcionesServicioObj = new GameObject("ContenedorOpcionesServicio", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            _contenedorOpcionesServicioObj.transform.SetParent(_panelSub2Root.transform, false);
            _contenedorOpcionesServicioObj.GetComponent<LayoutElement>().flexibleHeight = 1f;
            VerticalLayoutGroup opsVlg = _contenedorOpcionesServicioObj.GetComponent<VerticalLayoutGroup>();
            opsVlg.spacing = 6f;
            opsVlg.childAlignment = TextAnchor.UpperCenter;
            opsVlg.childControlWidth = true;
            opsVlg.childControlHeight = true;
            opsVlg.childForceExpandWidth = true;
            opsVlg.childForceExpandHeight = false;

            DefinicionOpcionServicio[] opciones = JuegosDeServicio.CatalogoOpciones;
            for (int i = 0; i < opciones.Length; i += 2)
            {
                GameObject row = new GameObject($"FilaServicio_{i / 2}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                row.transform.SetParent(_contenedorOpcionesServicioObj.transform, false);
                row.GetComponent<LayoutElement>().flexibleHeight = 0f;
                HorizontalLayoutGroup rowHlg = row.GetComponent<HorizontalLayoutGroup>();
                rowHlg.spacing = 10f;
                rowHlg.childAlignment = TextAnchor.UpperCenter;
                rowHlg.childControlWidth = true;
                rowHlg.childControlHeight = true;
                rowHlg.childForceExpandWidth = true;
                rowHlg.childForceExpandHeight = false;

                CrearTarjetaOpcionServicio(row.transform, opciones[i], onToggleOpcionServicio);
                if (i + 1 < opciones.Length)
                {
                    CrearTarjetaOpcionServicio(row.transform, opciones[i + 1], onToggleOpcionServicio);
                }
            }

            return _panelSub2Root;
        }

        private void CrearTarjetaOpcionServicio(
            Transform parent,
            DefinicionOpcionServicio def,
            Action<TipoOpcionServicio> onToggleOpcionServicio)
        {
            GameObject card = new GameObject($"Servicio_{def.tipo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement cardLe = card.GetComponent<LayoutElement>();
            cardLe.minWidth = 0f;
            cardLe.preferredWidth = 0f;
            cardLe.flexibleWidth = 1f;
            cardLe.preferredHeight = 68f;
            cardLe.minHeight = 68f;
            cardLe.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 5, 5);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            GameObject topRow = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(card.transform, false);
            LayoutElement topLe = topRow.GetComponent<LayoutElement>();
            topLe.minHeight = 16f;
            topLe.preferredHeight = 16f;
            topLe.flexibleHeight = 0f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 6f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTitulo = CrearTexto(topRow.transform, "Titulo", def.nombre, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTitulo.enableAutoSizing = true;
            lblTitulo.fontSizeMin = 9.5f;
            lblTitulo.fontSizeMax = 12.5f;
            lblTitulo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            string metaTxt = $"Año {def.anoDesbloqueo} • +{IdiomaDoblajeJuegos.FormatearCostoCorto(def.costoImplementacionUSD)}";
            TextMeshProUGUI lblMeta = CrearTexto(topRow.transform, "Meta", metaTxt, 9.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement metaLe = lblMeta.gameObject.AddComponent<LayoutElement>();
            metaLe.preferredWidth = 96f;
            metaLe.minWidth = 88f;

            CrearBadgeRecomendacion(topRow.transform, out GameObject badgeObj, out LayoutElement badgeLe, out Image badgeBg, out TextMeshProUGUI badgeTxt);

            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion", def.descripcion, 9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = lblDesc.gameObject.AddComponent<LayoutElement>();
            descLe.preferredHeight = 22f;
            descLe.minHeight = 22f;

            GameObject btnObj = new GameObject("BtnSwitch", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnObj.transform.SetParent(card.transform, false);
            LayoutElement btnLe = btnObj.GetComponent<LayoutElement>();
            btnLe.preferredHeight = 22f;
            btnLe.minHeight = 22f;

            Image btnBg = btnObj.GetComponent<Image>();
            Button btn = btnObj.GetComponent<Button>();
            btn.targetGraphic = btnBg;
            TextMeshProUGUI btnTxt = CrearTexto(btnObj.transform, "Texto", "DESACTIVADO", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(btnTxt.rectTransform, 8f, 2f, 8f, 2f);

            TipoOpcionServicio tipoCap = def.tipo;
            btn.onClick.AddListener(() => onToggleOpcionServicio?.Invoke(tipoCap));

            _tarjetasServicio.Add(new TarjetaOpcionServicioUI
            {
                tipo = def.tipo,
                anoDesbloqueo = def.anoDesbloqueo,
                fondoTarjeta = card.GetComponent<Image>(),
                textoTitulo = lblTitulo,
                textoMeta = lblMeta,
                badgeObj = badgeObj,
                badgeLayout = badgeLe,
                fondoBadge = badgeBg,
                textoBadge = badgeTxt,
                etiquetaActual = EtiquetaRecomendacionMecanica.Ninguna,
                textoDescripcion = lblDesc,
                botonSwitch = btn,
                fondoSwitch = btnBg,
                textoSwitch = btnTxt
            });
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

            string costoTxt = $"+{IdiomaDoblajeJuegos.FormatearCostoCorto(def.costoUSD)} • +{def.semanasExtra}s • +{def.bugsBase} bugs";
            TextMeshProUGUI lblCosto = CrearTexto(topRow.transform, "Costo", costoTxt, 9.5f, FontStyles.Bold, TextAlignmentOptions.Right);
            LayoutElement costLe = lblCosto.gameObject.AddComponent<LayoutElement>();
            costLe.preferredWidth = 128f;
            costLe.minWidth = 114f;

            CrearBadgeRecomendacion(topRow.transform, out GameObject badgeObj, out LayoutElement badgeLe, out Image badgeBg, out TextMeshProUGUI badgeTxt);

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
                badgeObj = badgeObj,
                badgeLayout = badgeLe,
                fondoBadge = badgeBg,
                textoBadge = badgeTxt,
                etiquetaActual = EtiquetaRecomendacionMecanica.Ninguna,
                textoDescripcion = lblDesc,
                botonSwitch = btn,
                fondoSwitch = btnBg,
                textoSwitch = btnTxt,
                estadoActivo = false
            });
        }

        private void CrearBadgeRecomendacion(
            Transform parent,
            out GameObject badgeObj,
            out LayoutElement badgeLe,
            out Image badgeBg,
            out TextMeshProUGUI badgeTxt)
        {
            badgeObj = new GameObject("EtiquetaRecomendacion", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            badgeObj.transform.SetParent(parent, false);
            badgeLe = badgeObj.GetComponent<LayoutElement>();
            badgeLe.preferredWidth = 74f;
            badgeLe.minWidth = 66f;
            badgeLe.preferredHeight = 17f;

            badgeBg = badgeObj.GetComponent<Image>();
            badgeBg.raycastTarget = false;

            badgeTxt = CrearTexto(badgeObj.transform, "TextoBadge", "", 9f, FontStyles.Bold, TextAlignmentOptions.Center);
            EstirarRect(badgeTxt.rectTransform, 4f, 1f, 4f, 1f);
            badgeObj.SetActive(false);
        }

        private static void ActualizarBadgeRecomendacion(
            GameObject badgeObj,
            LayoutElement badgeLe,
            TextMeshProUGUI badgeTxt,
            EtiquetaRecomendacionMecanica etiqueta)
        {
            if (badgeObj == null) return;

            if (etiqueta == EtiquetaRecomendacionMecanica.Esencial)
            {
                badgeObj.SetActive(true);
                if (badgeTxt != null) badgeTxt.text = "ESENCIAL";
                if (badgeLe != null) { badgeLe.preferredWidth = 64f; badgeLe.minWidth = 64f; }
            }
            else if (etiqueta == EtiquetaRecomendacionMecanica.Sinergia)
            {
                badgeObj.SetActive(true);
                if (badgeTxt != null) badgeTxt.text = "+ SINERGIA";
                if (badgeLe != null) { badgeLe.preferredWidth = 74f; badgeLe.minWidth = 74f; }
            }
            else
            {
                badgeObj.SetActive(false);
            }
        }

        private static void EstilizarBadgeRecomendacion(
            Image badgeBg,
            TextMeshProUGUI badgeTxt,
            EtiquetaRecomendacionMecanica etiqueta,
            GameCreationModalPalette p)
        {
            if (badgeBg == null || badgeTxt == null || etiqueta == EtiquetaRecomendacionMecanica.Ninguna) return;

            if (etiqueta == EtiquetaRecomendacionMecanica.Esencial)
            {
                badgeBg.color = p.isCoffeeCreamTheme
                    ? new Color32(194, 65, 12, 255)   // Terracota intenso (alto contraste sobre crema)
                    : new Color32(245, 158, 11, 255); // Ámbar dorado (destaca sobre azul noche)
                badgeTxt.color = p.isCoffeeCreamTheme
                    ? new Color32(255, 248, 240, 255)
                    : new Color32(15, 23, 42, 255);
            }
            else
            {
                badgeBg.color = p.isCoffeeCreamTheme
                    ? new Color32(21, 128, 61, 255)   // Verde bosque elegante
                    : new Color32(16, 185, 129, 255); // Esmeralda vibrante
                badgeTxt.color = p.isCoffeeCreamTheme
                    ? new Color32(248, 255, 250, 255)
                    : new Color32(6, 28, 20, 255);
            }
        }

        public void Refrescar(DatosMecanicasSistemasProyecto datos, string idGenero = "", string idTematica = "")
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

                t.etiquetaActual = MecanicasSistemasJuegos.EvaluarRecomendacionMecanica(t.tipo, idGenero, idTematica);
                ActualizarBadgeRecomendacion(t.badgeObj, t.badgeLayout, t.textoBadge, t.etiquetaActual);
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

        public void RefrescarSubPestana2(DatosJuegoComoServicioProyecto datos, int anoActual, string idGenero = "", string idTematica = "")
        {
            DatosJuegoComoServicioProyecto actual = datos ?? new DatosJuegoComoServicioProyecto();
            _servicioActivo = actual.activarJuegoComoServicio;

            if (_txtBtnSwitchPrincipalServicio != null)
            {
                _txtBtnSwitchPrincipalServicio.text = _servicioActivo ? "ACTIVADO (+$250K)" : "DESACTIVADO";
            }

            if (_mensajeServicioDesactivadoObj != null)
            {
                _mensajeServicioDesactivadoObj.SetActive(!_servicioActivo);
            }
            if (_contenedorOpcionesServicioObj != null)
            {
                _contenedorOpcionesServicioObj.SetActive(_servicioActivo);
            }

            for (int i = 0; i < _tarjetasServicio.Count; i++)
            {
                TarjetaOpcionServicioUI t = _tarjetasServicio[i];
                bool disponible = anoActual >= t.anoDesbloqueo;
                t.bloqueadoPorAno = !disponible;
                t.estadoActivo = disponible && actual.EstaActiva(t.tipo);

                if (t.botonSwitch != null)
                {
                    t.botonSwitch.interactable = disponible;
                }
                if (t.textoSwitch != null)
                {
                    if (!disponible)
                    {
                        t.textoSwitch.text = $"DISPONIBLE EN {t.anoDesbloqueo}";
                    }
                    else
                    {
                        t.textoSwitch.text = t.estadoActivo ? "ACTIVADO" : "DESACTIVADO";
                    }
                }

                t.etiquetaActual = JuegosDeServicio.EvaluarRecomendacionServicio(t.tipo, idGenero, idTematica);
                ActualizarBadgeRecomendacion(t.badgeObj, t.badgeLayout, t.textoBadge, t.etiquetaActual);
            }

            if (_panelSub2Root != null && _panelSub2Root.activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelSub2Root.GetComponent<RectTransform>());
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
                EstilizarBadgeRecomendacion(t.fondoBadge, t.textoBadge, t.etiquetaActual, p);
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

            // Tema de Sub-pestaña 2: Juego como Servicio
            if (_panelSub2Root != null)
            {
                if (_bgSwitchPrincipalServicio != null) _bgSwitchPrincipalServicio.color = p.cardUnlockedBg;
                if (_tituloSwitchPrincipalServicio != null) _tituloSwitchPrincipalServicio.color = p.cardUnlockedTitleText;
                if (_descSwitchPrincipalServicio != null) _descSwitchPrincipalServicio.color = p.cardUnlockedDescText;

                if (_bgBtnSwitchPrincipalServicio != null) _bgBtnSwitchPrincipalServicio.color = Color.white;
                if (_btnSwitchPrincipalServicio != null)
                {
                    ColorBlock cb = _btnSwitchPrincipalServicio.colors;
                    cb.normalColor = _servicioActivo ? p.paginationActiveBg : p.cardLockedBg;
                    cb.highlightedColor = _servicioActivo ? p.paginationActiveHover : p.cardUnlockedHoverBg;
                    cb.pressedColor = p.cardUnlockedPressedBg;
                    cb.selectedColor = cb.normalColor;
                    cb.colorMultiplier = 1f;
                    cb.fadeDuration = 0.08f;
                    _btnSwitchPrincipalServicio.colors = cb;
                }
                if (_txtBtnSwitchPrincipalServicio != null)
                {
                    _txtBtnSwitchPrincipalServicio.color = _servicioActivo ? p.paginationActiveText : p.cardUnlockedDescText;
                }

                if (_bgMensajeServicioDesactivado != null) _bgMensajeServicioDesactivado.color = bloqueBg;
                if (_txtMensajeServicioDesactivado != null) _txtMensajeServicioDesactivado.color = p.cardUnlockedDescText;

                for (int i = 0; i < _tarjetasServicio.Count; i++)
                {
                    TarjetaOpcionServicioUI t = _tarjetasServicio[i];
                    if (t.fondoTarjeta != null) t.fondoTarjeta.color = t.bloqueadoPorAno ? p.cardLockedBg : p.cardUnlockedBg;
                    if (t.textoTitulo != null) t.textoTitulo.color = t.bloqueadoPorAno ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                    if (t.textoMeta != null) t.textoMeta.color = t.bloqueadoPorAno ? p.cardUnlockedDescText : p.topAccentStripColor;
                    EstilizarBadgeRecomendacion(t.fondoBadge, t.textoBadge, t.etiquetaActual, p);
                    if (t.textoDescripcion != null) t.textoDescripcion.color = p.cardUnlockedDescText;

                    if (t.fondoSwitch != null) t.fondoSwitch.color = Color.white;
                    if (t.botonSwitch != null)
                    {
                        ColorBlock cb = t.botonSwitch.colors;
                        if (t.bloqueadoPorAno)
                        {
                            cb.normalColor = p.cardLockedBg;
                            cb.highlightedColor = p.cardLockedBg;
                            cb.pressedColor = p.cardLockedBg;
                            cb.disabledColor = p.cardLockedBg;
                        }
                        else
                        {
                            cb.normalColor = t.estadoActivo ? p.paginationActiveBg : p.cardLockedBg;
                            cb.highlightedColor = t.estadoActivo ? p.paginationActiveHover : p.cardUnlockedHoverBg;
                            cb.pressedColor = p.cardUnlockedPressedBg;
                            cb.disabledColor = p.cardLockedBg;
                        }
                        cb.selectedColor = cb.normalColor;
                        cb.colorMultiplier = 1f;
                        cb.fadeDuration = 0.08f;
                        t.botonSwitch.colors = cb;
                    }
                    if (t.textoSwitch != null)
                    {
                        t.textoSwitch.color = (!t.bloqueadoPorAno && t.estadoActivo)
                            ? p.paginationActiveText
                            : p.cardUnlockedDescText;
                    }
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
