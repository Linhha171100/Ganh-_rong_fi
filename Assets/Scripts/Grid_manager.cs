using UnityEngine;
using System.Collections.Generic;
public class Grid_manager : MonoBehaviour 
{
    public static Grid_manager Instance;

    public float cellSize = 1f;
    private HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();

    private void Awake()
    {
        Instance = this;
    }

    public Vector3 GetSnappedPosition(Vector3 worldPos, GameObject item)
    {
        Vector3 size = item.GetComponent<Renderer>().bounds.size;
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        Vector3 snappedPos = new Vector3(
            Mathf.Floor(worldPos.x / cellSize) * cellSize + (width * cellSize) / 2,
            worldPos.y,
            Mathf.Floor(worldPos.z / cellSize) * cellSize + (height * cellSize) / 2
        );

        return snappedPos;
    }

    public bool CanPlaceAt(Vector3 worldPos, GameObject item)
    {
        Vector3 size = item.GetComponent<Renderer>().bounds.size;
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        Vector2Int baseCell = WorldToGrid(worldPos);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector2Int cell = new Vector2Int(baseCell.x + x, baseCell.y + z);
                if (occupiedCells.Contains(cell)) return false;
            }
        }

        return true;
    }

    public void OccupyGrid(Vector3 worldPos, GameObject item)
    {
        Vector3 size = item.GetComponent<Renderer>().bounds.size;
        int width = Mathf.RoundToInt(size.x / cellSize);
        int height = Mathf.RoundToInt(size.z / cellSize);

        Vector2Int baseCell = WorldToGrid(worldPos);

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector2Int cell = new Vector2Int(baseCell.x + x, baseCell.y + z);
                occupiedCells.Add(cell);
            }
        }
    }

    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / cellSize);
        int z = Mathf.FloorToInt(worldPos.z / cellSize);
        return new Vector2Int(x, z);
    }
}
