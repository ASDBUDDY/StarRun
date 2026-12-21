using UnityEngine;

public class CollectableBaseClass : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 prevVelocity;
    private Animator coinAnimator;

    #region Base Functions

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        coinAnimator = GetComponent<Animator>();
       
    }
    private void OnEnable()
    {
        GameplayManager.OnGameOver += OnGameOver;


    }
    private void OnDisable()
    {
        GameplayManager.OnGameOver -= OnGameOver;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == GameConstants.Layers.DESPAWN_LAYER)
        {
            CallDestroy();
        }
    }
    #endregion

    #region Script Functions

    public void CallDestroy()
    {
        CoinSpawnManager.Instance.DespawnCollectable(this);
    }
    #endregion
    #region Call Functions

    public void OnPauseCall(bool pause)
    {
        pause = TimeManager.Instance.TimePaused;

        if (pause)
        {
            prevVelocity = rb.linearVelocity;
            rb.linearVelocity = Vector2.zero;
            coinAnimator.enabled = false;

        }
        else
        {
            rb.linearVelocity = prevVelocity;
            coinAnimator.enabled = true;
        }
    }
    public void OnGameOver()
    {
        rb.linearVelocity = Vector2.zero;
        if (coinAnimator)
            coinAnimator.enabled = false;
    }
    #endregion
}
