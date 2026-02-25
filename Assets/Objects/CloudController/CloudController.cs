using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 積雲聚攏控制器
/// </summary>
public class CloudController : ControllerBase<CloudController>
{
    /*
     * 1. 偵測畫圈動作
        •	使用滑鼠或觸控輸入來偵測玩家在畫面上的畫圈動作。
        •	可以透過記錄滑鼠或觸控點的軌跡，判斷是否形成圓形。
        2. 計算雲物件的移動方向
        •	當偵測到畫圈動作後，計算每個雲物件到畫面中心的方向向量。
        •	使用插值（Lerp）或平滑移動的方式，讓雲物件逐漸移動到畫面中心。
        3. 實現雲物件的移動
        •	在每個雲物件的 Update 方法中，根據計算出的方向向量，逐步更新雲物件的位置，讓它們逐漸靠近中心點。
     * */

    /// <summary>
    /// 功能啟用中
    /// </summary>
    public bool IsAttracting { get; private set; } = false;

    /// <summary>
    /// 判斷畫圈的閾值
    /// </summary>
    [SerializeField]
    [Header("判斷畫圈的閾值")]
    float CircleThrehold = 0.5f;
    /// <summary>
    /// 雲移動的速度
    /// </summary>
    [SerializeField]
    [Header("雲移動的速度")]
    float AttractionSpeed = 1.0f;

    /// <summary>
    /// 記錄滑鼠軌跡
    /// </summary>
    [SerializeField]
    List<Vector2> MousePositions = new List<Vector2>();
    /// <summary>
    /// 是否正在畫圈
    /// </summary>
    [SerializeField]
    bool IsDrawingCircle = false;

    /// <summary>
    /// 最小半徑
    /// </summary>
    [SerializeField]
    [Header("最小半徑")]
    float MinRadius = 10;

    /// <summary>
    /// 畫圓的圈數
    /// </summary>
    public static int CircleTime { get; private set; }

    /// <summary>
    /// 雲的圖
    /// </summary>
    [SerializeField, Header("雲的圖")]
    Sprite[] Sp_CloudSprites;

    /// <summary>
    /// 遊玩時數
    /// <para>秒</para>
    /// </summary>
    [Header("遊玩時數(秒)")]
    public int PlayingTime;

    // Start is called before the first frame update
    void Start()
    {
        Ary_Clouds = new List<Cloud>();
    }

    /// <summary>
    /// 雲生成數量範圍
    /// </summary>
    [SerializeField, Header("雲生成數量")]
    Range CloudAmountRange;
    /// <summary>
    /// 雲初始距離圓心的距離範圍
    /// </summary>
    [SerializeField, Header("雲初始距離圓心的距離")]
    Range CloudToCenterRange;
    /// <summary>
    /// 雲生成大小的範圍
    /// </summary>
    [SerializeField, Header("雲生成大小的範圍")]
    Range CloudSizeRange;
    /// <summary>
    /// 雲照著中心旋轉的速度範圍
    /// </summary>
    [SerializeField, Header("雲照著中心旋轉的速度範圍")]
    Range CloudSpeedRange;
    /// <summary>
    /// 雲距離圓心的最小距離，任一雲的距離小於此距離後進入到下一階段
    /// <para>需小於<see cref="CloudRange.Min"/></para>
    /// </summary>
    [SerializeField, Header("雲距離圓心的最小距離，任一雲的距離小於此距離後進入到下一階段")]
    float CloudMinimumRange;

    /// <summary>
    /// 
    /// <para>需先呼叫<see cref="SetRotationDirection"/>以確認旋轉方向</para>
    /// </summary>
    public override void RunController()
    {
        if (RotationDirection == RotationDirection.None)
        {
            Debug.LogWarning("該海域無法形成熱帶氣旋或是尚未呼叫SetTropicalCycloneArea以確認旋轉方向");
            return;
        }

        CreateCloud();

        StartCoroutine(IE_CountTime());

        IsAttracting = true;
    }

    /// <summary>
    /// 聚攏計時
    /// </summary>
    /// <returns></returns>
    IEnumerator IE_CountTime()
    {
        Debug.Log($"開始計時 {PlayingTime} 秒");

        yield return new WaitForSeconds(PlayingTime);

        IsAttracting = false;

        //時間結束前沒有成功把積雲聚攏，跳回語言選單畫面
        MessageBox_Standard.Main.ShowMessage("沒有在時間內將積雲聚攏", EndAction: (Value) =>
        {
            SceneManager.LoadSceneAsync(SceneManagerController.LanguageScene);
        });
    }

