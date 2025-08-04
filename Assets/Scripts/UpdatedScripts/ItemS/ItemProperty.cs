using System.Collections.Generic;
using UnityEngine;
using System;

public class ItemProperty : MonoBehaviour
{
    [SerializeField] ItemScriptable itemScriptable;
    [SerializeField] PrefabMover itemMover;
    public event Action<ItemProperty> OnBeginDrag;
    public event Action<ItemProperty> OnFieldDrop;
    public event Action<Vector3, GameObject> OnPressLockedObject;

    public int connections;
    public List<Transform> connectionPorts;

    public List<GameObject> connectedTo;
    public List<ItemID> IdConnectedTo;

    public List<ConnectionInfo> information;

    // Start is called before the first frame update

    public Vector3 GetItemScale() => itemScriptable.itemScale;
    public Vector3 GetItemPosition() => itemScriptable.position;
    public GameObject GetGameObject() => gameObject;

    public ItemID GetItemID() => itemScriptable.itemID;


    private void OnEnable()
    {
        itemMover.OnDrag += BeginDragObject;
        itemMover.OnStopDrag += AddObjectToField;
    }
    private void OnDisable()
    {
        itemMover.OnDrag -= BeginDragObject;
        itemMover.OnStopDrag -= AddObjectToField;
    }
    public void BeginDragObject()
    {
        OnBeginDrag?.Invoke(this);
    }
    public void AddObjectToField()
    {
        OnFieldDrop?.Invoke(this);
    }
    public void PressingOnObject(Vector3 position,GameObject referenceObject)
    {
        Debug.Log("Line 1");
        OnPressLockedObject?.Invoke(position, referenceObject);
    }

    public bool IsConnectedAlready(GameObject objectToBeConnected)
    {
        foreach(GameObject item in connectedTo)
        {
            if (objectToBeConnected == item)
            {
                Debug.Log("IsAlreadyConnected");
                return true;
             
            }
        }
        Debug.Log("Not Connected!");
        return false;

    }

}

    

