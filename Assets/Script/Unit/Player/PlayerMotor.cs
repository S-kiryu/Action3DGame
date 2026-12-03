using UnityEngine;

/// <summary>
/// プレイヤーの動き
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour, IMovable
{
    private const float GroundedVerticalSpeed = -2f;
    private const float MoveAnimationThresholdSquared = 0.00000001f;
    private const float ForwardAnimationThreshold = 0.01f;
    private const float DirectionBlendTime = 0.12f;
    private const float MinTurnSmoothTime = 0.01f;
    private const float MaxTurnDeltaTime = 0.05f;
    private const float TurnCompletionAngle = 0.1f;

    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");

    [SerializeField] private Transform visualRoot;
    [SerializeField] private Animator animator;
    [SerializeField, Min(MinTurnSmoothTime)] private float turnSmoothTime = 0.1f;

    private CharacterController controller;
    private PlayerHeadLook headLook;
    private float moveSpeed;
    private float verticalSpeed;
    private float yawVelocity;
    private Quaternion? animationFacing;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (visualRoot != null && animator != null && animator.isHuman)
        {
            headLook = animator.GetComponent<PlayerHeadLook>() ?? animator.gameObject.AddComponent<PlayerHeadLook>();
        }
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
            bool isMoving = displacement.sqrMagnitude > MoveAnimationThresholdSquared;
            float directionBlendTime = animator.GetBool(IsMoving) ? DirectionBlendTime : 0f;
            animator.SetBool(IsMoving, isMoving);
            if (isMoving)
            {
                Quaternion facing = animationFacing ?? (visualRoot != null ? visualRoot.rotation : transform.rotation);
                Vector3 localDirection = Quaternion.Inverse(facing) * displacement.normalized;
                if (localDirection.z > ForwardAnimationThreshold)
                {
                    localDirection = Vector3.forward;
                }

                animator.SetFloat(MoveX, localDirection.x, directionBlendTime, deltaTime);
                animator.SetFloat(MoveY, localDirection.z, directionBlendTime, deltaTime);
            }
        }
    }

    /// <summary>
    /// モデルを目標の水平角度へ徐々に回転させる。
    /// </summary>
    public void Face(float targetYaw, float? headTargetYaw = null)
    {
        animationFacing = Quaternion.Euler(0f, targetYaw, 0f);
        float deltaTime = Mathf.Min(Time.deltaTime, MaxTurnDeltaTime);
        if (visualRoot == null || deltaTime <= 0f)
        {
            return;
        }

        float yaw = Mathf.SmoothDampAngle(
            visualRoot.eulerAngles.y, targetYaw, ref yawVelocity, turnSmoothTime, Mathf.Infinity, deltaTime);

        if (Mathf.Abs(Mathf.DeltaAngle(yaw, targetYaw)) < TurnCompletionAngle)
        {
            yaw = targetYaw;
            yawVelocity = 0f;
        }

        visualRoot.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (headLook != null)
        {
            headLook.SetTarget(headTargetYaw, yaw);
        }
    }
}
