using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Custom Tiles/Wall Rule Tile")]
public class WallRuleTile : RuleTile<WallRuleTile.Neighbor> {
    public bool bAlwaysConnect;
    public bool bCheckSelf;
    public TileBase[] tilesToConnect;

    public class Neighbor : RuleTile.TilingRule.Neighbor
    {
        public const int This = 1;
        public const int NotThis = 2;
        public const int Any = 3;
        public const int Specified = 4;
        public const int Nothing = 5;
    }

    public override bool RuleMatch(int neighbor, TileBase tile) 
    {
        switch (neighbor) {
            case Neighbor.This: return CheckThis(tile);
            case Neighbor.NotThis: return CheckNotThis(tile);
            case Neighbor.Any: return CheckAny(tile);
            case Neighbor.Specified: return CheckSpecified(tile);
            case Neighbor.Nothing: return CheckNothing(tile);
        }
        return base.RuleMatch(neighbor, tile);
    }
    
    bool CheckThis(TileBase tile)
    {
        if (!bAlwaysConnect)
        {
            return tile == this;
        }
        return tilesToConnect.Contains(tile) || tile == this;
    }

    bool CheckNotThis(TileBase tile)
    {
        return tile != this;
    }

    bool CheckAny(TileBase tile)
    {
        if (bCheckSelf)
        {
            return tile != null;
        }

        return tile != null && tile != this;
    }

    bool CheckSpecified(TileBase tile)
    {
        return tilesToConnect.Contains(tile);
    }

    bool CheckNothing(TileBase tile)
    {
        return tile == null;
    }
}

