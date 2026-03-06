using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FormationScene.Formation
{
    /// <summary>
    /// 
    /// </summary>
    public class ResultCalculator : MonoBehaviour
    {
        /// <summary>
        /// 滿總分
        /// </summary>
        [SerializeField, Header("滿分")]
        int MaximumScore = 100;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 開始成績結算
        /// </summary>
        /// <param name="Req"></param>
        /// <param name="RequireAmount">需求次數</param>
        public void StartCalcResult(RequirementStruct Req, int RequireAmount)
        {
            //計算分級
            int GradeAmount = 0;

            var TropicalCycloneType = Functions.GetTropicalCycloneType(MainControl.TropicalCycloneArea);
            switch (TropicalCycloneType)
            {
                case TropicalCycloneType.Typhoon:
                    {
                        //颱風分成3個等級
                        GradeAmount = 3;
                        break;
                    }
                case TropicalCycloneType.Hurricane:
                case TropicalCycloneType.Cyclone:
                    {
                        //颶風和氣旋分成5個等級
                        GradeAmount = 5;
                        break;
                    }
            }

            #region 計算總分 (需要換算)
            //假如總分為100，可是遊玩次數只有10次，亦即就算每次都達成需求，也只能達成10分，所以要把總分換算成比例，才能正確評分

            // 計算 Req.CountResult 與 RequireAmount 的比例
            float NormalizedScore = (float)Req.CountResult / RequireAmount;

            // 將比例換算成 MaximumScore 的範圍
            int ResultTotalScore = Mathf.RoundToInt(NormalizedScore * MaximumScore);
            #endregion

            //計算每個等級的分數範圍
            int ScorePerGrade = MaximumScore / GradeAmount;
            int Grade = Mathf.Clamp(ResultTotalScore / ScorePerGrade, 0, GradeAmount);


            Debug.Log($"熱帶氣旋分類 : {TropicalCycloneType.ToLocalizedString()}, 總分(轉換前) : {Req.CountResult}, 總分(轉換後) : {ResultTotalScore}, 每個等級的分數範圍 : {ScorePerGrade}, 分級 : {Grade}");

            //取訊息的Key
            string TableKey = "", MessageKey = "", Caption = "", FaceSpriteName = "";
            if (Grade == 0)//沒有形成熱帶氣旋(總分不夠)
            {
                TableKey = LocalicationFunctions.ResultCalculation_TableName;
                MessageKey = LocalicationFunctions.ResultCalculation_TC_FailEnd2;
                Caption = LocalicationFunctions.ResultCalculation_Caption_FailEnd2;
            }
            else
            {
                switch (TropicalCycloneType)
                {
                    case TropicalCycloneType.Typhoon:
                        {
                            TableKey = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    MessageKey = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Mild;
                                    Caption = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Mild;
                                    break;
                                case 2:
                                    MessageKey = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Moderate;
                                    Caption = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Moderate;
                                    break;
                                case 3:
                                    MessageKey = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_TC_SuccessEnd_Typhoon_Strong;
                                    Caption = LocalicationFunctions.ResultCalculation_TyphoonSuccessEnd_Caption_SuccessEnd_Typhoon_Strong;
                                    break;
                            }
                            break;
                        }
                    case TropicalCycloneType.Hurricane:
                        {
                            TableKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    MessageKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C1;
                                    Caption = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C1;
                                    break;
                                case 2:
                                    MessageKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C2;
                                    Caption = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C2;
                                    break;
                                case 3:
                                    MessageKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C3;
                                    Caption = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C3;
                                    break;
                                case 4:
                                    MessageKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C4;
                                    Caption = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C4;
                                    break;
                                case 5:
                                    MessageKey = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_TC_SuccessEnd_C5;
                                    Caption = LocalicationFunctions.ResultCalculation_HurricaneSuccessEnd_Caption_SuccessEnd_C5;
                                    break;
                            }
                            break;
                        }
                    case TropicalCycloneType.Cyclone:
                        {
                            TableKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TableName;
                            switch (Grade)
                            {
                                case 1:
                                    MessageKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C1;
                                    Caption = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C1;
                                    break;
                                case 2:
                                    MessageKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C2;
                                    Caption = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C2;
                                    break;
                                case 3:
                                    MessageKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C3;
                                    Caption = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C3;
                                    break;
                                case 4:
                                    MessageKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C4;
                                    Caption = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C4;
                                    break;
                                case 5:
                                    MessageKey = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_TC_SuccessEnd_C5;
                                    Caption = LocalicationFunctions.ResultCalculation_CycloneSuccessEnd_Caption_SuccessEnd_C5;
                                    break;
                            }
                            break;
                        }
                }
            }

            //預先載入語言選單場景
            AsyncOperation LoadSceneOperation = SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
            LoadSceneOperation.allowSceneActivation = false;

            //跳出提示
            MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(TableKey, MessageKey), EndAction: new UnityEngine.Events.UnityAction<bool>(Result =>
            {
                //點下畫面後跳回語言選單
                LoadSceneOperation.allowSceneActivation = true;
            }));
        }
    }
}
