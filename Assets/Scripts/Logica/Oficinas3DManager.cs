using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameStudioDeals.UI.Gameplay
{
    /// <summary>
    /// Construye y actualiza en tiempo real los 4 cuartos 3D del estudio alrededor de ProgrammerOffice3D:
    /// - Desarrollo (Oeste -X): azul cian, racks de código, pizarra y 3/6/9 escritorios doble monitor.
    /// - Diseño (Norte +Z): dorado/ámbar, tableros creativos, lámpara cálida y 3/6/9 estaciones.
    /// - Tester / QA (Este +X): verde esmeralda, TV de pruebas, devkits y 3/6/9 puestos.
    /// - Ciberseguridad (Sur -Z): rojo/violeta, muros de servidores con LEDs, pantalla firewall y 3/6/9 consolas.
    /// Cada empleado contratado aparece como personaje voxel sentado en su escritorio con animación de tecleo.
    /// </summary>
    public class Oficinas3DManager : MonoBehaviour
    {
        private class EmpleadoAnimado3D
        {
            public Transform torso;
            public Transform brazoIzq;
            public Transform brazoDer;
            public float fase;
            public Vector3 posBaseTorso;
        }

        private class LedParpadeante3D
        {
            public Renderer renderer;
            public Material matOn;
            public Material matOff;
            public float fase;
            public float velocidad;
        }

        private class SalaAnimPop3D
        {
            public Transform root;
            public float progreso = 1f;
        }

        public const float TamanoOficinaCentral = 5.24f;
        public const float AnchoPuenteConector = 2.40f;
        public const float AlturaParedTrasera = 1.60f;
        public const float AlturaParedBaja = 0.28f;

        [Header("Referencias del Sistema")]
        [SerializeField] private PlantasOficinas plantasManager;
        [SerializeField] private Empleados empleadosManager;
        [SerializeField] private DesarrolloJuegoManager desarrolloManager;
        [SerializeField] private SistemaInvestigacion sistemaInvestigacion;

        private Transform _raizCampus3D;
        private Vector3 _origenOficinaCentral = new Vector3(0f, -0.25f, 0f);

        private readonly Dictionary<TipoOficinaPlanta, GameObject> _salasConstruidas = new Dictionary<TipoOficinaPlanta, GameObject>();
        private readonly Dictionary<TipoOficinaPlanta, Vector3> _centrosSalas = new Dictionary<TipoOficinaPlanta, Vector3>();
        private readonly Dictionary<TipoOficinaPlanta, SalaAnimPop3D> _animsPop = new Dictionary<TipoOficinaPlanta, SalaAnimPop3D>();
        private readonly List<EmpleadoAnimado3D> _empleadosAnimados = new List<EmpleadoAnimado3D>();
        private readonly List<LedParpadeante3D> _ledsParpadeantes = new List<LedParpadeante3D>();
        private readonly Dictionary<string, Material> _cacheMateriales = new Dictionary<string, Material>();

        private readonly int[] _nivelesPrevios = { -1, -1, -1, -1, -1 };
        private int _conteoEmpleadosPrevio = -1;
        private float _timerLed;

        public Vector3 CentroOficinaCEO => _origenOficinaCentral + new Vector3(0f, 0.7f, 0f);

        public event Action OnCampus3DActualizado;

        private void Awake()
        {
            ResolverReferencias();
            LocalizarOrigenOficinaCentral();
        }

        private void OnEnable()
        {
            ResolverReferencias();
            SuscribirEventos();
        }

        private void Start()
        {
            ResolverReferencias();
            LocalizarOrigenOficinaCentral();
            SuscribirEventos();
            ReconstruirCampusCompleto(animarCambios: false);
        }

        private void OnDisable()
        {
            if (plantasManager != null) plantasManager.OnPlantasActualizadas -= HandleEstadoActualizado;
            if (empleadosManager != null) empleadosManager.OnPersonalActualizado -= HandleEstadoActualizado;
        }

        private void ResolverReferencias()
        {
            if (plantasManager == null) plantasManager = GetComponent<PlantasOficinas>() ?? FindAnyObjectByType<PlantasOficinas>(FindObjectsInactive.Include);
            if (empleadosManager == null) empleadosManager = GetComponent<Empleados>() ?? FindAnyObjectByType<Empleados>(FindObjectsInactive.Include);
            if (desarrolloManager == null) desarrolloManager = GetComponent<DesarrolloJuegoManager>() ?? FindAnyObjectByType<DesarrolloJuegoManager>(FindObjectsInactive.Include);
            if (sistemaInvestigacion == null) sistemaInvestigacion = GetComponent<SistemaInvestigacion>() ?? FindAnyObjectByType<SistemaInvestigacion>(FindObjectsInactive.Include);
        }

        private void SuscribirEventos()
        {
            if (plantasManager != null)
            {
                plantasManager.OnPlantasActualizadas -= HandleEstadoActualizado;
                plantasManager.OnPlantasActualizadas += HandleEstadoActualizado;
            }
            if (empleadosManager != null)
            {
                empleadosManager.OnPersonalActualizado -= HandleEstadoActualizado;
                empleadosManager.OnPersonalActualizado += HandleEstadoActualizado;
            }
        }

        private void LocalizarOrigenOficinaCentral()
        {
            GameObject ceoObj = GameObject.Find("ProgrammerOffice3D");
            if (ceoObj != null)
            {
                _origenOficinaCentral = ceoObj.transform.position;
            }

            if (_raizCampus3D == null)
            {
                GameObject existente = GameObject.Find("CampusOficinas3D_Dinamico");
                if (existente != null)
                {
                    _raizCampus3D = existente.transform;
                }
                else
                {
                    GameObject root = new GameObject("CampusOficinas3D_Dinamico");
                    root.transform.position = _origenOficinaCentral;
                    _raizCampus3D = root.transform;
                }
            }
        }

        private void HandleEstadoActualizado()
        {
            ReconstruirCampusCompleto(animarCambios: true);
        }

        private void Update()
        {
            // 1. Animación suave de aparición (Pop-In) al desbloquear o mejorar una sala
            foreach (var kv in _animsPop)
            {
                SalaAnimPop3D anim = kv.Value;
                if (anim == null || anim.root == null || anim.progreso >= 1f) continue;
                anim.progreso = Mathf.Min(1f, anim.progreso + Time.unscaledDeltaTime * 3.2f);
                float ease = 1f - Mathf.Pow(1f - anim.progreso, 3f);
                float s = Mathf.Lerp(0.84f, 1f, ease);
                anim.root.localScale = new Vector3(s, s, s);
            }

            // 2. Animación sutil de los empleados voxel sentados trabajando (desarrollo de juego o I+D)
            bool trabajando = (desarrolloManager != null && desarrolloManager.EnDesarrollo) ||
                              (sistemaInvestigacion != null && sistemaInvestigacion.HayInvestigacionActiva);
            float t = Time.time;
            for (int i = 0; i < _empleadosAnimados.Count; i++)
            {
                EmpleadoAnimado3D e = _empleadosAnimados[i];
                if (e.torso == null) continue;

                if (trabajando)
                {
                    float tecleo = Mathf.Sin((t * 11f) + e.fase);
                    float bob = Mathf.Sin((t * 3.2f) + e.fase) * 0.015f;
                    e.torso.localPosition = e.posBaseTorso + new Vector3(0f, bob, 0f);
                    if (e.brazoIzq != null) e.brazoIzq.localRotation = Quaternion.Euler(-48f + tecleo * 9f, 0f, 0f);
                    if (e.brazoDer != null) e.brazoDer.localRotation = Quaternion.Euler(-48f - tecleo * 9f, 0f, 0f);
                }
                else
                {
                    float resp = Mathf.Sin((t * 1.8f) + e.fase) * 0.008f;
                    e.torso.localPosition = e.posBaseTorso + new Vector3(0f, resp, 0f);
                    if (e.brazoIzq != null) e.brazoIzq.localRotation = Quaternion.Euler(-38f, 0f, 0f);
                    if (e.brazoDer != null) e.brazoDer.localRotation = Quaternion.Euler(-38f, 0f, 0f);
                }
            }

            // 3. Parpadeo ligero de LEDs en racks de servidores (Desarrollo y Ciberseguridad)
            _timerLed += Time.deltaTime;
            if (_timerLed >= 0.25f)
            {
                _timerLed = 0f;
                for (int i = 0; i < _ledsParpadeantes.Count; i++)
                {
                    LedParpadeante3D led = _ledsParpadeantes[i];
                    if (led.renderer == null) continue;
                    bool on = Mathf.Sin((t * led.velocidad) + led.fase) > -0.15f;
                    led.renderer.sharedMaterial = on ? led.matOn : led.matOff;
                }
            }
        }

        // =====================================================================
        // CONSULTAS PARA LA CÁMARA ISOMÉTRICA (CENTROS Y LÍMITES DEL CAMPUS)
        // =====================================================================

        public bool TryObtenerCentroSala(TipoOficinaPlanta tipo, out Vector3 centroMundo)
        {
            if (_centrosSalas.TryGetValue(tipo, out Vector3 local))
            {
                centroMundo = _origenOficinaCentral + local + new Vector3(0f, 0.7f, 0f);
                return true;
            }
            centroMundo = CentroOficinaCEO;
            return false;
        }

        public Bounds ObtenerLimitesCampusMundo()
        {
            Bounds b = new Bounds(CentroOficinaCEO, new Vector3(TamanoOficinaCentral, 2.5f, TamanoOficinaCentral));
            foreach (var kv in _centrosSalas)
            {
                Vector3 posMundo = _origenOficinaCentral + kv.Value;
                b.Encapsulate(posMundo + new Vector3(3.6f, 2f, 3.6f));
                b.Encapsulate(posMundo - new Vector3(3.6f, 0f, 3.6f));
            }
            return b;
        }

        // =====================================================================
        // CONSTRUCCIÓN Y ACTUALIZACIÓN DEL CAMPUS 3D
        // =====================================================================

        public void ReconstruirCampusCompleto(bool animarCambios)
        {
            ResolverReferencias();
            LocalizarOrigenOficinaCentral();
            if (plantasManager == null || _raizCampus3D == null) return;

            // Verificar si realmente hubo cambios para evitar reconstrucciones innecesarias
            bool cambioAlgo = false;
            int totalEmp = empleadosManager != null ? empleadosManager.TotalContratados : 0;
            if (totalEmp != _conteoEmpleadosPrevio) cambioAlgo = true;

            for (int i = 0; i < 5; i++)
            {
                int nv = plantasManager.ObtenerNivelOficina((TipoOficinaPlanta)i);
                if (nv != _nivelesPrevios[i]) cambioAlgo = true;
            }

            if (!cambioAlgo && _salasConstruidas.Count > 0) return;

            _empleadosAnimados.Clear();
            _ledsParpadeantes.Clear();
            _centrosSalas.Clear();

            for (int i = 0; i < 5; i++)
            {
                TipoOficinaPlanta tipo = (TipoOficinaPlanta)i;
                int nv = plantasManager.ObtenerNivelOficina(tipo);
                bool subioNivel = animarCambios && _nivelesPrevios[i] >= 0 && nv > _nivelesPrevios[i];
                _nivelesPrevios[i] = nv;

                if (_salasConstruidas.TryGetValue(tipo, out GameObject vieja) && vieja != null)
                {
                    Destroy(vieja);
                }
                _salasConstruidas.Remove(tipo);
                _animsPop.Remove(tipo);

                if (nv <= 0) continue;

                GameObject nuevaSala = ConstruirSalaOficina3D(tipo, nv, out Vector3 centroLocal);
                _salasConstruidas[tipo] = nuevaSala;
                _centrosSalas[tipo] = centroLocal;

                if (subioNivel)
                {
                    nuevaSala.transform.localScale = new Vector3(0.84f, 0.84f, 0.84f);
                    _animsPop[tipo] = new SalaAnimPop3D { root = nuevaSala.transform, progreso = 0f };
                }
            }

            _conteoEmpleadosPrevio = totalEmp;
            OnCampus3DActualizado?.Invoke();
        }

        private GameObject ConstruirSalaOficina3D(TipoOficinaPlanta tipo, int nivel, out Vector3 centroLocal)
        {
            // Dimensiones generosas y bien separadas para que las paredes nunca tapen salas vecinas ni escritorios:
            // Nivel 1: 3 escritorios (1 fila de 3) -> 5.0u x 6.2u
            // Nivel 2: 6 escritorios (2 filas de 3) -> 6.8u x 6.2u
            // Nivel 3: 9 escritorios (3 filas de 3) -> 8.6u x 6.2u
            float anchoFijo = 6.2f;
            float largoExpansion = nivel switch
            {
                1 => 5.0f,
                2 => 6.8f,
                _ => 8.6f
            };

            float anchoX;
            float largoZ;
            float halfCentral = TamanoOficinaCentral * 0.5f;
            Vector3 posPuente;
            Vector3 escalaPuente;

            switch (tipo)
            {
                case TipoOficinaPlanta.Desarrollo: // Ala Oeste (-X)
                    anchoX = largoExpansion;
                    largoZ = anchoFijo;
                    centroLocal = new Vector3(-(halfCentral + AnchoPuenteConector + anchoX * 0.5f), 0f, 0f);
                    posPuente = new Vector3(-(halfCentral + AnchoPuenteConector * 0.5f), 0f, 0f);
                    escalaPuente = new Vector3(AnchoPuenteConector + 0.14f, 0.18f, 1.55f);
                    break;

                case TipoOficinaPlanta.Diseno: // Ala Norte (+Z)
                    anchoX = anchoFijo;
                    largoZ = largoExpansion;
                    centroLocal = new Vector3(0f, 0f, halfCentral + AnchoPuenteConector + largoZ * 0.5f);
                    posPuente = new Vector3(0f, 0f, halfCentral + AnchoPuenteConector * 0.5f);
                    escalaPuente = new Vector3(1.55f, 0.18f, AnchoPuenteConector + 0.14f);
                    break;

                case TipoOficinaPlanta.Tester: // Ala Este (+X)
                    anchoX = largoExpansion;
                    largoZ = anchoFijo;
                    centroLocal = new Vector3(halfCentral + AnchoPuenteConector + anchoX * 0.5f, 0f, 0f);
                    posPuente = new Vector3(halfCentral + AnchoPuenteConector * 0.5f, 0f, 0f);
                    escalaPuente = new Vector3(AnchoPuenteConector + 0.14f, 0.18f, 1.55f);
                    break;

                case TipoOficinaPlanta.Ciberseguridad: // Ala Sur (-Z)
                    anchoX = anchoFijo;
                    largoZ = largoExpansion;
                    centroLocal = new Vector3(0f, 0f, -(halfCentral + AnchoPuenteConector + largoZ * 0.5f));
                    posPuente = new Vector3(0f, 0f, -(halfCentral + AnchoPuenteConector * 0.5f));
                    escalaPuente = new Vector3(1.55f, 0.18f, AnchoPuenteConector + 0.14f);
                    break;

                default: // Investigación I+D: Cuadrante Noroeste (-X, +Z), ampliamente separado de DEV y CEO
                    anchoX = largoExpansion;
                    largoZ = anchoFijo;
                    centroLocal = new Vector3(-(halfCentral + AnchoPuenteConector + anchoX * 0.5f), 0f, halfCentral + AnchoPuenteConector + largoZ * 0.5f);
                    posPuente = new Vector3(-(halfCentral + AnchoPuenteConector * 0.5f), 0f, halfCentral + AnchoPuenteConector + 1.45f);
                    escalaPuente = new Vector3(AnchoPuenteConector + 0.14f, 0.18f, 1.55f);
                    break;
            }

            Color colorAcento = ObtenerColorDepartamento(tipo);
            Color colorAlfombra = ObtenerColorAlfombraDepartamento(tipo);

            GameObject salaRoot = new GameObject($"Sala3D_{tipo}_Nv{nivel}");
            salaRoot.transform.SetParent(_raizCampus3D, false);
            salaRoot.transform.localPosition = centroLocal;

            // 1. Pasillo / Puente conector iluminado hacia la Oficina del CEO
            GameObject puente = CrearCaja(salaRoot.transform, "PuenteConector",
                posPuente - centroLocal + new Vector3(0f, -0.02f, 0f),
                escalaPuente,
                ObtenerMaterial("piso_puente", new Color(0.11f, 0.15f, 0.22f), 0.25f));
            CrearCaja(puente.transform, "TiraLuzPuente", new Vector3(0f, 0.55f, 0f), new Vector3(0.92f, 0.12f, 0.14f),
                ObtenerMaterialEmisivo($"luz_{tipo}", colorAcento, 1.1f));

            // 2. Base y Piso del Cuarto + Alfombra con borde temático
            Material matBase = ObtenerMaterial("base_oscura", new Color(0.08f, 0.11f, 0.17f), 0.15f);
            Material matPiso = ObtenerMaterial("piso_estudio", new Color(0.14f, 0.19f, 0.27f), 0.2f);
            Material matAlfombra = ObtenerMaterial($"alfombra_{tipo}", colorAlfombra, 0.05f);
            Material matAcento = ObtenerMaterial($"acento_{tipo}", colorAcento, 0.35f);
            Material matPared = ObtenerMaterial("pared_estudio", new Color(0.86f, 0.89f, 0.93f), 0.08f);
            Material matZocalo = ObtenerMaterial("zocalo_oscuro", new Color(0.10f, 0.14f, 0.20f), 0.2f);
            Material matVentana = ObtenerMaterialEmisivo("ventana_azul", new Color(0.38f, 0.78f, 0.98f), 0.45f);

            CrearCaja(salaRoot.transform, "LosaBase", new Vector3(0f, -0.14f, 0f), new Vector3(anchoX + 0.28f, 0.22f, largoZ + 0.28f), matBase);
            CrearCaja(salaRoot.transform, "PisoPrincipal", new Vector3(0f, -0.01f, 0f), new Vector3(anchoX, 0.08f, largoZ), matPiso);
            CrearCaja(salaRoot.transform, "AlfombraBorde", new Vector3(0f, 0.035f, 0f), new Vector3(anchoX - 0.72f, 0.02f, largoZ - 0.72f), matAcento);
            CrearCaja(salaRoot.transform, "AlfombraCentro", new Vector3(0f, 0.042f, 0f), new Vector3(anchoX - 0.88f, 0.02f, largoZ - 0.88f), matAlfombra);

            // 3. Paredes: Traseras altas (+Z Norte y +X Este) y Frontales bajas (-Z Sur y -X Oeste)
            // para conservar visibilidad isométrica perfecta (misma convención que ProgrammerOffice3D)
            float hw = anchoX * 0.5f;
            float hl = largoZ * 0.5f;

            // Pared Norte (+Z, alta)
            CrearCaja(salaRoot.transform, "ParedNorte", new Vector3(0f, AlturaParedTrasera * 0.5f, hl + 0.08f), new Vector3(anchoX + 0.18f, AlturaParedTrasera, 0.18f), matPared);
            CrearCaja(salaRoot.transform, "CapNorte", new Vector3(0f, AlturaParedTrasera + 0.04f, hl + 0.08f), new Vector3(anchoX + 0.26f, 0.08f, 0.24f), matZocalo);
            CrearCaja(salaRoot.transform, "ZocaloNorte", new Vector3(0f, 0.12f, hl - 0.02f), new Vector3(anchoX, 0.16f, 0.04f), matZocalo);
            CrearCaja(salaRoot.transform, "FranjaLuzNorte", new Vector3(0f, AlturaParedTrasera - 0.20f, hl - 0.02f), new Vector3(anchoX - 0.35f, 0.07f, 0.04f),
                ObtenerMaterialEmisivo($"franja_{tipo}", colorAcento, 0.9f));

            // Pared Este (+X, alta)
            CrearCaja(salaRoot.transform, "ParedEste", new Vector3(hw + 0.08f, AlturaParedTrasera * 0.5f, 0f), new Vector3(0.18f, AlturaParedTrasera, largoZ + 0.18f), matPared);
            CrearCaja(salaRoot.transform, "CapEste", new Vector3(hw + 0.08f, AlturaParedTrasera + 0.04f, 0f), new Vector3(0.24f, 0.08f, largoZ + 0.26f), matZocalo);
            CrearCaja(salaRoot.transform, "ZocaloEste", new Vector3(hw - 0.02f, 0.12f, 0f), new Vector3(0.04f, 0.16f, largoZ), matZocalo);

            // Ventanas panorámicas luminosas en Nivel 2 y Nivel 3 (ajustadas a AlturaParedTrasera = 1.60f)
            if (nivel >= 2)
            {
                int numVentanas = nivel == 3 ? 3 : 2;
                float span = anchoX - 1.6f;
                for (int v = 0; v < numVentanas; v++)
                {
                    float vx = numVentanas == 1 ? 0f : Mathf.Lerp(-span * 0.42f, span * 0.42f, v / (float)(numVentanas - 1));
                    CrearCaja(salaRoot.transform, $"MarcoVentana_{v}", new Vector3(vx, 0.96f, hl - 0.01f), new Vector3(1.12f, 0.62f, 0.07f), matZocalo);
                    CrearCaja(salaRoot.transform, $"CristalVentana_{v}", new Vector3(vx, 0.96f, hl - 0.03f), new Vector3(0.98f, 0.48f, 0.05f), matVentana);
                }
            }

            // Pared Sur (-Z, baja frontal)
            CrearCaja(salaRoot.transform, "ParedBajaSur", new Vector3(0f, AlturaParedBaja * 0.5f, -(hl + 0.06f)), new Vector3(anchoX + 0.22f, AlturaParedBaja, 0.14f), matZocalo);
            // Pared Oeste (-X, baja frontal)
            CrearCaja(salaRoot.transform, "ParedBajaOeste", new Vector3(-(hw + 0.06f), AlturaParedBaja * 0.5f, 0f), new Vector3(0.14f, AlturaParedBaja, largoZ + 0.22f), matZocalo);

            // 4. Mobiliario característico del departamento
            ConstruirMobiliarioTematicoDepartamento(salaRoot.transform, tipo, nivel, anchoX, largoZ, colorAcento);

            // 5. Anclajes vacíos preparados para el futuro Sistema de Decoración (Fase 2)
            CrearAnclajeDecoracion(salaRoot.transform, "AnclajeDecoracion_EsquinaNE", new Vector3(hw - 0.55f, 0.05f, hl - 0.55f));
            CrearAnclajeDecoracion(salaRoot.transform, "AnclajeDecoracion_EsquinaNO", new Vector3(-hw + 0.55f, 0.05f, hl - 0.55f));
            CrearAnclajeDecoracion(salaRoot.transform, "AnclajeDecoracion_ParedNorte", new Vector3(0f, 1.35f, hl - 0.08f));

            // 6. Escritorios (3 en Nv.1, 6 en Nv.2, 9 en Nv.3) + Empleados Voxel Contratados
            RolEmpleado rolDept = PlantasOficinas.ObtenerRolPorOficina(tipo);
            List<Trabajadores> empleadosDept = empleadosManager != null
                ? empleadosManager.ObtenerEmpleadosPorRol(rolDept)
                : new List<Trabajadores>();

            int filas = nivel; // 1 fila (3), 2 filas (6), 3 filas (9)
            int cols = 3;
            bool orientarPorX = (tipo == TipoOficinaPlanta.Desarrollo || tipo == TipoOficinaPlanta.Tester || tipo == TipoOficinaPlanta.Investigacion);
            int indicePuesto = 0;

            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // 3 escritorios bien espaciados dentro del ancho 6.2u (-1.55, 0, +1.55) y desplazados ligeramente
                    // hacia el frente abierto (-0.28u) para que los 3 sean 100% visibles sin chocar con paredes ni racks
                    float uCol = (c - 1) * 1.55f;
                    float uFila = filas == 1 ? -0.28f : Mathf.Lerp(-((filas - 1) * 0.92f) - 0.20f, (filas - 1) * 0.92f - 0.20f, f / (float)(filas - 1));

                    Vector3 posEscritorio = orientarPorX
                        ? new Vector3(uFila, 0.05f, uCol)
                        : new Vector3(uCol, 0.05f, uFila);

                    float rotY = orientarPorX
                        ? (tipo == TipoOficinaPlanta.Tester ? 90f : -90f)
                        : (tipo == TipoOficinaPlanta.Diseno ? 0f : 180f);

                    Trabajadores ocupante = indicePuesto < empleadosDept.Count ? empleadosDept[indicePuesto] : null;
                    ConstruirEstacionTrabajoYEmpleado(salaRoot.transform, indicePuesto, posEscritorio, rotY, tipo, colorAcento, ocupante);
                    indicePuesto++;
                }
            }

            return salaRoot;
        }

        private void ConstruirEstacionTrabajoYEmpleado(
            Transform parent, int idx, Vector3 posLocal, float rotY,
            TipoOficinaPlanta tipo, Color colorDept, Trabajadores empleado)
        {
            GameObject est = new GameObject($"Estacion_{idx + 1}");
            est.transform.SetParent(parent, false);
            est.transform.localPosition = posLocal;
            est.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);

            Material matMadera = ObtenerMaterial("madera_escritorio", new Color(0.76f, 0.50f, 0.24f), 0.18f);
            Material matMetal = ObtenerMaterial("metal_oscuro", new Color(0.14f, 0.17f, 0.22f), 0.45f);
            Material matSilla = ObtenerMaterial($"silla_{tipo}", Color.Lerp(new Color(0.18f, 0.22f, 0.28f), colorDept, 0.45f), 0.25f);
            Material matPantalla = empleado != null
                ? ObtenerMaterialEmisivo($"pantalla_on_{tipo}", Color.Lerp(colorDept, Color.white, 0.25f), 0.75f)
                : ObtenerMaterialEmisivo($"pantalla_idle_{tipo}", Color.Lerp(new Color(0.14f, 0.19f, 0.26f), colorDept, 0.22f), 0.25f);

            // Escritorio voxel (tablero + patas)
            CrearCaja(est.transform, "Tablero", new Vector3(0f, 0.56f, 0.15f), new Vector3(1.06f, 0.06f, 0.56f), matMadera);
            CrearCaja(est.transform, "PataIzq", new Vector3(-0.46f, 0.28f, 0.15f), new Vector3(0.06f, 0.54f, 0.48f), matMetal);
            CrearCaja(est.transform, "PataDer", new Vector3(0.46f, 0.28f, 0.15f), new Vector3(0.06f, 0.54f, 0.48f), matMetal);

            // Monitor(es) según departamento
            int cantMonitores = (tipo == TipoOficinaPlanta.Desarrollo || tipo == TipoOficinaPlanta.Ciberseguridad || tipo == TipoOficinaPlanta.Investigacion) ? 2 : 1;
            if (cantMonitores == 2)
            {
                CrearMonitor(est.transform, new Vector3(-0.22f, 0.78f, 0.30f), 10f, matMetal, matPantalla);
                CrearMonitor(est.transform, new Vector3(0.22f, 0.78f, 0.30f), -10f, matMetal, matPantalla);
            }
            else
            {
                CrearMonitor(est.transform, new Vector3(0f, 0.79f, 0.30f), 0f, matMetal, matPantalla, ancho: 0.52f);
            }

            // Teclado
            CrearCaja(est.transform, "Teclado", new Vector3(0f, 0.60f, 0.06f), new Vector3(0.36f, 0.02f, 0.13f), matMetal);

            // Silla ergonómica
            CrearCaja(est.transform, "SillaBase", new Vector3(0f, 0.18f, -0.34f), new Vector3(0.08f, 0.32f, 0.08f), matMetal);
            CrearCaja(est.transform, "SillaAsiento", new Vector3(0f, 0.36f, -0.34f), new Vector3(0.40f, 0.07f, 0.38f), matSilla);
            CrearCaja(est.transform, "SillaRespaldo", new Vector3(0f, 0.64f, -0.50f), new Vector3(0.38f, 0.50f, 0.07f), matSilla);

            // Si el puesto está ocupado -> spawnear personaje voxel del empleado
            if (empleado != null)
            {
                ConstruirEmpleadoVoxel(est.transform, empleado, tipo, colorDept, idx);
            }
        }

        private void CrearMonitor(Transform parent, Vector3 pos, float rotY, Material matMarco, Material matPantalla, float ancho = 0.38f)
        {
            GameObject mon = new GameObject("Monitor");
            mon.transform.SetParent(parent, false);
            mon.transform.localPosition = pos;
            mon.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
            CrearCaja(mon.transform, "Pie", new Vector3(0f, -0.15f, 0.02f), new Vector3(0.05f, 0.16f, 0.05f), matMarco);
            CrearCaja(mon.transform, "Marco", Vector3.zero, new Vector3(ancho, 0.25f, 0.03f), matMarco);
            CrearCaja(mon.transform, "Pantalla", new Vector3(0f, 0f, -0.018f), new Vector3(ancho - 0.04f, 0.21f, 0.01f), matPantalla);
        }

        private void ConstruirEmpleadoVoxel(Transform parent, Trabajadores empleado, TipoOficinaPlanta tipo, Color colorDept, int seedIdx)
        {
            int hash = Math.Abs((empleado.nombreCompleto ?? $"emp_{seedIdx}").GetHashCode());

            Color[] tonosPiel =
            {
                new Color(0.95f, 0.78f, 0.64f),
                new Color(0.87f, 0.67f, 0.50f),
                new Color(0.72f, 0.50f, 0.36f),
                new Color(0.52f, 0.34f, 0.24f)
            };
            Color[] tonosPelo =
            {
                new Color(0.14f, 0.11f, 0.09f),
                new Color(0.36f, 0.22f, 0.12f),
                new Color(0.78f, 0.62f, 0.30f),
                new Color(0.55f, 0.18f, 0.12f)
            };

            Color piel = tonosPiel[hash % tonosPiel.Length];
            Color pelo = tonosPelo[(hash / 7) % tonosPelo.Length];
            Color camisa = Color.Lerp(colorDept, new Color(0.18f, 0.24f, 0.34f), ((hash / 13) % 3) * 0.14f);

            Material matPiel = ObtenerMaterial($"piel_{hash % tonosPiel.Length}", piel, 0.08f);
            Material matPelo = ObtenerMaterial($"pelo_{(hash / 7) % tonosPelo.Length}", pelo, 0.1f);
            Material matCamisa = ObtenerMaterial($"camisa_{tipo}_{hash % 5}", camisa, 0.15f);
            Material matPantalon = ObtenerMaterial("pantalon_oscuro", new Color(0.13f, 0.16f, 0.23f), 0.1f);

            GameObject empRoot = new GameObject($"EmpleadoVoxel_{empleado.nombreCompleto}");
            empRoot.transform.SetParent(parent, false);
            empRoot.transform.localPosition = new Vector3(0f, 0.40f, -0.30f);

            // Piernas sentadas
            CrearCaja(empRoot.transform, "PiernaIzq", new Vector3(-0.09f, -0.02f, 0.16f), new Vector3(0.13f, 0.12f, 0.32f), matPantalon);
            CrearCaja(empRoot.transform, "PiernaDer", new Vector3(0.09f, -0.02f, 0.16f), new Vector3(0.13f, 0.12f, 0.32f), matPantalon);

            // Torso + Cabeza + Brazos animados
            GameObject torso = new GameObject("Torso");
            torso.transform.SetParent(empRoot.transform, false);
            torso.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            CrearCaja(torso.transform, "Cuerpo", Vector3.zero, new Vector3(0.32f, 0.36f, 0.20f), matCamisa);

            // Cabeza + Cabello
            CrearCaja(torso.transform, "Cabeza", new Vector3(0f, 0.31f, 0.02f), new Vector3(0.24f, 0.24f, 0.24f), matPiel);
            CrearCaja(torso.transform, "CabelloTop", new Vector3(0f, 0.42f, 0.01f), new Vector3(0.26f, 0.09f, 0.26f), matPelo);
            CrearCaja(torso.transform, "CabelloBack", new Vector3(0f, 0.33f, -0.10f), new Vector3(0.25f, 0.18f, 0.07f), matPelo);

            // Brazos
            GameObject bIzq = new GameObject("BrazoIzq");
            bIzq.transform.SetParent(torso.transform, false);
            bIzq.transform.localPosition = new Vector3(-0.20f, 0.10f, 0.04f);
            bIzq.transform.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            CrearCaja(bIzq.transform, "Manga", new Vector3(0f, -0.12f, 0.04f), new Vector3(0.10f, 0.26f, 0.10f), matCamisa);

            GameObject bDer = new GameObject("BrazoDer");
            bDer.transform.SetParent(torso.transform, false);
            bDer.transform.localPosition = new Vector3(0.20f, 0.10f, 0.04f);
            bDer.transform.localRotation = Quaternion.Euler(-45f, 0f, 0f);
            CrearCaja(bDer.transform, "Manga", new Vector3(0f, -0.12f, 0.04f), new Vector3(0.10f, 0.26f, 0.10f), matCamisa);

            _empleadosAnimados.Add(new EmpleadoAnimado3D
            {
                torso = torso.transform,
                brazoIzq = bIzq.transform,
                brazoDer = bDer.transform,
                fase = (seedIdx * 1.37f) + (hash % 17),
                posBaseTorso = torso.transform.localPosition
            });
        }

        private void ConstruirMobiliarioTematicoDepartamento(
            Transform parent, TipoOficinaPlanta tipo, int nivel, float anchoX, float largoZ, Color colorAcento)
        {
            float hw = anchoX * 0.5f;
            float hl = largoZ * 0.5f;
            Material matRack = ObtenerMaterial("rack_oscuro", new Color(0.11f, 0.14f, 0.20f), 0.4f);
            Material matBlanco = ObtenerMaterial("pizarra_blanca", new Color(0.95f, 0.97f, 0.99f), 0.15f);
            Material matLedOn = ObtenerMaterialEmisivo($"led_on_{tipo}", colorAcento, 1.8f);
            Material matLedOff = ObtenerMaterial("led_off", new Color(0.16f, 0.18f, 0.22f), 0.2f);

            switch (tipo)
            {
                case TipoOficinaPlanta.Desarrollo:
                    // Rack de servidores en esquina NE + Pizarra técnica en pared Este
                    CrearRackServidor(parent, new Vector3(hw - 0.50f, 0.72f, hl - 0.50f), matRack, matLedOn, matLedOff, 0f);
                    if (nivel >= 2)
                    {
                        CrearRackServidor(parent, new Vector3(hw - 1.25f, 0.72f, hl - 0.50f), matRack, matLedOn, matLedOff, 1.4f);
                    }
                    CrearCaja(parent, "PizarraCodigo", new Vector3(hw - 0.06f, 0.94f, -0.25f), new Vector3(0.06f, 0.72f, 1.85f), matBlanco);
                    break;

                case TipoOficinaPlanta.Diseno:
                    // Tablero de arte conceptual con notas de color en pared Este
                    CrearCaja(parent, "TableroArte", new Vector3(hw - 0.06f, 0.94f, 0f), new Vector3(0.06f, 0.78f, 2.1f), matBlanco);
                    CrearCaja(parent, "Nota1", new Vector3(hw - 0.10f, 1.06f, -0.55f), new Vector3(0.03f, 0.24f, 0.34f), ObtenerMaterial("nota_cyan", new Color(0.16f, 0.78f, 0.96f), 0.1f));
                    CrearCaja(parent, "Nota2", new Vector3(hw - 0.10f, 0.98f, 0.05f), new Vector3(0.03f, 0.26f, 0.42f), ObtenerMaterial("nota_amber", new Color(0.96f, 0.68f, 0.14f), 0.1f));
                    CrearCaja(parent, "Nota3", new Vector3(hw - 0.10f, 0.82f, 0.62f), new Vector3(0.03f, 0.22f, 0.32f), ObtenerMaterial("nota_rosa", new Color(0.94f, 0.34f, 0.56f), 0.1f));
                    break;

                case TipoOficinaPlanta.Tester:
                    // Pantalla grande de pruebas QA + Estante de devkits/consolas en pared Este
                    CrearCaja(parent, "TVPruebasMarco", new Vector3(hw - 0.08f, 1.00f, 0f), new Vector3(0.08f, 0.68f, 1.72f), matRack);
                    CrearCaja(parent, "TVPruebasPantalla", new Vector3(hw - 0.13f, 1.00f, 0f), new Vector3(0.03f, 0.58f, 1.58f),
                        ObtenerMaterialEmisivo("tv_qa_on", new Color(0.18f, 0.82f, 0.50f), 0.7f));
                    CrearCaja(parent, "EstanteDevKits", new Vector3(hw - 0.35f, 0.34f, 0f), new Vector3(0.45f, 0.54f, 1.8f), matRack);
                    break;

                case TipoOficinaPlanta.Ciberseguridad:
                    // Muro de servidores blindados con LEDs rojos/violetas + Radar Firewall
                    CrearRackServidor(parent, new Vector3(hw - 0.50f, 0.72f, hl - 0.50f), matRack, matLedOn, matLedOff, 0.3f);
                    CrearRackServidor(parent, new Vector3(hw - 0.50f, 0.72f, hl - 1.30f), matRack, matLedOn, matLedOff, 1.8f);
                    if (nivel >= 2)
                    {
                        CrearRackServidor(parent, new Vector3(hw - 0.50f, 0.72f, hl - 2.10f), matRack, matLedOn, matLedOff, 2.9f);
                    }
                    CrearCaja(parent, "PantallaFirewall", new Vector3(-0.35f, 0.96f, hl - 0.08f), new Vector3(1.85f, 0.68f, 0.08f), matRack);
                    CrearCaja(parent, "FirewallGlow", new Vector3(-0.35f, 0.96f, hl - 0.13f), new Vector3(1.70f, 0.56f, 0.03f),
                        ObtenerMaterialEmisivo("firewall_glow", new Color(0.92f, 0.24f, 0.36f), 0.85f));
                    break;

                case TipoOficinaPlanta.Investigacion:
                    // Laboratorio I+D: súper-servidor cuántico + pantalla holográfica violeta
                    CrearRackServidor(parent, new Vector3(hw - 0.50f, 0.72f, hl - 0.50f), matRack, matLedOn, matLedOff, 0.7f);
                    if (nivel >= 2)
                    {
                        CrearRackServidor(parent, new Vector3(hw - 1.25f, 0.72f, hl - 0.50f), matRack, matLedOn, matLedOff, 2.2f);
                    }
                    CrearCaja(parent, "PantallaLabMarco", new Vector3(hw - 0.08f, 0.96f, -0.25f), new Vector3(0.08f, 0.70f, 1.85f), matRack);
                    CrearCaja(parent, "PantallaLabHolo", new Vector3(hw - 0.13f, 0.96f, -0.25f), new Vector3(0.03f, 0.58f, 1.70f),
                        ObtenerMaterialEmisivo("lab_holo_glow", new Color(0.58f, 0.36f, 0.96f), 0.95f));
                    break;
            }
        }

        private void CrearRackServidor(Transform parent, Vector3 pos, Material matRack, Material matLedOn, Material matLedOff, float fase)
        {
            GameObject rack = CrearCaja(parent, "ServerRack3D", pos, new Vector3(0.58f, 1.38f, 0.58f), matRack);
            for (int u = 0; u < 4; u++)
            {
                float y = -0.32f + (u * 0.22f);
                GameObject led = CrearCaja(rack.transform, $"Led_{u}", new Vector3(-0.52f, y, -0.15f), new Vector3(0.05f, 0.05f, 0.28f), matLedOn);
                _ledsParpadeantes.Add(new LedParpadeante3D
                {
                    renderer = led.GetComponent<Renderer>(),
                    matOn = matLedOn,
                    matOff = matLedOff,
                    fase = fase + u * 0.9f,
                    velocidad = 3.5f + (u * 0.8f)
                });
            }
        }

        private static void CrearAnclajeDecoracion(Transform parent, string nombre, Vector3 posLocal)
        {
            GameObject anclaje = new GameObject(nombre);
            anclaje.transform.SetParent(parent, false);
            anclaje.transform.localPosition = posLocal;
        }

        private static GameObject CrearCaja(Transform parent, string nombre, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
            return go;
        }

        // =====================================================================
        // PALETA Y CACHÉ DE MATERIALES URP
        // =====================================================================

        public static Color ObtenerColorDepartamento(TipoOficinaPlanta tipo) => tipo switch
        {
            TipoOficinaPlanta.Desarrollo => new Color(0.14f, 0.72f, 0.88f),
            TipoOficinaPlanta.Diseno => new Color(0.95f, 0.65f, 0.12f),
            TipoOficinaPlanta.Tester => new Color(0.14f, 0.78f, 0.48f),
            TipoOficinaPlanta.Ciberseguridad => new Color(0.90f, 0.26f, 0.38f),
            TipoOficinaPlanta.Investigacion => new Color(0.55f, 0.36f, 0.96f),
            _ => Color.cyan
        };

        private static Color ObtenerColorAlfombraDepartamento(TipoOficinaPlanta tipo) => tipo switch
        {
            TipoOficinaPlanta.Desarrollo => new Color(0.10f, 0.28f, 0.36f),
            TipoOficinaPlanta.Diseno => new Color(0.32f, 0.24f, 0.14f),
            TipoOficinaPlanta.Tester => new Color(0.10f, 0.32f, 0.24f),
            TipoOficinaPlanta.Ciberseguridad => new Color(0.28f, 0.12f, 0.20f),
            TipoOficinaPlanta.Investigacion => new Color(0.20f, 0.14f, 0.36f),
            _ => new Color(0.15f, 0.22f, 0.30f)
        };

        private Material ObtenerMaterial(string clave, Color color, float smoothness)
        {
            if (_cacheMateriales.TryGetValue(clave, out Material mat) && mat != null) return mat;
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else mat.color = color;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            _cacheMateriales[clave] = mat;
            return mat;
        }

        private Material ObtenerMaterialEmisivo(string clave, Color color, float intensidad)
        {
            string k = clave + "_em";
            if (_cacheMateriales.TryGetValue(k, out Material mat) && mat != null) return mat;
            Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
            mat = new Material(sh);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else mat.color = color;
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * intensidad);
            }
            _cacheMateriales[k] = mat;
            return mat;
        }
    }
}
