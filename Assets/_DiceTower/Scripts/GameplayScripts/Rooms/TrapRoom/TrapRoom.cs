using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class TrapRoom : DiceRoomController
    {
        public override void SetRoom(RoomData roomData, PlayerData playerData,int floor, int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            Victory();
        }

        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }

        public override void Calculate(List<int> ints)
        {
            throw new System.NotImplementedException();
        }

        public override int GetEnemiesAmount()
        {
            throw new System.NotImplementedException();
        }
    }
}
