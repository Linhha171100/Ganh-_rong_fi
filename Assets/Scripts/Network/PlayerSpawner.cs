using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private bool destroyOnSpawn = true;
    
    [Header("Spawn Options")]
    [SerializeField] private bool randomSpawn = true;
    [SerializeField] private int defaultSpawnIndex = 0;
    
    private GameObject spawnedPlayer;
    
    void Start()
    {
        if (spawnOnStart)
        {
            SpawnPlayer();
        }
    }
    
    /// <summary>
    /// Spawn player at spawn point
    /// </summary>
    public void SpawnPlayer()
    {
        if (playerPrefab == null)
        {
            Debug.LogError("Player Prefab is not assigned!");
            return;
        }
        
        // Find spawn point
        Transform spawnPoint = GetSpawnPoint();
        if (spawnPoint == null)
        {
            Debug.LogWarning("No spawn point found, spawning at origin");
            spawnPoint = transform;
        }
        
        // Spawn player
        spawnedPlayer = Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
        
        // Setup camera if needed
        SetupPlayerCamera();
        
        Debug.Log($"Player spawned at {spawnPoint.position}");
        
        // Destroy spawner if needed
        if (destroyOnSpawn)
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Get spawn point based on settings
    /// </summary>
    private Transform GetSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            return null;
        }
        
        if (randomSpawn)
        {
            return spawnPoints[Random.Range(0, spawnPoints.Length)];
        }
        else
        {
            int index = Mathf.Clamp(defaultSpawnIndex, 0, spawnPoints.Length - 1);
            return spawnPoints[index];
        }
    }
    
    /// <summary>
    /// Setup player camera
    /// </summary>
    private void SetupPlayerCamera()
    {
        if (spawnedPlayer == null) return;
        
        // Find camera in player
        Camera playerCamera = spawnedPlayer.GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            // Disable other cameras
            Camera[] allCameras = FindObjectsOfType<Camera>();
            foreach (Camera cam in allCameras)
            {
                if (cam != playerCamera)
                {
                    cam.enabled = false;
                }
            }
            
            // Set as main camera
            playerCamera.tag = "MainCamera";
            Debug.Log("Player camera activated");
        }
    }
    
    /// <summary>
    /// Get spawned player reference
    /// </summary>
    public GameObject GetSpawnedPlayer()
    {
        return spawnedPlayer;
    }
    
    /// <summary>
    /// Respawn player at new position
    /// </summary>
    public void RespawnPlayer(Vector3 newPosition)
    {
        if (spawnedPlayer != null)
        {
            spawnedPlayer.transform.position = newPosition;
            Debug.Log($"Player respawned at {newPosition}");
        }
    }
    
    /// <summary>
    /// Destroy current player
    /// </summary>
    public void DestroyPlayer()
    {
        if (spawnedPlayer != null)
        {
            Destroy(spawnedPlayer);
            spawnedPlayer = null;
            Debug.Log("Player destroyed");
        }
    }
    
    /// <summary>
    /// Add spawn point at runtime
    /// </summary>
    public void AddSpawnPoint(Transform newSpawnPoint)
    {
        if (spawnPoints == null)
        {
            spawnPoints = new Transform[0];
        }
        
        var newSpawnPoints = new Transform[spawnPoints.Length + 1];
        spawnPoints.CopyTo(newSpawnPoints, 0);
        newSpawnPoints[spawnPoints.Length] = newSpawnPoint;
        spawnPoints = newSpawnPoints;
        
        Debug.Log($"Added spawn point: {newSpawnPoint.name}");
    }
    
    /// <summary>
    /// Remove spawn point
    /// </summary>
    public void RemoveSpawnPoint(Transform spawnPointToRemove)
    {
        if (spawnPoints == null) return;
        
        var newSpawnPoints = new System.Collections.Generic.List<Transform>(spawnPoints);
        if (newSpawnPoints.Remove(spawnPointToRemove))
        {
            spawnPoints = newSpawnPoints.ToArray();
            Debug.Log($"Removed spawn point: {spawnPointToRemove.name}");
        }
    }
    
    /// <summary>
    /// Get spawn point count
    /// </summary>
    public int GetSpawnPointCount()
    {
        return spawnPoints != null ? spawnPoints.Length : 0;
    }
    
    /// <summary>
    /// Draw spawn points in scene view
    /// </summary>
    void OnDrawGizmos()
    {
        if (spawnPoints == null) return;
        
        Gizmos.color = Color.green;
        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint != null)
            {
                Gizmos.DrawWireSphere(spawnPoint.position, 0.5f);
                Gizmos.DrawLine(spawnPoint.position, spawnPoint.position + spawnPoint.forward * 1f);
            }
        }
    }
}


