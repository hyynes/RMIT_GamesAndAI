using UnityEngine;
[CreateAssetMenu()]
public class MeleeAttack : Attack
{
    //public GridTile currentPosition;
    //public Grid grid;

    //public LineRenderer attackLine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        
    }

    public override GridTile[] showAttackRange(GridTile currentPosition , Grid currentGrid)
    {
        // 4 locations start blinking and then you have to press wasd to select one of them
        // marking the available attacking range of the player
        Debug.Log(currentPosition.worldPosition);
        Vector3 rangeTop = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
        Vector3 rangeBottom = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
        Vector3 rangeRight = new Vector2(currentPosition.gridX+1, currentPosition.gridY);
        Vector3 rangeLeft = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
        GridTile[] ranges = new GridTile[] {currentGrid.NodeFromWorldPoint(rangeTop), currentGrid.NodeFromWorldPoint(rangeBottom), currentGrid.NodeFromWorldPoint(rangeRight), currentGrid.NodeFromWorldPoint(rangeLeft)};
        Debug.Log("Current Position" + currentPosition.worldPosition);
        Debug.Log("Top: " + rangeTop);
        Debug.Log("Bottom: " + rangeBottom);
        Debug.Log("Left: " +rangeLeft);
        Debug.Log("Right: " +rangeRight);
        //Debug.DrawLine(currentBody.position, rangeTop, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeBottom, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeRight, Color.green, 5.0f);
        //Debug.DrawLine(currentBody.position, rangeLeft, Color.green, 5.0f);
        return ranges;
    }

    public void sweep(E_Direction direction, GridTile attackSpot, Grid grid)
    {
        if(direction == E_Direction.Up || direction == E_Direction.Down)
        {
            Debug.Log("Sweep Left: " +new Vector2(attackSpot.gridX+1, attackSpot.gridY));
            Debug.Log("Sweep Right: " + new Vector2(attackSpot.gridX-1, attackSpot.gridY));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX-1, attackSpot.gridY)));
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX+1, attackSpot.gridY)));
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX, attackSpot.gridY)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in effectRange)
            {
                Debug.Log("Effected:" + tile.worldPosition);
            }
            // Marking effected tiles: to be implemented 
            //isAttack = false;
        }
        
        // vertical sweep
        else if(direction == E_Direction.Left || direction == E_Direction.Right)
        {
            Debug.Log("Sweep Top: " +new Vector2(attackSpot.gridX, attackSpot.gridY+1));
            Debug.Log("Sweep Bottom: " + new Vector2(attackSpot.gridX, attackSpot.gridY-1));
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            //Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX, attackSpot.gridY)));
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX, attackSpot.gridY+1)));
            effectRange.Add(grid.NodeFromWorldPoint(new Vector2(attackSpot.gridX, attackSpot.gridY-1)));
            Debug.Log("Added ranges");
            foreach(GridTile tile in effectRange)
            {
                Debug.Log("Effected:" + tile.worldPosition);
            }
            //isAttack = false;
        }
        else
        {
            Debug.Log("Nothing is pressed");
           //return;
        }
        //return false;
    }


}
