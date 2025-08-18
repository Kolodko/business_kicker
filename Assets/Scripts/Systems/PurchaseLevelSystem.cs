using BusinessClicker.Components;
using Leopotam.EcsLite;

namespace BusinessClicker.Systems
{
    public class PurchaseLevelSystem : IEcsRunSystem
    {
        public void Run(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var eventFilter = world.Filter<PurchaseLevelEvent>().End();
            var balanceFilter = world.Filter<PlayerBalanceComponent>().End();

            var eventPool = world.GetPool<PurchaseLevelEvent>();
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
                
                float cost = config.Config.CalculateLevelCost(business.Level);

                foreach (var balanceEntity in balanceFilter)
                {
                    ref var balance = ref balancePool.Get(balanceEntity);
                    
                    if (balance.Balance >= cost)
                    {
                        balance.Balance -= cost;
                        business.Level++;
                        
                        var uiEntity = world.NewEntity();
                        uiUpdatePool.Add(uiEntity) = new UIUpdateRequestEvent { BusinessEntity = purchaseEvent.BusinessEntity };
                    }
                }

                world.DelEntity(eventEntity);
            }
        }
    }
}
