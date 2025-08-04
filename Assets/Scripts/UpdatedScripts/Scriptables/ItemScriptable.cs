using UnityEngine;

[CreateAssetMenu(fileName = "ItemScriptable", menuName = "ScriptableObjects/ItemScriptable")]
public class ItemScriptable : ScriptableObject
{

    public ItemID itemID;
    public Vector3 itemScale;
    public Vector3 position;
}
