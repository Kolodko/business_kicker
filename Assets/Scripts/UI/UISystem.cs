using BusinessClicker.Components;
using BusinessClicker.Configs;
using BusinessClicker.UI;
using Leopotam.EcsLite;
using TMPro;
using UnityEngine;

namespace BusinessClicker.Systems
{
    public class UISystem : IEcsInitSystem, IEcsRunSystem
    {
        private readonly Transform _businessContainer;
        private readonly GameObject _businessPrefab;
        private readonly TextMeshProUGUI _balanceText;
        private readonly GameConfig _gameConfig;
        private BusinessView[] _businessViews;
        private EcsWorld _world;

        public UISystem(Transform businessContainer, GameObject businessPrefab, TextMeshProUGUI balanceText,
            GameConfig gameConfig)
        {
            _businessContainer = businessContainer;
            _businessPrefab = businessPrefab;
            _balanceText = balanceText;
            _gameConfig = gameConfig;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();
            _businessViews = new BusinessView[5];

            var filter = _world.Filter<BusinessComponent>()
                .Inc<BusinessConfigReferenceComponent>()
                .End();

            var businessPool = _world.GetPool<BusinessComponent>();
            var viewPool = _world.GetPool<BusinessViewComponent>();
            int createdViews = 0;
            
            foreach (var entity in filter)
            {
                ref var business = ref businessPool.Get(entity);
                var viewGO = GameObject.Instantiate(_businessPrefab, _businessContainer);
                var view = viewGO.GetComponent<BusinessView>();

                if (view == null)
                {
                    GameObject.Destroy(viewGO);
                    continue;
                }

                view.Init(_world, entity, business.BusinessId);
                _businessViews[business.BusinessId] = view;

                ref var viewComponent = ref viewPool.Get(entity);
                viewComponent.ViewTransform = viewGO.transform;
                
                UpdateBusinessView(entity);

                createdViews++;
            }
        }

        public void Run(IEcsSystems systems)
        {
            var balanceFilter = _world.Filter<PlayerBalanceComponent>().End();
            var balancePool = _world.GetPool<PlayerBalanceComponent>();

            foreach (var entity in balanceFilter)
            {
                ref var balance = ref balancePool.Get(entity);
                
                if (_balanceText != null)
                    _balanceText.text = $"Balance: {balance.Balance:F0}$";
            }
            
            var updateFilter = _world.Filter<UIUpdateRequestEvent>().End();
            var updatePool = _world.GetPool<UIUpdateRequestEvent>();

            foreach (var updateEntity in updateFilter)
            {
                ref var updateEvent = ref updatePool.Get(updateEntity);
                UpdateBusinessView(updateEvent.BusinessEntity);
                _world.DelEntity(updateEntity);
            }
            
            var businessFilter = _world.Filter<BusinessComponent>()
                .Inc<BusinessIncomeProgressComponent>()
                .End();

            var businessPool = _world.GetPool<BusinessComponent>();
            var progressPool = _world.GetPool<BusinessIncomeProgressComponent>();

            foreach (var entity in businessFilter)
            {
                ref var business = ref businessPool.Get(entity);
                ref var progress = ref progressPool.Get(entity);

                if (business.BusinessId < _businessViews.Length && _businessViews[business.BusinessId] != null)
                {
                    _businessViews[business.BusinessId].UpdateProgress(progress.Progress);
                }
            }
        }

        private void UpdateBusinessView(int businessEntity)
        {
            if (!_world.GetPool<BusinessComponent>().Has(businessEntity))
                return;

            var businessPool = _world.GetPool<BusinessComponent>();
            var configPool = _world.GetPool<BusinessConfigReferenceComponent>();
            var progressPool = _world.GetPool<BusinessIncomeProgressComponent>();

            ref var business = ref businessPool.Get(businessEntity);
            ref var configRef = ref configPool.Get(businessEntity);
            ref var progress = ref progressPool.Get(businessEntity);

            if (business.BusinessId >= _businessViews.Length || _businessViews[business.BusinessId] == null)
                return;

            var config = configRef.Config;

            if (config == null)
            {
                Debug.LogError($"BusinessConfig is null for business {business.BusinessId}");
                return;
            }

            if (_gameConfig.NamesConfig == null ||
                _gameConfig.NamesConfig.BusinessNames == null ||
                business.BusinessId >= _gameConfig.NamesConfig.BusinessNames.Length)
            {
                Debug.LogError($"NamesConfig not properly set for business {business.BusinessId}");
                return;
            }

            var namesData = _gameConfig.NamesConfig.BusinessNames[business.BusinessId];

            var viewData = new BusinessView.BusinessViewData
            {
                Name = string.IsNullOrEmpty(namesData.BusinessName)
                    ? $"Business {business.BusinessId + 1}"
                    : namesData.BusinessName,
                Level = business.Level,
                Income = config.CalculateIncome(business.Level, business.Upgrade1Purchased, business.Upgrade2Purchased),
                Progress = progress.Progress,
                LevelUpCost = config.CalculateLevelCost(business.Level),
                Upgrade1Name = string.IsNullOrEmpty(namesData.Upgrade1Name) ? "Improvement 1" : namesData.Upgrade1Name,
                Upgrade1Cost = config.Upgrade1.Cost,
                Upgrade1Multiplier = config.Upgrade1.IncomeMultiplier,
                Upgrade1Purchased = business.Upgrade1Purchased,
                Upgrade2Name = string.IsNullOrEmpty(namesData.Upgrade2Name) ? "Improvement 2" : namesData.Upgrade2Name,
                Upgrade2Cost = config.Upgrade2.Cost,
                Upgrade2Multiplier = config.Upgrade2.IncomeMultiplier,
                Upgrade2Purchased = business.Upgrade2Purchased
            };

            _businessViews[business.BusinessId].UpdateView(viewData);
        }
    }
}