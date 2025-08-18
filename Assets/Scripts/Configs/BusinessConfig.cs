using System;
using UnityEngine;

namespace BusinessClicker.Configs
{
    [CreateAssetMenu(fileName = "BusinessConfig", menuName = "BusinessClicker/BusinessConfig")]
    public class BusinessConfig : ScriptableObject
    {
        [Header("Base Settings")]
        public int BusinessId;
        public float IncomeDelay;
        public float BaseCost;
        public float BaseIncome;

        [Header("Upgrades")]
        public UpgradeData Upgrade1;
        public UpgradeData Upgrade2;

        [Serializable]
        public struct UpgradeData
        {
            public float Cost;
            [Range(0, 10)]
            public float IncomeMultiplier;
        }

        public float CalculateIncome(int level, bool upgrade1, bool upgrade2)
        {
            if (level == 0)
                return 0;
    
            float multiplier = 1f;
            if (upgrade1) multiplier += Upgrade1.IncomeMultiplier / 100f;
            if (upgrade2) multiplier += Upgrade2.IncomeMultiplier / 100f;
    
            return level * BaseIncome * multiplier;
        }

        public float CalculateLevelCost(int currentLevel)
        {
            return (currentLevel + 1) * BaseCost;
        }
    }
}
