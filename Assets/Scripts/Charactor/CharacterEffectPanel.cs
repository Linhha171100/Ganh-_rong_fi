using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Hiển thị bảng "Hiệu Quả Tổng" dựa trên các chỉ số hiện tại của nhân vật.
/// Script này chuyển đổi các chỉ số Strength / Beauty / Intelligence sang các tỷ lệ dễ đọc
/// và cập nhật Text UI (TextMeshPro) theo chu kỳ nhất định.
/// </summary>
public class CharacterEffectPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI effectText;

    [Header("Sức khỏe (Strength)")]
    [Tooltip("Giảm tiêu hao năng lượng mỗi 1 điểm Strength")]
    [SerializeField] private float healthEnergyReductionPerPoint = 0.001f; // = -0.1% cho mỗi 1 điểm
    [Tooltip("Sát thương nhận được từ mỗi 1 điểm Strength")]
    [SerializeField] private float damagePerStrengthPoint = 1f;

    [Header("Sắc đẹp (Beauty)")]
    [Tooltip("Tỷ lệ thiện cảm NPC tăng mỗi 1 điểm Beauty (đơn vị %)")]
    [SerializeField] private float beautyNpcAffinityPercentPerPoint = 0.05f; // 0.05%/beauty
    [Tooltip("Tỷ lệ rơi thêm trang phục mỗi 1 điểm Beauty (đơn vị %)")]
    [SerializeField] private float beautyFashionDropPercentPerPoint = 0.03f;

    [Header("Thông minh (Intelligence)")]
    [Tooltip("Tỷ lệ XP công việc tăng mỗi 1 điểm Intelligence (đơn vị %)")]
    [SerializeField] private float intelligenceExpBonusPercentPerPoint = 0.04f;
    [Tooltip("Tỷ lệ giảm thời gian hoàn thành nhiệm vụ mỗi 1 điểm Intelligence (đơn vị %)")]
    [SerializeField] private float intelligenceTaskSpeedPercentPerPoint = 0.02f;

    [Header("Update Settings")]
    [Tooltip("Thời gian giữa các lần cập nhật UI (giây)")]
    [SerializeField] private float updateInterval = 0.25f;

    private float elapsed;

    private void Reset()
    {
        if (effectText == null)
        {
            effectText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void Awake()
    {
        if (effectText == null)
        {
            effectText = GetComponent<TextMeshProUGUI>();
        }
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (elapsed >= updateInterval)
        {
            elapsed = 0f;
            RefreshEffects();
        }
    }

    private void RefreshEffects()
    {
        if (effectText == null)
            return;

        var character = CharacterManager.Instance;
        if (character == null)
            return;

        float health = character.Strength;
        float beauty = character.Beauty;
        float intelligence = character.Intelligence;

        float energyReductionPercent = -health * healthEnergyReductionPerPoint * 100f;
        float combatDamage = health * damagePerStrengthPoint;

        float npcAffinityPercent = beauty * beautyNpcAffinityPercentPerPoint;
        float fashionDropPercent = beauty * beautyFashionDropPercentPerPoint;

        float workExpPercent = intelligence * intelligenceExpBonusPercentPerPoint;
        float taskSpeedPercent = intelligence * intelligenceTaskSpeedPercentPerPoint;

        StringBuilder builder = new StringBuilder(256);

       
        builder.AppendLine($"• Giảm tiêu hao năng lượng:   {FormatSignedPercent(energyReductionPercent)}");
        builder.AppendLine($"• Sức mạnh chiến đấu (Damage):   {combatDamage:0.#}");
       

      
        builder.AppendLine($"• Thiện cảm NPC:   +{npcAffinityPercent:0.##}%");
        builder.AppendLine($"• Tỉ lệ nhận đồ thời trang: +{fashionDropPercent:0.##}%");


 
        builder.AppendLine($"• Tăng kinh nghiệm công việc:   +{workExpPercent:0.##}%");
        builder.AppendLine($"• Giảm thời gian hoàn thành nhiệm vụ:  -{taskSpeedPercent:0.##}%");

        effectText.text = builder.ToString();
    }

    private string FormatSignedPercent(float value)
    {
        if (Mathf.Approximately(value, 0f))
            return "0%";

        return $"{value:+0.##;-0.##}%";
    }
}

