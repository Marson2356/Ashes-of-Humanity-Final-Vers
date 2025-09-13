using UnityEngine;

public class Test : MonoBehaviour
{
    public Material daySkybox;
    public Material nightSkybox;

    void Start()
    {
        // Set the initial skybox material
        RenderSettings.skybox = daySkybox;
    }

    void Update()
    {
        // Example: Toggle between day and night skyboxes based on user input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ToggleSkybox();
        }
    }

    void ToggleSkybox()
    {
        // Check the current skybox material and switch to the opposite
        if (RenderSettings.skybox == daySkybox)
        {
            RenderSettings.skybox = nightSkybox;
        }
        else
        {
            RenderSettings.skybox = daySkybox;
        }

        // Force the rendering settings to update
        DynamicGI.UpdateEnvironment();
    }
}
