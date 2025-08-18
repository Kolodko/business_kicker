using BusinessClicker.Configs;
using UnityEngine;

namespace BusinessClicker.Components
{
    public struct BusinessComponent
    {
        public int BusinessId;
        public int Level;
        public bool Upgrade1Purchased;
        public bool Upgrade2Purchased;
    }

    public struct BusinessIncomeProgressComponent
    {
        public float Progress;
        public float IncomeDelay;
    }

    public struct PlayerBalanceComponent
    {
        public float Balance;
    }

    public struct BusinessViewComponent
    {
        public Transform ViewTransform;
    }

    public struct BusinessConfigReferenceComponent
    {
        public BusinessConfig Config;
    }

    public struct SaveRequestEvent { }
    
    public struct LoadRequestEvent { }

    public struct PurchaseLevelEvent
    {
        public int BusinessEntity;
    }

    public struct PurchaseUpgradeEvent
    {
        public int BusinessEntity;
        public int UpgradeIndex;
    }

    public struct IncomeCollectedEvent
    {
        public float Amount;
    }

    public struct UIUpdateRequestEvent
    {
        public int BusinessEntity;
    }
}