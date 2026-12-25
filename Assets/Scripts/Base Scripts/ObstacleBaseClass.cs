using System.Runtime.Serialization;
using UnityEngine;

public class ObstacleBaseClass : MonoBehaviour
{
    public ObstacleType Type;
   
    public bool IsBounceable {  get; private set; }
    public bool IsDead {get; private set; }

    public int PointsWorth { get; private set; }

    Rigidbody2D rb;
    Vector2 prevVelocity;
    private Animator ObstacleAnimator;

    private static string Dead = "IsDead";
    private int die = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
   {
        InitializeObstacleData();
   }

    private void OnEnable()
    {
        GameplayManager.OnGameOver += OnGameOver;
        
       
    }
    private void OnDisable()
    {
        GameplayManager.OnGameOver -= OnGameOver;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ObstacleAnimator = GetComponentInChildren<Animator>();
        die = Animator.StringToHash(Dead);
    }
    protected void InitializeObstacleData()
    {
        ObstacleData newData = ObstacleManager.Instance.GetData(Type);
        IsBounceable = newData.IsBounceable;
        IsDead = false;
        PointsWorth = newData.PointsWorth;
      
        
    }
    public void OnGameOver()
    {
        rb.linearVelocity = Vector2.zero;
        if(ObstacleAnimator)
            ObstacleAnimator.enabled = false;
    }

    public void OnPauseCall(bool pause)
    {
        pause = TimeManager.Instance.TimePaused;

        if (pause)
        {
            prevVelocity = rb.linearVelocity;
            rb.linearVelocity = Vector2.zero;
            ObstacleAnimator.enabled=false;

        }
        else
        {
            rb.linearVelocity = prevVelocity;
            ObstacleAnimator.enabled = true;
        }
    }
    public void DestroyObstacle()
    {
        ObstacleManager.Instance.DespawnObstacle(this);
        IsDead = false;
    }
    public void OnBounced()
    {
       
        if (IsBounceable)
        {
            IsDead = true;
            if (ObstacleAnimator)
                if (Type == ObstacleType.Flying)
                    GameplayManager.Instance.UpdateBeeKills();
                else if (Type == ObstacleType.Monster)
                    GameplayManager.Instance.UpdateBoarKills();

                else { }

                PointsPopUpManager.Instance.SpawnPopUp(PointsWorth.ToString(), this.transform.position);
                GameplayManager.Instance.UpdateBonusScore(PointsWorth);
                ObstacleAnimator.SetTrigger(die);
            
        }
    }
    public void OnTriggerEnter2D(Collider2D collision) 
    { 
        if (collision.gameObject.layer == GameConstants.Layers.DESPAWN_LAYER)
        {
            DestroyObstacle();
        }
    }

    public enum ObstacleType
    {
        Ground,
        Flying,
        Ledge,
        Monster
    }
}
