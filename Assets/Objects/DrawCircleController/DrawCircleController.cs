using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 畫圓控制器
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class DrawCircleController : ControllerBase<DrawCircleController>
{
    /// <summary>
    /// 是否啟用畫圓
    /// <para>是否啟用畫圓功能中</para>
    /// </summary>
    public bool EnableDrawCircle { get; private set; }

    /// <summary>
    /// 判斷畫圈的閾值
    /// </summary>
    [SerializeField, Header("判斷畫圈的閾值")]
    float CircleThrehold = 200;
    /// <summary>
    /// 圓的中心點
    /// </summary>
    Vector2 CircleCenter;
    /// <summary>
    /// 記錄滑鼠軌跡
    /// <para>紀錄的是螢幕位置</para>
    /// </summary>
    [SerializeField]
    List<Vector2> MousePoints = new List<Vector2>();
    /// <summary>
    /// 是否正在畫圈
    /// <para>滑鼠點下正在畫圓中</para>
    /// </summary>
    public bool IsDrawingCircle { get; private set; }
    /// <summary>
    /// 最小半徑
    /// </summary>
    [SerializeField, Header("最小半徑")]
    float MinRadius = 40;
    /// <summary>
    /// 成圓的點數最小限制
    /// </summary>
    [SerializeField, Header("成圓的點數最小限制")]
    int MousePositionsMinimum = 40;
    /// <summary>
    /// 上一個點擊位置
    /// </summary>
    Vector3 LastMousePoint;

    #region 圈數紀錄
    /* 一次的畫圓：
     * 滑鼠點下到放開的過程中累積的圈數
     */

    /// <summary>
    /// 總畫圓的圈數
    /// </summary>
    public static int TotalCircleCount { get; private set; }
    /// <summary>
    /// 以正確方向畫圓時所畫的總圈數
    /// </summary>
    public static int TotalCircleCountOnCorrectDirection { get; private set; }
    /// <summary>
    /// 一次的畫圓圈數
    /// <para>滑鼠放開時歸0</para>
    /// </summary>
    public static int CircleCountOnDrawing { get; private set; }
    /// <summary>
    /// 一次的畫圓且以正確方向時的圈數
    /// <para>滑鼠放開時歸0</para>
    /// </summary>
    public static int CircleCountOnDrawingAndCorrectDirection { get; private set; }
    #endregion

    /// <summary>
    /// 滑鼠軌跡的中心點(世界座標)
    /// </summary>
    public static Vector2 MouseCircleWorldCenter { get; private set; }

    #region 顯示畫圓軌跡
    /// <summary>
    /// 顯示畫圓軌跡
    /// </summary>
    [Header("顯示畫圓軌跡")]
    public bool ShowCircleLine;
    /// <summary>
    /// 
    /// </summary>
    LineRenderer LineRenderer;
    #endregion

    override protected void Awake()
    {
        base.Awake();
        LineRenderer = GetComponent<LineRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        rotationDirection = RotationDirection;
        rotationDirectionOnDrawing = RotationDirectionOnDrawing;

        if (!EnableDrawCircle)
            return;

        //偵測滑鼠按下與移動
        if (Input.GetMouseButtonDown(0))
        {
            IsDrawingCircle = true;
            ResetMousePoints();
        }
        else if (Input.GetMouseButton(0) && IsDrawingCircle)
        {
            if (Vector3.Distance(LastMousePoint, Input.mousePosition) < 10)
            {
                //如果點擊位置一直停留在原點則跳出不計算
                //Debug.LogWarning("滑鼠停留在原點不動");
                return;
            }

            SetPoint();

            if (IsCircleDrawn())//成圓
            {
                RotationDirectionOnDrawing = DetermineCircleDirection();

                TotalCircleCount++;
                CircleCountOnDrawing++;
                if (IsCorrectDirection)//正確方向
                {
                    TotalCircleCountOnCorrectDirection++;
                    CircleCountOnDrawingAndCorrectDirection++;
                }
                CircleTimeIncreaseEvent.Invoke();

                ResetMousePoints();
            }
        }
        else if (Input.GetMouseButtonUp(0))//滑鼠放開，結束一次畫圓
        {
            IsDrawingCircle = false;
            CircleCountOnDrawing = 0;
            CircleCountOnDrawingAndCorrectDirection = 0;
        }
    }

    /// <summary>
    /// 畫圓方向
    /// </summary>
    public static RotationDirection RotationDirection { get; private set; }
    /// <summary>
    /// 畫圓方向
    /// </summary>
    [SerializeField, Header("畫圓方向")]
    RotationDirection rotationDirection;
    /// <summary>
    /// 設置畫圓方向
    /// </summary>
    /// <param name="RotationDirection"></param>
    public static void SetRotationDirection(RotationDirection RotationDirection)
    {
        DrawCircleController.RotationDirection = RotationDirection;
    }
    /// <summary>
    /// 當下畫圓時的方向
    /// </summary>
    public static RotationDirection RotationDirectionOnDrawing { get; private set; }
    /// <summary>
    /// 
    /// </summary>
    [SerializeField, Header("當下畫圓時的方向")]
    RotationDirection rotationDirectionOnDrawing;

    /// <summary>
    /// 是否是正確畫圓的方向
    /// </summary>
    public static bool IsCorrectDirection
    {
        get { return RotationDirectionOnDrawing == RotationDirection; }
    }

    /// <summary>
    /// 
    /// </summary>
    public override void RunController()
    {
        // 實作控制器啟動邏輯

        ResetController();

        EnableDrawCircle = true;
    }

    public void Stop()
    {
        StopAllCoroutines();
        EnableDrawCircle = false;
        IsDrawingCircle = false;
    }

    /// <summary>
    /// 判斷是否畫圓
    /// </summary>
    /// <returns></returns>
    bool IsCircleDrawn()
    {
        if (MousePoints.Count < MousePositionsMinimum)
            return false;

        Vector2 FirstPoint = MousePoints[0];
        Vector2 LastPoint = MousePoints[MousePoints.Count - 1];

        //判斷第一個點與最後一個點的距離是否小於閾值
        if (Vector2.Distance(FirstPoint, LastPoint) < CircleThrehold)
        {
            //============確認軌跡是否大致形成圓形============

            //計算滑鼠軌跡的中心點
            Vector2 Center = Vector2.zero;
            foreach (var Point in MousePoints)
            {
                Center += Point;
            }
            Center /= MousePoints.Count;
            /*
                •  計算滑鼠軌跡的中心點。
                •	MousePoints 是一個 List<Vector2>，用來記錄滑鼠移動時的每一個點的螢幕座標。
                •	透過將所有點的座標相加，然後除以點的數量，計算出這些點的平均值，這個平均值可以視為滑鼠軌跡的中心點。
             */
            MouseCircleWorldCenter = Camera.main.ScreenToWorldPoint(Center);

            //計算滑鼠軌跡的平均半徑
            float AverageRadius = 0;
            foreach (var Point in MousePoints)
            {
                AverageRadius += Vector2.Distance(Center, Point);
            }
            AverageRadius /= MousePoints.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡中每個點到中心點的距離的平均值，這個值可以視為滑鼠軌跡的平均半徑。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後將所有距離相加，最後除以點的數量，得到平均半徑。
             */

            //Debug.Log($"Avg : {AverageRadius}, Min : {MinRadius}");
            if (AverageRadius < MinRadius)
            {
                //Debug.LogWarning($"半徑過小 (Avg {AverageRadius} < Min {MinRadius}");
                return false;
            }

            //計算滑鼠軌跡的半徑變異數
            float Variance = 0;
            foreach (var Point in MousePoints)
            {
                Variance += Mathf.Abs(Vector2.Distance(Center, Point) - AverageRadius);
            }
            Variance /= MousePoints.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡的半徑變異數，用來判斷滑鼠軌跡是否接近圓形。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後與平均半徑 AverageRadius 的差值取絕對值，表示該點的半徑偏差。
                •	將所有點的偏差值相加，然後除以點的數量，得到平均偏差（變異數）。
             */

            //return Variance < CircleThrehold;
            bool IsCircle = Variance < CircleThrehold;
            //Debug.Log("IsCircle : " + IsCircle);
            return IsCircle;
        }

        return false;
    }

    /// <summary>
    /// 判斷劃出的圓是順時針還是逆時針
    /// </summary>
    /// <returns></returns>
    RotationDirection DetermineCircleDirection()
    {
        /*
            1.	計算滑鼠軌跡的中心點：
                •	先計算所有點的平均值，作為圓的中心點。
            2.	計算每個點的相對向量：
                •	將每個點的座標減去中心點，得到相對向量。
            3.	計算相鄰向量的叉積：
                •	使用兩個相鄰向量的叉積來判斷旋轉方向：
                •	如果叉積為正，表示逆時針。
                •	如果叉積為負，表示順時針。
            4.	統計方向：
                •	統計所有相鄰向量的叉積，根據結果判斷整體方向。
         */

        if (MousePoints.Count < MousePositionsMinimum)//點數不足，無法判斷
            return RotationDirection.None;

        // 計算相鄰向量的叉積
        float TotalCrossProduct = 0;
        for (int a = 0; a < MousePoints.Count - 1; a++)
        {
            Vector2 Current = MousePoints[a] - CircleCenter;
            Vector2 Next = MousePoints[a + 1] - CircleCenter;

            //計算叉積
            TotalCrossProduct += (Current.x * Next.y - Current.y * Next.x);
        }

        //判斷方向
        if (TotalCrossProduct > 0)
        {
            //Debug.Log("逆時針");
            return RotationDirection.CounterClockwise;
        }
        else if (TotalCrossProduct < 0)
        {
            //Debug.Log("順時針");
            return RotationDirection.Clockwise;
        }
        else
        {
            //Debug.Log("無法判斷方向");
            return RotationDirection.None;
        }
    }

    /// <summary>
    /// 增加新的點
    /// </summary>
    void SetPoint()
    {
        LastMousePoint = Input.mousePosition;
        MousePoints.Add(Input.mousePosition);

        if (ShowCircleLine)
            SetCircleRender();

        SetMousePointEvent.Invoke(Input.mousePosition);
    }

    /// <summary>
    /// 在畫面上畫圓
    /// </summary>
    void SetCircleRender()
    {
        LineRenderer.positionCount = MousePoints.Count;
        for (int a = 0; a < MousePoints.Count; a++)
        {
            var Point = Camera.main.ScreenToWorldPoint(MousePoints[a]);

            //CircleRenderer.SetPosition(a, MousePoints[a]);
            LineRenderer.SetPosition(a, new Vector3(Point.x, Point.y, 0));
        }
    }

    /// <summary>
    /// 畫圓次數增加的事件觸發
    /// </summary>
    [SerializeField, Header("畫圓次數增加的事件觸發")]
    UnityEvent CircleTimeIncreaseEvent;
    /// <summary>
    /// 生成路徑點事件觸發
    /// <para>生成一個路徑點時觸發此Event</para>
    /// </summary>
    [SerializeField, Header("生成路徑點事件觸發")]
    UnityEvent<Vector2> SetMousePointEvent;
    /// <summary>
    /// 清空路徑點事件觸發
    /// </summary>
    [SerializeField, Header("清空路徑點事件觸發")]
    UnityEvent CleanMousePointsEvent;

    void ResetMousePoints()
    {
        MousePoints.Clear();

        CleanMousePointsEvent.Invoke();

        LineRenderer.positionCount = 0;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void ResetController()
    {
        Stop();

        TotalCircleCount = 0;
        TotalCircleCountOnCorrectDirection = 0;
        CircleCountOnDrawing = 0;
        CircleCountOnDrawingAndCorrectDirection = 0;

        ResetMousePoints();
    }
}
