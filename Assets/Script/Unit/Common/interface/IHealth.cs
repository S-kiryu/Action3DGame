using System;

/// <summary>
/// 体力を持つオブジェクトが実装するインターフェース。
/// </summary>
public interface IHealth
{
    int CurrentHealth { get; }
    int MaxHealth { get; }
    bool IsDead { get; }

    event Action<int, int> HealthChanged;
    event Action Died;

    /// <summary>
    /// ダメージを受ける関数
    /// </summary>
    /// <param name="damage">与えるダメージ</param>
    void TakeDamage(int damage);
    void Heal(int amount);
}