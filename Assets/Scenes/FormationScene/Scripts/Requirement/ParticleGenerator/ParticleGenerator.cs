using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 粒子產生器
    /// <para>將原本HungryController內的粒子生成邏輯移至此處</para>
    /// </summary>
    public class ParticleGenerator : MonoBehaviour
    {
        /// <summary>
        /// 
        /// <para>並不是永久，會在主控制器呼叫<see cref="Run"/>時設置</para>
        /// </summary>
        public static ParticleGenerator Main { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRunning { get; private set; } = false;

        /// <summary>
        /// 
        /// </summary>
        public void Run()
        {
            Main = this;

            IsRunning = true;
            Co_CreateParticle = StartCoroutine(IE_CreateParticle());
        }

        public void Stop()
        {
            StopAllCoroutines();
            IsRunning = false;
            CloseAllParticle();
        }

        /// <summary>
        /// 粒子圖
        /// <para>依照負回饋[0], 無回饋[1], 正回饋的順序[2]的順序排列</para>
        /// </summary>
        [SerializeField]
        ParticleSpriteStruct[] ParticleSprites;
        /// <summary>
        /// 設粒子圖
        /// </summary>
        /// <param name="ParticleSprites"></param>
        public void SetParticleSprites(ParticleSpriteStruct[] ParticleSprites)
        {
            this.ParticleSprites = ParticleSprites;
        }

        #region 預製物管理
        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        GameObject Prb_Particle;
        /// <summary>
        /// 
        /// </summary>
        List<Particle> Ary_Particle = new List<Particle>();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        Particle GetParticle()
        {
            for (int a = 0; a < Ary_Particle.Count; a++)
            {
                if (!Ary_Particle[a].gameObject.activeSelf)
                {
                    return Ary_Particle[a];
                }
            }

            Particle NewParticle = Instantiate(Prb_Particle, transform).GetComponent<Particle>();
            Ary_Particle.Add(NewParticle);
            return NewParticle;
        }

        /// <summary>
        /// 生成位置半徑
        /// </summary>
        [SerializeField, Header("生成位置半徑")]
        float Radius = 3.0f;
        /// <summary>
        /// 生成間隔
        /// </summary>
        [SerializeField, Header("生成間隔")]
        float SpawnInterval = 0.3f;
        /// <summary>
        /// 生成尺寸範圍
        /// </summary>
        [SerializeField, Header("生成尺寸範圍")]
        Range SpawnSizeRange = new Range(0.5f, 1.2f);

        /// <summary>
        /// 
        /// </summary>
        Coroutine Co_CreateParticle;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IE_CreateParticle()
        {
            while (IsRunning)
            {
                CreateParticle();
                yield return new WaitForSeconds(SpawnInterval);
            }
        }
        /// <summary>
        /// 生成一個粒子物件
        /// </summary>
        void CreateParticle()
        {
            // 隨機角度（弧度制）
            float Angle = Random.Range(0, Mathf.PI * 2);

            // 計算圓周上的位置
            Vector3 Position = new Vector3(
                transform.position.x + Mathf.Cos(Angle) * Radius,
                transform.position.y + Mathf.Sin(Angle) * Radius,
                transform.position.z
            );

            //生成物件
            Particle Particle = GetParticle();

            var RequirementResult = FormationController.GetRequirementResult();
            Sprite[] CloudSprites = this.ParticleSprites[RequirementResult + 1].Sprites;//因為得到的值可能是-1, 0, 1，所以需要加1來對應陣列索引

            //設置尺寸
            float Size = Random.Range(SpawnSizeRange.Min, SpawnSizeRange.Max);
            Particle.transform.localScale = Vector3.one * Size;

            //設置位置並啟用
            Particle.transform.position = Position;
            Particle.SetStart(transform.position, RequirementResult, CloudSprites);
            Particle.gameObject.SetActive(true);
        }
        /// <summary>
        /// 關閉所有粒子物件
        /// </summary>
        void CloseAllParticle()
        {
            for (int a = 0; a < Ary_Particle.Count; a++)
            {
                Ary_Particle[a].gameObject.SetActive(false);
            }
        }
        #endregion

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 是否有接收
        /// <para>只要有接收到一次即為True</para>
        /// </summary>
        public bool IsReceived { get; private set; }
        /// <summary>
        /// 粒子回饋總分
        /// </summary>
        public int TotalScore { get; private set; }
        /// <summary>
        /// 接收粒子回饋值
        /// </summary>
        /// <param name="Result"></param>
        public void GetParticleResult(int Result)
        {
            Debug.Log("接收到粒子回饋值 : " + Result);

            TotalScore += Result;

            IsReceived = true;

            TropicalCycloneBaby.Main.ChangeSwirlSize(Result);

            FormationController.Main.SetEnergyBar(Result);
        }

        /// <summary>
        /// 
        /// </summary>
        public void ResetController()
        {
            Stop();

            TotalScore = 0;

            IsReceived = false;
        }
    }
}