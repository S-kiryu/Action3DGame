using UnityEngine;

/// <summary>
/// プレイヤー機能を集約するクラス
/// </summary>
public class Player : MonoBehaviour
{
    [SerializeField] private UnitStatus status;
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private PlayerMotor motor;

    private void Awake()
    {
        motor.Initialize(status.MoveSpeed);
    }

    private void Update()
    {
        Vector2 input = inputReader.ReadMove();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        motor.Move(direction);
    }
}