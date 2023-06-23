using DiceTower;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

		public Action OnRollDice;

		private int _maxDices;
		private Canvas _canvas;
		private PoolManager _pool;
		private List<PlayerDieUI> _dices;
		private Action<PlayerDieUI, DiePairInfo> _onDieClicked;
		
		[SerializeField] private DiceController3D _diceController3D;
		[SerializeField] private GameObject _3dDiceScene;

        public Dictionary<PlayerDieUI, DiePairInfo> Dices { get; private set; }

        private void Start()
		{
			_rollDiceButton.onClickEvent.AddListener(_OnRollDice);
		}

		public void Init(int maxDices, PoolManager pool, Canvas canvas, Action<PlayerDieUI, DiePairInfo> onDieClicked)
		{
			_maxDices = maxDices;
			_pool = pool;
			_canvas = canvas;

			_onDieClicked = onDieClicked;
			Dices = new Dictionary<PlayerDieUI, DiePairInfo>();

            _diceController3D = GameObject.Find("DiceRoller").GetComponent<DiceController3D>();
			_3dDiceScene= _diceController3D.transform.parent.gameObject;
			SpawnDices(maxDices);
		}

		public void SpawnDices(int maxDices)
		{
			_dices = new List<PlayerDieUI>();
			_parent?.DestroyChildren();

			var totalDiceToSpawn = maxDices - _dices.Count;

			if (totalDiceToSpawn > 0)
			{
				for (int i = 0; i < totalDiceToSpawn; i++)
				{
					var die = _pool.Spawn<PlayerDieUI>(PoolType.PlayerDicePool, Consts.IDs.PlayerDieAssetBundleID, _parent.transform.position, _parent);
					die.Configure(_canvas);
				 
					_dices.Add(die);
				}
			}

			Restart();
		}

		public void _OnRollDice()
		{
			_rollDiceButton.gameObject.SetActive(false);
			_rollDiceButton.interactable = false;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_parent);
			OnRollDice?.Invoke();
			//  _diceController3D.StartCoroutine(RollDiceCoroutine());
		}
		private IEnumerator RollDiceCoroutine()
		{
			_diceController3D.RollDice(_dices.Count);
			yield return new WaitUntil(() => _diceController3D.IsDiceRolling == false);
			// OnRollDice?.Invoke();
		}
		
		public void SetActiveRollDiceButton(bool active) 
		{
			_rollDiceButton.gameObject.SetActive(active);
		}
		
		public void InteractableRollDiceButton(bool active) 
		{
			_rollDiceButton.interactable = active;
		}

		public void Restart(bool interactableRollButton = true)
		{
			SetActiveRollDiceButton(!Consts.IsAutobattleOn ? interactableRollButton : false);
			InteractableRollDiceButton(interactableRollButton);

			for (int i = 0; i < _dices.Count; i++)
			{
				_dices[i].SetPairedStatus(false);
				_dices[i].SetActiveDie(false);
			}
		}

		public async Task ShowDice((Die, Effect)[] dice, bool interactable = true)
		{
            //_diceController3D.RollDice(dice.Length);
            _diceController3D.RollDiceDynamic(dice.Length, dice);


            while (_diceController3D.IsDiceRolling)
			{ 
				await Task.Yield();
			}
            Dices.Clear();

            for (int i = 0; i < _dices.Count; i++)
			{
				// copying the values to use it with the delegate object

				if(i >= dice.Length)
				{
					_dices[i].gameObject.SetActive(false);

					DieInteraction(i, false); // not neccessary
					
					continue;
				}

				var die = _dices[i];

				die.SetValue(dice[i].Item1.DieValue.ToString());
				die.SetActiveDie(true);

				die.SetDieColor(Utils.GetDieEffectColor(dice[i].Item2));
				DieInteraction(i, interactable);

				var index = i;
				var value = dice[index].Item1.DieValue;
				Dices.Add(die, new DiePairInfo(index, value));

                die.SetOnDieClickEvent(() =>
				{
					_onDieClicked?.Invoke(die, new(index, value));
				});
			}

			// Wait for the next frame until the die component ends to activate and configure each die in layout
			await Task.Yield();
			_layoutGroup.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(_parent);

			// Wait another frame until the layout is rebuilded; once it's finished, set dice starting positions and disable the layout again
			await Task.Yield();
			_dices
				?.Where(x => x.gameObject.activeInHierarchy)
				?.ToList()
				?.ForEach(x => 
				{
					x.SetStartingPosition();
				});

			_layoutGroup.enabled = false;
		}

		public PlayerDieUI GetDieUI(int index)
		{
			return _dices[index];
		}
		public PlayerDieUI[] GetDiceUI()
		{
			return _dices?.ToArray();
		}

		public void DieInteraction(int index, bool enabled)
		{
			_dices[index].EnabledButton(enabled);
		}
	}
}
