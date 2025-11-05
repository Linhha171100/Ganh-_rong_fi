#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Fusion;
using System.IO;

namespace FusionFix
{
    public class NetworkProjectConfigAssetCreator : MonoBehaviour
    {
        [MenuItem("Fusion/Create NetworkProjectConfig Asset")]
        public static void CreateNetworkProjectConfigAsset()
        {
            Debug.Log("Creating NetworkProjectConfig asset...");
            
            // Create the asset
            var configAsset = ScriptableObject.CreateInstance<NetworkProjectConfigAsset>();
            
            // Load the config from the .fusion file
            string fusionPath = "Assets/Photon/Fusion/Resources/NetworkProjectConfig.fusion";
            if (File.Exists(fusionPath))
            {
                try
                {
                    // Load the config manually by reading and parsing the JSON
                    var config = new NetworkProjectConfig();
                    string json = File.ReadAllText(fusionPath);
                    EditorJsonUtility.FromJsonOverwrite(json, config);
                    configAsset.Config = config;
                    Debug.Log("Config loaded from .fusion file successfully");
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Failed to load config from .fusion file: {ex.Message}");
                    return;
                }
            }
            else
            {
                Debug.LogError("NetworkProjectConfig.fusion file not found!");
                return;
            }
            
            // Save the asset
            string assetPath = "Assets/Resources/NetworkProjectConfig.asset";
            AssetDatabase.CreateAsset(configAsset, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            Debug.Log($"NetworkProjectConfig asset created at: {assetPath}");
        }
    }
}
#endif
