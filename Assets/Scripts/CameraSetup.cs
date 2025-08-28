using UnityEngine;

/// <summary>
/// Script tự động setup camera cho multiplayer
/// Tự động tìm và gán local player cho CameraController
/// </summary>
public class CameraSetup : MonoBehaviour
{
    [Tooltip("Camera controller cần được setup")]
    public CameraController cameraController;
    
    [Tooltip("Tag của player (mặc định: Player)")]
    public string playerTag = "Player";
    
    [Tooltip("Tự động tìm camera controller nếu không được gán")]
    public bool autoFindCameraController = true;
    
    [Tooltip("Delay trước khi tìm player (để đảm bảo tất cả player đã spawn)")]
    public float delayBeforeSetup = 0.1f;
    
    void Start()
    {
        // Tự động tìm camera controller nếu cần
        if (cameraController == null && autoFindCameraController)
        {
            cameraController = FindObjectOfType<CameraController>();
        }
        
        if (cameraController != null)
        {
            // Đợi một chút để đảm bảo tất cả player đã spawn
            StartCoroutine(SetupCameraAfterDelay());
        }
        else
        {
            Debug.LogError("CameraSetup: Không tìm thấy CameraController!");
        }
    }
    
    System.Collections.IEnumerator SetupCameraAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeSetup);
        
        // Tìm local player
        GameObject localPlayer = FindLocalPlayer();
        if (localPlayer != null)
        {
            cameraController.targetPlayer = localPlayer.transform;
            Debug.Log($"CameraSetup: Đã gán camera cho player: {localPlayer.name}");
        }
        else
        {
            Debug.LogWarning("CameraSetup: Không tìm thấy local player!");
        }
    }
    
    GameObject FindLocalPlayer()
    {
        // Phương pháp 1: Tìm player có component đặc biệt (ví dụ: LocalPlayer component)
        LocalPlayer[] localPlayers = FindObjectsOfType<LocalPlayer>();
        if (localPlayers.Length > 0)
        {
            return localPlayers[0].gameObject;
        }
        
        // Phương pháp 2: Tìm player theo tên (ví dụ: "LocalPlayer", "MyPlayer")
        GameObject localPlayer = GameObject.Find("LocalPlayer");
        if (localPlayer != null)
        {
            return localPlayer;
        }
        
        localPlayer = GameObject.Find("MyPlayer");
        if (localPlayer != null)
        {
            return localPlayer;
        }
        
        // Phương pháp 3: Kiểm tra PlayerPrefs hoặc static variable
        if (PlayerManager.Instance != null && PlayerManager.Instance.localPlayer != null)
        {
            return PlayerManager.Instance.localPlayer;
        }
        
        // Phương pháp 4: Fallback - sử dụng player đầu tiên tìm thấy
        GameObject[] allPlayers = GameObject.FindGameObjectsWithTag(playerTag);
        if (allPlayers.Length > 0)
        {
            Debug.Log($"CameraSetup: Sử dụng fallback - player đầu tiên: {allPlayers[0].name}");
            return allPlayers[0];
        }
        
        return null;
    }
    
    // Phương thức public để setup thủ công
    public void SetupCameraManually()
    {
        if (cameraController != null)
        {
            GameObject localPlayer = FindLocalPlayer();
            if (localPlayer != null)
            {
                cameraController.targetPlayer = localPlayer.transform;
                Debug.Log($"CameraSetup: Đã gán camera thủ công cho player: {localPlayer.name}");
            }
        }
    }
}

/// <summary>
/// Component đánh dấu player local (bạn có thể thêm vào player prefab)
/// </summary>
public class LocalPlayer : MonoBehaviour
{
    [Tooltip("ID của player local")]
    public int localPlayerID = 0;
    
    void Start()
    {
        // Có thể thêm logic khác ở đây
    }
}
