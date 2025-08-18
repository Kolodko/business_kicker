using UnityEngine;

namespace BusinessClicker.Configs
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "BusinessClicker/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        public BusinessConfig[] Businesses;
        public BusinessNamesConfig NamesConfig;
    }
}