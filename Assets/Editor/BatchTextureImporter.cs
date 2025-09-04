using UnityEngine;
using UnityEditor;
using System.IO;

public class BatchTextureImporter : EditorWindow
{
    private string folderPath = "Assets"; // Mặc định ban đầu

    [MenuItem("Tools/Batch Convert Texture to Sprite")]
    public static void ShowWindow()
    {
        GetWindow<BatchTextureImporter>("Batch Texture Importer");
    }

    void OnGUI()
    {
        GUILayout.Label("🖼️ Chọn thư mục chứa ảnh cần chuyển", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        folderPath = EditorGUILayout.TextField("Đường dẫn:", folderPath);
        if (GUILayout.Button("Chọn...", GUILayout.Width(80)))
        {
            string selectedPath = EditorUtility.OpenFolderPanel("Chọn thư mục", "Assets", "");
            if (!string.IsNullOrEmpty(selectedPath))
            {
                // Chuyển đường dẫn tuyệt đối thành tương đối trong Assets
                if (selectedPath.StartsWith(Application.dataPath))
                {
                    folderPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        GUILayout.Space(10);
        if (GUILayout.Button("🚀 Chuyển Texture thành SpriteAuto"))
        {
            ConvertTextures(folderPath);
        }
    }

    void ConvertTextures(string path)
    {
        string[] texturePaths = Directory.GetFiles(path, "*.png", SearchOption.AllDirectories);

        int count = 0;
        foreach (string fullPath in texturePaths)
        {
            string assetPath = fullPath.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;

            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;

                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
                count++;
            }
        }

        Debug.Log($"✅ Đã xử lý {count} ảnh PNG trong thư mục: {path}");
    }
}
