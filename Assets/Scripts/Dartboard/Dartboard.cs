using UnityEngine;

public class Dartboard : MonoBehaviour
{
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private int[] dartboardSections = new int[] { 20, 1, 18, 4, 13, 6, 10, 15, 2, 17, 3, 19, 7, 16, 8, 11, 14, 9, 12, 5 };
    void Awake()
    {
        SetMesh(MeshGenerator.GenerateDartboardMesh(dartboardSections.Length));
    }

    private void SetMesh(Mesh mesh)
    {
        meshFilter.mesh = mesh;
    }
}
