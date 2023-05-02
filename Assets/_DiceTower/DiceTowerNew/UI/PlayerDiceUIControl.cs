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

        [SerializeField] private Button _rollDiceButton;

        private PoolManager _pool;
        private List<DieUI> _dices;

        private void Awake()
        {
            _rollDiceButton.onClick.AddListener(_OnRollDice);

            _dices = new List<DieUI>();
        }

        public void Init(PoolManager pool, Action<DiePairInfo> onDieClicked)
        {
            _pool = pool;

            _onDieClicked = onDieClicked;
        }

        public void _OnRollDice()
        {
            _rollDiceButton.interactable = false;

            OnRollDice?.Invoke();
        }

        public void TurnOnRollDiceButton()
        {
            _rollDiceButton.interactable = true;
        }

        public void ShowDice(List<Die> dice)
        {
            _dices.Clear();

            for (int i = 0; i < dice.Count; i++)
            {
                // TODO: the pool has to reuse the prev spawned, not spawn always
                var die = _pool.Spawn<DieUI>(PoolType.PlayerDie, "DieNew", default, _parent);
                die.transform.localScale = Vector3.one;

                die.SetNumber(dice[i].DieValue);
                
                // copying the values to use it with the delegate object
                var index = i;
                var value = dice[index].DieValue;

                die.OnDieCliked = () =>
                {
                    OnDieCliked(index, value);
                };

                _dices.Add(die);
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
