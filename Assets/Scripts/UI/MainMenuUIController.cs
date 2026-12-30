using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuUIController : MonoBehaviour
{
    private PanelRenderer _panelRenderer;
    private int _uiVersion = -1;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();

        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDestroy()
    {
        if (_panelRenderer != null)
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (version == _uiVersion)
            return;

        _uiVersion = version;

        Button playButton = root.Q<Button>("PlayButton");
        Button settingButton = root.Q<Button>("SettingButton");
        Button quitButton = root.Q<Button>("QuitButton");

        if (playButton != null)
        {
            playButton.clicked += OnPlayButtonClicked;
        }
        else
        {
            Debug.LogError("PlayButton Not Found");
            return;
        }

        if (settingButton != null)
        {
            settingButton.clicked += OnSettingButtonClicked;
        }
        else
        {
            Debug.LogError("SettingButton Not Found");
            return;
        }

        if (quitButton != null)
        {
            quitButton.clicked += OnQuitButtonClicked;
        }
        else
        {
            Debug.LogError("QuitButton Not Found");
            return;
        }

    }

    private void OnPlayButtonClicked()
    {
        Debug.Log("Play Button Clicked");
    }

    private void OnSettingButtonClicked()
    {
        Debug.Log("Setting Button Clicked");
    }

    private void OnQuitButtonClicked()
    {
        Debug.Log("Quit Button Clicked");
    }
}
