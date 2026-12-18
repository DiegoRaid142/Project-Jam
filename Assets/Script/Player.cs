
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 5f;
    [SerializeField] Rigidbody2D RB2D;
    [SerializeField] Transform atackArea;

    [Header("Inputs")]
    [SerializeField] InputActionReference moveInput;
    [SerializeField] InputActionReference AttackInput;

    [Header("Data")]
    public float HP;
    public int kill;

    Vector2 movement;
    Vector2 direction = Vector2.down;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        moveInput.action.Enable();
    }

    void OnDisable()
    {
        moveInput.action.Disable();
    }

    void Update()
    {
        Movement();
        Animations();
    }

    void FixedUpdate()
    {
        RB2D.linearVelocity = movement * speed;
    }

    void Movement()
    {
        movement = moveInput.action.ReadValue<Vector2>();
        movement = Vector2.ClampMagnitude(movement, 1f);
    }

    void Animations()
    {
        if (movement.magnitude > 0.01f)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                direction.x = Mathf.Sign(movement.x);
                direction.y = 0;
            }
            else
            {
                direction.x = 0;
                direction.y = Mathf.Sign(movement.y);
            }
        }

        animator.SetFloat("Horizontal", direction.x);
        animator.SetFloat("Vertical", direction.y);
        animator.SetFloat("speed", movement.magnitude);
    }
}
