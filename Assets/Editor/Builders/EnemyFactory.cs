using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Enemies;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Prefabs de la rata mutada y la cucaracha gigante con marcadores visuales.</summary>
    public static class EnemyFactory
    {
        public const string Folder = "Assets/Prefabs/Enemies";

        public static EnemyConfig RatConfig() => ProjectSetup.EnsureAsset<EnemyConfig>("RatConfig", c =>
        {
            c.displayName = "Rata mutada";
            c.maxHealth = 30f;
            c.moveSpeed = 4.5f;
            c.attackDamage = 10f;
            c.attackInterval = 1f;
            c.attackRange = 1f;
            c.attackWindup = 0.2f;
            c.lungeSpeed = 0f;
            c.lungeDuration = 0f;
            c.colliderSize = new Vector2(1.3f, 0.7f);
        });

        public static EnemyConfig RoachConfig() => ProjectSetup.EnsureAsset<EnemyConfig>("RoachConfig", c =>
        {
            c.displayName = "Cucaracha gigante";
            c.maxHealth = 80f;
            c.moveSpeed = 2f;
            c.acceleration = 15f;
            c.attackDamage = 15f;
            c.attackInterval = 1.5f;
            c.attackRange = 1.3f;
            c.attackWindup = 0.35f;
            c.lungeSpeed = 5f;
            c.lungeDuration = 0.15f;
            c.hurtStun = 0.08f;
            c.hurtKnockback = 1f;
            c.colliderSize = new Vector2(1.8f, 0.85f);
        });

        public static GameObject BuildRat() => Build("MutatedRat", RatConfig(), PlaceholderArt.Rat);
        public static GameObject BuildRoach() => Build("GiantCockroach", RoachConfig(), PlaceholderArt.Roach);

        static GameObject Build(string name, EnemyConfig config, string spritePath)
        {
            ProjectSetup.EnsureFolder(Folder);
            var root = new GameObject(name) { layer = Layer.Enemy };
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
            if (name == "MutatedRat")
            {
                // Las hojas Rat tienen 25 px transparentes bajo las patas (48 PPU).
                visual.transform.localScale = Vector3.one * 1.5f;
                visual.transform.localPosition = new Vector3(0f, -25f / 48f * 1.5f, 0f);
            }
            var sr = visual.AddComponent<SpriteRenderer>();
            var idle = name == "MutatedRat"
                ? System.Linq.Enumerable.FirstOrDefault(AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Enemies/Rat/idle.png"),
                    asset => asset is Sprite sprite && sprite.name == "idle_0") as Sprite
                : Art.ArtImporter.FirstSprite("roach_idle");
            sr.sprite = idle != null ? idle : PlaceholderArt.Load(spritePath);
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = -1;

            root.AddComponent<Health>();
            var brain = root.AddComponent<EnemyBrain>();
            brain.Configure(config);
            root.AddComponent<EnemyVisual>().Configure(brain, sr);
            var animator = visual.AddComponent<Animator>();
            visual.AddComponent<LastDawn.Animation.AnimationEventRelay>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                Art.AnimatorBuilder.ControllerPath($"{Art.AnimatorBuilder.EnemiesRoot}/{name}", name));
            root.AddComponent<LastDawn.Animation.EnemyAnimatorDriver>().Configure(animator, brain);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{Folder}/{name}.prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
