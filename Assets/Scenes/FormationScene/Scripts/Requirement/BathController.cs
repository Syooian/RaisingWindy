using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 洗澡需求控制器
    /// </summary>
    public class BathController : RequirementActionControllerBase<BathController>
    {
        /*
         隨機決定此次回饋要正向還是負向
        且亦隨機決定要顯示哪種文本(三選一)
         */

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public override void RunController()
        {
            //設置訊息內容
            SetMessageStringKeys(
                LocalizationFunctions.Phase3_Req_Bath,
                LocalizationFunctions.Phase3_Caption_Bath,
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Bath_Positive1,
                    LocalizationFunctions.Phase3_Req_Bath_Positive2,
                    LocalizationFunctions.Phase3_Req_Bath_Positive3
                },
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Bath_Negative1,
                    LocalizationFunctions.Phase3_Req_Bath_Negative2,
                    LocalizationFunctions.Phase3_Req_Bath_Negative3
                },
                TropicalCycloneBabyFaceSpriteFunctions.Giggle01,
                TropicalCycloneBabyFaceSpriteFunctions.Pain01
            );

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Happy01);
        }
    }
}