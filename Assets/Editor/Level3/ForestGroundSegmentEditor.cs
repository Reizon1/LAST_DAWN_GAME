using LastDawn.Environment;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Level3
{
    [CustomEditor(typeof(ForestGroundSegment))]
    public class ForestGroundSegmentEditor : Editor
    {
        SerializedProperty _width;
        SerializedProperty _depth;

        void OnEnable()
        {
            _width = serializedObject.FindProperty("width");
            _depth = serializedObject.FindProperty("depth");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("Tramo de suelo", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(_width, new GUIContent("Ancho (bloques de 1 m)"));
            EditorGUILayout.PropertyField(_depth, new GUIContent("Profundidad (bloques de 1 m)"));
            if (serializedObject.ApplyModifiedProperties())
            {
                foreach (var item in targets)
                {
                    var segment = (ForestGroundSegment)item;
                    RecordLayout(segment);
                    segment.ApplyLayout();
                    EditorUtility.SetDirty(segment);
                }
            }
            EditorGUILayout.HelpBox("Mueve este objeto para recolocar el tramo. Cambia Ancho o arrastra el tirador derecho para redimensionarlo; el dibujo y el collider se ajustan juntos.", MessageType.Info);
        }

        void OnSceneGUI()
        {
            var segment = (ForestGroundSegment)target;
            var right = segment.transform.TransformPoint(new Vector3(segment.Width, 0f));
            EditorGUI.BeginChangeCheck();
            var moved = Handles.Slider(right, segment.transform.right, HandleUtility.GetHandleSize(right) * 0.12f,
                Handles.CubeHandleCap, 1f);
            if (!EditorGUI.EndChangeCheck()) return;
            var width = Mathf.Max(1, Mathf.RoundToInt(segment.transform.InverseTransformPoint(moved).x));
            RecordLayout(segment);
            segment.SetDimensions(width, segment.Depth);
            EditorUtility.SetDirty(segment);
        }

        static void RecordLayout(ForestGroundSegment segment)
        {
            var renderers = segment.GetComponentsInChildren<SpriteRenderer>(true);
            var objects = new Object[renderers.Length + 2];
            objects[0] = segment;
            objects[1] = segment.GetComponent<BoxCollider2D>();
            for (var i = 0; i < renderers.Length; i++) objects[i + 2] = renderers[i];
            Undo.RecordObjects(objects, "Redimensionar suelo del bosque");
            foreach (var renderer in renderers)
                Undo.RecordObject(renderer.transform, "Redimensionar suelo del bosque");
        }
    }
}
