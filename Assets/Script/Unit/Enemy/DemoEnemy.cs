using UnityEngine;

public class DemoEnemy : MonoBehaviour,IHealth
{
    [SerializeField,Min(1)]private int maxHealth;
    [SerializeField, Tooltip("ロックオン時の注視点")] private Transform lockOnPoint;
    private int currentHealth;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public Transform LockOnPoint => lockOnPoint != null ? lockOnPoint : transform;
    public event System.Action<int, int> HealthChanged;
    public event System.Action Died;
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            isDead = true;
            Died?.Invoke();
            Dead();
        }
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Dead()
    {
        //仮の死亡処理
        gameObject.SetActive(false);
    }
}
