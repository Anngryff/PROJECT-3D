using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class GableTriangle : MonoBehaviour
{
    public float width = 14f;
    public float height = 1.8f;
    public float depth = 0.2f;

    private Mesh generatedMesh;

    private void OnEnable()
    {
        GenerateMesh();
    }

    private void OnValidate()
    {
        if (width <= 0 || height <= 0 || depth <= 0)
            return;

        GenerateMesh();
    }

    [ContextMenu("Generate Gable Mesh")]
    public void GenerateMesh()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null)
            return;

        if (generatedMesh != null)
        {
            DestroyImmediate(generatedMesh);
        }

        generatedMesh = new Mesh();
        generatedMesh.name = "Gable Triangle Mesh";

        Vector3[] vertices =
        {
            // Sisi depan
            new Vector3(-width / 2, 0, -depth / 2),
            new Vector3(width / 2, 0, -depth / 2),
            new Vector3(0, height, -depth / 2),

            // Sisi belakang
            new Vector3(-width / 2, 0, depth / 2),
            new Vector3(width / 2, 0, depth / 2),
            new Vector3(0, height, depth / 2)
        };

        int[] triangles =
        {
            // Depan
            0, 1, 2,

            // Belakang
            3, 5, 4,

            // Bawah
            0, 3, 4,
            0, 4, 1,

            // Kiri
            0, 2, 5,
            0, 5, 3,

            // Kanan
            1, 4, 5,
            1, 5, 2
        };

        generatedMesh.vertices = vertices;
        generatedMesh.triangles = triangles;

        generatedMesh.RecalculateNormals();
        generatedMesh.RecalculateBounds();

        meshFilter.sharedMesh = generatedMesh;
    }
}