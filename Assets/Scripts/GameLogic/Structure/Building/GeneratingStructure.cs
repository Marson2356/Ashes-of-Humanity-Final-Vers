using System.Collections;
using Configs;
using GameLogic;
using UI.MVVM;
using UnityEngine;
using Zenject;

public class GeneratingStructure : MonoBehaviour
{
   [Inject]
   private ResourceViewModel _vm;
   [SerializeField] private StructuresSO _config;
   [SerializeField] private Structure structure;

   private void Start()
   {
      structure = GetComponent<Structure>();
      if (GetComponent<StructurePreviewMarker>() != null)
      {
         enabled = false; 
         return;
      }
      if (_config.isGenerativeStructure)
         StartCoroutine(GenerateResourceCaroutine());
   }

   private IEnumerator GenerateResourceCaroutine()
   {
      while (true)
      {
         yield return new WaitForSeconds(_config.generationInterval);
         TryGenerateResource();
      }
   }

   private void TryGenerateResource()
   {
      foreach (var item in _config.inputResources)
      {
         if(_vm.Get(item.InputResourceType) < item.InputResourceAmount)
            return;
      }

      foreach (var item in _config.inputResources)
      {
         _vm.Substract(item.InputResourceType,item.InputResourceAmount * structure.GetStructureWorkers());
      }

      foreach (var item in _config.outputResources)
      {
         _vm.Add(item.OutputResourceType, item.OutputAmount * structure.GetStructureWorkers());
      }
   }
}
