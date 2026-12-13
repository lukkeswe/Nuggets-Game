using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public int width = 20;
    public int depth = 20;
    public float cellSize = 1f;
    public float terrainThickness = 1f;

    [Header("Noise Settings")]
    public float largeScaleStrength = 3.0f;
    public float smallScaleStrength = 0.5f;
    public float largeScaleFrequency = 0.08f;
    public float smallScaleFrequency = 0.25f;

    private Mesh mesh;
    private float[,] heights;

    void Start()
    {
        GenerateTerrain();
    }

    void GenerateTerrain()
    {
        GenerateHeights();
        GenerateMesh();
    }

    void GenerateHeights()
    {
        heights = new float[width + 1, depth + 1];

        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                // Large-scale terrain
                float largeNoise = Mathf.PerlinNoise(x * largeScaleFrequency, z * largeScaleFrequency);

                // Small-scale terrain detail
                float smallNoise = Mathf.PerlinNoise(x * smallScaleFrequency, z * smallScaleFrequency);

                // Combine the two layers
                float height = 
                    largeNoise * largeScaleStrength +
                    smallNoise * smallScaleStrength;

                heights[x, z] = height;
            }
        }
    }


    void GenerateMesh()
    {
        mesh = new Mesh();

        MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();

        meshFilter.mesh = mesh;

        // Green material
        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit")
        );

        material.color = new Color(0.2f, 0.6f, 0.2f);
        meshRenderer.material = material;

        int topVertexCount = (width + 1) * (depth + 1);

        // Top vertices + bottom vertices
        Vector3[] vertices = new Vector3[topVertexCount * 2];

        // Create top and bottom vertices
        for (int z = 0; z <= depth; z++)
        {
            for (int x = 0; x <= width; x++)
            {
                int index = z * (width + 1) + x;

                float y = heights[x, z];

                vertices[index] = new Vector3(
                    x * cellSize,
                    y,
                    z * cellSize
                );

                vertices[index + topVertexCount] = new Vector3(
                    x * cellSize,
                    y - terrainThickness,
                    z * cellSize
                );
            }
        }

        // Top + bottom + side triangles
        int topTriangleCount = width * depth * 6;
        int sideTriangleCount = (width + depth) * 12;

        int[] triangles = new int[
            topTriangleCount * 2 + sideTriangleCount
        ];

        int triangleIndex = 0;

        // TOP SURFACE
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int vertex = z * (width + 1) + x;

                triangles[triangleIndex++] = vertex;
                triangles[triangleIndex++] = vertex + width + 1;
                triangles[triangleIndex++] = vertex + 1;

                triangles[triangleIndex++] = vertex + 1;
                triangles[triangleIndex++] = vertex + width + 1;
                triangles[triangleIndex++] = vertex + width + 2;
            }
        }

        // BOTTOM SURFACE
        int bottomOffset = topVertexCount;

        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int vertex = bottomOffset + z * (width + 1) + x;

                triangles[triangleIndex++] = vertex;
                triangles[triangleIndex++] = vertex + 1;
                triangles[triangleIndex++] = vertex + width + 1;

                triangles[triangleIndex++] = vertex + 1;
                triangles[triangleIndex++] = vertex + width + 2;
                triangles[triangleIndex++] = vertex + width + 1;
            }
        }

        // SIDE WALLS
        // Each edge connects the top and bottom vertices.

        // Front and back edges
        for (int x = 0; x < width; x++)
        {
            AddSideQuad(
                x,
                x + 1,
                vertices,
                triangles,
                ref triangleIndex,
                bottomOffset
            );

            int backStart = depth * (width + 1) + x;

            AddSideQuad(
                backStart + 1,
                backStart,
                vertices,
                triangles,
                ref triangleIndex,
                bottomOffset
            );
        }

        // Left and right edges
        for (int z = 0; z < depth; z++)
        {
            int leftStart = z * (width + 1);
            int rightStart = leftStart + width;

            AddSideQuad(
                leftStart,
                leftStart + width + 1,
                vertices,
                triangles,
                ref triangleIndex,
                bottomOffset
            );

            AddSideQuad(
                rightStart + width + 1,
                rightStart,
                vertices,
                triangles,
                ref triangleIndex,
                bottomOffset
            );
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        // Update collider after mesh generation
        MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
        meshCollider.sharedMesh = mesh;
    }


    void AddSideQuad(
        int topA,
        int topB,
        Vector3[] vertices,
        int[] triangles,
        ref int triangleIndex,
        int bottomOffset)
    {
        int bottomA = topA + bottomOffset;
        int bottomB = topB + bottomOffset;

        triangles[triangleIndex++] = topA;
        triangles[triangleIndex++] = bottomA;
        triangles[triangleIndex++] = topB;

        triangles[triangleIndex++] = topB;
        triangles[triangleIndex++] = bottomA;
        triangles[triangleIndex++] = bottomB;
    }

}