using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    // Singleton để truy cập GridManager từ nơi khác
    public static GridManager Instance;

    // Kích thước mỗi ô trong lưới (theo mét)
    public float cellSize = 1f;

    // Danh sách các ô đã bị chiếm (occupied)
    private HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();

    private void Awake()
    {
        // Gán thể hiện duy nhất cho singleton
        Instance = this;
    }

    /// <summary>
    /// Trả về vị trí được snap (gắn khít vào lưới) gần nhất theo kích thước vật thể.
    /// </summary>
    public Vector3 GetSnappedPosition(Vector3 worldPos, GameObject item)
    {
        // Lấy kích thước thực tế của object
        Vector3 size = item.GetComponent<Renderer>().bounds.size;

        // Tính số ô lưới mà object chiếm theo chiều ngang (x) và dọc (z)
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        // Tính toán vị trí đã được snap vào tâm của khu vực chiếm
        Vector3 snappedPos = new Vector3(
            Mathf.Floor(worldPos.x / cellSize) * cellSize + (width * cellSize) / 2,
            worldPos.y, // giữ nguyên độ cao
            Mathf.Floor(worldPos.z / cellSize) * cellSize + (height * cellSize) / 2
        );

        return snappedPos;
    }

    /// <summary>
    /// Kiểm tra xem có thể đặt object tại vị trí worldPos không.
    /// </summary>
    public bool CanPlaceAt(Vector3 worldPos, GameObject item)
    {
        Vector3 size = item.GetComponent<Renderer>().bounds.size;
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        // Xác định ô lưới gốc nơi object sẽ được đặt
        Vector2Int baseCell = WorldToGrid(worldPos);

        // Duyệt qua các ô mà object chiếm
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector2Int cell = new Vector2Int(baseCell.x + x, baseCell.y + z);

                // Nếu ô đã bị chiếm → không thể đặt
                if (occupiedCells.Contains(cell)) return false;
            }
        }

        // Không bị trùng bất kỳ ô nào → có thể đặt
        return true;
    }

    /// <summary>
    /// Đánh dấu các ô lưới là "bị chiếm" bởi object tại vị trí worldPos.
    /// </summary>
    public void OccupyGrid(Vector3 worldPos, GameObject item)
    {
        Vector3 size = item.GetComponent<Renderer>().bounds.size;
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        Vector2Int baseCell = WorldToGrid(worldPos);

        // Duyệt qua các ô mà object chiếm và đánh dấu là đã bị chiếm
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector2Int cell = new Vector2Int(baseCell.x + x, baseCell.y + z);
                occupiedCells.Add(cell);
            }
        }
    }

    /// <summary>
    /// Chuyển đổi vị trí thế giới thành tọa độ lưới (ô lưới).
    /// </summary>
    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / cellSize);
        int z = Mathf.FloorToInt(worldPos.z / cellSize);
        return new Vector2Int(x, z);
    }
}
