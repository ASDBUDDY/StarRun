using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AudioSetterBaseScript : MonoBehaviour
{
    private AudioSource audioSource;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    protected void Start()
    {
        CheckForVolumeSettings();
    }
    public void SetAudioVol(float vol) => audioSource.volume = Mathf.Clamp01(vol);

    public abstract void CheckForVolumeSettings();

}
