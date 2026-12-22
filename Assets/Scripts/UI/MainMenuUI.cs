using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{

 
    public bool LoadingScene = false;
    public GameObject SettingsPage;
    public BackgroundAudioSetter BackgroundAudio;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = true;
    }

   
    public void PlayGame()
    {
        if (LoadingScene)
            return;

        SceneManager.LoadScene(1);

        LoadingScene = true;
    }

    public void StartNewGame()
    {
        if (LoadingScene)
            return;

        float BGM_vol = PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME);
        float Ingame_vol = PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME);
        float UI_vol = PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.UI_VOLUME);

        PlayerPrefs.DeleteAll();

        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME, BGM_vol);
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME, Ingame_vol);
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.UI_VOLUME, UI_vol);

        PlayGame();
    }

    public void CallQuit()
    {
        Application.Quit();
    }

    public void OnSettingsClick()
    {
        SettingsPage.SetActive(true);
    }
    public void ToggleBackgroundAudio()
    {
        BackgroundAudio.CheckForVolumeSettings();
    }

}
