#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

namespace EditorTools
{
    /// <summary>
    /// Editor tool to remove all Fusion-related components from GameObjects and Prefabs.
    /// </summary>
    public class RemoveFusionComponents : EditorWindow
    {
        [MenuItem("Tools/Remove Fusion Components")]
        public static void ShowWindow()
        {
            GetWindow<RemoveFusionComponents>("Remove Fusion Components");
        }

        private void OnGUI()
        {
            GUILayout.Label("Remove Fusion Components", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "This tool will remove all Fusion-related components from:\n" +
                "- All GameObjects in the current scene\n" +
                "- All Prefabs in the Assets folder\n\n" +
                "This will fix NullReferenceException errors related to Fusion.",
                MessageType.Info);

            GUILayout.Space(10);

            if (GUILayout.Button("Remove from Current Scene", GUILayout.Height(30)))
            {
                RemoveFromScene();
            }

            GUILayout.Space(5);

            if (GUILayout.Button("Remove from All Prefabs", GUILayout.Height(30)))
            {
                RemoveFromPrefabs();
            }

            GUILayout.Space(5);

            if (GUILayout.Button("Remove from Scene + Prefabs", GUILayout.Height(30)))
            {
                RemoveFromScene();
                RemoveFromPrefabs();
            }

            GUILayout.Space(10);
            EditorGUILayout.HelpBox(
                "Note: After running this tool, you may need to:\n" +
                "1. Save the scene\n" +
                "2. Refresh Unity (Ctrl+R)\n" +
                "3. Restart Unity Editor if errors persist",
                MessageType.Warning);
        }

        private static void RemoveFromScene()
        {
            int removedCount = 0;
            var allObjects = FindObjectsOfType<GameObject>();

            foreach (var obj in allObjects)
            {
                // Get all components
                var components = obj.GetComponents<Component>();
                
                foreach (var comp in components)
                {
                    if (comp == null) continue; // Skip missing components
                    
                    string typeName = comp.GetType().FullName;
                    
                    // Check if it's a Fusion component
                    if (typeName != null && (
                        typeName.Contains("Fusion") ||
                        typeName.Contains("Photon") ||
                        typeName == "NetworkBehaviour" ||
                        typeName == "NetworkObject" ||
                        typeName == "NetworkRunner" ||
                        typeName == "NetworkEvents" ||
                        typeName == "NetworkTransform" ||
                        typeName == "NetworkRigidbody" ||
                        typeName == "NetworkCharacterController" ||
                        typeName == "NetworkCharacterControllerPrototype" ||
                        typeName == "NetworkInputHandler" ||
                        typeName == "NetworkInput" ||
                        typeName == "NetworkInputData" ||
                        typeName == "NetworkManager" ||
                        typeName == "NetworkPlayer" ||
                        typeName == "GameManager" && comp.GetType().Namespace != null && comp.GetType().Namespace.Contains("Fusion")
                    ))
                    {
                        Debug.Log($"[RemoveFusionComponents] Removing {typeName} from {obj.name}");
                        DestroyImmediate(comp);
                        removedCount++;
                    }
                }

                // Also check for GameObject named "NetworkRunner"
                if (obj.name == "NetworkRunner")
                {
                    Debug.Log($"[RemoveFusionComponents] Found GameObject named 'NetworkRunner' - Consider removing it manually: {obj.name}");
                }
            }

            Debug.Log($"[RemoveFusionComponents] Removed {removedCount} Fusion components from scene.");
            EditorUtility.DisplayDialog("Complete", 
                $"Removed {removedCount} Fusion components from the current scene.\n\n" +
                "Please save the scene and refresh Unity.", 
                "OK");
        }

        private static void RemoveFromPrefabs()
        {
            int removedCount = 0;
            int prefabCount = 0;

            // Find all prefabs
            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                
                if (prefab == null) continue;

                prefabCount++;
                bool modified = false;

                // Get all components in prefab
                var components = prefab.GetComponentsInChildren<Component>(true);
                
                foreach (var comp in components)
                {
                    if (comp == null) continue;
                    
                    string typeName = comp.GetType().FullName;
                    
                    // Check if it's a Fusion component
                    if (typeName != null && (
                        typeName.Contains("Fusion") ||
                        typeName.Contains("Photon") ||
                        typeName == "NetworkBehaviour" ||
                        typeName == "NetworkObject" ||
                        typeName == "NetworkRunner" ||
                        typeName == "NetworkEvents" ||
                        typeName == "NetworkTransform" ||
                        typeName == "NetworkRigidbody" ||
                        typeName == "NetworkCharacterController" ||
                        typeName == "NetworkCharacterControllerPrototype" ||
                        typeName == "NetworkInputHandler" ||
                        typeName == "NetworkInput" ||
                        typeName == "NetworkInputData" ||
                        typeName == "NetworkManager" ||
                        typeName == "NetworkPlayer" ||
                        typeName == "GameManager" && comp.GetType().Namespace != null && comp.GetType().Namespace.Contains("Fusion")
                    ))
                    {
                        Debug.Log($"[RemoveFusionComponents] Removing {typeName} from prefab: {path}");
                        DestroyImmediate(comp);
                        removedCount++;
                        modified = true;
                    }
                }

                if (modified)
                {
                    EditorUtility.SetDirty(prefab);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[RemoveFusionComponents] Processed {prefabCount} prefabs, removed {removedCount} Fusion components.");
            EditorUtility.DisplayDialog("Complete", 
                $"Processed {prefabCount} prefabs.\nRemoved {removedCount} Fusion components.\n\n" +
                "Prefabs have been saved and refreshed.", 
                "OK");
        }
    }
}
#endif

