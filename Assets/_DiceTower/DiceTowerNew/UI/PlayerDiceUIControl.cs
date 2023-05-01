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

        private Action<DiePairInfo> _onDieClicked;

        private List<DieUI> _diceValues;

        private PoolManager _pool;

        public void Init(PoolManager pool, Action<DiePairInfo> onDieClicked)
        {
            _pool = pool;
            _diceValues = new List<DieUI>();

            _onDieClicked = onDieClicked;

            // this is simulating the effects of an equipment the player might have
            List<List<int>> dicesRanges = new List<List<int>>()
            {
                new List<int>() { -1, 2, 4, 7, 1, 3 }, // simulating an equipment
                new List<int>() { 1, 2, 3, 4, 5, 6 },  // simulating no equipment (normal die)

            };

            CalcDice(dicesRanges);
        }

        public void CalcDice(List<List<int>> range)
        {
            _diceValues.Clear();

            for (int i = 0; i < range.Count; i++)
            {
                var die = _pool.Spawn<DieUI>(PoolType.PlayerDie, "DieNew", default, _parent);
                die.transform.localScale = Vector3.one;


                // 

                var value = range[i][UnityEngine.Random.Range(0, 5)]; // dice range value is controlled by the equipment.
                die.SetNumber(value);

                // copying the values to use it with the delegate object
                var index = i;

                die.OnDieCliked = () =>
                {
                    OnDieCliked(index, value);
                };

                _diceValues.Add(die);
            }
        }

        private void OnDieCliked(int index, int value)
        {
            Debug.Log(index + ", v: " + value);
            _onDieClicked?.Invoke(new DiePairInfo(index, value));
        }
    }
}
