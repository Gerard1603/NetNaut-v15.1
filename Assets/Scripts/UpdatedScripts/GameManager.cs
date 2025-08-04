using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] ObjectiveScriptable[] objectives;
    [SerializeField] LevelTrackerScriptable levelTrackerScriptable;
    [SerializeField] UIManager uiManager;
    [SerializeField] ItemSpawner itemSpawner;
    [SerializeField] WireHandler wireHandler;
    [SerializeField] ConnectionChecker connectionChecker;
    [HideInInspector] public bool WiringMode;
    public List<GameObject> itemsInTheField;

    public static int currentLevel;

    //[Header("TEXT TRIVIA")]
    //public TMP_Text Trivia;


    private void Start()
    {
        currentLevel = levelTrackerScriptable.setLevel;
        connectionChecker.SetNewObjective(objectives[currentLevel]);
        uiManager.SetInstructions(objectives[currentLevel].Instructions);
        uiManager.SetTrivia(objectives[currentLevel].Trivia_);
        uiManager.SetTime(levelTrackerScriptable.savedMinutes, levelTrackerScriptable.savedSeconds);


        //Modify
        //if (currentLevel == 0)
        //{
            //Trivia.text = "Point-to-point networks contains exactly two hosts such as computer,\r\nswitches or routers, servers connected back to back using a single piece of\r\ncable. Often, the receiving end of one host is connected to sending end of\r\n\r\nthe other and vice-versa.";
        //}

        //if (currentLevel == 1)
        //{
            //Trivia.text = "";
        //}
    }
    private void OnEnable()
    {
        uiManager.OnLockOn += NextPhase;
        uiManager.OnPressCheck += Check;
        uiManager.OnPressNextLevel += NextLevel;
        uiManager.OnHitReset += ResetPieces;
        uiManager.OnPressQuit += ReturnToMenu;
        itemSpawner.OnAddToField += AddItemOnField;
        itemSpawner.OnInitiateWire += BeginDisplayWire;
        connectionChecker.OnDeclareWin += InitiateWin;
        connectionChecker.OnDeclareFail += TriggerTryAgain;
        

    }
    private void OnDisable()
    {
        uiManager.OnLockOn -= NextPhase;
        uiManager.OnPressCheck -= Check;
        uiManager.OnPressNextLevel -= NextLevel;
        uiManager.OnHitReset -= ResetPieces;
        itemSpawner.OnAddToField -= AddItemOnField;
        itemSpawner.OnInitiateWire -= BeginDisplayWire;
        connectionChecker.OnDeclareWin -= InitiateWin;
        connectionChecker.OnDeclareFail -= TriggerTryAgain;
        uiManager.OnPressQuit -= ReturnToMenu;
    }
    public void NextPhase()
    {
        WiringMode = true;
        itemSpawner.DespawnTools();
        foreach (GameObject itemInfield in itemsInTheField)
        {
            itemInfield.GetComponent<PrefabMover>().locked = true;
        }
    }
    public void TriggerTryAgain()
    {
        uiManager.TriggerTryAgain();
    }
    public void Check()
    {
        connectionChecker.CheckTheConnections(itemsInTheField);
    }
    public void AddItemOnField(GameObject itemToAdd)
    {
        itemsInTheField.Add(itemToAdd);
    }
    public void BeginDisplayWire(Vector3 wireStartDisplay, GameObject referenceObject)
    {
        wireHandler.StartDragging(wireStartDisplay, referenceObject);
    }

    public void InitiateWin()
    {
        uiManager.DisplayWinScreen();
    }
   
    public void SaveLevelToTracker(int level)
    {
        levelTrackerScriptable.setLevel = level;
    }
    public void NextLevel()
    {
        foreach(GameObject item in itemsInTheField)
        {
            Destroy(item);
        }
        itemsInTheField.Clear();
        wireHandler.ClearWire();
        itemSpawner.RespawnTools();
        currentLevel += 1;
        SaveLevelToTracker(currentLevel);
        if (currentLevel < objectives.Length)
        {
            connectionChecker.SetNewObjective(objectives[currentLevel]);
            uiManager.SetInstructions(objectives[currentLevel].Instructions);
            uiManager.SetTrivia(objectives[currentLevel].Trivia_);
        }
        else
        {
            uiManager.DisplayBeatTheGameScreen();
        }

    }
    private void ResetPieces()
    {
        foreach (GameObject item in itemsInTheField)
        {
            Destroy(item);
        }
        itemsInTheField.Clear();
        wireHandler.ClearWire();
        itemSpawner.RespawnTools();
    }

    public void ReturnToMenu()
    {
       SceneManager.LoadScene("Main Menu");
    }
}
