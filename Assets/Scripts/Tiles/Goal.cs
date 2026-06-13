using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;

public class Goal : Gr_Tile
{
    public Goal(Vector2 _worldPos)
    {
        walkable = true;
        worldPosition = _worldPos;
    }
    
    public override void OnEnter(Unit unit)
    {
        // Debug.Log("This on enter called by type: " + unit);
        
        if (unit is Player)
        {
            if (unit.gameObject.GetComponent<PlayerAgentGoalandKill>() != null)
            {
                unit.gameObject.GetComponent<PlayerAgentGoalandKill>().HandleGoToGoal();
            }
            else if (unit.gameObject.GetComponent<PlayerAgent2>() != null)
            {
                unit.gameObject.GetComponent<PlayerAgent2>().HandleGoToGoal();
            }
            else
            {
                GameStateManager.instance.MoveToNextFloor();
            }
        } 
    }
}
