using UnityEngine;

public class ParedInvisible : MonoBehaviour
{
    void Start()
    {
        if (CompareTag("SolidWall"))
        {
            if (TryGetComponent<Renderer>(out Renderer renderizador))
            {
                renderizador.enabled = false;
            }
        }
    }
}