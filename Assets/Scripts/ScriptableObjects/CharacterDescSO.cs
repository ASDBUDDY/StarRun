using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Scriptable Objects / CharacterDescSO")]

public class CharacterDescSO : ScriptableObject
{
    public List<CharacterDescClass> CharDescDataList;

    public CharacterDescClass GetDescData(PlayerMainScript.PlayableCharacters playable)
    {
        foreach (CharacterDescClass Desc in CharDescDataList)
        {
            if (Desc.PlayerType == playable)
                return Desc;

        }

        return CharDescDataList[0];
    }
}

[System.Serializable]
public class CharacterDescClass
{
    public string TitleName;
    public PlayerMainScript.PlayableCharacters PlayerType;
    public string DescText;
    public string AbilityText;
    
}
