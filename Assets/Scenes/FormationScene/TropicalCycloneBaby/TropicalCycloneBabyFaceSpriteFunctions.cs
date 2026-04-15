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
        public const string Happy01 = "喜_01";//亦用作預設表情
        public const string Surprise01 = "驚訝_01";
        public const string Funny01 = "逗趣_01";
        public const string Angry01 = "生氣_01";
        public const string Scare01 = "嚇到_01";
        public const string Giggle01 = "傻笑_01";
        public const string Pain01 = "痛苦_01";
        public const string Faint01 = "暈_01";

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

                #endregion
                #region Phase3
                case LocalizationFunctions.Phase3_Req_Hungry:
                    return Surprise01;
                case LocalizationFunctions.Phase3_Req_Hungry_Positive1:
                case LocalizationFunctions.Phase3_Req_Hungry_Positive2:
                case LocalizationFunctions.Phase3_Req_Hungry_Positive3:
                    return Funny01;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative1:
                    return Angry01;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative2:
                    return Scare01;
                case LocalizationFunctions.Phase3_Req_Hungry_Negative3:
                    return Angry01;

                case LocalizationFunctions.Phase3_Req_PlayWith:
                    return Funny01;
                case LocalizationFunctions.Phase3_Req_PlayWith_Positive1:
                    return Giggle01;

                case LocalizationFunctions.Phase3_Req_Bath:
                    return Happy01;
                case LocalizationFunctions.Phase3_Req_Bath_Positive1:
                case LocalizationFunctions.Phase3_Req_Bath_Positive2:
                case LocalizationFunctions.Phase3_Req_Bath_Positive3:
                    return Giggle01;
                case LocalizationFunctions.Phase3_Req_Bath_Negative1:
                case LocalizationFunctions.Phase3_Req_Bath_Negative2:
                case LocalizationFunctions.Phase3_Req_Bath_Negative3:
                    return Pain01;
                #endregion

                default:
                    return Happy01;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static Dictionary<string, Gif> FaceSpritesCache = new Dictionary<string, Gif>();
    }
}