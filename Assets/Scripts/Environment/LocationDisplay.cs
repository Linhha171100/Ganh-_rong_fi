using UnityEngine;
using TMPro;
using System.Collections;

public class LocationDisplay : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Text component để hiển thị tên địa điểm")]
    public TextMeshProUGUI locationText;
    
    [Header("Animation Settings")]
    [Tooltip("Thời gian fade in/out")]
    public float fadeSpeed = 2f;
    
    [Tooltip("Font size khi hiển thị")]
    public float fontSize = 24f;
    
    [Tooltip("Màu chữ")]
    public Color textColor = Color.white;

    [Header("Auto Setup")]
    [Tooltip("Tự động tìm environmentText từ CharactorView")]
    public bool autoFindText = true;

    private Coroutine displayCoroutine;
    private CanvasGroup canvasGroup;

    void Start()
    {
        SetupLocationText();
        SetupCanvasGroup();
        
        // Ẩn text ban đầu
        if (locationText != null)
        {
            locationText.text = "";
            SetTextAlpha(0f);
        }
    }

    void SetupLocationText()
    {
        if (autoFindText && locationText == null)
        {
            // Tìm CharactorView trong scene
            CharactorView characterView = FindObjectOfType<CharactorView>();
            if (characterView != null && characterView.environmentText != null)
            {
                locationText = characterView.environmentText;
                Debug.Log("LocationDisplay: Tự động tìm thấy environmentText từ CharactorView");
            }
            else
            {
                Debug.LogWarning("LocationDisplay: Không tìm thấy CharactorView hoặc environmentText!");
            }
        }

        // Setup text properties
        if (locationText != null)
        {
            locationText.fontSize = fontSize;
            locationText.color = textColor;
        }
    }

    void SetupCanvasGroup()
    {
        if (locationText != null)
        {
            canvasGroup = locationText.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = locationText.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    /// <summary>
    /// Hiển thị tên địa điểm
    /// </summary>
    /// <param name="locationName">Tên địa điểm</param>
    /// <param name="duration">Thời gian hiển thị (0 = hiển thị vĩnh viễn)</param>
    public void ShowLocation(string locationName, float duration = 0f)
    {
        if (locationText == null)
        {
            Debug.LogWarning("LocationDisplay: locationText chưa được gán!");
            return;
        }

        // Dừng coroutine cũ nếu có
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }

        // Bắt đầu hiển thị
        displayCoroutine = StartCoroutine(ShowLocationCoroutine(locationName, duration));
    }

    /// <summary>
    /// Ẩn tên địa điểm
    /// </summary>
    public void HideLocation()
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }

        displayCoroutine = StartCoroutine(HideLocationCoroutine());
    }

    IEnumerator ShowLocationCoroutine(string locationName, float duration)
    {
        // Set text
        locationText.text = locationName;

        // Fade in
        yield return StartCoroutine(FadeText(1f));

        // Hiển thị trong thời gian duration (nếu > 0)
        if (duration > 0)
        {
            yield return new WaitForSeconds(duration);
            
            // Fade out
            yield return StartCoroutine(FadeText(0f));
            locationText.text = "";
        }

        displayCoroutine = null;
    }

    IEnumerator HideLocationCoroutine()
    {
        // Fade out
        yield return StartCoroutine(FadeText(0f));
        
        // Clear text
        locationText.text = "";
        displayCoroutine = null;
    }

    IEnumerator FadeText(float targetAlpha)
    {
        if (canvasGroup == null) yield break;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < 1f / fadeSpeed)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed * fadeSpeed;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    void SetTextAlpha(float alpha)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
        }
        else if (locationText != null)
        {
            Color color = locationText.color;
            color.a = alpha;
            locationText.color = color;
        }
    }

    /// <summary>
    /// Thay đổi màu chữ
    /// </summary>
    public void SetTextColor(Color color)
    {
        textColor = color;
        if (locationText != null)
        {
            locationText.color = color;
        }
    }

    /// <summary>
    /// Thay đổi font size
    /// </summary>
    public void SetFontSize(float size)
    {
        fontSize = size;
        if (locationText != null)
        {
            locationText.fontSize = size;
        }
    }
}