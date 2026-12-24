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
    float timeLastOnGround =0.0f;
    float jumpBufferInterval = 0.1f;
    float coyoteTime = 0.3f;
    bool InAir { get { return this.transform.position.y>=-0.5f; } }

    [Header("Crouch Variables")]

    [SerializeField] bool isCrouching = false;
    [SerializeField] bool hasCrouched = false;
    float timeLastPressedCrouch = 0.0f;
    float crouchBufferInterval = 0.1f;
    float crouchYSize = 0.5f;
    float crouchYPos = -0.2f;
    float originalYSize = 1f;
    float originalYPos = 0f;
    #endregion

    #region Public Variables

    [Header("Player Params")]
    public Rigidbody2D playerRb;
    public BoxCollider2D playerCollider;
    public PlayerAnimatorScript playerAnimator;

    [Header("Layer Checks")]
    public Transform GroundCheckPos;
    private Vector2 groundCheckSize = new Vector2(0.58f, 0.12f);
    public LayerMask GroundLayerMask;

    #endregion

    #region MonoBehaviour Functions
    private void Awake()
    {
        playerCollider = GetComponent<BoxCollider2D>();
        playerRb = GetComponent<Rigidbody2D>();
    }
    private void OnEnable()
    {
        GameplayManager.OnGameOver += OnGameEnd;
        GameplayManager.OnGameStart += OnGameStart;
    }
    private void OnDisable()
    {
        GameplayManager.OnGameOver -= OnGameEnd;
        GameplayManager.OnGameStart -= OnGameStart;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameplayManager.Instance.CurrentState == GameplayManager.GameState.Gameplay)
        {
            CheckGround();
            JumpHandling();
            if ((IsGrounded() || (TimeManager.Instance.TimeInSeconds - timeLastOnGround <= coyoteTime && InAir)) && TimeManager.Instance.TimeInSeconds - timeLastPressedJump <= jumpBufferInterval )
            {
                PerformJump();
            }
            playerAnimator.SetVelocityY(playerRb.linearVelocityY);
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

    public void OnCrouchCalled(InputAction.CallbackContext context)
    {
        if (TimeManager.Instance.TimePaused || GameplayManager.Instance.CurrentState != GameplayManager.GameState.Gameplay)
        {
            return;
        }

        if (context.canceled)
        {
            ResetCrouch();
            timeLastPressedCrouch = Mathf.NegativeInfinity;
            hasCrouched = false;
            return;
        }

        if(context.started && !hasCrouched)
        {
            hasCrouched = true;
            timeLastPressedCrouch = TimeManager.Instance.TimeInSeconds;
            if (!isJumping)
            {

                PerformCrouch();
            }
        }


    }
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
        

        if ((IsGrounded() || (TimeManager.Instance.TimeInSeconds - timeLastOnGround <= coyoteTime && InAir)) && context.started && !hasJumped)
        {
            //Debug.Log("Starting Jump");

            hasJumped=!hasJumped;
            timeLastPressedJump = TimeManager.Instance.TimeInSeconds;
           
        }

        


    }

    public void OnPauseCall(bool flag = false)
    {
        flag = TimeManager.Instance.TimePaused;
        playerAnimator.PauseAnimator(flag);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == GameConstants.Layers.OBSTACLE_LAYER)
        {
            var Obj = collision.gameObject.GetComponent<ObstacleBaseClass>();
            if (Obj)
            {
                if (Obj.IsDead)
                    return;
            }
            GameplayManager.Instance.CallEndGame();

        }
        else if (collision.gameObject.layer == GameConstants.Layers.COLLECTABLE_LAYER)
        {
            var Obj = collision.gameObject.GetComponent<CollectableBaseClass>();
            if (Obj)
            {
                Obj.OnCollect();
            }
        }
    }


    #endregion

    #region Script Functions

    void OnGameEnd()
    {
        playerAnimator.CallDeath();
    }

    void OnGameStart()
    {
        playerAnimator.CallStart();
    }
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
           timeLastOnGround = TimeManager.Instance.TimeInSeconds;
                isJumping=false;
            playerAnimator.SetJump(isJumping);

            if (hasCrouched && isCrouching != true)
            {
                PerformCrouch();
            }
        }
    }
    void PerformJump()
    {
        isJumping = true;
        playerRb.linearVelocity = Vector2.up * jumpForce;
        playerAnimator.SetJump(isJumping);
        if (hasCrouched)
            ResetCrouch();
    }
    void PerformCrouch()
    {
        isCrouching = true;
        playerCollider.size = new Vector2(playerCollider.size.x, crouchYSize);
        playerCollider.offset = new Vector2(playerCollider.offset.x, crouchYPos);
        playerAnimator.SetCrouch(isCrouching);

    }

    void ResetJump()
    {
        //Debug.Log("Stop Jump");
        timeLastPressedJump = Mathf.NegativeInfinity;
        jumpTimer = 0f;
        hasJumped = false;
    }

    void ResetCrouch()
    {
        isCrouching = false;
        playerCollider.size = new Vector2(playerCollider.size.x, originalYSize);
        playerCollider.offset = new Vector2(playerCollider.offset.x, originalYPos);
        playerAnimator.SetCrouch(isCrouching);
    }
    #endregion

    #region Debug Functions
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(GroundCheckPos.position, groundCheckSize);
    }

        #endregion

    public enum PlayableCharacters
    {
        Josh,
        Shivali,
        Yunise,
        Lou
    }
}
