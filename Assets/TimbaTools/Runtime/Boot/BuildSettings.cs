using System.Collections;
using System.Collections.Generic;
using Timba.Platforms;
using UnityEngine;

[CreateAssetMenu(menuName = "Build Settings")]
public class BuildSettings : ScriptableObject
{
    public Platform platform;
    public bool isLeiaBuild = true;
    public bool isStandaloneBuild = true;
    public bool isDevelopmentBuild = false;
    public bool forceDesktopInputInEditor = true;

    [Header("Leia display mode (Should have only one ticked)")]
    // Hard coded values between "HPO" and "2D"
    public bool hpo = true;
    public bool twoD = false;

    [Header("Characters")]
    public int UnlockedCharacters;
}


