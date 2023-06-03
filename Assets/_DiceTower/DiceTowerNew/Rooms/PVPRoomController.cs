using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace DiceTowerNew
{
    public class PVPRoomController : CombatControllerBase<PVPRoomData, PVPRoomUI>
    {
        protected GameAssetsManager _assetManager;
        protected HumanEnemy _enemy;

        public PVPRoomController(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetManager) : base(clientSender, camera, assetManager)
        {
            _assetManager= assetManager;
            _enemy = null;
        }

        protected override async void OnInitialized(PlayerRunData runData, PVPRoomData roomData) 
        {
            base.OnInitialized(runData, roomData);

            // Yield necessary to wait monobehaviour Start functions complete their calls
            await Task.Yield();
            RoomUI.ShowNemesisPopUp(roomData.PVPPlayerData, runData.Bet, _assetManager, () => ShowBetPopUp(runData), null);
        }

        protected override void OnBetAccept(bool accepted)
        {
            Debug.Log("Accept: " + accepted);
            _netSender.ReqPVPDoubleBet(accepted, S2C_ReqDoubleBet);
        }

        protected override void InstanceEnemy(PVPRoomData roomData) 
        {
            _enemy = RoomUI.InstantiateEnemy(roomData);
            if (_enemy is null) 
            {
                Debug.LogWarning("<color=red>Enemy asset reference that you tried to instantiate is null</color>");
                return;
            }
            
            ((IEnemyBase)_enemy).Init(roomData.PVPPlayerData, OnEnemyDieCliked, _camera, PoolManager);

            // Enemies cannot be clicked before the player rolls the dices
            _enemy.InteractionEnabled(false);
        }

        protected override void CheckPairsComparison() 
        {
            if (_currentComparison.IsValid) 
            {
                // When a comparison is finished move the stack.
                Debug.Log("P: " + _currentComparison.PlayerDieValue + " vs, E:" + _currentComparison.EnemyDiceAndThresholdValue);
                _pairing.Push(_currentComparison);

                // Block dice Buttons
                _enemy.InteractionEnabled(_currentComparison.EnemyDiceAndThresholdIndex ,false);
                RoomUI.DiceUI.DieInteraction(_currentComparison.PlayerDieIndex, false);

                CheckAndDisplacePlayerDice();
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

        protected override void S2C_ReqDoubleBet(S2C_ReqDoubleBet msg) 
        {
            if (msg.Success == ErrorCode.Success) 
            {
                if (msg.Bet.IsBetDoubled) 
                {
                    var newEnemyData = msg.Enemies.FirstOrDefault();

                    _enemy.UpdateData(newEnemyData);

                    RoomUI.DiceUI.SpawnDices(newEnemyData.GetDiceAndThresholdBaseCount());
                    _enemy.EnemyUIControl.Configure(_enemy, PoolManager, OnEnemyDieCliked);
                    _enemy.InteractionEnabled(false);

                    _enemy.OnBetIncreased();
                }

                RoomUI.SetNemesisLifeValue(_enemy.EnemyData.Life, _enemy.EnemyData.StartingLife);
                base.S2C_ReqDoubleBet(msg);
            }
        }

        protected override void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res) 
        {
            var diceEnemies = res.EnemiesDiceAntThreshold.Select(x => x as IDiceEnemyData).ToArray();

            // Update the local enemy data according the received data
            _enemy.UpdateData(res.EnemiesDiceAntThreshold[0] as HumanEnemyData); 
            RoomUI.RevealEnemiesDice(new IEnemyBase[] { _enemy }, diceEnemies);
            RoomUI.StartCoroutine(ShowResult());

            IEnumerator ShowResult() {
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
                    var enemyHealth = comparisonResult.EnemyStartingLife;

                    var playerDie = RoomUI.DiceUI.GetDieUI(comparisonResult.PairCompare.PlayerDieIndex);
                    var enemyDie = _enemy.EnemyUIControl.GetDieUI(comparisonResult.PairCompare.EnemyDiceAndThresholdIndex);

                    // If the Hero won the match, kill the enemy and show its damage feedback
                    if (comparisonResult.IsWin)
                    {
                        enemyHealth -= comparisonResult.EnemyLifeOnCompare;
                        RoomUI.SetEnemyDamageFeedback(_enemy, enemyHealth, $"-{comparisonResult.EnemyLifeOnCompare}");
                    }
                    else // If not, show the hero damage feedback
                    {
                        RoomUI.SetPlayerDamageFeedback(_heroController, $"-{comparisonResult.PlayerLifeOnCompare}");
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
                    CheckRoomActivityStatus(msg.RunData);
                });
            }
        }

        protected override void CheckRoomActivityStatus(PlayerRunData runData)
        {
            base.CheckRoomActivityStatus(runData);
            RoomUI.HideEnemiesDice(new IEnemyBase[] { _enemy }, new IDiceEnemyData[] { _enemy.EnemyData });
        }

        protected override void OnClosed() 
        {
            GameObject.Destroy(_enemy.gameObject);

            Debug.Log("Closing PVP room");
        }
    }
}
