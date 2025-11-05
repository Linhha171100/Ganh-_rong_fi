#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Fusion;
using System.IO;

namespace FusionFix
{
    public class FusionConfigFixer : MonoBehaviour
    {
        [MenuItem("Fusion/Fix NetworkProjectConfig")]
        public static void FixNetworkProjectConfig()
        {
            Debug.Log("Attempting to fix NetworkProjectConfig...");
            
            // Force reimport of the .fusion file
            string fusionPath = "Assets/Photon/Fusion/Resources/NetworkProjectConfig.fusion";
            AssetDatabase.ImportAsset(fusionPath, ImportAssetOptions.ForceUpdate);
            
            // Check if the asset was created
            var configAsset = Resources.Load<NetworkProjectConfigAsset>("NetworkProjectConfig");
            if (configAsset != null)
            {
                Debug.Log("NetworkProjectConfig asset found and loaded successfully!");
            }
            else
            {
                Debug.LogError("NetworkProjectConfig asset still not found. Please check Fusion installation.");
                Debug.Log("Try using 'Fusion/Create NetworkProjectConfig Asset' menu option instead.");
            }
        }
        
        [MenuItem("Fusion/Check Fusion Installation")]
        public static void CheckFusionInstallation()
        {
            Debug.Log("Checking Fusion installation...");
            
            // Check if Fusion assemblies are loaded
            var fusionAssembly = System.Reflection.Assembly.GetAssembly(typeof(NetworkProjectConfig));
            if (fusionAssembly != null)
            {
                Debug.Log($"Fusion assembly loaded: {fusionAssembly.FullName}");
            }
            else
            {
                Debug.LogError("Fusion assembly not found!");
            }
            
            // Check if the .fusion file exists
            string fusionPath = "Assets/Photon/Fusion/Resources/NetworkProjectConfig.fusion";
            if (File.Exists(fusionPath))
            {
                Debug.Log("NetworkProjectConfig.fusion file exists");
            }
            else
            {
                Debug.LogError("NetworkProjectConfig.fusion file not found!");
            }
            
            // Check if the asset exists in Resources
            var configAsset = Resources.Load<NetworkProjectConfigAsset>("NetworkProjectConfig");
            if (configAsset != null)
            {
                Debug.Log("NetworkProjectConfig asset found in Resources!");
            }
            else
            {
                Debug.LogWarning("NetworkProjectConfig asset not found in Resources. This is likely the cause of your error.");
            }
        }
    }
}
#endif
