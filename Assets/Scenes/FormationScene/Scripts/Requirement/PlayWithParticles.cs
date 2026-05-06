using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith
{
    public class PlayWithParticles : MonoBehaviour
    {
        /// <summary>
        /// 順時針的粒子圖
        /// </summary>
        [SerializeField, Header("順時針的粒子圖")]
        Sprite[] ClockwiseSprites;
        /// <summary>
        /// 逆時針的粒子圖
        /// </summary>
        [SerializeField, Header("逆時針的粒子圖")]
        Sprite[] CounterClockwiseSprites;

        /// <summary>
        /// 依據目前是北半球或南半球，取得對應的粒子圖
        /// </summary>
        /// <returns></returns>
        public PlayWithRotationDirectionResources GetResources()
        {
            switch (MainControl.RotationDirection)
            {
                case RotationDirection.Clockwise:
                    return new PlayWithRotationDirectionResources
                    {
                        RequestMessageStringKey = LocalizationFunctions.Phase3_Req_PlayWith_Clockwise,
                        PositiveSprites = ClockwiseSprites,
                        NegativeSprites = CounterClockwiseSprites
                    };
                case RotationDirection.CounterClockwise:
                    return new PlayWithRotationDirectionResources
                    {
                        RequestMessageStringKey = LocalizationFunctions.Phase3_Req_PlayWith_CounterClockwise,
                        PositiveSprites = CounterClockwiseSprites,
                        NegativeSprites = ClockwiseSprites
                    };
                default:
                    return default;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public struct PlayWithRotationDirectionResources
    {
        /// <summary>
        /// 提示框Key
        /// </summary>
        public string RequestMessageStringKey;
        /// <summary>
        /// 負回饋的粒子圖
        /// </summary>
        public Sprite[] NegativeSprites;
        /// <summary>
        /// 正回饋的粒子圖
        /// </summary>
        public Sprite[] PositiveSprites;
    }
}
