using System.Collections.Generic;
using UnityEngine;

public abstract class Unit : MonoBehaviour
{
    public GridTile currentPosition;
    public int health;
    public Grid grid;
    public E_Direction dir = E_Direction.Down;
    public List<Attack> attacks;
    [HideInInspector] public Attack selectedAttack;

    public abstract void ProcessAction();

    public void InitialisePosition()
    {
        currentPosition = new GridTile(true, new Vector2(transform.position.x, transform.position.y), (int)transform.position.x, (int)transform.position.y);
        currentPosition.SetOccupant(this);
        grid = FindObjectOfType<Grid>();
    }
    
    public void Move(Vector2 direction)
    {
        currentPosition.UpdateGridPosition(direction);
        currentPosition.SetOccupant(null);
        transform.position = new Vector3(currentPosition.gridX, currentPosition.gridY,transform.position.z);
        grid.NodeFromWorldPoint(transform.position).SetOccupant(this);
    }

    public void TakeDamage()
    {
        Debug.Log("Take Damage"); 
    }
}
