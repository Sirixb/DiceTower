using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace DiceTowerNew
{
    // This is the base class for combat rooms both normal enemies and boss room
    public class CombatRoomController : RoomBase<CombatRoomData>
    {
        private readonly CombatRoomUI _combatRoomUI;
        private readonly List<EnemyBase> _enemiesInRoom;
        private readonly PoolManager _poolManager;
        private readonly ClientMsgSender _sender;
        private readonly Camera _camera;

        private PlayerRunData _playerRunData;

        private Stack<PairCompare> _pairing;

        private PairCompare _currentComparison;

        public CombatRoomController(ClientMsgSender clientSender, CombatRoomUI combatRoomUI, PoolManager poolManager, Camera camera)
        {
            _sender = clientSender;
            _poolManager = poolManager;
            _camera = camera;
            _combatRoomUI = combatRoomUI;
            
            _enemiesInRoom = new List<EnemyBase>();
        }

        protected override void OnInitialized(PlayerRunData runData, CombatRoomData roomData)
        {
            _playerRunData = runData;

            _pairing = new Stack<PairCompare>();
            _currentComparison = new PairCompare();

            // TODO: the positions should be determined by the layout of the level.
            var pos = new Vector3[]
            {
                default,
                new Vector3(-53, 0, 0),
                new Vector3(53, 0, 0),
                new Vector3(0, 100, 0),
            };

            for (int i = 0; i < roomData.Enemies.Count; i++)
            {
                var enemy = _poolManager.Spawn<GoblinEnemy>(PoolType.EnemyPool, "GoblinNew", pos[i], null);

                ((IEnemyBase)enemy).Init(new GoblinEnemyData() { Life = 1, EnemyIndex = i }, OnEnemyCliked, _camera);

                // Enemies cannot be clicked before the player rolls the dices
                enemy.InteractionEnabled(false);

                _enemiesInRoom.Add(enemy);
            }

            UpdateStats();

            // Dice UI
            _combatRoomUI.DiceUI.Init(roomData.Enemies.Count, _poolManager, OnPlayerDieClick);
            _combatRoomUI.DiceUI.OnRollDice = OnRollDice;
        }

        private void OnRollDice()
        {
            // :Testing delete-----------------------
            _playerRunData.Equipment.SetEquipment(BodyPart.Head, EquipmentType.PoisonusHelmet, 0);

            // req server to roll the dices
            _sender.ReqDiceRoll(_enemiesInRoom.Count(x => x.Data.IsAlive), _playerRunData.Equipment, S2C_OnDicesRolled);
        }

        private void OnPlayerDieClick(DiePairInfo dieInfo)
        {
            _currentComparison.PlayerValue = dieInfo.Value;
            _currentComparison.PlayerDieIndex = dieInfo.Index;

            CheckComparison();

            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void OnEnemyCliked(EnemyBase enemy)
        {
            var goblinData = enemy.Data as GoblinEnemyData;

            _currentComparison.EnemyValue = goblinData.CurrentThreshold;
            _currentComparison.EnemyIndex = goblinData.EnemyIndex;
            _currentComparison.CompType = ComparisonType.Threshold;


            CheckComparison();
            // Add to the pair list and if the pair is completed lock the buttons
        }

        private void CheckComparison()
        {
            if (_currentComparison.IsValid)
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerValue + " vs, E:" + _currentComparison.EnemyValue);
                _pairing.Push(_currentComparison);

                // Block Enemy Button
                _enemiesInRoom[_currentComparison.EnemyIndex].InteractionEnabled(false);
                _combatRoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                _currentComparison = new PairCompare();
            }

            if (_pairing.Count == _enemiesInRoom.Count(x => x.isActiveAndEnabled))
            {
                _sender.ReqComparePairs(_pairing.ToArray(), S2C_OnPairingCompleted);

                _currentComparison = new PairCompare();

                _pairing.Clear();
            }
        }

        private void S2C_OnDicesRolled(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqDiceRoll;

            if (res.Success == ErrorCode.Success)
            {
                _combatRoomUI.DiceUI.ShowDice(res.Dice);

                // Enable enemies interaction, so the dices can be paired.
                SetEnemiesInteraction(true);
            }
        }

        private void S2C_OnPairingCompleted(S2C_ResponseBase msg)
        {
            var res = msg as S2C_ReqPairsComparison;

            if (res.Success == ErrorCode.Success)
            {
                for (int i = 0; i < res.Results.Length; i++)
                {
                    var comparisonResult = res.Results[i];

                    var diff = comparisonResult.Difference;

                    var enemy = _enemiesInRoom[comparisonResult.EnemyIndex];

                    if (comparisonResult.IsWin)
                    {
                        enemy.gameObject.SetActive(false);
                        enemy.Data.IsAlive = false;

                        // Bet system.
                        // TODO: Give player the coins he won

                        Debug.Log("Win: " + diff);
                    }
                    else
                    {
                        enemy.InteractionEnabled(true);

                        _playerRunData.Life = Mathf.Clamp(_playerRunData.Life - diff, 0, Consts.MaxPlayerLife);

                        UpdateStats();

                        Debug.Log("Loss: " + diff);
                    }
                }

                if (_playerRunData.Life > 0)
                {
                    // RPH: This checks if the room is clear (no enemies left)
                    if (_enemiesInRoom.All(x => !x.Data.IsAlive))
                    {
                        _combatRoomUI.DiceUI.Restart(false);

                        OnRoomActivityFinish.Invoke(new CombatRoomActivityResult()
                        {
                            IsPlayerWin = true,
                            TotalCoins = _playerRunData.Coins,
                            TotalLife = _playerRunData.Life
                        });
                        Debug.Log("Room is clear, player wins!");
                    }
                    else
                    {
                        SetEnemiesInteraction(false);

                        _combatRoomUI.DiceUI.Restart();
                    }
                }
                else
                {
                    Debug.Log("Player died, run lost");

                    SetEnemiesInteraction(false);
                    _combatRoomUI.DiceUI.Restart(false);

                    OnRoomActivityFinish.Invoke(new CombatRoomActivityResult()
                    {
                        IsPlayerWin = false,
                        TotalCoins = _playerRunData.Coins,
                        TotalLife = _playerRunData.Life
                    });
                }
            }
            else
            {
                Debug.LogError("Pair comparison error");
            }
        }

        private void UpdateStats()
        {
            _combatRoomUI.StatsUI.SetCoinsValue(_playerRunData.Coins);
            _combatRoomUI.StatsUI.SetLifeValue(_playerRunData.Life);
        }

        private void SetEnemiesInteraction(bool enabled)
        {
            for (int i = 0; i < _enemiesInRoom.Count; i++)
            {
                _enemiesInRoom[i].InteractionEnabled(enabled);
            }
        }
        public override void Update()
        {

        }

        public override void OnClosed()
        {

        }
    }
}
