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
    [SerializeField,Tooltip("ヒットする時間")] private float hitTime;
    [SerializeField,Tooltip("次の攻撃まで")] private float nextAttackTime;
}
