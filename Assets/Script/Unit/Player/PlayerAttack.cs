using UnityEngine;

/// <summary>
/// 攻撃データ
/// </summary>
[CreateAssetMenu(fileName = "PlayerAttack", menuName = "Unit/Player Attack")]
public sealed class PlayerAttack : ScriptableObject
{
    [SerializeField] private AnimationClip clip;
    [SerializeField, Min(0.01f)] private float basePlaybackSpeed = 1f;
    [SerializeField, Range(0.01f, 0.99f), Tooltip("クリップの長さに対する命中の位置")] private float hitTime = 0.4f;
    [SerializeField, Range(0.01f, 0.99f), Tooltip("次の攻撃の入力を受け付け始めるクリップ内の位置")] private float nextAttackTime = 0.8f;
    [SerializeField] private Vector3 hitOffset = new Vector3(0f, 0.9f, 1.15f);
    [SerializeField, Min(0.01f)] private float hitRadius = 0.65f;

    public AnimationClip Clip => clip;
    public float BasePlaybackSpeed => basePlaybackSpeed;
    public float HitTime => hitTime;
    public float NextAttackTime => nextAttackTime;
    public Vector3 HitOffset => hitOffset;
    public float HitRadius => hitRadius;
}
