/// <summary>
/// 紀錄累積的需求度
/// </summary>
public struct RequirementStruct
{
    /// <summary>
    /// 飢餓
    /// </summary>
    public RequirementTimeAndResult Hungry;
    /// <summary>
    /// 洗澡
    /// </summary>
    public RequirementTimeAndResult Bath;
    /// <summary>
    /// 陪玩
    /// </summary>
    public RequirementTimeAndResult PlayWith;
    /// <summary>
    /// 垂直風切怪
    /// </summary>
    public RequirementTimeAndResult VerticalWindShear;

    /// <summary>
    /// 計算出現的需求總次數
    /// </summary>
    public int CountTime
    {
        get { return Hungry.Time + Bath.Time + PlayWith.Time + VerticalWindShear.Time; }
    }
    /// <summary>
    /// 計算滿足度總分
    /// </summary>
    public int CountResult
    {
        get { return Hungry.Result + Bath.Result + PlayWith.Result + VerticalWindShear.Result; }
    }

    public override string ToString()
    {
        return $"飢餓：{Hungry.Time}, 洗澡 : {Bath.Time}, 陪玩 : {PlayWith.Time}, 垂直風切怪 : {VerticalWindShear.Time}";
    }
}
/// <summary>
/// 
/// </summary>
public struct RequirementTimeAndResult
{
    /// <summary>
    /// 出現次數
    /// </summary>
    public int Time;
    /// <summary>
    /// 滿足度
    /// </summary>
    public int Result;
}