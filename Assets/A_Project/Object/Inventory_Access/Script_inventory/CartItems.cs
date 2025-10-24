using UnityEngine;

[CreateAssetMenu(menuName = "Game/Character/CartItems")]
public class CartItems : ScriptableObject
{
    [Header("Basic Info")]
        public string id;                    // Unique ID (e.g., "hat_001")
        public string displayName;           // Tên hiển thị

        [Header("Visual")]
        public GameObject prefab;           // Prefab của Xe Hàng
        public Sprite thumbnail;            // Ảnh thumbnail

        [Header("Carts Settings")]

        public int maxStack = 1;           // Số lượng tối đa có thể stack (1 cho xe hàng)

        public bool stackable = false; // Mặc định là không thể stack

        [Header("Value Cart")]
        public float priceCart;             // Giá mua của xe hàng
        public int EXPCart;                 // EXP gốc của xe hàng

		[Header("Placement Timer")]
		public float activeDurationSeconds = 10f; // Thời gian hoạt động sau khi đặt (đếm ngược về 0)

        [Header("Calculated Values - Auto Updated")]
		[SerializeField] private float TimeCart = 10;       // Thời gian thu hoạch (calculated)
		[SerializeField] private float AfterMoneyCart;      // Tiền sau khi thu hoạch (calculated)
		[SerializeField] private int AfterEXPCart;          // EXP sau khi thu hoạch (calculated)

		// Công thức: tăng 30% so với gốc
		const float BonusMultiplier = 1.3f;

		void OnValidate()
		{
			UpdateCalculatedValues();
		}

		void Awake()
		{
			UpdateCalculatedValues();
		}

		[ContextMenu("Recalculate After Values")]
		public void UpdateCalculatedValues()
		{
			AfterMoneyCart = priceCart * BonusMultiplier;
			AfterEXPCart = Mathf.CeilToInt(EXPCart * BonusMultiplier);
		}

		public float GetAfterMoneyCart() => AfterMoneyCart;
		public int GetAfterEXPCart() => AfterEXPCart;

}
