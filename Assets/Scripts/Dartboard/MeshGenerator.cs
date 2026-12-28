using System.Collections.Generic;
using UnityEngine;

public static class MeshGenerator
{
    private const float dartboardDepth = 0.1f;
    private const float dartboardSize = 3f;
    private const int dartboardResolution = 20;

    public static Mesh GenerateDartboardMesh(DartboardData dartboardData)
    {
        int segmentCount = dartboardData.SliceCount;
        segmentCount *= dartboardResolution;
        var dartboard = new Mesh();
        var vertices = new List<Vector3>();
        var indices = new List<int>();
        var segmentWidth = Mathf.PI * 2f / segmentCount;
        var angle = segmentWidth *0.5f; //Slightly rotate to match actual dartboard orientation


        //Create dartboard front face
        vertices.Add(Vector3.zero); // Center vertex
        for (int i = 0; i < segmentCount + 2; i++)
        {
            float x = Mathf.Cos(angle); // Get point on x axis
            float z = Mathf.Sin(angle); // Get point on z axis
            vertices.Add(new Vector3(x, 0f, z) * dartboardSize); // Add vertex to list
            angle -= segmentWidth; // Adjust angle for next segment

            if (i > 1)
            {
                indices.Add(0);
                indices.Add(i - 1);
                indices.Add(i);
            }
        }

        //Create dartboard back face
        vertices.Add(new Vector3 (0f,-dartboardDepth,0f)); // Back Center vertex
        angle = segmentWidth * 0.5f;
        var backCenterIndex = vertices.Count - 1;
        for (int i = 0; i < segmentCount + 2; i++)
        {
            float x = Mathf.Cos(angle); // Get point on x axis
            float z = Mathf.Sin(angle); // Get point on z axis
            vertices.Add(new Vector3(x, -dartboardDepth, z) * dartboardSize); // Add vertex to list
            angle -= segmentWidth; // Adjust angle for next segment

            if (i > 1)
            {
                indices.Add(i + backCenterIndex);
                indices.Add(i - 1 + backCenterIndex);
                indices.Add(0 + backCenterIndex);



            }
        }
        //Generate Mesh Edges
        for (int i = 1; i < backCenterIndex - 2; i++)
        {
            indices.Add(i);
            indices.Add(i + backCenterIndex);
            indices.Add(i + backCenterIndex + 1);
            indices.Add(i + backCenterIndex + 1);
            indices.Add(i + 1);
            indices.Add(i);
        }


        dartboard.SetVertices(vertices);
        dartboard.SetIndices(indices, MeshTopology.Triangles, 0);
        dartboard.RecalculateNormals();
        dartboard.RecalculateBounds();
        return dartboard;
    }
    
}
