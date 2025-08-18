#nullable enable

using UnityEngine;
using TileInfo;
using System.Collections.Generic;
using UnityEngine.Android;

public class TileStats : MonoBehaviour
{
    Vector3Int Coordinates;
    
    //Add constructor to assign coordinates and other necessary data when created by GridBuilder

    public void SetNeighbours(List<GameObject> neighbours)
    {
        neighbouringTiles = neighbours;
    }

    //Tile data
    public List<GameObject> neighbouringTiles;

    //Resource Data
    [SerializeField]
    TileType type;
    [SerializeField]
    Resource resource;
    [SerializeField]
    Richness richness;
    [SerializeField]
    int popCount;
}
