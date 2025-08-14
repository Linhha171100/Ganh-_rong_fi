using UnityEngine;

/// <summary>
/// View quản lý việc hiển thị preview vật phẩm và thay đổi màu sắc.
/// </summary>
public class InventoryView
{
    GameObject previewObject;

    /// <summary>
    /// Tạo preview từ prefab và đặt độ trong suốt.
    /// </summary>
    public GameObject CreatePreview(GameObject prefab)
    {
        if (previewObject != null)
            Object.Destroy(previewObject);

        previewObject = Object.Instantiate(prefab);
        previewObject.GetComponent<Collider>().enabled = false;
        SetTransparent(previewObject, 0.5f);
        return previewObject;
    }

    /// <summary>
    /// Xoá preview hiện tại.
    /// </summary>
    public void DestroyPreview()
    {
        if (previewObject != null)
            Object.Destroy(previewObject);
    }

    /// <summary>
    /// Cập nhật vị trí preview.
    /// </summary>
    public void UpdatePreviewPosition(Vector3 position)
    {
        if (previewObject != null)
            previewObject.transform.position = position;
    }

    /// <summary>
    /// Thay đổi màu của preview (xanh - hợp lệ, đỏ - không hợp lệ).
    /// </summary>
    public void UpdatePreviewColor(Color color, float alpha)
    {
        if (previewObject == null) return;
        foreach (Renderer rend in previewObject.GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                mat.shader = Shader.Find("Transparent/Diffuse");
                Color c = color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }

    /// <summary>
    /// Cài đặt độ trong suốt cho toàn bộ vật thể.
    /// </summary>
    void SetTransparent(GameObject obj, float alpha)
    {
        foreach (Renderer rend in obj.GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                mat.shader = Shader.Find("Transparent/Diffuse");
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }
}
