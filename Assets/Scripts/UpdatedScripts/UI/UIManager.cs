using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] InGameSaveUIManager inGameSaveUIManager;

    [SerializeField] Button LockOnButton;
    [SerializeField] Button CheckButton;
    [SerializeField] Button NextLevel;
    [SerializeField] Button Resume;
    [SerializeField] Button MainMenu;
    [SerializeField] Button Quit;
    [SerializeField] Button QuitBeatTheGame;
    [SerializeField] Button WinQuit;
    [SerializeField] Button ResetButton;
    [SerializeField] Button SaveButton;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject beatTheGamePanel;
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject tryagainLetters;
    [SerializeField] TextMeshProUGUI Instructions;
    [SerializeField] TextMeshProUGUI TimeDisplay;

    [Header("Trivia")]
    public TMP_Text triviatext;

    public event Action OnLockOn;
    public event Action OnPressCheck;
    public event Action OnPressNextLevel;
    public event Action OnPressResume;
    public event Action OnHitReset;
    public event Action OnPressQuit;

    float timer;
    int _seconds;
    int _minutes;
    bool paused;
    void Awake()
    {
        LockOnButton.onClick.AddListener(LockOn);
        CheckButton.onClick.AddListener(() => OnPressCheck?.Invoke());
        NextLevel.onClick.AddListener(NextLevelClick);
        MainMenu.onClick.AddListener(MainMenuSet);
        Quit.onClick.AddListener(() => OnPressQuit?.Invoke());
        WinQuit.onClick.AddListener(() => OnPressQuit?.Invoke());
        QuitBeatTheGame.onClick.AddListener(() => OnPressQuit?.Invoke());
        Resume.onClick.AddListener(ResumeGame);
        ResetButton.onClick.AddListener(() => OnHitReset?.Invoke());
        SaveButton.onClick.AddListener(OpenSave);
        
    }
    private void Start()
    {
        CheckButton.interactable = false;
    }

    private void Update()
    {

        if (!paused) timer += Time.deltaTime;
        if (timer >= 1)
        {
            _seconds++;
            timer = 0;
      
        if (_seconds == 60)
        {
            _seconds = 0;
            _minutes++;
        }
            DisplayTimeUpdate();
        }
    }


    public void OpenSave()
    {
        inGameSaveUIManager.OpenSaveSlots();
    }

    public void SetInstructions(string instructions)
    {
        Instructions.text = instructions;
    }

    public void SetTrivia(string triviains)
    {
        triviatext.text = triviains;
    }


    private void OnDisable()
    {
        LockOnButton.onClick.RemoveAllListeners();
        CheckButton.onClick.RemoveAllListeners();
        NextLevel.onClick.RemoveAllListeners();
        MainMenu.onClick.RemoveAllListeners();
        Quit.onClick.RemoveAllListeners();
        QuitBeatTheGame.onClick.RemoveAllListeners();
        WinQuit.onClick.RemoveAllListeners();
        Resume.onClick.RemoveAllListeners();
        ResetButton.onClick.RemoveAllListeners();
        SaveButton.onClick.RemoveAllListeners();
    }
    public void LockOn()
    {
        OnLockOn?.Invoke();
        CheckButton.interactable = true;
    }
    
    public void MainMenuSet()
    {
        mainMenuPanel.SetActive(true);
        paused = true;
    }
    public void NextLevelClick()
    {
        LockOnButton.interactable = true;
        CheckButton.interactable = false;
        winPanel.SetActive(false);
        OnPressNextLevel?.Invoke();
    }
    public void ResumeGame()
    {
        mainMenuPanel.SetActive(false);
        OnPressResume?.Invoke();
        paused = false;
    }
    public void DisplayWinScreen()
    {
        LockOnButton.interactable = false;
        CheckButton.interactable = false;
        winPanel.SetActive(true);
    }
    public void DisplayBeatTheGameScreen()
    {
        LockOnButton.interactable = false;
        CheckButton.interactable = false;
        beatTheGamePanel.SetActive(true);
    }
    public void TriggerTryAgain()
    {
        StartCoroutine(TryAgainShow());
    }
    IEnumerator TryAgainShow()
    {
        tryagainLetters.SetActive(true);
        yield return new WaitForSeconds(5f);
        tryagainLetters.SetActive(false);
    }
    public void DisplayTimeUpdate()
    {
        TimeDisplay.text = $"{_minutes:D2}:{_seconds:D2}";
    }
    public void ResetTime()
    {
        _seconds = 0;
        _minutes = 0;
        DisplayTimeUpdate();
    }
    public void SetTime(int minutes, int seconds)
    {
        _seconds = seconds;
        _minutes = minutes;
        DisplayTimeUpdate();
    }

    public TimeData GetTime()
    {
        TimeData timetoSave = new TimeData()
        {
            seconds = _seconds,
            minutes = _minutes
        };
        return timetoSave;
    }
}
