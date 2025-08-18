using BusinessClicker.Configs;
using BusinessClicker.Systems;
using Leopotam.EcsLite;
using TMPro;
using UnityEngine;

namespace BusinessClicker
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GameConfig _gameConfig;

        [Header("UI References")]
        [SerializeField] private Transform _businessContainer;
        [SerializeField] private GameObject _businessPrefab;
        [SerializeField] private TextMeshProUGUI _balanceText;

        private EcsWorld _world;
        private IEcsSystems _systems;
        private SaveLoadSystem _saveLoadSystem;

        private void Start()
        {
            _world = new EcsWorld();
            _systems = new EcsSystems(_world);

            var uiSystem = new UISystem(_businessContainer, _businessPrefab, _balanceText, _gameConfig);
            _saveLoadSystem = new SaveLoadSystem();

            _systems
                .Add(new BusinessInitSystem(_gameConfig))
                .Add(_saveLoadSystem)
                .Add(uiSystem)
                
                .Add(new BusinessIncomeSystem())
                .Add(new IncomeCollectionSystem())
                .Add(new PurchaseLevelSystem())
                .Add(new PurchaseUpgradeSystem())
                .Add(_saveLoadSystem)
                
                .Init();
        }

        private void Update()
        {
            _systems?.Run();
        }

        private void OnDestroy()
        {
            SaveGame();
            
            if (_systems != null)
            {
                _systems.Destroy();
                _systems = null;
            }
            
            if (_world != null)
            {
                _world.Destroy();
                _world = null;
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                SaveGame();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                SaveGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }

        private void SaveGame()
        {
            if (_world != null && _world.IsAlive() && _saveLoadSystem != null)
            {
                _saveLoadSystem.SaveGameDirect(_world);
            }
        }
    }
}
