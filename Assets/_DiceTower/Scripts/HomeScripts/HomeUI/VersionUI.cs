using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace _DiceTower.Scripts.HomeScripts.HomeUI
{
    /// <summary>
    /// VersionUI serves as a singleton to display the current version of the application.
    /// </summary>
    public class VersionUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text versionText;

        private static VersionUI _instance = null;

        void Awake()
        {
            /*if (_instance == null)
            {
                _instance = this;
            }

            if (_instance != this)
            {
                Destroy(gameObject);
            }

            DontDestroyOnLoad(this.gameObject);*/
        }
        /// <summary>
        /// On Start, sets the versionText to the Application.version.
        /// </summary>
        void Start()
        {
            versionText.text = Application.version;
        }
    }
}