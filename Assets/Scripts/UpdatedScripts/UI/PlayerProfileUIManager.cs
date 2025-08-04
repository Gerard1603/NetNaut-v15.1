using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
public class PlayerProfileUIManager : MonoBehaviour
{
    [SerializeField] GameObject profileSelectionPanel;
    [SerializeField] Button Load;

    public event Action OnActivateProfileSelection;

    private void Start() 
    {
        Load.onClick.AddListener(OpenLoadSlots);
    }
    private void OnDisable()
    {
        Load.onClick.RemoveAllListeners();
    }

    public void OpenLoadSlots()
    {
        profileSelectionPanel.SetActive(true);
        OnActivateProfileSelection?.Invoke();
    }

    public void OpenProfileSelectionPanel(bool open)
    {

        profileSelectionPanel.SetActive(open);
    }

}
