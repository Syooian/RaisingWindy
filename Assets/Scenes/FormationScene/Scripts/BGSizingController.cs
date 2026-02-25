using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FormationScene.BGSizing
{
    /// <summary>
    /// 背景縮放控制器
    /// </summary>
    public class BGSizingController : ControllerBase<BGSizingController>
    {
        /// <summary>
        /// 背景物件
        /// </summary>
        [SerializeField, Header("背景物件")]
        Image BGImage;

        /// <summary>
        /// 動畫時間
        /// </summary>
        [SerializeField, Header("動畫時間")]
        float Duration = 1;
        /// <summary>
        /// 背景放大的最大值
        /// </summary>
        [SerializeField, Header("背景放大的最大值")]
        float MaxiumSize = 5;

        // Start is called before the first frame update
        void Start()
        {
            RunController();
        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 電鍋的世界座標
        /// </summary>
        static Vector2 RiceCookerWorldPosition;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="RiceCookerWorldPosition">電鍋的世界座標</param>
        public static void SetBGSizing(Vector2 RiceCookerWorldPosition)
        {
            BGSizingController.RiceCookerWorldPosition = RiceCookerWorldPosition;
        }

        /// <summary>
        /// 
        /// </summary>
        public override void RunController()
        {
            StartCoroutine(IE_RunController());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_RunController()
        {
            //執行背景縮放
            StartBGSizing();
            //等待縮放完成
            yield return new WaitUntil(() => IsSizing == false);
            //間隔1秒
            yield return new WaitForSeconds(1);
            //呼叫積雲聚攏
            CloudController.Main.RunController();
        }


        /// <summary>
        /// 正在縮放背景
        /// </summary>
        public bool IsSizing { get; private set; }
        /// <summary>
        /// 開始背景位置
        /// <para>呼叫前請先呼叫<see cref="SetBGSizing(Vector2)"/></para>
        /// </summary>
        public void StartBGSizing()
        {
            IsSizing = true;

            StartCoroutine(IE_Sizing(RiceCookerWorldPosition));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="RiceCookerWorldPosition">電鍋的世界座標</param>
        /// <returns></returns>
        IEnumerator IE_Sizing(Vector2 RiceCookerWorldPosition)
        {
            //紀錄背景物件的初始縮放和位置
            Vector3 InitialScale = BGImage.rectTransform.localScale;
            //Debug.Log($"BGImage InitialScale : {InitialScale}");
            Vector3 InitialPosition = BGImage.rectTransform.anchoredPosition;
            //Debug.Log($"BGImage InitialPosition : {InitialPosition}");

            //將電鍋的座標轉換為螢幕座標
            Vector3 RiceCookerScreenPosition = Camera.main.WorldToScreenPoint(RiceCookerWorldPosition);
            //Debug.Log($"RiceCookerScreenPosition : {RiceCookerScreenPosition}");

            //計算背景物件的螢幕位置
            Vector3 BGImageScreenPosition = Camera.main.ScreenToWorldPoint(BGImage.rectTransform.position);
            //Debug.Log($"BGImageScreenPosition : {BGImageScreenPosition}");

            /*
             * 在Canvas設定為Screen Space - Camera下，RectTransform的position是世界座標
             */

            //計算背景物件的目標位置，讓電鍋的世界座標對應到螢幕中心
            Vector3 BGImageTargetPosition = new Vector3
                (Screen.width / 2 - RiceCookerScreenPosition.x, Screen.height / 2 - RiceCookerScreenPosition.y, BGImageScreenPosition.z) * MaxiumSize;
            //Debug.Log($"BGImageTargetPosition : {BGImageTargetPosition}");

            Vector3 BGImageTargetScale = new Vector3(MaxiumSize, MaxiumSize, BGImage.rectTransform.localScale.z);

            // 設定動畫的持續時間
            float ElapsedTime = 0f;
            float T;//插值比例

            while (ElapsedTime < Duration)
            {
                //計算插值比例
                T = ElapsedTime / Duration;

                //線性插值計算位置
                BGImage.rectTransform.anchoredPosition = Vector3.Lerp(InitialPosition, BGImageTargetPosition, T);

                //線性插值計算縮放
                BGImage.rectTransform.localScale = Vector3.Lerp(InitialScale, BGImageTargetScale, T);

                ElapsedTime += Time.deltaTime;

                yield return null;
            }

            IsSizing = false;

            Debug.LogWarning("End Sizing");

            //Debug.Log($"BGImageScreenPosition : {BGImageScreenPosition}");
            //Debug.Log($"BGImage.rectTransform.position  : {BGImage.rectTransform.position}");
            //Debug.Log($"BGImage.rectTransform.position Screen : {Camera.main.WorldToScreenPoint(BGImage.rectTransform.position)}");

            /*
                電鍋	359.5,383
                1	600,158
                5	3000,785
             */
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ResetController()
        {
            StopAllCoroutines();

            BGImage.rectTransform.anchoredPosition = Vector2.zero;
            BGImage.rectTransform.localScale = new Vector3(1, 1, BGImage.rectTransform.localScale.z);

            IsSizing = false;
        }
    }
}