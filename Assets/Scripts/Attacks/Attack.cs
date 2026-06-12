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
    //public Grid grid;
    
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
    
    // Call this in Update from AttackManager to draw persistently
    public void DrawCurrentAttackRange(Gr_Tile parentPosition)
    {
        return;
        
        float tileSize = 0.9f;
        Vector3 attackerWorldPos = new Vector3(
            parentPosition.worldPosition.x,
            parentPosition.worldPosition.y,
            -1
        );
        
        // Draw all possible attack directions (North, South, East, West)
        E_Direction[] directions = { E_Direction.Up, E_Direction.Down, E_Direction.Left, E_Direction.Right };
        Color[] directionColors = { Color.green, Color.green, Color.green, Color.green };
        
        for (int i = 0; i < directions.Length; i++)
        {
            E_Direction dir = directions[i];
            List<Gr_Tile> effectRange = getAreaOfEffect(dir, parentPosition);
            
            bool isSelected = (currentSelectedDirection == dir);
            Color cubeColor = isSelected ? Color.white : directionColors[i];
            float cubeSize = isSelected ? tileSize * 1.2f : tileSize;
            
            foreach (Gr_Tile tile in effectRange)
            {
                if (tile != null)
                {
                    Vector3 tileCenter = new Vector3(
                        tile.worldPosition.x,
                        tile.worldPosition.y,
                        -1
                    );
                    
                    // Draw wire cube
                    DrawWireCube(tileCenter, Vector3.one * cubeSize, cubeColor, 0f);
                    
                    // Draw line from attacker to target
                    Debug.DrawLine(attackerWorldPos, tileCenter, cubeColor, 0f);
                }
            }
        }
        
        // Draw selected direction with special highlight
        if (currentEffectRange != null)
        {
            foreach (Gr_Tile tile in currentEffectRange)
            {
                if (tile != null)
                {
                    Vector3 tileCenter = new Vector3(
                        tile.worldPosition.x,
                        tile.worldPosition.y,
                        -1
                    );
                    
                    // Draw brighter cube for selected attack
                    DrawWireCube(tileCenter, Vector3.one * (tileSize * 1.1f), Color.green, 0f);
                    
                    // Draw cross inside the tile
                    float crossSize = 0.3f;
                    Debug.DrawLine(tileCenter - Vector3.right * crossSize, tileCenter + Vector3.right * crossSize, Color.green, 0f);
                    Debug.DrawLine(tileCenter - Vector3.up * crossSize, tileCenter + Vector3.up * crossSize, Color.green, 0f);
                }
            }
        }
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

    private void DrawWireCube(Vector3 center, Vector3 size, Color color, float duration)
    {
        Vector3 halfSize = size * 0.5f;
        
        // Draw all 12 edges of the cube
        // Bottom square
        Debug.DrawLine(center + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z), 
                       center + new Vector3( halfSize.x, -halfSize.y, -halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x, -halfSize.y, -halfSize.z), 
                       center + new Vector3( halfSize.x, -halfSize.y,  halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x, -halfSize.y,  halfSize.z), 
                       center + new Vector3(-halfSize.x, -halfSize.y,  halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3(-halfSize.x, -halfSize.y,  halfSize.z), 
                       center + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z), color, duration);
        
        // Top square
        Debug.DrawLine(center + new Vector3(-halfSize.x,  halfSize.y, -halfSize.z), 
                       center + new Vector3( halfSize.x,  halfSize.y, -halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x,  halfSize.y, -halfSize.z), 
                       center + new Vector3( halfSize.x,  halfSize.y,  halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x,  halfSize.y,  halfSize.z), 
                       center + new Vector3(-halfSize.x,  halfSize.y,  halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3(-halfSize.x,  halfSize.y,  halfSize.z), 
                       center + new Vector3(-halfSize.x,  halfSize.y, -halfSize.z), color, duration);
        
        // Vertical lines
        Debug.DrawLine(center + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z), 
                       center + new Vector3(-halfSize.x,  halfSize.y, -halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x, -halfSize.y, -halfSize.z), 
                       center + new Vector3( halfSize.x,  halfSize.y, -halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3( halfSize.x, -halfSize.y,  halfSize.z), 
                       center + new Vector3( halfSize.x,  halfSize.y,  halfSize.z), color, duration);
        Debug.DrawLine(center + new Vector3(-halfSize.x, -halfSize.y,  halfSize.z), 
                       center + new Vector3(-halfSize.x,  halfSize.y,  halfSize.z), color, duration);
    }
}