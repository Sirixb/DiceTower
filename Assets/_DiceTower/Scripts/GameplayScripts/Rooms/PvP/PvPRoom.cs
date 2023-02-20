using _DiceTower.Scripts.DataClasses;
using _DiceTower.Scripts.GameplayScripts.Rooms;

namespace _DiceTower.Scripts.GameplayScripts {
    public class PvPRoom : AbstractRoom {
        public override void PlayRoom() => CompleteRoom();

        /// <summary> Accepts or rejects the bet </summary>
        protected override void AcceptBet(bool isAccepted) { }
    }
}
