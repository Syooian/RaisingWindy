using GifImporter;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 管理氣旋寶寶的表情對應
    /// </summary>
    public class TropicalCycloneBabyFaceSpriteFunctions : MonoBehaviour
    {
        #region 對應的Asset名稱
        public const string Confortable01 = "舒服1";
        public const string Confortable02 = "舒服2";
        public const string Confortable03 = "舒服3";

        public const string Unconfortable01 = "不舒服1";
        public const string Unconfortable02 = "不舒服2";
        public const string Unconfortable03 = "不舒服3";

        public const string Happy01 = "開心1";
        public const string Happy02 = "開心2";
        public const string Happy03 = "開心3";

        public const string HappyDoubleEyes01 = "開心雙眼1";
        public const string HappyDoubleEyes02 = "開心雙眼2";

        public const string Unhappy01 = "不開心1";
        public const string Unhappy02 = "不開心2";
        public const string Unhappy03 = "不開心3";

        public const string Speak01 = "講話1";

        public const string Accomplishment01 = "成就感1";
        public const string Accomplishment02 = "成就感2";
        public const string Accomplishment03 = "成就感3";

        public const string Angry01 = "憤怒1";
        public const string Angry02 = "憤怒2";
        public const string Angry03 = "憤怒3";

        public const string AngryDoubleEyes01 = "憤怒雙眼1";
        public const string AngryDoubleEyes02 = "憤怒雙眼2";

        public const string Boring01 = "無聊1";
        public const string Boring02 = "無聊2";
        public const string Boring03 = "無聊3";

        public const string Hungry01 = "餓肚子1";
        public const string Hungry02 = "餓肚子2";
        public const string Hungry03 = "餓肚子3";
        #endregion

        /// <summary>
        /// 表情與文本對應
        /// <para>輸入文本的Key後返回對應的表情名稱，如果帶入空字串的話直接返回預設表情(待機)</para>
        /// </summary>
        /// <param name="Key"></param>
        /// <returns></returns>
        public static string GetTropicalCycloneFaceName(string Key = "")
        {
            //Debug.Log($"GetTropicalCycloneFaceName : Key={Key}");

            switch (Key)
            {
                #region Phase1

                #endregion

                #region Phase2
                case LocalizationFunctions.Phase2_Gather_Success:
                    return Happy03;
                case LocalizationFunctions.Phase2_Sprite_Gather_Failed_Typhoon:
                case LocalizationFunctions.Phase2_Sprite_Gather_Failed_Hurricane:
                case LocalizationFunctions.Phase2_Sprite_Gather_Failed_Cyclone:
                    return Unhappy03;
                #endregion

                #region Phase3
                #region 肚子餓
                case LocalizationFunctions.Phase3_Req_Hungry:
                    return Hungry02;
                case LocalizationFunctions.Phase3_Req_Hungry_Positive1:
                    return Confortable03;
                case LocalizationFunctions.Phase3_Req_Hungry_Positive2:
                    return Happy02;
                case LocalizationFunctions.Phase3_Req_Hungry_Positive3:
                    return Happy03;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative1:
                    return Angry03;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative2:
                    return Unconfortable01;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative3:
                    return Unconfortable02;
                #endregion

                #region 陪玩
                case LocalizationFunctions.Phase3_Req_PlayWith:
                case LocalizationFunctions.Phase3_Req_PlayWith_Clockwise:
                case LocalizationFunctions.Phase3_Req_PlayWith_CounterClockwise:
                    return Boring03;
                case LocalizationFunctions.Phase3_Req_PlayWith_Positive1:
                    return Accomplishment03;
                case LocalizationFunctions.Phase3_Req_PlayWith_Negative1:
                    return Hungry03;
                #endregion

                #region 洗澡
                case LocalizationFunctions.Phase3_Req_Bath:
                    return Speak01;
                case LocalizationFunctions.Phase3_Req_Bath_Positive1:
                    return Confortable02;
                case LocalizationFunctions.Phase3_Req_Bath_Positive2:
                    return Happy01;
                case LocalizationFunctions.Phase3_Req_Bath_Positive3:
                    return Accomplishment02;
                case LocalizationFunctions.Phase3_Req_Bath_Negative1:
                    return Angry02;
                case LocalizationFunctions.Phase3_Req_Bath_Negative2:
                    return Unconfortable03;
                case LocalizationFunctions.Phase3_Req_Bath_Negative3:
                    return Unhappy02;
                #endregion

                #region 垂直風切
                case LocalizationFunctions.Phase3_Req_VerticalWindShear:
                    return Unconfortable02;
                case LocalizationFunctions.Phase3_Req_VerticalWindShear_Positive1:
                    return Happy03;
                case LocalizationFunctions.Phase3_Req_VerticalWindShear_Negative1:
                    return Unhappy03;
                #endregion
                #endregion

                #region 結算
                #region 熱帶氣旋育成失敗
                case LocalizationFunctions.ResultCalculation_Caption_FailEnd1:
                    return Unhappy03;
                case LocalizationFunctions.ResultCalculation_Caption_FailEnd2:
                    return Unconfortable01;
                //case LocalizationFunctions.ResultCalculation_Caption_FailEnd3:
                //    return Hungry03;
                #endregion

                #region 颱風育成成功
                case LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Mild:
                    return Accomplishment01;
                case LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Moderate:
                    return HappyDoubleEyes02;
                case LocalizationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Strong:
                    return AngryDoubleEyes02;
                #endregion

                #region 颶風育成成功
                case LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C1:
                    return Speak01;
                case LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C2:
                    return Confortable01;
                case LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C3:
                    return Angry01;
                case LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C4:
                    return HappyDoubleEyes01;
                case LocalizationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C5:
                    return AngryDoubleEyes01;
                #endregion

                #region 氣旋育成成功
                case LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C1:
                    return Speak01;
                case LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C2:
                    return Confortable03;
                case LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C3:
                    return Angry03;
                case LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C4:
                    return HappyDoubleEyes01;
                case LocalizationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C5:
                    return AngryDoubleEyes02;
                #endregion
                #endregion

                default:
                    return Boring02;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static Dictionary<string, Gif> FaceSpritesCache = new Dictionary<string, Gif>();
    }
}