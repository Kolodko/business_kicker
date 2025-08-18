using System;
using UnityEngine;

namespace BusinessClicker.Configs
{
    [CreateAssetMenu(fileName = "BusinessNamesConfig", menuName = "BusinessClicker/BusinessNamesConfig")]
    public class BusinessNamesConfig : ScriptableObject
    {
        [Serializable]
        public struct BusinessNameData
        {
            public string BusinessName;
            public string Upgrade1Name;
            public string Upgrade2Name;
        }

        public BusinessNameData[] BusinessNames = new BusinessNameData[5];
    }
}
