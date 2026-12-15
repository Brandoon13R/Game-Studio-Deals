using System;
using System.Collections.Generic;
using GameStudioDeals.UI.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Diseño e interfaz de la Pestaña 7: Mundo y Progresión.
    /// 6 opciones por sub-pestaña en exactamente 3 filas x 2 columnas:
    /// - Sub-pestaña 1: Fila 1 (Estructura del Mapa | Variedad de Biomas), Fila 2 (Interiores Explorables | Diseño de Niveles), Fila 3 (Secretos y Coleccionables | Viaje Rápido)
    /// - Sub-pestaña 2: Fila 1 (Esquema de Dificultad | Nueva Partida+), Fila 2 (Logros / Trofeos | Modo Foto), Fila 3 (Contenido Post-Game | Soporte para Mods)
    /// </summary>
    public class InterfazMundoProgresion
    {
        private class TarjetaSelectorMundoUI
        {
            public Image fondoTarjeta;
            public LayoutElement layoutTarjeta;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI subtexto;
            public TextMeshProUGUI valor;
            public Button btnPrev;
            public Image bgPrev;
            public TextMeshProUGUI txtPrev;
            public Button btnNext;
            public Image bgNext;
            public TextMeshProUGUI txtNext;
            public Button btnDesbloquear;
            public Image bgDesbloquear;
            public TextMeshProUGUI txtDesbloquear;
            public Action onDesbloquear;
            public EstadoDesbloqueoOpcion estado = EstadoDesbloqueoOpcion.Desbloqueado;
            public bool asequible = true;
        }

        private class TarjetaSwitchMundoUI
        {
            public Image fondoTarjeta;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI descripcion;
            public Button boton;
            public Image bgBoton;
            public TextMeshProUGUI txtBoton;
            public bool bloqueado;
            public bool requiereDesbloqueo;
            public bool asequible = true;
            public bool activo;
        }

        private GameObject _panelSub1;
        private GameObject _panelSub2;
        private TMP_FontAsset _fuenteUI;

        // Sub-pestaña 1
        private TarjetaSelectorMundoUI _filaMapa;
        private TarjetaSelectorMundoUI _filaBiomas;
        private TarjetaSelectorMundoUI _filaInteriores;
        private TarjetaSelectorMundoUI _filaDisenoNiveles;
        private TarjetaSelectorMundoUI _filaSecretos;
        private TarjetaSwitchMundoUI _swViajeRapido;

        // Sub-pestaña 2
        private TarjetaSelectorMundoUI _filaDificultad;
        private TarjetaSwitchMundoUI _swNuevaPartidaPlus;
        private TarjetaSwitchMundoUI _swLogros;
        private TarjetaSwitchMundoUI _swModoFoto;
        private TarjetaSwitchMundoUI _swPostGame;
        private TarjetaSwitchMundoUI _swMods;

        private class CabeceraSeccionMundoUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI texto;
        }

        private readonly List<TarjetaSelectorMundoUI> _todosSelectores = new List<TarjetaSelectorMundoUI>();
        private readonly List<TarjetaSwitchMundoUI> _todosSwitches = new List<TarjetaSwitchMundoUI>();
        private readonly List<CabeceraSeccionMundoUI> _cabecerasSeccion = new List<CabeceraSeccionMundoUI>();

        public GameObject PanelSub1 => _panelSub1;
        public GameObject PanelSub2 => _panelSub2;

        public void ConstruirSubPaneles(
            Transform parent,
            TMP_FontAsset fuenteUI,
            Action<int> onCambiarMapa,
            Action<int> onCambiarBiomas,
            Action<int> onCambiarInteriores,
            Action<int> onCambiarDisenoNiveles,
            Action<int> onCambiarSecretos,
            Action onToggleViajeRapido,
            Action<int> onCambiarDificultad,
            Action onClickNuevaPartidaPlus,
            Action onClickLogros,
            Action onClickModoFoto,
            Action onClickPostGame,
            Action onClickMods)
        {
            _fuenteUI = fuenteUI;
            _todosSelectores.Clear();
            _todosSwitches.Clear();
            _cabecerasSeccion.Clear();

            // VISTA UNIFICADA MUNDO: 2 columnas simétricas (6 izq / 6 der) con cabeceras de sección
            _panelSub1 = CrearSubPanelConScroll(parent, "Mundo_Unificado", out Transform munCont);
            Transform filaCols = CrearFilaDosColumnas(munCont, "Fila_Mundo_DosCols");
            Transform colIzq = CrearColumnaVertical(filaCols, "Col_Mundo_Izq");
            Transform colDer = CrearColumnaVertical(filaCols, "Col_Mundo_Der");

            // COLUMNA IZQUIERDA: Mapa, Biomas y Exploración
            CrearEncabezadoSeccion(colIzq, "MAPA, BIOMAS Y EXPLORACIÓN");
            _filaMapa = CrearTarjetaSelector(colIzq, "Estructura del Mapa",
                "Escala base. Con Mundo Abierto (Pestaña 5), nivel 3 o 4 da sinergia.",
                () => onCambiarMapa?.Invoke(-1), () => onCambiarMapa?.Invoke(1), conBotonDesbloqueo: true);
            _filaBiomas = CrearTarjetaSelector(colIzq, "Biomas y Entornos",
                "Desde un lugar cerrado único (ej. nave o mansión) hasta ecosistemas completos.",
                () => onCambiarBiomas?.Invoke(-1), () => onCambiarBiomas?.Invoke(1), conBotonDesbloqueo: false);
            _filaInteriores = CrearTarjetaSelector(colIzq, "Interiores Explorables",
                "Sube mucho la inmersión en juegos urbanos, RPGs y mundo abierto.",
                () => onCambiarInteriores?.Invoke(-1), () => onCambiarInteriores?.Invoke(1), conBotonDesbloqueo: false);
            _filaDisenoNiveles = CrearTarjetaSelector(colIzq, "Diseño de Niveles",
                "Muy valorado por la crítica en Soulslike, Sigilo, Plataformas y Aventura.",
                () => onCambiarDisenoNiveles?.Invoke(-1), () => onCambiarDisenoNiveles?.Invoke(1), conBotonDesbloqueo: false);
            _filaSecretos = CrearTarjetaSelector(colIzq, "Secretos y Coleccionables",
                "Aumenta las horas de juego percibidas y la exploración.",
                () => onCambiarSecretos?.Invoke(-1), () => onCambiarSecretos?.Invoke(1), conBotonDesbloqueo: false);
            _swViajeRapido = CrearTarjetaSwitch(colIzq, "Sistema de Viaje Rápido (Gratis)",
                "Mejora la comodidad del jugador; muy recomendable en Semi-abierto o Mundo Abierto.",
                onToggleViajeRapido);

            // COLUMNA DERECHA: Dificultad y Rejugabilidad
            CrearEncabezadoSeccion(colDer, "DIFICULTAD Y REJUGABILIDAD");
            _filaDificultad = CrearTarjetaSelector(colDer, "Esquema de Dificultad",
                "Define el público; Desafiante da sinergia fuerte con Soulslike y Acción.",
                () => onCambiarDificultad?.Invoke(-1), () => onCambiarDificultad?.Invoke(1), conBotonDesbloqueo: false);
            _swNuevaPartidaPlus = CrearTarjetaSwitch(colDer, "Nueva Partida+ (New Game+)",
                "Aumenta rejugabilidad y nota de duración sin crear otra campaña (I+D).",
                onClickNuevaPartidaPlus);
            _swLogros = CrearTarjetaSwitch(colDer, "Sistema de Logros / Trofeos",
                "Engancha a jugadores completistas y sube retención (2005 • I+D • Era 360/Steam).",
                onClickLogros);
            _swModoFoto = CrearTarjetaSwitch(colDer, "Modo Foto (Photo Mode)",
                "Genera Hype orgánico gratis en redes con buena Calidad Gráfica (2014 • I+D).",
                onClickModoFoto);
            _swPostGame = CrearTarjetaSwitch(colDer, "Contenido Post-Game",
                "Jefes ocultos y mazmorras extra. Eleva reseñas en RPGs y juegos largos (I+D).",
                onClickPostGame);
            _swMods = CrearTarjetaSwitch(colDer, "Soporte para Mods",
                "Extiende ventas durante meses extra y suma mucha reputación (2004 • I+D).",
                onClickMods);

            _panelSub2 = CrearSubPanelVertical(parent, "Mundo_Sub2_Oculto");
            _panelSub2.SetActive(false);
        }

        public void Refrescar(
            DatosMundoProgresionProyecto m,
            int anoActual,
            Func<int, bool> tienePuntos,
            Action<EstructuraMapa> onDesbloquearMapa)
        {
            if (m == null) return;

            // --- SUB-PESTAÑA 1 ---
            EstadoDesbloqueoOpcion estMapa = MundoProgresion.EvaluarEstadoEstructuraMapa(m.estructuraMapa, anoActual);
            string txtMapa = estMapa == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{MundoProgresion.FormatearEstructuraMapa(m.estructuraMapa)} — Disponible en {MundoProgresion.ObtenerAnoEstructuraMapa(m.estructuraMapa)}"
                : MundoProgresion.FormatearEstructuraMapa(m.estructuraMapa);
            EstructuraMapa mapaCap = m.estructuraMapa;
            ActualizarSelector(_filaMapa, txtMapa, (int)m.estructuraMapa, 0, 3, estMapa,
                estMapa == EstadoDesbloqueoOpcion.ListoParaInvestigar,
                "INVESTIGAR EN I+D",
                true,
                () => onDesbloquearMapa?.Invoke(mapaCap));

            ActualizarSelector(_filaBiomas, MundoProgresion.FormatearVariedadBiomas(m.variedadBiomas), (int)m.variedadBiomas, 0, 3,
                EstadoDesbloqueoOpcion.Desbloqueado, false, "", true, null);

            ActualizarSelector(_filaInteriores, MundoProgresion.FormatearInteriores(m.interioresExplorables), (int)m.interioresExplorables, 0, 2,
                EstadoDesbloqueoOpcion.Desbloqueado, false, "", true, null);

            ActualizarSelector(_filaDisenoNiveles, MundoProgresion.FormatearDisenoNiveles(m.disenoNiveles), (int)m.disenoNiveles, 0, 2,
                EstadoDesbloqueoOpcion.Desbloqueado, false, "", true, null);

            ActualizarSelector(_filaSecretos, MundoProgresion.FormatearSecretos(m.secretosColeccionables), (int)m.secretosColeccionables, 0, 2,
                EstadoDesbloqueoOpcion.Desbloqueado, false, "", true, null);

            _swViajeRapido.bloqueado = false;
            _swViajeRapido.requiereDesbloqueo = false;
            _swViajeRapido.activo = m.activarViajeRapido;
            _swViajeRapido.boton.interactable = true;
            _swViajeRapido.txtBoton.text = m.activarViajeRapido ? "ACTIVADO" : "DESACTIVADO";

            // --- SUB-PESTAÑA 2 ---
            ActualizarSelector(_filaDificultad, MundoProgresion.FormatearDificultad(m.esquemaDificultad), (int)m.esquemaDificultad, 0, 3,
                EstadoDesbloqueoOpcion.Desbloqueado, false, "", true, null);

            ActualizarSwitchConDesbloqueo(_swNuevaPartidaPlus, TipoSwitchMundo.NuevaPartidaPlus, m.activarNuevaPartidaPlus, anoActual, tienePuntos);
            ActualizarSwitchConDesbloqueo(_swLogros, TipoSwitchMundo.SistemaLogrosTrofeos, m.activarLogrosTrofeos, anoActual, tienePuntos);
            ActualizarSwitchConDesbloqueo(_swModoFoto, TipoSwitchMundo.ModoFoto, m.activarModoFoto, anoActual, tienePuntos);
            ActualizarSwitchConDesbloqueo(_swPostGame, TipoSwitchMundo.ContenidoPostGame, m.activarContenidoPostGame, anoActual, tienePuntos);
            ActualizarSwitchConDesbloqueo(_swMods, TipoSwitchMundo.SoporteMods, m.activarSoporteMods, anoActual, tienePuntos);

            if (_panelSub1 != null && _panelSub1.activeInHierarchy)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelSub1.GetComponent<RectTransform>());
            if (_panelSub2 != null && _panelSub2.activeInHierarchy)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelSub2.GetComponent<RectTransform>());
        }

        private static void ActualizarSelector(
            TarjetaSelectorMundoUI ui,
            string textoValor,
            int actual,
            int min,
            int max,
            EstadoDesbloqueoOpcion estado,
            bool mostrarUnlock,
            string textoUnlock,
            bool asequible,
            Action onUnlock)
        {
            if (ui == null) return;
            ui.estado = estado;
            ui.asequible = asequible;
            ui.onDesbloquear = onUnlock;
            ui.valor.text = textoValor;
            ui.btnPrev.interactable = actual > min;
            ui.btnNext.interactable = actual < max;

            if (ui.btnDesbloquear != null)
            {
                ui.btnDesbloquear.gameObject.SetActive(mostrarUnlock);
                if (mostrarUnlock && ui.txtDesbloquear != null)
                {
                    ui.txtDesbloquear.text = textoUnlock;
                }
            }
            if (ui.layoutTarjeta != null)
            {
                float alto = mostrarUnlock ? 96f : 72f;
                ui.layoutTarjeta.minHeight = alto;
                ui.layoutTarjeta.preferredHeight = alto;
                ui.layoutTarjeta.flexibleHeight = 0f;
            }
        }

        private static void ActualizarSwitchConDesbloqueo(
            TarjetaSwitchMundoUI sw,
            TipoSwitchMundo tipo,
            bool activo,
            int anoActual,
            Func<int, bool> tienePuntos)
        {
            if (sw == null) return;
            EstadoDesbloqueoOpcion estado = MundoProgresion.EvaluarEstadoSwitch(tipo, anoActual);
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                sw.bloqueado = true;
                sw.requiereDesbloqueo = false;
                sw.activo = false;
                sw.boton.interactable = false;
                sw.txtBoton.text = $"DISPONIBLE EN {MundoProgresion.ObtenerAnoSwitch(tipo)}";
            }
            else if (estado == EstadoDesbloqueoOpcion.ListoParaInvestigar)
            {
                sw.bloqueado = false;
                sw.requiereDesbloqueo = true;
                sw.activo = false;
                sw.asequible = true;
                sw.boton.interactable = true;
                sw.txtBoton.text = "INVESTIGAR EN I+D";
            }
            else
            {
                sw.bloqueado = false;
                sw.requiereDesbloqueo = false;
                sw.activo = activo;
                sw.boton.interactable = true;
                sw.txtBoton.text = activo ? "ACTIVADO" : "DESACTIVADO";
            }
        }

        public void AplicarTema(GameCreationModalPalette p)
        {
            Color bgCabSec = p.isCoffeeCreamTheme
                ? new Color(0.22f, 0.14f, 0.09f, 0.12f)
                : new Color(0.05f, 0.09f, 0.18f, 0.85f);
            for (int i = 0; i < _cabecerasSeccion.Count; i++)
            {
                var c = _cabecerasSeccion[i];
                if (c.fondo != null) c.fondo.color = bgCabSec;
                if (c.franja != null) c.franja.color = p.topAccentStripColor;
                if (c.texto != null) c.texto.color = p.headerTitleColor;
            }

            for (int i = 0; i < _todosSelectores.Count; i++)
            {
                TarjetaSelectorMundoUI s = _todosSelectores[i];
                bool blq = s.estado == EstadoDesbloqueoOpcion.BloqueadoPorAno;
                s.fondoTarjeta.color = blq ? p.cardLockedBg : p.cardUnlockedBg;
                s.titulo.color = blq ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                s.subtexto.color = p.cardUnlockedDescText;
                s.valor.color = blq ? p.cardUnlockedDescText : p.topAccentStripColor;

                EstiloBoton(s.btnPrev, s.bgPrev, s.txtPrev, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(s.btnNext, s.bgNext, s.txtNext, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);

                if (s.btnDesbloquear != null)
                {
                    if (s.asequible)
                        EstiloBoton(s.btnDesbloquear, s.bgDesbloquear, s.txtDesbloquear, p.footerNextBtnBg, p.footerNextBtnHover, p.footerNextBtnPressed, p.footerNextBtnText);
                    else
                        EstiloBoton(s.btnDesbloquear, s.bgDesbloquear, s.txtDesbloquear, p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                }
            }

            for (int i = 0; i < _todosSwitches.Count; i++)
            {
                TarjetaSwitchMundoUI sw = _todosSwitches[i];
                bool cardDim = sw.bloqueado || sw.requiereDesbloqueo;
                sw.fondoTarjeta.color = cardDim ? p.cardLockedBg : p.cardUnlockedBg;
                sw.titulo.color = cardDim ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                sw.descripcion.color = p.cardUnlockedDescText;

                if (sw.bloqueado)
                {
                    EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton, p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                }
                else if (sw.requiereDesbloqueo)
                {
                    if (sw.asequible)
                        EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.topAccentStripColor);
                    else
                        EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton, p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                }
                else
                {
                    EstiloBoton(sw.boton, sw.bgBoton, sw.txtBoton,
                        sw.activo ? p.paginationActiveBg : p.cardLockedBg,
                        sw.activo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                        p.cardUnlockedPressedBg,
                        sw.activo ? p.paginationActiveText : p.cardUnlockedDescText);
                }
            }
        }

        // =====================================================================
        // BUILDERS UI (3 FILAS EXACTAS x 2 COLUMNAS, ALINEACIÓN 50/50)
        // =====================================================================

        private void CrearEncabezadoSeccion(Transform parent, string titulo)
        {
            GameObject headerObj = new GameObject($"Seccion_{titulo}", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            headerObj.transform.SetParent(parent, false);
            LayoutElement hLe = headerObj.GetComponent<LayoutElement>();
            hLe.minHeight = 22f; hLe.preferredHeight = 22f; hLe.flexibleHeight = 0f;
            Image bg = headerObj.GetComponent<Image>();
            bg.raycastTarget = false;

            HorizontalLayoutGroup hlg = headerObj.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(0, 8, 0, 0);
            hlg.spacing = 8f;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

            GameObject stripObj = new GameObject("Franja", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            stripObj.transform.SetParent(headerObj.transform, false);
            stripObj.GetComponent<LayoutElement>().preferredWidth = 3.5f;
            Image franja = stripObj.GetComponent<Image>();
            franja.raycastTarget = false;

            TextMeshProUGUI lbl = CrearTexto(headerObj.transform, "TituloSeccion", titulo, 10.5f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            lbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _cabecerasSeccion.Add(new CabeceraSeccionMundoUI { fondo = bg, franja = franja, texto = lbl });
        }

        private static GameObject CrearSubPanelConScroll(Transform parent, string nombre, out Transform contenido)
        {
            GameObject root = new GameObject(nombre, typeof(RectTransform), typeof(ScrollRect));
            root.transform.SetParent(parent, false);
            EstirarRect(root.GetComponent<RectTransform>());

            GameObject vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(root.transform, false);
            EstirarRect(vp.GetComponent<RectTransform>());

            GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentObj.transform.SetParent(vp.transform, false);
            RectTransform cRt = contentObj.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 1f); cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(0.5f, 1f); cRt.offsetMin = Vector2.zero; cRt.offsetMax = Vector2.zero;

            VerticalLayoutGroup vlg = contentObj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(0, 0, 0, 6);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            contentObj.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect sr = root.GetComponent<ScrollRect>();
            sr.viewport = vp.GetComponent<RectTransform>();
            sr.content = cRt;
            sr.horizontal = false; sr.vertical = true; sr.scrollSensitivity = 32f;

            contenido = contentObj.transform;
            return root;
        }

        private static Transform CrearColumnaVertical(Transform parent, string nombre)
        {
            GameObject col = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            col.transform.SetParent(parent, false);
            LayoutElement le = col.GetComponent<LayoutElement>();
            le.minWidth = 0f; le.preferredWidth = 0f; le.flexibleWidth = 1f; le.flexibleHeight = 0f;
            VerticalLayoutGroup vlg = col.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 5f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
            return col.transform;
        }

        private static GameObject CrearSubPanelVertical(Transform parent, string nombre)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup));
            obj.transform.SetParent(parent, false);
            EstirarRect(obj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = obj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 6f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return obj;
        }

        private static Transform CrearFilaDosColumnas(Transform parent, string nombre)
        {
            GameObject row = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.GetComponent<LayoutElement>();
            rowLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.UpperCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            return row.transform;
        }

        private TarjetaSelectorMundoUI CrearTarjetaSelector(
            Transform parent,
            string titulo,
            string subtexto,
            Action onPrev,
            Action onNext,
            bool conBotonDesbloqueo)
        {
            GameObject card = new GameObject($"Selector_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = 72f;
            le.minHeight = 72f;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 5, 5);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 16f;
            titLe.preferredHeight = 16f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI lblSub = CrearTexto(card.transform, "Subtexto", subtexto, 9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblSub.textWrappingMode = TextWrappingModes.Normal;
            lblSub.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement subLe = lblSub.gameObject.AddComponent<LayoutElement>();
            subLe.minHeight = 16f;
            subLe.preferredHeight = 16f;
            subLe.flexibleHeight = 0f;

            GameObject selRow = new GameObject("FilaSelector", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            selRow.transform.SetParent(card.transform, false);
            LayoutElement selLe = selRow.GetComponent<LayoutElement>();
            selLe.minHeight = 24f;
            selLe.preferredHeight = 24f;
            selLe.flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = selRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            CrearBoton(selRow.transform, "BtnPrev", "<", 12.5f, FontStyles.Bold, out Button bPrev, out Image bgP, out TextMeshProUGUI tP);
            LayoutElement prevLe = bPrev.gameObject.AddComponent<LayoutElement>();
            prevLe.preferredWidth = 32f;
            prevLe.flexibleHeight = 0f;
            bPrev.onClick.AddListener(() => onPrev?.Invoke());

            TextMeshProUGUI lblVal = CrearTexto(selRow.transform, "Valor", "", 11.5f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblVal.enableAutoSizing = true;
            lblVal.fontSizeMin = 9f;
            lblVal.fontSizeMax = 11.5f;
            LayoutElement valLe = lblVal.gameObject.AddComponent<LayoutElement>();
            valLe.flexibleWidth = 1f;
            valLe.flexibleHeight = 0f;

            CrearBoton(selRow.transform, "BtnNext", ">", 12.5f, FontStyles.Bold, out Button bNext, out Image bgN, out TextMeshProUGUI tN);
            LayoutElement nextLe = bNext.gameObject.AddComponent<LayoutElement>();
            nextLe.preferredWidth = 32f;
            nextLe.flexibleHeight = 0f;
            bNext.onClick.AddListener(() => onNext?.Invoke());

            Button bUnlock = null;
            Image bgU = null;
            TextMeshProUGUI tU = null;
            if (conBotonDesbloqueo)
            {
                CrearBoton(card.transform, "BtnDesbloquear", "INVESTIGAR EN I+D", 10f, FontStyles.Bold, out bUnlock, out bgU, out tU);
                LayoutElement uLe = bUnlock.gameObject.AddComponent<LayoutElement>();
                uLe.minHeight = 22f;
                uLe.preferredHeight = 22f;
                uLe.flexibleHeight = 0f;
                bUnlock.gameObject.SetActive(false);
            }

            var ui = new TarjetaSelectorMundoUI
            {
                fondoTarjeta = card.GetComponent<Image>(),
                layoutTarjeta = le,
                titulo = lblTit,
                subtexto = lblSub,
                valor = lblVal,
                btnPrev = bPrev,
                bgPrev = bgP,
                txtPrev = tP,
                btnNext = bNext,
                bgNext = bgN,
                txtNext = tN,
                btnDesbloquear = bUnlock,
                bgDesbloquear = bgU,
                txtDesbloquear = tU
            };
            if (bUnlock != null)
            {
                bUnlock.onClick.AddListener(() => ui.onDesbloquear?.Invoke());
            }
            _todosSelectores.Add(ui);
            return ui;
        }

        private TarjetaSwitchMundoUI CrearTarjetaSwitch(Transform parent, string titulo, string desc, Action onClick)
        {
            GameObject card = new GameObject($"Switch_{titulo}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            card.transform.SetParent(parent, false);
            LayoutElement le = card.GetComponent<LayoutElement>();
            le.minWidth = 0f;
            le.preferredWidth = 0f;
            le.flexibleWidth = 1f;
            le.preferredHeight = 72f;
            le.minHeight = 72f;
            le.flexibleHeight = 0f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(12, 10, 5, 5);
            vlg.spacing = 2f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.minHeight = 16f;
            titLe.preferredHeight = 16f;
            titLe.flexibleHeight = 0f;

            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion", desc, 9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = lblDesc.gameObject.AddComponent<LayoutElement>();
            descLe.minHeight = 18f;
            descLe.preferredHeight = 18f;
            descLe.flexibleHeight = 0f;

            CrearBoton(card.transform, "BtnSwitch", "DESACTIVADO", 10.5f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            LayoutElement btnLe = btn.gameObject.AddComponent<LayoutElement>();
            btnLe.minHeight = 22f;
            btnLe.preferredHeight = 22f;
            btnLe.flexibleHeight = 0f;
            btn.onClick.AddListener(() => onClick?.Invoke());

            var sw = new TarjetaSwitchMundoUI
            {
                fondoTarjeta = card.GetComponent<Image>(),
                titulo = lblTit,
                descripcion = lblDesc,
                boton = btn,
                bgBoton = bg,
                txtBoton = txt
            };
            _todosSwitches.Add(sw);
            return sw;
        }

        private TextMeshProUGUI CrearTexto(Transform parent, string nombre, string contenido, float tamano, FontStyles estilo, TextAlignmentOptions alineacion)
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

        private void CrearBoton(Transform parent, string nombre, string texto, float tamano, FontStyles estilo, out Button btn, out Image bg, out TextMeshProUGUI lbl)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            obj.transform.SetParent(parent, false);
            bg = obj.GetComponent<Image>();
            btn = obj.GetComponent<Button>();
            btn.targetGraphic = bg;
            lbl = CrearTexto(obj.transform, "Texto", texto, tamano, estilo, TextAlignmentOptions.Center);
            EstirarRect(lbl.rectTransform, 6f, 2f, 6f, 2f);
        }

        private static void EstiloBoton(Button btn, Image bg, TextMeshProUGUI lbl, Color normal, Color hover, Color pressed, Color textCol)
        {
            if (bg != null) bg.color = Color.white;
            if (btn != null)
            {
                ColorBlock cb = btn.colors;
                cb.normalColor = normal;
                cb.highlightedColor = hover;
                cb.pressedColor = pressed;
                cb.selectedColor = normal;
                cb.disabledColor = normal;
                cb.colorMultiplier = 1f;
                cb.fadeDuration = 0.08f;
                btn.colors = cb;
            }
            if (lbl != null) lbl.color = textCol;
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
