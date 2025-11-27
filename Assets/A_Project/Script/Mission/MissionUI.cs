using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UI hiển thị danh sách nhiệm vụ và quản lý tương tác
/// </summary>
public class MissionUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Panel chứa danh sách nhiệm vụ chính")]
    public Transform mainMissionContainer;
    
    [Tooltip("Panel chứa danh sách nhiệm vụ phụ")]
    public Transform sideMissionContainer;
    
    [Tooltip("Prefab UI item nhiệm vụ")]
    public GameObject missionItemPrefab;
    
    [Header("Mission Item UI Components")]
    [Tooltip("Text hiển thị tên nhiệm vụ (trong prefab)")]
    public string missionNameTextPath = "MissionName";
    
    [Tooltip("Text hiển thị mô tả nhiệm vụ (trong prefab)")]
    public string missionDescriptionTextPath = "MissionDescription";
    
    [Tooltip("Text hiển thị loại nhiệm vụ (trong prefab)")]
    public string missionTypeTextPath = "MissionType";
    
    [Tooltip("Button theo dõi nhiệm vụ (trong prefab)")]
    public string trackButtonPath = "TrackButton";
    
    [Tooltip("Button auto điều hướng (trong prefab)")]
    public string navigateButtonPath = "NavigateButton";
    
    [Header("References")]
    private MissionNavigation missionNavigation;
    
    private List<GameObject> missionUIItems = new List<GameObject>();
    
    private void Start()
    {
        // Tìm Mission Navigation
        missionNavigation = FindObjectOfType<MissionNavigation>();
        
        // Đăng ký events
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.OnTrackedMissionChanged += RefreshUI;
        }
        
        // Refresh UI lần đầu
        RefreshUI();
    }
    
    private void OnDestroy()
    {
        // Hủy đăng ký events
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.OnTrackedMissionChanged -= RefreshUI;
        }
    }
    
    /// <summary>
    /// Làm mới UI hiển thị danh sách nhiệm vụ
    /// </summary>
    public void RefreshUI()
    {
        ClearMissionUI();
        
        if (MissionManager.Instance == null)
        {
            Debug.LogWarning("[MissionUI] MissionManager not found!");
            return;
        }
        
        // Hiển thị nhiệm vụ chính
        List<MissionData> mainMissions = MissionManager.Instance.GetMainMissions();
        DisplayMissions(mainMissions, mainMissionContainer);
        
        // Hiển thị nhiệm vụ phụ
        List<MissionData> sideMissions = MissionManager.Instance.GetSideMissions();
        DisplayMissions(sideMissions, sideMissionContainer);
    }
    
    /// <summary>
    /// Hiển thị danh sách nhiệm vụ trong container
    /// </summary>
    private void DisplayMissions(List<MissionData> missions, Transform container)
    {
        if (container == null)
        {
            Debug.LogWarning("[MissionUI] Mission container is null!");
            return;
        }
        
        foreach (MissionData mission in missions)
        {
            GameObject missionItem = CreateMissionItem(mission);
            if (missionItem != null)
            {
                missionItem.transform.SetParent(container, false);
                missionUIItems.Add(missionItem);
            }
        }
    }
    
    /// <summary>
    /// Tạo UI item cho một nhiệm vụ
    /// </summary>
    private GameObject CreateMissionItem(MissionData mission)
    {
        if (missionItemPrefab == null)
        {
            Debug.LogWarning("[MissionUI] Mission item prefab is null!");
            return null;
        }
        
        GameObject item = Instantiate(missionItemPrefab);
        SetupMissionItem(item, mission);
        return item;
    }
    
    /// <summary>
    /// Setup UI components cho mission item
    /// </summary>
    private void SetupMissionItem(GameObject item, MissionData mission)
    {
        // Tìm các component con
        Transform nameText = item.transform.Find(missionNameTextPath);
        Transform descText = item.transform.Find(missionDescriptionTextPath);
        Transform typeText = item.transform.Find(missionTypeTextPath);
        Transform trackBtn = item.transform.Find(trackButtonPath);
        Transform navigateBtn = item.transform.Find(navigateButtonPath);
        
        // Set tên nhiệm vụ
        if (nameText != null)
        {
            TextMeshProUGUI nameTMP = nameText.GetComponent<TextMeshProUGUI>();
            if (nameTMP != null)
            {
                nameTMP.text = mission.missionName;
            }
            else
            {
                Text nameTextComponent = nameText.GetComponent<Text>();
                if (nameTextComponent != null)
                {
                    nameTextComponent.text = mission.missionName;
                }
            }
        }
        
        // Set mô tả nhiệm vụ
        if (descText != null)
        {
            TextMeshProUGUI descTMP = descText.GetComponent<TextMeshProUGUI>();
            if (descTMP != null)
            {
                descTMP.text = mission.missionDescription;
            }
            else
            {
                Text descTextComponent = descText.GetComponent<Text>();
                if (descTextComponent != null)
                {
                    descTextComponent.text = mission.missionDescription;
                }
            }
        }
        
        // Set loại nhiệm vụ
        if (typeText != null)
        {
            TextMeshProUGUI typeTMP = typeText.GetComponent<TextMeshProUGUI>();
            if (typeTMP != null)
            {
                typeTMP.text = mission.missionType == MissionType.Main ? "Nhiệm vụ chính" : "Nhiệm vụ phụ";
            }
            else
            {
                Text typeTextComponent = typeText.GetComponent<Text>();
                if (typeTextComponent != null)
                {
                    typeTextComponent.text = mission.missionType == MissionType.Main ? "Nhiệm vụ chính" : "Nhiệm vụ phụ";
                }
            }
        }
        
        // Setup button theo dõi
        if (trackBtn != null)
        {
            Button trackButton = trackBtn.GetComponent<Button>();
            if (trackButton != null)
            {
                trackButton.onClick.RemoveAllListeners();
                trackButton.onClick.AddListener(() => OnTrackButtonClicked(mission));
                
                // Cập nhật text/icon của button dựa trên trạng thái
                UpdateTrackButtonUI(trackButton, mission.isTracked);
            }
        }
        
        // Setup button điều hướng
        if (navigateBtn != null)
        {
            Button navigateButton = navigateBtn.GetComponent<Button>();
            if (navigateButton != null)
            {
                navigateButton.onClick.RemoveAllListeners();
                navigateButton.onClick.AddListener(() => OnNavigateButtonClicked(mission));
            }
        }
    }
    
    /// <summary>
    /// Cập nhật UI của button theo dõi
    /// </summary>
    private void UpdateTrackButtonUI(Button button, bool isTracked)
    {
        TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
        if (buttonText != null)
        {
            buttonText.text = isTracked ? "Bỏ theo dõi" : "Theo dõi";
        }
        else
        {
            Text textComponent = button.GetComponentInChildren<Text>();
            if (textComponent != null)
            {
                textComponent.text = isTracked ? "Bỏ theo dõi" : "Theo dõi";
            }
        }
    }
    
    /// <summary>
    /// Xử lý khi click button theo dõi
    /// </summary>
    private void OnTrackButtonClicked(MissionData mission)
    {
        if (MissionManager.Instance == null)
        {
            return;
        }
        
        if (mission.isTracked)
        {
            // Bỏ theo dõi
            MissionManager.Instance.UntrackMission();
        }
        else
        {
            // Theo dõi
            MissionManager.Instance.TrackMission(mission);
        }
        
        RefreshUI();
    }
    
    /// <summary>
    /// Xử lý khi click button điều hướng
    /// </summary>
    private void OnNavigateButtonClicked(MissionData mission)
    {
        if (missionNavigation == null)
        {
            Debug.LogWarning("[MissionUI] Mission Navigation not found!");
            return;
        }
        
        // Bắt đầu điều hướng đến NPC
        missionNavigation.NavigateToMissionNPC(mission);
        
        Debug.Log($"[MissionUI] Navigating to NPC for mission: {mission.missionName}");
    }
    
    /// <summary>
    /// Xóa tất cả UI items
    /// </summary>
    private void ClearMissionUI()
    {
        foreach (GameObject item in missionUIItems)
        {
            if (item != null)
            {
                Destroy(item);
            }
        }
        missionUIItems.Clear();
    }
}
