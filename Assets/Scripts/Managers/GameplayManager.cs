using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    #region Private Variables
    float gameStartTime = 5f;
    float startTimer = 0f;
    private float distanceScore = 0f;
    private float bonusScore = 0f;
    
    
    #endregion

    #region Public Variables

    public static GameplayManager Instance;

    public delegate void StateChange();
    public static event StateChange OnGameOver;
    public static event StateChange OnGameStart;

    public float FinalScore
    {
        get
        {
            return distanceScore + bonusScore - gameStartTime;
        }
        private set
        {

        }
    }
    public bool IsGameRunning => CurrentState == GameState.Gameplay;
    
    
    public GameState CurrentState { get; private set; }
    public GameState PrevState { get; private set; }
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
                OnGameStart();

            }
            else
                startTimer += TimeManager.Instance.DeltaTime;
        }
        else if (CurrentState == GameState.Gameplay)
        {
            CalculateScore();
        }
        else
        {

        }
    }
    #endregion

    #region Class Functions

    private void CalculateScore()
    {
        distanceScore = TimeManager.Instance.GetSeconds();
        GamePlayUI.Instance.UpdateScoreDisplay((int)FinalScore);
        //Debug.Log($"New Score {(int)FinalScore}");
    }

    public void UpdateBonusScore(float score)
    {
        bonusScore += score;
    }
    private void InitialiseGame()
    {
        CurrentState = GameState.Intialize;
        startTimer = 0f;
    }

    public void CallEndGame()
    {
        CurrentState = GameState.GameOver;
        Debug.Log("Game Over");
        OnGameOver();
    }

    public void OnPauseCall(bool pause)
    {
        pause = TimeManager.Instance.TimePaused;

        if (pause)
        {
            PrevState = CurrentState;
            CurrentState = GameState.Paused;
        }
        else
        {
            CurrentState = PrevState;
        }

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
