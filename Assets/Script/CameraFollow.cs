using UnityEngine;

public class SeguirJugador : MonoBehaviour
{
    private Transform objetivo;

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            objetivo = jugador.transform;
        }
    }

    void LateUpdate()
    {
        if (objetivo != null)
        {
            transform.position = new Vector3(objetivo.position.x, objetivo.position.y, transform.position.z);
        }
    }
}