using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    // Cộng bonus từ item trang bị
    public void ApplyItemBonus(CharacterItems item)
    {
        Strength += item.healthBonus;
        Intelligence += item.intelligenceBonus;
        Beauty += item.beautyBonus;

        if (item.isSpecialDocument && PlacementPointManager.Instance != null)
        {
            PlacementPointManager.Instance.SetAllDangerLevels(0);
        }
    }

    // Trừ bonus khi bỏ trang bị
    public void RemoveItemBonus(CharacterItems item)
    {
        Strength -= item.healthBonus;
        Intelligence -= item.intelligenceBonus;
        Beauty -= item.beautyBonus;

        if (item.isSpecialDocument && PlacementPointManager.Instance != null)
        {
            PlacementPointManager.Instance.ResetAllDangerLevelsToDefault();
        }
    }
    public static CharacterManager Instance { get; private set; }

    // Thông số nhân vật
    [Header("Player Info ")]
    public string Username;

    [Header("Enegy")]
    public float Enegy = 100f; // Năng lượng hiện tại
    public float EnegyMax = 100f; // Năng lượng tối đa
    public float Distance = 50f; // Quãng đường di chuyển tối đa (m)
    public float EnegyConsumptionRate = 1f; // Tỷ lệ tiêu hao năng lượng (điểm/mét)
    

    //EXP
    [Header("EXP")]
    public int Level = 1;  // Level hiện tại
    public float Exp = 0f; // kinh nghiem hien tai
    public float ExpBase = 100f;  // Kinh nghiệm cơ bản
    public float ExpNext = 100f; // Kinh nghiệm cần để lên cấp tiếp theo
    [Range(1.5f, 3.0f)]
    public float K = 2.0f; // Hệ số tăng trưởng kinh nghiệm (1.5 - 3.0)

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

    void Update()
    {
        CheckLevelUp();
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
        // Load save at startup
        LoadCharacter();
        // Initialize EXP system
        InitializeExpSystem();
    }
    // Tính EXP cần để lên level tiếp theo theo công thức: EXPnext = EXPbase × Level^K
    public float CalculateExpForNextLevel()
    {
        return ExpBase * Mathf.Pow(Level, K);
    }

    // Kiểm tra và xử lý lên level
    void CheckLevelUp()
    {
        if (Exp >= ExpNext)
        {
            LevelUp();
        }
    }

    // Xử lý lên level
    void LevelUp()
    {
        Level++;
        Exp -= ExpNext; // Trừ EXP đã dùng để lên level
        ExpNext = CalculateExpForNextLevel(); // Tính EXP cần cho level tiếp theo
        
        // Có thể thêm bonus khi lên level ở đây
        OnLevelUp();
    }

    // Event khi lên level (có thể override hoặc subscribe)
    protected virtual void OnLevelUp()
    {
        Debug.Log($"Level Up! New Level: {Level}, EXP needed for next level: {ExpNext}");
        // Có thể thêm bonus attributes, skill points, etc.
    }

    // Thêm EXP cho nhân vật
    public void AddExp(float expAmount)
    {
        Exp += expAmount;
        Debug.Log($"Gained {expAmount} EXP. Current EXP: {Exp}/{ExpNext}");
    }

    // Khởi tạo EXP system
    void InitializeExpSystem()
    {
        ExpNext = CalculateExpForNextLevel();
    }

    public void SaveCharacter()
    {
        GameSaveData data;
        if (!SaveSystem.TryLoad(out data)) data = new GameSaveData();
        data.character.Money = Money;
        data.character.Exp = Exp;
        data.character.Level = Level;
        data.character.ExpNext = ExpNext;
        SaveSystem.Save(data);
    }

    public void LoadCharacter()
    {
        GameSaveData data;
        if (!SaveSystem.TryLoad(out data)) return;
        Money = data.character.Money;
        Exp = data.character.Exp;
        Level = data.character.Level;
        // Nếu có ExpNext trong save thì load, không thì tính lại
        if (data.character.ExpNext > 0)
            ExpNext = data.character.ExpNext;
        else
            ExpNext = CalculateExpForNextLevel();
    }
}
