using System;
using System.Collections.Generic;
using Grpc.Core.Logging;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public struct GridInfo
{
    public HashSet<Vector2Int> corridors;
    public HashSet<Vector2Int> rooms;
}

public struct SpawnInfo
{
    public Vector2Int spawn;
    public Vector2Int destination;
}

public class Gr_Grid : MonoBehaviour
{
    public static Gr_Grid instance { get; private set; }
    [HideInInspector] public GridInfo gridInfo;
    [HideInInspector] public SpawnInfo spawnInfo;
    
    [Header("Enemy Spawn Params")]
    public List<Enemy> enemiesToSpawn;

    public int enemiesPerFloor = 20;
    public float minimumDistanceFromPlayerToSpawn = 5;
    
    [Header("Tilemap References")]
    public Tilemap groundTilemap;      
    public Tilemap obstacleTilemap;   
    public Tilemap doorTilemap; 

    [Header("Tilebases")]
    public TileBase groundTile;
    public TileBase obstacleTile;
    public TileBase doorTile;
    
    public bool bProcGen = false;
    
    [Header("Grid Params")]
    public Gr_Tile[,] grid;
    public int gridSizeX, gridSizeY;
    public int minRoomWidth = 7, minRoomHeight = 7;
    public int roomOffset = 1;
    Dictionary<BoundsInt, List<Vector2Int>> roomBounds = new();

    public Enemy GetRandomEnemy()
    {
        return enemiesToSpawn[Random.Range(0, enemiesToSpawn.Count)];
    }
    public void GenerateRooms()
    {
        roomBounds.Clear();
        
        List<BoundsInt> rooms = ProceduralRoomsGenerator.BinarySpacePartitioning(new BoundsInt(Vector3Int.zero, new Vector3Int(gridSizeX, gridSizeY, 0)), minRoomHeight, minRoomWidth);
        gridInfo.rooms = ProceduralRoomsGenerator.CreateRooms(rooms, roomOffset);
            
        BoundsInt startRoom = rooms[0];
        BoundsInt endRoom = rooms[1];

        float maxDistance = 0;

        for (int i = 0; i < rooms.Count; i++)
        {
            for (int j = i + 1; j < rooms.Count; j++)
            {
                float dist = Vector2.Distance(rooms[i].center, rooms[j].center);

                if (dist > maxDistance)
                {
                    maxDistance = dist;
                    startRoom = rooms[i];
                    endRoom = rooms[j];
                }
            }
        }

        spawnInfo.spawn = ProceduralRoomsGenerator.GetRoomCenter(startRoom);
        spawnInfo.destination = ProceduralRoomsGenerator.GetRoomCenter(endRoom);
        
        List<Vector2Int> roomCenters = new List<Vector2Int>();
        
        foreach (var room in rooms)
        {
            roomCenters.Add(ProceduralRoomsGenerator.GetRoomCenter(room));
            
            List<Vector2Int> tiles = new();
            
            
            foreach (var tile in gridInfo.rooms)
            {
                bool inside = tile.x >= room.xMin && tile.x < room.xMax && tile.y >= room.yMin && tile.y < room.yMax;
                if (inside)
                    tiles.Add(tile);
            }

            roomBounds[room] = tiles;
        }
        
        gridInfo.corridors = ProceduralRoomsGenerator.ConnectRooms(roomCenters);
        HashSet<Vector2Int> floorTiles = new(gridInfo.rooms);
        floorTiles.UnionWith(gridInfo.corridors);
            
        HashSet<Vector2Int> walls = ProceduralRoomsGenerator.CreateWalls(floorTiles);
            
        ClearTiles();
        PaintWallTiles(walls);
        PaintGroundTiles(floorTiles);
        PaintDoorTile(spawnInfo.destination);
    }

    // FIX THIS DANNY
    public void SpawnEnemies()
    {
        int baseEnemiesPerRoom = enemiesPerFloor / roomBounds.Count;
        int remainder = enemiesPerFloor % roomBounds.Count;

        foreach (var room in roomBounds)
        {
            int enemiesThisRoom = baseEnemiesPerRoom;

            if (remainder > 0)
            {
                enemiesThisRoom++;
                remainder--;
            }

            for (int i = 0; i < enemiesThisRoom; i++)
            {
                Vector2Int spawnTile;
                do
                {
                    spawnTile = room.Value[Random.Range(0, room.Value.Count)];
                }
                while (Vector2.Distance(spawnTile, spawnInfo.spawn) <= minimumDistanceFromPlayerToSpawn);

                Vector3 worldPos = groundTilemap.GetCellCenterWorld((Vector3Int)spawnTile);

                Enemy enemy = Instantiate(GetRandomEnemy(), worldPos, Quaternion.identity);
                enemy.ImmediatelyMove(worldPos);
                enemy.gameObject.layer = LayerMask.NameToLayer("Enemy");
            }
        }
    }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this);

        if (bProcGen)
        {
            GenerateRooms();
        }
        
        CreateGrid();
        SpawnEnemies();
    }

    void Start()
    {
        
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

        Vector3Int goalCell = new Vector3Int(origin.x + spawnInfo.destination.x, origin.y + spawnInfo.destination.y, 0);
        Vector2 goalWorldPos = groundTilemap.GetCellCenterWorld(goalCell);
        
        grid[spawnInfo.destination.x, spawnInfo.destination.y] = new Goal(goalWorldPos);
        Debug.Log("Goal Location at: " + goalWorldPos);
    }
    
    public void PaintDoorTile(Vector2Int pos)
    {
        Vector3Int cell = new Vector3Int(pos.x, pos.y, 0);
        doorTilemap.SetTile(cell, doorTile);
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
            groundTilemap.SetTile(cell, obstacleTile);
        }
    }

    public void ClearTiles()
    {
        groundTilemap.ClearAllTiles();
        obstacleTilemap.ClearAllTiles();
        doorTilemap.ClearAllTiles();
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
        
        if (NodeFromWorldPoint(worldPoint).occupant != null)
        {
            return false;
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