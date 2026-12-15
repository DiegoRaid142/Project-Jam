using UnityEngine;

public class KillsBarrier : MonoBehaviour
{
    public int requiredKills = 5; // Puedes cambiar este valor en el Inspector
    private Player playerScript;  // Aquí guardaremos la referencia al jugador

    void Start()
    {
        // Busca el objeto que tiene el script "Player" en toda la escena
        playerScript = FindFirstObjectByType<Player>();

        // (Nota: Si usas una versión antigua de Unity, usa: FindObjectOfType<Player>();)
    }

    void Update()
    {
        // Verificamos que el jugador exista y comparamos sus kills actuales
        if (playerScript != null && playerScript.kill >= requiredKills)
        {
            Destroy(gameObject);
        }
    }
}