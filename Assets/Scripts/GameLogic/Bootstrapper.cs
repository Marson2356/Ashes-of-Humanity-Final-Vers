using System;
using System.Collections;
using Ami.BroAudio;
using DefaultNamespace.Saving;
using DG.Tweening;
using GameLogic;
using StaticData;
using UI.MVVM;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Bootstrapper : MonoBehaviour
{
   [Header("SFX")]
   [SerializeField] private SoundID _BGM = default;
   [SerializeField] private SoundID _gameBGM = default;
   [SerializeField] private SoundID _clickSound = default;
   [SerializeField] private SoundID _structurePlacmentSound = default;
   [SerializeField] private SoundID _CancelStructurePlacementBGM = default;
   [SerializeField] private SoundID _turretSound = default;
   [Header("Fade")]
   [SerializeField] private Image _fadeImage;
   [SerializeField] private float _fadeDuration;
   
   public SaveData CurrentSaveData = new SaveData();
   
   public static Bootstrapper Instance { get; private set; }
   
   public event System.Action OnGameSceneLoaded;
   public event Action OnNewGameStarted;
   

   private void Awake()
   {
      if (Instance == null)
      {
         Instance = this;
         DontDestroyOnLoad(gameObject);
         CurrentSaveData = new SaveData();
         PlayBGM();
      }
      else
      {
         Destroy(gameObject);
      }
   }

   private IEnumerator Start()
   {
      yield return SceneManager.LoadSceneAsync((int)Scenes.Game);
      StartCoroutine(ChangeScene((int)Scenes.MainMenu));
   }

   private void PlayBGM() => BroAudio.Play(_BGM).OnEnd(OnBGMEnded);

   public void OnSceneChange(int index) => StartCoroutine(ChangeScene(index));

   private IEnumerator ChangeScene(int sceneIndex)
   {
      FindFadeImage();
      if (_fadeImage != null)
      {
         _fadeImage.gameObject.SetActive(true);
         yield return _fadeImage.DOFade(1f, _fadeDuration).WaitForCompletion();
      }

      AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
      while (!asyncLoad.isDone)
      {
         yield return null;
      }

      yield return new WaitForSeconds(0.5f);
      FindFadeImage();

      if (_fadeImage != null)
         yield return _fadeImage.DOFade(0f, _fadeDuration).WaitForCompletion();

      if (sceneIndex == (int)Scenes.Game)
      {
         OnGameSceneLoaded?.Invoke();
      }
   }


   private void FindFadeImage()
   {
      GameObject fadeObject = GameObject.Find("FadeImage");
      if (fadeObject != null)
      {
         _fadeImage = fadeObject.GetComponent<Image>();
      }

      if (fadeObject != null)
      {
         Debug.Log("FadeImage was found");
      }
      else
      {
         Debug.Log("FadeImage was not found");
      }
     
   }

   private IEnumerator LoadMainScene()
   {
      yield return new WaitForSeconds(0.5f);
      OnSceneChange((int)Scenes.MainMenu);
   }

   public void LoadGame()
   {
      CurrentSaveData = SaveSystem.LoadGame();
   }


   public void NewGame()
   {
      CurrentSaveData = new SaveData();
      PlayerPrefs.DeleteAll();
      OnNewGameStarted?.Invoke();
   }
   
   public void LoadGameAndScene()
   {
      LoadGame();
      OnSceneChange((int)Scenes.Game);
   }


   public void SaveGame(ResourceViewModel resourceViewModel)
   {
      resourceViewModel.SaveResources();
      SaveSystem.SaveGame(CurrentSaveData);
   }

   private void OnMusicEnd(SoundID sound)
   {
      if (sound == _gameBGM)
      {
         BroAudio.Play(_gameBGM);
      }
   }

   private void OnBGMEnded(SoundID sound)
   {
      if (sound == _BGM)
      {
         BroAudio.Play((_BGM));
      }
   }

   public void OnStructurePlacement()
   {
      BroAudio.Play(_structurePlacmentSound);
   }

   public void OnStructurePlacementCancel()
   {
      BroAudio.Play(_CancelStructurePlacementBGM);
   }

   public void OnClick()
   {
      BroAudio.Play(_clickSound);
   }
   
}
