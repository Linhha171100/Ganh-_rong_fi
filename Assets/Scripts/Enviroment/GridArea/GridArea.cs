using UnityEngine;
//using Ganh_Rong.Constants;

public class SidewalkArea : MonoBehaviour
{
    [Header("Mức độ nguy hiểm (0-100%)")]
    [Range(0, 100)]
    public int dangerLevel = 0;

    [Header("Hệ số thuận lợi cho từng loại thực phẩm")]
    public FoodTypeMultiplier[] foodTypeMultipliers;

    // Lấy hệ số thuận lợi theo loại thực phẩm
    public float GetFoodMultiplier(string foodType)
    {
        // Nên sử dụng FoodTypes.SugarcaneJuice, FoodTypes.Coffee, ... để truyền vào
        foreach (var ft in foodTypeMultipliers)
        {
            if (ft.foodType == foodType)
                return ft.multiplier;
        }
        return 1f; // Mặc định nếu không có
    }

    // Tính hệ số thu nhập tổng hợp (có thể dùng trong công thức tính tiền)
    public float CalculateIncomeMultiplier(string foodType)
    {
        float baseMultiplier = GetFoodMultiplier(foodType);
        float dangerBonus = 1f + (dangerLevel / 100f); // Nguy hiểm càng cao, thu nhập càng tăng
        return baseMultiplier * dangerBonus;
    }
}
