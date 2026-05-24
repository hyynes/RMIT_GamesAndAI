using UnityEngine;
[CreateAssetMenu()]
public class rangeAttack:Attack
{
    public override Vector2[] showAttackRange(GridTile currentPosition , Grid currentGrid)
    {
        // 4 locations start blinking and then you have to press wasd to select one of them
        // marking the available attacking range of the player
        Debug.Log(currentPosition.worldPosition);
        Vector2 rangeTop = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
        Vector2 rangeBottom = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
        Vector2 rangeRight = new Vector2(currentPosition.gridX+1, currentPosition.gridY);
        Vector2 rangeLeft = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
        Vector2[] ranges = new Vector2[] {rangeTop, rangeBottom, rangeRight, rangeLeft};
        //Debug.Log("Current Position");
        //Debug.Log("Top: " + rangeTop);
        //Debug.Log("Bottom: " + rangeBottom);
        //Debug.Log("Left: " +rangeLeft);
        //Debug.Log("Right: " +rangeRight);
        //Debug.DrawLine(currentBody.position, rangeTop, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeBottom, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeRight, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeLeft, Color.green, 5.0f);
        return ranges;
    }
    public void shoot(Grid grid, Vector2 startingPoint, E_Direction direction)
    {
        Debug.Log("Current attack: " + startingPoint);
        
        // Shoot for all directions
        //Top
        if(direction == E_Direction.Up)
        {
          for(int i = 0 ; i<5; i++)
            {
                effectRange.Add(grid.NodeFromWorldPoint(new Vector2(startingPoint.x, startingPoint.y +i) ));
                Debug.Log("Added" + new Vector2(startingPoint.x, startingPoint.y +i));
            }  
        }
        // bottom
        else if (direction == E_Direction.Down)
        {
            for (int i = 0 ; i < 5 ; i++)
            {
                effectRange.Add(grid.NodeFromWorldPoint(new Vector2(startingPoint.x, startingPoint.y -i) ));
                Debug.Log("Added :" +new Vector2(startingPoint.x, startingPoint.y -i));
            }
        }
        // right
        else if (direction == E_Direction.Right)
        {
            for (int i = 0 ; i < 5 ; i++)
            {
                effectRange.Add(grid.NodeFromWorldPoint(new Vector2(startingPoint.x+i, startingPoint.y ) ));
                Debug.Log("Added:" + new Vector2(startingPoint.x+i, startingPoint.y));
            }
        }
        // left
        else if (direction == E_Direction.Left)
        {
            for (int i = 0 ; i < 5 ; i++)
            {
                effectRange.Add(grid.NodeFromWorldPoint(new Vector2(startingPoint.x-i, startingPoint.y ) ));
                Debug.Log("Added:" + new Vector2(startingPoint.x-i, startingPoint.y));

            }
        }
    }

}
