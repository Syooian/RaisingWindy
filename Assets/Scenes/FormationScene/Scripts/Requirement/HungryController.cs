using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.Hungry
{
    public class HungryController : RequirementActionControllerBase<HungryController>
    {
        /*
         隨機決定此次回饋要正向還是負向
        且亦隨機決定要顯示哪種文本(三選一)
         */

        /// <summary>
        /// 
        /// </summary>
        public bool IsRunning { get; private set; } = false;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (IsRunning)
            {

            }
        }

        #region 預製物管理
        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        GameObject Prb_HungryCloud;
        /// <summary>
        /// 
        /// </summary>
        List<HungryCloud> Ary_HungryCloud = new List<HungryCloud>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        HungryCloud GetHungryCloud()
        {
            for (int a = 0; a < Ary_HungryCloud.Count; a++)
            {
                if (!Ary_HungryCloud[a].gameObject.activeSelf)
                {
                    return Ary_HungryCloud[a];
                }
            }

            HungryCloud NewHungryCloud = Instantiate(Prb_HungryCloud, transform).GetComponent<HungryCloud>();
            Ary_HungryCloud.Add(NewHungryCloud);
            return NewHungryCloud;
        }

        /// <summary>
        /// 生成位置半徑
        /// </summary>
        [SerializeField, Header("生成位置半徑")]
        float Radius = 5.0f;
        /// <summary>
        /// 生成間隔
        /// </summary>
        [SerializeField, Header("生成間隔")]
        float SpawnInterval = 0.5f;

        /// <summary>
        /// 
        /// </summary>
        public void StartCreateHungryCloud()
        {
            IsRunning = true;
            Co_CreateHungryCloud = StartCoroutine(IE_CreateHungryCloud());
        }
        /// <summary>
        /// 
        /// </summary>
        Coroutine Co_CreateHungryCloud;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_CreateHungryCloud()
        {
            while (IsRunning)
            {
                CreateHungryCloud();
                yield return new WaitForSeconds(SpawnInterval);
            }
        }
        /// <summary>
        /// 生成一個小積雲物件
        /// </summary>
        void CreateHungryCloud()
        {
            // 隨機角度（弧度制）
            float Angle = Random.Range(0, Mathf.PI * 2);

            // 計算圓周上的位置
            Vector3 Position = new Vector3(
                transform.position.x + Mathf.Cos(Angle) * Radius,
                transform.position.y + Mathf.Sin(Angle) * Radius,
                transform.position.z
            );

            //生成物件
            HungryCloud HungryCloud = GetHungryCloud();

            var RequirementResult = FormationController.GetRequirementResult(true);
            Sprite[] CloudSprites = this.CloudSprites[RequirementResult + 1].Sprites;//因為得到的值可能是-1, 0, 1，所以需要加1來對應陣列索引

            //設置位置並啟用
            HungryCloud.transform.position = Position;
            HungryCloud.SetStart(transform.position, RequirementResult, CloudSprites);
            HungryCloud.gameObject.SetActive(true);
        }
        /// <summary>
        /// 關閉所有小積雲物件
        /// </summary>
        void CloseAllHungryCloud()
        {
            for (int a = 0; a < Ary_HungryCloud.Count; a++)
            {
                Ary_HungryCloud[a].gameObject.SetActive(false);
            }
        }
        #endregion

        /// <summary>
        /// 小積雲圖
        /// <para>依照負回饋[0], 無回饋[1], 正回饋的順序[2]</para>
        /// </summary>
        [SerializeField]
        CloudSpritesStruct[] CloudSprites;
        /// <summary>
        /// 
        /// </summary>
        [System.Serializable]
        struct CloudSpritesStruct
        {
            public Sprite[] Sprites;
        }

        /// <summary>
        /// 小積雲回饋總分
        /// </summary>
        int TotalCloudResultScore;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Result"></param>
        public void GetHungryCloudResult(int Result)
        {
            Debug.Log("接收到小積雲回饋 : " + Result);

            TotalCloudResultScore += Result;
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
                });

            //設定計時
            //TimeCounter.Main.StartCountdown(FormationController.Main.RequirementWaittingTime, () => StartCoroutine(WaitEffect(FormationController.RequirementResultNegative)));//肚子餓需求啟動倒數
            TimeCounter.Main.StartCountdown(PlayTime, () =>
            {
                ResetController();
                StartCoroutine(WaitEffect(TotalCloudResultScore > 0 ? FormationController.RequirementResultPositive : FormationController.RequirementResultNegative));
            });

            //設定動作控制器
            SetActionController(TropicalCycloneBabyFaceSpriteFunctions.Surprise01, V =>
            {
                StopWaitVoiceStart();//飢餓需求停止等待開始語音

                //民眾按小颱風
                //TropicalCycloneBaby.Main.SetTropicalCycloneBabyClickEvent(() =>
                //{
                //    StartCoroutine(WaitEffect());
                //});

                IsRunning = true;
                Co_CreateHungryCloud = StartCoroutine(IE_CreateHungryCloud());
            });
        }

        /// <summary>
        /// 等待特效
        /// </summary>
        /// <param name="RequirementResult">回饋值</param>
        /// <returns></returns>
        IEnumerator WaitEffect(int RequirementResult)
        {
            TimeCounter.Main.StopCountdown();//肚子餓需求停止計時
            //TropicalCycloneBaby.Main.CleanClickEvent();//清除小颱風按鈕事件，避免經由倒數觸發後又能經由畫面點擊觸發一次

            EffectStruct Effect = new EffectStruct();
            string MessageKey = "";
            string Face = "";

            switch (RequirementResult)
            {
                case FormationController.RequirementResultPositive://正回饋
                    {
                        Effect = PositiveEffect;
                        MessageKey = PositiveMessageStringKey;
                        Face = TropicalCycloneBabyFaceSpriteFunctions.Funny01;
                        break;
                    }
                case FormationController.RequirementResultNegative://負回饋
                    {
                        Effect = NegativeEffect;
                        MessageKey = NegativeMessageStringKey;
                        Face = TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName(NegativeMessageStringKey);
                        break;
                    }
            }

            EffectController.Main.SetEffect(Effect);
            EffectController.Main.RunController();

            //等待特效結束
            yield return new WaitWhile(() => EffectController.Main.IsImageRunning);

            CallFormationControllerWhenActionComplete(
                FormationController.RequirementResultNegative,
                MessageKey,
                CaptionMessageStringKey,
                MessageKey,
                Face);
        }

        public override void ResetController()
        {
            // 實作邏輯或留空

            StopAllCoroutines();
            IsRunning = false;
            TotalCloudResultScore = 0;

            CloseAllHungryCloud();
        }
    }
}