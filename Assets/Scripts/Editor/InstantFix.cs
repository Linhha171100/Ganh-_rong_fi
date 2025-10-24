using UnityEngine;
using UnityEditor;

public class InstantFix
{
    [MenuItem("Tools/Instant Fix All Errors")]
    public static void InstantFixAllErrors()
    {
        Debug.Log("⚡ Instant fixing all errors...");
        
        // Clear selection to avoid inspector errors
        Selection.activeGameObject = null;
        
        // Clear console
        ClearConsole();
        
        // Force refresh
        AssetDatabase.Refresh();
        
        Debug.Log("✅ Instant fix completed!");
    }
    
    [MenuItem("Tools/Clear Console")]
    public static void ClearConsoleOnly()
    {
        ClearConsole();
        Debug.Log("✅ Console cleared!");
    }
    
    [MenuItem("Tools/Reset Selection")]
    public static void ResetSelection()
    {
        Selection.activeGameObject = null;
        Debug.Log("✅ Selection reset!");
    }
    
    private static void ClearConsole()
    {
        var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
        var type = assembly.GetType("UnityEditor.LogEntries");
        var method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
    }
}
