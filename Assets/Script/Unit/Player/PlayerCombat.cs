using UnityEngine;
/// <summary>
/// プレイヤーの攻撃を管理するクラス
/// </summary>
public class PlayerCombat : IAttackable
{
    private UnitStatus status;
    public PlayerCombat(UnitStatus status)
    {
        this.status = status;
    }
    /// <summary>
    /// ターゲットに攻撃をする
    /// </summary>
    /// <param name="target">攻撃する対象</param>
    public void Attack(IHealth target)
    {
        target.TakeDamage(status.AttackPower);
    }
}
