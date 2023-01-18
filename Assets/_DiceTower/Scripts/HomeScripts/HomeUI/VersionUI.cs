using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.HomeScripts.HomeUI
{
    public class VersionUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text versionText;

        void Start()
        {
            versionText.text = Application.version;
        }
    }
}