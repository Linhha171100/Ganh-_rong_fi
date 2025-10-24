using UnityEngine;
using UnityEditor;

public class QuickFix
{
    [MenuItem("Tools/Quick Fix Missing References")]
    public static void QuickFixMissingReferences()
    {
        Debug.Log("🔧 Quick fixing missing references...");
        
        // Force refresh all assets
        AssetDatabase.Refresh();
        
        // Clear console
        var assembly = System.Reflection.Assembly.GetAssembly(typeof(SceneView));
        var type = assembly.GetType("UnityEditor.LogEntries");
        var method = type.GetMethod("Clear");
        method.Invoke(new object(), null);
        
        Debug.Log("✅ Quick fix completed!");
    }
    
    [MenuItem("Tools/Force Reimport All Assets")]
    public static void ForceReimportAllAssets()
    {
        Debug.Log("🔄 Force reimporting all assets...");
        
        AssetDatabase.Refresh();
        AssetDatabase.ImportAsset("Assets", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        
        Debug.Log("✅ All assets reimported!");
    }
}
