using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField]
    private int damage = 10;

    [SerializeField]
    private float attackInterval = 1f;

    [SerializeField]
    private float attackRange = 0.6f;

    private PlayerHealth playerHealth;
    private float nextAttackTime;

    private void Start()
    {
        playerHealth =
            FindAnyObjectByType<PlayerHealth>();
    }

    private void Update()
    {
        if (playerHealth == null ||
            playerHealth.IsDead)
            return;

        float distance = Vector2.Distance(
            transform.position,
            playerHealth.transform.position
        );

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            playerHealth.TakeDamage(damage);

            nextAttackTime =
                Time.time + attackInterval;
        }
    }
    public void SetDamage(int newDamage)
{
    damage = newDamage;
}
}
