using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public List<GameObject> prefabs;
    //public List<Transform> spawnPositions;
    public List<GameObject> prefabs2;
    public List<Transform> spawnPositions;
    // public List<Vector3> spawnScales;
    public Dictionary<ItemID, GameObject> itemDictionary = new();
    public Dictionary<ItemID, Transform> spawnLocation = new();
    public List<GameObject> ItemsOnTools;
    public List<ItemProperty> itemsInTotal;

    public event Action<GameObject> OnAddToField;
    public event Action<Vector3, GameObject> OnInitiateWire;



    void Start()
    {
        itemDictionary.Add(ItemID.Desktop, prefabs[0]);
        itemDictionary.Add(ItemID.Laptop, prefabs[1]);
        itemDictionary.Add(ItemID.Servers, prefabs[2]);
        itemDictionary.Add(ItemID.Routers, prefabs[3]);
        itemDictionary.Add(ItemID.Phones, prefabs[4]);

        //Modify
        itemDictionary.Add(ItemID.Wifi, prefabs[5]);
        //Modify end

        spawnLocation.Add(ItemID.Desktop, spawnPositions[0]);
        spawnLocation.Add(ItemID.Laptop, spawnPositions[1]);
        spawnLocation.Add(ItemID.Servers, spawnPositions[2]);
        spawnLocation.Add(ItemID.Routers, spawnPositions[3]);
        spawnLocation.Add(ItemID.Phones, spawnPositions[4]);

        //Modify
        spawnLocation.Add(ItemID.Wifi, spawnPositions[5]);
        //Modifyend

        itemDictionary.Add(ItemID.Pliers, prefabs2[0]);
       /* foreach (GameObject item in prefabs)
        {
            GameObject itemObject = Instantiate(item, item.GetComponent<ItemProperty>().GetItemPosition(), Quaternion.identity);
            ItemProperty property = itemObject.GetComponent<ItemProperty>();
            itemObject.transform.localScale = property.GetItemScale();
            ItemsOnTools.Add(itemObject);
            property.OnBeginDrag += OnDragSpawn;
            property.OnFieldDrop += AddToItemsInField;
            property.OnPressLockedObject += InitiateWire;
            itemsInTotal.Add(property);

        }*/
        for (int i = 0; i < prefabs.Count; i++)
        {
            GameObject itemObject = Instantiate(prefabs[i], spawnPositions[i].position, Quaternion.identity);
            ItemProperty property = itemObject.GetComponent<ItemProperty>();
            itemObject.transform.localScale = property.GetItemScale();
            ItemsOnTools.Add(itemObject);
            property.OnBeginDrag += OnDragSpawn;
            property.OnFieldDrop += AddToItemsInField;
            property.OnPressLockedObject += InitiateWire;
            itemsInTotal.Add(property);
        }

    }
    void SpawnItems(ItemID itemID)
    {
        GameObject itemObject = Instantiate(itemDictionary[itemID]);
        ItemProperty property = itemObject.GetComponent<ItemProperty>();
        itemObject.transform.position = spawnLocation[itemID].position;
        itemObject.transform.localScale = property.GetItemScale();
        property.OnBeginDrag += OnDragSpawn;
        property.OnFieldDrop += AddToItemsInField;
        property.OnPressLockedObject += InitiateWire;
        ItemsOnTools.Add(itemObject);
        itemsInTotal.Add(property);

    }
    public void OnDragSpawn(ItemProperty itemProperty)
    {
        SpawnItems(itemProperty.GetItemID());
        itemProperty.OnBeginDrag -= OnDragSpawn;
        ItemsOnTools.Remove(itemProperty.GetGameObject());
    }


    public void OnDisable() // unsubscribe to all on Close
    {
        UnsubscribeToAll();
    }


    public void UnsubscribeToAll()
    {
        foreach (GameObject item in ItemsOnTools)
        {
            item.GetComponent<ItemProperty>().OnBeginDrag -= OnDragSpawn;
        }
        foreach (ItemProperty itemprops in itemsInTotal)
        {
            itemprops.OnFieldDrop -= AddToItemsInField;
            itemprops.OnPressLockedObject -= InitiateWire;
        }
    }
    public void InitiateWire(Vector3 startLocation, GameObject referenceGameObject)
    {
        Debug.Log("Line 2");
        OnInitiateWire?.Invoke(startLocation, referenceGameObject);
    }
 
    public void AddToItemsInField(ItemProperty itemProperty)
    {
        OnAddToField?.Invoke(itemProperty.GetGameObject());
        itemProperty.OnFieldDrop -= AddToItemsInField;
    }

    public void DespawnTools()
    {
        foreach(GameObject item in ItemsOnTools)
        {
            item.SetActive(false);
        }
    }
    public void RespawnTools()
    {
        foreach(GameObject item in ItemsOnTools)
        {
            item.SetActive(true);
        }
    }
}
