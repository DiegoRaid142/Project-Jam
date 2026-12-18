using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 5f;
    [SerializeField] Rigidbody2D RB2D;

    [Header("Attack Zones")] // <--- NUEVO: Arrastra aquí tus 4 objetos
    [SerializeField] GameObject areaDerecha;
    [SerializeField] GameObject areaIzquierda;
    [SerializeField] GameObject areaArriba;
    [SerializeField] GameObject areaAbajo;
    [SerializeField] float attackDuration = 0.2f; // Tiempo que dura activo el golpe

    [Header("Inputs")]
    [SerializeField] InputActionReference moveInput;
    [SerializeField] InputActionReference AttackInput;

    [Header("Data")]
    public float HP;
    public int kill;

    Vector2 movement;
    Vector2 direction = Vector2.down;
    Animator animator;
    bool isAttacking = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        moveInput.action.Enable();
        AttackInput.action.Enable(); // <--- NUEVO: Habilitar el input de ataque
    }

    void OnDisable()
    {
        moveInput.action.Disable();
        AttackInput.action.Disable(); // <--- NUEVO: Deshabilitar el input de ataque
    }

    void Update()
    {
        Movement();
        Animations();
        HandleAttack(); // <--- NUEVO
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

    // <--- NUEVO: Lógica de ataque
    void HandleAttack()
    {
        // Detecta si se presionó el botón asignado en AttackInput (ej. Espacio)
        if (AttackInput.action.WasPressedThisFrame() && !isAttacking)
        {
            StartCoroutine(PerformAttack());
        }
    }

    IEnumerator PerformAttack()
    {
        isAttacking = true;
        GameObject activeZone = null;

        // Selecciona la zona según la última dirección registrada
        if (direction == Vector2.right) activeZone = areaDerecha;
        else if (direction == Vector2.left) activeZone = areaIzquierda;
        else if (direction == Vector2.up) activeZone = areaArriba;
        else if (direction == Vector2.down) activeZone = areaAbajo;

        // Activa la zona, espera un instante y la vuelve a apagar
        if (activeZone != null)
        {
            activeZone.SetActive(true);
            // Opcional: animator.SetTrigger("Attack");
            yield return new WaitForSeconds(attackDuration);
            activeZone.SetActive(false);
        }

        isAttacking = false;
    }
}
