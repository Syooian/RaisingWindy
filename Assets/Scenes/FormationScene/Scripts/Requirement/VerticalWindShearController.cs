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
                new string[] { LocalizationFunctions.Phase3_Req_VerticalWindShear_Negative1 });

            //設定動作控制器
            SetActionController("", V =>
            {
                //民眾按小颱風
                TropicalCycloneBaby.Main.SetTropicalCycloneBabyClickEvent(() =>
                {
                    StartCoroutine(WaitEffect());
                });
            });
        }

        /// <summary>
        /// 等待特效
        /// </summary>
        /// <returns></returns>
        IEnumerator WaitEffect()
        {
            //決定此次要正回饋還是負回饋
            int isPositive = Random.Range(0, 2);//1=True, 0=False
            //int isPositive = 1;//測試用，先固定為正回饋
            if (isPositive == 1)//正回饋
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
            }
            else//負回饋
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
            }
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}