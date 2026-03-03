using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalicationFunctions : MonoBehaviour
{
    #region 第一階段
    /// <summary>
    /// 
    /// </summary>
    public const string LocalizationPhase1StringTableName = "Phase1";
    #endregion

    #region 第二階段
    /// <summary>
    /// 
    /// </summary>
    public const string LocalizationPhase2StringTableName = "Phase2";
    #endregion

    #region 第三階段
    /// <summary>
    /// 
    /// </summary>
    public const string LocalizationPhase3StringTableName = "Phase3";

    #region 肚子餓
    /// <summary>
    /// 氣旋寶寶肚子餓要求
    /// </summary>
    public const string Phase3_Req_Hungry = "Req_Hungry";
    /// <summary>
    /// 氣旋寶寶肚子餓正回饋1
    /// </summary>
    public const string Phase3_Req_Hungry_Positive1 = "Req_Hungry_Positive1";
    /// <summary>
    /// 氣旋寶寶肚子餓正回饋2
    /// </summary>
    public const string Phase3_Req_Hungry_Positive2 = "Req_Hungry_Positive2";
    /// <summary>
    /// 氣旋寶寶肚子餓正回饋3
    /// </summary>
    public const string Phase3_Req_Hungry_Positive3 = "Req_Hungry_Positive3";
    /// <summary>
    /// 氣旋寶寶肚子餓負回饋1
    /// </summary>
    public const string Phase3_Req_Hungry_Negative1 = "Req_Hungry_Negative1";
    /// <summary>
    /// 氣旋寶寶肚子餓負回饋2
    /// </summary>
    public const string Phase3_Req_Hungry_Negative2 = "Req_Hungry_Negative2";
    /// <summary>
    /// 氣旋寶寶肚子餓負回饋3
    /// </summary>
    public const string Phase3_Req_Hungry_Negative3 = "Req_Hungry_Negative3";
    /// <summary>
    /// 氣旋寶寶肚子餓操作說明
    /// </summary>
    public const string Phase3_Caption_Hungry = "Caption_Hungry";
    #endregion

    #region 陪玩
    /// <summary>
    /// 氣旋寶寶陪玩要求
    /// </summary>
    public const string Phase3_Req_PlayWith = "Req_PlayWith";
    /// <summary>
    /// 氣旋寶寶陪玩正回饋1
    /// </summary>
    public const string Phase3_Req_PlayWith_Positive1 = "Req_PlayWith_Positive1";
    /// <summary>
    /// 陪玩操作說明
    /// </summary>
    public const string Phase3_Caption_PlayWith = "Caption_PlayWith";
    #endregion

    #region 洗澡
    /// <summary>
    /// 氣旋寶寶洗澡要求
    /// </summary>
    public const string Phase3_Req_Bath = "Req_Bath";
    /// <summary>
    /// 氣旋寶寶洗澡正回饋1
    /// </summary>
    public const string Phase3_Req_Bath_Positive1 = "Req_Bath_Positive1";
    /// <summary>
    /// 氣旋寶寶洗澡正回饋2
    /// </summary>
    public const string Phase3_Req_Bath_Positive2 = "Req_Bath_Positive2";
    /// <summary>
    /// 氣旋寶寶洗澡正回饋3
    /// </summary>
    public const string Phase3_Req_Bath_Positive3 = "Req_Bath_Positive3";
    /// <summary>
    /// 氣旋寶寶洗澡負回饋1
    /// </summary>
    public const string Phase3_Req_Bath_Negative1 = "Req_Bath_Negative1";
    /// <summary>
    /// 氣旋寶寶洗澡負回饋2
    /// </summary>
    public const string Phase3_Req_Bath_Negative2 = "Req_Bath_Negative2";
    /// <summary>
    /// 氣旋寶寶洗澡負回饋3
    /// </summary>
    public const string Phase3_Req_Bath_Negative3 = "Req_Bath_Negative3";
    /// <summary>
    /// 氣旋寶寶洗澡操作說明
    /// </summary>
    public const string Phase3_Caption_Bath = "Caption_Bath";
    #endregion

    #region 垂直風切怪
    /// <summary>
    /// 氣旋寶寶遭遇垂直風切怪
    /// </summary>
    public const string Phase3_Req_VerticalWindShear = "Req_VerticalWindShear";
    /// <summary>
    /// 氣旋寶寶遭遇垂直風切怪正回饋1
    /// </summary>
    public const string Phase3_Req_VerticalWindShear_Positive1 = "Req_VerticalWindShear_Positive1";
    /// <summary>
    /// 氣旋寶寶遭遇垂直風切怪負回饋1
    /// </summary>
    public const string Phase3_Req_VerticalWindShear_Negative1 = "Req_VerticalWindShear_Negative1";
    /// <summary>
    /// 氣旋寶寶遭遇垂直風切怪操作說明
    /// </summary>
    public const string Phase3_Caption_VerticalWindShear = "Caption_VerticalWindShear";
    #endregion
    #endregion

    /// <summary>
    /// 
    /// </summary>
    public const string LocalizationPublicStringTableName = "Public";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Table"></param>
    /// <param name="Key"></param>
    /// <returns></returns>
    public static string GetLocalizedString(string Table, string Key)
    {
        var Result = LocalizationSettings.StringDatabase.GetTableEntry(Table, Key);

        if (Result.Entry != null)
            return Result.Entry.GetLocalizedString();
        else
            return "";
    }
}
