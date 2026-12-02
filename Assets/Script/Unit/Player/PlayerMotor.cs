using UnityEngine;

/// <summary>
/// プレイヤーの動き
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour, IMovable
{
    private const float GroundedVerticalSpeed = -2f;
    private const float MoveAnimationThresholdSquared = 0.00000001f;
    private const float MinTurnSmoothTime = 0.01f;
    private const float MaxTurnDeltaTime = 0.05f;
    private const float TurnCompletionAngle = 0.1f;

    private static readonly int IsMoving = Animator.StringToHash("IsMoving");

    [SerializeField] private Transform visualRoot;
    [SerializeField] private Animator animator;
    [SerializeField, Min(MinTurnSmoothTime)] private float turnSmoothTime = 0.1f;

    private CharacterController controller;
    private float moveSpeed;
    private float verticalSpeed;
    private float? targetYaw;
    private float yawVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// 初期値
    /// </summary>
    /// <param name="moveSpeed">移動スピード</param>
    public void Initialize(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    /// <summary>
    /// 移動関数
    /// </summary>
    /// <param name="direction">移動する方向</param>
    public void Move(Vector3 direction)
    {
        direction.y = 0f;
        Vector3 velocity = Vector3.ClampMagnitude(direction, 1f) * moveSpeed;

        float deltaTime = Time.deltaTime;
        UpdateFacing(velocity, deltaTime);

        verticalSpeed = controller.isGrounded && verticalSpeed <= 0f
            ? GroundedVerticalSpeed
            : verticalSpeed + Physics.gravity.y * deltaTime;
        velocity.y = verticalSpeed;

        Vector3 startPosition = transform.position;
        controller.Move(velocity * deltaTime);

        if (animator != null)
        {
            Vector3 displacement = transform.position - startPosition;
            displacement.y = 0f;
            animator.SetBool(IsMoving, displacement.sqrMagnitude > MoveAnimationThresholdSquared);
        }
    }

    /// <summary>
    /// 徐々に指定の位置に向きを変える関数
    /// </summary>
    /// <param name="velocity">目的地</param>
    /// <param name="deltaTime">１フレームの時間</param>
    private void UpdateFacing(Vector3 velocity, float deltaTime)
    {
        if (visualRoot == null || deltaTime <= 0f)
        {
            return;
        }

        if (velocity.sqrMagnitude > 0f)
        {
            targetYaw = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
        }

        if (!targetYaw.HasValue)
        {
            return;
        }

        //移動方向から目標角度を計算する
        float target = targetYaw.Value;
        float yaw = Mathf.SmoothDampAngle(
            visualRoot.eulerAngles.y, target, ref yawVelocity, turnSmoothTime, Mathf.Infinity,
            Mathf.Min(deltaTime, MaxTurnDeltaTime));

        if (Mathf.Abs(Mathf.DeltaAngle(yaw, target)) < TurnCompletionAngle)
        {
            yaw = target;
            yawVelocity = 0f;
            targetYaw = null;
        }

        visualRoot.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}
