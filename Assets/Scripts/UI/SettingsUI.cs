using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public MainMenuUI MainMenuRef;
    public Slider MusicSlider;
    public Slider SFXSlider;

    private Animator animator;

    public string ExitAnim;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    // Start is called before the first frame update
    void Start()
    {
        MusicSlider.value = PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME, 0.8f);
        SFXSlider.value = PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME, 0.8f);

        MusicSlider.Select();
        
    }

    public void OnMusicUpdate()
    {
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME, MusicSlider.value);
        MainMenuRef.ToggleBackgroundAudio();
    }

    public void OnSFXUpdate()
    {
        PlayerPrefs.SetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME, SFXSlider.value);
    }
    

    public void OnClose()
    {
        animator.Play(ExitAnim);
        MainMenuRef.OnStart();
    }
}
