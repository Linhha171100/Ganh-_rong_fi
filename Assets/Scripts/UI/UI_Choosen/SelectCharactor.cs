using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectCharactor : MonoBehaviour
{
    [Header("Loading Panel Reference")]
    [Tooltip("Loading Panel component (tự động tìm nếu để trống)")]
    public LoadingPanel loadingPanel;
    
    private void Start()
    {
        // Tự động tìm LoadingPanel nếu chưa được gán
        if (loadingPanel == null)
        {
            loadingPanel = FindObjectOfType<LoadingPanel>();
        }
    }
    
    public void SelectBoy()
    {
        UI_ChoosenManager.Instance.SelectedPlayer = UI_ChoosenManager.PlayerType.Boy;
        LoadSceneWithLoading("Scene_main");
    }

    public void SelectGirl()
    {
        UI_ChoosenManager.Instance.SelectedPlayer = UI_ChoosenManager.PlayerType.Girl;
        LoadSceneWithLoading("Scene_main");
    }
    
    /// <summary>
    /// Load scene với loading panel nếu có, nếu không thì load trực tiếp
    /// </summary>
    private void LoadSceneWithLoading(string sceneName)
    {
        if (loadingPanel != null)
        {
            // Sử dụng LoadingPanel
            loadingPanel.LoadScene(sceneName);
        }
        else
        {
            // Fallback: Load trực tiếp nếu không có LoadingPanel
            Debug.LogWarning("[SelectCharactor] LoadingPanel not found, loading scene directly");
            SceneManager.LoadScene(sceneName);
        }
    }
}
