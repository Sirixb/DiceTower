using DiceTower;
using DiceTowerNew.Analytics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        protected GameAssetsManager _assetManager;
        protected HumanEnemy _enemy;
        private PVPPlayerDecision _playerDecision;
        private PVPStealResultType _stealResult;

        protected override List<IEnemyBase> Enemies => new List<IEnemyBase>() { _enemy };

        public PVPRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager, EventsNotifier eventsNotifier) : base(clientSender, camera, assetManager, eventsNotifier)
        {
            _assetManager = assetManager;
            _enemy = null;
            _playerDecision = PVPPlayerDecision.None;
            _stealResult = PVPStealResultType.None;

            EventsNotifier.CreateEvent(this, GameEvent.OnEnterPVPRoom);
            EventsNotifier.CreateEvent(this, GameEvent.OnPVpPlayerIntentions);
            EventsNotifier.CreateEvent(this, GameEvent.OnStealResult);
            EventsNotifier.CreateEvent(this, GameEvent.OnCombatWin);

            RoomMusic = Consts.IDs.Audio.MusicClip.M_Combat;
        }

        protected override async void OnInitialized(PlayerRunData runData, PVPRoomData roomData)
        {
            base.OnInitialized(runData, roomData);

            RoomUI.Initialize(_netSender, _assetsManager);

            EventsNotifier.CreateEvent(this, GameEvent.OnCombatWin);

            // Yield necessary to wait monobehaviour Start functions complete their calls
            await Task.Yield();
            await Task.Delay(500);

            await EventsNotifier.OnTriggerEvent(this, GameEvent.OnEnterPVPRoom);

            // Show the necemesis popUp and subscribe events to the buttons of the popUp
            RoomUI.ShowNemesisPopUp(
                roomData.NemesisData,
                runData.Bet,
                _assetManager,
                decision =>
                {
                    OnDeterminePlayerIntentions(decision, runData, roomData);
                });

        }

        private async void OnDeterminePlayerIntentions(PVPPlayerDecision decision, PlayerRunData runData, PVPRoomData roomData)
        {
            await EventsNotifier.OnTriggerEvent(this, GameEvent.OnPVpPlayerIntentions, decision);

            _netSender.ReqPVPPlayerDecision(
                decision,
                async request =>
                {
                    if (request.Success is ErrorCode.Success)
                    {
                        _playerDecision = decision;

                        switch (decision)
                        {
                            case PVPPlayerDecision.Steal:
                                RoomUI.DiceUI.SetActiveRollDiceButton(true);
                                RoomUI.DiceUI.InteractableRollDiceButton(true);
                                break;

                            case PVPPlayerDecision.Fight:
                                await CreateNemesis(roomData.NemesisData);

                                ActiveBetOption(runData);
                                break;

                            case PVPPlayerDecision.None:
                            default:
                                Debug.LogWarning($"<color=red>The player decision was not expected (\"{decision}\"), it's important select if the player will (\"{PVPPlayerDecision.Fight}\") or if he will (\"{PVPPlayerDecision.Steal}\")</color>");
                                return;
                        }
                    }
                });
        }

        protected override void OnRollDice()
        {
            AudioManager.PlaySound(Consts.IDs.Audio.UIClip.UI_Combat_RollButton);
            switch (_playerDecision)
            {
                case PVPPlayerDecision.Steal:
                    // Check if the player can steal to the enemy without having the die result yet
                    if (_stealResult is PVPStealResultType.None)
                    {
                        // Request to server to roll one die to determine if the player can steal to the enemy or if its intentions will failure
                        _netSender.ReqPVPStealRollDie(S2C_ReqPVPStealDieRollReceive);
                    }

                    // If the player fail to steal to the enemy, he will fight against him
                    else if (_stealResult is PVPStealResultType.FailAndFight)
                    {
                        // Request to server to roll the dices according the enemy dice number
                        base.OnRollDice();
                    }

                    break;

                case PVPPlayerDecision.Fight:
                    // Request to server to roll the dices according the enemy dice number
                    base.OnRollDice();
                    break;

                case PVPPlayerDecision.None:
                default:
                    break;
            }

        }

        private async void S2C_ReqPVPStealDieRollReceive(S2C_ReqPVPStealRollDie msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                _stealResult = msg.StealResultType;

                RoomUI.DiceUI.SpawnDices(1, false);
                await Task.Yield();

                await RoomUI.DiceUI.ShowDice(
                    new Equipment3D[]
                    {
                        new Equipment3D()
                        {
                            Faces = msg.Equipment.Dices,
                            EquipmentType = msg.Equipment.EquipmentType,
                            RandomFacePosition = msg.DieValue-1,
                            Effect = msg.Equipment.Effect
                        }
                    }
                    //,
                    //new (Die, Effect)[]
                    //{
                    //	(new Die() { DieValue = msg.DieValue, IsCritic = false },
                    //	Effect.None)
                    //}
                    , false);

                await Task.Delay((int)(Consts.WaitToShowStealDie * 1000));
                RoomUI.DiceUI.Restart(false);
                RoomUI.DiceUI.CleanDice();

                switch (msg.StealResultType)
                {
                    case PVPStealResultType.NemesisStolen:
                        await EventsNotifier.OnTriggerEvent(this, GameEvent.OnStealResult, msg.StealResultType);

                        var auxQuantity = msg.AmountStolen;
                        var auxStartKeyBalance = msg.RunData.RoomStartingCoins;

                        await EventsNotifier.OnTriggerEvent(this, GameEvent.OnCombatWin, msg.StealResultType);

                        // Send the analytics
                        PlayfabAnalytics._instance.UpdateCommodity(
                            CommodityID.Coin,
                            TransactionType.Receive,
                            auxQuantity,
                            ("room_npc_steal", "Coins stealed from NPC"),
                            startBalance: auxStartKeyBalance);

                        CheckRoomActivityStatus();
                        break;

                    case PVPStealResultType.FailAndScape:
                        RoomUI.ShowNotStealAndScapePopUp();
                        await Task.Delay((int)(Consts.WaitToShowStealFailButEscape * 1000));

                        await EventsNotifier.OnTriggerEvent(this, GameEvent.OnStealResult, msg.StealResultType);

                        CheckRoomActivityStatus();
                        break;

                    case PVPStealResultType.FailAndFight:
                        UpdateStats(msg.RunData.Life, "Stealing enemy");

                        AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Combat_IncreasedDifficulty);

                        RoomUI.ShowCaughtPopUp();
                        await Task.Delay((int)(Consts.WaitToShowStealcaught * 1000));

                        await EventsNotifier.OnTriggerEvent(this, GameEvent.OnStealResult, msg.StealResultType);

                        RoomUI.DiceUI.SetActiveRollDiceButton(true);
                        RoomUI.DiceUI.InteractableRollDiceButton(true);
                        await CreateNemesis(msg.NemesisData, true);

                        break;

                    case PVPStealResultType.None:
                        break;
                }
            }
        }


        protected override async void S2C_ReqDiceRollReceive(S2C_ReqDiceRoll msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                if (!msg.IsFirstRoll)
                {
                    await InstantiateEnemyDice(msg.Enemies);
                }

                base.S2C_ReqDiceRollReceive(msg);
            }
        }

        protected override void OnBetAccept(bool accepted)
        {
            base.OnBetAccept(accepted);

            Debug.Log("Accept: " + accepted);
            _netSender.ReqPVPDoubleBet(accepted, S2C_ReqDoubleBet);
        }

        private async Task CreateNemesis(HumanEnemyData humanEnemyData, bool isRollButtonInteractable = false)
        {
            _enemy.UpdateData(humanEnemyData);

            RoomUI.DiceUI.SpawnDices(humanEnemyData.GetDiceAndThresholdBaseCount(), isRollButtonInteractable);
            _enemy.EnemyUIControl.Configure(_enemy, PoolManager, OnEnemyDieCliked);
            //_enemy.EnemyUIControl.SpawnNemesisDice();
            await InstantiateEnemyDice(new EnemyBaseData[] { humanEnemyData });

            _enemy.InteractionEnabled(false);

            _enemy.OnBetIncreased();
            RoomUI.SetNemesisLifeValue(_enemy.EnemyData.Life, _enemy.EnemyData.Life);
        }

        protected override void InstanceEnemy(PVPRoomData roomData)
        {
            _enemy = RoomUI.InstantiateEnemy(roomData);
            if (_enemy is null)
            {
                Debug.LogWarning("<color=red>Enemy asset reference that you tried to instantiate is null</color>");
                return;
            }

            ((IEnemyBase)_enemy).Init(roomData.NemesisData, OnEnemyDieCliked, _camera, PoolManager);

            // Enemies cannot be clicked before the player rolls the dices
            _enemy.InteractionEnabled(false);
        }

        protected override async void CheckPairsComparison()
        {
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                //_enemy.InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex ,false);
                //RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                await CheckAndDisplacePlayerDice();
            }

            if (_pairing.Count == RoomData.CurrentDiceCount)
            {
                _netSender.ReqComparePairs(S2C_ReqPairsComparisonReceive, _pairing.ToArray());

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        protected override void SetEnemiesInteraction(bool enabled)
        {
            _enemy.InteractionEnabled(enabled);
        }

        protected override async void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg)
        {
            if (msg.Success == ErrorCode.Success)
            {
                var newEnemyData = msg.Enemies?.FirstOrDefault();
                AudioManager.PlaySound(Consts.IDs.Audio.UIClip.Combat_IncreasedDifficulty);
                if (msg.Bet.IsBetDoubled && newEnemyData is HumanEnemyData)
                {
                    await CreateNemesis(newEnemyData as HumanEnemyData, true);
                }
                else
                {
                    RoomUI.DiceUI.SetActiveRollDiceButton(true);
                    RoomUI.DiceUI.InteractableRollDiceButton(true);
                }
                base.S2C_ReqDoubleBet(msg);
            }
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res)
        {

            // Update the local enemy data according the received data
            _enemy.UpdateData(res.EnemiesDiceAntThreshold[0] as HumanEnemyData);

            #region No-intuition implementation. This implementation is used because intuition is not implemented yet.
            //var diceEnemies = res.EnemiesDiceAntThreshold.Select(x => x as IDiceEnemyData).ToArray();
            //RoomUI.RevealEnemiesDice(new IEnemyBase[] { _enemy }, diceEnemies);
            #endregion No-intuition implementation.

            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult()
            {
                // Wait until the player could see the pairing dice
                yield return new WaitForSeconds(1f);

                _playerHealth = 0;

                // Get the sound start life to less battle values since it
                _netSender.ReqPlayerRunData(msg =>
                {
                    _playerHealth = msg.RunData.RoundStartLife;
                });

                for (int i = 0; i < res.Results.Length; i++)
                {
                    var comparisonResult = res.Results[i];
                    //var playerDie = RoomUI.DiceUI.GetDieUI(comparisonResult.PairCompare.PlayerDieIndex);
                    //var enemyDie = _enemy.EnemyUIControl.GetDie3D(comparisonResult.PairCompare.EnemyDiceAndThresholdIndex);

                    Debug.Log(GetComparisonLog(comparisonResult));

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
					{
                        RoomUI.SetEnemyDamageFeedback(_enemy, comparisonResult.EnemyLifePairing.EndLife,
                                $"{(comparisonResult.EnemyLifePairing.LifeOnCompare == 0 ? "-1" : $"-{comparisonResult.EnemyLifePairing.LifeOnCompare}")}");
                    }
					else // If not, show the hero damage feedback
					{
						RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.PlayerLifePairing.LifeOnCompare}");
					}

                    yield return ShowEnemyPairing(_enemy, comparisonResult);

                    // If someone died in this turn, check who is an break the loop
                    if (comparisonResult.PairCompare.IsSomeoneDead && (!_enemy.EnemyData.IsAlive || res.PlayerLife <= 0))
                    {
                        break;
                    }
                }

                // Once the attacks end, restart some enemy values
                _diceUIPairing.Clear();

                ActiveAliveEnemy(_enemy);

                _netSender.ReqPlayerRunData(msg =>
                {
                    CheckRoomActivityStatus();
                });
            }
        }

        protected override void CheckRoomActivityStatus()
        {
            base.CheckRoomActivityStatus();
            //RoomUI.HideEnemiesDice(new IEnemyBase[] { _enemy }, new IDiceEnemyData[] { _enemy.EnemyData });

            _netSender.ReqPVPCombatRoomActivityResult(msg =>
            {
                OnGetCombatRoomActivityRequest(msg);
            });
        }

        protected override void OnClosed()
        {
            GameObject.Destroy(_enemy.gameObject);
            _playerDecision = PVPPlayerDecision.None;
            _stealResult = PVPStealResultType.None;
            Debug.Log("Closing PVP room");

            EventsNotifier.DeleteEvent(this, GameEvent.OnCombatWin);

        }
    }
}
