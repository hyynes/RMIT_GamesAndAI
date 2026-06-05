using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class Gr_Grid : MonoBehaviour
{
    public static Gr_Grid instance { get; private set; }
    public bool displayGridGizmos;
    public LayerMask unwalkableMask;
    
    [Header("Tilemap References")]
    public Tilemap groundTilemap;      
    public Tilemap obstacleTilemap;   

    public Tilemap doorTilemap; 

    public TileBase groundTile;
    public TileBase obstacleTile;
    
    public bool bProcGen = false;
    
    public Gr_Tile[,] grid;
    public int gridSizeX, gridSizeY;
    public int minRoomWidth = 7, minRoomHeight = 7;
    public int roomOffset = 1;

    void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);

        if (bProcGen)
        {
            HashSet<Vector2Int> ground = ProceduralRoomsGenerator.instance.ProcedurallyGenerateRooms(gridSizeX, gridSizeY, minRoomHeight, minRoomWidth, roomOffset);
            HashSet<Vector2Int> walls = ProceduralRoomsGenerator.instance.CreateWalls(ground);
        
            ClearTiles();
            PaintWallTiles(walls);
            PaintGroundTiles(ground);
        }

        CreateGrid();
    }

    public void CreateGrid()
    {
        BoundsInt bounds = groundTilemap.cellBounds;

        grid = new Gr_Tile[bounds.size.x, bounds.size.y];

        Vector3Int origin = bounds.min;

        for (int x = 0; x < bounds.size.x; x++)
        {
            for (int y = 0; y < bounds.size.y; y++)
            {
                Vector3Int cell = new Vector3Int(origin.x + x, origin.y + y, 0);

                bool walkable = IsTileWalkableCell(cell);

                grid[x, y] = new Gr_Tile(walkable, groundTilemap.GetCellCenterWorld(cell));
            }
        }
    }
    
    public void PaintGroundTiles(IEnumerable<Vector2Int> positions)
    {
        foreach (var pos in positions)
        {
            Vector3Int cell = new Vector3Int(pos.x, pos.y, 0);
            groundTilemap.SetTile(cell, groundTile);
        }
    }

    public void PaintWallTiles(IEnumerable<Vector2Int> positions)
    {
        foreach (var pos in positions)
        {
            Vector3Int cell = new Vector3Int(pos.x, pos.y, 0);
            obstacleTilemap.SetTile(cell, obstacleTile);
        }
    }

    public void ClearTiles()
    {
        groundTilemap.ClearAllTiles();
        obstacleTilemap.ClearAllTiles();
    }
    
    public Gr_Tile GetRandomGroundTile()
    {
        BoundsInt bounds = groundTilemap.cellBounds;

        List<Vector3Int> validCells = new List<Vector3Int>();

        foreach (var pos in bounds.allPositionsWithin)
        {
            if (groundTilemap.HasTile(pos) && !obstacleTilemap.HasTile(pos))
            {
                validCells.Add(pos);
            }
        }

        if (validCells.Count == 0)
            return null;

        Vector3Int chosen = validCells[Random.Range(0, validCells.Count)];

        return new Gr_Tile(true, groundTilemap.GetCellCenterWorld(chosen));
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
    
    public Gr_Tile NodeFromWorldPoint(Vector2 worldPosition)
    {
        Vector3Int cell = groundTilemap.WorldToCell(worldPosition);
        BoundsInt bounds = groundTilemap.cellBounds;

        int x = cell.x - bounds.min.x;
        int y = cell.y - bounds.min.y;

        if (x < 0 || y < 0 || x >= grid.GetLength(0) || y >= grid.GetLength(1))
            return null;

        return grid[x, y];
    }

    private bool IsTileWalkableCell(Vector3Int cell)
    {
        if (obstacleTilemap != null && obstacleTilemap.HasTile(cell))
            return false;

        if (doorTilemap != null && doorTilemap.HasTile(cell))
            return true;

        if (groundTilemap != null && groundTilemap.HasTile(cell))
            return true;

        return false;
    }

    /*void OnDrawGizmos()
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
    }*/
}