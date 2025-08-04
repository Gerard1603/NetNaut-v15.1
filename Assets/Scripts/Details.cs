using UnityEngine;

public class Details : MonoBehaviour
{
    public GameObject[] Panels;

    // Start is called before the first frame update
    void Start()
    {
        foreach(GameObject tagged in Panels)
        {
            tagged.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Close()
    {
        foreach (GameObject tagged in Panels)
        {
            tagged.SetActive(false);
        }
    }

    public void Whichpanel(int i)
    {
        if (i == 0)
        {
            foreach (GameObject tagged in Panels)
            {
                tagged.SetActive(false);
                Panels[0].SetActive(true);
            }
        }

        if (i == 1)
        {
            foreach (GameObject tagged in Panels)
            {
                tagged.SetActive(false);
                Panels[1].SetActive(true);
            }
        }
    }
}
