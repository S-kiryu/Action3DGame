using UnityEngine;

/// <summary>
/// 敵のモーター
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class EnemyMotor : MonoBehaviour, IMovable
{
    public void Initialize(float speed)
    {
        moveSpeed = speed;
    }

    /// <summary>
    /// 移動処理
    /// </summary>
    /// <param name="direction"></param>
    public void Move(Vector3 direction)
    {
        float deltaTime = Time.deltaTime;

        direction.y = 0f;
        Vector3 velocity = direction.normalized * moveSpeed;

        verticalSpeed = controller.isGrounded && verticalSpeed <= 0f
            ? -2f
            : verticalSpeed + Physics.gravity.y * deltaTime;

        velocity.y = verticalSpeed;
        controller.Move(velocity * deltaTime);
    }

    private CharacterController controller;
    private float moveSpeed;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }
}