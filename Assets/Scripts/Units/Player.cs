using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    //public float speed;
    //private Rigidbody2D rb;
    public GridTile currentPosition;
    //private meleeAttack stickAttack;
    public Grid grid;

    public GameObject sword;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //grid = GetObjectOfType<Grid>();
        currentPosition = new GridTile(true, new Vector2(transform.position.x, transform.position.y), (int)transform.position.x, (int)transform.position.y);
        Debug.Log(currentPosition.worldPosition);
    }
    // Update is called once per frame
    void Update()
    {
        movement();
        attack();
    }

    void FixedUpdate()
    {
        
    }

    public void movement()
    {
        if(Input.GetKeyDown("w"))
        {
            if(grid.IsTileWalkable(new Vector2(transform.position.x, transform.position.y+1)))
            {
            currentPosition.worldPosition = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
            currentPosition.gridY = currentPosition.gridY + 1;
            Debug.Log(currentPosition.worldPosition);
            transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
            Debug.Log(transform.position);
            }
            else
            {
                Debug.Log("Hit an obstacle");
            }
        }
        if(Input.GetKeyDown("a"))
        {
            if(grid.IsTileWalkable(new Vector2(transform.position.x-1, transform.position.y)))
            {
                currentPosition.worldPosition = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
                currentPosition.gridX = currentPosition.gridX - 1;
                Debug.Log(currentPosition.worldPosition);
                transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
                Debug.Log(transform.position);
            }
            else
            {
                Debug.Log("Hits an obstacle");
            }
        }
        if(Input.GetKeyDown("s"))
        {
            if(grid.IsTileWalkable(new Vector2(transform.position.x, transform.position.y-1)))
            {
                currentPosition.worldPosition = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
                currentPosition.gridY = currentPosition.gridY - 1;
                Debug.Log(currentPosition.worldPosition);
                transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
                Debug.Log(transform.position);
            }
        }
        if(Input.GetKeyDown("d"))
        {
            if(grid.IsTileWalkable(new Vector2(transform.position.x+1, transform.position.y)))
            {
                currentPosition.worldPosition = new Vector2(currentPosition.gridX+1, currentPosition.gridY);
                currentPosition.gridX = currentPosition.gridX + 1;
                Debug.Log(currentPosition.worldPosition);
                //transform.position = currentPosition.worldPosition;
                transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
                Debug.Log(transform.position);
            }
        }
    }

    public void attack()
    {
        if(Input.GetKeyDown("1"))
        {
            meleeAttack mA = new meleeAttack();
            mA.meleeRange(currentPosition, transform);
        }
    }
}
