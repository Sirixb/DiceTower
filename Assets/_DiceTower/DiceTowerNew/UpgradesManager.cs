using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public interface IUpgradeData
    {

    }

    public class GoblinUpgradeData : IUpgradeData
    {
        public int AddedThreshold { get; set; }
        public int AddedConcealment { get; set; }

    }

    public enum UpgradeType
    {
        Bet,
        Tower
    }

    public class UpgradesManager
    {
        private Dictionary<Type, IUpgradeData> _betUpgrade;
        private Dictionary<Type, List<IUpgradeData>> _towerUpgrade;

        public UpgradesManager()
        {
            _betUpgrade = new Dictionary<Type, IUpgradeData>();
            _towerUpgrade = new Dictionary<Type, List<IUpgradeData>>();
        }


    }
}
