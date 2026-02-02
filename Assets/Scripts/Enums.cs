using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enums : MonoBehaviour
{
    /// <summary>
    /// 熱帶氣旋種類名稱
    /// </summary>
    public enum TropicalCycloneType
    {
        /// <summary>
        /// 颱風
        /// </summary>
        Typhoon,
        /// <summary>
        /// 颶風
        /// </summary>
        Hurricane,
        /// <summary>
        /// 氣旋
        /// </summary>
        Cyclone
    }

    /// <summary>
    /// 熱帶氣旋生成區域名稱
    /// </summary>
    public enum TropicalCycloneArea
    {
        /// <summary>
        /// 西北太平洋
        /// </summary>
        NorthWestPacific,
        /// <summary>
        /// 南太平洋
        /// </summary>
        SouthPacific,
        /// <summary>
        /// 東南太平洋
        /// </summary>
        SouthEastPacific,
        /// <summary>
        /// 印度洋
        /// </summary>
        Indian,
        /// <summary>
        /// 北大西洋
        /// </summary>
        NorthAtlantic,
        /// <summary>
        /// 南大西洋
        /// </summary>
        SouthAtlantic,
        /// <summary>
        /// 赤道區
        /// </summary>
        Equator
    }
}
