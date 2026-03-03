using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

namespace FormationScene.Formation
{
    /// <summary>
    /// 負責熱帶氣旋的培育
    /// </summary>
    public class FormationController : ControllerBase<FormationController>
    {
        /// <summary>
        /// 動作正回饋
        /// </summary>
        public const int RequirementResultPositive = 1;
        /// <summary>
        /// 動作負回饋
        /// </summary>
        public const int RequirementResultNegative = -1;

        /// <summary>
        /// 需求次數
        /// <para>決定會出現多少次的需求</para>
        /// </summary>
        [SerializeField, Header("需求次數"), Tooltip("決定會出現多少次的需求")]
        int RequireAmount = 5;

        /// <summary>
        /// 每個需求之間的等待時間(秒)
        /// </summary>
        [SerializeField, Header("每個需求之間的等待時間(秒)"), Min(0)]
        float TimeBetweenRequire = 5;

        /// <summary>
        /// 需求滿足度累積
        /// </summary>
        RequirementStruct RequirementCount;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        TropicalCycloneBaby TropicalCycloneBaby;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        TextMeshProUGUI Txt_Caption;

        #region 動作控制器
        /// <summary>
        /// 洗澡
        /// </summary>
        [SerializeField]
        BathController BathController;
        /// <summary>
        /// 肚子餓
        /// </summary>
        [SerializeField]
        HungryController HungryController;
        /// <summary>
        /// 陪玩
        /// </summary>
        [SerializeField]
        PlayWith.PlayWithController PlayWithController;
        /// <summary>
        /// 垂直風切
        /// </summary>
        [SerializeField]
        VerticalWindShearController VerticalWindShearController;
        #endregion

        // Start is called before the first frame update
        void Start()
        {
            ResetController();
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
            StartCoroutine(IE_Run());
        }

        /// <summary>
        /// 強制設定需求，會覆蓋當前抽到的需求，用於測試
        /// </summary>
        Requirement? ForcePickedRequirement;
        /// <summary>
        /// 當次抽到的需求，以變數記錄下來再等動作控制器回傳結果時使用
        /// </summary>
        Requirement PickedRequirement;
        /// <summary>
        /// 是否正在等待需求結果回傳中
        /// </summary>
        bool WaittingForRequirementResult;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_Run()
        {
            var CurrentRequireTime = 0;//當前的需求次數

            //開啟氣旋寶寶物件
            TropicalCycloneBaby.gameObject.SetActive(true);

            //預先載入語言選單場景
            AsyncOperation LoadSceneOperation = SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
            LoadSceneOperation.allowSceneActivation = false;

            while (CurrentRequireTime < RequireAmount)
            {
                Txt_Caption.text = "";

                yield return new WaitForSeconds(TimeBetweenRequire);

                Debug.Log($"第{CurrentRequireTime + 1}次需求");

                //抽一次需求
                PickedRequirement = GetRequirement();
                #region 測試
                //PickedRequirement = Requirement.PlayWith;
                //DrawCircleController.SetRotationDirection(RotationDirection.Clockwise);
                #endregion

                string CaptionKey = "Caption_";
                var TropicalKey = "Req_";
                string SubKey = "";

                WaittingForRequirementResult = false;

                UnityAction CallAction = null;

                //顯示需求
                switch (PickedRequirement)
                {
                    case Requirement.Hungry:
                        SubKey = "Hungry";
                        CallAction = new UnityAction(HungryController.RunController);
                        break;
                    case Requirement.Bath:
                        SubKey = "Bath";
                        CallAction = new UnityAction(BathController.RunController);
                        break;
                    case Requirement.PlayWith:
                        SubKey = "PlayWith";
                        CallAction = new UnityAction(PlayWithController.RunController);
                        break;
                    case Requirement.VerticalWindShear:
                        SubKey = "VerticalWindShear";
                        CallAction = new UnityAction(VerticalWindShearController.RunController);
                        break;
                }

                //顯示說明文字
                Txt_Caption.text = LocalicationFunctions.GetLocalizedString(LocalicationFunctions.LocalizationPhase3StringTableName, CaptionKey + SubKey);

                MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.LocalizationPhase3StringTableName, TropicalKey + SubKey), EndAction: (V) =>
                {
                    CallAction.Invoke();
                });

                //等待動作控制器回傳結果
                WaittingForRequirementResult = true;
                yield return new WaitUntil(() => WaittingForRequirementResult == false);

