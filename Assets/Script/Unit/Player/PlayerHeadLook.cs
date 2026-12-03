using UnityEngine;

/// <summary>
/// “ª‚ÌˆÊ’u‚ðŒÅ’è‚·‚éƒNƒ‰ƒX
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class PlayerHeadLook : MonoBehaviour
{
    private const float MaxYaw = 75f;
    private const float LookStartAngle = 5f;
    private const float FullLookAngle = 35f;
    private const float BlendTime = 0.12f;
    private const float LookDistance = 10f;
    private const float UpperBodyWeight = 0.15f;

    private Animator animator;
    private Transform head;
    private float lookYaw;
    private float targetWeight;
    private float weight;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator.isHuman && animator.avatar != null && animator.avatar.isValid)
        {
            head = animator.GetBoneTransform(HumanBodyBones.Head);
        }
    }

    public void SetTarget(float? targetYaw, float bodyYaw)
    {
        if (!targetYaw.HasValue)
        {
            targetWeight = 0f;
            return;
        }

        float yawOffset = Mathf.DeltaAngle(bodyYaw, targetYaw.Value);
        lookYaw = bodyYaw + Mathf.Clamp(yawOffset, -MaxYaw, MaxYaw);
        targetWeight = Mathf.InverseLerp(LookStartAngle, FullLookAngle, Mathf.Abs(yawOffset));
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (head == null)
        {
            return;
        }

        weight = Mathf.MoveTowards(weight, targetWeight, Time.deltaTime / BlendTime);
        animator.SetLookAtWeight(weight, UpperBodyWeight, 1f, 0f, 0f);
        if (weight > 0f)
        {
            Vector3 direction = Quaternion.Euler(0f, lookYaw, 0f) * Vector3.forward;
            animator.SetLookAtPosition(head.position + direction * LookDistance);
        }
    }
}
