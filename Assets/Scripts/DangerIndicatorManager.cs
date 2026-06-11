using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class DangerIndicatorManager : MonoBehaviour
{
    public static DangerIndicatorManager instance { get; private set; }
    public Tilemap groundTilemap;
    public Tilemap highlightTilemap;
    public Color startingColour = Color.red;
    public float pulseFrequency = 3f;
    public float pulseStrength = 0.5f;
    public Dictionary<Enemy, List<Gr_Tile>> enemyAttackRanges = new Dictionary<Enemy, List<Gr_Tile>>();
    public Dictionary<Vector3Int, int> tileHighlightCounts = new Dictionary<Vector3Int, int>();

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    
    public void Update()
    {
        PulseHighlight();
    }

    void PulseHighlight()
    {
        float alpha = (Mathf.Sin(Time.time * pulseFrequency) + 1f) * pulseStrength;

        Color pulsingColour = Color.Lerp(Color.white, startingColour, alpha);

        highlightTilemap.color = pulsingColour;
    }
    
    public void SetTilesToHighlight(List<Gr_Tile> tiles, Enemy parent)
    {
        if (parent == null)
        {
            Debug.LogWarning("Attempted to set tiles with null parent");
            return;
        }
        
        if (tiles == null || tiles.Count == 0)
        {
            Debug.LogWarning("Attempted to set empty or null tiles list");
            return;
        }
        
        // IMPORTANT FIX: Remove existing entry first to avoid duplicate key
        if (enemyAttackRanges.ContainsKey(parent))
        {
            // Remove old tiles from highlight counts before adding new ones
            RemoveTilesToHighlight(parent);
        }
        
        // Now add the new range
        enemyAttackRanges.Add(parent, tiles);
        
        foreach (Gr_Tile tile in tiles)
        {
            if (tile == null) continue;
            
            Vector3 worldPos = tile.worldPosition;
            Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
            
            if (groundTilemap.GetTile(cellPos) != null)
            {
                highlightTilemap.SetTile(cellPos, groundTilemap.GetTile(cellPos));
            }
            
            if (tileHighlightCounts.ContainsKey(cellPos))
            {
                tileHighlightCounts[cellPos]++;
            }
            else
            {
                tileHighlightCounts[cellPos] = 1;
            }
        }
    }

    public void RemoveTilesToHighlight(Enemy parent)
    {
        if (parent == null)
            return;
            
        if (!enemyAttackRanges.ContainsKey(parent))
            return;
            
        List<Gr_Tile> tilesToRemove = enemyAttackRanges[parent];
        enemyAttackRanges.Remove(parent);
        
        if (tilesToRemove == null)
            return;
        
        foreach (Gr_Tile tile in tilesToRemove)
        {
            if (tile == null) continue;
            
            Vector3 worldPos = tile.worldPosition;
            Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
            
            if (tileHighlightCounts.ContainsKey(cellPos))
            {
                tileHighlightCounts[cellPos]--;

                if (tileHighlightCounts[cellPos] <= 0)
                {
                    tileHighlightCounts.Remove(cellPos);
                    highlightTilemap.SetTile(cellPos, null);
                }
            }
        }
    }
    
    // Optional: Add a method to clear all danger zones (useful for episode resets)
    public void ClearAllDangerZones()
    {
        // Clear all highlighted tiles
        foreach (var cellPos in tileHighlightCounts.Keys)
        {
            highlightTilemap.SetTile(cellPos, null);
        }
        
        // Clear dictionaries
        enemyAttackRanges.Clear();
        tileHighlightCounts.Clear();
    }
}