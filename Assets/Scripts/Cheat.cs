using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cheat : MonoBehaviour
{
    public static bool CheatBool;
    public bool CheatSwitch;

    // Update is called once per frame
    void Update()
    {
        CheatBool = CheatSwitch;

        Debug.Log(CheatBool + "CheatBool");
        Debug.Log(CheatSwitch + "CheatSwitch");
    }
}
