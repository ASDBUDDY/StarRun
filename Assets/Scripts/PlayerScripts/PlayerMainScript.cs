using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMainScript : MonoBehaviour
{


    #region Private Variables
    [Header("Jump Variables")]

    [SerializeField] bool isJumping = false;
    [SerializeField] float jumpForce = 2.0f;
    [SerializeField] float jumpTimer = 0.0f;
    [SerializeField] float jumpTime = 1f;
    [SerializeField] bool hasJumped = false;
    float timeLastPressedJump = 0.0f;
    float jumpBufferInterval = 0.1f;
    #endregion

    #region Public Variables
    [Header("Player Params")]
    public Rigidbody2D playerRb;

    [Header("Layer Checks")]
    public Transform GroundCheckPos;
    private Vector2 groundCheckSize = new Vector2(0.58f, 0.12f);
    public LayerMask GroundLayerMask;

    #endregion

    #region MonoBehaviour Functions
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckGround();
        JumpHandling();
        if(IsGrounded() && TimeManager.Instance.TimeInSeconds -timeLastPressedJump <= jumpBufferInterval)
        {
            PerformJump();
        }
    }
    #endregion

    #region OnReturn Methods
    public bool IsGrounded()
    {
        if (Physics2D.OverlapBox(GroundCheckPos.position, groundCheckSize, 0, GroundLayerMask) )
        {
            return true;
        }

        return false;
    }
    #endregion

    #region Callback Functions
    public void OnJumpCalled(InputAction.CallbackContext context)
    {
        if (TimeManager.Instance.TimePaused || GameplayManager.Instance.CurrentState != GameplayManager.GameState.Gameplay)
        {
            return;
        }
        

        if (context.canceled)
        {
            ResetJump();
            return;
        }
        

        if (IsGrounded() && context.started && !hasJumped)
        {
            //Debug.Log("Starting Jump");

            hasJumped=!hasJumped;
            timeLastPressedJump = TimeManager.Instance.TimeInSeconds;
           
        }

        


    }

    public void OnPauseCall(bool flag = false)
    {
        flag = TimeManager.Instance.TimePaused;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == GameConstants.Layers.OBSTACLE_LAYER)
        {
            GameplayManager.Instance.CallEndGame();
        }
    }

    #endregion

    #region Script Functions
    void JumpHandling()
    {
        if (isJumping)
        {
            if (jumpTimer < jumpTime && hasJumped)
            {
                //Debug.Log($"continuing Jump");
                playerRb.linearVelocity = Vector2.up * jumpForce * 2;
                jumpTimer += TimeManager.Instance.DeltaTime;
            }
            else
            {
                ResetJump();
            }
        }
    }
    void CheckGround()
    {
        if (IsGrounded())
        {
           
                isJumping=false;
        }
    }
    void PerformJump()
    {
        isJumping = true;
        playerRb.linearVelocity = Vector2.up * jumpForce;
    }

    void ResetJump()
    {
        //Debug.Log("Stop Jump");
        timeLastPressedJump = Mathf.NegativeInfinity;
        jumpTimer = 0f;
        hasJumped = false;
    }
    #endregion

    #region Debug Functions
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(GroundCheckPos.position, groundCheckSize);
    }

        #endregion
}
