using System.Collections.Generic;
using UnityEngine;

public enum E_Direction
{
    Up,
    Down,
    Left,
    Right
}

// might not use this later on depending on implementation (this was just a ballpark idea tbh)
public enum E_AttackState
{
    Inactive,
    Channeling,
    Attacking
}


[CreateAssetMenu]
public class Attack : ScriptableObject
{
    //public Grid grid;
    
    public List<AttackPattern> patterns = new List<AttackPattern>();
    public E_AttackState attackState = E_AttackState.Inactive;

    // this bool determines if the attack's range is dependent on the direction it faces or not
    public bool isOmnidirectional = false;
    
    // this method returns a list of gridtiles that will be affected by the attack
    // assume patterns[0] = up, patterns[1] = down, patterns[2] = left, patterns[3] = right
    public List<GridTile> getAreaOfEffect(E_Direction dir, Grid grid, GridTile parentPosition)
    {
        List<GridTile> effectRange = new List<GridTile>();
        List<Vector2Int> pattern = null;
        
        if (isOmnidirectional)
        {
            pattern = patterns[0].pattern;
        }
        else
        {
            if (dir == E_Direction.Up)
            {
                pattern = patterns[0].pattern;
            }
            else if (dir == E_Direction.Down)
            {
                pattern = patterns[1].pattern;
            }
            else if (dir == E_Direction.Left)
            {
                pattern = patterns[2].pattern;
            }
            else if (dir == E_Direction.Right)
            {
                pattern = patterns[3].pattern;
            }   
        }

        foreach (Vector2Int v in pattern)
        {
            int x = parentPosition.gridX + v.x;
            int y = parentPosition.gridY + v.y;
            
            Debug.Log("parentPosition x is " + parentPosition.gridX + ", y is " + parentPosition.gridY);
            Debug.Log("x is " + x +  ", y is " + y);
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(x, y)));
        }
        
        return effectRange;
    }

    public void executeAttack(List<GridTile> effectRange)
    {
        foreach (GridTile t in effectRange)
        {
            if (t.occupant != null)
            {
                t.occupant.TakeDamage();
            }
        }
    }

    public Vector2[] showAttackRange(GridTile currentPosition, Grid currentGrid)
    {
        // 4 locations start blinking and then you have to press wasd to select one of them
        // marking the available attacking range of the player
        Debug.Log(currentPosition.worldPosition);
        Vector2 rangeTop = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
        Vector2 rangeBottom = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
        Vector2 rangeRight = new Vector2(currentPosition.gridX+1, currentPosition.gridY);
        Vector2 rangeLeft = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
        Vector2[] ranges = new Vector2[] {rangeTop, rangeBottom, rangeRight, rangeLeft};
        return ranges;
    }
}
