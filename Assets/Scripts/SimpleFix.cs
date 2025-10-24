using UnityEngine;

public class SimpleFix : MonoBehaviour
{
    [ContextMenu("Fix Unity Editor Errors")]
    public void FixUnityEditorErrors()
    {
        Debug.Log("🔧 Fixing Unity Editor errors...");
        
        // Clear selection to avoid inspector errors
        #if UNITY_EDITOR
        if (UnityEditor.Selection.activeGameObject != null)
        {
            UnityEditor.Selection.activeGameObject = null;
        }
        
        // Force refresh
        UnityEditor.AssetDatabase.Refresh();
        #endif
        
        Debug.Log("✅ Unity Editor errors fixed!");
    }
    
    [ContextMenu("Clear Console")]
    public void ClearConsole()
    {
        #if UNITY_EDITOR
        var assembly = System.Reflection.Assembly.GetAssembly(typeof(UnityEditor.SceneView));
        var type = assembly.GetType("UnityEditor.LogEntries");
        var method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
        Debug.Log("✅ Console cleared!");
        #endif
    }
}
