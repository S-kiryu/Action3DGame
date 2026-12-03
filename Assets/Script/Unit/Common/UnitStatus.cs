using UnityEngine;

/// <summary>
/// 共通ステータスのスクリタブルオブジェクト
/// </summary>
[CreateAssetMenu(fileName = "Status", menuName = "Unit/Status")]
public class UnitStatus : ScriptableObject
{
    [SerializeField] private int maxHealth;
    [SerializeField] private int attackPower;
    [SerializeField, Min(0.01f)] private float attackSpeedMultiplier = 1f;
    [SerializeField] private float moveSpeed;

    /// <summary>
    /// 最大体力
    /// </summary>
    public int MaxHealth => maxHealth;
    /// <summary>
    /// 攻撃力
    /// </summary>
    public int AttackPower => attackPower;
    public float AttackSpeedMultiplier => attackSpeedMultiplier;
    /// <summary>
    /// 移動スピード
    /// </summary>
    public float MoveSpeed => moveSpeed;
}
