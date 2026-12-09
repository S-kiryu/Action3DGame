using UnityEngine;

public class DemoEnemy : MonoBehaviour, IHealth
{
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;
    public Transform LockOnPoint => lockOnPoint != null ? lockOnPoint : transform;
    public event System.Action<int, int> HealthChanged;
    public event System.Action Died;

   public void MoveAction()
    {
        Vector3 direction = Vector3.zero;

        if (player != null)
        {
            Vector3 offset = player.transform.position - transform.position;
            bool inRange = offset.sqrMagnitude <= detectionRange * detectionRange;

            offset.y = 0f;
            bool tooClose = offset.sqrMagnitude <= stopDistance * stopDistance;

            if (inRange && !tooClose)
            {
                direction = offset;
            }
        }

        motor.Move(direction);
    }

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

    [SerializeField] private UnitStatus status;
    [SerializeField, Tooltip("ロックオン時の注視点")] private Transform lockOnPoint;
    [SerializeField, Min(0f)] private float stopDistance = 1.5f;
    [SerializeField, Min(0f)] private float detectionRange = 8f;
    private EnemyMotor motor;
    private GameObject player;
    private int maxHealth;
    private int currentHealth;
    private bool isDead;

    private void Awake()
    {
        motor = GetComponent<EnemyMotor>();
        motor.Initialize(status.MoveSpeed);

        maxHealth = status.MaxHealth;
        currentHealth = maxHealth;
        isDead = false;
    }

    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        MoveAction();
    }

    private void Dead()
    {
        //仮の死亡処理
        gameObject.SetActive(false);
    }
}
