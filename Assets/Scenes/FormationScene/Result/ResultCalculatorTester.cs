using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    public class ResultCalculatorTester : MonoBehaviour
    {
        [SerializeField]
        TropicalCycloneArea TropicalCycloneArea;
        [SerializeField, Header("熱帶氣旋等級")]
        int TropicalCycloneLevel = 1;
        [SerializeField, Header("結算特效等級")]
        int ResultEffectLevel = 1;

        private void Start()
        {
            MainControl.TropicalCycloneArea = TropicalCycloneArea;
        }

        /// <summary>
        /// 
        /// </summary>
        public void CaleResultTest()
        {
            MainControl.TropicalCycloneArea = TropicalCycloneArea;

            ResultCalculator.Main.LoadAssets();

            ResultCalculator.Main.StartCalcResult(TropicalCycloneLevel, ResultEffectLevel);
        }
    }
}