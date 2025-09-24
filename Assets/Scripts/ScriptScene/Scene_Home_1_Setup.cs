using UnityEngine;

/// <summary>
/// Script thiết lập Scene_home_1 khi load
/// </summary>
public class Scene_Home_1_Setup : MonoBehaviour
{
    [Header("Spawn Point")]
    [SerializeField] private Transform playerSpawnPoint;
    
    [Header("Default Spawn Settings")]
    [SerializeField] private Vector3 defaultSpawnPosition = new Vector3(0, 0, 0);
    [SerializeField] private Vector3 defaultSpawnRotation = new Vector3(0, 0, 0);
    
    void Start()
    {
        SetupScene();
    }
    
    /// <summary>
    /// Thiết lập scene khi bắt đầu
    /// </summary>
    private void SetupScene()
    {
        Debug.Log("🏠 Thiết lập Scene_home_1...");
        
        // Tải lựa chọn nhân vật
        CharacterSpawner.LoadSelectedCharacter();
        
        // Thiết lập spawn point
        SetupSpawnPoint();
        
        // Tạo nhân vật nếu có lựa chọn
        CreateCharacterIfSelected();
    }
    
    /// <summary>
    /// Thiết lập điểm spawn
    /// </summary>
    private void SetupSpawnPoint()
    {
        Vector3 spawnPos = defaultSpawnPosition;
        Vector3 spawnRot = defaultSpawnRotation;
        
        // Nếu có spawn point được assign
        if (playerSpawnPoint != null)
        {
            spawnPos = playerSpawnPoint.position;
            spawnRot = playerSpawnPoint.eulerAngles;
            Debug.Log($"📍 Sử dụng spawn point: {spawnPos}");
        }
        else
        {
            // Tìm spawn point bằng tag
            GameObject spawnPointObj = GameObject.FindWithTag("PlayerSpawn");
            if (spawnPointObj != null)
            {
                spawnPos = spawnPointObj.transform.position;
                spawnRot = spawnPointObj.transform.eulerAngles;
                playerSpawnPoint = spawnPointObj.transform;
                Debug.Log($"📍 Tìm thấy spawn point bằng tag: {spawnPos}");
            }
            else
            {
                Debug.LogWarning("⚠️ Không tìm thấy spawn point, sử dụng vị trí mặc định");
            }
        }
        
        // Thiết lập cho CharacterSpawner
        if (CharacterSpawner.Instance != null)
        {
            CharacterSpawner.Instance.SetSpawnPoint(spawnPos, spawnRot);
        }
    }
    
    /// <summary>
    /// Tạo nhân vật nếu đã có lựa chọn
    /// </summary>
    private void CreateCharacterIfSelected()
    {
        if (!string.IsNullOrEmpty(CharacterSpawner.SelectedCharacterType))
        {
            Debug.Log($"👤 Tạo nhân vật {CharacterSpawner.SelectedCharacterType} trong Scene_home_1");
            
            if (CharacterSpawner.Instance != null)
            {
                CharacterSpawner.Instance.SpawnCharacterInCurrentScene();
            }
            else
            {
                Debug.LogError("❌ CharacterSpawner Instance không tồn tại!");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ Chưa có lựa chọn nhân vật");
        }
    }
    
    /// <summary>
    /// Test tạo nhân vật từ Inspector
    /// </summary>
    [ContextMenu("Test Spawn Girl")]
    public void TestSpawnGirl()
    {
        CharacterSpawner.SetSelectedCharacter("Girl");
        CreateCharacterIfSelected();
    }
    
    /// <summary>
    /// Test tạo nhân vật Nam từ Inspector
    /// </summary>
    [ContextMenu("Test Spawn Boy")]
    public void TestSpawnBoy()
    {
        CharacterSpawner.SetSelectedCharacter("Boy");
        CreateCharacterIfSelected();
    }
    
    /// <summary>
    /// Xóa nhân vật hiện tại
    /// </summary>
    [ContextMenu("Clear Character")]
    public void ClearCharacter()
    {
        CharacterSpawner.ClearCharacterData();
    }
}