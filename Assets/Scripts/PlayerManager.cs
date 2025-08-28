using UnityEngine;

/// <summary>
/// Quản lý player trong game, đặc biệt là local player
/// </summary>
public class PlayerManager : MonoBehaviour
{
    [Header("Singleton")]
    public static PlayerManager Instance { get; private set; }
    
    [Header("Player References")]
    [Tooltip("Local player của client này")]
    public GameObject localPlayer;
    
    [Tooltip("Tất cả player trong scene")]
    public GameObject[] allPlayers;
    
    [Header("Settings")]
    [Tooltip("Tự động tìm local player khi start")]
    public bool autoFindLocalPlayer = true;
    
    [Tooltip("Tag của player")]
    public string playerTag = "Player";
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (autoFindLocalPlayer)
        {
            FindLocalPlayer();
        }
        
        // Tìm tất cả player
        FindAllPlayers();
    }
    
    /// <summary>
    /// Tìm local player
    /// </summary>
    public void FindLocalPlayer()
    {
        // Phương pháp 1: Kiểm tra LocalPlayer component
        LocalPlayer[] localPlayers = FindObjectsOfType<LocalPlayer>();
        if (localPlayers.Length > 0)
        {
            localPlayer = localPlayers[0].gameObject;
            Debug.Log($"PlayerManager: Đã tìm thấy local player: {localPlayer.name}");
            return;
        }
        
        // Phương pháp 2: Kiểm tra tên đặc biệt
        GameObject foundPlayer = GameObject.Find("LocalPlayer");
        if (foundPlayer != null)
        {
            localPlayer = foundPlayer;
            Debug.Log($"PlayerManager: Đã tìm thấy local player theo tên: {localPlayer.name}");
            return;
        }
        
        // Phương pháp 3: Kiểm tra PlayerPrefs
        string playerName = PlayerPrefs.GetString("LocalPlayerName", "");
        if (!string.IsNullOrEmpty(playerName))
        {
            GameObject playerObj = GameObject.Find(playerName);
            if (playerObj != null)
            {
                localPlayer = playerObj;
                Debug.Log($"PlayerManager: Đã tìm thấy local player theo PlayerPrefs: {localPlayer.name}");
                return;
            }
        }
        
        // Phương pháp 4: Fallback - player đầu tiên
        GameObject[] players = GameObject.FindGameObjectsWithTag(playerTag);
        if (players.Length > 0)
        {
            localPlayer = players[0];
            Debug.Log($"PlayerManager: Sử dụng fallback - player đầu tiên: {localPlayer.name}");
        }
        else
        {
            Debug.LogWarning("PlayerManager: Không tìm thấy player nào!");
        }
    }
    
    /// <summary>
    /// Tìm tất cả player trong scene
    /// </summary>
    public void FindAllPlayers()
    {
        allPlayers = GameObject.FindGameObjectsWithTag(playerTag);
        Debug.Log($"PlayerManager: Đã tìm thấy {allPlayers.Length} player");
    }
    
    /// <summary>
    /// Set local player thủ công
    /// </summary>
    public void SetLocalPlayer(GameObject player)
    {
        localPlayer = player;
        Debug.Log($"PlayerManager: Đã set local player: {player.name}");
    }
    
    /// <summary>
    /// Lấy local player
    /// </summary>
    public GameObject GetLocalPlayer()
    {
        if (localPlayer == null)
        {
            FindLocalPlayer();
        }
        return localPlayer;
    }
    
    /// <summary>
    /// Kiểm tra xem một player có phải là local player không
    /// </summary>
    public bool IsLocalPlayer(GameObject player)
    {
        return localPlayer == player;
    }
    
    /// <summary>
    /// Tìm player theo ID
    /// </summary>
    public GameObject FindPlayerById(int id)
    {
        foreach (GameObject player in allPlayers)
        {
            LocalPlayer localPlayerComp = player.GetComponent<LocalPlayer>();
            if (localPlayerComp != null && localPlayerComp.localPlayerID == id)
            {
                return player;
            }
        }
        return null;
    }
}
