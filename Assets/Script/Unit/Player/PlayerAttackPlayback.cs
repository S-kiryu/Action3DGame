using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻撃アニメーション全体を管理するクラス
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class PlayerAttackPlayback : MonoBehaviour
{
    private const int BaseLayer = 0;
    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
    private static readonly int AttackPlaybackSpeed = Animator.StringToHash("AttackPlaybackSpeed");

    [SerializeField] private AnimationClip attackSlot;

    private readonly Dictionary<PlayerAttack, AnimationClip> attackClips = new();
    private Animator animator;
    private RuntimeAnimatorController originalController;
    private AnimatorOverrideController overrideController;
    private AnimationClip currentAttackClip;

    public event Action AttackHit;
    public event Action NextAttackWindowOpened;
    public event Action AttackEnded;

    public bool CanAnimate => isActiveAndEnabled && animator != null && animator.isActiveAndEnabled
        && animator.runtimeAnimatorController != null;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public bool TryPlayAttack(PlayerAttack attack, float playbackSpeed)
    {
        if (!CanAnimate || attackSlot == null || attack == null || attack.Clip == null || !animator.HasState(BaseLayer, AttackState))
        {
            return false;
        }

        if (overrideController == null)
        {
            originalController = animator.runtimeAnimatorController;
            overrideController = new AnimatorOverrideController(originalController);
            animator.runtimeAnimatorController = overrideController;
        }

        if (!attackClips.TryGetValue(attack, out AnimationClip clip))
        {
            clip = Instantiate(attack.Clip);
            clip.name = attack.Clip.name;
            clip.AddEvent(new AnimationEvent { time = clip.length * attack.HitTime, functionName = nameof(OnAttackHit) });
            clip.AddEvent(new AnimationEvent { time = clip.length * attack.NextAttackTime, functionName = nameof(OnNextAttackWindowOpened) });
            attackClips.Add(attack, clip);
        }

        if (currentAttackClip != clip)
        {
            overrideController[attackSlot] = clip;
            currentAttackClip = clip;
        }

        SetAttackPlaybackSpeed(playbackSpeed);
        animator.SetTrigger(AttackTrigger);
        return true;
    }

    public void SetAttackPlaybackSpeed(float speed)
    {
        animator.SetFloat(AttackPlaybackSpeed, speed);
    }

    public void OnAttackHit(AnimationEvent animationEvent)
    {
        if (IsCurrentAttackEvent(animationEvent))
        {
            AttackHit?.Invoke();
        }
    }

    public void OnNextAttackWindowOpened(AnimationEvent animationEvent)
    {
        if (IsCurrentAttackEvent(animationEvent))
        {
            NextAttackWindowOpened?.Invoke();
        }
    }

    public void NotifyAttackEnded()
    {
        AttackEnded?.Invoke();
    }

    private bool IsCurrentAttackEvent(AnimationEvent animationEvent)
    {
        return animationEvent.isFiredByAnimator && animationEvent.animatorStateInfo.fullPathHash == AttackState
            && animationEvent.animatorClipInfo.clip == currentAttackClip;
    }

    private void OnDestroy()
    {
        if (overrideController != null)
        {
            if (animator != null && animator.runtimeAnimatorController == overrideController)
            {
                animator.runtimeAnimatorController = originalController;
            }
            Destroy(overrideController);
        }

        foreach (AnimationClip clip in attackClips.Values)
        {
            Destroy(clip);
        }
    }
}
