using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Escucha DesarrolloJuegoManager.OnBurbujaGenerada y proyecta burbujas de progreso
    /// desde el personaje 3D (o empleados en la oficina) hacia el Canvas de UI con
    /// pop de escala (0 -> 1.15 -> 1), flotación ascendente (~1.2s) y desvanecimiento.
    /// </summary>
    public class BurbujasProgresoUI : MonoBehaviour
    {
        private class BurbujaVisual
        {
            public GameObject root;
            public RectTransform rect;
            public CanvasGroup canvasGroup;
            public Image anilloExterior;
            public Image circuloFondo;
            public TextMeshProUGUI textoPrincipal;
            public TextMeshProUGUI textoSubetiqueta;
            public Coroutine corrutinaActiva;
        }

        [Header("Referencias del Sistema")]
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private Canvas canvasDestino;

        [Header("Origen 3D de Personajes")]
        [SerializeField] private Transform origenPersonaje;
        [SerializeField] private List<Transform> origenesEmpleados = new List<Transform>();
        [SerializeField] private Vector3 offsetCabeza = new Vector3(0f, 1.8f, 0f);

        [Header("Animación y Dispersión")]
        [SerializeField] private float variacionHorizontalPx = 25f;
        [SerializeField] private float duracionFlotacion = 1.2f;
        [SerializeField] private float distanciaSubidaPx = 88f;

        private RectTransform _contenedorBurbujas;
        private CanvasGroup _contenedorCanvasGroup;
        private TMP_FontAsset _fuenteUI;
        private readonly Queue<BurbujaVisual> _pool = new Queue<BurbujaVisual>();
        private readonly List<BurbujaVisual> _activas = new List<BurbujaVisual>();

        private static Sprite _spriteCirculoCache;

        // Colores oficiales por tipo de burbuja
        private static readonly Color ColorDiseno = new Color32(0x3B, 0x82, 0xF6, 0xFF);        // #3B82F6 Azul
        private static readonly Color ColorTecnologia = new Color32(0x10, 0xB9, 0x81, 0xFF);    // #10B981 Verde/Cian
        private static readonly Color ColorInvestigacion = new Color32(0xA8, 0x55, 0xF7, 0xFF); // #A855F7 Morado
        private static readonly Color ColorBug = new Color32(0xEF, 0x44, 0x44, 0xFF);           // #EF4444 Rojo
        private static readonly Color ColorBugCorregido = new Color32(0x22, 0xC5, 0x5E, 0xFF);  // #22C55E Verde claro

        public Transform OrigenPersonaje
        {
            get => origenPersonaje;
            set => origenPersonaje = value;
        }

        public List<Transform> OrigenesEmpleados => origenesEmpleados;

        private void Awake()
        {
            ResolverReferencias();
            AsegurarContenedorUI();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            AsegurarContenedorUI();
            if (desarrolloManager != null)
            {
                desarrolloManager.OnBurbujaGenerada -= HandleBurbujaGenerada;
                desarrolloManager.OnBurbujaGenerada += HandleBurbujaGenerada;
                desarrolloManager.OnDesarrolloCancelado -= DetenerYLimpiarBurbujas;
                desarrolloManager.OnDesarrolloCancelado += DetenerYLimpiarBurbujas;
            }
        }

        private void OnDisable()
        {
            if (desarrolloManager != null)
            {
                desarrolloManager.OnBurbujaGenerada -= HandleBurbujaGenerada;
                desarrolloManager.OnDesarrolloCancelado -= DetenerYLimpiarBurbujas;
            }

            DetenerYReciclarTodas();
        }

        private void LateUpdate()
        {
            if (_contenedorCanvasGroup == null) return;
            bool ocultarPorModal = CamaraEstudio3D.HayAlgunModalAbierto();
            float alphaObj = ocultarPorModal ? 0f : 1f;
            if (!Mathf.Approximately(_contenedorCanvasGroup.alpha, alphaObj))
            {
                _contenedorCanvasGroup.alpha = alphaObj;
                _contenedorCanvasGroup.interactable = false;
                _contenedorCanvasGroup.blocksRaycasts = false;
            }
        }

        public void DetenerYLimpiarBurbujas()
        {
            DetenerYReciclarTodas();
        }

        private void ResolverReferencias()
        {
            if (desarrolloManager == null)
            {
                desarrolloManager = GetComponent<DesarrolloJuegoManager>()
                    ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            }

            if (canvasDestino == null)
            {
                Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Include);
                for (int i = 0; i < canvases.Length; i++)
                {
                    if (canvases[i] != null && canvases[i].isRootCanvas && canvases[i].gameObject.activeInHierarchy)
                    {
                        canvasDestino = canvases[i];
                        break;
                    }
                }
                if (canvasDestino == null && canvases.Length > 0)
                {
                    canvasDestino = canvases[0];
                }
            }

            if (origenPersonaje == null)
            {
                origenPersonaje = BuscarPersonajeEnOficinaPrincipal();
            }

            if (_fuenteUI == null)
            {
                TextMeshProUGUI cualquierTmp = FindAnyObjectByType<TextMeshProUGUI>();
                if (cualquierTmp != null) _fuenteUI = cualquierTmp.font;
            }
        }

        private void AsegurarContenedorUI()
        {
            if (_contenedorBurbujas != null) return;
            ResolverReferencias();
            if (canvasDestino == null) return;

            GameObject contObj = new GameObject("BurbujasProgresoLayer", typeof(RectTransform), typeof(CanvasGroup));
            contObj.transform.SetParent(canvasDestino.transform, false);
            _contenedorCanvasGroup = contObj.GetComponent<CanvasGroup>();
            _contenedorCanvasGroup.interactable = false;
            _contenedorCanvasGroup.blocksRaycasts = false;
            _contenedorBurbujas = contObj.GetComponent<RectTransform>();
            _contenedorBurbujas.anchorMin = Vector2.zero;
            _contenedorBurbujas.anchorMax = Vector2.one;
            _contenedorBurbujas.offsetMin = Vector2.zero;
            _contenedorBurbujas.offsetMax = Vector2.zero;
            // Colocar por encima de StudioGameplayHUDPanel (los modales usan SetAsLastSibling al abrirse)
            Transform studioHud = canvasDestino.transform.Find("StudioGameplayHUDPanel");
            if (studioHud != null)
            {
                _contenedorBurbujas.SetSiblingIndex(studioHud.GetSiblingIndex() + 1);
            }
            else
            {
                _contenedorBurbujas.SetAsLastSibling();
            }
        }

        private static Transform BuscarPersonajeEnOficinaPrincipal()
        {
            // 1. Priorizar el personaje dentro de ProgrammerOffice3D (evitar la maqueta del menú principal)
            GameObject oficina = GameObject.Find("ProgrammerOffice3D");
            if (oficina != null)
            {
                Transform exacto = oficina.transform.Find("ProgrammerWorkstation/StaticProgrammerCharacter");
                if (exacto != null) return exacto;

                Transform[] hijos = oficina.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < hijos.Length; i++)
                {
                    if (hijos[i].name == "StaticProgrammerCharacter" || hijos[i].name == "Dev_HeadAndFace")
                    {
                        return hijos[i];
                    }
                }
                return oficina.transform;
            }

            // 2. Respaldo: buscar StaticProgrammerCharacter visible por Camera.main
            Camera cam = Camera.main;
            Transform mejor = null;
            Transform[] todos = FindObjectsByType<Transform>(FindObjectsInactive.Exclude);
            for (int i = 0; i < todos.Length; i++)
            {
                if (todos[i].name != "StaticProgrammerCharacter") continue;
                if (cam != null)
                {
                    Vector3 vp = cam.WorldToViewportPoint(todos[i].position);
                    if (vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f)
                    {
                        return todos[i];
                    }
                }
                if (mejor == null) mejor = todos[i];
            }

            return mejor;
        }

        private void HandleBurbujaGenerada(TipoBurbuja tipo, int cantidad)
        {
            GenerarBurbujaVisual(tipo, cantidad);
        }

        /// <summary>
        /// Proyecta una burbuja desde el personaje (o un empleado al azar) hacia el Canvas y la anima.
        /// </summary>
        public void GenerarBurbujaVisual(TipoBurbuja tipo, int cantidad = 1)
        {
            if (CamaraEstudio3D.HayAlgunModalAbierto()) return;
            ResolverReferencias();
            AsegurarContenedorUI();
            if (_contenedorBurbujas == null || !gameObject.activeInHierarchy) return;

            Vector2 posicionLocal = CalcularPosicionInicialEnCanvas();
            posicionLocal.x += Random.Range(-variacionHorizontalPx, variacionHorizontalPx);

            BurbujaVisual burbuja = ObtenerODePool();
            ConfigurarEstiloBurbuja(burbuja, tipo, cantidad);

            burbuja.rect.anchoredPosition = posicionLocal;
            burbuja.rect.localScale = Vector3.zero;
            burbuja.canvasGroup.alpha = 1f;
            burbuja.root.SetActive(true);
            burbuja.root.transform.SetAsLastSibling();

            _activas.Add(burbuja);
            burbuja.corrutinaActiva = StartCoroutine(AnimarBurbujaCoroutine(burbuja, posicionLocal));
        }

        private Transform SeleccionarTransformOrigen()
        {
            if (origenesEmpleados != null && origenesEmpleados.Count > 0)
            {
                List<Transform> validos = new List<Transform>();
                for (int i = 0; i < origenesEmpleados.Count; i++)
                {
                    if (origenesEmpleados[i] != null && origenesEmpleados[i].gameObject.activeInHierarchy)
                    {
                        validos.Add(origenesEmpleados[i]);
                    }
                }
                if (validos.Count > 0)
                {
                    return validos[Random.Range(0, validos.Count)];
                }
            }

            return origenPersonaje;
        }

        private Vector2 CalcularPosicionInicialEnCanvas()
        {
            Transform origen = SeleccionarTransformOrigen();
            Camera camMundo = Camera.main;
            if (camMundo == null)
            {
                Camera[] cams = FindObjectsByType<Camera>(FindObjectsInactive.Exclude);
                for (int i = 0; i < cams.Length; i++)
                {
                    if (cams[i] != null && cams[i].enabled)
                    {
                        camMundo = cams[i];
                        break;
                    }
                }
            }

            if (origen == null || camMundo == null)
            {
                // Respaldo elegante centrado sobre el área de oficina
                return new Vector2(0f, 40f);
            }

            Vector3 posicionMundo = origen.position + offsetCabeza;
            Vector3 screenPos = camMundo.WorldToScreenPoint(posicionMundo);

            if (screenPos.z < 0f)
            {
                return new Vector2(0f, 40f);
            }

            Camera camUI = (canvasDestino != null && canvasDestino.renderMode != RenderMode.ScreenSpaceOverlay)
                ? canvasDestino.worldCamera
                : null;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _contenedorBurbujas,
                new Vector2(screenPos.x, screenPos.y),
                camUI,
                out Vector2 localPoint))
            {
                return localPoint;
            }

            return new Vector2(0f, 40f);
        }

        private void ConfigurarEstiloBurbuja(BurbujaVisual b, TipoBurbuja tipo, int cantidad)
        {
            int cant = Mathf.Max(1, cantidad);
            Color colorBase;
            string principal;
            string sub;

            switch (tipo)
            {
                case TipoBurbuja.Diseno:
                    colorBase = ColorDiseno;
                    principal = $"+{cant}";
                    sub = "DIS";
                    break;

                case TipoBurbuja.Tecnologia:
                    colorBase = ColorTecnologia;
                    principal = $"+{cant}";
                    sub = "TEC";
                    break;

                case TipoBurbuja.Investigacion:
                    colorBase = ColorInvestigacion;
                    principal = $"+{cant}";
                    sub = "PTS";
                    break;

                case TipoBurbuja.Bug:
                    colorBase = ColorBug;
                    principal = $"+{cant}";
                    sub = "BUG";
                    break;

                case TipoBurbuja.BugCorregido:
                    colorBase = ColorBugCorregido;
                    principal = $"-{cant}";
                    sub = "FIX";
                    break;

                default:
                    colorBase = ColorDiseno;
                    principal = $"+{cant}";
                    sub = "DIS";
                    break;
            }

            b.circuloFondo.color = colorBase;
            b.anilloExterior.color = new Color(1f, 1f, 1f, 0.88f);
            b.textoPrincipal.text = principal;
            b.textoSubetiqueta.text = sub;
        }

        private IEnumerator AnimarBurbujaCoroutine(BurbujaVisual burbuja, Vector2 posInicial)
        {
            float duracion = Mathf.Max(0.4f, duracionFlotacion);
            float tPopUp = 0.15f;
            float tPopSettle = 0.10f;
            float t = 0f;

            while (t < duracion)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / duracion);

                // Pop de escala: 0 -> 1.15 -> 1.0
                float escala;
                if (t < tPopUp)
                {
                    float p = t / tPopUp;
                    escala = Mathf.Lerp(0f, 1.15f, 1f - Mathf.Pow(1f - p, 2f));
                }
                else if (t < tPopUp + tPopSettle)
                {
                    float p = (t - tPopUp) / tPopSettle;
                    escala = Mathf.Lerp(1.15f, 1.0f, p);
                }
                else
                {
                    escala = 1.0f;
                }

                burbuja.rect.localScale = new Vector3(escala, escala, 1f);

                // Flotación suave hacia arriba (ease-out)
                float easeY = 1f - Mathf.Pow(1f - u, 2f);
                burbuja.rect.anchoredPosition = posInicial + new Vector2(0f, easeY * distanciaSubidaPx);

                // Desvanecimiento suave en el último 35%
                float alpha = u < 0.65f ? 1f : Mathf.Lerp(1f, 0f, (u - 0.65f) / 0.35f);
                burbuja.canvasGroup.alpha = alpha;

                yield return null;
            }

            burbuja.corrutinaActiva = null;
            ReciclarBurbuja(burbuja);
        }

        private BurbujaVisual ObtenerODePool()
        {
            if (_pool.Count > 0)
            {
                return _pool.Dequeue();
            }

            Sprite circulo = ObtenerOCrearSpriteCirculo();

            GameObject root = new GameObject("BurbujaProgreso", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(_contenedorBurbujas, false);
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(54f, 54f);

            CanvasGroup cg = root.GetComponent<CanvasGroup>();
            cg.interactable = false;
            cg.blocksRaycasts = false;

            // Anillo exterior sutil
            GameObject ringObj = new GameObject("Anillo", typeof(RectTransform), typeof(Image));
            ringObj.transform.SetParent(root.transform, false);
            RectTransform ringRt = ringObj.GetComponent<RectTransform>();
            ringRt.anchorMin = Vector2.zero;
            ringRt.anchorMax = Vector2.one;
            ringRt.offsetMin = Vector2.zero;
            ringRt.offsetMax = Vector2.zero;
            Image ringImg = ringObj.GetComponent<Image>();
            ringImg.sprite = circulo;
            ringImg.raycastTarget = false;

            // Círculo interior de color
            GameObject fillObj = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
            fillObj.transform.SetParent(root.transform, false);
            RectTransform fillRt = fillObj.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(2.5f, 2.5f);
            fillRt.offsetMax = new Vector2(-2.5f, -2.5f);
            Image fillImg = fillObj.GetComponent<Image>();
            fillImg.sprite = circulo;
            fillImg.raycastTarget = false;

            // Número principal (+1 / -1)
            GameObject txtObj = new GameObject("Cantidad", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtObj.transform.SetParent(root.transform, false);
            RectTransform txtRt = txtObj.GetComponent<RectTransform>();
            txtRt.anchorMin = new Vector2(0f, 0.34f);
            txtRt.anchorMax = new Vector2(1f, 0.96f);
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            TextMeshProUGUI txtMain = txtObj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) txtMain.font = _fuenteUI;
            txtMain.fontSize = 18f;
            txtMain.fontStyle = FontStyles.Bold;
            txtMain.alignment = TextAlignmentOptions.Center;
            txtMain.color = Color.white;
            txtMain.raycastTarget = false;

            // Subetiqueta (DIS / TEC / PTS / BUG / FIX)
            GameObject subObj = new GameObject("Tipo", typeof(RectTransform), typeof(TextMeshProUGUI));
            subObj.transform.SetParent(root.transform, false);
            RectTransform subRt = subObj.GetComponent<RectTransform>();
            subRt.anchorMin = new Vector2(0f, 0.08f);
            subRt.anchorMax = new Vector2(1f, 0.44f);
            subRt.offsetMin = Vector2.zero;
            subRt.offsetMax = Vector2.zero;
            TextMeshProUGUI txtSub = subObj.GetComponent<TextMeshProUGUI>();
            if (_fuenteUI != null) txtSub.font = _fuenteUI;
            txtSub.fontSize = 9.5f;
            txtSub.fontStyle = FontStyles.Bold;
            txtSub.alignment = TextAlignmentOptions.Center;
            txtSub.color = new Color(1f, 1f, 1f, 0.92f);
            txtSub.raycastTarget = false;

            return new BurbujaVisual
            {
                root = root,
                rect = rt,
                canvasGroup = cg,
                anilloExterior = ringImg,
                circuloFondo = fillImg,
                textoPrincipal = txtMain,
                textoSubetiqueta = txtSub
            };
        }

        private void ReciclarBurbuja(BurbujaVisual b)
        {
            if (b == null) return;
            _activas.Remove(b);
            if (b.root != null)
            {
                b.root.SetActive(false);
                _pool.Enqueue(b);
            }
        }

        private void DetenerYReciclarTodas()
        {
            for (int i = _activas.Count - 1; i >= 0; i--)
            {
                BurbujaVisual b = _activas[i];
                if (b != null)
                {
                    if (b.corrutinaActiva != null) StopCoroutine(b.corrutinaActiva);
                    b.corrutinaActiva = null;
                    if (b.root != null)
                    {
                        b.root.SetActive(false);
                        _pool.Enqueue(b);
                    }
                }
            }
            _activas.Clear();
        }

        private static Sprite ObtenerOCrearSpriteCirculo()
        {
            if (_spriteCirculoCache != null) return _spriteCirculoCache;

            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            float half = (size - 1) * 0.5f;
            float radius = half - 1.5f;
            Color32[] pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((radius - dist) * 1.25f + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            _spriteCirculoCache = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return _spriteCirculoCache;
        }
    }
}
