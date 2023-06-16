using Doozy.Runtime.UIManager.Containers;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class NPCRoomUI : RoomUIBase
    {
        [SerializeField] private Transform npcParent;
        [SerializeField] private MinigameController[] minigamesControllers;
        [SerializeField] private UIContainer dialogueTitle;
        [SerializeField] private TMP_Text dialogueTitleText;
        [SerializeField] protected NPCActivityResultUIControl _NPCResult;

        private PoolManager _poolManager;
        private Action<double> _onTakeDecision;

        public override IActivityResultUIControlBase ResultControl => _NPCResult;

        public override void OnInitialize()
        {
            Array.ForEach(minigamesControllers, x => x.SetActiveView(false, true));
        }

        public void Configure(PoolManager poolManager, Action<double> onTakeDecision)
        {
            _poolManager = poolManager;
            _onTakeDecision = onTakeDecision;
        }

        public NPCController SpawnNPC(NPCRoomData data) 
        {
            return _poolManager.Spawn<NPCController>(
                PoolType.NPCPool,
                Consts.IDs.GetNPCAssetBundleID(data.ConversationsModel.NPCType),
                parent: npcParent);
        }

        /// <summary>
        /// DON'T MODIFY THE NAME [OnTakeDecision]; this will used by a one CustomLuaFunctionInfo to link the function name
        /// Make an action according the decision taked
        /// </summary>
        /// <param name="_npcDecisionValue"> This is Single value represents some NPCDecision </param>
        public void OnTakeDecision(double _npcDecisionValue)
        {
            _onTakeDecision?.Invoke(_npcDecisionValue);
        }

        public MinigameController SearchMinigame(MinigameType minigameType)
        {
            return Array.Find(minigamesControllers, x => x.MinigameType == minigameType);
        }

        public void ShowMinigame(MinigameType minigameType)
        {
            var searchedMinigame = SearchMinigame(minigameType);
            searchedMinigame?.SetActiveView(true);
        }

        /// <summary>Shows the dialogue title</summary>
        /// <param name="_title">Title of the dialogue.</param>
        public async void ShowDialogueTitle(string _title) 
        {
            dialogueTitleText.text = _title;
            dialogueTitle.Show();
            await Task.Delay((int)(Consts.WaitToShowNPCDialogue * 1000));
            dialogueTitle.Hide();
        }
    }
}