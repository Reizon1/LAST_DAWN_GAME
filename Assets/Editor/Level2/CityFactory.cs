using LastDawn.Animation;
using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.EditorTools.Builders;
using LastDawn.Enemies;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>Configuraciones y prefabs de los enemigos del Nivel 2 (Slime y Bat) y el cuerpo de Alfa.</summary>
    public static class CityFactory
    {
        public const string Folder = "Assets/Prefabs/Enemies/Nivel2";

        /// <summary>Slime: lento, aguanta algo más que la rata y salta hacia delante al atacar. Valores PROVISIONALES.</summary>
        public static EnemyConfig SlimeConfig() => ProjectSetup.EnsureAsset<EnemyConfig>("SlimeConfig", c =>
        {
            c.displayName = "Slime";
            c.maxHealth = 40f;
            c.moveSpeed = 1.6f;
            c.acceleration = 12f;
            c.detectionRange = 8f;
            c.verticalTolerance = 1.6f;
            c.attackDamage = 12f;
            c.attackInterval = 1.6f;
            c.attackRange = 1.1f;
            c.attackWindup = 0.5f;   // salto del fotograma 9 de «attack» a 18 fps
            c.lungeSpeed = 3.5f;
            c.lungeDuration = 0.25f;
            c.hurtStun = 0.2f;
            c.hurtKnockback = 2f;
            c.corpseTime = 0.9f;     // «death»: 11 fotogramas a 14 fps
            c.colliderSize = new Vector2(0.9f, 0.7f);
            c.attackSound = "slime_attack";
            c.strikeSound = "hit_flesh";
        });

        public static BatConfig BatConfig() => ProjectSetup.EnsureAsset<BatConfig>("BatConfig", c => { });
        public static AlphaConfig AlphaConfig() => ProjectSetup.EnsureAsset<AlphaConfig>("AlphaConfig", c => { });
        public static CityMechanismConfig MechanismConfig() => ProjectSetup.EnsureAsset<CityMechanismConfig>("CityMechanismConfig", c => { });
        public static CityHazardConfig HazardConfig() => ProjectSetup.EnsureAsset<CityHazardConfig>("CityHazardConfig", c => { });

        static Animator AddAnimator(GameObject visual, string enemy)
        {
            var animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CityArt.ControllerPath(enemy));
            return animator;
        }

        public static GameObject BuildSlime()
        {
            ProjectSetup.EnsureFolder(Folder);
            var config = SlimeConfig();
            var root = new GameObject("Slime") { layer = Layer.Enemy };
            var body = root.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.gravityScale = 3f;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sharedMaterial = PrefabFactory.Frictionless();
            var col = root.AddComponent<BoxCollider2D>();
            col.size = config.colliderSize;
            col.offset = new Vector2(0f, config.colliderSize.y * 0.5f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = CityArt.FirstFrame("Slime", "idle");
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = -1;

            root.AddComponent<Health>();
            var brain = root.AddComponent<EnemyBrain>();
            brain.Configure(config);
            root.AddComponent<EnemyVisual>().Configure(brain, sr);
            var animator = AddAnimator(visual, "Slime");
            root.AddComponent<EnemyAnimatorDriver>().Configure(animator, brain);
            return Save(root, "Slime");
        }

        public static GameObject BuildBat()
        {
            ProjectSetup.EnsureFolder(Folder);
            var config = BatConfig();
            var root = new GameObject("Bat") { layer = Layer.Enemy };
            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var col = root.AddComponent<BoxCollider2D>();
            col.size = config.colliderSize;

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = CityArt.FirstFrame("Bat", "fall");
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = 1;

            root.AddComponent<Health>();
            var animator = AddAnimator(visual, "Bat");
            root.AddComponent<BatBrain>().Configure(config, animator, sr);
            return Save(root, "Bat");
        }

        static GameObject Save(GameObject root, string name)
        {
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Folder}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Alfa en la escena: cofre cerrado entre los restos, sobre el suelo de la arena.</summary>
        public static AlphaBoss BuildAlpha(Transform parent, float x, float floorY, float arenaMinX, float arenaMaxX)
        {
            var config = AlphaConfig();
            var root = new GameObject("Alfa") { layer = Layer.Enemy };
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(x, floorY, 0f);
            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            // Suelo plano: sin caída y sin giro; se desplaza solo en horizontal.
            body.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.mass = 50f;
            var col = root.AddComponent<BoxCollider2D>();
            col.size = config.colliderSize;
            col.offset = new Vector2(0f, config.colliderSize.y * 0.5f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = CityArt.FirstFrame("Mimic", "Idle_closed");
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = -2;
            var animator = AddAnimator(visual, "Mimic");

            root.AddComponent<Health>();
            var boss = root.AddComponent<AlphaBoss>();
            boss.Configure(config, animator, sr, col, arenaMinX, arenaMaxX, new Color(0.8f, 0.68f, 0.7f));
            sr.color = new Color(0.8f, 0.68f, 0.7f);
            return boss;
        }
    }
}
