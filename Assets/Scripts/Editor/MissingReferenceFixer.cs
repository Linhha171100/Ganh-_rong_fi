using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class MissingReferenceFixer : EditorWindow
{
    [MenuItem("Tools/Fix Missing References")]
    public static void ShowWindow()
    {
        GetWindow<MissingReferenceFixer>("Missing Reference Fixer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Missing Reference Fixer", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("Find and Fix Missing References"))
        {
            FindAndFixMissingReferences();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Clear All Missing References"))
        {
            ClearAllMissingReferences();
        }
    }

    private void FindAndFixMissingReferences()
    {
        Debug.Log("🔍 Searching for missing references...");
        
        int fixedCount = 0;
        
        // Find all GameObjects in the scene
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        
        foreach (GameObject obj in allObjects)
        {
            // Check all components
            Component[] components = obj.GetComponents<Component>();
            
            foreach (Component component in components)
            {
                if (component == null)
                {
                    Debug.LogWarning($"❌ Missing component on {obj.name}");
                    continue;
                }

                // Use SerializedObject to check for missing references
                SerializedObject serializedObject = new SerializedObject(component);
                SerializedProperty property = serializedObject.GetIterator();
                
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference)
                    {
                        if (property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0)
                        {
                            Debug.LogWarning($"❌ Missing reference: {obj.name}.{component.GetType().Name}.{property.name}");
                            
                            // Clear the missing reference
                            property.objectReferenceValue = null;
                            fixedCount++;
                        }
                    }
                }
                
                if (serializedObject.hasModifiedProperties)
                {
                    serializedObject.ApplyModifiedProperties();
                }
            }
        }
        
        Debug.Log($"✅ Fixed {fixedCount} missing references");
        
        // Force refresh
        if (Selection.activeGameObject != null)
        {
            EditorUtility.SetDirty(Selection.activeGameObject);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void ClearAllMissingReferences()
    {
        Debug.Log("🧹 Clearing all missing references...");
        
        // Find all prefabs
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            
            if (prefab != null)
            {
                ClearMissingReferencesInPrefab(prefab, path);
            }
        }
        
        Debug.Log("✅ All missing references cleared");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void ClearMissingReferencesInPrefab(GameObject prefab, string path)
    {
        bool hasChanges = false;
        
        // Check all components
        Component[] components = prefab.GetComponentsInChildren<Component>(true);
        
        foreach (Component component in components)
        {
            if (component == null)
            {
                Debug.LogWarning($"❌ Missing component in prefab: {path}");
                continue;
            }

            SerializedObject serializedObject = new SerializedObject(component);
            SerializedProperty property = serializedObject.GetIterator();
            
            while (property.NextVisible(true))
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference)
                {
                    if (property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0)
                    {
                        Debug.Log($"🧹 Clearing missing reference in {path}: {component.GetType().Name}.{property.name}");
                        property.objectReferenceValue = null;
                        hasChanges = true;
                    }
                }
            }
            
            if (serializedObject.hasModifiedProperties)
            {
                serializedObject.ApplyModifiedProperties();
            }
        }
        
        if (hasChanges)
        {
            EditorUtility.SetDirty(prefab);
        }
    }
}
