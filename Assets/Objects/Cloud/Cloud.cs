using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Cloud : MonoBehaviour
{
    /// <summary>
    /// 移動速度
    /// </summary>
    [SerializeField, Header("移動速度")]
    float MoveSpeed = 1.0f;

    /// <summary>
    /// 目標位置
    /// <para>世界座標</para>
    /// </summary>
    Vector3 TargetPosition;
    /// <summary>
    /// 移動位置
    /// <para>世界座標</para>
    /// </summary>
    Vector3 MovePosition;

    /// <summary>
    /// 雲的圖的物件
    /// </summary>
    [SerializeField, Header("雲的圖的物件")]
    SpriteRenderer Obj_CloudSprite;

    void Start()
    {

    }

    private void OnEnable()
    {
        DistanceToTargetOnStart = Vector2.Distance(transform.position, TargetPosition);
        MovePosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        TrackCircleCountTimer();
        CalculateNewMovePosition();

        //移動到目標位置
        transform.position = Vector3.MoveTowards(transform.position, MovePosition, Time.deltaTime * MoveSpeed);
    }

    Vector3 VC = Vector3.zero;

    /// <summary>
    /// 距離目標的距離
    /// </summary>
    float DistanceToTarget;
    /// <summary>
    /// 初始距離目標的距離
    /// <para>只在OnEnable時設置一次</para>
    /// </summary>
    float DistanceToTargetOnStart;

    #region 圈數停滯偵測
    /// <summary>
    /// 上一幀 Cloud 自身記錄的正確方向圈數
    /// <para>不要用統一的變數，每個 Cloud 自身記錄自己的圈數，避免因為各自的Update時間不一樣導致錯誤判斷</para>
    /// </summary>
    int LastKnownCircleCount;
    /// <summary>
    /// 圈數停滯的累計時間（秒）
    /// </summary>
    float CircleCountStagnantTimer;
    /// <summary>
    /// 圈數是否已停滯超過閾值時間，停止往圓心移動
    /// </summary>
    [SerializeField]
    bool IsCircleCountStagnant;

    /// <summary>
    /// 追蹤正確方向圈數是否在閾值時間內有增加
    /// </summary>
    void TrackCircleCountTimer()
    {
        if (!DrawCircleController.Main.IsDrawingCircle)
        {
            //未畫圈時重置狀態
            CircleCountStagnantTimer = 0f;
            IsCircleCountStagnant = false;
            LastKnownCircleCount = 0;
            return;
        }

        int CurrentCount = DrawCircleController.CircleCountOnDrawingAndCorrectDirection;
        if (CurrentCount != LastKnownCircleCount)
        {
            //正確方向圈數本幀有增加，重置計時器
            LastKnownCircleCount = CurrentCount;
            CircleCountStagnantTimer = 0f;
            IsCircleCountStagnant = false;
        }
        else
        {
            //圈數未增加，累計時間
            CircleCountStagnantTimer += Time.deltaTime;
            if (CircleCountStagnantTimer >= CloudController.Main.CloudMoveWaitCircleCountChangeTime)
            {
                IsCircleCountStagnant = true;
            }
        }
    }
    #endregion

    /// <summary>
    /// 設置雲
    /// </summary>
    /// <param name="TargetPosition">最終的目標位置<para>WorldPosition</para></param>
    /// <param name="DistanceRange">距離圓心的距離</param>
    /// <param name="SizeRange">生成大小的範圍</param>
    /// <param name="SpeedRange">照著中心旋轉的速度</param>
    public void SetCloud(Vector2 TargetPosition, Range DistanceRange, Range SizeRange, Range SpeedRange)
    {
        #region 設定出現位置
        //隨機指定與圓心的距離
        DistanceToTarget = Random.Range(DistanceRange.Min, DistanceRange.Max);
        DistanceToTargetOnStart = DistanceToTarget;

        //隨機指定一個角度
        CurrentAngle = Random.Range(0, 360);

        //將距離和角度轉換為世界座標
        float Radians = CurrentAngle * Mathf.Deg2Rad;
        Vector3 RandomPosition = new Vector3(Mathf.Cos(Radians) * DistanceToTarget, Mathf.Sin(Radians) * DistanceToTarget, transform.position.z);

        //指定位置
        transform.localPosition = RandomPosition;
        #endregion

        //設定尺寸
        transform.localScale = Vector3.one * Random.Range(SizeRange.Min, SizeRange.Max);

        //設定移動速度
        MoveSpeed = Random.Range(SpeedRange.Min, SpeedRange.Max);

        this.TargetPosition = TargetPosition;
    }

    /// <summary>
    /// 當前角度
    /// </summary>
    float CurrentAngle;

    /// <summary>
    /// 計算新的移動位置
    /// <para>同時處理旋轉角度更新、距離圓心的距離更新，以及最終世界座標計算</para>
    /// </summary>
    void CalculateNewMovePosition()
    {
        // ── 1. 更新距離圓心的距離 ──────────────────────────────────────
        if (DrawCircleController.Main != null
            && DrawCircleController.Main.IsDrawingCircle
            && DrawCircleController.CircleCountOnDrawing > 0
            && DrawCircleController.IsCorrectDirection
            && !IsCircleCountStagnant)
        {
            //正在畫圈且圈數在時限內有增加：朝圓心靠近，速度隨正確方向圈數增加
            float ApproachSpeed = MoveSpeed * (DrawCircleController.CircleCountOnDrawingAndCorrectDirection * 0.01f);
            DistanceToTarget = Mathf.MoveTowards(DistanceToTarget, 0f, Time.deltaTime * ApproachSpeed);
        }
        else
        {
            //未畫圈或圈數停滯：退回起始距離，速度 * 1
            DistanceToTarget = Mathf.MoveTowards(DistanceToTarget, DistanceToTargetOnStart, Time.deltaTime * MoveSpeed * 0.01f);
        }

        // ── 2. 更新旋轉角度 ───────────────────────────────────────────
        float AngleDelta = GetAngleMoveSpeed() * Time.deltaTime;
        switch (DrawCircleController.RotationDirection)
        {
            case RotationDirection.Clockwise://順時針旋轉
                AngleDelta = -AngleDelta;
                break;
        }
        CurrentAngle += AngleDelta;

        // ── 3. 以當前角度 + 距離計算世界座標 ──────────────────────────
        // 退到起始距離時，目標點為圓心往外 DistanceToTargetOnStart 的軌道座標
        float Radians = CurrentAngle * Mathf.Deg2Rad;
        MovePosition = new Vector3(
            transform.parent.position.x + Mathf.Cos(Radians) * DistanceToTarget,
            transform.parent.position.y + Mathf.Sin(Radians) * DistanceToTarget,
            transform.position.z
        );
    }

    /// <summary>
    /// 取得圍繞中心旋轉的速度
    /// </summary>
    /// <returns></returns>
    float GetAngleMoveSpeed()
    {
        if (DrawCircleController.TotalCircleCountOnCorrectDirection == 0)
        {
            return MoveSpeed;
        }
        else
        {
            return MoveSpeed + ((DrawCircleController.TotalCircleCountOnCorrectDirection + 1) * 0.5f);
        }
    }

    /// <summary>
    /// 新的距離圓心的距離
    /// </summary>
    float NewDistanceToCenter;
    /// <summary>
    /// 計算與圓心的新距離，隨著 CircleTime 增加逐漸靠近中心
    /// </summary>
    public void SetNewDistanceToCenter()
    {
        //新的目標距離
        NewDistanceToCenter = Mathf.Lerp(DistanceToTarget, 0, Mathf.Clamp01(DrawCircleController.TotalCircleCountOnCorrectDirection * 0.1f));
    }
}
