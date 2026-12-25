using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{

    public TextMeshProUGUI FinalScoreText;
    public TextMeshProUGUI BeesText;
    public TextMeshProUGUI BoarText;
    public TextMeshProUGUI CoinText;

   
    public Button Retry;
    public bool LoadingScene = false;





   
    private void OnEnable()
    {

        Retry.Select();
        StatsData newStats = GameplayManager.Instance.GetStatsData();
        BeesText.text += newStats.BeeKills;
        BoarText.text += newStats.BoarKills;
        CoinText.text += newStats.CoinsCollected;
        FinalScoreText.text += GameplayManager.Instance.FinalScore;
    }







    public void OnQuit()
    {
        if (LoadingScene)
            return;

        SceneManager.LoadScene(0);

        LoadingScene = true;
    }

    public void OnRetry()
    {
        if (LoadingScene)
            return;

        SceneManager.LoadScene(1);

        LoadingScene = true;
    }


}
