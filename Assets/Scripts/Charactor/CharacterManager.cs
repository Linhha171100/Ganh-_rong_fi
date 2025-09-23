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
    public float Strength = 100f;
    public float Beauty = 100f;
    public float Intelligence = 100f;
    public float Points = 10f; 

    [Header("Environment")]
    public string Environment = "Khu Phố";

    void update()
    {
        NextToLevel();
        
        
        // if (inputTake && targetObject != null)
        // {
        //     Destroy(targetObject);
        //     Money += 1f;
        //     Exp += 2f;
        //     targetObject = null;
        // }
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
           
        }
}
