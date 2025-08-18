using System;

namespace BusinessClicker.Systems
{
    [Serializable]
    public class SaveData
    {
        public float Balance;
        public BusinessSaveData[] Businesses;

        [Serializable]
        public class BusinessSaveData
        {
            public int BusinessId;
            public int Level;
            public float Progress;
            public bool Upgrade1;
            public bool Upgrade2;
        }
    }
}