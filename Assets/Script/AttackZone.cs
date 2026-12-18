using UnityEngine;

public class AttackZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Si es el enemigo Cían: le hace daño Y lo hace rebotar
        if (collision.TryGetComponent<CyanEnemy>(out var CyanEnemy))
        {
            CyanEnemy.TakeDamage();
            // transform.parent.position es la posición del Player (el padre de la zona)
            CyanEnemy.ApplyKnockback(transform.parent.position);
        }
        // 2. Si es el enemigo que dispara (cambia "ShooterEnemy" por el nombre real de tu script)
        else if (collision.TryGetComponent<PurpleEnemy>(out var PurpleEnemy))
        {
            PurpleEnemy.TakeDamage();
        }
        // 3. Si es la barricada (cambia "BarricadeEnemy" por el nombre real de tu script)
        else if (collision.TryGetComponent<Boss1>(out var Boss1))
        {
            Boss1.TakeDamage();
        }
    }
}