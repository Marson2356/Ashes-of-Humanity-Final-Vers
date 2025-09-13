using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class KeyBindings : MonoBehaviour
{
    public Dictionary<string, KeyCode> keys = new Dictionary<string, KeyCode>();

    public Text forwardKey, backKey, leftKey, rightKey;

    private GameObject currentKey;

    void Start()
    {
        keys.Add("Forward", (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ForwardKey", "W")));
        keys.Add("Back", (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("BackKey", "S")));
        keys.Add("Left", (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("LeftKey", "A")));
        keys.Add("Right", (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("RightKey", "D")));

        forwardKey.text = keys["Forward"].ToString();
        backKey.text = keys["Back"].ToString();
        leftKey.text = keys["Left"].ToString();
        rightKey.text = keys["Right"].ToString();
    }

    void OnGUI()
    {
        if (currentKey != null)
        {
            Event e = Event.current;
            if (e.isKey)
            {
                keys[currentKey.name] = e.keyCode;
                currentKey.GetComponentInChildren<Text>().text = e.keyCode.ToString();
                currentKey = null;
            }
        }
    }

    public void ChangeKey(GameObject clickedKey)
    {
        currentKey = clickedKey;
    }

    public void SaveKeys()
    {
        foreach (var key in keys)
        {
            PlayerPrefs.SetString(key.Key + "Key", key.Value.ToString());
        }
        PlayerPrefs.Save();
    }
}
