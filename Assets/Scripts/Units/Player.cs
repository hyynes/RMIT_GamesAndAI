using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    //public float speed;
    //private Rigidbody2D rb;
    public GridTile currentPosition;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPosition = new GridTile(true, new Vector2(transform.position.x, transform.position.y), (int)transform.position.x, (int)transform.position.y);
        Debug.Log(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        movement();
    }

    void FixedUpdate()
    {
        
    }

    public void movement()
    {
        if(Input.GetKeyDown("w"))
        {
            currentPosition.worldPosition = new Vector2(currentPosition.gridX, currentPosition.gridY+1);
            currentPosition.gridY = currentPosition.gridY + 1;

            Debug.Log(currentPosition.worldPosition);
          //transform.position = currentPosition.worldPosition; 
            transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
            Debug.Log(transform.position);
        }
        if(Input.GetKeyDown("a"))
        {
            currentPosition.worldPosition = new Vector2(currentPosition.gridX-1, currentPosition.gridY);
            currentPosition.gridX = currentPosition.gridX - 1;

            Debug.Log(currentPosition.worldPosition);
            //transform.position = currentPosition.worldPosition; 
            transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
            Debug.Log(transform.position);
        }
        if(Input.GetKeyDown("s"))
        {
            currentPosition.worldPosition = new Vector2(currentPosition.gridX, currentPosition.gridY-1);
            currentPosition.gridY = currentPosition.gridY - 1;
            Debug.Log(currentPosition.worldPosition);
            transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z); 
            Debug.Log(transform.position);
        }
        if(Input.GetKeyDown("d"))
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
