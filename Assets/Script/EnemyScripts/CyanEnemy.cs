using UnityEngine; // Literalmente necesitamos esto para que herramientas como el ridigbody funcionen, es vital

public class CyanEnemy : MonoBehaviour
{
    public float moveSpeed = 3f; // La variable de la velocidad normal al perseguir al prota
    public float knockbackSpeed = 9.5f; // El valor de cuanto va a salir disparado el espectro al tocar al prota
    public float knockbackDuration = 0.15f; // El tiempo que dura el retroceso antes de que el espectro vuelva a moverse
    public float health = 3; //Cantidad de vida del enemigo cían

    Transform player; // Guardar la posición del jugador
    Rigidbody2D rb; // Guardar el Rigidbody2D del enemigo

    Vector2 lastDirection; // Esto es para que el enemigo recuerda hacia donde se movía antes de chocar
    Vector2 knockbackDirection; // Direccion contraria a la que se mueve el enemigo
    float knockbackTimer; // Controla cuánto tiempo queda de retroceso, aunque me enredo solo con tantas cosas.

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player"); // Busca al jugador revisando qué objeto lleva una tag de Player válida

        if (playerObject != null) // Comprueba que el objeto del jugador exista para poder guardar su posición
        {
            player = playerObject.transform;
        }
    }


    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (player != null) // Evita que el enemigo intente moverse si no encuentra al jugador para que no de errores constantemente
        {
            Vector2 direction = (player.position - transform.position).normalized; // Calcula la direccion hacia el jugador

            lastDirection = direction; // Recuerda la dirección actual del enemigo

            Vector2 movement = direction * moveSpeed; // Calcula su movimiento normal

            if (knockbackTimer > 0) // Comprueba si el enemigo todavía está retrocediendo para evitar bugs
            {
                movement += knockbackDirection * knockbackSpeed; // Añade el movimiento contrario
                knockbackTimer -= Time.fixedDeltaTime; // Reduce el tiempo restante del retroceso
            }

            rb.MovePosition(rb.position + movement * Time.fixedDeltaTime); // Aplica el movimiento al enemigo tomando su rigidbody en cuenta
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) // Comprueba si chocó contra el jugador, es decir, con un objeto con tag de Player valida
        {
            knockbackDirection = -lastDirection; // Invierte la dirección en la que se estaba moviendo.
            knockbackTimer = knockbackDuration; // Activa el tiempo de retroceso.
            health -= 1;
        }
    }
    
    public void TakeDamage()
    {
        health -= 1;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    public void ApplyKnockback(Vector2 sourcePosition)
    {
        // Calcula la dirección opuesta desde el jugador hacia el enemigo
        knockbackDirection = ((Vector2)transform.position - sourcePosition).normalized;
        knockbackTimer = knockbackDuration;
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
