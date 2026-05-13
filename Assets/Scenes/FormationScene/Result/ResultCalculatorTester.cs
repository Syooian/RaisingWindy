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
        int RequireAmount = 10;
        [SerializeField]
        int Grade = 0;
        [SerializeField]
        int ResultEffectLevel = 1;
        /// <summary>
        /// 
        /// </summary>
        public void CaleResultTest()
        {
            MainControl.TropicalCycloneArea = TropicalCycloneArea;

            FormationController.Main.GetComponent<ResultCalculator>().StartCalcResult(Grade, ResultEffectLevel);
        }
    }
}