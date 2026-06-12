using System.Collections.Generic;
using UnityEngine;

public enum E_Direction
{
    Up,
    Down,
    Left,
    Right
}

[CreateAssetMenu]
public class Attack : ScriptableObject
{
    public List<AttackPattern> patterns = new List<AttackPattern>();

    // this bool determines if the attack's range is dependent on the direction it faces or not
    public bool isOmnidirectional = false;
    
    // Drawing variables
    private bool drawSquares = false;
    private List<Gr_Tile> currentEffectRange;
    public E_Direction currentSelectedDirection;
    
    
    // this method returns a list of Gr_Tiles that will be affected by the attack
    // assume patterns[0] = up, patterns[1] = down, patterns[2] = left, patterns[3] = right
    public List<Gr_Tile> getAreaOfEffect(E_Direction dir, Gr_Tile parentPosition)
    {
        List<Gr_Tile> effectRange = new List<Gr_Tile>();
        List<Vector2Int> pattern = null;
        
        if (isOmnidirectional)
        {
            pattern = patterns[0].pattern;
        }
        else
        {
            if (dir == E_Direction.Up)
            {
                pattern = patterns[0].pattern;
            }
            else if (dir == E_Direction.Down)
            {
                pattern = patterns[1].pattern;
            }
            else if (dir == E_Direction.Left)
            {
                pattern = patterns[2].pattern;
            }
            else if (dir == E_Direction.Right)
            {
                pattern = patterns[3].pattern;
            }   
        }

        foreach (Vector2Int v in pattern)
        {
            int x = Mathf.FloorToInt(parentPosition.worldPosition.x) + v.x;
            int y = Mathf.FloorToInt(parentPosition.worldPosition.y) + v.y;
            
            Gr_Tile tile = Gr_Grid.instance.NodeFromWorldPoint(new Vector2(x, y));
            if (tile != null)
            {
                effectRange.Add(tile);
            }
        }
        
        return effectRange;
    }
    
    // Method to show attack range for all directions
    public void ShowAttackRange()
    {
        drawSquares = true;
        
        Debug.Log("Showing attack range - press direction keys to see affected tiles");
    }
    
    // Method to update and show effect range for a specific direction
    public void UpdateSelectedDirection(E_Direction direction, Gr_Tile parentPosition)
    {
        if (!drawSquares) return;
        
        DangerIndicatorManager.instance.RemovePlayerTilesToHighlight();
        currentSelectedDirection = direction;
        currentEffectRange = getAreaOfEffect(direction, parentPosition);
        DangerIndicatorManager.instance.SetPlayerTilesToHighlight(currentEffectRange);
    }
    
    // Stop drawing
    public void StopDrawing()
    {
        drawSquares = false;
        DangerIndicatorManager.instance.RemovePlayerTilesToHighlight();
        currentEffectRange = null;
    }

    public void executeAttack(List<Gr_Tile> effectRange)
    {
        foreach (Gr_Tile t in effectRange)
        {
            if (t.occupant != null)
            {
                t.occupant.TakeDamage();
            }
        }
    }
}