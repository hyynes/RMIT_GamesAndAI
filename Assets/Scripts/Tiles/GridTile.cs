using UnityEngine;

public class GridTile
{
    // Can the node be reached (ie, no obstacle)
    public bool walkable;

    // The actual world position of the node
    public Vector2 worldPosition;

    // The grid cell of the node
    public int gridX;
    public int gridY;
    
    public GridTile()
    {
        walkable = false;
        worldPosition = Vector2.zero;
        gridX = 0;
        gridY = 0;
    }
    
    public GridTile(bool _walkable, Vector2 _worldPos, int _gridX, int _gridY, float _cost = 0)
    {
        walkable = _walkable;
        worldPosition = _worldPos;
        gridX = _gridX;
        gridY = _gridY;
    }

    public void UpdateGridPosition(Vector2 pos)
    {
        worldPosition = pos;
        gridY = Mathf.RoundToInt(pos.y);
        gridX = Mathf.RoundToInt(pos.x);
    }
}