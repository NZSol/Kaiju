using UnityEngine;


/*
 * TO DO:
 *  Apply renamed Tile.cs to each tile upon creation
 *  Create noise system for assigning terrain types.
 *  Create and assign material based on terrain type (for demo purposes to see how it works)
 *  Assign neighbouring tiles to each tile as per guide in Assets > References > Grid > NeighbourAssignment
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
    }

    private void LayoutGrid()
    {
        for (int y = 0; y < gridSize.y; y++)
        {
            for(int x = 0; x < gridSize.x; x++)
            {
                GameObject tile = new GameObject($"Hex {x},{y}", typeof(HexRenderer));
                tile.transform.position = GetPositionForHexFromCoordinate(new Vector2Int(x, y));

                //tile.AddComponent<Tile>();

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

}
