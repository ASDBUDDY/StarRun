using System.Runtime.Serialization;
using UnityEngine;

public class ObstacleBaseClass : MonoBehaviour
{
    public ObstacleType Type;
    public bool IsBounceable {  get; private set; }
    public float SpawnHeight { get; private set; }

    Rigidbody2D rb;
    Vector2 prevVelocity;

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
    }
    protected void InitializeObstacleData()
    {
        ObstacleData newData = ObstacleManager.Instance.GetData(Type);
        IsBounceable = newData.IsBounceable;
        SpawnHeight = newData.SpawnHeight;
        
    }
    public void OnGameOver()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void OnPauseCall(bool pause)
    {
        pause = TimeManager.Instance.TimePaused;

        if (pause)
        {
            prevVelocity = rb.linearVelocity;
            rb.linearVelocity = Vector2.zero;

        }
        else
        {
            rb.linearVelocity = prevVelocity;
        }
    }


    public void OnTriggerEnter2D(Collider2D collision) 
    { 
        if (collision.gameObject.layer == GameConstants.Layers.DESPAWN_LAYER)
        {
            ObstacleManager.Instance.DespawnObstacle(this);
        }
    }
    public enum ObstacleType
    {
        Ground,
        Flying,
        //Monster
    }
}
