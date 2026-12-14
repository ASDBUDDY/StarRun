using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngameAudioSetter : AudioSetterBaseScript
{
    public override void CheckForVolumeSettings() =>  SetAudioVol(PlayerPrefs.GetFloat(GameConstants.PlayerPrefConstants.INGAME_VOLUME, 0.8f));
    
       

    
}
