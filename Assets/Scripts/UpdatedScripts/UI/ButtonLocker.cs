using UnityEngine.UI;
using UnityEngine;

public class ButtonLocker : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] int accessRequirement;

    [SerializeField] Button button;

    void Start()
    {
        button = GetComponent<Button>();
    }

    public void CheckLevel(int currentLevel)
    {
        button.interactable = (currentLevel >= accessRequirement);
        
    }
}
