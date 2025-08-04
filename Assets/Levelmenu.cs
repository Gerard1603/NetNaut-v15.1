using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Levelmenu : MonoBehaviour
{
    [SerializeField] LevelTrackerScriptable levelTracker;
    [SerializeField] Button easyButton;
    [SerializeField] Button mediumButton;
    [SerializeField] Button hardButton;
    [SerializeField] GameObject easyLevels;
    [SerializeField] GameObject mediumLevels;
    [SerializeField] GameObject HardLevels;
    [SerializeField] ButtonLocker[] levelLock;

    private void Start()
    {

        if (Cheat.CheatBool == true)
        {
            CheatActivate();
        } else
        {
            LockLevels();
        }
    }

    public void LockLevels()
    {
        foreach(ButtonLocker lockers in levelLock)
        {
            lockers.CheckLevel(levelTracker.setLevel);
        }
    }

    public void CheatActivate()
    {
        foreach (ButtonLocker lockers in levelLock)
        {
            lockers.enabled = true;
        }

        Debug.Log("Cheat Activated");
    }

    public void StartFromBeginning()
    {
        levelTracker.savedMinutes = 0;
        levelTracker.savedSeconds = 0;
        levelTracker.setLevel = 0;
        SceneManager.LoadScene("GameplayScene");
    }
    public void OpenLevel(int levelId)
    {
        levelTracker.setLevel = levelId;
        SceneManager.LoadScene("GameplayScene");
    }
}
