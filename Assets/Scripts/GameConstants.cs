using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameConstants : MonoBehaviour
{
    public static class Layers
    {
        public static int PLAYER_LAYER = 6;
        public static int ENEMY_LAYER = 8;
    }


    public static class PlayerPrefConstants
    {
        public static string BGM_VOLUME = "BGMVolume";
        public static string INGAME_VOLUME = "IngameVolume";
        public static string UI_VOLUME = "UIVolume";
        public static string RESPAWN_POINT = "RespawnPoint";
        public static string RESPAWN_LAST = "RespawnLast";
        public static string ABILITY_UNLOCK = "AbilityUnlocked";
        public static string GAUGE_UNLOCK = "GaugeUnlocked";
        public static string WALLET_CURRENCY = "WalletCurrency";
        public static string HEALTH_DATA = "Health_Value";
        public static string MANA_DATA = "Mana_Value";
        public static string DEATH_BAG = "Death_Bag";
        public static string DEATHBAG_X = "Death_Bag_X";
        public static string DEATHBAG_Y = "Death_Bag_Y";
        public static string DEATHBAG_AMOUNT = "Death_Bag_Amount";

    }

    public static class ControlSchemes
    {
        public const string KEYBOARD = "Keyboard";
        public const string GAMEPAD = "Gamepad";
    }

    public static class Interactables
    {
        public static string CHEST_ID = "ChestUnlock";
        
    }
}
