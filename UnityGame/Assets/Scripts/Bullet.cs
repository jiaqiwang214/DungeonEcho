using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    [SerializeField]
    private float speed = 12f;

    [SerializeField]
    private float lifetime = 2f;

    [SerializeField]
    private int damage = 25;

    private bool hasHit;

    private void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity =
            (Vector2)transform.right * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // Ignore the player
        if (other.GetComponentInParent<PlayerController>() != null)
            return;

        // Ignore coins
        if (other.GetComponentInParent<CoinPickup>() != null)
            return;

        // Ignore other bullets
        if (other.GetComponentInParent<Bullet>() != null)
            return;

        hasHit = true;

        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
    public void SetDamage(int newDamage)
{
    damage = newDamage;
}
}