using System.Collections.Generic;
using BusinessClicker.Components;
using Leopotam.EcsLite;
using UnityEngine;

namespace BusinessClicker.Systems
{
    public class SaveLoadSystem : IEcsRunSystem, IEcsInitSystem
    {
        private const string SAVE_KEY = "BusinessClickerSave";
        
        public void Init(IEcsSystems systems)
        {
            LoadGame(systems.GetWorld());
        }

        public void Run(IEcsSystems systems)
        {
            var world = systems.GetWorld();
            var saveFilter = world.Filter<SaveRequestEvent>().End();
            var loadFilter = world.Filter<LoadRequestEvent>().End();

            var savePool = world.GetPool<SaveRequestEvent>();
            var loadPool = world.GetPool<LoadRequestEvent>();

            foreach (var entity in saveFilter)
            {
                SaveGame(world);
                world.DelEntity(entity);
            }

            foreach (var entity in loadFilter)
            {
                LoadGame(world);
                world.DelEntity(entity);
            }
        }
        
        public void SaveGameDirect(EcsWorld world)
        {
            SaveGame(world);
        }

        private void SaveGame(EcsWorld world)
        {
            var saveData = new SaveData();
            var balanceFilter = world.Filter<PlayerBalanceComponent>().End();
            var balancePool = world.GetPool<PlayerBalanceComponent>();
            
            foreach (var entity in balanceFilter)
            {
                saveData.Balance = balancePool.Get(entity).Balance;
                Debug.Log($"Saving balance: {saveData.Balance}");
                
                break;
            }
            
            var businessFilter = world.Filter<BusinessComponent>().Inc<BusinessIncomeProgressComponent>().End();
            var businessPool = world.GetPool<BusinessComponent>();
            var progressPool = world.GetPool<BusinessIncomeProgressComponent>();
            var businesses = new List<SaveData.BusinessSaveData>();
            
            foreach (var entity in businessFilter)
            {
                ref var business = ref businessPool.Get(entity);
                ref var progress = ref progressPool.Get(entity);
                
                var businessData = new SaveData.BusinessSaveData
                {
                    BusinessId = business.BusinessId,
                    Level = business.Level,
                    Progress = progress.Progress,
                    Upgrade1 = business.Upgrade1Purchased,
                    Upgrade2 = business.Upgrade2Purchased
                };
                
                businesses.Add(businessData);
            }
            saveData.Businesses = businesses.ToArray();

            string json = JsonUtility.ToJson(saveData, true);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
        }

        private void LoadGame(EcsWorld world)
        {
            if (!PlayerPrefs.HasKey(SAVE_KEY)) 
            {
                Debug.Log("No save data found - starting fresh game");
                
                return;
            }

            string json = PlayerPrefs.GetString(SAVE_KEY);
            var saveData = JsonUtility.FromJson<SaveData>(json);
            
            if (saveData == null) 
            {
                Debug.LogError("Failed to parse save data - saveData is null");
                
                return;
            }
            
            if (saveData.Businesses == null) 
            {
                Debug.LogError("Failed to parse save data - Businesses array is null");
                
                return;
            }
            
            var balanceFilter = world.Filter<PlayerBalanceComponent>().End();
            var balancePool = world.GetPool<PlayerBalanceComponent>();
            
            foreach (var entity in balanceFilter)
            {
                ref var balance = ref balancePool.Get(entity);
                balance.Balance = saveData.Balance;
                Debug.Log($"Loaded balance: {balance.Balance}");
                
                break;
            }
            
            var businessFilter = world.Filter<BusinessComponent>().Inc<BusinessIncomeProgressComponent>().End();
            var businessPool = world.GetPool<BusinessComponent>();
            var progressPool = world.GetPool<BusinessIncomeProgressComponent>();
            
            int loadedCount = 0;
            
            foreach (var entity in businessFilter)
            {
                ref var business = ref businessPool.Get(entity);
                ref var progress = ref progressPool.Get(entity);
                SaveData.BusinessSaveData savedBusiness = null;
                
                foreach (var saved in saveData.Businesses)
                {
                    if (saved.BusinessId == business.BusinessId)
                    {
                        savedBusiness = saved;
                        break;
                    }
                }
                
                if (savedBusiness != null)
                {
                    business.Level = savedBusiness.Level;
                    business.Upgrade1Purchased = savedBusiness.Upgrade1;
                    business.Upgrade2Purchased = savedBusiness.Upgrade2;
                    progress.Progress = savedBusiness.Progress;
                    
                    loadedCount++;
                }
            }
            
            var uiUpdatePool = world.GetPool<UIUpdateRequestEvent>();
            
            foreach (var entity in businessFilter)
            {
                var uiEntity = world.NewEntity();
                uiUpdatePool.Add(uiEntity) = new UIUpdateRequestEvent { BusinessEntity = entity };
            }
        }
    }
}
