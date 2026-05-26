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
        enemyAttackRanges.Add(parent, tiles);
        
        foreach (Gr_Tile tile in tiles)
        {
            Vector3 worldPos = tile.worldPosition;
            Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
            if (groundTilemap.GetTile(cellPos) != null)
            {
                highlightTilemap.SetTile(cellPos, groundTilemap.GetTile(cellPos));
            }
        }
    }

    public void RemoveTilesToHighlight(Enemy parent)
    {
        List<Gr_Tile> tilesToRemove = enemyAttackRanges.TryGetValue(parent, out List<Gr_Tile> tiles) ? tiles : null;
        enemyAttackRanges.Remove(parent);
        
        if (tilesToRemove == null)
            return;
        
        foreach (Gr_Tile tile in tiles)
        {
            Vector3 worldPos = tile.worldPosition;
            Vector3Int cellPos = groundTilemap.WorldToCell(worldPos);
            highlightTilemap.SetTile(cellPos, null);
        }
    }
}