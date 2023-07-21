using DG.Tweening;
using Doozy.Runtime.UIManager.Containers;
using PixelCrushers.DialogueSystem;
using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class NPCRoomUI : RoomUIBase
    {
        [SerializeField] private Transform npcParent, heroParent;
        [SerializeField] private MinigameController[] minigamesControllers;
        [SerializeField] private UIContainer dialogueTitle;
        [SerializeField] private TMP_Text dialogueTitleText;
        [SerializeField] protected NPCActivityResultUIControl NPCResult;

        private NPCDialogueStateMachine _NPCDialogueStateMachine;
        private PoolManager _poolManager;
        private Action<double> _onTakeDecision;

        public override IActivityResultUIControlBase ResultControl => NPCResult;

        public override void OnInitialize()
        {
            Array.ForEach(minigamesControllers, x => x.SetActiveView(false, true));
        }

        public void Configure(NPCRoomData roomData, GameAssetsManager gameAssetsManager, ClientMsgSender clientMsgSender, PoolManager poolManager, DialogueSystemController dialogueSystemController, Action<double> onTakeDecision)
        {
            _poolManager = poolManager;
            _onTakeDecision = onTakeDecision;

            npcParent.DestroyChildrenImmediate();
            heroParent.DestroyChildrenImmediate();

            NPCResult.Init(clientMsgSender, gameAssetsManager);
            _NPCDialogueStateMachine = dialogueSystemController.GetComponentInChildren<NPCDialogueStateMachine>();
            _NPCDialogueStateMachine.Configure(poolManager, roomData.ConversationsModel.NPCType, roomData.HeroType);
        }

        public NPCController SpawnNPC(NPCRoomData data)
        {
            var npcController = _poolManager.Spawn<NPCController>(
                TypeUtils.GetNPCType(data.ConversationsModel.NPCType),
                PoolType.NPCPool,
                Consts.IDs.GetNPCAssetBundleID(data.ConversationsModel.NPCType),
                parent: npcParent);

            npcController.transform.localScale = Vector3.one;

            var heroRectTransform = npcController.GetComponent<RectTransform>();
            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;

            return npcController;
        }

        public UICharacterController SpawnHero(NPCRoomData data)
        {
            var heroController = _poolManager.Spawn<UICharacterController>(
                PoolType.HeroBackPool,
                Consts.IDs.GetHeroBackUIAssetBundleID(data.HeroType),
                parent: heroParent);

            heroController.transform.localScale = Vector3.one;

            var heroRectTransform = heroController.GetComponent<RectTransform>();
            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;

            return heroController;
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
        
        /// <summary>
        /// DON'T MODIFY THE NAME [OnSetGesture]; this will used by a one CustomLuaFunctionInfo to link the function name
        /// Make an gesture to one the character that participate in the conversation
        /// </summary>
        /// <param name="isPlayerGesture"> This bool determine if the animation will be aplied to the character or to the NPC</param>
        /// <param name="gesture"> This is Single value represents some NPCDecision </param>
        public void OnSetGesture(bool isPlayerGesture, double gesture)
        {
            var gestures = (StateMachineAnimationType[])Enum.GetValues(typeof(StateMachineAnimationType));
            var searchedGesture = gestures.FirstOrDefault(x => (int)x == gesture);

            if (searchedGesture != default)
            {
                _NPCDialogueStateMachine?.SetGesture(isPlayerGesture, searchedGesture);
            }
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