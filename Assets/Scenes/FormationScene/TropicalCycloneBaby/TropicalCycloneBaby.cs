using GifImporter;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace FormationScene.Formation
{
    /// <summary>
    /// 小熱帶氣旋
    /// </summary>
    public class TropicalCycloneBaby : ControllerBase<TropicalCycloneBaby>
    {
        /// <summary>
        /// 漩渦物件
        /// <para>負責拉伸</para>
        /// </summary>
        [SerializeField, Header("漩渦物件")]
        Transform SwirlObject;
        /// <summary>
        /// 漩渦物件(內層)
        /// <para>負責旋轉</para>
        /// </summary>
        [SerializeField, Header("漩渦物件(內層)")]
        Transform SwirlInnerObject;
        /// <summary>
        /// 漩渦物件(內層淡入)
        /// <para>等級變動時淡入新的漩渦圖</para>
        /// </summary>
        [SerializeField]
        Transform SwirlInnerFadeInObject;
        /// <summary>
        /// 表情圖物件
        /// </summary>
        [SerializeField, Header("表情圖物件")]
        GifPlayer FaceSpriteObject;

        #region 數值
        /// <summary>
        /// 漩渦初始大小
        /// </summary>
        [SerializeField, Header("漩渦初始大小")]
        float SwirlStartScale = 0.5f;
        /// <summary>
        /// 漩渦每次變動大小時改變的幅度
        /// </summary>
        [SerializeField, Header("漩渦每次變動大小時改變的幅度")]
        float SwirlScaleChangeValue = 0.2f;
        /// <summary>
        /// 漩渦每次變動旋轉速度時改變的幅度
        /// </summary>
        float SwirlSpeedChangeValue;
        #endregion

        #region 旋轉控制
        /// <summary>
        /// 漩渦初始旋轉速度
        /// </summary>
        [SerializeField, Header("漩渦初始旋轉速度")]
        float SwirlStartRotateSpeed = 20;
        /// <summary>
        /// 漩渦當前旋轉速度
        /// </summary>
        [SerializeField, Header("漩渦當前旋轉速度")]
        float SwirlCurrentRotateSpeed;
        /// <summary>
        /// 旋轉方向
        /// </summary>
        Vector3 Direction;
        /// <summary>
        /// 漩渦每次變動旋轉速度時改變的幅度
        /// </summary>
        [SerializeField, Header("漩渦每次變動旋轉速度時改變的幅度")]
        float SwirlRotateChangeValue = 0.2f;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="PositiveOrNegative"></param>
        public void ChangeRotateSpeed(int PositiveOrNegative)
        {
            if (SwirlCurrentRotateSpeed + (PositiveOrNegative * SwirlRotateChangeValue) < SwirlStartRotateSpeed)//旋轉速度不能小於初始旋轉速度
                return;

            SwirlCurrentRotateSpeed += PositiveOrNegative * SwirlRotateChangeValue;
        }
        #endregion

        override protected void Awake()
        {
            base.Awake();

            //SwirlObjectOriginalScaleY = SwirlObject.localScale.y;

            ResetController();
        }

        // Start is called before the first frame update
        void Start()
        {
            //測試
            //DrawCircleController.SetRotationDirection(RotationDirection.Clockwise);
        }

        // Update is called once per frame
        void Update()
        {
            //旋轉
            SwirlInnerObject.Rotate(Direction * SwirlCurrentRotateSpeed * Time.deltaTime);

            if (IsStretching)
            {
                SwirlObject.localScale = new Vector3(
                    SwirlObject.localScale.x,
                    SwirlObject.localScale.y + StretchSpeed * Time.deltaTime,
                    SwirlObject.localScale.z);

                if (SwirlObject.localScale.y > StretchMaximum)//達到拉伸極限值，氣旋寶寶死於垂直風切
                {
                    IsStretching = false;
                    //Debug.Log($"StretchEnd -1, {SwirlObject.localScale.y}, {StretchMaximum}");
                    StretchEndEvent.Invoke(FormationController.RequirementResultNegative);
                }
                else if (SwirlObject.localScale.y < SwirlObjectOriginalScaleY)//達到原始值，氣旋寶寶恢復正常
                {
                    IsStretching = false;
                    //Debug.Log($"StretchEnd 1, {SwirlObject.localScale.y}, {SwirlObjectOriginalScaleY}");
                    ResetScale();
                    StretchEndEvent.Invoke(FormationController.RequirementResultPositive);
                }
            }
        }

        #region 大小控制
        /// <summary>
        /// 
        /// </summary>
        /// <param name="PositiveOrNegative">請帶入1或-1</param>
        public void ChangeSwirlSize(int PositiveOrNegative)
        {
            float NewScale = SwirlObject.localScale.x + (PositiveOrNegative * SwirlScaleChangeValue);

            if (NewScale < SwirlStartScale)
                return;

            SwirlNewScale = NewScale;

            if (ChangeSwirlScaleCoroutine == null)
                StartCoroutine(IE_ChangeSwirlScale());
        }
        /// <summary>
        /// 
        /// </summary>
        float SwirlNewScale;
        /// <summary>
        /// 漩渦物件變化時間(秒)
        /// </summary>
        [SerializeField, Header("漩渦物件變化時間(秒)")]
        float SwirlScaleChangeTime = 0.2f;
        /// <summary>
        /// 
        /// </summary>
        Coroutine ChangeSwirlScaleCoroutine;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_ChangeSwirlScale()
        {
            //目標尺寸
            Vector3 TargetScale;
            // 計算每幀的增量
            Vector3 ScaleChangePerSecond;

            //Debug.Log($"ChangeSwirlSize Start, SwirlObject={SwirlObject.localScale.x}, NewScale={SwirlNewScale}, {SwirlObject.localScale.x - SwirlNewScale}");
            while (Mathf.Abs(SwirlObject.localScale.x - SwirlNewScale) > 0.01f)
            //while(true)
            {
                TargetScale = new Vector3(SwirlNewScale, SwirlNewScale, SwirlObject.localScale.z);

                // 計算每幀的增量
                ScaleChangePerSecond = (TargetScale - SwirlObject.localScale) / SwirlScaleChangeTime;

                // 更新 SwirlObject 的尺寸
                SwirlObject.localScale += ScaleChangePerSecond * Time.deltaTime;

                yield return null; // 等待下一幀
            }

            //Debug.LogWarning($"ChangeSwirlSize End, NewScale={SwirlNewScale}");
            ChangeSwirlScaleCoroutine = null;
        }
        #endregion

        #region 淡入控制
        /// <summary>
        /// 新漩渦圖淡入時間(秒)
        /// </summary>
        [SerializeField, Header("新漩渦圖淡入時間(秒)")]
        float FadeInDuration = 1f;
        /// <summary>
        /// 開始淡入新的漩渦圖
        /// </summary>
        /// <param name="NewSwirlSprite"></param>
        public void StartFadeIn(Sprite NewSwirlSprite)
        {
            var SR = SwirlInnerFadeInObject.GetComponent<SpriteRenderer>();
            SR.sprite = NewSwirlSprite;
            SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, 0);

            SwirlInnerFadeInObject.gameObject.SetActive(true);

            StartCoroutine(IE_StartFadeIn(NewSwirlSprite));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="NewSwirlSprite"></param>
        /// <returns></returns>
        IEnumerator IE_StartFadeIn(Sprite NewSwirlSprite)
        {
            float ElapsedTime = 0f; // 已經過的時間

            var SR = SwirlInnerFadeInObject.GetComponent<SpriteRenderer>();

            while (ElapsedTime < FadeInDuration)
            {
                // 計算當前縮放值
                SR.color = Color.Lerp(
                    new Color(SR.color.r, SR.color.g, SR.color.b, 0),
                    new Color(SR.color.r, SR.color.g, SR.color.b, 1), ElapsedTime / FadeInDuration);

                ElapsedTime += Time.deltaTime;

                yield return null;
            }

            // 確保最終值精確為目標值
            SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, 1);

            //把新的圖替換給主要的旋轉物件
            SetSwirlSprite(NewSwirlSprite);

            SwirlInnerFadeInObject.gameObject.SetActive(false);
        }
        #endregion

        /// <summary>
        /// 設置漩渦圖
        /// </summary>
        /// <param name="NewSwirlSprite"></param>
        public void SetSwirlSprite(Sprite NewSwirlSprite)
        {
            SwirlInnerObject.GetComponent<SpriteRenderer>().sprite = NewSwirlSprite;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="FaceName"></param>
        public void SetFaceSprite(string FaceName)
        {
            Debug.Log("SetFaceSprite : " + FaceName);

            StartCoroutine(LoadFaceSprite(FaceName));
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="FaceName"></param>
        /// <returns></returns>
        IEnumerator LoadFaceSprite(string FaceName)
        {
            Gif Face = null;

            if (TropicalCycloneBabyFaceSpriteFunctions.FaceSpritesCache.ContainsKey(FaceName))
            {
                Face = TropicalCycloneBabyFaceSpriteFunctions.FaceSpritesCache[FaceName];
            }
            else
            {
                AsyncOperationHandle<Gif> Handle = Addressables.LoadAssetAsync<Gif>(FaceName);
                yield return Handle;
                if (Handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Face = Handle.Result;

                    //把讀取到的資源放進快取內
                    TropicalCycloneBabyFaceSpriteFunctions.FaceSpritesCache[FaceName] = Face;

                    //釋放
                    //Addressables.Release(Handle);
                }
                else
                {
                    Debug.LogError($"Failed to load face sprite: {FaceName}");
                }
            }

            FaceSpriteObject.Gif = Face;
        }

        #region 點擊氣旋寶寶的點擊觸發事件
        /// <summary>
        /// 氣旋寶寶被點擊後要觸發的事件
        /// <para>觸發後該變數會被清空</para>
        /// </summary>
        [SerializeField]
        UnityEvent BabyClickEvent = new UnityEvent();
        /// <summary>
        /// 設置氣旋寶寶被點擊後要觸發的事件
        /// </summary>
        /// <param name="Action"></param>
        public void SetTropicalCycloneBabyClickEvent(UnityAction Action)
        {
            BabyClickEvent.AddListener(Action);
        }
        /// <summary>
        /// //點擊畫面上的氣旋寶寶時觸發
        /// </summary>
        public void OnMouseDown()
        {
            if (BabyClickEvent != null)
            {
                //在非常罕見的狀態下，滑鼠點太快會倒致BabyClickEvent被觸發兩次，須注意

                BabyClickEvent.Invoke();
                BabyClickEvent.RemoveAllListeners();
            }

            if (IsStretching)
            {
                SwirlObject.localScale = new Vector3(
                    SwirlObject.localScale.x,
                    SwirlObject.localScale.y - DecreaseStretchValue,
                    SwirlObject.localScale.z);
            }
        }

        /// <summary>
        /// 清空點擊事件
        /// </summary>
        public void CleanClickEvent()
        {
            BabyClickEvent.RemoveAllListeners();
        }
        #endregion

        #region 拉伸控制
        /// <summary>
        /// 原始Y軸的值
        /// </summary>
        float SwirlObjectOriginalScaleY;
        /// <summary>
        /// 拉伸速度
        /// </summary>
        [SerializeField, Header("拉伸速度")]
        float StretchSpeed = 0.1f; // 拉伸幅度
        /// <summary>
        /// 拉伸極限值
        /// </summary>
        [SerializeField, Header("拉伸極限值")]
        float StretchMaximum = 0.7f;
        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        bool IsStretching = false;
        /// <summary>
        /// 每點擊一次時減少的拉伸值
        /// </summary>
        [SerializeField]
        float DecreaseStretchValue = 0.5f;
        /// <summary>
        /// 開始拉伸
        /// </summary>
        public void StartStretch()
        {
            IsStretching = true;
        }
        /// <summary>
        /// 拉伸結束事件
        /// <para>如果帶入1回傳正回饋，-1表示負回饋</para>
        /// </summary>
        [SerializeField, Header("拉伸結束事件")]
        UnityEvent<int> StretchEndEvent;

        public override void RunController()
        {
            SwirlObject.gameObject.SetActive(true);

            FaceSpriteObject.gameObject.SetActive(true);

            //依選定的熱帶氣旋決定旋轉方向
            switch (DrawCircleController.RotationDirection)
            {
                case RotationDirection.Clockwise:
                    Direction = Vector3.back;

                    //將圖片翻轉
                    SwirlInnerObject.GetComponent<SpriteRenderer>().flipX = true;
                    break;
                case RotationDirection.CounterClockwise:
                    Direction = Vector3.forward;
                    break;
            }
        }

        public override void ResetController()
        {
            StopAllCoroutines();

            if (ChangeSwirlScaleCoroutine != null)
                ChangeSwirlScaleCoroutine = null;

            SwirlObject.gameObject.SetActive(false);
            ResetScale();

            FaceSpriteObject.gameObject.SetActive(false);

            //預設表情
            SetFaceSprite(TropicalCycloneBabyFaceSpriteFunctions.GetTropicalCycloneFaceName());

            SwirlInnerFadeInObject.gameObject.SetActive(false);

            SwirlCurrentRotateSpeed = SwirlStartRotateSpeed;
        }

        void ResetScale()
        {
            SwirlObject.transform.localScale = new Vector3(SwirlStartScale, SwirlStartScale, SwirlObject.transform.localScale.z);
        }
        #endregion
    }
}