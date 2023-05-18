using DiceTower;
using Doozy.Runtime.UIManager.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DiceTowerNew
{
    public struct DiePairInfo
    {
        public int Value { get; }
        public int Index { get; }

        public DiePairInfo(int index, int value)
        {
            Index = index;
            Value = value;
        }
    }

    public class PlayerDiceUIControl : MonoBehaviour
    {
        [SerializeField] private RectTransform _parent;
        public Action OnRollDice;

        private Action<DiePairInfo> _onDieClicked;

        [SerializeField] private UIButton _rollDiceButton;

        private PoolManager _pool;
        private List<DieUI> _dices;
        private int _maxDices;

        private void Awake()
        {
            _rollDiceButton.onClickEvent.AddListener(_OnRollDice);

            _dices = new List<DieUI>();
        }

        public void Init(int maxDices, PoolManager pool, Action<DiePairInfo> onDieClicked)
        {
            _maxDices = maxDices;
            _pool = pool;

            _onDieClicked = onDieClicked;

            SpawnDices(maxDices);
        }

        private void SpawnDices(int maxDices)
        {
            var totalDiceToSpawn = maxDices- _dices.Count;

            if(totalDiceToSpawn > 0)
            {
                for (int i = 0; i < totalDiceToSpawn; i++)
                {
                    var die = _pool.Spawn<DieUI>(PoolType.PlayerDicePool, Consts.IDs.PlayerDieAssetBundleID, default, _parent);
                    die.transform.localScale = Vector3.one;

                    _dices.Add(die);
                }
            }

            Restart();
        }

        public void _OnRollDice()
        {
            _rollDiceButton.gameObject.SetActive(false);
            _rollDiceButton.interactable = false;

            OnRollDice?.Invoke();
        }

        public void InteractableRollDiceButton(bool active) 
        {
            _rollDiceButton.interactable = active;

        }

        public void Restart(bool interactableRollButton = true)
        {
            _rollDiceButton.gameObject.SetActive(interactableRollButton);
            _rollDiceButton.interactable = interactableRollButton;

            for (int i = 0; i < _dices.Count; i++)
            {
                _dices[i].gameObject.SetActive(false);
            }
        }

        public void ShowDice(List<Die> dice)
        {
            for (int i = 0; i < _dices.Count; i++)
            {
                // copying the values to use it with the delegate object

                if(i >= dice.Count)
                {
                    _dices[i].gameObject.SetActive(false);

                    DieInteraction(i, false); // not neccessary
                    
                    continue;
                }

                var die = _dices[i];

                die.SetNumber(dice[i].DieValue);
                die.gameObject.SetActive(true);

                DieInteraction(i, true);

                var index = i;
                var value = dice[index].DieValue;

                die.OnDieCliked = () =>
                {
                    OnDieCliked(index, value);
                };
            }
        }

        public void DieInteraction(int index, bool enabled)
        {
            _dices[index].EnabledButton(enabled);
        }

        private void OnDieCliked(int index, int value)
        {
            _onDieClicked?.Invoke(new DiePairInfo(index, value));
        }

        
    }
}
