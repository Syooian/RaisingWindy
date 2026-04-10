using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 垂直風切需求控制器
    /// </summary>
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
                LocalizationFunctions.Phase3_Req_VerticalWindShear,
                LocalizationFunctions.Phase3_Caption_VerticalWindShear,
                new string[] { LocalizationFunctions.Phase3_Req_VerticalWindShear_Positive1 },
                new string[] { LocalizationFunctions.Phase3_Req_VerticalWindShear_Negative1 },
                "",
                TropicalCycloneBabyFaceSpriteFunctions.Faint01
            );

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Scare01);
        }
    }
}