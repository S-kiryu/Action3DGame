using UnityEngine;

/// <summary>
/// プレイヤー機能を集約するクラス
/// </summary>
[RequireComponent(typeof(PlayerLockOn))]
public class Player : MonoBehaviour
{
    private const float SprintBlendTime = 0.16f;
    private static readonly int SprintBlend = Animator.StringToHash("SprintBlend");

    [Header("プレイヤーのステータス")]
    [SerializeField, Tooltip("プレイヤーのステータス")] private UnitStatus status;

    [Header("プレイヤーの機能関連")]
    [SerializeField, Tooltip("プレイヤーの入力リーダー")] private PlayerInputReader inputReader;
    [SerializeField, Tooltip("プレイヤーのモーター")] private PlayerMotor motor;
    [SerializeField, Tooltip("アニメーター")] private Animator animator;

    [Header("プレイヤーの攻撃関連")]
    [SerializeField, Tooltip("通常攻撃の設定")] private PlayerAttack normalAttack;

    [Header("プレイヤーのカメラ関連")]
    [SerializeField, Tooltip("プレイヤーのカメラ")] private PlayerCamera playerCamera;

    [Header("プレイヤーの移動速度マルチプライヤー")]
    [SerializeField, Range(0.01f, 1f), Tooltip("歩行速度マルチプライヤー")] private float walkSpeedMultiplier = 0.36f;
    [SerializeField, Range(0f, 1f), Tooltip("横移動速度マルチプライヤー")] private float strafeSpeedMultiplier = 0.55f;
    [SerializeField, Range(0f, 1f), Tooltip("後方移動速度マルチプライヤー")] private float backwardSpeedMultiplier = 0.6f;

    private PlayerCombat combat;
    private PlayerLockOn lockOn;

    private void Awake()
    {
        lockOn = GetComponent<PlayerLockOn>();
        motor.Initialize(status.MoveSpeed);
        PlayerAttackPlayback attackPlayback = animator != null ? animator.GetComponent<PlayerAttackPlayback>() : null;
        combat = new PlayerCombat(status, attackPlayback, normalAttack, transform);
    }

    public void SetAttackSpeedBuffMultiplier(float multiplier)
    {
        combat.SetAttackSpeedBuffMultiplier(multiplier);
    }

    private void OnDisable()
    {
        if (lockOn != null)
        {
            lockOn.ClearTarget();
        }
        if (playerCamera != null)
        {
            playerCamera.SetLockOnTarget(null);
        }
    }

    private void OnDestroy()
    {
        combat?.Dispose();
    }

    private void Update()
    {
        combat.Update();
        bool hasControl = playerCamera == null || playerCamera.UpdateLook(
            inputReader.ReadLook(), inputReader.ReadCursorReleasePressed(), inputReader.ReadCursorCapturePressed());

        lockOn.ValidateTarget();
        if (hasControl && inputReader.ReadLockOnPressed())
        {
            lockOn.ToggleTarget(playerCamera != null ? playerCamera.ViewCamera : null);
        }

        if (playerCamera != null)
        {
            DemoEnemy enemy = lockOn.CurrentTarget;
            playerCamera.SetLockOnTarget(enemy != null ? enemy.LockOnPoint : null);
        }

        float movementYaw = playerCamera != null ? playerCamera.Yaw : transform.eulerAngles.y;

        bool attackStarted = hasControl && inputReader.ReadAttackPressed() && combat.TryStartAttack();
        Vector2 input = hasControl && !attackStarted && !combat.IsAttacking
            ? Vector2.ClampMagnitude(inputReader.ReadMove(), 1f)
            : Vector2.zero;
        bool isSprinting = input.sqrMagnitude > 0f && inputReader.ReadSprintHeld();
        bool isSideSprint = isSprinting && input.y == 0f;
        float facingYaw = movementYaw;
        float speedMultiplier = strafeSpeedMultiplier;
        if (input.y > 0f || isSideSprint)
        {
            facingYaw += Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg;
            speedMultiplier = 1f;
        }
        else if (input.y < 0f)
        {
            speedMultiplier = backwardSpeedMultiplier;
        }

        if (!isSprinting)
        {
            speedMultiplier *= walkSpeedMultiplier;
        }

        if (animator != null)
        {
            animator.SetFloat(SprintBlend, isSprinting ? 1f : 0f, SprintBlendTime, Time.deltaTime);
        }

        motor.Face(facingYaw, movementYaw);
        Quaternion movementBasis = Quaternion.Euler(0f, movementYaw, 0f);
        Vector3 localDirection = new Vector3(input.x, 0f, input.y);
        motor.Move(movementBasis * (localDirection * speedMultiplier));
    }
}
