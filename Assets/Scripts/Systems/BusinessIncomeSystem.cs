using BusinessClicker.Components;
using Leopotam.EcsLite;
using UnityEngine;

namespace BusinessClicker.Systems
{
    public class BusinessIncomeSystem : IEcsRunSystem
    {
        public void Run(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var filter = world.Filter<BusinessComponent>()
                .Inc<BusinessIncomeProgressComponent>()
                .Inc<BusinessConfigReferenceComponent>()
                .End();

            var businessPool = world.GetPool<BusinessComponent>();
            var progressPool = world.GetPool<BusinessIncomeProgressComponent>();
            var configPool = world.GetPool<BusinessConfigReferenceComponent>();
            var incomeEventPool = world.GetPool<IncomeCollectedEvent>();

            foreach (var entity in filter)
            {
                ref var business = ref businessPool.Get(entity);
                if (business.Level == 0) continue;

                ref var progress = ref progressPool.Get(entity);
                ref var configRef = ref configPool.Get(entity);
                
                progress.Progress += Time.deltaTime / progress.IncomeDelay;
                
                if (progress.Progress >= 1f)
                {
                    float income = configRef.Config.CalculateIncome(
                        business.Level,
                        business.Upgrade1Purchased,
                        business.Upgrade2Purchased
                    );

                    var eventEntity = world.NewEntity();
                    incomeEventPool.Add(eventEntity) = new IncomeCollectedEvent { Amount = income };
                    progress.Progress = Mathf.Min(progress.Progress - 1f, 0.1f);
                }
                
                progress.Progress = Mathf.Clamp(progress.Progress, 0f, 1f);
            }
        }
    }
}
