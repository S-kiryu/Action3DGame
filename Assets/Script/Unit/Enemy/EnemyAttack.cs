using UnityEngine;
/// <summary>
/// 敵の攻撃データ
/// </summary>
[CreateAssetMenu(fileName = "EnemyAttack", menuName = "Unit/Enemy/Attack")]
public class EnemyAttack : ScriptableObject
{
    [Header("アニメーション関連")]
    [SerializeField] private AnimationClip clip;
    [Header("攻撃関連")]
    [SerializeField] private int damage;
    [SerializeField] private float attackRange;
    [SerializeField, Range(0.01f, 0.99f), Tooltip("クリップの長さに対する命中の位置")]
    private float hitTime = 0.4f;
    [SerializeField,Tooltip("次の攻撃まで")] private float nextAttackTime;
    [SerializeField] private Vector3 hitOffset = new Vector3(0f, 0.9f, 1.15f);
    [SerializeField, Min(0.01f)] private float hitRadius = 0.65f;

    public AnimationClip Clip => clip;
    public float HitTime => hitTime;
    public Vector3 HitOffset => hitOffset;
    public float HitRadius => hitRadius;
}
