using System.Collections.Generic;
using UnityEngine;

namespace DiceTowerNew
{
    public abstract class CombatControllerBase<Data, UI> : RoomBase<Data, UI> 
        where Data : CombatDataBase
        where UI : CombatUIBase
    {
        protected ClientMsgSender _netSender;
        protected Camera _camera;

        protected Stack<PairCompare> _pairing;
        protected PairCompare _currentComparison;
        protected UICharacterController _heroController;
        protected int _playerHealth;

        protected abstract bool IsPlayerWinner { get; }

        // If another room needs any of these please abstract.
        public CombatControllerBase(ClientMsgSender clientSender, Camera camera)
        {
            _pairing = new Stack<PairCompare>();
            _netSender = clientSender;
            _camera = camera;
        }

        protected override void OnInitialized(PlayerRunData runData, Data roomData)
        {
            _currentComparison = new PairCompare();

            _heroController = PoolManager.Spawn<UICharacterController>(PoolType.HeroPool, Consts.IDs.WarriorFrontUIAssetBundleID);
            RoomUI.SetHeroPosition(_heroController);
            InstanceEnemies(roomData);

            UpdateStats(runData.Life, "Coin purse", runData.RoomStartingCoins, runData.RoomStartingLife);

            // Dice UI
            RoomUI.DiceUI.Init(roomData.DiceCount, PoolManager, CanvasRoom, OnPlayerDieClick);
            RoomUI.DiceUI.OnRollDice = OnRollDice;
            RoomUI.DiceUI.InteractableRollDiceButton(false);

            RoomUI.BetUIControl.UnBindOnAcceptAction(OnBetAccept);
            RoomUI.BetUIControl.BindOnAcceptAction(OnBetAccept);

            RoomUI.BetUIControl.Show(
                RoomUI,
                runData.TotalCoins,
                runData.Bet,
                $"Your bet is {runData.Bet.InitialBet} gold coins, do you want to double your bet?", 
                $"Coin purse <sprite={Consts.IDs.CoinAssetBundleID}>{runData.RoomStartingCoins}" , 
                ("Yes", "No"),
                delay: Consts.WaitToShowBetDoubleScreen);
        }

        protected void OnBetAccept(bool accepted)
        {
            Debug.Log("Accept: " + accepted);
            _netSender.ReqDoubleBet(accepted, S2C_ReqDoubleBet);
        }

        protected abstract void InstanceEnemies(Data roomData);

        protected void UpdateStats(int playerLife, string coinText, int totalCoins, int? initialLife = null)
        {
            RoomUI.StatsUI.SetCoinsValue(coinText, totalCoins);
            RoomUI.StatsUI.SetLifeValue(playerLife, initialLife);
        }

        protected abstract void OnRollDice();

        protected void OnPlayerDieClick(DieUI playerDie, DiePairInfo dieInfo)
        {
            DieUI.SelectedDiceUIControl = playerDie;

            _currentComparison.PlayerValue = dieInfo.Value;
            _currentComparison.PlayerDieIndex = dieInfo.Index;

            CheckPairsComparison();

            // Add to the pair list and if the pair is completed lock the buttons
        }

        protected void OnEnemyCliked(EnemyBase enemy)
        {
            EnemyUIControl.SelectedEnemyUIControl = enemy?.EnemyUIControl;
            var goblinData = enemy.Data as GoblinEnemyData;

            _currentComparison.EnemyValue = goblinData.CurrentThreshold;
            _currentComparison.EnemyIndex = goblinData.EnemyIndex;
            _currentComparison.CompType = ComparisonType.Threshold;


            CheckPairsComparison();
            // Add to the pair list and if the pair is completed lock the buttons
        }

        protected abstract void CheckPairsComparison();

        protected void CheckAndDisplacePlayerDice() 
        {
            // Check if dice are properly determined; if so, mark them as paired and register their pair in each die
            if (DieUI.SelectedDiceUIControl is not null && EnemyUIControl.SelectedEnemyUIControl is not null) {
                // Set dice as paired
                EnemyUIControl.SelectedEnemyUIControl.IsPaired = true;
                DieUI.SelectedDiceUIControl.IsPaired = true;

                // Register pair die in each die
                DieUI.SelectedDiceUIControl.EnemyUIDie = EnemyUIControl.SelectedEnemyUIControl;
                EnemyUIControl.SelectedEnemyUIControl.PlayerDieUI = DieUI.SelectedDiceUIControl;

                EnemyUIControl.SelectedEnemyUIControl.SetActiveDie(false);

                // Move PlayerDie to EnemyDie
                DieUI.SelectedDiceUIControl?.MoveTo(EnemyUIControl.SelectedEnemyUIControl.DicePosition);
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

        protected void S2C_ReqDiceRollReceive(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                RoomUI.DiceUI.ShowDice(res.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        protected abstract void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res);

        protected void CheckRoomActivityStatus(PlayerRunData runData)
        {
            if (runData.Life > 0)
            {
                if (IsPlayerWinner)
                {
                    RoomUI.DiceUI.Restart(false);

                    _netSender.ReqCombatRoomActivityResult(msg =>
                    {
                        OnRoomActivityFinished.Invoke(msg.ResultInfo);
                    });

                    Debug.Log("Room is clear, player wins!");
                }
                else
                {
                    SetEnemiesInteraction(false);
                    RoomUI.DiceUI.Restart();
                }
            }
            else
            {
                Debug.Log("Player died, run lost");
                SetEnemiesInteraction(false);
                RoomUI.DiceUI.Restart(false);

                _heroController.StateMachineController.SetAndPlayAnimation(
                    StateMachineAnimationType.Death,
                    onCompleteAnimations: () => {
                        _netSender.ReqCombatRoomActivityResult(msg =>
                        {
                            OnRoomActivityFinished.Invoke(msg.ResultInfo);
                        });
                    });
            }
        }

        protected abstract void SetEnemiesInteraction(bool enabled);

        protected abstract override void OnClosed();
    }
}
