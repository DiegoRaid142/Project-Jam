using UnityEngine;

public class Boss1 : MonoBehaviour
{
    public float health = 25;
    void Start()
    {
        Transform player; // Guardar la posición del jugador
        Rigidbody2D rb; //obtener el rigidbody del propio jefe
    }

    // Update is called once per frame
    void Update()
    {
        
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
    
    void OnDestroy()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.GetComponent<Player>().kill++;
        }
    }
}
