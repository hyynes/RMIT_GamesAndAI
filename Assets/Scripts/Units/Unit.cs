using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class Unit : MonoBehaviour
{
    public Gr_Tile currentPosition;
    [SerializeField] private float moveDuration = 0.2f;
    public int health;
    [HideInInspector] public bool isMoving = false;
    public abstract void ProcessAction();
    
    [HideInInspector] public bool isFacingRight = true;
    [HideInInspector] private SpriteRenderer spriteRenderer;

    public void InitialisePosition()
    {
        // Get the existing tile from the grid
        currentPosition = Gr_Grid.instance.NodeFromWorldPoint(transform.position);
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (currentPosition != null && currentPosition.walkable)
        {
            currentPosition.SetOccupant(this);
        }
    }

    public void Flip()
    {
        spriteRenderer.flipX = !isFacingRight;
    }
    public void Move(Vector2 newWorldPosition)
    {
        // Don't try to move if the gameObject is inactive
        if (!gameObject.activeInHierarchy)
        {
            return;
        }
        
        // Don't try to move if already moving
        if (isMoving)
        {
            return;
        }
        
        // Clear occupant from current tile
        if (currentPosition != null)
        {
            currentPosition.SetOccupant(null);
        }
    
        // Get the new tile from the grid (NOT create a new one)
        Gr_Tile newTile = Gr_Grid.instance.NodeFromWorldPoint(newWorldPosition);
    
        if (newTile != null && newTile.walkable)
        {
            // Update position to the existing grid tile
            currentPosition = newTile;
            currentPosition.SetOccupant(this);
            currentPosition.OnEnter(this);
            
            Vector3 newPosition = currentPosition.worldPosition;
            newPosition.z = transform.position.z; // Keep the original Z value
            // transform.position = newPosition;
            
            StartCoroutine(LerpMove(newPosition));
        }
        else
        {
            if (currentPosition != null)
            {
                currentPosition.SetOccupant(this);
            }
        }
    }

    public void ImmediatelyMove(Vector2 newWorldPosition)
    {
        Gr_Tile newTile = Gr_Grid.instance.NodeFromWorldPoint(newWorldPosition);
        if (newTile != null && newTile.walkable)
        {
            currentPosition = newTile;
            currentPosition.SetOccupant(this);
            currentPosition.OnEnter(this);
            transform.position = currentPosition.worldPosition;
        }
    }
    
    private IEnumerator LerpMove(Vector3 targetPosition)
    {
        isMoving = true;

        Vector3 startPosition = transform.position;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / moveDuration;

            // smooth interpolation
            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        // ensure exact final position
        transform.position = targetPosition;

        isMoving = false;
    }

    public virtual void TakeDamage()
    {
    }
    /*
    public void TakeDamage()
    {
        Debug.Log("Take Damage"); 
    }*/

    

}
