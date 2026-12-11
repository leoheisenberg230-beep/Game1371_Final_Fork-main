using UnityEngine;

/// <summary>
/// Chases the player at a steady speed while always facing them.
/// Damages the player and destroys itself on contact.
/// When killed by projectiles it drops a coin.
/// Used by two prefabs: a basic enemy and a stronger variant that takes more hits.
/// </summary>
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private int health = 1;
    [SerializeField] private GameObject coinPrefab;
    private Transform target;

    void Update()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.LookAt(targetPosition);
        // TODO: Make the enemy face the target.
        //       Hint: Transform has a method that turns an object to look at a position.
    }

    /// <summary>
    /// The GameManager calls this right after spawning the enemy.
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget; // TODO: Store newTarget so the enemy knows what to chase.
    }

    /// <summary>
    /// Called by a Projectile that hits this enemy.
    /// </summary>
    public void TakeHit(int amount)
    {
        health -= amount; // TODO: Lower health by amount and call Die() when it reaches zero or below.
        if (health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Drops this enemy's coin where it died, then removes the enemy.
    /// </summary>
    private void Die()
    {
        if (coinPrefab != null) // TODO: Spawn the coinPrefab where the enemy is, then destroy the enemy.
        {
            Instantiate(coinPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")) // TODO: When the enemy touches the player, deal damage to the player and destroy the enemy without dropping a coin.
        {
            ThirdPersonController player = collision.gameObject.GetComponent<ThirdPersonController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Destroy(gameObject);

        }
    }
}
