using System.Collections;
using UnityEngine;

public class NPC_SIRO : MonoBehaviour
{
    [Header("Canvas Mask Control")]
    [SerializeField] public  GameObject canvasMask; // CanvasMask GameObject cần ẩn/hiện
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Ẩn CanvasMask ngay khi bắt đầu
        if (canvasMask != null)
        {
            canvasMask.SetActive(false);
            Debug.Log("[NPC_SIRO] ✓ Đã ẩn CanvasMask ban đầu");
        }
        else
        {
            Debug.LogWarning("[NPC_SIRO] ⚠️ CanvasMask chưa được gán!");
        }
        
        // Hiển thị CanvasMask sau 11 giây
        StartCoroutine(ShowCanvasMaskAfter11s());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    #region Canvas Mask Control
    System.Collections.IEnumerator ShowCanvasMaskAfter11s()
    {
        Debug.Log("[NPC_SIRO] 🕐 Chờ 11 giây để hiển thị CanvasMask...");
        
        // Chờ 11 giây
        yield return new WaitForSeconds(11f);
        
        // Hiển thị CanvasMask
        if (canvasMask != null)
        {
            canvasMask.SetActive(true);
            Debug.Log("[NPC_SIRO] ✓ Đã hiển thị CanvasMask sau 11 giây");
        }
        else
        {
            Debug.LogWarning("[NPC_SIRO] ⚠️ CanvasMask không tồn tại để hiển thị!");
        }
    }
    
    // Public method để ẩn/hiện CanvasMask từ bên ngoài
    public void ShowCanvasMask()
    {
        if (canvasMask != null)
        {
            canvasMask.SetActive(true);
            Debug.Log("[NPC_SIRO] ✓ Hiển thị CanvasMask (manual)");
        }
    }
    
    public void HideCanvasMask()
    {
        if (canvasMask != null)
        {
            canvasMask.SetActive(false);
            Debug.Log("[NPC_SIRO] ✓ Ẩn CanvasMask (manual)");
        }
    }
    
    // Test methods
    [ContextMenu("Test Show CanvasMask")]
    void TestShowCanvasMask()
    {
        Debug.Log("[NPC_SIRO] Testing CanvasMask after 11 seconds...");
        StartCoroutine(ShowCanvasMaskAfter11s());
    }
    
    [ContextMenu("Toggle CanvasMask")]
    void TestToggleCanvasMask()
    {
        if (canvasMask != null)
        {
            bool isActive = canvasMask.activeSelf;
            canvasMask.SetActive(!isActive);
            Debug.Log($"[NPC_SIRO] ✓ CanvasMask toggled to: {!isActive}");
        }
    }
    #endregion
}
