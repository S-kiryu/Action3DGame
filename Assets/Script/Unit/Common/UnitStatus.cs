using UnityEngine;

/// <summary>
/// 共通ステータスのスクリタブルオブジェクト
/// </summary>
[CreateAssetMenu(fileName = "Status", menuName = "Unit/Status")]
public class UnitStatus : ScriptableObject
{
    [SerializeField, Min(0.01f)] private int maxHealth;
    [SerializeField, Min(0.01f)] private int attackPower;
    [SerializeField, Min(0.01f)] private float attackSpeedMultiplier = 1f;
    [SerializeField, Min(0.01f)] private float moveSpeed;
    [SerializeField, Min(0.01f)] private int maxStamina;

    /// <summary>
    /// 最大体力
    /// </summary>
    public int MaxHealth => maxHealth;
    /// <summary>
    /// 攻撃力
    /// </summary>
    public int AttackPower => attackPower;
    /// <summary>
    /// スピード倍率
    /// </summary>
    public float AttackSpeedMultiplier => attackSpeedMultiplier;
    /// <summary>
    /// 移動スピード
    /// </summary>
    public float MoveSpeed => moveSpeed;
    /// <summary>
    /// スタミナの最大値
    /// </summary>
    public int MaxStamina => maxStamina;
}
