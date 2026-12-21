using TMPro;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
    public static GamePlayUI Instance;

    public TextMeshProUGUI ScoreDisplay;

    #region Base Functions
    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #endregion

    #region Class Functions

    public void UpdateScoreDisplay(int score) => ScoreDisplay.text = score.ToString();
    #endregion
}
