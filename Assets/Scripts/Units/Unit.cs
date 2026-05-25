using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class Unit : MonoBehaviour
{
    public Gr_Tile currentPosition;
    public int health;
    [FormerlySerializedAs("grid")] public Gr_Grid grGrid;
    public E_Direction dir = E_Direction.Down;
    public List<Attack> attacks;
    public bool bSelectingAttack = false;

    public bool bCannotAttackOrMove = false;
    
    public bool bJustAttacked = false;
    public abstract void ProcessAction();

    public void InitialisePosition()
    {
        // Get the existing tile from the grid
        currentPosition = grGrid.NodeFromWorldPoint(transform.position);
        
        if (currentPosition != null && currentPosition.walkable)
        {
            currentPosition.SetOccupant(this);
            Debug.Log($"{this.name} initialized at grid position ({currentPosition.gridX}, {currentPosition.gridY})");
            Debug.Log($"World position: {currentPosition.worldPosition}");
        }
        else
        {
            Debug.LogError($"{this.name} failed to initialize at position {transform.position}");
        }
        // grGrid = FindObjectOfType<Gr_Grid>();
    }
    
    public void Move(Vector2 newWorldPosition)
    {
        // Clear occupant from current tile
        if (currentPosition != null)
        {
            currentPosition.SetOccupant(null);
        }
    
        // Get the new tile from the grid (NOT create a new one)
        Gr_Tile newTile = grGrid.NodeFromWorldPoint(newWorldPosition);
    
        if (newTile != null && newTile.walkable)
        {
            // Update position to the existing grid tile
            currentPosition = newTile;
            
            Vector3 newPosition = currentPosition.worldPosition;
            newPosition.z = transform.position.z; // Keep the original Z value
            transform.position = newPosition;
            
            currentPosition.SetOccupant(this);
            Debug.Log($"{this} moved to ({currentPosition.gridX}, {currentPosition.gridY})");
        }
        else
        {
            //Debug.LogError($"Cannot move to {newWorldPosition} - tile not walkable or doesn't exist");
            // Revert: put the occupant back on the old tile
            if (currentPosition != null)
            {
                currentPosition.SetOccupant(this);
            }
        }
        // grGrid.NodeFromWorldPoint(transform.position).SetOccupant(this);
        // Debug.Log(this + " is now at (" + currentPosition.gridX + ", " + currentPosition.gridY + ")");
        // Debug.Log(this + " is now at (" + grGrid.NodeFromWorldPoint(transform.position).gridX + ", " + grGrid.NodeFromWorldPoint(transform.position).gridY + ")");
    }

    public void TakeDamage()
    {
        Debug.Log("Take Damage"); 
    }
}
