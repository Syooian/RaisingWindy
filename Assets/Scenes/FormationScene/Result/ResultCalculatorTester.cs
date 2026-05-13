using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    public class ResultCalculatorTester : MonoBehaviour
    {
        [SerializeField]
        TropicalCycloneArea TropicalCycloneArea;
        [SerializeField]
        int TropicalCycloneLevel = 1;
        [SerializeField]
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

            FormationController.Main.GetComponent<ResultCalculator>().StartCalcResult(TropicalCycloneLevel, ResultEffectLevel);
        }
    }
}