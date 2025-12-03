using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;
using System.Collections;

/// <summary>
/// Script quản lý panel Loading Scene với progress bar và hiển thị phần trăm
/// </summary>
public class LoadingPanel : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Panel Loading (GameObject chứa toàn bộ UI loading)")]
    public GameObject loadingPanel;
    
    [Tooltip("Progress Bar Image (Image component của progress bar)")]
    public Image progressBar;
    
    [Tooltip("Text hiển thị phần trăm loading (Text hoặc TextMeshPro)")]
    public TextMeshProUGUI progressText;
    
    [Tooltip("Text hiển thị 'Loading...' với animation (Text hoặc TextMeshPro)")]
    public TextMeshProUGUI loadingText;
    
    [Header("Loading Settings")]
    [Tooltip("Tên scene cần load (để trống nếu set từ code)")]
    public string targetSceneName = "";
    
    [Tooltip("Tốc độ animation của loading text (dots animation)")]
    public float loadingTextSpeed = 0.5f;
    
    [Tooltip("Số lượng dots tối đa trong 'Loading...'")]
    [Range(1, 10)]
    public int maxDots = 3;
    
    [Tooltip("Có fake loading để hiển thị progress mượt mà không (nếu scene load quá nhanh)")]
    public bool useFakeLoading = false;
    
    [Tooltip("Thời gian tối thiểu hiển thị loading (giây) - chỉ dùng khi useFakeLoading = true")]
    public float minLoadingTime = 1f;
    
    [Tooltip("Smooth progress fill (làm mượt progress bar)")]
    public bool smoothProgress = true;
    
    [Header("Progress Bar Settings")]
    [Tooltip("Tốc độ fill progress bar (0-1 per second)")]
    [Range(0.1f, 5f)]
    public float progressFillSpeed = 2f;
    
    [Header("Video Intro Settings")]
    [Tooltip("Video Player component để phát video intro")]
    public VideoPlayer videoPlayer;
    
    [Tooltip("RawImage để hiển thị video")]
    public RawImage videoRawImage;
    
    [Tooltip("GameObject chứa UI loading (progress bar, text) - sẽ ẩn khi phát video")]
    public GameObject loadingUI;
    
    [Tooltip("GameObject chứa video player - sẽ hiển thị khi phát video")]
    public GameObject videoUI;
    
    [Tooltip("Có phát video intro sau khi loading xong không")]
    public bool playVideoIntro = true;
    
    [Header("Scene Transition Settings")]
    [Tooltip("Thời gian delay sau khi loading đạt 100% trước khi chuyển scene (giây)")]
    public float delayAfterLoadingComplete = 53f;
    
    private AsyncOperation asyncOperation;
    private float currentProgress = 0f;
    private float targetProgress = 0f;
    private bool isLoading = false;
    private Coroutine loadingTextCoroutine;
    private Coroutine loadingCoroutine;
    
    private void Start()
    {
        // Tự động tìm loadingPanel nếu chưa được gán
        if (loadingPanel == null)
        {
            // Tìm GameObject có tên chứa "Loading" hoặc "Panel_Loading"
            GameObject foundPanel = GameObject.Find("Panel_Loading");
            if (foundPanel == null)
            {
                foundPanel = GameObject.Find("Loading");
            }
            
            if (foundPanel != null)
            {
                loadingPanel = foundPanel;
                Debug.Log("[LoadingPanel] Auto-found loading panel: " + foundPanel.name);
            }
        }
        
        // Ẩn panel loading mặc định
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[LoadingPanel] Loading panel GameObject not found! Please assign it in Inspector.");
        }
    }
    
    /// <summary>
    /// Bắt đầu load scene với loading panel
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("[LoadingPanel] Scene name is empty!");
            return;
        }
        
        targetSceneName = sceneName;
        StartLoading();
    }
    
    /// <summary>
    /// Bắt đầu loading với scene đã set sẵn
    /// </summary>
    public void StartLoading()
    {
        if (isLoading)
        {
            Debug.LogWarning("[LoadingPanel] Already loading a scene!");
            return;
        }
        
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogError("[LoadingPanel] Target scene name is not set!");
            return;
        }
        
        isLoading = true;
        
        // Hiển thị panel loading
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            Debug.Log("[LoadingPanel] Loading panel activated");
        }
        else
        {
            Debug.LogError("[LoadingPanel] Loading panel GameObject is not assigned!");
            isLoading = false;
            return;
        }
        
        // Reset progress
        currentProgress = 0f;
        targetProgress = 0f;
        UpdateProgressUI(0f);
        
        // Bắt đầu animation loading text
        if (loadingText != null && loadingTextCoroutine == null)
        {
            loadingTextCoroutine = StartCoroutine(AnimateLoadingText());
        }
        
        // Bắt đầu load scene
        loadingCoroutine = StartCoroutine(LoadSceneAsync());
    }
    
    /// <summary>
    /// Load scene bất đồng bộ
    /// </summary>
    private IEnumerator LoadSceneAsync()
    {
        float startTime = Time.time;
        bool sceneLoaded = false; // Flag để biết scene đã load xong chưa
        
        // Bắt đầu load scene
        asyncOperation = SceneManager.LoadSceneAsync(targetSceneName);
        asyncOperation.allowSceneActivation = false; // Không tự động chuyển scene
        
        // Nếu dùng fake loading, bắt đầu fake progress song song với loading thực tế
        if (useFakeLoading)
        {
            // Fake loading chạy song song với loading thực tế
            StartCoroutine(FakeLoadingProgress(startTime));
        }
        
        // Load scene và cập nhật progress thực tế (nếu không dùng fake loading)
        while (asyncOperation.progress < 0.9f)
        {
            if (!useFakeLoading)
            {
                // Chỉ cập nhật progress thực tế nếu không dùng fake loading
                // Progress của Unity chỉ đến 0.9 (90%), còn 0.1 là activation
                // Tính progress thực tế: map từ 0-0.9 thành 0-90%
                float realProgress = asyncOperation.progress / 0.9f * 0.9f; // 0-0.9 map thành 0-0.9 (0-90%)
                targetProgress = realProgress;
                
                // Cập nhật UI
                if (smoothProgress)
                {
                    UpdateProgress();
                }
                else
                {
                    // Cập nhật trực tiếp không smooth
                    UpdateProgressUI(targetProgress);
                }
            }
            
            yield return null;
        }
        
        // Scene đã load xong (90%)
        sceneLoaded = true;
        
        if (!useFakeLoading)
        {
            // Không dùng fake loading, hiển thị progress thực tế
            targetProgress = 0.9f; // 90% - đã load xong scene
            if (smoothProgress)
            {
                UpdateProgress();
            }
            else
            {
                UpdateProgressUI(targetProgress);
            }
        }
        
        // Đợi fake loading hoàn tất (nếu có) hoặc đợi một chút
        if (useFakeLoading)
        {
            // Đợi fake loading đạt 100% hoặc đã đủ thời gian
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < minLoadingTime)
            {
                // Đợi đến min loading time
                yield return new WaitForSeconds(minLoadingTime - elapsedTime);
            }
            
            // Đảm bảo progress là 100% trước khi activate
            while (targetProgress < 1f)
            {
                yield return null;
            }
        }
        else
        {
            // Không dùng fake loading, đợi một chút để đảm bảo progress hiển thị 100%
            yield return new WaitForSeconds(0.1f);
        }
        
        // Đảm bảo progress hiển thị 100% trước khi phát video
        targetProgress = 1f;
        if (smoothProgress)
        {
            UpdateProgress();
        }
        else
        {
            UpdateProgressUI(targetProgress);
        }
        
        // Đợi một frame cuối để UI cập nhật
        yield return null;
        
        // Loading đã hoàn thành 100%
        // Hiển thị panel video và phát video ngay
        if (playVideoIntro && videoPlayer != null && videoPlayer.clip != null)
        {
            // Ẩn UI loading (progress bar, text) bằng CanvasGroup hoặc SetActive
            // Lưu ý: Không inactive GameObject chứa script này
            if (loadingUI != null)
            {
                // Sử dụng CanvasGroup nếu có để ẩn mà không inactive GameObject
                CanvasGroup canvasGroup = loadingUI.GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = 0f;
                    canvasGroup.blocksRaycasts = false;
                }
                else if (loadingUI != gameObject && loadingUI != loadingPanel)
                {
                    // Chỉ inactive nếu không phải là GameObject chứa script này
                    loadingUI.SetActive(false);
                }
            }
            
            // Hiển thị video UI
            if (videoUI != null)
            {
                videoUI.SetActive(true);
            }
            
            // Đảm bảo loadingPanel và GameObject chứa script này vẫn active
            if (loadingPanel != null && !loadingPanel.activeSelf)
            {
                loadingPanel.SetActive(true);
            }
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            
            // Phát video ngay
            yield return StartCoroutine(StartVideoPlayback());
            
            // Đợi 53 giây trong khi video đang phát
            if (delayAfterLoadingComplete > 0f)
            {
                Debug.Log($"[LoadingPanel] Video đang phát, đợi {delayAfterLoadingComplete} giây trước khi chuyển scene...");
                yield return new WaitForSeconds(delayAfterLoadingComplete);
            }
            
            // Dừng video (nếu vẫn đang phát)
            if (videoPlayer != null && videoPlayer.isPlaying)
            {
                videoPlayer.Stop();
            }
        }
        else
        {
            // Không có video, đợi delay nếu có
            if (delayAfterLoadingComplete > 0f)
            {
                yield return new WaitForSeconds(delayAfterLoadingComplete);
            }
        }
        
        // Sau khi video kết thúc (hoặc không có video), activate scene
        if (asyncOperation != null)
        {
            asyncOperation.allowSceneActivation = true;
            
            // Đợi scene được activate hoàn toàn
            while (!asyncOperation.isDone)
            {
                yield return null;
            }
        }
        
        // Scene đã được load và activate, ẩn panel loading
        OnLoadingComplete();
    }
    
    /// <summary>
    /// Fake loading progress chạy song song với loading thực tế
    /// </summary>
    private IEnumerator FakeLoadingProgress(float startTime)
    {
        // Fake progress từ 0% đến 100% trong minLoadingTime
        while (targetProgress < 1f)
        {
            float elapsedTime = Time.time - startTime;
            float fakeProgress = Mathf.Clamp01(elapsedTime / minLoadingTime);
            
            // Cập nhật target progress
            targetProgress = fakeProgress;
            
            // Cập nhật UI
            if (smoothProgress)
            {
                UpdateProgress();
            }
            else
            {
                UpdateProgressUI(targetProgress);
            }
            
            yield return null;
        }
        
        // Đảm bảo progress là 100%
        targetProgress = 1f;
        if (smoothProgress)
        {
            UpdateProgress();
        }
        else
        {
            UpdateProgressUI(targetProgress);
        }
    }
    
    /// <summary>
    /// Cập nhật progress bar và text
    /// </summary>
    private void UpdateProgress()
    {
        if (smoothProgress)
        {
            // Smooth progress fill
            currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, 
                progressFillSpeed * Time.deltaTime);
        }
        else
        {
            // Cập nhật trực tiếp theo target progress
            currentProgress = targetProgress;
        }
        
        UpdateProgressUI(currentProgress);
    }
    
    /// <summary>
    /// Cập nhật UI progress
    /// </summary>
    private void UpdateProgressUI(float progress)
    {
        // Cập nhật progress bar
        if (progressBar != null)
        {
            progressBar.fillAmount = progress;
        }
        
        // Cập nhật text phần trăm
        if (progressText != null)
        {
            int percentage = Mathf.RoundToInt(progress * 100f);
            progressText.text = $"{percentage}%";
        }
    }
    
    /// <summary>
    /// Animation cho loading text (Loading... với dots)
    /// </summary>
    private IEnumerator AnimateLoadingText()
    {
        if (loadingText == null)
        {
            yield break;
        }
        
        int dotCount = 0;
        
        while (isLoading)
        {
            // Tạo text với dots
            string dots = new string('.', dotCount);
            loadingText.text = $"Loading{dots}";
            
            // Tăng số dots
            dotCount = (dotCount + 1) % (maxDots + 1);
            
            yield return new WaitForSeconds(loadingTextSpeed);
        }
    }
    
    /// <summary>
    /// Bắt đầu phát video (không đợi video kết thúc)
    /// </summary>
    private IEnumerator StartVideoPlayback()
    {
        // Setup video player
        videoPlayer.Prepare();
        
        // Đợi video prepare xong
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }
        
        // Gán texture vào RawImage nếu có
        if (videoRawImage != null && videoPlayer.texture != null)
        {
            videoRawImage.texture = videoPlayer.texture;
        }
        
        // Phát video
        videoPlayer.Play();
        
        Debug.Log("[LoadingPanel] Video đã bắt đầu phát");
    }
    
    /// <summary>
    /// Khi loading hoàn thành
    /// </summary>
    private void OnLoadingComplete()
    {
        isLoading = false;
        
        // Dừng coroutines
        if (loadingTextCoroutine != null)
        {
            StopCoroutine(loadingTextCoroutine);
            loadingTextCoroutine = null;
        }
        
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;
        }
        
        // Ẩn panel loading (scene mới sẽ tự quản lý)
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        
        Debug.Log($"[LoadingPanel] Scene '{targetSceneName}' loaded successfully!");
    }
    
    /// <summary>
    /// Dừng loading (nếu cần cancel)
    /// </summary>
    public void StopLoading()
    {
        if (!isLoading)
        {
            return;
        }
        
        isLoading = false;
        
        // Dừng coroutines
        if (loadingTextCoroutine != null)
        {
            StopCoroutine(loadingTextCoroutine);
            loadingTextCoroutine = null;
        }
        
        if (loadingCoroutine != null)
        {
            StopCoroutine(loadingCoroutine);
            loadingCoroutine = null;
        }
        
        // Ẩn panel
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
    
    /// <summary>
    /// Kiểm tra đang loading không
    /// </summary>
    public bool IsLoading()
    {
        return isLoading;
    }
    
    /// <summary>
    /// Lấy progress hiện tại (0-1)
    /// </summary>
    public float GetProgress()
    {
        return currentProgress;
    }
    
    private void OnDestroy()
    {
        // Cleanup
        StopLoading();
    }
}
