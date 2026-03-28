using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith.MultiTouchPoint
{
    /// <summary>
    /// 多點觸控控制器
    /// </summary>
    public class MultiTouchPointController : ControllerBase<MultiTouchPointController>
    {
        /// <summary>
        /// 是否正在運行中
        /// </summary>
        public bool IsRunning { get; private set; } = false;
        [SerializeField]
        bool isRunning;

        /// <summary>
        /// 畫線中
        /// </summary>
        public bool IsDrawing { get; private set; } = false;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            isRunning = IsRunning;

            if (isRunning)
            {
                // 偵測滑鼠按下
                if (Input.GetMouseButtonDown(0))
                {
                    IsDrawing = true;

                    ResetTouchPointsStatus();
                }

                if (Input.GetMouseButtonUp(0))
                {
                    IsDrawing = false;
                }
            }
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
        /// 每個TouchPoint間的最小距離閾值
        /// </summary>
        [SerializeField, Header("TouchPoint間最小距離")]
        float MinDistanceBetweenPoints = 1.0f;

        public override void RunController()
        {
            ResetController();
            CreateTouchPoint();

            IsRunning = true;
        }

        /// <summary>
        /// 該輪生成的點的數量
        /// </summary>
        int TouchPointCount;
        void CreateTouchPoint()
        {
            // 隨機生成數量
            TouchPointCount = Random.Range((int)TouchPointRange.Min, (int)TouchPointRange.Max + 1);
            OrderArray = new List<int>();

            float AngleStep = 360f / TouchPointCount; // 每個點的角度間隔
            float CurrentAngle = 0f; // 起始角度

            //測試
            //DrawCircleController.SetRotationDirection(RotationDirection.CounterClockwise);

            for (int i = 0; i < TouchPointCount; i++)
            {
                // 取得一個TouchPoint
                TouchPoint TouchPoint = GetButton();

                // 根據旋轉方向計算角度
                switch (MainControl.RotationDirection)
                {
                    case RotationDirection.Clockwise:// 順時針遞增
                        CurrentAngle = 360f - (i * AngleStep);
                        break;
                    case RotationDirection.CounterClockwise://逆時針遞減
                        CurrentAngle = i * AngleStep;
                        break;
                }

                //計算位置
                float Radian = CurrentAngle * Mathf.Deg2Rad;

                CurrentAngle += AngleStep; // 若位置無效，調整角度
                Radian = CurrentAngle * Mathf.Deg2Rad;

                TouchPoint.transform.localPosition = new Vector3(
                    Mathf.Cos(Radian) * TouchPointSpawnRadius,
                    Mathf.Sin(Radian) * TouchPointSpawnRadius,
                    0);

                //顯示生成順序
                TouchPoint.SetOrderNumber(i);

                // 啟用TouchPoint
                TouchPoint.gameObject.SetActive(true);
            }
        }
        /// <summary>
        /// 檢查位置是否有效（與其他TouchPoint的距離是否足夠）
        /// </summary>
        /// <param name="position">新生成的位置</param>
        /// <returns>是否有效</returns>
        private bool IsPositionValid(Vector3 position)
        {
            foreach (var touchPoint in Ary_TouchPoint)
            {
                if (Vector3.Distance(touchPoint.transform.localPosition, position) < MinDistanceBetweenPoints)
                {
                    return false;
                }
            }
            return true;
        }

        #region 接收滑鼠碰觸順序
        /// <summary>
        /// 接收滑鼠碰觸順序
        /// </summary>
        /// <param name="OrderNumber">順序號碼</param>
        public void SetOrderNumber(int OrderNumber)
        {
            //檢查該OrderNumber是否在生成順序中
            foreach (var Number in OrderArray)
            {
                if (Number == OrderNumber)
                {
                    return;
                }
            }

            OrderArray.Add(OrderNumber);

            FinalCheck();
        }
        /// <summary>
        /// 碰觸順序
        /// </summary>
        [SerializeField]
        List<int> OrderArray;
        #endregion

        /// <summary>
        /// 檢查所有TouchPoint的順序是否正確，並改變背景顏色
        /// </summary>
        void FinalCheck()
        {
            if (OrderArray.Count == TouchPointCount)//所有的點都已經被觸碰
            {
                //檢查順序是否正確
                bool IsCorrectOrder = true;

                Debug.Log("OrderArray: " + string.Join(", ", OrderArray));

                for (int i = 0; i < TouchPointCount; i++)
                {
                    if (OrderArray[i] != i)
                    {
                        IsCorrectOrder = false;
                        break;
                    }
                }

                // 根據檢查結果改變背景顏色
                Color FinalColor = IsCorrectOrder ? Color.green : Color.red;
                foreach (var TouchPoint in Ary_TouchPoint)
                {
                    TouchPoint.SetBGColor(FinalColor);
                }

                //結束運行
                IsRunning = false;
            }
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


        public override void ResetController()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                Ary_TouchPoint[a].gameObject.SetActive(false);
            }

            IsRunning = false;
        }

        /// <summary>
        /// 將觸碰點全部還原成未觸碰狀態
        /// </summary>
        void ResetTouchPointsStatus()
        {
            for (int a = 0; a < Ary_TouchPoint.Count; a++)
            {
                Ary_TouchPoint[a].SetBGColor(Color.white);
            }

            OrderArray.Clear();
        }

        //void DetectMouseOverTouchPoint()
        //{
        //    Vector3 MousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //    MousePosition.z = 0;

        //    foreach (var TouchPoint in GeneratedOrder)
        //    {
        //        if (!MousePassedOrder.Contains(TouchPoint) &&
        //            Vector3.Distance(TouchPoint.transform.localPosition, MousePosition) < MinDistanceBetweenPoints)
        //        {
        //            MousePassedOrder.Add(TouchPoint);
        //            TouchPoint.SetBackgroundColor(Color.blue); // 滑鼠經過後改為藍色
        //        }
        //    }
        //}

        //void CheckTouchPointOrder()
        //{
        //    bool IsCorrectOrder = true;

        //    // 檢查滑鼠經過的順序是否正確
        //    if (MousePassedOrder.Count == GeneratedOrder.Count)
        //    {
        //        for (int i = 0; i < GeneratedOrder.Count; i++)
        //        {
        //            if (MousePassedOrder[i] != GeneratedOrder[i])
        //            {
        //                IsCorrectOrder = false;
        //                break;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        IsCorrectOrder = false;
        //    }

        //    // 根據結果改變背景顏色
        //    Color FinalColor = IsCorrectOrder ? Color.green : Color.red;
        //    foreach (var TouchPoint in GeneratedOrder)
        //    {
        //        TouchPoint.SetBackgroundColor(FinalColor);
        //    }
        //}
    }
}