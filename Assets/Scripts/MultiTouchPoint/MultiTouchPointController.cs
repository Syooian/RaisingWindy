using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith.MultiTouchPoint
{
    /// <summary>
    /// 多點觸控控制器
    /// </summary>
    public class MultiTouchPointController : MonoBehaviour
    {


        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 生成數量範圍
        /// </summary>
        [SerializeField, Header("生成數量範圍")]
        Range TouchPointRange;
        /// <summary>
        /// 生成範圍半徑
        /// </summary>
        [SerializeField, Header("生成範圍半徑")]
        float TouchPointSpawnRadius = 5;
        /// <summary>
        /// 生成順序
        /// </summary>
        List<TouchPoint> GeneratedOrder = new List<TouchPoint>();
        /// <summary>
        /// 每個TouchPoint間的最小距離閾值
        /// </summary>
        [SerializeField, Header("TouchPoint間最小距離")]
        float MinDistanceBetweenPoints = 1.0f;

        /// <summary>
        /// 
        /// </summary>
        public void RunController()
        {
            ResetController();

            // 隨機生成數量
            int TouchPointCount = Random.Range((int)TouchPointRange.Min, (int)TouchPointRange.Max + 1);

            // 清空生成順序記錄
            GeneratedOrder.Clear();

            for (int i = 0; i < TouchPointCount; i++)
            {
                // 取得一個TouchPoint
                TouchPoint TouchPoint = GetButton();

                Vector3 position;

                // 嘗試生成位置，直到符合最小距離條件
                do
                {
                    // 隨機生成角度
                    float angle = Random.Range(0f, 360f);
                    float radian = angle * Mathf.Deg2Rad;

                    // 計算位置
                    float x = Mathf.Cos(radian) * TouchPointSpawnRadius;
                    float y = Mathf.Sin(radian) * TouchPointSpawnRadius;
                    position = new Vector3(x, y, 0);

                } while (!IsPositionValid(position));

                TouchPoint.transform.localPosition = position;

                //顯示生成順序
                TouchPoint.Text.text = (i + 1).ToString();

                // 啟用TouchPoint
                TouchPoint.gameObject.SetActive(true);

                // 記錄生成順序
                GeneratedOrder.Add(TouchPoint);
            }
        }

        /// <summary>
        /// 檢查位置是否有效（與其他TouchPoint的距離是否足夠）
        /// </summary>
        /// <param name="position">新生成的位置</param>
        /// <returns>是否有效</returns>
        private bool IsPositionValid(Vector3 position)
        {
            foreach (var touchPoint in GeneratedOrder)
            {
                if (Vector3.Distance(touchPoint.transform.localPosition, position) < MinDistanceBetweenPoints)
                {
                    return false;
                }
            }
            return true;
        }

        #region 預製物管理
        /// <summary>
        /// 按鈕預製物
        /// </summary>
        [SerializeField, Header("按鈕預製物")]
        GameObject Prb_TouchPoint;
        /// <summary>
        /// 按鈕生成陣列
        /// </summary>
        List<TouchPoint> Ary_TouchPoint = new List<TouchPoint>();

        /// <summary>
        /// 取一個按鈕
        /// </summary>
        TouchPoint GetButton()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                if (!Ary_TouchPoint[a].gameObject.activeSelf)
                {
                    return Ary_TouchPoint[a];
                }
            }

            // 沒有可用的按鈕，生成一個新的
            TouchPoint NewButton = Instantiate(Prb_TouchPoint, transform).GetComponent<TouchPoint>();
            Ary_TouchPoint.Add(NewButton);
            return NewButton;
        }
        #endregion


        public void ResetController()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                Ary_TouchPoint[a].gameObject.SetActive(false);
            }
        }
    }
}