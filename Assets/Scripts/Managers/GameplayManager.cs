using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    #region Private Variables
    float gameStartTime = 5f;
    float startTimer = 0f;
    private float distanceScore = 0f;
    private float bonusScore = 0f;
    private StatsManager StatManager;
   
    
    
    #endregion

    #region Public Variables

    public static GameplayManager Instance;
    public Animator PauseSpriteAnimator;
    public GameObject GameOverPanel;

    public delegate void StateChange();
    public static event StateChange OnGameOver;
    public static event StateChange OnGameStart;
    public PlayerMainScript PlayerReference;

    [Header("Josh")]
    public PlayerAnimatorScript JoshCharacter;
    public GameObject JoshBG;
    public AnimatorController JoshAnimatorUI;

    [Header("Shivali")]
    public PlayerAnimatorScript ShivaliCharacter;
    public GameObject ShivaliBG;
    public AnimatorOverrideController ShivaliAnimatorUI;

    [Header("Yunise")]
    public PlayerAnimatorScript YuniseCharacter;
    public GameObject YuniseBG;
    public AnimatorOverrideController YuniseAnimatorUI;

    [Header("Lou")]
    public PlayerAnimatorScript LouCharacter;
    public GameObject LouBG;
    public AnimatorOverrideController LouAnimatorUI;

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
        StatManager = GetComponent<StatsManager>();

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
                PauseSpriteAnimator.runtimeAnimatorController = JoshAnimatorUI;

                break;

            case (int)PlayerMainScript.PlayableCharacters.Shivali:
                PlayerReference.playerAnimator = ShivaliCharacter;
                ShivaliCharacter.gameObject.SetActive(true);
                ShivaliBG.SetActive(true);
                PauseSpriteAnimator.runtimeAnimatorController = ShivaliAnimatorUI;
                break;

            case (int)PlayerMainScript.PlayableCharacters.Yunise:
                PlayerReference.playerAnimator = YuniseCharacter;
                YuniseCharacter.gameObject.SetActive(true);
                YuniseBG.SetActive(true);
                PauseSpriteAnimator.runtimeAnimatorController = YuniseAnimatorUI;
                break;

            case (int)PlayerMainScript.PlayableCharacters.Lou:
                PlayerReference.playerAnimator = LouCharacter;
                LouCharacter.gameObject.SetActive(true);
                LouBG.SetActive(true);
                PauseSpriteAnimator.runtimeAnimatorController = LouAnimatorUI;
                break;
            default:
                PlayerReference.playerAnimator = JoshCharacter;
                JoshCharacter.gameObject.SetActive(true);
                PauseSpriteAnimator.runtimeAnimatorController = JoshAnimatorUI;
                JoshBG.SetActive(true); break;


        }
    }
    private void CalculateScore()
    {
        distanceScore = TimeManager.Instance.GetSeconds();
        GamePlayUI.Instance.UpdateScoreDisplay((int)FinalScore);
        //Debug.Log($"New Score {(int)FinalScore}");
    }

    public void UpdateBoarKills() => StatManager.UpdateBoarKills();

    public void UpdateBeeKills() => StatManager.UpdateBeeKills();

    public void UpdateCoinsCollected() => StatManager.UpdateCoinsCollected();

    public StatsData GetStatsData() => StatManager.GetStats();
    private void UpdateDistanceTravelled(float  distanceTravelled) => StatManager.UpdateDistanceTravelled(distanceTravelled);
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
        Invoke(nameof(ToggleGameOverPanel), 2f);
        UpdateDistanceTravelled(distanceScore - gameStartTime);
        Debug.Log("Game Over");
        OnGameOver();
    }
    private void ToggleGameOverPanel() => GameOverPanel.SetActive(true);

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
