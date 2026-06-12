using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LocalizationFunctions : MonoBehaviour
{
    #region 第一階段
    /// <summary>
    /// 第一階段表名
    /// </summary>
    public const string Phase1_TableName = "Phase1";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase1_TableName_RiceCookerMessageBox = "Phase1_RiceCookerMessageBox";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase1_TableName_Voice = "Phase1_Voice";

    #region 熱帶氣旋生成區域
    /// <summary>
    /// 熱帶氣旋生成區域：北太平洋
    /// </summary>
    public const string Phase1_TC_NorthPacific = "TC_NorthPacific";
    /// <summary>
    /// 熱帶氣旋生成區域：西北太平洋
    /// </summary>
    public const string Phase1_TC_NorthWestPacific = "TC_NorthWestPacific";
    /// <summary>
    /// 熱帶氣旋生成區域：東南太平洋
    /// </summary>
    public const string Phase1_TC_SouthEastPacific = "TC_SouthEastPacific";
    /// <summary>
    /// 熱帶氣旋生成區域：南太平洋
    /// </summary>
    public const string Phase1_TC_SouthPacific = "TC_SouthPacific";
    /// <summary>
    /// 熱帶氣旋生成區域：北大西洋
    /// </summary>
    public const string Phase1_TC_NorthAtlantic = "TC_NorthAtlantic";
    /// <summary>
    /// 熱帶氣旋生成區域：南大西洋
    /// </summary>
    public const string Phase1_TC_SouthAtlantic = "TC_SouthAtlantic";
    /// <summary>
    /// 熱帶氣旋生成區域：印度洋
    /// </summary>
    public const string Phase1_TC_Indian = "TC_Indian";
    /// <summary>
    /// 熱帶氣旋生成區域：赤道區
    /// </summary>
    public const string Phase1_TC_Equator = "TC_Equator";
    #endregion
    #endregion

    #region 第二階段
    /// <summary>
    /// 第二階段表名
    /// </summary>
    public const string Phase2_TableName = "Phase2";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_AssetTableName_Voice = "Phase2_Voice";

    #region Sprite
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_TableName = "Phase2_Sprite";

    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Success_Hurricane = "Gather_Success_Hurricane";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Failed_Hurricane = "Gather_Failed_Hurricane";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Success_Typhoon = "Gather_Success_Typhoon";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Failed_Typhoon = "Gather_Failed_Typhoon";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Success_Cyclone = "Gather_Success_Cyclone";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase2_Sprite_Gather_Failed_Cyclone = "Gather_Failed_Cyclone";
    #endregion

    /// <summary>
    /// 聚攏開始
    /// </summary>
    public const string Phase2_Gather_Start = "Gather_Start";
    /// <summary>
    /// 聚攏開始說明文字
    /// <para>我們最喜歡轉圈圈一起跳舞了</para>
    /// </summary>
    public const string Phase2_Gather_Start_Caption = "Gather_Start_Caption";
    /// <summary>
    /// 聚攏應援
    /// <para>加油！加油！我愈轉愈快，快成功了！</para>
    /// </summary>
    public const string Phase2_Gather_Support = "Gather_Support";
    /// <summary>
    /// 
    /// <para>轉錯方向嘍！</para>
    /// </summary>
    public const string Phase2_Gather_Support_WrongDirection = "Gather_Support_WrongDirection";
    /// <summary>
    /// 聚攏成功
    /// </summary>
    public const string Phase2_Gather_Success = "Gather_Success";
    /// <summary>
    /// 聚攏失敗前半文字
    /// </summary>
    public const string Phase2_Gather_Failed_A = "Gather_Failed_A";
    /// <summary>
    /// 聚攏失敗後半文字
    /// </summary>
    public const string Phase2_Gather_Failed_B = "Gather_Failed_B";
    /// <summary>
    /// 聚攏失敗下方說明
    /// </summary>
    public const string Phase2_Gather_Failed_Caption = "Gather_Failed_Caption";
    #endregion

    #region 第三階段
    /// <summary>
    /// 第三階段表名
    /// </summary>
    public const string Phase3_TableName = "Phase3";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase3_Sprite_TableName = "Phase3_Sprite";
    /// <summary>
    /// 
    /// </summary>
    public const string Phase3_Voice_TableName = "Phase3_Voice";

    #region 肚子餓
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓要求
    /// </summary>
    public const string Phase3_Req_Hungry = "Req_Hungry";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓正回饋1
    /// </summary>
    public const string Phase3_Req_Hungry_Positive1 = "Req_Hungry_Positive1";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓正回饋2
    /// </summary>
    public const string Phase3_Req_Hungry_Positive2 = "Req_Hungry_Positive2";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓正回饋3
    /// </summary>
    public const string Phase3_Req_Hungry_Positive3 = "Req_Hungry_Positive3";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓負回饋1
    /// </summary>
    public const string Phase3_Req_Hungry_Negative1 = "Req_Hungry_Negative1";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓負回饋2
    /// </summary>
    public const string Phase3_Req_Hungry_Negative2 = "Req_Hungry_Negative2";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓負回饋3
    /// </summary>
    public const string Phase3_Req_Hungry_Negative3 = "Req_Hungry_Negative3";
    /// <summary>
    /// 熱帶氣旋寶寶肚子餓操作說明
    /// </summary>
    public const string Phase3_Caption_Hungry = "Caption_Hungry";
    #endregion

    #region 陪玩
    /// <summary>
    /// 熱帶氣旋寶寶陪玩要求
    /// </summary>
    public const string Phase3_Req_PlayWith = "Req_PlayWith";
    /// <summary>
    /// 熱帶氣旋寶寶陪玩要求(順時針方向)
    /// </summary>
    public const string Phase3_Req_PlayWith_Clockwise = "Req_PlayWith_Clockwise";
    /// <summary>
    /// 熱帶氣旋寶寶陪玩要求(逆時針方向)
    /// </summary>
    public const string Phase3_Req_PlayWith_CounterClockwise = "Req_PlayWith_CounterClockwise";
    /// <summary>
    /// 熱帶氣旋寶寶陪玩正回饋1
    /// </summary>
    public const string Phase3_Req_PlayWith_Positive1 = "Req_PlayWith_Positive1";
    /// <summary>
    /// 熱帶氣旋寶寶陪玩負回饋1
    /// </summary>
    public const string Phase3_Req_PlayWith_Negative1 = "Req_PlayWith_Negative1";
    /// <summary>
    /// 陪玩操作說明
    /// </summary>
    public const string Phase3_Caption_PlayWith = "Caption_PlayWith";
    #endregion

    #region 洗澡
    /// <summary>
    /// 熱帶氣旋寶寶洗澡要求
    /// </summary>
    public const string Phase3_Req_Bath = "Req_Bath";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡正回饋1
    /// </summary>
    public const string Phase3_Req_Bath_Positive1 = "Req_Bath_Positive1";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡正回饋2
    /// </summary>
    public const string Phase3_Req_Bath_Positive2 = "Req_Bath_Positive2";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡正回饋3
    /// </summary>
    public const string Phase3_Req_Bath_Positive3 = "Req_Bath_Positive3";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡負回饋1
    /// </summary>
    public const string Phase3_Req_Bath_Negative1 = "Req_Bath_Negative1";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡負回饋2
    /// </summary>
    public const string Phase3_Req_Bath_Negative2 = "Req_Bath_Negative2";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡負回饋3
    /// </summary>
    public const string Phase3_Req_Bath_Negative3 = "Req_Bath_Negative3";
    /// <summary>
    /// 熱帶氣旋寶寶洗澡操作說明
    /// </summary>
    public const string Phase3_Caption_Bath = "Caption_Bath";
    #endregion

    #region 垂直風切怪
    /// <summary>
    /// 熱帶氣旋寶寶遭遇垂直風切怪
    /// </summary>
    public const string Phase3_Req_VerticalWindShear = "Req_VerticalWindShear";
    /// <summary>
    /// 熱帶氣旋寶寶遭遇垂直風切怪正回饋1
    /// </summary>
    public const string Phase3_Req_VerticalWindShear_Positive1 = "Req_VerticalWindShear_Positive1";
    /// <summary>
    /// 熱帶氣旋寶寶遭遇垂直風切怪負回饋1
    /// </summary>
    public const string Phase3_Req_VerticalWindShear_Negative1 = "Req_VerticalWindShear_Negative1";
    /// <summary>
    /// 熱帶氣旋寶寶遭遇垂直風切怪操作說明
    /// </summary>
    public const string Phase3_Caption_VerticalWindShear = "Caption_VerticalWindShear";
    #endregion
    #endregion

    #region 結算
    /// <summary>
    /// 結算表名(語音)
    /// </summary>
    public const string ResultCalculation_Voice_TableName = "ResultCalculation_Voice";
    /// <summary>
    /// 結算表名(圖)
    /// </summary>
    public const string ResultCalculation_Sprite_TableName = "ResultCalculation_Sprites";

    #region 氣旋育成失敗
    /// <summary>
    /// 氣旋育成失敗1
    /// </summary>
    public const string ResultCalculation_TC_FailEnd1 = "TC_FailEnd1";
    /// <summary>
    /// 氣旋育成失敗說明文字1
    /// <para>風子能量耗盡，已化作天使。下次挑戰請避開冷水與風切怪喔！</para>
    /// </summary>
    public const string ResultCalculation_Caption_FailEnd1 = "Caption_FailEnd1";
    /// <summary>
    /// 氣旋育成失敗2
    /// </summary>
    public const string ResultCalculation_TC_FailEnd2 = "TC_FailEnd2";
    /// <summary>
    /// 氣旋育成失敗說明文字2
    /// <para>環境不適合生存，風子已減弱消散。想養出又強又大的風子，記得餵它熱熱的水氣喔！</para>
    /// </summary>
    public const string ResultCalculation_Caption_FailEnd2 = "Caption_FailEnd2";
    /// <summary>
    /// 氣旋育成失敗3
    /// </summary>
    //[System.Obsolete("已廢棄，請勿使用", true)]
    //public const string ResultCalculation_TC_FailEnd3 = "TC_FailEnd3";
    /// <summary>
    /// 氣旋育成失敗說明文字3
    /// <para>風切怪太厲害了，把我吹得東倒西歪。雖然我沒辦法長大，但我現在是飛得最快的風子天使喔！我先回首頁等你了，掰掰！</para>
    /// </summary>
    //[System.Obsolete("已廢棄，請勿使用", true)]
    //public const string ResultCalculation_Caption_FailEnd3 = "Caption_FailEnd3";
    #endregion

    #region 氣旋育成成功
    /// <summary>
    /// 氣旋育成成功表名(語音)
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Voice_TableName = "ResultCalculation_CycloneSuccessEnd_Voice";
    /// <summary>
    /// 氣旋育成成功表名(圖)
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Sprite_TableName = "ResultCalculation_CycloneSuccessEnd_Sprites";

    /// <summary>
    /// 氣旋育成成功：一級
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C1 = "TC_SuccessEnd_C1";
    /// <summary>
    /// 氣旋育成成功：一級說明文字
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C1 = "Caption_SuccessEnd_C1";
    /// <summary>
    /// 氣旋育成成功：二級
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C2 = "TC_SuccessEnd_C2";
    /// <summary>
    /// 氣旋育成成功：二級說明文字
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C2 = "Caption_SuccessEnd_C2";
    /// <summary>
    /// 氣旋育成成功：三級
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C3 = "TC_SuccessEnd_C3";
    /// <summary>
    /// 氣旋育成成功：三級說明文字
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C3 = "Caption_SuccessEnd_C3";
    /// <summary>
    /// 氣旋育成成功：四級
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C4 = "TC_SuccessEnd_C4";
    /// <summary>
    /// 氣旋育成成功：四級說明文字
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C4 = "Caption_SuccessEnd_C4";
    /// <summary>
    /// 氣旋育成成功：五級
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C5 = "TC_SuccessEnd_C5";
    /// <summary>
    /// 氣旋育成成功：五級說明文字
    /// </summary>
    public const string ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C5 = "Caption_SuccessEnd_C5";
    #endregion

    #region 颶風育成成功
    /// <summary>
    /// 颶風育成成功表名(語音)
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Voice_TableName = "ResultCalculation_HurricaneSuccessEnd_Voice";
    /// <summary>
    /// 颶風育成成功表名(圖)
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Sprite_TableName = "ResultCalculation_HurricaneSuccessEnd_Sprites";

    /// <summary>
    /// 颶風育成成功：一級
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C1 = "TC_SuccessEnd_C1";
    /// <summary>
    /// 颶風育成成功：一級說明文字
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C1 = "Caption_SuccessEnd_C1";
    /// <summary>
    /// 颶風育成成功：二級
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C2 = "TC_SuccessEnd_C2";
    /// <summary>
    /// 颶風育成成功：二級說明文字
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C2 = "Caption_SuccessEnd_C2";
    /// <summary>
    /// 颶風育成成功：三級
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C3 = "TC_SuccessEnd_C3";
    /// <summary>
    /// 颶風育成成功：三級說明文字
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C3 = "Caption_SuccessEnd_C3";
    /// <summary>
    /// 颶風育成成功：四級
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C4 = "TC_SuccessEnd_C4";
    /// <summary>
    /// 颶風育成成功：四級說明文字
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C4 = "Caption_SuccessEnd_C4";
    /// <summary>
    /// 颶風育成成功：五級
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C5 = "TC_SuccessEnd_C5";
    /// <summary>
    /// 颶風育成成功：五級說明文字
    /// </summary>
    public const string ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C5 = "Caption_SuccessEnd_C5";

    #endregion

    #region 颱風育成成功
    /// <summary>
    /// 颱風育成成功表名(語音)
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_Voice_TableName = "ResultCalculation_TyphoonSuccessEnd_Voice";
    /// <summary>
    /// 颱風育成成功表名(圖)
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_Sprite_TableName = "ResultCalculation_TyphoonSuccessEnd_Sprites";

    /// <summary>
    /// 輕度颱風育成成功
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Mild = "TC_SuccessEnd_Typhoon_Mild";
    /// <summary>
    /// 輕度颱風育成成功說明文字
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Mild = "Caption_SuccessEnd_Typhoon_Mild";
    /// <summary>
    /// 中度颱風育成成功
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Moderate = "TC_SuccessEnd_Typhoon_Moderate";
    /// <summary>
    /// 中度颱風育成成功說明文字
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Moderate = "Caption_SuccessEnd_Typhoon_Moderate";
    /// <summary>
    /// 強烈颱風育成成功
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Strong = "TC_SuccessEnd_Typhoon_Strong";
    /// <summary>
    /// 強烈颱風育成成功說明文字
    /// </summary>
    public const string ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Strong = "Caption_SuccessEnd_Typhoon_Strong";
    #endregion
    #endregion

    #region 公用
    /// <summary>
    /// 公用表表名
    /// </summary>
    public const string Public_TableName = "Public";
    /// <summary>
    /// 公用表表名(圖)
    /// </summary>
    public const string Public_Sprites_TableName = "Public_Sprites";

    /// <summary>
    /// 颱風名稱
    /// </summary>
    public const string Public_TC_Typhoon = "TC_Typhoon";
    /// <summary>
    /// 颶風名稱
    /// </summary>
    public const string Public_TC_Hurricane = "TC_Hurricane";
    /// <summary>
    /// 氣旋名稱
    /// </summary>
    public const string Public_TC_Cyclone = "TC_Cyclone";
    /// <summary>
    /// 讀取中文字
    /// </summary>
    public const string Public_Loading = "Loading";
    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Table"></param>
    /// <param name="Key"></param>
    /// <returns></returns>
    public static string GetLocalizedString(string Table, string Key)
    {
        //Debug.Log($"GetLocalizedString : Table={Table}, Key={Key}");

        var Result = LocalizationSettings.StringDatabase.GetTableEntry(Table, Key);

        if (Result.Entry != null)
            return Result.Entry.GetLocalizedString();
        else
            return "";
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Table"></param>
    /// <param name="Key"></param>
    /// <returns></returns>
    public static Sprite GetLocalizedSprite(string Table, string Key)
    {
        var Result = LocalizationSettings.AssetDatabase.GetLocalizedAsset<Sprite>(Table, Key);

        return Result;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Table"></param>
    /// <param name="Key"></param>
    /// <returns></returns>
    public static AudioClip GetLocalizedAudio(string Table, string Key)
    {
        var Result = LocalizationSettings.AssetDatabase.GetLocalizedAsset<AudioClip>(Table, Key);

        return Result;
    }
}
