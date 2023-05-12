using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceTowerNew
{
    public interface IDBHandler
    {
        PlayerData GetPlayerData();
        PlayerRunData GetPlayerRunData();

        void WritePlayerData(PlayerData data);
        void WritePlayerRunData(PlayerRunData runData);
    }
}
