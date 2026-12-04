using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerLockOn : MonoBehaviour
{
    [SerializeField, Min(0.1f), Tooltip("ロックオンできる距離 (m)")] private float acquisitionRange = 12f;
    [SerializeField, Min(0.1f), Tooltip("ロックオンが解除される距離 (m)")] private float releaseRange = 16f;

    public DemoEnemy CurrentTarget { get; private set; }

    public void ToggleTarget(Camera view)
    {
        if (isActiveAndEnabled)
        {
            CurrentTarget = CurrentTarget == null ? FindTarget(view) : null;
        }
    }

    public void ValidateTarget()
    {
        if (ReferenceEquals(CurrentTarget, null))
        {
            return;
        }

        float maxDistance = Mathf.Max(acquisitionRange, releaseRange);
        if (CurrentTarget == null || !CurrentTarget.isActiveAndEnabled || CurrentTarget.IsDead
            || (CurrentTarget.transform.position - transform.position).sqrMagnitude > maxDistance * maxDistance)
        {
            ClearTarget();
        }
    }

    public void ClearTarget()
    {
        CurrentTarget = null;
    }

    private void OnDisable()
    {
        ClearTarget();
    }

    private DemoEnemy FindTarget(Camera view)
    {
        Vector3 origin = transform.position;
        Collider[] colliders = Physics.OverlapSphere(
            origin, acquisitionRange, Physics.AllLayers, QueryTriggerInteraction.Collide);
        DemoEnemy nearest = null;
        float nearestDistanceSquared = acquisitionRange * acquisitionRange;

        foreach (Collider collider in colliders)
        {
            DemoEnemy enemy = collider.GetComponentInParent<DemoEnemy>();
            if (enemy == null || !enemy.isActiveAndEnabled || enemy.IsDead)
            {
                continue;
            }

            float distanceSquared = (enemy.transform.position - origin).sqrMagnitude;
            if (distanceSquared > nearestDistanceSquared || !IsInView(view, enemy.LockOnPoint.position))
            {
                continue;
            }

            nearest = enemy;
            nearestDistanceSquared = distanceSquared;
        }

        return nearest;
    }

    private static bool IsInView(Camera view, Vector3 position)
    {
        if (view == null)
        {
            return true;
        }

        Vector3 viewport = view.WorldToViewportPoint(position);
        return viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
    }
}
