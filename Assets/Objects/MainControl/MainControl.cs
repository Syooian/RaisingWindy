using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainControl : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public static MainControl Main;

    /// <summary>
    /// 攝影機原始大小
    /// </summary>
    public float CameraOriginalSize;

    /// <summary>
    /// 語音音量
    /// </summary>
    [SerializeField, Range(0, 1)]
    float voiceVolume = 1;
    /// <summary>
    /// 語音音量
    /// <para>當MainControl未建立時直接返回1</para>
    /// </summary>
    public static float VoiceVolume
    {
        get
        {
            if (Main != null)
                return Main.voiceVolume;
            else
                return 1;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private void Awake()
    {
        if (Main == null)
        {
            Main = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// 暫停
    /// </summary>
    public static bool OnPause;

    /// <summary>
    /// 熱帶氣旋生成區域
    /// </summary>
    public static TropicalCycloneArea TropicalCycloneArea;
    /// <summary>
    /// 熱帶氣旋類型
    /// </summary>
    public static TropicalCycloneType TropicalCycloneType => Functions.GetTropicalCycloneType(TropicalCycloneArea);
    /// <summary>
    /// 熱帶氣旋旋轉方向
    /// </summary>
    public static RotationDirection RotationDirection => DrawCircleController.RotationDirection;


    // Start is called before the first frame update
    void Start()
    {
        CameraOriginalSize = Camera.main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {

    }

    #region 按鈕音效撥放
    /// <summary>
    /// 
    /// </summary>
    [SerializeField]
    AudioSource ButtonSoundPlayer;
    public void PlayButtonSound()
    {
        ButtonSoundPlayer.Play();
    }
    #endregion
}
