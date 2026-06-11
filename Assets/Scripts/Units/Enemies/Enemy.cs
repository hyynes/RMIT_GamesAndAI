using System.Collections.Generic;
using UnityEngine;

// generic enemy class, extend any enemies from this general method
public abstract class Enemy : Unit
{
    // store a reference to the player here (for fsm behaviours)
    [HideInInspector] public GameObject player;
    [HideInInspector] public Unit playerRef;
    [HideInInspector] public bool bCannotAttackOrMove = false;
    [HideInInspector] public bool bJustAttacked = false;
    [HideInInspector] public GameStateManager gsm;

    // set these variables in inspector
    public Attack attack;
    public int detectionRange; // detection range is how big the square of detection will be
    
    List<E_Direction> allDirections = new List<E_Direction>
    {
        E_Direction.Down,
        E_Direction.Left,
        E_Direction.Right,
        E_Direction.Up
    };
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerRef = player.GetComponent<Player>();
        gsm = GameObject.FindAnyObjectByType<GameStateManager>();
        
        InitialisePosition();
    }

    // this method will decide class children behaviour; not sure about parameters but we can add more on if needed (this is basically FSM_State from the previous assignment)
    public abstract void SelectAction();
    
    // helper function to get the overall direction to the player
    public List<E_Direction> GetDirectionToPlayer()
    {
        List<E_Direction> possibleDirections = new List<E_Direction>();

        if (player == null)
            return null;

        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;

        // if the enemy is currently below the player
        if (currentPosition.worldPosition.y < playerPosition.worldPosition.y)
        {
            possibleDirections.Add(E_Direction.Up);
        }

        if (currentPosition.worldPosition.y > playerPosition.worldPosition.y)
        {
            possibleDirections.Add(E_Direction.Down);
        }
        
        if (currentPosition.worldPosition.x < playerPosition.worldPosition.x)
        {
            possibleDirections.Add(E_Direction.Right);
        }
        
        if (currentPosition.worldPosition.x > playerPosition.worldPosition.x)
        {
            possibleDirections.Add(E_Direction.Left);
        }

        return possibleDirections;
    }

    // helper function to see if player is within the enemy's detection range
    public bool IsPlayerWithinDetectionRange()
    {
        Gr_Tile playerPosition = player.GetComponent<Player>().currentPosition;
        return Mathf.Abs(currentPosition.worldPosition.y - playerPosition.worldPosition.y) <= detectionRange && Mathf.Abs(currentPosition.worldPosition.x - playerPosition.worldPosition.x) <= detectionRange;
    }
    
    // helper function to see if the enemy can see the player
    public bool CanEnemySeePlayer()
    {
        Vector2 origin = currentPosition.worldPosition;
        Vector2 direction = player.GetComponent<Player>().currentPosition.worldPosition - origin;
        RaycastHit2D hit = Physics2D.Raycast(origin, direction.normalized,
            direction.magnitude, LayerMask.GetMask("Obstacle"));
        
        return hit.collider == null;
    }

    // helper function which picks a random direction from a list
    public E_Direction PickRandomDirection(List<E_Direction> possibleDirections)
    {
        if (possibleDirections == null || possibleDirections.Count == 0)
        {
            // Return a default direction (Up) - but this should be handled by caller
            return E_Direction.Up;
        }
        return possibleDirections[Random.Range(0, possibleDirections.Count)];
    }

    // helper method to get an offset based on direction
    public Vector2Int GetDirectionOffset(E_Direction direction)
    {
        switch (direction)
        {
            case E_Direction.Down:  return new Vector2Int(0, -1);
            case E_Direction.Up:    return new Vector2Int(0, 1);
            case E_Direction.Left:  return new Vector2Int(-1, 0);
            case E_Direction.Right: return new Vector2Int(1, 0);
            default: return Vector2Int.zero;
        }
    }

    // checks if the player is within all directions of the attack
    public bool IsPlayerWithinAttackRange()
    {
        List<Gr_Tile> tiles = new List<Gr_Tile>();
        
        if (attack.isOmnidirectional)
        {
            tiles = attack.getAreaOfEffect(E_Direction.Up, currentPosition);
            
            foreach (Gr_Tile gt in tiles)
            {
                if (gt.occupant !=null)
                {
                    if (gt.occupant.Equals(playerRef))
                    {
                        return true;
                    }
                }
            }
        }
        else
        {
            foreach (E_Direction d in allDirections)
            {
                tiles = attack.getAreaOfEffect(d, currentPosition);
                
                foreach (Gr_Tile gt in tiles)
                {
                    if (gt.occupant != null)
                    {
                        if (gt.occupant.Equals(playerRef))
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }
    
    // helper method to check if a direction is walkable or not
    public bool IsDirectionWalkable(E_Direction direction)
    {
        if (currentPosition == null || currentPosition.worldPosition == null)
            return false;
        
        Vector2Int offset = GetDirectionOffset(direction);

        int x = Mathf.FloorToInt(currentPosition.worldPosition.x) + offset.x;
        int y = Mathf.FloorToInt(currentPosition.worldPosition.y) + offset.y;
    
        if (Gr_Grid.instance == null)
            return false;
        
        Gr_Tile tile = Gr_Grid.instance.NodeFromWorldPoint(new Vector2(x, y));

        if (tile == null)
            return false;

        return tile.walkable;
    }
    
    // returns a random direction that is walkable
    public E_Direction? Wander()
    {
        List<E_Direction> validDirections = new List<E_Direction>();
    
        foreach (E_Direction dir in allDirections)
        {
            if (IsDirectionWalkable(dir))
            {
                validDirections.Add(dir);
            }
        }

        if (validDirections.Count == 0)
            return null;
    
        return PickRandomDirection(validDirections);
    }
    
    // this method executes the enemy's attack after being primed
    public void PerformAttack(E_Direction direction)
    {
        List<Gr_Tile> effectRange = attack.getAreaOfEffect(direction, currentPosition);
        attack.executeAttack(effectRange);
        DangerIndicatorManager.instance.RemoveTilesToHighlight(this);
    }
    
    // this method would call a method in the enemy to update their fsm accordingly (basically fixedupdateevents() from the previous assignment)
    public abstract void UpdateEnemyState();

    // this method "primes" the attack to be used
    public void PrepareAttack(E_Direction direction)
    {
        attack.UpdateSelectedDirection(direction, currentPosition);
        
        List<Gr_Tile> tilesToHighlight = attack.getAreaOfEffect(direction, currentPosition);
        
        // adds the current position to highlight tiles, looks nicer imo but can be removed if we want
        tilesToHighlight.Add(currentPosition);
        
        DangerIndicatorManager.instance.SetTilesToHighlight(tilesToHighlight, this);
    }
    
    public override void ProcessAction()
    {
        // should probably move this to updateenemystate 
        if (bCannotAttackOrMove)
        {
            return;
        }
        
        SelectAction();
        UpdateEnemyState();
    }
}
