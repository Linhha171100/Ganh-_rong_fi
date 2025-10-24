using UnityEngine;

[CreateAssetMenu(menuName = "Game/Materials/CartPreviewMaterial")]
public class CartPreviewMaterial : ScriptableObject
{
    [Header("Preview Material Settings")]
    public Material previewMaterial;
    
    [Header("Preview Colors")]
    public Color validPlacementColor = new Color(0, 1, 0, 0.5f); // Xanh lá trong suốt
    public Color invalidPlacementColor = new Color(1, 0, 0, 0.5f); // Đỏ trong suốt
    
    void OnEnable()
    {
        // Tạo material preview nếu chưa có
        if (previewMaterial == null)
        {
            CreateDefaultPreviewMaterial();
        }
    }
    
    void CreateDefaultPreviewMaterial()
    {
        // Tạo material đơn giản cho preview
        previewMaterial = new Material(Shader.Find("Standard"));
        previewMaterial.SetFloat("_Mode", 3); // Transparent mode
        previewMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        previewMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        previewMaterial.SetInt("_ZWrite", 0);
        previewMaterial.DisableKeyword("_ALPHATEST_ON");
        previewMaterial.EnableKeyword("_ALPHABLEND_ON");
        previewMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        previewMaterial.renderQueue = 3000;
        
        // Đặt màu mặc định
        previewMaterial.color = validPlacementColor;
    }
}
