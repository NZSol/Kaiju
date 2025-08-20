using UnityEngine;
using TileInfo;
using System.Collections.Generic;
using System.Linq;


public class TileStats : MonoBehaviour
{

    //Non-Serializeable in editor. Add workaround for debugging purpose
    SortedDictionary<int, GameObject> angleMap = new SortedDictionary<int, GameObject>();

    [SerializeField]
    Vector2Int Id;

    //Temporary to view angleMap in editor
    [SerializeField]
    private List<GameObject> neighboursObjectList = new List<GameObject>();
    [SerializeField]
    private List<int> neighboursKeyList = new List<int>();


    public void SetNeighbours(SortedDictionary<int, GameObject> neighbours)
    {
        angleMap = neighbours;
        angleMap.OrderBy(x => x.Key);
        neighboursObjectList = angleMap.Values.ToList();
        neighboursKeyList = angleMap.Keys.ToList();
    }
    public SortedDictionary<int,GameObject> GetNeighbours()
    {
        return angleMap;
    }
    public void SetId(int x, int y)
    {
        Id.x = x;
        Id.y = y;
    }
    public Vector2Int GetId()
    {
        return Id;
    }

    //Resource Data
    [SerializeField]
    private TileTerrain _terrain;
    public TileTerrain Terrain
    {
        get { return _terrain; }
        set { _terrain = value; }
    }
    [SerializeField]
    private Resource _resource;
    public Resource Resource
    {
        get { return _resource; }
        set { _resource = value; }
    }
    [SerializeField]
    Richness richness;
    [SerializeField]
    int popCount;
}
