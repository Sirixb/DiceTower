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
        FloorInfo GetCurrentFloorInfo();
        IRoomBaseData[] GetCurrentRooms();

        void WritePlayerData(PlayerData data);
        void WritePlayerRunData(PlayerRunData runData);
        void WriteFloorInfo(int floor, int roomIndex);
    }
}
