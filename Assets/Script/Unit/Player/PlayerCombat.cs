using UnityEngine;
/// <summary>
/// プレイヤーの攻撃を管理するクラス
/// </summary>
public class PlayerCombat : IAttackable
{
    private static readonly int AttackAnimation = Animator.StringToHash("Attack");

    private readonly UnitStatus status;
    private readonly Animator animator;

    public PlayerCombat(UnitStatus status, Animator animator = null)
    {
        this.status = status;
        this.animator = animator;
    }

    public bool IsAttacking => animator != null
        && (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == AttackAnimation
            || (animator.IsInTransition(0)
                && animator.GetNextAnimatorStateInfo(0).shortNameHash == AttackAnimation));

    public bool TryStartAttack()
    {
        if (animator == null || IsAttacking)
        {
            return false;
        }

        animator.SetTrigger(AttackAnimation);
        return true;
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
