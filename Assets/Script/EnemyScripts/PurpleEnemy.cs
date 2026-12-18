using UnityEngine;

public class PurpleEnemy : MonoBehaviour
{
    public int health = 5;

    public GameObject bulletPrefab;
    public float shootCooldown = 2f;

    private Transform player;
    private float shootTimer;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        shootTimer = shootCooldown;
    }
    

    void Update()
    {
        if (player != null)
        {
            shootTimer -= Time.deltaTime;

            if (shootTimer <= 0)
            {
                Shoot();
                shootTimer = shootCooldown;
            }
        }
        
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void Shoot()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position + (Vector3)(direction * 0.6f),
            Quaternion.identity
        );

        EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();
        bulletScript.direction = direction;
    }

    public void TakeDamage()
    {
        health -= 1;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    void OnDestroy()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.GetComponent<Player>().kill++;
        }
    }
}