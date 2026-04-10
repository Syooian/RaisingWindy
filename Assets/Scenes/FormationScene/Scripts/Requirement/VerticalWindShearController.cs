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
                LocalizationFunctions.Phase3_Req_VerticalWindShear,
                LocalizationFunctions.Phase3_Caption_VerticalWindShear,
                new string[] { LocalizationFunctions.Phase3_Req_VerticalWindShear_Positive1 },
                new string[] { LocalizationFunctions.Phase3_Req_VerticalWindShear_Negative1 },
                "",
                TropicalCycloneBabyFaceSpriteFunctions.Faint01
            );

            //設定計時
            //垂直風切怪不須計時，因為該操作本身就有失敗情況

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Scare01/*, V =>
            {
                StopWaitVoiceStart();//垂直風切怪需求停止等待開始語音

                TropicalCycloneBaby.Main.StartStretch();
            }*/);
        }

        /// <summary>
        /// 接收操作結果
        /// </summary>
        /// <param name="Result"></param>
        public void GetResult(int Result)
        {
            StartCoroutine(WaitEffect(Result));
        }
        /// <summary>
        /// 等待特效
        /// </summary>
        /// <returns></returns>
        IEnumerator WaitEffect(int Result)
        {
            switch (Result)
            {
                case FormationController.RequirementResultPositive:
                    {
                        EffectController.Main.SetEffect(PositiveEffect);
                        EffectController.Main.RunController();

                        //等待特效結束
                        yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

                        CallFormationControllerWhenActionComplete(
                            FormationController.RequirementResultPositive,
                            PositiveMessageStringKey,
                            CaptionMessageStringKey,
                            PositiveMessageStringKey,
                            "");

                        break;
                    }
                case FormationController.RequirementResultNegative:
                    {
                        EffectController.Main.SetEffect(NegativeEffect);
                        EffectController.Main.RunController();

                        //等待特效結束
                        yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

                        CallFormationControllerWhenActionComplete(
                            FormationController.RequirementResultNegative,
                            NegativeMessageStringKey,
                            CaptionMessageStringKey,
                            NegativeMessageStringKey,
                            TropicalCycloneBabyFaceSpriteFunctions.Faint01);

                        break;
                    }
            }
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}