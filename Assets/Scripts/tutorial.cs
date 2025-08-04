using UnityEngine;

public class tutorial : MonoBehaviour
{
    public GameObject tuts;

    private void Start()
    {
        if (GameManager.currentLevel <= 0)
        {
            
            tuts.SetActive(true);
        } else
        {
            tuts.SetActive(false);
        }
        
    }

    public void Skipthis()
    {
        tuts.SetActive(false);
    }
}
