using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public LevelTrackerScriptable levelTrackerScriptable;

    public static SaveLoadManager instance; 

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Save(string keyName,LevelTrackerScriptable levelTrackerScriptable, int index)
    {
        Debug.Log($"Saving: Level{levelTrackerScriptable.setLevel} Minutes: {levelTrackerScriptable.savedMinutes} Seconds: {levelTrackerScriptable.savedSeconds}");
        PlayerPrefs.SetInt($"{keyName}-Minutes", levelTrackerScriptable.savedMinutes);
        PlayerPrefs.SetInt($"{keyName}-Seconds", levelTrackerScriptable.savedSeconds);
        PlayerPrefs.SetInt($"{keyName}-Level", levelTrackerScriptable.setLevel);
        PlayerPrefs.SetInt($"{keyName}-SlotTaken", 1);
        PlayerPrefs.SetString($"{keyName}-Name", levelTrackerScriptable.currentProfileName);
        PlayerPrefs.SetInt("LastKeyNameSelected", index);
    }

    public string LoadNameOnly(string keyName)
    {
        int isOccupied = PlayerPrefs.GetInt($"{keyName}-SlotTaken", 0);
        if (isOccupied != 0)
        {
            return PlayerPrefs.GetString($"{keyName}-Name", $"Profile 0");
        }
        else
        {
            return "(Empty Save Slot)";
        }
    }

    public int GetLastSaved() => PlayerPrefs.GetInt("LastKeyNameSelected", 0);


    public void DeleteSave(string keyName)
    {
        PlayerPrefs.DeleteKey($"{keyName}-Minutes");
        PlayerPrefs.DeleteKey($"{keyName}-Seconds");
        PlayerPrefs.DeleteKey($"{keyName}-Level");
        PlayerPrefs.DeleteKey($"{keyName}-Name");
        PlayerPrefs.DeleteKey($"{keyName}-SlotTaken");
    }
    public SavedData Load(string keyName, int index)
    {
            SavedData retrievedData = new SavedData
            {
                minutes = PlayerPrefs.GetInt($"{keyName}-Minutes", 0),
                seconds = PlayerPrefs.GetInt($"{keyName}-Seconds", 0),
                level = PlayerPrefs.GetInt($"{keyName}-Level", 1),
                profileName = PlayerPrefs.GetString($"{keyName}-Name", $"Profile {index}"),
                saveDataID = keyName,
                isOccupied = PlayerPrefs.GetInt($"{keyName}-SlotTaken", 0)
            };
            PlayerPrefs.SetInt("LastKeyNameSelected", index);
            Debug.Log($"Loaded: ProfileName: {retrievedData.profileName} Level{retrievedData.level} Minutes: {retrievedData.minutes} Seconds: {retrievedData.seconds} SaveDataID: {retrievedData.saveDataID}");
            return retrievedData;
    }

}
