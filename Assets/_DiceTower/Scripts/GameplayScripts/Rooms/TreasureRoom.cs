using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;

namespace _DiceTower.Scripts.GameplayScripts.Rooms
{
    public class TreasureRoom : DiceRoomController
    {
        public override void SetRoom(RoomData roomData, CharacterData characterData, int roomIndex)
        {
            Victory();
        }

        public override void AcceptBet(bool isAccepted)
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
