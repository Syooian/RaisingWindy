using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class EffectController : ControllerBase<EffectController>
{
    /// <summary>
    /// 音效撥放器
    /// </summary>
    AudioSource EffectAudioPlayer;

    [SerializeField]
    ImageRunner ImageRunner;

    // Start is called before the first frame update
    void Start()
    {
        EffectAudioPlayer = GetComponent<AudioSource>();

        ResetController();
    }

    // Update is called once per frame
    void Update()
    {
        isImageRunning = ImageRunner.IsRunning;
    }

    /// <summary>
    /// 設置特效
    /// </summary>
    /// <param name="EffectResource"></param>
    public void SetEffect(EffectStruct EffectResource)
    {
        ImageRunner.SetSeqSprite(EffectResource.Sprites);

        if (EffectResource.Audio != null)
            EffectAudioPlayer.clip = EffectResource.Audio;
    }

    /// <summary>
    /// 執行特效
    /// </summary>
    public override void RunController()
    {
        ImageRunner.Run();

        if (EffectAudioPlayer.clip != null)
            EffectAudioPlayer.Play();
    }

    /// <summary>
    /// 是否正在跑圖
    /// </summary>
    public bool IsImageRunning { get { return ImageRunner.IsRunning; } }
    [SerializeField]
    bool isImageRunning;

    public override void ResetController()
    {
        ImageRunner.gameObject.SetActive(false);
    }
}
