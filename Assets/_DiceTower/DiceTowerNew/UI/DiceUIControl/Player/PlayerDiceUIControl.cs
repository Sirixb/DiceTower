using DG.Tweening;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public class PlayerDiceUIControl : MonoBehaviour
	{
		[SerializeField] private RectTransform _parent;
		[SerializeField] private LayoutGroup _layoutGroup;
		[SerializeField] private UIButton _rollDiceButton;
		[SerializeField] private UISlider _rollDiceSlider;

		public Action OnRollDice;

		private int _maxDices;
		private Canvas _canvas;
		private PoolManager _pool;
		//private List<PlayerDieUI> _dices;
		//private Action<PlayerDieUI, DiePairInfo> _onDieClicked;
		private Action<Dice3D, DiePairInfo> _onDieClicked;
		
		[SerializeField] private DiceSlider _diceSlider;

		//public Dictionary<PlayerDieUI, (DiePairInfo dieParInfo, Effect dieEffect)> Dices { get; private set; }
		public Dictionary<Dice3D, Equipment3D> Dices { get; set; }
        public DiceController3D DiceController3D { get; private set; }

        private void Start()
		{
			_rollDiceButton.onClickEvent.AddListener(_OnRollDice);
			_diceSlider.onThresholdReached.AddListener(_OnRollDice);
		}

		//public void Init(int maxDices, PoolManager pool, Canvas canvas, Action<PlayerDieUI, DiePairInfo> onDieClicked)
		//{
		//	_maxDices = maxDices;
		//	_pool = pool;
		//	_canvas = canvas;

		//	_onDieClicked = onDieClicked;
		//	Dices = new();

		//	_diceController3D = GameObject.Find("DiceRoller").GetComponent<DiceController3D>();
		//	SpawnDices(maxDices);
		//}
		
		public void Init(int maxDices, PoolManager pool, Canvas canvas, Action<Dice3D, DiePairInfo> onDieClicked)
		{
			_maxDices = maxDices;
			_pool = pool;
			_canvas = canvas;

			_onDieClicked = onDieClicked;
			Dices = new();

			DiceController3D = GameObject.Find("DiceRoller").GetComponent<DiceController3D>();
			SpawnDices(maxDices, false);
		}

		public void SpawnDices(int maxDices, bool isRollButtonInteractable = true)
		{
			//_dices = new List<PlayerDieUI>();
			_parent?.DestroyChildren();

			//var totalDiceToSpawn = maxDices - _dices.Count;

			//if (totalDiceToSpawn > 0)
			//{
			//	for (int i = 0; i < totalDiceToSpawn; i++)
			//	{
			//		var die = _pool.Spawn<PlayerDieUI>(PoolType.PlayerDicePool, Consts.IDs.PlayerDieAssetBundleID, _parent.transform.position, _parent);
			//		die.Configure(_canvas);
				 
			//		_dices.Add(die);
			//	}
			//}

			Restart(isRollButtonInteractable);
		}

		public void _OnRollDice()
		{

			Restart(false);
			_rollDiceSlider.gameObject.SetActive(false);
			LayoutRebuilder.ForceRebuildLayoutImmediate(_parent);

			OnRollDice?.Invoke();
		}
		
		public void SetActiveRollDiceButton(bool active) 
		{
			_rollDiceButton.gameObject.SetActive(active);
			_rollDiceSlider.gameObject.SetActive(active);
		}
		
		public void InteractableRollDiceButton(bool active) 
		{
			_rollDiceButton.interactable = active;
			_rollDiceSlider.interactable = active;
		}

		public void Restart(bool interactableRollButton = true)
		{
			SetActiveRollDiceButton(interactableRollButton);
			InteractableRollDiceButton(interactableRollButton);

			//for (int i = 0; i < _dices.Count; i++)
			//{
			//	_dices[i].SetPairedStatus(false);
			//	_dices[i].SetActiveDie(false);
			//}
		}

		public void CleanDice()
		{ 
			DiceController3D.ClearDices();
        }

        public async Task ShowDice(Equipment3D[] equipmentFaces, bool interactable = true, int mergeDiceIndex = -1, int discountDiceIndex = -1)
		{
			DiceController3D.RollDice(equipmentFaces.Length, equipmentFaces);

            while (DiceController3D.IsDiceRolling)
			{ 
				await Task.Yield();
			}

			List<int> values = new List<int>();
            for (int i = 0; i < DiceController3D.dices.Count; i++)
            {
				values.Add(DiceController3D.dices[i].GetDesireFaceIntValue());
            }

			if (mergeDiceIndex != -1 && discountDiceIndex != -1)
            {
				int mergeDiceInitialValue = DiceController3D.dices[mergeDiceIndex].GetDesireFaceIntValue();
				int discountDiceInitialValue = DiceController3D.dices[discountDiceIndex].GetDesireFaceIntValue();
				int mergeDiceCurrentValue = mergeDiceInitialValue;
				int discountDiceCurrentValue = discountDiceInitialValue;
				int diference = discountDiceInitialValue;
                //            for (int i = 0; i < diference; i++)
                //            {
                //	mergeDiceCurrentValue = (int)Mathf.MoveTowards(mergeDiceCurrentValue, mergeDiceInitialValue + discountDiceInitialValue, 1);
                //	discountDiceCurrentValue = (int)Mathf.MoveTowards(discountDiceCurrentValue, 0, 1);
                //	DiceController3D.dices[mergeDiceIndex].UpdateDesireFace(mergeDiceCurrentValue.ToString());
                //	DiceController3D.dices[discountDiceIndex].UpdateDesireFace(discountDiceCurrentValue.ToString());
                //	await Task.Delay(600);
                //}

                //DiceController3D.dices[discountDiceIndex].UpdateAllFaces(mergeDiceCurrentValue.ToString());

				var dieToMergePos = DiceController3D.dices[mergeDiceIndex].transform.position;
				var dieToDiscountPos = DiceController3D.dices[discountDiceIndex].transform.position;

				//var destinyWorldPositionX = dice1PosX > dice2PosX 
				//? dice1PosX - dice2PosX 
				//: dice2PosX - dice1PosX;

				var destinyWorldPosition = dieToDiscountPos - dieToMergePos;
				var magitude = destinyWorldPosition.magnitude;

				var dieToMergeDestiny = DiceController3D.dices.Count <= 2 
					? dieToMergePos + (destinyWorldPosition.normalized * (magitude / 2))
					: dieToMergePos;

				var dieToDiscountDestiny = DiceController3D.dices.Count <= 2 
					? dieToDiscountPos + (destinyWorldPosition.normalized * (magitude / 2) * -1)
					: dieToMergePos;

				dieToDiscountDestiny += Vector3.back * 0.25f;

                var dieToMergeCallback = DiceController3D.dices[mergeDiceIndex].transform.DOMove(dieToMergeDestiny, 0.75f).SetEase(Ease.InElastic);
                var dieToDiscountCallback = DiceController3D.dices[discountDiceIndex].transform.DOMove(dieToDiscountDestiny, 0.75f).SetEase(Ease.InElastic);
				
				var isCompleted = (die1: false, die2: false);

				dieToMergeCallback.onComplete += () =>
				{
					isCompleted.die1 = true;
                };
				
				dieToDiscountCallback.onComplete += () =>
				{
					isCompleted.die2 = true;
                };

				while (isCompleted.die1 is false && isCompleted.die2 is false)
                {
					await Task.Yield();
				}

				mergeDiceCurrentValue = mergeDiceInitialValue + discountDiceInitialValue;
                DiceController3D.dices[mergeDiceIndex].UpdateAllFaces(mergeDiceCurrentValue.ToString());
				DiceController3D.dices[discountDiceIndex].gameObject.SetActive(false);
                await Task.Delay((int)(Consts.WaitToShowMergeDie * 1000));

                values[discountDiceIndex] = mergeDiceCurrentValue;
				values[mergeDiceIndex] = mergeDiceCurrentValue;

				for (int i = 0; i < DiceController3D.dices.Count; i++)
				{
					if (i > discountDiceIndex)
					{
						int newValue = DiceController3D.dices[i].DieIndex - 1;
						DiceController3D.dices[i].DieIndex = newValue;

						DiceController3D.dices[i].UpdateAllFaces(values[i].ToString());
					}
				}

				DiceController3D.dices.RemoveAt(discountDiceIndex);
			}

			//int newIndexValue = (int)MathF.Min(DiceController3D.dices[mergeDiceIndex].DieIndex, DiceController3D.dices[discountDiceIndex].DieIndex);
			//TODO REMOVE THIS

			//DiceController3D.dices[mergeDiceIndex].DieIndex = newIndexValue;
			//DiceController3D.dices[discountDiceIndex].DieIndex = newIndexValue;


			Dices = DiceController3D.dices.ToDictionary(x => x, x => equipmentFaces.FirstOrDefault(y => y.EquipmentIndex == x.DieIndex));

			//Dices.Clear();

			//for (int i = 0; i < _dices.Count; i++)
			//{
			//	// copying the values to use it with the delegate object

			//	if(i >= dice.Length)
			//	{
			//		_dices[i].gameObject.SetActive(false);

			//		DieInteraction(i, false); // not neccessary

			//		continue;
			//	}

			//	var die = _dices[i];

			//	die.SetValue(dice[i].Item1.DieValue.ToString());
			//	die.SetActiveDie(true);

			//	die.SetDieColor(Utils.GetDieEffectColor(dice[i].effect));
			//	DieInteraction(i, interactable);

			//	var index = i;
			//	var value = dice[index].die.DieValue;
			//	var effect = dice[index].effect;
			//	Dices.Add(die, (new DiePairInfo(index, value), effect));

			//	die.SetOnDieClickEvent(() =>
			//	{
			//		_onDieClicked?.Invoke(die, new(index, value));
			//	});
			//}

			// Wait for the next frame until the die component ends to activate and configure each die in layout
			//await Task.Yield();
			//_layoutGroup.enabled = true;
			//LayoutRebuilder.ForceRebuildLayoutImmediate(_parent);

			// Wait another frame until the layout is rebuilded; once it's finished, set dice starting positions and disable the layout again
			//await Task.Yield();
			//_dices
			//	?.Where(x => x.gameObject.activeInHierarchy)
			//	?.ToList()
			//	?.ForEach(x => 
			//	{
			//		x.SetStartingPosition();
			//	});

			//_layoutGroup.enabled = false;
		}

		//public PlayerDieUI GetDieUI(int index)
		//{
		//	return _dices[index];
		//}
		//public PlayerDieUI[] GetDiceUI()
		//{
		//	return _dices?.ToArray();
		//}

		//public void DieInteraction(int index, bool enabled)
		//{
		//	_dices[index].EnabledButton(enabled);
		//}


	}
}
