using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class NPCDialogueStateMachine : MonoBehaviour
    {
        public Transform npcControllerParent, playerControllerParent;
        private NPCController _NPCController;
        private UICharacterController _UICharacterController;

        public async void Configure(PoolManager poolManager, NPCType npcType, HeroType heroType)
        {
            npcControllerParent.DestroyChildren();
            playerControllerParent.DestroyChildren();

            _NPCController = poolManager.Spawn<NPCController>(
                TypeUtils.GetNPCType(npcType),
                PoolType.NPCPool,
                Consts.IDs.GetNPCAssetBundleID(npcType),
                parent: npcControllerParent);

            _NPCController.transform.localScale = Vector3.one;

            var npcRectTransform = _NPCController.GetComponent<RectTransform>();
            npcRectTransform.anchorMin = Vector2.zero;
            npcRectTransform.anchorMax = Vector2.one;
            npcRectTransform.offsetMin = npcRectTransform.offsetMax = Vector2.zero;

            _UICharacterController = poolManager.Spawn<UICharacterController>(
                PoolType.NPCPool,
                Consts.IDs.GetHeroUIAssetBundleID(heroType),
                parent: playerControllerParent);

            _UICharacterController.transform.localScale = Vector3.one;

            var heroRectTransform = _UICharacterController.GetComponent<RectTransform>();
            heroRectTransform.anchorMin = Vector2.zero;
            heroRectTransform.anchorMax = Vector2.one;
            heroRectTransform.offsetMin = heroRectTransform.offsetMax = Vector2.zero;

            await Task.Yield();
        }

        public void SetGesture(bool isPlayerGesture, StateMachineAnimationType gesture)
        {
            // Set and Play the Hero animation according if he won or not
            (isPlayerGesture ? _UICharacterController.StateMachineController : _NPCController.StateMachineController)?.SetAndPlayAnimation(
                gesture, 
                new StateMachineAnimationType[] { StateMachineAnimationType.Idle });
        }
    }
}
