using System.Collections.Generic;
using _DiceTower.Scripts.DataClasses;

namespace _DiceTower.Scripts.GameplayScripts
{
    public class PvPRoom : DiceRoomController
    {
        /// <summary>
        /// Sets the room with the provided <paramref name="roomData"/>, <paramref name="playerData"/>, <paramref name="floor"/> and <paramref name="roomIndex"/>.
        /// </summary>
        /// <param name="roomData">The data of the room.</param>
        /// <param name="playerData">The data of the player.</param>
        /// <param name="floor">The floor of the room.</param>
        /// <param name="roomIndex">The index of the room.</param>
        public override void SetRoom(RoomData roomData, PlayerData playerData, int floor,int roomIndex)
        {
            base.SetRoom(roomData, playerData, floor, roomIndex);
            Victory();
        }

        /// <summary>
        /// Accepts or rejects the bet.
        /// </summary>
        protected override void AcceptBet(bool isAccepted)
        {
            throw new System.NotImplementedException();
        }
        
    }
}
