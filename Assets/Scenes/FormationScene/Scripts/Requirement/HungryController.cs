using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.Hungry
{
    /// <summary>
    /// 肚子餓需求控制器
    /// </summary>
    public class HungryController : RequirementActionControllerBase<HungryController>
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

        /// <summary>
        /// 
        /// </summary>
        public override void RunController()
        {
            //設置訊息內容
            SetMessageStringKeys(
                LocalizationFunctions.Phase3_Req_Hungry,
                LocalizationFunctions.Phase3_Caption_Hungry,
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Hungry_Positive1,
                    LocalizationFunctions.Phase3_Req_Hungry_Positive2,
                    LocalizationFunctions.Phase3_Req_Hungry_Positive3
                },
                new string[]
                {
                    LocalizationFunctions.Phase3_Req_Hungry_Negative1,
                    LocalizationFunctions.Phase3_Req_Hungry_Negative2,
                    LocalizationFunctions.Phase3_Req_Hungry_Negative3
                },
                TropicalCycloneBabyFaceSpriteFunctions.Funny01,
                TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(NegativeMessageStringKey)
            );

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Surprise01);
        }
    }
}