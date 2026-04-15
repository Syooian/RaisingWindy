using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FormationScene
{
    /// <summary>
    /// 能量條顯示物件
    /// </summary>
    public class TropicalCycloneEnergyBar : MonoBehaviour
    {
        /// <summary>
        /// 能量條物件
        /// </summary>
        [SerializeField, Header("能量條物件")]
        Image Bar;

        private void OnEnable()
        {
            //依據目前語言更換能量條底圖
            GetComponent<Image>().sprite = LocalizationFunctions.GetLocalizedSprite(LocalizationFunctions.Phase3_Sprite_TableName, "EnergyBar");
        }

        /// <summary>
        /// 設定Bar的數值
        /// </summary>
        /// <param name="Max">最大值</param>
        /// <param name="Current">當前值</param>
        public void SetBarValue(float Max, float Current)
        {
            SetBarValue(Mathf.InverseLerp(0, Max, Current));
        }

        /// <summary>
        /// 設定Bar的數值
        /// </summary>
        /// <param name="Value">能量值(0~1)</param>
        public void SetBarValue(float Value)
        {
            Bar.fillAmount = Value;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetBar()
        {
            SetBarValue(0);
        }
    }
}