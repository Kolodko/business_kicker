using BusinessClicker.Components;
using Leopotam.EcsLite;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BusinessClicker.UI
{
    public class BusinessView : MonoBehaviour
    {
        [Header("Main Elements")]
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _incomeText;
        [SerializeField] private Slider _progressBar;

        [Header("Buttons")]
        [SerializeField] private Button _levelUpButton;
        [SerializeField] private TextMeshProUGUI _levelUpCostText;
        [SerializeField] private Button _upgrade1Button;
        [SerializeField] private TextMeshProUGUI _upgrade1Text;
        [SerializeField] private Button _upgrade2Button;
        [SerializeField] private TextMeshProUGUI _upgrade2Text;

        private EcsWorld _world;
        private int _businessEntity;
        private int _businessId;

        public void Init(EcsWorld world, int businessEntity, int businessId)
        {
            _world = world;
            _businessEntity = businessEntity;
            _businessId = businessId;

            _levelUpButton.onClick.AddListener(OnLevelUpClick);
            _upgrade1Button.onClick.AddListener(OnUpgrade1Click);
            _upgrade2Button.onClick.AddListener(OnUpgrade2Click);
        }

        public void UpdateView(BusinessViewData data)
        {
            _nameText.text = data.Name;
            _levelText.text = $"LVL {data.Level}";
            _incomeText.text = $"Income: {data.Income:F0}$";
            _progressBar.value = data.Progress;

            _levelUpCostText.text = $"{data.LevelUpCost:F0}$";
            
            if (data.Upgrade1Purchased)
            {
                _upgrade1Text.text = "Bought";
                _upgrade1Button.interactable = false;
            }
            else
            {
                _upgrade1Text.text = $"{data.Upgrade1Name}\nIncome: +{data.Upgrade1Multiplier}%\nPrice: {data.Upgrade1Cost:F0}$";
                _upgrade1Button.interactable = true;
            }

            if (data.Upgrade2Purchased)
            {
                _upgrade2Text.text = "Bought";
                _upgrade2Button.interactable = false;
            }
            else
            {
                _upgrade2Text.text = $"{data.Upgrade2Name}\nIncome: +{data.Upgrade2Multiplier}%\nPrice: {data.Upgrade2Cost:F0}$";
                _upgrade2Button.interactable = true;
            }
        }

        public void UpdateProgress(float progress)
        {
            if (_progressBar != null)
                _progressBar.value = progress;
        }

        private void OnLevelUpClick()
        {
            var eventEntity = _world.NewEntity();
            var pool = _world.GetPool<PurchaseLevelEvent>();
            pool.Add(eventEntity) = new PurchaseLevelEvent { BusinessEntity = _businessEntity };
        }

        private void OnUpgrade1Click()
        {
            var eventEntity = _world.NewEntity();
            var pool = _world.GetPool<PurchaseUpgradeEvent>();
            pool.Add(eventEntity) = new PurchaseUpgradeEvent { BusinessEntity = _businessEntity, UpgradeIndex = 0 };
        }

        private void OnUpgrade2Click()
        {
            var eventEntity = _world.NewEntity();
            var pool = _world.GetPool<PurchaseUpgradeEvent>();
            pool.Add(eventEntity) = new PurchaseUpgradeEvent { BusinessEntity = _businessEntity, UpgradeIndex = 1 };
        }

        public struct BusinessViewData
        {
            public string Name;
            public int Level;
            public float Income;
            public float Progress;
            public float LevelUpCost;
            public string Upgrade1Name;
            public float Upgrade1Cost;
            public float Upgrade1Multiplier;
            public bool Upgrade1Purchased;
            public string Upgrade2Name;
            public float Upgrade2Cost;
            public float Upgrade2Multiplier;
            public bool Upgrade2Purchased;
        }
    }
}