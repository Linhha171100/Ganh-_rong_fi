using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    // Thông số nhân vật
    [Header("Player Info ")]
    public string Username;

    [Header("Enegy")]
    public float Enegy = 100f; // Năng lượng hiện tại
    public float EnegyMax = 100f; // Năng lượng tối đa
    public float Distance = 50f; // Quãng đường di chuyển tối đa (m)
    public float EnegyConsumptionRate = 1f; // Tỷ lệ tiêu hao năng lượng (điểm/mét)
    public float EnegyRecoveryRate = 5f; // Tốc độ hồi năng lượng (điểm/giây)

    //EXP
    [Header("EXP")]
    public int Level = 1;  // Level hiện tại
    public float Exp = 0f; // kinh nghiem hien tai
    public float ExpBase = 100f;  // Kinh nghiệm cơ bản
    public float ExpNext = 1000f; // Kinh nghiệm cần để lên cấp tiếp theo
    public float K= 1f; // Hệ số tăng trưởng kinh nghiệm

    // Money
    [Header("Money")]
    public float Money = 100f;
    public float USD = 0f;

    // Attributes Player
    [Header("Attributes")]
    public float Strength = 1f;      // Sức mạnh
    public float Beauty = 1f;        // Sắc đẹp
    public float Intelligence = 1f;  // Trí tuệ

    public float Points = 10f;        // Điểm phân bổ thuộc tính

    void Update()
    {
        NextToLevel();

    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
     void NextToLevel()
        {
            // Kiểm tra lên level
            if (Exp >= ExpNext)
            {
                Level++;
                Exp -= ExpNext;
                ExpNext = ExpBase * Mathf.Pow(K, Level); // Tính lại exp cần cho level tiếp theo
                Points += 1; // Cộng thêm 1 điểm khi lên level
                // Có thể thêm hiệu ứng/thông báo lên level ở đây
            }
        }
}
