using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class MovePlayer : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float jumpForce = 1.5f;
    private float moveInputX;

    [Header("Animation Settings")]
    public Animator animator;

    [Header("Ground Check Settings")]
    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isGrounded;

    private float initialScaleX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        initialScaleX = transform.localScale.x;
    }
    private void Start()
    {

    }

    private void Update()
    {

    }

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        moveInputX = movement.x;

        if (moveInputX != 0)
        {
            float flipX = Mathf.Sign(moveInputX) * initialScaleX;
            transform.localScale = new Vector3(flipX, transform.localScale.y, 1);
        }

        animator.SetFloat("Velocity", Mathf.Abs(moveInputX));
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetBool("IsJumping", true);
            SoundManager.PlaySound(SoundType.SaltoJugador);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetBool("IsJumping", false);
            }
            else
            {
                Debug.LogWarning("¡Cuidado! El Player no tiene Animator Controller, pero el código sigue.");
            }
        }
    }

    private void FixedUpdate()
    {
        // Move the player
        rb.linearVelocity = new Vector2(moveInputX * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Exit"))
        {

            ControllerScene1 controlador = FindFirstObjectByType<ControllerScene1>();

            if (controlador != null)
            {
                controlador.AccionEntrarPortal();
            }
        }
    }
}