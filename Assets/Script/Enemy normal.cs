using System.Security.Cryptography;
using System.Threading;
using UnityEngine;

public class Enemynormal : MonoBehaviour
{


    Vector3 Move;
    [SerializeField] float speed;
    
    void Start()
    {
       
        
    }


    void Update()
    {
        EnemyMovement(); 
    }

    void EnemyMovement()
    {
        var Position = Move.x * transform.position;
     
      

        transform.position = Position;
    }
}
