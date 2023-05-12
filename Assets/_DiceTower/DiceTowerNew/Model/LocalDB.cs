using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiceTowerNew
{
    public class LocalDB : IDBHandler
    {
        // This will act like playfab
        public PlayerData GetPlayerData()
        {
            throw new NotImplementedException();
        }

        public PlayerRunData GetPlayerRunData()
        {
            throw new NotImplementedException();
        }

        public void WritePlayerData(PlayerData data)
        {
            throw new NotImplementedException();
        }

        public void WritePlayerRunData(PlayerRunData runData)
        {
            throw new NotImplementedException();
        }
    }
}
