using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InGameSaveUIManager : MonoBehaviour
{
    [SerializeField] LevelTrackerScriptable levelTrackerScriptable;
    [SerializeField] UIManager uiManager;
    [SerializeField] GameObject SaveslotPanel;
    [SerializeField] GameObject SaveNamingPanel;
    [SerializeField] TMP_InputField saveNaming;
    [SerializeField] Button[] saveSlots;
    [SerializeField] Button CancelFromSlots;
    [SerializeField] Button Save;
    [SerializeField] Button CancelRename;
    [SerializeField] TextMeshProUGUI[] saveSlotNames;

    Dictionary<int, string> profile = new();

    int Selectedslot;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < saveSlots.Length; i++)
        {
            profile.Add(i, $"Player{i}");
        }
        saveSlots[0].onClick.AddListener(() => OnSaveSlotSelect(0));
        saveSlots[1].onClick.AddListener(() => OnSaveSlotSelect(1));
        saveSlots[2].onClick.AddListener(() => OnSaveSlotSelect(2));
        Save.onClick.AddListener(() => OnSave(Selectedslot, saveNaming.text));
        CancelFromSlots.onClick.AddListener(() => SaveslotPanel.SetActive(false));
        CancelRename.onClick.AddListener(() => SaveNamingPanel.SetActive(false));

    }

    private void OnDisable()
    {
        saveSlots[0].onClick.RemoveAllListeners();
        saveSlots[1].onClick.RemoveAllListeners();
        saveSlots[2].onClick.RemoveAllListeners();
        Save.onClick.RemoveAllListeners();
        CancelFromSlots.onClick.RemoveAllListeners();
        CancelRename.onClick.RemoveAllListeners();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenSaveSlots()
    {
        SaveslotPanel.SetActive(true);
        LoadNames();
    }
    public void OnSaveSlotSelect(int index)
    {
        SaveNamingPanel.SetActive(true);
        Selectedslot = index;
    }
    public void OnSave(int index, string setName)
    {
        levelTrackerScriptable.currentProfileName = setName;
        TimeData timeData = uiManager.GetTime();
        levelTrackerScriptable.savedSeconds = timeData.seconds;
        levelTrackerScriptable.savedMinutes = timeData.minutes;
        SaveLoadManager.instance.Save(profile[index], levelTrackerScriptable, index);
        SaveslotPanel.SetActive(false);
        SaveNamingPanel.SetActive(false);
        saveNaming.text = string.Empty;
    }
    public void LoadNames()
    {
        saveSlotNames[0].text = SaveLoadManager.instance.LoadNameOnly(profile[0]);
        saveSlotNames[1].text = SaveLoadManager.instance.LoadNameOnly(profile[1]);
        saveSlotNames[2].text = SaveLoadManager.instance.LoadNameOnly(profile[2]);

    }
}
