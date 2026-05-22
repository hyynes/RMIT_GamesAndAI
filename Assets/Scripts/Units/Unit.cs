using System.Collections.Generic;
using UnityEngine;

/*public enum E_Direction
{
    Up,
    Down,
    Left,
    Right
}*/

public abstract class Unit : MonoBehaviour
{
    public GridTile currentPosition;
    public int health;
    public Grid grid;
    public List<Attack> attacks;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public abstract void ProcessAction();

    public void InitialisePosition()
    {
        currentPosition = new GridTile(true, new Vector2(transform.position.x, transform.position.y), (int)transform.position.x, (int)transform.position.y);
        grid = FindObjectOfType<Grid>();
    }
    
    public void Move(Vector2 direction)
    {
        currentPosition.UpdateGridPosition(direction);
        transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z);
    }

    public void TakeDamage()
    {
        Debug.Log("Take Damage"); 
    }
}
