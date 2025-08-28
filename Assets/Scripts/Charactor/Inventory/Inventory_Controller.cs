using UnityEngine;

/// <summary>
/// Controller xử lý tương tác người chơi với hệ thống inventory.
/// </summary>
public class InventoryController : MonoBehaviour
{
    public GameObject[] itemPrefabs;   // Prefab của các vật phẩm có thể đặt
    public Transform player;           // Tham chiếu đến vị trí người chơi
    public int maxCountPerItem = 1;    // Giới hạn đặt mỗi loại

    InventoryModel model;
    InventoryView view;

    int selectedItemIndex = -1; // -1 nghĩa là chưa chọn item nào

    void Start()
    {
        // Khởi tạo model và view
        model = new InventoryModel(itemPrefabs, maxCountPerItem);
        view = new InventoryView();
    }

    void Update()
    {
        HandleInput();

        if (selectedItemIndex != -1)
        {
            HandlePreview();

            if (Input.GetMouseButtonDown(0))
            {
                TryPlaceItem();
            }
        }
    }

    /// <summary>
    /// Xử lý phím số và ESC để chọn/hủy vật phẩm.
    /// </summary>
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectItem(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectItem(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectItem(2);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            selectedItemIndex = -1;
            view.DestroyPreview();
        }
    }

    /// <summary>
    /// Khi chọn item, tạo preview tương ứng.
    /// </summary>
    void SelectItem(int index)
    {
        if (index < 0 || index >= itemPrefabs.Length) return;

        selectedItemIndex = index;
        view.CreatePreview(itemPrefabs[selectedItemIndex]);
    }

    /// <summary>
    /// Hiển thị vị trí preview phía trước người chơi và kiểm tra tính hợp lệ.
    /// </summary>
    void HandlePreview()
    {
        Vector3 forwardPos = player.position + player.forward * 2f + Vector3.up * 1f;
        Ray ray = new Ray(forwardPos, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5f))
        {
            Vector3 snapPos = GridManager.Instance.GetSnappedPosition(hit.point, itemPrefabs[selectedItemIndex]);
            view.UpdatePreviewPosition(snapPos);

            if (hit.collider.CompareTag("sidewalk"))
                view.UpdatePreviewColor(Color.green, 0.5f);
            else
                view.UpdatePreviewColor(Color.red, 0.5f);
        }
        else
        {
            view.UpdatePreviewPosition(forwardPos);
            view.UpdatePreviewColor(Color.red, 0.5f);
        }
    }

    /// <summary>
    /// Thực hiện đặt item nếu vị trí hợp lệ.
    /// </summary>
    void TryPlaceItem()
    {
        if (!model.CanPlaceItem(selectedItemIndex)) return;

        Vector3 forwardPos = player.position + player.forward * 2f + Vector3.up * 1f;
        Ray ray = new Ray(forwardPos, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 5f))
        {
            if (hit.collider.CompareTag("sidewalk"))
            {
                Vector3 placePos = GridManager.Instance.GetSnappedPosition(hit.point, itemPrefabs[selectedItemIndex]);
                GameObject obj = Instantiate(itemPrefabs[selectedItemIndex], placePos, Quaternion.identity);
                model.PlaceItem(selectedItemIndex, obj);

                view.DestroyPreview();
                selectedItemIndex = -1;
            }
        }
    }
}
