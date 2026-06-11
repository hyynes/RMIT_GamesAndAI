using JetBrains.Annotations;
using UnityEngine;

public class Gr_Tile
{
    // Can the node be reached (ie, no obstacle)
    public bool walkable;

    // The actual world position of the node
    public Vector2 worldPosition;
    
    [CanBeNull] public Unit occupant;
    
    public Gr_Tile()
    {
        walkable = false;
        worldPosition = Vector2.zero;
        occupant = null;
    }
    
    public Gr_Tile(bool _walkable, Vector2 _worldPos, float _cost = 0)
    {
        walkable = _walkable;
        worldPosition = _worldPos;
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
    
    public virtual void OnEnter(Unit unit) { }
}