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

    }

    /// <summary>
    /// 設置特效
    /// </summary>
    /// <param name="EffectSpriteAtlas"></param>
    /// <param name="EffectAudio"></param>
    public void SetEffect(SpriteAtlas EffectSpriteAtlas, AudioClip EffectAudio)
    {
        ImageRunner.SetSeqSprite(EffectSpriteAtlas);

        EffectAudioPlayer.clip = EffectAudio;
    }

    /// <summary>
    /// 執行特效
    /// </summary>
    public override void RunController()
    {
        ImageRunner.Run();

        EffectAudioPlayer.Play();
    }

    /// <summary>
    /// 是否正在跑圖
    /// </summary>
    public bool IsImageRunning { get { return ImageRunner.IsRunning; } }

    public override void ResetController()
    {
        ImageRunner.gameObject.SetActive(false);
    }
}
