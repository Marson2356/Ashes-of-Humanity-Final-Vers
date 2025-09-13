using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DaysCycleMeneger : MonoBehaviour
{
   [Range(0, 24)]
   [SerializeField] private float _timeOfDay = 12f;
   [SerializeField] private float _dayDuration = 120f;
   
   [SerializeField] private bool Time24Cycle;

   [SerializeField] private AnimationCurve SunCurve;
   [SerializeField] private AnimationCurve MoonCurve;
   [SerializeField] private AnimationCurve SkyboxCurve;

   [SerializeField] private Light _sun;
   [SerializeField] private Light _moon;

   [SerializeField] private Material _daySkybox;
   [SerializeField] private Material _nightSkybox;

   [SerializeField] private ParticleSystem _stars;

   private float _sunIntensity;
   private float _moonIntensity;
   
   [SerializeField] private Material _skyboxMat;
   [SerializeField] private float _deration;

   private string formattedTime;
   private void Start()
   {
      _sunIntensity = _sun.intensity;
      _moonIntensity = _moon.intensity;

      _timeOfDay = PlayerPrefsControler.GetTimeNumber;
   }
   private void Update()
   {
      _timeOfDay += Time.deltaTime * (24f / _dayDuration);
      if (_timeOfDay >= 24f)
      {
         _timeOfDay = 0f;
         PlayerPrefsControler.SetDayCount(PlayerPrefsControler.GetDayCount + 1);
      }

      float timePercent = _timeOfDay / 24f;
      
      SetRenderSettingsSun(_timeOfDay);

      SetLight(timePercent);

      if (Time24Cycle)
         SetGameTime24(_timeOfDay);
      else
         SetGameTime12(_timeOfDay);
   }
   private void OnDestroy()
   {
      PlayerPrefsControler.SetTimeNumber(_timeOfDay);
   }

   private void SetGameTime12(float _timeOfDay)
   {
      int hours = (int)_timeOfDay;
      int minutes = (int)((_timeOfDay - hours) * 60);
      
      
      if (_timeOfDay < 12)
         PlayerPrefsControler.SetGameTime( $"0{hours:D2}:{minutes:D2}");
      else if (_timeOfDay >= 12 && _timeOfDay <= 13)
         PlayerPrefsControler.SetGameTime( $"00:{minutes:D2}");
      else if (_timeOfDay >= 13 && _timeOfDay <= 14)
         PlayerPrefsControler.SetGameTime( $"01:{minutes:D2}");
      else if (_timeOfDay >= 14 && _timeOfDay <= 15)
         PlayerPrefsControler.SetGameTime( $"02:{minutes:D2}");
      else if (_timeOfDay >= 15 && _timeOfDay <= 16)
         PlayerPrefsControler.SetGameTime( $"03:{minutes:D2}");
      else if (_timeOfDay >= 16 && _timeOfDay <= 17)
         PlayerPrefsControler.SetGameTime( $"04:{minutes:D2}");
      else if (_timeOfDay >= 17 && _timeOfDay <= 18)
         PlayerPrefsControler.SetGameTime( $"05:{minutes:D2}");
      else if (_timeOfDay >= 18 && _timeOfDay <= 19)
         PlayerPrefsControler.SetGameTime( $"06:{minutes:D2}");
      else if (_timeOfDay >= 19 && _timeOfDay <= 20)
         PlayerPrefsControler.SetGameTime( $"07:{minutes:D2}");
      else if (_timeOfDay >= 20 && _timeOfDay <= 21)
         PlayerPrefsControler.SetGameTime( $"08:{minutes:D2}");
      else if (_timeOfDay >= 21 && _timeOfDay <= 22)
         PlayerPrefsControler.SetGameTime( $"09:{minutes:D2}");
      else if (_timeOfDay >= 22 && _timeOfDay <= 23)
         PlayerPrefsControler.SetGameTime( $"10:{minutes:D2}");
      else if (_timeOfDay >= 23 && _timeOfDay <= 24)
         PlayerPrefsControler.SetGameTime( $"11:{minutes:D2}");
   }
   private void SetGameTime24(float _timeOfDay)
   {
      int hours = (int)_timeOfDay;
      int minutes = (int)((_timeOfDay - hours) * 60);

      if (_timeOfDay >= 0 && _timeOfDay <= 1)
         PlayerPrefsControler.SetGameTime($"08:{minutes:D2}");
      else if (_timeOfDay >= 1 && _timeOfDay <= 2)
         PlayerPrefsControler.SetGameTime( $"09:{minutes:D2}");
      else if (_timeOfDay >= 2 && _timeOfDay <= 3)
         PlayerPrefsControler.SetGameTime( $"10:{minutes:D2}");
      else if (_timeOfDay >= 3 && _timeOfDay <= 4)
         PlayerPrefsControler.SetGameTime( $"11:{minutes:D2}");
      else if (_timeOfDay >= 4 && _timeOfDay <= 5)
         PlayerPrefsControler.SetGameTime( $"12:{minutes:D2}");
      else if (_timeOfDay >= 5 && _timeOfDay <= 6)
         PlayerPrefsControler.SetGameTime( $"13:{minutes:D2}");
      else if (_timeOfDay >= 6 && _timeOfDay <= 7)
         PlayerPrefsControler.SetGameTime( $"14:{minutes:D2}");
      else if (_timeOfDay >= 7 && _timeOfDay <= 8)
         PlayerPrefsControler.SetGameTime( $"15:{minutes:D2}");
      else if (_timeOfDay >= 8 && _timeOfDay <= 9)
         PlayerPrefsControler.SetGameTime( $"16:{minutes:D2}");
      else if (_timeOfDay >= 9 && _timeOfDay <= 10)
         PlayerPrefsControler.SetGameTime( $"17:{minutes:D2}");
      else if (_timeOfDay >= 10 && _timeOfDay <= 11)
         PlayerPrefsControler.SetGameTime( $"18:{minutes:D2}");
      else if (_timeOfDay >= 11 && _timeOfDay <= 12)
         PlayerPrefsControler.SetGameTime( $"19:{minutes:D2}");
      else if (_timeOfDay >= 12 && _timeOfDay <= 13)
         PlayerPrefsControler.SetGameTime( $"20:{minutes:D2}");
      else if (_timeOfDay >= 13 && _timeOfDay <= 14)
         PlayerPrefsControler.SetGameTime( $"21:{minutes:D2}");
      else if (_timeOfDay >= 14 && _timeOfDay <= 15)
         PlayerPrefsControler.SetGameTime( $"22:{minutes:D2}");
      else if (_timeOfDay >= 15 && _timeOfDay <= 16)
         PlayerPrefsControler.SetGameTime( $"23:{minutes:D2}");
      else if (_timeOfDay >= 16 && _timeOfDay <= 17)
         PlayerPrefsControler.SetGameTime( $"00:{minutes:D2}");
      else if (_timeOfDay >= 17 && _timeOfDay <= 18)
         PlayerPrefsControler.SetGameTime( $"01:{minutes:D2}");
      else if (_timeOfDay >= 18 && _timeOfDay <= 19)
         PlayerPrefsControler.SetGameTime( $"02:{minutes:D2}");
      else if (_timeOfDay >= 19 && _timeOfDay <= 20)
         PlayerPrefsControler.SetGameTime( $"03:{minutes:D2}");
      else if (_timeOfDay >= 20 && _timeOfDay <= 21)
         PlayerPrefsControler.SetGameTime( $"04:{minutes:D2}");
      else if (_timeOfDay >= 21 && _timeOfDay <= 22)
         PlayerPrefsControler.SetGameTime( $"05:{minutes:D2}");
      else if (_timeOfDay >= 22 && _timeOfDay <= 23)
         PlayerPrefsControler.SetGameTime( $"06:{minutes:D2}");
      else if (_timeOfDay >= 23 && _timeOfDay <= 24)
         PlayerPrefsControler.SetGameTime( $"07:{minutes:D2}");
   }
   
   private void SetLight(float timePercent)
   {
      _sun.transform.localRotation = Quaternion.Euler(timePercent * 360f, 180f, 0f);
      _moon.transform.localRotation = Quaternion.Euler(timePercent * 360f + 180f, 180f, 0f);
      
      _sun.intensity = _sunIntensity * SunCurve.Evaluate(timePercent);
      _moon.intensity = _moonIntensity * MoonCurve.Evaluate(timePercent);
   }
   private void SetRenderSettingsSun(float _timeOfDay)
   {
      if (_timeOfDay >= 0f && _timeOfDay < 12f)
      {
         RenderSettings.skybox = _daySkybox;
         RenderSettings.sun =  _sun;
      }
      else if (_timeOfDay >= 12f)
      {
         RenderSettings.skybox = _nightSkybox;
         RenderSettings.sun = _moon;
      }
   }
}

