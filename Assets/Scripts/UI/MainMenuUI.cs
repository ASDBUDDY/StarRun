using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{

 
    public bool LoadingScene = false;
    public GameObject SettingsPage;
    public BackgroundAudioSetter BackgroundAudio;
    public CharacterDescSO CharacterDescRef;
    public GameObject CharacterSelectPanel;
    public GameObject CharSelectButton;
    public TextMeshProUGUI TitleText;
    public TextMeshProUGUI DescriptionText;
    public TextMeshProUGUI AbilityText;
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

        

        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME, BGM_vol);
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME, Ingame_vol);
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.UI_VOLUME, UI_vol);

        PlayGame();
    }

    public void OpenCharSelect()
    {
        CharacterSelectPanel.SetActive(true);
        var eventSystem = EventSystem.current;
        eventSystem.SetSelectedGameObject(CharSelectButton, new BaseEventData(eventSystem));
        ChangeSelection(2);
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

    public void ChangeSelection(int select)
    {

        CharacterDescClass newData = CharacterDescRef.GetDescData((PlayerMainScript.PlayableCharacters)select);

        TitleText.text = newData.TitleName;
        DescriptionText.text = newData.DescText;
        AbilityText.text = newData.AbilityText;

        PlayerPrefs.SetInt(GameConstants.PlayerPrefConstants.CHAR_SELECT, select);
        PlayerPrefs.Save();

       

       
    }

}
