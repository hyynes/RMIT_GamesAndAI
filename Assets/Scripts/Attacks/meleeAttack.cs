using System.Collections.Generic;
using UnityEditor.Shaders;
using UnityEngine;

[CreateAssetMenu(menuName = "Attacks")]
public class MeleeAttack : Attack
{
    // not gonna refactor this one yet (idk what it really does)
    public override Vector2[] showAttackRange(GridTile currentPosition, Grid currentGrid)
    {
        // 4 locations start blinking and then you have to press wasd to select one of them
        // marking the available attacking range of the player
        
        Vector2 rangeTop = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
        Vector2 rangeBottom = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
        Vector2 rangeRight = new Vector2(currentPosition.gridX+1, currentPosition.gridY);
        Vector2 rangeLeft = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
        Vector2[] ranges = new Vector2[] {rangeTop, rangeBottom, rangeRight, rangeLeft};
        return ranges;
    }
}
