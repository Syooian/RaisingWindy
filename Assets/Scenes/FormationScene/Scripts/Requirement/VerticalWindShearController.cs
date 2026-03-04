using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    public class VerticalWindShearController : RequirementActionControllerBase<VerticalWindShearController>
    {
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
                LocalicationFunctions.Phase3_Req_VerticalWindShear,
                LocalicationFunctions.Phase3_Caption_VerticalWindShear,
                new string[] { LocalicationFunctions.Phase3_Req_VerticalWindShear_Positive1 },
                new string[] { LocalicationFunctions.Phase3_Req_VerticalWindShear_Negative1 });

            //設定動作控制器
            SetActionController(TropicalCycloneBabyFaceSpriteFunctions.Funny01, V =>
            {
            
            });
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}