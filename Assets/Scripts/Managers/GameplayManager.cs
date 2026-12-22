using System.Collections.Generic;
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
    public PlayerMainScript PlayerReference;

    [Header("Josh")]
    public PlayerAnimatorScript JoshCharacter;
    public GameObject JoshBG;

    [Header("Shivali")]
    public PlayerAnimatorScript ShivaliCharacter;
    public GameObject ShivaliBG;

    [Header("Yunise")]
    public PlayerAnimatorScript YuniseCharacter;
    public GameObject YuniseBG;

    [Header("Lou")]
    public PlayerAnimatorScript LouCharacter;
    public GameObject LouBG;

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
    private void SetupCharacterOnSpawn()
    {
        int currentChar = PlayerPrefs.GetInt(GameConstants.PlayerPrefConstants.CHAR_SELECT, 0);

        currentChar = (int)PlayerMainScript.PlayableCharacters.Lou;
        JoshCharacter.gameObject.SetActive(false);
        JoshBG.SetActive(false);
        ShivaliCharacter.gameObject.SetActive(false);
        ShivaliBG.SetActive(false);
        YuniseCharacter.gameObject.SetActive(false);
        YuniseBG.SetActive(false);
        LouCharacter.gameObject.SetActive(false);
        LouBG.SetActive(false);

        switch (currentChar)
        {
            case ((int)PlayerMainScript.PlayableCharacters.Josh):

                PlayerReference.playerAnimator = JoshCharacter;
                JoshCharacter.gameObject.SetActive(true);
                JoshBG.SetActive(true);

                break;

            case (int)PlayerMainScript.PlayableCharacters.Shivali:
                PlayerReference.playerAnimator = ShivaliCharacter;
                ShivaliCharacter.gameObject.SetActive(true);
                ShivaliBG.SetActive(true);
                break;

            case (int)PlayerMainScript.PlayableCharacters.Yunise:
                PlayerReference.playerAnimator = YuniseCharacter;
                YuniseCharacter.gameObject.SetActive(true);
                YuniseBG.SetActive(true);
                break;

            case (int)PlayerMainScript.PlayableCharacters.Lou:
                PlayerReference.playerAnimator = LouCharacter;
                LouCharacter.gameObject.SetActive(true);
                LouBG.SetActive(true);
                break;
            default:
                PlayerReference.playerAnimator = JoshCharacter;
                JoshCharacter.gameObject.SetActive(true);
                JoshBG.SetActive(true); break;

        }
    }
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
        SetupCharacterOnSpawn();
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
