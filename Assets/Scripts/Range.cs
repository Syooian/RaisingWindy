using UnityEngine;

/// <summary>
/// ﹚程㎝程
/// </summary>
[System.Serializable]
public struct Range
{
    /// <summary>
    /// 程
    /// </summary>
    public float Min;
    /// <summary>
    /// 程
    /// </summary>
    public float Max;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Min"></param>
    /// <param name="Max"></param>
    public Range(float Min, float Max)
    {
        this.Min = Min;
        this.Max = Max;
    }
}
