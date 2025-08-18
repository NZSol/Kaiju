using UnityEngine;

namespace TileInfo
{
    public enum TileType
    {
        City,
        Barrens,
        Mountains
    }

    public enum Construction
    {
        Null,
        Wall,
        Tower
    }

    public enum Resource
    {
        Null,
        Metals,
        Minerals,
        Fuel,
        Catalysts
    }

    public enum Richness
    {
        Null,
        Poor,
        Moderate,
        Rich
    }
}