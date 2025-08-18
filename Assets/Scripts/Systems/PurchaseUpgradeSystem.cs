using BusinessClicker.Components;
using Leopotam.EcsLite;

namespace BusinessClicker.Systems
{
    public class PurchaseUpgradeSystem : IEcsRunSystem
    {
        public void Run(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var eventFilter = world.Filter<PurchaseUpgradeEvent>().End();
            var balanceFilter = world.Filter<PlayerBalanceComponent>().End();

            var eventPool = world.GetPool<PurchaseUpgradeEvent>();
            var balancePool = world.GetPool<PlayerBalanceComponent>();
            var businessPool = world.GetPool<BusinessComponent>();
            var configPool = world.GetPool<BusinessConfigReferenceComponent>();
            var uiUpdatePool = world.GetPool<UIUpdateRequestEvent>();

            foreach (var eventEntity in eventFilter)
            {
                ref var purchaseEvent = ref eventPool.Get(eventEntity);
                
                if (!businessPool.Has(purchaseEvent.BusinessEntity))
                {
                    world.DelEntity(eventEntity);
                    continue;
                }

                ref var business = ref businessPool.Get(purchaseEvent.BusinessEntity);
                ref var config = ref configPool.Get(purchaseEvent.BusinessEntity);
                
                if (business.Level == 0)
                {
                    world.DelEntity(eventEntity);
                    continue;
                }

                bool canPurchase = false;
                float cost = 0;

                if (purchaseEvent.UpgradeIndex == 0 && !business.Upgrade1Purchased)
                {
                    cost = config.Config.Upgrade1.Cost;
                    canPurchase = true;
                }
                else if (purchaseEvent.UpgradeIndex == 1 && !business.Upgrade2Purchased)
                {
                    cost = config.Config.Upgrade2.Cost;
                    canPurchase = true;
                }

                if (canPurchase)
                {
                    foreach (var balanceEntity in balanceFilter)
                    {
                        ref var balance = ref balancePool.Get(balanceEntity);
                        
                        if (balance.Balance >= cost)
                        {
                            balance.Balance -= cost;
                            
                            if (purchaseEvent.UpgradeIndex == 0)
                                business.Upgrade1Purchased = true;
                            else
                                business.Upgrade2Purchased = true;
                            
                            var uiEntity = world.NewEntity();
                            uiUpdatePool.Add(uiEntity) = new UIUpdateRequestEvent { BusinessEntity = purchaseEvent.BusinessEntity };
                        }
                    }
                }

                world.DelEntity(eventEntity);
            }
        }
    }
}