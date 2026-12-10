using UnityEngine;

/// <summary>
/// 攻撃が終了したことを通知するクラス
/// </summary>
public sealed class AttackAnimationState : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.TryGetComponent(out AttackPlayback playback))
        {
            playback.NotifyAttackEnded();
        }
    }
}
