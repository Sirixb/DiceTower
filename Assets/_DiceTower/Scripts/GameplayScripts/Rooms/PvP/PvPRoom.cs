using DiceTower;
using DiceTower;

namespace DiceTower {
    public class PvPRoom : RoomBase {
        public override void PlayRoom() => CompleteRoom();

        /// <summary> Accepts or rejects the bet </summary>
        protected override void AcceptBet(bool isAccepted) { }
    }
}
