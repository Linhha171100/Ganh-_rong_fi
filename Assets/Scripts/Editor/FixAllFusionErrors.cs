#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

namespace EditorTools
{
    /// <summary>
    /// Comprehensive tool to fix all Fusion-related errors:
    /// - Removes Fusion components
    /// - Fixes missing prefab references
    /// - Removes broken GameObject references
    /// </summary>
    public class FixAllFusionErrors : EditorWindow
    {
        private Vector2 scrollPosition;
        private List<string> logMessages = new List<string>();

        [MenuItem("Tools/Fix All Fusion Errors")]
        public static void ShowWindow()
        {
            GetWindow<FixAllFusionErrors>("Fix All Fusion Errors");
        }

        private void OnGUI()
        {
            GUILayout.Label("Fix All Fusion Errors", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "This tool will:\n" +
                "1. Remove all Fusion components from scenes and prefabs\n" +
                "2. Fix missing script references\n" +
                "3. Clean up broken prefab references\n" +
                "4. Remove NetworkRunner GameObjects from scenes",
                MessageType.Info);

            GUILayout.Space(10);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));
            foreach (var msg in logMessages)
            {
                EditorGUILayout.LabelField(msg, EditorStyles.wordWrappedLabel);
            }
            EditorGUILayout.EndScrollView();

            GUILayout.Space(10);

            if (GUILayout.Button("Fix All Errors", GUILayout.Height(40)))
            {
                logMessages.Clear();
                FixAllErrors();
            }

            GUILayout.Space(5);

