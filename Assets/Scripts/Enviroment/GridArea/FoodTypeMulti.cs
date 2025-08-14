using UnityEngine;

[System.Serializable]
public class FoodTypeMultiplier : MonoBehaviour
{
    public string foodType; // Sử dụng Constants.FoodTypes để gán
    [Range(0.1f, 2f)]
    public float multiplier = 1f;
}
