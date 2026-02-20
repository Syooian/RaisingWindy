using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FormationScene.BGSizing
{
    /// <summary>
    /// 背景尺寸變換控制器
    /// </summary>
    public class BGSizingController : ControllerBase<BGSizingController>
    {
        /// <summary>
        /// 背景物件
        /// </summary>
        [SerializeField, Header("背景物件")]
        Image BGImage;

        /// <summary>
        /// 背景放大的速度
        /// </summary>
        [SerializeField, Header("背景放大的速度"), Min(1)]
        float SizingSpeed = 1;
        /// <summary>
        /// 背景放大的最大值
        /// </summary>
        [SerializeField, Header("背景放大的最大值")]
        float MaxiumSize = 5;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 正在縮放背景
        /// </summary>
        public bool IsSizing { get; private set; }
        /// <summary>
        /// 開始背景位置
        /// </summary>
        /// <param name="RiceCookerPosition">電鍋的座標</param>
        public void StartBGSizing(Vector2 RiceCookerPosition)
        {
            IsSizing = true;

            StartCoroutine(IE_Sizing(RiceCookerPosition));
        }

        [SerializeField]
        float Distance;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="RiceCookerWorldPosition">電鍋的世界座標</param>
        /// <returns></returns>
        IEnumerator IE_Sizing(Vector2 RiceCookerWorldPosition)
        {
            //紀錄背景物件的初始縮放和位置
            //Vector3 InitialScale = BGImage.rectTransform.localScale;
            //Debug.Log($"BGImage InitialScale : {InitialScale}");
            //Vector3 InitialPosition = BGImage.rectTransform.position;
            //Debug.Log($"BGImage InitialPosition : {InitialPosition}");

            //將電鍋的座標轉換為螢幕座標
            Vector3 RiceCookerScreenPosition = Camera.main.WorldToScreenPoint(RiceCookerWorldPosition);
            Debug.Log($"RiceCookerScreenPosition : {RiceCookerScreenPosition}");

            //計算背景物件的螢幕位置
            Vector3 BGImageScreenPosition = Camera.main.ScreenToWorldPoint(BGImage.rectTransform.position);
            Debug.Log($"BGImageScreenPosition : {BGImageScreenPosition}");

            /*
             * 在Canvas設定為Screen Space - Camera下，RectTransform的position是世界座標
             */

            //計算背景物件的目標位置，讓電鍋的世界座標對應到螢幕中心
            Vector3 BGImageTargetPosition = new Vector3
                (Screen.width / 2 - RiceCookerScreenPosition.x, Screen.height / 2 - RiceCookerScreenPosition.y, BGImageScreenPosition.z);
            Debug.Log($"BGImageTargetPosition : {BGImageTargetPosition}");

            while (Vector3.Distance(BGImage.rectTransform.anchoredPosition, BGImageTargetPosition) > 0.05f)
            {
                //線性插值計算位置
                BGImage.rectTransform.anchoredPosition = Vector3.MoveTowards(BGImage.rectTransform.anchoredPosition, BGImageTargetPosition, Time.deltaTime * SizingSpeed);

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
    }
}