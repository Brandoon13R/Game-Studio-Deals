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

        private readonly List<TarjetaSelectorMundoUI> _todosSelectores = new List<TarjetaSelectorMundoUI>();
        private readonly List<TarjetaSwitchMundoUI> _todosSwitches = new List<TarjetaSwitchMundoUI>();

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

            // SUB-PESTAÑA 1: Estructura y Diseño del Mundo (3 filas x 2 columnas)
            _panelSub1 = CrearSubPanelVertical(parent, "Mundo_Sub1_EstructuraDiseno");

            // Fila 1: Estructura del Mapa | Variedad de Biomas
            Transform f1 = CrearFilaDosColumnas(_panelSub1.transform, "Fila_Mundo1_R1");
            _filaMapa = CrearTarjetaSelector(f1, "Estructura del Mapa",
                "Escala base. Con Mundo Abierto (Pestaña 5), nivel 3 o 4 da sinergia.",
                () => onCambiarMapa?.Invoke(-1), () => onCambiarMapa?.Invoke(1), conBotonDesbloqueo: true);
            _filaBiomas = CrearTarjetaSelector(f1, "Biomas y Entornos",
                "Desde un lugar cerrado único (ej. nave o mansión) hasta ecosistemas completos.",
                () => onCambiarBiomas?.Invoke(-1), () => onCambiarBiomas?.Invoke(1), conBotonDesbloqueo: false);

            // Fila 2: Interiores Explorables | Diseño de Niveles
            Transform f2 = CrearFilaDosColumnas(_panelSub1.transform, "Fila_Mundo1_R2");
            _filaInteriores = CrearTarjetaSelector(f2, "Interiores Explorables",
                "Sube mucho la inmersión en juegos urbanos, RPGs y mundo abierto.",
                () => onCambiarInteriores?.Invoke(-1), () => onCambiarInteriores?.Invoke(1), conBotonDesbloqueo: false);
            _filaDisenoNiveles = CrearTarjetaSelector(f2, "Diseño de Niveles",
                "Muy valorado por la crítica en Soulslike, Sigilo, Plataformas y Aventura.",
                () => onCambiarDisenoNiveles?.Invoke(-1), () => onCambiarDisenoNiveles?.Invoke(1), conBotonDesbloqueo: false);

            // Fila 3: Secretos y Coleccionables | Sistema de Viaje Rápido
            Transform f3 = CrearFilaDosColumnas(_panelSub1.transform, "Fila_Mundo1_R3");
            _filaSecretos = CrearTarjetaSelector(f3, "Secretos y Coleccionables",
                "Aumenta las horas de juego percibidas y la exploración.",
                () => onCambiarSecretos?.Invoke(-1), () => onCambiarSecretos?.Invoke(1), conBotonDesbloqueo: false);
            _swViajeRapido = CrearTarjetaSwitch(f3, "Sistema de Viaje Rápido (Gratis)",
                "Mejora la comodidad del jugador; muy recomendable en Semi-abierto o Mundo Abierto.",
                onToggleViajeRapido);

            // SUB-PESTAÑA 2: Dificultad y Rejugabilidad (3 filas x 2 columnas)
            _panelSub2 = CrearSubPanelVertical(parent, "Mundo_Sub2_DificultadRejugabilidad");

            // Fila 1: Esquema de Dificultad | Nueva Partida+ (New Game+)
            Transform s2f1 = CrearFilaDosColumnas(_panelSub2.transform, "Fila_Mundo2_R1");
            _filaDificultad = CrearTarjetaSelector(s2f1, "Esquema de Dificultad",
                "Define el público; Desafiante da sinergia fuerte con Soulslike y Acción.",
                () => onCambiarDificultad?.Invoke(-1), () => onCambiarDificultad?.Invoke(1), conBotonDesbloqueo: false);
            _swNuevaPartidaPlus = CrearTarjetaSwitch(s2f1, "Nueva Partida+ (New Game+)",
                "Aumenta rejugabilidad y nota de duración sin crear otra campaña (5 PTS).",
                onClickNuevaPartidaPlus);

            // Fila 2: Sistema de Logros / Trofeos | Modo Foto (Photo Mode)
            Transform s2f2 = CrearFilaDosColumnas(_panelSub2.transform, "Fila_Mundo2_R2");
            _swLogros = CrearTarjetaSwitch(s2f2, "Sistema de Logros / Trofeos",
                "Engancha a jugadores completistas y sube retención (2005 • 5 PTS • Era 360/Steam).",
                onClickLogros);
            _swModoFoto = CrearTarjetaSwitch(s2f2, "Modo Foto (Photo Mode)",
                "Genera Hype orgánico gratis en redes con buena Calidad Gráfica (2014 • 5 PTS).",
                onClickModoFoto);

            // Fila 3: Contenido Post-Game | Soporte para Mods
            Transform s2f3 = CrearFilaDosColumnas(_panelSub2.transform, "Fila_Mundo2_R3");
            _swPostGame = CrearTarjetaSwitch(s2f3, "Contenido Post-Game",
                "Jefes ocultos y mazmorras extra. Eleva reseñas en RPGs y juegos largos (8 PTS).",
                onClickPostGame);
            _swMods = CrearTarjetaSwitch(s2f3, "Soporte para Mods",
                "Extiende ventas durante meses extra y suma mucha reputación (2004 • 10 PTS).",
                onClickMods);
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
            int ptsMapa = MundoProgresion.ObtenerCostoPTSEstructuraMapa(m.estructuraMapa);
            EstructuraMapa mapaCap = m.estructuraMapa;
            ActualizarSelector(_filaMapa, txtMapa, (int)m.estructuraMapa, 0, 3, estMapa,
                estMapa == EstadoDesbloqueoOpcion.ListoParaInvestigar,
                $"DESBLOQUEAR ({ptsMapa} PTS)",
                tienePuntos != null && tienePuntos(ptsMapa),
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
                int costoPts = MundoProgresion.ObtenerCostoPTSSwitch(tipo);
                sw.bloqueado = false;
                sw.requiereDesbloqueo = true;
                sw.activo = false;
                sw.asequible = tienePuntos != null && tienePuntos(costoPts);
                sw.boton.interactable = true;
                sw.txtBoton.text = $"DESBLOQUEAR ({costoPts} PTS)";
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

        private static GameObject CrearSubPanelVertical(Transform parent, string nombre)
        {
            GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(VerticalLayoutGroup));
            obj.transform.SetParent(parent, false);
            EstirarRect(obj.GetComponent<RectTransform>());
            VerticalLayoutGroup vlg = obj.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 8f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return obj;
        }

        private static Transform CrearFilaDosColumnas(Transform parent, string nombre)
        {
            GameObject row = new GameObject(nombre, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(parent, false);
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 12f;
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
            le.preferredHeight = 104f;
            le.minHeight = 104f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 12, 6, 6);
            vlg.spacing = 3f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTit.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            TextMeshProUGUI lblSub = CrearTexto(card.transform, "Subtexto", subtexto, 9.8f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblSub.textWrappingMode = TextWrappingModes.Normal;
            lblSub.overflowMode = TextOverflowModes.Ellipsis;
            lblSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            GameObject selRow = new GameObject("FilaSelector", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            selRow.transform.SetParent(card.transform, false);
            selRow.GetComponent<LayoutElement>().preferredHeight = 26f;
            HorizontalLayoutGroup hlg = selRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;

            CrearBoton(selRow.transform, "BtnPrev", "<", 13f, FontStyles.Bold, out Button bPrev, out Image bgP, out TextMeshProUGUI tP);
            bPrev.gameObject.AddComponent<LayoutElement>().preferredWidth = 34f;
            bPrev.onClick.AddListener(() => onPrev?.Invoke());

            TextMeshProUGUI lblVal = CrearTexto(selRow.transform, "Valor", "", 12f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblVal.enableAutoSizing = true;
            lblVal.fontSizeMin = 9f;
            lblVal.fontSizeMax = 12f;
            lblVal.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            CrearBoton(selRow.transform, "BtnNext", ">", 13f, FontStyles.Bold, out Button bNext, out Image bgN, out TextMeshProUGUI tN);
            bNext.gameObject.AddComponent<LayoutElement>().preferredWidth = 34f;
            bNext.onClick.AddListener(() => onNext?.Invoke());

            Button bUnlock = null;
            Image bgU = null;
            TextMeshProUGUI tU = null;
            if (conBotonDesbloqueo)
            {
                CrearBoton(card.transform, "BtnDesbloquear", "DESBLOQUEAR", 10.5f, FontStyles.Bold, out bUnlock, out bgU, out tU);
                bUnlock.gameObject.AddComponent<LayoutElement>().preferredHeight = 22f;
                bUnlock.gameObject.SetActive(false);
            }

            var ui = new TarjetaSelectorMundoUI
            {
                fondoTarjeta = card.GetComponent<Image>(),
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
            le.preferredHeight = 104f;
            le.minHeight = 104f;

            VerticalLayoutGroup vlg = card.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(14, 12, 6, 6);
            vlg.spacing = 4f;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            TextMeshProUGUI lblTit = CrearTexto(card.transform, "Titulo", titulo, 13f, FontStyles.Bold, TextAlignmentOptions.Left);
            lblTit.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;

            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion", desc, 9.8f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            lblDesc.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

            CrearBoton(card.transform, "BtnSwitch", "DESACTIVADO", 11.5f, FontStyles.Bold, out Button btn, out Image bg, out TextMeshProUGUI txt);
            btn.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;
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
