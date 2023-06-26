using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class CombatControllerBase<Data, UI> : RoomBase<Data, UI>
        where Data : CombatBaseData
        where UI : CombatUIBase
    {
        protected ClientMsgSender _netSender;
        protected Camera _camera;
        private GameAssetsManager _assetsManager;
        protected Stack<PairCompare> _pairing;
        protected PairCompare _currentComparison;
        protected UICharacterController _heroController;
        protected Dictionary<PairCompare, (PlayerDieUI playerDie, EnemyDieUI enemyDie)> _diceUIPairing;
        protected int _playerHealth;

        protected PlayerDieUI SelectedPlayerDie { get; private set; }
        protected EnemyDieUI SelectedEnemyDie { get; private set; }
        protected bool IsAbleToNextPairing { get; private set; }

        // If another room needs any of these please abstract.
        public CombatControllerBase(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetsManager)
        {
            _pairing = new Stack<PairCompare>();
            _diceUIPairing = new();
            _netSender = clientSender;
            _camera = camera;
            _assetsManager = assetsManager;
        }

        protected override void OnInitialized(PlayerRunData runData, Data roomData)
        {
            RoomUI.CombatActivityResultUIControl.Init(_netSender, _assetsManager);
            _pairing.Clear();
            _diceUIPairing.Clear();
            _currentComparison = new PairCompare();

            RoomUI.RegisterPoolManager(PoolManager);
            _heroController = RoomUI.InstantiateHero(runData);
            InstanceEnemy(roomData);

            UpdateStats(runData.Life, "Coin purse", runData.RoomStartingCoins, runData.RoomStartingLife);

            // Dice UI
            RoomUI.DiceUI.Init(roomData.StartingDiceCount, PoolManager, CanvasRoom, OnPlayerDieClicked);
            RoomUI.DiceUI.OnRollDice = OnRollDice;
            RoomUI.DiceUI.InteractableRollDiceButton(false);
        }

        protected void ShowBetPopUp(PlayerRunData runData)
        {
            if (runData.Bet is not null)
            {
                RoomUI.BetUIControl.UnBindOnAcceptAction(OnBetAccept);
                RoomUI.BetUIControl.BindOnAcceptAction(OnBetAccept);

                RoomUI.BetUIControl.Show(
                    RoomUI,
                    runData.TotalCoins,
                runData.Bet,
                    $"Your bet is {runData.Bet.InitialBet} gold coins, do you want to double your bet?",
                    $"Coin purse <sprite={Consts.IDs.CoinAssetBundleID}>{runData.RoomStartingCoins}",
                    ("Yes", "No"),
                    delay: Consts.WaitToShowBetDoubleScreen);
            }
            else
            {
                Debug.LogWarning($"<color=red>Couldn't configure bet ui control because bet data is null</color>");
            }
        }

        protected abstract void OnBetAccept(bool accepted);

        protected abstract void InstanceEnemy(Data roomData);

        protected void UpdateStats(int playerLife, string coinText, int? totalCoins = null, int? initialLife = null)
        {
            RoomUI.StatsUI.SetCoinsValue(coinText, totalCoins);
            RoomUI.StatsUI.SetLifeValue(playerLife, initialLife);
        }

        protected virtual void OnRollDice()
        {
            // req server to roll the dices
            _netSender.ReqDiceRoll(RoomData.CurrentDiceCount, S2C_ReqDiceRollReceive);
        }

        protected void OnPlayerDieClicked(PlayerDieUI playerDie, DiePairInfo dieInfo)
        {
            SelectedPlayerDie = playerDie;

            _currentComparison.PlayerDieIndex = dieInfo.Index;
            _currentComparison.PlayerDieValue = dieInfo.Value ?? 0;

            // Add to the pair list and if the pair is completed lock the buttons
            CheckPairsComparison();
        }

        protected virtual void OnEnemyDieCliked(EnemyDieUI enemyDie, int enemyIndex, DiePairInfo dieInfo)
        {
            SelectedEnemyDie = enemyDie;

            _currentComparison.EnemyIndex = enemyIndex;
            _currentComparison.EnemyDiceAndThresholdIndex = dieInfo.Index;
            _currentComparison.EnemyDiceAndThresholdValue = dieInfo.Value ?? 0;

            CheckPairsComparison();
        }

        protected abstract void CheckPairsComparison();

        protected virtual void CheckAndDisplacePlayerDice()
        {
            // Check if dice are properly determined; if so, mark them as paired and register their pair in each die
            if (SelectedPlayerDie is not null && SelectedEnemyDie is not null)
            {
                // Register pair dieUI
                _diceUIPairing.Add(_currentComparison, (SelectedPlayerDie, SelectedEnemyDie));

                // Set dice as paired
                SelectedEnemyDie.SetPairedStatus(true);
                SelectedPlayerDie.SetPairedStatus(true);
                SelectedEnemyDie.SetActiveDie(false);

                // Move PlayerDie to EnemyDie
                SelectedPlayerDie?.MoveTo(SelectedEnemyDie);
                _currentComparison = new PairCompare();
            }
        }

        protected virtual void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                // Update UI stats according the bet doubled or not
                _netSender.ReqPlayerRunData(msg =>
                {
                    UpdateStats(msg.RunData.Life, "Current bet", msg.RunData.Bet.GetBet);
                });
                RoomUI.DiceUI.InteractableRollDiceButton(true);
            }
        }

        protected virtual async void S2C_ReqDiceRollReceive(S2C_ReqDiceRoll msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                await RoomUI.DiceUI.ShowDice(msg.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        protected abstract void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res);


        /// <summary>Avoid that next animation starts before the previous one ends</summary>
        /// <param name="isAbleToNextPairing"></param>
        protected void SetEnemyAbleToInteract(bool isAbleToNextPairing)
        {
            IsAbleToNextPairing = isAbleToNextPairing;
        }

        protected IEnumerator ShowEnemyPairing(IEnemyBase enemy, PairCompareResultBase comparisonResult)
        {
            var diff = comparisonResult.Difference;
            Debug.Log((comparisonResult.IsWin ? "Win: " : "Lose: ") + diff);

            var playerDie = _diceUIPairing?.FirstOrDefault(x => x.Key.PlayerDieIndex == comparisonResult.PairCompare.PlayerDieIndex).Value.playerDie;
            playerDie.transform.position = playerDie.DieStartPosition;
            playerDie?.SetActiveDie(false);

            SetEnemyAbleToInteract(false);
            ShowPairingFeedback(enemy, comparisonResult);
            ReqToUpdateStats(comparisonResult);

            yield return new WaitForSeconds(3);
            yield return new WaitUntil(() => IsAbleToNextPairing);

            HidePairingFeedback(enemy);
        }

        private void ShowPairingFeedback(IEnemyBase enemy, PairCompareResultBase comparisonResult)
        {
            // Show the comparison between player and enemy dice
            RoomUI.ShowDiceFacing(comparisonResult.IsWin, comparisonResult.PairCompare);

            // Set characters outline according if hero won or not
            RoomUI.SetHeroOutline(_heroController, !comparisonResult.IsWin);
            RoomUI.SetEnemyOutline(enemy, true);

            // Set and Play the Hero animation according if he won or not
            _heroController.StateMachineController.SetAndPlayAnimation(
                comparisonResult.IsWin ? StateMachineAnimationType.Attack : StateMachineAnimationType.GetHit,
                new[] { StateMachineAnimationType.Idle },
                () => SetEnemyAbleToInteract(true), PlayHitSound);

            // Set and Play the Enemy animation according if he won or not

            if (enemy.StateMachineController)
            {
                var anim = comparisonResult.IsWin ? StateMachineAnimationType.GetHit : StateMachineAnimationType.Attack;

                var routine = default(StateMachineAnimationType[]);

                //var routine = comparisonResult.IsWin ? comparisonResult.PairCompare.IsSomeoneDead && !enemy.EnemyData.IsAlive
                //		? new[] { StateMachineAnimationType.Death }
                //		: new[] { StateMachineAnimationType.Idle }
                //	    : new[] { StateMachineAnimationType.Idle };

                if (comparisonResult.IsWin)
                {
                    var isSomeoneDead = comparisonResult.PairCompare.IsSomeoneDead;
                    var isEnemyDead = !enemy.EnemyData.IsAlive;

                    if (isSomeoneDead && isEnemyDead)
                    {
                        routine = new[] { StateMachineAnimationType.Death };
                    }
                    else
                    {
                        routine = new[] { StateMachineAnimationType.Idle };
                    }
                }
                else
                {
                    routine = new[] { StateMachineAnimationType.Idle };

                }

                enemy.StateMachineController.SetAndPlayAnimation(anim, routine, () => SetEnemyAbleToInteract(true), PlayHitSound);
            }

        }

        protected void PlayHitSound(StateMachineAnimationType anim)
        {
            AudioManager.PlaySound(Consts.IDs.Audio.VoClip.GoblinAttack_001);
            Debug.Log($"{anim} sound");
        }

        private void HidePairingFeedback(IEnemyBase enemy)
        {
            // Hide the comparison between player and enemy dice
            RoomUI.HideDiceFacing();

            // Remove characters outline
            RoomUI.SetHeroOutline(_heroController, false);
            RoomUI.SetEnemyOutline(enemy, false);
        }

        private void ReqToUpdateStats(PairCompareResultBase comparisonResult)
        {
            // Update UI stats according the power difference and the current life
            _netSender.ReqPlayerRunData(msg =>
            {
                _playerHealth -= !comparisonResult.IsWin ? comparisonResult.Difference : 0;
                UpdateStats(_playerHealth, "Current bet", msg.RunData.Bet.GetBet);
            });
        }

        protected void ActiveAliveEnemy(IEnemyBase enemy)
        {
            // Activate or deactivate the enemy according if it is alive or not

            Debug.Log("Is enemyNull: " + (enemy == null));
            if(enemy != null)
            {
                Debug.Log("enemy alive: " + enemy.EnemyData.IsAlive + ", " + enemy.gameObject.name);
            }
            (enemy.EnemyData.IsAlive ? (Action<bool>)enemy.InteractionEnabled : enemy.gameObject.SetActive)?.Invoke(enemy.EnemyData.IsAlive);
            enemy.EnemyUIControl.IsPaired = false;

            if (enemy.EnemyData.IsAlive)
            {
                // Check if the dice are able to be destroyed and set them as active or not
                if (enemy.EnemyData is NonHumanEnemyData and { AreDiceAbleToBeDestroy: true })
                {
                    var nonHumanEnemyData = (NonHumanEnemyData)enemy.EnemyData;
                    for (int i = 0; i < nonHumanEnemyData.GetDiceAndThresholdBaseCount(); i++)
                    {
                        enemy.EnemyUIControl.SetActiveDiceAndThreshold(i, i < nonHumanEnemyData.DiceAndThresholdAvailableCount);
                    }
                }
                else
                {
                    // Iterate for the number of dices and set them as active
                    enemy.EnemyUIControl.SetActiveDiceAndThreshold(true);
                }
            }
        }

        protected virtual void CheckRoomActivityStatus()
        {
            SetEnemiesInteraction(false);

            // In each sub-class, check if the room activity is finished calling the specific sub-class request
        }

        protected void OnGetCombatRoomActivityRequest(S2C_ReqRoomResult msg)
        {
            if (msg.ResultInfo.ActivityResultType is not ActivityResultType.None and not ActivityResultType.InProccess)
            {

                if (msg.ResultInfo.ActivityResultType is ActivityResultType.PlayerVictory)
                {
                    Debug.Log("Room is clear, player wins!");

                    OnRoomActivityFinished.Invoke(msg.ResultInfo);
                }
                else
                {
                    Debug.Log("Player died, run lost");
                    _heroController.StateMachineController.SetAndPlayAnimation(
                        StateMachineAnimationType.Death,
                        onCompleteAnimations: () =>
                        {
                            OnRoomActivityFinished.Invoke(msg.ResultInfo);
                        });
                }
            }

            RoomUI.DiceUI.Restart(msg.ResultInfo.ActivityResultType is ActivityResultType.None or ActivityResultType.InProccess);
        }
        protected abstract void SetEnemiesInteraction(bool enabled);

        protected abstract override void OnClosed();
    }
}
