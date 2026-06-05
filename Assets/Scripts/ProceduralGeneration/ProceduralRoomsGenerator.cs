using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ProceduralRoomsGenerator : MonoBehaviour
{
    public static ProceduralRoomsGenerator instance { get; private set;}
    public int variance = 2;
    
    // public List<Room> rooms = new List<Room>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
        }
    }
    
    public HashSet<Vector2Int> ProcedurallyGenerateRooms(int dungeonWidth, int dungeonHeight, int minRoomHeight, int minRoomWidth, int offset)
    {
        var roomList = BinarySpacePartitioning(new BoundsInt(Vector3Int.zero, new Vector3Int(dungeonWidth, dungeonHeight, 0)), minRoomHeight, minRoomWidth);
        HashSet<Vector2Int> ground = CreateRooms(roomList, offset);
        List<Vector2Int> roomCenters = new List<Vector2Int>();
        foreach (var room in roomList)
        {
            roomCenters.Add((Vector2Int)Vector3Int.RoundToInt(room.center));
        }

        HashSet<Vector2Int> corridors = ConnectRooms(roomCenters);
        ground.UnionWith(corridors);
        return ground;
    }
    
    public HashSet<Vector2Int> CreateWalls(HashSet<Vector2Int> floor)
    {
        HashSet<Vector2Int> walls = new HashSet<Vector2Int>();

        Vector2Int[] dirs =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right,
            Vector2Int.up + Vector2Int.right,
            Vector2Int.up + Vector2Int.left,
            Vector2Int.down + Vector2Int.left,
            Vector2Int.down + Vector2Int.right,
        };

        foreach (var tile in floor)
        {
            foreach (var dir in dirs)
            {
                var neighbour = tile + dir;

                if (!floor.Contains(neighbour))
                {
                    walls.Add(neighbour);
                }
            }
        }

        return walls;
    }
    
    private HashSet<Vector2Int> CreateRooms(List<BoundsInt> roomList, int offset)
    {
        HashSet<Vector2Int> floor = new HashSet<Vector2Int>();
        foreach (var room in roomList)
        {
            var offsetX = offset + Random.Range(-variance, variance);
            var offsetY = offset + Random.Range(-variance, variance);
            for (int col = offsetX; col < room.size.x - offsetX; col++)
            {
                for (int row = offsetY; row < room.size.y - offsetY; row++)
                {
                    Vector2Int position = (Vector2Int)room.min + new Vector2Int(col, row);
                    floor.Add(position);
                }
            }
        }
        return floor;
    }
    
    private HashSet<Vector2Int> ConnectRooms(List<Vector2Int> roomCenters)
    {
        HashSet<Vector2Int> corridors = new HashSet<Vector2Int>();
        var currentRoomCenter = roomCenters[Random.Range(0, roomCenters.Count)];
        roomCenters.Remove(currentRoomCenter);

        while (roomCenters.Count > 0)
        {
            Vector2Int closest = FindClosestPoint(currentRoomCenter, roomCenters);
            roomCenters.Remove(closest);
            HashSet<Vector2Int> newCorridor = CreateCorridor(currentRoomCenter, closest);
            currentRoomCenter = closest;
            corridors.UnionWith(newCorridor);
        }
        return corridors;
    }
    
    private Vector2Int FindClosestPoint(Vector2Int currentRoomCenter, List<Vector2Int> roomCenters)
    {
        Vector2Int closest = Vector2Int.zero;
        float distance = float.MaxValue;
        foreach (var position in roomCenters)
        {
            float currentDistance = Vector2.Distance(position, currentRoomCenter);
            if(currentDistance < distance)
            {
                distance = currentDistance;
                closest = position;
            }
        }
        return closest;
    }
    
    private HashSet<Vector2Int> CreateCorridor(Vector2Int currentRoomCenter, Vector2Int destination)
    {
        HashSet<Vector2Int> corridor = new HashSet<Vector2Int>();
        var position = currentRoomCenter;
        corridor.Add(position);
        while (position.y != destination.y)
        {
            if(destination.y > position.y)
            {
                position += Vector2Int.up;
            }
            else if(destination.y < position.y)
            {
                position += Vector2Int.down;
            }
            corridor.Add(position);
        }
        while (position.x != destination.x)
        {
            if (destination.x > position.x)
            {
                position += Vector2Int.right;
            }else if(destination.x < position.x)
            {
                position += Vector2Int.left;
            }
            corridor.Add(position);
        }
        return corridor;
    }
    
    public List<BoundsInt> BinarySpacePartitioning(BoundsInt spaceToSplit, int minRoomHeight, int minRoomWidth)
    {
        Queue<BoundsInt> roomsQueue = new Queue<BoundsInt>();
        List<BoundsInt> roomsList = new List<BoundsInt>();
        roomsQueue.Enqueue(spaceToSplit);

        while (roomsQueue.Count > 0)
        {
            var room = roomsQueue.Dequeue();
            
            // some variance
            bool splitHorizontally = Random.value > 0.5f;
            
            if (splitHorizontally)
            {
                if (room.size.y >= minRoomHeight && room.size.x >= minRoomWidth)
                {
                    if (room.size.y >= minRoomHeight * 2)
                    {
                        SplitHorizontally(minRoomHeight, roomsQueue, room);
                    }
                    else if (room.size.x >= minRoomWidth * 2)
                    {
                        SplitVertically(minRoomWidth, roomsQueue, room);
                    }
                    else if (room.size.x >= minRoomWidth && room.size.y >= minRoomHeight)
                    {
                        roomsList.Add(room);
                    }
                }
            }
            else
            {
                if (room.size.y >= minRoomHeight && room.size.x >= minRoomWidth)
                {
                    if (room.size.x >= minRoomWidth * 2)
                    {
                        SplitVertically(minRoomWidth, roomsQueue, room);
                    }
                    else if (room.size.y >= minRoomHeight * 2)
                    {
                        SplitHorizontally(minRoomHeight, roomsQueue, room);
                    }
                    else if (room.size.x >= minRoomWidth && room.size.y >= minRoomHeight)
                    {
                        roomsList.Add(room);
                    }
                }
            }
        }

        return roomsList;
    }

    public Vector2Int GetRandomDirection()
    {
        return Random.value < 0.5f ? Vector2Int.up :
            Random.value < 0.5f  ? Vector2Int.down :
            Random.value < 0.5f ? Vector2Int.left :
            Vector2Int.right;
    }
    
    private void SplitVertically(int minWidth, Queue<BoundsInt> roomsQueue, BoundsInt room)
    {
        // find random split within range
        int xSplit = Random.Range(minWidth, room.size.x - minWidth + 1);
        
        // split the room in two vertically
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(xSplit, room.size.y, room.size.z));
        BoundsInt room2 = new BoundsInt(new Vector3Int(room.min.x + xSplit, room.min.y, room.min.z), new Vector3Int(room.size.x - xSplit, room.size.y, room.size.z));

        if (room1.size.x >= minWidth && room2.size.x >= minWidth)
        {
            roomsQueue.Enqueue(room1);
            roomsQueue.Enqueue(room2);
        }
    }

    private void SplitHorizontally(int minHeight, Queue<BoundsInt> roomsQueue, BoundsInt room)
    {
        // find random split within range
        int ySplit = Random.Range(minHeight, room.size.y - minHeight + 1);

        // split the room in two horizontally
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(room.size.x, ySplit, room.size.z));
        BoundsInt room2 = new BoundsInt(new Vector3Int(room.min.x, room.min.y + ySplit, room.min.z), new Vector3Int(room.size.x, room.size.y - ySplit, room.size.z));
        
        if (room1.size.y >= minHeight && room2.size.y >= minHeight)
        {
            roomsQueue.Enqueue(room1);
            roomsQueue.Enqueue(room2);
        }
    }
}
