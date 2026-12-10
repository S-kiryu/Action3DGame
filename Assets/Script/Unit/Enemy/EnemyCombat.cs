using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : IAttackable
{
    private readonly UnitStatus status;
    private readonly AttackPlayback animation;
    private EnemyAttack activeAttack;
    private readonly EnemyAttack defaultAttack;
    private readonly Transform owner;
    private readonly HashSet<IHealth> hitTargets = new();

    public bool IsAttacking => activeAttack != null;
    public bool TryStartAttack() => TryStartAttack(defaultAttack);


    public EnemyCombat(UnitStatus status, AttackPlayback animation = null, EnemyAttack defaultAttack = null, Transform owner = null)
    {
        this.status = status;
        this.animation = animation;
        this.defaultAttack = defaultAttack;
        this.owner = owner;
        if (animation != null)
        {
            animation.AttackHit += ResolveAttackHit;
            animation.AttackEnded += EndAttack;
        }
    }

    public bool TryStartAttack(EnemyAttack attack)
    {
        if (IsAttacking || animation == null || attack == null)
        {
            return false;
        }

        if (!animation.TryPlayAttack(attack.Clip, status.AttackSpeedMultiplier, attack.HitTime))
        {
            return false;
        }

        activeAttack = attack;
        hitTargets.Clear(); // 次の一振りでは同じ相手にも当たる
        return true;
    }

    /// <summary>
    /// 攻撃が終わった時に呼ぶ関数
    /// </summary>
    private void EndAttack()
    {
        activeAttack = null;
    }


    private void ResolveAttackHit()
    {
        if (activeAttack == null)
        {
            return;
        }

        Vector3 center = animation.transform.TransformPoint(activeAttack.HitOffset);
        Collider[] colliders = Physics.OverlapSphere(
            center, activeAttack.HitRadius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        //複数に当たった時にも対応
        foreach (Collider collider in colliders)
        {
            if (owner != null && collider.transform.IsChildOf(owner))
            {
                continue;
            }

            IHealth target = collider.GetComponentInParent<IHealth>();
            if (target != null && !target.IsDead && hitTargets.Add(target))
            {
                Attack(target);
            }
        }
    }

    /// <summary>
    /// ターゲットに攻撃をする
    /// </summary>
    /// <param name="target">攻撃する対象</param>
    public void Attack(IHealth target)
    {
        target.TakeDamage(status.AttackPower);
    }

    public void Dispose()
    {
        if (animation != null)
        {
            animation.AttackHit -= ResolveAttackHit;
            animation.AttackEnded -= EndAttack;
        }
    }
}
