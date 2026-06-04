using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Gr_Grid : MonoBehaviour
{
    public bool displayGridGizmos;
    public LayerMask unwalkableMask;
    
    [Header("Tilemap References")]
    public Tilemap groundTilemap;      
    public Tilemap obstacleTilemap;   

    public Tilemap doorTilemap; 
    
    public Vector2 gridWorldSize;
    public float gridSize; 
    
    Gr_Tile[,] grid;
    float nodeDiameter;
    int gridSizeX, gridSizeY;
    
    void Awake()
    {
        nodeDiameter = gridSize * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
        
        CreateGrid();
    }
    
    public void CreateGrid()
    {
        grid = new Gr_Tile[gridSizeX, gridSizeY];
        
        Vector2 worldBottomLeft = (Vector2)transform.position - Vector2.right * gridWorldSize.x / 2 - Vector2.up * gridWorldSize.y / 2;
        
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = worldBottomLeft + Vector2.right * (x * nodeDiameter + gridSize) + Vector2.up * (y * nodeDiameter + gridSize);
                
                // NEW: Check walkability using tilemap
                bool walkable = IsTileWalkable(worldPoint);
                
                grid[x, y] = new Gr_Tile(walkable, worldPoint, x, y);
            }
        }
    }
    
    public bool IsTileWalkable(Vector2 worldPoint)
    {
        Vector3Int cellPosition = groundTilemap.WorldToCell(worldPoint);
        
        // Check obstacle tilemap first
        if (obstacleTilemap != null && obstacleTilemap.HasTile(cellPosition))
        {
            return false;
        }

        // check door tilemap
        if(doorTilemap != null && doorTilemap.HasTile(cellPosition))
        {
            return true;
        }
        
        // Check ground tilemap exists
        if (groundTilemap != null && groundTilemap.HasTile(cellPosition))
        {
            return true;
        }
        
        return false;
    }
    
    public List<Gr_Tile> GetNeighbours(Gr_Tile node, bool includeDiagonalNeighbours = true)
    {
        List<Gr_Tile> neighbours = new List<Gr_Tile>();
        
        // Cardinal directions (always included)
        // Left
        if (InBounds(node.gridX - 1, node.gridY))
        {
            neighbours.Add(grid[node.gridX - 1, node.gridY]);
        }
        
        // Right
        if (InBounds(node.gridX + 1, node.gridY))
        {
            neighbours.Add(grid[node.gridX + 1, node.gridY]);
        }
        
        // Up (note: in screen coordinates, up might be y+1 or y-1 depending on your setup)
        if (InBounds(node.gridX, node.gridY + 1))
        {
            neighbours.Add(grid[node.gridX, node.gridY + 1]);
        }
        
        // Down
        if (InBounds(node.gridX, node.gridY - 1))
        {
            neighbours.Add(grid[node.gridX, node.gridY - 1]);
        }
        
        // Diagonal directions (only if requested)
        if (includeDiagonalNeighbours)
        {
            // South-West (down-left)
            if (InBounds(node.gridX - 1, node.gridY - 1))
            {
                neighbours.Add(grid[node.gridX - 1, node.gridY - 1]);
            }
            
            // South-East (down-right)
            if (InBounds(node.gridX + 1, node.gridY - 1))
            {
                neighbours.Add(grid[node.gridX + 1, node.gridY - 1]);
            }
            
            // North-West (up-left)
            if (InBounds(node.gridX - 1, node.gridY + 1))
            {
                neighbours.Add(grid[node.gridX - 1, node.gridY + 1]);
            }
            
            // North-East (up-right)
            if (InBounds(node.gridX + 1, node.gridY + 1))
            {
                neighbours.Add(grid[node.gridX + 1, node.gridY + 1]);
            }
        }
        
        return neighbours;
    }
    
    public Gr_Tile NodeFromWorldPoint(Vector2 worldPosition)
    {
        float percentX = (worldPosition.x + gridWorldSize.x / 2) / gridWorldSize.x;
        float percentY = (worldPosition.y + gridWorldSize.y / 2) / gridWorldSize.y;
        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);
        
        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
        return grid[x, y];
    }
    
    bool InBounds(int x, int y)
    {
        return x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY;
    }
    
    public Gr_Tile GetTileAtGridPosition(int gridX, int gridY)
    {
        if (gridX >= 0 && gridX < gridSizeX && gridY >= 0 && gridY < gridSizeY)
        {
            return grid[gridX, gridY];
        }
        return null;
    }
    
    // idk how to implement this yet
    public void UpdateGridTileOnAttack(List<Gr_Tile> gridTiles)
    {
        
    }
    
    void OnDrawGizmos()
    {
        // Draw grid bounds
        Gizmos.DrawWireCube(transform.position, new Vector2(gridWorldSize.x, gridWorldSize.y));
        
        // Check if we're in editor (not playing) and regenerate grid for visualization
        if (!Application.isPlaying)
        {
            // Regenerate grid in editor so gizmos show current state
            if (grid == null || gridSizeX == 0 || gridSizeY == 0)
            {
                nodeDiameter = gridSize * 2;
                gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
                gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
                
                if (gridSizeX > 0 && gridSizeY > 0)
                {
                    CreateGrid();
                }
                else
                {
                    return;
                }
            }
        }
        
        if (grid != null && displayGridGizmos)
        {
            foreach (Gr_Tile n in grid)
            {
                if (n == null) continue;
                
                // Color based on walkability
                if (!n.walkable)
                {
                    Gizmos.color = Color.red;
                }
                else
                {
                    // Use a different shade when in editor vs play mode
                    if (!Application.isPlaying)
                    {
                        Gizmos.color = new Color(0.8f, 0.8f, 0.8f, 0.5f); // Semi-transparent in editor
                    }
                    else
                    {
                        Gizmos.color = Color.white;
                    }
                }
                
                // Draw cube for each tile
                Gizmos.DrawCube(n.worldPosition, Vector3.one * (nodeDiameter - 0.1f));
                
                // Draw wireframe outline for better visibility in editor
                if (!Application.isPlaying && n.walkable)
                {
                    Gizmos.color = Color.gray;
                    Gizmos.DrawWireCube(n.worldPosition, Vector3.one * (nodeDiameter - 0.1f));
                }
                
                // Optional: Draw coordinates in editor only
                #if UNITY_EDITOR
                if (!Application.isPlaying && displayGridGizmos)
                {
                    UnityEditor.Handles.Label(n.worldPosition + Vector2.down * 0.2f, $"{n.gridX},{n.gridY}");
                    
                    // Draw walkable indicator
                    if (n.walkable)
                    {
                        UnityEditor.Handles.Label(n.worldPosition + Vector2.up * 0.2f, "✓");
                    }
                    else
                    {
                        UnityEditor.Handles.Label(n.worldPosition + Vector2.up * 0.2f, "✗");
                    }
                }
                #endif
            }
        }
    }
    
    #if UNITY_EDITOR
    void OnValidate()
    {
        // Regenerate grid when values change in the inspector
        if (gridSize > 0 && gridWorldSize.x > 0 && gridWorldSize.y > 0)
        {
            nodeDiameter = gridSize * 2;
            gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
            gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
            
            if (gridSizeX > 0 && gridSizeY > 0)
            {
                CreateGrid();
            }
        }
    }
    #endif
}