                //如果遇到垂直風切怪，只要有一次負回饋就結束遊戲
                if (PickedRequirement == Requirement.VerticalWindShear && RequirementCount.VerticalWindShear.Result < 0)
                {
                    //跳出提示
                    MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.LocalizationPhase3StringTableName, "FormationFailEnd"), EndAction: new UnityEngine.Events.UnityAction<bool>(Result =>
                    {
                        //點下畫面後跳回語言選單
                        LoadSceneOperation.allowSceneActivation = true;
                    }));

                    //終止協程
                    yield break;
                }

                //熱帶氣旋動作反應



                CurrentRequireTime++;
                Debug.Log($"完成第{CurrentRequireTime}次需求");
            }

            Txt_Caption.text = "";

            #region 結算
            //跳出提示
            MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.LocalizationPhase3StringTableName, "FormationSuccessEnd"), EndAction: new UnityEngine.Events.UnityAction<bool>(Result =>
            {
                //點下畫面後跳回語言選單
                LoadSceneOperation.allowSceneActivation = true;
            }));
            #endregion
        }

        /// <summary>
        /// 動作控制器回傳回饋結果
        /// </summary>
        /// <param name="Result">滿足度<para>正回饋+1, 負回饋-1</para></param>
        public void SetRequirementResult(int Result)
        {
            Debug.Log($"需求{PickedRequirement}回饋結果 : {Result}");

            switch (PickedRequirement)
            {
                case Requirement.Hungry:
                    RequirementCount.Hungry.Result += Result;
                    break;
                case Requirement.Bath:
                    RequirementCount.Bath.Result += Result;
                    break;
                case Requirement.PlayWith:
                    RequirementCount.PlayWith.Result += Result;

                    MessageBox_Standard.Main.ShowMessage(LocalicationFunctions.GetLocalizedString(LocalicationFunctions.LocalizationPhase3StringTableName, "Req_PlayWith_Positive"));

                    break;
                case Requirement.VerticalWindShear:
                    RequirementCount.VerticalWindShear.Result += Result;
                    break;
            }

            WaittingForRequirementResult = false;
        }

        /// <summary>
        /// 強制設定需求取得
        /// </summary>
        /// <param name="Requirement"></param>
        public void ForceSetRequirement(Requirement? Requirement)
        {
            Debug.Log($"強制設定需求 : {Requirement}");

            ForcePickedRequirement = Requirement;
        }
        /// <summary>
        /// 取得需求
        /// </summary>
        /// <returns></returns>
        public Requirement GetRequirement()
        {
            Requirement SelectedRequirement;

            if (ForcePickedRequirement != null)//用於測試的強制設定需求
            {
                SelectedRequirement = (Requirement)ForcePickedRequirement;
            }
            else
            {
                //返回Requirement列舉的所有值
                List<Requirement> AvailableRequirements = System.Enum.GetValues(typeof(Requirement)).Cast<Requirement>().ToList();

                // 如果還沒出現過垂直風切怪，並且剩餘次數等於1，強制選擇垂直風切怪
                if (RequirementCount.VerticalWindShear.Time < 1 && RequirementCount.CountTime == RequireAmount - 1)
                {
                    SelectedRequirement = Requirement.VerticalWindShear;
                }
                else//隨機選擇需求
                {
                    SelectedRequirement = AvailableRequirements[Random.Range(0, AvailableRequirements.Count)];
                }
            }

            // 更新需求次數
            SetRequirementTime(SelectedRequirement);

            return SelectedRequirement;
        }
        /// <summary>
        /// 更新需求次數
        /// </summary>
        /// <param name="SelectedRequirement"></param>
        void SetRequirementTime(Requirement SelectedRequirement)
        {
            switch (SelectedRequirement)
            {
                case Requirement.Hungry:
                    RequirementCount.Hungry.Time++;
                    break;
                case Requirement.Bath:
                    RequirementCount.Bath.Time++;
                    break;
                case Requirement.PlayWith:
                    RequirementCount.PlayWith.Time++;
                    break;
                case Requirement.VerticalWindShear:
                    RequirementCount.VerticalWindShear.Time++;
                    break;
            }

            Debug.Log(RequirementCount.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ResetController()
        {
            RequirementCount = new RequirementStruct();

            TropicalCycloneBaby.gameObject.SetActive(false);
        }
    }
}