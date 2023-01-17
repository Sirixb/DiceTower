using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.ProcGen {
    public class DummyNameGenerator {
        public static string GetRandomName() {
            string[] names = Resources.Load<TextAsset>("dummyNames").text.Split('\n');
            return names[Random.Range(0, names.Length)];
        }
    }
}
