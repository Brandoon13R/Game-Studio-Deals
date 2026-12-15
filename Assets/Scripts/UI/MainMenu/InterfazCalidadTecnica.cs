using System;
using System.Collections.Generic;
using GameStudioDeals.UI.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.MainMenu
{
    /// <summary>
    /// Diseño e interfaz de la Pestaña 6: Calidad Técnica.
    /// 6 opciones por sub-pestaña en exactamente 3 filas x 2 columnas:
    /// - Sub-pestaña 1: Fila 1 (Nivel QA | Parche Día 1), Fila 2 (Anti-Cheat | Pruebas de Estrés), Fila 3 (DRM | Telemetría)
    /// - Sub-pestaña 2: Fila 1 (Resolución | FPS), Fila 2 (Optimización Hardware | Reescalado DLSS/FSR), Fila 3 (Accesib. Visual/Auditiva | Accesib. Jugabilidad)
    /// </summary>
    public class InterfazCalidadTecnica
    {
        private class TarjetaSelectorTecnicoUI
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

        private class TarjetaSwitchTecnicoUI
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

        private class TarjetaAntiCheatUI
        {
            public Image fondoTarjeta;
            public LayoutElement layoutTarjeta;
            public TextMeshProUGUI titulo;
            public TextMeshProUGUI descripcion;
            public Button btnSwitch;
            public Image bgSwitch;
            public TextMeshProUGUI txtSwitch;
            public GameObject filaSelectorObj;
            public Button btnPrev;
            public Image bgPrev;
            public TextMeshProUGUI txtPrev;
            public TextMeshProUGUI valorNivel;
            public Button btnNext;
            public Image bgNext;
            public TextMeshProUGUI txtNext;
            public bool bloqueadoPorDependencia;
            public bool activo;
            public EstadoDesbloqueoOpcion estadoNivel = EstadoDesbloqueoOpcion.Desbloqueado;
        }

        private GameObject _panelSub1;
        private GameObject _panelSub2;
        private TMP_FontAsset _fuenteUI;

        // Sub-pestaña 1 (3 filas x 2 columnas)
        private TarjetaSelectorTecnicoUI _filaQA;
        private TarjetaSwitchTecnicoUI _swParcheDia1;
        private TarjetaAntiCheatUI _tarjetaAntiCheat;
        private TarjetaSwitchTecnicoUI _swPruebasEstres;
        private TarjetaSelectorTecnicoUI _filaDRM;
        private TarjetaSwitchTecnicoUI _swTelemetria;

        // Sub-pestaña 2 (3 filas x 2 columnas)
        private TarjetaSelectorTecnicoUI _filaResolucion;
        private TarjetaSelectorTecnicoUI _filaFPS;
        private TarjetaSelectorTecnicoUI _filaOptimizacion;
        private TarjetaSwitchTecnicoUI _swReescalado;
        private TarjetaSwitchTecnicoUI _swAccVisual;
        private TarjetaSwitchTecnicoUI _swAccJugabilidad;

        private class CabeceraSeccionQAUI
        {
            public Image fondo;
            public Image franja;
            public TextMeshProUGUI texto;
        }

        private readonly List<TarjetaSelectorTecnicoUI> _todosSelectores = new List<TarjetaSelectorTecnicoUI>();
        private readonly List<TarjetaSwitchTecnicoUI> _todosSwitches = new List<TarjetaSwitchTecnicoUI>();
        private readonly List<CabeceraSeccionQAUI> _cabecerasSeccion = new List<CabeceraSeccionQAUI>();

        public GameObject PanelSub1 => _panelSub1;
        public GameObject PanelSub2 => _panelSub2;

        public void ConstruirSubPaneles(
            Transform parent,
            TMP_FontAsset fuenteUI,
            Action<int> onCambiarQA,
            Action onToggleParcheDia1,
            Action onToggleAntiCheat,
            Action<int> onCambiarNivelAntiCheat,
            Action onTogglePruebasEstres,
            Action<int> onCambiarDRM,
            Action onClickTelemetria,
            Action<int> onCambiarResolucion,
            Action<int> onCambiarFPS,
            Action<int> onCambiarOptimizacion,
            Action onClickReescalado,
            Action onClickAccVisual,
            Action onClickAccJugabilidad)
        {
            _fuenteUI = fuenteUI;
            _todosSelectores.Clear();
            _todosSwitches.Clear();
            _cabecerasSeccion.Clear();

            // VISTA UNIFICADA QA: 2 columnas simétricas (6 izq / 6 der) con 4 secciones etiquetadas
            _panelSub1 = CrearSubPanelConScroll(parent, "Tecnica_Unificado_QA", out Transform qaCont);
            Transform filaCols = CrearFilaDosColumnas(qaCont, "Fila_QA_DosCols");
            Transform colIzq = CrearColumnaVertical(filaCols, "Col_QA_Izq");
            Transform colDer = CrearColumnaVertical(filaCols, "Col_QA_Der");

            // COLUMNA IZQUIERDA: Testing/Estabilidad + Seguridad/Servidores
            CrearEncabezadoSeccion(colIzq, "TESTING QA Y ESTABILIDAD");
            _filaQA = CrearTarjetaSelector(colIzq, "Nivel de Testing QA",
                "Reduce bugs al lanzamiento y mejora la nota de la crítica.",
                () => onCambiarQA?.Invoke(-1), () => onCambiarQA?.Invoke(1), conBotonDesbloqueo: false);
            _swParcheDia1 = CrearTarjetaSwitch(colIzq, "Parche Día 1 (2006)",
                "Elimina un bloque extra de bugs justo al salir (+$120K • +2 sem.).",
                onToggleParcheDia1);
            _swTelemetria = CrearTarjetaSwitch(colIzq, "Telemetría y Reporte de Crashes",
                "Recopila fallos en vivo para parches rápidos (2008 • I+D).",
                onClickTelemetria);

            CrearEncabezadoSeccion(colIzq, "SEGURIDAD Y SERVIDORES");
            _tarjetaAntiCheat = CrearTarjetaAntiCheat(colIzq, onToggleAntiCheat, onCambiarNivelAntiCheat);
            _swPruebasEstres = CrearTarjetaSwitch(colIzq, "Pruebas de Estrés (Servidores)",
                "Evita caídas de servidores el día del estreno (+$160K • +1 sem.).",
                onTogglePruebasEstres);
            _filaDRM = CrearTarjetaSelector(colIzq, "Protección Antipiratería (DRM)",
                "Sin DRM gratis, activación online o nivel Denuvo (2014).",
                () => onCambiarDRM?.Invoke(-1), () => onCambiarDRM?.Invoke(1), conBotonDesbloqueo: false);

            // COLUMNA DERECHA: Rendimiento/Resolución + Accesibilidad
            CrearEncabezadoSeccion(colDer, "RENDIMIENTO, RESOLUCIÓN Y OPTIMIZACIÓN");
            _filaResolucion = CrearTarjetaSelector(colDer, "Resolución Objetivo",
                "De 480p gratis hasta 4K UHD (desbloqueo histórico + I+D).",
                () => onCambiarResolucion?.Invoke(-1), () => onCambiarResolucion?.Invoke(1), conBotonDesbloqueo: true);
            _filaFPS = CrearTarjetaSelector(colDer, "Rendimiento Objetivo (FPS)",
                "De 30 FPS gratis hasta 240 Hz desbloqueados (histórico + I+D).",
                () => onCambiarFPS?.Invoke(-1), () => onCambiarFPS?.Invoke(1), conBotonDesbloqueo: true);
            _filaOptimizacion = CrearTarjetaSelector(colDer, "Optimización de Hardware",
                "Estándar, Gama Media-Baja o Carga SSD Ultra Optimizada (2018).",
                () => onCambiarOptimizacion?.Invoke(-1), () => onCambiarOptimizacion?.Invoke(1), conBotonDesbloqueo: false);
            _swReescalado = CrearTarjetaSwitch(colDer, "Reescalado Inteligente (DLSS / FSR)",
                "Compensa gráficos Ultra y Ray Tracing sin perder FPS (2019 • I+D).",
                onClickReescalado);

            CrearEncabezadoSeccion(colDer, "ACCESIBILIDAD");
            _swAccVisual = CrearTarjetaSwitch(colDer, "Accesibilidad Visual y Auditiva",
                "Daltonismo, alto contraste y subtítulos escalables. Suma reputación y fans (2005 • I+D).",
                onClickAccVisual);
            _swAccJugabilidad = CrearTarjetaSwitch(colDer, "Accesibilidad de Jugabilidad",
                "Remapeo completo, vibración ajustable y modo asistido. Reduce abandono casual (2000 • I+D).",
                onClickAccJugabilidad);

            _panelSub2 = CrearSubPanelVertical(parent, "Tecnica_Sub2_Oculto");
            _panelSub2.SetActive(false);
        }

        public void Refrescar(
            DatosCalidadTecnicaProyecto t,
            DatosMecanicasSistemasProyecto mec,
            DatosJuegoComoServicioProyecto srv,
            int anoActual,
            Func<int, bool> tienePuntos,
            Action<ResolucionObjetivo> onDesbloquearRes,
            Action<RendimientoFPS> onDesbloquearFps)
        {
            if (t == null) return;

            // --- SUB-PESTAÑA 1 ---
            // 1. Nivel de Testing QA
            EstadoDesbloqueoOpcion estQA = CalidadTecnicaJuegos.EvaluarEstadoTestingQA(t.nivelTestingQA, anoActual);
            string txtQA = estQA == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearTestingQA(t.nivelTestingQA)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoTestingQA(t.nivelTestingQA)}"
                : CalidadTecnicaJuegos.FormatearTestingQA(t.nivelTestingQA);
            ActualizarSelector(_filaQA, txtQA, (int)t.nivelTestingQA, 0, 5, estQA, false, "", true, null);

            // 2. Parche Día 1 (2006)
            bool dispParche = CalidadTecnicaJuegos.EstaDisponibleParcheDia1(anoActual);
            _swParcheDia1.bloqueado = !dispParche;
            _swParcheDia1.requiereDesbloqueo = false;
            _swParcheDia1.activo = dispParche && t.activarParcheDia1;
            _swParcheDia1.boton.interactable = dispParche;
            _swParcheDia1.txtBoton.text = !dispParche
                ? $"DISPONIBLE EN {CalidadTecnicaJuegos.AnoParcheDia1}"
                : (_swParcheDia1.activo ? "ACTIVADO (+$120K)" : "DESACTIVADO");

            // 3. Anti-Cheat (requiere PvP / Battle Royale en Pestaña 5)
            bool permiteAC = CalidadTecnicaJuegos.PermiteAntiCheat(mec);
            _tarjetaAntiCheat.bloqueadoPorDependencia = !permiteAC;
            _tarjetaAntiCheat.activo = permiteAC && t.activarAntiCheat;
            _tarjetaAntiCheat.btnSwitch.interactable = permiteAC;
            _tarjetaAntiCheat.txtSwitch.text = !permiteAC
                ? "REQUIERE PVP / BR"
                : (_tarjetaAntiCheat.activo ? "ACTIVADO" : "DESACTIVADO");

            _tarjetaAntiCheat.filaSelectorObj.SetActive(_tarjetaAntiCheat.activo);
            if (_tarjetaAntiCheat.layoutTarjeta != null)
            {
                float altoAC = _tarjetaAntiCheat.activo ? 96f : 72f;
                _tarjetaAntiCheat.layoutTarjeta.minHeight = altoAC;
                _tarjetaAntiCheat.layoutTarjeta.preferredHeight = altoAC;
                _tarjetaAntiCheat.layoutTarjeta.flexibleHeight = 0f;
            }
            EstadoDesbloqueoOpcion estAC = CalidadTecnicaJuegos.EvaluarEstadoAntiCheat(t.nivelAntiCheat, anoActual);
            _tarjetaAntiCheat.estadoNivel = estAC;
            _tarjetaAntiCheat.valorNivel.text = estAC == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearAntiCheat(t.nivelAntiCheat)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoAntiCheat(t.nivelAntiCheat)}"
                : CalidadTecnicaJuegos.FormatearAntiCheat(t.nivelAntiCheat);
            _tarjetaAntiCheat.btnPrev.interactable = (int)t.nivelAntiCheat > 0;
            _tarjetaAntiCheat.btnNext.interactable = (int)t.nivelAntiCheat < 2;

            // 4. Pruebas de Estrés (requiere Co-op, PvP o Live Service en Pestaña 5)
            bool permiteEstres = CalidadTecnicaJuegos.PermitePruebasEstres(mec, srv);
            _swPruebasEstres.bloqueado = !permiteEstres;
            _swPruebasEstres.requiereDesbloqueo = false;
            _swPruebasEstres.activo = permiteEstres && t.activarPruebasEstres;
            _swPruebasEstres.boton.interactable = permiteEstres;
            _swPruebasEstres.txtBoton.text = !permiteEstres
                ? "REQUIERE ONLINE / LIVE SERVICE"
                : (_swPruebasEstres.activo ? "ACTIVADO (+$160K)" : "DESACTIVADO");

            // 5. Protección DRM
            EstadoDesbloqueoOpcion estDRM = CalidadTecnicaJuegos.EvaluarEstadoDRM(t.proteccionDRM, anoActual);
            string txtDRM = estDRM == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearDRM(t.proteccionDRM)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoDRM(t.proteccionDRM)}"
                : CalidadTecnicaJuegos.FormatearDRM(t.proteccionDRM);
            ActualizarSelector(_filaDRM, txtDRM, (int)t.proteccionDRM, 0, 2, estDRM, false, "", true, null);

            // 6. Telemetría (2008 • 5 PTS)
            ActualizarSwitchConDesbloqueo(_swTelemetria, TipoSwitchTecnico.TelemetriaCrashes, t.activarTelemetriaCrashes, anoActual, tienePuntos);

            // --- SUB-PESTAÑA 2 ---
            // 1. Resolución Objetivo (5 niveles, 3 estados)
            EstadoDesbloqueoOpcion estRes = CalidadTecnicaJuegos.EvaluarEstadoResolucion(t.resolucionObjetivo, anoActual);
            string txtRes = estRes == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearResolucion(t.resolucionObjetivo)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoResolucion(t.resolucionObjetivo)}"
                : CalidadTecnicaJuegos.FormatearResolucion(t.resolucionObjetivo);
            int ptsRes = CalidadTecnicaJuegos.ObtenerCostoPTSResolucion(t.resolucionObjetivo);
            ResolucionObjetivo resCap = t.resolucionObjetivo;
            ActualizarSelector(_filaResolucion, txtRes, (int)t.resolucionObjetivo, 0, 4, estRes,
                estRes == EstadoDesbloqueoOpcion.ListoParaInvestigar,
                "INVESTIGAR EN I+D",
                true,
                () => onDesbloquearRes?.Invoke(resCap));

            // 2. Rendimiento Objetivo FPS (4 niveles, 3 estados)
            EstadoDesbloqueoOpcion estFps = CalidadTecnicaJuegos.EvaluarEstadoFPS(t.rendimientoFPS, anoActual);
            string txtFps = estFps == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearFPS(t.rendimientoFPS)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoFPS(t.rendimientoFPS)}"
                : CalidadTecnicaJuegos.FormatearFPS(t.rendimientoFPS);
            RendimientoFPS fpsCap = t.rendimientoFPS;
            ActualizarSelector(_filaFPS, txtFps, (int)t.rendimientoFPS, 0, 3, estFps,
                estFps == EstadoDesbloqueoOpcion.ListoParaInvestigar,
                "INVESTIGAR EN I+D",
                true,
                () => onDesbloquearFps?.Invoke(fpsCap));

            // 3. Optimización de Hardware (3 niveles, SSD en 2018)
            EstadoDesbloqueoOpcion estOpt = CalidadTecnicaJuegos.EvaluarEstadoOptimizacionHardware(t.optimizacionHardware, anoActual);
            string txtOpt = estOpt == EstadoDesbloqueoOpcion.BloqueadoPorAno
                ? $"{CalidadTecnicaJuegos.FormatearOptimizacionHardware(t.optimizacionHardware)} — Disponible en {CalidadTecnicaJuegos.ObtenerAnoOptimizacionHardware(t.optimizacionHardware)}"
                : CalidadTecnicaJuegos.FormatearOptimizacionHardware(t.optimizacionHardware);
            ActualizarSelector(_filaOptimizacion, txtOpt, (int)t.optimizacionHardware, 0, 2, estOpt, false, "", true, null);

            // 4. Reescalado Inteligente DLSS/FSR (2019 • 15 PTS)
            ActualizarSwitchConDesbloqueo(_swReescalado, TipoSwitchTecnico.ReescaladoDLSSFSR, t.activarReescaladoInteligente, anoActual, tienePuntos);

            // 5. Accesibilidad Visual y Auditiva (2005 • 5 PTS)
            ActualizarSwitchConDesbloqueo(_swAccVisual, TipoSwitchTecnico.AccesibilidadVisualAuditiva, t.activarAccesibilidadVisualAuditiva, anoActual, tienePuntos);

            // 6. Accesibilidad de Jugabilidad (2000 • 5 PTS)
            ActualizarSwitchConDesbloqueo(_swAccJugabilidad, TipoSwitchTecnico.AccesibilidadJugabilidad, t.activarAccesibilidadJugabilidad, anoActual, tienePuntos);

            if (_panelSub1 != null && _panelSub1.activeInHierarchy)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelSub1.GetComponent<RectTransform>());
            if (_panelSub2 != null && _panelSub2.activeInHierarchy)
                LayoutRebuilder.ForceRebuildLayoutImmediate(_panelSub2.GetComponent<RectTransform>());
        }

        private static void ActualizarSelector(
            TarjetaSelectorTecnicoUI ui,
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
            TarjetaSwitchTecnicoUI sw,
            TipoSwitchTecnico tipo,
            bool activo,
            int anoActual,
            Func<int, bool> tienePuntos)
        {
            if (sw == null) return;
            EstadoDesbloqueoOpcion estado = CalidadTecnicaJuegos.EvaluarEstadoSwitch(tipo, anoActual);
            if (estado == EstadoDesbloqueoOpcion.BloqueadoPorAno)
            {
                sw.bloqueado = true;
                sw.requiereDesbloqueo = false;
                sw.activo = false;
                sw.boton.interactable = false;
                sw.txtBoton.text = $"DISPONIBLE EN {CalidadTecnicaJuegos.ObtenerAnoSwitch(tipo)}";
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
                TarjetaSelectorTecnicoUI s = _todosSelectores[i];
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
                TarjetaSwitchTecnicoUI sw = _todosSwitches[i];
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

            if (_tarjetaAntiCheat != null)
            {
                var ac = _tarjetaAntiCheat;
                bool dim = ac.bloqueadoPorDependencia;
                ac.fondoTarjeta.color = dim ? p.cardLockedBg : p.cardUnlockedBg;
                ac.titulo.color = dim ? p.cardUnlockedDescText : p.cardUnlockedTitleText;
                ac.descripcion.color = p.cardUnlockedDescText;

                if (dim)
                {
                    EstiloBoton(ac.btnSwitch, ac.bgSwitch, ac.txtSwitch, p.cardLockedBg, p.cardLockedBg, p.cardLockedBg, p.cardUnlockedDescText);
                }
                else
                {
                    EstiloBoton(ac.btnSwitch, ac.bgSwitch, ac.txtSwitch,
                        ac.activo ? p.paginationActiveBg : p.cardLockedBg,
                        ac.activo ? p.paginationActiveHover : p.cardUnlockedHoverBg,
                        p.cardUnlockedPressedBg,
                        ac.activo ? p.paginationActiveText : p.cardUnlockedDescText);
                }

                bool nivelBlq = ac.estadoNivel == EstadoDesbloqueoOpcion.BloqueadoPorAno;
                ac.valorNivel.color = nivelBlq ? p.cardUnlockedDescText : p.topAccentStripColor;
                EstiloBoton(ac.btnPrev, ac.bgPrev, ac.txtPrev, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
                EstiloBoton(ac.btnNext, ac.bgNext, ac.txtNext, p.footerBackBtnBg, p.footerBackBtnHover, p.footerBackBtnPressed, p.footerBackBtnText);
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

            _cabecerasSeccion.Add(new CabeceraSeccionQAUI { fondo = bg, franja = franja, texto = lbl });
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
            row.GetComponent<LayoutElement>().flexibleHeight = 0f;
            HorizontalLayoutGroup hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childAlignment = TextAnchor.UpperCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = false;
            return row.transform;
        }

        private TarjetaSelectorTecnicoUI CrearTarjetaSelector(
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

            var ui = new TarjetaSelectorTecnicoUI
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

        private TarjetaSwitchTecnicoUI CrearTarjetaSwitch(Transform parent, string titulo, string desc, Action onClick)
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

            var sw = new TarjetaSwitchTecnicoUI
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

        private TarjetaAntiCheatUI CrearTarjetaAntiCheat(Transform parent, Action onToggle, Action<int> onCambiarNivel)
        {
            GameObject card = new GameObject("Tarjeta_AntiCheat", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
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

            GameObject topRow = new GameObject("Cabecera", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topRow.transform.SetParent(card.transform, false);
            LayoutElement topLe = topRow.GetComponent<LayoutElement>();
            topLe.minHeight = 22f;
            topLe.preferredHeight = 22f;
            topLe.flexibleHeight = 0f;
            HorizontalLayoutGroup topHlg = topRow.GetComponent<HorizontalLayoutGroup>();
            topHlg.spacing = 8f;
            topHlg.childAlignment = TextAnchor.MiddleLeft;
            topHlg.childControlWidth = true;
            topHlg.childControlHeight = true;
            topHlg.childForceExpandWidth = false;
            topHlg.childForceExpandHeight = true;

            TextMeshProUGUI lblTit = CrearTexto(topRow.transform, "Titulo", "Sistema Anti-Cheat", 12.5f, FontStyles.Bold, TextAlignmentOptions.Left);
            LayoutElement titLe = lblTit.gameObject.AddComponent<LayoutElement>();
            titLe.flexibleWidth = 1f;
            titLe.flexibleHeight = 0f;

            CrearBoton(topRow.transform, "BtnSwitchAC", "DESACTIVADO", 10f, FontStyles.Bold, out Button btnSw, out Image bgSw, out TextMeshProUGUI txtSw);
            LayoutElement swLe = btnSw.gameObject.AddComponent<LayoutElement>();
            swLe.preferredWidth = 138f;
            swLe.minWidth = 128f;
            swLe.flexibleHeight = 0f;
            btnSw.onClick.AddListener(() => onToggle?.Invoke());

            TextMeshProUGUI lblDesc = CrearTexto(card.transform, "Descripcion",
                "Solo disponible con PvP / Battle Royale (Pestaña 5). Básico, Servidor o Kernel (2015).",
                9.5f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            lblDesc.textWrappingMode = TextWrappingModes.Normal;
            lblDesc.overflowMode = TextOverflowModes.Ellipsis;
            LayoutElement descLe = lblDesc.gameObject.AddComponent<LayoutElement>();
            descLe.minHeight = 22f;
            descLe.preferredHeight = 22f;
            descLe.flexibleHeight = 0f;

            GameObject selRow = new GameObject("SelectorNivelAC", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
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
            bPrev.onClick.AddListener(() => onCambiarNivel?.Invoke(-1));

            TextMeshProUGUI lblVal = CrearTexto(selRow.transform, "Valor", "Básico (+$80K)", 11f, FontStyles.Bold, TextAlignmentOptions.Center);
            lblVal.enableAutoSizing = true;
            lblVal.fontSizeMin = 9f;
            lblVal.fontSizeMax = 11f;
            LayoutElement valLe = lblVal.gameObject.AddComponent<LayoutElement>();
            valLe.flexibleWidth = 1f;
            valLe.flexibleHeight = 0f;

            CrearBoton(selRow.transform, "BtnNext", ">", 12.5f, FontStyles.Bold, out Button bNext, out Image bgN, out TextMeshProUGUI tN);
            LayoutElement nextLe = bNext.gameObject.AddComponent<LayoutElement>();
            nextLe.preferredWidth = 32f;
            nextLe.flexibleHeight = 0f;
            bNext.onClick.AddListener(() => onCambiarNivel?.Invoke(1));

            return new TarjetaAntiCheatUI
            {
                fondoTarjeta = card.GetComponent<Image>(),
                layoutTarjeta = le,
                titulo = lblTit,
                descripcion = lblDesc,
                btnSwitch = btnSw,
                bgSwitch = bgSw,
                txtSwitch = txtSw,
                filaSelectorObj = selRow,
                btnPrev = bPrev,
                bgPrev = bgP,
                txtPrev = tP,
                valorNivel = lblVal,
                btnNext = bNext,
                bgNext = bgN,
                txtNext = tN
            };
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
