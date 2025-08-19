using UnityEngine;
using System.Collections.Generic;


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
    public Material lightMat;
    public Material darkMat;


    private void OnEnable()
    {
        LayoutGrid();
        SetTileNeighbours();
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
                hex.SetMaterial((x + y) % 2 == 0 ? lightMat : darkMat);
                hex.DrawMesh();

                tile.transform.SetParent(transform, true);
            }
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

    private void SetTileNeighbours()
    {
        List<GameObject> children = new();
        //Fetch children to iterate through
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
    