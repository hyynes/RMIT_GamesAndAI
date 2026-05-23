using System.Collections.Generic;
using UnityEngine;

public enum E_Direction
{
    Up,
    Down,
    Left,
    Right
}

public enum E_AttackState
{
    Inactive,
    Channeling,
    Attacking
}

[System.Serializable]
public class Attack : ScriptableObject
{
    //public Grid grid;

    public List<GridTile> effectRange = new List<GridTile>();
    public E_AttackState attackState = E_AttackState.Inactive;

    public virtual List<GridTile> getAreaOfEffect(E_Direction dir, List<Vector2Int> pattern) { return null; }

    public void executeAttack()
    {
        foreach (GridTile t in effectRange)
        {
            if (t.occupant != null)
            {
                t.occupant.TakeDamage();
            }
        }
    }
     public virtual GridTile[] showAttackRange(GridTile currentPosition, Grid currenGrid)
    {
        return new GridTile[0];
    } 
}
