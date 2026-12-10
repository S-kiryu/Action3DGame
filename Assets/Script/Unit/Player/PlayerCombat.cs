using System;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// プレイヤーの攻撃を管理するクラス
/// </summary>
public sealed class PlayerCombat : IAttackable, IDisposable
{
    private const float MinPlaybackSpeed = 0.01f;

    private readonly UnitStatus status;
    private readonly AttackPlayback animation;
    private readonly PlayerAttack defaultAttack;
    private readonly Transform owner;
    private readonly HashSet<IHealth> hitTargets = new();

    private PlayerAttack activeAttack;
    private PlayerAttack queuedAttack;
    private bool nextAttackWindowOpen;
    private float attackSpeedBuffMultiplier = 1f;

    public PlayerCombat(UnitStatus status, AttackPlayback animation = null, PlayerAttack defaultAttack = null, Transform owner = null)
    {
        this.status = status;
        this.animation = animation;
        this.defaultAttack = defaultAttack;
        this.owner = owner;
        if (animation != null)
        {
            animation.AttackHit += ResolveAttackHit;
            animation.NextAttackWindowOpened += OpenNextAttackWindow;
            animation.AttackEnded += EndAttack;
        }
    }

    public bool IsAttacking => activeAttack != null;

    public bool TryStartAttack() => TryStartAttack(defaultAttack);

    /// <summary>
    /// 攻撃を試す   
    /// </summary>
    /// <param name="attack"></param>
    /// <returns></returns>
    public bool TryStartAttack(PlayerAttack attack)
    {
        if (attack == null || animation == null)
        {
            return false;
        }

        if (IsAttacking)
        {
            if (!nextAttackWindowOpen || queuedAttack != null)
            {
                return false;
            }

            queuedAttack = attack;
            return true;
        }

        if (!animation.TryPlayAttack(attack.Clip, PlaybackSpeed(attack), attack.HitTime, attack.NextAttackTime))
        {
            return false;
        }

        activeAttack = attack;
        nextAttackWindowOpen = false;
        hitTargets.Clear();
        return true;
    }

    public void Update()
    {
        if (animation == null || !animation.CanAnimate)
        {
            EndAttack();
            queuedAttack = null;
            return;
        }

        if (activeAttack != null)
        {
            animation.SetAttackPlaybackSpeed(PlaybackSpeed(activeAttack));
        }
        else if (queuedAttack != null)
        {
            PlayerAttack next = queuedAttack;
            queuedAttack = null;
            TryStartAttack(next);
        }
    }

    /// <summary>
    /// 攻撃スピードの倍率を上書きする
    /// </summary>
    /// <param name="multiplier">スピード倍率</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void SetAttackSpeedBuffMultiplier(float multiplier)
    {
        if (multiplier <= 0f || float.IsNaN(multiplier) || float.IsInfinity(multiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier), "Attack speed must be positive and finite.");
        }
        attackSpeedBuffMultiplier = multiplier;
    }

    /// <summary>
    /// 合計のスピードを取得できる関数
    /// </summary>
    /// <param name="attack"></param>
    /// <returns></returns>
    private float PlaybackSpeed(PlayerAttack attack)
    {
        return Mathf.Max(MinPlaybackSpeed, attack.BasePlaybackSpeed * status.AttackSpeedMultiplier * attackSpeedBuffMultiplier);
    }

    private void OpenNextAttackWindow()
    {
        nextAttackWindowOpen = IsAttacking;
    }

    /// <summary>
    /// 攻撃が終わった時に呼ぶ関数
    /// </summary>
    private void EndAttack()
    {
        activeAttack = null;
        nextAttackWindowOpen = false;
    }

    /// <summary>
    /// 攻撃が当たった時に呼ばれる関数
    /// </summary>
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
            animation.NextAttackWindowOpened -= OpenNextAttackWindow;
            animation.AttackEnded -= EndAttack;
        }
    }
}
