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
        Debug.Log("hai ^_^");
        /*if (unit is Player)
        {
            if (unit.gameObject.GetComponent<PlayerAgentGoalandKill>() != null)
            {
                unit.gameObject.GetComponent<PlayerAgentGoalandKill>().HandleGoToGoal();
            }
            else if (unit.gameObject.GetComponent<PlayerAgent2>() != null)
            {
                unit.gameObject.GetComponent<PlayerAgent2>().HandleGoToGoal();
            }
        }   */
    }
    public void OnTriggerEnter2D(Collision2D collider)
    {
        Debug.Log("Collide");
        if (collider is Player)
        {
            if (collider.gameObject.GetComponent<PlayerAgentGoalandKill>() != null)
            {
                collider.gameObject.GetComponent<PlayerAgentGoalandKill>().HandleGoToGoal();
            }
            else if (collider.gameObject.GetComponent<PlayerAgent2>() != null)
            {
                collider.gameObject.GetComponent<PlayerAgent2>().HandleGoToGoal();
            }
        }   
    }
}
