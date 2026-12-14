using System.Collections.Generic;
using System.IO;
using System.Linq;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.EditorTools.Builders;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Interaction;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>
    /// Reconstrucción del Nivel 3 sobre la escena guardada (no regenera el nivel):
    /// tramo 1 con dos rutas (superior de plataformas, inferior con charcos de ácido), tramo 2 con el puente deslizante
    /// cooperativo (placa, emisor, receptor y seguro), tramo 3 con plataformas escalonadas y bloques frágiles sobre
    /// ácido, arte de terreno en todo el recorrido, decoración y foreground. Es repetible: cada ejecución borra y vuelve
    /// a crear solo sus propios grupos. Coordenadas en unidades de mundo; el suelo del bosque está en y = 0.
    /// </summary>
    public static partial class Level3Rework
    {
        const string FragileSheet = "Assets/Art/Nivel3_DeadForest/Day/Suelo frágil.png";
        const string BackupDir = "Backups/Nivel3";

        // Tramo 1: rutas alternativas.
        const float Route0 = 56f, Route1 = 118f;
        // Tramo 2: puente. Cara derecha del emisor (boquilla) y borde inicial del suelo de la orilla izquierda.
        const float EmitterFace = 150f, BridgeBankLeft = 137f, BridgeCutRight = 165f;
        // Tramo 3: bloques frágiles sobre ácido.
        const float Fragile0 = 208f, Fragile1 = 264f;
        const float AcidY3 = -1.6f;

        static ForestMechanismConfig _config;

        [MenuItem("Last Dawn/Nivel 3/Reconstruir tramos, terreno y decoración")]
        public static string ApplyMenu()
        {
            if (EditorApplication.isPlaying) return "Sal del Play Mode antes de reconstruir.";
            var scene = SceneManager.GetActiveScene();
            if (scene.path != Level3Builder.ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return "Cancelado.";
                scene = EditorSceneManager.OpenScene(Level3Builder.ScenePath, OpenSceneMode.Single);
            }
            Backup();
            var log = Apply(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return log;
        }

        static void Backup()
        {
            Directory.CreateDirectory(BackupDir);
            var target = Path.Combine(BackupDir, $"Nivel3_BosqueMuerto_{System.DateTime.Now:yyyyMMdd_HHmmss}.unity");
            File.Copy(Level3Builder.ScenePath, target, true);
        }

        public static string Apply(Scene scene)
        {
            ForestArt.ImportAll();
            _config = ProjectSetup.EnsureAsset<ForestMechanismConfig>("ForestMechanismConfig");
            var level = scene.GetRootGameObjects().First(go => go.name == "Level").transform;
            var playground = level.Find("Playground");
            var modular = playground.Find("Suelo_Modular");

            // Distribuciones anteriores de los tres tramos (Level3Expansion): se eliminan por completo.
            foreach (var old in new[] { "Rutas_Bifurcacion", "Puente_Cooperativo", "Paso_Contaminado" })
                Remove(level, old);
            foreach (var mine in new[] { "Tramo1_Rutas", "Tramo2_Puente", "Tramo3_Bloques", "Decoracion_Bosque", "Foreground_Bosque", "Arena_Jefe" })
                Remove(level, mine);

            CutGround(modular, Route0, Route1);
            CutGround(modular, BridgeBankLeft, BridgeCutRight);
            CutGround(modular, Fragile0, Fragile1);
            RemoveMounds(playground.Find("Monticulos_Modulares"), Fragile0, Fragile1);
            RelocateEnemies(level);
            ReinforceEnemies(level);

            BuildRoutes(Group(level, "Tramo1_Rutas"));
            BuildBridge(Group(level, "Tramo2_Puente"));
            BuildFragileClimb(Group(level, "Tramo3_Bloques"));
            BuildBossArena(scene, level, Group(level, "Arena_Jefe"));
            var styled = StyleTerrain(level);
            BuildDecoration(Group(level, "Decoracion_Bosque"));
            BuildForeground(Group(level, "Foreground_Bosque"));
            EditorSceneManager.MarkSceneDirty(scene);
            return $"Nivel 3 reconstruido: tramo 1 (dos rutas), puente cooperativo, tramo 3 (bloques frágiles), {styled} piezas de terreno con arte nuevo, decoración y foreground.";
        }

        // ------------------------------------------------------------------------------------------ utilidades

        static void Remove(Transform parent, string name)
        {
            var t = parent.Find(name);
            while (t != null)
            {
                Object.DestroyImmediate(t.gameObject);
                t = parent.Find(name);
            }
        }

        static Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static SpriteRenderer Art(Transform parent, string name, Sprite sprite, Vector3 position, string layer, int order,
            bool local = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (local) go.transform.localPosition = position;
            else go.transform.position = position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = layer;
            sr.sortingOrder = order;
            return sr;
        }

        static Sprite T(string name) => ForestArt.Piece("Terreno", name);
        static Sprite B(string name) => ForestArt.Piece("Puente", name);
        static Sprite P(string name) => ForestArt.Piece("Props", name);

        /// <summary>Elimina el suelo modular original entre from y to, conservando los restos a cada lado.</summary>
        static void CutGround(Transform modular, float from, float to)
        {
            foreach (var segment in modular.GetComponentsInChildren<ForestGroundSegment>().ToArray())
            {
                var left = segment.Left;
                var right = left + segment.Width;
                if (right <= from + 0.01f || left >= to - 0.01f) continue;
                if (left < from - 0.5f) Segment(modular, segment.name + "_Izq", left, segment.Top, Mathf.RoundToInt(from - left), segment.Depth);
                if (right > to + 0.5f) Segment(modular, segment.name + "_Der", to, segment.Top, Mathf.RoundToInt(right - to), segment.Depth);
                Object.DestroyImmediate(segment.gameObject);
            }
        }

        /// <summary>Quita los montículos del suelo original que caen dentro de un tramo reconstruido.</summary>
        static void RemoveMounds(Transform mounds, float from, float to)
        {
            if (mounds == null) return;
            foreach (var mound in mounds.GetComponentsInChildren<ForestGroundSegment>().ToArray())
                if (mound.Left + mound.Width > from && mound.Left < to) Object.DestroyImmediate(mound.gameObject);
        }

        static ForestGroundSegment Segment(Transform parent, string name, float left, float top, int width, int depth)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(left, top);
            var segment = go.AddComponent<ForestGroundSegment>();
            segment.SetDimensions(width, depth);
            segment.ConfigureStyle(T("Superficie_A"), T("Relleno_A_Raices"), T("Borde_Izq"), T("Borde_Der"), true, true,
                CapHeight, CapLift);
            return segment;
        }

        static float CapHeight => T("Superficie_A").bounds.size.y;
        const float CapLift = 0.06f;

        /// <summary>Plataforma de un solo sentido con forma de saliente de roca (se atraviesa desde abajo).</summary>
        static GameObject Ledge(Transform parent, string name, float left, float top, int width)
        {
            var go = new GameObject(name) { layer = Layer.Ground };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(left, top);
            var box = go.AddComponent<BoxCollider2D>();
            box.offset = new Vector2(width * 0.5f, -0.2f);
            box.size = new Vector2(width, 0.4f);
            box.usedByEffector = true;
            var effector = go.AddComponent<PlatformEffector2D>();
            effector.useOneWay = true;
            effector.useOneWayGrouping = true;
            effector.surfaceArc = 170f;
            effector.useSideFriction = false;
            Art(go.transform, "Borde_Izq", T("Saliente_Izq"), new Vector3(0f, CapLift), "Default", 2, true);
            Art(go.transform, "Borde_Der", T("Saliente_Der"), new Vector3(width, CapLift), "Default", 2, true);
            if (width > 2)
            {
                var centre = Art(go.transform, "Centro", T("Saliente_Centro"), new Vector3(width * 0.5f, CapLift), "Default", 1, true);
                centre.drawMode = SpriteDrawMode.Tiled;
                centre.size = new Vector2(width - 2f, centre.sprite.bounds.size.y);
            }
            return go;
        }

        /// <summary>Charco o foso de ácido: mata al instante a quien lo toque.</summary>
        static AcidPool Acid(Transform parent, string name, float x0, float x1, float surfaceY, float visibleDepth)
        {
            var width = x1 - x0;
            var go = new GameObject(name) { layer = Layer.Trigger };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) * 0.5f, surfaceY);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(width, 5f);
            box.offset = new Vector2(0f, -2.5f - 0.1f);
            var surface = Art(go.transform, "Superficie", ForestArt.Piece("Acido", "Acido_Superficie"), new Vector3(0f, 0.2f), "Default", 6, true);
            surface.drawMode = SpriteDrawMode.Tiled;
            surface.size = new Vector2(width, 1f);
            var body = Art(go.transform, "Fondo", ForestArt.Piece("Acido", "Acido_Fondo"), new Vector3(0f, -0.6f), "Default", 5, true);
            body.drawMode = SpriteDrawMode.Tiled;
            body.size = new Vector2(width, visibleDepth);
            var glow = new GameObject("Resplandor");
            glow.transform.SetParent(go.transform, false);
            glow.transform.localPosition = new Vector3(0f, 0.3f);
            var light = glow.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color(0.45f, 1f, 0.35f);
            light.intensity = 0.55f;
            light.pointLightOuterRadius = Mathf.Clamp(width * 0.6f, 2f, 9f);
            light.pointLightInnerRadius = 0.2f;
            var pool = go.AddComponent<AcidPool>();
            pool.Configure(_config, new SpriteRenderer[0]);
            return pool;
        }

        // ------------------------------------------------------------------------------------------ tramo 1

        static void BuildRoutes(Transform root)
        {
            var ground = Group(root, "Ruta_Inferior_Suelo");
            var pools = Group(root, "Ruta_Inferior_Acido");
            var upper = Group(root, "Ruta_Superior");
            var obstacles = Group(root, "Ruta_Inferior_Obstaculos");

            // Ruta inferior: islas de tierra separadas por charcos de ácido de 2 a 3 u; la dificultad sube con la
            // anchura de los charcos y con dos rocas que obligan a saltar dentro de las islas.
            var islands = new (float left, int width)[]
            {
                (56f, 6), (64f, 4), (70.5f, 3), (76f, 4), (83f, 3), (88.5f, 3), (94.5f, 4), (101.5f, 3), (107.5f, 3), (113f, 5)
            };
            for (var i = 0; i < islands.Length; i++)
            {
                var (left, width) = islands[i];
                Segment(ground, $"Isla_{i + 1:00}", left, 0f, width, 5);
                if (i + 1 < islands.Length)
                {
                    var x0 = left + width;
                    var x1 = islands[i + 1].left;
                    Acid(pools, $"Charco_{i + 1:00}", x0, x1, -0.55f, 1.8f);
                }
            }
            // Roca mediana en una isla de 4 u: se salta o se usa de apoyo antes del charco de 3 u. La entrada ya tiene
            // los escalones de la ruta superior como obstáculo.
            Obstacle(obstacles, "Roca_Obstaculo_2", "Roca_M", 78f);

            // Ruta superior, alta para que los saltos de la ruta inferior no choquen con ella: el punto más alto de un
            // salto desde las islas (cabeza a 2,5 + 1,75 u) queda por debajo de la base dibujada de los salientes
            // (≈1,3 u bajo su superficie). Se sube por dos escalones de roca en tierra firme antes de los charcos y
            // se baja de un salto a la última isla (113–118), donde ambas rutas se reúnen antes del puente.
            Segment(upper, "Escalon_Subida_1", 47f, 1.4f, 3, 7);
            Segment(upper, "Escalon_Subida_2", 50f, 3.4f, 3, 9);
            var ledges = new (float left, int width, float top)[]
            {
                (54.5f, 3, 5.6f), (59f, 3, 6.4f), (63.5f, 4, 7.1f), (69.5f, 3, 7.5f), (74.5f, 4, 7.0f), (80.5f, 3, 7.5f),
                (85.5f, 4, 6.9f), (91.5f, 3, 6.4f), (96.5f, 4, 7.0f), (102.5f, 3, 6.4f), (107.5f, 4, 5.9f)
            };
            for (var i = 0; i < ledges.Length; i++)
                Ledge(upper, $"Saliente_{i + 1:00}", ledges[i].left, ledges[i].top, ledges[i].width);
        }

        static void Obstacle(Transform parent, string name, string piece, float x)
        {
            var sr = Art(parent, name, P(piece), new Vector3(x, -0.05f), "Props", 2);
            sr.gameObject.layer = Layer.Ground;
            var size = sr.sprite.bounds.size;
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            // Colisión ajustada al volumen de la roca (sin las puntas finas del dibujo).
            box.size = new Vector2(size.x * 0.8f, size.y * 0.85f);
            box.offset = new Vector2(0f, size.y * 0.85f * 0.5f);
        }

        // ------------------------------------------------------------------------------------------ tramo 2

        static void BuildBridge(Transform root)
        {
            var ppu = ForestArt.BridgePPU;
            float W(Sprite s) => s.rect.width / ppu;
            const float topY = 0.1f;                // borde superior del emisor y del tablero (barandilla)
            const float mouthRow = 156f;            // fila central de la boquilla del emisor y del pestillo del tablero
            const float receiverMouthRow = 136f;    // fila central del alojamiento del receptor
            const float deckRow = 70f;              // primera fila de la plataforma del tablero (bajo la barandilla)
            const float deckInset = 0.25f;          // cuánto entra el tablero en la boquilla del emisor

            var left = B("Tablero_Extremo_Izq");
            var middle = B("Tablero_Centro_A");
            var right = B("Tablero_Extremo_Der");
            const float rightDeckPx = 427f;         // el resto del extremo derecho es el pestillo que entra en el receptor
            var deckLength = W(left) + W(middle) + rightDeckPx / ppu;
            var deployedX = EmitterFace - deckInset;
            var receiverFace = deployedX + deckLength;
            var storedX = deployedX - deckLength - 0.6f;

            // Orillas: la izquierda termina en la boquilla del emisor y la derecha empieza en el receptor.
            var banks = Group(root, "Orillas");
            Segment(banks, "Orilla_Izquierda", BridgeBankLeft, 0f, Mathf.RoundToInt(EmitterFace - BridgeBankLeft), 5);
            Segment(banks, "Orilla_Derecha", receiverFace, 0f, 7, 5);
            Acid(root, "Acido_Bajo_Puente", EmitterFace, receiverFace, -1.75f, 1.2f);

            // Emisor (boquilla a la derecha) y receptor (alojamiento a la izquierda), alineados con el tablero.
            Art(root, "Emisor", B("Emisor"), new Vector3(EmitterFace - W(B("Emisor")), topY), "Default", 4);
            var receiverTop = topY - mouthRow / ppu + receiverMouthRow / ppu;
            Art(root, "Receptor", B("Receptor"), new Vector3(receiverFace - 0.05f, receiverTop), "Default", 4);

            // Placa de presión a 6 u del borde: quien la pisa no puede estar a la vez sobre el puente.
            var plateGo = new GameObject("Placa_Presion") { layer = Layer.Trigger };
            plateGo.transform.SetParent(root, false);
            var raised = B("Placa_Elevada");
            // Elevada asoma 0,45 u sobre el suelo; presionada queda casi a ras (los pies se apoyan siempre en el suelo).
            plateGo.transform.position = new Vector3(EmitterFace - 6f, 0.45f - raised.bounds.size.y);
            var plateRenderer = plateGo.AddComponent<SpriteRenderer>();
            plateRenderer.sortingLayerName = "Default";
            plateRenderer.sortingOrder = 3;
            var plate = plateGo.AddComponent<ForestPressurePlate>();
            plate.Configure(raised, B("Placa_Media"), B("Placa_Presionada"), 0f, _config);

            // Tablero deslizante: cinemático, colisión sólida en la plataforma; recogido queda dentro de la orilla.
            var deck = new GameObject("Puente_Deslizante") { layer = Layer.Ground };
            deck.transform.SetParent(root, false);
            deck.transform.position = new Vector3(storedX, topY);
            var body = deck.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.freezeRotation = true;
            var box = deck.AddComponent<BoxCollider2D>();
            var deckTop = -deckRow / ppu;
            box.size = new Vector2(deckLength, 0.5f);
            box.offset = new Vector2(deckLength * 0.5f, deckTop - 0.25f);
            var x = 0f;
            foreach (var (piece, name) in new[] { (left, "Tablero_Extremo_Izq"), (middle, "Tablero_Centro"), (right, "Tablero_Extremo_Der_Pestillo") })
            {
                Art(deck.transform, name, piece, new Vector3(x, 0f), "Default", -2, true);
                x += W(piece);
            }
            // Cremallera de arrastre bajo el tablero (sale del emisor con él).
            Art(deck.transform, "Cremallera", B("Cremallera"), new Vector3(0.3f, -1.4f), "Default", -3, true);
            var bridge = deck.AddComponent<ForestSlidingBridge>();
            bridge.Configure(plate, storedX, deployedX, _config, receiverFace + 1f);

            // Seguro: cabrestante junto al receptor, accionado con «interactuar» por quien ha cruzado.
            var latchGo = new GameObject("Seguro_Cabrestante") { layer = Layer.Interactable };
            latchGo.transform.SetParent(root, false);
            var open = B("Cabrestante_Abierto");
            latchGo.transform.position = new Vector3(receiverFace + W(B("Receptor")) + 0.6f, 0f);
            var latchRenderer = latchGo.AddComponent<SpriteRenderer>();
            latchRenderer.sortingLayerName = "Props";
            latchRenderer.sortingOrder = 1;
            var trigger = latchGo.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2.6f, 2.4f);
            trigger.offset = new Vector2(0f, 1.2f);
            var marker = LastDawn.EditorTools.Level2.CityKit.Fill(latchGo.transform, "Aviso", 0f, 0f, 0.25f, 0.25f,
                new Color(1f, 0.92f, 0.6f), "Effects", 0);
            marker.transform.localPosition = new Vector3(0f, open.bounds.size.y + 0.4f, 0f);
            var interaction = latchGo.AddComponent<Interactable>();
            interaction.Configure(InteractorFilter.Any, "Asegurar puente", marker.gameObject);
            var lightGo = new GameObject("Luz_Receptor");
            lightGo.transform.SetParent(root, false);
            lightGo.transform.position = new Vector3(receiverFace + 0.5f, topY - mouthRow / ppu);
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.intensity = 1.1f;
            light.pointLightOuterRadius = 2.4f;
            light.pointLightInnerRadius = 0.2f;
            light.enabled = false;
            latchGo.AddComponent<ForestBridgeLatch>().Configure(bridge, open, B("Cabrestante_Bloqueado"), light);
        }

        // ------------------------------------------------------------------------------------------ tramo 3

        static void BuildFragileClimb(Transform root)
        {
            var pillars = Group(root, "Plataformas_Estables");
            var blocks = Group(root, "Bloques_Fragiles");
            // Subida desde una plataforma baja hasta la zona elevada (S3), bajada por alturas distintas y nueva
            // subida hasta la meseta de salida (S5). Huecos de 2 u; desniveles de 1 a 1,2 u. Los apoyos de subida
            // miden 2 u y los de bajada 3 u (corriendo, un salto hacia abajo llega a ~4,7 u del borde; andando,
            // a ~2,5 u). Alex y Eva caben a la vez en cada grupo; cada bloque tiene su propio temporizador.
            var steps = new (string kind, float left, int width, float top)[]
            {
                ("S", 210f, 2, 0.5f), ("F", 214f, 2, 1.6f), ("S", 218f, 2, 2.7f), ("F", 222f, 2, 3.8f),
                ("S", 226f, 4, 4.8f), ("F", 232f, 3, 3.8f), ("F", 237f, 3, 2.8f), ("S", 242f, 3, 1.8f),
                ("F", 247f, 3, 0.8f), ("F", 252f, 2, 1.9f), ("F", 256f, 2, 3.0f), ("S", 260f, 4, 4.0f)
            };
            var sheet = AssetDatabase.LoadAllAssetsAtPath(FragileSheet).OfType<Sprite>().ToArray();
            Sprite Frag(string n) => sheet.First(s => s.name == n);
            var n = 0;
            foreach (var (kind, left, width, top) in steps)
            {
                if (kind == "S")
                {
                    // Pilares que nacen del ácido (sin suelo seguro debajo).
                    Segment(pillars, $"Plataforma_{left:000}", left, top, width, Mathf.CeilToInt(top + 5f));
                    continue;
                }
                for (var i = 0; i < width; i++)
                {
                    n++;
                    var go = new GameObject($"Bloque_Fragil_{n:00}") { layer = Layer.Ground };
                    go.transform.SetParent(blocks, false);
                    go.transform.position = new Vector3(left + i + 0.5f, top - 0.5f);
                    go.AddComponent<BoxCollider2D>().size = Vector2.one;
                    var art = Art(go.transform, "Visual", Frag("FragileIntact"), Vector3.zero, "Default", 3, true);
                    // Tramo 3: los bloques reaparecen y repiten el ciclo (tocar → romperse → reaparecer).
                    go.AddComponent<ForestFragileBlock>().Configure(Frag("FragileIntact"), Frag("FragileCracked"),
                        Frag("FragileBroken"), art, _config, -1f, true);
                }
            }
            Acid(root, "Acido_Bloques", Fragile0, 260f, AcidY3, 1.2f);
        }

        // ------------------------------------------------------------------------------------------ enemigos

        /// <summary>
        /// Los enemigos ya colocados no se eliminan, pero no pueden quedarse sobre los charcos ni sobre los bloques
        /// frágiles: los de suelo pasan al llano previo al puente y los voladores del tramo 3, al llano posterior.
        /// </summary>
        static void RelocateEnemies(Transform level)
        {
            var root = level.Find("Enemigos_Bosque");
            if (root == null) return;
            var flat = new Queue<Vector3>(new[] { new Vector3(124f, 0f), new Vector3(130f, 0f) });
            var afterClimb = new Queue<Vector3>(new[] { new Vector3(268f, FlyerLowY), new Vector3(277f, FlyerLowY), new Vector3(285f, FlyerLowY) });
            foreach (Transform enemy in root)
            {
                if (enemy.name.Contains("_T")) continue; // refuerzos colocados por ReinforceEnemies
                var p = enemy.position;
                if (p.x >= Route0 && p.x <= Route1 && p.y < 1f && flat.Count > 0) enemy.position = flat.Dequeue();
                else if (p.x >= Fragile0 && p.x <= Fragile1 && afterClimb.Count > 0) enemy.position = afterClimb.Dequeue();
            }
        }

        const string EnemyPrefabs = "Assets/Prefabs/Enemies/Forest/";
        // Altura de patrulla de los voladores sobre el llano final: a 8,2 u quedaban fuera del alcance de detección
        // (5 u) y nunca bajaban a atacar.
        const float FlyerLowY = 3.4f;
        static readonly Vector2 WormBoxSize = new Vector2(1.2f, 0.7f), WormBoxOffset = new Vector2(0f, 0.35f);

        /// <summary>
        /// Refuerzos pedidos por el usuario y correcciones de los enemigos existentes:
        /// tramo 1, dos voladores (Monster_3) más entre ambas rutas; tramo 2, dos gusanos (Monster_9) más en la
        /// orilla de llegada; tramo 3, dos Monster_2 en la meseta central; los Monster_4 del llano final bajan.
        /// Los gusanos recuperan el collider del prefab (la escena lo tenía hundido 0,54 u en el suelo).
        /// </summary>
        static void ReinforceEnemies(Transform level)
        {
            var root = level.Find("Enemigos_Bosque");
            if (root == null) return;
            FixWormPrefab();
            var extra = new (string name, int type, Vector3 pos)[]
            {
                ("Monster_3_T1_A", 3, new Vector3(68f, 3.6f)), ("Monster_3_T1_B", 3, new Vector3(104f, 3.6f)),
                ("Monster_9_T2_A", 9, new Vector3(173f, 0f)), ("Monster_9_T2_B", 9, new Vector3(178f, 0f)),
                ("Monster_2_T3_A", 2, new Vector3(228f, 7.4f)), ("Monster_2_T3_B", 2, new Vector3(239f, 5.4f))
            };
            foreach (var (name, type, pos) in extra)
            {
                var existing = root.Find(name);
                if (existing == null)
                {
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabs + $"Monster_{type}.prefab");
                    if (prefab == null) continue;
                    existing = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, root)).transform;
                    existing.name = name;
                }
                existing.position = pos;
            }
            // Restos de una pasada anterior: gusanos sin nombre propio que quedaron en el origen del nivel.
            foreach (var stray in root.Cast<Transform>().Where(t => t.name == "Monster_9" && t.position.x < 20f).ToArray())
                Object.DestroyImmediate(stray.gameObject);
            foreach (Transform enemy in root)
            {
                if (enemy.name.StartsWith("Monster_4") && enemy.position.x > Fragile1 && enemy.position.y > FlyerLowY)
                    enemy.position = new Vector3(enemy.position.x, FlyerLowY);
                if (!enemy.name.StartsWith("Monster_9")) continue;
                var box = enemy.GetComponent<BoxCollider2D>();
                if (box != null)
                {
                    box.size = WormBoxSize;
                    box.offset = WormBoxOffset;
                }
                var visual = enemy.Find("Visual");
                if (visual != null) visual.localPosition = Vector3.zero;
                enemy.position = new Vector3(enemy.position.x, 0f);
            }
        }

        /// <summary>Gusano: collider del cuerpo apoyado en el suelo (pivote en los pies) y arte a la misma altura.</summary>
        static void FixWormPrefab()
        {
            var path = EnemyPrefabs + "Monster_9.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return;
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var box = root.GetComponent<BoxCollider2D>();
                box.size = WormBoxSize;
                box.offset = WormBoxOffset;
                var visual = root.transform.Find("Visual");
                if (visual != null) visual.localPosition = Vector3.zero;
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        // ------------------------------------------------------------------------------------------ terreno

        static int StyleTerrain(Transform level)
        {
            var segments = level.GetComponentsInChildren<ForestGroundSegment>(true).ToList();
            var fills = new[] { "Relleno_A_Raices", "Relleno_D_Raices", "Relleno_C_Raices_Superiores" };
            var caps = new[] { "Superficie_A", "Superficie_B" };
            foreach (var s in segments)
            {
                bool Covered(float x) => segments.Any(o => o != s && Mathf.Abs(o.Top - s.Top) < 0.05f &&
                                                           o.Left <= x && x <= o.Left + o.Width);
                var leftOpen = !Covered(s.Left - 0.1f);
                var rightOpen = !Covered(s.Left + s.Width + 0.1f);
                var key = Mathf.Abs(Mathf.RoundToInt(s.Left * 7f + s.Top * 13f));
                s.SetDimensions(s.Width, s.Depth);
                s.ConfigureStyle(T(caps[key % caps.Length]), T(fills[key % fills.Length]), T("Borde_Izq"), T("Borde_Der"),
                    leftOpen, rightOpen, CapHeight, CapLift);
                EditorUtility.SetDirty(s);
            }
            return segments.Count;
        }

        // ------------------------------------------------------------------------------------------ decoración

        static void BuildDecoration(Transform root)
        {
            // (pieza, x, y de apoyo, voltear). Solo sobre suelo firme: nunca sobre charcos, bloques frágiles ni placas.
            var items = new (string piece, float x, float y, bool flip)[]
            {
                ("Hongos_M", 6f, 0f, false), ("Roca_L", 12f, 0f, false), ("Maleza_Arbusto", 24.5f, 0f, false),
                ("Huesos_Costillar", 35f, 0f, false), ("Roca_S", 44.5f, 0f, true), ("Maleza_Hierba", 53f, 0f, false),
                ("Hongos_S", 65f, 0f, false), ("Huesos_Craneo", 84.2f, 0f, true), ("Maleza_Hierba", 109f, 0f, false),
                ("Hongos_L", 116.5f, 0f, false), ("Maleza_Hierba", 65.5f, 7.1f, false), ("Hongos_S", 87.5f, 6.9f, true),
                ("Huesos_Craneo_Ave", 98.5f, 7.0f, false), ("Roca_M", 121.5f, 0f, false),
                ("Huesos_Craneo_Cuernos", 127.5f, 0f, false), ("Maleza_Espinas", 139f, 0f, false),
                ("Hongos_M", 162.5f, 0f, true), ("Roca_L", 173f, 0f, true), ("Huesos_Craneo_Grande", 178f, 0f, false),
                ("Maleza_Arbusto", 190f, 0f, true), ("Hongos_S", 197f, 0f, false), ("Huesos_Craneo_Lobo", 227.8f, 4.8f, false),
                ("Maleza_Espinas", 262.5f, 4.0f, true), ("Roca_M", 266.5f, 0f, true), ("Hongos_L", 278.5f, 0f, false),
                ("Huesos_Costillar", 285.5f, 0f, true), ("Maleza_Arbusto", 294.5f, 0f, false)
            };
            foreach (var (piece, x, y, flip) in items)
            {
                var sr = Art(root, piece + "_" + Mathf.RoundToInt(x), P(piece), new Vector3(x, y - 0.04f), "Props", 0);
                sr.flipX = flip;
            }
        }

        static void BuildForeground(Transform root)
        {
            // Superiores: ramas retorcidas (A) y ramas con lianas (B) colgando desde el borde superior de la vista.
            // Ninguna sobre la ruta superior del tramo 1 (salientes a 5,6–7,5 u): taparían a los jugadores al saltar.
            var top = new (string piece, float x)[]
            {
                ("FG_Rama_A", 8f), ("FG_Rama_B_Lianas", 30f), ("FG_Rama_A", 124f), ("FG_Rama_B_Lianas", 140f), ("FG_Rama_A", 164f), ("FG_Rama_B_Lianas", 190f),
                ("FG_Rama_A", 216f), ("FG_Rama_B_Lianas", 244f), ("FG_Rama_A", 270f), ("FG_Rama_B_Lianas", 294f)
            };
            // Inferiores: montículos de raíces y maleza, solo lejos de charcos, foso del puente y bloques frágiles.
            var bottom = new (string piece, float x)[]
            {
                ("FG_Monticulo_A", 10f), ("FG_Monticulo_B", 30f), ("FG_Monticulo_A", 126f), ("FG_Monticulo_B", 172f),
                ("FG_Monticulo_A", 194f), ("FG_Monticulo_B", 280f)
            };
            var cameraY = ProjectSetup.EnsureAsset<CameraConfig>("ForestCameraConfig").fixedY;
            foreach (var (piece, x) in top)
            {
                var sr = Art(root, piece + "_" + Mathf.RoundToInt(x), ForestArt.Piece("Foreground", piece), new Vector3(x, 13.1f), "Foreground", 0);
                sr.color = new Color(0.82f, 0.78f, 0.8f);
                sr.gameObject.AddComponent<ParallaxLayer>().Configure(-0.2f, 0f, true, new Vector2(x, cameraY));
            }
            foreach (var (piece, x) in bottom)
            {
                var sr = Art(root, piece + "_" + Mathf.RoundToInt(x), ForestArt.Piece("Foreground", piece), Vector3.zero, "Foreground", 1);
                // La parte alta del montículo queda justo bajo la línea del suelo: no tapa pies, peligros ni bordes.
                sr.transform.position = new Vector3(x, -0.25f - sr.sprite.bounds.size.y);
                sr.gameObject.AddComponent<ParallaxLayer>().Configure(-0.3f, 0f, true, new Vector2(x, cameraY));
            }
        }
    }
}
