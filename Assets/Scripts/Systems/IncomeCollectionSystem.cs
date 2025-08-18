using BusinessClicker.Components;
using Leopotam.EcsLite;

namespace BusinessClicker.Systems
{
    public class IncomeCollectionSystem : IEcsRunSystem
    {
        public void Run(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var eventFilter = world.Filter<IncomeCollectedEvent>().End();
            var balanceFilter = world.Filter<PlayerBalanceComponent>().End();

            var eventPool = world.GetPool<IncomeCollectedEvent>();
            var balancePool = world.GetPool<PlayerBalanceComponent>();

            foreach (var balanceEntity in balanceFilter)
            {
                ref var balance = ref balancePool.Get(balanceEntity);

                foreach (var eventEntity in eventFilter)
                {
                    ref var incomeEvent = ref eventPool.Get(eventEntity);
                    balance.Balance += incomeEvent.Amount;
                    world.DelEntity(eventEntity);
                }
            }
        }
    }
}