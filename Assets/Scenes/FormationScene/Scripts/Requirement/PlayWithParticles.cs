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
        public ParticleSpritesStruct GetParticleSprites()
        {
            switch (MainControl.RotationDirection)
            {
                case RotationDirection.Clockwise:
                    return new ParticleSpritesStruct { PositiveSprites = ClockwiseSprites, NegativeSprites = CounterClockwiseSprites };
                case RotationDirection.CounterClockwise:
                    return new ParticleSpritesStruct { PositiveSprites = CounterClockwiseSprites, NegativeSprites = ClockwiseSprites };
                default:
                    return default;
            }
        }
    }

    public struct ParticleSpritesStruct
    {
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
