using UnityEngine;
using UnityEngine.Events;
#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
using TMPro;
#endif

public class CartTimerUI : MonoBehaviour
{
    [Header("References")]
    public CartPlacementTimer timer; // Tự tìm nếu null (trên chính cart hoặc parent)
#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
    public TextMeshProUGUI text;     // Kéo thả TextMeshProUGUI vào đây
    [Header("Reward Texts (Optional)")]
    public TextMeshProUGUI moneyText;   // Text hiển thị tiền sau thu hoạch
    public TextMeshProUGUI expText;     // Text hiển thị EXP sau thu hoạch
#endif
    private CartPlacedContext context;

    [Header("Display Settings")]
    public string prefix = "";           // Ví dụ: "Còn lại: "
    public string timeFormat = "{0:00}:{1:00}"; // mm:ss
    public string finishedText = "00:00";
    public bool hideWhenStopped = false;

    void Awake()
    {
        context = GetComponentInParent<CartPlacedContext>();
        if (timer == null)
        {
            timer = GetComponentInParent<CartPlacementTimer>();
        }

#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
        if (text == null)
        {
            text = GetComponentInChildren<TextMeshProUGUI>();
        }
#endif
    }

    void OnEnable()
    {
        if (context == null)
        {
            context = GetComponentInParent<CartPlacedContext>();
        }
        if (timer != null)
        {
            timer.onTimerStarted.AddListener(HandleStarted);
            timer.onTimerTick.AddListener(HandleTick);
            timer.onTimerFinished.AddListener(HandleFinished);
        }
        UpdateVisibility();
        if (timer != null && timer.IsRunning())
        {
            HandleTick(timer.GetRemaining());
        }
    }

    void OnDisable()
    {
        if (timer != null)
        {
            timer.onTimerStarted.RemoveListener(HandleStarted);
            timer.onTimerTick.RemoveListener(HandleTick);
            timer.onTimerFinished.RemoveListener(HandleFinished);
        }
    }

    void HandleStarted()
    {
        UpdateVisibility();
    }

    void HandleTick(float remaining)
    {
#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
        if (text != null)
        {
            int minutes = Mathf.FloorToInt(remaining / 60f);
            int seconds = Mathf.FloorToInt(remaining % 60f);
            text.text = prefix + string.Format(timeFormat, minutes, seconds);
        }
#endif
    }

    void HandleFinished()
    {
#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
        if (text != null)
        {
            text.text = prefix + finishedText;
        }

        // Hiển thị tiền/EXP sau thu hoạch (nếu có context và text)
        if (context == null)
        {
            context = GetComponentInParent<CartPlacedContext>();
        }
        if (context != null && context.cartItem != null)
        {
            if (moneyText != null)
            {
                moneyText.text = $"{Mathf.FloorToInt(context.cartItem.GetAfterMoneyCart())}";
                moneyText.gameObject.SetActive(true);
            }
            if (expText != null)
            {
                expText.text = $"{context.cartItem.GetAfterEXPCart()} EXP";
                expText.gameObject.SetActive(true);
            }
        }
#endif
        UpdateVisibility();
    }

    void UpdateVisibility()
    {
#if TMP_PRESENT || UNITY_2018_3_OR_NEWER
        if (text != null)
        {
            text.gameObject.SetActive(!(hideWhenStopped && (timer == null || !timer.IsRunning())));
        }
        // Ẩn reward texts khi timer đang chạy
        bool showRewards = timer != null && !timer.IsRunning();
        if (moneyText != null) moneyText.gameObject.SetActive(showRewards && moneyText.text.Length > 0);
        if (expText != null) expText.gameObject.SetActive(showRewards && expText.text.Length > 0);
#endif
    }
}