    /// <summary>
    /// 雲的預製物
    /// </summary>
    [SerializeField, Header("雲的預製物")]
    GameObject Prb_Cloud;
    /// <summary>
    /// 記錄雲的物件的陣列
    /// </summary>
    List<Cloud> Ary_Clouds;
    /// <summary>
    /// 生成雲物件
    /// </summary>
    void CreateCloud()
    {
        var CreateAmount = Random.Range(CloudAmountRange.Min, CloudAmountRange.Max + 1);

        for (int a = 0; a < CreateAmount; a++)
        {
            Cloud Cloud;

            if (Ary_Clouds.Count > a)
            {
                Cloud = Ary_Clouds[a];
            }
            else
            {
                Cloud = Instantiate(Prb_Cloud, Vector3.zero, Quaternion.identity, transform).GetComponent<Cloud>();
                Ary_Clouds.Add(Cloud);
            }

            //設定雲
            Cloud.SetCloud(Sp_CloudSprites, CloudToCenterRange, CloudSizeRange, CloudSpeedRange);

            //顯示雲的物件
            Cloud.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 上一個點擊位置
    /// </summary>
    Vector3 LastMousePoint;

    /// <summary>
    /// 旋轉方向
    /// </summary>
    public static RotationDirection RotationDirection { get; private set; }
    /// <summary>
    /// 設置熱帶氣旋的旋轉方向
    /// <para>呼叫前須先確任<see cref="MainControl.TropicalCycloneArea"/>的值是否設定正確</para>
    /// </summary>
    public static void SetRotationDirection()
    {
        switch (MainControl.TropicalCycloneArea)
        {
            //北半球
            case TropicalCycloneArea.NorthIndian:
            case TropicalCycloneArea.NorthWestPacific:
            case TropicalCycloneArea.NorthAtlantic:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}熱帶氣旋為逆時針方向");
                    RotationDirection = RotationDirection.CounterClockwise;
                    break;
                }
            //南半球
            case TropicalCycloneArea.SouthIndian:
            case TropicalCycloneArea.SouthPacific:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}熱帶氣旋為順時針方向");
                    RotationDirection = RotationDirection.Clockwise;
                    break;
                }
            case TropicalCycloneArea.Equator:
            case TropicalCycloneArea.SouthEastPacific:
            case TropicalCycloneArea.SouthAtlantic:
                {
                    Debug.LogWarning($"{MainControl.TropicalCycloneArea}無法形成熱帶氣旋");
                    RotationDirection = RotationDirection.None;
                    break;
                }
        }
    }

    /// <summary>
    /// 生成路徑點事件觸發
    /// <para>生成一個路徑點時觸發此Event</para>
    /// </summary>
    [SerializeField, Header("生成路徑點事件觸發")]
    UnityEvent<Vector2> SetDotAction;
    /// <summary>
    /// 清空路徑點事件觸發
    /// </summary>
    [SerializeField, Header("清空路徑點事件觸發")]
    UnityEvent CleanDotAction;

    // Update is called once per frame
    void Update()
    {
        if (!IsAttracting)
            return;

        //偵測滑鼠按下與移動
        if (Input.GetMouseButtonDown(0))
        {
            IsDrawingCircle = true;
            ResetDot();
        }
        else if (Input.GetMouseButton(0) && IsDrawingCircle)
        {
            if (Vector3.Distance(LastMousePoint, Input.mousePosition) < 10)
            {
                //如果點擊位置一直停留在原點則跳出不計算
                Debug.LogWarning("滑鼠停留在原點不動");
                return;
            }

            LastMousePoint = Input.mousePosition;


            MousePositions.Add(Input.mousePosition);

            SetDotAction.Invoke(Input.mousePosition);

            if (IsCircleDrawn())
            {
                var CircleDirection = DetermineCircleDirection();
                if (CircleDirection == RotationDirection)
                {
                    CircleTime++;
                    //foreach (var Cloud in Clouds)
                    //{
                    //    Cloud.SetTargetPosition(transform.position, AttractionSpeed * 0.01f * CircleTime);
                    //}

                    foreach (var Cloud in Ary_Clouds)
                    {
                        Cloud.SetNewDistanceToCenter();
                    }
                }

                ResetDot();
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            IsDrawingCircle = false;
        }

        //任一雲是否已小於最小距離
        foreach (var Cloud in Ary_Clouds)
        {
            if (Vector2.Distance(Cloud.transform.position, transform.position) < CloudMinimumRange)
            {
                Debug.LogWarning("進入下一階段");

                ResetController();
            }
        }
    }

    /// <summary>
    /// 成圓的點數最小限制
    /// </summary>
    const int MousePositionsMinimum = 10;

    /// <summary>
    /// 圓的中心點
    /// </summary>
    Vector2 CircleCenter;
    /// <summary>
    /// 滑鼠軌跡的中心點
    /// <para>已轉換為世界座標</para>
    /// </summary>
    public static Vector2 MouseCenter { get; private set; }
    /// <summary>
    /// 判斷是否畫圓
    /// </summary>
    /// <returns></returns>
    bool IsCircleDrawn()
    {
        if (MousePositions.Count < MousePositionsMinimum)
            return false;

        Vector2 FirstPoint = MousePositions[0];
        Vector2 LastPoint = MousePositions[MousePositions.Count - 1];

        //判斷第一個點與最後一個點的距離是否小於閾值
        if (Vector2.Distance(FirstPoint, LastPoint) < CircleThrehold)
        {
            //============確認軌跡是否大致形成圓形============

            //計算滑鼠軌跡的中心點
            Vector2 Center = Vector2.zero;
            foreach (var Point in MousePositions)
            {
                Center += Point;
            }
            Center /= MousePositions.Count;
            /*
                •  計算滑鼠軌跡的中心點。
                •	MousePositions 是一個 List<Vector2>，用來記錄滑鼠移動時的每一個點的螢幕座標。
                •	透過將所有點的座標相加，然後除以點的數量，計算出這些點的平均值，這個平均值可以視為滑鼠軌跡的中心點。
             */
            MouseCenter = Camera.main.ScreenToWorldPoint(Center);

            //計算滑鼠軌跡的平均半徑
            float AverageRadius = 0;
            foreach (var Point in MousePositions)
            {
                AverageRadius += Vector2.Distance(Center, Point);
            }
            AverageRadius /= MousePositions.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡中每個點到中心點的距離的平均值，這個值可以視為滑鼠軌跡的平均半徑。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後將所有距離相加，最後除以點的數量，得到平均半徑。
             */

            Debug.Log($"Avg : {AverageRadius}, Min : {MinRadius}");
            if (AverageRadius < MinRadius)
            {
                Debug.LogWarning($"半徑過小 (Avg {AverageRadius} < Min {MinRadius}");
                return false;
            }

            //計算滑鼠軌跡的半徑變異數
            float Variance = 0;
            foreach (var Point in MousePositions)
            {
                Variance += Mathf.Abs(Vector2.Distance(Center, Point) - AverageRadius);
            }
            Variance /= MousePositions.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡的半徑變異數，用來判斷滑鼠軌跡是否接近圓形。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後與平均半徑 AverageRadius 的差值取絕對值，表示該點的半徑偏差。
                •	將所有點的偏差值相加，然後除以點的數量，得到平均偏差（變異數）。
             */

            //return Variance < CircleThrehold;
            bool IsCircle = Variance < CircleThrehold;
            Debug.Log("IsCircle : " + IsCircle);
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

        if (MousePositions.Count < MousePositionsMinimum)//點數不足，無法判斷
            return RotationDirection.None;

        // 計算相鄰向量的叉積
        float TotalCrossProduct = 0;
        for (int a = 0; a < MousePositions.Count - 1; a++)
        {
            Vector2 Current = MousePositions[a] - CircleCenter;
            Vector2 Next = MousePositions[a + 1] - CircleCenter;

            //計算叉積
            TotalCrossProduct += (Current.x * Next.y - Current.y * Next.x);
        }

        //判斷方向
        if (TotalCrossProduct > 0)
        {
            Debug.Log("逆時針");
            return RotationDirection.CounterClockwise;
        }
        else if (TotalCrossProduct < 0)
        {
            Debug.Log("順時針");
            return RotationDirection.Clockwise;
        }
        else
        {
            Debug.Log("無法判斷方向");
            return RotationDirection.None;
        }
    }

    /// <summary>
    /// 吸引所有雲到中心點
    /// </summary>
    void AttractCloudsToCenter()
    {
        Debug.Log("AttractCloudsToCenter");
    }

    /// <summary>
    /// 
    /// </summary>
    public override void ResetController()
    {
        ResetDot();
        ResetCloud();

        CircleTime = 0;

        IsAttracting = false;

        StopAllCoroutines();
    }

    /// <summary>
    /// 重設觸碰點
    /// </summary>
    void ResetDot()
    {
        CleanDotAction.Invoke();

        MousePositions.Clear();
    }

    /// <summary>
    /// 重設
    /// </summary>
    void ResetCloud()
    {
        for (int a = 0; a < Ary_Clouds.Count; a++)
        {
            Ary_Clouds[a].gameObject.SetActive(false);
        }
    }
}

