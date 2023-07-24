using Doozy.Runtime.UIManager.Components;
using Doozy.Runtime.UIManager.Containers;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class NemesisPopUp : MonoBehaviour, IPopUp
    {
        [field: SerializeField] public UIContainer UIContainer { get; private set; }
        [field: SerializeField] public Image BlackPanel { get; private set; }

        [SerializeField] private Transform _nemesisTransform;
        [SerializeField] private TMP_Text _fightButtonText;
        [SerializeField] private UIButton _stealButton, _fightButton;
        [SerializeField] private NemesisEquipUI[] _nemesisEquipments;

        public void Show(HumanEnemyData nemesisData, Bet bet, PoolManager poolManager, GameAssetsManager gameAssetsManager, Action<PVPPlayerDecision> onDeterminePlayerDecision)
        {
            _stealButton?.onClickEvent.RemoveAllListeners();
            _fightButton?.onClickEvent.RemoveAllListeners();
            _nemesisTransform.DestroyChildren();

            _stealButton?.onClickEvent.AddListener(() =>
            {
                AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Upgrade_UpgradeButton);
                onDeterminePlayerDecision?.Invoke(PVPPlayerDecision.Steal);
                (this as IPopUp)?.Hide();
            });

            _fightButton?.onClickEvent.AddListener(() =>
            {
                onDeterminePlayerDecision?.Invoke(PVPPlayerDecision.Fight);
                (this as IPopUp)?.Hide();
            });

            (this as IPopUp)?.Show();

            poolManager.Spawn<PoolManagedBehavior>(
                PoolType.EnemyPool,
                Consts.IDs.GetHumanEnemyUIAssetBundleID(nemesisData.EnemyType),
                _nemesisTransform.transform.position,
                _nemesisTransform.transform);

            _fightButtonText.text += $" <sprite={Consts.IDs.CoinAssetBundleID}>{bet.InitialBet}";

            var minimunEquipments = nemesisData.BaseEquipments.Take(_nemesisEquipments.Length < nemesisData.BaseEquipments.Length
                ? _nemesisEquipments.Length
                : nemesisData.BaseEquipments.Length)?.ToArray();

            for (var i = 0; i < minimunEquipments.Length; i++)
            {
                var equipment = minimunEquipments[i];
                if (equipment == null)
                {
                    continue;
                }

                var icon = gameAssetsManager.LoadSprite(
                    Consts.IDs.Sprite.RewardIconsContainer, equipment.GetEquipmentIconName());

                _nemesisEquipments[i].Equipment.SetInfo(icon, equipment.Level.ToString());
            }
        }

        [Serializable]
        public class NemesisEquipUI
        {
            [field: SerializeField] public EquipmentType EquipmentType { get; private set; }
            [field: SerializeField] public EquipmentUI Equipment { get; private set; }
        }
    }
}
