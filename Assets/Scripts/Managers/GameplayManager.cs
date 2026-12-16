using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    #region Private Variables
    float gameStartTime = 5f;
    float startTimer = 0f;
    #endregion

    #region Public Variables

    public static GameplayManager Instance;

    public bool IsGameRunning => CurrentState == GameState.Gameplay;
    
    
    public GameState CurrentState { get; private set; }
    #endregion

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
        InitialiseGame();

    }

    // Update is called once per frame
    void Update()
    {
        if(CurrentState == GameState.Intialize)
        {
            if (startTimer >= gameStartTime)
            {
                CurrentState = GameState.Gameplay;

            }
            else
                startTimer += TimeManager.Instance.DeltaTime;
        }
    }
    #endregion

    #region Class Functions

    private void InitialiseGame()
    {
        CurrentState = GameState.Intialize;
        startTimer = 0f;
    }

    public void CallEndGame()
    {
        CurrentState = GameState.GameOver;
    }
    #endregion
    public enum GameState
    {
        Intialize,
        Gameplay,
        Paused,
        GameOver
    }
}
