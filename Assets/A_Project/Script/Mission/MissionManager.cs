using System.Collections.Generic;
using UnityEngine;
using System.Linq;

/// <summary>
/// Quản lý tất cả nhiệm vụ trong game
/// </summary>
public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance { get; private set; }
    
    [Header("Mission Lists")]
    [Tooltip("Danh sách tất cả nhiệm vụ trong game")]
    public List<MissionData> allMissions = new List<MissionData>();
    
    [Header("Active Missions")]
    [Tooltip("Nhiệm vụ đang được theo dõi")]
    private MissionData trackedMission;
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    // Events
    public System.Action<MissionData> OnMissionTracked;
    public System.Action<MissionData> OnMissionCompleted;
    public System.Action OnTrackedMissionChanged;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        // Khởi tạo danh sách nhiệm vụ
        InitializeMissions();
    }
    
    /// <summary>
    /// Khởi tạo danh sách nhiệm vụ
    /// </summary>
    private void InitializeMissions()
    {
        if (enableDebugLogs)
        {
            Debug.Log($"[MissionManager] Initialized with {allMissions.Count} missions");
        }
    }
    
    /// <summary>
    /// Lấy danh sách nhiệm vụ chính
    /// </summary>
    public List<MissionData> GetMainMissions()
    {
        return allMissions.Where(m => m.missionType == MissionType.Main && !m.isCompleted).ToList();
    }
    
    /// <summary>
    /// Lấy danh sách nhiệm vụ phụ
    /// </summary>
    public List<MissionData> GetSideMissions()
    {
        return allMissions.Where(m => m.missionType == MissionType.Side && !m.isCompleted).ToList();
    }
    
    /// <summary>
    /// Lấy tất cả nhiệm vụ chưa hoàn thành
    /// </summary>
    public List<MissionData> GetActiveMissions()
    {
        return allMissions.Where(m => !m.isCompleted).ToList();
    }
    
    /// <summary>
    /// Theo dõi một nhiệm vụ
    /// </summary>
    public void TrackMission(MissionData mission)
    {
        if (mission == null)
        {
            Debug.LogWarning("[MissionManager] Cannot track null mission");
            return;
        }
        
        // Bỏ theo dõi nhiệm vụ cũ nếu có
        if (trackedMission != null)
        {
            trackedMission.isTracked = false;
        }
        
        // Theo dõi nhiệm vụ mới
        trackedMission = mission;
        mission.isTracked = true;
        
        if (enableDebugLogs)
        {
            Debug.Log($"[MissionManager] Tracking mission: {mission.missionName}");
        }
        
        OnMissionTracked?.Invoke(mission);
        OnTrackedMissionChanged?.Invoke();
    }
    
    /// <summary>
    /// Bỏ theo dõi nhiệm vụ hiện tại
    /// </summary>
    public void UntrackMission()
    {
        if (trackedMission != null)
        {
            trackedMission.isTracked = false;
            if (enableDebugLogs)
            {
                Debug.Log($"[MissionManager] Untracking mission: {trackedMission.missionName}");
            }
            trackedMission = null;
            OnTrackedMissionChanged?.Invoke();
        }
    }
    
    /// <summary>
    /// Lấy nhiệm vụ đang được theo dõi
    /// </summary>
    public MissionData GetTrackedMission()
    {
        return trackedMission;
    }
    
    /// <summary>
    /// Hoàn thành nhiệm vụ
    /// </summary>
    public void CompleteMission(MissionData mission)
    {
        if (mission == null)
        {
            Debug.LogWarning("[MissionManager] Cannot complete null mission");
            return;
        }
        
        mission.isCompleted = true;
        mission.isTracked = false;
        
        // Nếu nhiệm vụ đang được theo dõi thì bỏ theo dõi
        if (trackedMission == mission)
        {
            trackedMission = null;
        }
        
        // Áp dụng phần thưởng
        ApplyRewards(mission);
        
        if (enableDebugLogs)
        {
            Debug.Log($"[MissionManager] Mission completed: {mission.missionName}");
        }
        
        OnMissionCompleted?.Invoke(mission);
        OnTrackedMissionChanged?.Invoke();
    }
    
    /// <summary>
    /// Áp dụng phần thưởng khi hoàn thành nhiệm vụ
    /// </summary>
    private void ApplyRewards(MissionData mission)
    {
        if (CharacterManager.Instance != null)
        {
            if (mission.expReward > 0)
            {
                CharacterManager.Instance.AddExp(mission.expReward);
            }
            
            if (mission.moneyReward > 0)
            {
                CharacterManager.Instance.Money += mission.moneyReward;
            }
        }
    }
    
    /// <summary>
    /// Tìm NPC GameObject theo tag
    /// </summary>
    public GameObject FindNPCByTag(string npcTag)
    {
        if (string.IsNullOrEmpty(npcTag))
        {
            return null;
        }
        
        GameObject npc = GameObject.FindGameObjectWithTag(npcTag);
        if (npc == null)
        {
            // Tìm tất cả GameObject và kiểm tra tag
            GameObject[] allObjects = FindObjectsOfType<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.CompareTag(npcTag))
                {
                    return obj;
                }
            }
        }
        
        return npc;
    }
    
    /// <summary>
    /// Lấy vị trí NPC của nhiệm vụ
    /// </summary>
    public Vector3 GetNPCPosition(MissionData mission)
    {
        if (mission == null)
        {
            return Vector3.zero;
        }
        
        // Ưu tiên GameObject reference
        if (mission.npcGameObject != null)
        {
            return mission.npcGameObject.transform.position;
        }
        
        // Nếu có vị trí được set
        if (mission.npcPosition != Vector3.zero)
        {
            return mission.npcPosition;
        }
        
        // Tìm theo tag
        if (!string.IsNullOrEmpty(mission.npcTag))
        {
            GameObject npc = FindNPCByTag(mission.npcTag);
            if (npc != null)
            {
                return npc.transform.position;
            }
        }
        
        return Vector3.zero;
    }
}

