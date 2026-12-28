using System;
using UnityEngine;

public class Dartboard : MonoBehaviour
{
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private DartboardData dartboardData;
    void Awake()
    {
        SetMesh(MeshGenerator.GenerateDartboardMesh(dartboardData));
    }

    private void SetMesh(Mesh mesh)
    {
        meshFilter.mesh = mesh;
    }
}
