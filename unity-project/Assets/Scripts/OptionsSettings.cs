using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsSettings : MonoBehaviour
{
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;

    private Resolution[] availableResolutions;

    void Start()
    {
        LoadResolutions();

        fullscreenToggle.isOn = Screen.fullScreen;

        resolutionDropdown.onValueChanged.AddListener(ChangeResolution);
        fullscreenToggle.onValueChanged.AddListener(ChangeFullscreen);
    }

    void LoadResolutions()
    {
        availableResolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < availableResolutions.Length; i++)
        {
            string option = availableResolutions[i].width + " x " +
                            availableResolutions[i].height;

            if (!options.Contains(option))
            {
                options.Add(option);

                if (availableResolutions[i].width == Screen.width &&
                    availableResolutions[i].height == Screen.height)
                {
                    currentResolutionIndex = options.Count - 1;
                }
            }
        }

        if (options.Count == 0)
        {
            options.Add(Screen.width + " x " + Screen.height);
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    void ChangeResolution(int index)
    {
        if (availableResolutions.Length == 0)
            return;

        List<Resolution> uniqueResolutions = new List<Resolution>();

        foreach (Resolution resolution in availableResolutions)
        {
            bool alreadyExists = false;

            foreach (Resolution existing in uniqueResolutions)
            {
                if (existing.width == resolution.width &&
                    existing.height == resolution.height)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
                uniqueResolutions.Add(resolution);
        }

        if (index < uniqueResolutions.Count)
        {
            Resolution selected = uniqueResolutions[index];

            Screen.SetResolution(
                selected.width,
                selected.height,
                Screen.fullScreen
            );
        }
    }

    void ChangeFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}

