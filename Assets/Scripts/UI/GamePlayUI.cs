using TMPro;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
    public static GamePlayUI Instance;
    public GameObject PausePanel;

    public TextMeshProUGUI ScoreDisplay;

    #region Base Functions
    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }

    }
   

    #endregion

    #region Class Functions

    public void UpdateScoreDisplay(int score) => ScoreDisplay.text = score.ToString();

    public void OnPause()
    {
        if (GameplayManager.Instance.CurrentState == GameplayManager.GameState.Gameplay)
        {
            TimeManager.Instance.PauseGame(true);
            PausePanel.SetActive(true);
        }
        
    }


    #endregion
}
