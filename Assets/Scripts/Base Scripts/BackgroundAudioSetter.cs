using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundAudioSetter : AudioSetterBaseScript
{
    public override void CheckForVolumeSettings() => SetAudioVol(PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.BGM_VOLUME, 0.8f));
}
