using DiceTower;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
		//protected Dictionary<PairCompare, (PlayerDieUI playerDie, EnemyDieUI enemyDie)> _diceUIPairing;
		protected Dictionary<PairCompare, (Dice3D playerDie, Dice3D enemyDie)> _diceUIPairing;
		protected int _playerHealth;

		protected abstract List<IEnemyBase> Enemies { get; }
		protected bool IsAbleToNextPairing { get; private set; }


        //protected PlayerDieUI SelectedPlayerDie { get; private set; }
		//protected EnemyDieUI SelectedEnemyDie { get; private set; }
        protected Dice3D SelectedPlayerDie { get; private set; }
		protected Dice3D SelectedEnemyDie { get; private set; }
        protected EventsNotifier EventsNotifier { get; private set; }

		// If another room needs any of these please abstract.
		public CombatControllerBase(ClientMsgSender clientSender, Camera camera, GameAssetsManager assetsManager, EventsNotifier eventsNotifier)
		{
			_pairing = new Stack<PairCompare>();
			_diceUIPairing = new();
			_netSender = clientSender;
			_camera = camera;
			_assetsManager = assetsManager;

			EventsNotifier = eventsNotifier;

			EventsNotifier.CreateEvent(this, GameEvent.OnPlayerDiceThrown);
			EventsNotifier.CreateEvent(this, GameEvent.OnDicePairingEnd);
			EventsNotifier.CreateEvent(this, GameEvent.OnCombatWin);
			EventsNotifier.CreateEvent(this, GameEvent.OnDoubleBet);
        }

		protected override void OnInitialized(PlayerRunData runData, Data roomData)
		{
            RoomUI.CombatActivityResultUIControl.Init(_netSender, _assetsManager);
			_pairing.Clear();
			_diceUIPairing.Clear();
			_currentComparison = new PairCompare();

			RoomUI.DiceUI.SetActiveRollDiceButton(false);
            RoomUI.DiceUI.InteractableRollDiceButton(false);
            SetCanvasInteractable(false);

            RoomUI.RegisterPoolManager(PoolManager);
			_heroController = RoomUI.InstantiateHero(runData);
			InstanceEnemy(roomData);

            UpdateStats(runData.Life, "Coin purse", runData.RoomStartingCoins, runData.RoomStartingLife);

            // Dice UI
            //RoomUI.DiceUI.Init(roomData.StartingDiceCount, PoolManager, CanvasRoom, OnPlayerDieClicked);
            RoomUI.DiceUI.Init(roomData.StartingDiceCount, PoolManager, CanvasRoom, OnPlayerDieClicked);
            RoomUI.DiceUI.OnRollDice = OnRollDice;
            _isBetAcepted = false;

            SetCanvasInteractable(true);
        }

		protected void ActiveBetOption(PlayerRunData runData)
		{
			if (runData.Bet is not null)
			{
				RoomUI.SubscribeBetAction(OnBetAccept);

				// Show the bet pop up only if the room is showing pop ups
				if (RoomUI.IsShowingDoublePopUps)
				{ 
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
                    RoomUI.DiceUI.SetActiveRollDiceButton(true);
                    RoomUI.DiceUI.InteractableRollDiceButton(true);
					RoomUI.SetActiveBetSlider(true);
                }
            }
			else
			{
				Debug.LogWarning($"<color=red>Couldn't configure bet ui control because bet data is null</color>");
			}
		}

		private bool _isBetAcepted = false;

		protected virtual async void OnBetAccept(bool accepted)
		{
			_isBetAcepted = accepted;

			EventsNotifier.OnTriggerEvent(this, GameEvent.OnDoubleBet);

            RoomUI.DiceUI.SetActiveRollDiceButton(true);
            RoomUI.DiceUI.InteractableRollDiceButton(true);
        }

        protected abstract void InstanceEnemy(Data roomData);

		protected async Task InstantiateEnemyDice(EnemyBaseData[] enemiesBaseDAta)
		{
			var enemyCompendium = enemiesBaseDAta
				?.Where(x => x.IsAlive && Enemies.Any(y => y.EnemyData.EnemyIndex == x.EnemyIndex))
				?.Select(x => x as IDiceEnemyData)
				?.Select(x => (
					Key: Enemies.FirstOrDefault(y => y.EnemyData.EnemyIndex == (x as EnemyBaseData).EnemyIndex), 
					Value: x.EquipmentsToUse?.ToArray()))
				?.ToDictionary(x => x.Key, x => x.Value);
            
			var enemiesDice3DInstances = await RoomUI.RollEnemyDice3D(enemyCompendium);

            // Iterate for each enemy and register the dice that correspond to him
            foreach (var item in enemiesDice3DInstances)
            {
                var enemy = Enemies.FirstOrDefault(x => x.EnemyData.EnemyIndex == item.Key.EnemyData.EnemyIndex);
                enemy?.EnemyUIControl.RegisterDice3D(item.Value);
            }
        }

        protected void UpdateStats(int playerLife, string coinText, int? totalCoins = null, int? initialLife = null)
		{
			RoomUI.StatsUI.SetCoinsValue(coinText, totalCoins);
			RoomUI.StatsUI.SetLifeValue(playerLife, initialLife);
		}

        protected virtual void OnRollDice()
        {
            SetCanvasInteractable(false);
			RoomUI.SetActiveBetSlider(false);
            _diceUIPairing.Clear();	

            // req server to roll the dices
            _netSender.ReqDiceRoll(RoomData.CurrentDiceCount, S2C_ReqDiceRollReceive);
		}

        #region UI Click Events
        //      protected void OnPlayerDieClicked(PlayerDieUI playerDie, DiePairInfo dieInfo)
        //{
        //	SelectedPlayerDie = playerDie;

        //	_currentComparison.PlayerDieIndex = dieInfo.Index;
        //	_currentComparison.PlayerDieValue = dieInfo.Value ?? 0;

        //	// Add to the pair list and if the pair is completed lock the buttons
        //	CheckPairsComparison();
        //}

        //protected virtual void OnEnemyDieCliked(EnemyDieUI enemyDie, int enemyIndex, DiePairInfo dieInfo)
        //{
        //	SelectedEnemyDie = enemyDie;

        //	_currentComparison.EnemyIndex = enemyIndex;
        //	_currentComparison.EnemyDiceAndThresholdIndex = dieInfo.Index;
        //	_currentComparison.EnemyDiceAndThresholdValue = dieInfo.Value ?? 0;

        //	CheckPairsComparison();
        //}
        #endregion UI Click Events

        #region 3D World Click Events
        protected void OnPlayerDieClicked(Dice3D playerDie, DiePairInfo dieInfo)
		{
			SelectedPlayerDie = playerDie;

			_currentComparison.PlayerDieIndex = dieInfo.Index;
			_currentComparison.PlayerDieValue = dieInfo.Value ?? 0;

			// Add to the pair list and if the pair is completed lock the buttons
			CheckPairsComparison();
		}

		protected virtual void OnEnemyDieCliked(Dice3D enemyDie, int enemyIndex, DiePairInfo dieInfo)
		{
			SelectedEnemyDie = enemyDie;

			_currentComparison.EnemyIndex = enemyIndex;
			_currentComparison.EnemyDiceAndThresholdIndex = dieInfo.Index;
			_currentComparison.EnemyDiceAndThresholdValue = dieInfo.Value ?? 0;

			CheckPairsComparison();
		}
		#endregion 3D World Click Events

		protected abstract void CheckPairsComparison();

		protected virtual async Task CheckAndDisplacePlayerDice()
		{
			// Check if dice are properly determined; if so, mark them as paired and register their pair in each die
			if (SelectedPlayerDie is not null && SelectedEnemyDie is not null)
			{
				// Register pair dieUI
				_diceUIPairing.Add(_currentComparison, (SelectedPlayerDie, SelectedEnemyDie));
				
                await RoomUI.StoreDiceInLayout(SelectedPlayerDie.DieIndex);

                // Move PlayerDie to EnemyDie
                //SelectedPlayerDie?.MoveTo(SelectedEnemyDie);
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
            }
        }

		public (Die,Effect)[] MergeUIDie((Die, Effect)[] dieCopy, int firstDieIndex, int secondDieIndex)
        {
            dieCopy[firstDieIndex].Item1.DieValue += dieCopy[secondDieIndex].Item1.DieValue;
            List<(Die, Effect)> dieList = dieCopy.ToList();
            dieList.RemoveAt(secondDieIndex);
            return dieList.ToArray();
        }

		protected virtual async void S2C_ReqDiceRollReceive(S2C_ReqDiceRoll msg)
		{
			if (msg.Success == ErrorCode.Success)
			{
				var diceInfo = msg.DicesInfo;

				#region No-intuition implementation. This implementation is used because intuition is not implemented yet.
				// Update the enemy data with the new values
				foreach (var enemy in Enemies)
				{
					var enemyData = msg.Enemies.FirstOrDefault(x => x.EnemyIndex == enemy.EnemyData.EnemyIndex);
					enemy.UpdateData(enemyData);
				}

				// Get enemies that use dice and update their values on UI
				var diceEnemies = msg.Enemies
					?.Where(x => x is not null and { IsAlive: true })
					?.Select(x => x as IDiceEnemyData)
					?.Where(x => x is not null)
					?.ToArray();

				RoomUI.RevealEnemiesDice(Enemies.ToArray(), diceEnemies);
				#endregion No-intuition implementation

				await RoomUI.DiceUI.ShowDice(msg.DicesInfo);

				Debug.Log("Dice full roll");

				EventsNotifier.OnTriggerEvent(this, GameEvent.OnPlayerDiceThrown);

                (Die, Effect)[] originalDice = msg.Dice;
                if (Enemies?.Count > 0)
                {
					if (Consts.IsAutobattleOn && Enemies[0].EnemyData as OrcEnemyData != null && Enemies[0].EnemyData.IsAlive)
					{
						(Die, Effect)[] diePriorityOrder = originalDice;
						diePriorityOrder = diePriorityOrder.OrderByDescending(x => x.Item1.DieValue).ToArray();

						var enemyDiceAndThresholds = Enemies
								?.Where(x => x.EnemyData.IsAlive)
								?.Where(x => x.EnemyData is IDiceAndThresholdBaseEnemyData)
								?.SelectMany(x => (x.EnemyData as IDiceAndThresholdBaseEnemyData).EnemyDiceAndThresholds
									?.Select(y => (Enemy: x, DieAndThreshold: y))
									?.ToArray())
								?.OrderByDescending(x => x.DieAndThreshold.CurrentValue)
								?.ToList();

						int firstIndex = 0, secondIndex = 1;

						if (diePriorityOrder.Length > 3)
						{
							if (diePriorityOrder[2].Item1.DieValue + diePriorityOrder[1].Item1.DieValue > enemyDiceAndThresholds[2].DieAndThreshold.CurrentValue)
							{
								firstIndex = 1;
								secondIndex = 2;
							}
							else if (diePriorityOrder[1].Item1.DieValue + diePriorityOrder[0].Item1.DieValue > enemyDiceAndThresholds[2].DieAndThreshold.CurrentValue)
							{
								firstIndex = 0;
								secondIndex = 1;
							}
							else
							{
								firstIndex = 2;
								secondIndex = 3;
							}
						}
						else if (diePriorityOrder.Length > 2)
						{
							if (diePriorityOrder[1].Item1.DieValue + diePriorityOrder[0].Item1.DieValue > enemyDiceAndThresholds[2].DieAndThreshold.CurrentValue)
							{
								firstIndex = 0;
								secondIndex = 1;
							}
							else
							{
								firstIndex = 2;
								secondIndex = 3;
							}
						}
						//1
						firstIndex = originalDice.ToList().IndexOf(diePriorityOrder[firstIndex]);
						//1
						secondIndex = originalDice.ToList().IndexOf(diePriorityOrder[secondIndex]);

						if (firstIndex == secondIndex)
							secondIndex += 1;

						(Die, Effect)[] dieCopy = MergeUIDie(msg.Dice, firstIndex, secondIndex);
						msg.Dice = dieCopy;
						_netSender.MergeDices(firstIndex, secondIndex);
					}
				}
				////List<EquipmentFace> Equipments = new List<EquipmentFace>();
				////Equipments.Add(new EquipmentFace()
				////{
				////    EquipmentType = diceInfo[0].EquipmentType,
				////    Dices = diceInfo[0].Dices,
				////    RandomFacePosition = diceInfo[0].RandomFacePosition,
				////    FaceValue = new Die() { DieValue = diceInfo[0].FaceValue.DieValue + diceInfo[1].FaceValue.DieValue},
				////});
				////for (int i = 2; i < diceInfo.Length ; i++)
				////{
				////    Equipments.Add(diceInfo[i]);
				////}
				////diceInfo = Equipments.ToArray();

				//await RoomUI.DiceUI.ShowDice(msg.Dice, diceInfo/*, originalDice*/);

				// Wait a little bit to enable the roll button (this tiem is used to show properly the dices)
				await Task.Delay((int)(Consts.WaitToAbleEnemyInteract * 1000));

                // Enable enemies interaction, so the dices can be paired (only if auto battle is off or auto thrown dice is off)
                SetEnemiesInteraction(!Consts.IsAutobattleOn || !Consts.IsAutoThrownDiceOn);

                TryAutoPlayCombat(AutoCombatState.ToAsignDice, msg.WeaknessAdventageValue);
            }
        }

		protected abstract void S2C_ReqPairsComparisonReceive(S2C_ReqPairsComparison res);


		/// <summary>Avoid that next animation starts before the previous one ends</summary>
		/// <param name="isAbleToNextPairing"></param>
		protected void SetEnemyAbleToInteract(bool isAbleToNextPairing)
		{
			IsAbleToNextPairing = isAbleToNextPairing;
		}

        protected IEnumerator ShowEnemyPairing(IEnemyBase enemy, PairCompareResult comparisonResult)
        {
			// BLock the possibility to start a new pairing until the current one ends
			SetEnemyAbleToInteract(false);

			// Show the comparison between player and enemy dice
			yield return ShowPairingFeedback(enemy, comparisonResult);
			ReqToUpdateStats(comparisonResult);

			yield return new WaitForSeconds(1.75f);
			yield return new WaitUntil(() => IsAbleToNextPairing);

			HidePairingFeedback(enemy);
		}

        private async Task ShowPairingFeedback(IEnemyBase enemy, PairCompareResult comparisonResult)
        {
            // Set characters outline according if hero won or not
            RoomUI.SetHeroOutline(_heroController, !comparisonResult.IsWin);
            RoomUI.SetEnemyOutline(enemy, true);

            // Show the comparison between player and enemy dice
            //RoomUI.ShowDiceFacing(comparisonResult.IsWin, comparisonResult.PairCompare);

			// Set and Play the Hero animation according if he won or not
			var anim1 = comparisonResult.IsWin ? StateMachineAnimationType.Attack : StateMachineAnimationType.GetHit;

			_heroController.StateMachineController.SetAndPlayAnimation(anim1,
				new[] { StateMachineAnimationType.Idle },
				() => SetEnemyAbleToInteract(true));

			PlaySound(_heroController, anim1);
			// Set and Play the Enemy animation according if he won or not

			if (enemy.StateMachineController)
			{
				var anim = comparisonResult.IsWin ? StateMachineAnimationType.GetHit : StateMachineAnimationType.Attack;

				PlaySound(enemy, anim);

				var routine = default(StateMachineAnimationType[]);

				if (comparisonResult.IsWin)
				{
					var isSomeoneDead = comparisonResult.PairCompare.IsSomeoneDead;
					var isEnemyDead = !enemy.EnemyData.IsAlive;

					if (isSomeoneDead && isEnemyDead)
					{
						routine = new[] { StateMachineAnimationType.Death };

						PlaySound(enemy, StateMachineAnimationType.Death);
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

				enemy.StateMachineController.SetAndPlayAnimation(anim, routine);
			}

            await RoomUI.ShowDice3DFacing(comparisonResult.IsWin, comparisonResult.PairCompare);
			SetEnemyAbleToInteract(true);
            EventsNotifier.OnTriggerEvent(this, GameEvent.OnDicePairingEnd);


			if (!_isBetAcepted)
			{
                RoomUI.SetActiveBetSlider(true);
            }
        }

        protected void PlaySound(ICombatActor actor, StateMachineAnimationType anim)
		{
			var sounds = default(string[]);

			if (anim == StateMachineAnimationType.GetHit)
			{
				sounds = actor.CombatActorSounds.GetHitSounds;
			}
			else if (anim == StateMachineAnimationType.Attack)
			{
				sounds = actor.CombatActorSounds.AttackSounds;
			}
			else if (anim == StateMachineAnimationType.Death)
			{
				sounds = actor.CombatActorSounds.DeathSounds;
			}

			if(sounds != null)
			{
				AudioManager.PlayRandomSound(sounds);
			}
		}

		private void HidePairingFeedback(IEnemyBase enemy)
		{
			// Hide the comparison between player and enemy dice
			RoomUI.HideDiceFacing();

			// Remove characters outline
			RoomUI.SetHeroOutline(_heroController, false);
			RoomUI.SetEnemyOutline(enemy, false);
		}

        private void ReqToUpdateStats(PairCompareResult comparisonResult)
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

        /// <summary>
        /// Function that allow to autoplay the combat according if the <see cref="isAutobattleOn"/> is enabled or not"/><br></br>
        /// This will be called in two ocassions: <br></br>
        /// 1. When the player is ready to start the combat (after make the bet)<br></br>
        /// 2. And when the player obtain the dice request result
        /// </summary>
        protected void TryAutoPlayCombat(AutoCombatState autoCombatState, int? weaknessAdventageValue = null)
        {
            // If isAutobattleOn is enabled, it will start the autoplay switch case selection
            if (Consts.IsAutobattleOn)
            {
                switch (autoCombatState)
                {
                    // If autoplay is in the state to roll dice, it will roll the dice
                    case AutoCombatState.ToRollingDice:
                        // If the auto battle is enabled and the auto thrown dice is enabled, it will start the autoplay switch case selection
                        if (Consts.IsAutoThrownDiceOn)
                        { 
                            RoomUI.DiceUI._OnRollDice();
                        }
                        break;

					// If autoplay is in the state to assign dice, it will assign the player's dice to the enemy dice with a better option
					case AutoCombatState.ToAsignDice:
						// Enemies dice and thresholds dictionary sorted by its current value. The order is from the highest to the lowest
						var enemyDiceAndThresholds = Enemies
							?.Where(x => x.EnemyData.IsAlive)
							?.Where(x => x.EnemyData is IDiceAndThresholdBaseEnemyData)
							?.SelectMany(x => (x.EnemyData as IDiceAndThresholdBaseEnemyData).EnemyDiceAndThresholds
								?.Select(y => (Enemy: x, DieAndThreshold: y))
								?.ToArray())
							?.OrderByDescending(x => x.DieAndThreshold.CurrentValue)
							?.ToList();

                        // Order player dice from the lowest to the highest
                        //var playerDiceAndThresholds = RoomUI.DiceUI.Dices
                        //    ?.OrderBy(x => x.Value.dieParInfo.Value)
                        //    ?.Select(x => (Player: x.Key, DieAndThreshold: x.Value))
                        //    ?.ToList();
						
						var playerDiceAndThresholds = RoomUI.DiceUI.Dices
                            ?.OrderBy(x => x.Value.FaceValue.DieValue)
                            ?.Select(x => (Player: x.Key, DieAndThreshold: x.Value))
                            ?.ToList();

						if (enemyDiceAndThresholds is not null and { Count: > 0 }
							&& playerDiceAndThresholds is not null and { Count: > 0 })
						{
							if (!enemyDiceAndThresholds.Count.Equals(playerDiceAndThresholds.Count))
							{
								Debug.LogWarning($"<color=red>The enemy dice coutn don't match with the player dice count</color>");
							}
                            RoomUI.ClearDiceInLayout();

                            // Iterate for the minimum between the enemy dice and thresholds and the player dice and thresholds
                            // This count is calculated in each iteration to avoid use non existing iterations
                            for (int i = 0; i < Mathf.Min(enemyDiceAndThresholds.Count, playerDiceAndThresholds.Count); )
							{
								if (i >= enemyDiceAndThresholds.Count)
								{
									Debug.LogWarning("<color=red>The iteration index is over the enemy instance max count</color>");
									break;
								}

								// Set enemy dice and threshold as paired
								var enemyIteration = enemyDiceAndThresholds[i];
								var enemyIndex = enemyIteration.Enemy.EnemyData.EnemyIndex
									;
								//var enemyDieUI = enemyIteration.Enemy.EnemyUIControl.GetDieUI(enemyIteration.DieAndThreshold.DiceAndThresholdIndex) as EnemyDieUI;
								var enemyDieUI = enemyIteration.Enemy.EnemyUIControl.GetDie3D(enemyIteration.DieAndThreshold.DiceAndThresholdIndex) as Dice3D;

                                // Search the first player dice and threshold that is greater or equal than the enemy dice and threshold
                                var playerIteration = playerDiceAndThresholds.FirstOrDefault(x => x.DieAndThreshold.FaceValue.DieValue >= enemyIteration.DieAndThreshold.CurrentValue);
                                
                                // If there is no player dice and threshold that is greater or equal than the enemy dice and threshold, it will search the last player dice and threshold
                                if (playerIteration.Equals(default))
                                {
                                    // Try to get the player dice and threshold that has the same effect as the enemy dice and threshold and could win or tie in the pairing
                                    var possiblePlayerEffectAdventage = playerDiceAndThresholds
                                        ?.FirstOrDefault(x => 
                                            enemyIteration.Enemy.EnemyData.Weakness is not Effect.None
                                            && x.DieAndThreshold.Effect == enemyIteration.Enemy.EnemyData.Weakness 
                                            && (x.DieAndThreshold.FaceValue.DieValue + weaknessAdventageValue.Value) >= enemyIteration.DieAndThreshold.CurrentValue);

                                    // Set the final player dice and threshold according the possible player effect adventage
                                    playerIteration = possiblePlayerEffectAdventage.HasValue && !possiblePlayerEffectAdventage.Value.Equals(default)
                                        ? possiblePlayerEffectAdventage.Value
                                        : playerDiceAndThresholds.FirstOrDefault();
                                }

								// Remove the dice and threshold from the list when it is paired
								playerDiceAndThresholds.Remove(playerIteration);
								enemyDiceAndThresholds.Remove(enemyIteration);

                                OnEnemyDieCliked(
									enemyDieUI,
									enemyIndex,
									new DiePairInfo(
										enemyIteration.DieAndThreshold.DiceAndThresholdIndex,
										enemyIteration.DieAndThreshold.CurrentValue));

                                OnPlayerDieClicked(
									playerIteration.Player, 
									new DiePairInfo(
                                        playerIteration.DieAndThreshold.EquipmentIndex,
										playerIteration.DieAndThreshold.FaceValue.DieValue));
                            }
                        }
                        AudioManager.PlaySound(Consts.IDs.Audio.SFXClip.SFX_VFX_Combat_DiceAssign);
                        break;

					case AutoCombatState.None:
					default:
						break;
				}
			}
		}

        protected virtual void CheckRoomActivityStatus()
        {
            SetEnemiesInteraction(false);

			// In each sub-class, check if the room activity is finished calling the specific sub-class request
		}

        protected async void OnGetCombatRoomActivityRequest(S2C_ReqRoomResult msg)
        {
            if (msg.ResultInfo.ActivityResultType is not ActivityResultType.None and not ActivityResultType.InProccess)
            {
                SetCanvasInteractable(true);
                RoomUI.DiceUI.SetActiveRollDiceButton(false);
                RoomUI.DiceUI.InteractableRollDiceButton(false);

                if (msg.ResultInfo.ActivityResultType is ActivityResultType.PlayerVictory)
                {
                    Debug.Log("Room is clear, player wins!");
                    await EventsNotifier.OnTriggerEvent(this, GameEvent.OnCombatWin);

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

			// Restart the dice UI
			RoomUI.DiceUI.Restart(
				msg.ResultInfo.ActivityResultType is ActivityResultType.None or ActivityResultType.InProccess
				? !Consts.IsAutobattleOn || !Consts.IsAutoThrownDiceOn
				: false);

			RoomUI.DiceUI.CleanDice();
			RoomUI.ClearEnemyDice();


            if (msg.ResultInfo.ActivityResultType is ActivityResultType.InProccess)
            { 
                SetCanvasInteractable(!Consts.IsAutoThrownDiceOn);
                TryAutoPlayCombat(AutoCombatState.ToRollingDice);
            }
        }

        // Set the main canvas interactable or not
        private void SetCanvasInteractable(bool isInteractable)
        {
            RoomUI.SetCanvasInteractable(isInteractable);
        }

        protected abstract void SetEnemiesInteraction(bool enabled);

        protected string GetComparisonLog(PairCompareResult pairCompareResult)
        {
             return $"Comparison Result: {(pairCompareResult.IsWin ? "<color=blue>Win</color>" : "<color=red>Lose</color>")}" +
                    $"\n\n<color=cyan>Player Die Index: {pairCompareResult.PairCompare.PlayerDieIndex}</color>" +
                    $"\n<color=cyan>Player Die Value: {pairCompareResult.PairCompare.PlayerDieValue}</color>" +
                    $"\n\n<color=magenta>Enemy Index: {pairCompareResult.PairCompare.EnemyIndex}</color>" +
                    $"\n<color=magenta>Enemy Die Index: {pairCompareResult.PairCompare.EnemyDiceAndThresholdIndex}</color>" +
                    $"\n<color=magenta>Enemy Die alue: {pairCompareResult.PairCompare.EnemyDiceAndThresholdValue}</color>";
        }

        protected abstract override void OnClosed();
    }
}