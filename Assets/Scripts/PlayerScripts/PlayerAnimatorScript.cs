using UnityEngine;

public class PlayerAnimatorScript : MonoBehaviour
{
    private Animator playerAnimator;

    #region Parameter Variables

    private static string VelocityY = "VelY";
    private int VelY = 0;
    private static string isJumping = "IsJumping";
    private int jump = 0;
    private static string isDead = "IsDead";
    private int dead = 0;
    private static string GameStart = "OnGameStart";
    private int start = 0;
    private static string isCrouching = "IsCrouching";
    private int crouch = 0;

    #endregion

    private void Awake()
    {
        playerAnimator = GetComponent<Animator>();
        VelY = Animator.StringToHash(VelocityY);
        jump = Animator.StringToHash(isJumping);
        dead = Animator.StringToHash(isDead);
        start = Animator.StringToHash(GameStart);
        crouch = Animator.StringToHash(isCrouching);
    }

    public void SetVelocityY(float y)
    {
        playerAnimator.SetFloat(VelY, y);
    }

    public void SetCrouch(bool flag = true)
    {
        if (playerAnimator.GetBool(crouch) != flag)
            playerAnimator.SetBool(crouch, flag);
    }
    public void SetJump(bool flag = true)
    {
        if (playerAnimator.GetBool(jump) != flag)
            playerAnimator.SetBool(jump, flag);
    }
    public void CallDeath() => playerAnimator.SetTrigger(dead);

    public void CallStart() => playerAnimator.SetTrigger(start);
    public void PauseAnimator(bool flag = true) => playerAnimator.enabled = !flag;
}
