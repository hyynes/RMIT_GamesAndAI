using UnityEngine;

public class meleeAttack : MonoBehaviour
{
    public  LineRenderer attackLine;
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
    
    public meleeAttack()
    {
        
    }

    public void meleeRange(GridTile currentPosition, Transform currentBody)
    {
        // 4 locations start blinking and then you have to press wasd to select one of them
        // marking the available attacking range of the player
        Debug.Log(currentPosition.worldPosition);
        Vector3 rangeTop = new Vector3(currentPosition.gridX, currentPosition.gridY+1, currentBody.position.z);
        Vector3 rangeBottom = new Vector3(currentPosition.gridX, currentPosition.gridY-1,currentBody.position.z);
        Vector3 rangeRight = new Vector3(currentPosition.gridX+1, currentPosition.gridY, currentBody.position.z);
        Vector3 rangeLeft = new Vector3(currentPosition.gridX-1, currentPosition.gridY, currentBody.position.z);
        Vector3[] ranges = new Vector3[] {rangeTop, rangeBottom, rangeRight, rangeLeft};
        Debug.Log("Current Position" + currentBody.position);
        Debug.Log("Top: " + rangeTop);
        Debug.Log("Bottom: " + rangeBottom);
        Debug.Log("Left: " +rangeLeft);
        Debug.Log("Right: " +rangeRight);
        Debug.DrawLine(currentBody.position, rangeTop, Color.green, 5.0f);
        Debug.DrawLine(currentBody.position, rangeBottom, Color.green, 5.0f);
        Debug.DrawLine(currentBody.position, rangeRight, Color.green, 5.0f);
        Debug.DrawLine(currentBody.position, rangeLeft, Color.green, 5.0f);
        //attackLine.SetPositions(ranges);
        //attackLine.SetPositions(ranges);
        // top sweep attack
        if(Input.GetKeyDown("7"))
        {
            Debug.Log("Sweep Left: " +new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z));
            Debug.Log("Sweep Right: " + new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z));
            Debug.DrawLine( rangeTop,new Vector3(rangeTop.x-1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
            Debug.DrawLine( rangeTop,new Vector3(rangeTop.x+1, rangeTop.y, currentBody.position.z), Color.green, 10.0f);
        }

        //return new Vector2(currentPosition.gridX, currentPosition.gridY+1);
    }
}
