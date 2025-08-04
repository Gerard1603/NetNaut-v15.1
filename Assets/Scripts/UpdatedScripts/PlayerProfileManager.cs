using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class PlayerProfileManager : MonoBehaviour
{
    public Button[] LoadButtons;
    public Button[] DeleteSaveButtons;
    public TextMeshProUGUI[] ProfileNames;
    [SerializeField] PlayerProfileUIManager playerProfileUIManager;
    [SerializeField] LevelTrackerScriptable levelTrackerScriptable;
    [SerializeField] Levelmenu levelmenu;
    [SerializeField] GameObject confirmationPanel;
    [SerializeField] TextMeshProUGUI confirmationMessage;
    Dictionary<int, string> profile = new();
    [SerializeField] Button confirmDelete;
    [SerializeField] Button cancelButton;


    string SavetoBeDeleted;

    void Start()
    {
        levelTrackerScriptable.savedMinutes = 0;
        levelTrackerScriptable.savedSeconds = 0;
        //levelTrackerScriptable.setLevel = 0;
        for (int i = 0; i < LoadButtons.Length; i++)
        {
            profile.Add(i, $"Player{i}");
        }
        LoadButtons[0].onClick.AddListener(() => LoadGame(0));
        LoadButtons[1].onClick.AddListener(() => LoadGame(1));
        LoadButtons[2].onClick.AddListener(() => LoadGame(2));
        DeleteSaveButtons[0].onClick.AddListener(() => DeleteLoadButtons(0));
        DeleteSaveButtons[1].onClick.AddListener(() => DeleteLoadButtons(1));
        DeleteSaveButtons[2].onClick.AddListener(() => DeleteLoadButtons(2));
        playerProfileUIManager.OnActivateProfileSelection += LoadNames;
        confirmDelete.onClick.AddListener(ConfirmDelete);
        cancelButton.onClick.AddListener(CancelDelete);
        OnLoadSelect(SaveLoadManager.instance.GetLastSaved());

        levelmenu.LockLevels();
    }

    private void OnDisable()
    {
        LoadButtons[0].onClick.RemoveAllListeners();
        LoadButtons[1].onClick.RemoveAllListeners();
        LoadButtons[2].onClick.RemoveAllListeners();
        DeleteSaveButtons[0].onClick.RemoveAllListeners();
        DeleteSaveButtons[1].onClick.RemoveAllListeners();
        DeleteSaveButtons[2].onClick.RemoveAllListeners();
        confirmDelete.onClick.RemoveAllListeners();
        cancelButton.onClick.RemoveAllListeners();
        playerProfileUIManager.OnActivateProfileSelection -= LoadNames;

    }

    public void LoadGame(int loadIndex)
    {
        OnLoadSelect(loadIndex);
        levelmenu.OpenLevel(levelTrackerScriptable.setLevel);
    }

    public void LoadNames()
    {
        ProfileNames[0].text = SaveLoadManager.instance.LoadNameOnly(profile[0]);
        DeleteSaveButtons[0].interactable = (ProfileNames[0].text != "(Empty Save Slot)"); // Brute force lang to sorry.
        LoadButtons[0].interactable = (ProfileNames[0].text != "(Empty Save Slot)");
        ProfileNames[1].text = SaveLoadManager.instance.LoadNameOnly(profile[1]);
        DeleteSaveButtons[1].interactable = (ProfileNames[1].text != "(Empty Save Slot)"); // Brute force lang to sorry.
        LoadButtons[1].interactable = (ProfileNames[1].text != "(Empty Save Slot)");
        ProfileNames[2].text = SaveLoadManager.instance.LoadNameOnly(profile[2]);
        DeleteSaveButtons[2].interactable = (ProfileNames[2].text != "(Empty Save Slot)"); // Brute force lang to sorry.
        LoadButtons[2].interactable = (ProfileNames[2].text != "(Empty Save Slot)");
    }
    public void DeleteLoadButtons(int index)
    {
        confirmationPanel.SetActive(true);
        SavetoBeDeleted = profile[index];
        confirmationMessage.text = $"Are you sure you want to delete {SaveLoadManager.instance.LoadNameOnly(profile[index])}";
      
    }

    public void CancelDelete()
    {
        SavetoBeDeleted = string.Empty;
        confirmationPanel.SetActive(false);
    }
    public void ConfirmDelete()
    {
        SaveLoadManager.instance.DeleteSave(SavetoBeDeleted);
        levelTrackerScriptable.setLevel = 0;
        levelTrackerScriptable.savedMinutes = 0;
        levelTrackerScriptable.savedSeconds = 0;
        LoadNames();
        SavetoBeDeleted = string.Empty;
        confirmationPanel.SetActive(false);
        levelmenu.LockLevels();

    }

    public void OnLoadSelect(int index)
    {
        //Debug.Log("Key is " + index);
        //Debug.Log($"Profile Selected is: {profile[index]}");
        SavedData data = SaveLoadManager.instance.Load(profile[index], index);
        if (data.isOccupied == 1)
        {
            levelTrackerScriptable.saveProfileID = profile[index];
            levelTrackerScriptable.setLevel = data.level;
            levelTrackerScriptable.savedMinutes = data.minutes;
            levelTrackerScriptable.savedSeconds = data.seconds;
            levelTrackerScriptable.currentProfileName = data.profileName;
            playerProfileUIManager.OpenProfileSelectionPanel(false);

        }
        else
        {
            Debug.LogError("No Data saved!");
        }


    }
}
