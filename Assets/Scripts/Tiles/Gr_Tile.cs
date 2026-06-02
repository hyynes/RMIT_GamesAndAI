using JetBrains.Annotations;
using UnityEngine;

public class Gr_Tile
{
    // Can the node be reached (ie, no obstacle)
    public bool walkable;

    // The actual world position of the node
    public Vector2 worldPosition;

    // The grid cell of the node
    public int gridX;
    public int gridY;
    [CanBeNull] public Unit occupant;
    
    public Gr_Tile()
    {
        walkable = false;
        worldPosition = Vector2.zero;
        gridX = 0;
        gridY = 0;
        occupant = null;
    }
    
    public Gr_Tile(bool _walkable, Vector2 _worldPos, int _gridX, int _gridY, float _cost = 0)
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

    public void SetOccupant(Unit _occupant)
    {
        occupant = _occupant;
        if(occupant != null)
        {
            this.walkable = false;
        }
        else
        {
            this.walkable = true;
        }
    }

    public void RemoveOccupant()
    {
        if(occupant == null)
        {
            this.walkable = true;
        }
    }
}