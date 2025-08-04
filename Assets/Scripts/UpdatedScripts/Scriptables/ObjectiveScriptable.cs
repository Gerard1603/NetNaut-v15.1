using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "ItemScriptable", menuName = "ScriptableObjects/ObjectiveScriptable")]
public class ObjectiveScriptable : ScriptableObject
{
    [Serializable]
    public class ConnectedTo
    {
        public ItemID targetconnections;
        public int amount;
    }
    [Serializable]
    public class Requirements
    {
        public ItemID item;
        public List<ConnectedTo> connections;
    }

    public string Level;
    [TextArea]public string Instructions;
    [TextArea] public string Trivia_;
    public List<Requirements> requirement;
    public bool SpawnAnObject;
    public string ObjectToSpawn;

}
