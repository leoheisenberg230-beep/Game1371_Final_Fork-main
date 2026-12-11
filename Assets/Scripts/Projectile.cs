using UnityEngine;

/// <summary>
/// Fired by the player. Is launched forward once with a force, damages enemies,
/// ignores the player and coins, and is destroyed when it hits anything else
/// or when its lifetime runs out.
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private float launchForce = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1;

    void Start()
    {
        GetComponent<Rigidbody>().AddForce (transform.forward * launchForce, ForceMode.VelocityChange);// TODO: Launch the projectile forward one time using its Rigidbody and the launchForce variable.
        Transform player = GameManager.GetInstance().GetPlayer();
        if (player != null)
        {
            Physics.IgnoreCollision(GetComponent<Collider>(), player.GetComponent<Collider>());
        }

        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeHit(damage);
            }
        }

            Destroy(gameObject);
    }
}
