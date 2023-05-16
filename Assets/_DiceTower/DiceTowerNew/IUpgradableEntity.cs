using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public interface IUpgradableEntity
    {
        void OnUpgrade(IUpgradeData upgrade);
    }
}
