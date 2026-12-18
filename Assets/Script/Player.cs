using System.Diagnostics;
using System.Security.Cryptography;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static Player;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed;
    [SerializeField] float Gravity;
    [SerializeField] float JumpForce;
    [SerializeField] Rigidbody2D RB2D;
    [SerializeField] Transform atackArea;
    [Header("Ground Y")]
    [SerializeField] float BlockDown;
    [SerializeField] Vector2 groundCheckset;
    [SerializeField] Vector2 groundCheckSize;
    [SerializeField] LayerMask groundMask;
    [Header("Inputs")]
    [SerializeField] InputActionReference moveInput;
    [SerializeField] InputActionReference JumpInput;
    [SerializeField] InputActionReference AttackInput;
    [Header("Data")]
    [SerializeField] public float HP;
    [SerializeField] public int kill;
 
    
   


    int direction_horizontal;
    int direction_Vertical;
    float JumpStrengh;
    bool IsGrounded;
    Vector2 velocity;
    Vector2 Jump;
    Vector2 DamageareaLocal;
    float horizontalMove;
    float VerticalMove;
    Animator animator;
  
    void Awake()
    {
        direction_Vertical = 0;
        direction_horizontal = 1;
        animator = GetComponent<Animator>();
        DamageareaLocal = atackArea.localPosition;
    }

    void Update()
    {
        Movement();
        velocity.y = speed * VerticalMove;
        velocity.x = speed * horizontalMove;
        Jump.y = VerticalMove * JumpForce;
        SetJump();
        

    }

    void FixedUpdate()
    {

        if (!IsGrounded)
        {
            JumpForce = JumpStrengh * Time.deltaTime;
        }

        UpdatePosition();
        CollitionCheck();
    }

    void SetJump()
    {
        if (IsGrounded && Keyboard.current.spaceKey.isPressed)
        {
            velocity.y = JumpStrengh;
            IsGrounded = false;
        }

        if (!IsGrounded && velocity.y > 0.00f && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            velocity.y = 0;
        }
    }
    
    void MoveInputs(InputAction.CallbackContext ctx)
    {
        var moveVector = ctx.ReadValue<Vector2>();
        
        if (velocity.x > 0)
        {
            horizontalMove = 1;
        }
        else if (velocity.x < 0)
        {
            horizontalMove = -1;
        }

        var Areaatack = atackArea.localPosition;
        Areaatack.x = direction_horizontal * DamageareaLocal.x;
        atackArea.localPosition = Areaatack;

    }


    void Movement()
    {
        horizontalMove = 0.0f;
        VerticalMove = 0.0f;

        if (Keyboard.current.aKey.isPressed)
        {
            horizontalMove = -1;

        }

        if (Keyboard.current.dKey.isPressed)
        {
            horizontalMove = 1;

        }

        if (Keyboard.current.wKey.isPressed)
        {
            VerticalMove = 1;

        }

        if (Keyboard.current.sKey.isPressed)
        {
            VerticalMove = -1;

        }


    }

     

    void UpdatePosition()
    { Vector2 Position = transform.position;
        Position += velocity * Time.deltaTime;

        transform.position = Position;
    }

    void CollitionCheck()
    {
        Collider2D colliderDetected = Physics2D.OverlapBox(
           RB2D.position + groundCheckset,
           groundCheckSize,
           0.0f,
           groundMask);
        IsGrounded = colliderDetected != null;
    }

    void OnDrawGizmoSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(
            RB2D.position + groundCheckset,
            groundCheckSize);
        
    }
   
}