using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class RenamingManager : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInputField;
    [SerializeField] Button RenameButton;

    public event Action<string> OnRename;

    private void Start()
    {
        RenameButton.onClick.AddListener(() => OnRename?.Invoke(nameInputField.text));
    }

}
