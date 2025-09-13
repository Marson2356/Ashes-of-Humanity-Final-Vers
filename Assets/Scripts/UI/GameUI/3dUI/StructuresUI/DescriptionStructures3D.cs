using System;
using System.Collections;
using System.Collections.Generic;
using Configs;
using DG.Tweening;
using GameLogic;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine;
using GameLogic;
using UnityEngine.EventSystems;

public class DescriptionStructures3D : MonoBehaviour
{
    #region All Text
    [Header("Apdate Text")]
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _countWorkersText;
    #endregion

    [SerializeField] private StructuresSO Test;
     
    [SerializeField] private List<ResoesesDescription3D> ResoesesOutput = new();
    [SerializeField] private TextMeshProUGUI ResoesesOutputNone;
    [SerializeField] private List<ResoesesDescription3D> ResoesesInput = new();
    [SerializeField] private TextMeshProUGUI ResoesesInputNone;
    
    [Header("Buttons")]
    [SerializeField] private Button _setCountWorkersButton;
    [SerializeField] private SpriteRenderer _spriteRendererButton;
    
    [Header("InputField")]
    [SerializeField] private TMP_InputField _inputField;
    [SerializeField] private TextMeshProUGUI _chatText;
    
    private Structure _config;

    public bool _isActive { get; private set; }

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private List<SpriteRenderer> _sprites = new();
    
    private int _countWorkers;

    #region All Sprite
    [Header("Sprites")]
    [SerializeField] private Sprite _metalsSprite;
    [SerializeField] private Sprite _coalsSprite;
    [SerializeField] private Sprite _energysSprite;
    [SerializeField] private Sprite _woodsSprite;
    [SerializeField] private Sprite _watersSprite;
    [SerializeField] private Sprite _uraniumsSprite;
    [SerializeField] private Sprite _foodsSprite;
    [SerializeField] private Sprite _peoplesSprite;
    [SerializeField] private Sprite _researchPointsSprite;
    [SerializeField] private Sprite _nonePeopleSprite;
    [SerializeField] private Sprite _peopleSprite;
    [SerializeField] private Sprite _peoplesTwoSprite;
    [SerializeField] private Sprite _PeoplesTreeSprite;
    #endregion
    
    private void Awake()
    {
        _isActive = false;
        gameObject.SetActive(_isActive);
        
        _canvasGroup.DOFade(0, 0);
        foreach (var SVG in _sprites)
            SVG.DOFade(0, 0);
        
        _setCountWorkersButton.onClick.AddListener(SetPeopleOnWorkOnClick);
        _inputField.onEndEdit.AddListener(SetPeopleOnWorkOnWrite);
        
        SkillPlayerPrefs.ApdateSkill += ApdateDescription;
    }
    
    private void OnDestroy()
    {
        _setCountWorkersButton.onClick.RemoveAllListeners();
        _inputField.onEndEdit.RemoveAllListeners();
        
        SkillPlayerPrefs.ApdateSkill -= ApdateDescription;
    }

    private void ApdateDescription()
    {
        if (_config != null)
            SetDescription(_config);
    }

    public void SetDescription(Structure structure)
    {
        if (_config != null)
        {
            _config.OnTakeDamage -= SetHealthText;
            _config.OnDestroyStructure -= HideDescriptionStructures;
        }
        
        _config = structure;
        _config.OnTakeDamage += SetHealthText;
        _config.OnDestroyStructure += HideDescriptionStructures;
        
        ResetResorces();
        
        SetNameText();
        SetHealthText();
        SetDescriptionText();
        SetCountWorker();
        
        SetMaxWorkerText();
        SetSpriteAndTextWorkers();

        SetInputResorse(structure.GetStructure().inputResources);
        SetOutputResorse(structure.GetStructure().outputResources);
    }
    
