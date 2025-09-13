using System.Collections.Generic;
using Configs;
using GameLogic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CreateChildBuild : MonoBehaviour
{
   
   [Header("StructuresSO")]
   [SerializeField] private List<StructuresSO> _structuresResourse = new();
   [SerializeField] private List<StructuresSO> _structuresResident = new();
   [SerializeField] private List<TurretSO> _structuresWeapon = new();
   [SerializeField] private List<StructuresSO> _structuresDecoration = new();
   
   [Header("Btn_SetStructure")]
   [SerializeField] private Button _structuresResourseSetButton;
   [SerializeField] private Button _structuresResidentSetButton;
   [SerializeField] private Button _structuresWeaponSetButton;
   [SerializeField] private Button _structuresDecorationSetButton;
   
   [FormerlySerializedAs("_buildingPrefab")]
   [Header("")]
   [SerializeField] private StructuresUI structuresUIPrefab;
   [Header("")]
   [SerializeField] private GameObject _parent;
   
   private List<GameObject> _createChildren = new();
   
   private List<Button> _allButtons = new();

   private void Awake()
   {
       _allButtons.Add(_structuresResourseSetButton);
       _allButtons.Add(_structuresResidentSetButton);
       _allButtons.Add(_structuresWeaponSetButton);
       _allButtons.Add(_structuresDecorationSetButton);
    
       _structuresResourseSetButton.onClick.AddListener(() => OnClickButton(_structuresResourse, _structuresResourseSetButton));
       _structuresResidentSetButton.onClick.AddListener(() => OnClickButton(_structuresResident, _structuresResidentSetButton));
    
       _structuresWeaponSetButton.onClick.AddListener(() => OnClickButton(_structuresWeapon.ConvertAll(x => (StructuresSO)x), _structuresWeaponSetButton));
    
       _structuresDecorationSetButton.onClick.AddListener(() => OnClickButton(_structuresDecoration, _structuresDecorationSetButton));

       CreateChildrenUI(_structuresResourse);
    
       SetActiveButton(_structuresResourseSetButton);
   }

   private void DestroyChildrenUI()
   {
       foreach (var child in _createChildren)
       {
           if (child != null)
               Destroy(child);
       }
       _createChildren.Clear();
   }

   private void CreateChildrenUI(List<StructuresSO> structures)
   {
       DestroyChildrenUI();

       for (int i = 0; i < structures.Count; i++)
       {
           if (structures[i] == null) continue;

           StructuresUI newStructuresUI = Instantiate(structuresUIPrefab, _parent.transform);
           newStructuresUI.SetBuildingUI(structures[i]);
           _createChildren.Add(newStructuresUI.gameObject); 
       }  
   }


   private void OnClickButton(List<StructuresSO> structures, Button clickedButton)
   {
      DestroyChildrenUI();
      CreateChildrenUI(structures);
      
      SetActiveButton(clickedButton);
   }

   private void SetActiveButton(Button activeButton)
   {
       foreach (var btn in _allButtons)
           btn.interactable = true;
       
       activeButton.interactable = false;
   }
}
