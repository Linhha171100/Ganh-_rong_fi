using UnityEngine;

/// <summary>
/// Spawn mô hình 3D của gánh rong (CartItems.prefab) tại Point_Spawner_cart
/// mỗi khi một gánh rong được đặt xuống.
/// </summary>
public class CartPlacedPreviewSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("Vị trí spawn mô hình 3D – kéo Point_Spawner_cart vào đây")]
    public Transform spawnPoint;

    [Tooltip("Tắt toàn bộ script trên prefab preview để tránh chạy logic gameplay")]
    public bool disableScriptsOnPreview = true;

    [Tooltip("Tắt collider trên prefab preview")]
    public bool disableCollidersOnPreview = true;

    [Tooltip("Giữ nguyên scale gốc của prefab (true) hay dùng scale của spawnPoint (false)")]
    public bool keepOriginalScale = true;

    private GameObject currentPreview;

    /// <summary>
    /// Được gọi khi một gánh rong (CartItems) được đặt xuống.
    /// </summary>
    public void SpawnPreview(CartItems cartItem)
    {
        if (cartItem == null || cartItem.prefab == null)
        {
            Debug.LogWarning("[CartPlacedPreviewSpawner] CartItems hoặc prefab bị null, không thể spawn preview.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("[CartPlacedPreviewSpawner] spawnPoint chưa được gán (Point_Spawner_cart).");
            return;
        }

        ClearPreview();

        currentPreview = Instantiate(cartItem.prefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);
        if (!keepOriginalScale)
        {
            currentPreview.transform.localScale = Vector3.one;
        }

        PreparePreviewInstance(currentPreview);
    }

    /// <summary>
    /// Xóa preview hiện tại (dùng khi đổi gánh rong hoặc đóng scene inventory).
    /// </summary>
    public void ClearPreview()
    {
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }
    }

    private void PreparePreviewInstance(GameObject preview)
    {
        if (disableScriptsOnPreview)
        {
            foreach (var behaviour in preview.GetComponentsInChildren<MonoBehaviour>())
            {
                behaviour.enabled = false;
            }
        }

        if (disableCollidersOnPreview)
        {
            foreach (var collider in preview.GetComponentsInChildren<Collider>())
            {
                collider.enabled = false;
            }
        }

        foreach (var rb in preview.GetComponentsInChildren<Rigidbody>())
        {
            Destroy(rb);
        }
    }
}


