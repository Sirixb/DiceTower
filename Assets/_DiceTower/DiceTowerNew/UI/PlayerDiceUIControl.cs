using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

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

        private Action<DiePairInfo> _on;

        private List<DieUI> _diceValues;

        private PoolManager _pool;


        public void Init(PoolManager pool, Action<DiePairInfo> onDieClicked)
        {
            _pool = pool;
            _diceValues = new List<DieUI>();

            _on = onDieClicked;

            CalcDice(2);
        }

        public void CalcDice(int diceCount)
        {
            _diceValues.Clear();

            for (int i = 0; i < diceCount; i++)
            {
                var die = _pool.Spawn<DieUI>(PoolType.PlayerDie, "DieNew", default, _parent);
                die.transform.localScale = Vector3.one;

                var value = UnityEngine.Random.Range(1, 6);
                die.SetNumber(value);

                die.OnDieCliked = () =>
                {
                    // copying the values inside the delegate object
                    var index = i;
                    var v = value;

                    OnDieCliked(index, v);
                };

                _diceValues.Add(die);
            }
        }

        private void OnDieCliked(int index, int value)
        {
            Debug.Log(index + ", v: " + value);
            _on?.Invoke(new DiePairInfo(index, value));
        }
    }
}
