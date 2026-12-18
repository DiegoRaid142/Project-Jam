using UnityEngine;

public class AttackZone : MonoBehaviour
{
    public float damage = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica si lo que tocó tiene el Tag "Enemy"
        if (collision.CompareTag("Enemy"))
        {
            // Busca el script del enemigo y le aplica daño
            // Cambia "EnemyScript" por el nombre real de tu script de enemigo
            var enemy = collision.GetComponent<CyanEnemy>(); 
            if (enemy != null)
            {
                enemy.TakeDamage();
            }
        }
    }
}