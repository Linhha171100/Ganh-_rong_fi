using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tutorialPanel;        // Panel chứa tutorial
    public TMP_Text tutorialText;          // Text hiển thị nội dung
    public Button nextButton;              // Button "Tiếp theo"
    public Button closeButton;             // Button để đóng (tùy chọn)
    
    [Header("Settings")]
    public float autoCloseTime = 5f;       // Tự động đóng sau bao nhiêu giây
    public float typewriterSpeed = 0.05f;  // Tốc độ chữ chạy (giây/ký tự)
    public bool enableTypewriter = true;   // Bật/tắt hiệu ứng typewriter
    public bool autoNextStep = false;      // Tự động chuyển đoạn tiếp theo
    
    private Coroutine typewriterCoroutine;
    private string[] currentSteps;         // Các đoạn nội dung
    private int currentStepIndex = 0;      // Đoạn hiện tại
    
    void Start()
    {
        // Ẩn panel khi bắt đầu
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }
        
        // Setup buttons
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextStep);
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideTutorial);
        }
    }
    
    /// <summary>
    /// Hiển thị tutorial theo tag NPC
    /// </summary>
    public void ShowTutorialByTag(string npcTag)
    {
        Debug.Log($"[TutorialManager] Hiển thị tutorial cho tag: {npcTag}");
        
        // Kiểm tra tutorialPanel
        if (tutorialPanel == null)
        {
            Debug.LogError("[TutorialManager]  tutorialPanel chưa được gán!");
            return;
        }
        
        // Kiểm tra tutorialText
        if (tutorialText == null)
        {
            Debug.LogError("[TutorialManager]  tutorialText chưa được gán!");
            return;
        }
        
        // Lấy các đoạn nội dung theo tag
        currentSteps = GetStepsByTag(npcTag);
        currentStepIndex = 0;
        
        // Hiển thị panel
        tutorialPanel.SetActive(true);
        
        // Hiển thị đoạn đầu tiên
        ShowCurrentStep();
        
        Debug.Log($"[TutorialManager] ✓ Panel hiển thị với {currentSteps.Length} đoạn nội dung");
    }
    
    /// <summary>
    /// Ẩn tutorial panel
    /// </summary>
    public void HideTutorial()
    {
        // Dừng typewriter nếu đang chạy
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = null;
        }
        
        // Reset step tracking
        currentSteps = null;
        currentStepIndex = 0;
        
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
            Debug.Log("[TutorialManager] ✓ Panel đã được ẩn");
        }
    }
    
    /// <summary>
    /// Hiệu ứng typewriter - chữ chạy từ từ
    /// </summary>
    private IEnumerator TypewriterEffect(string fullText)
    {
        tutorialText.text = ""; // Xóa text hiện tại
        
        for (int i = 0; i <= fullText.Length; i++)
        {
            tutorialText.text = fullText.Substring(0, i);
            yield return new WaitForSeconds(typewriterSpeed);
        }
        
        typewriterCoroutine = null; // Reset coroutine
    }
    
    /// <summary>
    /// Lấy các đoạn tutorial theo tag (chia thành nhiều steps)
    /// </summary>
    private string[] GetStepsByTag(string tag)
    {
        switch (tag)
        {
            case "NPC_SIRO":
                return new string[]
                {
                    "À, chào em. Lại là một sinh viên muốn khởi nghiệp à?",
                    
                    "Thời buổi này, không chỉ học giỏi là đủ đâu...\n\nPhải biết lăn xả, biết buôn bán, biết... gánh rong.",
                    
                    "Anh có một nhiệm vụ cho em. \n\nHãy đến phố cổ Hội An, gặp cô bán hàng ở góc đường Trần Phú. \n\nCô ấy sẽ trao cho em gánh rong đầu tiên..",
                    
                    "Nhớ nhé, đây không phải trò chơi. Đây là hành trình thật sự để em có thể chứng tỏ cái gì gì đó=))?"
                };
                
            case "NPC_GUARD":
                return new string[]
                {
                    "Dừng lại! Tôi là lính canh của thành phố này.",
                    
                    "Bạn có vẻ là người lạ mặt...\n\nTôi chưa thấy bạn ở đây bao giờ.",
                    
                    "Hãy xuất trình giấy tờ của bạn ngay!\n\nKhông có giấy tờ thì không được vào thành phố."
                };
                
            case "NPC_MERCHANT":
                return new string[]
                {
                    "Chà, lại có người trẻ muốn gánh rong à? Tốt, tốt lắm.",
                    
                    "Ngày xưa cô cũng bắt đầu từ cái gánh này. \n\nNắng mưa, bụi đường, nhưng khách thì lúc nào cũng có.",

                    "Đây, gánh rong của em. Nhẹ thôi, nhưng mang nặng hy vọng. ",
                    
                    "Xe Cub kia có sẵn đồ nghề. \n\nLấy đi, rồi đi tìm người phụ giúp. Một mình thì gánh không nổi đâu."
                };
                
            default:
                return new string[]
                {
                    $"Xin chào! Tôi là NPC với tag {tag}.",
                    "Rất vui được gặp bạn ở đây!",
                    "Chúc bạn có một cuộc phiêu lưu thú vị!"
                };
        }
    }
    
    /// <summary>
    /// Hiển thị đoạn hiện tại
    /// </summary>
    private void ShowCurrentStep()
    {
        if (currentSteps == null || currentStepIndex >= currentSteps.Length)
        {
            Debug.LogWarning("[TutorialManager] Không có đoạn nào để hiển thị!");
            return;
        }
        
        // Dừng typewriter trước đó nếu đang chạy
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }
        
        // Hiển thị text với hiệu ứng typewriter
        string currentContent = currentSteps[currentStepIndex];
        if (enableTypewriter)
        {
            typewriterCoroutine = StartCoroutine(TypewriterEffect(currentContent));
        }
        else
        {
            tutorialText.text = currentContent;
        }
        
        // Cập nhật button text
        UpdateButtonText();
        
        // Tự động chuyển đoạn tiếp theo nếu được bật
        if (autoNextStep)
        {
            StartCoroutine(AutoNextStep());
        }
    }
    
    /// <summary>
    /// Chuyển đến đoạn tiếp theo
    /// </summary>
    public void NextStep()
    {
        currentStepIndex++;
        
        if (currentStepIndex >= currentSteps.Length)
        {
            // Đã hết các đoạn, đóng tutorial
            Debug.Log("[TutorialManager] Đã hết các đoạn, đóng tutorial");
            HideTutorial();
        }
        else
        {
            // Hiển thị đoạn tiếp theo
            Debug.Log($"[TutorialManager] Chuyển đến đoạn {currentStepIndex + 1}/{currentSteps.Length}");
            ShowCurrentStep();
        }
    }
    
    /// <summary>
    /// Cập nhật text của button
    /// </summary>
    private void UpdateButtonText()
    {
        if (nextButton != null)
        {
            TMP_Text buttonText = nextButton.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                if (currentStepIndex >= currentSteps.Length - 1)
                {
                    buttonText.text = "Hoàn thành";
                }
                else
                {
                    buttonText.text = $"Tiếp theo ({currentStepIndex + 1}/{currentSteps.Length})";
                }
            }
        }
    }
    
    /// <summary>
    /// Tự động chuyển đoạn tiếp theo
    /// </summary>
    private IEnumerator AutoNextStep()
    {
        yield return new WaitForSeconds(autoCloseTime);
        NextStep();
    }
    

    
    /// <summary>
    /// Bỏ qua hiệu ứng typewriter và hiển thị full text ngay lập tức
    /// </summary>
    public void SkipTypewriter()
    {
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
            typewriterCoroutine = null;
            
            // Hiển thị full text của đoạn hiện tại ngay lập tức
            if (currentSteps != null && currentStepIndex < currentSteps.Length)
            {
                tutorialText.text = currentSteps[currentStepIndex];
            }
        }
    }
    
    /// <summary>
    /// Thay đổi tốc độ typewriter
    /// </summary>
    public void SetTypewriterSpeed(float speed)
    {
        typewriterSpeed = Mathf.Clamp(speed, 0.01f, 1f);
    }
    
    // Test methods
    [ContextMenu("Test Show NPC_SIRO")]
    void TestShowSiro()
    {
        ShowTutorialByTag("NPC_SIRO");
    }
    
    [ContextMenu("Test Hide Tutorial")]
    void TestHide()
    {
        HideTutorial();
    }
    
    [ContextMenu("Test Fast Typewriter")]
    void TestFastTypewriter()
    {
        typewriterSpeed = 0.02f;
        ShowTutorialByTag("NPC_SIRO");
    }
    
    [ContextMenu("Test Slow Typewriter")]
    void TestSlowTypewriter()
    {
        typewriterSpeed = 0.1f;
        ShowTutorialByTag("NPC_SIRO");
    }
}
