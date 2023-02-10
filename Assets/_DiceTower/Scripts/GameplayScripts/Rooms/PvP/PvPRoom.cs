using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class PvPRoom : DiceRoomController
    {
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor,int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            Victory();
        }

        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }
        
    }
}
