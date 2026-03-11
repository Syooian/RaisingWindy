using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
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
                });

            //設定動作控制器
            SetActionController(TropicalCycloneBabyFaceSpriteFunctions.Happy01, V =>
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
                    TropicalCycloneBabyFaceSpriteFunctions.Giggle01);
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
                    TropicalCycloneBabyFaceSpriteFunctions.Pain01);
            }
        }

        public override void ResetController()
        {
            // 實作邏輯或留空
        }
    }
}