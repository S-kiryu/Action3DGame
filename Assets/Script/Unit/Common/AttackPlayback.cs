using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 攻撃アニメーション全体を管理するクラス
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class AttackPlayback : MonoBehaviour
{
    private const int BaseLayer = 0;
    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
    private static readonly int AttackPlaybackSpeed = Animator.StringToHash("AttackPlaybackSpeed");

    [SerializeField] private AnimationClip attackSlot;

    private readonly Dictionary<(AnimationClip Clip, float HitTime, float? NextAttackWindowTime), AnimationClip> attackClips = new();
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

    public bool TryPlayAttack(AnimationClip clip, float playbackSpeed, float hitTime, float? nextAttackWindowTime = null)
    {
        if (!CanAnimate || attackSlot == null || clip == null || !animator.HasState(BaseLayer, AttackState))
        {
            return false;
        }

        if (overrideController == null)
        {
            originalController = animator.runtimeAnimatorController;
            overrideController = new AnimatorOverrideController(originalController);
            animator.runtimeAnimatorController = overrideController;
        }

        var clipKey = (clip, hitTime, nextAttackWindowTime);
        if (!attackClips.TryGetValue(clipKey, out AnimationClip runtimeClip))
        {
            runtimeClip = Instantiate(clip);
            runtimeClip.name = clip.name;
            runtimeClip.AddEvent(new AnimationEvent { time = runtimeClip.length * hitTime, functionName = nameof(OnAttackHit) });
            if (nextAttackWindowTime.HasValue)
            {
                runtimeClip.AddEvent(new AnimationEvent
                {
                    time = runtimeClip.length * nextAttackWindowTime.Value,
                    functionName = nameof(OnNextAttackWindowOpened)
                });
            }
            attackClips.Add(clipKey, runtimeClip);
        }

        if (currentAttackClip != runtimeClip)
        {
            overrideController[attackSlot] = runtimeClip;
            currentAttackClip = runtimeClip;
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
