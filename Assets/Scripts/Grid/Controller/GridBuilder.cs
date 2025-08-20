using UnityEngine;
using System.Collections.Generic;
using TileInfo;


/*
 * TO DO:
 *  Create noise system for assigning terrain types.
 *  Create and assign material based on terrain type (for demo purposes to see how it works)
*/


public class GridBuilder : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2Int gridSize;

    [Header("Tile Settings")]
    [Range(0, 9)]
    public float innerSize = 0;
    [Range(1, 10)]
    public float outerSize = 5;
    public float height = 1;
    public float outline = 1;
    public Material MountainMat;
    public Material CityMat;
    public Material BarrenMat;

    [Header("Noise Generation")]
    [Range(0,10)]
    public float offsetX = 0;
    float pOffX;
    [Range(0, 10)]
    public float offsetY = 0;
    float pOffY;
    [Range(0.1f, 10)]
    public float scale = 1;
    float pScale;


    Texture2D texture;
    PerlinGenerator noiseGen;

    private void OnEnable()
    {
        noiseGen = new(offsetX, offsetY, scale);

        LayoutGrid();
        SetTileData();

        texture = noiseGen.GenerateBulkNoise(new Texture2D(gridSize.x, gridSize.y));
        texture.Apply();
        GameObject textureRenderer = GameObject.CreatePrimitive(PrimitiveType.Plane);
        textureRenderer.GetComponent<MeshRenderer>().material.mainTexture = texture;
    }

    private void LayoutGrid()
    {
        for (int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                GameObject tile = new($"Hex {x},{y}", typeof(HexRenderer));
                tile.transform.position = GetPositionForHexFromCoordinate(new Vector2Int(x, y));
                tile.GetComponent<TileStats>().SetId(x, y);

                HexRenderer hex = tile.GetComponent<HexRenderer>();
                hex.outerSize = outerSize;
                hex.innerSize = innerSize;
                hex.height = height;
                hex.DrawMesh();

                tile.transform.SetParent(transform, true);
            }
        }
    }

    private void OnValidate()
    {
        if(pScale != scale)
        {
            pScale = scale;
            DoNoiseStuff();
        }
        if (pOffX != offsetX)
        {
            pOffX = offsetX;
            DoNoiseStuff();
        }
        if (pOffY != offsetY)
        {
            pOffY = offsetY;
            DoNoiseStuff();
        }
    }

    void DoNoiseStuff()
    {
        if(texture != null)
        {
            texture = noiseGen.NoiseOnChange(gridSize.x, gridSize.y, offsetX, offsetY, scale, texture);
            texture.Apply();
        }
    }
    public Vector3 GetPositionForHexFromCoordinate(Vector2Int coordinate)
    {
        //Grid
        int column = coordinate.x;
        int row = coordinate.y;

        //Dimensions
        float size = outerSize;
        float width = Mathf.Sqrt(3) * size;
        float height = 2f * size;

        //Measurements
        float horizontalDist = width;
        float verticalDist = height * (3f / 4f);
        float offset = (row % 2 == 0) ? width / 2 : 0;

        //Location
        float xPos = (column * (horizontalDist)) + offset;
        float yPos = (row * verticalDist);

        return new Vector3(xPos, 0, -yPos);
    }

    private void SetTileData()
    {
        List<GameObject> children = new();

        //Fetch children for iterating
        for(int i = 0; i < transform.childCount; i++)
        {
            children.Add(transform.GetChild(i).gameObject);
        }


        //Iterate through each child it
        foreach(var child in children)
        {
            SortedDictionary<int, GameObject> angleTilePairs = new SortedDictionary<int, GameObject>();
            TileStats stats = child.GetComponent<TileStats>();
            Vector2Int ID = stats.GetId();
            //List of target ID's to assign

            //Set Tile Type using Perlin Noise
            stats.Terrain = (TileTerrain)noiseGen.GenerateTargetedNoiseValue(new(ID.x, gridSize.x), new(ID.y, gridSize.y), offsetX, offsetY, scale);
            switch(stats.Terrain)
            {
                case TileTerrain.City:
                    child.GetComponent<HexRenderer>().SetMaterial(CityMat);
                    break;
                case TileTerrain.Barrens:
                    child.GetComponent<HexRenderer>().SetMaterial(BarrenMat);
                    break;
                case TileTerrain.Mountains:
                    child.GetComponent<HexRenderer>().SetMaterial(MountainMat);
                    break;
            }

            foreach(var target in children)
            {
                if (target == child) continue;

                TileStats targetStats = target.GetComponent<TileStats>();
                Vector2Int targetId = targetStats.GetId();

                //Create temporary reference to determine permitted values - Taking into consideration if the row is offset
                Dictionary<int, Vector2Int> targetIds = new Dictionary<int, Vector2Int>() {
                { 0,    ID.y % 2 == 0 ? new Vector2Int(ID.x + 1, ID.y - 1) : new Vector2Int(ID.x, ID.y - 1) }, //Up-Right
                { 60,                   new Vector2Int(ID.x + 1, ID.y) },//Right
                { 120,  ID.y % 2 == 0 ? new Vector2Int(ID.x + 1, ID.y + 1) : new Vector2Int(ID.x, ID.y + 1) },//Down-Right
                { 180,  ID.y % 2 == 0 ? new Vector2Int(ID.x, ID.y + 1) : new Vector2Int(ID.x - 1, ID.y + 1) },//Down-Left
                { 240,                  new Vector2Int(ID.x - 1, ID.y) }, //Left
                { 300,  ID.y % 2 == 0 ? new Vector2Int(ID.x, ID.y - 1) : new Vector2Int(ID.x - 1, ID.y - 1)} //Up-Left
            };

                //Skip to next iteration if the current ID is outside expectations
                if (!targetIds.ContainsValue(targetId))
                {
                    continue;
                }

                //Determine correct which key to use and assign key and neighbour object -Break loop on assignment
                foreach(var entry in targetIds)
                {
                    if (targetId == entry.Value)
                    {
                        angleTilePairs.Add(entry.Key, target);
                        break;
                    }
                }
            }
            stats.SetNeighbours(angleTilePairs);
        }
    }

}
    