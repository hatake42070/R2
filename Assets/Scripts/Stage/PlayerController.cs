using System;
using UnityEngine;
using VContainer;
using static UnityEngine.GraphicsBuffer;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool startFacingRight;
    [SerializeField] private float knockbackImpulse = 3f;
    private Rigidbody2D playerRb;
    private Animator playerAnimator;
    private Transform playerTransform;
    private AudioManager _audioManager;
    private bool isSePlyed;

    private float _playerDeathHeight = -7.0f;
    public event Action<StageResult, Vector2> PlayerDeath;
    private bool _hasReportedFall;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody2D>();
        playerRb.simulated = false;
        playerAnimator = GetComponent<Animator>();
        playerTransform = GetComponent<Transform>();
        AnimationReset();
        SetFacing(startFacingRight);
    }

    private void Update()
    {
        if(transform.position.y < _playerDeathHeight && !_hasReportedFall)
        {
            _hasReportedFall = true;
            PlayerDeath?.Invoke(StageResult.GameOver, Vector2.zero);

        }
    }

    [Inject]
    public void Construct(AudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    private void SetFacing(bool startFacingRight)
    {
        spriteRenderer.flipX = startFacingRight;
    }

    public void RigidOn()
    {
        playerRb.simulated = true;
    }
    public void RigidOFF()
    {
        playerRb.simulated = false;
    }

    private void AnimationReset()
    {
        if (playerAnimator == null) return;
        playerAnimator.SetBool("right_goal_flag", false);
        playerAnimator.SetBool("goal_flag", false);
        playerAnimator.SetBool("death_flag", false);
    }

    public void GoalAnimation(Transform girlTransform)
    {
        // girlfriendの場所で左右反転する
        FaceDirection(girlTransform);

        if (playerAnimator == null) return;
        // 体の向きを正して物理をOFFにする
        playerRb.simulated = false;
        playerTransform.rotation = Quaternion.identity;

        playerAnimator.SetBool("goal_flag", true);
    }

    public void DeathAnimation(Vector2 direction)
    {
        // 移動と回転の勢いをリセット
        playerRb.linearVelocity = Vector2.zero;
        playerRb.angularVelocity = 0f;

        playerRb.AddForce(direction * knockbackImpulse, ForceMode2D.Impulse);
        if (playerAnimator == null) return;

        playerAnimator.SetBool("death_flag", true);
    }

    private void FaceDirection(Transform girlTransform)
    {
        // 彼女の場所によってゴール時の顔の向きを変える
        float differenceX = girlTransform.position.x - transform.position.x;
        if (differenceX <= 0)
        {
            startFacingRight = false;
            SetFacing(startFacingRight);
        }
        else
        {
            startFacingRight = true;
            SetFacing(startFacingRight);
        }
    }

    // プレイヤーデス時のアニメーションイベントから呼ぶ
    public void PlayerDeathSE()
    {
        // アニメーションがループするので最初の一回のみSE再生
        if (isSePlyed) return;
        isSePlyed = true;
        _audioManager.PlaySE("goal_sad");
    }

    // ---

    [SerializeField, Min(0f)] private float horizontalAirDamping = 0.5f;

    private readonly ContactPoint2D[] groundContacts = new ContactPoint2D[16];

    private void FixedUpdate()
    {
        if (!playerRb.simulated || IsGrounded())
            return;

        Vector2 velocity = playerRb.linearVelocity;
        velocity.x *= Mathf.Exp(-horizontalAirDamping * Time.fixedDeltaTime);
        playerRb.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        int count = playerRb.GetContacts(groundContacts);

        for (int i = 0; i < count; i++)
        {
            if (groundContacts[i].normal.y > 0.5f)
                return true;
        }

        return false;
    }
}
