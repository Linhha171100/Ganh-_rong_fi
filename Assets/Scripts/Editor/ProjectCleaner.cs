using UnityEngine;
using UnityEditor;
using System.IO;

public class ProjectCleaner
{
    [MenuItem("Tools/Clean Project for Build")]
    public static void CleanProjectForBuild()
    {
        Debug.Log("🧹 Cleaning project for build...");
        
        // Clear selection
        Selection.activeGameObject = null;
        
        // Clear console
        ClearConsole();
        
        // Remove temporary files
        RemoveTempFiles();
        
        // Refresh assets
        AssetDatabase.Refresh();
        
        Debug.Log("✅ Project cleaned for build!");
    }
    
    [MenuItem("Tools/Remove Temp Files")]
    public static void RemoveTempFiles()
    {
        Debug.Log("🗑️ Removing temporary files...");
        
        // Remove .tmp files
        string[] tmpFiles = Directory.GetFiles(Application.dataPath, "*.tmp", SearchOption.AllDirectories);
        foreach (string file in tmpFiles)
        {
            File.Delete(file);
            Debug.Log($"Deleted: {file}");
        }
        
        // Remove .log files
        string[] logFiles = Directory.GetFiles(Application.dataPath, "*.log", SearchOption.AllDirectories);
        foreach (string file in logFiles)
        {
            File.Delete(file);
            Debug.Log($"Deleted: {file}");
        }
        
        Debug.Log($"✅ Removed {tmpFiles.Length + logFiles.Length} temporary files");
    }
    
    private static void ClearConsole()
    {
        var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
        var type = assembly.GetType("UnityEditor.LogEntries");
        var method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
    }
}
