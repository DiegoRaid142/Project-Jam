using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
     
    public void QuitGame()
    {
        // ase que el juego cierre
        Application.Quit();
    }
    
    public void PlayGame()
    {
        //carga el nivel :P
        SceneManager.LoadScene("Level 1");
    }
}

