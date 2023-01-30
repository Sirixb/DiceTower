using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.HomeScripts.HomeUI
{
    public class VersionUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text versionText;

        private static VersionUI _instance = null;

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }

            if (_instance != this)
            {
                Destroy(gameObject);
            }

            DontDestroyOnLoad(this.gameObject);
        }

        void Start()
        {
            versionText.text = Application.version;
        }
    }
}