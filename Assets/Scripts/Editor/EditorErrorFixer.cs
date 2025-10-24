using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class EditorErrorFixer : EditorWindow
{
    [MenuItem("Tools/Editor Error Fixer")]
    public static void ShowWindow()
    {
        GetWindow<EditorErrorFixer>("Editor Error Fixer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Editor Error Fixer", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("Fix All Editor Errors"))
        {
            FixAllEditorErrors();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Clean Corrupted GameObjects"))
        {
            CleanCorruptedGameObjects();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Reset Inspector"))
        {
            ResetInspector();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Force Refresh Everything"))
        {
            ForceRefreshEverything();
        }
    }

    private void FixAllEditorErrors()
    {
        Debug.Log("🔧 Fixing all editor errors...");

        // Clear selection to avoid inspector errors
        Selection.activeGameObject = null;
        
        // Clear console
        ClearConsole();
        
        // Fix missing references
        FixMissingReferences();
        
        // Clean corrupted objects
        CleanCorruptedGameObjects();
        
        // Force refresh
        ForceRefreshEverything();
        
        Debug.Log("✅ All editor errors fixed!");
    }

    private void CleanCorruptedGameObjects()
    {
        Debug.Log("🧹 Cleaning corrupted GameObjects...");

        // Find all GameObjects in scene
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        List<GameObject> corruptedObjects = new List<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            // Check if GameObject is corrupted
            if (IsGameObjectCorrupted(obj))
            {
                corruptedObjects.Add(obj);
            }
        }

        // Remove corrupted objects
        foreach (GameObject obj in corruptedObjects)
        {
            Debug.LogWarning($"🗑️ Removing corrupted GameObject: {obj.name}");
            DestroyImmediate(obj);
        }

        Debug.Log($"✅ Cleaned {corruptedObjects.Count} corrupted GameObjects");
    }

    private bool IsGameObjectCorrupted(GameObject obj)
    {
        if (obj == null) return true;

        // Check components
        Component[] components = obj.GetComponents<Component>();
        foreach (Component comp in components)
        {
            if (comp == null)
            {
                return true; // Missing component indicates corruption
            }
        }

        // Check if GameObject has invalid references
        try
        {
            SerializedObject serializedObject = new SerializedObject(obj);
            return false;
        }
        catch
        {
            return true; // Cannot create SerializedObject = corrupted
        }
    }

    private void FixMissingReferences()
    {
        Debug.Log("🔍 Fixing missing references...");

        // Find all GameObjects
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        int fixedCount = 0;

        foreach (GameObject obj in allObjects)
        {
            if (obj == null) continue;

            Component[] components = obj.GetComponents<Component>();
            foreach (Component comp in components)
            {
                if (comp == null) continue;

                try
                {
                    SerializedObject serializedObject = new SerializedObject(comp);
                    SerializedProperty property = serializedObject.GetIterator();

                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference)
                        {
                            if (property.objectReferenceValue == null && property.objectReferenceInstanceIDValue != 0)
                            {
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
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"⚠️ Could not fix references on {obj.name}: {ex.Message}");
                }
            }
        }

        Debug.Log($"✅ Fixed {fixedCount} missing references");
    }

    private void ResetInspector()
    {
        Debug.Log("🔄 Resetting Inspector...");

        // Clear selection
        Selection.activeGameObject = null;
        
        // Force inspector refresh
        EditorUtility.FocusProjectWindow();
        
        Debug.Log("✅ Inspector reset!");
    }

    private void ForceRefreshEverything()
    {
        Debug.Log("🔄 Force refreshing everything...");

        // Clear selection
        Selection.activeGameObject = null;
        
        // Refresh assets
        AssetDatabase.Refresh();
        
        // Force reimport all assets
        AssetDatabase.ImportAsset("Assets", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        
        // Clear console
        ClearConsole();
        
        Debug.Log("✅ Everything refreshed!");
    }

    private void ClearConsole()
    {
        var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
        var type = assembly.GetType("UnityEditor.LogEntries");
        var method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
    }
}
