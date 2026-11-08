using LastDawn.Combat;
using LastDawn.Config;
using LastDawn.Core;
using LastDawn.Input;
using LastDawn.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Crea los prefabs con marcadores visuales. Toda la lógica vive en componentes; el arte se cambia en el hijo «Visual».</summary>
    public static class PrefabFactory
    {
        public const string PlayersFolder = "Assets/Prefabs/Players";
        public const string InputAsset = "Assets/Input/LastDawnControls.inputactions";

        public static GameObject BuildPlayer(PlayerId id)
        {
            ProjectSetup.EnsureFolder(PlayersFolder);
            var path = $"{PlayersFolder}/{id}.prefab";

            var root = new GameObject(id.ToString()) { layer = Layer.Player, tag = "Player" };
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.freezeRotation = true;
            body.sharedMaterial = Frictionless();

            var col = root.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Vertical;
            col.size = new Vector2(0.7f, 1.7f);
            col.offset = new Vector2(0f, 0.85f);

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);
            var sr = visual.AddComponent<SpriteRenderer>();
            var idle = Art.ArtImporter.FirstSprite(id == PlayerId.Alex ? "alex_idle" : "eva_idle");
            sr.sprite = idle != null ? idle : PlaceholderArt.Load(id == PlayerId.Alex ? PlaceholderArt.Alex : PlaceholderArt.Eva);
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = id == PlayerId.Alex ? 1 : 0;

            var input = root.AddComponent<KeyboardPlayerInput>();
            input.Configure(AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputAsset), id);

            var motor = root.AddComponent<PlayerMotor>();
            motor.Configure(ProjectSetup.EnsureAsset<PlayerMovementConfig>("PlayerMovementConfig"));

            // Con hojas de animación, el Animator pone el sprite; los marcadores de postura solo se usan sin arte.
            if (idle != null) root.AddComponent<PlayerFacingVisual>().Configure(motor, sr);
            else root.AddComponent<PlayerFacingVisual>().Configure(motor, sr, sr.sprite,
                PlaceholderArt.Load(id == PlayerId.Alex ? PlaceholderArt.AlexCrouch : PlaceholderArt.EvaCrouch));

            // Animator listo para el arte definitivo (clips vacíos por ahora).
            var animator = visual.AddComponent<Animator>();
            visual.AddComponent<LastDawn.Animation.AnimationEventRelay>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                Art.AnimatorBuilder.ControllerPath($"{Art.AnimatorBuilder.CharactersRoot}/{id}", id.ToString()));
            root.AddComponent<LastDawn.Animation.PlayerAnimatorDriver>().Configure(animator, motor);

            root.AddComponent<LastDawn.Interaction.PlayerInteractor>().Configure(id);
            root.AddComponent<Health>();
            root.AddComponent<PlayerDamageReaction>().Configure(ProjectSetup.EnsureAsset<PlayerHealthConfig>("PlayerHealthConfig"), sr);
            root.AddComponent<PlayerDeath>();

            if (id == PlayerId.Alex)
                root.AddComponent<PlasmaPistol>().Configure(ProjectSetup.EnsureAsset<PlasmaPistolConfig>("PlasmaPistolConfig"), BuildProjectile());
            else
                root.AddComponent<KatanaAttack>().Configure(ProjectSetup.EnsureAsset<KatanaConfig>("KatanaConfig"), Layer.Mask(Layer.Enemy));

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static PlasmaProjectile BuildProjectile()
        {
            const string folder = "Assets/Prefabs/Combat";
            ProjectSetup.EnsureFolder(folder);
            var root = new GameObject("PlasmaProjectile") { layer = Layer.Projectile };
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var col = root.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.25f, 0.125f);
            var sr = root.AddComponent<SpriteRenderer>();
            var bolt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/VFX/vfx_plasma_bolt.png");
            sr.sprite = bolt != null ? bolt : PlaceholderArt.Load(PlaceholderArt.Projectile);
            sr.sortingLayerName = "Effects";
            // Luz dinámica del proyectil (plasma cian).
            var light = new GameObject("Luz").AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            light.transform.SetParent(root.transform, false);
            light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Point;
            light.color = new Color(0.4f, 0.93f, 0.96f);
            light.intensity = 0.9f;
            light.pointLightOuterRadius = 1.5f;
            light.pointLightInnerRadius = 0.2f;
            var projectile = root.AddComponent<PlasmaProjectile>();
            var so = new SerializedObject(projectile);
            so.FindProperty("visual").objectReferenceValue = sr;
            so.ApplyModifiedPropertiesWithoutUndo();
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, folder + "/PlasmaProjectile.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<PlasmaProjectile>();
        }

        public static PhysicsMaterial2D Frictionless()
        {
            const string path = "Assets/ScriptableObjects/Physics/Frictionless.physicsMaterial2D";
            var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (mat != null) return mat;
            ProjectSetup.EnsureFolder("Assets/ScriptableObjects/Physics");
            mat = new PhysicsMaterial2D("Frictionless") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
