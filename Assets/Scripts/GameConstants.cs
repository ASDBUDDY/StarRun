using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameConstants : MonoBehaviour
{
    public static class Layers
    {
        public static int PLAYER_LAYER = 6;
        public static int GROUND_LAYER = 7;
        public static int DESPAWN_LAYER = 8;
        public static int OBSTACLE_LAYER = 9;
        public static int COLLECTABLE_LAYER = 10;
    }

    public static class SortingLayers
    {
        public static string DEFAULT_LAYER = "Default";
        public static string BACKGROUND_LAYER = "Background";
        public static string GAMEPLAY_LAYER = "Gameplay";
        public static string FOREGROUND_LAYER = "Foreground";

        public enum SortLayer
        {
            BACKGROUND, GAMEPLAY, FOREGROUND
        };
    }


    public static class PlayerPrefConstants
    {
        public static string BGM_VOLUME = "BGMVolume";
        public static string INGAME_VOLUME = "IngameVolume";
        public static string UI_VOLUME = "UIVolume";
        public static string CHAR_SELECT = "CharSelect";
       
        public static string WALLET_CURRENCY = "WalletCurrency";
        public static string HEALTH_DATA = "Health_Value";
        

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
