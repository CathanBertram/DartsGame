using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public static class MeshGenerator
{
    private const float dartboardDepth = 0.1f;
    private const float dartboardSize = 3f;
    private const int dartboardResolution = 1;

    public static Mesh GenerateDartboardMesh(DartboardData dartboardData)
    {
        int segmentCount = dartboardData.SliceCount;
        segmentCount *= dartboardResolution;
        var dartboard = new Mesh();
        var vertices = new List<Vector3>();
        var indices = new List<int>();
        var segmentWidth = Mathf.PI * 2f / segmentCount;
        var angle = (segmentWidth * dartboardResolution) * 0.5f; //Slightly rotate to match actual dartboard orientation

        var dartboardSegments = dartboardData.GetDartboardSegments();
        int multiCount = dartboardSegments.Count;
        float singleSize = (1f - dartboardData.TotalMultiSize()) / multiCount;
        //Number of vertices in a single line of the dartboard mesh
        // + 1 for border vertex
        // + 1 for back face vertex
        // multicount * 3 as each multi will need an additional vertex for bullseye, multi ring and single segment
        int verticesInLine = 2 + multiCount * 3; 
        //Create dartboard front face
        vertices.Add(new Vector3(0f,0f,0f)); // Center vertex
        vertices.Add(new Vector3(0f,-dartboardData.Depth,0f)); // Back Center vertex
        for (int i = 0; i < segmentCount + 2; i++)
        {
            for (int j = 0; j < dartboardResolution; j++)
            {
                float x = Mathf.Cos(angle); // Get point on x axis
                float z = Mathf.Sin(angle); // Get point on z axis

                float pointDistance = 0; //Distance from center point
                for (int k = 0; k < multiCount * 2; k++)
                {
                    //Add Points for Bullseye
                    var segment = dartboardSegments[k % multiCount];
                    pointDistance += dartboardData.BullSize; //Increment Distance from center point by the size of the bullseye segment
                    var point = new Vector3(x, 0f, z) * pointDistance * dartboardSize; //Create vertex and multiply by distance from center point
                    vertices.Add(point); //Add vertex to list
                    ;
                    //If all bullseye points have been added, add a single segment after a multi
                    if (k < multiCount - 1) 
                        continue;
                    if(k == multiCount * 2 - 1) // Add Border After Final Multiplier Segment
                    {
                        //Create border vertices
                        pointDistance += dartboardData.BorderSize; //Increment Distance from center point by the size of the border segment
                        point = new Vector3(x, 0f, z) * pointDistance * dartboardSize; //Create vertex and multiply by distance from center point
                        vertices.Add(point); //Add vertex to list

                        //Create Back face vertices
                        point = new Vector3(x, 0f, z) * pointDistance * dartboardSize; //Create vertex and multiply by distance from center point and add depth to y axis
                        point = new Vector3(point.x, -dartboardData.Depth, point.z);
                        vertices.Add(point); //Add vertex to list
                        continue;
                    }

                    pointDistance += singleSize; //Increment Distance from center point by the size of the single segment
                    point = new Vector3(x, 0f, z) * pointDistance * dartboardSize; //Create vertex and multiply by distance from center point
                    vertices.Add(point); // Add vertex to list

                }

                angle -= segmentWidth; // Adjust angle for next segment

                if (i > 1)
                {

                    // Start index for necessary lines of vertices
                    // +2 to account for center vertex and back face vertex
                    int prevLineStartIndex = ((i - 1) * dartboardResolution) * verticesInLine + j + 2;
                    int curLineStartIndex = (i * dartboardResolution) * verticesInLine + j + 2;

                    for (int k = 0; k < verticesInLine; k++)
                    {
                        if (k == 0)
                        {
                            indices.Add(0);
                            indices.Add(prevLineStartIndex);
                            indices.Add(curLineStartIndex);

                            continue;
                        }
                        if(k == verticesInLine - 1)
                        {
                            indices.Add(1);
                            indices.Add(curLineStartIndex + k);
                            indices.Add(prevLineStartIndex + k);
                        }
                        indices.Add(prevLineStartIndex + k - 1);
                        indices.Add(prevLineStartIndex + k);
                        indices.Add(curLineStartIndex + k - 1);

                        indices.Add(curLineStartIndex + k - 1);
                        indices.Add(prevLineStartIndex + k);
                        indices.Add(curLineStartIndex + k);
                    }
                }

                //if (i > 1)
                //{
                //    indices.Add(0);
                //    indices.Add(i - 1);
                //    indices.Add(i);
                //}
            }         
        }

        //Create dartboard back face
        //vertices.Add(new Vector3 (0f,-dartboardDepth,0f)); // Back Center vertex
        //angle = (segmentWidth * dartboardResolution) * 0.5f;
        //var backCenterIndex = vertices.Count - 1;
        //for (int i = 0; i < segmentCount + 2; i++)
        //{
        //    for (int j = 0; j < dartboardResolution; j++)
        //    {

        //        float x = Mathf.Cos(angle); // Get point on x axis
        //        float z = Mathf.Sin(angle); // Get point on z axis
        //        vertices.Add(new Vector3(x, -dartboardDepth, z) * dartboardSize); // Add vertex to list
        //        angle -= segmentWidth; // Adjust angle for next segment

        //        if (i > 1)
        //        {
        //            indices.Add(i + backCenterIndex);
        //            indices.Add(i - 1 + backCenterIndex);
        //            indices.Add(0 + backCenterIndex);
        //        }
        //    }
        //}

        //Generate Mesh Edges
        //for (int i = 1; i < backCenterIndex - 2; i++)
        //{
        //    indices.Add(i);
        //    indices.Add(i + backCenterIndex);
        //    indices.Add(i + backCenterIndex + 1);
        //    indices.Add(i + backCenterIndex + 1);
        //    indices.Add(i + 1);
        //    indices.Add(i);
        //}


        dartboard.SetVertices(vertices);
        dartboard.SetIndices(indices, MeshTopology.Triangles, 0);
        dartboard.RecalculateNormals();
        dartboard.RecalculateBounds();
        return dartboard;
    }
    
}
