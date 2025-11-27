#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace EditorTools
{
    /// <summary>
    /// Tool to fix missing prefab references in nested prefabs.
    /// This helps fix errors like "Missing Prefab with guid: xxxxx"
    /// </summary>
    public class FixMissingPrefabReferences : EditorWindow
    {
        private Vector2 scrollPosition;
        private List<string> logMessages = new List<string>();

        [MenuItem("Tools/Fix Missing Prefab References")]
        public static void ShowWindow()
        {
            GetWindow<FixMissingPrefabReferences>("Fix Missing Prefab References");
        }

        private void OnGUI()
        {
            GUILayout.Label("Fix Missing Prefab References", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "This tool will:\n" +
                "1. Find all prefabs with missing nested prefab references\n" +
                "2. Remove broken prefab instance references\n" +
                "3. Clean up corrupted prefab connections\n\n" +
                "Note: This will remove missing prefab instances. " +
                "If you need these prefabs, you'll need to reimport them.",
                MessageType.Info);

            GUILayout.Space(10);

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(200));
            foreach (var msg in logMessages)
            {
                EditorGUILayout.LabelField(msg, EditorStyles.wordWrappedLabel);
            }
            EditorGUILayout.EndScrollView();

            GUILayout.Space(10);

            if (GUILayout.Button("Fix Missing Prefab References", GUILayout.Height(40)))
            {
                logMessages.Clear();
                FixMissingReferences();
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
            Debug.Log($"[FixMissingPrefabReferences] {message}");
            Repaint();
        }

        private void FixMissingReferences()
        {
            AddLog("Starting missing prefab reference fix...");
            
            int fixedCount = 0;
            string[] guids = AssetDatabase.FindAssets("t:Prefab");
            
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                
                if (prefab == null) continue;

                bool modified = false;
                int prefabFixedCount = FixMissingReferencesInPrefab(prefab, path, ref modified);
                
                if (modified)
                {
                    EditorUtility.SetDirty(prefab);
                    fixedCount += prefabFixedCount;
                    AddLog($"Fixed {prefabFixedCount} missing references in: {path}");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AddLog($"\n✅ Fixed {fixedCount} missing prefab references total.");
            EditorUtility.DisplayDialog("Complete", 
                $"Fixed {fixedCount} missing prefab references.\n\n" +
                "Prefabs have been saved and refreshed.",
                "OK");
        }

        private int FixMissingReferencesInPrefab(GameObject prefab, string path, ref bool modified)
        {
            int fixedCount = 0;

            // Get all child objects
            Transform[] allTransforms = prefab.GetComponentsInChildren<Transform>(true);
            
            foreach (Transform t in allTransforms)
            {
                if (t == null) continue;

                GameObject obj = t.gameObject;
                if (obj == null) continue;

                // Check if this is a prefab instance with missing parent
                PrefabAssetType prefabType = PrefabUtility.GetPrefabAssetType(obj);
                PrefabInstanceStatus prefabStatus = PrefabUtility.GetPrefabInstanceStatus(obj);

                // Check for missing prefab connections
                SerializedObject so = new SerializedObject(obj);
                SerializedProperty prefabProperty = so.FindProperty("m_PrefabParentObject");
                SerializedProperty prefabInstanceProperty = so.FindProperty("m_PrefabInstance");

                if (prefabProperty != null && prefabProperty.objectReferenceValue == null && 
                    prefabProperty.objectReferenceInstanceIDValue != 0)
                {
                    // Missing prefab parent reference
                    AddLog($"Found missing prefab parent on {obj.name} in {path}");
                    
                    // Try to clear the broken reference
                    prefabProperty.objectReferenceValue = null;
                    so.ApplyModifiedProperties();
                    modified = true;
                    fixedCount++;
                }

                // Check for missing nested prefab
                if (PrefabUtility.IsPartOfPrefabInstance(obj))
                {
                    Object parentPrefab = PrefabUtility.GetCorrespondingObjectFromSource(obj);
                    if (parentPrefab == null)
                    {
                        // This is a broken prefab instance
                        AddLog($"Found broken prefab instance: {obj.name} in {path}");
                        
                        // Unpack the prefab instance to remove the broken connection
                        try
                        {
                            PrefabUtility.UnpackPrefabInstance(obj, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                            modified = true;
                            fixedCount++;
                        }
                        catch (System.Exception e)
                        {
                            AddLog($"Could not unpack {obj.name}: {e.Message}");
                        }
                    }
                }

                // Check for missing components (which might be from missing prefabs)
                Component[] components = obj.GetComponents<Component>();
                foreach (Component comp in components)
                {
                    if (comp == null)
                    {
                        // Missing component - remove it
                        AddLog($"Found missing component on {obj.name} in {path}");
                        
                        var objSo = new SerializedObject(obj);
                        var compProp = objSo.FindProperty("m_Component");
                        if (compProp != null && compProp.isArray)
                        {
                            for (int i = compProp.arraySize - 1; i >= 0; i--)
                            {
                                var element = compProp.GetArrayElementAtIndex(i);
                                var compRef = element.FindPropertyRelative("component");
                                if (compRef != null && compRef.objectReferenceValue == null)
                                {
                                    compProp.DeleteArrayElementAtIndex(i);
                                    fixedCount++;
                                }
                            }
                            objSo.ApplyModifiedProperties();
                            modified = true;
                        }
                    }
                }
            }

            return fixedCount;
        }
    }
}
#endif

