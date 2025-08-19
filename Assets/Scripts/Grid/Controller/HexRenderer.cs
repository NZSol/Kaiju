using UnityEngine;
using System.Collections.Generic;

//Information pertaining to faces used to build a hex
public struct Face
{
    public List<Vector3> vertices { get; private set; }
    public List<int> triangles { get; private set; }
    public List<Vector2> uvs { get; private set; }

    public Face(List<Vector3> vertices, List<int> triangles, List<Vector2> uvs)
    {
        this.vertices = vertices;
        this.triangles = triangles;
        this.uvs = uvs;
    }
}

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(TileStats))]
public class HexRenderer : MonoBehaviour
{

    private Mesh m_mesh;
    private MeshFilter m_meshFilter;
    private MeshRenderer m_meshRenderer;

    private List<Face> m_faces;

    [Range(0,9)]
    public float innerSize = 0;
    [Range(1, 10)]
    public float outerSize = 5;
    public float height = 1;
    public float outline = 1;

    //Generic handling of mesh set up
    private void Awake()
    {
        m_meshFilter = GetComponent<MeshFilter>();
        m_meshRenderer = GetComponent<MeshRenderer>();

        m_mesh = new Mesh();
        m_mesh.name = "Tile";

        m_meshFilter.mesh = m_mesh;
    }

    private void OnEnable()
    {
        DrawMesh();
    }


    public void DrawMesh()
    {
        DrawFaces();
        CombineFaces();
    }

    //Use helper functions to get verts, tris, and UV's to procedurally draw each triangle
    private void DrawFaces()
    {
        m_faces = new List<Face>();

        for(int point = 0; point < 6; point++)
        {
            m_faces.Add(CreateFace(innerSize, outerSize, height / 2f, height / 2f, point));
        }
    }

    //Get all Vertices, Triangles and UVs for building a hex pattern
    private Face CreateFace(float innerRad, float outerRad, float heightA, float heightB, int point)
    {
        Vector3 pointA = GetPoint(innerRad, heightB, point);
        Vector3 pointB = GetPoint(innerRad, heightB, (point < 5) ? point + 1 : 0);
        Vector3 pointC = GetPoint(outerRad, heightA, (point < 5) ? point + 1 : 0);
        Vector3 pointD = GetPoint(outerRad, heightA, point);

        List<Vector3> verts = new List<Vector3>() { pointA, pointB, pointC, pointD };
        List<int> tris = new List<int>() { 0, 1, 2, 2, 3, 0 };
        List<Vector2> uvs = new List<Vector2>() { new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 1), new Vector2(0, 0) };
        return new Face(verts, tris, uvs);
    }

    //Helper function to return vertex points of hex edges, rotated around a central point to build each tri
    protected Vector3 GetPoint(float size, float height, int index)
    {
        float angle_deg = 60 * index - 30;
        float angle_rad = Mathf.PI / 180f * angle_deg;
        return new Vector3((size * Mathf.Cos(angle_rad)), height, size * Mathf.Sin(angle_rad));
    }

    //Assign material from GridBuilder to renderer's material slot
    public void SetMaterial(Material mat)
    {

        m_meshRenderer.material = mat;
    }

    //Create single mesh from group of faces
    private void CombineFaces()
    {
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        for(int i = 0; i < m_faces.Count; i++)
        {
            verts.AddRange(m_faces[i].vertices);
            uvs.AddRange(m_faces[i].uvs);

            int offset = (4 * i);
            foreach(int tri in m_faces[i].triangles)
            {
                tris.Add(tri + offset);
            }
        }

        m_mesh.vertices = verts.ToArray();
        m_mesh.triangles = tris.ToArray();
        m_mesh.uv = uvs.ToArray();
        m_mesh.RecalculateNormals();
    }
}
