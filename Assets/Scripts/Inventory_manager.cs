using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public GameObject[] itemPrefabs; // gán các prefab Cube trong inspector
    [SerializeField] int selectedItemIndex = -1;
    [SerializeField] GameObject previewObject;
    public Transform player;

    public List<PlacedItemInfo> placedItems = new List<PlacedItemInfo>();

    // Giới hạn số lượng mỗi loại có thể đặt (ví dụ 1 mỗi loại)
    public int maxCountPerItem = 1;

    void Start()
    {
        if (placedItems == null)
            placedItems = new List<PlacedItemInfo>();
        else
            placedItems.Clear();

        for (int i = 0; i < itemPrefabs.Length; i++)
        {
            placedItems.Add(new PlacedItemInfo
            {
                prefab = itemPrefabs[i],
                placedCount = 0,
                maxCount = maxCountPerItem,  // maxCount per item
                instance = null,
                placedTime = -1
            });
        }

        Debug.Log($"Khởi tạo {placedItems.Count} placedItems");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectItem(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectItem(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectItem(2);

        if (Input.GetKeyDown(KeyCode.Escape)) // Hủy chọn
        {
            selectedItemIndex = -1;
            if (previewObject != null) Destroy(previewObject);
        }

        // Cập nhật vị trí preview nếu đang chọn
        if (selectedItemIndex != -1)
        {
            ShowPreviewAtMouse();

            if (Input.GetMouseButtonDown(0))
            {
                TryPlaceItem();
            }
        }
    }

    public void SelectItem(int index)
    {
        if (index < 0 || index >= itemPrefabs.Length) return;

        selectedItemIndex = index;
        if (previewObject != null) Destroy(previewObject);

        previewObject = Instantiate(itemPrefabs[selectedItemIndex]);
        previewObject.GetComponent<Collider>().enabled = false;
        SetTransparent(previewObject, 0.5f);
    }

    void ShowPreviewAtMouse()
    {
        Vector3 forwardPos = player.position + player.forward * 2f + Vector3.up * 1.0f; // trước mặt player 2m
        Ray ray = new Ray(forwardPos, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5f))
        {
            Vector3 snapPos = Grid_manager.Instance.GetSnappedPosition(hit.point, itemPrefabs[selectedItemIndex]);
            previewObject.transform.position = snapPos;

            if (hit.collider.CompareTag("sidewalk"))
            {
                SetColor(previewObject, Color.green, 0.5f); // Hợp lệ
            }
            else
            {
                SetColor(previewObject, Color.red, 0.5f); // Không hợp lệ
            }
        }
        else
        {
            previewObject.transform.position = forwardPos;
            SetColor(previewObject, Color.red, 0.5f); // Không trúng gì
        }
    }

    void TryPlaceItem()
    {
        if (selectedItemIndex == -1) return;

        var itemInfo = placedItems[selectedItemIndex];
        if (itemInfo.placedCount >= itemInfo.maxCount)
        {
            Debug.Log("Đã đạt giới hạn số lượng đặt cho loại này!");
            return; // Không đặt được nữa
        }

        Vector3 forwardPos = player.position + player.forward * 2f + Vector3.up * 1.0f;
        Ray ray = new Ray(forwardPos, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5f))
        {
            if (hit.collider.CompareTag("sidewalk"))
            {
                Vector3 placePos = Grid_manager.Instance.GetSnappedPosition(hit.point, itemPrefabs[selectedItemIndex]);
                GameObject obj = Instantiate(itemPrefabs[selectedItemIndex], placePos, Quaternion.identity);

                // Cập nhật placedItems
                itemInfo.instance = obj;
                itemInfo.placedTime = Time.time;
                itemInfo.placedCount = 1; // giả sử max 1 => đặt rồi
                placedItems[selectedItemIndex] = itemInfo;

                // Hủy preview sau khi đặt
                if (previewObject != null)
                {
                    Destroy(previewObject);
                    previewObject = null;
                    selectedItemIndex = -1;
                }
            }
        }
    }

    void SetColor(GameObject obj, Color color, float alpha)
    {
        foreach (Renderer rend in obj.GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                // Không thay đổi shader, chỉ thay đổi color
                Color c = color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }

    void SetTransparent(GameObject obj, float alpha)
    {
        foreach (Renderer rend in obj.GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                // Không thay đổi shader, chỉ thay đổi alpha
                Color c = mat.color;
                c.a = alpha;
                mat.color = c;
            }
        }
    }
}

public struct PlacedItemInfo
{
    public GameObject prefab;
    public GameObject instance;
    public float placedTime;
    public int placedCount;  // số lượng đã đặt
    public int maxCount;     // số lượng tối đa được đặt

    public bool IsPlaced => placedCount > 0;

    public float TimeSincePlaced => IsPlaced ? Time.time - placedTime : 0f;
}
