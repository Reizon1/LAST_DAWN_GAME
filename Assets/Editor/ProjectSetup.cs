using System.Linq;
using LastDawn.Config;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Configuración del proyecto: capas, sorting layers, matriz de colisiones y assets de configuración.</summary>
    public static class ProjectSetup
    {
        public const string ConfigFolder = "Assets/ScriptableObjects/Config";

        public static readonly (int index, string name)[] Layers =
        {
            (Layer.Player, "Player"),
            (Layer.Enemy, "Enemy"),
            (Layer.Ground, "Ground"),
            (Layer.Hazard, "Hazard"),
            (Layer.PlayerAttack, "PlayerAttack"),
            (Layer.Interactable, "Interactable"),
            (Layer.Projectile, "Projectile"),
            (Layer.Trigger, "Trigger"),
        };

        public static readonly string[] SortingLayers =
        {
            // De atrás hacia delante. BackgroundFar = Far Background; Characters = jugadores y enemigos.
            "BackgroundFar", "Fog_Back", "Background_Mid", "BackgroundNear", "Default", "Props", "Characters", "Effects",
            "Fog_Front", "Foreground"
        };

        [MenuItem("Last Dawn/Configurar proyecto")]
        public static string Run()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            foreach (var (index, name) in Layers)
                layers.GetArrayElementAtIndex(index).stringValue = name;

            var sorting = tagManager.FindProperty("m_SortingLayers");
            foreach (var name in SortingLayers)
            {
                var exists = false;
                for (var i = 0; i < sorting.arraySize; i++)
                    if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name) exists = true;
                if (exists) continue;
                sorting.InsertArrayElementAtIndex(sorting.arraySize);
                var e = sorting.GetArrayElementAtIndex(sorting.arraySize - 1);
                e.FindPropertyRelative("name").stringValue = name;
                e.FindPropertyRelative("uniqueID").intValue = (int)(Hash(name) & 0x7FFFFFFF);
            }
            // Ordenar según SortingLayers (Default incluido).
            for (var target = 0; target < SortingLayers.Length; target++)
            {
                for (var i = 0; i < sorting.arraySize; i++)
                {
                    if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue != SortingLayers[target]) continue;
                    if (i != target) sorting.MoveArrayElement(i, target);
                    break;
                }
            }
            tagManager.ApplyModifiedPropertiesWithoutUndo();

            ConfigureCollisionMatrix();
            EnsureConfigs();
            PlayerSettings.runInBackground = true;
            AssetDatabase.SaveAssets();
            return "Proyecto configurado";
        }

        static void ConfigureCollisionMatrix()
        {
            // Sin colisión entre jugadores (no se empujan ni se estorban) ni con sus propios ataques.
            Physics2D.IgnoreLayerCollision(Layer.Player, Layer.Player, true);
            Physics2D.IgnoreLayerCollision(Layer.Player, Layer.PlayerAttack, true);
            Physics2D.IgnoreLayerCollision(Layer.Player, Layer.Projectile, true);
            Physics2D.IgnoreLayerCollision(Layer.Projectile, Layer.Projectile, true);
            Physics2D.IgnoreLayerCollision(Layer.PlayerAttack, Layer.Projectile, true);
            Physics2D.IgnoreLayerCollision(Layer.Enemy, Layer.Enemy, true);
            // Los enemigos no bloquean físicamente a los jugadores: el contacto se gestiona con triggers.
            Physics2D.IgnoreLayerCollision(Layer.Player, Layer.Enemy, true);
            foreach (var other in new[] { Layer.Player, Layer.Enemy, Layer.Ground, Layer.Hazard, Layer.PlayerAttack, Layer.Projectile, Layer.Interactable })
                Physics2D.IgnoreLayerCollision(Layer.Trigger, other, other != Layer.Player);
        }

        public static T EnsureAsset<T>(string name, System.Action<T> initialize) where T : ScriptableObject
        {
            var path = $"{ConfigFolder}/{name}.asset";
            if (AssetDatabase.LoadAssetAtPath<T>(path) != null) return AssetDatabase.LoadAssetAtPath<T>(path);
            var asset = EnsureAsset<T>(name);
            initialize(asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        public static T EnsureAsset<T>(string name) where T : ScriptableObject
        {
            EnsureFolder(ConfigFolder);
            var path = $"{ConfigFolder}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void EnsureConfigs()
        {
            var movement = EnsureAsset<PlayerMovementConfig>("PlayerMovementConfig");
            movement.groundMask = (1 << Layer.Ground);
            EditorUtility.SetDirty(movement);
            EnsureAsset<CameraConfig>("CameraConfig");
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parts = path.Split('/');
            var current = parts[0];
            foreach (var part in parts.Skip(1))
            {
                var next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }

        static uint Hash(string s)
        {
            uint h = 2166136261;
            foreach (var c in s) { h ^= c; h *= 16777619; }
            return h;
        }
    }
}
