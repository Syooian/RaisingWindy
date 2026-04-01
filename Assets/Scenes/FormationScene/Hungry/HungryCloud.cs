using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FormationScene.Formation.Hungry
{
    public class HungryCloud : MonoBehaviour
    {
        /// <summary>
        /// 原點位置
        /// <para>類似圓心，設置後物件將會以圓心到本物件座標的直線前進</para>
        /// </summary>
        Vector2 StartPosition;

        /// <summary>
        /// 跑圖
        /// </summary>
        [SerializeField]
        SpritesRunner SpritesRunner;

        // Start is called before the first frame update
        void Start()
        {

        }

        /// <summary>
        /// 回饋值
        /// </summary>
        int RequirementResult;

        private void OnEnable()
        {
            SpritesRunner.transform.localScale = Vector2.zero;
            Mode = HungryCloudMode.ToOutside;
            SpritesRunner.Run();
        }

        /// <summary>
        /// 設置啟動
        /// </summary>
        /// <param name="StartPosition">原點位置</param>
        /// <param name="RequirementResult">回饋值</param>
        /// <param name="CloudSprites">小積雲圖</param>
        public void SetStart(Vector2 StartPosition, int RequirementResult, Sprite[] CloudSprites)
        {
            this.StartPosition = StartPosition;
            this.RequirementResult = RequirementResult;
            SpritesRunner.Sprites = CloudSprites;

            SetMoveDirection();
        }

        /// <summary>
        /// 移動速度
        /// </summary>
        [SerializeField, Header("移動速度")]
        float MoveSpeed = 2;
        /// <summary>
        /// 物件變大的速度
        /// </summary>
        [SerializeField, Header("物件變大的速度")]
        float ScaleSpeed = 5;
        /// <summary>
        /// 外側極限距離，超過此距離後物件將關閉
        /// </summary>
        [SerializeField, Header("外側極限距離")]
        float OutsideLimitDistance = 12;
        /// <summary>
        /// 中心極限距離，當物件距離圓心小於此距離時，物件將會以圓心為目標前進
        /// </summary>
        [SerializeField, Header("中心極限距離")]
        float CenterLimitDistance = 3;

        /// <summary>
        /// 滑鼠放開當下距離圓心的距離
        /// </summary>
        float InitDistanceToCenter;

        /// <summary>
        /// 移動模式
        /// </summary>
        HungryCloudMode Mode;

        Vector2 MousePosition;

        // Update is called once per frame
        void FixedUpdate()
        {
            switch (Mode)
            {
                case HungryCloudMode.Dragging:
                    {
                        MousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                        transform.position = new Vector3(MousePosition.x, MousePosition.y, transform.position.z);
                        break;
                    }
                case HungryCloudMode.ToOutside:
                    {
                        if (Mathf.Abs(1 - SpritesRunner.transform.localScale.x) > 0.1f)
                        {
                            SpritesRunner.transform.localScale = Vector2.Lerp(SpritesRunner.transform.localScale, Vector2.one, Time.deltaTime * ScaleSpeed);
                        }
                        else
                        {
                            //以圓心到本物件座標的直線前進
                            Move();

                            if (GetDistanceToCenter() > OutsideLimitDistance)//當物件距離圓心大於外側極限距離時，物件將會關閉
                            {
                                gameObject.SetActive(false);
                            }
                        }
                        break;
                    }
                case HungryCloudMode.ToCenter:
                    {
                        Move();

                        //在物件座標到圓心的途中等距縮小到0
                        float Scale = Mathf.Clamp(GetDistanceToCenter() / InitDistanceToCenter, 0, 1);
                        SpritesRunner.transform.localScale *= Scale;

                        if (GetDistanceToCenter() < 0.1f)//當物件距離圓心小於0.1f時，物件將會關閉
                        {
                            gameObject.SetActive(false);

                            //通知主控器
                            HungryController.Main.GetHungryCloudResult(RequirementResult);
                        }

                        break;
                    }
            }
        }

        /// <summary>
        /// 移動路徑
        /// </summary>
        Vector2 MoveDirection;
        /// <summary>
        /// 物件移動
        /// </summary>
        private void Move()
        {
            transform.position += (Vector3)(MoveDirection.normalized * MoveSpeed * Time.deltaTime) * (int)Mode;
        }

        /// <summary>
        /// 設定移動路徑
        /// </summary>
        void SetMoveDirection()
        {
            MoveDirection = (Vector2)transform.position - StartPosition;
        }

        private void OnMouseDown()
        {
            Mode = HungryCloudMode.Dragging;
        }

        private void OnMouseUp()
        {
            SetMoveDirection();

            if (Vector2.Distance(transform.position, StartPosition) < CenterLimitDistance)//當物件距離圓心小於中心極限距離時，物件將會以圓心為目標前進
            {
                Mode = HungryCloudMode.ToCenter;
                InitDistanceToCenter = GetDistanceToCenter();
            }
            else
            {
                Mode = HungryCloudMode.ToOutside;
            }
        }

        /// <summary>
        /// 取得與圓心的距離
        /// </summary>
        /// <returns></returns>
        float GetDistanceToCenter()
        {
            return Vector2.Distance(transform.position, StartPosition);
        }
    }
}