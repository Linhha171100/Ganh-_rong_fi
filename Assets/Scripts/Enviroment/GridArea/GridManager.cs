using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    // Danh sách các điểm đặt vật phẩm (kéo các Transform vào Inspector)
    public List<Transform> placePoints; 
    // Mảng trạng thái đã đặt vật phẩm tại từng point
    private bool[] pointOccupied;

    private void Awake()
    {
        Instance = this;
        // Khởi tạo mảng trạng thái chiếm point
        if (placePoints != null && placePoints.Count > 0)
            pointOccupied = new bool[placePoints.Count];
    }

    // Tìm point gần nhất chưa bị chiếm so với vị trí chuột
    public int GetNearestFreePoint(Vector3 mousePos)
    {
        int nearest = -1;
        float minDist = float.MaxValue;
        for (int i = 0; i < placePoints.Count; i++)
        {
            if (pointOccupied[i]) continue; // Bỏ qua point đã bị chiếm
            float dist = Vector3.Distance(mousePos, placePoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = i;
            }
        }
        return nearest;
    }

    // Kiểm tra point có hợp lệ để đặt không (chưa bị chiếm)
    public bool CanPlaceAtPoint(int index)
    {
        return index >= 0 && index < placePoints.Count && !pointOccupied[index];
    }

    // Đặt vật phẩm vào point chỉ định, đánh dấu đã chiếm
    public void PlaceAtPoint(int index, GameObject prefab)
    {
        if (!CanPlaceAtPoint(index)) return;
        Instantiate(prefab, placePoints[index].position, Quaternion.Euler(0, 90, 0));
        pointOccupied[index] = true;
    }
}
