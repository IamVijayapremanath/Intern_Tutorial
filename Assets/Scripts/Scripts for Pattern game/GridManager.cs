using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 1;
    public int height = 1;
    public float cellSize = 0.1f;

    public bool IsInsideGrid(Vector2Int position)
    {
        return position.x >= 0 && position.y >= 0 && position.x < width && position.y < height;
    }

    public Vector3 GridToWorld(Vector2Int position)
    {
        return new Vector3(position.x * cellSize, position.y * cellSize, 0);
    }

    public  Vector2Int WorldToGrid(Vector3 position)
    {
        return new Vector2Int(Mathf.RoundToInt(position.x / cellSize), 
            Mathf.RoundToInt(position.y / cellSize)
            );
    }
}
