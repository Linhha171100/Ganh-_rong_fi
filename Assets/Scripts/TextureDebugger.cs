using UnityEngine;

public class TextureDebugger : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== Texture Debugger Started ===");
        
        // Kiểm tra tất cả material trong scene
        Material[] allMaterials = Resources.FindObjectsOfTypeAll<Material>();
        Debug.Log($"Tìm thấy {allMaterials.Length} materials trong project");
        
        foreach (Material mat in allMaterials)
        {
            Debug.Log($"Material: {mat.name}, Shader: {mat.shader?.name}");
            
            // Kiểm tra các texture properties
            string[] propertyNames = mat.GetTexturePropertyNames();
            foreach (string propName in propertyNames)
            {
                Texture tex = mat.GetTexture(propName);
                if (tex != null)
                {
                    Debug.Log($"  Property: {propName}, Texture: {tex.name}, Type: {tex.GetType()}");
                }
            }
        }
        
        // Kiểm tra tất cả texture trong project
        Texture[] allTextures = Resources.FindObjectsOfTypeAll<Texture>();
        Debug.Log($"Tìm thấy {allTextures.Length} textures trong project");
        
        foreach (Texture tex in allTextures)
        {
            Debug.Log($"Texture: {tex.name}, Type: {tex.GetType()}, Width: {tex.width}, Height: {tex.height}");
        }
    }
} 