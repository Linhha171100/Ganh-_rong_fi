using UnityEngine;

/// <summary>
/// ScriptableObject chứa thông tin của một nhiệm vụ
/// </summary>
[CreateAssetMenu(fileName = "New Mission", menuName = "Game/Mission/Mission Data")]
public class MissionData : ScriptableObject
{
    [Header("Basic Info")]
    [Tooltip("ID duy nhất của nhiệm vụ")]
    public string missionID;
    
    [Tooltip("Tên nhiệm vụ")]
    public string missionName;
    
    [Tooltip("Mô tả chi tiết nhiệm vụ")]
    [TextArea(3, 5)]
    public string missionDescription;
    
    [Header("Mission Type")]
    [Tooltip("Loại nhiệm vụ: Chính hoặc Phụ")]
    public MissionType missionType = MissionType.Main;
    
    [Header("NPC Target")]
    [Tooltip("Tag của NPC liên quan đến nhiệm vụ (ví dụ: NPC_SIRO)")]
    public string npcTag;
    
    [Tooltip("Tên hiển thị của NPC")]
    public string npcName;
    
    [Tooltip("Vị trí NPC (có thể để trống nếu dùng tag để tìm)")]
    public Vector3 npcPosition;
    
    [Tooltip("GameObject NPC (nếu có reference trực tiếp)")]
    public GameObject npcGameObject;
    
    [Header("Rewards")]
    [Tooltip("Kinh nghiệm nhận được khi hoàn thành")]
    public float expReward = 0f;
    
    [Tooltip("Tiền nhận được khi hoàn thành")]
    public float moneyReward = 0f;
    
    [Header("Status")]
    [Tooltip("Nhiệm vụ đã hoàn thành chưa")]
    public bool isCompleted = false;
    
    [Tooltip("Nhiệm vụ đang được theo dõi")]
    public bool isTracked = false;
}

/// <summary>
/// Loại nhiệm vụ
/// </summary>
public enum MissionType
{
    Main,      // Nhiệm vụ chính
    Side       // Nhiệm vụ phụ
}

