using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class RoomsControllersContainer
    {
        private Dictionary<Type, IRoomBase> _rooms;

        public RoomsControllersContainer(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager, DialogueSystemController dialogueSystemController)
        {
            _rooms = new Dictionary<Type, IRoomBase>()
            {
                { typeof(CombatRoomData), new CombatRoomController(clientSender, camera, assetManager) },
                { typeof(TreasureRoomData), new TreasureRoomController(clientSender, camera, assetManager) },
                { typeof(WarlockBossRoomData), new BossRoomController(clientSender, camera, assetManager) },
                { typeof(PVPRoomData), new PVPRoomController(clientSender, camera, assetManager) },
                { typeof(NPCRoomData), new NPCRoomController(clientSender, assetManager, dialogueSystemController) }
            }; 
        }

        public IRoomBase GetRoom(Type type)
        {
            if(_rooms.TryGetValue(type, out var room))
            {
                return room;
            }

            return null;
        }
    }
}
