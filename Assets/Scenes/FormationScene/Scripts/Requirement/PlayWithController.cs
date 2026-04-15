using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation.PlayWith
{
    /// <summary>
    /// 陪玩控制器
    /// </summary>
    public class PlayWithController : RequirementActionControllerBase<PlayWithController>
    {
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public override void RunController()
        {
            //設置訊息內容
            SetMessageStringKeys(
                LocalizationFunctions.Phase3_Req_PlayWith,
                LocalizationFunctions.Phase3_Caption_PlayWith,
                new string[] { LocalizationFunctions.Phase3_Req_PlayWith_Positive1 },
                null,
                TropicalCycloneBabyFaceSpriteFunctions.Giggle01,
                ""
            );

            #region 設置粒子圖
            var ParticleSprites = GetComponent<PlayWithParticles>().GetParticleSprites();
            ParticleGenerator.SetParticleSprites(new ParticleSpriteStruct[]
            {
                new ParticleSpriteStruct{Sprites=ParticleSprites.NegativeSprites },
                new ParticleSpriteStruct(),
                new ParticleSpriteStruct{Sprites=ParticleSprites.PositiveSprites }
            });
            #endregion

            //設定動作控制器
            SetActionControllerAndRun(TropicalCycloneBabyFaceSpriteFunctions.Funny01);
        }
    }
}