    private void SetPeopleOnWorkOnWrite(string userInput)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (!string.IsNullOrWhiteSpace(userInput))
            {
                _countWorkers = Math.Clamp(int.Parse(userInput),-1, _config.GetStructureMaxWorkers());
                _chatText.text += userInput;
                _inputField.text = "";
                _inputField.ActivateInputField();
            }
        }
        SetSpriteAndTextWorkers();
    }

    private void SetPeopleOnWorkOnClick()
    {
        _countWorkers++;
        
        if (_config.GetStructureMaxWorkers() < _countWorkers)
            _countWorkers = 0;
        
        SetSpriteAndTextWorkers();
    }

    private void SetSpriteAndTextWorkers()
    {
        _inputField.text = _countWorkers.ToString();
        _chatText.text = _countWorkers.ToString();
        
        _config.SetStructureWorkers(_countWorkers);
        
        switch (_countWorkers)
        {
            case 0:
                _spriteRendererButton.sprite =  _peopleSprite;
                break;
            case 1:
                _spriteRendererButton.sprite =  _peopleSprite;
                break;
            case 2:
                _spriteRendererButton.sprite =  _peoplesTwoSprite;
                break;
            case 3:
                _spriteRendererButton.sprite =  _PeoplesTreeSprite;
                break;
            default:
                _spriteRendererButton.sprite = _PeoplesTreeSprite;
                break;
        }
    }
    
    private void SetMaxWorkerText() 
    {
        if ( _config.GetStructureMaxWorkers() > 1)
        {
            _countWorkersText.text = ":" + _config.GetStructureMaxWorkers();
            _setCountWorkersButton.gameObject.SetActive(true); 
            _inputField.gameObject.SetActive(true);
        }
        else
        {
            _countWorkersText.text = ":1";
            _setCountWorkersButton.gameObject.SetActive(false); 
            _inputField.gameObject.SetActive(false);
        }
    }

    private void SetInputResorse( List<StructureInputStruct> resorces)
    {
        if (resorces.Count == 0)
            ResoesesInputNone.gameObject.SetActive(true);
        else
            for(int i = 0; i < resorces.Count; i++)
            {
                ResoesesInput[i].gameObject.SetActive(true);
                ResoesesInput[i]._AmountResorse.text = resorces[i].InputResourceAmount.ToString();
            
                setSpriteWithResorceType(resorces[i].InputResourceType, ResoesesInput[i]._sprite);
            }
            
    }
    
    private void SetOutputResorse( List<StructureOutputStructure> resorces)
    {
        if (resorces.Count == 0)
            ResoesesOutputNone.gameObject.SetActive(true);
        else
            for (int i = 0; i < resorces.Count; i++)
            {
                ResoesesOutput[i].gameObject.SetActive(true);
                ResoesesOutput[i]._AmountResorse.text = resorces[i].OutputAmount.ToString();

                setSpriteWithResorceType(resorces[i].OutputResourceType, ResoesesOutput[i]._sprite);
            }
           
    }

    private void setSpriteWithResorceType(ResourceType resourceType, SpriteRenderer sprite)
    {
        switch (resourceType)
        {
            case ResourceType.Energy:
                sprite.sprite = _energysSprite;
                break;
            case ResourceType.Wood:
                sprite.sprite = _woodsSprite;
                break;
            case ResourceType.Coal:
                sprite.sprite = _coalsSprite;
                break;
            case ResourceType.Food:
                sprite.sprite = _foodsSprite;
                break;
            case ResourceType.People:
                sprite.sprite = _peoplesSprite;
                break;
            case ResourceType.Metal:
                sprite.sprite = _metalsSprite;
                break;
            default:
                Debug.Log("Not supported resource type");
                break;
        }
    }

    private void ResetResorces()
    {
        foreach (var obj in ResoesesOutput)
            obj.gameObject.SetActive(false);
        
        foreach (var obj in ResoesesInput)
            obj.gameObject.SetActive(false);
        
        ResoesesOutputNone.gameObject.SetActive(false);
        ResoesesInputNone.gameObject.SetActive(false);
    }

    public IEnumerator ShowDescriptionStructures(Structure structure , Transform position)
    {
        Debug.Log("Show Description structures");   
        if (_isActive)
        {
            HideDescriptionStructures();
            yield return new WaitForSecondsRealtime(0.4f);
        }
        
        SetDescription(structure);
        
        gameObject.transform.position = position.position;
        
        _isActive = true;
        gameObject.SetActive(true);
        
        _canvasGroup.DOFade(1,0.3f);

        foreach (var SVG in _sprites)
        {
            SVG.DOFade(1,0.3f);
        }
    }
    
    public void HideDescriptionStructures()
    {
        _canvasGroup.DOFade(0, 0.3f);

        foreach (var SVG in _sprites) 
            SVG.DOFade(0, 0.3f);
        
        _isActive = false;
        DOVirtual.DelayedCall(0.3f, () => gameObject.SetActive(_isActive));
    }
    
    private void SetNameText() => 
        _nameText.text = _config.GetStructure().structureName;
    
    private void SetHealthText() => 
        _hpText.text = "Hp:" + _config.GetCurrentHealth();
    
    private void SetDescriptionText() => 
        _descriptionText.text = "Description:" + _config.GetStructure().description;
    
    private void SetCountWorker() =>
        _countWorkers = _config.GetStructureWorkers();

}
