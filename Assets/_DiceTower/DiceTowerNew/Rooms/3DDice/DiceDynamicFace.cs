using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace DiceTowerNew
{
    public class DiceDynamicFace : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI[] _diceFaceNumberTexts;


        public void SetFaceValueDynamic(string value)
        {
            Debug.Log("Set dynamic: " + value);
            var index = 0;

            for (int i = 0; i < _diceFaceNumberTexts.Length; i++)
            {
                var d = Vector3.Dot(Vector3.up, _diceFaceNumberTexts[i].transform.forward);

                if ((int)Math.Round(d) == -1)
                {
                    index = i;
                    break;
                }
            }

            _diceFaceNumberTexts[index].text = value;
        }

        public void SetFaceValue(int index, string value)
        {
            _diceFaceNumberTexts[index].text = value;
        }

        public void SetIncognito()
        {
            for (int i = 0; i < _diceFaceNumberTexts.Length; i++)
            {
                SetFaceValue(i, "?");
            }
        }
    }
}
