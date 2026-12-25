using UnityEngine;

public class CollectableBaseClass : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 prevVelocity;
    private Animator coinAnimator;
    private int pointWorth = 20;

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
    public void OnCollect()
    {
        GameplayManager.Instance.UpdateCoinsCollected();
        PointsPopUpManager.Instance.SpawnPopUp(pointWorth.ToString(), this.transform.position);
        GameplayManager.Instance.UpdateBonusScore(pointWorth);
        CallDestroy();
    }
    public void OnPauseCall(bool pause)
    {
        pause = TimeManager.Instance.TimePaused;

        if (pause)
        {
            prevVelocity = rb.linearVelocity;
            rb.linearVelocity = Vector2.zero;
            if(coinAnimator != null)
                coinAnimator.enabled = false;

        }
        else
        {
            rb.linearVelocity = prevVelocity;
            if (coinAnimator != null)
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
