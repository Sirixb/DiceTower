using System;
using System.Linq;
using System.Collections.Generic;
using System.Collections;

namespace _DiceTower.Scripts.DataClasses.SharedModels {
    public static class Extensions  {
        public static List<T> MixUp<T>(this IEnumerable<T> _enumerable) {
            var newList = new List<T>(_enumerable);

            if (_enumerable == null || _enumerable.Count() < 2) return newList;

            for (int i = 0; i < _enumerable.Count() - 1; i++) {
                var random = new Random();
                int j = random.Next(i, newList.Count);

                T tmp = newList[i];
                newList[i] = newList[j];
                newList[j] = tmp;
            }
            return newList;
        }
    }
}