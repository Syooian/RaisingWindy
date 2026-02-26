using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace FormationScene.Formation
{
    /// <summary>
    /// 負責熱帶氣旋的培育
    /// </summary>
    public class FormationController : ControllerBase<FormationController>
    {
        /// <summary>
        /// 需求次數
        /// <para>決定會出現多少次的需求</para>
        /// </summary>
        [SerializeField, Header("需求次數"), Tooltip("決定會出現多少次的需求")]
        int RequireAmount = 5;

        /// <summary>
        /// 每個需求之間的等待時間(秒)
        /// </summary>
        [SerializeField, Header("每個需求之間的等待時間(秒)"), Min(0)]
        float TimeBetweenRequire = 5;

        /// <summary>
        /// 需求滿足度累積
        /// </summary>
        RequirementStruct RequirementCount;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        TropicalCycloneBaby TropicalCycloneBaby;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField]
        TextMeshProUGUI Txt_Caption;

        // Start is called before the first frame update
        void Start()
        {
            ResetController();
        }

        // Update is called once per frame
        void Update()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        public override void RunController()
        {

        }

        /// <summary>
        /// 取得需求
        /// </summary>
        /// <returns></returns>
        public Requirement GetRequirement()
        {
            //返回Requirement列舉的所有值
            List<Requirement> AvailableRequirements = System.Enum.GetValues(typeof(Requirement)).Cast<Requirement>().ToList();

            Requirement SelectedRequirement;

            // 如果還沒出現過垂直風切怪，並且剩餘次數等於1，強制選擇垂直風切怪
            if (RequirementCount.VerticalWindShear.Time < 1 && RequirementCount.CountTime == RequireAmount - 1)
            {
                SelectedRequirement = Requirement.VerticalWindShear;
            }
            else//隨機選擇需求
            {
                SelectedRequirement = AvailableRequirements[Random.Range(0, AvailableRequirements.Count)];
            }

            // 更新需求次數
            SetRequirementTime(SelectedRequirement);

            return SelectedRequirement;
        }
        /// <summary>
        /// 更新需求次數
        /// </summary>
        /// <param name="SelectedRequirement"></param>
        void SetRequirementTime(Requirement SelectedRequirement)
        {
            switch (SelectedRequirement)
            {
                case Requirement.Hungry:
                    RequirementCount.Hungry.Time++;
                    break;
                case Requirement.Bath:
                    RequirementCount.Bath.Time++;
                    break;
                case Requirement.PlayWith:
                    RequirementCount.PlayWith.Time++;
                    break;
                case Requirement.VerticalWindShear:
                    RequirementCount.VerticalWindShear.Time++;
                    break;
            }

            Debug.Log(RequirementCount.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ResetController()
        {
            RequirementCount = new RequirementStruct();

            TropicalCycloneBaby.gameObject.SetActive(false);
        }
    }
}