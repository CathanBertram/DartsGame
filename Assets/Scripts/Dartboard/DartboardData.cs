using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DartboardData
{
    [SerializeField] private List<int> dartboardValues = new List<int>() { 20, 1, 18, 4, 13, 6, 10, 15, 2, 17, 3, 19, 7, 16, 8, 11, 14, 9, 12, 5 };
    public int SliceCount => dartboardValues.Count;
    [SerializeField] private List<DartboardSegment> dartboardSegments = new List<DartboardSegment>();
    [SerializeField] private float bullSize = 0.05f;
    public float BullSize => bullSize;

    [SerializeField] private float borderSize = 1f;
    public float BorderSize => borderSize;

    [SerializeField] private float depth = 1f;
    public float Depth => depth;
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

    public List<DartboardSegment> GetDartboardSegments()
    {
        dartboardSegments.Sort((x, y) => y.MultiValue.CompareTo(x.MultiValue));
        return dartboardSegments;
    }

    public float TotalMultiSize()
    {
        float totalMultiSize = 0f;
        foreach (var segment in dartboardSegments)
        {
            totalMultiSize += segment.MultiSize;
            totalMultiSize += bullSize;
        }
        return totalMultiSize; //Doubled to include bull multi
    }

}

[System.Serializable]
public class DartboardSegment
{
    [SerializeField] private int multiValue = 1;
    public int MultiValue => multiValue;

    [SerializeField][Range(0f,1f)] private float multiSize = 0.1f;
    public float MultiSize => multiSize;
}