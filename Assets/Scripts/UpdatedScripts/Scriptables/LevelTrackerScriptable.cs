using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelTrackerScriptable", menuName = "ScriptableObjects/LevelTracker")]
public class LevelTrackerScriptable : ScriptableObject
{
    public int setLevel;
    public int savedMinutes;
    public int savedSeconds;
    public string currentProfileName;
    public string saveProfileID;
}
