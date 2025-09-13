using System;
using TMPro;
using UI;
using UI.MVVM;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class DevConsole : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [Inject] private ResourceViewModel _vm;


    void Awake()
    {
        Debug.Log("Injecting DevConsole...");
        ProjectContext.Instance.Container.Inject(this);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            HandleCommand(inputField.text);
            inputField.text = "";
            inputField.DeactivateInputField();
        }

        if (Input.GetKeyDown(KeyCode.BackQuote)) 
        {
            inputField.ActivateInputField();
        }
        
        if (_vm == null)
        {
            Debug.LogWarning("_vm is NULL!");
        }

    }

    void HandleCommand(string command)
    {

        string[] parts = command.Split(' ');
        if (parts.Length < 2)
        {
            Debug.LogWarning("Not enough parts");
            return;
        }

        string keyword = parts[0];
        if (!int.TryParse(parts[1], out int amount))
        {
            Debug.LogWarning("Invalid amount");
            return;
        }

        if (Enum.TryParse<ResourceType>(keyword, true, out var resourceType))
        {
            Debug.Log($"Parsed enum: {resourceType}, amount: {amount}");
            _vm.Add(resourceType, amount);


        }
        else
        {
            Debug.LogWarning($"Unknown resource: {keyword}");
        }
    }

}