            if (GUILayout.Button("Clear Log", GUILayout.Height(25)))
            {
                logMessages.Clear();
            }
        }

        private void AddLog(string message)
        {
            logMessages.Add(message);
            Debug.Log($"[FixAllFusionErrors] {message}");
            Repaint();
        }

        private void FixAllErrors()
        {
            AddLog("Starting comprehensive Fusion error fix...");
            
            try
            {
                // Step 1: Remove Fusion components
                AddLog("\n=== Step 1: Removing Fusion Components ===");
                RemoveFusionComponentsFromAll();
                
                // Step 2: Fix missing script references (MUST be done before saving)
                AddLog("\n=== Step 2: Fixing Missing Script References ===");
                FixMissingScriptReferences();
                
                // Step 3: Remove NetworkRunner GameObjects
                AddLog("\n=== Step 3: Removing NetworkRunner GameObjects ===");
                RemoveNetworkRunnerGameObjects();
                
                // Step 4: Clean up broken prefab references
                AddLog("\n=== Step 4: Cleaning Broken Prefab References ===");
                CleanBrokenPrefabReferences();
                
                // Final cleanup - only save after all missing scripts are removed
                AddLog("\n=== Saving Assets ===");
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            catch (System.Exception e)
            {
                AddLog($"\n❌ Error during fix: {e.Message}");
                AddLog($"Stack trace: {e.StackTrace}");
                EditorUtility.DisplayDialog("Error", 
                    $"An error occurred while fixing Fusion errors:\n\n{e.Message}\n\nCheck the log for details.", 
                    "OK");
            }
            
            AddLog("\n✅ All fixes completed! Please restart Unity Editor if errors persist.");
            EditorUtility.DisplayDialog("Complete", 
                "All Fusion errors have been fixed!\n\n" +
                "Please:\n" +
                "1. Save all scenes\n" +
                "2. Restart Unity Editor\n" +
                "3. Check Console for any remaining errors",
                "OK");
        }

        private void RemoveFusionComponentsFromAll()
        {
            int removedCount = 0;

            // Remove from current scene
            var sceneObjects = FindObjectsOfType<GameObject>();
            foreach (var obj in sceneObjects)
            {
                var components = obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    if (comp == null) continue;
                    if (IsFusionComponent(comp))
                    {
                        AddLog($"Removing {comp.GetType().Name} from {obj.name}");
                        DestroyImmediate(comp);
                        removedCount++;
                    }
                }
            }

            // Remove from prefabs
            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                var components = prefab.GetComponentsInChildren<Component>(true);
                bool modified = false;
                
                foreach (var comp in components)
                {
                    if (comp == null) continue;
                    if (IsFusionComponent(comp))
                    {
                        AddLog($"Removing {comp.GetType().Name} from prefab: {path}");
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

            AddLog($"Removed {removedCount} Fusion components.");
        }

        private bool IsFusionComponent(Component comp)
        {
            if (comp == null) return false;
            string typeName = comp.GetType().FullName;
            if (string.IsNullOrEmpty(typeName)) return false;

            return typeName.Contains("Fusion") ||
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
                   (typeName == "NetworkManager" && comp.GetType().Namespace != null && comp.GetType().Namespace.Contains("Fusion")) ||
                   (typeName == "NetworkPlayer" && comp.GetType().Namespace != null && comp.GetType().Namespace.Contains("Fusion")) ||
                   (typeName == "GameManager" && comp.GetType().Namespace != null && comp.GetType().Namespace.Contains("Fusion"));
        }

        private void FixMissingScriptReferences()
        {
            int fixedCount = 0;

            // Fix in current scene using GameObjectUtility (recommended Unity method)
            var sceneObjects = FindObjectsOfType<GameObject>();
            foreach (var obj in sceneObjects)
            {
                int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
                if (removed > 0)
                {
                    AddLog($"Removed {removed} missing script(s) from {obj.name}");
                    fixedCount += removed;
                }
            }

            // Fix in prefabs - need to open prefab in edit mode
            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            List<string> prefabsWithMissingScripts = new List<string>();
            
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                // Check if prefab has missing scripts
                var components = prefab.GetComponentsInChildren<Component>(true);
                bool hasMissing = false;
                
                foreach (var comp in components)
                {
                    if (comp == null)
                    {
                        hasMissing = true;
                        break;
                    }
                }

                if (hasMissing)
                {
                    prefabsWithMissingScripts.Add(path);
                }
            }

            // Process prefabs with missing scripts
            foreach (string path in prefabsWithMissingScripts)
            {
                try
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab == null) continue;

                    AddLog($"Fixing missing scripts in prefab: {path}");
                    
                    // Open prefab in edit mode
                    string prefabPath = AssetDatabase.GetAssetPath(prefab);
                    var prefabContents = PrefabUtility.LoadPrefabContents(prefabPath);
                    
                    int totalRemoved = 0;
                    Transform[] allTransforms = prefabContents.GetComponentsInChildren<Transform>(true);
                    
                    foreach (Transform t in allTransforms)
                    {
                        if (t == null) continue;
                        int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                        totalRemoved += removed;
                    }
                    
                    if (totalRemoved > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefabContents, prefabPath);
                        fixedCount += totalRemoved;
                        AddLog($"✓ Removed {totalRemoved} missing script(s) from {path}");
                    }
                    else
                    {
                        // Even if no scripts removed, unload to clean up
                        PrefabUtility.UnloadPrefabContents(prefabContents);
                    }
                }
                catch (System.Exception e)
                {
                    AddLog($"⚠ Could not fix prefab {path}: {e.Message}");
                    // Continue with next prefab
                }
            }

            AddLog($"Fixed {fixedCount} missing script references.");
        }

        private void RemoveNetworkRunnerGameObjects()
        {
            int removedCount = 0;
            var sceneObjects = FindObjectsOfType<GameObject>();
            List<GameObject> toRemove = new List<GameObject>();

            foreach (var obj in sceneObjects)
            {
                if (obj.name == "NetworkRunner" || obj.name.Contains("NetworkRunner"))
                {
                    toRemove.Add(obj);
                }
            }

            foreach (var obj in toRemove)
            {
                AddLog($"Removing GameObject: {obj.name}");
                DestroyImmediate(obj);
                removedCount++;
            }

            AddLog($"Removed {removedCount} NetworkRunner GameObjects.");
        }

        private void CleanBrokenPrefabReferences()
        {
            int cleanedCount = 0;

            // Find all prefabs
            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                bool modified = false;
                var components = prefab.GetComponentsInChildren<Component>(true);
                
                foreach (var comp in components)
                {
                    if (comp == null) continue;

                    var so = new SerializedObject(comp);
                    var prop = so.GetIterator();
                    
                    while (prop.NextVisible(true))
                    {
                        if (prop.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            // Check if reference is broken (null but has instance ID)
                            if (prop.objectReferenceValue == null && prop.objectReferenceInstanceIDValue != 0)
                            {
                                // Check if it's a Fusion-related reference
                                var targetObj = EditorUtility.InstanceIDToObject(prop.objectReferenceInstanceIDValue);
                                if (targetObj == null)
                                {
                                    // Broken reference - clear it
                                    prop.objectReferenceValue = null;
                                    modified = true;
                                    cleanedCount++;
                                }
                            }
                        }
                    }
                    
                    if (so.hasModifiedProperties)
                    {
                        so.ApplyModifiedProperties();
                    }
                }

                if (modified)
                {
                    EditorUtility.SetDirty(prefab);
                }
            }

            AddLog($"Cleaned {cleanedCount} broken prefab references.");
        }
    }
}
#endif

