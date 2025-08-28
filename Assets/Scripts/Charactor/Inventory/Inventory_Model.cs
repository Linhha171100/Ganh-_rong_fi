using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Model lưu trữ thông tin về các vật phẩm đã được đặt và quản lý số lượng.
/// </summary>
public class InventoryModel
{
    public List<PlacedItemInfo> placedItems;      // Danh sách vật phẩm đã được đặt
    public GameObject[] itemPrefabs;              // Các prefab vật phẩm có thể đặt
    public int maxCountPerItem;                   // Số lượng tối đa mỗi loại vật phẩm

    public InventoryModel(GameObject[] itemPrefabs, int maxCountPerItem)
    {
        this.itemPrefabs = itemPrefabs;
        this.maxCountPerItem = maxCountPerItem;
        InitializePlacedItems();
    }

    /// <summary>
    /// Khởi tạo danh sách các vật phẩm được theo dõi (chưa đặt).
    /// </summary>
    void InitializePlacedItems()
    {
        placedItems = new List<PlacedItemInfo>();
        for (int i = 0; i < itemPrefabs.Length; i++)
        {
            placedItems.Add(new PlacedItemInfo
            {
                prefab = itemPrefabs[i],
                placedCount = 0,
                maxCount = maxCountPerItem,
                instance = null,
                placedTime = -1
            });
        }
    }

    /// <summary>
    /// Kiểm tra xem vật phẩm có thể đặt thêm không.
    /// </summary>
    public bool CanPlaceItem(int index)
    {
        return placedItems[index].placedCount < placedItems[index].maxCount;
    }

    /// <summary>
    /// Cập nhật trạng thái vật phẩm khi đã đặt.
    /// </summary>
    public void PlaceItem(int index, GameObject instance)
    {
        var itemInfo = placedItems[index];
        itemInfo.instance = instance;
        itemInfo.placedCount = 1;
        itemInfo.placedTime = Time.time;
        placedItems[index] = itemInfo;
    }
}

/// <summary>
/// Cấu trúc thông tin của vật phẩm được đặt trong scene.
/// </summary>
public class PlacedItemInfo
{
    public GameObject prefab;      // Prefab tương ứng
    public GameObject instance;    // Instance được tạo ra trong scene
    public float placedTime;       // Thời điểm đặt
    public int placedCount;        // Đã đặt bao nhiêu cái
    public int maxCount;           // Giới hạn số lượng có thể đặt

    public bool IsPlaced => placedCount > 0;
    public float TimeSincePlaced => IsPlaced ? Time.time - placedTime : 0f;
}
