using BusinessClicker.Components;
using BusinessClicker.Configs;
using Leopotam.EcsLite;
using UnityEngine;

namespace BusinessClicker.Systems
{
    public class BusinessInitSystem : IEcsInitSystem 
    {
        private readonly GameConfig _gameConfig;

        public BusinessInitSystem(GameConfig gameConfig)
        {
            _gameConfig = gameConfig;
        }

        public void Init(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var businessPool = world.GetPool<BusinessComponent>();
            var configPool = world.GetPool<BusinessConfigReferenceComponent>();
            var progressPool = world.GetPool<BusinessIncomeProgressComponent>();
            var viewPool = world.GetPool<BusinessViewComponent>();
            var playerEntity = world.NewEntity();
            var balancePool = world.GetPool<PlayerBalanceComponent>();
            balancePool.Add(playerEntity) = new PlayerBalanceComponent { Balance = 0 };
            
            int businessCount = Mathf.Min(_gameConfig.Businesses.Length, 5);
            
            for (int i = 0; i < businessCount; i++)
            {
                var entity = world.NewEntity();
                var config = _gameConfig.Businesses[i];

                if (config == null)
                {
                    Debug.LogError($"BusinessConfig at index {i} is null!");
                    world.DelEntity(entity);
                    continue;
                }

                ref var business = ref businessPool.Add(entity);
                business.BusinessId = i;
                business.Level = i == 0 ? 1 : 0;
                business.Upgrade1Purchased = false;
                business.Upgrade2Purchased = false;

                ref var configRef = ref configPool.Add(entity);
                configRef.Config = config;

                ref var progress = ref progressPool.Add(entity);
                progress.Progress = 0;
                progress.IncomeDelay = config.IncomeDelay;

                ref var view = ref viewPool.Add(entity);
                view.ViewTransform = null;
                
                Debug.Log($"Created business entity {i} with ID {business.BusinessId}");
            }
        }
    }
}