using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class CharactorView : MonoBehaviour
{
    [Header("Player Info ")]
    public TextMeshProUGUI usernameText;

    public Image enegyBarImage;

    [Header("EXP")]
    public TextMeshProUGUI expText;
    public TextMeshProUGUI levelText;
    public Image expBarImage; // Image dạng Filled cho EXP Bar
    
    [Header("Money")]
    public TextMeshProUGUI USDText;
    public TextMeshProUGUI moneyText;
    
    [Header("Attributes")]
    public TextMeshProUGUI strengthText;
    public TextMeshProUGUI beautyText;
    public TextMeshProUGUI intelligenceText;

    public TextMeshProUGUI pointsText;

    [Header("Environment")]
    public TextMeshProUGUI environmentText;

    void Update()
    {
        var character = CharacterManager.Instance;
        if (character == null) return;

        if (usernameText != null)
            usernameText.text = $"{character.Username}";

        if (levelText != null)
            levelText.text = $"{character.Level}";

        if (expText != null)
            expText.text = $"{Mathf.FloorToInt(character.Exp)} / {Mathf.FloorToInt(character.ExpNext)}";

        if (USDText != null)
            USDText.text = $"{character.USD}";

        if (moneyText != null)
            moneyText.text = $"{character.Money}";

        if (strengthText != null)
            strengthText.text = $"{character.Strength}";

        if (beautyText != null)
            beautyText.text = $"{character.Beauty}";

        if (intelligenceText != null)
            intelligenceText.text = $"{character.Intelligence}";

        if (pointsText != null)
            pointsText.text = $"{character.Points}";

        // Cập nhật EXP Bar dạng Filled
        if (expBarImage != null && character.ExpNext > 0)
            expBarImage.fillAmount = Mathf.Clamp01(character.Exp / character.ExpNext);

        // Cập nhật Enegy Bar dạng Filled 
        if (enegyBarImage != null && character.EnegyMax > 0)
            enegyBarImage.fillAmount = Mathf.Clamp01(character.Enegy / character.EnegyMax);
            
        if (environmentText != null)
            environmentText.text = $"{character.Environment}";
    }
}
