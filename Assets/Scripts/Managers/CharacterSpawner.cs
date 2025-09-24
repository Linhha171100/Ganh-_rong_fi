using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý việc tạo và spawn nhân vật (tránh conflict với CharacterManager có sẵn)
/// </summary>
public class CharacterSpawner : MonoBehaviour
{
    [Header("Character Prefabs")]
    [SerializeField] private GameObject playerGirlPrefab;
    [SerializeField] private GameObject playerBoyPrefab;
    
    [Header("Spawn Settings")]
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;
    [SerializeField] private Vector3 spawnRotation = Vector3.zero;
    
    // Singleton Pattern
    public static CharacterSpawner Instance { get; private set; }
    
    // Character Data
    public static string SelectedCharacterType { get; private set; } = "";
    public static GameObject CurrentCharacter { get; private set; }
    
    void Awake()
    {
        // Singleton setup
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
    
    /// <summary>
    /// Lưu lựa chọn nhân vật
    /// </summary>
    /// <param name="characterType">"Girl" hoặc "Boy"</param>
    public static void SetSelectedCharacter(string characterType)
    {
        SelectedCharacterType = characterType;
        PlayerPrefs.SetString("SelectedCharacter", characterType);
        PlayerPrefs.Save();
        
        Debug.Log($"✅ Đã lưu lựa chọn nhân vật: {characterType}");
    }
    
    /// <summary>
    /// Tải lựa chọn nhân vật từ PlayerPrefs
    /// </summary>
    public static void LoadSelectedCharacter()
    {
        SelectedCharacterType = PlayerPrefs.GetString("SelectedCharacter", "");
        Debug.Log($"📖 Đã tải lựa chọn nhân vật: {SelectedCharacterType}");
    }
    
    /// <summary>
    /// Tạo nhân vật trong scene hiện tại
    /// </summary>
    public void SpawnCharacterInCurrentScene()
    {
        if (string.IsNullOrEmpty(SelectedCharacterType))
        {
            Debug.LogError("❌ Chưa chọn nhân vật!");
            return;
        }
        
        // Xóa nhân vật cũ nếu có
        if (CurrentCharacter != null)
        {
            Destroy(CurrentCharacter);
        }
        
        GameObject prefabToSpawn = null;
        
        switch (SelectedCharacterType)
        {
            case "Girl":
                prefabToSpawn = playerGirlPrefab;
                break;
            case "Boy":
                prefabToSpawn = playerBoyPrefab;
                break;
            default:
                Debug.LogError($"❌ Loại nhân vật không hợp lệ: {SelectedCharacterType}");
                return;
        }
        
        if (prefabToSpawn == null)
        {
            Debug.LogError($"❌ Prefab cho {SelectedCharacterType} chưa được assign!");
            return;
        }
        
        // Tạo nhân vật
        Vector3 worldSpawnPosition = spawnPosition;
        Quaternion worldSpawnRotation = Quaternion.Euler(spawnRotation);
        
        CurrentCharacter = Instantiate(prefabToSpawn, worldSpawnPosition, worldSpawnRotation);
        CurrentCharacter.name = $"Player_{SelectedCharacterType}";
        
        Debug.Log($"✅ Đã tạo nhân vật {SelectedCharacterType} tại vị trí {worldSpawnPosition}");
    }
    
    /// <summary>
    /// Chuyển scene và tạo nhân vật
    /// </summary>
    /// <param name="sceneName">Tên scene cần chuyển đến</param>
    public static void LoadSceneWithCharacter(string sceneName)
    {
        if (string.IsNullOrEmpty(SelectedCharacterType))
        {
            Debug.LogError("❌ Chưa chọn nhân vật!");
            return;
        }
        
        Debug.Log($"🚀 Chuyển đến scene {sceneName} với nhân vật {SelectedCharacterType}");
        SceneManager.LoadScene(sceneName);
    }
    
    /// <summary>
    /// Được gọi khi scene mới load xong
    /// </summary>
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Nếu là Scene_home_1 và đã có lựa chọn nhân vật
        if (scene.name == "Scene_home_1" && !string.IsNullOrEmpty(SelectedCharacterType))
        {
            // Tìm spawn point trong scene mới
            GameObject spawnPoint = GameObject.FindWithTag("PlayerSpawn");
            if (spawnPoint != null)
            {
                spawnPosition = spawnPoint.transform.position;
                spawnRotation = spawnPoint.transform.eulerAngles;
            }
            
            // Tạo nhân vật
            SpawnCharacterInCurrentScene();
        }
    }
    
    /// <summary>
    /// Thiết lập vị trí spawn
    /// </summary>
    public void SetSpawnPoint(Vector3 position, Vector3 rotation)
    {
        spawnPosition = position;
        spawnRotation = rotation;
    }
    
    /// <summary>
    /// Reset dữ liệu nhân vật
    /// </summary>
    public static void ClearCharacterData()
    {
        SelectedCharacterType = "";
        PlayerPrefs.DeleteKey("SelectedCharacter");
        
        if (CurrentCharacter != null)
        {
            Destroy(CurrentCharacter);
            CurrentCharacter = null;
        }
        
        Debug.Log("🗑️ Đã xóa dữ liệu nhân vật");
    }
}