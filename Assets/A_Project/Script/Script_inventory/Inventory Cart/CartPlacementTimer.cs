using UnityEngine;
using UnityEngine.Events;

public class CartPlacementTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float durationSeconds = 10f; // Được gán từ CartItems khi đặt

    [Header("Events")]
    public UnityEvent onTimerStarted;
    public UnityEvent<float> onTimerTick; // giá trị còn lại
    public UnityEvent onTimerFinished;

    private float remaining;
    private bool isRunning;

    public void StartTimer(float seconds)
    {
        durationSeconds = seconds;
        remaining = Mathf.Max(0f, seconds);
        isRunning = remaining > 0f;
        if (isRunning)
        {
            onTimerStarted?.Invoke();
            // Nếu có UI nằm trong con, đảm bảo nó cập nhật lần đầu
            var ui = GetComponentInChildren<CartTimerUI>();
            if (ui != null)
            {
                ui.SendMessage("HandleTick", remaining, SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    public void PrepareTimer(float seconds)
    {
        durationSeconds = seconds;
        remaining = Mathf.Max(0f, seconds);
        isRunning = false;

        onTimerTick?.Invoke(remaining);

        var ui = GetComponentInChildren<CartTimerUI>();
        if (ui != null)
        {
            ui.SendMessage("HandleTick", remaining, SendMessageOptions.DontRequireReceiver);
            ui.SendMessage("UpdateVisibility", SendMessageOptions.DontRequireReceiver);
        }

        var harvestable = GetComponent<CartHarvestable>();
        if (harvestable != null)
        {
            harvestable.SetReady(false);
        }
    }

    void Update()
    {
        if (!isRunning) return;
        remaining -= Time.deltaTime;
        if (remaining < 0f) remaining = 0f;

        onTimerTick?.Invoke(remaining);

        if (remaining <= 0f)
        {
            isRunning = false;
            onTimerFinished?.Invoke();

            // Nếu có CartHarvestable cùng object, bật trạng thái sẵn sàng thu hoạch
            var harvestable = GetComponent<CartHarvestable>();
            if (harvestable != null)
            {
                harvestable.SetReady(true);
            }

            // Bảo đảm UI hiển thị phần thưởng khi vừa kết thúc
            var ui = GetComponentInChildren<CartTimerUI>();
            if (ui != null)
            {
                ui.SendMessage("HandleFinished", SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    public float GetRemaining() => remaining;
    public bool IsRunning() => isRunning;
}


