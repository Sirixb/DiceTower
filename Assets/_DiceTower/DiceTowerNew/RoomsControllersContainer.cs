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

        public RoomsControllersContainer(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager, 
                                         DialogueSystemController dialogueSystemController, EventsNotifier eventsNotifier)
        {
            _rooms = new Dictionary<Type, IRoomBase>()
            {
                { typeof(CombatRoomData), new CombatRoomController(clientSender, camera, assetManager, eventsNotifier) },
                { typeof(TreasureRoomData), new TreasureRoomController(clientSender, camera, assetManager, eventsNotifier) },
                { typeof(WarlockBossRoomData), new BossRoomController(clientSender, camera, assetManager, eventsNotifier) },
                { typeof(PVPRoomData), new PVPRoomController(clientSender, camera, assetManager, eventsNotifier) },
                { typeof(NPCRoomData), new NPCRoomController(clientSender, assetManager, dialogueSystemController, eventsNotifier) }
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
