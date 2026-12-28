using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DartboardData
{
    [SerializeField] private List<int> dartboardValues = new List<int>() { 20, 1, 18, 4, 13, 6, 10, 15, 2, 17, 3, 19, 7, 16, 8, 11, 14, 9, 12, 5 };
    public int SliceCount => dartboardValues.Count;
    [SerializeField] private List<DartboardSegment> dartboardSegments = new List<DartboardSegment>();

    public List<int> GetDartboardValues() { return dartboardValues; }

    public void AddDartboardSection(int value)
    {
        dartboardValues.Add(value);
    }
    public void AddDartboardSection(int value, int index)
    { 
        dartboardValues.Insert(index, value);
    }

    public void RemoveDartboardSection(int value)
    {
        dartboardValues.Remove(value);
    }

}

[System.Serializable]
public class DartboardSegment
{
    [SerializeField] private int multiValue = 1;
    public int MultiValue => multiValue;

    [SerializeField] private float multiSize = 0.1f;
    public float MultiSize => multiSize;
}